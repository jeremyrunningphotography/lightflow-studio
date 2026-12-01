using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace LightflowStudio;

/// <summary>
/// Root-agnostic Browser location identity: the Media Root's stable Catalog identity plus the folder's path
/// relative to that root. <see cref="LastResolvedAbsolutePath"/> is retained only as fallback/diagnostic
/// information; restoration never treats it as authoritative.
/// </summary>
internal sealed record WorkspaceBrowserLocationState
{
    public Guid RootId { get; init; }
    public string RelativeFolder { get; init; } = "";
    public string? LastResolvedAbsolutePath { get; init; }

    /// <summary>
    /// #124 (superseded): recursive-scope configuration is now durable, user-authored Catalog data — see
    /// <see cref="BrowserRecursiveRoot"/> — not workspace/session state, since it must survive application
    /// restarts, navigating elsewhere, and Media Root remapping independent of whatever Browser folder
    /// happens to be open when Lightflow closes. This property is kept only so a document written by the
    /// short-lived earlier revision of this feature still deserializes without error; it is never written by
    /// <see cref="WorkspaceStateService.SetBrowserLocation"/> and never read to control effective recursive
    /// mode. Do not use it for anything new.
    /// </summary>
    public bool IncludeSubfolders { get; init; }
}

/// <summary>Desktop window bounds. <see cref="Width"/>/<see cref="Height"/>/<see cref="Left"/>/<see cref="Top"/> are always the restored (non-maximized, non-minimized) bounds.</summary>
internal sealed record WorkspaceWindowState
{
    public double Width { get; init; }
    public double Height { get; init; }
    public double Left { get; init; }
    public double Top { get; init; }
    public bool IsMaximized { get; init; }
}

/// <summary>
/// Persisted workspace splitter/panel dimensions. New properties can be added here for future panels
/// (Inspector width, Player filmstrip height, Compare divider position, ...) without any architectural change:
/// missing values simply deserialize to null and the corresponding UI keeps its built-in default.
/// </summary>
internal sealed record WorkspaceLayoutState
{
    public BrowserLayoutMode BrowserLayoutMode { get; init; }
    public IReadOnlyList<WorkspaceDetailsColumn>? BrowserDetailsColumns { get; init; }
    public int VisualIndexCount { get; init; } = 24;
    public bool PlayerFilmstripVisible { get; init; } = true;
    public double? BrowserLocationsPaneWidth { get; init; }
    public double? FullJobsListPaneWidth { get; init; }
    public double? RightPanelWidth { get; init; }
    public bool RightPanelOpen { get; init; }
    public string? RightPanelActiveSurface { get; init; }

    /// <summary>
    /// #125: the Browser's chosen thumbnail-size level, persisted as a plain index into
    /// <see cref="BrowserGridLayout.ThumbnailSizes"/> rather than the <see cref="BrowserThumbnailSize"/> enum
    /// itself or a raw pixel value — presentation/UI state only, never Catalog or Preview data. Null means
    /// "no preference saved yet"; the Browser falls back to <see cref="BrowserGridLayout.DefaultThumbnailSize"/>.
    /// </summary>
    public int? BrowserThumbnailSizeLevel { get; init; }

    /// <summary>#161: one global Browser presentation preference, stored beside Preview size.</summary>
    public int? BrowserViewMode { get; init; }
    public Guid? BrowserCollectionId { get; init; }
    public IReadOnlyList<Guid> BrowserExpandedCollectionSetIds { get; init; } = [];
    public bool? BrowserLocationsSectionExpanded { get; init; }
    public bool? BrowserCollectionsSectionExpanded { get; init; }
}

/// <summary>Versioned, tolerant root document for per-user/per-machine workspace UI state. Never Catalog or Preview data.</summary>
internal sealed record WorkspaceState
{
    public const int CurrentVersion = 2;

    // Mirrors MainWindow.xaml's BrowserNavigationColumn MinWidth/MaxWidth.
    public const double MinLocationsPaneWidth = 220;
    public const double MaxLocationsPaneWidth = 520;
    public const double MinFullJobsListPaneWidth = 340;
    public const double MaxFullJobsListPaneWidth = 720;
    public const double MinRightPanelWidth = 280;
    public const double MaxRightPanelWidth = 600;

