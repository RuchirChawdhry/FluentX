---
title: Repository development
description: Build, test and package FluentX consistently without scattering output across the repository.
---

The repository is a .NET 10 solution with two independently consumable UI packages, two galleries and focused tests.

## Repository map

| Directory | Purpose |
| --- | --- |
| `src/TitleBar/FluentX.TitleBar.Wpf` | WPF NuGet package |
| `src/TitleBar/FluentX.TitleBar.WinUI` | WinUI 3 NuGet package |
| `samples/FluentX.Gallery.Wpf` | Executable WPF gallery |
| `samples/FluentX.Gallery.WinUI` | Executable WinUI gallery |
| `test/TitleBar` | WPF and WinUI tests |
| `docs` | Architecture decisions and checkpoints |
| `website` | Fumadocs source and generated documentation site |
| `.artifacts` | All generated .NET and website build output |

## Normal build flow

Run from the repository root on Windows:

~~~powershell
./scripts/tools.ps1
task build CONFIG=Release
task test:wpf CONFIG=Release
task test:winui CONFIG=Release
task pack CONFIG=Release
./scripts/verify-packages.ps1 -Configuration Release
~~~

Tests reuse existing binaries. Build the affected projects first; do not hide a build inside a test or pack task.

For a focused desktop test, use the project’s filter instead of running the whole UI suite:

~~~powershell
task test:wpf CONFIG=Debug FILTER=FullyQualifiedName~GalleryLayoutTests.TitleBarAlignment
~~~

The full layout gallery suite is available through `task test:layout` when explicitly needed.

## Working with the galleries

Use `task gallery:wpf` or `task gallery:winui` after building. For live geometry diagnostics, use the `:inspect` tasks described in the [layout inspector guide](../guides/layout-inspector.md).

The repository’s `AGENTS.md` requires platform-first research, deterministic artifacts and independent framework consumers. Preserve those constraints when adding a component.

## Package output

The shared build props enable SDK artifacts output. Keep generated files under `.artifacts` and do not commit package or test output. The two package projects remain independent even though they share small implementation files such as layout metrics and material helpers.
