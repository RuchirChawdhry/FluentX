param([switch]$TaskOnly)

$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot '../.artifacts/tools'
function Install-FluentXTool($repo, $version, $asset, $digest, $exe) {
    $dir = Join-Path $root "$exe-$version"
    if (!(Test-Path "$dir/$exe.exe")) {
        New-Item -ItemType Directory -Force $root | Out-Null
        Invoke-WebRequest "https://github.com/$repo/releases/download/v$version/$asset" -OutFile "$root/$asset"
        if ((Get-FileHash "$root/$asset").Hash -ne $digest) { throw "Invalid digest for $asset" }
        Expand-Archive "$root/$asset" $dir -Force
    }
    $env:Path = "$dir;$env:Path"
    & "$dir/$exe.exe" --version
}
Install-FluentXTool go-task/task 3.55.0 task_windows_amd64.zip f2f584bb9707daddd351c60e95f18ccee0d9215e95153364a09d78a08a9e5a4c task
if ($TaskOnly) { return }
Install-FluentXTool microsoft/WinAppCli 0.8.0 winappcli-x64.zip 67a8e1d39421a5ef5309c7017327c6a70ea6215a0e56e47ec22a7e9ec3b914e6 winapp
