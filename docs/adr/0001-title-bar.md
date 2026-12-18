# 0001 · Compose existing title bars

Use [WinUI TitleBar](https://learn.microsoft.com/windows/apps/develop/title-bar) and [WPF UI](https://github.com/lepoco/wpfui) for caption handling. Keep native search and tabs available to consumers. WPF UI supplies the Fluent window integration on top of WPF. No custom window procedure is needed.

Reviewed [WinUI Gallery](https://github.com/microsoft/WinUI-Gallery) examples gallery-titlebar-1 and gallery-tabview-1 and [Community Toolkit Labs](https://github.com/CommunityToolkit/Labs-Windows). The needed controls already ship in the stable libraries.

Use [SDK artifacts output](https://learn.microsoft.com/dotnet/core/sdk/artifacts-output) with project and configuration subfolders. .NET SDK 10.0.405 supports the 26100 Windows target. BuildTools 28000 is independently versioned. WinUI NuGet consumers need compiled XBF beside the package's XAML under NuGet's normalized framework directory.
