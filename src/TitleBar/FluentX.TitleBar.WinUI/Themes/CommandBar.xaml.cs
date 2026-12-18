using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Windowing;
using SearchControl = Microsoft.UI.Xaml.Controls.AutoSuggestBox;

namespace FluentX.TitleBar.WinUI;

public sealed partial class CommandBar : UserControl
{
    public CommandBar()
    {
        InitializeComponent();
        InitializeLogo();
        Compact.Click += (_, _) => FocusSearch();
        Loaded += (_, _) =>
        {
            UpdateCaption();
            PlaceQuickAction();
        };
        // Theme resources also change when two contrast themes share the same ActualTheme.
        Chrome.RegisterPropertyChangedCallback(BackgroundProperty, (_, _) => UpdateCaption());
        ActualThemeChanged += (_, _) => UpdateCaption();
        SizeChanged += (_, _) => DispatcherQueue.TryEnqueue(ArrangeSearch);
        LeadingGroup.SizeChanged += (_, _) => DispatcherQueue.TryEnqueue(ArrangeSearch);
        TrailingHost.SizeChanged += (_, _) => DispatcherQueue.TryEnqueue(ArrangeSearch);
    }

    private bool showingPopup;

    public void FocusSearch()
    {
        if (Compact.Visibility != Visibility.Visible || showingPopup)
        {
            SearchBox.Focus(FocusState.Programmatic);
            return;
        }

        showingPopup = true;
        SearchHost.Children.Remove(SearchBox);
        SearchBox.Width = System.Math.Clamp(ActualWidth - 64, 160, 440);
        SearchBox.Visibility = Visibility.Visible;
        var flyout = new Flyout { Content = SearchBox };
        flyout.Closed += (_, _) =>
        {
            flyout.Content = null;
            RestoreSearch();
        };
        flyout.ShowAt(Compact);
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
        double right = ActualWidth - TrailingHost.TransformToVisual(this).TransformPoint(default).X;
        double left = LeadingGroup.TransformToVisual(this).TransformPoint(default).X + LeadingGroup.ActualWidth;
        double extra = QuickActionPlacement is QuickActionPlacement.LeftOfSearch or QuickActionPlacement.RightOfSearch ? 44 : 0;
        double width = CommandLayout.Width(ActualWidth, left, right, extra);
        bool compact = width < 160;
        Compact.Visibility = compact ? Visibility.Visible : Visibility.Collapsed;
        SearchBox.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        if (compact) width = 36;
        SearchHost.Width = width;
        SearchBox.Width = width;
    }

    public static readonly DependencyProperty FullHeightTabsProperty =
        DependencyProperty.Register(nameof(FullHeightTabs), typeof(bool), typeof(CommandBar),
            new PropertyMetadata(false, (sender, _) => ((CommandBar)sender).UpdateTabs()));

    public bool FullHeightTabs
    {
        get => (bool)GetValue(FullHeightTabsProperty);
        set => SetValue(FullHeightTabsProperty, value);
    }

    public UIElement? Tabs
    {
        get => TabHost.Content as UIElement;
        set
        {
            RestoreTabs();
            TabHost.Content = value;
            UpdateTabs();
        }
    }

    private readonly System.Collections.Generic.Dictionary<FrameworkElement, Style?> originalStyles = new();

    private Border? addContainer;

    private void AlignAddButton(TabView view)
    {
        // The native template anchors this border to the bottom of the standard tab strip.
        if (addContainer != null || !FullHeightTabs || view != Tabs) return;
        var button = FindAddButton(view);
        if (button == null || Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(button) is not Border border ||
            border.VerticalAlignment != VerticalAlignment.Bottom || !border.Margin.Equals(new Thickness(0))) return;
        addContainer = border;
        double bottom = (Chrome.Height - button.Height) / 2 - border.Padding.Bottom;
        if (bottom > 0) border.Margin = new Thickness(0, 0, 0, bottom);
    }

