using System.Text.Json;

namespace LightflowStudio;

internal static class WindowsBrowserQuery
{
    public static IReadOnlyList<BrowserGridTile> Apply(IReadOnlyList<BrowserGridTile> tiles, BrowserQuery query) =>
        Project(tiles, rows => BrowserQueryEngine.Apply(rows, query));

    public static IReadOnlyList<BrowserGridTile> Filter(IReadOnlyList<BrowserGridTile> tiles, BrowserQuery query) =>
        Project(tiles, rows => BrowserQueryEngine.Filter(rows, query));

    public static IReadOnlyList<BrowserGridTile> ApplyAdvancedFilterContext(IReadOnlyList<BrowserGridTile> tiles, BrowserQuery query) =>
        Project(tiles, rows => BrowserQueryEngine.ApplyAdvancedFilterContext(rows, query));

    private static IReadOnlyList<BrowserGridTile> Project(IReadOnlyList<BrowserGridTile> tiles,
        Func<IReadOnlyList<BrowserQueryRow>, IReadOnlyList<BrowserQueryRow>> apply)
    {
        var source = new Dictionary<BrowserQueryRow, BrowserGridTile>(tiles.Count, ReferenceEqualityComparer.Instance);
        foreach (var tile in tiles) source.Add(tile.ToQueryRow(), tile);
        return apply(source.Keys.ToArray()).Select(row => source[row]).ToArray();
    }

    public static IEnumerable<BrowserFilterPredicate> Values(BrowserFilterField field, IReadOnlyList<BrowserGridTile> tiles) =>
        BrowserFilterDescriptors.Values(field, tiles.Select(ToQueryRow).ToArray());

    public static bool Matches(this BrowserFilterPredicate predicate, BrowserGridTile tile) =>
        predicate.Matches(tile.ToQueryRow());

    public static BrowserQueryRow ToQueryRow(this BrowserGridTile tile) =>
        new(tile.Key, tile.Name, tile.RelativePath, tile.Category, tile.ModifiedUtc, tile.FileSizeBytes)
        {
            AssetId = tile.AssetId,
            ManualOrdinal = tile.ManualOrdinal,
            MetadataApplied = tile.MetadataApplied,
            CaptureDate = tile.CaptureDate,
            DurationSeconds = tile.DurationSeconds,
            CameraDisplayName = tile.CameraDisplayName,
            LensModel = tile.LensModel,
            PixelWidth = tile.PixelWidth,
            PixelHeight = tile.PixelHeight,
            EffectiveAspectRatio = tile.EffectiveAspectRatio,
            FrameRate = tile.FrameRate,
            BitDepth = tile.BitDepth,
            AssetStateApplied = tile.AssetStateApplied,
            HasColorState = tile.HasColorState,
            HasCameraLut = tile.HasCameraLut,
            HasCreativeLut = tile.HasCreativeLut,
            HasReviewRange = tile.HasReviewRange,
            HasSubclips = tile.HasSubclips,
            Rating = tile.Rating,
            Flag = tile.Flag,
            ColorLabel = tile.ColorLabel,
            Keywords = tile.Keywords
        };

    /// <summary>
    /// Projects the Browser-queryable subset of a #91 <c>PreviewRecords.MetadataJson</c> payload.
    /// Malformed/unexpected JSON yields an empty projection rather than throwing — a Browser tile can
    /// always simply lack any optional normalized metadata field.
    /// </summary>
    public static BrowserTechnicalMetadata ExtractMetadata(string? metadataJson, string? rawMetadataJson = null)
    {
        if (string.IsNullOrWhiteSpace(metadataJson)) return BrowserTechnicalMetadata.Empty;
        DerivedMediaMetadata? metadata;
        try { metadata = JsonSerializer.Deserialize<DerivedMediaMetadata>(metadataJson, DerivedMetadataJson.Options); }
        catch (JsonException) { return BrowserTechnicalMetadata.Empty; }
        catch (ArgumentException) { return BrowserTechnicalMetadata.Empty; }
        if (metadata is null) return BrowserTechnicalMetadata.Empty;
        var image = metadata.Image;
        var video = metadata.Video;
        var aspect = video?.SourceDisplayAspectRatio;
        // Previously indexed videos retain the complete probe payload. Project it through the same
        // normalizer without touching media, including offline Catalog assets.
        if (video is not null && aspect is null && !string.IsNullOrWhiteSpace(rawMetadataJson))
            aspect = FfprobeMetadataNormalizer.Normalize(rawMetadataJson, metadata.FileSizeBytes).Metadata?.Video?.SourceDisplayAspectRatio;
        if (image is { Width: > 0, Height: > 0 })
        {
            var display = WicImageThumbnailRenderer.DisplayDimensions(image.Width, image.Height, image.Orientation ?? 1);
            aspect = new(display.Width, display.Height);
        }
        return new BrowserTechnicalMetadata(
            BrowserQueryEngine.ParseExifCaptureDate(image?.CapturedAt), metadata.DurationSeconds,
            image?.CameraMake, image?.CameraModel, image?.LensModel,
            image?.Width > 0 ? image.Width : video?.Width > 0 ? video.Width : null,
            image?.Height > 0 ? image.Height : video?.Height > 0 ? video.Height : null,
            video?.FrameRate, aspect, video?.BitDepth);
    }

    public static (DateTime? CaptureDate, double? DurationSeconds) ExtractSortableMetadata(string? metadataJson)
    {
        var metadata = ExtractMetadata(metadataJson);
        return (metadata.CaptureDate, metadata.DurationSeconds);
    }

}
