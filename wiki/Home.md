# FluentX developer guide

FluentX gives WPF and WinUI 3 apps a title bar with native window controls and optional tabs, a Command/Search Bar, and a quick-action button. Your app decides what commands do.

![FluentX WinUI gallery showing the title bar, tabs, command search, and quick action](https://raw.githubusercontent.com/RuchirChawdhry/FluentX/main/screenshots/gallery/winui/overview.png)

[WinUI screenshot gallery](https://github.com/RuchirChawdhry/FluentX/tree/main/screenshots/gallery/winui) · [WPF screenshot gallery](https://github.com/RuchirChawdhry/FluentX/tree/main/screenshots/gallery/wpf)

## 1. Add a title bar to your window

Target `net10.0-windows10.0.26100.0` and reference only the package for your framework: `FluentX.TitleBar.Wpf` or `FluentX.TitleBar.WinUI`. For development packages, see the [CI artifacts](https://github.com/RuchirChawdhry/FluentX/actions/workflows/ci.yml).

- **WPF:** Use a WPF UI `FluentWindow` with `ExtendsContentIntoTitleBar="True"`. Merge the WPF UI theme and control dictionaries as in the [WPF App.xaml](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.Wpf/App.xaml). Declare `xmlns:fx="clr-namespace:FluentX.TitleBar.Desktop;assembly=FluentX.TitleBar.Wpf"`.
- **WinUI 3:** Merge `XamlControlsResources` as in the [WinUI App.xaml](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.WinUI/App.xaml). Declare `xmlns:fx="using:FluentX.TitleBar.WinUI"` and call `Bar.Attach(this)` in your window constructor after `InitializeComponent()`.

In either app, put the bar in the first, auto-sized row:

```xml
<Grid>
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto"/>
        <RowDefinition Height="*"/>
    </Grid.RowDefinitions>
    <fx:CommandBar x:Name="Bar" Grid.Row="0"
                   QuickActionPlacement="RightOfSearch"/>
    <TextBlock Grid.Row="1" Margin="16" Text="Workspace"/>
</Grid>
```

## 2. Make the search and lightning button do something

Add this after `InitializeComponent()` (and after `Attach` on WinUI). Type `hello` and press Enter: the title bar reports the submitted query in the workspace. The quick action clears the result and returns focus to search. Replace the sample handlers with your own command lookup and primary action.

```csharp
Bar.Search.PlaceholderText = "Type a command";
Bar.Search.QuerySubmitted += (_, args) =>
{
    var query = args.QueryText.Trim();
    if (query.Length > 0)
        CommandResult.Text = $"Submitted: {query}";
};
Bar.QuickAction.Click += (_, _) =>
{
    CommandResult.Text = "Workspace";
    Bar.FocusSearch();
};
```

Give the `TextBlock` in the first example `x:Name="CommandResult"`. For Ctrl+K, call `Bar.FocusSearch()` from [WPF’s key handler](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.Wpf/MainWindow.xaml.cs) or a [WinUI keyboard accelerator](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.WinUI/MainWindow.xaml.cs), as the galleries do. Use `BeforeMinimize` instead of `RightOfSearch` if you want the lightning button next to the window controls.

## 3. Add tabs only where they help

For a WinUI workspace with separate **Home** and **Files** views, replace the self-closing bar in example 1 with:

```xml
<fx:CommandBar x:Name="Bar" Grid.Row="0" QuickActionPlacement="RightOfSearch">
    <fx:CommandBar.Tabs>
        <TabView Width="270" IsAddTabButtonVisible="False">
            <TabViewItem Header="Home" IsClosable="False"/>
            <TabViewItem Header="Files" IsClosable="False"/>
        </TabView>
    </fx:CommandBar.Tabs>
</fx:CommandBar>
```

In WPF, use the [gallery’s header-only TabControl](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.Wpf/MainWindow.xaml) in the same slot. Keep the selected view’s content in the body, not in the title bar. To try taller tabs without replacing the collection, set `Bar.FullHeightTabs = true`. For a single-screen app, leave `Tabs` unset.

## Try it in the gallery

After building the corresponding sample, run `task gallery:wpf` or `task gallery:winui`. Press **Ctrl+K**, submit a color such as **Iris**, then move the quick action from **Before Minimize** to the side of search. Narrow the window to see search switch to its compact button.

See the [integration reference](https://github.com/RuchirChawdhry/FluentX/blob/main/docs/components/titlebar.md) for application menus, theme resources, contrast mode, and layout inspection.
