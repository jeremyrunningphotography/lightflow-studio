using Lightflow.Domain;
using LightflowStudio;
using Xunit;

namespace LightflowStudio.Tests;

public sealed class BrowserQueryTests
{
    [Fact]
    public void ComponentDepthFacetsUseVideoFactsAndSurviveSavedQueryRoundTrip()
    {
        var grid = new BrowserGridModel(); var root = Guid.NewGuid();
        grid.Populate([Entry(root, "8.mp4", MediaTypeCategory.Video), Entry(root, "10.mp4", MediaTypeCategory.Video),
            Entry(root, "unknown.mp4", MediaTypeCategory.Video), Entry(root, "photo.jpg", MediaTypeCategory.StillImage)]);
        foreach (var tile in grid.Tiles)
        {
            var json = tile.Name switch
            {
                "8.mp4" => "{\"video\":{\"bitDepth\":8}}",
                "10.mp4" => "{\"video\":{\"bitDepth\":10}}",
                "photo.jpg" => "{\"image\":{\"bitDepth\":24,\"cameraMake\":\"DJI\",\"cameraModel\":\"OP-041\"}}",
                _ => "{}"
            };
            tile.ApplyMetadata(WindowsBrowserQuery.ExtractMetadata(json));
        }
        Assert.Equal(new double?[] { 8, 10 }, WindowsBrowserQuery.Values(BrowserFilterField.BitDepth, grid.Tiles).Select(p => p.NumberValue));
        var predicate = BrowserFilterPredicate.ForBitDepth(10);
        var saved = BrowserQueryIntent.Deserialize(new BrowserQueryIntent { Filters = [predicate] }.Serialize());
        Assert.Equal("10.mp4", Assert.Single(WindowsBrowserQuery.Apply(grid.Tiles, saved.ToQuery())).Name);
        Assert.Equal("DJI OP-041", grid.Tiles.Single(t => t.Name == "photo.jpg").CameraDisplayName);
        var changed = grid.Tiles.Single(t => t.Name == "8.mp4");
        Assert.True(changed.ApplyMetadata(WindowsBrowserQuery.ExtractMetadata("{\"video\":{\"bitDepth\":10}}")));
        Assert.Equal(2, WindowsBrowserQuery.Apply(grid.Tiles, saved.ToQuery()).Count);
        Assert.True(changed.ApplyMetadata(BrowserTechnicalMetadata.Empty));
        Assert.False(predicate.Matches(changed));
    }

    [Fact]
    public void SavedBrowserViewPreservesFacetsAndSearchAndAnyIncludesSearchNormally()
    {
        var root = Guid.NewGuid(); var grid = new BrowserGridModel();
        grid.Populate([Entry(root, "ceremony.jpg", MediaTypeCategory.StillImage),
            Entry(root, "ceremony.cr2", MediaTypeCategory.RawImage), Entry(root, "other.jpg", MediaTypeCategory.StillImage),
            Entry(root, "ceremony.mp4", MediaTypeCategory.Video), Entry(root, "other.mp4", MediaTypeCategory.Video)]);
        var browser = new BrowserQuery { SearchText = " ceremony ", Filters =
            [BrowserFilterPredicate.ForMediaType(MediaTypeCategory.StillImage), BrowserFilterPredicate.ForMediaType(MediaTypeCategory.RawImage)] };
        var saved = BrowserQueryIntent.Deserialize(BrowserQueryIntent.Capture(browser).Serialize());
        Assert.Equal(BrowserMatchMode.All, saved.MatchMode);
        Assert.Equal(2, saved.Filters.GroupBy(p => p.Field).Count());
        Assert.DoesNotContain("SearchText", saved.Serialize());
        Assert.Equal(WindowsBrowserQuery.Filter(grid.Tiles, browser), WindowsBrowserQuery.Filter(grid.Tiles, saved.ToQuery()));
        Assert.Equal(2, WindowsBrowserQuery.Filter(grid.Tiles, saved.ToQuery()).Count);
        Assert.Equal(4, WindowsBrowserQuery.Filter(grid.Tiles, (saved with { MatchMode = BrowserMatchMode.Any }).ToQuery()).Count);
    }

