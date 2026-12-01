using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LightflowStudio;

namespace Lightflow.UI;

public sealed partial class BrowserPane
{
    private int _cardColumns = 1;
    private double _cardWidth = BrowserCardLayout.Width;
    private BrowserThumbnailSize _thumbnailSize;
    private Slider? _sizeSlider;
    private Button? _smallerThumbnails;
    private Button? _largerThumbnails;
    public BrowserThumbnailSize ThumbnailSize => _thumbnailSize;
    private Guid? _focusedCard;
    private readonly TextBlock _gridEmpty = LightflowTheme.Text("Choose a location", "muted");
    private BrowserCardMode _cardMode;
    private readonly Dictionary<BrowserCardMode, ToggleButton> _modeButtons = [];
    public BrowserCardMode CardMode => _cardMode;
    public int CardColumns => _cardColumns;

    private Grid CreateCardGrid()
    {
        var media = new Grid();
        _assets.Classes.Add("lf-card-rows");
        _assets.Padding = new Thickness(7);
        ScrollViewer.SetHorizontalScrollBarVisibility(_assets, ScrollBarVisibility.Disabled);
        _assets.ItemsPanel = new FuncTemplate<Panel?>(() => new VirtualizingStackPanel());
        _assets.ItemTemplate = new FuncDataTemplate<BrowserCardRow>((row, _) =>
        {
            var cards = new StackPanel { Orientation = Orientation.Horizontal, Height = BrowserCardLayout.Height(_cardMode, _cardWidth) + BrowserCardLayout.Gap };
            if (row is not null)
                for (var i = row.Start; i < row.Start + row.Count; i++)
                    cards.Children.Add(new BrowserGridCard(_model, row.Assets[i], _cardMode, _cardWidth, SelectCardAsync));
            return cards;
        });
        _assets.SelectionChanged += async (_, _) =>
        {
            if (!_updating && _assets.SelectedItem is BrowserCardRow row)
                await _model.SelectAsync(row.Assets[row.Start].AssetId);
        };
        _assets.SizeChanged += (_, _) => ReflowCards();
        _assets.AddHandler(KeyDownEvent, CardKeyDown, RoutingStrategies.Tunnel);
        AutomationProperties.SetAutomationId(_assets, "CatalogAssets");
        AutomationProperties.SetName(_assets, "Media grid in current folder");
        AutomationProperties.SetHelpText(_assets, "Arrow keys move through cards. Home and End move to the first and last asset. Page Up and Page Down move a page.");
        ReflowCards();
        SetCardMode(_cardMode,persist:false);
        media.Children.Add(_assets);
        _gridEmpty.HorizontalAlignment = HorizontalAlignment.Center; _gridEmpty.VerticalAlignment = VerticalAlignment.Center;
        _gridEmpty.TextWrapping = TextWrapping.Wrap; _gridEmpty.MaxWidth = 360; _gridEmpty.IsHitTestVisible = false;
        media.Children.Add(_gridEmpty);
        InitializeDetails(media);
        return media;
    }

    /// <summary>Permanent Browser status controls in the same order as Windows.</summary>
    private Control CreatePresentationControls()
    {
        var presentation = new Grid { ColumnDefinitions = new("Auto,Auto"), VerticalAlignment = VerticalAlignment.Center };
        AutomationProperties.SetAutomationId(presentation, "BrowserPresentationControls");
        var modes = new StackPanel { Orientation = Orientation.Horizontal };
        AutomationProperties.SetName(modes, "Grid presentation mode");
        foreach (var mode in Enum.GetValues<BrowserCardMode>())
        {
            var button = new ToggleButton { Classes = { "lf-grid-mode" } };
            button.Content = ModeIcon(mode, button);
            AutomationProperties.SetName(button, $"{mode} view");
            AutomationProperties.SetAutomationId(button, $"Browser{mode}ViewButton");
            ToolTip.SetTip(button, $"{mode} view");
            button.Click += (_, _) => SetCardMode(mode);
            button.IsEnabled=_presentation==BrowserLayoutMode.Grid;
            _modeButtons[mode] = button; modes.Children.Add(button);
        }
        presentation.Children.Add(modes);
        var sizeControls = CreateThumbnailSizeControls();
        Grid.SetColumn(sizeControls, 1);
        presentation.Children.Add(sizeControls);
        SetCardMode(_cardMode,persist:false);
        return presentation;
    }