    public int Version { get; init; } = CurrentVersion;
    public WorkspaceBrowserLocationState? Browser { get; init; }
    public WorkspaceWindowState? Window { get; init; }
    public WorkspaceLayoutState? Layout { get; init; }
    public WorkspaceContinuationState? Continuation { get; init; }

    public static WorkspaceState Empty { get; } = new();

    /// <summary>Coerces a freshly deserialized (possibly malformed or partially unusable) document into a safe document. Never throws.</summary>
    public static WorkspaceState Normalize(WorkspaceState? state)
    {
        if (state is null) return Empty;
        return new WorkspaceState
        {
            Version = CurrentVersion,
            Browser = NormalizeBrowser(state.Browser),
            Window = NormalizeWindow(state.Window),
            Layout = NormalizeLayout(state.Layout),
            Continuation = WorkspaceContinuationState.Normalize(state.Continuation)
        };
    }

    private static WorkspaceBrowserLocationState? NormalizeBrowser(WorkspaceBrowserLocationState? browser)
    {
        if (browser is null || browser.RootId == Guid.Empty) return null;
        try
        {
            var relative = string.IsNullOrEmpty(browser.RelativeFolder)
                ? ""
                : MediaPathSemantics.NormalizeRelativePath(browser.RelativeFolder);
            return browser with { RelativeFolder = relative };
        }
        catch (ArgumentException)
        {
            // A malformed relative folder invalidates only the Browser section, not the whole document.
            return null;
        }
    }

    private static WorkspaceWindowState? NormalizeWindow(WorkspaceWindowState? window) =>
        window is null ? null : window with
        {
            Width = double.IsFinite(window.Width) && window.Width > 0 ? window.Width : 0,
            Height = double.IsFinite(window.Height) && window.Height > 0 ? window.Height : 0,
            Left = double.IsFinite(window.Left) ? window.Left : double.MinValue,
            Top = double.IsFinite(window.Top) ? window.Top : double.MinValue
        };

    private static WorkspaceLayoutState? NormalizeLayout(WorkspaceLayoutState? layout)
    {
        if (layout is null) return null;
        var paneWidth = layout.BrowserLocationsPaneWidth is > 0 and var width && double.IsFinite(width)
            ? Math.Clamp(width, MinLocationsPaneWidth, MaxLocationsPaneWidth)
            : (double?)null;
        var fullJobsListPaneWidth = layout.FullJobsListPaneWidth is { } listWidth && double.IsFinite(listWidth)
            ? Math.Clamp(listWidth, MinFullJobsListPaneWidth, MaxFullJobsListPaneWidth)
            : (double?)null;
        var thumbnailSizeLevel = layout.BrowserThumbnailSizeLevel is { } level &&
            Enum.IsDefined((BrowserThumbnailSize)level) ? level : (int?)null;
        var browserViewMode = layout.BrowserViewMode is { } mode && Enum.IsDefined((BrowserViewMode)mode)
            ? mode : (int?)null;
        var collectionId = layout.BrowserCollectionId is { } id && id != Guid.Empty ? id : (Guid?)null;
        var expandedSets = (layout.BrowserExpandedCollectionSetIds ?? []).Where(id => id != Guid.Empty).Distinct().ToArray();
        return layout with { BrowserLayoutMode = Enum.IsDefined(layout.BrowserLayoutMode) ? layout.BrowserLayoutMode : BrowserLayoutMode.Grid,
            VisualIndexCount = VisualIndexSampling.NormalizeCount(layout.VisualIndexCount),
            BrowserDetailsColumns = BrowserDetails.Normalize(layout.BrowserDetailsColumns),
            RightPanelWidth = layout.RightPanelWidth is { } rightWidth && double.IsFinite(rightWidth)
                ? Math.Clamp(rightWidth, MinRightPanelWidth, MaxRightPanelWidth) : null,
            RightPanelActiveSurface = layout.RightPanelActiveSurface is "inspector" or "subclips" or "visual-index" or "jobs" ? layout.RightPanelActiveSurface : null,
            BrowserLocationsPaneWidth = paneWidth,
            FullJobsListPaneWidth = fullJobsListPaneWidth,
            BrowserThumbnailSizeLevel = thumbnailSizeLevel, BrowserViewMode = browserViewMode,
            BrowserCollectionId = collectionId, BrowserExpandedCollectionSetIds = expandedSets };
    }
}

