using System.Security.Cryptography;
using System.Text;
using BIMCode.RevitLaunch.Core;

namespace BIMCode.RevitLaunch.Tests;

internal sealed class Scenario
{
    public SessionDescriptor Session { get; } = new()
    {
        SessionId = Guid.NewGuid(), Nonce = new string('A', 64),
        Launcher = new(Producer.Launcher, 123456, DateTimeOffset.UnixEpoch),
        Revit = new(Producer.Revit, 654321, DateTimeOffset.UnixEpoch.AddSeconds(1)),
        Created = new(100, 1000, DateTimeOffset.UnixEpoch, 1), CorrelationState = "bound"
    };
    public List<Observation> Launcher { get; } = [];
    public List<Observation> Revit { get; } = [];
    private long callback;
    public Scenario()
    {
        L(ObservationKind.LaunchRequested, 100);
        L(ObservationKind.ProcessStartReturned, 150);
        R(ObservationKind.ObserverStarted, 200);
        R(ObservationKind.ObserverReady, 220);
        R(ObservationKind.ApplicationInitialized, 300);
    }
    public static string Token(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    public Observation L(ObservationKind kind, long time)
    {
        var item = new Observation
        {
            SessionId = Session.SessionId, Producer = Producer.Launcher, Process = Session.Launcher,
            Clock = new(time, 1000, DateTimeOffset.UnixEpoch.AddMilliseconds(time), 1),
            Kind = kind, Sequence = Launcher.Count + 1
        };
        Launcher.Add(item);
        return item;
    }
    public Observation R(ObservationKind kind, long time, string? path = null, Guid? document = null,
        ApiOutcome outcome = ApiOutcome.Unknown, Guid? completion = null, bool linked = false)
    {
        var item = new Observation
        {
            SessionId = Session.SessionId, Producer = Producer.Revit, Process = Session.Revit!,
            Clock = new(time, 1000, DateTimeOffset.UnixEpoch.AddMilliseconds(time), 1),
            Kind = kind, Sequence = Revit.Count + 1,
            CallbackSequence = kind is ObservationKind.Health or ObservationKind.StreamEnd ? null : ++callback,
            PathToken = path is null ? null : Token(path), DocumentId = document,
            OperationId = kind == ObservationKind.DocumentOpening ? Guid.NewGuid() : null,
            Outcome = outcome, CompletionEventId = completion, IsLinked = linked,
            DocumentType = path is null ? null : "project"
        };
        Revit.Add(item);
        return item;
    }
    public void End(long time = 10000)
    {
        R(ObservationKind.ObserverShutdown, time);
        R(ObservationKind.StreamEnd, time + 1);
        Revit[^1] = Revit[^1] with { Health = new LoggingHealth
        { Offered = Revit.Count - 1, Accepted = Revit.Count - 1, Persisted = Revit.Count - 1, LastCallbackSequence = callback } };
        L(ObservationKind.ProcessExited, time + 2);
        L(ObservationKind.StreamEnd, time + 3);
        Launcher[^1] = Launcher[^1] with { Health = new LoggingHealth
        { Offered = Launcher.Count - 1, Accepted = Launcher.Count - 1, Persisted = Launcher.Count - 1 } };
    }
    public DiagnosticReport Report(bool? alive = false, ClockStamp? now = null)
        => SessionReducer.Build(Session, new(Producer.Launcher, Launcher, []),
            new(Producer.Revit, Revit, []), DateTimeOffset.UnixEpoch, now, alive);
}

public sealed class MeasurementTests
{
    [Fact]
    public void Matched_open_uses_monotonic_time_and_separates_user_gap()
    {
        var s = new Scenario();
        Guid doc = Guid.NewGuid();
        s.R(ObservationKind.DocumentOpening, 5000, "a");
        var end = s.R(ObservationKind.DocumentOpened, 5500, "a", doc, ApiOutcome.Succeeded);
        s.R(ObservationKind.PostOpenIdle, 5700, document: doc, completion: end.EventId);
        s.End();
        var report = s.Report();
        Assert.Equal("complete", report.Completeness);
        Assert.Equal(4700, report.Startup["pre_open_gap"].Milliseconds);
        var opening = Assert.Single(report.Openings);
        Assert.Equal(500, opening.OpeningInterval.Milliseconds);
        Assert.Equal(200, opening.PostOpenIdleDelay.Milliseconds);
        Assert.Equal(700, opening.OpeningToIdle.Milliseconds);
    }

