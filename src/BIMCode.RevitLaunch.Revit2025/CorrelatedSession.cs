using System.Diagnostics;
using System.Text.Json;
using BIMCode.RevitLaunch.Core;

namespace BIMCode.RevitLaunch.Revit2025;

internal sealed class CorrelatedSession
{
    public SessionDescriptor Descriptor { get; }
    public ProcessIdentity Process { get; }
    public DiagnosticLog Log { get; }

    public CorrelatedSession(Guid id, string nonce, string version, ClockStamp startup)
    {
        using var process = System.Diagnostics.Process.GetCurrentProcess();
        Process = new(Producer.Revit, process.Id, new DateTimeOffset(process.StartTime.ToUniversalTime()));
        // This provisional descriptor is memory-only; it is never persisted as session metadata.
        Descriptor = new SessionDescriptor
        {
            SessionId = id, Nonce = nonce, Created = startup,
            Launcher = new(Producer.Launcher, 1, DateTimeOffset.UnixEpoch)
        };
        string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BIMCode", "RevitLaunch", "sessions", id.ToString("D"));
        string manifest = Path.Combine(directory, "session.json");
        string logPath = Path.Combine(directory, "revit.ndjson");
        Log = new DiagnosticLog(Descriptor, Process, () =>
        {
            NoReparse(logPath);
            return new FileStream(logPath, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
        }, () => SessionContract.AwaitCorrelationAsync(() =>
        {
            NoReparse(manifest);
            if (!File.Exists(manifest)) return Task.FromResult<SessionDescriptor?>(null);
            using var file = new FileStream(manifest, FileMode.Open, FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);
            if (file.Length > 16384) return Task.FromResult<SessionDescriptor?>(null);
            var descriptor = JsonSerializer.Deserialize<SessionDescriptor>(file, DiagnosticJson.Options);
            // Capture limits are fixed for M1; reject a descriptor that tries to expand/change them.
            if (descriptor?.Limits != new CaptureLimits() || descriptor.Deadlines != new ObservationDeadlines())
                throw new InvalidDataException("invalid_limits");
            return Task.FromResult<SessionDescriptor?>(descriptor);
        }, id, nonce, Process, version, TimeSpan.FromSeconds(10)));
    }

    private static void NoReparse(string path)
    {
        for (string? current = Path.GetFullPath(path); current is not null; current = Path.GetDirectoryName(current))
        {
            try
            {
                if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("unsafe_session_path");
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
        }
    }
}
