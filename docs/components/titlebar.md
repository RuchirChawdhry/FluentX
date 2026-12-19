# Title bar

Target net10.0-windows10.0.26100.0. Reference only the package for your UI framework. The galleries are complete XAML examples.

## WPF

Install FluentX.TitleBar.Wpf. Merge WPF UI ThemesDictionary and ControlsDictionary in [App.xaml](../../samples/FluentX.Gallery.Wpf/App.xaml). Host the bar in a WPF UI FluentWindow with ExtendsContentIntoTitleBar="True". Declare `xmlns:fx="clr-namespace:FluentX.TitleBar.Desktop;assembly=FluentX.TitleBar.Wpf"`.

```xml
<fx:CommandBar x:Name="Bar">
    <fx:CommandBar.Tabs>
        <TabControl Width="240" Height="44">
            <TabItem Header="Home"/>
            <TabItem Header="Files"/>
        </TabControl>
    </fx:CommandBar.Tabs>
</fx:CommandBar>
```

## WinUI 3

Install FluentX.TitleBar.WinUI. Declare `xmlns:fx="using:FluentX.TitleBar.WinUI"` and merge XamlControlsResources in App.xaml. In the window constructor call `Bar.Attach(this);` after InitializeComponent. The gallery uses unpackaged x64 with Windows App Runtime 2.7.

```xml
<fx:CommandBar x:Name="Bar">
    <fx:CommandBar.Tabs>
        <TabView Width="270" IsAddTabButtonVisible="False">
            <TabViewItem Header="Home" IsClosable="False"/>
            <TabViewItem Header="Files" IsClosable="False"/>
        </TabView>
    </fx:CommandBar.Tabs>
</fx:CommandBar>
```

## Tab height

The default is a bottom-aligned tab strip. Both galleries use 36 DIP standard tabs and a 36 × 36 DIP new tab button. Set `FullHeightTabs="True"` on `fx:CommandBar` for square tabs that fill the 56-DIP title bar. Both gallery apps include a **Full-height tabs** checkbox. Change `Bar.FullHeightTabs` at runtime to switch without replacing the tab collection or changing selection.

Use the native TabControl with a header-only TabPanel in WPF, or TabView in WinUI as shown above. Full height uses the native styles and minimum heights. Local custom templates, styles and explicit size constraints can override the defaults. Other custom UIElement content remains host-controlled.

## Commands and color

Use an Auto first row for the 56-DIP bar. Windows controls native caption dimensions. Set Background to a brush in XAML or code. Choose colors with adequate caption contrast. Use the native control events in either framework.

```csharp
Bar.Search.PlaceholderText = "Find a file";
Bar.Search.QuerySubmitted += (_, args) => OpenFile(args.QueryText);
Bar.QuickAction.Click += (_, _) => NewDocument();
```

OpenFile and NewDocument belong to the host application. The search field grows to 440 DIPs and switches to a search button below 160 DIPs of available space. Bind Ctrl+K to Bar.FocusSearch() as shown in the galleries. The samples demonstrate three theme-aware color commands.

## Aero Light and Aero Dark

Choose **Aero Light** or **Aero Dark** in either gallery. These presets combine the
selected host theme with the optional Aero material. Choosing a palette or a
standard theme returns to the standard material. The title bar keeps its height,
tab settings, commands and platform caption controls.

```xml
<fx:CommandBar x:Name="Bar" Material="Aero" Background="Transparent"/>
```

Both packages expose `TitleBarMaterial.Standard` (the default) and
`TitleBarMaterial.Aero`. The Aero tint follows the active WPF UI application
theme or WinUI element theme. Use `RequestedTheme="Dark"` or
`RequestedTheme="Light"` on the WinUI root, or select a WPF UI theme with
`ApplicationThemeManager.Apply`. Switch back with `Bar.Material = TitleBarMaterial.Standard;`.

The material adds a translucent tint, reflections and a caption highlight. It
does not replace the OS compositor or change the host window backdrop. For
desktop blur, keep the title row and its ancestors transparent, give the body
an opaque background and opt in at the window level.

- WinUI 3 uses `SystemBackdrop = new Microsoft.UI.Xaml.Media.DesktopAcrylicBackdrop();`
  in the window after initialization. Keep the usual `Bar.Attach(this)` call.
- WPF UI uses `WindowBackdropType="Acrylic"` on the extended `FluentWindow`.
  When applying a theme programmatically, pass the same backdrop type.

Windows controls whether the desktop is visible through the material. With
transparency disabled, the reflections remain on the fallback surface.
Windows contrast themes take precedence over the decoration.

## Dark mode and Windows contrast themes

The title bar inherits the host theme. Leave Background unset to show the host surface. To tint the title bar, supply a brush with light and dark variants. A fixed brush stays the same color across theme changes.

### WPF

Merge WPF UI theme and control dictionaries as shown in the sample. Let the host application own its theme. For automatic Windows theme changes, call the following once in your window after InitializeComponent.

