#if FLUENTX_WINUI
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
namespace FluentX.TitleBar.WinUI;
#else
using System.Windows;
using System.Windows.Controls;
namespace FluentX.TitleBar.Desktop;
#endif

public enum QuickActionPlacement
{
    BeforeMinimize,
    LeftOfSearch,
    RightOfSearch,
    Hidden
}

public sealed partial class CommandBar
{
    public static readonly DependencyProperty QuickActionPlacementProperty =
        DependencyProperty.Register(nameof(QuickActionPlacement), typeof(QuickActionPlacement), typeof(CommandBar),
            new PropertyMetadata(QuickActionPlacement.BeforeMinimize,
                (sender, _) => ((CommandBar)sender).PlaceQuickAction()));

    public QuickActionPlacement QuickActionPlacement
    {
        get => (QuickActionPlacement)GetValue(QuickActionPlacementProperty);
        set => SetValue(QuickActionPlacementProperty, value);
    }

    private void PlaceQuickAction()
    {
        var host = QuickActionPlacement switch
        {
            QuickActionPlacement.LeftOfSearch => BeforeSearch,
            QuickActionPlacement.RightOfSearch => AfterSearch,
            QuickActionPlacement.Hidden => HiddenActionHost,
            _ => TrailingHost
        };
        if (ActionButton.Parent is Grid previous && previous != host)
        {
            previous.Children.Remove(ActionButton);
            host.Children.Add(ActionButton);
        }
        ActionButton.Margin = host == BeforeSearch ? new Thickness(0, 0, 8, 0)
            : new Thickness(8, 0, host == TrailingHost ? 12 : 0, 0);

        ArrangeSearch();
    }
}