    private static Control ModeIcon(BrowserCardMode mode, ToggleButton button)
    {
        var icon = new Avalonia.Controls.Shapes.Path
        {
            Width = 16, Height = 14, Stretch = Stretch.None, IsHitTestVisible = false,
            StrokeThickness = mode == BrowserCardMode.Info ? 1 : 1.5,
            Data = Geometry.Parse(mode switch
            {
                BrowserCardMode.Preview => "M2,1 L14,1 Q15,1 15,2 L15,12 Q15,13 14,13 L2,13 Q1,13 1,12 L1,2 Q1,1 2,1 Z",
                BrowserCardMode.Info => "M2,1 L14,1 Q15,1 15,2 L15,12 Q15,13 14,13 L2,13 Q1,13 1,12 L1,2 Q1,1 2,1 Z M3,4 L13,4 L13,10 L3,10 Z M3,2 L13,2 M3,12 L13,12",
                _ => "M2,1 L14,1 Q15,1 15,2 L15,12 Q15,13 14,13 L2,13 Q1,13 1,12 L1,2 Q1,1 2,1 Z M3,4 L8,4 M3,7 L10,7"
            })
        };
        icon.Bind(Avalonia.Controls.Shapes.Shape.StrokeProperty, new Avalonia.Data.Binding(nameof(Foreground)) { Source = button });
        return icon;
    }

    public void SetCardMode(BrowserCardMode mode,bool persist=true)
    {
        if (!Enum.IsDefined(mode)) throw new ArgumentOutOfRangeException(nameof(mode));
        _cardMode = mode;
        foreach (var (value, button) in _modeButtons)
        { button.IsChecked = value == mode; LightflowTheme.State(button, "active", value == mode); }
        // Existing realized cards update in place: no bitmap disposal, discovery or new demand.
        foreach (var card in _assets.GetVisualDescendants().OfType<BrowserGridCard>()) card.SetGeometry(mode, _cardWidth);
        foreach (var panel in _assets.GetVisualDescendants().OfType<StackPanel>().Where(x => x.DataContext is BrowserCardRow))
            panel.Height = BrowserCardLayout.Height(mode, _cardWidth) + BrowserCardLayout.Gap;
        KeepCardVisible(focus: false);
        if(persist)SavePresentation();
    }

    private Control CreateThumbnailSizeControls()
    {
        var controls = new StackPanel
        {
            Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center,
            Spacing = 4, Margin = new Thickness(10, 0, 0, 0)
        };
        var separator = new Border { Width = 1, Height = 16, Classes = { "lf-divider" } };
        _smallerThumbnails = SizeStep(9, "Decrease thumbnail size", -1);
        _largerThumbnails = SizeStep(15, "Increase thumbnail size", 1);
        _sizeSlider = new Slider
        {
            Minimum = 0, Maximum = BrowserThumbnailSizing.Levels.Count - 1,
            TickFrequency = 1, SmallChange = 1, LargeChange = 1, IsSnapToTickEnabled = true,
            Classes = { "lf-browser-size" }
        };
        AutomationProperties.SetName(_sizeSlider, "Browser thumbnail size");
        AutomationProperties.SetAutomationId(_sizeSlider, "BrowserThumbnailSizeSlider");
        controls.Children.Add(separator);
        controls.Children.Add(_smallerThumbnails);
        controls.Children.Add(_sizeSlider);
        controls.Children.Add(_largerThumbnails);
        UpdateThumbnailSizeControls();
        _sizeSlider.ValueChanged += (_, e) => SetThumbnailSize(BrowserThumbnailSizing.Clamp((int)Math.Round(e.NewValue)));
        return controls;
    }

