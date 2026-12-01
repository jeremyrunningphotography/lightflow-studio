using Avalonia;
using LightflowStudio;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
namespace Lightflow.UI;

public sealed partial class BrowserPane
{
    private BrowserLayoutMode _presentation;
    private readonly BrowserDetailsColumnState _columnState = new();
    private IReadOnlyList<BrowserColumnPreference> _columns => _columnState.Columns;
    private BrowserColumnPreference[] VisibleRenderedColumns => _columns.Where(c => c.Visible).Select(_columnState.Rendered).ToArray();
    private readonly Grid _detailsHeaders = new() {HorizontalAlignment=HorizontalAlignment.Left};
    private readonly ScrollViewer _headerScroll = new() { HorizontalScrollBarVisibility=ScrollBarVisibility.Hidden,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled,HorizontalContentAlignment=HorizontalAlignment.Left,IsVisible=false };
    private readonly Dictionary<BrowserLayoutMode,ToggleButton> _layoutButtons=[];
    private IDataTemplate? _gridTemplate;
    private long _presentationRevision;
    public BrowserLayoutMode Presentation => _presentation;
    public IReadOnlyList<BrowserColumnPreference> DetailsColumns => _columns;
    private int PresentationColumns => _presentation==BrowserLayoutMode.Details ? 1 : _cardColumns;
    private double PresentationRowHeight => _presentation==BrowserLayoutMode.Details ? BrowserThumbnailSizing.Details(_thumbnailSize).RowHeight : BrowserCardLayout.Height(_cardMode, _cardWidth)+BrowserCardLayout.Gap;

