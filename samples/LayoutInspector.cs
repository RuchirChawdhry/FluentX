using System;
using System.Collections.Generic;
using System.Linq;
#if FLUENTX_WINUI
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Color = Windows.UI.Color;
using Tab = Microsoft.UI.Xaml.Controls.TabViewItem;
namespace FluentX.Gallery.WinUI;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Tab = System.Windows.Controls.TabItem;
namespace FluentX.Gallery.Desktop;
#endif

public sealed partial class MainWindow
{
    private readonly record struct Box(string Name, double X, double Y, double W, double H,
        Thickness Margin = default, Thickness Padding = default)
    {
        public double Right => X + W;
        public double Bottom => Y + H;
    }

    private static SolidColorBrush Ink(byte r, byte g, byte b, byte a = 255) =>
        new(Color.FromArgb(a, r, g, b));

    private void InitializeInspector()
    {
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
        List<Box> previous = [];
        timer.Tick += (_, _) =>
        {
            var boxes = MeasureBar();
            if (boxes.SequenceEqual(previous)) return;
            previous = boxes;
            DrawGuides(boxes);
        };
        foreach (var layer in new[] { BoundsLayer, AxesLayer, SpacingLayer, InsetsLayer, RegionsLayer })
        {
            layer.Checked += (_, _) => previous.Clear();
            layer.Unchecked += (_, _) => previous.Clear();
        }
        GridStep.SelectionChanged += (_, _) => previous.Clear();
        Closed += (_, _) => timer.Stop();
        Inspect.Checked += (_, _) =>
        {
            Heading.Visibility = Brand.Visibility = Visibility.Collapsed;
            Settings.Margin = new Thickness(36, 60, 0, 0);
            Layers.Visibility = Visibility.Visible;
            previous.Clear();
            timer.Start();
        };
        Inspect.Unchecked += (_, _) =>
        {
            timer.Stop();
            Guides.Children.Clear();
            Layers.Visibility = Visibility.Collapsed;
            Settings.Margin = new Thickness(36, 32, 36, 32);
            Heading.Visibility = Brand.Visibility = Visibility.Visible;
        };
        Inspect.IsChecked = Environment.GetCommandLineArgs().Contains("--inspect");
    }

    private List<Box> MeasureBar()
    {
        var boxes = new List<Box> { new("Bar", 0, 0, Bar.ActualWidth, Bar.ActualHeight) };
        void Visit(DependencyObject parent)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is not FrameworkElement e) { Visit(child); continue; }
                if (e.Visibility != Visibility.Visible || e.ActualWidth <= 0 || e.ActualHeight <= 0) continue;
                string? name = e switch
                {
                    Tab => "Tab",
                    { Name: "LogoArea" } => "Logo",
                    { Name: "AddButton" } => "Add",
                    { Name: "ActionButton" } => "Action",
                    { Name: "SearchBox" or "Compact" } => "Search",
                    Button when e.Name.Contains("Minimize") || e.Name.Contains("Maximize") ||
                        e.Name.Contains("Close") || e.Name.Contains("Restore") => "Caption",
                    _ => null
                };
                if (name == null) { Visit(e); continue; }
#if FLUENTX_WINUI
                var p = e.TransformToVisual(Bar).TransformPoint(default);
#else
                var p = e.TranslatePoint(default, Bar);
#endif
                boxes.Add(new(name, p.X, p.Y, e.ActualWidth, e.ActualHeight, e.Margin,
                    e is Control control ? control.Padding : default));
            }
        }
        Visit(Bar);
#if FLUENTX_WINUI
        double scale = Bar.XamlRoot.RasterizationScale;
        double inset = AppWindow.TitleBar.RightInset / scale;
        boxes.Add(new("Caption", Bar.ActualWidth - inset, 0, inset, AppWindow.TitleBar.Height / scale));
        if (RegionsLayer.IsChecked == true)
        {
            var input = InputNonClientPointerSource.GetForWindowId(AppWindow.Id);
            foreach (var kind in new[] { NonClientRegionKind.Caption, NonClientRegionKind.Passthrough })
                foreach (var rect in input.GetRegionRects(kind))
                    boxes.Add(new(kind == NonClientRegionKind.Caption ? "Drag" : "Input",
                        rect.X / scale, rect.Y / scale, rect.Width / scale, rect.Height / scale));
        }
