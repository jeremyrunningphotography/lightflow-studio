namespace LightflowStudio;

/// <summary>Persisted Browser presentation levels. Numeric values are compatible with Windows workspace settings.</summary>
public enum BrowserThumbnailSize { Small = 0, Medium = 1, Large = 2, ExtraLarge = 3, Huge = 4, Maximum = 5 }

public static class BrowserThumbnailSizing
{
    public const BrowserThumbnailSize Default = BrowserThumbnailSize.Medium;
    public static IReadOnlyList<BrowserThumbnailSize> Levels { get; } =
        Array.AsReadOnly(Enum.GetValues<BrowserThumbnailSize>());

    public static BrowserThumbnailSize Clamp(int level) =>
        (BrowserThumbnailSize)Math.Clamp(level, 0, Levels.Count - 1);

    public static BrowserThumbnailSize Validate(BrowserThumbnailSize size) =>
        Enum.IsDefined(size) ? size : Default;

    public static int GridWidth(BrowserThumbnailSize size) => size switch
    {
        BrowserThumbnailSize.Small => 120,
        BrowserThumbnailSize.Medium => 168,
        BrowserThumbnailSize.Large => 224,
        BrowserThumbnailSize.ExtraLarge => 288,
        BrowserThumbnailSize.Huge => 384,
        BrowserThumbnailSize.Maximum => 512,
        _ => throw new ArgumentOutOfRangeException(nameof(size))
    };

    public static (int Width, int Height, int RowHeight) Details(BrowserThumbnailSize size) => size switch
    {
        BrowserThumbnailSize.Small => (72, 40, 50),
        BrowserThumbnailSize.Medium => (98, 54, 64),
        BrowserThumbnailSize.Large => (120, 68, 78),
        BrowserThumbnailSize.ExtraLarge => (144, 82, 92),
        BrowserThumbnailSize.Huge => (168, 96, 106),
        BrowserThumbnailSize.Maximum => (192, 110, 120),
        _ => throw new ArgumentOutOfRangeException(nameof(size))
    };
}
