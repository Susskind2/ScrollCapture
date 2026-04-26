param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$output = Join-Path $root "publish\\win-x64"
$project = Join-Path $root "ScrollCapturePdfTool.App\\ScrollCapturePdfTool.App.csproj"
$config = Join-Path $root "NuGet.Config"

dotnet restore `
    $project `
    -r win-x64 `
    --configfile $config

dotnet publish `
    $project `
    -c $Configuration `
    -r win-x64 `
    --self-contained true `
    --no-restore `
    /p:PublishSingleFile=true `
    /p:EnableCompressionInSingleFile=true `
    /p:IncludeNativeLibrariesForSelfExtract=true `
    /p:DebugType=None `
    /p:DebugSymbols=false `
    -o $output `
    --configfile $config

Write-Host ""
Write-Host "Published to: $output"
