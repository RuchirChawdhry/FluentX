# 0002 · Generate menu definitions from YAML

Use `.yml` files written in YAML 1.2 as the consumer-facing source format for FluentX menu construction. Process the files at build time through source generation and emit a shared, strongly typed menu definition for the WPF and WinUI3 renderers.

YAML contains the menu tree, command IDs, labels, icons, shortcut metadata, separators, and toggle/radio metadata. It must not contain executable code or framework-specific control instances. Command implementations are supplied by consumers and resolved from stable command IDs.

Use the generated definitions with the native WPF `Menu` and WinUI3 `MenuBar`/`MenuFlyout` controls. FluentX provides the cross-framework menu model and renderer adapters; it does not reimplement native menu interaction, focus, accessibility, or command execution.

The generator validates the schema, nesting, duplicate IDs, shortcut metadata, and command references at build time. YAML parsing is therefore not required during application startup.

Runtime YAML loading is out of scope for the initial implementation and may be added later as an optional plugin-oriented feature. TOML and INI are not supported formats in v1. JSON may be used as an internal or generated representation, but YAML is the primary authoring format.