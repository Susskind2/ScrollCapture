param(
    [string]$Configuration = "Release",
    [string]$AppVersion = "1.0.0"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$portablePublishScript = Join-Path $root "publish-win-x64.ps1"
$issPath = Join-Path $root "installer\ScrollCapturePdfTool.iss"
$installerOutput = Join-Path $root "publish\installer"

$isccCandidates = @(
    "C:\Program Files (x86)\Inno Setup 6\ISCC.exe",
    "C:\Program Files\Inno Setup 6\ISCC.exe",
    "D:\Program Files\Inno Setup 6\ISCC.exe"
)

$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1

if (-not $iscc) {
    throw "ISCC.exe was not found. Please install Inno Setup 6 first."
}

$portableArgs = @(
    "-NoProfile",
    "-ExecutionPolicy", "Bypass",
    "-File", $portablePublishScript,
    "-Configuration", $Configuration
)

& powershell.exe @portableArgs

New-Item -ItemType Directory -Force -Path $installerOutput | Out-Null

$isccArgs = @(
    "/DMyAppVersion=$AppVersion",
    $issPath
)

& $iscc @isccArgs

Write-Host ""
Write-Host "Installer published to: $installerOutput"
