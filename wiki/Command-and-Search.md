# Command and search

In either quickstart window, add the following code after initialization (and after `Bar.Attach(this)` in WinUI). Try typing `hello` and pressing Enter. The body displays **Submitted: hello**. Click the lightning button to reset the message and return focus to search.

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

The sample only echoes input. In your app, handle known commands explicitly. For example, route `new note` to your document-creation method and report unknown commands rather than silently doing nothing.

## Add Ctrl+K

Call `Bar.FocusSearch()` from [WPF’s PreviewKeyDown handler](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.Wpf/MainWindow.xaml.cs) or a [WinUI KeyboardAccelerator](https://github.com/RuchirChawdhry/FluentX/blob/main/samples/FluentX.Gallery.WinUI/MainWindow.xaml.cs). Mark the shortcut handled so the editor or window doesn't process it again.

## Use controls independently

Use `<fx:CommandSearch x:Name="Commands" Width="320"/>` when search belongs in the document area. Subscribe to `Commands.Search.QuerySubmitted` as above. Use `<fx:QuickActionButton Command="{Binding NewDocumentCommand}"/>` when the action already lives in your view model. Neither control needs a title bar.
