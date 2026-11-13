using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;

namespace BIMCode.RevitLaunch.Core;

/// <summary>Only copied data enters this queue. Authorization and all IO run on its worker.</summary>
public sealed class DiagnosticLog
{
    private sealed record Pending(Observation Observation, string? RawPath);
    private readonly Channel<Pending> queue;
    private readonly SessionDescriptor session;
    private readonly ProcessIdentity process;
    private readonly Func<Stream> openStream;
    private readonly Func<Task<bool>> authorize;
    private readonly Func<ClockStamp> clock;
    private readonly Task worker;
    private readonly long[] buckets = new long[7];
    private long offered, accepted, persisted, dropped, errors, lastCallback;
    private long callbacks, callbackTicks, maxCallbackTicks;
    private int disabled, writerFailed, limitReached;
    private long sequence, bytes;

    public DiagnosticLog(SessionDescriptor session, ProcessIdentity process, Func<Stream> openStream,
        Func<Task<bool>>? authorize = null, Func<ClockStamp>? clock = null)
    {
        if (!SessionContract.IsValid(session)) throw new ArgumentException("invalid_session");
        this.session = session;
        this.process = process;
        this.openStream = openStream;
        this.authorize = authorize ?? (() => Task.FromResult(true));
        this.clock = clock ?? ClockStamp.Capture;
        queue = Channel.CreateBounded<Pending>(new BoundedChannelOptions(session.Limits.QueueCapacity)
        {
            SingleReader = true, SingleWriter = false, FullMode = BoundedChannelFullMode.Wait,
            AllowSynchronousContinuations = false
        });
        worker = Task.Run(WriteLoop);
    }

    public bool Enabled => Volatile.Read(ref disabled) == 0;
    public Task Completion => worker;

    public bool TryWrite(Observation observation, string? rawPath = null)
    {
        Interlocked.Increment(ref offered);
        if (observation.CallbackSequence is { } n) Interlocked.Exchange(ref lastCallback, n);
        if (!Enabled) { Interlocked.Increment(ref dropped); return false; }
        // Never retain, truncate, hash or match an oversized identity's prefix.
        if (rawPath is { } p && p.Length > session.Limits.IdentityCharacters)
        {
            rawPath = null;
            observation = observation with { PathToken = null, IdentityReason = DiagnosticCode.IdentityTooLong };
        }
        if (!queue.Writer.TryWrite(new Pending(observation, rawPath)))
        {
            Interlocked.Increment(ref dropped);
            return false;
        }
        Interlocked.Increment(ref accepted);
        return true;
    }

    public void SnapshotFailed() => Interlocked.Increment(ref errors);

    public void RecordCallback(long elapsedTicks)
    {
        if (elapsedTicks < 0) return;
        Interlocked.Increment(ref callbacks);
        Interlocked.Add(ref callbackTicks, elapsedTicks);
        long old;
        do { old = Interlocked.Read(ref maxCallbackTicks); }
        while (elapsedTicks > old && Interlocked.CompareExchange(ref maxCallbackTicks, elapsedTicks, old) != old);
        double ms = elapsedTicks * 1000d / Stopwatch.Frequency;
        int index = ms <= .1 ? 0 : ms <= .5 ? 1 : ms <= 1 ? 2 : ms <= 2 ? 3 : ms <= 5 ? 4 : ms <= 10 ? 5 : 6;
        Interlocked.Increment(ref buckets[index]);
    }

    public LoggingHealth Health => new()
    {
        Offered = Interlocked.Read(ref offered), Accepted = Interlocked.Read(ref accepted),
        Persisted = Interlocked.Read(ref persisted), Dropped = Interlocked.Read(ref dropped),
        SnapshotErrors = Interlocked.Read(ref errors), WriterFailed = Volatile.Read(ref writerFailed) != 0,
        LimitReached = Volatile.Read(ref limitReached) != 0, LastCallbackSequence = Interlocked.Read(ref lastCallback),
        CallbackCount = Interlocked.Read(ref callbacks), CallbackTicks = Interlocked.Read(ref callbackTicks),
        MaxCallbackTicks = Interlocked.Read(ref maxCallbackTicks),
        CallbackFrequency = Stopwatch.Frequency,
        CallbackBuckets = Enumerable.Range(0, buckets.Length).Select(i => Interlocked.Read(ref buckets[i])).ToArray()
    };

