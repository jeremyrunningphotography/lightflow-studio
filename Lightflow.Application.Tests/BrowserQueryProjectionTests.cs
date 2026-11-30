using LightflowStudio;
using Xunit;

namespace Lightflow.Application.Tests;

public sealed class BrowserQueryProjectionTests
{
    [Fact]
    public void SearchAndTypeDefineContextBeforeAdvancedPredicates()
    {
        var photo = Row("folder/alpha.jpg", MediaTypeCategory.StillImage);
        var raw = Row("folder/alpha.raw", MediaTypeCategory.RawImage);
        var video = Row("folder/alpha.mp4", MediaTypeCategory.Video);
        var unknown = Row("folder/alpha2.jpg", MediaTypeCategory.StillImage) with { AssetStateApplied = false };
        var rows = new[] { raw, video, photo, unknown, Row("other/alpha.jpg", MediaTypeCategory.StillImage) };
        var query = new BrowserQuery
        {
            SearchText = " FOLDER/ ",
            Filters =
            [
                BrowserFilterPredicate.ForMediaType(MediaTypeCategory.StillImage),
                BrowserFilterPredicate.ForMediaType(MediaTypeCategory.RawImage),
                BrowserFilterPredicate.ForState(BrowserFilterField.SubclipState, false)
            ]
        };
        Assert.Equal(new[] { raw, photo, unknown }, BrowserQueryEngine.ApplyAdvancedFilterContext(rows, query));
        Assert.Equal(new[] { photo, raw }, BrowserQueryEngine.Apply(rows, query));
    }

    [Fact]
    public void RatingSortKeepsUnknownLastAndReversesKnownTies()
    {
        var first = Row("a/same.jpg", MediaTypeCategory.StillImage) with { Rating = 3 };
        var second = Row("b/same.jpg", MediaTypeCategory.StillImage) with { Rating = 3 };
        var unknown = Row("a/earlier.jpg", MediaTypeCategory.StillImage) with { AssetStateApplied = false };
        var input = new[] { second, unknown, first };
        var query = new BrowserQuery { SortMode = BrowserSortMode.Rating };
        Assert.Equal(new[] { first, second, unknown }, BrowserQueryEngine.Apply(input, query));
        Assert.Equal(new[] { second, first, unknown }, BrowserQueryEngine.Apply(input, query with { SortDescending = true }));
    }

    private static BrowserQueryRow Row(string path, MediaTypeCategory category) =>
        new(path.ToUpperInvariant(), path.Split('/')[^1], path, category, DateTimeOffset.UnixEpoch, 20)
        { AssetStateApplied = true };
}
