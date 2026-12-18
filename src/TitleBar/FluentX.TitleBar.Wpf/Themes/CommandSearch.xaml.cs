using System.Windows;
using System.Windows.Controls;
using SearchControl = Wpf.Ui.Controls.AutoSuggestBox;

namespace FluentX.TitleBar.Desktop;

public sealed partial class CommandSearch : UserControl
{
    public CommandSearch()
    {
        InitializeComponent();
        Compact.Click += (_, _) => FocusSearch(HostWidth);
    }

    internal double? HostWidth { get; set; }
    public SearchControl Search => SearchBox;

    internal void Dismiss() { if (activePopup != null) activePopup.IsOpen = false; }

    internal void SetCompact(bool compact)
    {
        if (activePopup != null) return;
        Compact.Visibility = compact ? Visibility.Visible : Visibility.Collapsed;
        SearchBox.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        SearchBox.Width = double.NaN;
    }

    private System.Windows.Controls.Primitives.Popup? activePopup;

    public void FocusSearch() => FocusSearch(null);

    internal void FocusSearch(double? availableWidth)
    {
        if (Compact.Visibility != Visibility.Visible || activePopup != null)
        {
            SearchBox.Focus();
            return;
        }

        SearchHost.Children.Remove(SearchBox);
        SearchBox.Width = System.Math.Clamp((availableWidth ?? ActualWidth) - 64, 160, 440);
        SearchBox.Visibility = Visibility.Visible;
        var popup = activePopup = new System.Windows.Controls.Primitives.Popup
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
        activePopup = null;
        SearchHost.Children.Add(SearchBox);
        SetCompact(Width == 36);
    }
}
