using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FluentX.Gallery.WinUI;

public sealed partial class MainWindow : Window
{
    private readonly string[] names = ["Iris", "Mint", "Peach"];
    private readonly Color[] colors = [Color.FromArgb(255, 223, 230, 255),
        Color.FromArgb(255, 206, 241, 227), Color.FromArgb(255, 255, 223, 206)];
    private int current;

    public MainWindow()
    {
        InitializeComponent();
        AppWindow.Resize(new Windows.Graphics.SizeInt32(980, 400));
        Bar.Attach(this);
        AppWindow.TitleBar.ButtonForegroundColor = Microsoft.UI.Colors.Black;
        AppWindow.TitleBar.ButtonInactiveForegroundColor = Microsoft.UI.Colors.DimGray;
        var shortcut = new Microsoft.UI.Xaml.Input.KeyboardAccelerator
        {
            Key = Windows.System.VirtualKey.K,
            Modifiers = Windows.System.VirtualKeyModifiers.Control
        };
        shortcut.Invoked += (_, e) =>
        {
            Bar.FocusSearch();
            e.Handled = true;
        };
        Bar.KeyboardAccelerators.Add(shortcut);
        Bar.QuickAction.Click += (_, _) => Apply((current + 1) % names.Length);
        Bar.Search.QuerySubmitted += (_, args) =>
        {
            int index = System.Array.FindIndex(names, name =>
                name.Equals(args.QueryText.Trim(), System.StringComparison.OrdinalIgnoreCase));
            if (index >= 0) Apply(index);
            else Hint.Text = "Try Iris, Mint or Peach.";
        };
        Tabs.SelectionChanged += (_, _) =>
        {
            Heading.Text = Tabs.SelectedIndex == 1 ? "Commands" : "Title bar";
            Hint.Text = Tabs.SelectedIndex == 1
                ? "Type Iris, Mint or Peach in the title bar and press Enter."
                : "Choose a title bar color.";
        };
    }

    private void Pick(object sender, RoutedEventArgs args) =>
        Apply(System.Array.IndexOf(names, (string)((Button)sender).Content));

    private void Apply(int index)
    {
        current = index;
        Bar.Background = new SolidColorBrush(colors[index]);
        Hint.Text = $"Title bar color set to {names[index]}.";
    }
}