#endif
        return boxes;
    }

    private void Put(FrameworkElement element, double x, double y)
    {
        Canvas.SetLeft(element, x);
        Canvas.SetTop(element, y);
        Guides.Children.Add(element);
    }

    private void DrawGuides(List<Box> boxes)
    {
        Guides.Children.Clear();
        var bar = boxes[0];
        if (bar.W < 1 || bar.H < 1) return;
        var cyan = Ink(81, 225, 255);
        var gold = Ink(255, 207, 95);
        var red = Ink(255, 86, 106);
        var muted = Ink(119, 160, 183);
        var panel = Ink(15, 26, 40);
        void Rect(double x, double y, double w, double h, Brush fill)
        {
            if (w > 0 && h > 0) Put(new Border { Width = w, Height = h, Background = fill }, x, y);
        }
        void Label(double center, double y, string text, Brush brush)
        {
            var label = new TextBlock { Text = text, FontSize = 11, Foreground = brush };
            label.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
            Put(label, Math.Clamp(center - label.DesiredSize.Width / 2, 0, Math.Max(0, bar.W - label.DesiredSize.Width)), y);
        }
        void Bands(Box b, Thickness t, Brush color)
        {
            Rect(b.X, b.Y, t.Left, b.H, color);
            Rect(b.Right - t.Right, b.Y, t.Right, b.H, color);
            Rect(b.X, b.Y, b.W, t.Top, color);
            Rect(b.X, b.Bottom - t.Bottom, b.W, t.Bottom, color);
        }
        Rect(0, bar.H, bar.W, 48, panel);
        int step = GridStep.SelectedIndex * 4;
        if (step > 0)
        {
            var grid = Ink(134, 175, 203, 70);
            for (int x = 0; x < bar.W; x += step) Rect(x, 0, 1, bar.H, grid);
            for (int y = 0; y < bar.H; y += step) Rect(0, y, bar.W, 1, grid);
        }
        if (AxesLayer.IsChecked == true)
        {
            var axis = Ink(255, 132, 203, 185);
            Rect(bar.W / 2, 0, 1, bar.H, axis);
            Rect(0, bar.H / 2, bar.W, 1, axis);
        }
        if (RegionsLayer.IsChecked == true)
        {
            var drag = Ink(71, 214, 128, 65);
            var input = Ink(38, 145, 248, 85);
#if FLUENTX_WINUI
            foreach (var b in boxes.Where(b => b.Name is "Drag" or "Input").OrderBy(b => b.Name))
                Rect(b.X, b.Y, b.W, Math.Min(b.H, bar.H - b.Y), b.Name == "Drag" ? drag : input);
#else
            // WPF UI handles dragging in managed mouse handlers. Show candidate space only.
            Rect(0, 0, bar.W, bar.H, drag);
            foreach (var b in boxes.Skip(1)) Rect(b.X, b.Y, b.W, b.H, input);
#endif
        }
        double end = 0;
        foreach (var b in boxes.Skip(1).Where(b => b.Name is not ("Drag" or "Input")).OrderBy(b => b.X))
        {
            bool off = b.Name switch
            {
                "Tab" => Math.Abs(b.Bottom - bar.H) > 1,
                "Caption" => false,
                "Add" => Math.Abs(b.Y + b.H / 2 - (boxes.FirstOrDefault(t => t.Name == "Tab") is { H: > 0 } tab
                    ? tab.Y + tab.H / 2 : bar.H / 2)) > 1,
                _ => Math.Abs(b.Y + b.H / 2 - bar.H / 2) > 1 ||
                    (b.Name == "Search" && Math.Abs(b.X + b.W / 2 - bar.W / 2) > 1)
            };
            var color = off ? red : b.Name == "Caption" ? muted : cyan;
            if (InsetsLayer.IsChecked == true)
            {
                var m = b.Margin;
                Bands(new("", b.X - m.Left, b.Y - m.Top, b.W + m.Left + m.Right, b.H + m.Top + m.Bottom),
                    m, Ink(255, 177, 52, 120));
                Bands(b, b.Padding, Ink(196, 96, 246, 120));
            }
            if (BoundsLayer.IsChecked == true)
            {
                Put(new Border { Width = b.W, Height = b.H, BorderBrush = color,
                    BorderThickness = new Thickness(1) }, b.X, b.Y);
                Rect(b.X, bar.H, 1, 6, color);
                Rect(b.Right - 1, bar.H, 1, 6, color);
                Label(b.X + b.W / 2, bar.H + 6, $"{b.W:0}×{b.H:0}", color);
            }
            if (SpacingLayer.IsChecked == true && Math.Abs(b.X - end) > 0.1)
            {
                double gap = b.X - end;
                var ink = gap < 0 ? red : gold;
                Rect(Math.Min(end, b.X), bar.H + 24, Math.Abs(gap), 1, ink);
                Label((end + b.X) / 2, bar.H + 26, $"{gap:0.#}", ink);
            }
            end = Math.Max(end, b.Right);
        }
        Label(bar.W / 2, bar.H + 26, "DIP", muted);
    }
}
