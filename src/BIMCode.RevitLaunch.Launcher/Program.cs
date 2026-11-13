using BIMCode.RevitLaunch.Core;
using BIMCode.RevitLaunch.Launcher;

return await Cli.RunAsync(args);

namespace BIMCode.RevitLaunch.Launcher
{
    public static class Cli
    {
        public static async Task<int> RunAsync(string[] args, SessionStore? store = null,
            LaunchCommand? launch = null, DeploymentCommand? deployment = null,
            TextWriter? output = null, TextWriter? error = null, CancellationToken cancellation = default)
        {
            output ??= Console.Out;
            error ??= Console.Error;
            store ??= new SessionStore();
            try
            {
                if (args.Length == 0 || args.Length == 1 && args[0] is "--help" or "-h")
                {
                    await output.WriteLineAsync(ProductInfo.Name + "\n" + ProductInfo.Status);
                    await output.WriteLineAsync("""
                        Usage:
                          launch [--revit-path PATH] [--condition first-run|subsequent-run|unspecified] [--dry-run]
                          report SESSION_ID
                          export SESSION_ID --out DIRECTORY
                          deploy [--rollback] [--apply]
                          remove [--apply]
                        Deployment commands preview by default. Launch never accepts a model argument.
                        """);
                    return 0;
                }
                switch (args[0])
                {
                    case "launch":
                    {
                        var options = Parse(args[1..], ["--revit-path", "--condition"], ["--dry-run"]);
                        using var source = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
                        ConsoleCancelEventHandler handler = (_, e) => { e.Cancel = true; source.Cancel(); };
                        Console.CancelKeyPress += handler;
                        try
                        {
                            return await (launch ?? new LaunchCommand(store)).ExecuteAsync(
                                options.GetValueOrDefault("--revit-path") ?? LaunchCommand.DefaultExecutable,
                                options.GetValueOrDefault("--condition") ?? "unspecified",
                                options.ContainsKey("--dry-run"), output, error, source.Token);
                        }
                        finally { Console.CancelKeyPress -= handler; }
                    }
                    case "report":
                        if (args.Length != 2) throw new ArgumentException();
                        var report = new ReportCommand(store).Generate(SessionId(args[1]));
                        await output.WriteLineAsync($"Report evidence: {report.Completeness}");
                        await output.WriteLineAsync(store.FileFor(report.SessionId, "report.json"));
                        await output.WriteLineAsync(store.FileFor(report.SessionId, "report.md"));
                        return 0;
                    case "export":
                        if (args.Length < 2) throw new ArgumentException();
                        var export = Parse(args[2..], ["--out"], []);
                        if (!export.TryGetValue("--out", out var directory)) throw new ArgumentException();
                        new ReportCommand(store).Export(SessionId(args[1]), directory);
                        await output.WriteLineAsync("Sanitized JSON and Markdown reports exported.");
                        return 0;
                    case "deploy":
                    case "remove":
                        var deploy = Parse(args[1..], [], args[0] == "deploy" ? ["--rollback", "--apply"] : ["--apply"]);
                        await output.WriteLineAsync((deployment ?? new DeploymentCommand()).Execute(
                            args[0] == "remove", deploy.ContainsKey("--rollback"), deploy.ContainsKey("--apply")));
                        return 0;
                    default: throw new ArgumentException();
                }
            }
            catch (ArgumentException)
            {
                await error.WriteLineAsync("Invalid arguments. Use --help; model arguments are not supported.");
                return 2;
            }
            catch (CommandFailure e)
            {
                await error.WriteLineAsync("Operation refused: " + e.Code);
                return 1;
            }
            catch (Exception)
            {
                await error.WriteLineAsync("Operation failed: IO, metadata, or diagnostic data could not be processed.");
                return 1;
            }
        }

        private static Guid SessionId(string text) => Guid.TryParseExact(text, "D", out var id) && id != Guid.Empty
            ? id : throw new ArgumentException();

        private static Dictionary<string, string> Parse(string[] args, string[] values, string[] flags)
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            for (int i = 0; i < args.Length; i++)
            {
                string key = args[i];
                if (result.ContainsKey(key)) throw new ArgumentException();
                if (flags.Contains(key)) result[key] = "";
                else if (values.Contains(key) && i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
                    result[key] = args[++i];
                else throw new ArgumentException();
            }
            return result;
        }
    }
}
