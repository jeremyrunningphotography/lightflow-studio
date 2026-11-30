using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using LightflowStudio;

namespace Lightflow.UI;

public sealed partial class BrowserPane
{
    private readonly TextBox _search = new() { Width = 190, Watermark = "Search assets…" };
    private readonly DispatcherTimer _searchDelay = new() { Interval = TimeSpan.FromMilliseconds(200) };
    private readonly ToggleButton _allTypes = new() { Content = "All" };
    private readonly ToggleButton _queryLock = new() { Content = "Lock query" };
    private readonly Dictionary<BrowserFilterPredicate, ToggleButton> _typeButtons = [];
    private readonly WrapPanel _queryChips = new();
    private readonly StackPanel _filterContent = new() { Spacing = 6, Margin = new Thickness(10) };
    private readonly Button _queryDirection = LightflowTheme.Button("↑");
    private readonly ComboBox _querySort = new();
    private readonly Button _filterButton = LightflowTheme.Button("Filter ▾");
    private WrapPanel? _queryToolbar;
    private BrowserQuery? _shownQuery;
    private long _shownQueryEditorRevision = -1;
    private bool _syncQuery;
    private static readonly (BrowserSortMode Mode, string Label)[] SortChoices =
    [
        (BrowserSortMode.Name, "Name"), (BrowserSortMode.ModifiedDate, "Modified date"),
        (BrowserSortMode.MediaType, "Media type"), (BrowserSortMode.FileSize, "File size"),
        (BrowserSortMode.Duration, "Duration"), (BrowserSortMode.Rating, "Rating"),
        (BrowserSortMode.Flag, "Flag"), (BrowserSortMode.Dimensions, "Dimensions")
    ];
    private static readonly BrowserFilterField[] ChoiceFields =
    [
        BrowserFilterField.Resolution, BrowserFilterField.Duration, BrowserFilterField.Flag,
        BrowserFilterField.ColorLabel, BrowserFilterField.Keyword
    ];

    private Control CreateQueryToolbar()
    {
        _queryToolbar = new WrapPanel();
        _search.Classes.Add("lf-input");
        _search.Height = 34;
        AutomationProperties.SetName(_search, "Search media");
        _search.TextChanged += (_, _) =>
        {
            if (_syncQuery) return;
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
        _allTypes.Click += (_, _) => _model.SetQuery(_model.Query.WithoutField(BrowserFilterField.MediaType));
        Add(_search);
        Add(_allTypes);
        foreach (var category in BrowserQueryEngine.PresentableCategories)
        {
            var predicate = BrowserFilterPredicate.ForMediaType(category);
            var button = new ToggleButton { Content = predicate.Label };
            AutomationProperties.SetName(button, $"Toggle {predicate.Label} media type");
            button.Click += (_, _) => SelectPredicate(predicate, button.IsChecked == true);
            _typeButtons.Add(predicate, button);
            Add(button);
        }
        var flyout = new Flyout
        {
            Content = new ScrollViewer { Content = _filterContent, MaxHeight = 410, Width = 290 }
        };
        flyout.Opening += (_, _) => BuildFilterContent();
        _filterButton.Flyout = flyout;
        Add(_filterButton);
        _querySort.ItemsSource = SortChoices.Select(choice => choice.Label).ToArray();
        AutomationProperties.SetName(_querySort, "Sort by");
        _querySort.SelectionChanged += (_, _) =>
        {
            if (!_syncQuery && _querySort.SelectedIndex >= 0)
                _model.SetQuery(_model.Query with { SortMode = SortChoices[_querySort.SelectedIndex].Mode });
        };
        Add(_querySort);
        _queryDirection.Click += (_, _) => _model.SetQuery(_model.Query with { SortDescending = !_model.Query.SortDescending });
        Add(_queryDirection);
        _queryLock.Click += (_, _) => _model.SetQueryLock(_queryLock.IsChecked == true);
        Add(_queryLock);
        DetachedFromVisualTree += (_, _) => _searchDelay.Stop();
        return new StackPanel { Children = { _queryToolbar, _queryChips } };

        void Add(Control control)
        {
            control.Margin = new Thickness(0, 0, 4, 4);
            control.Height = 34;
            if (control is ToggleButton toggle)
            {
                toggle.Classes.Add("lf-grid-mode");
                toggle.Width = double.NaN;
                toggle.Padding = new Thickness(10, 4);
            }
            _queryToolbar.Children.Add(control);
        }
    }

    private void CommitSearch()
    {
        _searchDelay.Stop();
        if (_search.Text != _model.Query.SearchText)
            _model.SetQuery(_model.Query with { SearchText = _search.Text ?? "" });
    }

    private void SelectPredicate(BrowserFilterPredicate predicate, bool add) =>
        _model.SetQuery(add ? _model.Query.WithFilterAdded(predicate) : _model.Query.WithFilterRemoved(predicate));

    private void UpdateQueryControls()
    {
        if (_queryToolbar is null) return;
        _queryToolbar.IsEnabled = _model.Location is not null;
        _queryLock.IsChecked = _model.QueryLocked;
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
            _queryDirection.Content = query.SortDescending ? "↓" : "↑";
            AutomationProperties.SetName(_queryDirection, query.SortDescending ? "Sort descending. Reverse direction" : "Sort ascending. Reverse direction");
            _queryChips.Children.Clear();
            foreach (var predicate in query.Filters.Where(filter => filter.Field != BrowserFilterField.MediaType))
            {
                var chip = Action(predicate.Label + " ×");
                chip.Margin = new Thickness(0, 0, 4, 4);
                AutomationProperties.SetName(chip, predicate.RemoveAutomationLabel);
                chip.Click += (_, _) => { SelectPredicate(predicate, false); _filterButton.Focus(); };
                _queryChips.Children.Add(chip);
            }
            UpdateDetailsSortLabels();
        }
        finally { _syncQuery = false; }
    }

