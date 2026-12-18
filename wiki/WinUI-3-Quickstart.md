# WinUI 3 quickstart

Use `FluentX.TitleBar.WinUI` in a WinUI 3 app targeting `net10.0-windows10.0.26100.0`. For development builds, check [GitHub Actions artifacts](https://github.com/RuchirChawdhry/FluentX/actions/workflows/ci.yml).

1. Include `XamlControlsResources` in your app resources as in the [gallery’s App.xaml](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.WinUI/App.xaml).
2. Add the bar to the window's first row, using the namespace below.
3. Call `Bar.Attach(this)` after `InitializeComponent()`.

```xml
<Window x:Class="MyApp.MainWindow"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:fx="using:FluentX.TitleBar.WinUI"
    Title="Workspace">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>
        <fx:CommandBar x:Name="Bar" QuickActionPlacement="RightOfSearch"/>
        <TextBlock x:Name="CommandResult" Grid.Row="1" Margin="16" Text="Workspace"/>
    </Grid>
</Window>
```

```csharp
public MainWindow()
{
    InitializeComponent();
    Bar.Attach(this);
}
```

Use your application's actual namespace in `x:Class`. Run it and confirm search takes focus, empty title-bar space drags the window, and the native caption buttons work. Continue with [Command and Search](https://github.com/RuchirChawdhry/FluentX/wiki/Command-and-Search).

[Gallery XAML](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.WinUI/MainWindow.xaml) · [Gallery code-behind](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.WinUI/MainWindow.xaml.cs)
