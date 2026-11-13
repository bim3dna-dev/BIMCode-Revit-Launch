# Milestones

Implementation, automated verification, and Revit host acceptance are separate.
See [project state](../PROJECT_STATE.md) for actual results.

| Milestone | Scope | Status / acceptance |
| --- | --- | --- |
| M0 | Documentation, small solution, CLI scaffold, local Revit references, Git Bash helpers | Foundation and Release build verification complete; preserved by M1 |
| M1 | Read-only startup/opening observations, local reports, sanitized exports, guarded product deployment commands | Implementation and automated checks recorded in project state; Windows/Revit host acceptance pending |
| M2 | Controlled baseline comparisons and bottleneck analysis | Not implemented; repeated comparable runs, environment/workflow context, uncertainty and causal limits required |
| M3 | Explicitly selected optimizations supported by measured evidence | Not implemented; authorized bottleneck-specific change, reversibility and regression evidence required |
| M4 | Graphical launcher, installer, uninstall and release validation | Not implemented; supported environment installation/removal and release evidence required |

The current authorization covers M1 source and automated verification,
including deployment tests in temporary directories only. Real deployment,
Revit execution and model workflows require a later host task. No commit/push.

M1 decisions are settled: pseudonymous diagnostics; monitor until Revit exits;
Ctrl+C detaches without killing Revit; unreliable matches yield unknown
durations. Oversized identities are unavailable, never truncated and matched.

Host acceptance must cover actual event behavior, bounded model non-mutation
evidence, missing/failure/cancellation evidence, multiple instances, dormant
launches, logging faults and instrumentation cost. The overhead procedure
separates unregistered, registered/dormant, and registered/collecting conditions.
See [M1 host acceptance](M1_HOST_ACCEPTANCE.md). Offline tests and compilation
cannot establish these host properties.

Idling is a readiness proxy only. Cloud and workshared models use supported
opening workflows; no automated generic file opening is implemented.
Do not change Revit settings, disable other add-ins, clear caches, install
software or apply optimizations without an explicitly authorized task.
