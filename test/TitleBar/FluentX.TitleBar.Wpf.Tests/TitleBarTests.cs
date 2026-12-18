using Microsoft.VisualStudio.TestTools.UnitTesting;
using Bar = FluentX.TitleBar.Desktop.CommandBar;

namespace FluentX.Tests.Wpf;

[TestClass]
public sealed class TitleBarTests
{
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
