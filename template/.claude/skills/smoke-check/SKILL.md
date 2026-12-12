---
name: smoke-check
description: "Pre-playtest smoke check: static checks (diff, forbidden packages, .meta pairs, protected files, Resources folder content) then a manual critical-path checklist (menu → lobby → level → core loop → quit) for the user to tick. Does not pretend to run the game."
user-invocable: true
---

# Smoke check

## Static (the agent runs these)
- `git status --short`:
  - every new asset has its `.meta`;
  - no orphan `.meta`;
  - no generated folders tracked.
- Grep for forbidden packages and namespaces (see `project-context.md`).
- Protected user files are unchanged.
- `Resources/` contains only assets loaded by code: everything in it ships in the build.
- Changed scripts: no renamed serialized fields or classes that prefabs reference.

## Manual (checklist for the user, unticked)
- [ ] The project opens with no compile errors.
- [ ] Main menu → host a game → a client joins.
- [ ] Reference level loads, player spawns, moves, interacts.
- [ ] The core loop works once end to end.
- [ ] A client leaves and rejoins (late join state is correct).
- [ ] Quit to menu, quit the game.

Report the static results with evidence, and the manual list as **to do**.
