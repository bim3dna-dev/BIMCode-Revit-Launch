using System.Diagnostics;
using System.Text.Json;
using BIMCode.RevitLaunch.Core;
using BIMCode.RevitLaunch.Launcher;

namespace BIMCode.RevitLaunch.Tests;

internal sealed class Sandbox : IDisposable
{
    public string Root { get; } = Path.Combine(Path.GetTempPath(), "BIMCode M1 tests", Guid.NewGuid().ToString("N"));
    public Sandbox() => Directory.CreateDirectory(Root);
    public string PathFor(params string[] names) => PathGuard.Inside(Root, names);
    public void Dispose() => Remove(Root);
    private void Remove(string path)
    {
        string relative = Path.GetRelativePath(Root, Path.GetFullPath(path));
        if (Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar))
            throw new InvalidOperationException("test_cleanup_outside_sandbox");
        var attributes = File.GetAttributes(path);
        if ((attributes & FileAttributes.ReparsePoint) != 0)
        {
            if ((attributes & FileAttributes.Directory) != 0) Directory.Delete(path);
            else File.Delete(path);
            return;
        }
        if ((attributes & FileAttributes.Directory) == 0) { File.Delete(path); return; }
        foreach (var child in Directory.EnumerateFileSystemEntries(path)) Remove(child);
        Directory.Delete(path);
    }
}

public sealed class LauncherDeploymentTests
{
    private static DeploymentPaths Paths(Sandbox sandbox) => new(sandbox.PathFor("product"),
        sandbox.PathFor("user addins"), sandbox.PathFor("all users addins"), sandbox.PathFor("source"));

    private static void Source(DeploymentPaths paths, string version)
    {
        Directory.CreateDirectory(paths.Source);
        // Byte fixtures test copying/ownership only; they are never loaded as assemblies.
        foreach (var file in DeploymentCommand.BundleFiles)
            File.WriteAllText(Path.Combine(paths.Source, file), "product fixture " + version + " " + file);
    }

    [Fact]
    public void Preview_does_not_create_product_or_registration_directories()
    {
        using var sandbox = new Sandbox();
        var paths = Paths(sandbox);
        Source(paths, "one");
        string result = new DeploymentCommand(paths, () => false).Execute(false, false, false);
        Assert.Contains("Preview only", result);
        Assert.False(Directory.Exists(paths.ProductRoot));
        Assert.False(Directory.Exists(paths.UserAddins));
    }

    [Fact]
    public void Deploy_update_rollback_remove_and_restore_touch_only_owned_files()
    {
        using var sandbox = new Sandbox();
        var paths = Paths(sandbox);
        Source(paths, "one");
        Directory.CreateDirectory(paths.UserAddins);
        string unrelated = Path.Combine(paths.UserAddins, "OtherProduct.addin");
        const string other = "<RevitAddIns><AddIn><AddInId>29a946d5-c75d-4cf5-a900-e3977fa64024</AddInId></AddIn></RevitAddIns>";
        File.WriteAllText(unrelated, other);
        var deploy = new DeploymentCommand(paths, () => false);
        deploy.Execute(false, false, true);
        string manifest = Path.Combine(paths.UserAddins, DeploymentCommand.ManifestName);
        string first = File.ReadAllText(manifest);
        Source(paths, "two");
        deploy.Execute(false, false, true);
        Assert.NotEqual(first, File.ReadAllText(manifest));
        deploy.Execute(false, true, true);
        Assert.Equal(first, File.ReadAllText(manifest));
        deploy.Execute(true, false, true);
        Assert.False(File.Exists(manifest));
        Assert.True(Directory.Exists(Path.Combine(paths.ProductRoot, "addins", "2025")));
        deploy.Execute(false, true, true);
        Assert.Equal(first, File.ReadAllText(manifest));
        Assert.Equal(other, File.ReadAllText(unrelated));
        Assert.DoesNotContain(Directory.GetFiles(paths.ProductRoot, "*", SearchOption.AllDirectories),
            x => Path.GetFileName(x).StartsWith("RevitAPI", StringComparison.Ordinal));
    }

