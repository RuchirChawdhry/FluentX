# Tabs and layout

Leave `Tabs` unset for a single-view app. Add tabs for real workspaces, documents, or views. The title bar hosts the tab strip; your app owns the selected view and what it displays.

## WinUI 3: Home and Files tabs

Replace the title bar in the [WinUI 3 Quickstart](https://github.com/RuchirChawdhry/FluentX/wiki/WinUI-3-Quickstart) with:

```xml
<fx:CommandBar x:Name="Bar" QuickActionPlacement="RightOfSearch">
    <fx:CommandBar.Tabs>
        <TabView Width="270" IsAddTabButtonVisible="False">
            <TabViewItem Header="Home" IsClosable="False"/>
            <TabViewItem Header="Files" IsClosable="False"/>
        </TabView>
    </fx:CommandBar.Tabs>
</fx:CommandBar>
```

Hook the tab selection to the body in row 1. For WPF, use the [gallery’s header-only TabControl](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.Wpf/MainWindow.xaml) in the same slot. Set `FullHeightTabs="True"` to try full-height tabs without replacing the collection.

## Place the lightning button

Use `RightOfSearch` or `LeftOfSearch` when the action belongs beside the search field. Use `BeforeMinimize` for a window-level action. Turn it off with `IsQuickActionVisible="False"` if there is no obvious primary action.

Resize the window after changing the layout. Search can become a compact button when tabs and the action leave too little room. Check that Ctrl+K still reaches search and the caption buttons remain usable.

For add-tab events, logo menus, and the sizing resources, see the [title bar reference](https://github.com/RuchirChawdhry/FluentX/blob/main/docs/components/titlebar.md).
