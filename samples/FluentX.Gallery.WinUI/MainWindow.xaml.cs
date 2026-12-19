using TitleBarMaterial = FluentX.TitleBar.WinUI.TitleBarMaterial;
using LogoBehavior = FluentX.TitleBar.WinUI.LogoBehavior;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;

namespace FluentX.Gallery.WinUI;

public sealed partial class MainWindow : Window
{
    private readonly string[] names = ["Iris", "Mint", "Peach", "Neutral"];
    private int current;
    private readonly double initialTabWidth;

    public MainWindow()
    {
        InitializeComponent();
        initialTabWidth = Tabs.Width;
        InitializeInspector();
        // AppWindow.Resize takes physical pixels, while the gallery design uses DIPs.
        var hwnd = new Windows.Win32.Foundation.HWND(WinRT.Interop.WindowNative.GetWindowHandle(this));
        uint dpi = Windows.Win32.PInvoke.GetDpiForWindow(hwnd);
        double scale = dpi == 0 ? 1 : dpi / 96d;
        AppWindow.Resize(new Windows.Graphics.SizeInt32(
            (int)System.Math.Round(980 * scale), (int)System.Math.Round(444 * scale)));
        Bar.Attach(this);
        BindPalette();
        var shortcut = new Microsoft.UI.Xaml.Input.KeyboardAccelerator
        {
            Key = Windows.System.VirtualKey.K,
            Modifiers = Windows.System.VirtualKeyModifiers.Control
        };
        shortcut.Invoked += (_, e) =>
        {
            if (!Bar.IsCommandBarVisible) return;
            Bar.FocusSearch();
            e.Handled = true;
        };
        Bar.KeyboardAccelerators.Add(shortcut);
        LeftLogo.SelectionChanged += (_, _) => Bar.LogoLeftClick = (LogoBehavior)LeftLogo.SelectedIndex;
        RightLogo.SelectionChanged += (_, _) => Bar.LogoRightClick = (LogoBehavior)RightLogo.SelectedIndex;
        Bar.LogoInvoked += (_, _) => NoTabs.IsChecked = NoTabs.IsChecked != true;
        Bar.LogoRightInvoked += (_, _) => Apply((current + 1) % names.Length);
        ShowSearch.Checked += UpdateComponents;
        ShowSearch.Unchecked += UpdateComponents;
        ShowAction.Checked += UpdateComponents;
        ShowAction.Unchecked += UpdateComponents;
        Placement.SelectionChanged += (_, _) =>
            Bar.QuickActionPlacement = (FluentX.TitleBar.WinUI.QuickActionPlacement)Placement.SelectedIndex;
        Bar.QuickAction.Click += (_, _) => Apply((current + 1) % names.Length);
        Bar.Search.QuerySubmitted += (_, args) =>
        {
            int index = System.Array.FindIndex(names, name =>
                name.Equals(args.QueryText.Trim(), System.StringComparison.OrdinalIgnoreCase));
            if (index >= 0) Apply(index);
            else Hint.Text = "Try Iris, Mint, Peach or Neutral.";
        };
        ShowAdd.Checked += (_, _) => Tabs.IsAddTabButtonVisible = true;
        ShowAdd.Unchecked += (_, _) => Tabs.IsAddTabButtonVisible = false;
        Tabs.SelectionChanged += (_, _) =>
        {
            Heading.Text = Tabs.SelectedIndex > 0 ? ((TabViewItem)Tabs.SelectedItem).Header.ToString() : "Title bar";
            Hint.Text = Tabs.SelectedIndex == 1
                ? "Type Iris, Mint, Peach or Neutral in the title bar and press Enter."
                : "Choose a title bar color.";
        };
    }

    private void UpdateComponents(object sender, RoutedEventArgs args)
    {
        Bar.IsCommandBarVisible = ShowSearch.IsChecked == true;
        Bar.IsQuickActionVisible = ShowAction.IsChecked == true;
        SearchMenu.IsEnabled = Bar.IsCommandBarVisible;
        Placement.IsEnabled = Bar.IsQuickActionVisible && Bar.IsCommandBarVisible;
    }

    private int nextTab;

    private void NewTab(TabView sender, object args)
    {
        var item = new TabViewItem { Header = $"Tab {++nextTab}" };
        sender.TabItems.Add(item);
        sender.Width = initialTabWidth + 110;
        sender.SelectedItem = item;
    }

    private void CloseTab(TabView sender, TabViewTabCloseRequestedEventArgs args)
    {
        if (!args.Tab.IsClosable) return;
        sender.TabItems.Remove(args.Tab);
        if (sender.TabItems.Count == 2) sender.Width = initialTabWidth;
    }

    private void CloseWindow(object sender, RoutedEventArgs args) => Close();
    private void FocusCommands(object sender, RoutedEventArgs args) => Bar.FocusSearch();
    private void ToggleTabs(object sender, RoutedEventArgs args) => NoTabs.IsChecked = NoTabs.IsChecked != true;
    private void NextColor(object sender, RoutedEventArgs args) => Apply((current + 1) % names.Length);
    private void ShowShortcuts(object sender, RoutedEventArgs args) =>
        Hint.Text = "Ctrl+K focuses command search. Enter applies a color.";

    private void PickAero(object sender, RoutedEventArgs args)
    {
        bool dark = ReferenceEquals(sender, AeroDark);
        (dark ? DarkMode : LightMode).IsChecked = true;
        Surface.RequestedTheme = dark ? ElementTheme.Dark : ElementTheme.Light;
        SystemBackdrop ??= new Microsoft.UI.Xaml.Media.DesktopAcrylicBackdrop();
        Bar.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
        Bar.Material = TitleBarMaterial.Aero;
        Hint.Text = dark ? "Aero Dark applied." : "Aero Light applied.";
    }

    private void ChangeTheme(object sender, RoutedEventArgs args)
    {
        if (Bar.Material == TitleBarMaterial.Aero) Apply(current);
        Surface.RequestedTheme = DarkMode.IsChecked == true ? ElementTheme.Dark
            : LightMode.IsChecked == true ? ElementTheme.Light : ElementTheme.Default;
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

    private void BindPalette()
    {
        Button[] swatches = [Iris, Mint, Peach, Neutral];
        Bar.SetBinding(Control.BackgroundProperty, new Binding
        {
            Source = swatches[current],
            Path = new PropertyPath(nameof(Control.Background)),
            Mode = BindingMode.OneWay
        });
    }

    private void Apply(int index)
    {
        Bar.Material = TitleBarMaterial.Standard;
        SystemBackdrop = null;
        current = index;
        BindPalette();
        Hint.Text = $"Title bar color set to {names[index]}.";
    }
}
