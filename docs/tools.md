# Tools package: `com.agentic-studio.unity-tools`

The package is editor-only (except the `RoomVolume` marker component) and has no dependency. It compiles against the
Unity 6000.3 assemblies (`tests/compile-check.sh`) and targets 2022.3 or newer.

## ScopedEdit

```csharp
var edit = new ScopedEdit("House2", "swap fence mesh");           // throws if the root does not exist
var fences = edit.Collect<MeshFilter>(f => f.sharedMesh && f.sharedMesh.name.StartsWith("Fence"));
Debug.Log(edit.DryRunReport());                                   // IN SCOPE / REFUSED, grouped by top-level root
if (!edit.HasRefusals) {
    edit.Apply(fences, f => f.sharedMesh = newMesh);              // Undo + rollback snapshot + scene dirty
    Debug.Log("rollback: " + edit.Log.Save());
}
```

- `Collect` scans the whole loaded scene on purpose. A match outside the root is not silently dropped: it is listed as
  **REFUSED**, so a filter that is too broad becomes visible.
- `Apply` throws if any target is outside the root, and then applies nothing.
- `SetActive` toggles objects instead of deleting them. `CreateUnderRoot` creates objects only under the root and records
  them in the log.

## RollbackLog

A JSON file in `<project>/AgentRollback/`, outside Assets so Unity does not import it. For each changed object it
records the `GlobalObjectId`, the hierarchy path and the full `EditorJsonUtility` state before the change. Created
objects are recorded so they can be removed.

- To restore: **Tools ▸ Agentic Studio ▸ Restore From Rollback Log…**, or `RollbackLog.Load(file).Restore()`. The
  restore itself can be undone.
- Limitation: created objects are found by GlobalObjectId only after the scene was saved.
- Add `AgentRollback/` to your `.gitignore`, or commit the logs if you want an audit trail.

## SceneCapture

```csharp
using (var cap = new SceneCapture("Captures/porch", 1280, 720)) {
    cap.Template = myGameCamera;                                  // optional: copy clear flags / post FX setup
    cap.Shot("before_street", new Vector3(0, 1.7f, -40), new Vector3(0, 1.5f, -60), 65);
    cap.WithNeutralDaylight(() => cap.Shot("before_shape", pos, look));
}
SceneCapture.SideBySide("Captures/porch/cmp.jpg", "Captures/porch/before_street.jpg", "Captures/porch/after_street.jpg");
float l = SceneCapture.MeanLuminance("Captures/bath/after.jpg");  // numeric "did it get darker"
```

The camera is hidden (`HideAndDontSave`) and destroyed on `Dispose`. The scene is not dirtied.

## RoomVolume + LightLeakScanner

1. Put a `RoomVolume` (BoxCollider trigger) on each room.
2. Run **Tools ▸ Agentic Studio ▸ Scan Light Leaks** on a selected root, or call
   `LightLeakScanner.Scan("House2").Summary()`.

How the scan works:
- For every enabled point or spot light **without shadows**, it casts Fibonacci-sphere rays.
- Surfaces behind the first hit would be dark if the light cast shadows. When such a surface lies in another room and the
  estimated intensity is above the threshold, it is reported as a leak.
- The scan is read-only. Fixing is up to you or the `light-leak-fix` skill.
- It is an estimate: it ignores light cookies and baked lighting, and uses an approximate falloff. Confirm with captures.

## OcclusionValidator

```csharp
var views = new List<OcclusionValidator.View> {
    new OcclusionValidator.View("living_room", new Vector3(4, 1.6f, -10), new Vector3(10, 1.4f, -12)),
    new OcclusionValidator.View("street", new Vector3(30, 1.7f, -45), new Vector3(10, 2f, -20)) };
var report = OcclusionValidator.Run(views, "Captures/occlusion");
Debug.Log(report.Summary());
```

- Renders each view twice, with occlusion culling on and off, writes both images and reports the share of pixels that
  differ. A correct bake gives 0 %: occlusion must only remove what the camera could not see anyway.
- Read-only: the scene is not modified or dirtied.
- It checks correctness, not the gain. Measure the gain in Play Mode with the `Batches Count` profiler counter, with
  occlusion on vs off.

## Blender template (`tools/blender/procedural_mesh_template.py`)

Write geometry in Unity coordinates. `U()` converts it to Blender coordinates, and the FBX export converts it back
(`axis_forward='-Z'`, `axis_up='Y'`, `bake_space_transform=True`). Verify once per project that the imported bounds
match the printed expectation. If the result is mirrored, fix `U()`.
