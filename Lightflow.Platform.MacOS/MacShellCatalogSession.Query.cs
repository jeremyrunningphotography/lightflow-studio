using LightflowStudio;

namespace Lightflow.Platform.MacOS;

public sealed partial class MacShellCatalogSession
{
    public Task<IReadOnlyDictionary<Guid, BrowserIndexedFacts>> ReadBrowserQueryIndexAsync(
        IReadOnlyList<MediaAsset> assets, CancellationToken cancellationToken) =>
        BorrowAsync<IReadOnlyDictionary<Guid, BrowserIndexedFacts>>(async owner =>
        {
            var ids = assets.Select(asset => asset.AssetId).ToArray();
            var authored = await new CatalogBrowserAssetStateStore(() => owner.Session)
                .GetQueryStatesAsync(ids, cancellationToken).ConfigureAwait(false);
            await EnsurePreviewsAsync(owner, cancellationToken).ConfigureAwait(false);
            var previews = _previews is null ? null : await _previews.GetManyAsync(ids, cancellationToken).ConfigureAwait(false);
            var results = new Dictionary<Guid, BrowserIndexedFacts>(assets.Count);
            foreach (var asset in assets)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var state = authored[asset.AssetId];
                var availability = BrowserIndexAvailability.Unavailable;
                DerivedMediaMetadata? metadata = null;
                if (previews?.TryGetValue(asset.AssetId, out var preview) == true &&
                    BrowserPreviewReuse.Matches(asset with { SourceStatus = MediaAssetSourceStatus.Available }, preview) &&
                    preview.MetadataProbeVersion == MacThumbnailRenderer.MetadataProbeVersion(asset.MediaType))
                {
                    if (preview.MetadataState == PreviewComponentState.Current)
                        availability = DerivedMediaMetadataService.TryDeserialize(preview.MetadataJson, out metadata)
                            ? BrowserIndexAvailability.Known : BrowserIndexAvailability.Failed;
                    else if (preview.MetadataState == PreviewComponentState.Failed)
                        availability = BrowserIndexAvailability.Failed;
                }
                results.Add(asset.AssetId, new(state.Classification, state.HasCameraLut, state.HasCreativeLut,
                    state.Flags.HasFlag(BrowserAssetState.ReviewRange), state.SubclipCount > 0, availability, metadata));
            }
            return results;
        }, cancellationToken);
}
