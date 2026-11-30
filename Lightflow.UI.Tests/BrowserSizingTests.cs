using Avalonia;
using Avalonia.Controls;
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
        Assert.Equal((98, 54, 64), geometry[1]);
        Assert.All(geometry, size => Assert.InRange(size.Height, 1, size.RowHeight - 1));
        foreach (var (before, after) in geometry.Zip(geometry.Skip(1)))
        {
            Assert.True(before.Width < after.Width && before.Height < after.Height && before.RowHeight < after.RowHeight);
        }
    }

    [Fact]
    public void ThumbnailPreferenceRoundTripsAndInvalidValueKeepsOtherPreferences()
    {
        var root = Path.Combine(Path.GetTempPath(), "lf056-layout-" + Guid.NewGuid().ToString("N"));
        try
        {
            Assert.Equal(BrowserThumbnailSize.Medium, BrowserLayoutStore.Load(root).ThumbnailSize);
            foreach (var level in BrowserThumbnailSizing.Levels)
            {
                var expected = new BrowserLayout(Presentation: BrowserLayoutMode.Details, CardMode: BrowserCardMode.Info, ThumbnailSize: level);
                BrowserLayoutStore.Save(root, expected);
                Assert.Equal(expected, BrowserLayoutStore.Load(root));
            }
            File.WriteAllText(Path.Combine(root, "browser-layout.json"), """{"ThumbnailSize":999,"Presentation":1,"RightOpen":true}""");
            var recovered = BrowserLayoutStore.Load(root);
            Assert.Equal(BrowserThumbnailSize.Medium, recovered.ThumbnailSize);
            Assert.Equal(BrowserLayoutMode.Details, recovered.Presentation);
            Assert.True(recovered.RightOpen);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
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
