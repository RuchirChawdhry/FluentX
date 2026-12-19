using System.Windows;
using System.Windows.Controls;
using SearchControl = Wpf.Ui.Controls.AutoSuggestBox;

namespace FluentX.TitleBar.Desktop;

public sealed partial class CommandBar : UserControl
{
    private readonly TitleBarMetrics metrics = new();

    public CommandBar()
    {
        InitializeComponent();
        Chrome.Height = LeadingGroup.Height = metrics.Height;
        LeadingGroup.Margin = new Thickness(metrics.Outer, 0, 0, 0);
        LogoArea.Margin = new Thickness(0, 0, metrics.Gap, 0);
        LogoContent.Margin = new Thickness(metrics.Gap, 0, metrics.Gap, 0);
        LogoChevron.Margin = new Thickness(metrics.CompactGap, 0, 0, 0);
        BeforeSearch.SizeChanged += (_, _) => ArrangeSearch();
        AfterSearch.SizeChanged += (_, _) => ArrangeSearch();
        AddButton.Width = AddButton.Height = metrics.Control;
        AddButton.Margin = new Thickness(metrics.CompactGap, 0, metrics.CompactGap, 0);
        InitializeLogo();
        InitializeMaterial();
        Loaded += (_, _) => PlaceQuickAction();
        SizeChanged += (_, _) => ArrangeSearch();
        LeadingGroup.SizeChanged += (_, _) => ArrangeSearch();
        TrailingHost.SizeChanged += (_, _) => ArrangeSearch();
    }

    public void FocusSearch()
    {
        if (IsCommandBarVisible) CommandInput.FocusSearch(ActualWidth);
    }

    private void ArrangeSearch()
    {
        if (!IsLoaded || !IsCommandBarVisible || ActualWidth <= 0) return;
        double right = ActualWidth - TrailingHost.TranslatePoint(new Point(), this).X;
        double left = LeadingGroup.TranslatePoint(new Point(), this).X + LeadingGroup.ActualWidth;
        double before = BeforeSearch.ActualWidth;
        double after = AfterSearch.ActualWidth;
        double width = CommandLayout.Width(ActualWidth, left + before, right + after, metrics.Section, metrics.Maximum);
        bool compact = width < metrics.Minimum;
        if (compact) width = metrics.Control;
        CommandInput.HostWidth = ActualWidth;
        CommandInput.Width = width;
        CommandInput.SetCompact(compact);
        double offset = System.Math.Max(0, (ActualWidth - width) / 2 - left - before);
        if (System.Math.Abs(CommandGroup.Margin.Left - offset) > 0.5)
            CommandGroup.Margin = new Thickness(offset, 0, 0, 0);
    }

    public static readonly DependencyProperty FullHeightTabsProperty =
        DependencyProperty.Register(nameof(FullHeightTabs), typeof(bool), typeof(CommandBar),
            new PropertyMetadata(false));

    public bool FullHeightTabs
    {
        get => (bool)GetValue(FullHeightTabsProperty);
        set => SetValue(FullHeightTabsProperty, value);
    }

    public static readonly DependencyProperty IsAddTabButtonVisibleProperty =
        DependencyProperty.Register(nameof(IsAddTabButtonVisible), typeof(bool), typeof(CommandBar),
            new PropertyMetadata(false));

    public bool IsAddTabButtonVisible
    {
        get => (bool)GetValue(IsAddTabButtonVisibleProperty);
        set => SetValue(IsAddTabButtonVisibleProperty, value);
    }

    public event RoutedEventHandler? AddTabButtonClick;

    private void AddTab(object sender, RoutedEventArgs args) => AddTabButtonClick?.Invoke(this, args);

    public UIElement? Tabs
    {
        get => TabHost.Content as UIElement;
        set => TabHost.Content = value;
    }

    public SearchControl Search => CommandInput.Search;
    public Button QuickAction => ActionButton;
}