    [Fact]
    public void MultipleDateAlternativesAndAnotherFacetSurviveSave()
    {
        var root = Guid.NewGuid(); var grid = new BrowserGridModel();
        grid.Populate([Entry(root, "jan.mp4", MediaTypeCategory.Video), Entry(root, "feb.mp4", MediaTypeCategory.Video),
            Entry(root, "mar.mp4", MediaTypeCategory.Video), Entry(root, "jan.jpg", MediaTypeCategory.StillImage)]);
        foreach (var tile in grid.Tiles) tile.ApplyMetadata(new DateTime(2026, tile.Name.StartsWith("feb") ? 2 : tile.Name.StartsWith("mar") ? 3 : 1, 15), null);
        var query = new BrowserQuery { Filters = [BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video),
            BrowserFilterPredicate.ForDateRange(new(2026, 1, 1), new(2026, 1, 31)),
            BrowserFilterPredicate.ForDateRange(new(2026, 3, 1), new(2026, 3, 31))] };
        var saved = BrowserQueryIntent.Deserialize(BrowserQueryIntent.Capture(query).Serialize());
        Assert.Equal(2, WindowsBrowserQuery.Filter(grid.Tiles, saved.ToQuery()).Count);
        Assert.Equal(WindowsBrowserQuery.Filter(grid.Tiles, query), WindowsBrowserQuery.Filter(grid.Tiles, saved.ToQuery()));
    }

    [Fact]
    public void DevelopmentVersionOneSearchBecomesAnOrdinaryField()
    {
        var saved = BrowserQueryIntent.Deserialize("""{"Version":1,"MatchMode":"Any","SearchText":"wedding","Filters":[{"Field":"MediaType","MediaTypeValue":"Video"}]}""");
        Assert.Equal(3, saved.Version); Assert.Equal("", saved.SearchText);
        Assert.Contains(saved.Filters, p => p.Field == BrowserFilterField.FileOrPath && p.TextValue == "wedding");
        Assert.DoesNotContain("SearchText", saved.Serialize());
    }

    [Fact]
    public void SharedFrameRateValuesNormalizeBeforeDeduplicating()
    {
        var grid = new BrowserGridModel(); var root = Guid.NewGuid();
        grid.Populate([Entry(root, "a.mp4", MediaTypeCategory.Video), Entry(root, "b.mp4", MediaTypeCategory.Video)]);
        grid.Tiles[0].ApplyMetadata(new BrowserTechnicalMetadata(null, null, null, null, null, null, null, 29.97002997));
        grid.Tiles[1].ApplyMetadata(new BrowserTechnicalMetadata(null, null, null, null, null, null, null, 29.97));
        Assert.Single(WindowsBrowserQuery.Values(BrowserFilterField.FrameRate, grid.Tiles));
        Assert.Equal(Enum.GetValues<BrowserFilterField>().OrderBy(f => f), BrowserFilterDescriptors.All.Select(d => d.Field).OrderBy(f => f));
    }

    [Fact]
    public void ManualSort_PreservesMembershipOrderWhileExplicitNameSortOverridesIt()
    {
        var tiles = Tiles(("z.jpg", 1), ("a.jpg", 2), ("m.jpg", 3));

        var manual = WindowsBrowserQuery.Apply(tiles, BrowserQuery.Default with { SortMode = BrowserSortMode.Manual });
        var byName = WindowsBrowserQuery.Apply(tiles, BrowserQuery.Default with { SortMode = BrowserSortMode.Name });

        Assert.Equal(["z.jpg", "a.jpg", "m.jpg"], manual.Select(tile => tile.Name));
        Assert.Equal(["a.jpg", "m.jpg", "z.jpg"], byName.Select(tile => tile.Name));
    }

    [Fact]
    public void Apply_DefaultQuerySortsByNameAscendingCaseInsensitively()
    {
        var tiles = Tiles(("banana.jpg", 1), ("Apple.jpg", 2), ("cherry.jpg", 3));

        var result = WindowsBrowserQuery.Apply(tiles, BrowserQuery.Default);

        Assert.Equal(["Apple.jpg", "banana.jpg", "cherry.jpg"], result.Select(t => t.Name));
    }

    [Fact]
    public void Apply_MediaFilterRestrictsToOneCategory()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([Entry(rootId, "a.jpg", MediaTypeCategory.StillImage), Entry(rootId, "b.cr2", MediaTypeCategory.RawImage),
            Entry(rootId, "c.mp4", MediaTypeCategory.Video)]);

        var result = WindowsBrowserQuery.Apply(model.Tiles,
            BrowserQuery.Default with { Filters = [BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video)] });

        Assert.Equal(["c.mp4"], result.Select(t => t.Name));
    }

    [Fact]
    public void Apply_NoActiveFiltersMeansEveryPresentableCategory()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([Entry(rootId, "a.jpg", MediaTypeCategory.StillImage), Entry(rootId, "b.cr2", MediaTypeCategory.RawImage),
            Entry(rootId, "c.mp4", MediaTypeCategory.Video)]);

        var result = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void Apply_SearchMatchesFilenameCaseInsensitively()
    {
        var tiles = Tiles(("Sunset-Beach.jpg", 1), ("mountain.jpg", 2));

        var result = WindowsBrowserQuery.Apply(tiles, BrowserQuery.Default with { SearchText = "beach" });

        Assert.Equal(["Sunset-Beach.jpg"], result.Select(t => t.Name));
    }

    [Fact]
    public void Apply_SearchAlsoMatchesRelativePathNotJustFilename()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([new MediaFolderEntry(rootId, "Iceland/img1.jpg", "ICELAND/IMG1.JPG", "img1.jpg", false,
            new(MediaTypeCategory.StillImage), 10, DateTimeOffset.UtcNow)]);

        var result = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default with { SearchText = "iceland" });

        Assert.Single(result);
    }

    [Fact]
    public void Apply_BlankOrWhitespaceSearchTextMatchesEverything()
    {
        var tiles = Tiles(("a.jpg", 1), ("b.jpg", 2));

        var result = WindowsBrowserQuery.Apply(tiles, BrowserQuery.Default with { SearchText = "   " });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void Apply_SearchAndFilterCombine()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([Entry(rootId, "beach.jpg", MediaTypeCategory.StillImage), Entry(rootId, "beach.mp4", MediaTypeCategory.Video),
            Entry(rootId, "mountain.mp4", MediaTypeCategory.Video)]);

        var result = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default with
        {
            Filters = [BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video)],
            SearchText = "beach"
        });

        Assert.Equal(["beach.mp4"], result.Select(t => t.Name));
    }

    [Fact]
    public void Apply_StackingTwoMediaTypePredicatesOrsWithinTheSameField()
    {
        // Mockup-driven faceted-search semantics: predicates for the SAME field are alternative values of
        // one facet and OR together (checking "Video" and "Images" means either is acceptable), unlike the
        // AND-across-different-fields composition used when facets differ.
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([
            Entry(rootId, "a.jpg", MediaTypeCategory.StillImage),
            Entry(rootId, "b.mp4", MediaTypeCategory.Video),
            Entry(rootId, "c.raw", MediaTypeCategory.RawImage)
        ]);

        var result = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default with
        {
            Filters =
            [
                BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video),
                BrowserFilterPredicate.ForMediaType(MediaTypeCategory.StillImage)
            ]
        });

        Assert.Equal(["a.jpg", "b.mp4"], result.Select(t => t.Name));
    }

    [Fact]
    public void Apply_EveryIndividualMediaTypeExplicitlyActiveYieldsTheSameTilesAsNoFilterAtAll()
    {
        // The two states are results-equivalent but must stay distinct selections in the query itself —
        // Filters here still literally holds three predicates, not an empty/normalized list.
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([
            Entry(rootId, "a.jpg", MediaTypeCategory.StillImage),
            Entry(rootId, "b.mp4", MediaTypeCategory.Video),
            Entry(rootId, "c.raw", MediaTypeCategory.RawImage)
        ]);
        var query = BrowserQuery.Default with
        {
            Filters = [.. BrowserGridModel.PresentableCategories.Select(BrowserFilterPredicate.ForMediaType)]
        };

        var result = WindowsBrowserQuery.Apply(model.Tiles, query);

        Assert.Equal(3, query.Filters.Count);
        Assert.Equal(WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default).Select(t => t.Name), result.Select(t => t.Name));
    }

    [Fact]
    public void Apply_SortDescendingReversesTheEntireOrderIncludingTieBreakers()
    {
        var tiles = Tiles(("a.jpg", 1), ("b.jpg", 2), ("c.jpg", 3));

        var result = WindowsBrowserQuery.Apply(tiles, BrowserQuery.Default with { SortDescending = true });

        Assert.Equal(["c.jpg", "b.jpg", "a.jpg"], result.Select(t => t.Name));
    }

    [Fact]
    public void Apply_SortByFileSizeOrdersSmallestToLargestAscending()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([SizedEntry(rootId, "big.jpg", 3000), SizedEntry(rootId, "small.jpg", 100), SizedEntry(rootId, "medium.jpg", 500)]);

        var result = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default with { SortMode = BrowserSortMode.FileSize });

        Assert.Equal(["small.jpg", "medium.jpg", "big.jpg"], result.Select(t => t.Name));
    }

    [Fact]
    public void Apply_SortByModifiedDateUsesFilesystemTimestampWithoutAnyProbe()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        model.Populate([
            new MediaFolderEntry(rootId, "newest.jpg", "NEWEST.JPG", "newest.jpg", false, new(MediaTypeCategory.StillImage), 10, now),
            new MediaFolderEntry(rootId, "oldest.jpg", "OLDEST.JPG", "oldest.jpg", false, new(MediaTypeCategory.StillImage), 10, now.AddDays(-5)),
            new MediaFolderEntry(rootId, "middle.jpg", "MIDDLE.JPG", "middle.jpg", false, new(MediaTypeCategory.StillImage), 10, now.AddDays(-2)),
        ]);

        var result = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default with { SortMode = BrowserSortMode.ModifiedDate });

        Assert.Equal(["oldest.jpg", "middle.jpg", "newest.jpg"], result.Select(t => t.Name));
    }

    [Fact]
    public void Apply_SortByMediaTypeGroupsStillImagesThenRawThenVideo()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([Entry(rootId, "v.mp4", MediaTypeCategory.Video), Entry(rootId, "i.jpg", MediaTypeCategory.StillImage),
            Entry(rootId, "r.cr2", MediaTypeCategory.RawImage)]);

        var result = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default with { SortMode = BrowserSortMode.MediaType });

        Assert.Equal([MediaTypeCategory.StillImage, MediaTypeCategory.RawImage, MediaTypeCategory.Video], result.Select(t => t.Category));
    }

    [Fact]
    public void Apply_ItemsMissingCaptureDateSortToTheEndRegardlessOfDirection()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([Entry(rootId, "known.jpg", MediaTypeCategory.StillImage), Entry(rootId, "unknown.jpg", MediaTypeCategory.StillImage)]);
        var known = model.Tiles.Single(t => t.Name == "known.jpg");
        known.ApplyMetadata(new DateTime(2024, 3, 15), null);

        var ascending = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default with { SortMode = BrowserSortMode.CaptureDate });
        Assert.Equal(["known.jpg", "unknown.jpg"], ascending.Select(t => t.Name));

        var descending = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default with { SortMode = BrowserSortMode.CaptureDate, SortDescending = true });
        Assert.Equal(["known.jpg", "unknown.jpg"], descending.Select(t => t.Name));
    }

    [Fact]
    public void Apply_SortByCaptureDateOrdersEarliestToLatestAmongItemsThatHaveIt()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([Entry(rootId, "a.jpg", MediaTypeCategory.StillImage), Entry(rootId, "b.jpg", MediaTypeCategory.StillImage)]);
        model.Tiles.Single(t => t.Name == "a.jpg").ApplyMetadata(new DateTime(2024, 6, 1), null);
        model.Tiles.Single(t => t.Name == "b.jpg").ApplyMetadata(new DateTime(2024, 1, 1), null);

        var result = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default with { SortMode = BrowserSortMode.CaptureDate });

        Assert.Equal(["b.jpg", "a.jpg"], result.Select(t => t.Name));
    }

    [Fact]
    public void Apply_SortByDurationOrdersShortestToLongestAndExcludesNonVideoWithoutADuration()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([Entry(rootId, "long.mp4", MediaTypeCategory.Video), Entry(rootId, "short.mp4", MediaTypeCategory.Video),
            Entry(rootId, "photo.jpg", MediaTypeCategory.StillImage)]);
        model.Tiles.Single(t => t.Name == "long.mp4").ApplyMetadata(null, 120.0);
        model.Tiles.Single(t => t.Name == "short.mp4").ApplyMetadata(null, 5.0);

        var result = WindowsBrowserQuery.Apply(model.Tiles, BrowserQuery.Default with { SortMode = BrowserSortMode.Duration });

        Assert.Equal(["short.mp4", "long.mp4", "photo.jpg"], result.Select(t => t.Name));
    }

    [Theory]
    [InlineData("2024:03:15 10:30:00", 2024, 3, 15, 10, 30, 0)]
    [InlineData("2024:12:01", 2024, 12, 1, 0, 0, 0)]
    public void ParseExifCaptureDate_ParsesStandardExifDateFormats(string raw, int year, int month, int day, int hour, int minute, int second)
    {
        var parsed = BrowserQueryEngine.ParseExifCaptureDate(raw);

        Assert.Equal(new DateTime(year, month, day, hour, minute, second), parsed);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not a date")]
    [InlineData("2024-03-15")]
    public void ParseExifCaptureDate_ReturnsNullForMissingOrUnrecognizedText(string? raw) =>
        Assert.Null(BrowserQueryEngine.ParseExifCaptureDate(raw));

    [Fact]
    public void ExtractSortableMetadata_ReadsCaptureDateFromImageMetadataJson()
    {
        var json = """{"kind":"Image","fileSizeBytes":10,"image":{"format":"JPEG","width":100,"height":100,"capturedAt":"2024:03:15 10:30:00"}}""";

        var (captureDate, duration) = WindowsBrowserQuery.ExtractSortableMetadata(json);

        Assert.Equal(new DateTime(2024, 3, 15, 10, 30, 0), captureDate);
        Assert.Null(duration);
    }

    [Fact]
    public void ExtractSortableMetadata_ReadsDurationFromVideoMetadataJson()
    {
        var json = """{"kind":"Video","fileSizeBytes":10,"durationSeconds":42.5}""";

        var (captureDate, duration) = WindowsBrowserQuery.ExtractSortableMetadata(json);

        Assert.Null(captureDate);
        Assert.Equal(42.5, duration);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("{}")]
    public void ExtractSortableMetadata_ReturnsNothingRatherThanThrowingForMissingOrMalformedJson(string? json)
    {
        var (captureDate, duration) = WindowsBrowserQuery.ExtractSortableMetadata(json);

        Assert.Null(captureDate);
        Assert.Null(duration);
    }

    [Fact]
    public void Apply_MetadataFacetsUseOnlyHydratedNormalizedPreviewValues()
    {
        var tiles = Tiles(("r5.mp4", 1), ("other.mp4", 2), ("pending.mp4", 3));
        tiles[0].ApplyMetadata(new BrowserTechnicalMetadata(new DateTime(2025, 6, 10), 45,
            "Canon", "EOS R5 Mark II", "RF28-70mm F2 L USM", 8192, 4320, 59.94));
        tiles[1].ApplyMetadata(new BrowserTechnicalMetadata(new DateTime(2023, 1, 1), 12,
            "Sony", "ILCE-7SM3", "FE 24-70mm F2.8 GM", 3840, 2160, 29.97));
        var query = BrowserQuery.Default with { Filters =
        [
            BrowserFilterPredicate.ForText(BrowserFilterField.Camera, "Canon EOS R5 Mark II"),
            BrowserFilterPredicate.ForText(BrowserFilterField.Lens, "RF28-70mm F2 L USM"),
            BrowserFilterPredicate.ForDateRange(new DateTime(2025, 1, 1), new DateTime(2025, 12, 31)),
            BrowserFilterPredicate.ForMinimum(BrowserFilterField.Duration, 30),
            BrowserFilterPredicate.ForResolution(8192, 4320),
            BrowserFilterPredicate.ForMinimum(BrowserFilterField.FrameRate, 59.94)
        ] };

        var result = WindowsBrowserQuery.Apply(tiles, query);

        Assert.Equal(["r5.mp4"], result.Select(tile => tile.Name));
        Assert.False(tiles[2].MetadataApplied);
    }

    [Fact]
    public void Apply_LightflowStateFacetsDistinguishHydratedFalseFromUnavailable()
    {
        var tiles = Tiles(("colored.mp4", 1), ("original.mp4", 2), ("pending.mp4", 3));
        tiles[0].SetAssetState(new BrowserAssetQueryState(
            BrowserAssetState.Color | BrowserAssetState.ReviewRange | BrowserAssetState.Subclips, true, true, 2));
        tiles[1].SetAssetState(new BrowserAssetQueryState(BrowserAssetState.None, false, false, 0));

        var colored = WindowsBrowserQuery.Apply(tiles, BrowserQuery.Default with { Filters =
        [
            BrowserFilterPredicate.ForState(BrowserFilterField.ColorState, true),
            BrowserFilterPredicate.ForState(BrowserFilterField.CameraLutState, true),
            BrowserFilterPredicate.ForState(BrowserFilterField.CreativeLutState, true),
            BrowserFilterPredicate.ForState(BrowserFilterField.ReviewRangeState, true),
            BrowserFilterPredicate.ForState(BrowserFilterField.SubclipState, true)
        ] });
        var original = WindowsBrowserQuery.Apply(tiles, BrowserQuery.Default with { Filters =
        [
            BrowserFilterPredicate.ForState(BrowserFilterField.ColorState, false),
            BrowserFilterPredicate.ForState(BrowserFilterField.ReviewRangeState, false),
            BrowserFilterPredicate.ForState(BrowserFilterField.SubclipState, false)
        ] });

        Assert.Equal(["colored.mp4"], colored.Select(tile => tile.Name));
        Assert.Equal(["original.mp4"], original.Select(tile => tile.Name));
    }

    [Fact]
    public void AdvancedFilterContext_AppliesMediaTypeAndSearchButIgnoresEveryAdvancedPredicate()
    {
        var model = new BrowserGridModel();
        var rootId = Guid.NewGuid();
        model.Populate([
            Entry(rootId, "trip-canon.mp4", MediaTypeCategory.Video),
            Entry(rootId, "trip-sony.mp4", MediaTypeCategory.Video),
            Entry(rootId, "other-canon.mp4", MediaTypeCategory.Video),
            Entry(rootId, "trip-photo.jpg", MediaTypeCategory.StillImage)
        ]);
        model.Tiles.Single(tile => tile.Name == "trip-canon.mp4").ApplyMetadata(
            new BrowserTechnicalMetadata(null, 60, "Canon", "R5", null, 3840, 2160, 59.94));
        model.Tiles.Single(tile => tile.Name == "trip-sony.mp4").ApplyMetadata(
            new BrowserTechnicalMetadata(null, 60, "Sony", "FX3", null, 1920, 1080, 23.976));
        model.Tiles.Single(tile => tile.Name == "other-canon.mp4").ApplyMetadata(
            new BrowserTechnicalMetadata(null, 60, "Canon", "R5", null, 3840, 2160, 59.94));
        var query = BrowserQuery.Default with
        {
            SearchText = "trip",
            Filters =
            [
                BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video),
                BrowserFilterPredicate.ForText(BrowserFilterField.Camera, "Canon R5")
            ]
        };

        model.SetQuery(query);
        var context = model.AdvancedFilterContextTiles;
        var filtered = model.Tiles;

        Assert.Equal(["trip-canon.mp4", "trip-sony.mp4"], context.Select(tile => tile.Name));
        Assert.Equal(["trip-canon.mp4"], filtered.Select(tile => tile.Name));
    }

    [Fact]
    public void ExtractMetadataProjectsCameraLensResolutionAndFrameRateFromNormalizedPayload()
    {
        var json = """{"kind":"Video","durationSeconds":42.5,"video":{"codec":"h264","width":3840,"height":2160,"frameRate":23.976}}""";

        var metadata = WindowsBrowserQuery.ExtractMetadata(json);

        Assert.Equal(3840, metadata.PixelWidth);
        Assert.Equal(2160, metadata.PixelHeight);
        Assert.Equal(23.976, metadata.FrameRate);
    }

    private static IReadOnlyList<BrowserGridTile> Tiles(params (string Name, int Index)[] items)
    {
        var rootId = Guid.NewGuid();
        return items.Select(item => new BrowserGridTile(Entry(rootId, item.Name, MediaTypeCategory.StillImage), item.Index)).ToArray();
    }

    private static MediaFolderEntry Entry(Guid rootId, string name, MediaTypeCategory category) =>
        new(rootId, name, name.ToUpperInvariant(), name, false, new(category), 10, DateTimeOffset.UtcNow);

    private static MediaFolderEntry SizedEntry(Guid rootId, string name, long sizeBytes) =>
        new(rootId, name, name.ToUpperInvariant(), name, false, new(MediaTypeCategory.StillImage), sizeBytes, DateTimeOffset.UtcNow);
}