/// <summary>Tolerant, atomic JSON persistence for <see cref="WorkspaceState"/>, matching the AppSettingsStore convention.</summary>
internal static class WorkspaceStateStore
{
    public static WorkspaceState Load(string path)
    {
        try
        {
            if (!File.Exists(path)) return WorkspaceState.Empty;
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return WorkspaceState.Empty;
            // Recover sections independently: malformed Player data must not discard a valid Browser.
            var continuation = ReadSection<WorkspaceContinuationState>(root, "Continuation");
            if (continuation is null && root.TryGetProperty("Continuation", out var saved) && saved.ValueKind == JsonValueKind.Object)
                continuation = new()
                {
                    Query = ReadSection<BrowserQuery>(saved, "Query") ?? BrowserQuery.Default,
                    Grid = ReadSection<WorkspaceGridState>(saved, "Grid") ?? new(),
                    ExpandedFolders = ReadSection<List<WorkspaceBrowserLocationState>>(saved, "ExpandedFolders") ?? [],
                    QueryLocked = ReadSection<bool?>(saved, "QueryLocked") == true,
                    TreeVerticalOffset = ReadSection<double?>(saved, "TreeVerticalOffset") ?? 0,
                    TreeHorizontalOffset = ReadSection<double?>(saved, "TreeHorizontalOffset") ?? 0,
                    Player = ReadSection<WorkspacePlayerState>(saved, "Player")
                };
            return WorkspaceState.Normalize(new()
            {
                Browser = ReadSection<WorkspaceBrowserLocationState>(root, "Browser"),
                Window = ReadSection<WorkspaceWindowState>(root, "Window"),
                Layout = ReadLayout(root),
                Continuation = continuation
            });
        }
        catch (JsonException)
        {
            return WorkspaceState.Empty;
        }
        catch (IOException)
        {
            return WorkspaceState.Empty;
        }
        catch (UnauthorizedAccessException)
        {
            return WorkspaceState.Empty;
        }
    }

    private static WorkspaceLayoutState? ReadLayout(JsonElement root)
    {
        if (!root.TryGetProperty("Layout", out var section) || section.ValueKind != JsonValueKind.Object)
            return null;
        var layout = JsonNode.Parse(section.GetRawText())!.AsObject();
        foreach (var key in new[] { nameof(WorkspaceLayoutState.BrowserThumbnailSizeLevel), nameof(WorkspaceLayoutState.BrowserViewMode) })
            if (layout[key] is { } value && (value is not JsonValue number || !number.TryGetValue<int>(out _)))
                layout.Remove(key);
        try { return layout.Deserialize<WorkspaceLayoutState>(); }
        catch (JsonException) { return null; }
    }

    private static T? ReadSection<T>(JsonElement root, string name)
    {
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty(name, out var section)) return default;
        try { return section.Deserialize<T>(); }
        catch (JsonException) { return default; }
    }

    public static void Save(string path, WorkspaceState state)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var temporaryPath = path + $".{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporaryPath,
                JsonSerializer.Serialize(WorkspaceState.Normalize(state), new JsonSerializerOptions { WriteIndented = true }));
            if (File.Exists(path)) File.Replace(temporaryPath, path, null);
            else File.Move(temporaryPath, path);
        }
        finally
        {
            try { File.Delete(temporaryPath); } catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) { }
        }
    }
}

/// <summary>
/// Reusable, WPF-independent workspace-state abstraction. Holds the current document in memory so callers can
/// update individual sections cheaply and often, while <see cref="Save"/> is only ever called explicitly at
/// deliberate lifecycle points (never implicitly on every mutation), keeping disk writes infrequent.
/// </summary>
internal sealed class WorkspaceStateService
{
    private readonly string _path;
    private WorkspaceState _current;

    public WorkspaceStateService(string path) : this(path, WorkspaceStateStore.Load(path)) { }

