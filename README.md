# BIMCode Revit Launch

BIMCode Revit Launch is a Windows CLI and lightweight Revit 2025 add-in for
measuring startup and project-opening delays. Reproducible measurements can
identify avoidable delays; optimization requires evidence of a bottleneck.
There is no promise of instant loading or a fixed speedup.

M0 foundation is preserved. M1 implements read-only observations, local reports,
sanitized exports, and reversible per-user deployment management. Automated
verification is recorded in [PROJECT_STATE.md](PROJECT_STATE.md).
**Windows/Revit host acceptance is pending.** No optimization, GUI, installer,
automated model opening, or broader model-health analysis is implemented.

## Architecture

- **Core** (`net8.0`): plain-data contracts, correlation, bounded logging,
  conservative duration calculations, and JSON/Markdown reports; no Revit API.
- **Launcher** (`net8.0-windows`, x64): one child Revit process per session,
  monitoring, local storage, reports, exports, and guarded deployment commands.
- **Revit2025** (`net8.0-windows`, x64): short API-context event callbacks and
  document lifetime tracking. Background writing receives copied values only.
- **Tests** (`net8.0-windows`): standalone xUnit executable, referencing Core
  and Launcher only. Test-only `xunit.v3` is pinned to `4.0.2`.

The add-in observes manual opening through Revit's supported UI. Cloud and
workshared projects require supported workflows and separate host coverage.
Idling is a readiness proxy, never proof that rendering, links, or other
add-ins have completed.

## Build and automated checks

Use Git Bash from this repository. Prerequisites: Windows x64, a compatible
.NET 8 SDK and Windows Desktop reference pack, and the real Revit 2025 API
assemblies. On the original qualified host, the existing private SDK was verified as **8.0.425**, with reference
packs **8.0.31**; the local Autodesk assemblies are **25.4.40.0**.
When first recorded, standard dotnet installations on that host contained runtimes but no SDK; it now also has an intentionally installed SDK 10.0.403, which the documented builds do not use. Other hosts differ; see PROJECT_STATE.md.

```bash
export DOTNET="$(cygpath -u "$LOCALAPPDATA")/BIMCode/dotnet/dotnet.exe"
bash scripts/check-prerequisites.sh all
bash scripts/build.sh all Release
bash scripts/test.sh
bash scripts/verify-cli.sh
bash -n scripts/*.sh
```

`DOTNET` is a quoted executable override, not a command with extra arguments.
It defaults to `dotnet` and does not change permanent PATH. Unchanged
`global.json` selects stable .NET 8 with `latestFeature` roll-forward. With the
explicit private `DOTNET` executable on the original qualified host, this
selects 8.0.425; other hosts may select a different 8.0 feature band or none
(see PROJECT_STATE.md). No SDK installation or upgrade is necessary.

The default API directory is `C:/Program Files/Autodesk/Revit 2025`.
Set `REVIT_2025_DIR` for another local installation; direct MSBuild accepts
`-p:RevitApiDir=...`. Autodesk references remain local with `Private=false`.
The add-in retains the Windows Desktop framework because the actual Autodesk
assemblies require it; Core and CLI do not enable WPF or WinForms.
Build scope can also be `core` or `launcher`; configuration defaults to Debug.
The commands above verify Release. Normal dependency restore is allowed.

Automated checks never launch Revit. Deployment mutation tests operate only in
temporary directories, using injected process adapters. No Revit API stubs are
used. Do not confuse these checks with host acceptance.

## CLI

Define the built executable path once in Git Bash:

```bash
cli='src/BIMCode.RevitLaunch.Launcher/bin/Release/net8.0-windows/BIMCode.RevitLaunch.Launcher.dll'
"$DOTNET" "$cli" --help
"$DOTNET" "$cli" launch --dry-run
```

