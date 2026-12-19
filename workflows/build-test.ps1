# ==============================================================================
# Script: build-test.ps1
# Description: Restores and builds the entire BloodDonationApp solution
# ==============================================================================

$dotnet = "$env:USERPROFILE\.dotnet\dotnet.exe"
if (-not (Test-Path $dotnet)) {
    $dotnet = "dotnet"
}

$parent = Split-Path -Parent $PSScriptRoot
if (Test-Path "$parent\BloodDonationApp.sln") {
    $solutionFolder = $parent
} elseif (Test-Path "$parent\BloodDonationApp\BloodDonationApp.sln") {
    $solutionFolder = "$parent\BloodDonationApp"
} else {
    $solutionFolder = $PSScriptRoot
}
$sln = "$solutionFolder\BloodDonationApp.sln"

Write-Host "🔨 Restoring packages and building solution: $sln" -ForegroundColor Cyan
& $dotnet build $sln

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Solution built successfully with 0 errors!" -ForegroundColor Green
} else {
    Write-Host "❌ Build failed. Check compiler output above." -ForegroundColor Red
}