public sealed class BrowserFilterPredicateTests
{
    [Fact]
    public void Label_IsImagesForStillImageCategory() => AssertLabel(MediaTypeCategory.StillImage, "Images");

    [Fact]
    public void Label_IsRawForRawImageCategory() => AssertLabel(MediaTypeCategory.RawImage, "RAW");

    [Fact]
    public void Label_IsVideoForVideoCategory() => AssertLabel(MediaTypeCategory.Video, "Video");

    private static void AssertLabel(MediaTypeCategory category, string expectedLabel) =>
        Assert.Equal(expectedLabel, BrowserFilterPredicate.ForMediaType(category).Label);

    [Fact]
    public void RemoveAutomationLabel_NamesTheSpecificFilterBeingRemoved() =>
        Assert.Equal("Remove Video filter", BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video).RemoveAutomationLabel);

    [Fact]
    public void OriginalColorLabel_RemainsUnderstandableAsAStandaloneChip() =>
        Assert.Equal("Original color", BrowserFilterPredicate.ForState(BrowserFilterField.ColorState, false).Label);

    [Fact]
    public void TwoPredicatesForTheSameConditionAreStructurallyEqual()
    {
        // Equality (not reference identity) is what WithFilterAdded/WithFilterRemoved rely on, and what
        // would let a future Smart Collection compare/deduplicate saved query intent.
        var first = BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video);
        var second = BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video);

        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void Matches_RestrictsToTheExactMediaTypeCategory()
    {
        var predicate = BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video);
        var video = new BrowserGridTile(Entry(Guid.NewGuid(), "a.mp4", MediaTypeCategory.Video), 0);
        var image = new BrowserGridTile(Entry(Guid.NewGuid(), "b.jpg", MediaTypeCategory.StillImage), 1);

        Assert.True(predicate.Matches(video));
        Assert.False(predicate.Matches(image));
    }

    private static MediaFolderEntry Entry(Guid rootId, string name, MediaTypeCategory category) =>
        new(rootId, name, name.ToUpperInvariant(), name, false, new(category), 10, DateTimeOffset.UtcNow);
}

