#requires -Version 7.0
param(
    [Parameter(Mandatory)][long]$WindowHandle,
    [Parameter(Mandatory)][int]$AppProcessId,
    [Parameter(Mandatory)][string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
$winapp = (Get-Command winapp -CommandType Application).Source
$null = New-Item -ItemType Directory -Path $OutputDirectory -Force
$window = @('-w', [string]$WindowHandle)
$appTarget = @('-a', [string]$AppProcessId)

function Ui {
    & $winapp ui @args
    if ($LASTEXITCODE -ne 0) { throw "WinApp UI command failed ($LASTEXITCODE): $args" }
}
function Click($selector, $type) { Ui click $selector @window --type $type }
function Invoke-Control($selector, $operation, $type) { Ui invoke $selector @window --action $operation --type $type }
function Toggle($selector, [bool]$on) {
    $operation = if ($on) { 'toggle-on' } else { 'toggle-off' }
    Invoke-Control $selector $operation CheckBox
}
function Keys($keys) { Ui send-keys $keys @window }
function Pick-Option($selector, [int]$index) {
    Click $selector ComboBox
    $keys = (@('home') + @('down') * $index + @('enter')) -join ' '
    Keys $keys
}
function Shot([string]$name, [switch]$Popup) {
    Write-Host "Capturing $name"
    Start-Sleep -Milliseconds 350
    $file = Join-Path $OutputDirectory "$name.png"
    $target = if ($Popup) { $appTarget } else { $window }
    Ui screenshot @target --output $file
    if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "WinApp did not produce $file" }
    $image = & magick identify -ping -format '%m %w %h' $file
    if ($LASTEXITCODE -ne 0 -or $image -notmatch '^PNG [1-9]\d* [1-9]\d*$') {
        throw "Invalid screenshot $file"
    }
}

# Cover named visual states one option at a time, not every combination of settings.
Click LightMode RadioButton
Shot 'theme-light'
Click DarkMode RadioButton
Shot 'theme-dark'
Invoke-Control AeroLight invoke Button
Shot 'theme-aero-light'
Invoke-Control AeroDark invoke Button
Shot 'theme-aero-dark'
Click System RadioButton
Shot 'theme-system'

Invoke-Control Commands select TabItem
Shot 'tab-commands'
Invoke-Control Overview select TabItem
Toggle FullHeight $true
Shot 'tabs-full-height'
Toggle FullHeight $false
Toggle NoTabs $true
Shot 'tabs-hidden'
Toggle NoTabs $false
Toggle ShowAdd $false
Shot 'tabs-without-add-button'
Toggle ShowAdd $true

Toggle ShowSearch $false
Shot 'command-search-hidden'
Toggle ShowSearch $true
Keys 'ctrl+k'
Shot 'command-search-focused'
Keys 'escape'
Toggle ShowAction $false
Shot 'quick-action-hidden'
Toggle ShowAction $true
Pick-Option Placement 1
Shot 'quick-action-left-of-search'
Pick-Option Placement 2
Shot 'quick-action-right-of-search'
Pick-Option Placement 0
Shot 'quick-action-before-minimize'

foreach ($palette in 'Iris', 'Mint', 'Peach', 'Neutral') {
    Invoke-Control $palette invoke Button
    Shot "palette-$($palette.ToLowerInvariant())"
}

Pick-Option LeftLogo 0
Shot 'logo-left-none'
Pick-Option LeftLogo 2
Shot 'logo-left-action'
Pick-Option LeftLogo 1
Pick-Option RightLogo 0
Shot 'logo-right-none'
Pick-Option RightLogo 2
Shot 'logo-right-action'
Pick-Option RightLogo 1

Toggle Inspect $true
Shot 'layout-inspector'
Toggle BoundsLayer $false
Shot 'layout-without-bounds'
Toggle BoundsLayer $true
Toggle AxesLayer $false
Shot 'layout-without-centers'
Toggle AxesLayer $true
Toggle SpacingLayer $false
Shot 'layout-without-gaps'
Toggle SpacingLayer $true
Toggle InsetsLayer $true
Shot 'layout-with-insets'
Toggle InsetsLayer $false
Toggle RegionsLayer $true
Shot 'layout-with-input-regions'
Toggle RegionsLayer $false
Pick-Option GridStep 1
Shot 'layout-grid-4-dip'
Pick-Option GridStep 2
Shot 'layout-grid-8-dip'
Toggle Inspect $false

Click LogoButton Button
Shot 'logo-menu' -Popup
