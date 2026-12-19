---
title: Layout resources
description: Tune FluentX’s default title-bar geometry through application resources before the controls are constructed.
---

FluentX reads optional numeric resources when a `CommandBar` or `CommandSearch` is constructed. Values are device-independent pixels. Set them before creating the window; existing instances do not reload them.

## Defaults

| Resource key | Default | Meaning |
| --- | ---: | --- |
| `FluentXTitleBarHeight` | 56 | Overall title-bar height |
| `FluentXTitleBarControlHeight` | 36 | Search, action and compact-button height |
| `FluentXTitleBarIconSize` | 16 | Icon glyph size |
| `FluentXTitleBarOuterPadding` | 12 | Outer leading and trailing padding |
| `FluentXTitleBarControlSpacing` | 8 | Gap beside controls |
| `FluentXTitleBarCompactSpacing` | 4 | Compact/tab spacing |
| `FluentXTitleBarSectionSpacing` | 16 | Space reserved around the centered search region |
| `FluentXCommandBarMinWidth` | 160 | Width below which search becomes compact |
| `FluentXCommandBarMaxWidth` | 440 | Maximum search width |

Keep control height below title-bar height and keep the minimum width below the maximum width.

## WPF

Use `sys:Double` resources in `App.xaml`:

~~~xml
<Application.Resources>
    <ResourceDictionary
        xmlns:sys="clr-namespace:System;assembly=mscorlib">
        <sys:Double x:Key="FluentXTitleBarHeight">60</sys:Double>
        <sys:Double x:Key="FluentXCommandBarMaxWidth">520</sys:Double>
        <sys:Double x:Key="FluentXCommandBarMinWidth">180</sys:Double>
    </ResourceDictionary>
</Application.Resources>
~~~

This is a global application decision. If only one window needs a different geometry, prefer a local layout around the control instead of changing global resources.

## WinUI 3

Use `x:Double` resources in application resources:

~~~xml
<Application.Resources>
    <ResourceDictionary
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
        <x:Double x:Key="FluentXTitleBarHeight">60</x:Double>
        <x:Double x:Key="FluentXCommandBarMaxWidth">520</x:Double>
        <x:Double x:Key="FluentXCommandBarMinWidth">180</x:Double>
    </ResourceDictionary>
</Application.Resources>
~~~

Place these values alongside your other application-level resources, before the first window is constructed.

## When to use overrides

Use resources when you have a measured, application-wide reason:

- a brand system has a different title-bar rhythm;
- your native tab headers need a wider minimum;
- your app has a known compact breakpoint;
- you are matching another shell surface across several windows.

Do not use resource overrides to compensate for a local template margin. First inspect the layout with the [gallery inspector](../guides/layout-inspector.md) and check the native WPF UI or WinUI control template.