    [Fact]
    public void Nested_and_successive_opens_match_identity_not_stack_order_and_reopen_is_new_lifetime()
    {
        var s = new Scenario();
        Guid first = Guid.NewGuid(), link = Guid.NewGuid(), reopened = Guid.NewGuid();
        s.R(ObservationKind.DocumentOpening, 400, "a");
        s.R(ObservationKind.DocumentOpening, 410, "b");
        var a = s.R(ObservationKind.DocumentOpened, 450, "a", first, ApiOutcome.Succeeded);
        s.R(ObservationKind.DocumentOpened, 460, "b", link, ApiOutcome.Succeeded, linked: true);
        s.R(ObservationKind.PostOpenIdle, 500, document: first, completion: a.EventId);
        s.R(ObservationKind.DocumentClosed, 550, document: first, outcome: ApiOutcome.Succeeded);
        s.R(ObservationKind.DocumentOpening, 600, "a");
        var next = s.R(ObservationKind.DocumentOpened, 650, "a", reopened, ApiOutcome.Succeeded);
        s.R(ObservationKind.PostOpenIdle, 680, document: reopened, completion: next.EventId);
        s.End();
        var report = s.Report();
        Assert.Equal("complete", report.Completeness);
        Assert.Equal(3, report.Openings.Count);
        Assert.Equal(first, report.Openings[0].DocumentId);
        Assert.Equal(DiagnosticCode.NotApplicable, report.Openings[1].IdleReason);
        Assert.Equal(reopened, report.Openings[2].DocumentId);
        Assert.NotEqual(report.Openings[0].OperationId, report.Openings[2].OperationId);
    }

    [Fact]
    public void Same_path_with_incompatible_document_classification_stays_unmatched()
    {
        var s = new Scenario();
        s.R(ObservationKind.DocumentOpening, 400, "a");
        var end = s.R(ObservationKind.DocumentOpened, 500, "a", Guid.NewGuid(), ApiOutcome.Succeeded);
        s.Revit[^1] = end with { DocumentType = "family" };
        s.End();
        var report = s.Report();
        Assert.Contains(report.Openings, x => x.MatchReason == DiagnosticCode.IncompatibleIdentity);
        Assert.All(report.Openings, x => Assert.Null(x.OpeningInterval.Milliseconds));
    }

    [Fact]
    public void Same_path_overlaps_are_ambiguous_even_after_a_completion()
    {
        var s = new Scenario();
        s.R(ObservationKind.DocumentOpening, 400, "a");
        s.R(ObservationKind.DocumentOpening, 410, "a");
        s.R(ObservationKind.DocumentOpened, 450, "a", Guid.NewGuid(), ApiOutcome.Succeeded);
        s.R(ObservationKind.DocumentOpened, 460, "a", Guid.NewGuid(), ApiOutcome.Succeeded);
        s.End();
        Assert.All(s.Report().Openings, x => Assert.Null(x.OpeningInterval.Milliseconds));
        Assert.Equal("incomplete", s.Report().Completeness);
    }

    [Theory]
    [InlineData(ApiOutcome.Failed)]
    [InlineData(ApiOutcome.Cancelled)]
    public void Unidentified_failure_or_cancellation_never_uses_single_pending_fallback(ApiOutcome outcome)
    {
        var s = new Scenario();
        s.R(ObservationKind.DocumentOpening, 400, "a");
        s.R(ObservationKind.DocumentOpened, 500, outcome: outcome);
        s.End();
        var report = s.Report();
        Assert.Contains(report.Unmatched, x => x.Outcome == outcome);
        Assert.All(report.Openings, x => Assert.Null(x.OpeningInterval.Milliseconds));
        Assert.Equal("incomplete", report.Completeness);
    }

    [Fact]
    public void Idle_must_reference_same_completion_and_live_document()
    {
        var s = new Scenario();
        Guid doc = Guid.NewGuid();
        s.R(ObservationKind.DocumentOpening, 400, "a");
        var end = s.R(ObservationKind.DocumentOpened, 500, "a", doc, ApiOutcome.Succeeded);
        s.R(ObservationKind.PostOpenIdle, 510, document: Guid.NewGuid(), completion: end.EventId);
        s.R(ObservationKind.DocumentClosed, 520, document: doc, outcome: ApiOutcome.Succeeded);
        s.R(ObservationKind.PostOpenIdle, 530, document: doc, completion: end.EventId);
        s.End();
        var opening = Assert.Single(s.Report().Openings);
        Assert.Null(opening.PostOpenIdleDelay.Milliseconds);
        Assert.Equal(DiagnosticCode.ClosedBeforeIdle, opening.IdleReason);
    }

