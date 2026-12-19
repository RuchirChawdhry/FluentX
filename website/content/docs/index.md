---
title: FluentX
description: Opinionated title-bar components for Windows desktop applications built with WPF or WinUI 3.
---

FluentX gives Windows desktop apps a tall, centered title bar without taking ownership of the application’s navigation or command logic. The framework-native controls remain yours; FluentX composes them into a consistent title-bar surface.

The repository ships two independent NuGet packages:

| Package | Framework | Native host integration |
| --- | --- | --- |
| `FluentX.TitleBar.Wpf` | WPF on .NET 10 | WPF UI `FluentWindow` and native caption area |
| `FluentX.TitleBar.WinUI` | WinUI 3 on .NET 10 | Windows App SDK `Window` and native `TitleBar` |

Both packages expose the same core ideas:

- a 56 DIP title bar with an optional logo and native tabs;
- centered command search that becomes a compact button when the window is narrow;
- a quick-action button that can sit beside search or before Minimize;
- optional full-height tabs, theme-aware backgrounds and an Aero material;
- `Ctrl+K`-friendly focus through `Bar.FocusSearch()`;
- independent `CommandSearch` and `QuickActionButton` controls for layouts that do not need the complete title bar.

## Choose a path

- New to the repository? Start with [installation](./getting-started/installation.md).
- Building a WPF app? Follow the [WPF quickstart](./getting-started/wpf.md).
- Building a WinUI 3 app? Follow the [WinUI quickstart](./getting-started/winui.md).
- Already installed? Wire [commands and search](./guides/commands-and-search.md), then add [tabs and layout](./guides/tabs-and-layout.md).
- Debugging alignment? Use the [layout inspector](./guides/layout-inspector.md) in the gallery.

## A small, complete mental model

FluentX supplies the title-bar composition and forwards the useful native controls. Your application still decides what a submitted query means, which document a tab represents, and what the quick action does.

~~~text
your window
└── FluentX CommandBar
    ├── your logo/menu
    ├── your native tabs
    ├── FluentX command search → your QuerySubmitted handler
    └── FluentX quick action   → your Click or Command
~~~

The [gallery apps](./gallery/walkthrough.md) are the most complete executable examples in the repository.
