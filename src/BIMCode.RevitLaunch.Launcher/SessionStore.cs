using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BIMCode.RevitLaunch.Core;

namespace BIMCode.RevitLaunch.Launcher;

public sealed class CommandFailure(string code) : Exception(code)
{
    public string Code { get; } = code;
}

public static class PathGuard
{
    public static string Inside(string root, params string[] parts)
    {
        string fullRoot = Path.GetFullPath(root);
        string full = Path.GetFullPath(Path.Combine([fullRoot, .. parts]));
        string relative = Path.GetRelativePath(fullRoot, full);
        if (Path.IsPathRooted(relative) || relative == ".." ||
            relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new CommandFailure("unsafe_path");
        NoReparse(full);
        return full;
    }

    public static void NoReparse(string path)
    {
        string? current = Path.GetFullPath(path);
        while (current is not null)
        {
            try
            {
                if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                    throw new CommandFailure("reparse_path_refused");
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
            current = Path.GetDirectoryName(current);
        }
    }

    public static void AtomicWrite(string path, string text)
    {
        NoReparse(path);
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(text);
                file.Write(bytes);
                file.Flush(true);
            }
            NoReparse(path);
            File.Move(temporary, path, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}

public sealed class SessionStore
{
    public string Root { get; }
    public SessionStore(string? root = null) => Root = Path.GetFullPath(root ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BIMCode", "RevitLaunch"));

    public string DirectoryFor(Guid id)
    {
        if (id == Guid.Empty) throw new ArgumentException("invalid_session_id");
        return PathGuard.Inside(Root, "sessions", id.ToString("D"));
    }

    public string FileFor(Guid id, string name) => PathGuard.Inside(DirectoryFor(id), name);

    public SessionDescriptor Create(string condition, ProcessIdentity launcher)
    {
        var session = new SessionDescriptor
        {
            SessionId = Guid.NewGuid(), Nonce = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),
            Condition = condition, Launcher = launcher, Created = ClockStamp.Capture()
        };
        if (!SessionContract.IsValid(session)) throw new ArgumentException("invalid_session");
        Directory.CreateDirectory(DirectoryFor(session.SessionId));
        Write(session);
        return session;
    }

    public SessionDescriptor Read(Guid id)
    {
        string path = FileFor(id, "session.json");
        if (new FileInfo(path).Length > 16384) throw new CommandFailure("invalid_session");
        var session = JsonSerializer.Deserialize<SessionDescriptor>(File.ReadAllText(path), DiagnosticJson.Options);
        if (session is null || session.SessionId != id || !SessionContract.IsValid(session))
            throw new CommandFailure("invalid_session");
        return session;
    }

    public void Write(SessionDescriptor session)
    {
        if (!SessionContract.IsValid(session)) throw new CommandFailure("invalid_session");
        PathGuard.AtomicWrite(FileFor(session.SessionId, "session.json"),
            JsonSerializer.Serialize(session, DiagnosticJson.Options) + "\n");
    }

    public DiagnosticLog OpenLog(SessionDescriptor session, ProcessIdentity process)
        => new(session, process, () => new FileStream(FileFor(session.SessionId,
            process.Role == Producer.Launcher ? "launcher.ndjson" : "revit.ndjson"),
            FileMode.CreateNew, FileAccess.Write, FileShare.Read));

    public static ProcessIdentity CurrentProcess(Producer role)
    {
        using var current = Process.GetCurrentProcess();
        return new(role, current.Id, new DateTimeOffset(current.StartTime.ToUniversalTime()));
    }

    public static bool? IsAlive(ProcessIdentity? identity)
    {
        if (identity is null) return null;
        try
        {
            using var process = Process.GetProcessById(identity.Pid);
            return !process.HasExited &&
                new DateTimeOffset(process.StartTime.ToUniversalTime()) == identity.CreatedUtc;
        }
        catch (ArgumentException) { return false; }
        catch (Exception) { return null; }
    }
}