    private static Button? FindAddButton(DependencyObject root)
    {
        int count = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < count; i++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(root, i);
            if (child is Button { Name: "AddButton" } button) return button;
            if (child is not TabViewItem && FindAddButton(child) is { } found) return found;
        }
        return null;
    }

    private void RestoreTabs()
    {
        if (Tabs is TabView view)
        {
            if (addContainer != null)
            {
                addContainer.ClearValue(MarginProperty);
                addContainer = null;
            }
            view.TabItemsChanged -= TabsChanged;
            view.Loaded -= TabsLoaded;
        }
        foreach (var element in originalStyles.Keys) RestoreStyle(element);
        originalStyles.Clear();
    }

    private readonly System.Collections.Generic.HashSet<TabViewItem> squareHeaders = new();

    private void RestoreStyle(FrameworkElement element)
    {
        if (element is TabViewItem tab && squareHeaders.Remove(tab))
            tab.Resources.Remove("OverlayCornerRadius");
        if (originalStyles[element] is { } style) element.Style = style;
        else element.ClearValue(StyleProperty);
    }

    private void UpdateTabs()
    {
        RestoreTabs();
        if (!FullHeightTabs || Tabs is not TabView view) return;

        ApplyStyle(view, new Setter(MinHeightProperty, Chrome.Height),
            new Setter(PaddingProperty, new Thickness(0)));
        view.TabItemsChanged += TabsChanged;
        view.Loaded += TabsLoaded;
        StyleHeaders(view);
    }

    private void TabsLoaded(object sender, RoutedEventArgs args) => StyleHeaders((TabView)sender);

    private void TabsChanged(TabView sender, Windows.Foundation.Collections.IVectorChangedEventArgs args) =>
        DispatcherQueue.TryEnqueue(() =>
        {
            if (FullHeightTabs && sender == Tabs) StyleHeaders(sender);
        });

    private void StyleHeaders(TabView view)
    {
        AlignAddButton(view);
        var removed = new System.Collections.Generic.HashSet<FrameworkElement>(originalStyles.Keys);
        removed.Remove(view);
        foreach (var item in view.TabItems)
        {
            if ((item as TabViewItem ?? view.ContainerFromItem(item) as TabViewItem) is not { } tab) continue;
            if (removed.Remove(tab)) continue;

            // WinUI computes the selected outline from this resource independently of CornerRadius.
            if (!tab.Resources.ContainsKey("OverlayCornerRadius"))
            {
                tab.Resources["OverlayCornerRadius"] = new CornerRadius(0);
                squareHeaders.Add(tab);
            }
            ApplyStyle(tab, new Setter(MinHeightProperty, Chrome.Height),
                new Setter(CornerRadiusProperty, new CornerRadius(0)),
                new Setter(BorderThicknessProperty, new Thickness(0, 0, 1, 0)),
                new Setter(HorizontalContentAlignmentProperty, HorizontalAlignment.Center));
        }
        foreach (var element in removed)
        {
            RestoreStyle(element);
            originalStyles.Remove(element);
        }
    }

    private void ApplyStyle(FrameworkElement element, params Setter[] setters)
    {
        originalStyles.Add(element, element.ReadLocalValue(StyleProperty) as Style);
        var style = new Style(element.GetType()) { BasedOn = element.Style };
        foreach (var setter in setters) style.Setters.Add(setter);
        element.Style = style;
    }

    public SearchControl Search => SearchBox;
    public Button QuickAction => ActionButton;

    private AppWindowTitleBar? caption;

    private void UpdateCaption()
    {
        if (caption is null) return;
        bool contrast = Chrome.Background is Microsoft.UI.Xaml.Media.SolidColorBrush overlay
            && overlay.Color.A != 0;
        bool dark = ActualTheme == ElementTheme.Dark;
        caption.ButtonBackgroundColor = contrast ? null : Microsoft.UI.Colors.Transparent;
        caption.ButtonInactiveBackgroundColor = contrast ? null : Microsoft.UI.Colors.Transparent;
        caption.ButtonForegroundColor = contrast ? null :
            dark ? Microsoft.UI.Colors.White : Microsoft.UI.Colors.Black;
        caption.ButtonInactiveForegroundColor = contrast ? null :
            dark ? Microsoft.UI.Colors.LightGray : Microsoft.UI.Colors.DimGray;
    }

    public void Attach(Window window)
    {
        window.ExtendsContentIntoTitleBar = true;
        window.SetTitleBar(Chrome);
        if (AppWindowTitleBar.IsCustomizationSupported())
        {
            caption = window.AppWindow.TitleBar;
            caption.PreferredHeightOption = TitleBarHeightOption.Tall;
            UpdateCaption();
        }
    }
}
