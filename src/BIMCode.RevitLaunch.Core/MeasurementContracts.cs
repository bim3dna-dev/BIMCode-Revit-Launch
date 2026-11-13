using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BIMCode.RevitLaunch.Core;

public enum Producer { Launcher, Revit }
public enum ApiOutcome { Unknown, Succeeded, Failed, Cancelled }
public enum Evidence { Complete, Pending, Ambiguous, Missing, TimedOut, Interrupted }
public enum ObservationKind
{
    LaunchRequested, ProcessStartReturned, LaunchFailed, ProcessExited, MonitorDetached,
    ObserverStarted, ObserverReady, ApplicationInitialized, DocumentOpening, DocumentOpened,
    DocumentClosing, DocumentClosed, PostOpenIdle, ApplicationClosing, ObserverShutdown,
    Health, StreamEnd, CaptureFault, StartupTimeout
}
public enum DiagnosticCode
{
    None, MissingEndpoint, IdentityMissing, IdentityTooLong, AmbiguousIdentity, IncompatibleIdentity, EvidenceGap,
    InvalidClock, AmbiguousClockOrder, InvalidOrder, Uncorrelated, InvalidCorrelation,
    RegistrationPending, UnsupportedVersion, LateLoading, SnapshotFailed, CapacityExceeded,
    WriterFailed, StreamLimit, TruncatedTail, InvalidRecord, SequenceGap, MissingStream,
    MissingEnd, DroppedObservations, StaleWriter, ClosedBeforeIdle, IdleNotObserved,
    NotApplicable, ObservationTimeout, LateObservation, UnexpectedProcessExit,
    MonitorDetached, ProcessStartFailed, ObserverMissing, ProcessStateUnknown,
    SubscriptionsFailed
}

public sealed record ProcessIdentity(Producer Role, int Pid, DateTimeOffset CreatedUtc);

public sealed record ClockStamp(long Ticks, long Frequency, DateTimeOffset Utc, int ThreadId,
    string Domain = "windows-qpc")
{
    // Adapters use this only in the Windows launcher/Revit host. No stopwatch origin is reset.
    public static ClockStamp Capture() => new(Stopwatch.GetTimestamp(), Stopwatch.Frequency,
        DateTimeOffset.UtcNow, Environment.CurrentManagedThreadId);
}

public sealed record CaptureLimits
{
    public int QueueCapacity { get; init; } = 1024;
    public int IdentityCharacters { get; init; } = 4096;
    public int TrackedDocuments { get; init; } = 256;
    public long StreamBytes { get; init; } = 64L * 1024 * 1024;
    public int FlushMilliseconds { get; init; } = 1000;
    public int HealthMilliseconds { get; init; } = 5000;
    public int RegistrationSeconds { get; init; } = 10;

    public bool IsValid => QueueCapacity is > 0 and <= 1024 &&
        IdentityCharacters is > 0 and <= 4096 && TrackedDocuments is > 0 and <= 256 &&
        StreamBytes is >= 8192 and <= 64L * 1024 * 1024 &&
        FlushMilliseconds is > 0 and <= 1000 && HealthMilliseconds is > 0 and <= 5000 &&
        RegistrationSeconds is > 0 and <= 10;
}

public sealed record ObservationDeadlines(int StartupSeconds = 900, int OpeningSeconds = 3600,
    int IdleSeconds = 120)
{
    public bool IsValid => StartupSeconds is > 0 and <= 900 &&
        OpeningSeconds is > 0 and <= 3600 && IdleSeconds is > 0 and <= 120;
}

public sealed record SessionDescriptor
{
    public int SchemaVersion { get; init; } = 1;
    public required Guid SessionId { get; init; }
    public required string Nonce { get; init; }
    public string Condition { get; init; } = "unspecified";
    public string ProductVersion { get; init; } = ProductInfo.Version;
    public string TargetRevitVersion { get; init; } = "2025";
    public required ProcessIdentity Launcher { get; init; }
    public ProcessIdentity? Revit { get; init; }
    public required ClockStamp Created { get; init; }
    public CaptureLimits Limits { get; init; } = new();
    public ObservationDeadlines Deadlines { get; init; } = new();
    public string CorrelationState { get; init; } = "pending";
}

