---
name: scoped-scene-edit
description: "Safe procedure for any bulk change to an open Unity scene (swap meshes/materials, toggle objects, change lights, place generated geometry): scope to a hierarchy root, dry run grouped by zone, apply with Undo and a rollback log, verify with captures. Use before writing any editor script that touches more than one scene object."
argument-hint: "<hierarchy root> <what to change>"
user-invocable: true
---

# Scoped scene edit

Every step is mandatory. The procedure exists because a script that selected objects "by prefab name" once changed 33
fence sections in the wrong house.

## 1. Restate
One line: the root (e.g. `House2/`), what changes, and how ambiguous words were read.

## 2. Measure the zone
- List the children of the root and their bounds.
- If geometry matters, raycast real positions (façades, floors, sills). Never guess dimensions from names.

## 3. Dry run
Use `AgenticStudio.Editor.ScopedEdit`:

```csharp
var edit = new ScopedEdit("House2/", "swap fence mesh");
var targets = edit.Collect<MeshRenderer>(r => r.GetComponent<MeshFilter>()?.sharedMesh?.name == "fence_LOD0");
Debug.Log(edit.DryRunReport());     // grouped by top-level root; anything outside the scope is listed as REFUSED
```

If the report shows **refused** objects or an unexpected count, fix the filter. Do not apply.

## 4. Apply
```csharp
edit.Apply(targets, r => { /* change r */ });   // Undo-registered, scene marked dirty
edit.Log.Save();                                // rollback log: Library-independent JSON in your scratch folder
```

## 5. Verify
- `SceneCapture` from the same cameras before and after: the target **and** the neighbouring zones.
- Read the captures critically: look for intersections, floating objects, leaks, and things changed outside the zone.
- If walkable or interactive objects changed, run a Play Mode check.
- Save the scene only after verification, and say so in the report.

## 6. Report
Root, counts, rollback log path, capture paths, and the checks done and not done.
