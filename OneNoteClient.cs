using System.Runtime.InteropServices;
using System.Xml.Linq;
using OneNote = Microsoft.Office.Interop.OneNote;

namespace DiscordRPC4OneNote;

public sealed class OneNoteClient : IDisposable
{
    private OneNote.Application? _application;
    public bool IsConnected => _application is not null;

    public bool Connect()
    {
        if (_application is not null) return true;

        try
        {
            _application = new OneNote.Application();
            Console.WriteLine("COM activation succeeded.");
            return true;
        }
        catch (COMException ex)
        {
            Console.WriteLine($"OneNote COM activation failed: 0x{ex.HResult:X8}");
            _application = null;
            return false;
        }
    }

    public (string Notebook, string Section, string Page)? GetCurrentLocation()
    {
        if (_application is null) throw new InvalidOperationException("Not connected to OneNote.");

        _application.GetHierarchy(
            null,
            OneNote.HierarchyScope.hsPages,
            out string hierarchyXml
        );

        var document = XDocument.Parse(hierarchyXml);
        var root = document.Root ?? throw new InvalidOperationException("OneNote returned an empty hierarchy.");

        XNamespace ns = root.Name.Namespace;

        var currentPage = document
            .Descendants(ns + "Page")
            .FirstOrDefault(page =>
                (string?)page.Attribute("isCurrentlyViewed") == "true"
            );

        if (currentPage is null) return null;
        var section = currentPage.Ancestors(ns + "Section").FirstOrDefault();
        var notebook = currentPage.Ancestors(ns + "Notebook").FirstOrDefault();

        if (section is null || notebook is null) return null;
        return (
            (string?)notebook.Attribute("name") ?? "Unknown",
            (string?)section.Attribute("name") ?? "Unknown",
            (string?)currentPage.Attribute("name") ?? "Untitled"
        );
    }

    public void Disconnect()
    {
        if (_application is null) return;
        var application = _application;
        _application = null;

        try
        {
            Marshal.FinalReleaseComObject(application);
            Console.WriteLine("COM reference released.");
        }
        catch (InvalidComObjectException) { }
    }

    public void Dispose() => Disconnect();
}
