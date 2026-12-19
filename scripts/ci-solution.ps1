# CI compiles the galleries against the packed libraries in verify-packages.ps1.
$ErrorActionPreference = 'Stop'
$root = Resolve-Path "$PSScriptRoot/.."
$dir = New-Item -ItemType Directory -Force "$root/.artifacts"
$solution = [xml](Get-Content "$root/FluentX.slnx" -Raw)
foreach ($project in $solution.SelectNodes('//Project')) {
    if ($project.Path -in @('samples/FluentX.Gallery.Wpf/FluentX.Gallery.Wpf.csproj', 'samples/FluentX.Gallery.WinUI/FluentX.Gallery.WinUI.csproj')) {
        $null = $project.ParentNode.RemoveChild($project)
    } else {
        $project.Path = "../$($project.Path)"
    }
}
$solution.Save("$dir/CI.slnx")
