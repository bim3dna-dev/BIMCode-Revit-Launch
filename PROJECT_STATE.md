# Project state

Last updated: 2026-11-10 (Europe/Sarajevo), focused R2 closed-process baseline finalized (no host run).

## Product objective

Build an installable Windows launcher and lightweight Revit add-in to measure
and reduce avoidable startup/model-opening delays. Diagnose and measure
reproducibly before optimizing. No instant-loading or fixed-speedup promise.

## Current milestone and status

**M1 implemented and automatically verified; Windows/Revit host acceptance
pending.**

M0 foundation/build validation remains complete. M1 source and automated
verification are complete. Four owner-supplied real-host sessions now provide
bounded evidence for startup/shutdown, one unpaired cancellation, local project
close/reopen and monitoring detachment. The subsequent registered-but-dormant
manual check B01 **passed for its bounded functional scope**, with affirmative
journal loading evidence and unchanged diagnostic storage/registration/bundle.
The disposable-fixture N01 check now **passes within bounded non-mutation
scope**, supported by unchanged file bytes/metadata, recorded lifecycle and
IsModified samples, source review and owner-reported UI observations.
R2 now supplies actual shell exits 130/0, simultaneous native process/session
bindings, independent monitored B completion and final A observer shutdown after
the owner normally closed its identified Home window. It remains **partial/pending**:
B's model opening is verified; no model opening was demonstrated in A. The
complete two-model workflow and reliable paired post-detach UI evidence remain
unresolved. A's launcher-observed Revit exit/code remains unknown after detachment.
The separate R2S1a/R2S1b run now verifies both assigned model openings/idle,
concurrent native/window/session bindings, actual shell exits 130/0 and final
shutdowns. Both original processes have exited. It remains partial/pending:
the owner confirms no concrete non-editing UI action was performed, and B's
model closed before A's, so the required B response after A closure was not
demonstrated. These supplemental findings do not rewrite the original R2 run.
A fresh R2S2a/R2S2b packet now prepares only the missing concrete responses
and A-first closure order. Its scripts, offline checks and closed-process
baseline are complete. Readiness was finalized after the owner closed the
existing instance; no Revit or product monitor was present. No launch was
performed; R2S2 is ready but unperformed, and R2 and overall M1 remain pending.
**Overall host acceptance remains pending**; broader non-mutation coverage,
total instrumentation overhead, remaining host cases and full deployment/removal
acceptance are not established.
M2 comparisons/bottleneck analysis, M3 optimizations, and M4 GUI/installer/full
uninstall packaging are **not implemented**.

The owner authorized M1 implementation with pseudonymous data, monitor-until-exit
behavior, Ctrl+C detachment, and unknown durations for unreliable matches.
The additional identity rule is implemented: oversized identities are
unavailable with an explicit reason, never truncated/hash-matched by prefix.
The prepared host procedure separates unregistered, registered/dormant and
registered/collecting conditions. No material product decision remains open.

## Repository identity and preservation

- Workspace identity: BIMCode Revit Launch, local working copy.
- Remote rechecked: https://github.com/bim3dna-dev/BIMCode-Revit-Launch.git.
- Branch remains main; HEAD remains a5b26ca (first commit).
- At M0 inception only README.md was tracked. At M1 start the completed M0
  scaffold and its later SDK-discovery/build-helper corrections were existing
  uncommitted work. That foundation is preserved and extended, not reset.
- global.json, Directory.Build.props, all three production project files,
  .editorconfig and .gitattributes remain byte-identical to the earlier
  foundation snapshot. Existing DOTNET/Release build-helper support is retained.
  The earlier hash snapshot predates the authorized M0 DOTNET helper changes;
  those old helper hashes are not a valid M1 baseline.
- The solution gains one test project. .gitignore retains M0 rules and adds
  standard M1 session/observation/report names to protect local diagnostic data.
- No staging, commit or push occurred. Generated output remains ignored.

## What actually exists

| Area | Implemented |
| --- | --- |
| Core, net8.0 | ProductInfo, schema-1 plain-data contracts, exact correlation/registration waiting, QPC interval rules, conservative session reduction, bounded DiagnosticLog, JSON/Markdown serialization and allowlisted export |
| Launcher, net8.0-windows x64 | Strict CLI parsing, process adapter, launch/dry-run, monitor/detach, atomic session metadata, report/export, contained storage, guarded preview/apply/rollback/removal commands |
| Revit2025, net8.0-windows x64 | Dormant uncorrelated startup; bounded provisional capture and worker correlation; short lifecycle/opening/closing/default-idle callbacks; API-thread document identity map; bounded shutdown |
| Tests, net8.0-windows | Standalone xUnit executable referencing Core and Launcher only; test-only xunit.v3 pinned to 4.0.2; no Revit API stubs |
| Scripts | Existing prerequisite/build helpers plus test.sh, verify-cli.sh, deploy-addin.sh and remove-addin.sh |
| Documentation | README, engineering rules, architecture, milestones, test policy, M1_MEASUREMENTS.md and M1_HOST_ACCEPTANCE.md |

Actual commands: no-argument status, --help/-h, launch, report, export, deploy
and remove. Launch never accepts a model argument. Deployment defaults to
preview. During implementation, apply commands were exercised only against
temporary test directories. The subsequent evidence review found an existing
active product registration whose manifest and bundle hashes match its receipt.
No deployment/removal was executed in these reviews; full lifecycle acceptance
is not inferred from registration presence, the four sessions or B01.

