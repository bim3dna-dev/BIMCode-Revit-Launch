# Architecture

M1 retains three production projects and the M0 SDK/framework/reference settings.

```text
Launcher -> Core <- Revit2025
    |                   |
launcher.ndjson     revit.ndjson
    +------ CLI report ------+
                 |
       Core reduction / serialization
                 |
         report.json / report.md
```

Core contains versioned plain-data records, exact correlation checks, QPC
duration rules, bounded channels/writers, conservative opening matching, and
report/export serialization. It uses BCL APIs only; no Autodesk or Windows
integration types enter its contracts.

Launcher owns child process creation/monitoring, session directories, atomic
descriptor updates, native process identity checks, CLI parsing, and guarded
deployment. It never passes model arguments. Per-child environment supplies
session ID and nonce; no service, database, socket, or shared environment
mutation is required. Correlation metadata is local and never exported.

Revit2025 owns all Revit object access. Startup records are buffered pending
worker authorization. The API thread tracks document identity using hash plus
Equals, with separate closing-event associations. Short callbacks timestamp,
copy bounded data, and try a non-blocking enqueue. Background work has no
Document, UIApplication, event-args, or other Revit object references.
Ordinary uncorrelated launches remain dormant without event subscriptions or
diagnostic files. Late loading is unsupported.

Each producer has one bounded writer and its own stream. Path HMAC keys exist
only in worker memory. Unknown identities, gaps, ambiguous overlaps, and absent
endpoints remain unknown; there is no single-pending-operation fallback.
The CLI generates reports outside Revit from validated prefixes at fixed input
boundaries. Incomplete/provisional evidence remains visible.

Deployment writes only content-addressed product bundles and a verified
per-user manifest. Fixed AddInId:
`4F76F8F2-E6D3-4D30-9F8B-1F47262FD40C`; entry point:
`BIMCode.RevitLaunch.Revit2025.Application`.
Bundle allowlist: product add-in DLL, Core DLL, add-in dependency metadata.
Autodesk DLLs never enter the bundle. Receipts and prior manifests/bundles
support reversal. Preview is default; real mutation needs a separately
authorized task, `--apply`, and Revit closed.

Tests reference Core and Launcher only. They use copied observations,
injected process/clock/storage adapters and temporary deployment directories,
not substituted Revit APIs. Windows/Revit behavior remains a distinct
acceptance stage. See M1_MEASUREMENTS.md and M1_HOST_ACCEPTANCE.md.

No optimizations, automatic model opening, GUI, installer packaging, network
service, or broader model-health analysis belongs to M1.
