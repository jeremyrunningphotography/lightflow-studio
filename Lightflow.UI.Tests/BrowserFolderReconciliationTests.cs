using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Lightflow.Application;
using Lightflow.UI;
using LightflowStudio;
using Xunit;

namespace Lightflow.UI.Tests;

public sealed partial class BrowserTests
{
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RestoredScopeReconcilesImmediateChildrenWithoutDiscovery(bool network)
    {
        var session = new CachedBrowser { Recursive = true };
        session.Known[""] = [Asset(session.RootId, "cached.jpg")];
        var locations = new ChildLocations(network);
        var model = new BrowserViewModel(session, locations)
        {
            RestoreLocation = new(session.CatalogId, session.RootId, "", "/task/Media")
        };
        await model.OpenAsync(session.CatalogId);
        try
        {
            Assert.True(model.IsProvisional);
            Assert.Single(model.Assets);
            Assert.True(model.Recursive);
            Assert.True(model.CanChangeRecursive);
            Assert.Equal(BrowserChildFolderState.Present, model.ChildFolders);
            locations.Listing = new(MediaFolderEnumerationStatus.Succeeded, []);
            await Reconcile();
            Assert.Equal(BrowserChildFolderState.Empty, model.ChildFolders);
            Assert.True(model.CanChangeRecursive);
            locations.Listing = new(MediaFolderEnumerationStatus.FolderUnavailable, []);
            await Reconcile();
            Assert.Equal(BrowserChildFolderState.Unavailable, model.ChildFolders);
            Assert.False(model.CanChangeRecursive);
            locations.Listing = ChildLocations.WithChild;
            await Reconcile();
            Assert.Equal(BrowserChildFolderState.Present, model.ChildFolders);
            Assert.True(model.CanChangeRecursive);
            Assert.Empty(session.Folders);
            Assert.Equal(0, session.Demands);
            Assert.Equal(network ? 0 : 1, locations.WatchCount);
        }
        finally { model.Suspend(); }

        async Task Reconcile()
        {
            if (network)
            {
                await model.ReconcileUnwatchedFolderAsync();
                return;
            }
            var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            model.PropertyChanged += OnChange;
            try
            {
                locations.RaiseHint();
                await pending.Task.WaitAsync(TimeSpan.FromSeconds(4));
            }
            finally { model.PropertyChanged -= OnChange; }
            void OnChange(object? sender, System.ComponentModel.PropertyChangedEventArgs args) => pending.TrySetResult();
        }
    }

    [AvaloniaFact]
    public async Task OldChildListingCannotPublishAfterCatalogSuspends()
    {
        var session = new CachedBrowser();
        var locations = new ChildLocations(network: true);
        var model = new BrowserViewModel(session, locations)
        {
            RestoreLocation = new(session.CatalogId, session.RootId, "", "/task/Media")
        };
        await model.OpenAsync(session.CatalogId);
        locations.Pending = new();
        var update = model.ReconcileUnwatchedFolderAsync();
        model.Suspend();
        locations.Pending.SetResult(ChildLocations.WithChild);
        await update;
        Assert.Equal(BrowserChildFolderState.Unknown, model.ChildFolders);
        Assert.Null(model.Location);
        Assert.False(model.CanChangeRecursive);
    }

    [AvaloniaFact]
    public async Task MediaGroupBorderStaysNeutralWhileKeyboardFocusBelongsToSegment()
    {
        var session = new CachedBrowser();
        var model = new BrowserViewModel(session);
        await model.OpenAsync(session.CatalogId);
        var navigation = model.NavigateAsync(model.Roots[0]);
        session.Folders[""].SetResult(new(session.RootId, "", false, MediaFolderEnumerationStatus.Succeeded, [], []));
        await navigation;
        var pane = new BrowserPane(model);
        var window = new Window { Content = pane, Width = 1440, Height = 800 };
        LightflowTheme.Apply(window);
        window.Show();
        try
        {
            var border = pane.GetVisualDescendants().OfType<Border>().Single(b => b.Classes.Contains("browser-media-types"));
            var segment = border.GetVisualDescendants().OfType<ToggleButton>().First(b => b.Content?.ToString() == "Images");
            var neutral = border.BorderBrush;
            Assert.True(segment.Focus(NavigationMethod.Pointer));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(neutral, border.BorderBrush);
            window.FocusManager!.ClearFocus();
            Assert.True(segment.Focus(NavigationMethod.Tab));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(neutral, border.BorderBrush);
            Assert.True(segment.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "Indicator").IsVisible);
            model.SetQuery(new() { Filters = [BrowserFilterPredicate.ForMediaType(MediaTypeCategory.StillImage)] });
            Assert.True(segment.IsChecked);
            Assert.Equal(neutral, border.BorderBrush);
        }
        finally { window.Close(); model.Suspend(); }
    }

    private sealed class ChildLocations(bool network) : IBrowserLocationProvider, IBrowserChildFolderHints
    {
        public static BrowserLocationListing WithChild { get; } =
            new(MediaFolderEnumerationStatus.Succeeded, [new("/task/Media/child", "child")]);
        public BrowserLocationListing Listing { get; set; } = WithChild;
        public TaskCompletionSource<BrowserLocationListing>? Pending { get; set; }
        public int WatchCount { get; private set; }
        private readonly Hints _hints = new();

        public Task<IReadOnlyList<BrowserFileLocation>> GetLocationsAsync(CancellationToken token) =>
            Task.FromResult<IReadOnlyList<BrowserFileLocation>>([new("/task/Media", "Media",
                Section: network ? BrowserLocationSection.Network : BrowserLocationSection.Devices)]);
        public Task<BrowserLocationListing> GetFoldersAsync(string path, CancellationToken token, bool userInitiated = false) =>
            Pending?.Task ?? Task.FromResult(Listing);
        public IBrowserLocationChangeSource WatchChildFolders(string path) { WatchCount++; return _hints; }
        public void RaiseHint() => _hints.Raise();
        private sealed class Hints : IBrowserLocationChangeSource
        {
            public event Action? Changed;
            public void Raise() => Changed?.Invoke();
            public void Dispose() { }
        }
    }
}
