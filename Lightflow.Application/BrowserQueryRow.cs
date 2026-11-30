using Lightflow.Domain;

namespace LightflowStudio;

/// <summary>Snapshot of existing indexed facts, independent of UI and storage.</summary>
public sealed record BrowserQueryRow(string Key, string Name, string RelativePath, MediaTypeCategory Category,
    DateTimeOffset ModifiedUtc, long? FileSizeBytes)
{
    public Guid? AssetId { get; init; }
    public int ManualOrdinal { get; init; }
    public bool MetadataApplied { get; init; }
    public DateTime? CaptureDate { get; init; }
    public double? DurationSeconds { get; init; }
    public string? CameraDisplayName { get; init; }
    public string? LensModel { get; init; }
    public int? PixelWidth { get; init; }
    public int? PixelHeight { get; init; }
    public MediaAspectRatio? EffectiveAspectRatio { get; init; }
    public double? FrameRate { get; init; }
    public int? BitDepth { get; init; }
    public bool AssetStateApplied { get; init; }
    public bool HasColorState { get; init; }
    public bool HasCameraLut { get; init; }
    public bool HasCreativeLut { get; init; }
    public bool HasReviewRange { get; init; }
    public bool HasSubclips { get; init; }
    public int Rating { get; init; }
    public AssetFlag Flag { get; init; }
    public AssetColorLabel? ColorLabel { get; init; }
    public IReadOnlyList<string> Keywords { get; init; } = [];
}
