using DiscordRPC4OneNote;
using System.Runtime.InteropServices;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        using var oneNote = new OneNoteClient();
        using var discord = new DiscordPresenceClient();
        using var cancellation = new CancellationTokenSource();

        void cancelHandler(object? _, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            cancellation.Cancel();
        }

        Console.CancelKeyPress += cancelHandler;

        bool oneNoteConnected = false;
        bool waitingMessageShown = false;
        bool discordWasConnected = false;

        string? lastLocation = null;
        string? lastPresenceKey = null;
        bool? lastFocusState = null;

        Console.WriteLine("DiscordRPC4OneNote monitor started.");
        Console.WriteLine("Press Ctrl+C to exit.");
        Console.WriteLine();

        try
        {
            while (!cancellation.IsCancellationRequested)
            {
                bool windowOpen = OneNoteFocusDetector.IsOneNoteWindowOpen();

                if (!windowOpen)
                {
                    if (oneNoteConnected)
                    {
                        Console.WriteLine("OneNote window closed. Disconnecting...");

                        discord.ClearPresence();
                        oneNote.Disconnect();

                        oneNoteConnected = false;
                        lastLocation = null;
                        lastPresenceKey = null;
                        lastFocusState = null;

                        Console.WriteLine("OneNote disconnected. Waiting for it to reopen.");
                    }
                    else if (!waitingMessageShown)
                    {
                        Console.WriteLine("Waiting for OneNote...");
                        waitingMessageShown = true;
                    }

                    cancellation.Token.WaitHandle.WaitOne(1000);
                    continue;
                }

                waitingMessageShown = false;

                if (!oneNoteConnected)
                {
                    Console.WriteLine("OneNote detected. Connecting...");

                    oneNoteConnected = oneNote.Connect();
                    if (!oneNoteConnected)
                    {
                        cancellation.Token.WaitHandle.WaitOne(1000);
                        continue;
                    }

                    Console.WriteLine("Connected to OneNote.");

                    lastLocation = null;
                    lastPresenceKey = null;
                    lastFocusState = null;
                }

                bool discordConnected = discord.Connect();
                if (discordConnected && !discordWasConnected) lastPresenceKey = null;
                discordWasConnected = discordConnected;

                try
                {
                    var location = oneNote.GetCurrentLocation();
                    bool focused = OneNoteFocusDetector.IsOneNoteForeground();

                    if (location is null)
                    {
                        if (lastLocation != "No current page")
                        {
                            Console.WriteLine("No current page.");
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
                            Console.WriteLine($"Current location: {locationText}");
                            lastLocation = locationText;
                        }

                        if (lastFocusState != focused)
                        {
                            Console.WriteLine(
                                $"OneNote focus: " +
                                $"{(focused ? "FOCUSED" : "NOT FOCUSED")}"
                            );

                            lastFocusState = focused;
                        }

                        string presenceKey = $"{locationText}|{focused}";
                        if (presenceKey != lastPresenceKey)
                        {
                            discord.UpdatePresence(
                                Notebook,
                                Section,
                                Page,
                                focused
                            );

                            lastPresenceKey = presenceKey;
                        }
                    }
                }
                catch (COMException ex)
                {
                    Console.WriteLine($"OneNote COM error: 0x{ex.HResult:X8}");
                    Console.WriteLine("Releasing COM connection. Will retry...");

                    discord.ClearPresence();
                    oneNote.Disconnect();

                    oneNoteConnected = false;
                    lastLocation = null;
                    lastPresenceKey = null;
                    lastFocusState = null;
                }

                cancellation.Token.WaitHandle.WaitOne(1000);
            }
        }
        finally
        {
            discord.ClearPresence();
            oneNote.Disconnect();

            Console.CancelKeyPress -= cancelHandler;

            Console.WriteLine();
            Console.WriteLine("Monitor stopped.");
        }
    }
}
