---
name: perf-check
description: "Measure, don't guess: profile a real play session before and after a heavy change (lights, shadows, many meshes, scripts), from fixed player positions, and report median/p95 frame time, batches, triangles, shadow casters and GC. Also lists likely hotspots from code/settings, clearly labelled as hypotheses until measured."
argument-hint: "[zone or change to measure]"
user-invocable: true
---

# Performance check

An estimate is not a measurement. Every number in the report must come from a run, and is labelled with its source.

## 1. Fix the protocol before the change
- Pick **3–5 player positions** with a view direction: inside the changed zone, looking into it from outside, and one
  unrelated reference spot (the control).
- Use the same build type, quality level, resolution and Game view size for every run. Close other heavy editor windows.
- Run in **Play Mode with the real player camera**. The Scene view is not representative.

## 2. Measure
At each position, wait about 3 s for the frame time to settle, then sample about 300 frames. Record:
- median and p95 frame time (ms);
- CPU main thread and render thread;
- batches / SetPass calls and triangles;
- shadow casters and the number of shadowed lights visible;
- GC allocations per frame.

Ways to sample:
- `Unity.Profiling.ProfilerRecorder` from a small editor/play script (Main Thread, Batches Count, Triangles Count,
  GC Allocated In Frame);
- the Profiler window, entering the numbers by hand.

For networked games, measure on the **host**, since it carries both server and client work. If relevant, also measure
a client.

### Same-session A/B in the editor
Editor frame times drift upward over a long session (many Play Mode entries, captures, imports). Numbers from two
different sessions are not comparable. Instead:
- compare variants **inside one Play Mode session**, alternating them at each position (A, B, C, then the next
  position);
- across sessions, compare only deterministic counters (batches, SetPass calls, shadow casters), not milliseconds;
- say in the report that editor timings are higher than a build's.

## 3. Compare
Present one table per position (before → after, difference), plus the control position. If the control moved too,
the run is noisy: measure again.

## 4. Hypotheses (from reading code and settings)
List likely hotspots as **hypotheses** until they are measured, each with the measurement that would confirm it:
- allocations in `Update`;
- `Find*` calls in loops;
- unbatched duplicated meshes;
- point lights with shadows (6 shadow maps each);
- high-resolution textures on small props;
- realtime reflection probes;
- per-frame RPCs.

## 5. Report
- The protocol: positions, settings, build or editor.
- The before/after tables.
- The conclusion.
- The fixes ranked by gain/risk.
- What was **not** measured.

Never give a number that was not sampled. If Play Mode could not be run, say so and provide the protocol instead.
