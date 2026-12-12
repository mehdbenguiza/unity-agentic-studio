# Agentic Studio Unity Tools

Editor tooling that makes AI-agent scene edits **scoped, reversible and observable**:

| Tool | What it does |
|---|---|
| `ScopedEdit` | Bulk edit limited to one hierarchy root. Dry run grouped by root; matches outside the root are refused |
| `RollbackLog` | JSON snapshot of every object before it changes. Restore with *Tools ▸ Agentic Studio* |
| `SceneCapture` | Off-screen before/after captures, side-by-side montages, mean luminance |
| `RoomVolume` + `LightLeakScanner` | Find unshadowed lights whose light reaches other rooms through walls |

Install with `"com.agentic-studio.unity-tools": "file:<path>"` in `Packages/manifest.json`, or with a Git URL using
`?path=/packages/com.agentic-studio.unity-tools`. Add `AgentRollback/` to your `.gitignore`, unless you want to keep
the logs as an audit trail.

Documentation: [docs/tools.md](../../docs/tools.md). License: MIT.