public sealed class BrowserFrameRateCanonicalizationTests
{
    [Theory]
    [InlineData(23.90, 23.976)]
    [InlineData(23.99, 24)]
    [InlineData(24.90, 25)]
    [InlineData(29.90, 29.97)]
    [InlineData(30.10, 30)]
    [InlineData(49.90, 50)]
    [InlineData(59.674, 59.94)]
    [InlineData(59.723, 59.94)]
    [InlineData(59.85, 59.94)]
    [InlineData(59.891, 59.94)]
    [InlineData(60.20, 60)]
    public void Canonicalize_NearCommonNominalRates(double raw, double expected) =>
        Assert.Equal(expected, BrowserFrameRate.Canonicalize(raw));

    [Theory]
    [InlineData(50.249, 50)]
    [InlineData(50.251, 50.251)]
    [InlineData(60.299, 60)]
    [InlineData(60.301, 60.301)]
    public void Canonicalize_UsesExplicitHalfPercentBoundary(double raw, double expected) =>
        Assert.Equal(expected, BrowserFrameRate.Canonicalize(raw));

    [Fact]
    public void PredicateMatchingAndLabelUseTheSameCanonicalRateAsDiscovery()
    {
        var rootId = Guid.NewGuid();
        var nearNominal = new BrowserGridTile(
            new MediaFolderEntry(rootId, "near.mp4", "NEAR.MP4", "near.mp4", false,
                new(MediaTypeCategory.Video), 10, DateTimeOffset.UtcNow), 0);
        nearNominal.ApplyMetadata(new BrowserTechnicalMetadata(null, 10, null, null, null, 3840, 2160, 59.674));
        var distinct = new BrowserGridTile(
            new MediaFolderEntry(rootId, "distinct.mp4", "DISTINCT.MP4", "distinct.mp4", false,
                new(MediaTypeCategory.Video), 10, DateTimeOffset.UtcNow), 1);
        distinct.ApplyMetadata(new BrowserTechnicalMetadata(null, 10, null, null, null, 3840, 2160, 58.5));

        var predicate = BrowserFilterPredicate.ForFrameRate(59.891);

        Assert.Equal("Frame rate: 59.94 fps", predicate.Label);
        Assert.True(predicate.Matches(nearNominal));
        Assert.False(predicate.Matches(distinct));
    }

