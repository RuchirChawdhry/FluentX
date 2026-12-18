# Title bar

Target net10.0-windows10.0.26100.0. Reference only the package for your UI framework. The galleries are complete XAML examples.

## WPF

Install FluentX.TitleBar.Wpf. Merge WPF UI ThemesDictionary and ControlsDictionary in [App.xaml](../../samples/FluentX.Gallery.Wpf/App.xaml). Host the bar in a WPF UI FluentWindow with ExtendsContentIntoTitleBar="True". Declare `xmlns:fx="clr-namespace:FluentX.TitleBar.Desktop;assembly=FluentX.TitleBar.Wpf"`.

```xml
<fx:CommandBar x:Name="Bar" Background="#DFE6FF">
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
<fx:CommandBar x:Name="Bar" Background="#CEF1E3">
    <fx:CommandBar.Tabs>
        <TabView Width="260" Height="44" IsAddTabButtonVisible="False">
            <TabViewItem Header="Home" IsClosable="False"/>
            <TabViewItem Header="Files" IsClosable="False"/>
        </TabView>
    </fx:CommandBar.Tabs>
</fx:CommandBar>
```

## Commands and color

Use an Auto first row for the 56-DIP bar. Windows controls native caption dimensions. Set Background to a brush in XAML or code. Choose colors with adequate caption contrast. Use the native control events in either framework.

```csharp
Bar.Search.PlaceholderText = "Find a file";
Bar.Search.QuerySubmitted += (_, args) => OpenFile(args.QueryText);
Bar.QuickAction.Click += (_, _) => NewDocument();
```

OpenFile and NewDocument belong to the host application. The search field grows to 440 DIPs and switches to a search button below 160 DIPs of available space. Bind Ctrl+K to Bar.FocusSearch() as shown in the galleries. The samples use light colors and demonstrate three color commands. For a dark WinUI title bar, choose a contrasting AppWindow.TitleBar.ButtonForegroundColor.

