using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Events;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using BIMCode.RevitLaunch.Core;

namespace BIMCode.RevitLaunch.Revit2025;

internal sealed class RevitEventObserver(UIControlledApplication application, CorrelatedSession session)
{
    private readonly DocumentIdentityMap identities = new(session.Descriptor.Limits.TrackedDocuments);
    private readonly List<(Guid Document, Guid Completion)> pendingIdle = [];
    private long callbackSequence;
    private bool disabled;

    private Observation New(ObservationKind kind, ClockStamp stamp) => new()
    {
        SessionId = session.Descriptor.SessionId, Producer = Producer.Revit, Process = session.Process,
        Clock = stamp, Kind = kind, CallbackSequence = ++callbackSequence
    };

    public void Start(ClockStamp startup)
    {
        session.Log.TryWrite(New(ObservationKind.ObserverStarted, startup) with
        { RevitBuild = typeof(Document).Assembly.GetName().Version?.ToString() });
        application.ControlledApplication.ApplicationInitialized += Initialized;
        application.ControlledApplication.DocumentOpening += Opening;
        application.ControlledApplication.DocumentOpened += Opened;
        application.ControlledApplication.DocumentClosing += Closing;
        application.ControlledApplication.DocumentClosed += Closed;
        application.Idling += Idling;
        application.ApplicationClosing += ApplicationClosing;
        session.Log.TryWrite(New(ObservationKind.ObserverReady, ClockStamp.Capture()));
    }

    private void Callback(Action<ClockStamp> action)
    {
        if (disabled || !session.Log.Enabled) return;
        var start = ClockStamp.Capture();
        try { action(start); }
        catch (IdentityCapacityException)
        {
            session.Log.SnapshotFailed();
            Disable(DiagnosticCode.CapacityExceeded, start);
        }
        catch (Exception)
        {
            session.Log.SnapshotFailed();
            session.Log.TryWrite(New(ObservationKind.CaptureFault, start) with { Code = DiagnosticCode.SnapshotFailed });
        }
        finally { session.Log.RecordCallback(System.Diagnostics.Stopwatch.GetTimestamp() - start.Ticks); }
    }

    private void Initialized(object? sender, ApplicationInitializedEventArgs args) =>
        Callback(t => session.Log.TryWrite(New(ObservationKind.ApplicationInitialized, t)));

    private void Opening(object? sender, DocumentOpeningEventArgs args) => Callback(t =>
    {
        string? path = args.PathName;
        var item = New(ObservationKind.DocumentOpening, t) with
        {
            OperationId = Guid.NewGuid(),
            DocumentType = args.DocumentType.ToString().ToLowerInvariant() switch
            { "project" => "project", "family" => "family", "template" => "template", _ => "other" }
        };
        session.Log.TryWrite(item, path);
    });

    private static ApiOutcome Outcome(RevitAPIEventStatus status) => status switch
    {
        RevitAPIEventStatus.Succeeded => ApiOutcome.Succeeded,
        RevitAPIEventStatus.Failed => ApiOutcome.Failed,
        RevitAPIEventStatus.Cancelled => ApiOutcome.Cancelled,
        _ => ApiOutcome.Unknown
    };

    private void Opened(object? sender, DocumentOpenedEventArgs args) => Callback(t =>
    {
        var outcome = Outcome(args.Status);
        var item = New(ObservationKind.DocumentOpened, t) with { Outcome = outcome };
        if (outcome != ApiOutcome.Succeeded)
        {
            // Revit does not promise usable Document identity for unsuccessful opening.
            session.Log.TryWrite(item with { IdentityReason = DiagnosticCode.IdentityMissing });
            return;
        }
        string? path;
        try
        {
            Document document = args.Document;
            Guid id = identities.Get(document);
            item = item with
            {
                DocumentId = id, IsLinked = document.IsLinked, IsWorkshared = document.IsWorkshared,
                IsCloud = document.IsModelInCloud, IsModified = document.IsModified,
                DocumentType = document.IsFamilyDocument ? "family" : "project"
            };
            path = document.PathName;
        }
        catch (IdentityCapacityException)
        {
            session.Log.SnapshotFailed();
            session.Log.TryWrite(item with { IdentityReason = DiagnosticCode.IdentityMissing, Code = DiagnosticCode.CapacityExceeded });
            disabled = true;
            return;
        }
        catch (Exception)
        {
            // Preserve the successful API outcome even if identity/snapshot access fails.
            session.Log.SnapshotFailed();
            session.Log.TryWrite(item with { IdentityReason = DiagnosticCode.IdentityMissing, Code = DiagnosticCode.SnapshotFailed });
            return;
        }
        session.Log.TryWrite(item, path);
        if (item.IsLinked == false)
        {
            if (pendingIdle.Count >= session.Descriptor.Limits.TrackedDocuments)
            {
                Disable(DiagnosticCode.CapacityExceeded, t);
                return;
            }
            pendingIdle.Add((item.DocumentId!.Value, item.EventId));
        }
    });