| Command | Behavior |
| --- | --- |
| No arguments, `--help`, `-h` | Product status and supported usage |
| `launch [--revit-path PATH] [--condition first-run\|subsequent-run\|unspecified] [--dry-run]` | Launch one Revit 2025 process with no model argument; dry-run validates executable metadata without launching or creating a session |
| `report SESSION_ID` | Snapshot existing observations; write `report.json` and `report.md`, including provisional/incomplete status |
| `export SESSION_ID --out DIRECTORY` | Write sanitized reports; refuse existing output files; never copy raw logs |
| `deploy [--rollback] [--apply]` | Preview deployment/rollback; mutation requires `--apply` |
| `remove [--apply]` | Preview/deactivate verified product registration; retain bundles and reports |

Unsupported commands, duplicate options, and model arguments are rejected.
Exit codes: 0 completed command, 1 operational failure, 2 invalid arguments,
3 monitored session ended with incomplete evidence, 130 monitoring detached.
Ctrl+C does not terminate Revit. Once started, diagnostic failures leave Revit
running. Each child gets its own session environment; existing instances are
never attached by name or window title.

## Local data and privacy

Sessions live under
`%LOCALAPPDATA%/BIMCode/RevitLaunch/sessions/<session-guid>/`.
Separate `launcher.ndjson` and `revit.ndjson` streams avoid shared appends;
`session.json` contains local correlation metadata. Derived reports identify
input sequence boundaries and generation time.

No project titles, usernames, raw model paths, exception messages, or stack
traces are persisted. Paths are HMAC-tokenized by the writer using an in-memory,
session-specific key. Oversized identities become unavailable with an explicit
reason; prefixes are never hashed or matched. Exports use a field allowlist,
omitting tokens, PIDs, creation times, UTC timestamps, and storage locations.
There is no upload or automatic deletion.

## Later deployment and first host test

These commands are prepared for a **separately authorized host task** and were
not applied during implementation. Close Revit before deployment. From Git Bash
in this repository:

```bash
export DOTNET="$(cygpath -u "$LOCALAPPDATA")/BIMCode/dotnet/dotnet.exe"
bash scripts/deploy-addin.sh
bash scripts/deploy-addin.sh --apply
cli='src/BIMCode.RevitLaunch.Launcher/bin/Release/net8.0-windows/BIMCode.RevitLaunch.Launcher.dll'
"$DOTNET" "$cli" launch --condition first-run
```

For the first run, observe startup without opening a model, then close Revit
normally. The launcher prints the session ID and report path. Later:

```bash
session_id='REPLACE_WITH_PRINTED_SESSION_GUID'
"$DOTNET" "$cli" report "$session_id"
"$DOTNET" "$cli" export "$session_id" --out './artifacts/host-export-001'
```

Use a new export directory each time. Follow
[the host procedure](docs/M1_HOST_ACCEPTANCE.md) for disposable models and the
A/B/C overhead comparison. Removal/rollback are also preview-first:

```bash
bash scripts/remove-addin.sh
bash scripts/remove-addin.sh --apply
bash scripts/deploy-addin.sh --rollback
bash scripts/deploy-addin.sh --rollback --apply
```

Only the verified product registration may be changed. Immutable bundles,
ownership receipts, prior registration, and reports are retained.
Unknown/modified registrations, duplicate IDs, reparse escapes, or running
Revit 2025 (including an uninspectable Revit process) refuse mutation.

## Roadmap

M0: documentation/build scaffold, complete.
M1: read-only startup/opening measurements and reports, implemented; host
acceptance pending.
M2: controlled comparisons and bottleneck analysis, not implemented.
M3: explicitly selected, evidence-supported optimizations, not implemented.
M4: graphical launcher, installer/uninstall packaging and release validation,
not implemented.

See [architecture](docs/ARCHITECTURE.md),
[measurement contracts](docs/M1_MEASUREMENTS.md),
[milestones](docs/MILESTONES.md), and [test policy](tests/README.md).
Engineering rules are in [AGENTS.md](AGENTS.md).
