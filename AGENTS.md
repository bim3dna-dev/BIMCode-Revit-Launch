# Engineering rules

- Read `PROJECT_STATE.md` at the beginning of each task. Inspect live Git status
  and preserve existing work; repository state takes precedence over old notes.
- Keep work within the explicitly authorized milestone. M1 implementation and
  automated verification are authorized. Revit runs and real deployment/removal
  require a later explicit host task; M2-M4 remain out of scope.
- Update `PROJECT_STATE.md` after meaningful changes, including decisions,
  validation evidence, blockers, and the next concrete action.
- Report implemented, tested, and Revit-host-accepted status separately. A build,
  static check, or offline test does not establish Revit host acceptance.
- Name the host for every environment or host observation. Differences between hosts are host differences, not regressions; compare a host only with its own recorded baseline.
- Keep core logic independent of Revit and Windows integration. Autodesk API
  references belong only in the version-specific add-in project.
- Use the Revit API only in valid API contexts. Never access Revit objects from
  background worker threads; only detached data may cross that boundary.
- Diagnostic functionality must not modify or save models.
- Do not change Revit settings, disable add-ins, clear caches, or install software
  without an explicitly authorized task. Deployment and Revit launch also need
  an authorized host task; building is not deployment authorization.
- Never commit secrets, Autodesk assemblies, RVT files, or private diagnostic
  data. Reference Autodesk assemblies locally and keep copy-local disabled.
- Use Git Bash for scripts and user-facing terminal commands. Quote paths,
  including repository and Revit paths containing spaces.
- Verify meaningful behaviour; do not add placeholder tests or inflate counts.
  Do not claim checks passed when prerequisites prevented execution.
- Diagnose and measure reproducibly before proposing optimizations. Do not
  promise instant loading or a fixed speedup.
- Treat an idle event only as a readiness proxy, not proof that loading or
  rendering is complete. Use supported opening workflows for cloud and
  workshared projects.
- Do not commit or push unless explicitly requested.
