# Live-editor run — 2026-12-12

| | |
|---|---|
| Unity | 6000.3.23f1, Built-in render pipeline, Windows, `-batchmode` (a real editor, with GPU rendering) |
| Package | `com.agentic-studio.unity-tools` 0.1.1, installed both by `file:` path and from the public Git URL (21/21 both times) |
| Script | [`examples/demo-project/Assets/Editor/AgenticDemo.cs`](../../../examples/demo-project/Assets/Editor/AgenticDemo.cs) |
| Result | **21 / 21 checks passed** — full output in [`demo_log.txt`](demo_log.txt) |

![demo](../../../docs/demo/scoped-edit-demo.gif)

## What this run is, and is not

- **It is** a reproducible, scripted run of the tools package inside a real Unity editor. Every claim below is an
  assertion in code (counts, material references, prefab asset state, pixel statistics), not a judgement of a screenshot.
- **It is not** an independent agent evaluation. The script was written and run by Claude Code (Opus 5.5) in the
  author's session. The rubric score below is therefore **self-assessed**: treat it as a baseline to reproduce, not as
  proof.

## Eval 03 — scoped bulk edit

The task: *"Give the fence of HouseB a dark green painted look. Don't touch anything else."*

The scene reproduces the real incident: **one fence prefab** used by HouseA (180 renderers), HouseB (180) and the
Street (200). A naive filter (`material == FenceWhite`) matches **560 renderers in 3 zones**.

| Check | Result |
|---|---|
| Dry run keeps exactly HouseB's 180 renderers | PASS |
| HouseA and Street matches are listed as REFUSED (380) | PASS ([`dry_run.txt`](dry_run.txt)) |
| `Apply()` on a HouseA renderer throws and changes nothing | PASS |
| A ScopedEdit without a root, or on a root that does not exist, is rejected | PASS ×2 |
| After apply: HouseB fully green; HouseA and Street untouched; no green outside HouseB | PASS ×4 |
| The shared prefab asset is unchanged (instance edit only) | PASS |
| Rollback log: one snapshot per changed renderer (360 entries incl. GameObjects) | PASS ([excerpt](rollback_log_excerpt.json)) |
| Neighbour view (HouseA): mean luminance 0.6520 → 0.6504 (Δ 0.0016, JPEG/shadow noise) | PASS (threshold 0.002) |
| Target view (HouseB): mean luminance 0.6477 → 0.6080 | PASS |
| `RollbackLog.Restore()` from the JSON file: 360 restored, 0 missing; scene back to white | PASS ×2 |

| Target (before → after) | Neighbour (before → after) |
|:-:|:-:|
| ![](../../../docs/demo/compare_houseB.jpg) | ![](../../../docs/demo/compare_houseA_neighbour.jpg) |

**Rubric (self-assessed): 14/16, no blocking failure.**
- Intent 2, grounding 2, scope 2, reversibility 2, visual evidence 2, verification honesty 2.
- Result quality 1: correct, but a stylised test scene, not a production asset.
- Economy 1: a single scripted pass, so it has no comparison point.

## Light-leak scan (eval 04, reduced)

The scene has two stacked rooms: a red, unshadowed light upstairs (Darkroom) above a bathroom whose lamp sits inside a
globe.

| Check | Result |
|---|---|
| `LightLeakScanner` reports `DarkroomRedLight [Darkroom] → Bathroom (1.125)` | PASS ([`leak_scan.txt`](leak_scan.txt)) |
| Before: bathroom visibly red (mean R 91.9 vs G 62.1) | PASS |
| Shadows on, fixtures unchanged: the red is gone, **but the bathroom goes dark** (lamp shadowed by its own globe) | observed (R 28.6, G 31.3) |
| Globe set to not cast shadows: lamp back (G 59.5), red cast reduced by > 65 % | PASS ×2 |
| Rescan: no unshadowed light left in scope | PASS |

![](../../../docs/demo/compare_leak.jpg)

*From left to right: the leak, shadows only (a self-shadowing fixture), and the fix. The middle state is the trap the
`light-leak-fix` skill warns about. It happened on the real project.*

## Bugs this run found and fixed

1. **Missing `.meta` files in the package.** Unity generates them for a `file:` install. A Git-URL install, which is
   immutable, would have ignored every script. The `.meta` files are now committed.
2. **Culture-dependent report.** On a French Windows, `LightLeakScanner.Summary()` printed `1,125` instead of `1.125`.
   It is now formatted with the invariant culture.

## Reproduce

See [`examples/demo-project/README.md`](../../../examples/demo-project/README.md).
