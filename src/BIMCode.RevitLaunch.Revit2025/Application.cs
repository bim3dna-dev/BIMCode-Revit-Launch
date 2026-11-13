using Autodesk.Revit.UI;
using BIMCode.RevitLaunch.Core;

namespace BIMCode.RevitLaunch.Revit2025;

public sealed class Application : IExternalApplication
{
    private RevitEventObserver? observer;

    public Result OnStartup(UIControlledApplication application)
    {
        var start = ClockStamp.Capture();
        try
        {
            string? rawId = Environment.GetEnvironmentVariable(SessionContract.SessionVariable);
            string? nonce = Environment.GetEnvironmentVariable(SessionContract.NonceVariable);
            if (!Guid.TryParseExact(rawId, "D", out Guid id) || id == Guid.Empty ||
                nonce is not { Length: 64 } || !nonce.All(Uri.IsHexDigit))
                return Result.Succeeded;
            if (application.IsLateAddinLoading || application.ControlledApplication.VersionNumber != "2025")
                return Result.Succeeded;
            var session = new CorrelatedSession(id, nonce, application.ControlledApplication.VersionNumber, start);
            observer = new RevitEventObserver(application, session);
            observer.Start(start);
        }
        catch (Exception)
        {
            try { observer?.Stop(startupFailed: true); }
            catch (Exception) { }
            observer = null;
        }
        return Result.Succeeded;
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        try { observer?.Stop(); }
        catch (Exception) { }
        observer = null;
        return Result.Succeeded;
    }
}
