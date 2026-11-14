using DiscordRPC;

namespace DiscordRPC4OneNote;

public sealed class DiscordPresenceClient : IDisposable
{
    private const string ApplicationId = "1571111936160960643";
    private const string LargeImageKey = "logo";
    private DateTime? _sessionStartTime;
    private readonly DiscordRpcClient _client;

    public bool IsConnected => _client.IsInitialized;

    public DiscordPresenceClient() => _client = new DiscordRpcClient(ApplicationId);

    public bool Connect()
    {
        if (_client.IsInitialized) return true;

        try
        {
            bool connected = _client.Initialize();

            if (connected)
            {
                _sessionStartTime = DateTime.UtcNow;
                Console.WriteLine("Connected to Discord.");
            }

            return connected;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Discord connection failed: {ex.Message}");
            return false;
        }
    }

    public void UpdatePresence(string notebook, string section, string page, bool isFocused)
    {
        if (!_client.IsInitialized) return;

        string details = $"Viewing {page}";
        string state = isFocused
            ? $"{notebook} / {section}"
            : $"In background • {notebook} / {section}";

        try
        {
            _client.SetPresence(new RichPresence
            {
                Details = Truncate(details, 128),
                State = Truncate(state, 128),
                Timestamps = new Timestamps
                {
                    Start = _sessionStartTime
                },
                Assets = new Assets
                {
                    LargeImageKey = LargeImageKey,
                    LargeImageText = "Microsoft OneNote"
                }
            });

            Console.WriteLine("Discord presence updated.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Discord presence update failed: {ex.Message}");
        }
    }

    public void ClearPresence()
    {
        if (!_client.IsInitialized) return;

        try
        {
            _client.ClearPresence();
            Console.WriteLine("Discord presence cleared.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not clear Discord presence: {ex.Message}");
        }
    }

    private static string Truncate(string value, int maxLength) => value.Length <= maxLength ? value : value[..(maxLength - 3)] + "...";

    public void Dispose()
    {
        try { ClearPresence(); }
        finally { _client.Dispose(); }
    }
}
