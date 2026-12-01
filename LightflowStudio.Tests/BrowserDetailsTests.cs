using Lightflow.Domain;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using LightflowStudio;
using Xunit;
using Xunit.Abstractions;

namespace LightflowStudio.Tests;

public sealed class BrowserDetailsTests
{
    [Fact]
    public void Columns_RejectUnknownAndDuplicateIdsRecoverWidthsAndKeepOneVisible()
    {
        var saved = BrowserDetails.Columns.Select(c => new WorkspaceDetailsColumn
            { Id = c.Id, Visible = false, Width = c.Id == "name" ? double.NaN : -1 }).ToList();
        saved.Insert(0, new() { Id = "future-column", Width = 200, Visible = true });
        saved.Add(new() { Id = "name", Width = 999, Visible = true });
        var restored = BrowserDetails.Normalize(saved);
        Assert.Equal(BrowserDetails.Columns.Count, restored.Count);
        Assert.Equal("name", Assert.Single(restored, c => c.Visible).Id);
        Assert.All(restored, c => Assert.InRange(c.Width, 40, 1200));
        Assert.Equal(240, restored.Single(c => c.Id == "name").Width);
    }

    [Theory]
    [InlineData(68, null, 112, false)]
    [InlineData(112, null, 112, false)]
    [InlineData(78, null, 78, true)]
    [InlineData(112, true, 112, true)]
    [InlineData(68, true, 68, true)]
    public void PreviewWidth_NormalizesLegacyAndExplicitModes(
        double savedWidth, bool? savedManual, double expectedWidth, bool expectedManual)
    {
        var columns = BrowserDetails.Normalize([
            new() { Id = "preview", Width = savedWidth, Visible = true, PreviewWidthIsManual = savedManual }
        ]);
        Assert.Equal(expectedWidth, columns[0].Width);
        Assert.Equal(expectedManual, columns[0].PreviewWidthIsManual);
        Assert.Equal(columns, BrowserDetails.Normalize(columns));
    }

    [Fact]
    public void LiveResort_RetainsStableShiftAnchorAndSelectedPreviewObjects()
    {
        var model = new BrowserGridModel();
        model.Populate(Entries(3));
        var tiles = model.Tiles.ToArray();
        model.SetQuery(new() { SortMode = BrowserSortMode.Rating });
        model.SelectSingle(1);
        var anchor = model.SelectionAnchorAssetId;
        tiles[1].ThumbnailPath = "cached-preview.jpg";
        tiles[1].SetClassification(new(tiles[1].AssetId!.Value, 5, AssetFlag.Picked, AssetColorLabel.Red, ["Test"]));
        model.ReapplyQuery();
        Assert.Equal(anchor, model.SelectionAnchorAssetId);
        Assert.Same(tiles[1], model.Tiles[0]);
        Assert.Equal("cached-preview.jpg", model.Tiles[0].ThumbnailPath);
        model.SelectRange(1);
        Assert.Equal(2, model.SelectedKeys.Count);
    }

    [Fact]
    public void NewSortModes_UseStableNameAndKeyTiesIncludingUnknownValues()
    {
        var tiles = Entries(5).Select((entry, index) => new BrowserGridTile(entry, index)).ToArray();
        foreach (var tile in tiles.Take(3))
        {
            tile.ApplyMetadata(new(null, 5, null, null, null, 1920, 1080, 24));
            tile.SetClassification(new(tile.AssetId!.Value, 3, AssetFlag.Picked, null, []));
        }
        foreach (var mode in new[] { BrowserSortMode.Rating, BrowserSortMode.Flag, BrowserSortMode.Dimensions, BrowserSortMode.FrameRate })
        foreach (var descending in new[] { false, true })
        {
            var query = new BrowserQuery { SortMode = mode, SortDescending = descending };
            var ordered = WindowsBrowserQuery.Apply(tiles, query);
            Assert.Equal(ordered, WindowsBrowserQuery.Apply(tiles.Reverse().ToArray(), query));
            Assert.Equal(tiles.Skip(3), ordered.Skip(3));
        }
    }

