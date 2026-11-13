namespace BIMCode.RevitLaunch.Core;

public static class SessionReducer
{
    public static DurationMeasurement Between(Observation? start, Observation? end, bool correlated = true)
    {
        if (start is null || end is null) return new(null, DiagnosticCode.MissingEndpoint);
        if (start.SessionId != end.SessionId || !correlated)
            return new(null, DiagnosticCode.Uncorrelated);
        bool sameProcess = start.Process == end.Process;
        if (start.Producer == end.Producer && !sameProcess) return new(null, DiagnosticCode.Uncorrelated);
        if (start.Clock.Frequency <= 0 || start.Clock.Frequency != end.Clock.Frequency ||
            start.Clock.Domain != "windows-qpc" || start.Clock.Domain != end.Clock.Domain)
            return new(null, DiagnosticCode.InvalidClock);
        decimal delta = (decimal)end.Clock.Ticks - start.Clock.Ticks;
        if ((!sameProcess || start.Clock.ThreadId != end.Clock.ThreadId) && Math.Abs(delta) <= 1)
            return new(null, DiagnosticCode.AmbiguousClockOrder);
        if (delta < 0) return new(null, DiagnosticCode.InvalidOrder);
        return new((double)(delta * 1000 / start.Clock.Frequency));
    }

    private static bool Expired(Observation? start, ClockStamp? end, int seconds)
        => start is not null && end is not null && start.Clock.Frequency == end.Frequency &&
           start.Clock.Domain == end.Domain &&
           (decimal)end.Ticks - start.Clock.Ticks > (decimal)seconds * end.Frequency;

