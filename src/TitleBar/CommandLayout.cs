using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("FluentX.TitleBar.Wpf.Tests")]
[assembly: InternalsVisibleTo("FluentX.TitleBar.WinUI.Tests")]

namespace FluentX.TitleBar;

internal static class CommandLayout
{
    public static double Width(double window, double left, double right, double extra = 0) =>
        Math.Clamp(window - extra - 2 * (Math.Max(left, right) + 12), 0, 440);
}