    [Fact]
    public void LayoutRoundTrip_NormalizesUnknownColumnsAndRetainsQueryAndSharedSelection()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            var columns = BrowserDetails.Normalize([
                new() { Id = "rating", Width = 134, Visible = true },
                new() { Id = "future", Width = 55, Visible = true },
                new() { Id = "name", Width = 330, Visible = false },
                new() { Id = "rating", Width = 42, Visible = false }]);
            var asset = Guid.NewGuid();
            var service = new WorkspaceStateService(path);
            service.SetBrowserViewMode(BrowserViewMode.Hybrid);
            service.SetBrowserDetails(BrowserLayoutMode.Details, columns);
            service.SetContinuation(new() { Query = new() { SortMode = BrowserSortMode.FrameRate, SortDescending = true },
                Grid = new() { SelectedAssetIds = [asset], AnchorAssetId = asset, TopAssetId = asset, HorizontalOffset = 128 } });
            service.Save();
            var restored = WorkspaceStateStore.Load(path);
            Assert.Equal(BrowserLayoutMode.Details, restored.Layout!.BrowserLayoutMode);
            Assert.Equal(BrowserViewMode.Hybrid, new WorkspaceStateService(path).GetBrowserViewMode());
            Assert.Equal(columns, restored.Layout.BrowserDetailsColumns);
            Assert.Equal("rating", columns[0].Id);
            Assert.Equal(134, columns[0].Width);
            Assert.False(columns.Single(c => c.Id == "name").Visible);
            Assert.DoesNotContain(columns, c => c.Id == "future");
            Assert.Equal(BrowserSortMode.FrameRate, restored.Continuation!.Query.SortMode);
            Assert.Equal(asset, restored.Continuation.Grid.AnchorAssetId);
            Assert.Equal(128, restored.Continuation.Grid.HorizontalOffset);
        }
        finally { File.Delete(path); }
    }

    [Theory]
    [InlineData((int)BrowserSortMode.Rating)]
    [InlineData((int)BrowserSortMode.Flag)]
    [InlineData((int)BrowserSortMode.FrameRate)]
    [InlineData((int)BrowserSortMode.Dimensions)]
    public void SharedSort_MissingLastBothDirectionsAndSelectionSurvives(int sortValue)
    {
        var sort = (BrowserSortMode)sortValue;
        var model = new BrowserGridModel();
        model.Populate(Entries(3));
        var tiles = model.Tiles.ToArray();
        tiles[1].SetClassification(new(tiles[1].AssetId!.Value, 1, AssetFlag.Rejected, null, []));
        tiles[2].SetClassification(new(tiles[2].AssetId!.Value, 5, AssetFlag.Picked, null, []));
        tiles[1].ApplyMetadata(new(null, 3, null, null, null, 640, 480, 24));
        tiles[2].ApplyMetadata(new(null, 6, null, null, null, 1920, 1080, 60));
        model.SelectSingle(1);
        var anchor = model.SelectionAnchorAssetId;
        model.SetQuery(BrowserDetails.Sort(model.Query, sort));
        Assert.Same(tiles[1], model.Tiles[0]);
        Assert.Same(tiles[0], model.Tiles[^1]);
        model.SetQuery(BrowserDetails.Sort(model.Query, sort));
        Assert.Same(tiles[2], model.Tiles[0]);
        Assert.Same(tiles[0], model.Tiles[^1]);
        Assert.Contains(anchor!.Value, model.SelectedAssetIdsInBrowserOrder);
    }

    [Fact]
    public void CellProjection_UnknownIsEmptyAndLivePublicationUsesSameTile()
    {
        var tile = new BrowserGridTile(Entries(1)[0], 0);
        Assert.Equal("", BrowserDetails.Text(tile, "frame-rate"));
        Assert.Equal("", BrowserDetails.Text(tile, "dimensions"));
        Assert.Equal("", BrowserDetails.Text(tile, "subclips"));
        var revision = tile.DetailsRevision;
        tile.ApplyMetadata(new(null, 5, "Sony", "A7", "Lens", 1920, 1080, 59.94));
        Assert.True(tile.DetailsRevision > revision);
        Assert.Equal("1920 × 1080", BrowserDetails.Text(tile, "dimensions"));
        Assert.Equal("59.94 fps", BrowserDetails.Text(tile, "frame-rate"));
        tile.SetClassification(new(tile.AssetId!.Value, 4, AssetFlag.Picked, null, ["Travel"]));
        Assert.Equal("★★★★", BrowserDetails.Text(tile, "rating"));
        Assert.Equal("Travel", BrowserDetails.Text(tile, "keywords"));
    }

    internal static MediaFolderEntry[] Entries(int count)
    {
        var root = Guid.NewGuid();
        return Enumerable.Range(0, count).Select(i => new MediaFolderEntry(root, $"clip{i:D5}.mp4", $"CLIP{i:D5}.MP4",
            $"clip{i:D5}.mp4", false, new(MediaTypeCategory.Video), 1234, DateTimeOffset.UtcNow, AssetId: Guid.NewGuid())).ToArray();
    }
}

