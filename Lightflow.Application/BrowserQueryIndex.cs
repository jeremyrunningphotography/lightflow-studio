using Lightflow.Domain;

namespace LightflowStudio;

public enum BrowserIndexAvailability { Pending, Known, Unavailable, Failed }

public sealed record BrowserIndexedFacts(AssetClassification? Classification, bool HasCameraLut, bool HasCreativeLut,
    bool HasReviewRange, bool HasSubclips, BrowserIndexAvailability TechnicalAvailability, DerivedMediaMetadata? Metadata);

public interface IBrowserQueryIndex
{
    Task<IReadOnlyDictionary<Guid, BrowserIndexedFacts>> ReadBrowserQueryIndexAsync(
        IReadOnlyList<MediaAsset> assets, CancellationToken cancellationToken);
}
