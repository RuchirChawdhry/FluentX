using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Windowing;
using SearchControl = Microsoft.UI.Xaml.Controls.AutoSuggestBox;

namespace FluentX.TitleBar.WinUI;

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

    public void Attach(Window window)
    {
        window.ExtendsContentIntoTitleBar = true;
        window.SetTitleBar(Chrome);
        if (AppWindowTitleBar.IsCustomizationSupported())
        {
            var caption = window.AppWindow.TitleBar;
            caption.PreferredHeightOption = TitleBarHeightOption.Tall;
            caption.ButtonBackgroundColor = Microsoft.UI.Colors.Transparent;
            caption.ButtonInactiveBackgroundColor = Microsoft.UI.Colors.Transparent;
        }
    }
}

