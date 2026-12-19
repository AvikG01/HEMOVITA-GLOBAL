# ==============================================================================
# Script: run-app.ps1
# Description: Starts both BloodDonationAPI (backend) and BloodDonationClient (frontend)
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
$apiProject = "$solutionFolder\BloodDonationAPI\BloodDonationAPI.csproj"
$clientProject = "$solutionFolder\BloodDonationClient\BloodDonationClient.csproj"

Write-Host "🩸 Starting Blood Donation Event Management System..." -ForegroundColor Red

# 1. Start Backend API
Write-Host "▶ Starting Backend API on http://localhost:5234..." -ForegroundColor Yellow
$apiProcess = Start-Process -FilePath $dotnet -ArgumentList "run --project `"$apiProject`" --launch-profile http" -PassThru -WindowStyle Hidden

# 2. Start Frontend Client
Write-Host "▶ Starting Frontend Client on http://localhost:5063..." -ForegroundColor Cyan
$clientProcess = Start-Process -FilePath $dotnet -ArgumentList "run --project `"$clientProject`" --launch-profile http" -PassThru -WindowStyle Hidden

Start-Sleep -Seconds 4

Write-Host ""
Write-Host "==========================================================" -ForegroundColor Green
Write-Host "   ✅ Blood Donation App is Running!" -ForegroundColor Green
Write-Host "==========================================================" -ForegroundColor Green
Write-Host " Frontend Web UI:    http://localhost:5063" -ForegroundColor White
Write-Host " Backend API Docs:   http://localhost:5234" -ForegroundColor White
Write-Host " Backend API Base:   http://localhost:5234/api" -ForegroundColor White
Write-Host "----------------------------------------------------------"
Write-Host " Test Credentials:" -ForegroundColor DarkCyan
Write-Host "   Admin Account: admin@blooddonation.com  / Admin@123"
Write-Host "   Donor Account: john@example.com         / User@123"
Write-Host "==========================================================" -ForegroundColor Green
Write-Host " To stop all services, run: ./stop-app.ps1" -ForegroundColor Gray