    [Fact]
    public void Failed_atomic_receipt_update_restores_previous_manifest_and_receipt()
    {
        using var sandbox = new Sandbox();
        var paths = Paths(sandbox);
        Source(paths, "one");
        new DeploymentCommand(paths, () => false).Execute(false, false, true);
        string manifest = Path.Combine(paths.UserAddins, DeploymentCommand.ManifestName);
        string receipt = Path.Combine(paths.ProductRoot, "deployment", "2025.json");
        string originalManifest = File.ReadAllText(manifest), originalReceipt = File.ReadAllText(receipt);
        Source(paths, "two");
        var deploy = new DeploymentCommand(paths, () => false, (path, text) =>
        {
            if (path == receipt) throw new IOException("injected_commit_failure");
            PathGuard.AtomicWrite(path, text);
        });
        Assert.Equal("deployment_failed_previous_state_restored",
            Assert.Throws<CommandFailure>(() => deploy.Execute(false, false, true)).Code);
        Assert.Equal(originalManifest, File.ReadAllText(manifest));
        Assert.Equal(originalReceipt, File.ReadAllText(receipt));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Running_or_uninspectable_version_refuses_apply_and_late_running_check(bool initiallyRunning)
    {
        using var sandbox = new Sandbox();
        var paths = Paths(sandbox);
        Source(paths, "one");
        int checks = 0;
        var deploy = new DeploymentCommand(paths, () => initiallyRunning || ++checks > 1);
        Assert.Equal("revit_running_or_version_uninspectable",
            Assert.Throws<CommandFailure>(() => deploy.Execute(false, false, true)).Code);
        Assert.False(File.Exists(Path.Combine(paths.UserAddins, DeploymentCommand.ManifestName)));
        Assert.False(Directory.Exists(Path.Combine(paths.ProductRoot, "addins")));
    }

    [Fact]
    public void Unowned_or_modified_manifest_and_modified_bundle_are_never_overwritten()
    {
        using var sandbox = new Sandbox();
        var paths = Paths(sandbox);
        Source(paths, "one");
        Directory.CreateDirectory(paths.UserAddins);
        string manifest = Path.Combine(paths.UserAddins, DeploymentCommand.ManifestName);
        File.WriteAllText(manifest, "unrelated");
        var deploy = new DeploymentCommand(paths, () => false);
        Assert.Throws<CommandFailure>(() => deploy.Execute(false, false, true));
        Assert.Equal("unrelated", File.ReadAllText(manifest));
        File.Delete(manifest);
        deploy.Execute(false, false, true);
        string saved = File.ReadAllText(manifest);
        File.WriteAllText(manifest, "modified");
        Assert.Throws<CommandFailure>(() => deploy.Execute(true, false, true));
        Assert.Equal("modified", File.ReadAllText(manifest));
        File.WriteAllText(manifest, saved);
        string bundleDll = Directory.GetFiles(Path.Combine(paths.ProductRoot, "addins"), "*.dll", SearchOption.AllDirectories)[0];
        File.AppendAllText(bundleDll, "modified");
        Assert.Throws<CommandFailure>(() => deploy.Execute(true, false, true));
        Assert.Equal(saved, File.ReadAllText(manifest));
    }

    [Fact]
    public void Failure_after_manifest_replace_is_detected_and_rolled_back()
    {
        using var sandbox = new Sandbox();
        var paths = Paths(sandbox);
        Source(paths, "one");
        var deploy = new DeploymentCommand(paths, () => false, (path, text) =>
        {
            PathGuard.AtomicWrite(path, text);
            if (path.EndsWith(".addin", StringComparison.Ordinal)) throw new IOException("failure_after_replace");
        });
        Assert.Equal("deployment_failed_previous_state_restored",
            Assert.Throws<CommandFailure>(() => deploy.Execute(false, false, true)).Code);
        Assert.False(File.Exists(Path.Combine(paths.UserAddins, DeploymentCommand.ManifestName)));
        Assert.False(File.Exists(Path.Combine(paths.ProductRoot, "deployment", "2025.json")));
    }

    [Fact]
    public async Task CLI_deployment_previews_route_without_applying_to_test_directories()
    {
        using var sandbox = new Sandbox();
        var paths = Paths(sandbox);
        Source(paths, "one");
        var deployment = new DeploymentCommand(paths, () => false);
        Assert.Equal(0, await Cli.RunAsync(["deploy"], new SessionStore(paths.ProductRoot), deployment: deployment,
            output: TextWriter.Null, error: TextWriter.Null, cancellation: TestContext.Current.CancellationToken));
        Assert.Equal(0, await Cli.RunAsync(["remove"], new SessionStore(paths.ProductRoot), deployment: deployment,
            output: TextWriter.Null, error: TextWriter.Null, cancellation: TestContext.Current.CancellationToken));
        Assert.False(Directory.Exists(paths.ProductRoot));
        Assert.False(Directory.Exists(paths.UserAddins));
    }

    [Fact]
    public void Duplicate_identity_and_all_users_shadow_manifest_are_refused()
    {
        using var sandbox = new Sandbox();
        var paths = Paths(sandbox);
        Source(paths, "one");
        Directory.CreateDirectory(paths.AllUsersAddins);
        string duplicate = Path.Combine(paths.AllUsersAddins, "duplicate.addin");
        File.WriteAllText(duplicate, $"<RevitAddIns><AddIn><AddInId>{DeploymentCommand.AddInId}</AddInId></AddIn></RevitAddIns>");
        var deploy = new DeploymentCommand(paths, () => false);
        Assert.Throws<CommandFailure>(() => deploy.Execute(false, false, true));
        File.Move(duplicate, Path.Combine(paths.AllUsersAddins, DeploymentCommand.ManifestName));
        Assert.Equal("conflicting_manifest",
            Assert.Throws<CommandFailure>(() => deploy.Execute(false, false, true)).Code);
    }

    [Fact]
    public void Traversal_and_junction_destinations_are_refused()
    {
        using var sandbox = new Sandbox();
        Assert.Throws<CommandFailure>(() => PathGuard.Inside(sandbox.Root, "..", "outside"));
        string target = sandbox.PathFor("unrelated target");
        string junction = sandbox.PathFor("junction");
        Directory.CreateDirectory(target);
        File.WriteAllText(Path.Combine(target, "keep.txt"), "unchanged");
        // A Windows junction in a GUID-named temporary sandbox; no privileged symlink setting is changed.
        var info = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cmd.exe"),
            $"/d /c mklink /J \"{junction}\" \"{target}\"")
        { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        using var process = Process.Start(info)!;
        process.WaitForExit();
        Assert.Equal(0, process.ExitCode);
        Assert.Throws<CommandFailure>(() => PathGuard.Inside(junction, "new.txt"));
        Assert.Equal("unchanged", File.ReadAllText(Path.Combine(target, "keep.txt")));
    }

    [Fact]
    public async Task CLI_dry_run_invalid_model_arguments_and_process_only_exit_are_verified_without_Revit()
    {
        using var sandbox = new Sandbox();
        var store = new SessionStore(sandbox.PathFor("sessions root"));
        var fake = new FakeLauncher();
        var launch = new LaunchCommand(store, fake, _ => true);
        using var output = new StringWriter();
        using var error = new StringWriter();
        Assert.Equal(0, await Cli.RunAsync(["launch", "--dry-run"], store, launch, output: output, error: error, cancellation: TestContext.Current.CancellationToken));
        Assert.Equal(0, fake.Starts);
        Assert.False(Directory.Exists(store.Root));
        Assert.Equal(2, await Cli.RunAsync(["launch", "private-model.rvt"], store, launch, output: output, error: error, cancellation: TestContext.Current.CancellationToken));
        Assert.Equal(2, await Cli.RunAsync(["launch", "--model", "private-model.rvt"], store, launch, output: output, error: error, cancellation: TestContext.Current.CancellationToken));
        Assert.Equal(3, await Cli.RunAsync(["launch"], store, launch, output: output, error: error, cancellation: TestContext.Current.CancellationToken));
        Assert.Equal(1, fake.Starts);
        Assert.Empty(fake.Info!.ArgumentList);
        Assert.Equal("", fake.Info.Arguments);
        Assert.False(fake.Info.UseShellExecute);
        Assert.True(fake.Info.Environment.ContainsKey(SessionContract.NonceVariable));
        Assert.True(fake.Child.Disposed);
        Assert.DoesNotContain("private-model", error.ToString());
        Guid id = Guid.Parse(fake.Info.Environment[SessionContract.SessionVariable]!);
        var snapshot = DiagnosticLog.ReadSnapshot(store.FileFor(id, "launcher.ndjson"), store.Read(id), Producer.Launcher);
        Assert.Equal(fake.Child.StartReturned,
            Assert.Single(snapshot.Observations, x => x.Kind == ObservationKind.ProcessStartReturned).Clock);
    }

    [Fact]
    public async Task Ctrl_C_detaches_and_never_terminates_the_child()
    {
        using var sandbox = new Sandbox();
        var store = new SessionStore(sandbox.PathFor("product"));
        var fake = new FakeLauncher { Child = new FakeChild { Exited = false } };
        var launch = new LaunchCommand(store, fake, _ => true);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        int code = await launch.ExecuteAsync("Revit.exe", "unspecified", false,
            TextWriter.Null, TextWriter.Null, cancellation.Token);
        Assert.Equal(130, code);
        Assert.False(fake.Child.Exited);
        Assert.True(fake.Child.Disposed);
    }

    [Fact]
    public async Task CLI_reports_and_exports_synthetic_session_and_refuses_export_overwrite()
    {
        using var sandbox = new Sandbox();
        var store = new SessionStore(sandbox.PathFor("product"));
        var s = new Scenario();
        s.R(ObservationKind.DocumentOpening, 400);
        s.End();
        Directory.CreateDirectory(store.DirectoryFor(s.Session.SessionId));
        store.Write(s.Session);
        File.WriteAllLines(store.FileFor(s.Session.SessionId, "launcher.ndjson"),
            s.Launcher.Select(x => JsonSerializer.Serialize(x, DiagnosticJson.Compact)));
        File.WriteAllLines(store.FileFor(s.Session.SessionId, "revit.ndjson"),
            s.Revit.Select(x => JsonSerializer.Serialize(x, DiagnosticJson.Compact)));
        string id = s.Session.SessionId.ToString("D");
        Assert.Equal(0, await Cli.RunAsync(["report", id], store, output: TextWriter.Null, error: TextWriter.Null, cancellation: TestContext.Current.CancellationToken));
        Assert.True(File.Exists(store.FileFor(s.Session.SessionId, "report.json")));
        string export = sandbox.PathFor("export");
        Assert.Equal(0, await Cli.RunAsync(["export", id, "--out", export], store, output: TextWriter.Null, error: TextWriter.Null, cancellation: TestContext.Current.CancellationToken));
        Assert.DoesNotContain("Generated UTC:", File.ReadAllText(Path.Combine(export, "report.md")));
        Assert.Equal(1, await Cli.RunAsync(["export", id, "--out", export], store, output: TextWriter.Null, error: TextWriter.Null, cancellation: TestContext.Current.CancellationToken));
        Assert.Equal(2, await Cli.RunAsync(["report", "../outside"], store, output: TextWriter.Null, error: TextWriter.Null, cancellation: TestContext.Current.CancellationToken));
    }

    private sealed class FakeLauncher : IProcessLauncher
    {
        public int Starts { get; private set; }
        public ProcessStartInfo? Info { get; private set; }
        public FakeChild Child { get; init; } = new();
        public ILaunchedProcess Start(ProcessStartInfo info)
        { Starts++; Info = info; Child.StartReturned = ClockStamp.Capture(); return Child; }
    }
    private sealed class FakeChild : ILaunchedProcess
    {
        public ClockStamp StartReturned { get; set; } = ClockStamp.Capture();
        public ProcessIdentity Identity { get; } = new(Producer.Revit, 999999, DateTimeOffset.UnixEpoch);
        public bool Exited { get; init; } = true;
        public bool Disposed { get; private set; }
        public bool HasExited => Exited;
        public int ExitCode => 0;
        public Task WaitForExitAsync(CancellationToken token) =>
            Exited ? Task.CompletedTask : Task.Delay(Timeout.Infinite, token);
        public void Dispose() => Disposed = true;
    }
}
