---
title: Tabs and layout
description: Put native document or workspace tabs in the title bar while keeping selection and content owned by the host application.
---

FluentX hosts a tab control; it does not create or manage your documents. Keep the selected item, document collection and content view in your own application state.

## WinUI 3: use a native TabView

~~~xml
<fx:CommandBar x:Name="Bar" QuickActionPlacement="RightOfSearch">
    <fx:CommandBar.Tabs>
        <TabView x:Name="Tabs"
            Width="270"
            IsAddTabButtonVisible="True"
            AddTabButtonClick="NewTab"
            TabCloseRequested="CloseTab">
            <TabViewItem Header="Home" IsClosable="False" />
            <TabViewItem Header="Files" IsClosable="False" />
        </TabView>
    </fx:CommandBar.Tabs>
</fx:CommandBar>
~~~

The native events remain the source of truth:

~~~csharp
private void NewTab(TabView sender, object args)
{
    var tab = new TabViewItem { Header = "Untitled" };
    sender.TabItems.Add(tab);
    sender.SelectedItem = tab;
}

private void CloseTab(TabView sender, TabViewTabCloseRequestedEventArgs args)
{
    if (args.Tab.IsClosable)
        sender.TabItems.Remove(args.Tab);
}
~~~

Bind the selected tab to the body of your application. The title bar should not become the document store.

## WPF: use a header-only TabControl

WPF does not have a built-in tab strip designed for this title-bar slot. Use a native `TabControl` with a template whose content is only a `TabPanel`:

~~~xml
<fx:CommandBar x:Name="Bar">
    <fx:CommandBar.Tabs>
        <TabControl x:Name="Tabs" Width="330" Height="36">
            <TabControl.Template>
                <ControlTemplate TargetType="TabControl">
                    <ScrollViewer
                        HorizontalScrollBarVisibility="Hidden"
                        VerticalScrollBarVisibility="Disabled"
                        Focusable="False">
                        <TabPanel IsItemsHost="True" />
                    </ScrollViewer>
                </ControlTemplate>
            </TabControl.Template>
            <TabItem Width="110" Height="36" Header="Home" />
            <TabItem Width="110" Height="36" Header="Files" />
        </TabControl>
    </fx:CommandBar.Tabs>
</fx:CommandBar>
~~~

The gallery adds mouse-wheel scrolling and creates new tabs from the FluentX plus button. Copy those behaviors when your app has enough tabs to overflow.

## Make tabs fill the title bar

The default layout keeps tabs bottom-aligned inside the 56 DIP title bar. Set `FullHeightTabs` when you want square tabs that fill the entire title-bar height:

~~~xml
<fx:CommandBar FullHeightTabs="True">
    <!-- native TabView or header-only TabControl -->
</fx:CommandBar>
~~~

You can switch this at runtime without replacing the tab collection:

~~~csharp
Bar.FullHeightTabs = useFullHeightTabs;
~~~

Native templates still win. A local tab style, explicit minimum height or custom template can override the space FluentX makes available, so test the native configuration before adding margins.

## Add-tab behavior

WPF exposes an opt-in FluentX plus button:

~~~xml
<fx:CommandBar
    IsAddTabButtonVisible="True"
    AddTabButtonClick="NewTab">
    <!-- CommandBar.Tabs -->
</fx:CommandBar>
~~~

WinUI uses the native `TabView.IsAddTabButtonVisible` and `AddTabButtonClick` properties on the tab view itself.

A new tab is only a request. Your handler should create the document, add it to the source collection and select it. This keeps the title bar and the document body synchronized.

## Quick-action placement

Choose the placement based on the action’s meaning:

| Value | Use it when… |
| --- | --- |
| `BeforeMinimize` | the action belongs to the window, such as New window or Help |
| `LeftOfSearch` | the action is part of the command surface and should precede search |
| `RightOfSearch` | the action is the primary action for the current workspace |
| `Hidden` | the app has no obvious title-bar action |

~~~xml
<fx:CommandBar QuickActionPlacement="LeftOfSearch" />
~~~

The same button moves between slots, so its click handler, command and automation name survive placement changes.
