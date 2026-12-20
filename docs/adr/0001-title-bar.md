# 0001 · Compose existing title bars

Use [WinUI TitleBar](https://learn.microsoft.com/windows/apps/develop/title-bar) and [WPF UI](https://github.com/lepoco/wpfui) for caption handling. Keep native search and tabs available to consumers. WPF UI supplies the Fluent window integration on top of WPF. No custom window procedure is needed.

Reviewed [WinUI Gallery](https://github.com/microsoft/WinUI-Gallery) examples gallery-titlebar-1 and gallery-tabview-1 and [Community Toolkit Labs](https://github.com/CommunityToolkit/Labs-Windows). The needed controls already ship in the stable libraries.

Use [SDK artifacts output](https://learn.microsoft.com/dotnet/core/sdk/artifacts-output) with project and configuration subfolders. .NET SDK 10.0.405 supports the 26100 Windows target. BuildTools 28000 is independently versioned. WinUI NuGet consumers need compiled XBF beside the package's XAML under NuGet's normalized framework directory.

## Declarative menu definitions

Use `.yml` files written in YAML 1.2 as the consumer-facing source format for menu construction. Process these files at build time through source generation to produce the shared, strongly typed menu definitions consumed by the WPF and WinUI3 renderers.

YAML describes menu structure and command metadata only. It must not contain executable code or framework-specific control instances. Menu actions are referenced by stable command IDs and resolved to consumer-provided commands. The generator validates the schema, nesting, duplicate IDs, separators, shortcut metadata, and command references before emitting code.

Render generated definitions with the native WPF `Menu` and WinUI3 `MenuBar`/`MenuFlyout` controls. The title-bar package may provide a host or placement slot, but it does not own menu execution or search behavior.

Runtime YAML loading is out of scope for the initial implementation. It may be added later for plugin scenarios as an optional feature. TOML and INI are not supported formats; JSON may be used as an internal or generated representation but is not the primary authoring format.