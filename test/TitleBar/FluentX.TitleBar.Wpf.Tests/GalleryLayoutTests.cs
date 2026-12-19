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
    [DataRow("WinUI", 36)]
    public void AddNewTab(string framework, int standardHeight) =>
        WithGallery(framework, (window, dpi) =>
        {
            AutomationElement? Find(string label) => window.FindFirst(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.NameProperty, label));
            Assert.IsTrue(SpinWait.SpinUntil(() => Find("Full-height tabs") != null, 10000));
            var toggle = (TogglePattern)Find("Full-height tabs")!.GetCurrentPattern(TogglePattern.Pattern);
            AutomationElement? AddButton() => window.FindFirst(TreeScope.Descendants,
                framework == "WinUI"
                    ? new PropertyCondition(AutomationElement.AutomationIdProperty, "AddButton")
                    : new PropertyCondition(AutomationElement.NameProperty, "New tab"));
            var showAdd = (TogglePattern)Find("New tab button")!.GetCurrentPattern(TogglePattern.Pattern);
            Assert.IsTrue(SpinWait.SpinUntil(() => AddButton()?.Current.IsOffscreen == false, 3000));
            showAdd.Toggle();
            Assert.IsTrue(SpinWait.SpinUntil(() => AddButton()?.Current.IsOffscreen != false, 3000));
            showAdd.Toggle();
            var noTabs = (TogglePattern)Find("No tabs")!.GetCurrentPattern(TogglePattern.Pattern);
            noTabs.Toggle();
            Assert.IsTrue(SpinWait.SpinUntil(() =>
                (Find("Overview") is not { } overview || overview.Current.IsOffscreen) &&
                !Find("Full-height tabs")!.Current.IsEnabled &&
                !Find("New tab button")!.Current.IsEnabled &&
                AddButton()?.Current.IsOffscreen != false, 5000));
            noTabs.Toggle();
            foreach (int index in new[] { 1, 2 })
            {
                if (index == 2) toggle.Toggle();
                Assert.IsTrue(SpinWait.SpinUntil(() => AddButton()?.Current.IsOffscreen == false, 3000));
                ((InvokePattern)AddButton()!.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
                Assert.IsTrue(SpinWait.SpinUntil(() =>
                    Find($"Tab {index}") is { } created &&
                    created.TryGetCurrentPattern(SelectionItemPattern.Pattern, out var pattern) &&
                    ((SelectionItemPattern)pattern).Current.IsSelected &&
                    Math.Abs(created.Current.BoundingRectangle.Height -
                        (index == 1 ? standardHeight : 56) * dpi / 96d) <= 1, 5000), $"Tab {index}");
            }
        });

    [TestMethod]
    [DataRow("Wpf", 36)]
    [DataRow("WinUI", 36)]
    public void SwitchTabHeight(string framework, int standardHeight) =>
        WithGallery(framework, (window, dpi) =>
        {
            AutomationElement? Find(string label) => window.FindFirst(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.NameProperty, label));
            Assert.IsTrue(SpinWait.SpinUntil(() => Find("Full-height tabs") != null, 10000));
            var toggle = (TogglePattern)Find("Full-height tabs")!.GetCurrentPattern(TogglePattern.Pattern);
            var tab = Find("Commands")!;
            var logo = Find("Application menu")!;
            Assert.IsTrue(logo.Current.BoundingRectangle.Right <= Find("Overview")!.Current.BoundingRectangle.Left);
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

            void Position(string label) => Choose(window, "Quick action placement", label);
            Choose(window, "Logo left click", "Left · None");
            Choose(window, "Logo right click", "Right · None");
            Assert.IsTrue(SpinWait.SpinUntil(() =>
                Find("Application menu")?.Current.IsOffscreen != false &&
                Find("Application logo")?.Current.IsOffscreen != false, 3000));
            Choose(window, "Logo left click", "Left · Action");
            Assert.IsTrue(SpinWait.SpinUntil(() => Find("Application logo")?.Current.IsOffscreen == false, 3000));
            Choose(window, "Logo right click", "Right · Menu");
            Assert.IsTrue(SpinWait.SpinUntil(() => Find("Application menu")?.Current.IsOffscreen == false, 3000));

            foreach (bool left in new[] { true, false })
            {
                Position(left ? "Left of search" : "Right of search");
                Assert.IsTrue(SpinWait.SpinUntil(() =>
                {
                    if (Find("Quick action") is not { } visible || visible.Current.IsOffscreen) return false;
                    var action = visible.Current.BoundingRectangle;
                    if (Find("Search or run a command") is not { } box || box.Current.IsOffscreen) return false;
                    var search = box.Current.BoundingRectangle;
                    double gap = left ? search.Left - action.Right : action.Left - search.Right;
                    return Math.Abs(gap - 8 * dpi / 96d) <= 1;
                }, 3000));
            }
            var showAction = (TogglePattern)Find("Quick action button")!.GetCurrentPattern(TogglePattern.Pattern);
            showAction.Toggle();
            Assert.IsTrue(SpinWait.SpinUntil(() =>
                Find("Quick action") is not { } button || button.Current.IsOffscreen, 3000));
            Assert.IsTrue(SpinWait.SpinUntil(() => Find("Search or run a command")?.Current.IsOffscreen == false, 3000));
            showAction.Toggle();
            Position("Before Minimize");
            Assert.IsTrue(SpinWait.SpinUntil(() => Find("Quick action")?.Current.IsOffscreen == false, 3000));
            ((InvokePattern)Find("Quick action")!.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
            Assert.IsTrue(SpinWait.SpinUntil(() => Find("Title bar color set to Mint.") != null, 3000));
            noTabs.Toggle();
            CheckHeight(56);
            toggle.Toggle();
            CheckHeight(standardHeight);
        });

    [TestMethod]
    [DataRow("Wpf")]
    [DataRow("WinUI")]
    public void AeroThemeSwitch(string framework) =>
        WithGallery(framework, (window, dpi) =>
        {
            AutomationElement? Find(string name) => window.FindFirst(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.NameProperty, name));
            void Pick(string name, string message, string theme)
            {
                Assert.IsTrue(SpinWait.SpinUntil(() => Find(name) != null, 5000), name);
                ((InvokePattern)Find(name)!.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
                Assert.IsTrue(SpinWait.SpinUntil(() => Find(message) != null &&
                    Find(theme) is { } radio &&
                    ((SelectionItemPattern)radio.GetCurrentPattern(SelectionItemPattern.Pattern)).Current.IsSelected,
                    5000), message);
                var action = Find("Quick action")!.Current.BoundingRectangle;
                Assert.AreEqual(36 * dpi / 96d, action.Width, 1d);
                Assert.IsFalse(Find("Search or run a command")!.Current.IsOffscreen);
            }
            Pick("Aero Light", "Aero Light applied.", "Light");
            Pick("Aero Dark", "Aero Dark applied.", "Dark");
            Pick("Mint", "Title bar color set to Mint.", "Dark");
        });

    [TestMethod]
    [DataRow("Wpf")]
    [DataRow("WinUI")]
    public void IndependentComponents(string framework) =>
        WithGallery(framework, (window, dpi) =>
        {
            AutomationElement? Find(string label) => window.FindFirst(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.NameProperty, label));
            bool Visible(string label) => Find(label)?.Current.IsOffscreen == false;
            void Toggle(string label) => ((TogglePattern)Find(label)!.GetCurrentPattern(TogglePattern.Pattern)).Toggle();
            void Check(bool search, bool action) =>
                Assert.IsTrue(SpinWait.SpinUntil(() =>
                    Visible("Search or run a command") == search &&
                    Visible("Quick action") == action &&
                    window.FindFirst(TreeScope.Descendants, new PropertyCondition(
                        AutomationElement.AutomationIdProperty, "Compact"))?.Current.IsOffscreen != false &&
                    Visible("Overview"), 5000), $"Search={search}, action={action}");

            Check(true, true);
            Toggle("Command bar");
            Check(false, true);
            ((InvokePattern)Find("Quick action")!.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
            Assert.IsTrue(SpinWait.SpinUntil(() => Visible("Title bar color set to Mint."), 3000));
            Toggle("Quick action button");
            Check(false, false);
            Toggle("Command bar");
            Check(true, false);
            Toggle("Quick action button");
            Check(true, true);
        });

    private static void Choose(AutomationElement window, string control, string label)
    {
        var combo = window.FindFirst(TreeScope.Descendants,
            new PropertyCondition(AutomationElement.NameProperty, control))!;
        var popup = (ExpandCollapsePattern)combo.GetCurrentPattern(ExpandCollapsePattern.Pattern);
        popup.Expand();
        var condition = new AndCondition(
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.ListItem),
            new PropertyCondition(AutomationElement.NameProperty, label));
        AutomationElement? item = null;
        Assert.IsTrue(SpinWait.SpinUntil(() =>
            (item = combo.FindFirst(TreeScope.Descendants, condition)) != null, 3000), label);
        ((SelectionItemPattern)item!.GetCurrentPattern(SelectionItemPattern.Pattern)).Select();
        if (popup.Current.ExpandCollapseState == ExpandCollapseState.Expanded) popup.Collapse();
    }

    [TestMethod]
    [DataRow("Wpf")]
    [DataRow("WinUI")]
    public void TitleBarAlignment(string framework) =>
        WithGallery(framework, (window, dpi) =>
        {
            AutomationElement? Find(string label) => window.FindFirst(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.NameProperty, label));
            double scale = dpi / 96d;
            bool Near(double a, double b) => Math.Abs(a - b) <= Math.Max(1, scale);
            void Toggle(string name)
            {
                AutomationElement? control = null;
                Assert.IsTrue(SpinWait.SpinUntil(() => (control = Find(name)) != null, 3000), name);
                ((TogglePattern)control!.GetCurrentPattern(TogglePattern.Pattern)).Toggle();
            }
            string report = "";
            void Check(int side, bool tabs, bool full, bool actionVisible)
            {
                Assert.IsTrue(SpinWait.SpinUntil(() =>
                {
                    if (Find("Search or run a command") is not { } box || box.Current.IsOffscreen ||
                        Find("Application menu") is not { } logo) return false;
                    var search = box.Current.BoundingRectangle;
                    var menu = logo.Current.BoundingRectangle;
                    var frame = window.Current.BoundingRectangle;
                    double center = search.Top + search.Height / 2;
                    report = $"frame={frame} search={search} logo={menu}";
                    if (!Near(search.Left + search.Width / 2, frame.Left + frame.Width / 2) ||
                        !Near(center, menu.Top + menu.Height / 2)) return false;
                    var button = Find("Quick action");
                    if ((button?.Current.IsOffscreen == false) != actionVisible) return false;
                    double first = search.Left;
                    if (actionVisible)
                    {
                        var action = button!.Current.BoundingRectangle;
                        report += $" action={action}";
                        double gap = side < 0 ? search.Left - action.Right : action.Left - search.Right;
                        if (!Near(center, action.Top + action.Height / 2) || gap < 0 ||
                            (side != 0 && !Near(gap, 8 * scale))) return false;
                        first = Math.Min(first, action.Left);
                        if (framework == "WinUI" && side == 0 &&
                            (Find("Minimize") is not { } caption ||
                            !Near(caption.Current.BoundingRectangle.Left - action.Right, 12 * scale)))
                            return false;
                    }
                    if (!tabs) return Find("Overview")?.Current.IsOffscreen != false;
                    if (Find("Overview") is not { } tab || Find("Commands") is not { } next) return false;
                    var bounds = tab.Current.BoundingRectangle;
                    report += $" tab={bounds}";
                    var addButton = framework == "Wpf" ? Find("New tab") :
                        window.FindFirst(TreeScope.Descendants,
                            new PropertyCondition(AutomationElement.AutomationIdProperty, "AddButton"));
                    if (addButton is null) return false;
                    var plus = addButton.Current.BoundingRectangle;
                    report += $" plus={plus}";
                    // UI Automation includes curved shoulders on the selected WinUI tab.
                    // Recover its equal-width layout slot using the adjacent unselected tab.
                    double slotLeft = next.Current.BoundingRectangle.Left - next.Current.BoundingRectangle.Width;
                    return Near(slotLeft - menu.Right, 8 * scale) &&
                        Near(bounds.Height, (full ? 56 : 36) * scale) &&
                        Near(plus.Width, 36 * scale) && Near(plus.Height, 36 * scale) &&
                        Near(plus.Top + plus.Height / 2, bounds.Top + bounds.Height / 2) &&
                        next.Current.BoundingRectangle.Right <= plus.Left && plus.Right <= first &&
                        Near(bounds.Bottom, center + 28 * scale) &&
                        (!full || Near(bounds.Top, center - 28 * scale));
                }, 5000), $"{framework}, placement {side}, tabs {tabs}, full {full}, action {actionVisible}: {report}");
            }

            Check(0, true, false, true);
            Toggle("Full-height tabs");
            Check(0, true, true, true);
            Toggle("No tabs");
            Check(0, false, false, true);
            foreach (int side in new[] { -1, 1 })
            {
                Choose(window, "Quick action placement", side < 0 ? "Left of search" : "Right of search");
                Check(side, false, false, true);
            }
            Toggle("Quick action button");
            Check(0, false, false, false);

            Toggle("Quick action button");
            Choose(window, "Quick action placement", "Left of search");
            Toggle("No tabs");
            Assert.IsTrue(SpinWait.SpinUntil(() => Find("Overview")?.Current.IsOffscreen == false, 3000));
            AutomationElement? Add() => framework == "Wpf" ? Find("New tab") :
                window.FindFirst(TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.AutomationIdProperty, "AddButton"));
            Assert.IsTrue(SpinWait.SpinUntil(() => Add()?.Current.IsOffscreen == false, 3000));
            ((InvokePattern)Add()!.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
            Assert.IsTrue(SpinWait.SpinUntil(() =>
            {
                if (Find("Tab 1") == null || Add() is not { } add ||
                    Find("Quick action") is not { } action || Find("Search commands") is not { } compact ||
                    compact.Current.IsOffscreen) return false;
                var button = action.Current.BoundingRectangle;
                var search = compact.Current.BoundingRectangle;
                report = $"add={add.Current.BoundingRectangle} action={button} compact={search}";
                return add.Current.BoundingRectangle.Right <= button.Left &&
                    Near(search.Left - button.Right, 8 * scale) && Near(search.Width, 36 * scale);
            }, 5000), $"Compact layout {framework}: {report}");
        });

    private static void WithGallery(string framework, Action<AutomationElement, uint> check)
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
            check(window, dpi);
        }
        finally
        {
            if (!app.HasExited) app.CloseMainWindow();
        }
    }
}
