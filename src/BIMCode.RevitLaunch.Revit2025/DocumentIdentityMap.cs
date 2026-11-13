using Autodesk.Revit.DB;

namespace BIMCode.RevitLaunch.Revit2025;

internal sealed class IdentityCapacityException : Exception;

// Revit objects are retained only here, on the Revit API thread. None enter the log.
internal sealed class DocumentIdentityMap(int capacity)
{
    private sealed record Entry(Document Document, int Hash, Guid Id);
    private readonly List<Entry> entries = [];
    private readonly Dictionary<int, Guid> closing = [];
    private readonly int thread = Environment.CurrentManagedThreadId;

    private void CheckThread()
    {
        if (thread != Environment.CurrentManagedThreadId) throw new InvalidOperationException("invalid_api_thread");
    }

    public Guid Get(Document document)
    {
        CheckThread();
        int hash = document.GetHashCode();
        foreach (var entry in entries)
            if (entry.Hash == hash && entry.Document.IsValidObject && document.Equals(entry.Document))
                return entry.Id;
        if (entries.Count >= capacity) throw new IdentityCapacityException();
        var id = Guid.NewGuid();
        entries.Add(new(document, hash, id));
        return id;
    }

    public Guid? Find(Document document)
    {
        CheckThread();
        int hash = document.GetHashCode();
        return entries.FirstOrDefault(x => x.Hash == hash && x.Document.IsValidObject && document.Equals(x.Document))?.Id;
    }

    public Guid Closing(int eventId, Document document)
    {
        CheckThread();
        if (closing.Count >= capacity || closing.ContainsKey(eventId))
            throw new IdentityCapacityException();
        Guid id = Get(document);
        closing.Add(eventId, id);
        return id;
    }

    public Guid? Closed(int eventId, bool succeeded)
    {
        CheckThread();
        if (!closing.Remove(eventId, out Guid id)) return null;
        // Remove by our copied ID, without calling API methods on a closed Document.
        if (succeeded) entries.RemoveAll(x => x.Id == id);
        return id;
    }
}
