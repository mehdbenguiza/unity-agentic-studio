# Changelog

## 0.2.0 — 2026-12-12
Lessons from a lighting and performance pass on a large interior.
- Added: `OcclusionValidator` in the tools package. It renders views with occlusion culling on and off and fails if
  any pixel differs. The same check, run as a project script, validated a rebake with 0 % difference on 24 views.
- Rules: whole-room lighting without leaks (upward wide spots, fill-light height, dark bands, culling far-room lights
  locally) and occlusion culling (stale bakes, occluder choice, validation).
- Fixed: `--add-package` / `-AddPackage` produced invalid JSON (trailing comma) when the manifest's `dependencies`
  block was empty, for example a one-line `{"dependencies":{}}`. Both installers now check the block, and CI tests
  these edge cases.
- Skills: `perf-check` now explains same-session A/B measurement (editor timings drift over a session);
  `light-leak-fix` covers upward fill lights.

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