    private void Closing(object? sender, DocumentClosingEventArgs args) => Callback(t =>
    {
        Guid id = identities.Closing(args.DocumentId, args.Document);
        session.Log.TryWrite(New(ObservationKind.DocumentClosing, t) with
        { DocumentId = id, ClosingId = args.DocumentId, IsModified = args.Document.IsModified });
    });

    private void Closed(object? sender, DocumentClosedEventArgs args) => Callback(t =>
    {
        var outcome = Outcome(args.Status);
        Guid? id = identities.Closed(args.DocumentId, outcome == ApiOutcome.Succeeded);
        session.Log.TryWrite(New(ObservationKind.DocumentClosed, t) with
        { DocumentId = id, ClosingId = args.DocumentId, Outcome = outcome });
        if (id is not null && outcome == ApiOutcome.Succeeded) pendingIdle.RemoveAll(x => x.Document == id);
    });

    private void Idling(object? sender, IdlingEventArgs args) => Callback(t =>
    {
        if (pendingIdle.Count == 0) return;
        if (sender is not UIApplication ui) throw new InvalidOperationException("invalid_idle_context");
        Document? active = ui.ActiveUIDocument?.Document;
        if (active is null) return;
        Guid? id = identities.Find(active);
        if (id is null) return;
        foreach (var pending in pendingIdle.Where(x => x.Document == id).ToArray())
        {
            session.Log.TryWrite(New(ObservationKind.PostOpenIdle, t) with
            { DocumentId = id, CompletionEventId = pending.Completion, IsModified = active.IsModified });
            pendingIdle.Remove(pending);
        }
    });

    private void ApplicationClosing(object? sender, ApplicationClosingEventArgs args) =>
        Callback(t => session.Log.TryWrite(New(ObservationKind.ApplicationClosing, t)));

    private void Disable(DiagnosticCode reason, ClockStamp stamp)
    {
        session.Log.TryWrite(New(ObservationKind.CaptureFault, stamp) with { Code = reason });
        disabled = true;
    }

    public void Stop(bool startupFailed = false)
    {
        disabled = true;
        void Unsubscribe(Action action)
        {
            try { action(); }
            catch (Exception) { session.Log.SnapshotFailed(); }
        }
        Unsubscribe(() => application.ControlledApplication.ApplicationInitialized -= Initialized);
        Unsubscribe(() => application.ControlledApplication.DocumentOpening -= Opening);
        Unsubscribe(() => application.ControlledApplication.DocumentOpened -= Opened);
        Unsubscribe(() => application.ControlledApplication.DocumentClosing -= Closing);
        Unsubscribe(() => application.ControlledApplication.DocumentClosed -= Closed);
        Unsubscribe(() => application.Idling -= Idling);
        Unsubscribe(() => application.ApplicationClosing -= ApplicationClosing);
        session.Log.TryWrite(New(ObservationKind.ObserverShutdown, ClockStamp.Capture()) with
        { Code = startupFailed ? DiagnosticCode.SubscriptionsFailed : DiagnosticCode.None });
        // Bounded wait only. A missing footer remains incomplete evidence.
        session.Log.CompleteAsync(TimeSpan.FromMilliseconds(250)).GetAwaiter().GetResult();
    }
}
