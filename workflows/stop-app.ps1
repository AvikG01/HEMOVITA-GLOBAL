# ==============================================================================
# Script: stop-app.ps1
# Description: Stops running instances of BloodDonationAPI and BloodDonationClient
# ==============================================================================

Write-Host "🛑 Stopping Blood Donation System processes..." -ForegroundColor Yellow

$stopped = 0

# Find and stop dotnet processes matching our projects
Get-Process -Name "dotnet", "BloodDonationAPI" -ErrorAction SilentlyContinue | ForEach-Object {
    try {
        $cmd = (Get-CimInstance Win32_Process -Filter "ProcessId = $($_.Id)").CommandLine
        if ($cmd -match "BloodDonationAPI" -or $cmd -match "BloodDonationClient") {
            Write-Host "Terminating process ID: $($_.Id)..." -ForegroundColor Gray
            Stop-Process -Id $_.Id -Force
            $stopped++
        }
    } catch {}
}

if ($stopped -gt 0) {
    Write-Host "✅ Stopped $stopped Blood Donation process(es)." -ForegroundColor Green
} else {
    Write-Host "ℹ️ No running Blood Donation processes found." -ForegroundColor DarkGray
}
