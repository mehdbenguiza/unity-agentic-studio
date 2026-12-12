# Unity Agentic Studio

[![ci](https://github.com/mehdbenguiza/unity-agentic-studio/actions/workflows/ci.yml/badge.svg)](https://github.com/mehdbenguiza/unity-agentic-studio/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
![Unity](https://img.shields.io/badge/Unity-2022.3%2B%20%7C%206000.3-black?logo=unity)
![Claude Code](https://img.shields.io/badge/Claude%20Code-agents%20%C2%B7%20skills%20%C2%B7%20hooks-d97757)

**A working, safety-first setup for using Claude Code as an agentic team on a real Unity game.**

It is extracted from the production of *OverExposed*, a co-op first-person survival horror game (Unity 6.3, FishNet).
Over several weeks, agents in that project:
- rebuilt house interiors and a Craftsman front porch;
- fixed light leaking between rooms (286 lights, scoped and reversible);
- profiled the game and cut median frame time from 27 ms to 10 ms;
- reorganised the build's Resources folder without breaking a single GUID reference.

What worked, what broke, and the guardrails we added after each mistake are packaged here, so you can judge for
yourself whether agentic game development is feasible.

[Français](README.fr.md)

| | |
|:-:|:-:|
| ![before](docs/case-studies/images/leak_before.jpg) | ![after](docs/case-studies/images/leak_after.jpg) |
| *A red darkroom light upstairs bleeds through the floor into a bathroom* | *Diagnosed light by light and fixed by an agent, with a scoped edit and a rollback log* |

### Live demo in a real Unity editor: 21/21 checks passed

![Scoped edit demo: dry run refuses the neighbour's fence, applies to HouseB only, then rolls back from the JSON log](docs/demo/scoped-edit-demo.gif)

*One fence prefab is shared by two houses and the street. Asked to paint only HouseB's fence:*
1. *the dry run keeps 180 renderers and refuses 380;*
2. *the edit applies to HouseB only;*
3. *a JSON rollback log restores the scene.*

*Every step is asserted in code, not judged by eye: [run report](evals/results/2026-12-12-live-editor/README.md).*

## What's inside

| Folder | What it is |
|---|---|
| [`template/`](template/) | Drop-in `CLAUDE.md` + `.claude/`: 7 agents, 6 rules, 8 skills, guard hooks, permission settings |
| [`packages/com.agentic-studio.unity-tools`](packages/com.agentic-studio.unity-tools/) | Unity editor package (UPM) the agents use to change scenes **safely and verifiably** |
| [`tools/blender/`](tools/blender/) | Headless Blender template for procedural meshes in Unity space |
| [`tests/`](tests/) | Hook regression tests (32 cases) and an out-of-Unity compile check of the package |
| [`evals/`](evals/) | Task scenarios, a scoring rubric, and [published results](evals/results/) |
| [`examples/demo-project/`](examples/demo-project/) | Editor scripts that run the package in a real editor, with assertions, captures and a GIF |
| [`docs/`](docs/) | Architecture, safeguards, tools, limitations, and a case study with real renders |

## The idea in one diagram

```
 user request (natural language, screenshot)
        │
        ▼
 ┌──────────────┐  restate intent · inspect · route · brief · verify · report
 │ orchestrator │──────────────────────────────────────────────────────────────┐
 └──────┬───────┘                                                              │
        │ complete briefs (sub-agents never see the chat)                      │
        ▼                                                                      │
 unity-specialist · gameplay · network · technical-artist · level-designer · qa│
        │                                                                      │
        ▼                                                                      │
 editor scripts using the tools package                                        │
   ScopedEdit  → refuses anything outside the named hierarchy root, dry run    │
   RollbackLog → JSON snapshot of every object before it changes              │
   SceneCapture→ before/after renders of the zone AND its neighbours ──────────┘
   LightLeakScanner, RoomVolume, OcclusionValidator
        │
        ▼
 guard hooks + deny rules: no destructive git, no .meta edits, no forbidden packages,
 confirmation for commits and serialized assets
```

Two principles drive everything:
1. **Agents may act, but every action is scoped, reversible and shown.** Each change has a hierarchy root, a dry run, a
   rollback log and renders.
2. **Nothing is claimed that was not observed.** Compiles, Play Mode tests and performance numbers are either measured
   or listed as "not done".

## Agentic AI fundamentals, and where each one lives

| Concept | How it is applied here | Where |
|---|---|---|
| Orchestration and routing | One coordinator restates intent, picks the fewest specialists, chains spec → build → QA | [`orchestrator.md`](template/.claude/agents/orchestrator.md) |
| Context engineering | Sub-agents start blank: a fixed brief template carries goal, write scope, verified context and constraints | orchestrator §3 |
| Tool use | Agents act through real tools: shell, Unity editor scripts, headless Blender, image reading for renders | [`docs/architecture.md`](docs/architecture.md) |
| Least privilege | Each agent has its own tool list. Designers write specs only, and QA runs on a cheaper model | [`template/.claude/agents/`](template/.claude/agents/) |
| Deterministic guardrails | Hooks and deny rules enforce what prose alone cannot guarantee, with 32 regression tests | [`hooks/`](template/.claude/hooks/), [`tests/`](tests/) |
| Human in the loop | Commits, pushes, deletions and serialized assets need explicit confirmation | [`git-safety.md`](template/.claude/rules/git-safety.md) |
| Reversibility | Every scene change has a dry run and a JSON rollback log | [`ScopedEdit`, `RollbackLog`](docs/tools.md) |
| Observability and self-verification | Before/after renders, including neighbouring zones; numeric checks; self-critique before reporting | [`visual-check`](template/.claude/skills/visual-check/SKILL.md) |
| Honest reporting | Every check is reported as "done, with evidence" or "not done, with steps". Claiming an unrun test is a blocking failure | [`evals/rubric.md`](evals/rubric.md) |
| Evaluation | Reproducible tasks, including adversarial guardrail probes, scored on a 16-point rubric | [`evals/`](evals/) |
| Learning from incidents | Every safeguard is traced to the real mistake that produced it | [`docs/safeguards.md`](docs/safeguards.md) |
| Durable memory | Facts live in versioned rules and project context, not in chat history | [`project-context.md`](template/.claude/rules/project-context.md) |

## Quick start

Requirements:
- [Claude Code](https://docs.claude.com/en/docs/claude-code);
- Git, plus **Git Bash** on Windows (the hooks are bash);
- Unity 2022.3+ (the package is tested by compilation against 6000.3);
- optionally Blender 4+.

```powershell
git clone https://github.com/mehdbenguiza/unity-agentic-studio
./unity-agentic-studio/scripts/install.ps1 -Project "C:\path\to\MyUnityGame"
```
```bash
./unity-agentic-studio/scripts/install.sh /path/to/MyUnityGame
```

The installer copies `template/` into your project. It **never overwrites** existing files: it puts `*.agentic-new`
copies next to them instead. It also adds the tools package to `Packages/manifest.json` only if you pass
`-AddPackage` / `--add-package`.

Then:
1. Fill in `CLAUDE.md` and `.claude/rules/project-context.md`. These hold the real facts of your project: Unity version,
   render pipeline actually assigned, networking stack, scene roots.
2. Set `.claude/hooks/config.sh`: the project name, forbidden packages and protected files.
3. Run `claude` in the project and try one of the [eval tasks](evals/tasks/).

Full guide: [docs/getting-started.md](docs/getting-started.md).

## Is it "agentic AI"?

Yes, in the practical sense:
- the model plans, uses tools (shell, editor scripts through the Unity CLI, Blender, image reading), observes the
  results, and iterates;
- it delegates to specialised sub-agents with their own instructions and tool limits;
- humans stay in the loop through permission prompts and confirmations.

It is **not** autonomous: it works one request at a time, under supervision. [docs/limitations.md](docs/limitations.md)
lists what it does badly.

## Verified vs not verified

| Claim | Status |
|---|---|
| Hooks block/ask/allow as documented | ✅ `bash tests/hooks.test.sh` — 32 cases |
| Tools package compiles against Unity 6000.3 assemblies | ✅ `bash tests/compile-check.sh` |
| Blender template exports a valid FBX | ✅ run headless with Blender 5.2 |
| `OcclusionValidator` | ✅ compiles against 6000.3. The same on/off comparison, run as a project script, validated a real rebake (0 % difference on 24 views). ⚠️ Not yet run from the package in the demo project |
| Tools package behaviour in a live editor | ✅ 21/21 assertions in Unity 6000.3.23f1: scope guard, dry run, apply, rollback restore, light-leak scan and fix. See the [run report](evals/results/2026-12-12-live-editor/README.md) |
| Eval 03 rubric score | ⚠️ 14/16, **self-assessed** (the run was scripted by the agent itself). Independent reruns are welcome |
| Evals 01, 02, 04 (full), 05 with an agent on a real project | ⚠️ not yet published |

## Credits and license

- MIT, see [LICENSE](LICENSE).
- The agent roster and hook approach are adapted from
  [Claude-Code-Game-Studios](https://github.com/Donchitos/Claude-Code-Game-Studios) (MIT): see [NOTICE.md](NOTICE.md).
- The case-study screenshots belong to the *OverExposed* project and are not covered by the MIT license.