    private void BuildFilterContent()
    {
        _filterContent.Children.Clear();
        var context = _model.QueryContext;
        var clear = Action("Clear all filters");
        clear.Click += (_, _) =>
        {
            _model.SetQuery(_model.Query with { Filters = _model.Query.Filters.Where(p => p.Field == BrowserFilterField.MediaType).ToArray() });
            _filterButton.Flyout?.Hide();
        };
        _filterContent.Children.Add(clear);
        foreach (var field in ChoiceFields)
        {
            var descriptor = BrowserFilterDescriptors.Get(field);
            var choices = descriptor.Values(context).ToArray();
            if (choices.Length == 0) continue;
            _filterContent.Children.Add(Text(descriptor.Name, "panel-heading"));
            if (field == BrowserFilterField.Resolution && choices.Length == 1)
                _filterContent.Children.Add(Text($"{choices[0].Label} · {context.Count(choices[0].Matches):N0} known", "muted"));
            else foreach (var predicate in choices) AddChoice(predicate, context.Count(predicate.Matches));
        }
        _filterContent.Children.Add(Text("Asset State", "panel-heading"));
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
        _filterContent.Children.Add(Text("Rating", "panel-heading"));
        var operators = Enum.GetValues<BrowserNumberComparison>();
        var active = _model.Query.Filters.LastOrDefault(filter => filter.Field == BrowserFilterField.Rating);
        var comparison = new ComboBox { ItemsSource = operators.Select(BrowserFilterPredicate.ComparisonSymbol).ToArray(),
            SelectedIndex = Array.IndexOf(operators, active?.Comparison ?? BrowserNumberComparison.GreaterThanOrEqual) };
        AutomationProperties.SetName(comparison, "Rating comparison");
        var threshold = new ComboBox { ItemsSource = new[] { "Any rating", "1 star", "2 stars", "3 stars", "4 stars", "5 stars" },
            SelectedIndex = (int)(active?.NumberValue ?? 0) };
        AutomationProperties.SetName(threshold, "Rating threshold");
        comparison.SelectionChanged += (_, _) =>
        {
            if (comparison.SelectedIndex >= 0)
                _model.SetQuery(BrowserRatingFilterEditor.SelectComparison(_model.Query, operators[comparison.SelectedIndex]));
        };
        threshold.SelectionChanged += (_, _) =>
        {
            if (comparison.SelectedIndex < 0 || threshold.SelectedIndex < 0) return;
            _model.SetQuery(threshold.SelectedIndex == 0 ? _model.Query.WithoutField(BrowserFilterField.Rating)
                : BrowserRatingFilterEditor.SelectThreshold(_model.Query, operators[comparison.SelectedIndex], threshold.SelectedIndex));
        };
        _filterContent.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { comparison, threshold } });
        var missing = Text("Camera, lens, capture date, frame rate and video bit depth are unavailable on Mac.", "muted");
        missing.TextWrapping = Avalonia.Media.TextWrapping.Wrap;
        _filterContent.Children.Add(missing);
        var status = Text(_model.QueryStatus, "muted");
        status.TextWrapping = Avalonia.Media.TextWrapping.Wrap;
        _filterContent.Children.Add(status);

        void AddChoice(BrowserFilterPredicate predicate, int count)
        {
            var selected = _model.Query.Filters.Contains(predicate);
            var option = new CheckBox { Content = $"{predicate.Label} ({count:N0})", IsChecked = selected,
                IsEnabled = selected || count > 0 };
            option.Click += (_, _) => SelectPredicate(predicate, option.IsChecked == true);
            _filterContent.Children.Add(option);
        }
    }

    private static BrowserSortMode? DetailsSortField(string id) => id switch
    {
        "name" => BrowserSortMode.Name, "modified-date" => BrowserSortMode.ModifiedDate,
        "media-type" => BrowserSortMode.MediaType, "file-size" => BrowserSortMode.FileSize,
        "duration" => BrowserSortMode.Duration, "dimensions" => BrowserSortMode.Dimensions,
        "rating" => BrowserSortMode.Rating, "flag" => BrowserSortMode.Flag, _ => null
    };

    private void SortDetails(string column)
    {
        if (DetailsSortField(column) is { } mode)
            _model.SetQuery(_model.Query with { SortMode = mode,
                SortDescending = _model.Query.SortMode == mode && !_model.Query.SortDescending });
    }

    private void UpdateDetailsSortLabels()
    {
        foreach (var header in _detailsHeaders.Children.OfType<Grid>().SelectMany(grid => grid.Children.OfType<Button>()))
        {
            if (header.Tag is not string id) continue;
            var title = BrowserDetailsLayout.Columns.Single(column => column.Id == id).Title;
            var active = DetailsSortField(id) == _model.Query.SortMode;
            header.Content = title + (active ? _model.Query.SortDescending ? " ↓" : " ↑" : "");
            AutomationProperties.SetName(header, active ? $"{title}, sorted {(_model.Query.SortDescending ? "descending" : "ascending")}" : title);
        }
    }
}