    [Fact]
    public void Missing_events_timeout_but_late_evidence_is_retained()
    {
        var s = new Scenario();
        s.R(ObservationKind.DocumentOpening, 400, "a");
        var pending = s.Report(true, new(400 + 3_600_001, 1000, DateTimeOffset.UtcNow, 1));
        Assert.Equal(Evidence.TimedOut, Assert.Single(pending.Openings).Evidence);
        Guid doc = Guid.NewGuid();
        var end = s.R(ObservationKind.DocumentOpened, 3_601_000, "a", doc, ApiOutcome.Succeeded);
        s.R(ObservationKind.PostOpenIdle, 3_722_000, document: doc, completion: end.EventId);
        s.End(3_723_000);
        var late = Assert.Single(s.Report().Openings);
        Assert.True(late.OpeningInterval.Late);
        Assert.True(late.PostOpenIdleDelay.Late);
        Assert.Equal(3_600_600, late.OpeningInterval.Milliseconds);
    }

    [Fact]
    public void UTC_changes_do_not_change_duration_and_invalid_clocks_remain_unknown()
    {
        var s = new Scenario();
        var start = s.Launcher[0];
        var end = s.Launcher[1] with { Clock = s.Launcher[1].Clock with { Utc = DateTimeOffset.MaxValue } };
        Assert.Equal(50, SessionReducer.Between(start, end).Milliseconds);
        Assert.Equal(DiagnosticCode.InvalidClock,
            SessionReducer.Between(start, end with { Clock = end.Clock with { Frequency = 10 } }).Reason);
        Assert.Equal(DiagnosticCode.InvalidOrder,
            SessionReducer.Between(end, start).Reason);
        Assert.Equal(DiagnosticCode.AmbiguousClockOrder, SessionReducer.Between(start,
            end with { Clock = start.Clock with { Ticks = start.Clock.Ticks + 1, ThreadId = 99 } }).Reason);
        Assert.Equal(DiagnosticCode.AmbiguousClockOrder, SessionReducer.Between(start,
            end with { Clock = start.Clock with { Ticks = start.Clock.Ticks - 1, ThreadId = 99 } }).Reason);
        Assert.Equal(2, SessionReducer.Between(start,
            end with { Clock = start.Clock with { Ticks = start.Clock.Ticks + 2, ThreadId = 99 } }).Milliseconds);
        Assert.Null(SessionReducer.Between(null, end).Milliseconds);
        Assert.Null(SessionReducer.Between(start, end with { SessionId = Guid.NewGuid() }).Milliseconds);
    }

    [Fact]
    public void Capture_gaps_prevent_pairing_and_missing_footer_prevents_complete_report()
    {
        var s = new Scenario();
        s.R(ObservationKind.DocumentOpening, 400, "a");
        var end = s.R(ObservationKind.DocumentOpened, 500, "a", Guid.NewGuid(), ApiOutcome.Succeeded, linked: true);
        s.Revit[^1] = end with { CallbackSequence = end.CallbackSequence + 1 };
        s.L(ObservationKind.ProcessExited, 600);
        var report = s.Report();
        Assert.Equal("incomplete", report.Completeness);
        Assert.Contains(DiagnosticCode.MissingEnd, report.Reasons);
        Assert.Contains(DiagnosticCode.EvidenceGap, report.Reasons);
        Assert.All(report.Openings, x => Assert.Null(x.OpeningInterval.Milliseconds));
    }

    [Fact]
    public void Active_session_with_stale_writer_is_incomplete_and_still_provisional()
    {
        var s = new Scenario();
        var report = s.Report(true, new(20_000, 1000, DateTimeOffset.UtcNow, 1));
        Assert.True(report.Provisional);
        Assert.Equal("incomplete", report.Completeness);
        Assert.Contains(DiagnosticCode.StaleWriter, report.Reasons);
    }

    [Fact]
    public void Missing_initialization_never_becomes_zero_and_records_startup_deadline()
    {
        var s = new Scenario();
        s.Revit.RemoveAt(s.Revit.Count - 1);
        var report = s.Report(true, new(1_000_000, 1000, DateTimeOffset.UtcNow, 1));
        Assert.Null(report.Startup["launch_to_initialization"].Milliseconds);
        Assert.Contains(DiagnosticCode.ObservationTimeout, report.Reasons);
    }
}
