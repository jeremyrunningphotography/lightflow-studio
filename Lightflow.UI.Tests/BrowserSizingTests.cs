using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Lightflow.Desktop.MacOS;
using LightflowStudio;
using Xunit;

namespace Lightflow.UI.Tests;

public sealed partial class BrowserTests
{
    [Fact]
    public void SizingLevelsPreserveWindowsWidthsAndDetailsGeometryIsBounded()
    {
        Assert.Equal(new[] { 0, 1, 2, 3, 4, 5 }, BrowserThumbnailSizing.Levels.Select(level => (int)level));
        Assert.Equal(new[] { 120, 168, 224, 288, 384, 512 }, BrowserThumbnailSizing.Levels.Select(BrowserThumbnailSizing.GridWidth));
        var geometry = BrowserThumbnailSizing.Levels.Select(BrowserThumbnailSizing.Details).ToArray();
        Assert.Equal(new[] { (72, 40, 50), (98, 54, 64), (120, 68, 78),
            (144, 82, 92), (168, 96, 106), (192, 110, 120) }, geometry);
        foreach (var (before, after) in geometry.Zip(geometry.Skip(1)))
        {
            Assert.True(before.Width < after.Width && before.Height < after.Height && before.RowHeight < after.RowHeight);
        }
    }

    [Theory]
    [InlineData("999", "999")]
    [InlineData("\"invalid\"", "null")]
    public void ThumbnailPreferenceRoundTripsAndInvalidValueKeepsOtherPreferences(string invalidSize, string invalidMode)
    {
        var root = Path.Combine(Path.GetTempPath(), "lf056-layout-" + Guid.NewGuid().ToString("N"));
        try
        {
            var fresh = BrowserLayoutStore.Load(root);
            Assert.Equal(BrowserThumbnailSize.Large, fresh.ThumbnailSize);
            Assert.Equal(BrowserCardMode.Info, fresh.CardMode);
            Assert.Equal(BrowserLayoutMode.Grid, fresh.Presentation);
            var columns = BrowserDetailsLayout.Normalize([new("name", 184, true), new("preview", 112, true, FixedPreviewWidth: true)]);
            foreach (var level in BrowserThumbnailSizing.Levels)
            {
                var expected = new BrowserLayout(Presentation: BrowserLayoutMode.Details, CardMode: BrowserCardMode.Preview,
                    DetailsColumns: columns, ThumbnailSize: level);
                BrowserLayoutStore.Save(root, expected);
                var reopened = BrowserLayoutStore.Load(root);
                Assert.Equal(columns.ToArray(), reopened.DetailsColumns?.ToArray());
                Assert.Equal(expected with { DetailsColumns = null }, reopened with { DetailsColumns = null });
            }
            File.WriteAllText(Path.Combine(root, "browser-layout.json"), $$"""{"ThumbnailSize":{{invalidSize}},"CardMode":{{invalidMode}},"Presentation":1,"RightOpen":true}""");
            var recovered = BrowserLayoutStore.Load(root);
            Assert.Equal(BrowserThumbnailSize.Large, recovered.ThumbnailSize);
            Assert.Equal(BrowserCardMode.Info, recovered.CardMode);
            Assert.Equal(BrowserLayoutMode.Details, recovered.Presentation);
            Assert.True(recovered.RightOpen);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }
    }

