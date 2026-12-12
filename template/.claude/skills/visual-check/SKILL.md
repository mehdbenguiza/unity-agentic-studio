---
name: visual-check
description: "Before/after visual verification of a scene change with SceneCapture: fixed cameras on the target and neighbouring zones, optional neutral daylight, side-by-side montage, and a written critique. Use after any visual or environment change, and before presenting renders to the user."
argument-hint: "<zone> [camera positions]"
user-invocable: true
---

# Visual check

1. **Define 3–6 cameras** before changing anything:
   - a wide shot of the zone;
   - a player-height shot along the main path;
   - a close-up of the detail;
   - **at least one shot of a neighbouring zone**.
2. **Capture "before"**:
   ```csharp
   using var cap = new SceneCapture("Captures/porch", 1280, 720);
   cap.Shot("before_wide", new Vector3(15,1.7f,-58), new Vector3(15,1.5f,-74), 70);
   ```
   Use `cap.WithNeutralDaylight(() => …)` to judge shapes. It adds a hidden sun and flat ambient, then restores the
   scene settings. Judge the mood in the game's real lighting.
3. **Apply the change** (see `scoped-scene-edit`).
4. **Capture "after"** with the same names, `before_` → `after_`. Build a montage: `SceneCapture.SideBySide(...)`.
5. **Critique before showing**:
   - Is the scale right?
   - Are there intersections or z-fighting?
   - Does a pattern read wrong (a gable ornament can read as a cross)?
   - Is the lighting plausible?
   - Did anything change outside the zone?
   Fix, then re-capture.
6. **Report** the montage paths and one sentence per issue found and fixed.
