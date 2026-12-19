---
title: CommandBar reference
description: Public controls, properties and events exposed by the FluentX title-bar packages.
---

The two packages keep the public surface intentionally small. The title bar is a composition point for native controls, not a replacement application shell.

## Namespaces

| Framework | XAML namespace | C# namespace |
| --- | --- | --- |
| WPF | `clr-namespace:FluentX.TitleBar.Desktop;assembly=FluentX.TitleBar.Wpf` | `FluentX.TitleBar.Desktop` |
| WinUI 3 | `using:FluentX.TitleBar.WinUI` | `FluentX.TitleBar.WinUI` |

## CommandBar

| Member | Type | Purpose |
| --- | --- | --- |
| `Tabs` | `UIElement?` | Hosts your native tab strip |
| `Search` | native `AutoSuggestBox` | Accesses the command input and its events |
| `QuickAction` | native `Button` | Accesses the lightning action |
| `FocusSearch()` | method | Focuses the full search field or opens its compact popup |
| `FullHeightTabs` | `bool` | Makes supported tabs fill the 56 DIP bar |
| `QuickActionPlacement` | enum | Places the action relative to search and caption controls |
| `IsCommandBarVisible` | `bool` | Shows or hides the command surface |
| `IsQuickActionVisible` | `bool` | Shows or hides the quick action |
| `Material` | `TitleBarMaterial` | Selects Standard or Aero decoration |
| `Background` | framework brush | Tints the title bar while preserving the host theme |

Typical setup:

~~~csharp
Bar.Search.QuerySubmitted += OnQuerySubmitted;
Bar.QuickAction.Click += OnQuickAction;
Bar.QuickActionPlacement = QuickActionPlacement.RightOfSearch;
Bar.FullHeightTabs = true;
~~~

## QuickActionPlacement

The enum has four values:

| Value | Behavior |
| --- | --- |
| `BeforeMinimize` | Default. Places the action in the trailing title-bar area before the native caption controls |
| `LeftOfSearch` | Places the action before the centered search control |
| `RightOfSearch` | Places the action after the centered search control |
| `Hidden` | Removes the action from the layout |

If search is hidden while the action remains visible, FluentX temporarily uses the safe trailing slot. This keeps the button away from the native caption controls.

## Logo behavior

Set `Logo` to any framework `UIElement`. Set the click modes independently:

~~~xml
<fx:CommandBar LogoLeftClick="Menu" LogoRightClick="Action">
    <fx:CommandBar.Logo>
        <TextBlock Text="F" FontSize="18" FontWeight="Bold" />
    </fx:CommandBar.Logo>
</fx:CommandBar>
~~~

`LogoBehavior` values are `None`, `Menu` and `Action`. Use `LogoMenu` with the native menu type for the framework:

- WPF: `ContextMenu`
- WinUI 3: `MenuFlyout`

Use `LogoInvoked` and `LogoRightInvoked` for custom actions. When a logo click is configured as `Menu`, FluentX opens the menu and does not raise the action event.

## Visibility and compact mode

The title bar keeps search centered until the available width falls below the configured minimum. The default command width is capped at 440 DIPs and the default compact threshold is 160 DIPs. In compact mode, `FocusSearch()` opens the full native input as a popup or flyout.

This behavior is why the recommended shortcut calls `FocusSearch()` instead of trying to focus the internal text box directly.

## Hosting contract

- WPF: the host window is a WPF UI `FluentWindow` with `ExtendsContentIntoTitleBar="True"`.
- WinUI 3: call `Bar.Attach(this)` after `InitializeComponent()`.
- The application owns command execution, tab state, document state and content rendering.
- Native caption buttons and platform drag regions remain part of the host window contract.
