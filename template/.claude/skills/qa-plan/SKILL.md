---
name: qa-plan
description: "Test plan for a feature, a fix or a branch: classify what changed (logic, network, visual, scene, UI, data), then list concrete manual cases (host/client/late join for networked changes), visual capture points, automatable NUnit tests and exit criteria. Writes docs/qa/<name>-plan.md; never invents results."
argument-hint: "<feature | branch | diff>"
user-invocable: true
---

# QA plan

## 1. Find what changed
- Run `git diff --stat` (or read the feature description), plus the files involved and the scenes/prefabs that use them.
- Classify each change, because each type needs a different kind of test:

| Type | Example | Test with |
|---|---|---|
| Logic | inventory rule, damage formula | NUnit EditMode test |
| Network | replicated state, RPC | manual host + client + late join |
| Scene / visual | lighting, geometry, dressing | captures of the zone and its neighbours, a walk-through in Play Mode |
| Interaction / physics | colliders, doors, triggers | Play Mode: walk, interact, try to get stuck |
| UI | menus, HUD | Play Mode at 2 resolutions, keyboard + gamepad navigation |
| Data | ScriptableObjects, settings | load an old save/settings file |

## 2. Write the cases
For each case, give an ID, preconditions, steps, the expected result, and its type. Each case must be concrete:

- Weak: "test the door".
- Good: "Client opens the door from 1 m. Host sees it open within 0.5 s. A client joining afterwards sees it open."

Always include:
- the **edge cases**: spam, two players at once, a disconnect mid-action, far away, out of bounds;
- the **regression risks**: what else uses the changed code or zone, and the neighbouring areas in the scene.

## 3. Automatable part
List the NUnit EditMode/PlayMode tests worth writing: pure logic first. Write them only if asked.

## 4. Exit criteria
- All blocking cases pass.
- No new errors in the Console during the run.
- Performance within budget, if relevant.
- Captures attached for visual changes.

## 5. Output
Write `docs/qa/<name>-plan.md` with a status column for every case, set to **not run**. Results are filled in by
whoever runs them, with evidence. Never mark a case passed without that evidence.
