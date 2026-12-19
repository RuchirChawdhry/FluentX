using TitleBarMaterial = FluentX.TitleBar.Desktop.TitleBarMaterial;
using LogoBehavior = FluentX.TitleBar.Desktop.LogoBehavior;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Wpf.Ui.Appearance;

namespace FluentX.Gallery.Desktop;

public sealed partial class MainWindow : Wpf.Ui.Controls.FluentWindow
{
    private readonly string[] names = ["Iris", "Mint", "Peach", "Neutral"];
    private readonly Color[] colors = [Color.FromArgb(255, 223, 230, 255),
        Color.FromArgb(255, 206, 241, 227), Color.FromArgb(255, 255, 223, 206)];
    private readonly Color[] darkColors = [Color.FromRgb(41, 51, 82),
        Color.FromRgb(23, 61, 52), Color.FromRgb(80, 48, 37)];
    private int current;

    public MainWindow()
    {
        InitializeComponent();
        InitializeInspector();
        ApplicationThemeManager.Changed += UpdatePalette;
        SystemThemeWatcher.Watch(this, Wpf.Ui.Controls.WindowBackdropType.None);
        UpdatePalette(ApplicationThemeManager.GetAppTheme(), default);
        Bar.SetResourceReference(BackgroundProperty, "IrisBrush");
        Closing += (_, _) =>
        {
            ApplicationThemeManager.Changed -= UpdatePalette;
            SystemThemeWatcher.UnWatch(this);
        };
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == System.Windows.Input.Key.W &&
                System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.Control &&
                Bar.Tabs is TabControl { IsVisible: true, SelectedIndex: >= 2 } strip)
            {
                strip.Items.RemoveAt(strip.SelectedIndex);
                e.Handled = true;
            }
            if (Bar.IsCommandBarVisible && e.Key == System.Windows.Input.Key.K &&
                System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.Control)
            {
                Bar.FocusSearch();
                e.Handled = true;
            }
        };
        LeftLogo.SelectionChanged += (_, _) => Bar.LogoLeftClick = (LogoBehavior)LeftLogo.SelectedIndex;
        RightLogo.SelectionChanged += (_, _) => Bar.LogoRightClick = (LogoBehavior)RightLogo.SelectedIndex;
        Bar.LogoInvoked += (_, _) => NoTabs.IsChecked = NoTabs.IsChecked != true;
        Bar.LogoRightInvoked += (_, _) => Apply((current + 1) % names.Length);
        ShowSearch.Checked += UpdateComponents;
        ShowSearch.Unchecked += UpdateComponents;
        ShowAction.Checked += UpdateComponents;
        ShowAction.Unchecked += UpdateComponents;
        Placement.SelectionChanged += (_, _) =>
            Bar.QuickActionPlacement = (FluentX.TitleBar.Desktop.QuickActionPlacement)Placement.SelectedIndex;
        Bar.QuickAction.Click += (_, _) => Apply((current + 1) % names.Length);
        Bar.Search.QuerySubmitted += (_, args) =>
        {
            int index = System.Array.FindIndex(names, name =>
                name.Equals(args.QueryText.Trim(), System.StringComparison.OrdinalIgnoreCase));
            if (index >= 0) Apply(index);
            else Hint.Text = "Try Iris, Mint, Peach or Neutral.";
        };
        var tabs = (TabControl)Bar.Tabs!;
        tabs.SelectionChanged += (_, _) =>
        {
            Heading.Text = tabs.SelectedIndex > 0 ? ((TabItem)tabs.SelectedItem).Header.ToString() : "Title bar";
            Hint.Text = tabs.SelectedIndex == 1
                ? "Type Iris, Mint, Peach or Neutral in the title bar and press Enter."
                : "Choose a title bar color.";
        };
    }

    private void UpdatePalette(ApplicationTheme theme, Color accent)
    {
        if (theme != ApplicationTheme.HighContrast && SelectedTheme is { } selected && selected != theme)
        {
            Dispatcher.InvokeAsync(ApplyTheme);
            return;
        }

        var palette = theme == ApplicationTheme.Dark ? darkColors : colors;
        for (int i = 0; i < palette.Length; i++)
            Resources[names[i] + "Brush"] = theme == ApplicationTheme.HighContrast
                ? SystemColors.ControlBrush : new SolidColorBrush(palette[i]);
    }

    private ApplicationTheme? SelectedTheme => DarkMode.IsChecked == true ? ApplicationTheme.Dark
        : LightMode.IsChecked == true ? ApplicationTheme.Light : null;

    private void UpdateComponents(object sender, RoutedEventArgs args)
    {
        Bar.IsCommandBarVisible = ShowSearch.IsChecked == true;
        Bar.IsQuickActionVisible = ShowAction.IsChecked == true;

        Placement.IsEnabled = Bar.IsQuickActionVisible && Bar.IsCommandBarVisible;
    }

    private int nextTab;

    private void NewTab(object sender, RoutedEventArgs args)
    {
        var tabs = (TabControl)Bar.Tabs!;
        var item = new TabItem { Header = $"Tab {++nextTab}", Height = 36, Width = 110,
            ToolTip = "Close with Ctrl+W or middle-click" };
        item.PreviewMouseDown += (_, e) =>
        {
            if (e.ChangedButton != System.Windows.Input.MouseButton.Middle) return;
            e.Handled = true;
            tabs.Items.Remove(item);
        };
        tabs.Items.Add(item);
        tabs.SelectedItem = item;
        item.Dispatcher.InvokeAsync(() => item.BringIntoView(), System.Windows.Threading.DispatcherPriority.Loaded);
    }

    private void ScrollTabs(object sender, System.Windows.Input.MouseWheelEventArgs args)
    {
        var strip = (ScrollViewer)sender;
        strip.ScrollToHorizontalOffset(strip.HorizontalOffset - args.Delta);
        args.Handled = true;
    }

    private void CloseWindow(object sender, RoutedEventArgs args) => Close();
    private void SearchMenuLoaded(object sender, RoutedEventArgs args) =>
        ((MenuItem)sender).IsEnabled = Bar.IsCommandBarVisible;

    private void FocusCommands(object sender, RoutedEventArgs args) => Bar.FocusSearch();
    private void ToggleTabs(object sender, RoutedEventArgs args) => NoTabs.IsChecked = NoTabs.IsChecked != true;
    private void NextColor(object sender, RoutedEventArgs args) => Apply((current + 1) % names.Length);
    private void ShowShortcuts(object sender, RoutedEventArgs args) =>
        Hint.Text = "Ctrl+K focuses command search. Enter applies a color.";

    private void PickAero(object sender, RoutedEventArgs args)
    {
        bool dark = ReferenceEquals(sender, AeroDark);
        (dark ? DarkMode : LightMode).IsChecked = true;
        Bar.Material = TitleBarMaterial.Aero;
        Bar.Background = Brushes.Transparent;
        ApplyTheme();
        Hint.Text = dark ? "Aero Dark applied." : "Aero Light applied.";
    }

    private void ChangeTheme(object sender, RoutedEventArgs args)
    {
        if (Bar.Material == TitleBarMaterial.Aero) Apply(current);
        if (IsInitialized) ApplyTheme();
    }

    private void ApplyTheme()
    {
        if (SystemParameters.HighContrast || SelectedTheme is not { } theme)
            ApplicationThemeManager.ApplySystemTheme();
        else
        {
            WindowBackdropType = Bar.Material == TitleBarMaterial.Aero
                ? Wpf.Ui.Controls.WindowBackdropType.Acrylic : Wpf.Ui.Controls.WindowBackdropType.None;
            ApplicationThemeManager.Apply(theme, WindowBackdropType);
        }
    }

    private void ChangeTabs(object sender, RoutedEventArgs args)
    {
        bool hide = NoTabs.IsChecked == true;
        FullHeight.IsEnabled = !hide;
        ShowAdd.IsEnabled = !hide;
        Bar.Tabs!.Visibility = hide ? Visibility.Collapsed : Visibility.Visible;
        Bar.FullHeightTabs = FullHeight.IsChecked == true;
    }

    private void Pick(object sender, RoutedEventArgs args) =>
        Apply(System.Array.IndexOf(names, (string)((Button)sender).Content));

    private void Apply(int index)
    {
        Bar.Material = TitleBarMaterial.Standard;
        WindowBackdropType = Wpf.Ui.Controls.WindowBackdropType.None;
        current = index;
        Bar.SetResourceReference(BackgroundProperty, index == colors.Length ? "ApplicationBackgroundBrush" : names[index] + "Brush");
        Hint.Text = $"Title bar color set to {names[index]}.";
    }
}
