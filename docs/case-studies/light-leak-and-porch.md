# Case study: light leaks, a closet and a front porch

*Project: OverExposed (Unity 6.3, Built-in deferred, FishNet). One user request, French, with a screenshot.*

> "Fix the closet. The red darkroom light reaches the floor-1 bathroom, I don't want light passing between rooms. And
> the House 2 entrance: change it all for a more attractive American style, with the fence too if you like. Professional
> work, not low-poly, textures that don't cost much. Act like an architect."

## 1. Light leaking between rooms

**Diagnosis.**
- The project renders with Built-in. A point light without shadows lights every surface in its range, including through
  floors.
- A per-room render pair (shadows off/on) plus a per-light luminance breakdown showed the red darkroom light upstairs
  tinting the bathroom below. It also showed others: an attic light reaching the floor-2 hall, and dome lights in a back hall.

**Fix (scoped edit, rollback log):**
- 286 lights set to Hard shadows.
- 114 fixture renderers (shades, globes, bulbs) set to not cast shadows. Otherwise the lamps go black.

| Before | After |
|:-:|:-:|
| ![](images/leak_before.jpg) | ![](images/leak_after.jpg) |

**Open point, stated in the report.** Performance with ~290 shadowed lights was not yet profiled. The user chose to
profile later.

## 2. Front porch and fence

The agent:
- measured the façade line, floor height and window sills by raycast;
- built a Craftsman porch in editor C#: deck, stone piers, 7 tapered columns, beam and soffit, standing-seam shed roof,
  entry gable, steps, railings and colliders;
- dressed it (swing, rocking chairs, ferns, lanterns with shadowed lights);
- replaced the fence with a picket design.

![](images/porch_after.jpg)

## 3. What went wrong, and why the safeguards exist

- The fence script selected sections **by prefab name**. That also restyled 33 sections of the street fence in front of
  the *other* house, which the user had not asked for.
- The user noticed it and asked for a revert. The old state was restored from the recorded mesh/material values, and
  checked with a street render:

![](images/scope_neighbour_check.jpg)

After this, the user asked for the eight safeguards in [../safeguards.md](../safeguards.md) to apply to every task:
- scope by hierarchy root;
- dry run grouped by zone;
- renders of neighbouring zones;
- performance and Play Mode checks;
- restating the intent;
- a rollback log for every change;
- self-critique of renders.

`ScopedEdit` in the tools package makes the first two impossible to skip.

## 4. Two technical lessons
- `EditorUtility.CopySerialized` does not update the vertex data of an existing Mesh asset. Overwrite it with
  `mesh.Clear()` and then set the new data. Otherwise a rebuilt gable renders as stale geometry.
- A gable ornament built from a horizontal collar and a vertical king post reads as a **cross** from the street. It was
  caught by self-critique of the render and replaced with battens and a vent.