public static class SessionContract
{
    public const string SessionVariable = "BIMCODE_REVIT_LAUNCH_SESSION";
    public const string NonceVariable = "BIMCODE_REVIT_LAUNCH_NONCE";

    public static bool IsValid(SessionDescriptor s) => s.SchemaVersion == 1 &&
        s.SessionId != Guid.Empty && s.Nonce is { Length: 64 } && s.Nonce.All(Uri.IsHexDigit) &&
        s.Condition is "first-run" or "subsequent-run" or "unspecified" &&
        s.TargetRevitVersion == "2025" && s.Launcher is { Pid: > 0, Role: Producer.Launcher } &&
        (s.Revit is null || s.Revit is { Pid: > 0, Role: Producer.Revit }) &&
        s.Created is { Frequency: > 0, Domain: "windows-qpc" } &&
        s.Limits is { IsValid: true } && s.Deadlines is { IsValid: true } &&
        s.CorrelationState is "pending" or "bound" or "failed";

    public static DiagnosticCode Correlate(SessionDescriptor s, Guid id, string nonce,
        ProcessIdentity actual, string revitVersion)
    {
        if (!IsValid(s) || s.SessionId != id || nonce.Length != 64 ||
            !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(s.Nonce),
                Encoding.UTF8.GetBytes(nonce)))
            return DiagnosticCode.InvalidCorrelation;
        if (revitVersion != s.TargetRevitVersion) return DiagnosticCode.UnsupportedVersion;
        if (s.Revit is null) return DiagnosticCode.RegistrationPending;
        return s.Revit == actual && s.CorrelationState == "bound"
            ? DiagnosticCode.None : DiagnosticCode.InvalidCorrelation;
    }

    public static async Task<bool> AwaitCorrelationAsync(Func<Task<SessionDescriptor?>> read,
        Guid id, string nonce, ProcessIdentity actual, string version, TimeSpan budget)
    {
        var elapsed = Stopwatch.StartNew();
        while (elapsed.Elapsed < budget)
        {
            var session = await read().ConfigureAwait(false);
            if (session is not null)
            {
                var result = Correlate(session, id, nonce, actual, version);
                if (result == DiagnosticCode.None) return true;
                if (result != DiagnosticCode.RegistrationPending) return false;
            }
            await Task.Delay(50).ConfigureAwait(false);
        }
        return false;
    }
}

public sealed record LoggingHealth
{
    public long Offered { get; init; }
    public long Accepted { get; init; }
    public long Persisted { get; init; }
    public long Dropped { get; init; }
    public long SnapshotErrors { get; init; }
    public bool WriterFailed { get; init; }
    public bool LimitReached { get; init; }
    public long LastCallbackSequence { get; init; }
    public long CallbackCount { get; init; }
    public long CallbackTicks { get; init; }
    public long MaxCallbackTicks { get; init; }
    public long CallbackFrequency { get; init; }
    // <=0.1, <=0.5, <=1, <=2, <=5, <=10, >10 ms. Startup is excluded.
    public long[] CallbackBuckets { get; init; } = new long[7];
}