    public async Task<bool> CompleteAsync(TimeSpan budget)
    {
        queue.Writer.TryComplete();
        return await Task.WhenAny(worker, Task.Delay(budget)).ConfigureAwait(false) == worker;
    }

    private Observation Control(ObservationKind kind, DiagnosticCode code = DiagnosticCode.None) => new()
    {
        SessionId = session.SessionId, Producer = process.Role, Process = process, Kind = kind,
        Clock = clock(), Code = code, Health = Health
    };

    private async Task WriteLoop()
    {
        byte[] key = [];
        try
        {
            key = RandomNumberGenerator.GetBytes(32);
            if (!await authorize().ConfigureAwait(false)) return;
            using Stream stream = openStream();
            var flush = Stopwatch.StartNew();
            var heartbeat = Stopwatch.StartNew();
            Task<bool>? pendingRead = null;
            Task tick = Task.Delay(session.Limits.FlushMilliseconds);
            while (true)
            {
                int batch = 0;
                while (batch++ < 256 && queue.Reader.TryRead(out Pending? pending))
                {
                    Observation observation = pending.Observation;
                    if (pending.RawPath is not null)
                    {
                        var identity = Tokenize(pending.RawPath, key, session.Limits.IdentityCharacters);
                        observation = observation with { PathToken = identity.Token, IdentityReason = identity.Reason };
                    }
                    else if (observation.Kind is ObservationKind.DocumentOpening or ObservationKind.DocumentOpened &&
                        observation.PathToken is null && observation.IdentityReason == DiagnosticCode.None)
                        observation = observation with { IdentityReason = DiagnosticCode.IdentityMissing };

                    if (!Write(stream, observation, reserveEnd: true))
                    {
                        Interlocked.Exchange(ref limitReached, 1);
                        Interlocked.Exchange(ref disabled, 1);
                        Interlocked.Increment(ref dropped);
                        queue.Writer.TryComplete();
                        while (queue.Reader.TryRead(out _)) Interlocked.Increment(ref dropped);
                        Write(stream, Control(ObservationKind.StreamEnd, DiagnosticCode.StreamLimit), false);
                        DurableFlush(stream);
                        return;
                    }
                    Interlocked.Increment(ref persisted);
                }

                if (heartbeat.ElapsedMilliseconds >= session.Limits.HealthMilliseconds)
                {
                    if (!Write(stream, Control(ObservationKind.Health), true))
                    {
                        Interlocked.Exchange(ref limitReached, 1);
                        Interlocked.Exchange(ref disabled, 1);
                        Write(stream, Control(ObservationKind.StreamEnd, DiagnosticCode.StreamLimit), false);
                        DurableFlush(stream);
                        return;
                    }
                    heartbeat.Restart();
                }
                if (flush.ElapsedMilliseconds >= session.Limits.FlushMilliseconds)
                {
                    DurableFlush(stream);
                    flush.Restart();
                }
                if (queue.Reader.Completion.IsCompleted)
                {
                    Write(stream, Control(ObservationKind.StreamEnd), false);
                    DurableFlush(stream);
                    return;
                }
                if (queue.Reader.TryPeek(out _)) continue;
                // Reuse outstanding waits: an idle session must not accumulate abandoned waiters/timers.
                pendingRead ??= queue.Reader.WaitToReadAsync().AsTask();
                await Task.WhenAny(pendingRead, tick).ConfigureAwait(false);
                if (pendingRead.IsCompleted) pendingRead = null;
                if (tick.IsCompleted) tick = Task.Delay(session.Limits.FlushMilliseconds);
            }
        }
        catch (Exception)
        {
            // Disk full, denied access and failed authorization never escape to a host callback.
            Interlocked.Exchange(ref writerFailed, 1);
        }
        finally
        {
            Interlocked.Exchange(ref disabled, 1);
            queue.Writer.TryComplete();
            while (queue.Reader.TryRead(out _)) Interlocked.Increment(ref dropped);
            CryptographicOperations.ZeroMemory(key);
        }
    }