    private Button SizeStep(double glyphSize, string label, int delta)
    {
        var button = new Button { Classes = { "lf-browser-size-step" } };
        var glyph = new Avalonia.Controls.Shapes.Path
        {
            Width = glyphSize, Height = glyphSize, Stretch = Stretch.Uniform, IsHitTestVisible = false,
            Data = Geometry.Parse("M0,0 H6 V6 H0 Z M10,0 H16 V6 H10 Z M0,10 H6 V16 H0 Z M10,10 H16 V16 H10 Z")
        };
        glyph.Bind(Avalonia.Controls.Shapes.Shape.FillProperty, new Avalonia.Data.Binding(nameof(Foreground)) { Source = button });
        button.Content = glyph;
        AutomationProperties.SetName(button, label);
        ToolTip.SetTip(button, label);
        button.Click += (_, _) => SetThumbnailSize(BrowserThumbnailSizing.Clamp((int)_thumbnailSize + delta));
        return button;
    }

    private void UpdateThumbnailSizeControls()
    {
        if (_sizeSlider is null) return;
        var label = _thumbnailSize == BrowserThumbnailSize.ExtraLarge ? "Extra Large" : _thumbnailSize.ToString();
        _sizeSlider.Value = (int)_thumbnailSize;
        _smallerThumbnails!.IsEnabled = _thumbnailSize != BrowserThumbnailSize.Small;
        _largerThumbnails!.IsEnabled = _thumbnailSize != BrowserThumbnailSize.Maximum;
        ToolTip.SetTip(_sizeSlider, $"Thumbnail size: {label}");
        AutomationProperties.SetHelpText(_sizeSlider, $"Current level: {label}. Use the arrow keys to change the size.");
    }

    public void SetThumbnailSize(BrowserThumbnailSize size)
    {
        size = BrowserThumbnailSizing.Validate(size);
        if (size == _thumbnailSize) return;
        var top = AssetScroll is { } scroll ? (int)(scroll.Offset.Y / PresentationRowHeight) * PresentationColumns : 0;
        var assets = _model.Assets;
        var revision = ++_presentationRevision;
        var focus = _assets.IsKeyboardFocusWithin;
        _thumbnailSize = size;
        UpdateThumbnailSizeControls();
        _columnState.SetSize(size);
        UpdateDetailsHeaderWidths();
        if (_presentation == BrowserLayoutMode.Grid)
            ReflowCards(keepSelectionVisible: false);
        Dispatcher.UIThread.Post(() =>
        {
            if (revision != _presentationRevision || !ReferenceEquals(assets, _model.Assets)) return;
            if (AssetScroll is { } view) view.Offset = new Vector(view.Offset.X, top / PresentationColumns * PresentationRowHeight);
            if (focus && !_assets.IsKeyboardFocusWithin) KeepCardVisible(focus: true);
            QueueViewport();
        }, DispatcherPriority.Loaded);
        SavePresentation();
    }

    private void ReflowCards(bool keepSelectionVisible = true)
    {
        // Match the accepted padding and scrollbar allowance. Narrow panes can still show one complete card.
        var preferredWidth = BrowserThumbnailSizing.GridWidth(_thumbnailSize);
        var available = _assets.Bounds.Width - 14 - 20;
        var width = available > 0 ? Math.Min(preferredWidth, Math.Max(1, available - BrowserCardLayout.Gap)) : preferredWidth;
        var columns = BrowserCardLayout.Columns(available, width);
        if (columns == _cardColumns && width == _cardWidth) return;
        var columnsChanged = columns != _cardColumns;
        _cardColumns = columns;
        _cardWidth = width;
        if (_presentation == BrowserLayoutMode.Details) return;
        if (columnsChanged)
            RebuildCardRows();
        else
            foreach (var card in _assets.GetVisualDescendants().OfType<BrowserGridCard>()) card.SetGeometry(_cardMode, width);
        foreach (var panel in _assets.GetVisualDescendants().OfType<StackPanel>().Where(x => x.DataContext is BrowserCardRow))
            panel.Height = BrowserCardLayout.Height(_cardMode, width) + BrowserCardLayout.Gap;
        if (keepSelectionVisible) KeepCardVisible(_assets.IsKeyboardFocusWithin);
    }