    [Fact]
    public void NearNominalValuesCollapseToOneInformationalChoiceAfterNormalization()
    {
        var choices = new[] { 59.674, 59.723, 59.85, 59.891 }
            .Select(value => BrowserFrameRate.Canonicalize(value))
            .Distinct()
            .ToArray();
        var option = new BrowserFilterOption(BrowserFilterPredicate.ForFrameRate(choices.Single()!.Value), false);

        Assert.Single(choices);
        Assert.Equal("59.94 fps", option.DescriptiveValueLabel);
    }

    [Fact]
    public void MissingAndInvalidRatesRemainUnknown()
    {
        Assert.Null(BrowserFrameRate.Canonicalize(null));
        Assert.Null(BrowserFrameRate.Canonicalize(0));
        Assert.Null(BrowserFrameRate.Canonicalize(double.NaN));
        Assert.Null(BrowserFrameRate.Canonicalize(double.PositiveInfinity));
    }
}

public sealed class BrowserQueryFilterMutationTests
{
    [Fact]
    public void WithFilterAdded_AppendsANewPredicate()
    {
        var predicate = BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video);

        var query = BrowserQuery.Default.WithFilterAdded(predicate);

        Assert.Equal([predicate], query.Filters);
    }

    [Fact]
    public void WithFilterAdded_IsIdempotentForAnAlreadyActivePredicate()
    {
        var predicate = BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video);
        var query = BrowserQuery.Default.WithFilterAdded(predicate);

        var reapplied = query.WithFilterAdded(predicate);

        Assert.Equal([predicate], reapplied.Filters);
    }

    [Fact]
    public void WithFilterAdded_SupportsStackingDistinctPredicates()
    {
        var video = BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video);
        var images = BrowserFilterPredicate.ForMediaType(MediaTypeCategory.StillImage);

        var query = BrowserQuery.Default.WithFilterAdded(video).WithFilterAdded(images);

        Assert.Equal([video, images], query.Filters);
    }

    [Fact]
    public void WithFilterRemoved_DropsExactlyTheGivenPredicate()
    {
        var video = BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video);
        var images = BrowserFilterPredicate.ForMediaType(MediaTypeCategory.StillImage);
        var query = BrowserQuery.Default.WithFilterAdded(video).WithFilterAdded(images);

        var result = query.WithFilterRemoved(video);

        Assert.Equal([images], result.Filters);
    }

    [Fact]
    public void WithFilterRemoved_IsANoOpForAPredicateThatIsNotActive() =>
        Assert.Same(BrowserQuery.Default, BrowserQuery.Default.WithFilterRemoved(BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video)));

    [Fact]
    public void DefaultQuery_HasNoActiveFilters() =>
        Assert.Empty(BrowserQuery.Default.Filters);

    [Fact]
    public void WithoutField_ClearsEveryPredicateForThatFieldOnly()
    {
        var video = BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video);
        var other = new BrowserFilterPredicate { Field = (BrowserFilterField)999 };
        var query = BrowserQuery.Default.WithFilterAdded(video).WithFilterAdded(other);

        var result = query.WithoutField(BrowserFilterField.MediaType);

        Assert.Equal([other], result.Filters);
    }

    [Fact]
    public void WithoutField_IsANoOpWhenTheFieldHasNoActivePredicates() =>
        Assert.Same(BrowserQuery.Default, BrowserQuery.Default.WithoutField(BrowserFilterField.MediaType));
}

