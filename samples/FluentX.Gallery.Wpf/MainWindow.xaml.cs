using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FluentX.Gallery.Desktop;

public sealed partial class MainWindow : Wpf.Ui.Controls.FluentWindow
{
    private readonly string[] names = ["Iris", "Mint", "Peach"];
    private readonly Color[] colors = [Color.FromArgb(255, 223, 230, 255),
        Color.FromArgb(255, 206, 241, 227), Color.FromArgb(255, 255, 223, 206)];
    private int current;

    public MainWindow()
    {
        InitializeComponent();
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == System.Windows.Input.Key.K &&
                System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.Control)
            {
                Bar.FocusSearch();
                e.Handled = true;
            }
        };
        Bar.QuickAction.Click += (_, _) => Apply((current + 1) % names.Length);
        Bar.Search.QuerySubmitted += (_, args) =>
        {
            int index = System.Array.FindIndex(names, name =>
                name.Equals(args.QueryText.Trim(), System.StringComparison.OrdinalIgnoreCase));
            if (index >= 0) Apply(index);
            else Hint.Text = "Try Iris, Mint or Peach.";
        };
        var tabs = (TabControl)Bar.Tabs!;
        tabs.SelectionChanged += (_, _) =>
        {
            Heading.Text = tabs.SelectedIndex == 1 ? "Commands" : "Title bar";
            Hint.Text = tabs.SelectedIndex == 1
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