```csharp
Wpf.Ui.Appearance.SystemThemeWatcher.Watch(this, Wpf.Ui.Controls.WindowBackdropType.None);
Closed += (_, _) => Wpf.Ui.Appearance.SystemThemeWatcher.UnWatch(this);
```

Use `Background="{DynamicResource IrisBrush}"` and update the resource when ApplicationThemeManager.Changed fires. See [the WPF gallery](../../samples/FluentX.Gallery.Wpf/MainWindow.xaml.cs). The component uses SystemParameters.HighContrastKey and SystemColors.WindowBrushKey to cover the custom tint while a contrast theme is active. The latest chosen brush returns when contrast mode ends.

### WinUI 3

Use `Background="{ThemeResource IrisBrush}"` with Light, Default and HighContrast dictionaries. See [the WinUI gallery resources](../../samples/FluentX.Gallery.WinUI/App.xaml). Leave RequestedTheme at its default to follow Windows. Attach updates the native caption foreground for the actual light or dark theme and gives Windows control of caption colors in contrast mode. The bar uses SystemColorWindowColor in contrast mode.

The host owns any custom content inside Tabs. Use native control styles and semantic foreground resources so the selected tab, focus outlines and text remain visible in every contrast scheme.

Both galleries start in System mode. Select Dark and Neutral for an untinted dark title bar, or pick a color independently of the theme. Light and Dark apply to the gallery only. Windows contrast themes take priority.

## No tabs

Use `<fx:CommandBar />` without setting `CommandBar.Tabs` for a title bar with search and the quick action alone. To temporarily hide existing tabs, set `Bar.Tabs!.Visibility = Visibility.Collapsed;` and restore with `Visibility.Visible`. Both galleries expose this as **No tabs** and keep the selected tab and height preference while hidden.

## Independent command search and quick action

Use either control on its own in any XAML layout. Neither requires a title bar or an instance of the other control.

```xml
<fx:CommandSearch x:Name="Commands" Width="320"/>
<fx:QuickActionButton Command="{Binding NewDocumentCommand}"/>
```

The search control exposes its native input through `Commands.Search`. The lightning button is a native Button subclass with Click and Command support.

For compatibility, the integrated title bar keeps its existing `CommandBar` name. Its two visibility settings default to true. Each can be set independently without removing handlers or clearing input.

```xml
<fx:CommandBar IsCommandBarVisible="False" IsQuickActionVisible="True"/>
<fx:CommandBar IsCommandBarVisible="True" IsQuickActionVisible="False"/>
<fx:CommandBar IsCommandBarVisible="False" IsQuickActionVisible="False"/>
```

When search is hidden, a visible quick action moves before the window controls. Restoring search restores the preferred placement. The legacy `QuickActionPlacement="Hidden"` still hides the action regardless of the visibility flag. Use `IsQuickActionVisible` for new toggles to retain placement.

## Quick action placement

Set `QuickActionPlacement` in either framework. The default, `BeforeMinimize`, uses the native trailing area before the window controls. Both galleries use a 12 DIP gap before Minimize. WinUI reserves room for dragging on the search side of the action, leaving the native caption controls intact.

```xml
<fx:CommandBar QuickActionPlacement="Hidden" />
<fx:CommandBar QuickActionPlacement="LeftOfSearch" />
<fx:CommandBar QuickActionPlacement="RightOfSearch" />
<fx:CommandBar QuickActionPlacement="BeforeMinimize" />
```

The two search placements keep an 8 DIP gap next to the search field or its compact button. The same button moves between positions, so its command, icon and click subscriptions survive changes. Tabs are independent.

```csharp
Bar.QuickAction.Click += (_, _) => NewDocument();
Bar.QuickActionPlacement = QuickActionPlacement.RightOfSearch;
```

Use the enum from the same namespace as your FluentX command bar. Try the **Button position** picker in either gallery.

## Application logo and menu

Omit `Logo` to keep the original layout. Supply a visual such as an image, path or text mark to place it before the tabs. The logo stays visible when the tabs are hidden. Both click settings default to `None`, which leaves the logo decorative with no focusable button.

```xml
<fx:CommandBar>
    <fx:CommandBar.Logo>
        <Image Source="Assets/Logo.png" Width="20" Height="20" />
    </fx:CommandBar.Logo>
</fx:CommandBar>
```

Choose `None`, `Menu` or `Action` independently for `LogoLeftClick` and `LogoRightClick`. Use `Menu` with a native `LogoMenu`. A chevron indicates a left-click menu. Enter and Space activate the focused button, and the context gesture uses the right-click setting.

### WinUI 3

```xml
<fx:CommandBar x:Name="Bar" LogoLeftClick="Menu" LogoRightClick="Action">
    <fx:CommandBar.Logo>
        <TextBlock Text="F" FontWeight="Bold" FontSize="18"/>
    </fx:CommandBar.Logo>
    <fx:CommandBar.LogoMenu>
        <MenuFlyout>
            <MenuFlyoutSubItem Text="File">
                <MenuFlyoutItem Text="Open" Click="OpenFile"/>
            </MenuFlyoutSubItem>
        </MenuFlyout>
    </fx:CommandBar.LogoMenu>
</fx:CommandBar>
```

