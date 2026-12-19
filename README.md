<img src="assets/icon.svg" width="64" height="64" alt="">

# FluentX

Opinionated XAML components for Windows desktop applications. Each framework ships independently.

| Package | Window host | Sample |
| --- | --- | --- |
| FluentX.TitleBar.Wpf | WPF UI FluentWindow | [WPF gallery](https://github.com/RuchirChawdhry/FluentX/tree/main/samples/FluentX.Gallery.Wpf) |
| FluentX.TitleBar.WinUI | WinUI 3 Window | [WinUI gallery](https://github.com/RuchirChawdhry/FluentX/tree/main/samples/FluentX.Gallery.WinUI) |

[Read the documentation](https://ruchirchawdhry.github.io/FluentX/) for installation, framework quickstarts and practical examples. FluentX integrates native tabs, centered command search, a lightning action and a configurable background. In the galleries, press Ctrl+K and enter Iris, Mint or Peach.

## Develop on Windows x64

Use PowerShell 7 and .NET 10 SDK 10.0.405. Install the matching Windows App Runtime 2.7 for the unpackaged WinUI gallery. The tool script places verified Task 3.55.0 and WinApp CLI 0.8.0 binaries on the current process PATH.

```powershell
./scripts/tools.ps1
task build
task test
task pack
./scripts/verify-packages.ps1
task gallery:wpf
task gallery:winui
```

`task test` runs non-desktop tests in both packages. Desktop tests use the explicit `Desktop` category. After building, run a focused scenario on an interactive Windows desktop with `task test:wpf FILTER=FullyQualifiedName~GalleryLayoutTests.TitleBarAlignment`. Use `task test:layout` for the complete gallery suite. The WinUI gallery and desktop tests use Microsoft.Windows.CsWin32 privately for window DPI. Neither title bar package requires it.

Use `task test:winui FILTER=FullyQualifiedName~ReservesBothSides` for a single check. Tests and packing reuse existing binaries. Pass CONFIG=Release consistently to build, test and pack for release builds. Packages land in .artifacts/package/{configuration}. Local builds include both galleries. CI builds the libraries and tests first, then compiles both galleries together against the local NuGet feed. Their isolated restore directory is keyed by both package hashes.

See [architecture](docs/adr/0001-title-bar.md), [roadmap](ROADMAP.md) and [changes](CHANGELOG.md). MIT licensed.
