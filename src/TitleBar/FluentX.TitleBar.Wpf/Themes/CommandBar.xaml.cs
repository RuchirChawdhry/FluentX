using System.Windows;
using System.Windows.Controls;
using SearchControl = Wpf.Ui.Controls.AutoSuggestBox;

namespace FluentX.TitleBar.Desktop;

public sealed partial class CommandBar : UserControl
{
    public CommandBar() => InitializeComponent();

    public UIElement? Tabs
    {
        get => TabHost.Content as UIElement;
        set => TabHost.Content = value;
    }

    public SearchControl Search => SearchBox;
    public Button QuickAction => ActionButton;
}


