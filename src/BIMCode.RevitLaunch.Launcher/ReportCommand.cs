using System.Text;
using BIMCode.RevitLaunch.Core;

namespace BIMCode.RevitLaunch.Launcher;

public sealed class ReportCommand(SessionStore store, Func<ProcessIdentity?, bool?>? processAlive = null)
{
    public DiagnosticReport Generate(Guid id, bool write = true)
    {
        var session = store.Read(id);
        var launcher = DiagnosticLog.ReadSnapshot(store.FileFor(id, "launcher.ndjson"), session, Producer.Launcher);
        var revit = DiagnosticLog.ReadSnapshot(store.FileFor(id, "revit.ndjson"), session, Producer.Revit);
        bool? alive = (processAlive ?? SessionStore.IsAlive)(session.Revit);
        var report = SessionReducer.Build(session, launcher, revit, DateTimeOffset.UtcNow,
            alive == true ? ClockStamp.Capture() : null, alive);
        if (write)
        {
            PathGuard.AtomicWrite(store.FileFor(id, "report.json"), ReportGenerator.Json(report));
            PathGuard.AtomicWrite(store.FileFor(id, "report.md"), ReportGenerator.Markdown(report));
        }
        return report;
    }

    public void Export(Guid id, string directory)
    {
        var report = Generate(id, write: false);
        string root = Path.GetFullPath(directory);
        string json = PathGuard.Inside(root, "report.json");
        string markdown = PathGuard.Inside(root, "report.md");
        if (File.Exists(json) || File.Exists(markdown)) throw new CommandFailure("export_files_exist");
        Directory.CreateDirectory(root);
        // CreateNew also rejects a racing writer. Never overwrite existing exports.
        using var jsonFile = new FileStream(json, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        using var markdownFile = new FileStream(markdown, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        jsonFile.Write(Encoding.UTF8.GetBytes(ReportGenerator.ExportJson(report)));
        markdownFile.Write(Encoding.UTF8.GetBytes(ReportGenerator.Markdown(report, sanitized: true)));
    }
}
