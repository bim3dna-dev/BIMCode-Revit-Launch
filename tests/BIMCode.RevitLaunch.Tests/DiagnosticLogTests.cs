using System.Text;
using System.Text.Json;
using BIMCode.RevitLaunch.Core;

namespace BIMCode.RevitLaunch.Tests;

public sealed class DiagnosticLogTests
{
    [Fact]
    public async Task Oversized_identities_with_same_prefix_never_match_and_outcome_survives()
    {
        var s = new Scenario();
        var session = s.Session with { Limits = s.Session.Limits with { IdentityCharacters = 32 } };
        var memory = new MemoryStream();
        var log = new DiagnosticLog(session, session.Revit!, () => memory);
        foreach (var item in s.Revit) Assert.True(log.TryWrite(item));
        string prefix = @"C:\private-user\private-project\" + new string('x', 100);
        string first = prefix + "one.rvt", second = prefix + "two.rvt";
        var start = s.R(ObservationKind.DocumentOpening, 400);
        var end = s.R(ObservationKind.DocumentOpened, 600, document: Guid.NewGuid(), outcome: ApiOutcome.Succeeded);
        Assert.True(log.TryWrite(start, first));
        Assert.True(log.TryWrite(end, second));
        s.End();
        log.TryWrite(s.Revit[^2]);
        Assert.True(await log.CompleteAsync(TimeSpan.FromSeconds(2)));
        string json = Encoding.UTF8.GetString(memory.ToArray());
        Assert.DoesNotContain(prefix, json);
        var read = DiagnosticLog.ReadSnapshot(new MemoryStream(memory.ToArray()), session, Producer.Revit);
        Assert.Empty(read.Issues);
        var relevant = read.Observations.Where(x => x.Kind is ObservationKind.DocumentOpening or ObservationKind.DocumentOpened).ToArray();
        Assert.Equal(2, relevant.Length);
        Assert.All(relevant, x =>
        {
            Assert.Null(x.PathToken);
            Assert.Equal(DiagnosticCode.IdentityTooLong, x.IdentityReason);
        });
        Assert.Equal(ApiOutcome.Succeeded, relevant[1].Outcome);
        var report = SessionReducer.Build(session, new(Producer.Launcher, s.Launcher, []),
            read, DateTimeOffset.UtcNow, processAlive: false);
        Assert.Equal("incomplete", report.Completeness);
        Assert.All(report.Openings, x => Assert.Null(x.OpeningInterval.Milliseconds));
    }

    [Fact]
    public void Tokens_normalize_windows_case_but_not_opaque_cloud_identifiers()
    {
        byte[] key = new byte[32];
        Assert.Equal(DiagnosticLog.Tokenize(@"C:\Project\Model.rvt", key).Token,
            DiagnosticLog.Tokenize("c:/project/model.rvt", key).Token);
        Assert.Equal(DiagnosticLog.Tokenize(@"C:\Project\Model.rvt", key).Token,
            DiagnosticLog.Tokenize(@"c:\project\temporary\..\.\model.rvt", key).Token);
        Assert.Equal(DiagnosticLog.Tokenize(@"\\server\share\model.rvt", key).Token,
            DiagnosticLog.Tokenize(@"\\SERVER\share\folder\..\model.rvt", key).Token);
        Assert.NotEqual(DiagnosticLog.Tokenize("cloud://Project/Model", key).Token,
            DiagnosticLog.Tokenize("cloud://project/model", key).Token);
        Assert.NotEqual(DiagnosticLog.Tokenize("a", key).Token,
            DiagnosticLog.Tokenize("a", Enumerable.Repeat((byte)1, 32).ToArray()).Token);
        Assert.Null(DiagnosticLog.Tokenize(new string('x', 33), key, 32).Token);
    }

    [Fact]
    public async Task Queue_saturation_is_nonblocking_and_footer_exposes_dropped_evidence()
    {
        var s = new Scenario();
        var session = s.Session with { Limits = s.Session.Limits with { QueueCapacity = 1 } };
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var memory = new MemoryStream();
        var log = new DiagnosticLog(session, session.Revit!, () => memory, () => gate.Task);
        Assert.True(log.TryWrite(s.Revit[0]));
        Assert.False(log.TryWrite(s.Revit[1]));
        gate.SetResult(true);
        Assert.True(await log.CompleteAsync(TimeSpan.FromSeconds(2)));
        Assert.Equal(1, log.Health.Dropped);
        var snapshot = DiagnosticLog.ReadSnapshot(new MemoryStream(memory.ToArray()), session, Producer.Revit);
        Assert.True(snapshot.Ended);
        Assert.Equal(1, snapshot.Observations[^1].Health!.Dropped);
    }

