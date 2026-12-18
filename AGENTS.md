# FluentX

Use PowerShell 7 and the pinned stable .NET 10 SDK. Run ./scripts/tools.ps1 for repository-local Task and WinApp CLI. Keep generated files in .artifacts. Use task test:wpf or task test:winui with FILTER after building only changed projects. Never build inside test or pack tasks.

Check Microsoft Learn and GitHub before adding custom UI. Search with winapp find-ui and capture existing gallery windows with Get-Screenshot <process> -Out .artifacts. Prefer platform controls and permissively licensed dependencies. Keep WPF and WinUI NuGet consumers independent.

Commit and push each completed implementation, feature or fix to origin with a descriptive message. Do not publish packages without an explicit release request.

Run only tests for the change at hand. Keep new desktop UI scenarios independently filterable. Use task test:wpf FILTER=FullyQualifiedName~GalleryLayoutTests.AddNewTab for the new-tab scenario on both frameworks. Reserve the full UI suite for explicit requests.
