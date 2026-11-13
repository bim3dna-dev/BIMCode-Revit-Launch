# M1 measurement contract

M1 implements read-only observations and reports. Automatic checks do not
establish host acceptance or speedup. The initial host is Revit 2025.

## Versioned data and correlation

Schema 1 defines SessionDescriptor, ProcessIdentity, ClockStamp, Observation,
OpeningMeasurement, LoggingHealth and DiagnosticReport. Unknown input schema
versions are rejected; corrupted streams retain only the valid prefix.

Launcher creates a random session GUID and nonce before starting one explicit
Revit executable with UseShellExecute=false and no model arguments. Session ID
and nonce exist only in that child's environment. Atomic session.json updates
bind the returned PID and OS-reported creation time. The observer buffers
startup in bounded memory while its worker allows up to ten seconds for this
registration race. Session, nonce, target version, PID and creation time must
match exactly. Invalid correlation discards provisional data and disables
capture. No search for the latest session or another instance occurs.

Ordinary launches without correlation stay dormant: no event subscriptions or
diagnostic files. Late add-in loading is rejected. Process handoff to another
instance leaves missing/mismatched observer evidence. Ctrl+C detaches only;
the observer can continue and later reports retain missing launcher-exit
evidence. Exit without a clean observer end is not proof of a crash cause.

Session storage is
%LOCALAPPDATA%/BIMCode/RevitLaunch/sessions/<session-guid>/.
Launcher and observer own separate launcher.ndjson and revit.ndjson streams.
Reports are derived outside Revit. Sequence boundaries and generation time
identify each snapshot. A running-session snapshot is provisional, even when
known faults already make its coverage incomplete.

## Privacy and identity

Raw model paths, project titles, usernames, exception messages and stack traces
are never persisted. Callbacks pass paths only in bounded memory; the worker
uses a random in-memory HMAC key, never persisted. Tokens are session-specific.
Ordinary rooted Windows identities are normalized lexically, without resolving
files or network locations; other identifiers remain opaque.

An identity longer than 4,096 characters is unavailable with identity_too_long.
It is never truncated or hashed by prefix. The remaining observation, including
API outcome, survives. A regression test supplies two oversized identities
with identical prefixes and different suffixes and proves no opening match.

Exports construct an explicit allowlisted representation: aliases, relative
intervals, outcomes, coverage, software versions and health. They omit session
correlation, path tokens, PIDs, OS creation times, absolute UTC timestamps and
internal storage locations. Raw logs are never copied. There is no upload or
automatic retention/deletion policy.

## Event interpretation and matching

The installed Revit API assembly version 25.4.40.0 and XML documentation were
used for integration. OnStartup entry and subscription-ready observations are
distinct; the former is our callback entry, not the start of all add-in loading.
ApplicationInitialized is Revit's initialization notification, not a rendering
completion signal. The report's RevitBuild identifies the loaded API assembly
version; host acceptance must separately record the actual Revit product build.

DocumentOpening supplies a path and document type but no opening-operation ID.
Each observation gets a new operation ID. DocumentOpened supplies status;
Document is accessed only after success. Failed/cancelled outcomes without
usable identity remain explicit unpaired outcomes. The documented Cancelled
status covers pre-event-handler cancellation; no assumption is made that every
user cancellation reaches this event pair.

Multiple opening candidates are retained. Matching requires one compatible
path token, valid order and gap-free evidence. Overlapping same-path candidates
remain ambiguous. Unknown identity, gaps, drops and snapshot faults cannot be
repaired with a single-pending fallback or FIFO/LIFO assumption. Linked/nested
events are recorded if emitted, with no inferred parentage or complete link
coverage claim.

The API thread uses Document.GetHashCode plus Document.Equals to resolve
identity collisions. Closing-event IDs pair closing/closed notifications only.
Successful closure retires the session-local document instance. Close/reopen
therefore produces a new lifetime ID.

A qualifying idle is the first observed default-frequency Idling callback
after success with the same document instance active. It directly references
that completion, even when the opening-start match is unknown.
SetRaiseWithoutDelay is never called. Linked documents have no top-level idle
requirement. Close-before-idle leaves the proxy unobserved.
Application closing, OnShutdown and launcher-observed process exit are distinct.

