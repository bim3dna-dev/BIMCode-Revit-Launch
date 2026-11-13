using System.Diagnostics;
using BIMCode.RevitLaunch.Core;

namespace BIMCode.RevitLaunch.Launcher;

public interface ILaunchedProcess : IDisposable
{
    ClockStamp StartReturned { get; }
    ProcessIdentity Identity { get; }
    bool HasExited { get; }
    int ExitCode { get; }
    Task WaitForExitAsync(CancellationToken cancellationToken);
}

public interface IProcessLauncher
{
    ILaunchedProcess Start(ProcessStartInfo info);
}

public sealed class WindowsProcessLauncher : IProcessLauncher
{
    private sealed class Child(Process process, ClockStamp returned) : ILaunchedProcess
    {
        public ClockStamp StartReturned => returned;
        public ProcessIdentity Identity => new(Producer.Revit, process.Id,
            new DateTimeOffset(process.StartTime.ToUniversalTime()));
        public bool HasExited => process.HasExited;
        public int ExitCode => process.ExitCode;
        public Task WaitForExitAsync(CancellationToken token) => process.WaitForExitAsync(token);
        public void Dispose() => process.Dispose(); // Releasing our handle never kills the child.
    }
    public ILaunchedProcess Start(ProcessStartInfo info)
    {
        var process = Process.Start(info);
        var returned = ClockStamp.Capture(); // Before any PID/start-time metadata inspection.
        return new Child(process ?? throw new CommandFailure("process_start_failed"), returned);
    }
}

public sealed class LaunchCommand(SessionStore store, IProcessLauncher? processLauncher = null,
    Func<string, bool>? validateExecutable = null)
{
    public static string DefaultExecutable => Path.Combine(
        Environment.GetEnvironmentVariable("REVIT_2025_DIR") ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Autodesk", "Revit 2025"),
        "Revit.exe");

    public static bool IsRevit2025(string path)
    {
        if (!File.Exists(path) || !Path.GetFileName(path).Equals("Revit.exe", StringComparison.OrdinalIgnoreCase))
            return false;
        var version = FileVersionInfo.GetVersionInfo(path);
        return version.FileMajorPart == 25 && version.ProductName?.Contains("Revit", StringComparison.OrdinalIgnoreCase) == true;
    }

    public static ProcessStartInfo StartInfo(string executable, SessionDescriptor session)
    {
        var info = new ProcessStartInfo
        {
            FileName = Path.GetFullPath(executable), UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(executable))!
        };
        // No command/model arguments, shared environment changes, or shell association.
        info.Environment[SessionContract.SessionVariable] = session.SessionId.ToString("D");
        info.Environment[SessionContract.NonceVariable] = session.Nonce;
        return info;
    }

    public async Task<int> ExecuteAsync(string executable, string condition, bool dryRun,
        TextWriter output, TextWriter error, CancellationToken detach = default)
    {
        if (condition is not ("first-run" or "subsequent-run" or "unspecified"))
            throw new ArgumentException("invalid_condition");
        executable = Path.GetFullPath(executable);
        if (!(validateExecutable ?? IsRevit2025)(executable)) throw new CommandFailure("revit_2025_executable_invalid");
        if (dryRun)
        {
            await output.WriteLineAsync("Preview: launch Revit 2025 without a model argument; monitor this process only.");
            await output.WriteLineAsync("No session created and no process started.");
            return 0;
        }
        var launcherIdentity = SessionStore.CurrentProcess(Producer.Launcher);
        var session = store.Create(condition, launcherIdentity);
        var log = store.OpenLog(session, launcherIdentity);
        Observation Event(ObservationKind kind, DiagnosticCode code = DiagnosticCode.None, int? exit = null) => new()
        {
            SessionId = session.SessionId, Producer = Producer.Launcher, Process = launcherIdentity,
            Clock = ClockStamp.Capture(), Kind = kind, Code = code, ExitCode = exit
        };
        await output.WriteLineAsync($"Session: {session.SessionId:D}");
        await output.WriteLineAsync("Open projects using Revit's normal UI. Ctrl+C detaches; it does not terminate Revit.");
        string manifest = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Autodesk", "Revit", "Addins", "2025", "BIMCode.RevitLaunch.addin");
        if (!File.Exists(manifest))
            await error.WriteLineAsync("Observer registration not detected; process-only evidence may be available.");

        ILaunchedProcess child;
        log.TryWrite(Event(ObservationKind.LaunchRequested));
        try
        {
            child = (processLauncher ?? new WindowsProcessLauncher()).Start(StartInfo(executable, session));
        }
        catch (Exception)
        {
            log.TryWrite(Event(ObservationKind.LaunchFailed, DiagnosticCode.ProcessStartFailed));
            await log.CompleteAsync(TimeSpan.FromMilliseconds(250));
            store.Write(session with { CorrelationState = "failed" });
            new ReportCommand(store, _ => false).Generate(session.SessionId);
            return 1;
        }
        using (child)
        {
            log.TryWrite(Event(ObservationKind.ProcessStartReturned) with { Clock = child.StartReturned });
            // If registration or diagnostic IO fails after launch, leave the child alone.
            try
            {
                session = session with { Revit = child.Identity, CorrelationState = "bound" };
                store.Write(session);
            }
            catch (Exception)
            {
                await error.WriteLineAsync("Process started, but session registration failed. Revit remains running.");
                await log.CompleteAsync(TimeSpan.FromMilliseconds(250));
                return 1;
            }
            bool warned = false;
            bool timeoutRecorded = false;
            var elapsed = Stopwatch.StartNew();
            try
            {
                Task exit = child.WaitForExitAsync(detach);
                while (!exit.IsCompleted)
                {
                    await Task.WhenAny(exit, Task.Delay(1000, detach));
                    detach.ThrowIfCancellationRequested();
                    if (!log.Enabled && !warned)
                    {
                        warned = true;
                        await error.WriteLineAsync("Launcher logging stopped; diagnostic coverage is incomplete. Revit is unaffected.");
                    }
                    if (!timeoutRecorded && elapsed.Elapsed.TotalSeconds >= session.Deadlines.StartupSeconds)
                    {
                        var snapshot = DiagnosticLog.ReadSnapshot(store.FileFor(session.SessionId, "revit.ndjson"), session, Producer.Revit);
                        if (!snapshot.Observations.Any(x => x.Kind == ObservationKind.ApplicationInitialized))
                        {
                            log.TryWrite(Event(ObservationKind.StartupTimeout, DiagnosticCode.ObservationTimeout));
                            await error.WriteLineAsync("Initialization observation deadline exceeded; monitoring continues.");
                        }
                        timeoutRecorded = true;
                    }
                }
                await exit;
                log.TryWrite(Event(ObservationKind.ProcessExited, exit: child.ExitCode));
            }
            catch (OperationCanceledException)
            {
                log.TryWrite(Event(ObservationKind.MonitorDetached, DiagnosticCode.MonitorDetached));
                await log.CompleteAsync(TimeSpan.FromMilliseconds(250));
                try { new ReportCommand(store).Generate(session.SessionId); }
                catch (Exception) { await error.WriteLineAsync("Detached; report generation failed. Evidence remains incomplete."); }
                await output.WriteLineAsync("Monitoring detached. Revit was not terminated.");
                return 130;
            }
            await log.CompleteAsync(TimeSpan.FromMilliseconds(250));
            var report = new ReportCommand(store, _ => false).Generate(session.SessionId);
            await output.WriteLineAsync($"Report: {store.FileFor(session.SessionId, "report.md")}");
            return report.Completeness == "complete" ? 0 : 3;
        }
    }
}
