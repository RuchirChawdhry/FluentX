---
title: Troubleshooting
description: Start with the host framework and native resources when FluentX does not look or behave as expected.
---

## WPF styles look wrong

Check these in order:

1. The window derives from `Wpf.Ui.Controls.FluentWindow`.
2. `ExtendsContentIntoTitleBar` is `True`.
3. `App.xaml` merges both `ThemesDictionary` and `ControlsDictionary`.
4. The title-bar row is auto-sized and the application body is in the next row.
5. No local `TabControl` template is overriding the native header dimensions.

The [WPF quickstart](../getting-started/wpf.md) is the smallest known-good configuration.

## WinUI does not attach

Call `Bar.Attach(this)` after `InitializeComponent()`. The call belongs in the window constructor after the XAML field exists.

Also verify that:

- `XamlControlsResources` is merged in `App.xaml`;
- the namespace is `using:FluentX.TitleBar.WinUI`;
- the app targets x64 when following the repository gallery;
- the required Windows App Runtime is installed for an unpackaged app.

## Search becomes a button

That is intentional. FluentX switches to compact mode when the available width is below the minimum resource. Call `Bar.FocusSearch()` to open the full field. Do not force a fixed width onto the compact control.

If the breakpoint is wrong, inspect the measured tab and action widths before changing `FluentXCommandBarMinWidth`.

## Full-height tabs do not fill the bar

Try the gallery’s native configuration first:

- WinUI: a native `TabView` inside `CommandBar.Tabs`;
- WPF: a `TabControl` with a header-only `TabPanel` template.

Local styles, custom templates and explicit minimum heights can defeat the full-height setters. Use the [layout inspector](../guides/layout-inspector.md) to find the first unexpected inset.

## The tint has poor contrast

Leave `Background` unset to return to the host surface, or supply light/dark values through `DynamicResource` or `ThemeResource`. Windows contrast themes can override the decoration, so test with contrast enabled instead of treating a normal-theme screenshot as proof of accessibility.

## Package or XAML startup failures

Build the package and the consuming sample from the same configuration and check the package contents. WinUI includes compiled XAML beside the package’s target framework files; a missing or incorrectly packaged XBF is a packaging problem, not a missing view-model binding.

Use the sample applications as the reference before adding custom URI or resource workarounds.
