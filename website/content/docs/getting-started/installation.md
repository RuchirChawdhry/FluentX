---
title: Installation
description: Install the framework-specific FluentX package and prepare a Windows desktop project.
---

## Requirements

FluentX currently targets:

- Windows x64 desktop development;
- .NET SDK `10.0.405` from the repository’s `global.json`;
- `net10.0-windows10.0.26100.0` for the application and package;
- a Windows 10/11 baseline compatible with `10.0.19041.0`;
- Windows App SDK `2.7.2` for WinUI 3 applications.

Use the package that matches your UI framework. Do not reference both title-bar packages from one application.

## Add a package

### WPF

~~~powershell
dotnet add package FluentX.TitleBar.Wpf
~~~

The WPF package brings its WPF UI dependency with it. You still merge WPF UI’s theme and control dictionaries in `App.xaml`; the [WPF quickstart](./wpf.md) shows the complete setup.

### WinUI 3

~~~powershell
dotnet add package FluentX.TitleBar.WinUI
~~~

The WinUI package uses the Windows App SDK title-bar APIs. Add `XamlControlsResources` to your application resources and call `Bar.Attach(this)` after the window has initialized. The [WinUI quickstart](./winui.md) shows both pieces.

The repository’s WinUI gallery is an unpackaged x64 application. If that sample does not launch, install the Windows App Runtime matching the project instead of debugging the FluentX XAML first.

## Build FluentX from source

From the repository root on Windows, initialize the pinned local tools and build the solution:

~~~powershell
./scripts/tools.ps1
task build CONFIG=Release
task pack CONFIG=Release
./scripts/verify-packages.ps1 -Configuration Release
~~~

Generated output belongs under `.artifacts`. Release packages are written to `.artifacts/package/release`.

The repository intentionally separates build, test and pack. `task test:wpf` and `task test:winui` reuse existing binaries; they do not build the projects for you.

## Which package should I choose?

| If your window derives from… | Use… | First code change |
| --- | --- | --- |
| `Wpf.Ui.Controls.FluentWindow` | `FluentX.TitleBar.Wpf` | Set `ExtendsContentIntoTitleBar="True"` |
| WinUI 3 `Window` | `FluentX.TitleBar.WinUI` | Call `Bar.Attach(this)` after `InitializeComponent()` |

After installation, continue with the [WPF](./wpf.md) or [WinUI 3](./winui.md) quickstart.
