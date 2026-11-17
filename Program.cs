using DiscordRPC4OneNote;
using System.Runtime.InteropServices;

internal static class Program
{
    private const string MutexName = @"Local\DiscordRPC4OneNote_SingleInstance";

    [STAThread]
    private static void Main()
    {
        using var mutex = new Mutex(
            initiallyOwned: true,
            name: MutexName,
            createdNew: out bool isFirstInstance
        );

        if (!isFirstInstance) return;
        RunApplication();
    }

    private static void RunApplication()
    {
        string logDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DiscordRPC4OneNote");
        Directory.CreateDirectory(logDirectory);

        string logPath = Path.Combine(logDirectory, "monitor.log");

        using var logWriter = new StreamWriter(logPath, append: true)
        {
            AutoFlush = true
        };

        Console.SetOut(logWriter);
        Console.SetError(logWriter);

        Log("DiscordRPC4OneNote started.");

        using var oneNote = new OneNoteClient();
        using var discord = new DiscordPresenceClient();

        bool oneNoteConnected = false;
        bool oneNoteSessionActive = false;
        bool discordWasConnected = false;

        string? lastLocation = null;
        string? lastPresenceKey = null;
        bool? lastFocusState = null;

        try
        {
            while (true)
            {
                bool windowOpen = OneNoteFocusDetector.IsOneNoteWindowOpen();
                if (!windowOpen)
                {
                    if (oneNoteSessionActive || oneNoteConnected)
                    {
                        Log("OneNote closed. Cleaning up session...");

                        discord.ClearPresence();
                        oneNote.Disconnect();

                        oneNoteConnected = false;
                        oneNoteSessionActive = false;

                        lastLocation = null;
                        lastPresenceKey = null;
                        lastFocusState = null;

                        Log("OneNote session ended. Waiting for OneNote...");
                    }

                    Thread.Sleep(1000);
                    continue;
                }

                if (!oneNoteConnected)
                {
                    Log("Connecting to OneNote...");

                    oneNoteConnected = oneNote.Connect();
                    if (!oneNoteConnected)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }

                    Log("Connected to OneNote.");

                    if (!oneNoteSessionActive)
                    {
                        discord.StartSession();
                        oneNoteSessionActive = true;
                        Log("New OneNote session started.");
                    }

                    lastLocation = null;
                    lastPresenceKey = null;
                    lastFocusState = null;
                }

                bool discordConnected = discord.Connect();
                if (discordConnected && !discordWasConnected)
                {
                    lastPresenceKey = null;
                    Log("Discord connected.");
                }
                discordWasConnected = discordConnected;

                try
                {
                    var location = oneNote.GetCurrentLocation();
                    bool focused = OneNoteFocusDetector.IsOneNoteForeground();
                    if (location is null)
                    {
                        if (lastLocation != "No current page")
                        {
                            Log("No current page.");
                            lastLocation = "No current page";
                        }

                        discord.ClearPresence();
                        lastPresenceKey = null;
                    }
                    else
                    {
                        var (Notebook, Section, Page) = location.Value;
                        string locationText = $"{Notebook} / {Section} / {Page}";
                        if (locationText != lastLocation)
                        {
                            Log($"Current location: {locationText}");
                            lastLocation = locationText;
                        }

                        if (lastFocusState != focused)
                        {
                            Log($"OneNote focus: {(focused ? "FOCUSED" : "NOT FOCUSED")}");
                            lastFocusState = focused;
                        }

                        string presenceKey = $"{locationText}|{focused}";
                        if (presenceKey != lastPresenceKey)
                        {
                            discord.UpdatePresence(Notebook, Section, Page, focused);
                            lastPresenceKey = presenceKey;
                        }
                    }
                }
                catch (COMException ex)
                {
                    Log($"OneNote COM error: 0x{ex.HResult:X8}");

                    discord.ClearPresence();
                    oneNote.Disconnect();

                    oneNoteConnected = false;

                    lastLocation = null;
                    lastPresenceKey = null;
                    lastFocusState = null;
                }

                Thread.Sleep(1000);
            }
        }
        catch (Exception ex)
        {
            Log($"Unexpected error: {ex}");
        }
        finally
        {
            Log("Releasing resources...");

            discord.ClearPresence();
            oneNote.Disconnect();

            Log("DiscordRPC4OneNote stopped.");
        }
    }

    private static void Log(string message) => Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
}