public sealed class BrowserQueryLockPolicyTests
{
    [Fact]
    public void LockedQuery_PreservesCompletePortableIntentAcrossOrdinaryScopes()
    {
        var filter = BrowserFilterPredicate.ForRating(BrowserNumberComparison.LessThanOrEqual, 3);
        var locked = BrowserQuery.Default with
        {
            SearchText = "ceremony",
            Filters = [filter],
            SortMode = BrowserSortMode.Duration,
            SortDescending = true
        };

        var materialized = BrowserQueryLockPolicy.Materialize(locked, BrowserSortMode.Name);

        Assert.Same(locked, materialized);
        Assert.Equal(BrowserNumberComparison.LessThanOrEqual, materialized.Filters.Single().Comparison);
        Assert.Equal(3, materialized.Filters.Single().NumberValue);
    }

    [Fact]
    public void ManualLock_MaterializesFolderFallbackWithoutMutatingCollectionSnapshot()
    {
        var locked = BrowserQuery.Default with { SearchText = "picks", SortMode = BrowserSortMode.Manual, SortDescending = true };

        var folder = BrowserQueryLockPolicy.Materialize(locked, BrowserSortMode.Name);
        var collection = BrowserQueryLockPolicy.Materialize(locked, BrowserSortMode.Manual);

        Assert.Equal(BrowserSortMode.Name, folder.SortMode);
        Assert.False(folder.SortDescending);
        Assert.Equal("picks", folder.SearchText);
        Assert.Same(locked, collection);
        Assert.Equal(BrowserSortMode.Manual, locked.SortMode);
    }

