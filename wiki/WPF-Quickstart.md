# WPF quickstart

Use `FluentX.TitleBar.Wpf` in a WPF app targeting `net10.0-windows10.0.26100.0`. For development builds, check [GitHub Actions artifacts](https://github.com/RuchirChawdhry/FluentX/actions/workflows/ci.yml).

1. Merge the WPF UI theme and control dictionaries shown in the [gallery’s App.xaml](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.Wpf/App.xaml).
2. Change your window root and the code-behind base class to WPF UI's `FluentWindow`. Set `ExtendsContentIntoTitleBar="True"`.
3. Give the title bar an auto-sized row and leave the second row for your application.

```xml
<ui:FluentWindow x:Class="MyApp.MainWindow"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:ui="http://schemas.lepo.co/wpfui/2022/xaml"
    xmlns:fx="clr-namespace:FluentX.TitleBar.Desktop;assembly=FluentX.TitleBar.Wpf"
    Title="Workspace" ExtendsContentIntoTitleBar="True">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>
        <fx:CommandBar x:Name="Bar" QuickActionPlacement="RightOfSearch"/>
        <TextBlock x:Name="CommandResult" Grid.Row="1" Margin="16" Text="Workspace"/>
    </Grid>
</ui:FluentWindow>
```

Use your application's actual namespace in `x:Class`. Run it and confirm the window still drags and the native caption buttons work. Then follow [Command and Search](https://github.com/RuchirChawdhry/FluentX/wiki/Command-and-Search) to connect the named controls.

[Complete working reference in the repository](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.Wpf/MainWindow.xaml) · [Gallery and Troubleshooting](https://github.com/RuchirChawdhry/FluentX/wiki/Gallery-and-Troubleshooting)