    public static DiagnosticReport Build(SessionDescriptor session, LogSnapshot launcher, LogSnapshot revit,
        DateTimeOffset generatedUtc, ClockStamp? liveClock = null, bool? processAlive = null)
    {
        if (!SessionContract.IsValid(session)) throw new ArgumentException("invalid_session");
        var reasons = launcher.Issues.Concat(revit.Issues).ToHashSet();
        Observation? L(ObservationKind k) => launcher.Observations.FirstOrDefault(x => x.Kind == k);
        Observation? R(ObservationKind k) => revit.Observations.FirstOrDefault(x => x.Kind == k);
        var health = new Dictionary<Producer, LoggingHealth>();
        foreach (var snapshot in new[] { launcher, revit })
        {
            var lastHealth = snapshot.Observations.LastOrDefault(x => x.Health is not null)?.Health ?? new();
            health[snapshot.Producer] = lastHealth;
            if (lastHealth.Dropped > 0) reasons.Add(DiagnosticCode.DroppedObservations);
            if (lastHealth.SnapshotErrors > 0) reasons.Add(DiagnosticCode.SnapshotFailed);
            if (lastHealth.WriterFailed) reasons.Add(DiagnosticCode.WriterFailed);
            if (lastHealth.LimitReached) reasons.Add(DiagnosticCode.StreamLimit);
            foreach (var o in snapshot.Observations.Where(x => x.Code != DiagnosticCode.None))
                reasons.Add(o.Code);
        }
        bool correlated = session.CorrelationState == "bound" && session.Revit is not null &&
            R(ObservationKind.ObserverStarted)?.Process == session.Revit &&
            revit.Observations.All(x => x.SessionId == session.SessionId && x.Process == session.Revit);
        if (!correlated) reasons.Add(DiagnosticCode.Uncorrelated);
        bool processExited = L(ObservationKind.ProcessExited) is not null;
        bool detached = L(ObservationKind.MonitorDetached) is not null;
        bool observerEnded = revit.Ended && R(ObservationKind.ObserverShutdown) is not null;
        bool finished = processExited || L(ObservationKind.LaunchFailed) is not null || processAlive == false;
        ClockStamp? horizon = processAlive == true ? liveClock : null;
        horizon ??= launcher.Observations.Concat(revit.Observations)
            .Where(x => x.Clock.Domain == session.Created.Domain && x.Clock.Frequency == session.Created.Frequency)
            .OrderByDescending(x => x.Clock.Ticks).FirstOrDefault()?.Clock;

        if (finished && (!observerEnded || !launcher.Ended)) reasons.Add(DiagnosticCode.MissingEnd);
        if (finished && !processExited) reasons.Add(DiagnosticCode.MissingEndpoint);
        if (processExited && !observerEnded) reasons.Add(DiagnosticCode.UnexpectedProcessExit);
        if (detached) reasons.Add(DiagnosticCode.MonitorDetached);
        if (!processExited && processAlive is null) reasons.Add(DiagnosticCode.ProcessStateUnknown);
        var lastRevit = revit.Observations.LastOrDefault();
        if (processAlive == true && !observerEnded && lastRevit is not null &&
            Expired(lastRevit, liveClock, 15)) reasons.Add(DiagnosticCode.StaleWriter);
        if (R(ObservationKind.ObserverReady) is null) reasons.Add(DiagnosticCode.ObserverMissing);
        if (R(ObservationKind.ApplicationInitialized) is null &&
            Expired(L(ObservationKind.LaunchRequested), horizon, session.Deadlines.StartupSeconds))
            reasons.Add(DiagnosticCode.ObservationTimeout);

        var startup = new Dictionary<string, DurationMeasurement>
        {
            ["process_creation_call"] = Between(L(ObservationKind.LaunchRequested), L(ObservationKind.ProcessStartReturned)),
            ["launch_to_observer"] = Between(L(ObservationKind.LaunchRequested), R(ObservationKind.ObserverStarted), correlated),
            ["launch_to_initialization"] = Between(L(ObservationKind.LaunchRequested), R(ObservationKind.ApplicationInitialized), correlated),
            ["observer_to_initialization"] = Between(R(ObservationKind.ObserverStarted), R(ObservationKind.ApplicationInitialized), correlated),
            ["pre_open_gap"] = Between(R(ObservationKind.ApplicationInitialized), R(ObservationKind.DocumentOpening), correlated)
        };
        foreach (string name in new[] { "launch_to_observer", "launch_to_initialization" })
            if (startup[name].Milliseconds > session.Deadlines.StartupSeconds * 1000d)
                startup[name] = startup[name] with { Late = true };

        // A gap of unknown position is deliberately conservative: no path-based pairing across this stream.
        bool gap = reasons.Overlaps([DiagnosticCode.EvidenceGap, DiagnosticCode.SequenceGap,
            DiagnosticCode.DroppedObservations, DiagnosticCode.SnapshotFailed, DiagnosticCode.InvalidRecord]);
        long previousCallback = 0;
        foreach (var o in revit.Observations.Where(x => x.CallbackSequence.HasValue))
        {
            if (o.CallbackSequence != previousCallback + 1) gap = true;
            previousCallback = o.CallbackSequence!.Value;
        }
        if (gap) reasons.Add(DiagnosticCode.EvidenceGap);

        var pending = new List<Observation>();
        var paired = new List<(Observation? Start, Observation? End, DiagnosticCode Reason)>();
        var ambiguous = new HashSet<Guid>();
        var unmatched = new List<Observation>();
        foreach (var o in revit.Observations)
        {
            if (o.Kind == ObservationKind.DocumentOpening)
            {
                if (o.PathToken is not null)
                    foreach (var earlier in pending.Where(x => x.PathToken == o.PathToken))
                    { ambiguous.Add(earlier.EventId); ambiguous.Add(o.EventId); }
                pending.Add(o);
            }
            if (o.Kind != ObservationKind.DocumentOpened) continue;
            var candidates = pending.Where(x => o.PathToken is not null && x.PathToken == o.PathToken).ToArray();
            DiagnosticCode why = gap ? DiagnosticCode.EvidenceGap :
                !correlated ? DiagnosticCode.Uncorrelated :
                o.IdentityReason != DiagnosticCode.None ? o.IdentityReason :
                o.PathToken is null ? DiagnosticCode.IdentityMissing :
                candidates.Length != 1 || candidates.Any(x => ambiguous.Contains(x.EventId))
                    ? DiagnosticCode.AmbiguousIdentity :
                candidates[0].DocumentType is "project" or "family" &&
                o.DocumentType is "project" or "family" && candidates[0].DocumentType != o.DocumentType
                    ? DiagnosticCode.IncompatibleIdentity : DiagnosticCode.None;
            if (why == DiagnosticCode.None && Between(candidates[0], o).Milliseconds.HasValue)
            {
                paired.Add((candidates[0], o, DiagnosticCode.None));
                pending.Remove(candidates[0]);
            }
            else
            {
                if (why == DiagnosticCode.None) why = DiagnosticCode.InvalidOrder;
                paired.Add((null, o, why));
                unmatched.Add(o);
            }
        }
        foreach (var o in pending)
        {
            var reason = gap ? DiagnosticCode.EvidenceGap :
                o.IdentityReason != DiagnosticCode.None ? o.IdentityReason :
                ambiguous.Contains(o.EventId) ? DiagnosticCode.AmbiguousIdentity : DiagnosticCode.MissingEndpoint;
            paired.Add((o, null, reason));
            unmatched.Add(o);
        }

        var openings = new List<OpeningMeasurement>();
        foreach (var (start, end, matchReason) in paired.OrderBy(x => x.Start?.Sequence ?? x.End!.Sequence))
        {
            var idle = end is null ? null : revit.Observations.FirstOrDefault(x =>
                x.Kind == ObservationKind.PostOpenIdle && x.CompletionEventId == end.EventId &&
                end.DocumentId is not null && x.DocumentId == end.DocumentId &&
                x.Sequence > end.Sequence && x.Clock.Ticks >= end.Clock.Ticks);
            var closed = end is null ? null : revit.Observations.FirstOrDefault(x =>
                x.Kind == ObservationKind.DocumentClosed && x.Outcome == ApiOutcome.Succeeded &&
                x.DocumentId == end.DocumentId && x.Sequence > end.Sequence &&
                (idle is null || x.Sequence < idle.Sequence));
            if (closed is not null) idle = null;
            bool success = end?.Outcome == ApiOutcome.Succeeded;
            bool noIdleNeeded = end is not null && (!success || end.IsLinked == true);
            var idleReason = noIdleNeeded ? DiagnosticCode.NotApplicable :
                closed is not null ? DiagnosticCode.ClosedBeforeIdle :
                idle is null ? DiagnosticCode.IdleNotObserved : DiagnosticCode.None;
            var openingDuration = matchReason == DiagnosticCode.None
                ? Between(start, end, correlated) : new DurationMeasurement(null, matchReason);
            var idleDuration = noIdleNeeded ? new DurationMeasurement(null, DiagnosticCode.NotApplicable) :
                Between(end, idle, correlated);
            var total = matchReason == DiagnosticCode.None && !noIdleNeeded
                ? Between(start, idle, correlated) : new DurationMeasurement(null,
                    noIdleNeeded ? DiagnosticCode.NotApplicable : matchReason);
            bool openingLate = openingDuration.Milliseconds > session.Deadlines.OpeningSeconds * 1000d;
            bool idleLate = idleDuration.Milliseconds > session.Deadlines.IdleSeconds * 1000d;
            openingDuration = openingDuration with { Late = openingLate };
            idleDuration = idleDuration with { Late = idleLate };
            total = total with { Late = openingLate || idleLate };
            Evidence evidence = matchReason == DiagnosticCode.AmbiguousIdentity ? Evidence.Ambiguous :
                start is not null && end is not null && end.Outcome != ApiOutcome.Unknown && openingDuration.Milliseconds.HasValue &&
                (noIdleNeeded || idleDuration.Milliseconds.HasValue) ? Evidence.Complete :
                finished ? Evidence.Interrupted : Evidence.Missing;
            if (!finished && (end is null && Expired(start, horizon, session.Deadlines.OpeningSeconds) ||
                success && !noIdleNeeded && idle is null && Expired(end, horizon, session.Deadlines.IdleSeconds)))
                evidence = Evidence.TimedOut;
            else if (!finished && evidence == Evidence.Missing && matchReason == DiagnosticCode.MissingEndpoint)
                evidence = Evidence.Pending;
            openings.Add(new OpeningMeasurement
            {
                OperationId = start?.OperationId ?? start?.EventId ?? end!.EventId,
                OpeningEventId = start?.EventId, CompletionEventId = end?.EventId, IdleEventId = idle?.EventId,
                DocumentId = end?.DocumentId, PathToken = start?.PathToken ?? end?.PathToken,
                DocumentType = start?.DocumentType ?? end?.DocumentType, IsLinked = end?.IsLinked,
                Outcome = end?.Outcome ?? ApiOutcome.Unknown, Evidence = evidence, MatchReason = matchReason,
                IdleReason = idleReason, OpeningInterval = openingDuration,
                PostOpenIdleDelay = idleDuration, OpeningToIdle = total
            });
        }
        bool complete = finished && processExited && launcher.Ended && observerEnded && correlated &&
            reasons.Count == 0 && R(ObservationKind.ObserverReady) is not null &&
            R(ObservationKind.ApplicationInitialized) is not null &&
            startup.Where(x => x.Key != "pre_open_gap").All(x => x.Value.Milliseconds.HasValue) &&
            openings.All(x => x.Evidence == Evidence.Complete);
        bool knownDefect = reasons.Overlaps([DiagnosticCode.EvidenceGap, DiagnosticCode.SequenceGap,
            DiagnosticCode.DroppedObservations, DiagnosticCode.SnapshotFailed, DiagnosticCode.InvalidRecord,
            DiagnosticCode.WriterFailed, DiagnosticCode.StreamLimit, DiagnosticCode.TruncatedTail,
            DiagnosticCode.StaleWriter, DiagnosticCode.CapacityExceeded, DiagnosticCode.SubscriptionsFailed,
            DiagnosticCode.ObservationTimeout]) ||
            openings.Any(x => x.Evidence is Evidence.Ambiguous or Evidence.TimedOut);
        return new DiagnosticReport
        {
            SessionId = session.SessionId, GeneratedUtc = generatedUtc, Condition = session.Condition,
            RevitBuild = R(ObservationKind.ObserverStarted)?.RevitBuild,
            Provisional = !finished, Completeness = complete ? "complete" : finished || knownDefect ? "incomplete" : "provisional",
            LauncherSequence = launcher.LastSequence, RevitSequence = revit.LastSequence,
            Startup = startup, Openings = openings, Unmatched = unmatched, Health = health,
            Reasons = reasons.Order().ToList()
        };
    }
}
