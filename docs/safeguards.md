# Safeguards and the mistakes behind them

Each safeguard exists because something went wrong without it. The incidents are real and come from the production of
*OverExposed*.

| # | Safeguard | Incident that produced it |
|---|---|---|
| 1 | **Scope by hierarchy root.** Bulk edits name a root and refuse everything outside it. | Asked to restyle *House 2's* fence, an agent selected fence sections **by prefab name**. That also restyled 33 sections of the *street* fence in front of House 1. The user had to notice it and ask for a revert. |
| 2 | **Dry run grouped by zone.** List what would change, per top-level root, before applying. | The same incident: a grouped list would have shown "Outside_Environment: 33" next to "House2: 71" before anything changed. |
| 3 | **Before/after renders of the zone and its neighbours.** | Renders of the porch alone looked right. The broken street fence was only visible from the street. |
| 4 | **Measure performance after heavy changes.** | Enabling shadows on ~290 lights to stop leaks is correct visually but expensive. It must be profiled, not assumed. |
| 5 | **Play Mode check when something playable changes.** | New colliders on porch steps and a closet door rebuild can block the player or the door. A render cannot show that. |
| 6 | **Restate the intent in one line.** | "Change the siège" meant *the fence* (French slang in context), not a seat. Restating the intent makes such readings visible early. |
| 7 | **Rollback log for every scene change, and offer a commit of the agent's files only.** | Restoring the street fence was possible only because the old mesh/material of every changed renderer had been recorded. |
| 8 | **Self-critique of renders before showing them.** | A gable ornament rendered as a cross. A stale mesh asset (`CopySerialized` does not update mesh data) looked like broken geometry. Both were caught by looking critically before presenting. |

## Hard rules (always enforced by hooks)

- No destructive git: reset --hard, clean, stash, checkout --, restore, branch -D, push --force, history rewrite.
- No recursive deletion. Any single deletion needs confirmation.
- No `.meta` edits, and no writes into Library/Temp/Logs/obj/UserSettings or `.git/`.
- No forbidden package (configurable, e.g. "never Netcode for GameObjects in a FishNet project").
- Confirmation needed for: commit, push, branch switch, merge/rebase, serialized Unity assets, ProjectSettings, Packages,
  Claude settings/hooks.

## Important caveat: permission modes

- In `bypassPermissions` mode, a hook's **"ask"** decision may go through without a prompt. **"Deny"** (exit code 2)
  still blocks. Check the behaviour of your Claude Code version with `tests/hooks.test.sh` cases in a live session.
- If you work in bypass mode, the rules in prose are the only thing standing between the agent and an unwanted commit.
- Keep bypass mode for trusted, supervised sessions. Consider moving the "ask" cases you care about most to "deny".
