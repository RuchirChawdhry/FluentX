---
title: WinUI 3 quickstart
description: Add a FluentX title bar to a WinUI 3 Window and connect a keyboard accelerator.
---

This example uses the Windows App SDK `Window` and FluentX’s native WinUI title-bar integration. FluentX does not replace the platform caption buttons with a custom drag implementation.

## 1. Register WinUI controls

Merge `XamlControlsResources` in `App.xaml`:

~~~xml
<Application x:Class="MyApp.App"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <XamlControlsResources xmlns="using:Microsoft.UI.Xaml.Controls" />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
~~~

## 2. Add the bar to the window

Use `using:FluentX.TitleBar.WinUI` and put the bar in the first row.

~~~xml
<Window x:Class="MyApp.MainWindow"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:fx="using:FluentX.TitleBar.WinUI"
    Title="Workspace">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto" />
            <RowDefinition Height="*" />
        </Grid.RowDefinitions>

        <fx:CommandBar x:Name="Bar" QuickActionPlacement="RightOfSearch">
            <fx:CommandBar.Tabs>
                <TabView Width="270" IsAddTabButtonVisible="False">
                    <TabViewItem Header="Home" IsClosable="False" />
                    <TabViewItem Header="Files" IsClosable="False" />
                </TabView>
            </fx:CommandBar.Tabs>
        </fx:CommandBar>

        <TextBlock x:Name="CommandResult"
            Grid.Row="1"
            Margin="32"
            Text="Workspace" />
    </Grid>
</Window>
~~~

## 3. Attach the native title bar and wire commands

Call `Attach` only after `InitializeComponent()`:

~~~csharp
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace MyApp;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Bar.Attach(this);

        Bar.Search.PlaceholderText = "Search commands";
        Bar.Search.QuerySubmitted += (_, args) =>
            CommandResult.Text = "Submitted: " + args.QueryText.Trim();
        Bar.QuickAction.Click += (_, _) =>
        {
            CommandResult.Text = "Created a new document.";
            Bar.FocusSearch();
        };

        var shortcut = new KeyboardAccelerator
        {
            Key = VirtualKey.K,
            Modifiers = VirtualKeyModifiers.Control,
        };
        shortcut.Invoked += (_, args) =>
        {
            if (!Bar.IsCommandBarVisible) return;
            Bar.FocusSearch();
            args.Handled = true;
        };
        Bar.KeyboardAccelerators.Add(shortcut);
    }
}
~~~

The WinUI package uses the native title-bar control and keeps the caption buttons under Windows’ control. The sample is configured for an unpackaged x64 gallery and requires the matching Windows App Runtime.

Continue with [commands and search](../guides/commands-and-search.md) or [tabs and layout](../guides/tabs-and-layout.md).
