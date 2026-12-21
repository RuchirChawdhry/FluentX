# 0003 · Curate Windows icon sources

Status: Accepted

## Decision

FluentX will use a Windows 11-focused icon catalog with a shared semantic icon model and two Windows-specific renderers:

- WPF renderer
- WinUI 3 renderer

The initial bundled icon family will be **Fluent UI System Icons**. FluentX will also maintain an evaluated shortlist of seven additional permissively licensed icon libraries for future optional packs, fallback coverage, and design reference.

The catalog will distinguish between:

1. **Bundleable open-source assets** that may be redistributed with the appropriate notices.
2. **Windows system resources** used for reference or runtime inspection only.
3. **System fonts** that may be resolved from Windows 11 but are not bundled by FluentX without a separate licensing decision.

## Icon-library shortlist

| Library | License | Primary value |
|---|---|---|
| [Fluent UI System Icons](https://github.com/microsoft/fluentui-system-icons) | MIT | Default FluentX family; regular and filled SVG assets |
| [Tabler Icons](https://github.com/tabler/tabler-icons) | MIT | Broad application coverage and consistent 24×24 vectors |
| [Lucide](https://github.com/lucide-icons/lucide) | ISC | Lightweight, consistent outline icons |
| [Phosphor](https://github.com/phosphor-icons/core) | MIT | Multiple weights and filled/duotone variants |
| [Google Material Symbols / Material Icons](https://github.com/google/material-design-icons) | Apache-2.0 | Very broad fallback coverage |
| [Iconoir](https://github.com/iconoir-icons/iconoir) | MIT | Large SVG collection with solid variants |
| [Heroicons](https://github.com/tailwindlabs/heroicons) | MIT | Polished outline and solid UI icons |
| [Bootstrap Icons](https://github.com/twbs/icons) | MIT | Broad, practical SVG collection |

The shortlist is not a requirement to bundle every library in the first release. Fluent UI System Icons is the default. Other libraries may be added as optional icon packs after asset-level licensing, naming, visual consistency, and package-size review.

Every bundled library must retain its license and copyright notices. The catalog must record the source repository, version or commit, asset path, license, and any per-asset exceptions.

## Windows icon resources

Windows resources are valuable for understanding Windows icon history, system conventions, and native resource organization. They are not automatically distributable FluentX assets.

The resource survey should include:

- Legacy resource DLLs such as shell32.dll, imageres.dll, moricons.dll, pifmgr.dll, comres.dll, and compstui.dll, where present.
- Language-specific *.dll.mui files associated with Windows DLLs.
- Windows 11 resource files under %WINDIR%\SystemResources\, including files such as shell32.dll.mun, imageres.dll.mun, and moricons.dll.mun.
- RT_ICON, RT_GROUP_ICON, cursor, bitmap, and related resource entries.
- Resource IDs, icon groups, dimensions, color depths, and Windows-version provenance.

.mui means Windows Multilingual User Interface resource data; it is not .NET MAUI. .mun files are newer Windows resource companions used by the system resource layout.

These resources may be inspected, indexed, or loaded from the host Windows installation during tooling or research. Extracted Microsoft-owned artwork must not be copied into a FluentX NuGet package unless its redistribution rights are separately established.

## Representation

The semantic catalog will use stable names rather than raw glyph values or framework-specific control instances.

Each icon entry should be able to record:

- Stable key, such as Save, Open, or More.
- Regular, filled, and any alternate variants.
- Source library and source version.
- Vector, font, bitmap, or Windows-resource origin.
- License and notice requirements.
- Directionality or RTL mirroring metadata.
- Recommended toolbar size.
- WPF rendering representation.
- WinUI 3 rendering representation.

Packaged vector assets are the preferred canonical representation. Font glyphs and Windows resources are adapters or reference sources, not the default storage format.

## Packaging

The future icon implementation may be split into:

- FluentX.Icons — semantic catalog, generated icon metadata, and default Fluent assets.
- FluentX.Icons.Wpf — WPF geometry/path resources and renderer helpers.
- FluentX.Icons.WinUI3 — WinUI 3 path/font/resource adapters.
- Optional icon-pack packages only when their additional size and licensing are justified.

The toolbar, menu, and other FluentX controls may consume the semantic icon catalog, but each WPF and WinUI 3 package remains an independent Windows-specific consumer package.

Third-party notices and license texts must be emitted with source and package artifacts.

## Consequences

- FluentX gets a Windows-native default icon family without depending on an external runtime icon service.
- The two renderers can share icon names and metadata while using appropriate WPF and WinUI 3 representations.
- Icon packs can be added later without changing toolbar or menu definitions.
- Windows DLL, .mui, and .mun resources remain available for research and host inspection without being confused with permissively licensed assets.
- Package maintenance must track upstream icon versions and license changes.
- The icon catalog and source generator become important developer-throughput infrastructure rather than a visual-only convenience.

## Non-goals

- Supporting non-Windows platforms.
- Treating .NET MAUI as a FluentX runtime dependency.
- Scanning arbitrary DLLs at application startup.
- Redistributing extracted Windows system artwork by default.
- Using Unicode glyph values as the public FluentX icon API.
- Bundling all shortlisted libraries in the initial package.

## References

- [Windows icon resources](https://learn.microsoft.com/en-us/windows/win32/menurc/about-icons)
- [Windows resource file formats](https://learn.microsoft.com/en-us/windows/win32/menurc/resource-file-formats)
- [MUI resource management](https://learn.microsoft.com/en-us/windows/win32/intl/mui-resource-management)
- [Enumerating resources from .mui files](https://learn.microsoft.com/en-us/windows/win32/api/libloaderapi/nf-libloaderapi-enumresourcenamesa)
- [Segoe Fluent Icons](https://learn.microsoft.com/en-us/windows/apps/design/style/segoe-fluent-icons-font)