    [Fact]
    public void UnlockedScope_UsesItsEstablishedDefaultQuery()
    {
        Assert.Equal(BrowserSortMode.Name, BrowserQueryLockPolicy.Materialize(null, BrowserSortMode.Name).SortMode);
        Assert.Equal(BrowserSortMode.Manual, BrowserQueryLockPolicy.Materialize(null, BrowserSortMode.Manual).SortMode);
    }
}

public sealed class BrowserClassificationFilterTests
{
    [Fact]
    public void RatingEditor_OperatorAloneDoesNotCreatePredicateAndStarSelectionCommitsDirectly()
    {
        var empty = BrowserQuery.Default;

        var operatorOnly = BrowserRatingFilterEditor.SelectComparison(empty, BrowserNumberComparison.LessThan);
        var selected = BrowserRatingFilterEditor.SelectThreshold(operatorOnly, BrowserNumberComparison.LessThan, 3);
        var changedThreshold = BrowserRatingFilterEditor.SelectThreshold(selected, BrowserNumberComparison.LessThan, 5);
        var changedOperator = BrowserRatingFilterEditor.SelectComparison(changedThreshold, BrowserNumberComparison.Equal);

        Assert.Same(empty, operatorOnly);
        Assert.DoesNotContain(operatorOnly.Filters, filter => filter.Field == BrowserFilterField.Rating);
        Assert.Equal(BrowserFilterPredicate.ForRating(BrowserNumberComparison.LessThan, 3),
            Assert.Single(selected.Filters, filter => filter.Field == BrowserFilterField.Rating));
        Assert.Equal(BrowserFilterPredicate.ForRating(BrowserNumberComparison.LessThan, 5),
            Assert.Single(changedThreshold.Filters, filter => filter.Field == BrowserFilterField.Rating));
        Assert.Equal(BrowserFilterPredicate.ForRating(BrowserNumberComparison.Equal, 5),
            Assert.Single(changedOperator.Filters, filter => filter.Field == BrowserFilterField.Rating));
    }

