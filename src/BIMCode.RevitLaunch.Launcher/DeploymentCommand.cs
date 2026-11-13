using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

namespace BIMCode.RevitLaunch.Launcher;

public sealed record DeploymentPaths(string ProductRoot, string UserAddins, string AllUsersAddins, string Source);
public sealed record BundleRecord(string Id, Dictionary<string, string> Files, string ManifestHash);
public sealed record DeploymentReceipt(int SchemaVersion, string ProductId, bool Active,
    BundleRecord Current, BundleRecord? Previous);

public sealed class DeploymentCommand
{
    public const string AddInId = "4F76F8F2-E6D3-4D30-9F8B-1F47262FD40C";
    public const string ManifestName = "BIMCode.RevitLaunch.addin";
    public static readonly string[] BundleFiles =
    [
        "BIMCode.RevitLaunch.Revit2025.dll",
        "BIMCode.RevitLaunch.Core.dll",
        "BIMCode.RevitLaunch.Revit2025.deps.json"
    ];
    private readonly DeploymentPaths paths;
    private readonly Func<bool> running;
    private readonly Action<string, string> atomicWrite;

    public DeploymentCommand(DeploymentPaths? paths = null, Func<bool>? running = null,
        Action<string, string>? atomicWrite = null)
    {
        this.paths = paths ?? Defaults();
        this.running = running ?? IsRevit2025Running;
        this.atomicWrite = atomicWrite ?? PathGuard.AtomicWrite;
    }

