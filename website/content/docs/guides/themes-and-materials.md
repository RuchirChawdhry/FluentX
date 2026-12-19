---
title: Themes and materials
description: Keep FluentX readable in light, dark and Windows contrast themes while adding an optional Aero-inspired surface.
---

FluentX inherits the host application’s theme. Leave `Background` unset when the host surface is the right answer; set a theme-aware brush when the title bar needs a distinct accent.

## Standard and Aero materials

The default material is `TitleBarMaterial.Standard`. The optional Aero material adds a translucent tint, reflections and a caption highlight. It does not replace the Windows compositor or change the window backdrop.

~~~xml
<fx:CommandBar
    Material="Aero"
    Background="Transparent" />
~~~

Or switch materials at runtime:

~~~csharp
Bar.Material = TitleBarMaterial.Aero;
Bar.Background = Brushes.Transparent;

// Restore the normal host surface.
Bar.Material = TitleBarMaterial.Standard;
~~~

Aero works best when the title row and its ancestors are transparent, while the document body has an opaque background.

## WPF theme-aware brushes

Use `DynamicResource` so the title bar follows a resource update:

~~~xml
<fx:CommandBar
    Background="{DynamicResource IrisBrush}" />
~~~

The application can update `IrisBrush` when the WPF UI theme changes. For automatic Windows theme watching, use the WPF UI watcher once per window:

~~~csharp
Wpf.Ui.Appearance.SystemThemeWatcher.Watch(
    this,
    Wpf.Ui.Controls.WindowBackdropType.None);

Closed += (_, _) =>
    Wpf.Ui.Appearance.SystemThemeWatcher.UnWatch(this);
~~~

For acrylic, set `WindowBackdropType="Acrylic"` on the extended `FluentWindow` and keep the FluentX title row transparent.

## WinUI 3 theme dictionaries

Put both light and dark values in the application’s theme dictionaries:

~~~xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.ThemeDictionaries>
            <ResourceDictionary x:Key="Light">
                <SolidColorBrush x:Key="IrisBrush" Color="#DFE6FF" />
            </ResourceDictionary>
            <ResourceDictionary x:Key="Default">
                <SolidColorBrush x:Key="IrisBrush" Color="#293352" />
            </ResourceDictionary>
            <ResourceDictionary x:Key="HighContrast">
                <SolidColorBrush
                    x:Key="IrisBrush"
                    Color="{ThemeResource SystemColorButtonFaceColor}" />
            </ResourceDictionary>
        </ResourceDictionary.ThemeDictionaries>
    </ResourceDictionary>
</Application.Resources>
~~~

Reference it with `ThemeResource`:

~~~xml
<fx:CommandBar Background="{ThemeResource IrisBrush}" />
~~~

Use `RequestedTheme` on the host root when the app explicitly chooses light or dark. Leave it at its default to follow Windows.

For desktop acrylic, set the window backdrop after initialization:

~~~csharp
SystemBackdrop = new Microsoft.UI.Xaml.Media.DesktopAcrylicBackdrop();
Bar.Attach(this);
~~~

## Contrast-theme rules

Windows contrast themes take precedence over decoration. Keep these rules in mind:

- use semantic foreground resources for text and selected tabs;
- avoid a fixed light or dark foreground against a dynamic background;
- test the title bar with both the command bar and quick action visible;
- leave the background unset if a custom tint is not essential.

The galleries include System, Light, Dark, palette and Aero choices so you can compare the same layout across themes.
