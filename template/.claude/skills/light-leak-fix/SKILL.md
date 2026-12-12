---
name: light-leak-fix
description: "Find and fix light passing between rooms (a light without shadows lights through walls/floors): mark rooms with RoomVolume, scan with LightLeakScanner, enable shadows on leaking lights, stop fixtures from shadowing their own lamp, verify with captures and a performance measurement."
argument-hint: "[hierarchy root]"
user-invocable: true
---

# Light-leak fix

1. **Rooms**:
   - Make sure each room has a `RoomVolume`: a BoxCollider trigger on the "Ignore Raycast" layer.
   - If the project already defines rooms in data, generate the volumes from it in a scoped edit.
2. **Scan** (read-only):
   ```csharp
   var report = LightLeakScanner.Scan(rootPath: "House2/", raysPerLight: 900, threshold: 0.015f);
   Debug.Log(report.Summary());   // light → room it lives in → rooms it reaches, estimated intensity
   ```
3. **Fix** in a `ScopedEdit`:
   - Leaking lights get `LightShadows.Hard`, strength 1, Low resolution for small ranges (Medium otherwise) and a near
     plane of 0.1.
   - Renderers that enclose a fixed light (shade, globe, bulb) get `ShadowCastingMode.Off`. Otherwise the lamp is black.
   - Alternative for a weak leak: reduce the range.
   - Upward ceiling-fill spots with a wide cone can leak through the slab above even with shadows: lower the shadow
     bias, or use a shadowed point light placed above the furniture (see `rendering.md`).
4. **Verify**:
   - Capture the leaking room and the source room, with and without the fix.
   - Measure the brightness per view: if a room got much darker, find which light lost its contribution. It may be a
     self-shadowing fixture.
5. **Performance**:
   - Shadowed point lights render 6 shadow maps. Profile in Play Mode.
   - Consider a runtime budget that turns off shadows for lights that light no visible surface.
6. **Report** the number of lights fixed and renderers changed, the rollback log, the captures and the performance numbers.
