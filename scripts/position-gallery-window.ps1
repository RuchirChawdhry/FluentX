#requires -Version 7.0
param([Parameter(Mandatory)][long]$WindowHandle)

$ErrorActionPreference = 'Stop'
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;

public static class FluentXCaptureWindow
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Rect
    {
        public int Left, Top, Right, Bottom;
        public int Width => Right - Left;
        public int Height => Bottom - Top;
        public override string ToString() => $"({Left},{Top})–({Right},{Bottom}) {Width}x{Height}";
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct MonitorInfo
    {
        public int Size;
        public Rect Monitor, Work;
        public int Flags;
    }

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr value);
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool GetWindowRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")]
    public static extern IntPtr MonitorFromWindow(IntPtr window, uint flags);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);
}
'@

# Use physical screen coordinates for both the window and monitor bounds.
$oldDpiContext = [FluentXCaptureWindow]::SetThreadDpiAwarenessContext([IntPtr](-4))
if ($oldDpiContext -eq [IntPtr]::Zero) { throw 'Cannot set per-monitor DPI awareness' }
try {
    $hwnd = [IntPtr]$WindowHandle
    $before = [FluentXCaptureWindow+Rect]::new()
    if (![FluentXCaptureWindow]::GetWindowRect($hwnd, [ref]$before)) { throw 'Cannot read gallery window bounds' }
    $monitor = [FluentXCaptureWindow]::MonitorFromWindow($hwnd, 2) # MONITOR_DEFAULTTONEAREST
    $info = [FluentXCaptureWindow+MonitorInfo]::new()
    $info.Size = [Runtime.InteropServices.Marshal]::SizeOf($info)
    if (![FluentXCaptureWindow]::GetMonitorInfo($monitor, [ref]$info)) { throw 'Cannot read capture monitor bounds' }
    $work = $info.Work
    Write-Host "Gallery before: $before; monitor work area: $work"
    if ($before.Width -gt $work.Width -or $before.Height -gt $work.Height) {
        throw 'Gallery is larger than the runner desktop work area; refusing to publish a clipped capture.'
    }
    $left = $work.Left + [int][Math]::Floor(($work.Width - $before.Width) / 2)
    $top = $work.Top + [int][Math]::Floor(($work.Height - $before.Height) / 2)
    # SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE: preserve the tested layout and focus.
    if (![FluentXCaptureWindow]::SetWindowPos($hwnd, [IntPtr]::Zero, $left, $top, 0, 0, 0x15)) {
        throw 'Cannot position gallery fully onscreen'
    }
    $after = [FluentXCaptureWindow+Rect]::new()
    if (![FluentXCaptureWindow]::GetWindowRect($hwnd, [ref]$after) -or
        $after.Left -lt $work.Left -or $after.Top -lt $work.Top -or
        $after.Right -gt $work.Right -or $after.Bottom -gt $work.Bottom) {
        throw "Gallery is still clipped: $after; monitor work area: $work"
    }
    Write-Host "Gallery after: $after"
} finally {
    $null = [FluentXCaptureWindow]::SetThreadDpiAwarenessContext($oldDpiContext)
}