## Clock and duration rules

Store raw Stopwatch.GetTimestamp values, frequency, thread identity and UTC.
On Windows these timestamps use QPC. UTC is for display/correlation, never
duration subtraction. Cross-process subtraction requires validated process
correlation and matching frequencies. Never subtract separately started
stopwatches. Cross-thread differences within one QPC tick are order-ambiguous.
Missing endpoints, incompatible clocks and negative/order-invalid intervals
produce null durations with categorical reasons, not zero.

Only these named intervals are calculated:

| Interval | Meaning |
| --- | --- |
| Launch request to Process.Start return | Process-creation call interval |
| Launch request to observer startup | Launch-to-observer interval |
| Launch request to ApplicationInitialized | Launch-to-initialization interval |
| Observer startup to ApplicationInitialized | Our startup callback to initialization |
| Initialization to first observed opening | Pre-open gap, including user selection/waiting and unobserved activity |
| Matched DocumentOpening to DocumentOpened | Opening-event interval |
| Successful completion to qualifying idle | Post-open idle delay |
| Matched opening to qualifying idle | Opening-to-idle proxy interval |

None guarantees rendering, link loading, or other add-in completion.
API outcome (succeeded/failed/cancelled/unknown) is separate from evidence
(complete/pending/ambiguous/missing/timed_out/interrupted).

Defaults: startup 15 minutes, opening completion 60 minutes, qualifying idle
120 seconds. These are evidence deadlines, never Revit cancellation limits.
Late observations remain in reports and late duration flags are visible.
Live deadline checks use QPC only after the native process identity is confirmed
alive; otherwise reports use persisted observations, not a new-boot clock.
No action stops an opening.

## Bounds, faults and completeness

Each producer has a non-blocking bounded queue of 1,024 observations and one
writer. Identity limit: 4,096 characters. API-thread document/idle tracking:
256 entries. Stream size: 64 MiB each. Capacity exhaustion is explicit incomplete
coverage; measurements are not silently evicted.

The writer batches records, attempts durable flush at least once per second,
and emits health every five seconds without Revit APIs. OS/storage stalls can
delay these operations; stale writer evidence remains incomplete. Counters
include drops, snapshot failures, writer/limit state, callback counts, total and
maximum callback ticks, and a bounded non-startup latency histogram.
Histogram p95 is a bucket bound, not an exact percentile.

Callback boundaries contain diagnostic exceptions. An unrecoverable writer
fault disables further capture. Shutdown unsubscribes, completes the queue and
waits at most 250 ms. Missing durable end markers cannot confirm complete
coverage. Readers tolerate partial final NDJSON lines and preserve the valid
prefix; corruption, gaps, stale health, missing end markers and process exit
without observer completion remain incomplete evidence.

Completeness describes only the declared observations. Reports can be
provisional and incomplete simultaneously. Models are never saved or modified
by diagnostics; no transactions, collectors, dialogs or report generation occur
in callbacks. Real-host non-mutation evidence is still required.

## Sources and host boundary

- [Autodesk 2025 events](https://help.autodesk.com/cloudhelp/2025/DEU/Revit-API/files/Revit_API_Developers_Guide/Advanced_Topics/Revit_API_Revit_API_Developers_Guide_Advanced_Topics_Events_html.html)
- Installed RevitAPI.xml: DocumentOpening, DocumentOpened, DocumentClosing,
  DocumentClosed and RevitAPIEventStatus documentation.
- [Microsoft QPC guidance](https://learn.microsoft.com/en-us/windows/win32/sysinfo/acquiring-high-resolution-time-stamps)
- [Autodesk per-user registration](https://help.autodesk.com/cloudhelp/2025/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Add_In_Integration/Revit_API_Revit_API_Developers_Guide_Introduction_Add_In_Integration_Add_in_Registration_html.html)

Cloud/workshared projects require supported UI workflows and separate coverage.
See M1_HOST_ACCEPTANCE.md; no host runs or real deployment were performed during
implementation.
