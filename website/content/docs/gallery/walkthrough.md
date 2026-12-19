---
title: Gallery walkthrough
description: Explore the WPF and WinUI 3 samples that exercise the title-bar features together.
---

The repository galleries are executable documentation. They expose the states that are easiest to misunderstand in a static code example: narrow-window compact search, tab height, quick-action placement, theme transitions and layout diagnostics.

## Launch a gallery

Build once, then run without rebuilding:

~~~powershell
./scripts/tools.ps1
task build CONFIG=Debug
task gallery:wpf CONFIG=Debug
# or
task gallery:winui CONFIG=Debug
~~~

The gallery starts with tabs, search and the quick action visible.

## Five-minute walkthrough

1. Press `Ctrl+K`, type `Iris`, and press Enter. The title bar changes its palette.
2. Move the quick action between Before Minimize, Left of Search and Right of Search.
3. Toggle **No tabs**. Notice that the command group recenters around the space that is still available.
4. Narrow the window until search becomes a compact button. Open it and submit the same command.
5. Toggle **Full-height tabs** and compare the native tab headers with the default bottom-aligned strip.
6. Enable **Layout inspector** before changing margins or resources.

## Existing gallery captures

The screenshot workflow captures the gallery states manually on Windows. The current committed captures are useful for comparing a change before and after implementation:

![WPF gallery overview](https://raw.githubusercontent.com/RuchirChawdhry/FluentX/main/screenshots/gallery/wpf/overview.png)

- [WPF gallery screenshots](https://github.com/RuchirChawdhry/FluentX/tree/main/screenshots/gallery/wpf)
- [WinUI gallery screenshots](https://github.com/RuchirChawdhry/FluentX/tree/main/screenshots/gallery/winui)
- [WPF gallery source](https://github.com/RuchirChawdhry/FluentX/tree/main/samples/FluentX.Gallery.Wpf)
- [WinUI gallery source](https://github.com/RuchirChawdhry/FluentX/tree/main/samples/FluentX.Gallery.WinUI)

The gallery command parser intentionally recognizes only a small palette. Replace it with your own application’s command registry when you copy the pattern.