    private static DeploymentPaths Defaults()
    {
        string? repository = AppContext.BaseDirectory;
        while (repository is not null && !File.Exists(Path.Combine(repository, "BIMCode.RevitLaunch.sln")))
            repository = Path.GetDirectoryName(repository.TrimEnd(Path.DirectorySeparatorChar));
        return new(new SessionStore().Root,
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Autodesk", "Revit", "Addins", "2025"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Autodesk", "Revit", "Addins", "2025"),
            repository is null ? Path.Combine(AppContext.BaseDirectory, "missing-release-bundle") :
                Path.Combine(repository, "src", "BIMCode.RevitLaunch.Revit2025", "bin", "Release", "net8.0-windows"));
    }

    private string ReceiptPath => PathGuard.Inside(paths.ProductRoot, "deployment", "2025.json");
    private string ManifestPath => PathGuard.Inside(paths.UserAddins, ManifestName);
    private string BundlePath(string id)
    {
        if (id.Length != 64 || !id.All(Uri.IsHexDigit)) throw new CommandFailure("invalid_bundle_id");
        return PathGuard.Inside(paths.ProductRoot, "addins", "2025", id);
    }
    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));
    private static string HashText(string text) => Hash(Encoding.UTF8.GetBytes(text));
    private static string HashFile(string path)
    {
        PathGuard.NoReparse(path);
        using var file = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(file));
    }

    private string Manifest(BundleRecord bundle)
        => new XDocument(new XElement("RevitAddIns", new XElement("AddIn", new XAttribute("Type", "Application"),
            new XElement("Name", "BIMCode Revit Launch"),
            new XElement("Assembly", PathGuard.Inside(BundlePath(bundle.Id), BundleFiles[0])),
            new XElement("AddInId", AddInId),
            new XElement("FullClassName", "BIMCode.RevitLaunch.Revit2025.Application"),
            new XElement("VendorId", "BIMCode.RevitLaunch")))).ToString().Replace("\r\n", "\n") + "\n";

    private static XDocument ReadManifest(string path)
    {
        PathGuard.NoReparse(path);
        using var reader = XmlReader.Create(path, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 1024 * 1024
        });
        return XDocument.Load(reader);
    }

    private DeploymentReceipt? ReadReceipt()
    {
        if (!File.Exists(ReceiptPath)) return null;
        if (new FileInfo(ReceiptPath).Length > 65536) throw new CommandFailure("invalid_deployment_receipt");
        var receipt = JsonSerializer.Deserialize<DeploymentReceipt>(File.ReadAllText(ReceiptPath),
            Core.DiagnosticJson.Options);
        if (receipt is null || receipt.SchemaVersion != 1 || receipt.ProductId != AddInId ||
            receipt.Current is null) throw new CommandFailure("invalid_deployment_receipt");
        ValidateBundleRecord(receipt.Current);
        if (receipt.Previous is not null) ValidateBundleRecord(receipt.Previous);
        return receipt;
    }

    private void ValidateBundleRecord(BundleRecord bundle)
    {
        _ = BundlePath(bundle.Id);
        if (bundle.Files is null || !BundleFiles.Order().SequenceEqual(bundle.Files.Keys.Order()) ||
            bundle.Files.Values.Any(x => x.Length != 64 || !x.All(Uri.IsHexDigit)) ||
            bundle.ManifestHash != HashText(Manifest(bundle)))
            throw new CommandFailure("invalid_deployment_receipt");
        string calculated = HashText(string.Join("\n", BundleFiles.Order().Select(x => x + ":" + bundle.Files[x])));
        if (calculated != bundle.Id) throw new CommandFailure("invalid_bundle_id");
    }

    private void VerifyBundle(BundleRecord bundle)
    {
        ValidateBundleRecord(bundle);
        string directory = BundlePath(bundle.Id);
        if (!Directory.Exists(directory)) throw new CommandFailure("owned_bundle_missing");
        if (!Directory.GetFiles(directory).Select(Path.GetFileName).Order().SequenceEqual(BundleFiles.Order()) ||
            Directory.GetDirectories(directory).Length != 0) throw new CommandFailure("owned_bundle_modified");
        foreach (var name in BundleFiles)
            if (HashFile(PathGuard.Inside(directory, name)) != bundle.Files[name])
                throw new CommandFailure("owned_bundle_modified");
    }

    private void InspectOwnership(DeploymentReceipt? receipt)
    {
        if (File.Exists(ManifestPath))
        {
            if (receipt is null || !receipt.Active || HashFile(ManifestPath) != receipt.Current.ManifestHash)
                throw new CommandFailure("manifest_ownership_unverified");
        }
        else if (receipt?.Active == true) throw new CommandFailure("owned_manifest_missing");
        if (receipt is not null)
        {
            VerifyBundle(receipt.Current);
            if (receipt.Previous is not null) VerifyBundle(receipt.Previous);
        }
        foreach (string directory in new[] { paths.UserAddins, paths.AllUsersAddins })
        {
            PathGuard.NoReparse(directory);
            if (!Directory.Exists(directory)) continue;
            foreach (string file in Directory.GetFiles(directory, "*.addin", SearchOption.TopDirectoryOnly))
            {
                if (Path.GetFullPath(file).Equals(ManifestPath, StringComparison.OrdinalIgnoreCase)) continue;
                if (Path.GetFileName(file).Equals(ManifestName, StringComparison.OrdinalIgnoreCase))
                    throw new CommandFailure("conflicting_manifest");
                var document = ReadManifest(file);
                bool conflict = document.Descendants().Any(x =>
                    x.Name.LocalName == "AddInId" && x.Value.Trim().Equals(AddInId, StringComparison.OrdinalIgnoreCase) ||
                    x.Name.LocalName == "FullClassName" && x.Value.Trim() == "BIMCode.RevitLaunch.Revit2025.Application" ||
                    x.Name.LocalName == "Assembly" && Path.GetFileName(x.Value.Trim()).Equals(BundleFiles[0], StringComparison.OrdinalIgnoreCase));
                if (conflict) throw new CommandFailure("duplicate_product_registration");
            }
        }
    }

    private BundleRecord InspectSource()
    {
        var hashes = BundleFiles.ToDictionary(x => x, x => HashFile(PathGuard.Inside(paths.Source, x)));
        var bundle = new BundleRecord(HashText(string.Join("\n", BundleFiles.Order().Select(x => x + ":" + hashes[x]))), hashes, "");
        return bundle with { ManifestHash = HashText(Manifest(bundle)) };
    }

    private void Stage(BundleRecord bundle)
    {
        string directory = BundlePath(bundle.Id);
        if (Directory.Exists(directory)) { VerifyBundle(bundle); return; }
        Directory.CreateDirectory(directory);
        foreach (var name in BundleFiles)
        {
            string source = PathGuard.Inside(paths.Source, name);
            string target = PathGuard.Inside(directory, name);
            File.Copy(source, target, false);
            if (HashFile(target) != bundle.Files[name]) throw new CommandFailure("source_changed_during_copy");
        }
        VerifyBundle(bundle);
    }

    private void GuardRunning()
    {
        if (running()) throw new CommandFailure("revit_running_or_version_uninspectable");
    }

    public string Execute(bool remove, bool rollback, bool apply)
    {
        if (remove && rollback) throw new ArgumentException("invalid_deployment_options");
        GuardRunning();
        var receipt = ReadReceipt();
        InspectOwnership(receipt);
        BundleRecord? target = remove ? null : rollback
            ? receipt is null ? throw new CommandFailure("no_rollback_available") :
                receipt.Active ? receipt.Previous ?? throw new CommandFailure("no_rollback_available") : receipt.Current
            : InspectSource();
        if (target is not null && rollback) VerifyBundle(target);
        if (!apply)
            return $"Preview only: {(remove ? "deactivate owned per-user registration" : rollback ? "restore previous owned registration" : "deploy verified Release bundle")}. No files changed.";
        if (remove && receipt is null) return "No product registration to remove.";

        Directory.CreateDirectory(Path.GetDirectoryName(ReceiptPath)!);
        string lockPath = PathGuard.Inside(paths.ProductRoot, "deployment", "2025.lock");
        using var deploymentLock = new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        var current = ReadReceipt();
        if (JsonSerializer.Serialize(current) != JsonSerializer.Serialize(receipt))
            throw new CommandFailure("deployment_changed_retry");
        InspectOwnership(current);
        GuardRunning();
        if (remove && current?.Active == false) return "Product registration is already inactive.";
        if (target is not null && !rollback) Stage(target);
        if (target is not null) VerifyBundle(target);
        GuardRunning();
        InspectOwnership(current);
        var next = remove
            ? current! with { Active = false }
            : new DeploymentReceipt(1, AddInId, true, target!, current?.Current);
        if (!remove && current?.Active == true && current.Current.Id == target!.Id)
            return "The same verified product bundle is already registered.";
        Commit(next, remove ? null : Manifest(target!));
        return remove ? "Product registration deactivated; recoverable bundle and reports retained." :
            "Product registration updated; previous owned deployment retained for rollback.";
    }

    private void Commit(DeploymentReceipt next, string? nextManifest)
    {
        string? oldManifest = File.Exists(ManifestPath) ? File.ReadAllText(ManifestPath) : null;
        string? oldReceipt = File.Exists(ReceiptPath) ? File.ReadAllText(ReceiptPath) : null;
        string nextReceipt = JsonSerializer.Serialize(next, Core.DiagnosticJson.Options) + "\n";
        string backup = PathGuard.Inside(paths.ProductRoot, "deployment", "backup-" + Guid.NewGuid().ToString("N") + ".json");
        PathGuard.AtomicWrite(backup, JsonSerializer.Serialize(new { manifest = oldManifest, receipt = oldReceipt },
            Core.DiagnosticJson.Options));
        Directory.CreateDirectory(paths.UserAddins);
        try
        {
            GuardRunning();
            if (nextManifest is null) File.Delete(ManifestPath);
            else atomicWrite(ManifestPath, nextManifest);
            atomicWrite(ReceiptPath, nextReceipt);
        }
        catch (Exception)
        {
            try
            {
                GuardRunning();
                string? currentManifest = File.Exists(ManifestPath) ? File.ReadAllText(ManifestPath) : null;
                if (currentManifest != oldManifest)
                {
                    if (currentManifest != nextManifest)
                        throw new CommandFailure("deployment_rollback_unconfirmed");
                    if (oldManifest is null) File.Delete(ManifestPath);
                    else PathGuard.AtomicWrite(ManifestPath, oldManifest);
                }
                string? currentReceipt = File.Exists(ReceiptPath) ? File.ReadAllText(ReceiptPath) : null;
                if (currentReceipt != oldReceipt)
                {
                    if (currentReceipt != nextReceipt) throw new CommandFailure("deployment_rollback_unconfirmed");
                    if (oldReceipt is null) File.Delete(ReceiptPath);
                    else PathGuard.AtomicWrite(ReceiptPath, oldReceipt);
                }
            }
            catch (Exception) { throw new CommandFailure("deployment_rollback_unconfirmed"); }
            throw new CommandFailure("deployment_failed_previous_state_restored");
        }
    }

    public static bool IsRevit2025Running()
    {
        foreach (var process in Process.GetProcessesByName("Revit"))
        {
            using (process)
            {
                try
                {
                    string? path = process.MainModule?.FileName;
                    if (path is null) return true;
                    int major = FileVersionInfo.GetVersionInfo(path).FileMajorPart;
                    if (major <= 0 || major == 25) return true;
                }
                catch (Exception) { return true; }
            }
        }
        return false;
    }
}