    [Theory]
    [InlineData(1, "Rating < ★★★")]
    [InlineData(2, "Rating ≤ ★★★")]
    [InlineData(3, "Rating = ★★★")]
    [InlineData(0, "Rating ≥ ★★★")]
    [InlineData(4, "Rating > ★★★")]
    public void RatingChip_PreservesOperatorAndStarThreshold(int comparisonValue, string expected) =>
        Assert.Equal(expected, BrowserFilterPredicate.ForRating((BrowserNumberComparison)comparisonValue, 3).Label);

    [Fact]
    public void RatingPredicate_JsonRoundTripPreservesOperatorAndThreshold()
    {
        var predicate = BrowserFilterPredicate.ForRating(BrowserNumberComparison.GreaterThan, 4);

        var restored = System.Text.Json.JsonSerializer.Deserialize<BrowserFilterPredicate>(
            System.Text.Json.JsonSerializer.Serialize(predicate));

        Assert.Equal(predicate, restored);
    }

    [Fact]
    public void FlagChoices_AreOrderedPickedUnflaggedRejectedAndAllMatchExactly()
    {
        Assert.Equal(["Flag: Picked", "Flag: Unflagged", "Flag: Rejected"],
            BrowserClassificationFilterChoices.Flags.Select(predicate => predicate.Label));
        Assert.Equal([AssetFlag.Picked, AssetFlag.Unflagged, AssetFlag.Rejected],
            BrowserClassificationFilterChoices.Flags.Select(predicate => Enum.Parse<AssetFlag>(predicate.TextValue!)));
        Assert.Equal(["Picked", "Unflagged", "Rejected"], BrowserClassificationFilterChoices.Flags
            .Select(predicate => new BrowserFilterOption(predicate, false).DisplayLabel));
    }

    [Fact]
    public void GroupedChoiceLabels_RemoveOnlyRedundantSectionPrefixes()
    {
        Assert.Equal("1920×1080", new BrowserFilterOption(BrowserFilterPredicate.ForResolution(1920, 1080), false).DisplayLabel);
        Assert.Equal("29.97 fps", new BrowserFilterOption(BrowserFilterPredicate.ForFrameRate(29.97), false).DisplayLabel);
        Assert.Equal("Sony A1", new BrowserFilterOption(BrowserFilterPredicate.ForText(BrowserFilterField.Camera, "Sony A1"), false).DisplayLabel);
        Assert.Equal("≥ 10:00", new BrowserFilterOption(BrowserFilterPredicate.ForMinimum(BrowserFilterField.Duration, 600), false).DisplayLabel);
        Assert.Equal("Resolution: 1920×1080", BrowserFilterPredicate.ForResolution(1920, 1080).Label);
        Assert.Equal("Frame rate: 29.97 fps", BrowserFilterPredicate.ForFrameRate(29.97).Label);
        Assert.Equal("Flag: Picked", BrowserClassificationFilterChoices.Flags[0].Label);
    }

    [Fact]
    public void ColorAndKeywordChoices_PreserveEstablishedOrderAndComposeWithOtherPredicates()
    {
        Assert.Equal(["Not set", "Red", "Yellow", "Green", "Blue", "Purple"],
            BrowserClassificationFilterChoices.ColorLabels.Select(predicate => new BrowserFilterOption(predicate, false).DisplayLabel));
        Assert.Equal(["ceremony", "Favorites"], BrowserClassificationFilterChoices.Keywords(["Favorites", "ceremony", "CEREMONY"])
            .Select(predicate => predicate.TextValue));

        var query = BrowserQuery.Default with { Filters =
        [
            BrowserFilterPredicate.ForMediaType(MediaTypeCategory.Video),
            BrowserFilterPredicate.ForRating(BrowserNumberComparison.Equal, 4),
            BrowserClassificationFilterChoices.Flags[0],
            BrowserClassificationFilterChoices.ColorLabels[3]
        ] };
        Assert.Equal(4, query.Filters.Count);
    }
}
