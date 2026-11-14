using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DiscordRPC4OneNote;

public static class OneNoteFocusDetector
{
    [DllImport("user32.dll")]
    private static extern nint GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(
        nint hWnd,
        out uint processId
    );

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindowVisible(nint hWnd);

    public static bool IsOneNoteWindowOpen()
    {
        foreach (Process process in Process.GetProcessesByName("ONENOTE"))
        {
            using (process)
            {
                try
                {
                    process.Refresh();
                    nint mainWindow = process.MainWindowHandle;
                    if (mainWindow != nint.Zero && IsWindowVisible(mainWindow)) return true;
                }
                catch (InvalidOperationException) { }
            }
        }

        return false;
    }

    public static bool IsOneNoteForeground()
    {
        nint foregroundWindow = GetForegroundWindow();
        if (foregroundWindow == nint.Zero) return false;

        GetWindowThreadProcessId(foregroundWindow, out uint foregroundProcessId);
        if (foregroundProcessId == 0) return false;

        try
        {
            using Process process = Process.GetProcessById((int)foregroundProcessId);

            return string.Equals(
                process.ProcessName,
                "ONENOTE",
                StringComparison.OrdinalIgnoreCase
            );
        }
        catch (ArgumentException) { return false; }
        catch (InvalidOperationException) { return false; }
    }
}