Session storage:
%LOCALAPPDATA%/BIMCode/RevitLaunch/sessions/<session-guid>/.
session.json is launcher-owned. launcher.ndjson and revit.ndjson have separate
writers. report.json and report.md are derived snapshots outside Revit.
The child environment supplies session ID/nonce; metadata binds PID and
OS-reported creation time. No attachment to existing instances.

Observation defaults: queue 1,024; identity 4,096 characters; 256 tracked
document/idle entries; 64 MiB per stream; flush attempt every second; health
every five seconds; correlation registration ten seconds; shutdown drain at
most 250 ms. Evidence deadlines: startup 15 minutes, opening 60 minutes,
qualifying idle 120 seconds. Deadlines never cancel Revit activity.

No model paths/titles, usernames, exception messages or stack traces are
persisted in diagnostic streams. Writer-only HMAC keys remain in memory.
Exports omit identity/correlation tokens, PIDs, creation times, absolute UTC
timestamps and internal storage paths. No upload or automatic deletion.

## Architecture and retained decisions

Core has no Autodesk or Windows integration dependency. Launcher and add-in
reference Core, not each other. Revit objects stay on the API thread; workers
receive copied data. No services, databases, network calls or automated model
opening are implemented.

The initial host remains Revit 2025 / Windows x64 / .NET 8.
Local Autodesk references retain Private=false. RevitApiDir is the MSBuild
override; REVIT_2025_DIR is the Bash/default-executable counterpart.
Only the add-in retains Microsoft.WindowsDesktop.App, required by actual
Autodesk assembly dependencies. Core/CLI do not enable WPF or WinForms.

global.json remains 8.0.100 with latestFeature roll-forward and no preview SDK.
The explicit private DOTNET executable selects installed SDK 8.0.425.
No installation, upgrade, permanent PATH change or other-project modification
was necessary. The CLI and build helpers correctly handle paths with spaces.

Measurements are event intervals and proxies. Opening matching requires
unique compatible token identity, valid order and gap-free evidence; there is
no single-pending/FIFO/LIFO fallback. Failures/cancellations without reliable
identity stay unpaired. API outcome and evidence quality remain separate.
Missing durations are null with categorical reasons, never fabricated zero.

## Development prerequisites and discovery history

Release build/reference resolution previously verified during implementation
(not rerun for this documentation-only review):

| Prerequisite | Actual result |
| --- | --- |
| Explicit executable | %LOCALAPPDATA%/BIMCode/dotnet/dotnet.exe |
| Selected SDK | 8.0.425 under unchanged global.json |
| Runtime used by tests | .NET 8.0.31, x64 |
| Core / Desktop reference packs | Microsoft.NETCore.App.Ref and Microsoft.WindowsDesktop.App.Ref 8.0.31 in the private SDK; both resolved by MSBuild |
| Local Autodesk references | Standard Revit 2025 installation under PROGRAMFILES; RevitAPI.dll and RevitAPIUI.dll resolve as 25.4.40.0, CopyLocal=false |
| Test dependency | xunit.v3 4.0.2 restored normally; no template/SDK installation |

Earlier M0 verification found Git Bash 5.2.37 and Git 2.52.0.windows.1.
The standard x64 and x86 dotnet locations had runtimes but no SDK/reference
packs; %USERPROFILE%/.dotnet/dotnet.exe was absent. An initial PATH-host build
failure therefore did not establish machine-wide SDK absence. The existing
private SDK resolved the blocker. Those broad discovery checks were completed
in M0; M1 reused and reverified the explicit private toolchain and real local
references instead of searching the drive or installing software.

## Automated validation performed during implementation

The following results are retained historical implementation evidence. No
build, test executable or CLI command was rerun in this documentation task;
runtime source and configuration were unchanged.

All user-facing terminal commands ran through Git Bash, explicitly selecting
the private SDK. Temporary build-session environment suppressed telemetry,
workload-update notices and first-run certificate generation; no permanent
environment changes were made.

```bash
export DOTNET="$(cygpath -u "$LOCALAPPDATA")/BIMCode/dotnet/dotnet.exe"
bash scripts/build.sh all Release
bash scripts/test.sh
bash scripts/verify-cli.sh
bash -n scripts/*.sh
git diff --check
```

