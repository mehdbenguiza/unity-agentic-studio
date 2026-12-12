# Architecture

## Layers

| Layer | Files | Loaded | Purpose |
|---|---|---|---|
| Entry point | `CLAUDE.md` | every session | Project facts, absolute constraints, how to work |
| Rules | `.claude/rules/*.md` | always, or by `paths:` glob | Domain rules: git safety, workflow + safeguards, Unity, rendering, networking, project context |
| Agents | `.claude/agents/*.md` | on delegation | Specialists with their own prompt, model and tool list |
| Skills | `.claude/skills/*/SKILL.md` | on demand (`/name` or by description) | Step-by-step procedures (scoped edit, visual check, light-leak fix…) |
| Hooks | `.claude/hooks/*.sh` + `settings.json` | on every matching tool call | Deterministic enforcement that does not depend on the model obeying |
| Permissions | `settings.json` `allow` / `deny` | every tool call | Static allow/deny lists |
| Tools | `com.agentic-studio.unity-tools` | inside Unity | Make scene edits scoped, reversible and observable |

**Why layers.** Instructions in prose are followed most of the time. Hooks and deny rules are followed all the time.
Anything whose failure is expensive is therefore enforced twice:
- deleting work;
- rewriting git history;
- breaking GUIDs;
- adding a forbidden package.

It is written in the rules (so the model understands why) **and** enforced in a hook or deny rule (so it cannot happen
by accident).

## Agent roster: why only 7

The template this started from has 49 agents. In practice, about 6 roles were used on a real project. Every extra
agent makes routing worse and costs tokens, so the roster was cut to roles with distinct tools and judgement:

| Agent | Writes | Model hint |
|---|---|---|
| orchestrator | coordinates, small edits | inherit (strongest) |
| unity-specialist | editor tooling, Unity code | inherit |
| gameplay-programmer | gameplay C# | inherit |
| network-programmer | networked C# | inherit |
| technical-artist | lighting, materials, procedural geometry | inherit |
| level-designer | specs only | inherit |
| qa-tester | test plans, NUnit tests | sonnet (cheaper, checklist work) |

Adding an agent is justified when a role needs **different tools or a different model**, not just a different topic.

## Skills: why these 8

Skills are procedures that the model loads on demand. Each one listed below was used repeatedly on the real project, or
makes a safeguard concrete. Project-specific procedures (horror atmosphere, FishNet workflow, art bible) stay in the
game's own repository.

| Skill | When | Safeguards it carries |
|---|---|---|
| `scoped-scene-edit` | any bulk scene change | scope, dry run, rollback, captures |
| `visual-check` | after any visual change | before/after captures of the zone and its neighbours, self-critique |
| `light-leak-fix` | light passing between rooms | scan, scoped fix, perf honesty |
| `unity-change` | before writing Unity C# | references by GUID, serialization safety, editor steps |
| `code-review` | a diff, file or folder | severity-ranked findings with file:line, "not checked" section |
| `qa-plan` | a feature or branch | cases by change type, host/client/late join, results left "not run" |
| `perf-check` | after heavy changes | fixed positions, measured median/p95, control position |
| `smoke-check` | before a playtest | static checks + manual critical path |

## The orchestrator loop

```
restate (1 line) → classify (consultation | implementation) → inspect → route (fewest agents)
   → brief (template) → [specialists] → verify (diff, dry run, rollback log, captures, numbers) → report
```

Sub-agents start without the conversation history and cannot start other agents. The orchestrator therefore writes
complete briefs, chains the phases (spec → build → QA) and applies **one writer per file**.

## How agents touch Unity

Agents never hand-edit scene YAML. They write a short C# editor script that runs in the open editor, and every script
does three things:
- it uses `ScopedEdit`: hierarchy root, dry run, refusal outside the scope;
- it writes a `RollbackLog`;
- it takes before/after views with `SceneCapture`.

Ways to run such a script:
- **Unity CLI eval** (what the original project used): `unity command script eval --file tool.cs` against the open
  editor. This is optional, and depends on your Unity version/tooling.
- **Menu items / `[InitializeOnLoad]` scripts** in an `Editor/` folder, run by the user.
- **Unity MCP servers**, if you use one: the same tools apply.

## Memory and knowledge

Claude Code's auto-memory is per user and machine. Durable project knowledge must therefore end up in versioned files:
- `project-context.md` (facts, scene zones, known traps);
- the rules;
- `docs/`.

Treat memory as a cache, not as the source of truth. If something is learned twice, write it into a rule.
