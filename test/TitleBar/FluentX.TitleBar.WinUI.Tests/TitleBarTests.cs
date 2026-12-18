using Microsoft.VisualStudio.TestTools.UnitTesting;
using Bar = FluentX.TitleBar.WinUI.CommandBar;

namespace FluentX.Tests.WinUI;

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

    [TestMethod]
    public void FullHeightIsBindable()
    {
        var option = typeof(Bar).GetProperty(nameof(Bar.FullHeightTabs))!;
        Assert.AreEqual(typeof(bool), option.PropertyType);
        Assert.IsTrue(option.CanWrite);
        Assert.AreEqual(typeof(Microsoft.UI.Xaml.DependencyProperty),
            typeof(Bar).GetField(nameof(Bar.FullHeightTabsProperty))!.FieldType);
    }

    [TestMethod]
    public void AcceptsNativeTabs()
    {
        var tabs = typeof(Bar).GetProperty(nameof(Bar.Tabs))!;
        Assert.IsTrue(tabs.CanWrite);
        Assert.IsTrue(tabs.PropertyType.IsAssignableFrom(typeof(Microsoft.UI.Xaml.Controls.TabView)));
    }

    [TestMethod]
    public void ExposesNativeCommands()
    {
        Assert.IsNotNull(typeof(Bar).GetProperty(nameof(Bar.Search))!.PropertyType.GetEvent("QuerySubmitted"));
        Assert.IsNotNull(typeof(Bar).GetProperty(nameof(Bar.QuickAction))!.PropertyType.GetEvent("Click"));
    }
}