    internal WorkspaceStateService(string path, WorkspaceState initial)
    {
        _path = path;
        _current = WorkspaceState.Normalize(initial);
    }

    public WorkspaceState Current => _current;

    public void SetContinuation(WorkspaceContinuationState state) =>
        _current = _current with { Continuation = state };

    public void SetBrowserDetails(BrowserLayoutMode mode, IReadOnlyList<WorkspaceDetailsColumn> columns) =>
        _current = _current with { Layout = (_current.Layout ?? new()) with
        { BrowserLayoutMode = mode, BrowserDetailsColumns = columns } };

    public void SetBrowserLocation(Guid rootId, string relativeFolder, string? lastResolvedAbsolutePath) =>
        _current = _current with
        {
            Browser = new WorkspaceBrowserLocationState
            {
                RootId = rootId,
                RelativeFolder = relativeFolder,
                LastResolvedAbsolutePath = lastResolvedAbsolutePath
            }
        };

    public void SetWindow(WorkspaceWindowState window) => _current = _current with { Window = window };

    public void SetVisualIndexCount(int count) =>
        _current = _current with { Layout = (_current.Layout ?? new()) with { VisualIndexCount = VisualIndexSampling.NormalizeCount(count) } };

    public void SetPlayerFilmstripVisible(bool visible) =>
        _current = _current with { Layout = (_current.Layout ?? new WorkspaceLayoutState()) with { PlayerFilmstripVisible = visible } };

    // Both layout setters merge into the existing Layout section rather than replacing it outright — with
    // two independent properties now living there (#125 added BrowserThumbnailSizeLevel alongside #121's
    // BrowserLocationsPaneWidth), a wholesale replacement would silently drop whichever one was set most
    // recently, since SaveWorkspaceState calls both setters back-to-back at the same shutdown/debounce point.
    public void SetBrowserLocationsPaneWidth(double width) =>
        _current = _current with { Layout = (_current.Layout ?? new WorkspaceLayoutState()) with { BrowserLocationsPaneWidth = width } };

    public void SetRightPanel(double width, bool open, string activeSurface) =>
        _current = _current with { Layout = (_current.Layout ?? new WorkspaceLayoutState()) with
        { RightPanelWidth = width, RightPanelOpen = open, RightPanelActiveSurface = activeSurface } };

    public void SetFullJobsListPaneWidth(double width) =>
        _current = _current with { Layout = (_current.Layout ?? new WorkspaceLayoutState()) with { FullJobsListPaneWidth = width } };

    public void SetBrowserThumbnailSizeLevel(int level) =>
        _current = _current with { Layout = (_current.Layout ?? new WorkspaceLayoutState()) with { BrowserThumbnailSizeLevel = level } };

    public BrowserViewMode GetBrowserViewMode() => _current.Layout?.BrowserViewMode is { } mode &&
        Enum.IsDefined((BrowserViewMode)mode) ? (BrowserViewMode)mode : BrowserGridLayout.DefaultViewMode;

    public void SetBrowserViewMode(BrowserViewMode mode) =>
        _current = _current with { Layout = (_current.Layout ?? new WorkspaceLayoutState()) with { BrowserViewMode = (int)mode } };

    public void SetBrowserCollectionState(Guid? collectionId, IReadOnlySet<Guid> expandedSetIds) =>
        _current = _current with { Layout = (_current.Layout ?? new WorkspaceLayoutState()) with
        {
            BrowserCollectionId = collectionId,
            BrowserExpandedCollectionSetIds = expandedSetIds.Order().ToArray()
        } };

    public void SetBrowserScopeSectionState(bool locationsExpanded, bool collectionsExpanded) =>
        _current = _current with { Layout = (_current.Layout ?? new WorkspaceLayoutState()) with
        {
            BrowserLocationsSectionExpanded = locationsExpanded,
            BrowserCollectionsSectionExpanded = collectionsExpanded
        } };

    /// <summary>Writes the current in-memory document atomically. Never throws: a failed save must not disrupt shutdown or navigation.</summary>
    public void Save()
    {
        try { WorkspaceStateStore.Save(_path, _current); }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) { }
    }
}
