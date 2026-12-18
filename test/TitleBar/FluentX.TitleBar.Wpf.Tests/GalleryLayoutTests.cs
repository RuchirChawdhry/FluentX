using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Automation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Windows.Win32;
using Windows.Win32.Foundation;

namespace FluentX.Tests.Wpf;

// Desktop-only tests run explicitly through task test:layout.
[TestClass]
public sealed class GalleryLayoutTests
{
    [TestMethod]
    [DataRow("Wpf", 36)]
    [DataRow("WinUI", 32)]
    public void SwitchTabHeight(string framework, int standardHeight)
    {
        var output = new DirectoryInfo(AppContext.BaseDirectory);
        var name = $"FluentX.Gallery.{framework}";
        var pivot = output.Name + (framework == "WinUI" ? "_win-x64" : "");
        var exe = Path.Combine(output.Parent!.Parent!.FullName, name, pivot, name + ".exe");
        using var app = Process.Start(exe)!;
        try
        {
            Assert.IsTrue(SpinWait.SpinUntil(() =>
            {
                app.Refresh();
                return app.MainWindowHandle != IntPtr.Zero;
            }, 10000), $"No window for {name}");
            var hwnd = app.MainWindowHandle;
            uint dpi = PInvoke.GetDpiForWindow(new HWND(hwnd));
            Assert.AreNotEqual(0u, dpi);
            var window = AutomationElement.FromHandle(hwnd);
            AutomationElement? Find(string label) => window.FindFirst(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.NameProperty, label));
            Assert.IsTrue(SpinWait.SpinUntil(() => Find("Full-height tabs") != null, 10000));
            var toggle = (TogglePattern)Find("Full-height tabs")!.GetCurrentPattern(TogglePattern.Pattern);
            var tab = Find("Commands")!;
            var selection = (SelectionItemPattern)tab.GetCurrentPattern(SelectionItemPattern.Pattern);
            selection.Select();

            void CheckHeight(int dips)
            {
                double expected = dips * dpi / 96d;
                Assert.IsTrue(SpinWait.SpinUntil(() =>
                    Math.Abs(tab.Current.BoundingRectangle.Height - expected) <= 1 &&
                    selection.Current.IsSelected, 5000),
                    $"{framework} at {dpi} DPI expected {expected}px, got {tab.Current.BoundingRectangle.Height}px");
            }

            CheckHeight(standardHeight);
            toggle.Toggle();
            CheckHeight(56);
            var noTabs = (TogglePattern)Find("No tabs")!.GetCurrentPattern(TogglePattern.Pattern);
            noTabs.Toggle();
            Assert.IsTrue(SpinWait.SpinUntil(() =>
                (Find("Overview") is not { } overview || overview.Current.IsOffscreen) &&
                !Find("Full-height tabs")!.Current.IsEnabled, 5000));
            Assert.IsFalse(Find("Quick action")!.Current.IsOffscreen);
            Assert.IsFalse(Find("Search or run a command")!.Current.IsOffscreen);
            noTabs.Toggle();
            CheckHeight(56);
            toggle.Toggle();
            CheckHeight(standardHeight);
        }
        finally
        {
            if (!app.HasExited) app.CloseMainWindow();
        }
    }
}
