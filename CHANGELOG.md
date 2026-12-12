# Changelog

## 0.1.1 — 2026-12-12
First run in a real Unity editor (6000.3.23f1): 21/21 assertions, published in `evals/results/2026-12-12-live-editor/`.
- Fixed: the package had no `.meta` files, so a Git-URL (immutable) install would ignore its scripts. They are now committed.
- Fixed: `LightLeakScanner.Summary()` used the machine's culture (`1,125` on French Windows); it now uses the invariant culture.
- Added: `examples/demo-project/` with editor scripts for eval 03 and a light-leak scan, plus a GIF of the run.
- README: live demo GIF, updated "verified vs not verified" table, corrected the case-study caption.

## 0.1.0 — 2026-12-12
First public version, extracted from the OverExposed production setup.
- Template: 7 agents, 6 rules (including 8 mandatory safeguards), 8 skills, configurable guard hooks, permission settings.
- Unity package `com.agentic-studio.unity-tools`: ScopedEdit, RollbackLog, SceneCapture, RoomVolume, LightLeakScanner.
- Headless Blender procedural mesh template.
- Tests: 32 hook cases, out-of-Unity compile check. CI for hooks, installer and JSON.
- Docs: architecture, safeguards with their incidents, tools, limitations, getting started, case study.
- Evals: 5 tasks and a 16-point rubric.
