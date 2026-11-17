param(
    [string]$SourcePath = $PSScriptRoot
)

$ErrorActionPreference = "Stop"
$AppName = "DiscordRPC4OneNote"
$ExecutableName = "$AppName.exe"
$TaskName = "DiscordRPC4OneNote"

$InstallRoot = Join-Path $env:LOCALAPPDATA "Programs"
$InstallPath = Join-Path $InstallRoot $AppName
$SourcePath = [System.IO.Path]::GetFullPath($SourcePath)

Write-Host ""
Write-Host "========================================"
Write-Host "  $AppName Installer"
Write-Host "========================================"
Write-Host ""

if (-not (Test-Path $SourcePath -PathType Container)) {
    throw "Source directory does not exist: $SourcePath"
}

$SourceExecutable = Join-Path $SourcePath $ExecutableName
if (-not (Test-Path $SourceExecutable -PathType Leaf)) {
    throw "Could not find $ExecutableName in: $SourcePath"
}

$RunningProcesses = Get-Process -Name $AppName -ErrorAction SilentlyContinue
if ($RunningProcesses) {
    Write-Host "The application is currently running." -ForegroundColor Yellow
    Write-Host "Close OneNote and wait for DiscordRPC4OneNote to exit."
    throw "Installation cancelled because the application is running."
}

New-Item -ItemType Directory -Path $InstallRoot -Force | Out-Null
$StagingPath = Join-Path $InstallRoot ".$AppName.installing"
$BackupPath = Join-Path $InstallRoot ".$AppName.backup"

try {
    if (Test-Path $StagingPath) {
        Remove-Item $StagingPath -Recurse -Force
    }

    if (Test-Path $BackupPath) {
        Remove-Item $BackupPath -Recurse -Force
    }

    Write-Host "Preparing installation..."

    New-Item -ItemType Directory -Path $StagingPath -Force | Out-Null

    Get-ChildItem -Path $SourcePath -Force |
        Copy-Item -Destination $StagingPath -Recurse -Force

    if (-not (Test-Path (Join-Path $StagingPath $ExecutableName))) {
        throw "Executable missing from staging directory."
    }

    Write-Host "Installing files..."

    if (Test-Path $InstallPath) {
        Move-Item -Path $InstallPath -Destination $BackupPath
    }

    try {
        Move-Item -Path $StagingPath -Destination $InstallPath
    }
    catch {
        if ((Test-Path $BackupPath) -and -not (Test-Path $InstallPath)) {
            Move-Item -Path $BackupPath -Destination $InstallPath
        }

        throw
    }

    if (Test-Path $BackupPath) {
        Remove-Item $BackupPath -Recurse -Force
    }

    Write-Host "Registering scheduled task..."

    $InstalledExecutable = Join-Path $InstallPath $ExecutableName
    $Action = New-ScheduledTaskAction -Execute $InstalledExecutable -WorkingDirectory $InstallPath
    $Trigger = New-ScheduledTaskTrigger -AtLogOn
    $Principal = New-ScheduledTaskPrincipal -UserId ([System.Security.Principal.WindowsIdentity]::GetCurrent().Name) -LogonType Interactive -RunLevel Limited
    $Settings = New-ScheduledTaskSettingsSet -StartWhenAvailable -ExecutionTimeLimit ([TimeSpan]::Zero) -MultipleInstances IgnoreNew

    try {
        Register-ScheduledTask -TaskName $TaskName -Action $Action -Trigger $Trigger -Principal $Principal -Settings $Settings -Description "Monitors Microsoft OneNote and updates Discord Rich Presence." -Force -ErrorAction Stop | Out-Null

        $RegisteredTask = Get-ScheduledTask -TaskName $TaskName -ErrorAction Stop
        if (-not $RegisteredTask) {
            throw "Scheduled task registration could not be verified."
        }

        Write-Host "Scheduled task registered successfully." -ForegroundColor Green
        Start-ScheduledTask -TaskName $TaskName -ErrorAction Stop
        Write-Host "Companion started successfully." -ForegroundColor Green
    }
    catch {
        Write-Host ""
        Write-Host "Automatic startup configuration failed!" -ForegroundColor Red
        Write-Host $_.Exception.Message -ForegroundColor Red
        Write-Host ""
        throw "Application installed, but scheduled task registration/startup failed."
    }

    Write-Host ""
    Write-Host "Installation completed successfully!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Installed at:"
    Write-Host "  $InstallPath"
    Write-Host ""
    Write-Host "Automatic startup has been configured." -ForegroundColor Green
}
finally {
    if (Test-Path $StagingPath) {
        Remove-Item $StagingPath -Recurse -Force
    }
}
