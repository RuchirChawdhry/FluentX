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
        Compact.Click += (_, _) => FocusSearch();
        Loaded += (_, _) => ArrangeSearch();
        SizeChanged += (_, _) => ArrangeSearch();
        LeadingGroup.SizeChanged += (_, _) => ArrangeSearch();
        TrailingHost.SizeChanged += (_, _) => ArrangeSearch();
    }

    private bool showingPopup;

    public void FocusSearch()
    {
        if (Compact.Visibility != Visibility.Visible || showingPopup)
        {
            SearchBox.Focus();
            return;
        }

        showingPopup = true;
        SearchHost.Children.Remove(SearchBox);
        SearchBox.Width = System.Math.Clamp(ActualWidth - 64, 160, 440);
        SearchBox.Visibility = Visibility.Visible;
        var popup = new System.Windows.Controls.Primitives.Popup
        {
            PlacementTarget = Compact,
            Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom,
            StaysOpen = false,
            Child = SearchBox
        };
        popup.Closed += (_, _) =>
        {
            popup.Child = null;
            RestoreSearch();
        };
        popup.IsOpen = true;
        SearchBox.Focus();
    }

    private void RestoreSearch()
    {
        showingPopup = false;
        SearchHost.Children.Add(SearchBox);
        ArrangeSearch();
    }

    private void ArrangeSearch()
    {
        if (!IsLoaded || showingPopup || ActualWidth <= 0) return;
        double right = ActualWidth - TrailingHost.TranslatePoint(new Point(), this).X;
        double left = LeadingGroup.TranslatePoint(new Point(), this).X + LeadingGroup.ActualWidth;
        double extra = QuickActionPlacement is QuickActionPlacement.LeftOfSearch or QuickActionPlacement.RightOfSearch ? 44 : 0;
        double width = CommandLayout.Width(ActualWidth, left, right, extra);
        bool compact = width < 160;
        Compact.Visibility = compact ? Visibility.Visible : Visibility.Collapsed;
        SearchBox.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        if (compact) width = 36;
        SearchHost.Width = width;
        SearchBox.Width = width;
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

    public SearchControl Search => SearchBox;
    public Button QuickAction => ActionButton;
}
