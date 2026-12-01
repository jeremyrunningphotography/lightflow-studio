using Lightflow.Desktop.MacOS;
using Lightflow.UI;
using LightflowStudio;
using System.Text.Json.Nodes;
using Xunit;

namespace Lightflow.UI.Tests;

public sealed class BrowserLayoutStoreTests
{
    [Fact]
    public void MissingDimensionsUseDefaultsWithoutDiscardingOtherSavedPreferences()
    {
        var root = Path.Combine(Path.GetTempPath(), "lf060-layout-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "browser-layout.json"),
                """{"Window":{"Width":1320,"Height":-1,"X":80,"Y":100,"Scale":2},"Zoomed":true}""");
            var loaded = BrowserLayoutStore.Load(root);
            Assert.Equal(465, loaded.NavigationWidth);
            Assert.Equal(new ShellWindowGeometry(1320, 1080, 80, 100, 2), loaded.Window);
            Assert.True(loaded.Zoomed);
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void MalformedQueryDoesNotDiscardTheRestOfTheProfile()
    {
        var root = Path.Combine(Path.GetTempPath(), "lf058-layout-" + Guid.NewGuid().ToString("N"));
        try
        {
            var bookmark = new BrowserLocationBookmark(Guid.NewGuid(), Guid.NewGuid(), "folder", "/fixture/folder");
            var query = new BrowserQuery { SearchText = "some asset", SortMode = BrowserSortMode.FileSize };
            BrowserLayoutStore.Save(root, new BrowserLayout(310, 390, true, LastLocation: bookmark)
            {
                QueryContinuation = new(1, bookmark, query, true)
            });
            var loaded = BrowserLayoutStore.Load(root);
            Assert.Equal(query.SearchText, loaded.QueryContinuation?.Query.SearchText);
            Assert.True(loaded.QueryContinuation?.Locked);
            var file = Path.Combine(root, "browser-layout.json");
            var doc = JsonNode.Parse(File.ReadAllText(file))!.AsObject();
            doc["QueryContinuation"] = "invalid";
            File.WriteAllText(file, doc.ToJsonString());
            loaded = BrowserLayoutStore.Load(root);
            Assert.Equal(bookmark, loaded.LastLocation);
            Assert.True(loaded.RightOpen);
            Assert.Equal(310, loaded.NavigationWidth);
            Assert.Null(loaded.QueryContinuation);
            Assert.NotNull(loaded.QueryRecovery);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public void RestartRestoresProportionsAndHiddenPanelAndBadPreferencesCannotBlockStartup()
    {
        var root=Path.Combine(Path.GetTempPath(),"lf028-layout-"+Guid.NewGuid().ToString("N"));
        try
        {
            Assert.Equal(new BrowserLayout(),BrowserLayoutStore.Load(root));
            var expected=new BrowserLayout(310,390,true,new ShellWindowGeometry(1500,950,80,100,2),Zoomed:true);
            BrowserLayoutStore.Save(root,expected);
            Assert.Equal(expected,BrowserLayoutStore.Load(root));
            Assert.Single(Directory.GetFiles(root));
            File.WriteAllText(Path.Combine(root,"browser-layout.json"),"{invalid");
            Assert.Equal(new BrowserLayout(),BrowserLayoutStore.Load(root));
            File.WriteAllText(Path.Combine(root,"browser-layout.json"),"{\"Navigation\":-4}");
            Assert.Equal(new BrowserLayout(),BrowserLayoutStore.Load(root));
            File.WriteAllText(Path.Combine(root,"browser-layout.json"),"{\"Navigation\":0.3,\"Assets\":0.5,\"Right\":0.2,\"RightOpen\":true}");
            var migrated=BrowserLayoutStore.Load(root);
            Assert.Equal(370.8,migrated.NavigationWidth,3); Assert.Equal(247.2,migrated.RightWidth,3); Assert.True(migrated.RightOpen);
        }
        finally { if(Directory.Exists(root)) Directory.Delete(root,true); }
    }
}
