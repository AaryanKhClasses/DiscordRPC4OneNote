# DiscordRPC4OneNote
A lightweight Windows companion that displays your current Microsoft OneNote notebook, section, and page as Discord Rich Presence.

DiscordRPC4OneNote runs quietly in the background. It monitors OneNote and updates Discord Rich Presence when your current page or focus state changes.

## Features
- Displays the current OneNote page in Discord Rich Presence.
- Shows notebook and section context.
- Indicates whether OneNote is in the foreground or running in the background.
- Starts a fresh Rich Presence timer for each OneNote session.
- Clears Rich Presence when OneNote closes.
- Waits for OneNote to reopen and reconnects automatically.
- Runs without a console window or system-tray icon.
- Installs per-user; no application-wide installation is required.

## Requirements
- Windows
- Microsoft OneNote desktop (tested with OneNote 2021)
- Discord desktop client running

## Installation
Download the latest release ZIP from the [GitHub Releases](../../releases) page and extract it.

1. Extract the release ZIP to a folder.
2. Run `install.ps1` from the extracted folder.
3. If Windows blocks the script, open PowerShell in the extracted folder and run:

  ```powershell
  powershell -ExecutionPolicy Bypass -File .\install.ps1
  ```

The installer places the application in:

```text
%LOCALAPPDATA%\Programs\DiscordRPC4OneNote
```

It registers a Windows Scheduled Task to start the companion at user logon and starts it immediately.

## Uninstallation
Run `uninstall.ps1` from the release folder. Follow the prompt to confirm removal.

The uninstaller removes the scheduled task and installed application files. Application logs are preserved at:

```text
%LOCALAPPDATA%\DiscordRPC4OneNote
```

## How it works
DiscordRPC4OneNote monitors the OneNote desktop process and uses OneNote COM automation to read the currently viewed notebook, section, and page. It sends that information to Discord through Discord Rich Presence.

The companion process remains running while OneNote is closed, waiting for the next OneNote session. Rich Presence is cleared while OneNote is closed, and the session timer starts over when OneNote opens again.

## Troubleshooting
### Rich Presence is not appearing
- Ensure the Discord desktop client is running.
- Open OneNote and wait a few seconds.
- Confirm Discord activity/Rich Presence is enabled in Discord settings.

### Rich Presence does not update
- Try navigating to another OneNote page.
- Check the application log:

  ```text
  %LOCALAPPDATA%\DiscordRPC4OneNote\monitor.log
  ```

### The companion is already running
The application is single-instance. Launching another copy exits if an instance is already running.

## Development
The project is built with C# and .NET 10 and uses OneNote COM interop and Discord Rich Presence.

The release is published as a self-contained Windows x64 executable.

## Author
This project is created and maintained by [AaryanKhClasses](https://github.com/AaryanKhClasses). Contributions are welcome through GitHub pull requests and issues.

## License
See [LICENSE](LICENSE).
