using System.Text;
using System.Text.Json;

namespace BIMCode.RevitLaunch.Core;

public static class ReportGenerator
{
    public static string Json(DiagnosticReport report) => JsonSerializer.Serialize(report, DiagnosticJson.Options) + "\n";

    public static string Markdown(DiagnosticReport report, bool sanitized = false)
    {
        var text = new StringBuilder("# BIMCode Revit Launch diagnostic report\n\n");
        text.AppendLine($"Evidence: **{report.Completeness}**. Run condition: {report.Condition}.");
        text.AppendLine($"Provisional snapshot: {report.Provisional}.");
        if (!sanitized) text.AppendLine($"Generated UTC: {report.GeneratedUtc:O}.");
        text.AppendLine($"Snapshot sequences: launcher {report.LauncherSequence}, observer {report.RevitSequence}.\n");
        text.AppendLine("## Startup\n\n| Interval | Observed duration |\n| --- | --- |");
        foreach (var item in report.Startup) text.AppendLine($"| {item.Key} | {Format(item.Value)} |");
        text.AppendLine("\n## Observed openings\n");
        int number = 0;
        foreach (var item in report.Openings)
        {
            text.AppendLine($"### Observation {++number}\n");
            text.AppendLine($"Outcome: {item.Outcome}; evidence: {item.Evidence}; matching: {item.MatchReason}.");
            text.AppendLine($"Opening-event interval: {Format(item.OpeningInterval)}.");
            text.AppendLine($"Post-open idle delay: {Format(item.PostOpenIdleDelay)}; proxy status: {item.IdleReason}.");
            text.AppendLine($"Opening-to-idle proxy: {Format(item.OpeningToIdle)}.\n");
        }
        if (number == 0) text.AppendLine("No document-opening observations were recorded.\n");
        text.AppendLine("## Coverage and health\n");
        foreach (var reason in report.Reasons) text.AppendLine($"- {reason}");
        foreach (var (producer, health) in report.Health)
        {
            text.AppendLine($"- {producer}: persisted={health.Persisted}, dropped={health.Dropped}, " +
                $"snapshot_errors={health.SnapshotErrors}, writer_failed={health.WriterFailed}, " +
                $"non_startup_callbacks={health.CallbackCount}.");
            if (health.CallbackCount > 0 && health.CallbackFrequency > 0)
            {
                long threshold = (long)Math.Ceiling(health.CallbackCount * .95);
                long accumulated = 0;
                string percentile = "unavailable";
                string[] bounds = ["<=0.1", "<=0.5", "<=1", "<=2", "<=5", "<=10", ">10"];
                for (int i = 0; i < health.CallbackBuckets.Length; i++)
                    if ((accumulated += health.CallbackBuckets[i]) >= threshold) { percentile = bounds[i]; break; }
                text.AppendLine($"  Callback p95 bucket: {percentile} ms; " +
                    $"maximum: {(health.MaxCallbackTicks * 1000d / health.CallbackFrequency).ToString("F3", System.Globalization.CultureInfo.InvariantCulture)} ms.");
            }
        }
        text.AppendLine("\n## Interpretation\n");
        foreach (var limitation in report.Limitations) text.AppendLine($"- {limitation}");
        return text.ToString().Replace("\r\n", "\n");
    }

    // Export is a new allowlisted object, never a serialization of session metadata or raw events.
    public static string ExportJson(DiagnosticReport report)
    {
        var aliases = new Dictionary<Guid, string>();
        string? Alias(Guid? id)
        {
            if (id is null) return null;
            if (!aliases.TryGetValue(id.Value, out string? name))
                aliases[id.Value] = name = $"Document {aliases.Count + 1}";
            return name;
        }
        var safe = new
        {
            schemaVersion = 1, productVersion = report.ProductVersion, revitVersion = report.RevitVersion,
            revitBuild = report.RevitBuild, condition = report.Condition,
            completeness = report.Completeness, provisional = report.Provisional,
            startup = report.Startup,
            openings = report.Openings.Select((o, i) => new
            {
                observation = i + 1, document = Alias(o.DocumentId), documentType = o.DocumentType,
                isLinked = o.IsLinked, outcome = o.Outcome, evidence = o.Evidence, matchReason = o.MatchReason,
                idleReason = o.IdleReason, openingInterval = o.OpeningInterval,
                postOpenIdleDelay = o.PostOpenIdleDelay, openingToIdle = o.OpeningToIdle
            }).ToArray(),
            unmatched = report.Unmatched.Select(o => new { kind = o.Kind, outcome = o.Outcome, reason = o.IdentityReason }).ToArray(),
            reasons = report.Reasons, health = report.Health,
            limitations = report.Limitations
        };
        return JsonSerializer.Serialize(safe, DiagnosticJson.Options) + "\n";
    }

    private static string Format(DurationMeasurement value) => value.Milliseconds is { } ms
        ? $"{ms.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)} ms{(value.Late ? " (late)" : "")}"
        : $"unknown ({value.Reason})";
}
