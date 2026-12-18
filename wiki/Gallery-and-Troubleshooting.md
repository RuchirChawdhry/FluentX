# Gallery and troubleshooting

![FluentX WPF gallery showing the title bar and the gallery controls](https://raw.githubusercontent.com/RuchirChawdhry/FluentX/main/screenshots/gallery/wpf/overview.png)

[WPF screenshots](https://github.com/RuchirChawdhry/FluentX/tree/main/screenshots/gallery/wpf) · [WinUI screenshots](https://github.com/RuchirChawdhry/FluentX/tree/main/screenshots/gallery/winui)

## Five-minute walkthrough

After building the corresponding sample on Windows, run `task gallery:wpf` or `task gallery:winui` from the repo root. These tasks launch without rebuilding.

1. Press **Ctrl+K**, type **Iris**, and press Enter. The title bar changes color.
2. Move the quick action beside search, then toggle **No tabs**. Check how much space becomes available.
3. Narrow the window until search becomes a button. Open it and check that it still submits commands.
4. Toggle **Layout inspector** to see bounds, spacing, and insets. Use the guides to see what moved before changing margins.

## If something goes wrong

- **WPF styles look wrong:** Check the merged dictionaries, the `FluentWindow` base class, and `ExtendsContentIntoTitleBar`.
- **WinUI title bar doesn't attach:** Make sure you call `Bar.Attach(this)` after initialization. For an unpackaged gallery that won't launch, check the Windows App Runtime required by the project.
- **Full-height tabs don't fill the bar:** Check for local sizes or custom templates on your tabs. Try the native gallery configuration first to isolate the difference.
- **A dark tint is hard to read:** Check caption contrast in both themes. Leave `Background` unset to use the host surface, or provide theme-specific brushes.

[Layout inspector and theme reference](https://github.com/RuchirChawdhry/FluentX/blob/main/docs/components/titlebar.md)