    private bool Write(Stream stream, Observation observation, bool reserveEnd)
    {
        byte[] line = JsonSerializer.SerializeToUtf8Bytes(observation with
        {
            Sequence = sequence + 1, SessionId = session.SessionId, Producer = process.Role, Process = process
        }, DiagnosticJson.Compact);
        if (bytes + line.Length + 1 > session.Limits.StreamBytes - (reserveEnd ? 4096 : 0)) return false;
        stream.Write(line);
        stream.WriteByte((byte)'\n');
        bytes += line.Length + 1;
        sequence++;
        return true;
    }

    private static void DurableFlush(Stream stream)
    {
        if (stream is FileStream file) file.Flush(flushToDisk: true);
        else stream.Flush();
    }

    public static (string? Token, DiagnosticCode Reason) Tokenize(string? identity, byte[] key, int limit = 4096)
    {
        if (string.IsNullOrEmpty(identity)) return (null, DiagnosticCode.IdentityMissing);
        if (identity.Length > limit) return (null, DiagnosticCode.IdentityTooLong);
        string normalized = NormalizeIdentity(identity);
        return (Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(normalized))),
            DiagnosticCode.None);
    }

    private static string NormalizeIdentity(string identity)
    {
        // Lexical only: never expand variables, access files, resolve links or contact a server.
        string path = identity.Replace('/', '\\');
        string root;
        string remaining;
        if (path.Length >= 3 && char.IsAsciiLetter(path[0]) && path[1] == ':' && path[2] == '\\')
        {
            root = path[..3];
            remaining = path[3..];
        }
        else if (path.StartsWith(@"\\", StringComparison.Ordinal) &&
            !path.StartsWith(@"\\?\", StringComparison.Ordinal) && !path.StartsWith(@"\\.\", StringComparison.Ordinal))
        {
            var unc = path[2..].Split('\\', StringSplitOptions.RemoveEmptyEntries);
            if (unc.Length < 2 || unc[0] is "." or ".." || unc[1] is "." or "..") return identity;
            root = @"\\" + unc[0] + "\\" + unc[1] + "\\";
            remaining = string.Join('\\', unc.Skip(2));
        }
        else return identity; // Relative paths, cloud identifiers and device syntax stay opaque.
        var parts = new List<string>();
        foreach (string part in remaining.Split('\\', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".") continue;
            if (part == "..")
            {
                if (parts.Count > 0) parts.RemoveAt(parts.Count - 1);
                continue;
            }
            parts.Add(part);
        }
        string normalized = root + string.Join('\\', parts);
        if (path.EndsWith('\\') && !normalized.EndsWith('\\')) normalized += "\\";
        return normalized.ToUpperInvariant();
    }

    public static LogSnapshot ReadSnapshot(string path, SessionDescriptor session, Producer producer)
    {
        if (!File.Exists(path)) return new(producer, [], [DiagnosticCode.MissingStream]);
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            return ReadSnapshot(stream, session, producer);
        }
        catch (Exception) { return new(producer, [], [DiagnosticCode.WriterFailed]); }
    }

    public static LogSnapshot ReadSnapshot(Stream stream, SessionDescriptor session, Producer producer)
    {
        var observations = new List<Observation>();
        var issues = new List<DiagnosticCode>();
        long size = stream.Length - stream.Position; // Snapshot boundary: do not chase a live writer.
        if (size < 0 || size > session.Limits.StreamBytes)
            return new(producer, [], [DiagnosticCode.StreamLimit]);
        using var line = new MemoryStream();
        long expected = 1;
        long callback = 0;
        long dataRecords = 0;
        var eventIds = new HashSet<Guid>();
        bool ended = false;
        byte[] buffer = new byte[8192];
        while (size > 0)
        {
            int count = stream.Read(buffer, 0, (int)Math.Min(size, buffer.Length));
            if (count == 0) { issues.Add(DiagnosticCode.TruncatedTail); break; }
            size -= count;
            for (int i = 0; i < count; i++)
            {
                if (buffer[i] != '\n')
                {
                    if (line.Length >= 16384) return new(producer, observations, [DiagnosticCode.InvalidRecord]);
                    line.WriteByte(buffer[i]);
                    continue;
                }
                try
                {
                    var item = JsonSerializer.Deserialize<Observation>(line.ToArray(), DiagnosticJson.Compact);
                    var expectedProcess = producer == Producer.Launcher ? session.Launcher : session.Revit;
                    if (item is null || item.SchemaVersion != 1 || item.SessionId != session.SessionId ||
                        item.Producer != producer || item.Process is null || item.Process != expectedProcess || item.Clock is null ||
                        item.Clock.Frequency <= 0 || item.Clock.Domain != "windows-qpc" ||
                        item.EventId == Guid.Empty || !eventIds.Add(item.EventId) || ended ||
                        item.CallbackSequence is <= 0 ||
                        item.PathToken is not null && (item.PathToken.Length != 64 || !item.PathToken.All(Uri.IsHexDigit)) ||
                        item.DocumentType is not null && item.DocumentType is not ("project" or "family" or "template" or "other") ||
                        item.RevitBuild is not null && (item.RevitBuild.Length > 64 ||
                            !item.RevitBuild.All(c => char.IsAsciiDigit(c) || c is '.' or '(' or ')' or ' ' or '_')))
                        return new(producer, observations, issues.Append(DiagnosticCode.InvalidRecord).ToArray());
                    if (item.Health is { } h && (h.Offered < 0 || h.Accepted < 0 || h.Persisted < 0 ||
                        h.Dropped < 0 || h.SnapshotErrors < 0 || h.CallbackCount < 0 || h.CallbackTicks < 0 ||
                        h.MaxCallbackTicks < 0 || h.CallbackFrequency < 0 || h.CallbackBuckets is not { Length: 7 } ||
                        h.CallbackBuckets.Any(x => x < 0)))
                        return new(producer, observations, issues.Append(DiagnosticCode.InvalidRecord).ToArray());
                    if (item.Kind == ObservationKind.StreamEnd &&
                        (item.Health is null || item.Health.Persisted != dataRecords ||
                        item.Health.Accepted < item.Health.Persisted || item.Health.Offered < item.Health.Accepted))
                        return new(producer, observations, issues.Append(DiagnosticCode.InvalidRecord).ToArray());
                    if (item.Sequence != expected)
                        return new(producer, observations, issues.Append(DiagnosticCode.SequenceGap).ToArray());
                    expected++;
                    if (item.CallbackSequence is { } n)
                    {
                        if (n != callback + 1) issues.Add(DiagnosticCode.EvidenceGap);
                        callback = n;
                    }
                    observations.Add(item);
                    if (item.Kind is not (ObservationKind.Health or ObservationKind.StreamEnd)) dataRecords++;
                    ended = item.Kind == ObservationKind.StreamEnd;
                    line.SetLength(0);
                }
                catch (JsonException)
                {
                    return new(producer, observations, issues.Append(DiagnosticCode.InvalidRecord).ToArray());
                }
            }
        }
        if (line.Length > 0) issues.Add(DiagnosticCode.TruncatedTail);
        return new(producer, observations, issues.Distinct().ToArray());
    }
}