| Check | Actual result |
| --- | --- |
| Full solution Release | All three production projects and the test executable built against real Revit 2025 assemblies; 0 warnings, 0 errors, exit 0 |
| Standalone test executable | **39 passed; 0 failed, 0 errors, 0 skipped, 0 not run**, exit 0 |
| CLI smoke script | No arguments, --help, -h and launch --dry-run returned 0; unsupported/model/session/export/deploy arguments returned 2; exit 0 |
| Synthetic report/export command routes | Passed through actual CLI router using temporary sessions; output created, overwrite refused, sanitized Markdown excludes UTC |
| Temporary deployment tests | Preview has no file writes; ownership/conflicts/duplicate IDs, running guard/recheck, traversal/junction rejection, bundle integrity, deploy/update/rollback/removal and injected atomic failures passed |
| Oversized-identity regression | Two different oversized paths sharing a prefix produced no token/match; outcome survived; durations stayed null |
| Correlation and measurements | Session/nonce/PID/creation-time/version mismatches, concurrent sessions and registration race; clock frequency/order/precision/UTC behavior; successive/interleaved/ambiguous/missing opens, classifications, linked/idle/close/reopen/deadline cases passed |
| Logging/recovery/privacy | Saturation, simulated disk full, authorization rejection, bounded drain, stream cap, truncation/schema/identity validation, missing end/stale health, round-trip and export privacy checks passed |
| MSBuild ResolveReferences | Local API 25.4.40.0 identities, CopyLocal=false; private reference packs 8.0.31; add-in copy-local list contains only Core.dll |
| Release output inspection | No Autodesk assemblies in production or test outputs |
| Bash syntax, diff, source formatting | All scripts passed bash -n; git diff --check and tracked/untracked UTF-8/LF/whitespace inspection passed |
| Preservation/ignore checks | Retained production framework/reference/SDK settings; ignored bin/obj/artifacts; no staged changes or committed binary/model/observation files |
| Observer source inspection | No observer transactions, save/model-opening APIs, collectors, task dialogs or accelerated-idle calls found; bounded static evidence only |

Normal test dependency restore succeeded. No missing dependency, network or
restore blocker remains. An intermediate xUnit analyzer warning was corrected;
the final Release build is warning-free. A preservation-check attempt used
pre-SDK-correction helper hashes; the check was corrected to respect the
existing authorized M0 helper update without reverting any helper work.

Deployment fixtures and process simulations are synthetic; no actual Revit
instance was started by these checks. The only process-starting deployment
fixture creates a temporary Windows junction using the system shell, inside
a temporary sandbox. No per-user product deployment/removal was applied in
that automated verification task.

## Actual local host evidence reviewed

Four owner-listed sessions were inspected read-only on 2026-11-03. H1-H4 use
the owner's supplied order; Project P and D1/D2 are local aliases. Raw session
IDs, correlation data, machine/model paths and raw files remain outside Git.
The detailed record, B01 result and retained manual procedures are in
[docs/M1_HOST_ACCEPTANCE.md](docs/M1_HOST_ACCEPTANCE.md).

| Alias | Verified evidence | Bounded result |
| --- | --- | --- |
| H1: owner-described user cancellation | Startup and one opening start; completion status cancelled but no usable completion identity. Clean observer shutdown and monitored Revit exit 0. Final sequences 65 / 57. | Incomplete/non-provisional as expected: two unmatched observations, null opening durations. No single-pending fallback. Exact cancellation mechanism is not established by the status alone. |
| H2: startup only | Startup/ready/initialization, application closing, observer shutdown, both end markers and monitored Revit exit 0. No opening events. Final sequences 20 / 18. | Complete/non-provisional for declared observations; no invented opening or pre-open duration. |
| H3: Project P open/close/reopen | Two successful opening matches with the same path token and distinct document lifetimes D1/D2; matching idle and successful close events. Both completions are local/non-cloud, non-workshared and non-linked projects. Final sequences 32 / 40. | Complete/non-provisional for these observations. Opening-event intervals 9,876.7114 and 2,738.9748 ms; idle remains a proxy. This is not a controlled speedup comparison. |
| H4: owner-described Ctrl+C detach | Launcher detach/end with no process-exit event; observer continues to closing/shutdown/end, with shutdown 34,101.932 ms after detach. Final sequences 20 / 25. | Expected incomplete/non-provisional report: missing_endpoint and monitor_detached. Observer end is present. Actual shell exit-code-130 transcript not supplied. |

Verification checked schema, session/process identities, unique event IDs,
contiguous stream/callback sequences, QPC frequencies/order, referenced
opening/idle/close relationships, footer count reconciliation, and report
sequence boundaries/duration arithmetic against the raw streams. All eight
streams end cleanly; footer health reports zero drops/snapshot errors and no
writer fault/stream-limit exhaustion. Existing reports cover their full input
streams; no report was regenerated. Raw files were kept in local session
storage and checked for unchanged bytes after review.

All sessions identify product 0.1.0, Revit target 2025 and loaded API assembly
25.4.40.0, with default limits/deadlines and compatible 10 MHz QPC clocks.
H1 declares unspecified condition; H2-H4 declare subsequent-run, not proven
warm runs. Actual Revit product build/Windows version, other-add-in inventory,
fixture source hashes and independent external timing are not established.

The callback histograms place each recorded p95 in the <=0.1 ms bucket;
these self-measurements do not establish total overhead acceptance. H3 has
six IsModified=false samples, but no before/after source-file hashes or
transaction/undo evidence. File non-mutation and performance gains are not
proven. The registration/receipt/bundle consistency check was read-only and
alone does not prove ordinary-launch loading. B01 below provides affirmative
loading evidence for its specific run.

## Registered-but-dormant check B01 — PASS within bounded functional scope

The owner performed the ordinary Revit launch after the prepared BEFORE capture
and reports reaching Home, waiting, interacting briefly, opening no model, and
closing normally. AFTER capture reused the original private baseline packet;
its integrity was verified, with no original evidence files overwritten.
The journal copy, exact excerpts, inventories, paths, hashes and timestamps
remain outside the repository. J-B1 is the local pseudonymous journal alias.

