param(
    [switch]$Force
)

$ErrorActionPreference = "Stop"

$AppName = "DiscordRPC4OneNote"
$ExecutableName = "$AppName.exe"
$TaskName = "DiscordRPC4OneNote"

$InstallPath = Join-Path $env:LOCALAPPDATA "Programs\$AppName"
$InstalledExecutable = Join-Path $InstallPath $ExecutableName

Write-Host ""
Write-Host "========================================"
Write-Host "  $AppName Uninstaller"
Write-Host "========================================"
Write-Host ""

$OneNoteProcess = Get-Process -Name "ONENOTE" -ErrorAction SilentlyContinue

if ($OneNoteProcess) {
    throw "Please close OneNote before uninstalling $AppName."
}

if (-not $Force) {
    $Confirmation = Read-Host "Are you sure you want to uninstall $AppName? (y/n)"

    if ($Confirmation -notin @("y", "Y")) {
        Write-Host "Uninstallation cancelled."
        exit 0
    }
}

Write-Host "Removing scheduled task..."

$Task = Get-ScheduledTask -TaskName $TaskName -ErrorAction SilentlyContinue
if ($Task) {
    if ($Task.State -eq "Running") {
        Stop-ScheduledTask -TaskName $TaskName -ErrorAction Stop
    }

    Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false -ErrorAction Stop
    Write-Host "Scheduled task removed." -ForegroundColor Green
}
else {
    Write-Host "Scheduled task not found. Skipping."
}

Write-Host "Checking for running companion processes..."

$Processes = Get-CimInstance Win32_Process -Filter "Name = '$ExecutableName'" -ErrorAction SilentlyContinue
foreach ($Process in $Processes) {
    if ($Process.ExecutablePath -and
        $Process.ExecutablePath -ieq $InstalledExecutable) {
        Stop-Process -Id $Process.ProcessId -Force -ErrorAction Stop
        Write-Host "Installed companion stopped."
    }
}

if (Test-Path $InstallPath) {
    Write-Host "Removing installation directory..."
    Remove-Item $InstallPath -Recurse -Force
    Write-Host "Application files removed." -ForegroundColor Green
}
else {
    Write-Host "Installation directory not found. Skipping."
}

Write-Host ""
Write-Host "========================================"
Write-Host "  Uninstallation completed!"
Write-Host "========================================"
Write-Host ""
Write-Host "Application logs were preserved at:"
Write-Host "  $env:LOCALAPPDATA\$AppName"
Write-Host ""
