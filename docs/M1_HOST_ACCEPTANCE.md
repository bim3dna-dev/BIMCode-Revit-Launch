# M1 Windows/Revit host acceptance — PARTIAL EVIDENCE; OVERALL PENDING

Evidence reviewed through 2026-11-18 (Europe/Sarajevo). Four owner-supplied local sessions
and the registered-but-dormant B01 check were reviewed on 2026-11-03; the
disposable-fixture N01 AFTER comparison was reviewed on 2026-11-08.
The existing R2 run was reconciled on 2026-11-09 and remains partial/pending.
Its detached process was alive at the initial AFTER capture; a later identified
Home-window closure now has final observer shutdown and native-exit evidence.
The required model opening in A and full paired UI workflow were not demonstrated.
The separate R2S1a/R2S1b run now supports both assigned model openings and final
shutdowns. It remains partial/pending: no concrete non-editing action was
performed, and B's model closed before A's. Both original supplemental processes
have exited; there is no live checkpoint to resume. The supplemental evidence
does not replace or relabel the original R2 findings.
The focused R2S2a/R2S2b run occurred on 2026-11-13 and is now reconciled.
Both originals have ended; A's report is finalized and a delayed fingerprint
comparison matches. The Checks workflow remains incomplete: two select-A
attempts failed required input validation, B response records and the A-native-
exit/B-still-open checkpoint are missing. The original packet/review ZIP and
all failed answers remain intact; a separate private input revision was verified
offline. No original gate was repaired or promoted to a pass.
R2S3 was interrupted at A's minimized Home-window gate; B's guarded launch
was refused. A has ended and its report is finalized at 275/538, incomplete
after detachment. The collector's WinError 31 was reproduced in its image-path
query; exact native creation identity and a signaled handle prove exit
independently. A separate private query fix passed offline checks. This adds
no paired UI/closure-order acceptance; historical failed gates remain intact.
R2S4 ended partial. Both assigned openings, idle observations, launcher exits
130/0 and observer shutdowns are supported. The first select-A recorded zero
matching foreground samples. The retry stopped at preflight after both instances
ended. R2S5 subsequently passed the bounded two-model R2 host behavior check.
Historical packet preservation failed for 11 R2S1 paths. The formal R2S5 final
checkpoint remains failed. See [the offline reconciliation](#r2s5-offline-reconciliation).
The owner performed the manual Revit runs; BEFORE/AFTER capture and review were
performed without launching Revit or changing its registration/runtime.
This record contains bounded host observations;
**overall M1 host acceptance remains pending**. Compilation, event logs and
callback aggregates do not establish file non-mutation, total overhead
acceptance or performance gains. No Revit launch, deployment or runtime change
was performed during this documentation review.

## Reviewed local evidence

H1-H4 refer to the four sessions in the owner's supplied order. Project P is a
session-local alias; D1/D2 denote its two document lifetimes in H3. Raw session
IDs, PIDs, creation times, nonces, path tokens, absolute event timestamps,
machine/model paths and raw files remain outside Git. The source sessions and
existing reports were read, not regenerated or exported into the repository.

All four descriptors identify product 0.1.0, target Revit 2025, bound
correlation, the default M1 limits/deadlines, and observed API assembly
25.4.40.0. H1 declares unspecified run condition; H2-H4 declare subsequent-run.
These labels do not establish warm-cache conditions. The actual Revit product
build, Windows version, other-add-in inventory, independently timed visible-UI
endpoints and fixture source-file hashes are not established by these records.

Verification found schema-1 records, matching session/producer/PID/creation-time
fields, unique event IDs, contiguous stream and callback sequences, compatible
10,000,000 Hz QPC clocks, valid event ordering and terminal stream-end records
in both streams. Footer counts reconcile with persisted data observations.
All footer health records report zero drops/snapshot errors and no writer
fault or stream-limit exhaustion. Report sequence boundaries match the full
streams below; recorded startup/opening/idle durations were checked against
their referenced QPC endpoints. This validates the available evidence, not
coverage of all internal Revit work.

| Alias / owner-described workflow                       | Launcher / observer final sequence | Verified observations                                                                                                                                                                                                                                                                                                    | Evidence status                                                                                                                                                                    |
| ------------------------------------------------------ | ---------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| H1: startup and user-cancelled opening                 | 65 / 57                            | One opening-start observation has a path token; one completion reports cancelled with no usable path/document identity. Both remain unmatched. Closing, observer shutdown, both end markers and monitored Revit exit 0 are present.                                                                                      | Correctly incomplete/non-provisional; opening durations remain null. The report's two unmatched rows do not mean two opening attempts.                                             |
| H2: startup only, normal monitored shutdown            | 20 / 18                            | Observer start/ready, initialization, application closing, observer shutdown, both end markers and monitored Revit exit 0; no opening observations.                                                                                                                                                                      | Complete/non-provisional for the declared observations. Pre-open gap is null, not fabricated zero.                                                                                 |
| H3: local non-workshared Project P, open/close/reopen  | 32 / 40                            | Two successful opening matches share one session-local path token. Each has a qualifying idle and successful close with matching closing-event ID. D1 closes before the second opening; D2 is a distinct lifetime. Both completions record project, non-linked, non-workshared and non-cloud. Monitored Revit exit is 0. | Complete/non-provisional for these observations. Same-project identity is supported by the token and owner-described workflow; physical-file identity is not independently proven. |
| H4: Ctrl+C detach, observer continues through shutdown | 20 / 25                            | Launcher records monitor_detached and its end marker, without process_exited. Observer later records application closing, shutdown and its end marker; shutdown is 34,101.932 ms after detachment.                                                                                                                       | Expected incomplete/non-provisional report: missing_endpoint and monitor_detached. No missing observer footer. An actual shell exit-code-130 transcript was not supplied.          |

H1's cancelled API status is verified. The owner's description supplies the
user-cancellation context; the status alone does not prove the exact UI action
or cancellation mechanism. Do not generalize it to every cancellation route,
invent completion identity, or calculate an opening duration from the lone
pending start. Its per-opening reasons explain incompleteness even though
the report's global reasons array is empty.

H2's launch-to-initialization interval is 44,557.2549 ms; this is an event
interval, not externally measured full UI readiness. H3's matched intervals:

| Project P lifetime | Opening-event interval (ms) | Completion-to-idle delay (ms) | Opening-to-idle proxy (ms) |
| ------------------ | --------------------------- | ----------------------------- | -------------------------- |
| D1                 | 9,876.7114                  | 1,245.4190                    | 11,122.1304                |
| D2                 | 2,738.9748                  | 624.5520                      | 3,363.5268                 |

These two openings are not a controlled performance comparison. No speedup,
cache state, optimization effect or completion of rendering/links is inferred.
Idle remains a readiness proxy. H4 proves recorded observer activity continued
after detach, not an independently observed final process-exit time or cause.

| Alias | Recorded non-startup callbacks | p95 histogram bound (ms) | Maximum recorded callback (ms) |
| ----- | ------------------------------ | ------------------------ | ------------------------------ |
| H1    | 126                            | <=0.1                    | 2.2784                         |
| H2    | 24                             | <=0.1                    | 0.6381                         |
| H3    | 241                            | <=0.1                    | 2.6270                         |
| H4    | 42                             | <=0.1                    | 0.3740                         |

These are in-process aggregates for the instrumented callback regions, not
independent total-overhead measurements; they exclude add-in startup and do
not account for all writer/launcher work. No A/B/C external timing comparison
is supplied. Total overhead acceptance remains pending.

H3 records IsModified=false at opening completion, qualifying idle and closing
for both lifetimes (six samples). No before/after source-file hashes or
transaction/undo inspection evidence was supplied. These samples do not prove
file non-mutation or observer non-mutation throughout the workflow.

Read-only registration inspection found the existing product manifest active,
with expected AddInId/class, a manifest hash matching its receipt, the assembly
path pointing to the receipted bundle, and matching bundle-file hashes. No
registration change was made. That inspection alone is not full deployment/
removal acceptance, ordinary-launch loading proof, or binary provenance for
prior runs. B01 below adds affirmative loading evidence for its specific run.

## B01: registered-but-dormant run — PASS (bounded functional check)

Reviewed on 2026-11-03. The existing BEFORE packet was reused and its recorded
SHA-256 integrity verified. AFTER evidence was added in a new private subfolder;
the original packet, diagnostic sessions, registration and bundle were preserved.
No baseline was recreated. Raw inventories, paths, timestamps, file identities,
hashes, the journal copy and exact excerpts remain outside Git. J-B1 is the
pseudonymous journal alias; its full local filename/hash mapping is in that packet.

The owner reports reaching Home, waiting, interacting briefly, opening no model
and closing normally. Revit and the named product launcher were absent when
AFTER capture began. The existing registration was retained throughout the
prepared workflow; no deployment or runtime change was made by this check.

| Subcheck | Result | Supporting evidence |
| --- | --- | --- |
| Diagnostic storage | PASS | Same 4 session directories and 20 files; no additions/removals, content-hash changes, file-identity changes or captured metadata changes. The documented BEFORE/AFTER inventory/hash files compare identically. |
| Registration and bundle | PASS | All 15 protected file hashes match: the 10-manifest inventory, ownership receipt, 3 product bundle files and Revit executable. Product manifest comparison is identical, registration inventory is unchanged, and bundle contents still match the exact allowlist. |
| Journal identification | PASS | Exactly one new text journal appeared. Its new file identity/creation time and recorded startup fall after the BEFORE ready marker; recording finished before AFTER capture. Startup time agrees with file creation within five seconds. It was not selected merely as the latest filename. |
| Affirmative product loading | PASS | J-B1 line 1149 records API_SUCCESS for Starting External Application: BIMCode Revit Launch with the expected class. Its assembly path matches the verified bundle. Line 1741 records the fixed product AddInId/class and AddInLoadFailureMessage: NoError. |
| Home interaction and exit | PASS for the reported workflow | Owner reports Home interaction with no model opened and normal closure. J-B1 records Journal Exit at line 2414 and finished recording at line 2436; no Revit process remained at capture. An OS process exit-code transcript was not retained. |

J-B1 identifies **Revit 2025.4.4**, build **20251111_1515(x64)**, for this run.
This does not retroactively establish the full product build for H1-H4.
There are no product-attributed event-registration or API_ERROR entries in
the inspected journal. Other add-in warnings are present; this is not a claim
that the entire journal or host environment is error-free.

The pass combines affirmative product loading with unchanged diagnostic storage
and the reported ordinary-launch workflow. Source inspection places the
missing-correlation return before observer construction/subscription. The
post-exit child environment and in-memory subscription list were not inspected;
absence of registration entries alone is not absolute proof of no subscriptions.
These limits do not turn the result into a no-files-only loading inference.

**Overall M1 host acceptance remains pending.** B01 accepts only this bounded
functional registered/dormant case. It proves neither model-file non-mutation
(no model was opened), total instrumentation overhead, nor performance gains.
The journal's numeric add-in fields are not treated as an external timing
benchmark. No A/B/C comparison or broader lifecycle acceptance is established.

## N01: disposable-fixture non-mutation — PASS (bounded check)

BEFORE was captured on 2026-11-04; the monitored run and AFTER review occurred
on 2026-11-08. The existing private packet's 13 file hashes were verified before
reuse. AFTER evidence was added in a new subfolder without replacing the
baseline. N01 denotes the explicitly designated disposable fixture, S-N1 its
monitored session and J-N1 its journal. Raw paths, fingerprints, identifiers,
observations and excerpts remain outside Git. The original model was not
accessed; only the designated copy was read for comparison.

The owner reports completing the monitored run, closing Revit, making no edits,
seeing no Undo entries and receiving no save prompt. These are owner-reported
UI observations, not an independent transaction trace. No Revit or named
product-launcher process was present at AFTER capture.

| Subcheck | Result | Supporting evidence |
| --- | --- | --- |
| Fixture qualification and preservation | PASS | BEFORE metadata identifies local Revit 2025 format, disabled worksharing, empty central path and no cloud flag. AFTER SHA-256, size, last-write timestamp, creation time and file identity exactly match BEFORE. No conversion or model write was performed during evidence review. |
| Deployment identity | PASS | All 15 protected files match, including 10 registration manifests, the ownership receipt, three bundle files and Revit executable. Registration inventory and exact bundle allowlist are unchanged. |
| Session identification | PASS | Two sessions were added to the four-session baseline; the prior 20 files are unchanged. One added session contains startup/detachment but no opening. S-N1 uniquely contains the successful opening and monitored exit. J-N1 starts within 0.1 seconds of S-N1's Revit creation time and records the exact designated fixture path, resolving the association without selecting the latest session by name. |
| Product loading and correlation | PASS for available evidence | J-N1 line 1160 records product startup API_SUCCESS from the verified bundle; line 1752 records NoError. The schema-1 descriptor is bound; all stream session, producer, PID and process-creation fields agree. Nonce validation is supported by the persistence gate in source; the child environment was not independently captured. |
| Opening and qualifying idle | PASS | One unique path-token match, succeeded project opening, non-linked/non-workshared/non-cloud classification, and a subsequent idle referring directly to that completion and the same document lifetime. No unmatched observations or late endpoints. Idle remains only a readiness proxy. |
| Modified-state samples and closure | PASS for sampled states | IsModified=false at successful opening (observer sequence 33), qualifying idle (34) and document closing (41). DocumentClosed (42) succeeds with the same lifetime and closing-event ID. These three snapshots do not describe every intervening state. |
| Shutdown and monitored exit | PASS for recorded lifecycle | ApplicationClosing, observer shutdown (49), observer footer (50), launcher-recorded Revit exit 0 (46) and launcher footer (47) are present in order. No detach occurred in S-N1. J-N1 records Journal Exit at line 2773 and finished recording at 2833. A separate CLI shell exit-code transcript was not captured. |
| Logging and existing report | PASS | Contiguous stream/callback sequences, unique event IDs and compatible 10 MHz QPC clocks. Footer counts reconcile with 3 launcher and 10 observer data observations. All health records show zero drops/snapshot errors and no writer fault or limit exhaustion. The existing complete/non-provisional report covers sequences 47 / 50; endpoint arithmetic agrees. It was not regenerated. |
| Source and UI non-mutation evidence | PASS within review limits | Inspection of the four add-in source files found no model mutation/save/open or transaction operation. The owner reports no edits, Undo entries or save prompt. No independent runtime transaction trace or continuous IsModified observation was collected. |

J-N1 identifies Revit **2025.4.4**, build **20251111_1515(x64)**; the observer
records API assembly **25.4.40.0** and product **0.1.0**. S-N1 declares
subsequent-run, which does not establish warm-cache conditions. Its opening-event
interval is 10,129.8750 ms, completion-to-idle delay 1,878.3088 ms and
opening-to-idle proxy 12,008.1838 ms. These are event measurements, not a
performance comparison or proof of rendering/link completion.

The other added session remains separate: it detached before observer startup,
recorded no opening and later logged observer shutdown. Its existing report is
an earlier provisional snapshot. It was neither regenerated nor combined with
S-N1. Intervening journal additions/removals are retained in the private inventory
comparison without attributing their cause. The baseline-to-AFTER interval was
not continuously monitored.

**N01 passes only this bounded non-mutation check:** unchanged disposable-file
bytes/metadata, successful recorded lifecycle, unmodified sampled states,
source review and the owner's UI observations agree. This does not prove that
every in-memory state or every possible workflow is non-mutating; Revit and
other add-ins may independently affect state. It does not accept total overhead
or demonstrate performance gains. **Overall M1 host acceptance remains pending.**

## Acceptance reconciliation (2026-11-08)

The R2 rows below incorporate the 2026-11-10 supplemental reconciliation. Earlier
accepted results remain unchanged.

This reconciliation reuses the evidence above and the recorded automated results;
it is not a new host run. The owner's reference to "H5" meant **B01**. Repository
identifiers remain **H1-H4, B01, and N01/S-N1**; no evidence is renamed or counted
twice. **Passed** applies only to the stated scope; **partial** means some required
evidence exists; **unverified** means the required host observation is absent.
A capability blocker leaves its row unverified, not passed.

| Requirement | Status | Existing evidence / remaining boundary |
| --- | --- | --- |
| Release build, CLI, Core contracts and privacy | Passed (automated) | Recorded 39 tests, Release build with 0 warnings/errors, CLI checks and real Autodesk references with no copied Autodesk DLLs. Includes correlation/races, clocks, ambiguous/oversized identity, deadlines, faults, schema/export and temporary deployment tests. Not rerun for documentation. |
| Startup without model and normal monitored shutdown | Passed | H2 startup/ready/initialization, no opening, clean observer and launcher ends, Revit exit 0. External timing is a separate remaining gate. |
| Successful local opening and close/reopen lifetimes | Passed | H3 has two paired openings with separate lifetimes; N01/S-N1 adds one paired opening, matching active-document idle, successful closure and healthy shutdown. |
| Registered but dormant ordinary launch | Passed (bounded) | B01 affirmative journal loading and unchanged diagnostics/registration/bundle; owner-reported normal Home interaction. Subscription-state limits remain recorded above. |
| Local disposable-file non-mutation | Passed (bounded) | N01 unchanged hash/size/timestamps/identity, three IsModified=false samples, source review and owner no-edit/no-Undo/no-save-prompt observations. No continuous-state or universal non-mutation claim. |
| Non-startup callback p95 below 1 ms | Passed for reviewed samples | H1-H4 p95 bucket bounds <=0.1 ms. Excludes startup and other writer/launcher work. Review the same aggregates in new C runs; no standalone repeat required. |
| Ctrl+C detachment without disrupting Revit | Passed for the R2S5 workflow | Both identified model windows remained usable after A detached. The operator recorded selection, highlight and clearing in each. The exit files record launcher A 130 and B 0. A's Revit exit code remains unknown. |
| Linked/nested and distinct-document opening behavior | Unverified in host | Synthetic interleaving/classification tests pass; H3 proves same-file reopen only. R1 observes actual emitted linked events and document/idle routing without inferring parentage or full link coverage. |
| Simultaneous-instance isolation | Passed for the two R2S5 fixtures | Each bound session opened its assigned copy and reached qualifying idle. Native A had exited while B's original document and monitor remained live. The operator repeated the selection in that same B window before B closed. |
| Invalid correlation / missing-registration timeout | Unverified in host | Exact mismatch and ten-second registration logic tested automatically. Normal interaction and discarded provisional data in Revit still need R3. |
| Available failed/cancelled opening routes | Partial | H1 accepts one unpaired cancelled outcome with null duration. Synthetic failed/cancelled cases pass. R4 covers an available distinct safe failure route; do not repeat H1 or force an undocumented outcome. |
| Close before qualifying idle | Unverified in host | Reducer test covers missing/closed/wrong-document idle. No host ordering evidence; R4 records it only if actually exercised. |
| Observer logging failure leaves Revit usable | Unverified in host | Synthetic writer/disk-full and bounded-shutdown tests pass. R5 needs a safe, attributable product-writer fault; current capability gap below. |
| Guarded registration removal/restoration | Partial | Ownership, containment, running guard and atomic/reversal cases passed in temporary directories; real active registration/loading verified. R6 exercises only the real remove/restore needed for A/B/C. M4 installer/full uninstall is excluded. |
| External A/B/C startup and opening overhead | Unverified | No comparable independent external timings. Callback/event durations cannot substitute. R6 supplies separate endpoints, uncertainty and balanced repeated comparisons. |

Do not repeat the completed build/test suite, B01 dormancy, H2 startup-only,
H3 same-file reopen, H1's same cancellation route or N01's standalone
non-mutation check simply to increase counts. A changed binary/API/fixture,
a failing new observation or an identified coverage gap is a concrete reason
to reopen an affected row. New-run fingerprint/health checks below are controls
for those runs, not new claims that the historical checks were absent.

## Remaining mandatory checks and unresolved risks

| Runbook item | Required remaining evidence | Specific risk / present capability limit |
| --- | --- | --- |
| R1 | One already prepared disposable local linked-model case; then a different qualified document opened while the first remains open | Actual Revit event emission/classification and active-document routing may differ from synthetic observations. No qualified linked fixture is recorded; do not add links or resave models in this task. |
| R3 | Invalid descriptor/nonce and absent-registration host cases | Provisional capture could leak or impair Revit when correlation is rejected. The CLI deliberately supplies valid correlation; negative cases require new isolated diagnostic fixtures, not edits to real sessions. No persisted rejection/timeout-completion acknowledgement exists. |
| R4 | One available distinct failure route, and a genuine close-before-idle ordering if safely exercisable | False pairing or an idle assigned to a retired/different document. Neither a failed post-event outcome nor close-before-idle can be forced by the current CLI; absence of the desired event is unverified, not a pass. |
| R5 | Product-writer fault with witnessed normal host interaction and incomplete evidence | Diagnostic IO failure could escape a callback or leave a falsely complete report. No supported fault-injection/storage-root override or verified contained live-host injector is available. This gate is currently blocked/unverified. |
| R6 | Independent A/B/C overhead series and guarded product-only registration restoration | Loading and collection overhead are confounded without A/B/C. The product does not measure external UI boundaries or A/B timings; a calibrated external recorder is not yet qualified. Exact receipt/history restoration is also unsupported as described below. |

Cloud/workshared opening, artificial identity collisions, every cancellation
mechanism and every possible failure are not newly added manual gates.
Retain the existing supported-UI-workflow restriction and explicitly limit
acceptance to exercised fixtures. No cloud/workshared or complete-link-coverage
claim can be made from these local cases. Do not turn M1 instrumentation-cost
review into M2 bottleneck analysis or optimization.

## Ordered manual runbook and execution records

All commands below are for a later explicitly authorized host task, in Git
Bash from the repository. They are not a batch script to run unattended.
Stop on a refusal or changed prerequisite; do not bypass ownership/running
guards, edit manifests by hand or repair unrelated state.

### 1. Freeze the reviewed configuration and prepare private evidence

With Revit and all monitors closed, recheck the existing manifest, receipt,
current/previous bundle IDs, bundle hashes, Revit executable/API versions,
CLI hashes and source identity against the reviewed configuration. Record
Windows version, other add-in manifest/binary identities where inspectable,
other processes/load, display/recording configuration, limits and deadlines.
Do not rebuild or redeploy an already matching bundle. If anything relevant
changed, identify which earlier evidence is affected before continuing.

Create a fresh private packet; retain H1-H4, B01 and N01 packets untouched.
Capture session/journal inventories and fixture SHA-256, size, last-write time
and file identity. The existing N01 mapping can be reused privately, with a
fresh before fingerprint for the new runs. For R1 obtain explicitly designated,
already prepared disposable local non-workshared linked host/dependencies
and a second distinct fixture. R2 is independent of R1: it needs two fresh,
differently named disposable copies of a qualified local non-workshared source,
not a linked fixture or completion of R1. Qualify versions without conversion.
If preparation is required, do it in a separate task before baselining.
During runs make no model edits, never save, and leave unrelated add-ins,
Revit settings and caches unchanged.

Prepared environment commands (no host action):

Create the private packet **once per experiment**. Do not run this mktemp block
separately in both monitoring terminals. For a prepared R2 packet, use its two
resolved terminal blocks; both must reference that exact existing packet.

**Packet location changed 2026-12-12 (Q1.2).** Earlier packets were created
with `mktemp` under `%LOCALAPPDATA%/Temp` as `bimcode-m1-remaining.*`, using the
line `evidence_dir="$(mktemp -d "$(cygpath -u "$LOCALAPPDATA")/Temp/bimcode-m1-remaining.XXXXXX")"`.
All files in those packets were found missing on 2026-12-11; the R2S5 packet
survives in ARCHIVE-1 (see the Host O qualification in PROJECT_STATE.md). New
packets are created under a private evidence root that the owner sets on each
host in `BIMCODE_EVIDENCE_ROOT`, outside Temp, the repository and synced
folders. Its value is never committed. Historical records below that mention
mktemp or Temp packets describe the earlier procedure and are unchanged.

```bash
export DOTNET="$(cygpath -u "$LOCALAPPDATA")/BIMCode/dotnet/dotnet.exe"
cli='src/BIMCode.RevitLaunch.Launcher/bin/Release/net8.0-windows/BIMCode.RevitLaunch.Launcher.dll'
revit_exe="$(cygpath -u "$PROGRAMFILES")/Autodesk/Revit 2025/Revit.exe"
sessions_dir="$(cygpath -u "$LOCALAPPDATA")/BIMCode/RevitLaunch/sessions"
# Private evidence root, set privately per host; never Temp, the repository or a synced folder.
: "${BIMCODE_EVIDENCE_ROOT:?Set BIMCODE_EVIDENCE_ROOT to the private evidence root}"
evidence_root="$(cygpath -u "$BIMCODE_EVIDENCE_ROOT")"
repo_root="$(cygpath -u "$(git rev-parse --show-toplevel)")"
case "${evidence_root,,}/" in
    */temp/*|*/tmp/*|"${repo_root,,}"/*) echo "Refusing evidence root: $evidence_root" >&2; exit 1 ;;
esac
[[ -d "$evidence_root" ]] || exit 1
evidence_dir="$(mktemp -d "$evidence_root/bimcode-m1-remaining.XXXXXX")"
[[ -f "$DOTNET" && -f "$cli" && -f "$revit_exe" ]] || exit 1
```

Save every run's command, condition, external recording, printed session ID,
journal association, owner actions/prompts and immediate shell exit code in
that packet. Each new raw snapshot/export gets a new directory. No "latest
session" selection. Preserve existing report snapshots before regenerating
reports for a new run; never regenerate historical H1-H4/B01/N01 evidence.

### 2. R1 — linked fixture and distinct-document opening

Launch one monitored process with no model argument:

```bash
run_condition='subsequent-run'
run_id='R1'
[[ ! -e "$evidence_dir/$run_id.exit.txt" ]] || exit 1
if "$DOTNET" "$cli" launch --revit-path "$revit_exe" --condition "$run_condition"; then
    cli_exit=0
else
    cli_exit=$?
fi
printf 'CLI exit: %s\n' "$cli_exit" > "$evidence_dir/$run_id.exit.txt"
```

Keep the terminal open while Revit runs. Manually open the qualified linked
host, then the distinct local fixture while the host remains open. Do not
insert/reload links, change link settings or save. Observe active-document
selection and normal interaction; close both without saving and exit normally.

Accept only events actually emitted: project/link classification, unique
matches or explicit unmatched/unknown outcomes, separate document lifetimes,
idle references to the correct active top-level document and successful
close/shutdown where received. Linked documents have no top-level idle
requirement. Do not infer parentage or require Revit to emit all link events.
Record IsModified and owner Undo/save observations; compare all fixture hashes
and deployment identity after exit. No separate same-file reopen repetition.

### 3. R2 — concurrent instances and detachment

The R2S5 reconciliation closes the host behavior requirement. The original
protocol and individual run results below document how the evidence accumulated.

**Original R2 run, partial at its 2026-11-09 final capture.** Both
recorded processes have now ended, but opening in A was not performed. Review
the final subcriteria below before any further host action. The following preparation
and original sequence are retained as the intended protocol, not instructions
to rerun the existing packet or overwrite its exit/binding captures.

**Preparation recorded on 2026-11-08; no host run during preparation.** After the owner
closed the initially running Revit instance, preparation verified no Revit or
matching product monitor remained. Two new byte-identical disposable copies
were created exclusively in a new local subfolder, with distinct R2a/R2b names
and native file identities. Both were qualified read-only as Revit 2025 format,
non-workshared and non-cloud. Source and existing fixtures were preserved.
One shared private packet contains source/copy BEFORE fingerprints, qualification,
15 verified protected deployment files, the six-session / 30-file inventory,
journal inventory and two resolved terminal blocks. Raw paths/hashes stay
outside Git. R2 was unverified at preparation; no earlier accepted result changes.

Use that packet's `terminal-R2a.sh` and `terminal-R2b.sh` contents in two separate
Git Bash terminals. They contain the same exact packet path, no mktemp and no
model argument. Each reserves its own exit file without overwriting an existing
file and captures the CLI status immediately after the foreground CLI returns.
There is no pipeline/tee whose status could replace the CLI result. The shell
trap preserves the wrapper through Ctrl+C; the expected R2a status is 130,
but the **actual** status must be retained. The host signal behavior is still
part of this manual check, not claimed tested by Bash syntax validation.

1. Start terminal A, retain its printed Session GUID and reach Home. Manually
   open only the R2a copy in that instance. Leave its model and monitor open.
2. Start terminal B, retain its different Session GUID and open only the R2b
   copy in the new instance. Leave A open; do not run another initializer.
3. With both models open, run the private read-only `inspect-bindings.py
   before-detach` helper from a third Git Bash tab. Supply the two GUIDs actually
   printed by A/B. It compares each descriptor with native PID, process image
   and exact OS creation time for both Revit and its monitor, and records one
   snapshot in the same packet. Match the distinctly named model windows with
   those PIDs using Task Manager if necessary. Different windows alone do not
   prove different processes. A mismatch, unavailable native query or process
   handoff means stop and preserve evidence, not attach or guess.
4. Record normal non-editing UI interaction in each instance. Press Ctrl+C
   **only in terminal A**. Keep both Revit instances open. Retain R2a's immediate
   actual exit result; do not replace an unexpected value with 130.
5. Run `inspect-bindings.py after-detach` in the third tab while both instances
   remain open. It reuses the recorded GUID mapping, checks the same two Revit
   processes remain alive, A's monitor has ended and B's monitor remains alive.
   A denied/ambiguous native query is not evidence that the monitor exited.
6. Demonstrate and record normal UI interaction in **both** instances after
   detachment (for example selecting an existing element and pressing Escape,
   without editing). Record any Undo entries, error/save prompts and actions.
   A process/binding snapshot is supporting evidence, not proof of interaction.
7. Close A normally without saving while B remains open; confirm B still
   responds. Close B normally without saving. Its independent monitor must
   record its own actual CLI exit; 0 is expected for complete evidence. Do not
   Ctrl+C B, terminate either Revit process or close terminals before exit
   capture. If a save prompt occurs, decline saving and record it.
8. Request AFTER capture against this exact shared packet, supplying both
   Session GUIDs, actual exit statuses and UI/Undo/prompt observations. Preserve
   the detach-time report before any later regeneration. Compare source/copies,
   deployment and pre-existing sessions; verify each stream's own process
   binding, opening/idle/closure, health and observer end. R2a must retain
   expected missing launcher-exit coverage; R2b must have independent normal
   monitoring/exit evidence. Never merge the sessions or use cross-session
   path tokens to identify the copies.

The private helper uses read-only native process queries and descriptor reads,
then writes evidence only into the shared packet. It neither starts Revit nor
changes the runtime or registration. The original R2 sequence addresses H4's
missing shell/UI evidence and the simultaneous-instance case only; R1 and all
other acceptance cases remain separate. Overall M1 host acceptance stays pending.

#### R2 existing-run reconciliation (2026-11-09)

This subsection preserves the **initial, live-process review**. Its lifetime
and provisional-report statements describe that capture, not the final state.
The final-capture subsection below records the subsequent normal Home closure;
it does not erase the initial contradiction or missing two-model workflow.

One new AFTER subfolder in the original private packet preserves both exit
files, before/after-detach bindings, all ten current session/report files,
associated journals, native-process checks, fingerprints and review results.
The live observer was copied as a fixed-length prefix, with capture boundaries
and SHA-256 recorded; this is not a sealed session. The original 20-file
preparation packet still matches its integrity manifest. Exact session IDs,
PIDs/creation times, paths, hashes and owner wording remain outside Git.

| Criterion | Result | Evidence and boundary |
| --- | --- | --- |
| Terminal/session/native-process mapping | Supported | The packet maps A/R2a and B/R2b to distinct bound sessions and distinct Revit/launcher PID plus exact OS creation-time pairs. Before detach, both Revit processes and monitors were alive. After detach, both same Revit processes survived, A's monitor was absent and B's same monitor remained alive. Captures do not prove a model was open in either window. |
| Actual shell exits | Supported | A's exit file records 130; B's records 0. The retained `status=monitoring` line is the wrapper's initial marker, superseded by `actual_cli_exit`; it does not mean a monitor is still running. |
| Native lifetime at the initial capture / both instances already closed | Contradicted for A at that time | A's exact recorded native process was still alive at the initial AFTER capture; B's recorded PID was absent and its stream records process exit 0. Thus the owner's original normal-closure report did not establish closure of both recorded instances at that time. No process was terminated or otherwise controlled during review. |
| Assigned fixture opening and identity routing | B supported; A missing | B's associated journal contains its assigned copy's exact path, with matching event-window timing. Its stream has one successful project opening, non-linked/non-workshared/non-cloud, a matching active-document idle and successful close of the same lifetime. A has no document events and no designated source/copy path in its associated journal. No wrong-process opening or runtime routing defect is inferred from this absence. |
| Observer completion and independent monitoring | B supported; A pending | B has application closing, observer shutdown and both durable stream ends, followed by monitored Revit exit 0. A has launcher detachment/end and continuing observer health, but no application closing, observer shutdown or observer end. A's launcher-exit evidence is expected to remain absent after detachment. |
| Post-detach UI interaction / Undo observations | Partial owner report | The owner initially reported good responsiveness, no Undo entries and normal closure, then recalled opening R2a in an existing Revit project and thought responsiveness was checked in both. This does not confidently bind the recalled actions to both recorded native instances. Process survival and background health do not prove UI responsiveness. |
| Fixture and deployment preservation | Supported within captured scope | Source and both disposable copies retain their SHA-256, size, last-write/creation timestamps and native file identity. All 15 protected deployment files, the 10-manifest inventory and bundle allowlist match BEFORE. The six prior sessions / 30 files are unchanged; only the two designated R2 sessions were added. This is bounded byte/metadata evidence, not universal model non-mutation or total overhead acceptance. |

Journal association uses a unique startup-time match to each bound native
creation time (within approximately 1.6 seconds for A and 0.2 seconds for B),
corroborated by journal file creation, expected product-bundle loading and event
timing. Journal timestamps were interpreted in the local time zone. Neither
journal exposes a direct PID field; association is therefore explicitly
corroborated, not a claimed PID embedded in the journal or a latest-file guess.
Both journals affirm successful loading of this product. B records its own
copy opening and journal exit/finish; A has no corresponding open or exit/finish.

The preserved A snapshot has launcher sequence 80 and observer sequence 795:
startup, subscriptions ready, initialization and 792 health records, without
document events or an observer footer. Its last preserved health record is
later than B's exit. The owner-described upload ended at 116; that earlier
uploaded copy was not separately available for byte validation in this review.
The on-disk provisional report still covers observer sequence 65 (launcher 80).
These are different snapshot boundaries; the older report is not evidence that
later observations were lost. A's live process explains continued writer
activity, without establishing UI health or a shutdown/crash cause.

B's preserved report is complete/non-provisional and already covers its full
launcher/observer sequences 92/94. Its opening, qualifying idle and closing
snapshots each record IsModified=false. QPC endpoint checks reproduce the
11,105.773 ms opening-event interval and 1,778.7185 ms post-open idle delay;
these are not external UI timings or performance gains. Both captured streams
have contiguous sequences, matching producer/session/native identities and
compatible clocks; their available health counters show no drops, snapshot
errors, writer fault or limit exhaustion. A's healthy prefix is not a clean-end
claim. B's footer counts and closure references reconcile.

Existing reports were preserved without regeneration during the initial live
review. The exited-process condition had not yet been met; B's existing report
already spanned its closed streams. The subsequent capture and refresh below
preserve those older reports and observations. No different process is bound
to A to fill missing evidence. Historical H1-H4, B01 and N01/S-N1 results remain
intact; **R2 and overall M1 remain pending**.

#### R2 final capture and subcriterion reconciliation (2026-11-09)

A read-only inspection first revalidated A's exact PID/creation-time pair and
identified its enabled, maximized Home window on a separate display. No blocking
owned modal dialog was found; accessibility reported ReadyForUserInteraction.
Those properties are supporting observations, not an executed UI test. The
owner then explicitly reported closing that identified Home window normally
without opening a model. No new Revit process or model was launched for this
review.

The final native query finds the recorded PID absent (OpenProcess error 87).
Its original creation time was checked in the earlier live captures; it cannot
be re-read from a process that no longer exists. The final descriptor and all
observations retain that same recorded identity. This establishes that the
original process is no longer alive, without inventing its OS exit code or a
launcher-observed exit time. The previously associated journal retains its old
prefix and now includes product-event unsubscriptions, Journal Exit and finished
recording, with no model-opening entries.

A new private final subfolder preserves all five current session files,
including the old provisional JSON/Markdown reports, before regeneration.
Earlier packet integrity manifests (20, 40 and 17 files) still pass. Only A's
existing reports were regenerated using the existing CLI; the command returned
0. B's report and all raw session files remain unchanged.

| R2 subcriterion | Final status | Supporting evidence / remaining limit |
| --- | --- | --- |
| Concurrent native processes and session isolation | Supported within observed scope | Before/after-detach captures show two distinct native Revit PID/creation-time/session bindings; both survived detachment with no mixed session/producer/process identities in the reviewed streams. This establishes the observed process/stream separation, not the unperformed two-model routing scenario. |
| A launcher exit 130 / B launcher exit 0 | Supported | Original immediate shell exit files retain actual A=130 and B=0. The new report-command exit 0 is a separate command result, not a Revit exit code. |
| Continued activity after detachment | Supported for process/observer activity | Both native Revit processes survived A detachment; B's monitor stayed alive and completed independently. A's observer continued through later Home closure and clean shutdown. Background health and accessibility state do not retroactively prove the earlier paired UI interaction. |
| Final shutdown evidence | Supported, with expected detached-launcher gap | A records application_closing at observer sequence 1161, observer_shutdown at 1162 and stream_end at 1163; launcher remains at 80. B retains its complete 92/94 report and monitored Revit exit 0. A has no process_exited observation or Revit exit code; those remain unknown. |
| Model opening | B supported; A not demonstrated | B's exact assigned-copy journal path, successful opening, qualifying idle and document closure are verified. A has no document events or model-opening journal entries; the owner confirms no model was opened during its final Home closure. The entire two-model scenario is not passed. |
| Attributable UI observations | Partial | The owner-reported normal closure now applies specifically to the native-identified A Home window and is corroborated by shutdown evidence. B's assigned-model lifecycle and normal shutdown remain verified. The earlier broad responsiveness/no-Undo recollection is not confidently attributable to both native windows; no simultaneous two-window interaction test is inferred. |

A's refreshed report is **incomplete, non-provisional**, covering launcher 80 /
observer 1163, with reasons missing_endpoint and monitor_detached. It has no
opening measurements; the pre-open gap remains null. The observer's durable
footer reconciles five offered/accepted/persisted data observations, zero drops
and snapshot errors, no writer fault and no limit exhaustion. Launcher counts
also reconcile. Schema, session/native identity, event uniqueness, contiguous
stream/callback sequences, compatible QPC clocks, shutdown ordering and report
boundaries were checked. A clean observer end does not repair the deliberately
missing launcher exit endpoint.

Final review preserves all earlier raw evidence and accepted H1-H4, B01 and
N01/S-N1 results. No historical incomplete snapshot is replaced in the private
packet. Remaining R2 gaps are the unperformed two-model workflow and reliable
paired UI evidence; any further host work needs a separate authorized task.
Do not rerun the existing terminal blocks to fill those gaps retrospectively.
**R2 remains partial/pending; overall M1 host acceptance remains pending.**

#### Supplemental R2S1a/R2S1b preparation record (2026-11-09)

The following is the historical preparation protocol. The executed run's
2026-11-10 reconciliation follows it; its original processes have now exited.

Reuse the original R2a/R2b disposable copies only after the new packet's
fingerprint comparison. Preparation matched the source/copies and protected
deployment/launcher files; no model was created, converted or opened. After the
owner closed an unrelated instance discovered during preparation, a read-only
inventory confirmed no Revit or product monitor remained. One fresh private
packet supplies all three resolved Git Bash commands. Both monitoring terminals
must use that exact packet, with no separate initialization; original R2 exit
files, reports, bindings and final evidence remain intact.

The private guided Checks command implements this ordered owner workflow:

1. Launch **R2S1a only**, with no model argument. Checks identifies the single
   new session's native Revit/monitor PID and exact creation time, then prints
   the main window's title/HWND and the full assigned R2a-copy path. Manually
   open that copy **from inside this identified Revit window**, not by Explorer
   association or another existing project window. Do not start B yet.
2. A's opening gate requires the real Core reducer to report successful unique
   matching and qualifying idle, an exact assigned opening path in the uniquely
   associated journal, and that model's visible/enabled/non-minimized window in
   the bound process. B's launch wrapper independently rechecks A immediately
   before allowing its own launch; a stale checkpoint alone is insufficient.
3. Launch **R2S1b** while A stays open. Identify B before opening its assigned
   R2b copy from that window. The next gate verifies equivalent B evidence,
   distinct native processes/monitors/sessions and both model windows still
   present. Only a satisfied gate permits the instruction to detach A.
4. Press Ctrl+C only in Terminal A and retain its immediate actual CLI status.
   Checks requires A=130, A's original monitor ended, both original Revit
   processes alive and B's original monitor still alive. Keep both models open.
5. Observe A and B separately. Each checkpoint prints the exact native identity,
   window title/HWND and assigned file, then records a 30-second foreground-window
   sample while the owner performs a non-editing action such as pan/zoom or
   selection followed by Escape. The owner records the actual action/response,
   window confirmation and any edits, Undo entries, errors or save prompts.
   Foreground identity supports attribution; it does not automatically witness
   the action or prove responsiveness. Uncertain/failed accounts remain unverified.
6. Close A's model and instance normally without saving, leaving B open. Capture
   A's final evidence and actual closure/prompt/save choices. Revalidate B's
   model and monitor, then record a separate attributed B interaction after A
   has exited. Close B normally without saving and await its actual CLI status.
7. Final Checks preserves both sessions' raw files, existing reports and journals
   into this new packet and creates derived reports from those snapshots only.
   Require document closure, observer shutdown/end and clean health; compare
   fixtures, deployment, original R2 packet and pre-existing sessions. A retains
   unknown launcher-observed Revit exit/code; B must retain complete monitored
   evidence and actual shell status 0. Submit the new packet for review.

Checkpoint attempts use exclusive new folders, preserving failures as well as
successes. A readiness-only recheck may resume the same phase against the same
processes; do not restart a terminal, overwrite a guard/exit/binding file or
bypass a failed gate. Multiple candidate sessions/journals, PID reuse, changed
fingerprints or extra native instances require review, never a latest-file guess.
Journal association uses unique new startup/file-creation timing against native
creation, supported by product-bundle loading, exact model path and bound window;
it does not claim a direct PID embedded in the journal.

The read-only helper never launches, focuses or closes Revit, opens models,
changes deployment or rewrites source reports. Only the separately invoked Bash
monitor wrappers launch Revit. The private dependency-free report reader uses
the existing Core reducer and SDK selection; preparation build and recorded-data
negative checks are not host acceptance. No supplemental host phase was executed
during preparation. The original R2 two-model scenario remains unpassed,
regardless of the later supplemental result recorded below.

#### Supplemental R2S1a/R2S1b reconciliation (2026-11-10)

Current descriptors retain the exact PID/creation-time bindings saved at the
checkpoints. Both recorded Revit processes and both monitors are now absent
(native query error 87). Earlier checkpoint queries matched the exact live
creation times; they cannot be re-read from processes that no longer exist.
No replacement process or latest-session selection was used. There is no live
original window to identify or checkpoint to resume.

A new review subfolder in the same private packet preserves current raw files,
old reports, original checkpoint/exit/binding records, journals and derived
review results. The checkpoint journal associations remain unique new startup
and file-creation matches within about 1.4 seconds for A and 0.2 seconds for B,
corroborated by product-bundle loading, exact assigned fixture paths and the
native model windows. Their saved header hashes match; no direct journal PID
field or latest-filename inference is claimed. Both journals now contain product
event unsubscriptions and journal exit/finish, with only their assigned fixture
in the reviewed opening lines.

| Subcriterion | Status | Verified evidence / boundary |
| --- | --- | --- |
| Concurrent assigned model openings and observed isolation | Supported within measured scope | Both-open captures show both original Revit processes/monitors alive with different exact native identities, separate sessions and correctly named model windows. Each stream has one successful matched opening and qualifying idle; each associated journal contains its assigned disposable-copy path. Recorded stream fields do not mix session/process identities. |
| Detachment and actual launcher statuses | Supported | A's completed exit file records 130. B's earliest inventory read contained only the monitoring preamble, but the preserved final capture and current completed file record 0, matching the owner's pasted terminal transcript. After-detach captures show both same Revit processes alive, A's monitor absent and B's same monitor alive. |
| Continued activity after A detachment | Supported for process/observer activity | Both model windows are present in the post-detach capture; A continues logging through later document closure and shutdown. This is not inferred UI responsiveness. |
| Concrete post-detach UI actions and visible responses | Unperformed; foreground attribution supported | A has 26 exact model-window foreground samples and B has 27. Both forms identify the correct window and say responsive/no edits/no Undo or prompts. However, A's action text is "nothing happened" and B's is blank; the owner subsequently confirms no concrete non-editing action was performed in either. A's automated gate result therefore is not a substantive UI acceptance pass; B's failed ui-B gate remains preserved. |
| A closes while B's model remains open and responsive | Not demonstrated; recorded closure order differs | No a-closed, b-after-A or final checkpoint exists. B's document closed 3,378.7776 ms before A's document-closing event, and B's observer shut down first. There is no recorded B model interaction after A closure. Process exit timing cannot replace this missing UI sequence. |
| Final model/observer/stream closure | Supported | Both have successful document closure paired to the same measured lifetime, application closing, observer shutdown and durable ends in both streams. B has monitored Revit exit 0; A has no launcher-observed Revit exit or exit code after detachment, which remains unknown. |
| Saving, logging and file/deployment preservation | Supported within bounded evidence | The owner confirms closing both models without saving and no save/error prompts. Each session has three IsModified=false snapshots and clean footer counts. All source/copy/deployment/SDK/launcher fingerprints and prior evidence checks below pass. These observations do not establish universal non-mutation or total overhead acceptance. |

The independent final stream checks found schema-1 records, matching saved
session/producer/native identities, unique event IDs, contiguous stream and
callback sequences, compatible 10,000,000 Hz QPC clocks, correct lifecycle
ordering and matching closing-event/document identities. Each observer footer
reconciles ten offered/accepted/persisted data observations, zero drops/snapshot
errors, no writer fault and no stream-limit exhaustion. Launcher footer counts
also reconcile. Earlier checkpoint stream snapshots match prefixes of the final
streams. The owner's earlier uploaded-copy description is distinct from this
fresh local capture; it does not imply that shutdown observations were lost.

| Session alias | Final launcher / observer sequence | Opening-event interval (ms) | Post-open idle delay (ms) | Final report |
| --- | --- | --- | --- | --- |
| R2S1a | 146 / 280 | 10,865.0748 | 1,785.2262 | Incomplete, non-provisional; missing_endpoint and monitor_detached. Revit exit code unknown. |
| R2S1b | 225 / 227 | 6,995.5683 | 1,132.4542 | Complete, non-provisional; monitored Revit exit 0. |

All reported startup/opening/idle intervals were checked against their QPC
endpoints. They are not external UI timings, an A/B performance comparison or
evidence of acceleration. A's old provisional 146/136 report was preserved
before regenerating only its JSON/Markdown reports; that report command returned
0, separate from original launcher exit 130. B's existing report already covered
its final streams and was preserved unchanged. No raw source stream was changed.

The original R2 packet's 117 files, eight prior sessions / 40 files, all 23
protected fingerprints, registration inventory and bundle allowlist remain
unchanged. All 19 immutable helper/config/binary hashes match. One entry in the
wider preparation manifest differs: the generated native.py bytecode cache;
its timestamp/size header and code match the verified source. This is documented
without altering the original manifest, source or helper files.

Both supplemental processes have ended. Do not invoke the former resume commands
against another process or restart either launcher to fill this run's gaps.
Concrete paired non-editing UI actions and the A-first/B-still-open response
sequence require a separately authorized future host check. Original R2 findings,
H1-H4, B01 and N01/S-N1 remain intact. **The supplemental workflow remains
partial/pending; overall M1 host acceptance remains pending.**

#### Focused R2S2a/R2S2b preparation: remaining responses and closure order (2026-11-10)

Historical preparation record only. The run was later performed; use the
2026-11-16 reconciliation below for current status. Do not resume its old scripts.

**Prepared, not run; R2 remains partial/pending.** This follow-up does not
relabel either historical run. Original R2 supports detach/native separation
but lacks A's model opening. R2S1 supports both assigned openings/idle, distinct
native/window/session bindings, shell exits 130/0 and final shutdowns. It does
not support concrete selection responses or the A-first/B-still-open sequence.

One new private shared packet contains fully resolved Terminal A, Terminal B
and guided Checks scripts, new run IDs R2S2a/R2S2b and exclusive exit-file
creation. Both terminals use that same packet. Reuse of the original distinct
disposable copies is supported by unchanged full fingerprints and prior
Revit-2025/local/non-workshared qualification. The source is untouched.
Registration, receipt, bundle inventory/hashes and unrelated add-ins remain
unchanged. No new model preparation or deployment is required.

The initial preparation found an existing Revit process and correctly blocked
readiness; that failed attempt is preserved. After the owner confirmed closure,
the same packet's read-only finalizer succeeded at **2026-11-10 14:22:38 UTC**.
Both native inventories found no Revit/product monitors, including the recheck
immediately before readiness publication. All 23 protected fingerprints,
21 immutable helper/config/reference hashes, historical packets and all ten
existing sessions / 50 files match. The baseline records 20 existing journals
with their hashes, sizes and creation/last-write timestamps, so the upcoming
run must be associated using new native/session/journal evidence.

**Closed-process baseline ready; host run unperformed.** The existing shared
packet now contains READY and session/journal/process inventories. Its 35
pre-finalization files, including the earlier blocker, are unchanged. No second
packet was initialized. The launch wrappers independently recheck the baseline
and use one-use reservations. No launch reservation, exit file or new diagnostic
session was created, and no Revit launch occurred during finalization.

Use the new private packet's commands; do not run the ended R2/R2S1 wrappers or
initialize another packet. Start Checks first and follow this exact order:

1. Start **A only** on the Checks prompt. Bind its new session to native PID
   **and exact creation time**, then identify its window title/HWND. Open only
   its assigned copy from inside that window. Verify the exact path in its
   uniquely associated journal, matched successful opening and qualifying idle.
   B's launch remains gated until these checks pass.
2. Start B while A's **same model remains open**. Identify B independently,
   open only its assigned copy and verify equivalent evidence. Capture distinct
   simultaneous processes, model windows and monitor bindings. These opening
   checks are controls for attribution in new instances, not repetition to
   replace the already supported R2S1 opening results.
3. Detach **only A's launcher**. Record its immediate actual shell status
   (expected 130); verify both original Revit processes still live, A's monitor
   ended and B's same monitor remains. B must remain monitored through exit.
4. Identify A's model window. Single-click an existing visible element,
   **see its highlight**, press **Esc**, and **see the selection clear**.
   Record the selected element, each actual step/visible response, correct
   window confirmation, any edits and any unexpected behavior.
5. Identify B's model window and repeat exactly that action. **Keep B's model
   open.** Store native/window/foreground attribution separately from the
   operator's account. An unperformed action, uncertainty, missing highlight or
   clearing, or unexpected behavior prevents the gate from passing; a heartbeat or foreground sample never
   establishes responsiveness.
6. Reidentify A immediately before instructing its normal **application exit**,
   without saving. Returning A to Home by closing only its project is
   insufficient. Do not instruct B project closure. Verify the original A
   native process has exited, then capture A shutdown/closure and confirm B's
   same model is still open with its same monitor.
7. Only after that native exit gate, repeat selection/highlight/Esc/clear in
   B's **same still-open model** and record the actual visible response.
8. Only after that response gate passes, instruct B closure without saving
   and normal application exit. Retain its monitor until its actual exit status
   is recorded (expected 0). Capture final raw streams and existing reports
   before deriving private reports; inspect document closure, observer shutdown,
   durable stream ends, logging health and unchanged fingerprints.

The private helper samples foreground attribution for 30 seconds per action.
This is an attribution window, not a response-time measurement or overhead test.
Explicit operator observations remain essential. Failure creates a new retained
attempt record and prints the precise next action. No automatic restart/retry,
window focusing, input injection, process termination or report overwrite occurs.
A still-live A must finish normal exit through its identified application window;
B stays open while that is resolved. If the actual response/order/evidence is
uncertain, preserve it for review rather than inventing a pass or restarting.

Offline preparation checks validate Bash/Python syntax, reject the two vague
historical UI accounts, reject missing/uncertain action steps and insufficient
window attribution, and refuse premature closure gates. Protected fingerprints
and immutable prior-packet hashes are verified. These are helper checks, not
new Revit host evidence. Product runtime/build/deployment remain unchanged.

After the owner-run capture, reconcile **R2 subcriteria separately**: attribute
the three concrete action observations and A-exit-before-B-response sequence
to this new run, reuse supported historical isolation/detach/closure evidence,
and retain the limitations of each earlier run. A's launcher-observed Revit exit
code stays unknown after detachment. A satisfied private checkpoint is not
automatic R2 acceptance; review its evidence. Overall M1 host acceptance,
bounded non-mutation scope and R6 performance/overhead acceptance remain separate.

#### R2S2 reconciliation and input diagnosis (2026-11-16)

**R2 remains partial/pending; no final Checks result is fabricated.** A separate
private reconciliation folder preserves the original packet, review ZIP,
failed gates and operator answers. Both original Revit/monitor identities were
queried using the saved PID and exact creation time and were absent. Two reads
five seconds apart found identical session metadata, streams and saved reports;
both streams have durable ends. This is current absence evidence, not a
retrospective timestamp for A's native exit during the run.

A's provisional JSON/Markdown reports were copied before the authorized CLI
report command. It returned 0 and produced boundaries **110/530**, incomplete
and non-provisional, with missing_endpoint and monitor_detached. A's Revit exit
code remains unknown. B's existing **479/486 complete** report and both sessions'
raw streams are unchanged. Both observer streams contain successful document
closure, application closing, observer shutdown and stream_end; health reports
zero drops/snapshot errors and no writer/limit failure. Earlier successful
openings and qualifying idle remain supported; idle is only a readiness proxy.

The **delayed comparison**, captured at **2026-11-16 10:43:43.173949 UTC**, matches
all 23 baseline fingerprints (source/copies, deployment and development/runtime
files), including SHA-256, size, last-write/creation metadata and file identity.
Registration and bundle inventories match. This is not an immediate post-run
check and does not prove continuous non-mutation or attribute any intervening
activity to R2S2. No differences required causal investigation.

A read-only recheck at **2026-11-16 11:36:48.832035 UTC** again matched all 23
fingerprints and both inventories. Original native identities remained absent,
and five-second samples confirmed unchanged stable streams and current reports.
A's already-final report was not regenerated; its preserved provisional backup,
B's report, original packet/ZIP, failed answers and helper revision are intact.
The existing offline input-test results remain applicable to the unchanged
revision; no new host run or duplicate gate result was created.

| R2S2 subcriterion | Supported result / unresolved limit |
| --- | --- |
| Both assigned openings, exact concurrent bindings and detachment | Supported by existing journals/events/native captures; actual launcher exits A=130, B=0. A's native exit code is unknown; B's monitored Revit exit is 0. |
| select-A | Partial operator evidence; both gates remain failed. First account says pipe selection, highlight, Esc and clearing, with blank correctWindow; second also has blank performedSelection and element=yes. Foreground samples number 29/33, but do not supply missing confirmation. |
| select-B and select-B-after-A | Missing; no attributable operator response records. |
| A exit while B remained open/responding | Unverified. A document closure/observer end precede B document closing, but no a-exited native checkpoint or subsequent B response exists. |
| Final observer/report evidence | Shutdown streams supported; A report now current but expected incomplete after detach. B report preserved. No final Checks gate/result exists. |
| Fixture/deployment preservation | Delayed fingerprints match; immediate post-run comparison and operator closure/save-prompt account remain absent. |

**Verified input defect:** the original helper accepts each input().strip()
value without immediate validation, advances on blanks/invalid choices, and
checks the assembled dictionary afterward. The element field accepts yes as
free text. Replaying the exact original answer-assignment code offline with
supplied blank lines reproduces both historical dictionaries. This proves a
failure-handling weakness, not the origin of those historical blank lines.

The original questions had no numbered field labels, and no timestamped
prompt/keystroke or raw-input transcript was saved. Its Bash workflow Enter
prompt, Python capture
Enter prompt and timed wait before the observation questions could contribute
to confusion or queued input. No keystroke/terminal-mode transcript establishes
whether that occurred. A stdin/CRLF transport defect is **not established**;
controlled CRLF tests did not create extra blanks. EOF is distinct: the old
input call raises EOFError and cannot finish that dictionary. The two completed
historical dictionaries therefore do not demonstrate EOF. Operator intent is
not retroactively reconstructed.

A **separate private helper revision** labels/ numbers every question and
accepted answer; immediately re-prompts blank/invalid required input; accepts
no and unknown as negative/uncertain observations; and retains raw rejected
entries. Legacy uncertain is normalized to unknown with the raw input retained.
A bare yes is rejected as an element description. EOF records a partial account
and explicitly stops; it never implies success. Window attribution stays
separate from operator responses. Python owns readiness and observations within
each checkpoint; an explicit ready replaces Enter-only advancement. No input
flush discards responses. No original helper, manifest, gate or answer changed.

Eight focused offline tests passed, including preservation of partial EOF input
through the actual revised checkpoint's finally block. Controlled Git Bash/
Python CRLF and invalid-input probes retained field alignment; EOF returned 2
with partial answers. Python compilation, Bash syntax and an unconfigured
revision guard passed. These are input checks, not a new Revit host test.
The revision has no live configuration, READY marker or launch wrappers and is
not attached to the ended R2S2 run.

**Smallest remaining host check, not started:** later prepare one fresh pair
using the qualified copies and corrected prompts. Opening/idle/identity checks
are setup controls only. Detach A only, record the concrete selection/highlight/
Esc/clear response with explicit window confirmation in A and B, keep B's same
model open, exit A normally without saving, and verify original PID plus creation
time gone. Then record the same concrete response in B before closing it without
saving with its monitor active. Capture immediate AFTER fingerprints and actual
exits. Do not repeat passed standalone startup, dormancy, opening or broader M1
cases. All original R2/R2S1/R2S2 limitations remain recorded; overall M1 and
performance/overhead acceptance stay pending.

#### R2S3 packet preparation: historical record (2026-11-16)

The following describes preparation only. The interrupted run and current
status are reconciled in the next subsection; do not restart this packet.

One shared private packet was created after checking for an existing R2S3
configuration; none was found. New run IDs are R2S3a/R2S3b. Exact resolved
commands are supplied privately for Checks, Terminal A, Terminal B and
collect-final. Do not initialize another packet or reuse old exit files.

**Start order: Checks -> A when prompted -> B when prompted.** Checks entry is
required by A's preflight; B requires A's assigned opening/qualifying-idle gate.
Use the existing R2a copy in A and R2b copy in B, opening each from inside its
identified native window. Preserve exact PID/creation-time/session/window
bindings. Once both models are open, detach only A and retain its actual exit
status. Record selection/highlight/Esc/clearing separately in each attributed
window. Keep B's same model open while A exits through its application window;
verify original A native exit before B's third selection response. Only then
close B without saving with its launcher monitoring through normal exit.

The existing corrected input component and prior offline results are reused.
No old gate or answer is repaired. The new collection path is independent of
gates: it captures immediately when invoked, including missing/failed
checkpoints, before deriving private reports. It never promotes incomplete
evidence into a pass. No source report is overwritten.

- Checks captures automatically on failure, EOF, interruption and exit.
- The final phase captures preservation evidence before strict validation;
  the exit capture includes the resulting final Checks record when available.
- After an interrupted run, the standalone collect-final command is always
  available. It can capture while instances are live (explicitly provisional)
  and again after their normal closure/monitor completion, without relaunching.
- Each collection has a unique folder, raw/saved-report copies, derived JSON/
  Markdown reports, native identity/stability records, checkpoint/operator
  records, bound journals and timed preservation results. Missing or ambiguous
  associations remain explicit; no latest-session/journal fallback is used.
- Capture times are recorded. Collection after a delay is not retrospectively
  described as immediate. Detached A's Revit exit code remains unknown.

Closed-process readiness passed at **2026-11-16 12:16:36 UTC** after the owner
closed the pre-existing Revit instance. There is no concrete readiness blocker.
All 23 protected fingerprints and the registration/receipt/bundle checks match;
the baseline includes 12 existing sessions / 60 files and 18 journals. Earlier
packets, review ZIP, reconciliation and corrected-helper sources are preserved.

Only new configuration/capture wiring was validated: start-order guards,
automatic capture after a Checks failure, and synthetic collector cases with
missing gates/logs, a changed fingerprint and ended/unknown/live native-query
adapters. These retain raw evidence and generate private JSON/Markdown without
host operations or source writes. The private report formatter built with the
existing SDK and Core with zero warnings/errors; Bash/Python syntax passed.
The completed helper diagnosis/input suite and product tests were not rerun.

No R2S3 host phase was executed during preparation. Actual responsiveness,
closure ordering and final run evidence remain pending; R2 acceptance is
separate from overall M1 and performance/overhead acceptance.

#### R2S3 interrupted run and collector diagnosis (2026-11-16)

**R2 remains partial. No final Checks pass or missing UI observation is inferred.**
The supplied final capture and all original R2/R2S1/R2S2 evidence remain intact.
New native probes, source/report snapshots, delayed fingerprints, traceback,
private helper revision and offline results are stored separately outside Git.

| R2S3 subcriterion | Supported result / remaining limitation |
| --- | --- |
| A process/session/window | Exact original native creation identity matched. The saved Home window was visible, minimized and enabled, corroborating the owner's confirmation. **a-window failed because it was minimized**, not disabled. The historical generic error is preserved. |
| Start order / B | Checks-start and prelaunch-A passed. prelaunch-B failed because a-open was missing. No guarded B launch, binding, session or actual exit status is recorded. |
| Models and responses | No document opening/idle or selection/highlight/Esc response is recorded. The operator questionnaire was not reached; this is distinct from the R2S2 input defect. No concurrent two-model, B-after-A or closure-order criterion is satisfied here. |
| A detachment | The recorded actual launcher exit is **130**, with monitor_detached and launcher stream_end. Observer records continued afterward, which is activity evidence only, not UI responsiveness. |
| Final shutdown / identity | Application closing 535, observer shutdown 537 and observer stream_end 538 are durable. Independent exact-creation-time and signaled-handle probes establish original A exit; PID existence or error 31 alone does not. |
| Final report / health | A is **275/538, non-provisional, incomplete**: missing_endpoint and monitor_detached. Both streams are contiguous with matching identities and durable ends; final health records have no drops, snapshot errors, writer fault or limit exhaustion. Launcher-observed Revit exit/code stays unknown. |
| Preservation / journals | The original capture's 14:20:21 UTC comparison and the delayed reconciliation comparison at 14:38:57 UTC each match 23 protected fingerprints plus registration/bundle inventories. No saved journal binding/fixture association exists; this gap stays explicit. |
| Overall result | Interrupted, partial. Original failed gates and missing B/response/final evidence remain unchanged. Prior accepted scopes are preserved; overall M1 and overhead acceptance remain pending. |

**Confirmed collector defect.** The unchanged private native helper calls
GetProcessTimes, GetExitCodeProcess, QueryFullProcessImageNameW, then
WaitForSingleObject. The image query raises WinError 31 before it can return
identity or perform the wait; collect_final catches the exception and records
unverified. A replay saved the traceback at that exact image-query line.

Independent, individually recorded queries at **14:38:20 and 14:38:25 UTC**
found the original creation FILETIME unchanged and WaitForSingleObject=0.
GetProcessTimes/GetExitCodeProcess succeeded; only QueryFullProcessImageNameW
failed with error 31. The OS-reported exit timestamp is
**14:20:18.1156431 UTC**. Thus the original process is conclusively ended,
without treating a reused PID or image-query error as exit. The reason Windows
could not supply the image path is not established; the generic error message
is not evidence of hardware failure or a Revit crash.

All five source files were stable across five seconds. The session's provisional
275/259 report and the collection's provisional 275/538 report were preserved
before the existing CLI report command ran successfully (exit 0). It produced
the final 275/538 report at **14:38:58 UTC**. Independent native exit metadata
does not replace the missing launcher-observed Revit exit. There are no model
events, so no opening interval or model non-mutation result is added.

**Separate correction, verified offline.** Private revision 3 keeps each failed
query's name/error and retains successful creation/wait evidence. Image and
exit-code metadata failures cannot erase conclusive identity/liveness; failed
creation/wait checks remain unverified, and differing creation times remain PID
reuse. An unavailable image still refuses the existing strict live-image gate.
The original helpers and integrity manifests were not replaced.

Ten focused offline tests passed. Coverage includes image error 31 on exited
and live processes, exact timestamp/PID-reuse handling, inaccessible/absent
processes, failed identity/wait/exit-code queries and handle closure. The
unchanged collector and real Core snapshot formatter were exercised with
ended/unknown/reused adapters and copied ended-session data: reports preserve
unknown launcher exit evidence, originals stay unchanged, missing gates stay
missing. No Revit process, deployment or runtime was changed.

**Remaining concrete gap:** this ended, model-free attempt has no live checkpoint
to resume. Attributable A/B selection responses after detachment and B's response
with the same model open after verified native A exit are still missing across
the R2 evidence. Any later authorized preparation must use the corrected query
and restore the specifically identified minimized window before its window gate.
No new host run or fresh host packet is prepared by this reconciliation.

#### R2S4 preparation: sequential remaining checks (2026-11-16)

**Prepared/unperformed. R2 remains partial; overall M1 acceptance remains pending.**
The fresh shared packet has new R2S4a/R2S4b identifiers and preserves every
earlier evidence root. Actual source files were located and their recorded
hashes verified: R2S2 revision 2 supplies validated question handling; R2S3
revision 3 supplies corrected native identity/exit handling. The configured
imports use those byte-identical files. Earlier test results were reused.

The private runbook contains complete resolved commands. Only Checks is the
entry command; it displays Terminal A when needed and Terminal B only after
A's assigned opening/idle gate passes. The bounded scenario is unchanged:

1. Identify A and verify its assigned model/journal/opening/idle; leave A monitored.
2. Identify B and verify its assigned model while A stays open; leave both monitored.
3. Only now give A's detachment instruction; record actual exit and verify both
   original processes survive while B remains monitored.
4. Attribute and record selection/highlight/Esc/clearing separately in A and B.
5. Identify A for normal application exit without saving; verify exact native
   exit while B's same model stays open and monitored.
6. Attribute B's subsequent selection response. Only then permit B closure
   without saving, normal monitored exit and immediate final collection.

Prompts show only the current action. The early CLI detachment banner is retained
in a private raw log but replaced on screen with a monitoring instruction.
The wrapper captures the direct foreground CLI exit before waiting for its
separate log viewer; it does not wait for a pipe held by a continuing child.
The display layer changes no product behavior or session data.

A minimized/enabled window gets an exact existing-window restore instruction and
a same-phase recheck command. Retry revalidates the same session, native identity
and required monitors; it never relaunches. A disabled window is a separate
failure requiring owned-dialog evidence/review. All failed attempts remain.
Input no/unknown/EOF never becomes success. Window attribution remains separate
from operator-observed responses. Independent final collection remains available
after any interruption and never promotes missing gates.

Closed-process readiness passed at **2026-11-16 15:18:41 UTC**. All 23 protected
fingerprints and registration/receipt/bundle checks match. The baseline includes
13 sessions / 65 files and 19 journals; 51 immutable helper/config/reference files
are hashed. Reused fixtures retain their recorded qualification and identities.
Prior R2S3 reconciliation and earlier packets are unchanged.

Focused offline checks cover fix wiring, minimized/disabled/restored windows,
phase-only guidance and actual injected CLI exits 130/0 with raw-banner retention.
Python/Bash syntax and preservation checks passed. The existing input/native test
suites, product build and completed reconciliation were not repeated. No host
gate, launch reservation or Revit launch occurred during preparation. These
checks establish packet readiness, not R2 or performance acceptance.

#### R2S4 failed select-A: live-session review (2026-11-16)

**Checkpoint failed; R2 remains partial.** Preserve the original answers, raw
foreground list, assessment, collection and failed result. A separate private
review holds copies and read-only native/window/document evidence. Neither
selection nor any later checkpoint was performed during review.

| Runtime requirement | Expected | Observed |
| --- | --- | --- |
| Operator response | Correct window, selection, highlight, Esc and clearing confirmed; concrete element; no edits/unexpected behavior | Complete: all five yes, Pipe, edits no, unexpected none. An invalid "yea" was re-prompted and answered yes. |
| Exact native identity before/after | Same original live A process | True, with exact creation-time matches. |
| Matching foreground samples | At least 8 samples of A's exact target HWND and assigned-model title, after A-PID filtering | **0; raw list empty. This is the failing clause.** |
| Same document remains open | Same session-local document lifetime after the response | True in selection assessment and both recorded snapshots. |

The 30-second sampling window was **15:51:26.987299-15:51:57.034536 UTC**.
The already-saved A journal records a pipe selection at **15:51:03.400 UTC**
and accelerator cancel at **15:51:05.402 UTC**, converting with the recorded
UTC+1 journal offset. Those actions precede the readiness answer and capture.
They support the earlier operator account; they do not populate missing timed
foreground samples or independently establish the observed highlight/clearing.

No wrong-HWND sample was rejected from the saved list: it is empty before
the HWND/title match. native.foreground returns nothing when no foreground
window is available or its PID differs; those rejected observations and API
errors are not recorded. Therefore the historical foreground window, reason
for acting early, and precise cause of zero observations are not inferred.
There is no demonstrated input-helper failure.

The attribution JSON was persisted before sameDocumentStillOpen was added
to the in-memory object. The separate assessment records true and the same
document is present before/after. That missing serialized field is not an
additional failed runtime condition and must not be silently rewritten.

At read-only review, both original native identities remained live, both same
model windows were visible/enabled/unminimized, and their document lifetimes
had no closure. A's monitor was absent with actual launcher exit 130; B's
original monitor remained live with no final exit value. No model/window
interaction was performed. Existing reports were copied only, not regenerated.

**Recovery boundary:** there is no non-repeating command that can satisfy the
original timed foreground predicate retrospectively. Merely bringing A forward
now cannot attribute the earlier action, and rerunning Checks select-A repeats
selection and questions. Under the present no-repeat instruction, leave both
models open and B monitoring; retain the failed gate. A later explicitly
authorized retry could be limited to this same select-A phase and sessions,
after typing ready before the action. No full rerun, gate bypass, replacement
answer, helper change or new host action is authorized by this review.

#### Authorized select-A retry preparation (2026-11-18)

The owner authorized **one new timed select-A retry in the existing R2S4
sessions**. The historical failed attempt and its answers remain unchanged;
nothing is passed retrospectively. A fresh read-only check matched both original
native creation times and the same open document lifetimes, with B's original
monitor still active. Both model windows are enabled/unminimized. Current streams
are contiguous, identity-consistent and healthy; the 10:33:01 UTC health check
found active records under five seconds old using compatible QPC readings.
A's detached launcher end is preserved, not subjected to a live-writer age check.

The original helper did not explicitly announce active sampling and omitted
unmatched/unavailable foreground polls. A separate private select-A-v2 revision
now provides the following sequence without replacing the original helper:

1. Checks identifies A and revalidates both sessions/lifetimes and B monitoring.
   Stay in Checks and type ready to arm; do not act yet.
2. After the explicit **FOREGROUND CAPTURE ACTIVE** announcement, switch to the
   identified A model window and perform selection/highlight/Esc/clearing.
3. Keep A foreground for the remainder of the **30-second** capture.
4. After **FOREGROUND CAPTURE FINISHED**, return to Checks and answer only for
   the new action. If Checks is hidden, wait at least 35 seconds from ACTIVE.
5. Stop after the select-A result. The wrapper does not advance to B or closure.

Each 250 ms poll is retained as matched, unmatched or unavailable with reason.
Matching still requires the exact original A PID, target HWND and assigned-model
title. Different/owned windows are not substituted. The minimum remains eight
matching samples, exact before/after native identity and unchanged document
lifetime, together with the required concrete operator responses. Window samples
do not establish visual responsiveness independently.

The revision binds exact existing sessions, validates original/helper hashes,
and creates an exclusive capture-start marker for the single authorized retry.
Interrupted capture or partial answers cannot pass or trigger an automatic
repeat. Preflight failure leaves the action unperformed. A successful new
attempt may create a normal select-A gate referring only to its new evidence.
Original reports/answers/failed gates are preserved. Independent final collection
remains available from the original packet.

Four focused offline checks and Python/Bash syntax passed. The real retry was
not executed, and no launcher/model/runtime/deployment change occurred. R2 and
overall M1 host acceptance remain pending.

#### R2S4 closure and R2S5 preparation (2026-11-18)

At 10:35 UTC the original A and B processes and B's monitor matched their
creation times. Both documents subsequently closed successfully. B's document
closed before A's observer shut down. Both observer streams ended, and B's
monitor recorded Revit exit 0. A's Revit exit code remains unknown after detach.
The 10:43 retry preflight found all three PIDs absent. Capture never started.
The original selection answers, failed gate and unconsumed reservation are
preserved. R2S4 remains partial.

R2S5 uses one fresh shared packet and two fresh launcher-created sessions.
Checks guides one checkpoint at a time. At each selection checkpoint, stay
in Checks until **FOREGROUND CAPTURE ACTIVE**. Select an existing element in
the named model window, observe highlighting, press Esc, observe clearing and
keep that window foreground for the remainder of the 30 seconds. Return after
**FOREGROUND CAPTURE FINISHED** to record the response. The sampler records
matching, unmatched and unavailable polls. Each gate requires at least eight
exact matches and the operator's completed response.

After both initial selections pass, Checks identifies A by window, native
creation time and session for normal application exit without saving. Verification
of original A exit, B's original opening/document lifetime and B's active monitor
precedes the final B selection prompt. Its successful completion gates the B
closure instruction. Keep B monitored through normal exit and final collection.

Six offline checks passed. Closed-process readiness passed at 10:56 UTC.

#### R2S5 offline reconciliation

**R2 host behavior passed for the two assigned local fixtures.** Each
creation-time-bound journal contained its own fixture path. The two sessions
each contain one successfully matched opening and qualifying idle. The four
streams contain only their bound producer identities, with consecutive
sequences through their end markers.

| Checkpoint | Exact foreground matches / unmatched / unavailable | Operator observation |
| --- | --- | --- |
| Select A after detach | 84 / 36 / 0 | Selected a pipe in A, saw it highlight, pressed Esc and saw it clear. |
| Select B after detach | 97 / 23 / 0 | Reported the same action and visible response in B. |
| Select B after native A exit | 103 / 17 / 0 | Repeated the action and saw the highlight clear in the same B model window. |

Each completed 30-second capture contains 120 polls and required eight exact
matches. Recounting the samples against the bound PID, window handle and model
title agrees with all three gates. Native creation identity and document
continuity were checked around capture. The three separate answer records
confirm the intended window and report no edits or unexpected behavior.

At the A-exit checkpoint the previously bound A PID was absent. B still had its
original window and live monitor with the same creation time. Its document ID
and opening, completion and idle references agree with the final B stream and
report. The third capture followed that checkpoint. B started closing only after
the third response. Both closure records say normal close, no save and no prompt.
Both streams of each session ended, with successful document closure and
observer shutdown in each observer stream. Terminal health recorded zero drops
or snapshot errors and no writer fault or limit reached. The final collection's
derived reports are non-provisional. A ends at launcher/observer sequences
650/721, incomplete after detachment (launcher 130, Revit exit unknown).
B ends at 191/187, complete (launcher 0, observed Revit exit 0).

**Historical evidence preservation failed against R2S5 readiness.** The
10:56 UTC readiness check verified the historical hashes for files then present.
It separately recorded two older absences, the original R2 final report-command
stderr file and an R2S1 reader build marker (`.Up2Date`). Neither appears in
the 11 paths below. Each of these 11 had the empty-file SHA-256 in the R2S1
review inventories, the R2S2–R2S4 historical inventories and the active R2S5
baseline. The two final collections flagged exactly these paths. The offline
file check found all 11 absent.

| R2S1 record | Missing files | Count |
| --- | --- | ---: |
| A opening and B prelaunch | A's `reader.stderr.txt` in each attempt | 2 |
| Both open and after detach | A's and B's `reader.stderr.txt` in each attempt | 4 |
| UI-A and UI-B | A's and B's `reader.stderr.txt` in each attempt | 4 |
| Final review | `A-report-command.stderr.txt` | 1 |

The first collection recorded the differences by 13:18:17 UTC. The precise
time, actor and cause between readiness and that collection are unknown.
The other 247 listed R2S1 files and all listed files in the other ten historical
roots matched at final collection, including all 297 R2S4 files. Separately,
all 23 protected fixture, deployment and tool fingerprints matched, as did
the registration and bundle inventories.

**Formal final checkpoint failed.** Attempt `final-20261118T131743Z-6f49e8`
recorded normal B
closure, completed shutdown and monitor-end checks for both roles, an empty
Revit/monitor inventory and the protected-file comparison. Hashing R2S1's
final-review `A-report-command.stderr.txt` raised `FileNotFoundError`. This
stopped the historical scan before the two session assertions or the write of
`review-boundaries.json`. There is no final pass marker.

Independent collection `20261118T131830Z-9f2c8d71` completed the historical scan, bound
exactly A and B and reported no unassigned new sessions. All 85 files in its
hash manifest verified offline. At 13:28 UTC a separate read of session storage
found all 75 readiness files across 15 prior sessions hash-identical and the
directory set equal to those 15 plus the two bound R2S5 sessions. These checks
support both skipped predicates at the stated observation times. The failed
attempt, its missing output and the earlier run verdicts retain their original
status. Overall M1 host acceptance remains pending. External A/B/C overhead
and performance gains were not evaluated here.

### 4. R3 — invalid correlation and missing registration, isolated cases

Use fresh GUIDs/nonces and only newly created diagnostic test directories.
Never alter an existing real session or reuse its ID/nonce. For the invalid
case, prepare and review a schema-1 descriptor with default limits/deadlines,
a fresh ID and nonce A in its new session directory; use a different valid
64-hex nonce B in the child environment. A copied schema template must be
sanitized to a fresh test identity; it is deliberately invalid correlation,
not a claimed real process measurement. Preserve its hash before and after.

For the timeout case use a second fresh ID whose session directory does not
exist; do not create a descriptor for it. A prepared direct-launch pattern
for that case is:

```bash
negative_id="$(python -c 'import uuid; print(uuid.uuid4())')"
negative_nonce="$(python -c 'import secrets; print(secrets.token_hex(32))')"
[[ ! -e "$sessions_dir/$negative_id" ]] || exit 1
[[ ! -e "$evidence_dir/R3-timeout.id.txt" && ! -e "$evidence_dir/R3-timeout.exit.txt" ]] || exit 1
printf '%s\n' "$negative_id" > "$evidence_dir/R3-timeout.id.txt"
if env BIMCODE_REVIT_LAUNCH_SESSION="$negative_id" \
    BIMCODE_REVIT_LAUNCH_NONCE="$negative_nonce" "$revit_exe"; then
    direct_exit=0
else
    direct_exit=$?
fi
printf 'Direct Revit exit: %s\n' "$direct_exit" > "$evidence_dir/R3-timeout.exit.txt"
```

For the reviewed invalid-descriptor case use that same `env` pattern with its
new ID and nonce B. These are child-only variables; do not export them globally.
No model needs to be opened. Reach Home, remain available at least 15 seconds
after affirmative product startup, interact normally and close. Check the
journal establishes product loading; existing sessions must remain unchanged
and no observer observations may be persisted for either rejected test.
Record the invalid descriptor's unchanged bytes and the absent-directory case.

This is bounded rejection/non-interference evidence. The product intentionally
does not persist a rejection acknowledgement, so journal loading plus no files
does not independently measure the exact ten-second worker deadline or prove
an in-memory subscription list. Reuse source/automatic timeout evidence for
those limits; do not fabricate a host timing result or a report for a nonexistent
session. Missing safe descriptor preparation leaves that subcase unverified.

### 5. R4 and R5 — retain explicit event-order and fault capability gates

For R4, use only an already designated disposable fixture/workflow known to
offer a safe, distinct failed opening route. Do not corrupt a file, deny access
to production files, add a cancellation add-in or force undocumented outcomes.
H1 already covers its cancelled/unidentified outcome. Record actual events,
API status and unknown durations; a rejection before the opening events does
not prove a failed DocumentOpened callback.

During a suitable remaining functional run, attempt normal document closure
before its qualifying idle only if the UI permits. Inspect the actual event
order. If idle preceded closure, this did not exercise close-before-idle.
Do not loop indefinitely or alter event frequency. A real closure-first case
must leave that lifetime's proxy unobserved, with no later transfer to another
document. Current commands cannot deterministically create this ordering;
if unavailable, retain unverified host status with the automatic test evidence.

For R5, stop until a reviewed, separately authorized product-specific fault
method exists in an isolated Windows/Revit test environment. It must target
this observer's writer, record the fault boundary, preserve fixture/other
application access and be reversible. There is no existing `--fail-logging`
command or safe live-writer injector to invoke. Do not fill the workstation
disk, change quotas/ACLs, redirect Revit data, or disrupt other add-ins to make
this row pass. A future safe test must show normal Revit interaction after the
fault and an incomplete report (possibly missing/stale/footer evidence rather
than a durable fault record), without attributing a crash cause. Record the
specific fault and restoration; synthetic disk-full tests do not close this
host gate. This capability gap is not authorization to implement a new injector.

### 6. R6 — registration controls and independent A/B/C overhead

| Condition | Product registration | Collection and launch route |
| --- | --- | --- |
| A | Product manifest inactive/absent; bundles retained | None; direct Revit launch |
| B | Starting verified product bundle registered | Dormant; direct Revit launch without correlation variables |
| C | Same verified product bundle registered | Active; existing CLI launches one child, no model argument |

A versus B measures loading/dormant overhead; B versus C measures collection
**plus the launcher workflow**; A versus C measures combined overhead. Do not
attribute B/C differences solely to callbacks. This is M1 instrumentation
qualification, not a performance optimization experiment.

**Guarded registration transitions.** The previously reviewed starting state
was active; freshly verify it in step 1. With every Revit instance closed,
preview removal, inspect it, then apply only for condition A:

```bash
bash scripts/remove-addin.sh
# After review, only in the authorized host task:
bash scripts/remove-addin.sh --apply
```

Verify product manifest absence, inactive receipt and retained unchanged bundle;
unrelated registrations and diagnostic evidence must remain intact. To return
from that inactive receipt to its **current owned bundle**, preview and apply:

```bash
bash scripts/deploy-addin.sh --rollback
# Only after confirming the receipt is inactive and targets the starting bundle:
bash scripts/deploy-addin.sh --rollback --apply
```

Do not run `--rollback` while active: then it selects `Previous` instead.
Do not use an ordinary deploy of potentially changed Release output during
this comparison. After restoration verify active flag, current bundle ID,
manifest/class/AddInId and assembly hashes against the starting packet.

**Restoration capability limit:** current code restores registration/bundle
identity but sets `Previous` to the pre-restore `Current`. Receipt bytes/history
therefore need not equal the starting receipt, and new owned backup records
remain. There is no guarded command for exact receipt/history restoration.
Do not restore it by manually overwriting owned files. If exact metadata
restoration is required, this is a blocker to resolve in a separately
authorized task **before** toggling registration; do not promise full byte
restoration. The run record must disclose this limitation.

For A and B use the identical direct launch command, with variables removed
only for that child; for C use the step-2 CLI command and retain the monitor:

```bash
# Assign a fresh run_id for each first run or set/condition before timing.
[[ ! -e "$evidence_dir/$run_id.exit.txt" ]] || exit 1
if env -u BIMCODE_REVIT_LAUNCH_SESSION -u BIMCODE_REVIT_LAUNCH_NONCE "$revit_exe"; then
    direct_exit=0
else
    direct_exit=$?
fi
printf 'Direct Revit exit: %s\n' "$direct_exit" > "$evidence_dir/$run_id.exit.txt"
```

**External endpoints, fixed before data collection.** Use the same physical
machine, display/refresh configuration, prepared terminal and operator workflow
for all conditions. Record screen and the initiating input on one independent
timebase; prefer an external recorder to avoid changing workstation load.
No suitable recorder/resolution has yet been qualified. Product QPC, initialization,
idle and journal times are supporting evidence only, never substitutes for A/B/C.

| Interval | Common start across A/B/C | Common externally visible end |
| --- | --- | --- |
| Startup workflow | Visible Enter-key action submitting the already prepared launch command; exclude typing | First frame of a continuous 0.5-second span in which the predefined Home region and Open control are fully drawn, no startup overlay/busy indicator covers them; confirm normal interaction afterward |
| Model opening | Visible final Open/Enter action after the same fixture has already been selected in the same Revit UI | First frame of a continuous 0.5-second span showing the predefined saved-view geometry/viewport region and enabled UI, without an opening overlay/busy indicator; confirm normal interaction afterward |

Define the exact screen regions/reference images on the recorder before the
series. If the visible endpoint cannot be recognized consistently, fix the
protocol before taking acceptance measurements. The 0.5-second look-ahead
qualifies stability; timestamp its **first** frame, not the end of that span.
Neither endpoint proves all rendering, links or add-ins finished. Startup
includes the C CLI workflow intentionally; do not compare that interval with
C's internal launch-request timestamp. No user selection/wait time is included
in the opening interval. After the startup endpoint, use the same 30-second
settling interval, then select/open the fixture. Keep startup and opening as
two separate columns and analyses, even when captured in the same process.

**Resolution and uncertainty.** Target verified constant-frame timestamps at
120 frames/second or better (8.33 ms frame spacing at 120 fps). Retain original
recordings and check for dropped/duplicated frames and clock/timebase errors.
Nominal recorder settings alone do not prove resolution. Bracket each input/UI
boundary by its earliest/latest defensible frame; include recognition ambiguity,
input visibility and clock drift. With one-frame endpoint uncertainty, use
conservative bounds of up to two frame periods per duration and four per paired
difference (about 16.7 and 33.3 ms at 120 fps), before any additional uncertainty.
A lower-rate recorder is usable only if its measured uncertainty can resolve
the unchanged budget. An uncalibrated hand stopwatch or the product's own
timestamps cannot establish a near-threshold pass.

**Repetitions and run order.** Record one first-observed run per condition
separately in A-B-C order. Prior sessions do not qualify as these first runs
because their external boundaries were not captured. Do not call them cold,
or subsequent runs warm, and never clear caches. Then collect **six** subsequent
matched sets, each containing A, B and C, following the schedule below.

For C set `run_condition='first-run'` for its first-observed series run and
`run_condition='subsequent-run'` for subsequent sets; record corresponding
labels privately for A/B, which have no CLI session. The labels describe this
series and do not establish machine cache state. Give every run a fresh ID
(for example `first-A`, `set1-A`, `set1-B`, `set1-C`) before submitting its
prepared launch command.

| Subsequent set | Run order |
| --- | --- |
| 1 | A-B-C |
| 2 | B-C-A |
| 3 | C-A-B |
| 4 | A-C-B |
| 5 | C-B-A |
| 6 | B-A-C |

Six exceeds the existing minimum of five to balance every condition's position
and both directions of each comparison. This means three separate first runs
plus 18 subsequent launches, each with separate startup and opening intervals.
These repetitions address the missing timing evidence, not repeat functional
passes for count. Predeclare the series; do not discard slow runs or add pairs
until a preferred result appears. Record interruptions and invalid endpoints;
a documented replacement uses a whole matched set and preserves excluded data.

Use the same unchanged qualified fixture, saved view, path-selection route,
other add-ins, power/display state and competing workload. Close Revit normally
without saving between launches, wait the same 60 seconds after all processes
exit, and keep registration work outside the timed interval. Record order,
unexpected prompts/background activity and all deviations; do not repair them
by changing settings or caches. No other Revit instance runs during this series.

**Unchanged acceptance budgets and analysis.** For each endpoint separately,
calculate paired B-A, C-B and C-A differences in milliseconds and percent.
Use the reference run's duration (A for B-A/C-A; B for C-B) for the existing
budget `max(100 ms, 2% of reference duration)`. Keep first runs out of the
subsequent paired summary. Report all pairs, median/range, order effects and
uncertainty; propagate boundary uncertainty into each difference and threshold.
A single outlier is not a reproducible regression. A repeatable increase above
the budget fails that comparison; results whose variability/uncertainty cannot
distinguish an acceptable difference from a budget exceedance are **inconclusive**,
not passed by rounding or by a small mean. Additional pairs or better timing
can be proposed only with a stated resolution/noise reason; do not relax the
budget. No result implies performance gains.

For C, also reuse the implemented non-startup callback histogram/count/max.
Require p95 **below 1 ms**: a p95 bound <=0.1 or <=0.5 ms proves that for the
sample; a p95 in the <=1 ms bucket cannot prove strict inequality and remains
unresolved without finer evidence. Do not claim an exact percentile from
buckets, or treat callback time as total overhead. Startups/writer/launcher
cost remain covered by the independent comparisons.

#### R6 recorder and rollback preflight (2026-11-18)

**The local recorder is unqualified for A/B/C.** Its selected OBS scene captures
one application window. The available monitor scene captures the desktop, and
neither scene has a source for the physical Enter key. The configured rate is
30 fps on a display reporting 60 Hz. Even with one-frame boundary uncertainty,
four frame periods per paired difference would be about 133 ms before other
uncertainty. That exceeds the 100 ms budget floor.

An independent recording that frames the keyboard and display together can
use the same physical Enter action in A, B and C. For **startup**, it can see
submission of the prepared direct command (A/B) or launcher command (C), then
the Home region and Open control. For **opening**, it can see the final Enter
on the already selected fixture, then the saved-view geometry and enabled UI.
Both endpoints use the first frame of the documented half-second stable span.
Actual visibility of these Revit regions in the footage remains unverified.

**Next operator action is one camera rehearsal without Revit.** Record the
physical Enter key and the intended display together, targeting 120 fps or
better. Start recording before submitting the prepared private Git Bash cue
script. The first Enter displays a Home marker. A second Enter displays a
viewport marker. Hold each for at least one second and retain the original
clip at its native timebase. The cue script and frame-timestamp reader were
checked offline. The markers exercise input and screen visibility only.
Review the original clip for both input edges, legibility, cadence, missed or
repeated frames, playback speed and timing uncertainty before any host series.
Keep the subsequent startup and opening comparisons separate. Where the
uncertainty overlaps the budget, record the comparison as inconclusive.

**Superseded 2026-12-12 (Q1.3).** The 2026-11-18 "frame-timestamp reader" was
not a retained tool: it was a one-time inline smoke test that read synthetic
120 fps timestamps. A private replacement reader (version 1.0.0) now exists
outside Git. It was verified offline on synthetic clips only and has not been
applied to a real recording. The cue script is verified against a privately
recorded reference hash, with a Codex session log as the source of record
(owner decision). No recorder is qualified. The next operator action, this
protocol and its budgets are unchanged.

**Guarded reactivation restores the bundle but changes rollback history.**
The live active manifest matched the receipt and pointed at the current
bundle. All three bundle files matched. The receipt has no previous bundle.
Removal would retain that receipt with its active flag cleared. Reactivation
from inactive would point both `Current` and `Previous` at the starting bundle
and append backups. There is no distinct previous version to lose on this
installation, but an active rollback would then select the current bundle
where it previously reported no rollback available. The guarded commands
cannot reproduce the required starting history. Keep condition A on hold until
a history-preserving guarded transition is available. The recorder rehearsal
can proceed with the existing registration.

### 7. Restore, preserve and close only the demonstrated gates

Close all instances/monitors. For the verified active starting state, if the
receipt is inactive, use the guarded restore sequence from step 6; if already
active on the starting bundle, do not invoke rollback again. If a future
authorized run starts inactive, finish inactive using guarded removal. An
unowned/no-receipt starting state requires a separate deployment plan.

Verify the starting active/inactive registration state, manifest identity/hash,
current bundle and unrelated registration hashes, fixture fingerprints and
preserved old sessions. Record the receipt/history difference described above;
do not label it byte-identical restoration or full deployment acceptance.
If restoration refuses or its hashes differ unexpectedly, stop, retain evidence
and report restoration unconfirmed; never work around the guard. No full
uninstall, bundle/report deletion, settings reset or cache clearing.

For each **new** session only, first retain its existing report snapshot, then
generate a final snapshot after exit if necessary. Record sequence boundaries,
health, correlation and null/unknown reasons. A prepared command pair is:

```bash
session_id='REPLACE_WITH_THIS_NEW_RUN_PRINTED_GUID'
"$DOTNET" "$cli" report "$session_id"
"$DOTNET" "$cli" export "$session_id" --out "$evidence_dir/export-$session_id"
```

The export destination must be new. Export omits identifiers needed for full
correlation audit, so retain private raw evidence separately; never copy raw
sessions, journals, fixture paths or metadata into Git. Record passed, partial
or unverified for each matrix row and any failed/inconclusive run findings.
Do not turn an unavailable fixture, fault injector, event ordering, timing
resolution or restoration capability into a pass. **Overall M1 host acceptance
remains pending until the mandatory host gates are actually resolved.**