[Collection("STA dispatcher tests")]
public sealed class BrowserDetailsWpfTests(ITestOutputHelper output)
{
    [Fact]
    public async Task ActualRows_VirtualizeTenThousandAssetsAndShareSortSelectionPreviewAndColumnState()
    {
        await StaDispatcher.RunAsync(async () =>
        {
            TestWpfApplication.EnsureLoaded();
            var directory = Path.Combine(Path.GetTempPath(), "lightflow-details-" + Guid.NewGuid().ToString("N"));
            var startup = await LightflowStorageCoordinator.StartAsync(directory);
            var storage = startup.Coordinator!;
            storage.SaveSettings(storage.Settings with { BackupCatalogOnClose = false });
            var window = new MainWindow(storage, startup.Status, startup.Diagnostic)
            { Left = -32000, Top = -32000, ShowInTaskbar = false, Width = 1440, Height = 900, WindowStartupLocation = WindowStartupLocation.Manual };
            try
            {
                window.Show();
                Assert.True(await window.StartupCompletion.WaitAsync(TimeSpan.FromSeconds(30)));
                var model = (BrowserGridModel)typeof(MainWindow).GetField("_browserGrid", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
                var entries = BrowserDetailsTests.Entries(10000);
                model.Populate(entries);
                typeof(MainWindow).GetField("_lastLoadedBrowserState", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(window,
                    new BrowserFolderState(new(entries[0].RootId, "Fixture", directory, ""), BrowserFolderStatus.Ready,
                        entries, null, false, false, false));
                window.BrowserEmptyState.Visibility = Visibility.Collapsed;
                model.SelectSingle(4);
                model.ToggleCtrl(7);
                var selection = model.SelectedAssetIdsInBrowserOrder.ToArray();
                var anchor = model.SelectionAnchorAssetId;
                var first = model.Tiles[0];
                var query = model.Query;
                var watch = Stopwatch.StartNew();
                Assert.True(window.BrowserInfoViewButton.IsChecked);
                Assert.Equal((double)BrowserThumbnailSize.Large, window.BrowserThumbnailSizeSlider.Value);
                Assert.Equal(224d, (double)window.Resources["BrowserTileWidth"]);
                Assert.True(window.BrowserPreviewViewButton.IsEnabled);
                Assert.True(window.BrowserInfoViewButton.IsEnabled);
                Assert.True(window.BrowserHybridViewButton.IsEnabled);
                window.BrowserHybridViewButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                Assert.True(window.BrowserHybridViewButton.IsChecked);
                window.ApplyBrowserLayout(BrowserLayoutMode.Details, true);
                Assert.False(window.BrowserPreviewViewButton.IsEnabled);
                Assert.False(window.BrowserInfoViewButton.IsEnabled);
                Assert.False(window.BrowserHybridViewButton.IsEnabled);
                // Even a direct routed command cannot change the remembered Grid card mode.
                window.BrowserPreviewViewButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                Assert.True(window.BrowserHybridViewButton.IsChecked);
                await Pump();
                output.WriteLine($"Grid → Details, 10,000 assets: {watch.Elapsed.TotalMilliseconds:F1} ms");
                var preview = window.BrowserDetailsColumns[0];
                Assert.Equal(134d, preview.Width);
                await AssertPreviewGeometry(120, 68, 78);
                (int GridWidth, int Width, int Height, int RowHeight)[] geometry =
                    [(120, 72, 40, 50), (168, 98, 54, 64), (224, 120, 68, 78),
                     (288, 144, 82, 92), (384, 168, 96, 106), (512, 192, 110, 120)];
                foreach (var level in new[] { 0, 1, 2, 3, 4, 5, 0 })
                {
                    window.BrowserThumbnailSizeSlider.Value = level;
                    var size = geometry[level];
                    Assert.Equal(size.GridWidth, (double)window.Resources["BrowserTileWidth"]);
                    Assert.Equal(size.Width + 14, preview.Width);
                    await AssertPreviewGeometry(size.Width, size.Height, size.RowHeight);
                }
                window.BrowserThumbnailSizeIncreaseButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                await Pump();
                Assert.Equal(1, window.BrowserThumbnailSizeSlider.Value);

                preview.Width = 40;
                window.BrowserThumbnailSizeSlider.Value = 5;
                Assert.Equal(40, preview.Width);
                await AssertPreviewGeometry(26, 110, 120);
                preview.Width = 112;
                window.BrowserDetailsColumns.Move(0, 1);
                window.BrowserThumbnailSizeSlider.Value = 0;
                Assert.Equal(112, preview.Width);
                window.BrowserDetailsColumns.Move(1, 0);
                window.BrowserThumbnailSizeSlider.Value = 1;
                await Pump();

                async Task AssertPreviewGeometry(int width, int height, int rowHeight)
                {
                    await Pump();
                    var row = Children(window.BrowserGridRows).OfType<GridViewRowPresenter>().First();
                    var box = (FrameworkElement)VisualTreeHelper.GetParent(
                        Children(row).OfType<OrientedPreviewImage>().Single());
                    Assert.Equal(width, box.ActualWidth);
                    Assert.Equal(height, box.ActualHeight);
                    Assert.Equal(rowHeight, ((FrameworkElement)VisualTreeHelper.GetParent(row)).ActualHeight);
                    var x = box.TransformToAncestor(row).Transform(new Point()).X;
                    Assert.InRange(Math.Abs(x - (preview.Width - width) / 2), 0, 1);
                }

                // Native WPF drag state, rendered with the shipping dark header style and real data rows.
                var nativeHeaderType = typeof(GridViewHeaderRowPresenter);
                var nativeFlags = BindingFlags.Instance | BindingFlags.NonPublic;
                var firstHeader = (GridViewColumnHeader)window.BrowserDetailsColumns[0].Header;
                nativeHeaderType.GetMethod("PrepareHeaderDrag", nativeFlags)!.Invoke(window.BrowserDetailsHeaders,
                    [firstHeader, new Point(10, 10), new Point(10, 10), false]);
                nativeHeaderType.GetField("_currentPos", nativeFlags)!.SetValue(window.BrowserDetailsHeaders, new Point(20, 10));
                nativeHeaderType.GetMethod("StartHeaderDrag", nativeFlags)!.Invoke(window.BrowserDetailsHeaders, null);
                try
                {
                    nativeHeaderType.GetField("_desColumnIndex", nativeFlags)!.SetValue(window.BrowserDetailsHeaders, 2);
                    var separator = Children(window.BrowserDetailsHeaders).OfType<Separator>().Single();
                    separator.Visibility = Visibility.Visible;
                    window.BrowserDetailsHeaders.UpdateFeedback(new Point(80, 10));
                    window.BrowserDetailsHeaders.InvalidateMeasure();
                    await Pump();
                    var bitmap = new System.Windows.Media.Imaging.RenderTargetBitmap((int)window.ActualWidth,
                        (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                    bitmap.Render(window);
                    using var file = File.Create(Path.Combine(AppContext.BaseDirectory, "lf042-dark-details.png"));
                    var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
                    encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap)); encoder.Save(file);
                    window.BrowserDetailsHeaders.CancelFeedback();
                    Assert.Equal(0, separator.Opacity);
                }
                finally { nativeHeaderType.GetMethod("FinishHeaderDrag", nativeFlags)!.Invoke(window.BrowserDetailsHeaders, [true]); }
                Assert.Same(query, model.Query);
                Assert.Equal(selection, model.SelectedAssetIdsInBrowserOrder);
                Assert.Equal(anchor, model.SelectionAnchorAssetId);
                Assert.Same(first, model.Tiles[0]);
                var realized = Children(window.BrowserGridRows).OfType<GridViewRowPresenter>().Count();
                output.WriteLine($"Realized Details rows: {realized}");
                Assert.InRange(realized, 1, 100);
                Assert.All(model.Rows, row => Assert.Single(row.Tiles));
                var rowPresenter = Children(window.BrowserGridRows).OfType<GridViewRowPresenter>().First();
                var visibleTile = (BrowserGridTile)rowPresenter.Content;
                visibleTile.ApplyMetadata(new(null, 10, null, null, null, 1920, 1080, 24));
                await Pump();
                Assert.Contains(Children(rowPresenter).OfType<TextBlock>(), text => text.Text == "1920 × 1080");
                var columnMenu = window.BrowserDetailsHeaders.ContextMenu;
                columnMenu.RaiseEvent(new RoutedEventArgs(ContextMenu.OpenedEvent));
                var flagChoice = columnMenu.Items.OfType<MenuItem>().Single(item => Equals(item.Header, "Flag"));
                flagChoice.ApplyTemplate();
                var checkmark = (System.Windows.Shapes.Path)flagChoice.Template.FindName("CheckedIndicator", flagChoice);
                Assert.Equal(Visibility.Visible, checkmark.Visibility);
                flagChoice.IsChecked = false;
                Assert.Equal(Visibility.Collapsed, checkmark.Visibility);
                flagChoice.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                Assert.DoesNotContain(window.BrowserDetailsColumns, c => Equals(((GridViewColumnHeader)c.Header).Tag, "flag"));
                flagChoice.IsChecked = true;
                Assert.Equal(Visibility.Visible, checkmark.Visibility);
                flagChoice.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                Assert.Equal(10, window.BrowserDetailsColumns.Count);
                var name = window.BrowserDetailsColumns.Single(c => Equals(((GridViewColumnHeader)c.Header).Tag, "name"));
                // Reproduce the reported narrow-column case: rows must not center in unused viewport space.
                name.Width = 40;
                await Pump();
                AssertColumnOrigins();
                Assert.Equal(64, ((FrameworkElement)VisualTreeHelper.GetParent(rowPresenter)).ActualHeight);
                var paddingHeader = Children(window.BrowserDetailsHeaders).OfType<GridViewColumnHeader>()
                    .Single(h => h.Role == GridViewColumnHeaderRole.Padding);
                Assert.Same(window.FindResource("BrowserDetailsHeaderStyle"), paddingHeader.Style);
                name.Width = 310;
                await Pump();
                AssertColumnOrigins();
                window.BrowserDetailsColumns.Move(1, 3);
                ((GridViewColumnHeader)name.Header).RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                Assert.True(model.Query.SortDescending);
                Assert.Equal((int)BrowserSortMode.Name, window.BrowserSortCombo.SelectedIndex);
                Assert.Null(model.SelectionAnchorAssetId); // Existing explicit-query semantics.
                model.ToggleCtrl(model.Tiles.First(t => t.AssetId == selection[0]).Index);
                model.ToggleCtrl(model.Tiles.First(t => t.AssetId == selection[0]).Index);
                anchor = model.SelectionAnchorAssetId;
                await Pump();
                var viewer = Children(window.BrowserGridRows).OfType<ScrollViewer>().First();
                viewer.ScrollToVerticalOffset(150000);
                await Pump();
                Assert.InRange(Children(window.BrowserGridRows).OfType<GridViewRowPresenter>().Count(), 1, 100);
                watch.Restart();
                window.ApplyBrowserLayout(BrowserLayoutMode.Grid, true);
                await Pump();
                output.WriteLine($"Details → Grid, 10,000 assets: {watch.Elapsed.TotalMilliseconds:F1} ms");
                Assert.True(window.BrowserPreviewViewButton.IsEnabled);
                Assert.True(window.BrowserInfoViewButton.IsEnabled);
                Assert.True(window.BrowserHybridViewButton.IsEnabled);
                Assert.True(window.BrowserHybridViewButton.IsChecked);
                Assert.All(model.Tiles, tile => Assert.Equal(BrowserViewMode.Hybrid, tile.ViewMode));
                Assert.True(model.Query.SortDescending);
                Assert.Equal(selection.Order(), model.SelectedAssetIdsInBrowserOrder.Order());
                Assert.Equal(anchor, model.SelectionAnchorAssetId);
                Assert.True(window.BrowserPreviewViewButton.IsEnabled);
                Assert.True(window.BrowserInfoViewButton.IsEnabled);
                Assert.True(window.BrowserHybridViewButton.IsEnabled);
                window.BrowserHybridViewButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                Assert.True(window.BrowserHybridViewButton.IsChecked);
                window.ApplyBrowserLayout(BrowserLayoutMode.Details, true);
                Assert.False(window.BrowserPreviewViewButton.IsEnabled);
                Assert.False(window.BrowserInfoViewButton.IsEnabled);
                Assert.False(window.BrowserHybridViewButton.IsEnabled);
                // Even a direct routed command cannot change the remembered Grid card mode.
                window.BrowserPreviewViewButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                Assert.True(window.BrowserHybridViewButton.IsChecked);
                await Pump();
                Assert.Equal(310, name.Width);
                Assert.Same(name, window.BrowserDetailsColumns[3]);
                var state = (WorkspaceStateService)typeof(MainWindow).GetField("_workspaceState", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
                Assert.Equal("name", state.Current.Layout!.BrowserDetailsColumns!.Where(c => c.Visible).ElementAt(3).Id);
                Assert.Equal(BrowserLayoutMode.Details, state.Current.Layout.BrowserLayoutMode);
                var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                var capture = typeof(MainWindow).GetMethod("CaptureWorkspaceGrid", flags)!;
                viewer.ScrollToVerticalOffset(6400);
                viewer.ScrollToHorizontalOffset(100);
                await Pump();
                var savedViewport = (WorkspaceGridState)capture.Invoke(window, null)!;
                viewer.ScrollToTop();
                await Pump();
                typeof(MainWindow).GetMethod("RestoreBrowserContentOffset", flags)!.Invoke(window, [savedViewport]);
                await Pump();
                var restoredViewport = (WorkspaceGridState)capture.Invoke(window, null)!;
                Assert.Equal(savedViewport.TopAssetId, restoredViewport.TopAssetId);
                Assert.InRange(Math.Abs(savedViewport.VerticalOffset - restoredViewport.VerticalOffset), 0, 1);
                Assert.InRange(Math.Abs(savedViewport.HorizontalOffset - restoredViewport.HorizontalOffset), 0, 1);

                // A newer user gesture owns the viewport before queued presentation restoration can run.
                window.ApplyBrowserLayout(BrowserLayoutMode.Grid, true);
                typeof(MainWindow).GetMethod("WorkspaceUserInteraction", flags)!.Invoke(window, null);
                viewer.ScrollToTop();
                await Pump();
                Assert.Equal(0, viewer.VerticalOffset);
                window.ApplyBrowserLayout(BrowserLayoutMode.Details, false);
                await Pump();
                model.SelectSingle(2);
                var keyboardEvent = new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice,
                    PresentationSource.FromVisual(window), 0, System.Windows.Input.Key.Down)
                    { RoutedEvent = System.Windows.Input.Keyboard.KeyDownEvent };
                window.BrowserGridRows.RaiseEvent(keyboardEvent);
                Assert.True(model.Tiles[3].IsSelected);
                Assert.Equal(model.Tiles[3].AssetId, ((WorkspaceGridState)capture.Invoke(window, null)!).CurrentAssetId);

                void AssertColumnOrigins()
                {
                    var presenter = Children(window.BrowserGridRows).OfType<GridViewRowPresenter>().First();
                    var header = (GridViewColumnHeader)window.BrowserDetailsColumns[0].Header;
                    var rowX = presenter.TransformToAncestor(window.BrowserGridHost).Transform(new Point()).X;
                    var headerX = header.TransformToAncestor(window.BrowserGridHost).Transform(new Point()).X;
                    Assert.InRange(Math.Abs(rowX - headerX), 0, 1);
                }
            }
            finally
            {
                window.Close();
                await storage.DisposeAsync();
                try { Directory.Delete(directory, true); } catch (IOException) { }
            }
        });
    }

    private static async Task Pump() { await Dispatcher.Yield(DispatcherPriority.ApplicationIdle); await Task.Delay(30); }
    private static IEnumerable<DependencyObject> Children(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            yield return child;
            foreach (var descendant in Children(child)) yield return descendant;
        }
    }
}