### WPF

Use the same settings and logo with a WPF menu inside the command bar.

```xml
<fx:CommandBar.LogoMenu>
    <ContextMenu>
        <MenuItem Header="File">
            <MenuItem Header="Open" Click="OpenFile"/>
        </MenuItem>
    </ContextMenu>
</fx:CommandBar.LogoMenu>
```

Handle `LogoInvoked` for a left action and `LogoRightInvoked` for a right action. The gallery uses a left action to toggle tabs and a right action to cycle the palette. To swap the menu and custom action at runtime, use the enum in your framework's command bar namespace.

```csharp
Bar.LogoLeftClick = LogoBehavior.Action;
Bar.LogoRightClick = LogoBehavior.Menu;
Bar.LogoInvoked += (_, _) => OpenWorkspace();
```

## New tab button

The plus button requests a new tab. Your app creates and selects it, so it controls content, naming and any limit on open documents. Hiding tabs hides the button as well.

**WinUI 3** uses the native TabView inside `CommandBar.Tabs`. Set `IsAddTabButtonVisible="True"` and handle `AddTabButtonClick` on that TabView. You can also use its native `AddTabButtonCommand`.

```csharp
private void NewTab(TabView sender, object args)
{
    var tab = new TabViewItem { Header = "Untitled" };
    sender.TabItems.Add(tab);
    sender.SelectedItem = tab;
}
```

**WPF** exposes the same opt-in on the FluentX command bar. Keep your existing header-only TabControl inside `CommandBar.Tabs`.

```xml
<fx:CommandBar x:Name="Bar" IsAddTabButtonVisible="True" AddTabButtonClick="NewTab">
    <!-- Your existing CommandBar.Tabs goes here. -->
</fx:CommandBar>
```

```csharp
private void NewTab(object sender, RoutedEventArgs args)
{
    var tabs = (TabControl)Bar.Tabs!;
    var tab = new TabItem { Header = "Untitled", Height = 36 };
    tabs.Items.Add(tab);
    tabs.SelectedItem = tab;
}
```

For a bound tab strip, add the new document to your source collection instead. In the galleries, toggle **New tab button** to preview either layout. WinUI provides native close buttons. WPF supports middle-click or Ctrl+W for tabs created with the plus button and mouse-wheel scrolling for overflow.

## Layout resources

Both packages read optional Double values from Application.Resources when controls are
constructed. Use x:Double in WinUI or sys:Double (System in mscorlib) in WPF.
Values are in DIPs. Set overrides before creating the window. Existing instances do
not reload them. Keep control height within the bar and minimum width below maximum.

| Key | Default |
| --- | ---: |
| FluentXTitleBarHeight | 56 |
| FluentXTitleBarControlHeight | 36 |
| FluentXTitleBarIconSize | 16 |
| FluentXTitleBarOuterPadding | 12 |
| FluentXTitleBarControlSpacing | 8 |
| FluentXTitleBarCompactSpacing | 4 |
| FluentXTitleBarSectionSpacing | 16 |
| FluentXCommandBarMinWidth | 160 |
| FluentXCommandBarMaxWidth | 440 |

The search field reserves each adjacent action host's measured width. Its center
tracks the window center independently of which side contains the action. Native
caption buttons and the WinUI minimum drag area retain platform sizing. Use
`task test:wpf FILTER=FullyQualifiedName~GalleryLayoutTests.TitleBarAlignment`
after building the two galleries and the WPF desktop test project.

## Inspecting a running gallery

Build the affected gallery first. Run `task gallery:wpf:inspect` or
`task gallery:winui:inspect` to launch without rebuilding. Toggle **Layout inspector**
in either gallery to switch it on or off. The canvas ignores pointer input and
is compiled only into the samples. It samples layout while enabled and redraws
when geometry or the selected layers change.

- **Bounds** outlines the rendered controls. The upper ruler gives width × height
  in DIPs. Gray marks caption space. Red flags a center or bottom-edge deviation
  greater than one DIP. The plus button follows the tab strip center.
- **Centers** marks the bar's horizontal and vertical axes in pink.
- **Gaps** measures horizontal edge-to-edge space in gold. Negative values in
  red are overlaps. Check native template insets before changing control margins.
  WinUI reserves drag space on the left of the trailing quick action.
- **Insets** shades margins amber and control padding violet. Nested template
  spacing may contribute additional gaps.
- **Input regions** shows WinUI caption and passthrough rectangles reported by
  InputNonClientPointerSource in green and blue. WPF uses managed drag handlers,
  so green is candidate drag space and blue shows control bounds. This display
  cannot establish that a particular pixel accepts a drag or a click.
- **Grid** adds a 4 or 8 DIP reference grid. Screen Ruler reports physical pixels.
  Multiply DIPs by the display scale when comparing the two.
