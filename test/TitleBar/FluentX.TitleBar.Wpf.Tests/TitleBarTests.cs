using Microsoft.VisualStudio.TestTools.UnitTesting;
using Bar = FluentX.TitleBar.Desktop.CommandBar;

namespace FluentX.Tests.Wpf;

[TestClass]
public sealed class TitleBarTests
{
    [TestMethod]
    [DataRow(1000, 180, 180, 440)]
    [DataRow(800, 150, 180, 416)]
    [DataRow(540, 130, 160, 196)]
    [DataRow(400, 130, 160, 56)]
    public void ReservesBothSides(int window, int left, int right, int expected)
    {
        Assert.AreEqual((double)expected, FluentX.TitleBar.CommandLayout.Width(window, left, right));
    }

    [STATestMethod]
    public void ContrastResourcesOverrideAndRestoreTheHostBrush()
    {
        var bar = new Bar { Background = System.Windows.Media.Brushes.Navy };
        var surface = (System.Windows.Controls.Grid)bar.Content;
        var contrast = System.Windows.SystemParameters.HighContrastKey;
        bar.Resources[contrast] = false;
        bar.Resources[System.Windows.SystemColors.WindowBrushKey] = System.Windows.Media.Brushes.Yellow;
        bar.Measure(new System.Windows.Size(900, 56));
        bar.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        Assert.AreSame(bar.Background, surface.Background);

        bar.Resources[contrast] = true;
        bar.Background = System.Windows.Media.Brushes.MediumPurple;
        Assert.AreSame(System.Windows.Media.Brushes.Yellow, surface.Background);

        bar.Resources[contrast] = false;
        Assert.AreSame(bar.Background, surface.Background);
    }

    [STATestMethod]
    public void AeroRespectsContrastAndRestoresPalette()
    {
        var bar = new Bar { Background = System.Windows.Media.Brushes.Navy };
        var glass = (System.Windows.Controls.Grid)bar.FindName("Glass");
        var contrast = System.Windows.SystemParameters.HighContrastKey;
        bar.Resources[contrast] = false;
        Assert.AreEqual(System.Windows.Visibility.Collapsed, glass.Visibility);
        bar.Material = FluentX.TitleBar.Desktop.TitleBarMaterial.Aero;
        bar.Measure(new System.Windows.Size(900, 56));
        bar.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        Assert.AreEqual(System.Windows.Visibility.Visible, glass.Visibility);
        Assert.IsInstanceOfType<System.Windows.Media.LinearGradientBrush>(glass.Background);
        bar.Resources[contrast] = true;
        Assert.AreEqual(0d, glass.Opacity);
        bar.Resources[contrast] = false;
        Assert.AreEqual(1d, glass.Opacity);
        bar.Material = FluentX.TitleBar.Desktop.TitleBarMaterial.Standard;
        Assert.AreEqual(System.Windows.Visibility.Collapsed, glass.Visibility);
        Assert.AreSame(System.Windows.Media.Brushes.Navy, bar.Background);
    }

    [STATestMethod]
    public void FullHeightIsOptInAndReversible()
    {
        var item = new System.Windows.Controls.TabItem { Header = "Project", Height = 36 };
        var tabs = new System.Windows.Controls.TabControl { Height = 36, Items = { item } };
        var bar = new Bar { Tabs = tabs };
        bar.Resources.MergedDictionaries.Add(new global::Wpf.Ui.Markup.ThemesDictionary());
        bar.Resources.MergedDictionaries.Add(new global::Wpf.Ui.Markup.ControlsDictionary());
        bar.Search.Visibility = System.Windows.Visibility.Collapsed;
        Assert.IsFalse(bar.FullHeightTabs);
        bar.FullHeightTabs = true;
        bar.Measure(new System.Windows.Size(900, 56));
        bar.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        Assert.AreEqual(56d, tabs.MinHeight);
        Assert.AreEqual(56d, item.MinHeight);
        bar.FullHeightTabs = false;
        Assert.AreEqual(0d, tabs.MinHeight);
        Assert.AreEqual(36d, item.Height);
        Assert.AreSame(tabs, bar.Tabs);
    }

    [TestMethod]
    public void AcceptsNativeTabs()
    {
        var tabs = typeof(Bar).GetProperty(nameof(Bar.Tabs))!;
        Assert.IsTrue(tabs.CanWrite);
        Assert.IsTrue(tabs.PropertyType.IsAssignableFrom(typeof(System.Windows.Controls.TabControl)));
    }

    [TestMethod]
    public void ExposesNativeCommands()
    {
        Assert.IsNotNull(typeof(Bar).GetProperty(nameof(Bar.Search))!.PropertyType.GetEvent("QuerySubmitted"));
        Assert.IsNotNull(typeof(Bar).GetProperty(nameof(Bar.QuickAction))!.PropertyType.GetEvent("Click"));
    }
}
