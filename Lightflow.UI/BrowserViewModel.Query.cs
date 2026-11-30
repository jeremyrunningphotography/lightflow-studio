using LightflowStudio;

namespace Lightflow.UI;

public sealed record BrowserQueryBookmark(int Version, BrowserLocationBookmark Location, BrowserQuery Query, bool Locked);

public sealed partial class BrowserViewModel
{
    private IReadOnlyList<MediaAsset> _scopeAssets = [];
    private IReadOnlyList<BrowserQueryRow> _queryRows = [];
    private IReadOnlyDictionary<Guid, MediaAsset> _scopeById = new Dictionary<Guid, MediaAsset>();
    private IReadOnlyDictionary<Guid, BrowserIndexedFacts> _queryFacts = new Dictionary<Guid, BrowserIndexedFacts>();
    private BrowserIndexAvailability _queryIndexStatus;
    private int _indexedTechnicalCount;
    public long VisibleOrderRevision { get; private set; }
    public long QueryEditorRevision { get; private set; }
    private long _queryIndexRevision;
    public BrowserQuery Query { get; private set; } = BrowserQuery.Default;
    public bool QueryLocked { get; private set; }
    public int TotalAssets => _scopeAssets.Count;
    public BrowserQueryBookmark? RestoreQuery { get; set; }
    public event Action<BrowserQueryBookmark>? QueryRemembered;
    public string? QueryRecovery { get; set; }

    public string QueryStatus
    {
        get
        {
            if (QueryRecovery is { } recovery) return recovery;
            if (_scopeAssets.Count == 0) return "";
            if (_queryIndexStatus == BrowserIndexAvailability.Pending) return "Loading indexed filters…";
            if (_queryIndexStatus == BrowserIndexAvailability.Failed) return "Indexed filter data could not be read.";
            return _indexedTechnicalCount == _scopeAssets.Count ? "" : $"Technical metadata indexed for {_indexedTechnicalCount:N0} of {_scopeAssets.Count:N0} assets.";
        }
    }

    public IReadOnlyList<BrowserQueryRow> QueryContext => BrowserQueryEngine.ApplyAdvancedFilterContext(_queryRows, Query);

    public void SetQuery(BrowserQuery query)
    {
        Query = query;
        ApplyQueryProjection();
        RememberQuery();
        Notify();
    }

    public void SetQueryLock(bool locked)
    {
        QueryLocked = locked;
        RememberQuery();
        Notify();
    }

    private void RememberQuery()
    {
        if (RestoreLocation is not { } bookmark || bookmark.CatalogId != _catalogId ||
            Location is not { } location || bookmark.RootId != location.RootId ||
            bookmark.RelativeFolder != location.RelativeFolder) return;
        var value = new BrowserQueryBookmark(1, bookmark, Query, QueryLocked);
        QueryRecovery = null;
        RestoreQuery = value;
        QueryRemembered?.Invoke(value);
    }

    private void EnterQueryLocation(BrowserFolderNode node, bool restoring = false)
    {
        if (restoring || Location is null)
        {
            QueryEditorRevision++;
            var saved = RestoreQuery;
            if (saved is not null && saved.Location.CatalogId == _catalogId &&
                (saved.Locked || saved.Location.RootId == node.RootId && saved.Location.RelativeFolder == node.RelativeFolder))
            {
                Query = saved.Query;
                QueryLocked = saved.Locked;
            }
            return;
        }
        if (Location.Key != node.Key && !QueryLocked)
        {
            Query = BrowserQuery.Default;
            QueryEditorRevision++;
        }
    }

    private void SetScopeAssets(IReadOnlyList<MediaAsset> assets)
    {
        ++_queryIndexRevision;
        if (_queryFacts.Count > 0)
        {
            var previous = _scopeAssets.ToDictionary(asset => asset.AssetId);
            _queryFacts = assets.Where(asset => previous.TryGetValue(asset.AssetId, out var old) &&
                asset.Fingerprint == old.Fingerprint && asset.LastWriteUtcTicks == old.LastWriteUtcTicks &&
                asset.FileSizeBytes == old.FileSizeBytes && _queryFacts.ContainsKey(asset.AssetId))
                .ToDictionary(asset => asset.AssetId, asset => _queryFacts[asset.AssetId]);
        }
        _scopeAssets = assets;
        _scopeById = assets.ToDictionary(asset => asset.AssetId);
        _queryIndexStatus = assets.Count > 0 && session is IBrowserQueryIndex
            ? BrowserIndexAvailability.Pending : BrowserIndexAvailability.Unavailable;
        BuildQueryRows();
        ApplyQueryProjection();
    }

