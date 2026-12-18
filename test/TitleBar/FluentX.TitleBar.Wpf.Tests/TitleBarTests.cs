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