    [Fact]
    public async Task Writer_failure_disables_capture_without_throwing_into_producer()
    {
        var s = new Scenario();
        var log = new DiagnosticLog(s.Session, s.Session.Revit!, () => new DiskFullStream());
        log.TryWrite(s.Revit[0]);
        await log.Completion.WaitAsync(TimeSpan.FromSeconds(2), TestContext.Current.CancellationToken);
        Assert.True(log.Health.WriterFailed);
        Assert.False(log.Enabled);
        Assert.False(log.TryWrite(s.Revit[1]));
    }

    [Fact]
    public async Task Rejected_authorization_never_opens_storage()
    {
        var s = new Scenario();
        bool opened = false;
        var log = new DiagnosticLog(s.Session, s.Session.Revit!, () =>
        { opened = true; return new MemoryStream(); }, () => Task.FromResult(false));
        log.TryWrite(s.Revit[0]);
        await log.Completion;
        Assert.False(opened);
        Assert.False(log.Enabled);
    }

    [Fact]
    public async Task Shutdown_wait_is_bounded_even_while_authorization_is_pending()
    {
        var s = new Scenario();
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var log = new DiagnosticLog(s.Session, s.Session.Revit!, () => new MemoryStream(), () => gate.Task);
        Assert.False(await log.CompleteAsync(TimeSpan.FromMilliseconds(1)));
        gate.SetResult(false);
        await log.Completion.WaitAsync(TimeSpan.FromSeconds(2), TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Stream_cap_preserves_explicit_limit_marker()
    {
        var s = new Scenario();
        var session = s.Session with { Limits = s.Session.Limits with { StreamBytes = 8192 } };
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var memory = new MemoryStream();
        var log = new DiagnosticLog(session, session.Revit!, () => memory, () => gate.Task);
        for (int i = 0; i < 30; i++) log.TryWrite(s.Revit[0] with { EventId = Guid.NewGuid(), CallbackSequence = i + 1 });
        gate.SetResult(true);
        await log.Completion.WaitAsync(TimeSpan.FromSeconds(2), TestContext.Current.CancellationToken);
        Assert.True(log.Health.LimitReached);
        Assert.True(memory.ToArray().Length <= 8192);
        var snapshot = DiagnosticLog.ReadSnapshot(new MemoryStream(memory.ToArray()), session, Producer.Revit);
        Assert.Equal(DiagnosticCode.StreamLimit, snapshot.Observations[^1].Code);
    }

    [Fact]
    public void Reader_keeps_valid_prefix_but_rejects_truncation_unknown_schema_and_wrong_process()
    {
        var s = new Scenario();
        string first = JsonSerializer.Serialize(s.Revit[0], DiagnosticJson.Compact) + "\n";
        LogSnapshot Read(string text) => DiagnosticLog.ReadSnapshot(new MemoryStream(Encoding.UTF8.GetBytes(text)),
            s.Session, Producer.Revit);
        var truncated = Read(first + "{\"schemaVersion\":");
        Assert.Single(truncated.Observations);
        Assert.Contains(DiagnosticCode.TruncatedTail, truncated.Issues);
        var unknown = Read(JsonSerializer.Serialize(s.Revit[0] with { SchemaVersion = 99 }, DiagnosticJson.Compact) + "\n");
        Assert.Empty(unknown.Observations);
        Assert.Contains(DiagnosticCode.InvalidRecord, unknown.Issues);
        Assert.Contains(DiagnosticCode.InvalidRecord, Read(JsonSerializer.Serialize(s.Revit[0] with
        { Process = s.Session.Revit! with { Pid = 12 } }, DiagnosticJson.Compact) + "\n").Issues);
    }

    private sealed class DiskFullStream : MemoryStream
    {
        public override void Write(ReadOnlySpan<byte> buffer) => throw new IOException("simulated_disk_full");
    }
}