| Subcheck | Actual result |
| --- | --- |
| Diagnostic storage | PASS: same 4 directories / 20 files; no added, removed, hash-changed, identity-changed or metadata-changed entries; documented BEFORE/AFTER comparisons identical |
| Registration and referenced bundle | PASS: all 15 protected file hashes match; all 10 registration manifests, the ownership receipt, 3 product bundle files and Revit executable are unchanged; manifest inventory and bundle allowlist also unchanged |
| Run journal identification | PASS: one new text journal; new file identity and creation/startup after the BEFORE marker, finished recording before AFTER capture; creation and header startup agree within five seconds |
| Successful product loading | PASS: J-B1 line 1149 explicitly records API_SUCCESS starting BIMCode Revit Launch with the expected class and verified assembly path; line 1741 records the product AddInId/class with AddInLoadFailureMessage: NoError |
| Home/exit workflow | PASS for the owner-reported no-model workflow, supported by Journal Exit (line 2414), finished recording (line 2436) and no running Revit process at capture; OS exit code not independently retained |

The journal identifies Revit **2025.4.4**, build **20251111_1515(x64)**, for
B01 only. No product-attributed event-registration/API_ERROR entries were found;
other add-in warnings exist, so this is not an error-free-host claim. Current
source inspection retains the early missing-correlation return before observer
construction. Child environment and in-memory subscription state were not
inspected after exit; journal silence alone is not absolute subscription proof.

The bounded pass is supported by successful loading plus unchanged storage
and the reported workflow, not absence of files alone. It does not establish
model non-mutation, A/B/C total overhead acceptance or performance gains.
Overall M1 acceptance remains pending. See docs/M1_HOST_ACCEPTANCE.md for the
complete B01 evidence and limits.

## Disposable-fixture check N01 — PASS within bounded non-mutation scope

Reviewed on 2026-11-08 against the existing 2026-11-04 BEFORE packet. All 13
baseline evidence hashes verified; new AFTER evidence occupies a separate
private subfolder. The original packet was preserved. N01, S-N1 and J-N1 are
the fixture, session and journal aliases; raw paths, hashes and identifiers
remain outside Git. Only the designated disposable copy was read; the original
model was not accessed.

- Fixture SHA-256, size, last-write timestamp, creation time and file identity
  exactly match BEFORE. Prior qualification recorded local Revit 2025 format,
  no worksharing/central path/cloud flag and no conversion requirement.
- All 15 protected deployment files match; the 10-manifest registration
  inventory and three-file bundle allowlist are unchanged.
- Two sessions were added; the prior four sessions / 20 files are unchanged.
  S-N1 is the only added session with a model opening. The other contains
  startup/detachment and no opening; its earlier provisional report is retained
  separately. J-N1's startup time matches S-N1's process creation within 0.1
  seconds and its exact fixture path confirms the association.
- J-N1 records affirmative product loading from the verified bundle and
  NoError. Bound descriptor and all stream session/producer/PID/creation-time
  fields agree. Child environment/nonce exchange was not independently captured.
- One succeeded local, non-workshared, non-cloud, non-linked project opening
  matches uniquely and reaches a qualifying idle for the same lifetime.
  IsModified=false at opening, idle and closing; closure succeeds with matching
  lifetime and closing-event ID.
- Application closing, observer shutdown/footer and launcher-recorded Revit
  exit 0/footer are present. Final sequences are 47 / 50; all sequences and
  footer counts reconcile. Health reports zero drops/snapshot errors, no writer
  fault and no stream limit. The existing complete/non-provisional report's
  endpoints and duration arithmetic agree; no report was regenerated. A separate
  CLI shell exit-code transcript was not captured.
- Owner reports no edits, no Undo entries and no save prompt. Inspection of
  the four add-in source files found no model mutation/save/open or transaction
  operation. These observations are not an independent runtime transaction trace
  or continuous state monitor.

The journal identifies Revit 2025.4.4, build 20251111_1515(x64), with observed
API assembly 25.4.40.0 and product 0.1.0. Declared subsequent-run does not prove
warm caches. See docs/M1_HOST_ACCEPTANCE.md for event intervals, journal line
references and limits. The baseline-to-AFTER interval includes intervening
activity and was not continuously monitored. This pass covers the designated
fixture/run only; absolute non-mutation, total overhead and performance gains
are not established. Overall M1 host acceptance remains pending.

## Remaining limitations and next concrete action

