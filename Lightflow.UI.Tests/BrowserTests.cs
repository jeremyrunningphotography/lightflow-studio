using Avalonia;
using Avalonia.Headless;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Lightflow.Application;
using Lightflow.UI;
using LightflowStudio;
using Xunit;
namespace Lightflow.UI.Tests;

public sealed partial class BrowserTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExpectedCloudAvailabilityIsNotReportedAsIncompleteDiscovery(bool recursive)
    {
        var service=new FakeDiscovery();var model=new BrowserViewModel(service);await model.OpenAsync(service.CatalogId);
        var load=model.GoPathAsync("/task/cloud");var asset=Asset(service.RootId,"resident.jpg");
        service.Discoveries["/task/cloud"].SetResult(new(service.RootId,"cloud",recursive,MediaFolderEnumerationStatus.Succeeded,[],[asset],UnavailableSourceCount:2));
        await load;Assert.Single(model.Assets);Assert.DoesNotContain("Scan incomplete",model.Message);Assert.Contains("2 sources unavailable locally",model.Message);Assert.Contains("no automatic download",model.Message);
        var empty=model.GoPathAsync("/task/cloud-only");service.Discoveries["/task/cloud-only"].SetResult(new(service.RootId,"cloud-only",recursive,MediaFolderEnumerationStatus.Succeeded,[],[],UnavailableSourceCount:1));
        await empty;Assert.Empty(model.Assets);Assert.StartsWith("0 supported media shown",model.Message);Assert.DoesNotContain("Scan incomplete",model.Message);
    }

    [Fact]
    public async Task SourceRefusalShowsActionAndCompletesWithoutLosingNavigationIdentity()
    {
        var service=new FakeBrowser();var model=new BrowserViewModel(service);await model.OpenAsync(service.CatalogId);
        var node=model.Roots[0];var load=model.NavigateAsync(node);
        service.Folders[""].SetException(new IOException("Cloud-only media. Make it available locally in Finder, then retry; Lightflow will not download it."));
        await load;
        Assert.False(model.IsLoading);Assert.Equal(node.RootId,model.Location!.RootId);
        Assert.Contains("Finder",model.Message);Assert.Contains("will not download",model.Message);Assert.Contains("preserved",model.Message);
    }
    [Fact]
    public async Task FolderSwitchRejectsLateResultsAndRetiresOldSelection()
    {
        var service=new FakeBrowser();var model=new BrowserViewModel(service);await model.OpenAsync(service.CatalogId);
        var a=new BrowserFolderNode(service.RootId,"A","A");var b=new BrowserFolderNode(service.RootId,"B","B");
        var first=model.NavigateAsync(a);var second=model.NavigateAsync(b);
        var asset=Asset(service.RootId,"B/selected.png");service.Folders["B"].SetResult(new(service.RootId,"B",false,MediaFolderEnumerationStatus.Succeeded,[],[asset]));await second;
        service.Folders["A"].SetResult(new(service.RootId,"A",false,MediaFolderEnumerationStatus.Succeeded,[],[Asset(service.RootId,"old.png")]));await first;
        Assert.Equal("B",model.Location!.RelativeFolder);Assert.Equal(asset,Assert.Single(model.Assets));
        var selected=model.SelectAsync(asset.AssetId);Assert.Equal(asset.AssetId,model.SelectedAssetId);
        var third=model.NavigateAsync(a);service.Folders["A"].SetResult(new(service.RootId,"A",false,MediaFolderEnumerationStatus.Succeeded,[],[]));await third;
        service.Source.SetResult(true);await selected;Assert.Null(model.SelectedAssetId);Assert.DoesNotContain("Source available",model.SourceMessage);
    }
    [Fact]
    public async Task StableSingleSelectionAndAvailabilityDoNotMutateCatalogRecords()
    {
        var service=new FakeBrowser();var model=new BrowserViewModel(service);await model.OpenAsync(service.CatalogId);
        var load=model.NavigateAsync(model.Roots[0]);var a=Asset(service.RootId,"one.png");var b=Asset(service.RootId,"two.png");
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[a,b]));await load;
        service.Source.SetResult(false);await model.SelectAsync(b.AssetId);Assert.Equal(b.AssetId,model.SelectedAssetId);Assert.Equal(b,model.SelectedAsset);Assert.Contains("unavailable",model.SourceMessage);
        await model.SelectAsync(a.AssetId);Assert.Equal(a.AssetId,model.SelectedAssetId);Assert.Equal(2,model.Assets.Count);
        await model.SelectAsync(Guid.NewGuid());Assert.Null(model.SelectedAssetId);
        model.Suspend();Assert.Empty(model.Assets);Assert.False(model.IsAvailable);
    }
    [Fact]
    public async Task ReadinessLossRejectsPendingFolderAndRootExpansion()
    {
        var service=new FakeBrowser();var model=new BrowserViewModel(service);await model.OpenAsync(service.CatalogId);
        var navigate=model.NavigateAsync(model.Roots[0]);var expand=model.ExpandAsync(model.Roots[0]);model.Suspend();
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[Asset(service.RootId,"late.png")]));
        service.Expansion.SetResult(new(MediaFolderEnumerationStatus.Succeeded,"",[]));await Task.WhenAll(navigate,expand);
        Assert.Empty(model.Assets);Assert.Empty(model.Roots);Assert.False(model.IsAvailable);
    }
    [AvaloniaFact]
    public async Task RealBrowserListUsesSingleSelectionAndShowsEmptyState()
    {
        var service=new FakeBrowser();var model=new BrowserViewModel(service);await model.OpenAsync(service.CatalogId);
        var pane=new BrowserPane(model);var window=new Window {Content=pane,Width=1100,Height=700};window.Show();
        var list=pane.GetVisualDescendants().OfType<ListBox>().Single();Assert.Equal(SelectionMode.Single,list.SelectionMode);
        Assert.Contains("Choose a location",model.Message);window.Close();model.Suspend();
    }
    [Fact]
    public async Task RefreshRetainsFolderAndAssetButNewNavigationWins()
    {
        var service=new FakeBrowser(); var model=new BrowserViewModel(service);
        await model.OpenAsync(service.CatalogId);
        var load=model.NavigateAsync(model.Roots[0]); var asset=Asset(service.RootId,"kept.png");
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[asset])); await load;
        service.Source.SetResult(true); await model.SelectAsync(asset.AssetId);
        var epoch=model.Epoch; var refresh=model.RefreshAsync();
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[asset])); await refresh;
        Assert.Equal(epoch,model.Epoch); Assert.Equal(asset.AssetId,model.SelectedAssetId);
        var removed=model.RefreshAsync(); service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[])); await removed;
        Assert.Null(model.SelectedAssetId); Assert.NotNull(model.Location);
        var stale=model.RefreshAsync(); var old=service.Folders[""];
        var navigate=model.NavigateAsync(new(service.RootId,"Other","Other"));
        service.Folders["Other"].SetResult(new(service.RootId,"Other",false,MediaFolderEnumerationStatus.Succeeded,[],[])); await navigate;
        old.SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[asset])); await stale;
        Assert.Equal("Other",model.Location!.Name); Assert.Empty(model.Assets);
    }
    [Fact]
    public async Task UncatalogedNavigationNeverCallsCatalogFolderReaderAndMappedScopeUsesExistingIdentity()
    {
        var service=new FakeBrowser(); var provider=new FakeLocations(); var model=new BrowserViewModel(service,provider);
        await model.OpenAsync(service.CatalogId);
        Assert.Contains(model.Roots,node=>node.Name=="Home");
        await model.NavigateAsync(model.Roots.Single(node=>node.Name=="Home"));
        Assert.Contains("not cataloged",model.Message); Assert.Empty(service.Folders); Assert.Empty(model.Assets);
        var folders=await model.ExpandAsync(model.Location!); Assert.Single(folders);
        var load=model.NavigateAsync(folders[0]); var asset=Asset(service.RootId,"one.png");
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[asset])); await load;
        Assert.Equal(service.RootId,model.Location!.RootId); Assert.Equal(asset,Assert.Single(model.Assets));
        provider.Status=MediaFolderEnumerationStatus.AccessDenied;
        await model.NavigateAsync(new(Guid.Empty,"","Denied",AbsolutePath:"/denied"));
        Assert.Contains("permissions",model.Message); Assert.Empty(model.Assets);
    }
    [AvaloniaFact]
    public async Task LeafHasNoDisclosureAndRefreshRetainsExpandedBranch()
    {
        var service=new FakeBrowser(); var provider=new FakeLocations { Delayed=true }; var model=new BrowserViewModel(service,provider);
        await model.OpenAsync(service.CatalogId);
        var pane=new BrowserPane(model); var window=new Window {Content=pane,Width=1100,Height=700}; window.Show();
        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(()=>{},Avalonia.Threading.DispatcherPriority.Background);
        var expand=pane.GetVisualDescendants().OfType<Button>().Single(button=>Avalonia.Automation.AutomationProperties.GetName(button)=="Expand Home");
        Assert.True(expand.IsVisible);
        Assert.True(expand.Bounds.Width >= 32 && expand.Bounds.Height >= 32);
        expand.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        // Loading is asynchronous: qualify the completed leaf state, not a30ms timer race.
        var deadline=DateTime.UtcNow+TimeSpan.FromSeconds(5);
        while (true)
        {
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            var ready=pane.GetVisualDescendants().OfType<Button>().Where(button=>Avalonia.Automation.AutomationProperties.GetName(button)=="Expand Media").ToArray();
            if(ready.Length==2 && ready.All(leaf=>!leaf.IsVisible))break;
            Assert.True(DateTime.UtcNow<deadline,"Folder leaf loading did not complete within5seconds.");
            await Task.Delay(10);
        }
        var leaves=pane.GetVisualDescendants().OfType<Button>().Where(button=>Avalonia.Automation.AutomationProperties.GetName(button)=="Expand Media").ToArray();
        Assert.NotEmpty(leaves); Assert.All(leaves, leaf=>Assert.False(leaf.IsVisible));
        await model.RefreshAsync(); await Task.Delay(30); Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.Same(expand,pane.GetVisualDescendants().OfType<Button>().Single(button=>Avalonia.Automation.AutomationProperties.GetName(button)=="Collapse Home"));
        Assert.DoesNotContain(pane.GetVisualDescendants().OfType<TextBlock>(),text=>text.Text?.Contains("No subfolders")==true || text.Text?.Contains("Media Root")==true);
        window.Close(); model.Suspend();
    }
    [AvaloniaFact]
    public async Task PermissionSensitiveLocationsWaitForExplicitDemand()
    {
        var service=new FakeBrowser();var provider=new FakeLocations { ProtectedHome=true };
        var model=new BrowserViewModel(service,provider);await model.OpenAsync(service.CatalogId);
        var pane=new BrowserPane(model);var window=new Window { Content=pane,Width=1100,Height=700 };window.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.DoesNotContain(provider.Requests,request=>request.Path=="/task");
        var expand=pane.GetVisualDescendants().OfType<Button>().Single(button=>Avalonia.Automation.AutomationProperties.GetName(button)=="Expand Home");
        expand.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        Assert.Contains(provider.Requests,request=>request.Path=="/task" && request.UserInitiated);
        window.Close();model.Suspend();
    }
    [Fact]
    public async Task DiscoveryNavigationRejectsLateCommitAndExpansionNeverIngests()
    {
        var service = new FakeDiscovery(); var provider = new FakeLocations();
        var model = new BrowserViewModel(service, provider); await model.OpenAsync(service.CatalogId);
        await model.ExpandAsync(model.Roots.Single(node => node.Name == "Home"));
        Assert.Empty(service.Discoveries);
        var first = model.GoPathAsync("/task/one"); var second = model.GoPathAsync("/task/two");
        var selected = Asset(service.RootId, "two.jpg");
        service.Discoveries["/task/two"].SetResult(new(service.RootId,"two",false,MediaFolderEnumerationStatus.Succeeded,[],[selected]));
        await second;
        service.Discoveries["/task/one"].SetResult(new(service.RootId,"one",false,MediaFolderEnumerationStatus.Succeeded,[],[Asset(service.RootId,"stale.jpg")]));
        await first;
        Assert.Equal("/task/two", model.Location!.AbsolutePath); Assert.Equal(selected, Assert.Single(model.Assets));
        service.Source.SetResult(true); await model.SelectAsync(selected.AssetId);
        var refresh = model.RefreshAsync();
        service.Discoveries["/task/two"].SetResult(new(service.RootId,"two",false,MediaFolderEnumerationStatus.Succeeded,[],[selected]));
        await refresh; Assert.Equal(selected.AssetId, model.SelectedAssetId);
        var back = model.BackAsync(); service.Discoveries["/task/one"].SetResult(new(service.RootId,"one",false,MediaFolderEnumerationStatus.Succeeded,[],[])); await back;
        Assert.Equal("/task/one", model.Location!.AbsolutePath); Assert.True(model.CanGoForward);
        var forward = model.ForwardAsync(); service.Discoveries["/task/two"].SetResult(new(service.RootId,"two",false,MediaFolderEnumerationStatus.Succeeded,[],[selected])); await forward;
        Assert.Equal("/task/two",model.Location!.AbsolutePath);
    }
    [Fact]
    public async Task PartialScanDiagnosticsStayConciseAndNeverClaimCompleteReconciliation()
    {
        var service = new FakeDiscovery(); var model = new BrowserViewModel(service);
        await model.OpenAsync(service.CatalogId);
        var loading = model.GoPathAsync("/task/partial");
        var details = string.Join(" ", Enumerable.Range(0, 100).Select(i => $"internal-{i}: Filesystem links were skipped; Catalog refresh refused."));
        service.Discoveries["/task/partial"].SetResult(new(service.RootId, "partial", true,
            MediaFolderEnumerationStatus.Succeeded, [], [Asset(service.RootId, "safe.jpg")], details));
        await loading;
        Assert.StartsWith("Scan incomplete", model.Message);
        Assert.Contains("Catalog records are preserved", model.Message);
        Assert.DoesNotContain("internal-", model.Message);
        Assert.True(model.Message.Length < 200);
        Assert.Single(model.Assets);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task SuccessfulBrowseAndRefreshLeaveStatusQuiet(bool recursive, bool empty)
    {
        var service = new FakeDiscovery(); var model = new BrowserViewModel(service);
        await model.OpenAsync(service.CatalogId);
        var loading = model.GoPathAsync("/task/ordinary");
        Assert.True(model.IsLoading); Assert.False(string.IsNullOrWhiteSpace(model.Message));
        var content = new BrowserFolderSnapshot(service.RootId, "ordinary", recursive,
            MediaFolderEnumerationStatus.Succeeded, [], empty ? [] : [Asset(service.RootId, "photo.jpg")]);
        service.Discoveries["/task/ordinary"].SetResult(content);
        await loading;
        Assert.False(model.IsLoading); Assert.Empty(model.Message);
        var refresh = model.RefreshAsync();
        service.Discoveries["/task/ordinary"].SetResult(content);
        await refresh;
        Assert.Empty(model.Message);
    }

    [Fact]
    public async Task QuietSuccessDoesNotSuppressCancellationOrRefusal()
    {
        var service = new FakeDiscovery(); var model = new BrowserViewModel(service);
        await model.OpenAsync(service.CatalogId);
        var loading = model.GoPathAsync("/task/canceled");
        model.CancelNavigation(); await loading;
        Assert.Contains("Loading stopped", model.Message);
        var refused = model.GoPathAsync("/task/denied");
        service.Discoveries["/task/denied"].SetResult(new(service.RootId, "denied", false,
            MediaFolderEnumerationStatus.AccessDenied, [], []));
        await refused;
        Assert.Contains("permissions", model.Message);
        Assert.False(model.IsLoading);
    }

    [AvaloniaFact]
    public async Task SplittersResizeWithoutLosingSelectionAndPanelRestores()
    {
        var service=new FakeBrowser(); var model=new BrowserViewModel(service,new FakeLocations());
        await model.OpenAsync(service.CatalogId);
        var load=model.NavigateAsync(model.Roots.Single(n=>n.Name=="Media"));
        var asset=Asset(service.RootId,"one.png");
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[asset])); await load;
        service.Source.SetResult(true); await model.SelectAsync(asset.AssetId);
        var pane=new BrowserPane(model,new BrowserLayout(RightOpen:true)); var window=new Window { Content=pane,Width=1360,Height=720 }; window.Show();
        window.UpdateLayout();
        var splitters=pane.GetVisualDescendants().OfType<GridSplitter>().ToArray(); Assert.Equal(2,splitters.Length);
        var grid=(Grid)pane.Content!; var before=grid.ColumnDefinitions[0].ActualWidth;
        BrowserLayout? saved=null; pane.LayoutChanged+=value=>saved=value;
        splitters[0].Focus();
        splitters[0].RaiseEvent(new Avalonia.Input.KeyEventArgs { RoutedEvent=Avalonia.Input.InputElement.KeyDownEvent,Key=Avalonia.Input.Key.Right });
        window.UpdateLayout(); Assert.True(grid.ColumnDefinitions[0].ActualWidth>before);
        splitters[0].RaiseEvent(new Avalonia.Input.KeyEventArgs { RoutedEvent=Avalonia.Input.InputElement.KeyUpEvent,Key=Avalonia.Input.Key.Right });
        Assert.True(saved!.NavigationWidth>before);
        Assert.Equal(asset.AssetId,model.SelectedAssetId);
        var toggle=pane.RightPanelToggle;
        toggle.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent)); window.UpdateLayout();
        Assert.False(splitters[1].IsVisible); Assert.Equal(0,grid.ColumnDefinitions[4].ActualWidth); Assert.False(saved!.RightOpen);
        toggle.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent)); window.UpdateLayout();
        Assert.True(splitters[1].IsVisible); Assert.True(grid.ColumnDefinitions[4].ActualWidth>=200);
        window.Width=1120; window.Height=720; window.UpdateLayout();
        Assert.True(grid.ColumnDefinitions[0].ActualWidth>=180); Assert.True(grid.ColumnDefinitions[2].ActualWidth>=340);
        var address=pane.GetVisualDescendants().OfType<TextBox>().Single(box=>Avalonia.Automation.AutomationProperties.GetName(box)=="Current folder path"); Assert.True(address.Bounds.Width>=70);
        Assert.Equal(asset.AssetId,model.SelectedAssetId);
        window.Close(); model.Suspend();
        var restored=new BrowserPane(model,saved); Assert.Equal(saved.NavigationWidth,((Grid)restored.Content!).ColumnDefinitions[0].Width.Value,5);
    }

    [AvaloniaFact]
    public async Task ShellBrowserFillsWindowAndOptionalHeadlessRender()
    {
        var service=new FakeShellBrowser();var shell=new ShellViewModel(service,new FakeLocations());
        var window=new ShellWindow(shell); window.Show();
        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(()=>{},Avalonia.Threading.DispatcherPriority.Background);
        var model=shell.Browser!;
        var load=model.NavigateAsync(model.Roots.Single(n=>n.Name=="Media"));
        var assets=new[] { Asset(service.RootId,"Alpine sunrise.jpg"),Asset(service.RootId,"Forest trail.mov"),Asset(service.RootId,"Quiet morning.wav") };
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],assets)); await load;
        service.Source.SetResult(true); await model.SelectAsync(assets[0].AssetId);
        window.UpdateLayout(); var pane=window.Browser!;
        var address=pane.GetVisualDescendants().OfType<TextBox>().Single(box=>Avalonia.Automation.AutomationProperties.GetName(box)=="Current folder path");
        var list=pane.GetVisualDescendants().OfType<ListBox>().Single();
        Assert.True(list.Bounds.Height>pane.Bounds.Height-180);
        var subfolders = pane.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>().Single(button =>
            Avalonia.Automation.AutomationProperties.GetName(button) == "Include Subfolders");
        var grid = pane.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>().Single(button =>
            Avalonia.Automation.AutomationProperties.GetAutomationId(button) == "BrowserGridLayoutButton");
        var video = pane.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>().Single(button =>
            Avalonia.Automation.AutomationProperties.GetName(button) == "Toggle Video media type");
        var images = pane.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>().Single(button =>
            Avalonia.Automation.AutomationProperties.GetName(button) == "Toggle Images media type");
        var search = pane.GetVisualDescendants().OfType<TextBox>().Single(box =>
            Avalonia.Automation.AutomationProperties.GetName(box) == "Search media");
        Assert.InRange(Math.Abs(address.TranslatePoint(default,pane)!.Value.Y - subfolders.TranslatePoint(default,pane)!.Value.Y), 0, 4);
        Assert.Equal(grid.TranslatePoint(default,pane)!.Value.Y, video.TranslatePoint(default,pane)!.Value.Y, 0);
        Assert.True(video.TranslatePoint(default,pane)!.Value.X < search.TranslatePoint(default,pane)!.Value.X);
        Assert.Same(images.Parent, video.Parent);
        Assert.True(address.TranslatePoint(default,list)!.Value.Y<0);
        var before=pane.Bounds.Height;
        window.Height+=100;
        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(()=>{},Avalonia.Threading.DispatcherPriority.Background);
        window.UpdateLayout(); Assert.True(pane.Bounds.Height>before+90,$"Browser height {before} -> {pane.Bounds.Height}; window {window.Bounds}");
        Assert.Equal(assets[0].AssetId,model.SelectedAssetId);
        window.Height-=100;
        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(()=>{},Avalonia.Threading.DispatcherPriority.Background);
        window.UpdateLayout();
        Assert.Equal(1800,window.Width); Assert.Equal(1080,window.Height);
        var headerToggle=window.GetVisualDescendants().OfType<Button>().Single(b=>Avalonia.Automation.AutomationProperties.GetName(b)=="Toggle Right Panel");
        Assert.DoesNotContain(pane,headerToggle.GetVisualAncestors());
        Assert.DoesNotContain(pane.GetVisualDescendants(),control=>ReferenceEquals(control,pane.StatusView));
        Assert.Contains(window,pane.StatusView.GetVisualAncestors());
        var ready=window.GetVisualDescendants().OfType<TextBlock>().Single(t=>t.Text=="Ready");
        Assert.True(ready.TranslatePoint(default,window)!.Value.X < pane.StatusView.TranslatePoint(default,window)!.Value.X);
        Assert.Contains(pane.StatusView.GetVisualDescendants().OfType<TextBlock>(),t=>t.Text==$"{assets.Length} items · 1 selected");
        var slider=window.GetVisualDescendants().OfType<Slider>().Single(c =>
            Avalonia.Automation.AutomationProperties.GetAutomationId(c)=="BrowserThumbnailSizeSlider");
        Assert.Equal(BrowserLayoutMode.Grid, pane.Presentation);
        Assert.Equal(BrowserCardMode.Info, pane.CardMode);
        Assert.Equal((double)BrowserThumbnailSize.Large, slider.Value);
        var sizing=Assert.IsType<StackPanel>(slider.Parent);
        Assert.Collection(sizing.Children, c=>Assert.IsType<Border>(c), c=>Assert.IsType<Button>(c),
            c=>Assert.Same(slider,c), c=>Assert.IsType<Button>(c));
        foreach (var mode in Enum.GetValues<BrowserLayoutMode>().Reverse())
        {
            var control=pane.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>().Single(c =>
                Avalonia.Automation.AutomationProperties.GetAutomationId(c)==$"Browser{mode}LayoutButton");
            control.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            window.UpdateLayout();
            Assert.Equal(mode,pane.Presentation);
            Assert.Equal(BrowserThumbnailSize.Large, pane.ThumbnailSize);
            Assert.Equal(BrowserCardMode.Info, pane.CardMode);
            Assert.DoesNotContain(pane.GetVisualDescendants().OfType<TextBlock>(), t=>t.Classes.Contains("location-heading"));
            Assert.Equal(model.Location?.AbsolutePath ?? "",address.Text);
            Assert.Equal(model.Location?.AbsolutePath,ToolTip.GetTip(address));
            Assert.Equal("Current folder path",Avalonia.Automation.AutomationProperties.GetName(address));
            foreach (var level in BrowserThumbnailSizing.Levels)
            {
                slider.Value=(int)level;
                var label=level==BrowserThumbnailSize.ExtraLarge ? "Extra Large" : level.ToString();
                Assert.Equal(level,pane.ThumbnailSize);
                Assert.Equal($"Thumbnail size: {label}",ToolTip.GetTip(slider));
                Assert.Contains($"Current level: {label}",Avalonia.Automation.AutomationProperties.GetHelpText(slider));
            }
            slider.Value=(int)BrowserThumbnailSizing.Default;
        }
        window.UpdateLayout();
        if(Environment.GetEnvironmentVariable("LIGHTFLOW_UI_EVIDENCE") is { } evidence)
        {
            System.IO.Directory.CreateDirectory(evidence);
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            window.CaptureRenderedFrame()!.Save(System.IO.Path.Combine(evidence,"browser-default.png"));
            pane.ToggleRightPanel(); window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            window.CaptureRenderedFrame()!.Save(System.IO.Path.Combine(evidence,"browser-right-open.png"));
            window.Width=1120;window.Height=720;window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            window.CaptureRenderedFrame()!.Save(System.IO.Path.Combine(evidence,"browser-minimum.png"));
        }
        window.Close(); await shell.CloseAsync();
    }

    [AvaloniaFact]
    public async Task NarrowLayoutDoesNotSaveClampedPaneWidthsAndExpandingRestoresThem()
    {
        var model=new BrowserViewModel(new FakeBrowser());var preferred=new BrowserLayout(500,580,true);
        var pane=new BrowserPane(model,preferred); var window=new Window { Content=pane,Width=1600,Height=900 };window.Show();
        var saves=0;pane.LayoutChanged+=_=>saves++;
        window.UpdateLayout();var grid=(Grid)pane.Content!;
        Assert.Equal(500,grid.ColumnDefinitions[0].ActualWidth,2);Assert.Equal(580,grid.ColumnDefinitions[4].ActualWidth,2);
        window.Width=1120;
        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(()=>{},Avalonia.Threading.DispatcherPriority.Background);window.UpdateLayout();
        Assert.True(grid.ColumnDefinitions[0].ActualWidth+grid.ColumnDefinitions[2].ActualWidth+grid.ColumnDefinitions[4].ActualWidth+16<=1120.1);
        Assert.True(grid.ColumnDefinitions[2].ActualWidth>=340);Assert.Equal(0,saves);
        window.Width=1600;
        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(()=>{},Avalonia.Threading.DispatcherPriority.Background);window.UpdateLayout();
        Assert.Equal(500,grid.ColumnDefinitions[0].ActualWidth,2);Assert.Equal(580,grid.ColumnDefinitions[4].ActualWidth,2);Assert.Equal(0,saves);
        window.Close();model.Suspend();
    }

    [AvaloniaFact]
    public async Task UnifiedFooterPreservesLoadingCancelPartialAndPermissionFeedback()
    {
        var service=new FakeShellBrowser();var shell=new ShellViewModel(service,new FakeLocations());
        var window=new ShellWindow(shell);window.Show();
        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(()=>{},Avalonia.Threading.DispatcherPriority.Background);
        var browser=shell.Browser!;
        var loading=browser.NavigateAsync(browser.Roots.Single(n=>n.Name=="Media"));
        window.UpdateLayout();
        var cancel=window.GetVisualDescendants().OfType<Button>().Single(b=>Avalonia.Automation.AutomationProperties.GetName(b)=="Stop loading");
        Assert.True(cancel.IsVisible);Assert.Contains(cancel.GetVisualAncestors(),c=>Avalonia.Automation.AutomationProperties.GetAutomationId(c)=="ShellStatusRegion");
        cancel.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent)); await loading;
        Assert.Contains("Loading stopped",browser.Message);Assert.False(cancel.IsVisible);
        var partial=browser.NavigateAsync(browser.Roots.Single(n=>n.Name=="Media"));
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[],"private-native-diagnostic"));await partial;
        Assert.StartsWith("Scan incomplete",browser.Message);
        var texts=window.GetVisualDescendants().OfType<TextBlock>().Select(t=>t.Text).ToArray();
        Assert.Contains(browser.Message,texts);Assert.DoesNotContain(texts,t=>t?.Contains("private-native-diagnostic")==true);
        var denied=browser.NavigateAsync(browser.Roots.Single(n=>n.Name=="Media"));
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.AccessDenied,[],[]));await denied;
        Assert.Contains("permissions",browser.Message);
        Assert.Single(window.GetVisualDescendants(),c=>Avalonia.Automation.AutomationProperties.GetAutomationId(c)=="ShellStatusRegion");
        Assert.Contains(window.GetVisualDescendants().OfType<TextBlock>(),t=>t.Text=="Ready");
        Assert.DoesNotContain(window.GetVisualDescendants().OfType<Button>(),b=>b.Content?.ToString()=="Jobs");
        Assert.DoesNotContain(window.GetVisualDescendants().OfType<TextBlock>(),t=>t.Text=="/task");
        window.Close();await shell.CloseAsync();
    }

    [AvaloniaFact]
    public async Task FocusedAddressTracksNavigationButPreservesUncommittedDraftDuringSelection()
    {
        var service=new FakeBrowser();var model=new BrowserViewModel(service,new FakeLocations());
        await model.OpenAsync(service.CatalogId);
        var pane=new BrowserPane(model);var window=new Window {Content=pane,Width=1440,Height=900};window.Show();
        var address=pane.GetVisualDescendants().OfType<TextBox>().Single(box=>Avalonia.Automation.AutomationProperties.GetName(box)=="Current folder path");
        var first=model.GoPathAsync("/task/Media");
        var asset=Asset(service.RootId,"one.png");
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[asset]));await first;
        address.Focus();address.Text="/intentional-draft";
        service.Source.SetResult(true);await model.SelectAsync(asset.AssetId);
        Assert.Equal("/intentional-draft",address.Text);
        // Explicit navigation must publish its path even while the field retains focus.
        await model.GoPathAsync("/other");Assert.True(address.IsFocused);Assert.Equal("/other",address.Text);
        var back=model.BackAsync();
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[asset]));await back;
        Assert.Equal("/task/Media",address.Text);Assert.True(model.CanGoForward);
        address.Text="/draft";
        address.RaiseEvent(new Avalonia.Input.KeyEventArgs {RoutedEvent=Avalonia.Input.InputElement.KeyDownEvent,Key=Avalonia.Input.Key.Escape});
        Assert.Equal("/task/Media",address.Text);
        address.Text="   ";
        address.RaiseEvent(new Avalonia.Input.KeyEventArgs {RoutedEvent=Avalonia.Input.InputElement.KeyDownEvent,Key=Avalonia.Input.Key.Enter});
        Assert.Equal("/task/Media",model.Location!.AbsolutePath);
        window.Close();model.Suspend();
    }

    [AvaloniaFact]
    public async Task ShellShortcutHasExactModifiersAndClosingFocusedSplitterKeepsVisibleFocus()
    {
        var service=new FakeShellBrowser();var shell=new ShellViewModel(service,new FakeLocations());
        var window=new ShellWindow(shell);window.Show();
        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(()=>{},Avalonia.Threading.DispatcherPriority.Background);
        var pane=window.Browser!;var address=pane.GetVisualDescendants().OfType<TextBox>().Single(box=>Avalonia.Automation.AutomationProperties.GetName(box)=="Current folder path");
        var primary=OperatingSystem.IsMacOS() ? Avalonia.Input.KeyModifiers.Meta : Avalonia.Input.KeyModifiers.Control;
        void Key(Avalonia.Input.Key key,Avalonia.Input.KeyModifiers modifiers)=>
            address.RaiseEvent(new Avalonia.Input.KeyEventArgs {RoutedEvent=Avalonia.Input.InputElement.KeyDownEvent,Key=key,KeyModifiers=modifiers});
        address.Focus();Key(Avalonia.Input.Key.I,primary|Avalonia.Input.KeyModifiers.Shift);
        Assert.False(pane.RightPanelOpen);
        Key(Avalonia.Input.Key.I,primary);Assert.True(pane.RightPanelOpen);
        var splitter=pane.GetVisualDescendants().OfType<GridSplitter>().Single(s=>Avalonia.Automation.AutomationProperties.GetName(s)=="Resize Right Panel");
        splitter.Focus();splitter.RaiseEvent(new Avalonia.Input.KeyEventArgs {RoutedEvent=Avalonia.Input.InputElement.KeyDownEvent,Key=Avalonia.Input.Key.I,KeyModifiers=primary});
        Assert.False(pane.RightPanelOpen);Assert.True(pane.RightPanelToggle.IsFocused);
        Key(Avalonia.Input.Key.L,primary);Assert.True(address.IsFocused);
        Assert.Equal(address.Text?.Length??0,address.SelectionEnd-address.SelectionStart);
        // Option-arrow must remain local to the native address editor.
        var arrow=new Avalonia.Input.KeyEventArgs {RoutedEvent=Avalonia.Input.InputElement.KeyDownEvent,Key=Avalonia.Input.Key.Left,KeyModifiers=Avalonia.Input.KeyModifiers.Alt};
        address.RaiseEvent(arrow);Assert.False(pane.RightPanelOpen);
        var catalog=window.GetVisualDescendants().OfType<Button>().Single(b=>b.Content?.ToString()=="Catalog…");
        catalog.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        Assert.False(address.IsEffectivelyVisible);
        catalog.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        Assert.True(address.IsFocused);
        window.Close();await shell.CloseAsync();
    }

    [AvaloniaFact]
    public async Task ToolbarNavigationReplacesDraftIncludingSameLocationRefresh()
    {
        var service=new FakeBrowser();var model=new BrowserViewModel(service,new FakeLocations());await model.OpenAsync(service.CatalogId);
        var pane=new BrowserPane(model);var window=new Window {Content=pane,Width=1440,Height=900};window.Show();
        var address=pane.GetVisualDescendants().OfType<TextBox>().Single(box=>Avalonia.Automation.AutomationProperties.GetName(box)=="Current folder path");
        Button ButtonNamed(string name)=>pane.GetVisualDescendants().OfType<Button>().Single(b=>Avalonia.Automation.AutomationProperties.GetName(b)==name);
        void Click(string name)=>ButtonNamed(name).RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        await model.GoPathAsync("/first");await model.GoPathAsync("/second/child");
        address.Focus();address.Text="/draft";Click("Back");Assert.Equal("/first",address.Text);
        address.Text="/draft";Click("Forward");Assert.Equal("/second/child",address.Text);
        address.Text="/draft";Click("Up one folder");Assert.Equal("/second",address.Text);
        address.Text="/draft";Click("Refresh current folder");Assert.Equal("/second",address.Text);
        address.Text="/third";Click("Open folder path");Assert.Equal("/third",model.Location!.AbsolutePath);
        Assert.Equal("/third",address.Text);Assert.False(model.CanGoForward);
        window.Close();model.Suspend();
    }

    [AvaloniaFact]
    public async Task NativeControlKeyboardTraversalAndSelectionRemainSeparate()
    {
        var service=new FakeBrowser();var model=new BrowserViewModel(service,new FakeLocations());await model.OpenAsync(service.CatalogId);
        var load=model.GoPathAsync("/task/Media");var a=Asset(service.RootId,"a.png");var b=Asset(service.RootId,"b.png");
        service.Folders[""].SetResult(new(service.RootId,"",false,MediaFolderEnumerationStatus.Succeeded,[],[a,b]));await load;service.Source.SetResult(true);
        var pane=new BrowserPane(model,new BrowserLayout(RightOpen:true));var window=new Window {Content=pane,Width=1440,Height=900};LightflowTheme.Apply(window);window.Show();window.UpdateLayout();
        var address=pane.GetVisualDescendants().OfType<TextBox>().Single(box=>Avalonia.Automation.AutomationProperties.GetName(box)=="Current folder path");
        var go=pane.GetVisualDescendants().OfType<Button>().Single(c=>Avalonia.Automation.AutomationProperties.GetName(c)=="Open folder path");
        void Press(Avalonia.Input.Key key,Avalonia.Input.RawInputModifiers modifiers=0) {window.KeyPress(key,modifiers);window.KeyRelease(key,modifiers);}
        address.Focus(Avalonia.Input.NavigationMethod.Tab);Press(Avalonia.Input.Key.Tab);Assert.True(go.IsFocused);
        Press(Avalonia.Input.Key.Tab,Avalonia.Input.RawInputModifiers.Shift);Assert.True(address.IsFocused);
        var list=pane.GetVisualDescendants().OfType<ListBox>().Single();
        list.SelectedIndex=0;window.UpdateLayout();
        var first=list.GetVisualDescendants().OfType<ListBoxItem>().First();
        Assert.True(first.Focus());Assert.Equal(a.AssetId,model.SelectedAssetId);
        Press(Avalonia.Input.Key.Down);Assert.Equal(b.AssetId,model.SelectedAssetId);
        address.Focus();Assert.Equal(b.AssetId,model.SelectedAssetId);
        Assert.Contains(pane.GetVisualDescendants().OfType<TextBlock>(),t=>t.Text?.StartsWith("b.png\n")==true);
        window.Close();model.Suspend();
    }

    private sealed class FakeShellBrowser : FakeBrowser, IShellCatalogSession, IBrowserDiscoverySession
    {
        public Task<BrowserFolderSnapshot> DiscoverBrowserFolderAsync(string? path,Guid rootId,string folder,CancellationToken token=default)=>ReadBrowserFolderAsync(rootId,folder,token);
        public Task SetBrowserRecursiveAsync(Guid rootId,string folder,bool enabled,CancellationToken token=default)=>Task.CompletedTask;
        public string DataRoot=>"/task";
        public Task<ShellCatalogSnapshot> StartAsync()=>Task.FromResult(new ShellCatalogSnapshot(StorageStartupStatus.Ready,Directory:"/task/Catalog",CatalogId:CatalogId));
        public Task<ShellCatalogSnapshot> OpenAsync(string directory)=>StartAsync();
        public Task<ShellCatalogSnapshot> CreateAsync(string directory)=>StartAsync();
        public Task<ShellCatalogSnapshot> VerifyAsync()=>StartAsync();
        public ValueTask DisposeAsync()=>ValueTask.CompletedTask;
    }

    private sealed class FakeDiscovery : FakeBrowser, IBrowserDiscoverySession
    {
        public Dictionary<string,TaskCompletionSource<BrowserFolderSnapshot>> Discoveries = [];
        public Task<BrowserFolderSnapshot> DiscoverBrowserFolderAsync(string? path, Guid rootId, string folder, CancellationToken token = default)
        {
            var pending = new TaskCompletionSource<BrowserFolderSnapshot>(); Discoveries[path!] = pending; return pending.Task;
        }
        public Task SetBrowserRecursiveAsync(Guid rootId, string folder, bool enabled, CancellationToken token = default) => Task.CompletedTask;
    }
    private sealed class FakeLocations : IBrowserLocationProvider
    {
        public bool Delayed, ProtectedHome;
        public List<(string Path,bool UserInitiated)> Requests = [];
        public MediaFolderEnumerationStatus Status=MediaFolderEnumerationStatus.Succeeded;
        public Task<IReadOnlyList<BrowserFileLocation>> GetLocationsAsync(CancellationToken token)=>Task.FromResult<IReadOnlyList<BrowserFileLocation>>([new("/task","Home",CanPrefetch:!ProtectedHome)]);
        public async Task<BrowserLocationListing> GetFoldersAsync(string path,CancellationToken token,bool userInitiated=false)
        {
            Requests.Add((path,userInitiated));
            if (Delayed) await Task.Delay(1,token);
            return new(Status,path=="/task" ? [new("/task/Media","Media")] : []);
        }
    }
    private static MediaAsset Asset(Guid root,string path)=>new(Guid.NewGuid(),root,path,path.ToUpperInvariant(),"image",68,DateTime.UtcNow.Ticks,null,MediaAssetSourceStatus.Available,DateTimeOffset.UtcNow,DateTimeOffset.UtcNow,null);
    private class FakeBrowser : IBrowserFolderSession
    {
        public Guid CatalogId=Guid.NewGuid(),RootId=Guid.NewGuid();
        public Dictionary<string,TaskCompletionSource<BrowserFolderSnapshot>> Folders=[];
        public TaskCompletionSource<bool> Source=new();public TaskCompletionSource<MediaFolderEnumerationResult> Expansion=new();
        public Task<BrowserCatalogSnapshot> ReadBrowserCatalogAsync(Guid? rootId=null,string folder="",bool recursive=false,CancellationToken cancellationToken=default)=>Task.FromResult(new BrowserCatalogSnapshot(CatalogId,[new(RootId,"Media","/task/Media",MediaRootAvailability.Online)],[]));
        public Task<BrowserFolderSnapshot> ReadBrowserFolderAsync(Guid rootId,string folder,CancellationToken token=default) {var pending=new TaskCompletionSource<BrowserFolderSnapshot>();Folders[folder]=pending;return pending.Task;}
        public Task<bool> IsBrowserSourceAvailableAsync(Guid rootId,Guid assetId,CancellationToken token=default)=>Source.Task;
        public Task<MediaFolderEnumerationResult> ReadBrowserFoldersAsync(Guid rootId,string folder,CancellationToken token=default)=>Expansion.Task;
    }
}