public sealed record Observation
{
    public int SchemaVersion { get; init; } = 1;
    public Guid EventId { get; init; } = Guid.NewGuid();
    public required Guid SessionId { get; init; }
    public required Producer Producer { get; init; }
    public required ProcessIdentity Process { get; init; }
    public long Sequence { get; init; }
    public long? CallbackSequence { get; init; }
    public required ClockStamp Clock { get; init; }
    public required ObservationKind Kind { get; init; }
    public Guid? OperationId { get; init; }
    public Guid? DocumentId { get; init; }
    public Guid? CompletionEventId { get; init; }
    public int? ClosingId { get; init; }
    public string? PathToken { get; init; }
    public DiagnosticCode IdentityReason { get; init; }
    public string? DocumentType { get; init; }
    public ApiOutcome Outcome { get; init; }
    public bool? IsLinked { get; init; }
    public bool? IsWorkshared { get; init; }
    public bool? IsCloud { get; init; }
    public bool? IsModified { get; init; }
    public string? RevitBuild { get; init; }
    public DiagnosticCode Code { get; init; }
    public int? ExitCode { get; init; }
    public LoggingHealth? Health { get; init; }
}

public sealed record DurationMeasurement(double? Milliseconds, DiagnosticCode Reason = DiagnosticCode.None,
    bool Late = false);

public sealed record OpeningMeasurement
{
    public Guid OperationId { get; init; }
    public Guid? OpeningEventId { get; init; }
    public Guid? CompletionEventId { get; init; }
    public Guid? IdleEventId { get; init; }
    public Guid? DocumentId { get; init; }
    public string? PathToken { get; init; }
    public string? DocumentType { get; init; }
    public bool? IsLinked { get; init; }
    public ApiOutcome Outcome { get; init; }
    public Evidence Evidence { get; init; }
    public DiagnosticCode MatchReason { get; init; }
    public DiagnosticCode IdleReason { get; init; }
    public DurationMeasurement OpeningInterval { get; init; } = new(null, DiagnosticCode.MissingEndpoint);
    public DurationMeasurement PostOpenIdleDelay { get; init; } = new(null, DiagnosticCode.MissingEndpoint);
    public DurationMeasurement OpeningToIdle { get; init; } = new(null, DiagnosticCode.MissingEndpoint);
}

public sealed record LogSnapshot(Producer Producer, IReadOnlyList<Observation> Observations,
    IReadOnlyList<DiagnosticCode> Issues)
{
    public long LastSequence => Observations.LastOrDefault()?.Sequence ?? 0;
    public bool Ended => Observations.LastOrDefault()?.Kind == ObservationKind.StreamEnd;
}

public sealed record DiagnosticReport
{
    public int SchemaVersion { get; init; } = 1;
    public required Guid SessionId { get; init; }
    public required DateTimeOffset GeneratedUtc { get; init; }
    public string ProductVersion { get; init; } = ProductInfo.Version;
    public string RevitVersion { get; init; } = "2025";
    public string? RevitBuild { get; init; }
    public string Condition { get; init; } = "unspecified";
    public string Completeness { get; init; } = "incomplete";
    public bool Provisional { get; init; }
    public long LauncherSequence { get; init; }
    public long RevitSequence { get; init; }
    public Dictionary<string, DurationMeasurement> Startup { get; init; } = new();
    public List<OpeningMeasurement> Openings { get; init; } = [];
    public List<Observation> Unmatched { get; init; } = [];
    public List<DiagnosticCode> Reasons { get; init; } = [];
    public Dictionary<Producer, LoggingHealth> Health { get; init; } = new();
    public string[] Limitations { get; init; } =
    [
        "Coverage describes observed events, not all internal Revit work.",
        "Idle is a readiness proxy, not rendering, link, or other add-in completion.",
        "The pre-open gap includes user selection/waiting and unobserved activity.",
        "Failed/cancelled completions without reliable identity remain unpaired.",
        "Cloud/workshared projects use Revit's normal supported UI workflows.",
        "No performance improvement or Revit host acceptance is established by this report."
    ];
}

public static class DiagnosticJson
{
    public static JsonSerializerOptions Options { get; } = Create(true);
    public static JsonSerializerOptions Compact { get; } = Create(false);
    private static JsonSerializerOptions Create(bool indent) => new(JsonSerializerDefaults.Web)
    {
        WriteIndented = indent,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, false) }
    };
}
