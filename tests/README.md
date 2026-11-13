# Test policy

Test meaningful behavior using synthetic plain-data observations, injected
clocks/process adapters, and temporary storage. Do not create Revit API stubs,
placeholder tests or tests that merely reproduce implementation details.

The standalone `net8.0-windows` executable references Core and Launcher only.
Test-only `xunit.v3` is pinned to `4.0.2`. No template or SDK installation is
required. Run in Git Bash:

```bash
export DOTNET="$(cygpath -u "$LOCALAPPDATA")/BIMCode/dotnet/dotnet.exe"
bash scripts/build.sh all Release
bash scripts/test.sh
bash scripts/verify-cli.sh
```

Coverage includes exact session correlation/registration races, QPC clock and
ordering rules, interleaved/ambiguous/missing openings, idle and close/reopen
evidence, deadlines, oversized identities with equal prefixes, bounded logging,
disk-write faults, truncated logs, schema validation, sanitized exports,
CLI argument/exit behavior, and deployment ownership/reversal/failure cases.

Deployment tests use temporary sandbox directories and injected Revit-process
checks. A temporary junction fixture checks reparse containment. Atomic update
failures are injected. No real per-user registration is changed, no Autodesk
DLLs are loaded by the tests, and no Revit process is started.
The CLI smoke script invokes actual help/status and launch dry-run only;
report/export and deployment command routes are exercised against test storage.

Actual counts/results belong in PROJECT_STATE.md. Windows/Revit acceptance,
callback overhead, event behavior, non-mutation and external timing require
the separate M1_HOST_ACCEPTANCE.md procedure.
