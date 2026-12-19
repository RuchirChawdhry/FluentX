---
title: WPF quickstart
description: Add a FluentX title bar to a WPF UI FluentWindow and connect a real command.
---

This example creates a title bar with tabs, centered search, a quick action and a `Ctrl+K` shortcut. The application owns the command behavior; FluentX only supplies the surface and native input control.

## 1. Merge WPF UI resources

In `App.xaml`, merge the theme and control dictionaries before creating the window:

~~~xml
<Application x:Class="MyApp.App"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:ui="http://schemas.lepo.co/wpfui/2022/xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ui:ThemesDictionary Theme="Light" />
                <ui:ControlsDictionary />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
~~~

Choose the theme strategy that belongs to your application. The dictionaries above are only the minimum resources needed by the sample.

## 2. Add the bar to the window

Use the WPF namespace `FluentX.TitleBar.Desktop`. Keep the first row auto-sized and put application content in the second row.

~~~xml
<ui:FluentWindow x:Class="MyApp.MainWindow"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:ui="http://schemas.lepo.co/wpfui/2022/xaml"
    xmlns:fx="clr-namespace:FluentX.TitleBar.Desktop;assembly=FluentX.TitleBar.Wpf"
    Title="Workspace"
    Width="980"
    Height="640"
    ExtendsContentIntoTitleBar="True">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto" />
            <RowDefinition Height="*" />
        </Grid.RowDefinitions>

        <fx:CommandBar x:Name="Bar" QuickActionPlacement="RightOfSearch">
            <fx:CommandBar.Tabs>
                <TabControl Width="240" Height="36">
                    <TabItem Header="Home" />
                    <TabItem Header="Files" />
                </TabControl>
            </fx:CommandBar.Tabs>
        </fx:CommandBar>

        <Grid Grid.Row="1" Margin="32">
            <TextBlock x:Name="CommandResult"
                VerticalAlignment="Top"
                Text="Workspace" />
        </Grid>
    </Grid>
</ui:FluentWindow>
~~~

For a WPF tab strip that only contributes headers to the title bar, use a `TabControl` template containing a `TabPanel`, as shown by the [WPF gallery](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.Wpf/MainWindow.xaml).

## 3. Connect search, the action and `Ctrl+K`

~~~csharp
using System.Windows;
using System.Windows.Input;
using FluentX.TitleBar.Desktop;
using Wpf.Ui.Controls;

namespace MyApp;

public partial class MainWindow : FluentWindow
{
    public MainWindow()
    {
        InitializeComponent();

        Bar.Search.PlaceholderText = "Search commands";
        Bar.Search.QuerySubmitted += (_, args) => ExecuteCommand(args.QueryText);
        Bar.QuickAction.Click += (_, _) =>
        {
            CommandResult.Text = "Created a new document.";
            Bar.FocusSearch();
        };

        PreviewKeyDown += (_, args) =>
        {
            if (args.Key == Key.K &&
                Keyboard.Modifiers == ModifierKeys.Control &&
                Bar.IsCommandBarVisible)
            {
                Bar.FocusSearch();
                args.Handled = true;
            }
        };
    }

    private void ExecuteCommand(string input)
    {
        var command = input.Trim();
        CommandResult.Text = command.Length == 0
            ? "Enter a command."
            : "Submitted: " + command;
    }
}
~~~

The control exposes the underlying WPF UI `AutoSuggestBox` as `Bar.Search`, so its normal events and bindings remain available. See [commands and search](../guides/commands-and-search.md) for routing real commands instead of echoing text.

## WPF-specific checks

- Confirm that the window’s code-behind also derives from `FluentWindow`.
- Keep `ExtendsContentIntoTitleBar="True"` on the window.
- Let the title-bar row remain `Auto`; put the main view in `Grid.Row="1"`.
- If the title bar looks unstyled, check the two merged WPF UI dictionaries before changing FluentX margins.