    private void UpdateCardRows()
    {
        _gridEmpty.IsVisible = _model.Assets.Count == 0;
        _gridEmpty.Text = _model.IsLoading ? "Loading media…" : _model.Location is null ? "Choose a location to browse media." : _model.TotalAssets > 0 ? "No media match the current query." : _model.Message;
        if (ReferenceEquals(_shownAssets, _model.Assets)) return;
        if (_focusedCard is { } focused && !_model.Assets.Any(a => a.AssetId == focused)) _focusedCard = null;
        var scroll = AssetScroll;
        var offset = scroll?.Offset;
        var keepKeyboardOwner = _explicitSort && _assets.IsKeyboardFocusWithin;
        var top = offset is { } old ? Math.Max(0, (int)(old.Y / PresentationRowHeight)) * PresentationColumns : -1;
        var anchor = !_explicitSort && _shownAssets is { } prior && top >= 0 && top < prior.Count ? prior[top].AssetId : (Guid?)null;
        _shownAssets = _model.Assets;
        _viewportAssets = _model.Assets;
        _viewportIndices = _model.Assets.Select((asset, index) => (asset.AssetId, index)).ToDictionary(x => x.AssetId, x => x.index);
        RebuildCardRows();
        if (scroll is not null && offset is { } previous)
        {
            var revision = _model.VisibleOrderRevision;
            var vertical = anchor is { } id && _viewportIndices.TryGetValue(id, out var index)
                ? index / PresentationColumns * PresentationRowHeight + previous.Y % PresentationRowHeight : previous.Y;
            Dispatcher.UIThread.Post(() =>
            {
                if (revision != _model.VisibleOrderRevision) return;
                if (keepKeyboardOwner && TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is null)
                    _assets.Focus(NavigationMethod.Unspecified);
                scroll.Offset = new Vector(previous.X, vertical);
            }, DispatcherPriority.Loaded);
        }
    }

    private void RebuildCardRows()
    {
        var updating = _updating; _updating = true;
        try { _assets.ItemsSource = new BrowserCardRows(_model.Assets, PresentationColumns); }
        finally { _updating = updating; }
    }

    private async Task SelectCardAsync(MediaAsset asset, KeyModifiers modifiers)
    {
        _focusedCard = asset.AssetId;
        await _model.SelectGridAsync(asset.AssetId, (modifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0, (modifiers & KeyModifiers.Shift) != 0);
    }

    private async void CardKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.A && e.KeyModifiers == (OperatingSystem.IsMacOS() ? KeyModifiers.Meta : KeyModifiers.Control))
        { e.Handled = true; _model.SelectAllGrid(); return; }
        if ((e.KeyModifiers & ~KeyModifiers.Shift) != 0 || e.Key is not (Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End or Key.PageUp or Key.PageDown)) return;
        e.Handled = true;
        var current = _focusedCard is { } focused ? IndexOfAsset(focused) : _model.SelectedAsset is { } selected ? IndexOfAsset(selected.AssetId) : 0;
        var next = BrowserCardLayout.Move(current, _model.Assets.Count, PresentationColumns, e.Key,
            Math.Max(1, (int)(_assets.Bounds.Height / PresentationRowHeight)));
        if (next < 0) return;
        _focusedCard = _model.Assets[next].AssetId;
        await _model.SelectGridAsync(_focusedCard.Value, range: (e.KeyModifiers & KeyModifiers.Shift) != 0);
        KeepCardVisible(focus: true);
    }

    private int IndexOfAsset(Guid id) => _viewportIndices.GetValueOrDefault(id, -1);
    private void KeepCardVisible(bool focus)
    {
        var id = _focusedCard ?? _model.SelectedAssetId;
        var index = id is { } value ? IndexOfAsset(value) : -1;
        if (index < 0) return;
        _assets.ScrollIntoView(index / PresentationColumns);
        if (focus) Dispatcher.UIThread.Post(() =>
        {
            FocusRealizedAsset(id);
        }, DispatcherPriority.Loaded);
    }
    private void FocusRealizedAsset(Guid? id)
    {
        if (_presentation == BrowserLayoutMode.Details)
            RealizedDetails.FirstOrDefault(row => row.AssetId == id)?.Focus(NavigationMethod.Directional);
        else
            _assets.GetVisualDescendants().OfType<BrowserGridCard>().FirstOrDefault(card => card.AssetId == id)?.Focus(NavigationMethod.Directional);
    }

}