    private async Task ReadQueryIndexAsync(long generation, CancellationToken token)
    {
        if (session is not IBrowserQueryIndex index || _scopeAssets.Count == 0) return;
        var revision = ++_queryIndexRevision;
        var candidates = _scopeAssets;
        try
        {
            var facts = await index.ReadBrowserQueryIndexAsync(candidates, token).WaitAsync(token);
            if (generation != _generation || revision != _queryIndexRevision || token.IsCancellationRequested) return;
            _queryFacts = facts;
            _queryIndexStatus = BrowserIndexAvailability.Known;
        }
        catch (OperationCanceledException) { return; }
        catch (Exception error)
        {
            if (generation != _generation || revision != _queryIndexRevision || token.IsCancellationRequested) return;
            Console.Error.WriteLine(error);
            _queryIndexStatus = BrowserIndexAvailability.Failed;
        }
        BuildQueryRows();
        ApplyQueryProjection();
        Notify();
    }

    private void BuildQueryRows()
    {
        _indexedTechnicalCount = _queryFacts.Values.Count(fact => fact.TechnicalAvailability == BrowserIndexAvailability.Known);
        _queryRows = _scopeAssets.Select(asset =>
        {
            var state = _queryFacts.GetValueOrDefault(asset.AssetId);
            var metadata = state?.Metadata;
            var path = asset.RelativePath.Replace('\\', '/');
            var category = asset.MediaType switch
            {
                "image" => MediaTypeCategory.StillImage,
                "raw-image" => MediaTypeCategory.RawImage,
                "video" => MediaTypeCategory.Video,
                _ => MediaTypeCategory.Unknown
            };
            return new BrowserQueryRow(asset.RelativePathKey, path[(path.LastIndexOf('/') + 1)..], path, category,
                asset.LastWriteUtcTicks is > 0 and <= 3155378975999999999
                    ? new DateTimeOffset(asset.LastWriteUtcTicks, TimeSpan.Zero) : DateTimeOffset.MinValue, asset.FileSizeBytes)
            {
                AssetId = asset.AssetId,
                AssetStateApplied = state is not null,
                HasColorState = state is { HasCameraLut: true } or { HasCreativeLut: true },
                HasCameraLut = state?.HasCameraLut ?? false,
                HasCreativeLut = state?.HasCreativeLut ?? false,
                HasReviewRange = state?.HasReviewRange ?? false,
                HasSubclips = state?.HasSubclips ?? false,
                Rating = state?.Classification?.Rating ?? 0,
                Flag = state?.Classification?.Flag ?? default,
                ColorLabel = state?.Classification?.ColorLabel,
                Keywords = state?.Classification?.Keywords ?? [],
                MetadataApplied = state?.TechnicalAvailability == BrowserIndexAvailability.Known,
                DurationSeconds = metadata?.DurationSeconds is > 0 ? metadata.DurationSeconds : null,
                PixelWidth = metadata?.Image?.Width ?? metadata?.Video?.Width,
                PixelHeight = metadata?.Image?.Height ?? metadata?.Video?.Height
            };
        }).ToArray();
    }

    private void ApplyQueryProjection()
    {
        using var measurement = ThumbnailPerformance.Measure("query.project");
        var ordered = BrowserQueryEngine.Apply(_queryRows, Query);
        var projected = new MediaAsset[ordered.Count];
        for (var index = 0; index < ordered.Count; index++) projected[index] = _scopeById[ordered[index].AssetId!.Value];
        if (Assets.SequenceEqual(projected)) return;
        var anchor = _selection.AnchorIndex is { } i && i >= 0 && i < Assets.Count ? Assets[i].AssetId : (Guid?)null;
        var selected = _selection.Snapshot();
        var visibleKeys = selected.Count == 0 ? [] : projected.Select(asset => asset.AssetId.ToString("D")).Where(selected.Contains).ToArray();
        var anchorIndex = Array.FindIndex(projected, asset => asset.AssetId == anchor);
        if (selected.Count != visibleKeys.Length)
        {
            _selectionRead?.Cancel();
            _selectionGeneration++;
            SourceMessage = visibleKeys.Length == 0 ? "Select an asset to see its Catalog details." : $"{visibleKeys.Length} selected";
        }
        _selection.Restore(visibleKeys, anchorIndex < 0 ? null : anchorIndex);
        Assets = projected;
        VisibleOrderRevision++;
    }
}