The 2026-11-08 acceptance reconciliation reuses H1-H4, B01 and N01/S-N1.
The owner's "H5" reference meant B01; no identifier or evidence was duplicated.
The consolidated matrix and single ordered remaining runbook are in
[docs/M1_HOST_ACCEPTANCE.md](docs/M1_HOST_ACCEPTANCE.md#acceptance-reconciliation-2026-11-08).
Passed automated checks, startup/local open/reopen, dormant behavior and
bounded N01 non-mutation do not need standalone repetition without a relevant
change or failure.

Only the existing unresolved host requirements remain:

- R1: an already prepared, qualified linked fixture and distinct-document
  opening behavior; actual emitted events and active-document identity routing.
- R2: supplemental evidence now supports both assigned openings, simultaneous
  native/window/session separation, actual shell exits and shutdown. Concrete
  non-editing UI responses in each bound model window, and B remaining responsive
  with its model open after A closes, remain unperformed. Do not repeat supported
  opening checks as if their evidence were still missing.
- R3: isolated invalid-correlation and absent-registration cases, with normal
  host interaction and no persisted rejected observations.
- R4: an available distinct safe opening-failure route and actual closure
  before qualifying idle, without forcing undocumented outcomes.
- R5: contained observer-writer failure with continued normal Revit interaction
  and incomplete diagnostics. A verified safe live-host injector is absent;
  no production fault switch or storage-root override exists.
- R6: comparable external startup/opening A/B/C timing and guarded product-only
  registration removal/restoration. No qualified external recorder or completed
  timing series is recorded.

The runbook retains p95 strictly below 1 ms and no reproducible external
increase above max(100 ms, 2% of the reference interval). It defines common
external input/visible-UI boundaries for A unregistered, B registered/dormant
and C collecting; startup and opening remain separate. Target resolution is
verified 120 fps or better, with explicit boundary uncertainty. One first run
per condition is recorded separately, followed by six balanced matched sets
(exceeding the existing minimum five to balance order). Noise or resolution
that cannot distinguish the acceptance budget means inconclusive, not pass.
No caches/settings/other add-ins/models are changed.

Capability limits are explicit: the CLI cannot deterministically produce
failed opening callbacks or close-before-idle, and rejected correlation has no
durable worker-completion acknowledgement. Automatic tests support those
contracts but do not invent host observations. No new cloud/workshared,
artificial-collision or exhaustive-cancellation manual requirement was added;
coverage claims remain limited to supported workflows and exercised fixtures.

Source inspection also found that guarded remove/restore can restore the
starting active manifest/current bundle but changes receipt Previous/history.
No guarded exact receipt/history restoration command exists. The runbook
requires disclosing this difference and resolving any exact-metadata
restoration requirement before toggling registration; manual file replacement
is not an approved workaround. Full installer/uninstall remains M4.

Next action: preserve both ended R2 runs and use only the new focused R2S2
packet for the owner-run check. Closed-process readiness is now captured;
start the existing private Checks command first, then Terminal A only on its
prompt and Terminal B only after A's opening gate passes. Follow the
selection/A-native-exit/B-selection/last-B-exit gates; never restart an old
launcher. This task finalized the baseline only and launched no host.
R2 remains independent of R1.
Keep other capability-blocked rows unverified until safe methods are available.
Do not repeat B01 or replace N01's baseline.
Overall M1 host acceptance remains pending; no optimization, GUI, installer or
M2-M4 work is authorized here.

### R2 preparation — historical record (2026-11-08)

The owner explicitly authorized two new disposable copies of the designated
local source. After the owner closed the Revit process found during initial
checks, preparation verified no Revit or matching apphost/dotnet monitor was
running. Two differently named R2a/R2b files were created with exclusive writes
in one new local fixture subfolder. Source/old fixtures were preserved. Each
copy has the source's bytes, its own native file identity and a read-only
BasicFileInfo qualification of local Revit 2025, non-workshared and non-cloud.
No conversion or model opening was performed.

One private packet contains source/copy BEFORE SHA-256, size, timestamps and
file identities; active registration/receipt/bundle checks covering 15 protected
files and 10 manifests; six existing session directories / 30 files; journal
inventory; and complete resolved R2a/R2b Git Bash blocks. Both blocks use the
same exact packet, with no per-terminal mktemp or replacement placeholders.
They reserve separate non-overwriting exit files and capture immediate actual
CLI status; expected R2a=130 is not a fabricated result. A private helper is
prepared to capture native PID/creation-time/session bindings before/after
detach and verify B remains independently monitored. Its live-host behavior
is not accepted from static checks.

Raw paths, fixture metadata, fingerprints, binding-helper code and terminal
blocks remain outside Git. Repository updates are limited to this state and
R2 preparation instructions in the host acceptance record. H1-H4, B01 and
N01/S-N1 results are retained; R2 is prepared, not passed. No Revit launch,
deployment command, runtime change, other acceptance case, commit or push was
performed in this preparation task.

### R2 existing-run reconciliation — partial/pending (2026-11-09)

This is the historical initial live-process capture. The later final capture
below supersedes its then-current lifetime/report status, while preserving its
evidence and the initial closure-report contradiction.

The original shared private packet was reused, with one new AFTER subfolder
containing fresh copies of both sessions and existing reports, original exit
and binding captures, associated journals, native-process checks and comparisons.
The original 20-file packet integrity manifest passes. Exact identifiers, raw
paths, timestamps, hashes and owner wording remain outside Git.

The exit files record actual R2a=130 and R2b=0. Before/after-detach captures
bind two different sessions to distinct native Revit/launcher PID and exact
creation-time pairs. Both Revit processes survived detachment; A's monitor
ended while B's same monitor remained alive. Current native queries still find
A's exact original Revit process alive; B's recorded PID is absent, consistent
with its monitored exit 0. The reported closure of both instances is therefore
not established and is contradicted by A's observed lifetime.

B's corroborated journal records its assigned copy opening and normal exit.
Its complete report spans launcher/observer sequences 92/94, with successful
opening, matching active-document idle, three IsModified=false samples, matching
document closure, observer shutdown, durable ends and clean logging health.
A's captured observer prefix reaches 795 (including 792 health records) with
no document events/shutdown/end; its journal has no designated fixture opening
or exit. This exceeds the owner-described uploaded snapshot at 116. Its old
provisional report covers 65 (launcher 80); a different snapshot boundary is
not data-loss evidence. All captured stream identity/sequence/clock checks and
B's QPC duration/closure checks pass; A's ongoing health is not proof of UI
responsiveness or completed shutdown.

The owner reported good responsiveness/no Undo, then recalled opening R2a in
an existing Revit project and thought both windows were checked. That wording
cannot confidently assign opening or post-detach interaction to A's recorded
process. No wrong-process opening or runtime defect is asserted. Full two-model
isolation and UI acceptance remain pending despite the supported bindings.

Source and both copies retain their bytes, size, timestamps and native file
identities. All 15 protected files, 10-manifest inventory and bundle allowlist
match BEFORE; the six previous sessions / 30 files are unchanged. No report
refresh was performed while A remains alive; B already covers its closed
streams. No host action, process termination, runtime/deployment change or
new run was performed. H1-H4, B01 and N01/S-N1 remain accepted within their
existing bounds; overall M1 acceptance and external overhead gates stay pending.

R2 review validation passed: original packet and saved-copy integrity, unchanged
source/report files (with append-only continuation of A's live observer prefix),
journal prefix preservation, fixture/deployment fingerprints, stream/report
checks, documentation privacy/UTF-8/LF/whitespace, eight Bash blocks parsed with
bash -n only, and git diff --check. Comparison against 43 repository file hashes
found only PROJECT_STATE.md and docs/M1_HOST_ACCEPTANCE.md changed. No staged
changes were introduced. Build/runtime tests were not rerun for this evidence
and documentation task. These checks do not close the remaining R2 host gaps.

### R2a final capture — observer shutdown verified; two-model case pending

After read-only native/window identification, the owner reported normal closure
of the identified A Home window without opening a model. The recorded PID is
now absent (native OpenProcess error 87); earlier live checks had matched its
exact creation time. No current process is substituted for that original
identity, and no Revit exit code or launcher-observed exit time is inferred.

A fresh private final subfolder preserves all five session files and the old
provisional reports before refreshing A's reports only. Earlier 20-, 40- and
17-file integrity manifests pass. The existing report command returned 0;
the resulting report is expected **incomplete/non-provisional**, at launcher 80 /
observer 1163, with missing_endpoint and monitor_detached. It has no opening
measurements and retains a null pre-open gap. B's report and all raw session
files remain unchanged.

A records application_closing at sequence 1161, observer_shutdown at 1162 and
stream_end at 1163. Its footer reconciles five offered/accepted/persisted data
observations, zero drops/snapshot errors and no writer fault or limit exhaustion.
The associated journal preserves its earlier prefix and adds product-event
unsubscriptions and journal exit/finish, without model opening. Schema, exact
recorded session/process identity, contiguous stream/callback sequences, event
uniqueness, QPC/report intervals, shutdown ordering and final boundaries pass.
There is still no launcher process_exited observation or Revit exit code for A.

The final subcriterion matrix is in docs/M1_HOST_ACCEPTANCE.md. Concurrent native
bindings and observed stream isolation, actual A=130/B=0 shell exits, continued
post-detach activity and final observer shutdown are supported. B's assigned
model lifecycle is verified; A's model opening was not demonstrated. The later
owner-reported closure is attributable to the identified A Home window, while
the earlier broad responsiveness/no-Undo recollection does not establish the
original paired UI sequence. Neither native survival nor accessibility Ready
state is treated as a witnessed interaction test.

R2 remains partial/pending and overall M1 acceptance remains pending. Historical
H1-H4, B01 and N01/S-N1 results and all earlier private evidence are retained.
The assistant performed no new host run, model opening, runtime/deployment
change, commit or push; the owner closed the existing process normally.

Final-capture validation passed: all 84 earlier packet files preserved; only
A's two authorized report files changed in session storage; all raw files and
B's reports unchanged; all 18 source/copy/deployment fingerprints still match.
Only the two requested Markdown files changed among 43 repository files.
Documentation privacy/UTF-8/LF/whitespace, eight Bash blocks parsed without
execution, and git diff --check passed; no staged changes were introduced.
Build/runtime tests were not rerun for this evidence/documentation update.

### Supplemental R2 preparation — historical record (2026-11-09)

The following records preparation only. The executed run and remaining gaps
are reconciled in the 2026-11-10 section below.

The owner authorized one supplemental preparation for the remaining two-model
and attributable post-detach UI evidence. The two existing disposable copies
are reused only after matching their original SHA-256, size, timestamps and
native file identity. Their earlier read-only local/Revit-2025/non-workshared/
non-cloud qualification is retained by byte identity. No fixture was created,
overwritten, converted or opened; source and other fixtures are preserved.

One fresh shared private packet contains resolved Terminal A, Terminal B and
guided Checks scripts, new run IDs R2S1a/R2S1b, closed-host inventories and
fingerprints. The original R2 packet, its exit files/reports and accepted
subcriteria are preserved. Both terminal wrappers use exactly this new packet,
reserve separate exit files exclusively and capture immediate actual CLI status.
The owner closed an unrelated Revit instance found during initial checks;
subsequent read-only inventory found no Revit or product monitor running.

The private inspection helper binds each single newly created session to exact
native Revit/monitor PID plus creation time; it refuses ambiguous discovery or
process handoff. Before B can launch, its preflight rechecks A's matched opening,
qualifying idle, uniquely associated journal with the exact assigned fixture
path, and native model window. Both models must pass equivalent gates before
A detachment. The helper then verifies actual A=130, both original processes
alive and B still monitored, without activating windows or sending input.

Separate UI checkpoints sample only the identified model window's foreground
identity while the owner performs and describes a non-editing action. Uncertain
identity/response or unexpected edits/Undo/prompt evidence remains unverified.
A closure is captured before a separate B responsiveness observation; final
capture requires both closures, shutdown/health, actual shell statuses and
preservation checks. A's launcher-observed Revit exit/code stays unknown after
detachment. Checkpoint results never automatically grant overall acceptance.

All helpers are outside Git. A small dependency-free read-only report reader
uses the existing Core reducer on private snapshots, leaving source reports
untouched. It built with the existing private SDK 8.0.425 and retained SDK
selection, with zero warnings/errors and no Autodesk reference. Recorded-data
checks accepted the matched-opening/idle prefix and rejected the wrong assigned
fixture, an already closed model and A's no-opening evidence. Exact creation-time
checks were exercised on the helper's own process; no Revit run or API stub was
used. These preparation checks do not establish live checkpoint acceptance.

Original R2 remains partial, R2S1a/R2S1b remain unperformed/pending, and overall
M1 host acceptance remains pending. Product runtime, deployment and all earlier
evidence are unchanged; no commit or push occurred.

Supplemental readiness checks verified 23 source/copy/deployment/SDK/launcher
fingerprints, the active registration/bundle, no running Revit/product monitor,
all 117 original packet files and eight prior sessions / 40 files unchanged.
Both monitor scripts and the guided Checks script passed Bash syntax validation
without execution; private Python syntax and recorded-data/native-helper-process
checks passed. No launch reservation, host checkpoint or supplemental session
was created. Only this state and the acceptance document changed in the repository.

### R2S1a/R2S1b reconciliation — partial/pending (2026-11-10)

Both session descriptors still match their saved exact native creation-time
bindings. Current native queries find both recorded Revit PIDs and monitors
absent; previous before/after-detach captures establish their exact live
identities. No new process is substituted and no existing checkpoint can resume
these ended instances. A new private review subfolder preserves raw streams,
old reports, exit/binding/checkpoint records, journals and review results.

Both assigned disposable copies have a successful matched opening and qualifying
idle in separate session-local document lifetimes, corroborated by exact journal
paths and the respective native model-window title/PID/HWND. The both-open
capture shows both models/processes and monitors present; after detachment both
same Revit processes survived, A's monitor ended and B's remained live. The
completed exit files verify actual R2S1a=130 and R2S1b=0. B's earliest inventory
read contained only its monitoring preamble, but the preserved final capture and
current file contain 0, consistent with the owner's terminal transcript.

Final observer evidence includes matching document closure, application closing,
observer shutdown and stream_end in both sessions. Both observer footers reconcile
ten offered/accepted/persisted data observations, zero drops/snapshot errors and
no writer fault/limit exhaustion; three IsModified samples per session are false.
A retains no launcher process_exited event or Revit exit code. Its old provisional
146/136 report was preserved, then refreshed to incomplete/non-provisional at
146/280 with missing_endpoint and monitor_detached; the report command returned
0, separate from its original shell exit 130. B's existing complete 225/227 report
already spans its final streams and monitored Revit exit 0; it was preserved
without regeneration. All raw files and other session reports are unchanged.

Foreground records contain 26 exact A-window samples and 27 exact B-window
samples. A's automated ui-A gate accepted the nonempty description "nothing
happened"; B's ui-B gate failed because its action description was blank. Both
forms said responsive/correct-window yes, no edits and no Undo/prompts. On review,
the owner explicitly clarified that no concrete non-editing action was performed
in either window. Foreground presence and affirmative form fields therefore do
not establish the required action/visible-response check. No gate file was
changed or retroactively promoted.

No a-closed, b-after-A or final checkpoint was performed. Final streams show B's
document closed 3,378.7776 ms before A's document-closing event; B's observer also
shut down first. Thus the requested A-close/B-model-still-open response sequence
was not demonstrated. The owner confirms both models closed without saving and
without save/error prompts. This supports the closure account and unchanged
fingerprints, not the missing interaction sequence or universal non-mutation.

All 23 source/copy/deployment/SDK/launcher fingerprints, registration inventory
and bundle allowlist match; the original R2 packet's 117 files and the eight prior
sessions / 40 files are unchanged. All 19 immutable helper/config/binary hashes
match. The wider preparation manifest has one generated native.py bytecode-cache
difference; its header and code match the verified source. That difference is
recorded without altering/rebaselining the preparation manifest.

The supplemental two-model opening/isolation observations are supported, while
the full prescribed UI/closure workflow remains partial/pending. Original R2,
H1-H4, B01 and N01/S-N1 findings remain intact; overall M1 acceptance stays pending.
No host run, model opening, runtime/deployment change, commit or push occurred
during this review.

Supplemental review validation passed: all 193 pre-existing packet files stayed
unchanged during review; only A's two authorized source reports changed in session
storage; all raw streams, B's reports, helpers and checkpoint results were
preserved. The preparation bytecode-cache difference is disclosed separately
above. Only this state and the host acceptance record changed among 43 repository
files. Privacy/UTF-8/LF/whitespace, eight Bash blocks parsed without execution,
git diff --check and absence of staged changes passed. Build/runtime tests and
live host checkpoints were not rerun for this evidence/documentation task.

Repository edits in these evidence reviews are limited to PROJECT_STATE.md and
the existing host acceptance record; existing user edits are preserved. Raw
AFTER evidence is added only to a new subfolder of the private baseline packet.
The assistant performed no runtime change, Revit launch, deployment/removal,
model modification, settings change, installation, staging, commit or push.
N01's designated disposable file was read for fingerprint comparison; the
original was not accessed. Revit interaction was performed manually by the owner.

The earlier four-session documentation checks passed: all 20 source files stayed
byte-identical; other repository files were unchanged; privacy and UTF-8/LF/
whitespace checks passed; six documented Bash command blocks passed syntax-only
validation without execution; git diff --check passed. Automated runtime tests
and builds were not rerun for these Markdown-only changes.

B01 AFTER review checks also passed: original BEFORE packet integrity, all
20 session files and 15 protected file hashes, exact documented inventory/hash
comparisons, raw-journal copy/source equality, journal endpoint/excerpt checks,
privacy and documentation syntax/whitespace checks. Only the two requested
Markdown files changed in the repository; pre-existing user formatting was
preserved. Six Bash blocks were syntax-checked without execution. No build or
runtime test rerun was needed for this evidence/documentation update.

N01 AFTER review checks passed: original 13-file baseline integrity, unchanged
fixture fingerprint/identity and all 15 protected deployment files, preservation
of session sources and journal copy/source equality, session/report endpoint and
health checks, documentation privacy, UTF-8/LF/whitespace and six Bash blocks
checked for syntax only, plus git diff --check. Only PROJECT_STATE.md and the
host acceptance record changed; other existing work was preserved. Builds and
runtime tests were not rerun for these evidence/documentation-only changes.

The acceptance reconciliation updated only this state and the host acceptance
record. It reuses recorded automated and host results; no host run, deployment
preview/apply, build, runtime test, model change, commit or push was executed.
Prepared host commands remain unexecuted. Existing raw evidence and all runtime
source/configuration are preserved.

Documentation checks passed: eight Bash blocks parsed with bash -n only,
UTF-8/LF/whitespace and privacy checks, git diff --check, and preservation
comparison of all 43 repository source/documentation files. Only the two
requested documentation files changed; no staged changes were introduced.


### Focused R2S2 preparation: remaining UI/closure sequence (2026-11-10)

One fresh private packet contains R2S2a/R2S2b terminal wrappers, guided Checks,
a read-only readiness finalizer, exact native/window/journal/session inspection
and a copied, hash-verified Core report reader. Both wrappers share this one
packet and exclusively create new exit files. Source reports and prior exits
are never overwritten; derived reports stay in new attempt directories.
The 117 original R2 files and 259 R2S1 files are preserved. The ten existing
sessions / 50 files are inventoried. All 23 protected fingerprints, including
the source and existing distinct disposable copies plus unchanged deployment,
SDK and CLI, match. Prior fixture qualification is reused because the exact
files and bytes remain unchanged.

The new concrete action is selection of an existing visible element, observed
highlight, Esc, and observed clearing. Window attribution and the operator's
step-by-step account are separate records. A/B opening checks are prerequisites
for these new process/window associations, not new missing acceptance cases.
After both actions, A must exit through its application window. Exact original
native exit and B's same still-open model are verified before requesting B's
post-A action. Only that response gate allows the B closure instruction.
Actual unexpected/no/uncertain responses remain evidence; no health heartbeat
or generic affirmative answer substitutes for the action.

Python/Bash syntax and offline gate checks passed. They reject the earlier vague
A/B accounts, incomplete concrete actions, insufficient attribution and premature
closure progression. No host workflow checkpoint was executed. The initial
read-only readiness attempt failed while an existing Revit process was running;
that blocked attempt is retained unchanged. After the owner confirmed closure,
readiness succeeded at 2026-11-10 14:22:38 UTC. Two native inventories found no
Revit/product monitors, including the recheck immediately before publication.
The same packet now contains READY plus the closed-process inventory, all ten
existing sessions / 50 unchanged files, and 20 journal fingerprints. All 23
protected fingerprints and 21 immutable helper/config/reference hashes match;
the original R2 and R2S1 packet files remain unchanged. No launch reservation,
exit file or new diagnostic session was created. All 35 pre-finalization
packet files are preserved; the finalization evidence is appended privately.

Only PROJECT_STATE.md and docs/M1_HOST_ACCEPTANCE.md are updated in the
repository. No product source, deployment, fixture, Revit setting, cache, SDK,
commit or push change occurred. Original R2 and R2S1 results remain partial
with their own limitations. R2S2 is unperformed/pending, overall M1 remains
pending, and this focused procedure makes no performance/overhead claim.
