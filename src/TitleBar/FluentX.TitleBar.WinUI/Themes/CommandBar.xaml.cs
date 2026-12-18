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
        Compact.Click += (_, _) => FocusSearch();
        Loaded += (_, _) =>
        {
            UpdateCaption();
            ArrangeSearch();
        };
        // Theme resources also change when two contrast themes share the same ActualTheme.
        Chrome.RegisterPropertyChangedCallback(BackgroundProperty, (_, _) => UpdateCaption());
        ActualThemeChanged += (_, _) => UpdateCaption();
        SizeChanged += (_, _) => DispatcherQueue.TryEnqueue(ArrangeSearch);
        TabHost.SizeChanged += (_, _) => DispatcherQueue.TryEnqueue(ArrangeSearch);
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
        double right = ActualWidth - ActionButton.TransformToVisual(this).TransformPoint(default).X + 8;
        double left = TabHost.TransformToVisual(this).TransformPoint(default).X + TabHost.ActualWidth;
        double width = CommandLayout.Width(ActualWidth, left, right);
        bool compact = width < 160;
        Compact.Visibility = compact ? Visibility.Visible : Visibility.Collapsed;
        SearchBox.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        if (compact) width = 36;
        SearchHost.Width = width;
        SearchBox.Width = width;
    }

    public UIElement? Tabs
    {
        get => TabHost.Content as UIElement;
        set => TabHost.Content = value;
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
