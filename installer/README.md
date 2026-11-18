# DiscordRPC4OneNote — Windows Release
DiscordRPC4OneNote shows your currently viewed OneNote notebook, section, and page on your Discord profile.

## Install
1. Download the latest `DiscordRPC4OneNote-win-x64.zip` from GitHub Releases.
2. Extract the ZIP to a folder.
3. Run `install.ps1`.
4. If script execution is blocked, open PowerShell in the extracted folder and run:

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\install.ps1
   ```

The installer will install the application for your Windows user, register it to start at login, and launch it.

**You do not need to run the executable manually after installation.**

## Use
- Keep the Discord desktop client running.
- Open OneNote.
- Your current notebook, section, and page will appear in Discord Rich Presence.
- Switching pages updates the activity.
- When OneNote closes, Rich Presence clears.
- When OneNote opens again, a new Rich Presence session begins with a reset timer.

The companion runs silently in the background. It does not create a system-tray icon.

## Uninstall
Run `uninstall.ps1` from the extracted release folder and confirm when prompted.

The installed application and scheduled task are removed. Logs are intentionally preserved.

## Troubleshooting
### No Discord activity
- Make sure Discord desktop is running.
- Open OneNote and wait briefly.
- Check Discord's activity/privacy settings.

### Need to inspect logs?
Open:

```text
%LOCALAPPDATA%\DiscordRPC4OneNote\monitor.log
```

### Already running?
Only one instance is allowed. Starting another instance will simply exit.

## Files in this release
- `DiscordRPC4OneNote.exe` — the application.
- `install.ps1` — installs the app and configures automatic startup.
- `uninstall.ps1` — removes the installation and scheduled task.
