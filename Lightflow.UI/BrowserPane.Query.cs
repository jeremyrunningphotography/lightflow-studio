using System.Diagnostics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.Media;
using LightflowStudio;

namespace Lightflow.UI;

public sealed partial class BrowserPane
{
    private readonly TextBox _search = new() { Watermark = "Search assets…" };
    private readonly DispatcherTimer _searchDelay = new() { Interval = TimeSpan.FromMilliseconds(200) };
    private readonly ToggleButton _allTypes = new() { Content = "All" };
    private readonly ToggleButton _queryLock = new() { Width = 34, Height = 32, Classes = { "browser-query-lock" } };
    private readonly Dictionary<BrowserFilterPredicate, ToggleButton> _typeButtons = [];
    private readonly WrapPanel _queryChips = new();
    private readonly StackPanel _filterContent = new() { Spacing = 3, Margin = new Thickness(11, 8) };
    private readonly Button _queryDirection = new() { Width = 32, Classes = { "browser-sort-direction" } };
    private readonly ComboBox _querySort = new() { MinWidth = 132, Classes = { "browser-sort-field" } };
    private readonly Button _filterButton = LightflowTheme.Button("Filter");
    private readonly Popup _filterPopup = new();
    private WrapPanel? _queryToolbar;
    private BrowserQuery? _shownQuery;
    private long _shownQueryEditorRevision = -1;
    private bool _syncQuery;
    private bool _explicitSort;
    private long _searchInputTimestamp;
    private static readonly (BrowserSortMode Mode, string Label)[] SortChoices =
    [
        (BrowserSortMode.Name, "Name"), (BrowserSortMode.ModifiedDate, "Modified date"),
        (BrowserSortMode.MediaType, "Media type"), (BrowserSortMode.FileSize, "File size"),
        (BrowserSortMode.Duration, "Duration"), (BrowserSortMode.Rating, "Rating"),
        (BrowserSortMode.Flag, "Flag"), (BrowserSortMode.Dimensions, "Dimensions")
    ];
    private Control CreateQueryToolbar()
    {
        _queryToolbar = new WrapPanel();
        _queryChips.Margin = new Thickness(5,3,0,0);
        _search.Classes.Add("browser-search");
        var magnifier = QueryGlyph("M8,8 L11,11 M9.5,5.25 A4.25,4.25 0 1 1 1,5.25 A4.25,4.25 0 1 1 9.5,5.25", 12);
        magnifier.Margin = new Thickness(10,0,0,0);
        magnifier.Classes.Add("browser-search-magnifier");
        magnifier.HorizontalAlignment = HorizontalAlignment.Left;
        var search = new Grid { Width = 188, Children = { _search, magnifier } };
        AutomationProperties.SetName(_search, "Search media");
        _search.TextChanged += (_, _) =>
        {
            if (_syncQuery) return;
            _searchInputTimestamp = ThumbnailPerformance.Source.HasListeners() ? Stopwatch.GetTimestamp() : 0;
            _searchDelay.Stop();
            _searchDelay.Start();
        };
        _searchDelay.Tick += (_, _) => CommitSearch();
        _search.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Enter || e.KeyModifiers != KeyModifiers.None || e.Handled) return;
            CommitSearch();
            e.Handled = true;
        };
        _allTypes.Click += (_, _) => SetToolbarQuery(_model.Query.WithoutField(BrowserFilterField.MediaType), "facet");
        var modes = CreateLayoutControls();
        Add(QueryChrome(modes), 6);
        var types = new StackPanel { Orientation = Orientation.Horizontal };
        AddSegment(_allTypes, true);
        foreach (var category in BrowserQueryEngine.PresentableCategories)
        {
            var predicate = BrowserFilterPredicate.ForMediaType(category);
            var button = new ToggleButton { Content = predicate.Label };
            AutomationProperties.SetName(button, $"Toggle {predicate.Label} media type");
            button.Click += (_, _) => SelectPredicate(predicate, button.IsChecked == true);
            _typeButtons.Add(predicate, button);
            AddSegment(button, category != MediaTypeCategory.Video);
        }
        var mediaChrome = QueryChrome(types);
        mediaChrome.Classes.Add("browser-media-types");
        Add(mediaChrome, 10);
        var searchGroup = QueryChrome(search);
        Add(searchGroup, 10);
        _filterButton.MinWidth = 82;
        _filterButton.Height = 34;
        _filterButton.Classes.Add("browser-filter-trigger");
        _filterButton.Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6,
            Children = { new TextBlock { Text = "Filter", VerticalAlignment = VerticalAlignment.Center }, QueryChevron(false, 8) } };
        AutomationProperties.SetName(_filterButton, "Filter");
        var scroll = new ScrollViewer { Content = _filterContent,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _filterPopup.Placement = PlacementMode.BottomEdgeAlignedRight;
        _filterPopup.PlacementTarget = _filterButton;
        _filterPopup.ShouldUseOverlayLayer = true;
        _filterPopup.IsLightDismissEnabled = true;
        _filterPopup.VerticalOffset = 4;
        _filterPopup.Child = new Border { Classes = { "browser-filter-popup" }, Child = scroll };
        var openingWithKeyboard = false;
        _filterButton.KeyDown += (_, e) => openingWithKeyboard = e.Key is Key.Enter or Key.Space;
        _filterButton.PointerPressed += (_, _) => openingWithKeyboard = false;
        _filterButton.Click += (_, _) =>
        {
            if (_filterPopup.IsOpen) { _filterPopup.Close(); return; }
            BuildFilterContent();
            var available = TopLevel.GetTopLevel(this)?.ClientSize ?? new Size(360, 740);
            scroll.MaxHeight = Math.Min(618, Math.Max(200, available.Height - 180));
            scroll.Width = Math.Min(358, Math.Max(220, available.Width - 32));
            scroll.Offset = default;
            _filterPopup.Open();
            if (openingWithKeyboard)
                _filterContent.Children.SelectMany(control => control is Panel panel ? panel.Children : [control])
                    .FirstOrDefault(control => control.Focusable && control.IsEffectivelyEnabled)?.Focus();
            openingWithKeyboard = false;
        };
        _filterPopup.Opened += (_, _) => LightflowTheme.State(_filterButton, "open", true);
        _filterPopup.Closed += (_, _) => LightflowTheme.State(_filterButton, "open", false);
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key != Key.Escape || !_filterPopup.IsOpen) return;
            _filterPopup.Close();
            _filterButton.Focus();
            e.Handled = true;
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        Add(_filterButton, 10);
        _querySort.ItemsSource = SortChoices.Select(choice => BrowserDropdownItem(choice.Label)).ToArray();
        AutomationProperties.SetName(_querySort, "Sort by");
        _querySort.SelectionChanged += (_, _) =>
        {
            if (!_syncQuery && _querySort.SelectedIndex >= 0)
                ApplyExplicitSort(_model.Query with { SortMode = SortChoices[_querySort.SelectedIndex].Mode });
        };
        _queryDirection.Click += (_, _) => ApplyExplicitSort(_model.Query with { SortDescending = !_model.Query.SortDescending });
        var sortLabel = Text("Sort", "muted");
        sortLabel.Margin = new Thickness(10,0,6,0);
        sortLabel.VerticalAlignment = VerticalAlignment.Center;
        sortLabel.FontSize = 11;
        var sort = new Grid { ColumnDefinitions = new("Auto,Auto,32"), Children = { sortLabel } };
        Grid.SetColumn(_querySort, 1);
        Grid.SetColumn(_queryDirection, 2);
        sort.Children.Add(_querySort);
        sort.Children.Add(_queryDirection);
        Add(QueryChrome(sort), 0);
        _queryLock.Click += (_, _) => { _model.SetQueryLock(_queryLock.IsChecked == true); UpdateQueryLock(); };
        var band = new Grid { ColumnDefinitions = new("*,Auto") };
        band.Children.Add(_queryToolbar);
        Grid.SetColumn(_queryLock,1);
        _queryLock.Margin = new Thickness(8,0,0,0);
        _queryLock.VerticalAlignment = VerticalAlignment.Top;
        band.Children.Add(_queryLock);
        band.Children.Add(_filterPopup);
        _queryToolbar.SizeChanged += (_, e) =>
        {
            var compact = e.NewSize.Width < 430;
            search.Width = compact ? 116 : 188;
            searchGroup.Margin = new Thickness(0,0,compact ? 6 : 10,2);
            _filterButton.MinWidth = compact ? 76 : 82;
            _filterButton.Margin = new Thickness(0,0,compact ? 6 : 10,2);
            _querySort.MinWidth = compact ? 96 : 132;
        };
        UpdateQueryLock();
        DetachedFromVisualTree += (_, _) => _searchDelay.Stop();
        return new StackPanel { Children = { new Border { Classes = { "browser-band" }, Child = band }, _queryChips } };

        void Add(Control control, double gap)
        {
            control.Margin = new Thickness(0,0,gap,2);
            _queryToolbar.Children.Add(control);
        }
        void AddSegment(ToggleButton toggle, bool separator)
        {
            toggle.Classes.Add("browser-segment");
            toggle.BorderThickness = separator ? new Thickness(0,0,1,0) : new Thickness(0);
            toggle.Padding = new Thickness(7,4);
            toggle.Height = 32;
            types.Children.Add(toggle);
        }
    }

    private static ComboBoxItem BrowserDropdownItem(string label) =>
        new() { Content = label, Classes = { "browser-dropdown-item" } };

    private static Border QueryChrome(Control child) =>
        new() { Height = 34, ClipToBounds = true, Classes = { "browser-query-chrome" }, Child = child };

    private static Avalonia.Controls.Shapes.Path QueryGlyph(string geometry, double size = 14) =>
        new() { Data = Geometry.Parse(geometry), Width = size, Height = size, Stretch = Stretch.Uniform,
            VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false, Classes = { "browser-query-glyph" } };

    private static Control QueryChevron(bool up, double size = 10) =>
        QueryGlyph(up ? "M2,10 L8,4 L14,10" : "M2,4 L8,10 L14,4", size);

    private void UpdateQueryLock()
    {
        var locked = _model.QueryLocked;
        _queryLock.IsEnabled = _model.Location is not null;
        _queryLock.IsChecked = locked;
        _queryLock.Content = QueryGlyph(locked
            ? "M3,7 L13,7 L13,14 L3,14 Z M5,7 L5,5 A3,3 0 0 1 11,5 L11,7 M8,10 L8,11"
            : "M3,7 L13,7 L13,14 L3,14 Z M6,7 L6,4 A3,3 0 0 1 12,4 M8,10 L8,11");
        var label = locked ? "Query locked. Unlock to reset on folder changes." : "Query unlocked. Lock to keep filters across folders.";
        AutomationProperties.SetName(_queryLock, label);
        ToolTip.SetTip(_queryLock, label);
    }

    private void CommitSearch()
    {
        _searchDelay.Stop();
        if (_search.Text != _model.Query.SearchText)
            SetToolbarQuery(_model.Query with { SearchText = _search.Text ?? "" }, "search", _searchInputTimestamp);
    }

    private void SelectPredicate(BrowserFilterPredicate predicate, bool add) =>
        SetToolbarQuery(add ? _model.Query.WithFilterAdded(predicate) : _model.Query.WithFilterRemoved(predicate), "facet");

    private void UpdateQueryControls()
    {
        if (_queryToolbar is null) return;
        var canQuery = _model.Location is not null;
        foreach (var group in _queryToolbar.Children.Skip(1)) group.IsEnabled = canQuery;
        if (_queryLock.IsChecked != _model.QueryLocked || _queryLock.IsEnabled != (_model.Location is not null)) UpdateQueryLock();
        var query = _model.Query;
        var editorChanged = _shownQueryEditorRevision != _model.QueryEditorRevision;
        if (!editorChanged && ReferenceEquals(query, _shownQuery)) return;
        _syncQuery = true;
        try
        {
            if (editorChanged || _shownQuery is null || query.SearchText != _shownQuery.SearchText)
            {
                _searchDelay.Stop();
                _search.Text = query.SearchText;
            }
            _shownQuery = query;
            _shownQueryEditorRevision = _model.QueryEditorRevision;
            _allTypes.IsChecked = !query.Filters.Any(filter => filter.Field == BrowserFilterField.MediaType);
            foreach (var (predicate, button) in _typeButtons) button.IsChecked = query.Filters.Contains(predicate);
            _querySort.SelectedIndex = Array.FindIndex(SortChoices, choice => choice.Mode == query.SortMode);
            _queryDirection.Content = QueryChevron(!query.SortDescending);
            var direction = query.SortDescending ? "Sort descending" : "Sort ascending";
            ToolTip.SetTip(_queryDirection, direction + " (click to reverse)");
            AutomationProperties.SetName(_queryDirection, direction + ". Reverse direction");
            _queryChips.Children.Clear();
            foreach (var predicate in query.Filters.Where(filter => filter.Field != BrowserFilterField.MediaType))
            {
                var chip = LightflowTheme.Button(predicate.Label + "  ×");
                chip.Classes.Add("browser-filter-chip");
                chip.Margin = new Thickness(0, 0, 4, 4);
                AutomationProperties.SetName(chip, predicate.RemoveAutomationLabel);
                chip.Click += (_, _) => { SelectPredicate(predicate, false); _filterButton.Focus(); };
                _queryChips.Children.Add(chip);
            }
            _queryChips.IsVisible = _queryChips.Children.Count > 0;
            UpdateDetailsSortLabels();
        }
        finally { _syncQuery = false; }
    }

    private void BuildFilterContent()
    {
        _filterContent.Children.Clear();
        var context = _model.QueryContext;
        var clear = LightflowTheme.Button("Clear all filters", "quiet");
        clear.Classes.Add("browser-filter-clear");
        clear.IsEnabled = _model.Query.Filters.Any(p => p.Field != BrowserFilterField.MediaType);
        clear.Click += (_, _) =>
        {
            _model.SetQuery(_model.Query with { Filters = _model.Query.Filters.Where(p => p.Field == BrowserFilterField.MediaType).ToArray() });
            _filterPopup.Close();
        };
        var heading = SectionLabel("Filters");
        heading.Margin = new Thickness(0);
        heading.VerticalAlignment = VerticalAlignment.Center;
        var header = new DockPanel();
        DockPanel.SetDock(clear, Dock.Right);
        header.Children.Add(clear);
        header.Children.Add(heading);
        _filterContent.Children.Add(header);

        var durations = BrowserFilterDescriptors.Values(BrowserFilterField.Duration, context).ToArray();
        if (durations.Length > 0)
        {
            Section("Duration");
            var values = new ComboBox { ItemsSource = durations.Select(item => BrowserDropdownItem(item.Label)).ToArray(), SelectedIndex = 0, Width = 218,
                Classes = { "browser-filter-picker" } };
            AutomationProperties.SetName(values, "Minimum duration");
            var add = LightflowTheme.Button("Add");
            add.Classes.Add("browser-filter-small");
            add.Click += (_, _) => { if (values.SelectedIndex >= 0) Activate(durations[values.SelectedIndex], true); };
            _filterContent.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { values, add } });
        }
        var resolutions = BrowserFilterDescriptors.Values(BrowserFilterField.Resolution, context).ToArray();
        if (resolutions.Length > 0)
        {
            Section("Resolution");
            if (resolutions.Length == 1)
            {
                var count = context.Count(resolutions[0].Matches);
                var coverage = count == context.Count ? $"all {count:N0}" : $"{count:N0} known";
                _filterContent.Children.Add(Text($"{resolutions[0].Label} · {coverage} {(count == 1 ? "item" : "items")}", "muted"));
            }
            else foreach (var predicate in resolutions) AddChoice(predicate, context.Count(predicate.Matches));
        }
        Section("Lightflow State");
        foreach (var (field, both) in new[]
        {
            (BrowserFilterField.ColorState, true), (BrowserFilterField.CameraLutState, false),
            (BrowserFilterField.CreativeLutState, false), (BrowserFilterField.ReviewRangeState, true),
            (BrowserFilterField.SubclipState, true)
        })
        {
            var positive = BrowserFilterPredicate.ForState(field, true);
            AddChoice(positive, context.Count(positive.Matches));
            if (!both) continue;
            var negative = BrowserFilterPredicate.ForState(field, false);
            AddChoice(negative, context.Count(negative.Matches));
        }
        Section("Rating");
        var operators = Enum.GetValues<BrowserNumberComparison>();
        var active = _model.Query.Filters.LastOrDefault(filter => filter.Field == BrowserFilterField.Rating);
        var comparison = new ComboBox { ItemsSource = operators.Select(value => BrowserDropdownItem(BrowserFilterPredicate.ComparisonSymbol(value))).ToArray(),
            SelectedIndex = Array.IndexOf(operators, active?.Comparison ?? BrowserNumberComparison.GreaterThanOrEqual),
            Classes = { "browser-filter-picker" } };
        AutomationProperties.SetName(comparison, "Rating comparison");
        var rating = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { comparison } };
        var stars = new List<ToggleButton>();
        for (var value = 1; value <= 5; value++)
        {
            var threshold = value;
            var star = new ToggleButton { Content = "★", IsChecked = value <= active?.NumberValue, Classes = { "browser-rating-star" } };
            AutomationProperties.SetName(star, $"{value} {(value == 1 ? "star" : "stars")}");
            star.Click += (_, _) =>
            {
                var current = _model.Query.Filters.LastOrDefault(filter => filter.Field == BrowserFilterField.Rating);
                var next = current?.NumberValue == threshold ? 0 : threshold;
                _model.SetQuery(next == 0 ? _model.Query.WithoutField(BrowserFilterField.Rating)
                    : BrowserRatingFilterEditor.SelectThreshold(_model.Query, operators[comparison.SelectedIndex], next));
                for (var index = 0; index < stars.Count; index++) stars[index].IsChecked = index < next;
                UpdateClear();
            };
            stars.Add(star);
            rating.Children.Add(star);
        }
        comparison.SelectionChanged += (_, _) =>
        {
            if (comparison.SelectedIndex >= 0)
                _model.SetQuery(BrowserRatingFilterEditor.SelectComparison(_model.Query, operators[comparison.SelectedIndex]));
        };
        _filterContent.Children.Add(rating);
        AddSectionChoices(BrowserFilterField.Flag, "Flags");
        AddSectionChoices(BrowserFilterField.ColorLabel, "Color Label");
        AddSectionChoices(BrowserFilterField.Keyword, "Keywords");
        var missing = Text("Camera, lens, capture date, frame rate and video bit depth are unavailable on Mac.", "muted");
        missing.Margin = new Thickness(0,10,0,0);
        _filterContent.Children.Add(missing);
        if (!string.IsNullOrEmpty(_model.QueryStatus)) _filterContent.Children.Add(Text(_model.QueryStatus, "muted"));

        void Section(string label) => _filterContent.Children.Add(SectionLabel(label));
        void AddSectionChoices(BrowserFilterField field, string label)
        {
            var choices = BrowserFilterDescriptors.Values(field, context).ToArray();
            if (choices.Length == 0) return;
            Section(label);
            foreach (var predicate in choices) AddChoice(predicate, context.Count(predicate.Matches), field == BrowserFilterField.Keyword);
        }
        void Activate(BrowserFilterPredicate predicate, bool enabled)
        {
            SelectPredicate(predicate, enabled);
            UpdateClear();
        }
        void UpdateClear() => clear.IsEnabled = _model.Query.Filters.Any(p => p.Field != BrowserFilterField.MediaType);
        void AddChoice(BrowserFilterPredicate predicate, int count, bool showCount = true)
        {
            var selected = _model.Query.Filters.Contains(predicate);
            var label = predicate.Field is BrowserFilterField.Flag or BrowserFilterField.ColorLabel or BrowserFilterField.Keyword
                ? predicate.TextValue ?? "Not set" : predicate.Label;
            var content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7 };
            if (predicate.Field == BrowserFilterField.ColorLabel)
            {
                var color = predicate.TextValue switch
                {
                    "Red" => "#DF6265", "Yellow" => "#E1B744", "Green" => "#64B76D",
                    "Blue" => "#5EA5ED", "Purple" => "#AA89EA", _ => "#00000000"
                };
                content.Children.Add(new Border { Width = 11, Height = 11, CornerRadius = new CornerRadius(6),
                    VerticalAlignment = VerticalAlignment.Center, Background = SolidColorBrush.Parse(color) });
            }
            var caption = showCount ? $"{label} ({count:N0})" : label;
            content.Children.Add(new TextBlock { Text = caption, VerticalAlignment = VerticalAlignment.Center });
            var option = new CheckBox { Content = content, IsChecked = selected, IsEnabled = selected || count > 0,
                Classes = { "browser-filter-choice" } };
            AutomationProperties.SetName(option, caption);
            option.Click += (_, _) => Activate(predicate, option.IsChecked == true);
            _filterContent.Children.Add(option);
        }
    }

    private static TextBlock SectionLabel(string label)
    {
        var text = Text(label.ToUpperInvariant(), "muted");
        text.Classes.Add("browser-filter-section");
        text.Margin = new Thickness(0,12,0,2);
        return text;
    }

    private static BrowserSortMode? DetailsSortField(string id) => id switch
    {
        "name" => BrowserSortMode.Name, "modified-date" => BrowserSortMode.ModifiedDate,
        "media-type" => BrowserSortMode.MediaType, "file-size" => BrowserSortMode.FileSize,
        "duration" => BrowserSortMode.Duration, "dimensions" => BrowserSortMode.Dimensions,
        "rating" => BrowserSortMode.Rating, "flag" => BrowserSortMode.Flag, _ => null
    };

    private void SetToolbarQuery(BrowserQuery query, string action, long inputTimestamp = 0)
    {
        if (!ThumbnailPerformance.Source.HasListeners())
        {
            _model.SetQuery(query);
            return;
        }
        if (inputTimestamp == 0) inputTimestamp = Stopwatch.GetTimestamp();
        using (var commit = ThumbnailPerformance.Measure("query.ui.commit"))
        {
            commit?.SetTag("action", action);
            _model.SetQuery(query);
        }
        var published = _model.Query;
        var epoch = _model.Epoch;
        TopLevel.GetTopLevel(this)?.RequestAnimationFrame(_ =>
        {
            if (epoch != _model.Epoch || !ReferenceEquals(published, _model.Query)) return;
            using var frame = ThumbnailPerformance.Measure("query.ui.next_frame");
            frame?.SetTag("action", action);
            frame?.SetTag("input.ms", Stopwatch.GetElapsedTime(inputTimestamp).TotalMilliseconds);
            frame?.SetTag("visible.count", _model.Assets.Count);
        });
    }

    private void ApplyExplicitSort(BrowserQuery query)
    {
        _explicitSort = true;
        try { SetToolbarQuery(query, "sort"); }
        finally { _explicitSort = false; }
    }

    private void SortDetails(string column)
    {
        if (DetailsSortField(column) is { } mode)
            ApplyExplicitSort(_model.Query with { SortMode = mode,
                SortDescending = _model.Query.SortMode == mode && !_model.Query.SortDescending });
    }

    private void UpdateDetailsSortLabels()
    {
        foreach (var header in _detailsHeaders.Children.OfType<Grid>().SelectMany(grid => grid.Children.OfType<Button>()))
        {
            if (header.Tag is not string id) continue;
            var title = BrowserDetailsLayout.Columns.Single(column => column.Id == id).Title;
            var active = DetailsSortField(id) == _model.Query.SortMode;
            header.Content = title + (active ? _model.Query.SortDescending ? " ▾" : " ▴" : "");
            AutomationProperties.SetName(header, active ? $"{title}, sorted {(_model.Query.SortDescending ? "descending" : "ascending")}" : title);
        }
    }
}
