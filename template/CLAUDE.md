# {{PROJECT_NAME}} — entry point for Claude Code

> Generated from **unity-agentic-studio**. Fill in the `{{…}}` placeholders and `.claude/rules/project-context.md`,
> then delete this note.

## The game

{{ONE_PARAGRAPH_PITCH}} — genre, camera, single/multiplayer, references.

## Verified stack

Every line must point to the file that proves it. Never write a version you have not read.

| Item | Version / state | Source |
|---|---|---|
| Unity | {{UNITY_VERSION}} | `ProjectSettings/ProjectVersion.txt` |
| Render pipeline | {{Built-in / URP / HDRP — the one actually assigned}} | `GraphicsSettings.asset`, `QualitySettings.asset` |
| Networking | {{none / FishNet / NGO / Mirror …}} | `Packages/manifest.json` |
| Input / camera / UI | {{…}} | `Packages/manifest.json` |

## Absolute constraints

1. {{e.g. "FishNet only — never add another networking package."}}
2. Follow the existing architecture and C# conventions (`.claude/rules/unity.md`). Do not rewrite working systems to fit a pattern.
3. Never delete files without the user's permission.
4. Serialized Unity assets (scenes, prefabs, `.asset`, ProjectSettings, Packages) change through editor scripts or editor steps, never by hand-editing YAML. Never touch `.meta` files.
5. Git is read-only unless the user asks: see `.claude/rules/git-safety.md`.

## How to work

The main session follows `.claude/agents/orchestrator.md`: understand → inspect → pick the fewest specialists → brief them fully → verify → report.
Small, clear, single-domain tasks are done directly.

**Mandatory safeguards**: `.claude/rules/workflow.md` §7. In short:
- Scope every scene edit to a hierarchy root, and do a dry run before applying.
- Keep a rollback log for every scene change.
- Render before/after views of the target zone and of the zones next to it.
- Check performance and Play Mode when relevant.
- Restate the intent in one line before starting.
- Critique your own renders before showing them.

## Folders

```
{{paste the real top-level layout of Assets/ here}}
docs/        documents written by agents (reports, specs, ADRs) — outside Assets/
.claude/     agents, rules, skills, hooks, settings
```

## References

- Rules: `.claude/rules/` — `project-context.md`, `workflow.md`, `git-safety.md`, `unity.md`, `rendering.md`, `networking.md`
- Skills: `/scoped-scene-edit`, `/visual-check`, `/light-leak-fix`, `/unity-change`, `/code-review`, `/qa-plan`, `/perf-check`, `/smoke-check`
- Editor tooling: `Packages/com.agentic-studio.unity-tools` (scoped edits, rollback log, render capture, light-leak scan)
