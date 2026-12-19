---
title: Commands and search
description: Turn the centered input into a useful command surface without coupling FluentX to your application domain.
---

FluentX deliberately does not decide what a query means. Subscribe to the native search control and route the text into your own command registry, search service or view-model command.

## The smallest useful handler

The same event shape is available in both frameworks:

~~~csharp
Bar.Search.PlaceholderText = "Type a command";
Bar.Search.QuerySubmitted += (_, args) =>
{
    var query = args.QueryText.Trim();

    if (query.Length == 0)
    {
        CommandResult.Text = "Enter a command.";
        return;
    }

    CommandResult.Text = "Submitted: " + query;
};
~~~

WPF exposes the WPF UI `AutoSuggestBox`; WinUI exposes the Windows App SDK `AutoSuggestBox`. The rest of the title bar does not need to know how you execute the command.

## Route a few commands explicitly

A small command router is usually easier to maintain than a giant search handler:

~~~csharp
private void ExecuteCommand(string input)
{
    var command = input.Trim().ToLowerInvariant();

    switch (command)
    {
        case "new note":
            CreateNote();
            CommandResult.Text = "Created a new note.";
            break;

        case "open settings":
            OpenSettings();
            CommandResult.Text = "Settings opened.";
            break;

        case "toggle dark mode":
            ToggleDarkMode();
            CommandResult.Text = "Theme toggled.";
            break;

        default:
            CommandResult.Text = "Unknown command: " + input;
            break;
    }
}
~~~

For a larger application, bind `Bar.Search.Text` to a view model and keep the execution logic outside the window code-behind. Use `QuerySubmitted` for the explicit Enter action and normal text-change events for suggestions.

## Make Ctrl+K predictable

The title bar gives you `Bar.FocusSearch()`; you choose the keyboard mechanism for the framework.

### WPF

~~~csharp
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
~~~

### WinUI 3

~~~csharp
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
~~~

Mark the shortcut handled. Otherwise a text editor or another command target may also process `Ctrl+K`.

## Use the controls independently

You do not need a complete title bar to use the search or action controls:

~~~xml
<fx:CommandSearch x:Name="Commands" Width="320" />
<fx:QuickActionButton Command="{Binding NewDocumentCommand}" />
~~~

Subscribe to `Commands.Search.QuerySubmitted` when search is embedded in the document area. `QuickActionButton` is a native button subclass, so its normal `Click`, `Command` and accessibility behavior remains available.

## Control visibility without rebuilding the layout

Use the visibility properties when a mode temporarily hides part of the command surface:

~~~xml
<fx:CommandBar
    IsCommandBarVisible="False"
    IsQuickActionVisible="True" />
~~~

~~~csharp
Bar.IsCommandBarVisible = showSearch;
Bar.IsQuickActionVisible = showQuickAction;
~~~

When search is hidden, a visible quick action moves to the safe trailing position before the caption controls. Restoring search returns the quick action to its configured placement. Set `QuickActionPlacement="Hidden"` when you want to hide the action regardless of `IsQuickActionVisible`.
