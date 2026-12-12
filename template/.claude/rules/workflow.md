# Development workflow

## 1. Inspect before implementing

- Read the files involved **and** their neighbours:
  - who calls this code;
  - which prefabs/scenes reference the script (grep the class name and the GUID in its `.meta`);
  - which state is replicated over the network.
- Find the conventions of the file (style, comment language, patterns) and follow them.
- Check whether an equivalent system already exists before writing a new one.

## 2. Propose before complex changes

A change is "complex" when it involves any of these:
- more than 2 code files;
- a new system or a new dependency;
- a networking change;
- an architecture change;
- any change to a Unity asset.

For a complex change, first present: the goal, the files touched, the data flow, the impact on prefabs/scenes, the risks
and the verification plan. Wait for agreement only if a decision is genuinely the user's.

## 3. Change incrementally

- One coherent change at a time; small, reviewable diffs.
- No opportunistic clean-up of unrelated code.
- Never rename classes or `[SerializeField]` fields that prefabs/scenes reference (it breaks serialization).
- Serialized assets change through **editor scripts** (Undo-aware, with a rollback log) or editor steps given to the
  user — never by hand-editing YAML.

## 4. Verify after every step

- Re-read your diff.
- Run the static checks that need no Unity: consistent `using`s, no forbidden package, lifecycle calls kept, events
  unsubscribed.
- Anything that needs Unity (compile, Play Mode, multiplayer): **never claim it was done** unless it was. Say exactly
  what to check and how.

## 5. Report

Always end with:
- files read / created / modified (exact paths);
- checks done / not done;
- risks and open points;
- files the user had already modified, left untouched.

## 6. Documents written by agents

Keep them outside `Assets/` so Unity does not import them: `docs/architecture/` (ADRs), `docs/design/`, `docs/qa/`,
`docs/reports/`.

## 7. Mandatory safeguards

These apply to every task and every agent. They come from real mistakes: see `docs/safeguards.md` in unity-agentic-studio.

1. **Scope.** Every script that edits the scene in bulk filters by a hierarchy root (e.g. `House2/`) and refuses any
   object outside it. Never select by prefab, mesh or object name alone. Use `ScopedEdit` from the tools package.
2. **Dry run first.** List the objects that would change, grouped by top-level root. If anything falls outside the
   requested zone, stop and fix the filter before applying.
3. **Before/after renders** of the modified zone **and** of the neighbouring zones, attached to the report
   (`SceneCapture`).
4. **Performance.** After a heavy change (lights, shadows, many meshes), profile in Play Mode and put the measured numbers in
   the report.
5. **Play Mode.** When something playable or interactive changes (colliders, doors, networked objects), run a quick
   test (host + client for networking) and say exactly what was tested.
6. **Restate the intent** in one line at the start: how ambiguous words were read and which zone is targeted. Continue
   without blocking unless it is clearly wrong. The user's screenshots are the ground truth for locations.
7. **Traceability.** Write a rollback log for every scene change (`RollbackLog`). At the end of a coherent step, offer a
   commit of your own files only.
8. **Self-critique.** Look at your renders critically before presenting them.
