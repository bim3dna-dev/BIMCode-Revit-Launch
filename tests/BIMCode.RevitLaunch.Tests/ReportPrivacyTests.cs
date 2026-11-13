using System.Text.Json;
using BIMCode.RevitLaunch.Core;

namespace BIMCode.RevitLaunch.Tests;

public sealed class ReportPrivacyTests
{
    [Fact]
    public void Version_one_report_roundtrips_nullable_durations_and_reason_codes()
    {
        var s = new Scenario();
        s.R(ObservationKind.DocumentOpening, 400);
        s.End();
        string json = ReportGenerator.Json(s.Report());
        var copy = JsonSerializer.Deserialize<DiagnosticReport>(json, DiagnosticJson.Options)!;
        Assert.Equal(1, copy.SchemaVersion);
        Assert.Null(Assert.Single(copy.Openings).OpeningInterval.Milliseconds);
        Assert.NotEqual(DiagnosticCode.None, copy.Openings[0].OpeningInterval.Reason);
        Assert.Contains("unknown", ReportGenerator.Markdown(copy));
        Assert.Contains("readiness proxy", ReportGenerator.Markdown(copy));
    }

    [Fact]
    public void Export_has_only_allowlisted_data_and_no_session_process_or_identity_tokens()
    {
        var s = new Scenario();
        string secretPath = @"C:\private-user\private-project\model.rvt";
        s.R(ObservationKind.DocumentOpened, 400, secretPath, Guid.NewGuid(), ApiOutcome.Succeeded);
        s.End();
        var report = s.Report();
        string exported = ReportGenerator.ExportJson(report);
        string readable = ReportGenerator.Markdown(report, sanitized: true);
        Assert.DoesNotContain(s.Session.SessionId.ToString(), exported);
        Assert.DoesNotContain(s.Session.Nonce, exported);
        Assert.DoesNotContain(s.Session.Revit!.Pid.ToString(), exported);
        Assert.DoesNotContain(Scenario.Token(secretPath), exported);
        Assert.DoesNotContain("private-user", exported + readable);
        Assert.DoesNotContain("private-project", exported + readable);
        Assert.DoesNotContain("generatedUtc", exported);
        Assert.DoesNotContain("createdUtc", exported);
        Assert.DoesNotContain("pathToken", exported);
        Assert.DoesNotContain("eventId", exported);
        Assert.DoesNotContain(report.GeneratedUtc.ToString("O"), exported + readable);
        Assert.Contains(report.GeneratedUtc.ToString("O"), ReportGenerator.Markdown(report));
        Assert.Contains("Document 1", exported);
        Assert.Contains("succeeded", exported);
    }
}
