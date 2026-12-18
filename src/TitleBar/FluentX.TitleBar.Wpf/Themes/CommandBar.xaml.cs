using System.Windows;
using System.Windows.Controls;
using SearchControl = Wpf.Ui.Controls.AutoSuggestBox;

namespace FluentX.TitleBar.Desktop;

public sealed partial class CommandBar : UserControl
{
    public CommandBar()
    {
        InitializeComponent();
        InitializeLogo();
        Loaded += (_, _) => ArrangeSearch();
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
        double extra = EffectivePlacement is QuickActionPlacement.LeftOfSearch or QuickActionPlacement.RightOfSearch ? 44 : 0;
        double width = CommandLayout.Width(ActualWidth, left, right, extra);
        bool compact = width < 160;
        if (compact) width = 36;
        CommandInput.HostWidth = ActualWidth;
        CommandInput.Width = width;
        CommandInput.SetCompact(compact);
        double offset = System.Math.Max(0, (ActualWidth - width - extra) / 2 - left);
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