    [AvaloniaFact]
    public async Task DetailsPreviewFitsTheAlignedColumnAtAllSizesAndAfterMaximum()
    {
        var service = new FakeBrowser();
        var model = new BrowserViewModel(service);
        await model.OpenAsync(service.CatalogId);
        var load = model.NavigateAsync(model.Roots[0]);
        var asset = Asset(service.RootId, "Landscape.jpg");
        service.Folders[""].SetResult(new(service.RootId, "", false, MediaFolderEnumerationStatus.Succeeded, [], [asset]));
        await load;
        service.Source.SetResult(true);
        var pane = new BrowserPane(model);
        var window = new Window { Content = pane, Width = 1440, Height = 800 };
        LightflowTheme.Apply(window);
        window.Show();
        try
        {
            await model.SelectGridAsync(asset.AssetId);
            pane.SetPresentation(BrowserLayoutMode.Details);
            foreach (var fixedWidth in new double?[] { null, 180, 112, 40 })
            {
                pane.ConfigureDetailsColumns(pane.DetailsColumns.Select(c => c.Id == "preview"
                    ? c with { Width = fixedWidth ?? 112, FixedPreviewWidth = fixedWidth.HasValue } : c).ToArray());
                foreach (var size in BrowserThumbnailSizing.Levels.Append(BrowserThumbnailSize.Small))
                {
                    pane.SetThumbnailSize(size);
                    window.UpdateLayout();
                    Dispatcher.UIThread.RunJobs();
                    window.UpdateLayout();
                    var geometry = BrowserThumbnailSizing.Details(size);
                    var header = pane.GetVisualDescendants().OfType<Button>().Single(c =>
                        AutomationProperties.GetAutomationId(c) == "BrowserDetailsHeader-preview");
                    var row = pane.GetVisualDescendants().OfType<BrowserDetailsRow>().Single();
                    var thumb = row.GetVisualDescendants().OfType<BrowserThumbnailCell>().Single();
                    var width = fixedWidth ?? geometry.Width + 14;
                    Assert.Equal(width, header.Bounds.Width);
                    Assert.Equal(Math.Min(width - 14, geometry.Width), thumb.Bounds.Width);
                    Assert.Equal(geometry.Height, thumb.Bounds.Height);
                    Assert.Equal(geometry.RowHeight, row.Bounds.Height);
                    Assert.Equal((width - thumb.Bounds.Width) / 2, thumb.TranslatePoint(default, row)!.Value.X, 1);
                    Assert.True(thumb.ClipToBounds);
                    Assert.Equal(Stretch.Uniform, thumb.GetVisualDescendants().OfType<Image>().Single().Stretch);
                    Assert.True(model.IsAssetSelected(asset.AssetId));
                    if (fixedWidth is null && Environment.GetEnvironmentVariable("LIGHTFLOW_UI_EVIDENCE") is { } path)
                    {
                        Directory.CreateDirectory(path);
                        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                        window.CaptureRenderedFrame()!.Save(Path.Combine(path, $"details-{size}.png"));
                    }
                }
            }
        }
        finally
        {
            window.Close();
            model.Suspend();
        }
    }

    [AvaloniaFact]
    public async Task ResizingBothLayoutsKeepsSelectionAndColumnPreferences()
    {
        var service = new FakeBrowser();
        var model = new BrowserViewModel(service);
        await model.OpenAsync(service.CatalogId);
        var load = model.NavigateAsync(model.Roots[0]);
        var assets = Enumerable.Range(0, 80).Select(i => Asset(service.RootId, $"{i:D3}.jpg")).ToArray();
        service.Folders[""].SetResult(new(service.RootId, "", false, MediaFolderEnumerationStatus.Succeeded, [], assets));
        await load;
        service.Source.SetResult(true);
        var pane = new BrowserPane(model);
        var window = new Window { Content = pane, Width = 1440, Height = 800 };
        LightflowTheme.Apply(window);
        window.Show();
        try
        {
            var selected = assets[0].AssetId;
            await model.SelectGridAsync(selected);
            var scope = model.ThumbnailScopeRevision;
            var columns = pane.DetailsColumns.Select(c => c.Id == "preview" ? c with { Width = 88 } : c).ToArray();
            pane.ConfigureDetailsColumns(columns);
            foreach (var layout in Enum.GetValues<BrowserLayoutMode>())
            {
                pane.SetPresentation(layout);
                foreach (var level in BrowserThumbnailSizing.Levels.Concat(BrowserThumbnailSizing.Levels.Reverse()))
                {
                    pane.SetThumbnailSize(level);
                    window.UpdateLayout();
                    Dispatcher.UIThread.RunJobs();
                    window.UpdateLayout();
                    Assert.Equal(level, pane.ThumbnailSize);
                    Assert.Single(model.SelectedAssetKeys);
                    Assert.True(model.IsAssetSelected(selected));
                    Assert.Equal(columns, pane.DetailsColumns);
                    Assert.Equal(scope, model.ThumbnailScopeRevision);
                    if (layout == BrowserLayoutMode.Details)
                    {
                        var rows = pane.GetVisualDescendants().OfType<BrowserDetailsRow>().ToArray();
                        Assert.InRange(rows.Length, 1, assets.Length - 1);
                        Assert.All(rows, row => Assert.Equal(BrowserThumbnailSizing.Details(level).RowHeight, row.Height));
                    }
                    else
                    {
                        foreach (var mode in Enum.GetValues<BrowserCardMode>())
                        {
                            pane.SetCardMode(mode);
                            var cards = pane.GetVisualDescendants().OfType<BrowserGridCard>().ToArray();
                            Assert.NotEmpty(cards);
                            Assert.All(cards, card => Assert.Equal(BrowserCardLayout.Height(mode, card.Width), card.Height));
                        }
                    }
                }
            }
        }
        finally
        {
            window.Close();
            model.Suspend();
        }
    }
}
