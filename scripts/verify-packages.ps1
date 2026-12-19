param([string]$Configuration = 'Debug')
$ErrorActionPreference = 'Stop'
$root = Resolve-Path "$PSScriptRoot/.."
$feed = Resolve-Path "$root/.artifacts/package/$Configuration"
$fallback = $env:NUGET_PACKAGES ?? "$HOME/.nuget/packages"
New-Item -ItemType Directory -Force "$root/.artifacts/consumers" | Out-Null
Copy-Item "$root/samples/LayoutInspector.cs" "$root/.artifacts/consumers/" -Force
$version = (Select-Xml -Path "$root/Directory.Build.props" -XPath '//Version').Node.InnerText
$solution = [xml]'<Solution />'
$hashes = foreach ($ui in 'Wpf', 'WinUI') {
    $name = "FluentX.Gallery.$ui"
    $dir = "$root/.artifacts/consumers/$ui"
    New-Item -ItemType Directory -Force $dir | Out-Null
    Copy-Item "$root/samples/$name/*.xaml*" $dir -Force
    # Compile the non-default enum value through each consumer's XAML compiler.
    $window = "$dir/MainWindow.xaml"
    (Get-Content $window -Raw).Replace('QuickActionPlacement="BeforeMinimize"', 'QuickActionPlacement="Hidden"') |
        Set-Content $window -NoNewline
    if ($ui -eq 'WinUI') { Copy-Item "$root/samples/$name/NativeMethods.txt" $dir -Force }
    $source = Get-Content "$root/samples/$name/$name.csproj" -Raw
    $project = "$dir/Consumer.$ui.csproj"
    $package = "FluentX.TitleBar.$ui"

    if ($source -notmatch '<ProjectReference .+?/>') { throw "Missing project reference in $name" }
    $source -replace '<ProjectReference .+?/>', "<PackageReference Include=`"$package`" VersionOverride=`"$version`" />" |
        Set-Content $project
    $entry = $solution.CreateElement('Project')
    $entry.SetAttribute('Path', "$ui/Consumer.$ui.csproj")
    $null = $solution.DocumentElement.AppendChild($entry)
    (Get-FileHash "$feed/$package.$version.nupkg").Hash.Substring(0, 12)
}
# Share one MSBuild invocation, isolated from previous builds of the same package versions.
$consumerSolution = "$root/.artifacts/consumers/Consumers.slnx"
$solution.Save($consumerSolution)
$cache = "$root/.artifacts/consumer-packages/$($hashes -join '-')"
dotnet build $consumerSolution --artifacts-path "$root/.artifacts/smoke" -c $Configuration -p:RestoreAdditionalProjectSources="$feed" -p:RestoreFallbackFolders="$fallback" -p:RestorePackagesPath="$cache"
if ($LASTEXITCODE) { throw 'Package consumer build failed' }
