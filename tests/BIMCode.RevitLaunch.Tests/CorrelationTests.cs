using BIMCode.RevitLaunch.Core;

namespace BIMCode.RevitLaunch.Tests;

public sealed class CorrelationTests
{
    [Fact]
    public void Session_nonce_pid_creation_time_and_version_must_all_match()
    {
        var s = new Scenario().Session;
        Assert.Equal(DiagnosticCode.None, SessionContract.Correlate(s, s.SessionId, s.Nonce, s.Revit!, "2025"));
        Assert.Equal(DiagnosticCode.InvalidCorrelation, SessionContract.Correlate(s, Guid.NewGuid(), s.Nonce, s.Revit!, "2025"));
        Assert.Equal(DiagnosticCode.InvalidCorrelation, SessionContract.Correlate(s, s.SessionId, new string('B', 64), s.Revit!, "2025"));
        Assert.Equal(DiagnosticCode.InvalidCorrelation, SessionContract.Correlate(s, s.SessionId, s.Nonce, s.Revit! with { Pid = 7 }, "2025"));
        Assert.Equal(DiagnosticCode.InvalidCorrelation, SessionContract.Correlate(s, s.SessionId, s.Nonce,
            s.Revit! with { CreatedUtc = s.Revit.CreatedUtc.AddSeconds(1) }, "2025"));
        Assert.Equal(DiagnosticCode.UnsupportedVersion, SessionContract.Correlate(s, s.SessionId, s.Nonce, s.Revit!, "2026"));
    }

    [Fact]
    public async Task Registration_race_waits_for_own_process_and_rejects_other_session()
    {
        var s = new Scenario().Session;
        int reads = 0;
        bool success = await SessionContract.AwaitCorrelationAsync(() => Task.FromResult<SessionDescriptor?>(
            ++reads == 1 ? s with { Revit = null, CorrelationState = "pending" } : s),
            s.SessionId, s.Nonce, s.Revit!, "2025", TimeSpan.FromSeconds(2));
        Assert.True(success);
        Assert.Equal(2, reads);
        var other = new Scenario().Session;
        Assert.False(await SessionContract.AwaitCorrelationAsync(() => Task.FromResult<SessionDescriptor?>(other),
            s.SessionId, s.Nonce, s.Revit!, "2025", TimeSpan.FromSeconds(2)));
    }

    [Fact]
    public async Task Concurrent_registration_waits_remain_isolated_by_session_and_process()
    {
        var first = new Scenario().Session;
        var second = new Scenario().Session with
        { Nonce = new string('B', 64), Revit = first.Revit! with { Pid = first.Revit.Pid + 1 } };
        int firstReads = 0, secondReads = 0;
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<SessionDescriptor?> Read(SessionDescriptor session, bool isFirst)
        {
            int count = isFirst ? Interlocked.Increment(ref firstReads) : Interlocked.Increment(ref secondReads);
            if (firstReads > 0 && secondReads > 0) ready.TrySetResult();
            await ready.Task;
            return count == 1 ? session with { Revit = null, CorrelationState = "pending" } : session;
        }
        var a = SessionContract.AwaitCorrelationAsync(() => Read(first, true),
            first.SessionId, first.Nonce, first.Revit!, "2025", TimeSpan.FromSeconds(2));
        var b = SessionContract.AwaitCorrelationAsync(() => Read(second, false),
            second.SessionId, second.Nonce, second.Revit!, "2025", TimeSpan.FromSeconds(2));
        Assert.All(await Task.WhenAll(a, b).WaitAsync(TimeSpan.FromSeconds(3), TestContext.Current.CancellationToken),
            result => Assert.True(result));
        Assert.Equal(2, firstReads);
        Assert.Equal(2, secondReads);
        Assert.Equal(DiagnosticCode.InvalidCorrelation,
            SessionContract.Correlate(first, second.SessionId, second.Nonce, second.Revit!, "2025"));
    }

    [Fact]
    public async Task Missing_registration_expires_without_claiming_a_session()
    {
        var s = new Scenario().Session;
        Assert.False(await SessionContract.AwaitCorrelationAsync(() => Task.FromResult<SessionDescriptor?>(null),
            s.SessionId, s.Nonce, s.Revit!, "2025", TimeSpan.FromMilliseconds(1)));
        Assert.False(SessionContract.IsValid(s with { SchemaVersion = 2 }));
        Assert.False(SessionContract.IsValid(s with { Limits = s.Limits with { QueueCapacity = int.MaxValue } }));
    }
}
