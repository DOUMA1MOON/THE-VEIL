$ErrorActionPreference = "Stop"

Set-Location $PSScriptRoot

Write-Host "Restoring GameHost..."
dotnet restore .\GameHost.csproj

Write-Host "Building Android APK..."
dotnet build .\GameHost.csproj -c Release

$apk = Get-ChildItem .\bin\Release\net10.0-android -Filter *.apk -Recurse -ErrorAction SilentlyContinue |
    Select-Object -First 1

if (-not $apk) {
    throw "ERROR: APK was not produced."
}

Write-Host "APK: $($apk.FullName)"