    private StackPanel CreateLayoutControls()
    {
        var group=new StackPanel { Orientation=Orientation.Horizontal };
        foreach(var mode in Enum.GetValues<BrowserLayoutMode>())
        {
            var button=new ToggleButton { Classes={"browser-segment"},Width=36,Height=32,
                BorderThickness=mode == BrowserLayoutMode.Grid ? new Thickness(0,0,1,0) : new Thickness(0) };
            var glyph = new Avalonia.Controls.Shapes.Path
            {
                Width = 16, Height = 16, Stretch = Stretch.Uniform, IsHitTestVisible = false,
                Data = Geometry.Parse(mode == BrowserLayoutMode.Grid
                    ? "M0,0 H6 V6 H0 Z M10,0 H16 V6 H10 Z M0,10 H6 V16 H0 Z M10,10 H16 V16 H10 Z"
                    : "M0,1 H4 V5 H0 Z M6,2 H16 V4 H6 Z M0,7 H4 V11 H0 Z M6,8 H16 V10 H6 Z M0,13 H4 V17 H0 Z M6,14 H16 V16 H6 Z")
            };
            glyph.Bind(Avalonia.Controls.Shapes.Shape.FillProperty, new Avalonia.Data.Binding(nameof(Foreground)) { Source = button });
            button.Content = glyph;
            AutomationProperties.SetName(button,$"{mode} layout"); AutomationProperties.SetAutomationId(button,$"Browser{mode}LayoutButton");
            ToolTip.SetTip(button,$"{mode} view");button.Click+=(_,_)=>SetPresentation(mode);
            _layoutButtons[mode]=button;group.Children.Add(button);
        }
        return group;
    }
    private void InitializeDetails(Grid media)
    {
        _gridTemplate=_assets.ItemTemplate;
        media.RowDefinitions=new RowDefinitions("Auto,*");
        Grid.SetRow(_assets,1); Grid.SetRow(_gridEmpty,1);
        _headerScroll.Content=_detailsHeaders; _headerScroll.Height=32;
        AutomationProperties.SetName(_detailsHeaders,"Details columns. Drag headers to reorder; drag separators to resize. Right-click for visibility.");
        media.Children.Add(_headerScroll);
        _assets.AddHandler(ScrollViewer.ScrollChangedEvent,(_,_)=>
        {
            SynchronizeDetailsHeader();
        });
        _assets.LayoutUpdated+=(_,_)=>SynchronizeDetailsHeader();
        RebuildDetailsHeaders();
        SetPresentation(_preferred.Presentation,persist:false);
    }
    private void SynchronizeDetailsHeader()
    {
        if(_presentation!=BrowserLayoutMode.Details || AssetScroll is not { } scroll || scroll.Viewport.Width<=0)return;
        // Match the body viewport, including its vertical scrollbar gutter, at the rightmost offset too.
        var gutter=Math.Max(0,_assets.Bounds.Width-scroll.Viewport.Width);
        if(Math.Abs(_headerScroll.Margin.Right-gutter)>.1)_headerScroll.Margin=new Thickness(0,0,gutter,0);
        _headerScroll.Offset=new Vector(scroll.Offset.X,0);
    }
    private void RevealHeader(string id)
    {
        Dispatcher.UIThread.Post(()=>
        {
            if(_presentation!=BrowserLayoutMode.Details || _columnDrag is not null || AssetScroll is not { } scroll)return;
            double left=0;
            foreach(var column in VisibleRenderedColumns)
            {
                if(column.Id==id)
                {
                    var x=left<scroll.Offset.X ? left : left+column.Width>scroll.Offset.X+scroll.Viewport.Width ? left+column.Width-scroll.Viewport.Width : scroll.Offset.X;
                    scroll.Offset=new Vector(x,scroll.Offset.Y);SynchronizeDetailsHeader();return;
                }
                left+=column.Width;
            }
        },DispatcherPriority.Loaded);
    }
    private ScrollViewer? AssetScroll => _assets.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault();
    private IEnumerable<BrowserDetailsRow> RealizedDetails => _assets.GetVisualDescendants().OfType<BrowserDetailsRow>();
    public void SetPresentation(BrowserLayoutMode mode,bool persist=true)
    {
        if(!Enum.IsDefined(mode))throw new ArgumentOutOfRangeException(nameof(mode));
        var presentationChanged = mode != _presentation;
        CancelColumnDrag();
        var revision=++_presentationRevision; var snapshot=_model.Assets; var epoch=_model.Epoch;
        var focus=_assets.IsKeyboardFocusWithin;
        var top=AssetScroll is { } old ? (int)(old.Offset.Y/PresentationRowHeight)*PresentationColumns : 0;
        var anchor=_model.Assets.ElementAtOrDefault(top)?.AssetId;
        _presentation=mode;
        LightflowTheme.State(_assets, "browser-grid-rows", mode == BrowserLayoutMode.Grid);
        _headerScroll.IsVisible=mode==BrowserLayoutMode.Details;
        _assets.Padding=mode==BrowserLayoutMode.Details ? new Thickness(0) : new Thickness(7);
        ScrollViewer.SetHorizontalScrollBarVisibility(_assets,mode==BrowserLayoutMode.Details ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled);
        _assets.ItemTemplate=mode==BrowserLayoutMode.Details
            ? new FuncDataTemplate<BrowserCardRow>((row,_)=> row is null ? null : new BrowserDetailsRow(_model,row.Assets[row.Start],_columnState,SelectCardAsync))
            : _gridTemplate;
        foreach(var (value,button) in _layoutButtons)button.IsChecked=value==mode;
        foreach(var button in _modeButtons.Values)button.IsEnabled=mode==BrowserLayoutMode.Grid;
        AutomationProperties.SetName(_assets,mode==BrowserLayoutMode.Details ? "Media Details in current folder" : "Media grid in current folder");
        if (mode == BrowserLayoutMode.Grid) ReflowCards(keepSelectionVisible: false);
        RebuildCardRows();
        Dispatcher.UIThread.Post(()=>
        {
            if(revision!=_presentationRevision || epoch!=_model.Epoch || !ReferenceEquals(snapshot,_model.Assets))return;
            var index=anchor is { } id ? IndexOfAsset(id) : 0;
            if(index>=0 && AssetScroll is { } scroll)scroll.Offset=new Vector(0,index/PresentationColumns*PresentationRowHeight);
            if (presentationChanged)
                RevealSelectionAfterPresentation(focus);
            else if (focus)
                KeepCardVisible(true);
            QueueViewport();
        },DispatcherPriority.Loaded);
        if(persist)SavePresentation();
    }
    private void RevealSelectionAfterPresentation(bool restoreFocus)
    {
        var primary = _focusedCard is { } focused && _model.IsAssetSelected(focused) ? focused : _model.SelectedAssetId;
        var selectedRows = _model.SelectedAssetKeys.Select(key => IndexOfAsset(Guid.Parse(key)))
            .Where(index => index >= 0).Select(index => index / PresentationColumns).ToArray();
        var scroll = AssetScroll;
        if (selectedRows.Length > 0 && scroll is not null && scroll.Viewport.Height > 0)
        {
            var viewport = scroll.Viewport.Height;
            var top = selectedRows.Min() * PresentationRowHeight;
            var bottom = (selectedRows.Max() + 1) * PresentationRowHeight;
            if (bottom - top > viewport && primary is { } id)
            {
                top = IndexOfAsset(id) / PresentationColumns * PresentationRowHeight;
                bottom = top + PresentationRowHeight;
            }
            var offset = scroll.Offset.Y;
            if (top < offset || bottom > offset + viewport)
                scroll.Offset = new Vector(scroll.Offset.X, top < offset ? top : Math.Max(top, bottom - viewport));
        }
        if (restoreFocus && primary is { } target)
        {
            _focusedCard = target;
            var revision = _presentationRevision;
            Dispatcher.UIThread.Post(() =>
            {
                var currentFocus = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
                if (revision == _presentationRevision && (currentFocus is null || _assets.IsKeyboardFocusWithin))
                    FocusRealizedAsset(target);
            }, DispatcherPriority.Loaded);
        }
    }
    private void SavePresentation()
    {
        _preferred=_preferred with { Presentation=_presentation,CardMode=_cardMode,DetailsColumns=_columns,ThumbnailSize=_thumbnailSize };
        LayoutChanged?.Invoke(_preferred);
    }
    public void ConfigureDetailsColumns(IReadOnlyList<BrowserColumnPreference> columns, NavigationMethod focusMethod=NavigationMethod.Directional)
    {
        CancelColumnDrag();
        var focused=_detailsHeaders.GetVisualDescendants().OfType<Control>().FirstOrDefault(c=>c.IsFocused);
        var focusedId=focused is null ? null : AutomationProperties.GetAutomationId(focused);
        _columnState.Set(columns); RebuildDetailsHeaders();
        if(focusedId is not null)
            _detailsHeaders.GetVisualDescendants().OfType<Control>().FirstOrDefault(c=>AutomationProperties.GetAutomationId(c)==focusedId)?.Focus(focusMethod);
        SavePresentation();
    }
    private void ResizeColumn(string id,double delta)
    {
        _columnState.Set(_columns.Select(c=>c.Id==id ? c with { Width=Math.Clamp(_columnState.Rendered(c).Width+delta,40,1200), FixedPreviewWidth=c.Id=="preview" } : c).ToArray());
        UpdateDetailsHeaderWidths();
    }
    private void UpdateDetailsHeaderWidths()
    {
        var visible=VisibleRenderedColumns;
        for(var i=0;i<visible.Length;i++)_detailsHeaders.ColumnDefinitions[i].Width=new GridLength(visible[i].Width);
        _detailsHeaders.Width=visible.Sum(c=>c.Width);
    }
    private void RebuildDetailsHeaders()
    {
        _detailsHeaders.Children.Clear();_detailsHeaders.ColumnDefinitions.Clear();
        var visible=VisibleRenderedColumns;
        for(var i=0;i<visible.Length;i++)
        {
            var column=visible[i];_detailsHeaders.ColumnDefinitions.Add(new ColumnDefinition(column.Width,GridUnitType.Pixel));
            var header=new Grid();Grid.SetColumn(header,i);
            var label=Action(BrowserDetailsLayout.Columns.Single(c=>c.Id==column.Id).Title);
            label.Classes.Add("details-header");label.CornerRadius=new CornerRadius(0);label.BorderThickness=new Thickness(0,0,1,1);
            label.HorizontalAlignment=HorizontalAlignment.Stretch;label.HorizontalContentAlignment=HorizontalAlignment.Left;label.Padding=new Thickness(8,6,4,6);label.FontSize=12;
            ToolTip.SetTip(label,"Drag to reorder. Right-click to choose columns. Click a sortable column to sort.");
            AutomationProperties.SetAutomationId(label,"BrowserDetailsHeader-"+column.Id);
            label.Tag=column.Id;
            ScrollViewer.SetBringIntoViewOnFocusChange(label,false);
            label.GotFocus+=(_,e)=> {if(e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional)RevealHeader(column.Id);};
            WireColumnDrag(label,column.Id);
            var menu=new ContextMenu();
            foreach(var definition in BrowserDetailsLayout.Columns)
            {
                var current = _columns.Single(c => c.Id == definition.Id);
                var item = new MenuItem
                {
                    Header = definition.Title,
                    ToggleType = MenuItemToggleType.CheckBox,
                    IsChecked = current.Visible,
                    IsEnabled = !current.Visible || _columns.Count(c => c.Visible) > 1,
                    Classes = { "browser-column-picker-item" }
                };
                item.Click += (_, _) => ConfigureDetailsColumns(_columns.Select(c =>
                    c.Id == definition.Id ? c with { Visible = !c.Visible } : c).ToArray());
                menu.Items.Add(item);
            }
            label.ContextMenu=menu;
            label.Click+=(_,_)=> { if(DetailsSortField(column.Id) is not null) SortDetails(column.Id); else menu.Open(label); };
            label.AddHandler(KeyDownEvent,(_,e)=>
            {
                if(e.Key is Key.Enter or Key.Space && e.KeyModifiers==KeyModifiers.None && DetailsSortField(column.Id) is not null)
                { SortDetails(column.Id);e.Handled=true; }
                else if(e.Key is Key.Apps || (e.Key==Key.F10 && e.KeyModifiers==KeyModifiers.Shift))
                { menu.Open(label);e.Handled=true; }
            },Avalonia.Interactivity.RoutingStrategies.Tunnel);
            header.Children.Add(label);
            var grip=new Thumb { Width=6,HorizontalAlignment=HorizontalAlignment.Right,Cursor=new Cursor(StandardCursorType.SizeWestEast),Background=Brushes.Transparent,Focusable=true };
            grip.Template=new FuncControlTemplate<Thumb>((_,_)=>new Border {Background=Brushes.Transparent});
            ScrollViewer.SetBringIntoViewOnFocusChange(grip,false);
            grip.GotFocus+=(_,e)=> {if(e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional)RevealHeader(column.Id);};
            AutomationProperties.SetName(grip,$"Resize {BrowserDetailsLayout.Columns.Single(c=>c.Id==column.Id).Title}");
            AutomationProperties.SetAutomationId(grip,"BrowserDetailsResize-"+column.Id);
            grip.AddHandler(PointerPressedEvent,(_,_)=>grip.Focus(NavigationMethod.Pointer),Avalonia.Interactivity.RoutingStrategies.Tunnel);
            grip.DragDelta+=(_,e)=>ResizeColumn(column.Id,e.Vector.X);grip.DragCompleted+=(_,_)=>SavePresentation();
            grip.KeyDown+=(_,e)=> {if(e.Key is Key.Left or Key.Right){ResizeColumn(column.Id,e.Key==Key.Left ? -8 : 8);SavePresentation();e.Handled=true;}};
            header.Children.Add(grip);_detailsHeaders.Children.Add(header);
        }
        _detailsHeaders.Width=visible.Sum(c=>c.Width);
        Grid.SetColumnSpan(_columnDropIndicator,Math.Max(1,visible.Length));
        _detailsHeaders.Children.Add(_columnDropIndicator);
        UpdateDetailsSortLabels();
    }
}
