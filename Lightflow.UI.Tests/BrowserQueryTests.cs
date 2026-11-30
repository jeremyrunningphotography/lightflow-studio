using LightflowStudio;
using Xunit;

namespace Lightflow.UI.Tests;

public sealed partial class BrowserTests
{
    [Fact]
    public async Task QueryReconcilesVisibleSelectionAndPreservesLockAcrossFolderChanges()
    {
        var service = new FakeBrowser();
        var model = new BrowserViewModel(service);
        await model.OpenAsync(service.CatalogId);
        var load = model.NavigateAsync(model.Roots[0]);
        var a = Asset(service.RootId, "a.jpg");
        var b = Asset(service.RootId, "b.jpg");
        service.Folders[""].SetResult(new(service.RootId, "", false, MediaFolderEnumerationStatus.Succeeded, [], [b, a]));
        await load;
        Assert.Equal(new[] { a.AssetId, b.AssetId }, model.Assets.Select(asset => asset.AssetId));
        model.SelectAllGrid();

        model.SetQuery(new() { SearchText = " B.JPG " });
        Assert.Equal(b.AssetId, Assert.Single(model.Assets).AssetId);
        Assert.True(model.IsAssetSelected(b.AssetId));
        Assert.False(model.IsAssetSelected(a.AssetId));
        model.SetQuery(BrowserQuery.Default);
        Assert.Single(model.SelectedAssetKeys);

        model.SetQuery(new() { SearchText = "b" });
        model.SetQueryLock(true);
        var child = model.NavigateAsync(new(service.RootId, "child", "child"));
        service.Folders["child"].SetResult(new(service.RootId, "child", false, MediaFolderEnumerationStatus.Succeeded, [],
            [Asset(service.RootId, "child/c.jpg")]));
        await child;
        Assert.Empty(model.Assets);
        Assert.Equal(1, model.TotalAssets);
        Assert.Equal("b", model.Query.SearchText);

        model.SetQueryLock(false);
        var root = model.NavigateAsync(model.Roots[0]);
        service.Folders[""].SetResult(new(service.RootId, "", false, MediaFolderEnumerationStatus.Succeeded, [], [a, b]));
        await root;
        Assert.Empty(model.Query.SearchText);
        Assert.Empty(model.SelectedAssetKeys);
    }
}
