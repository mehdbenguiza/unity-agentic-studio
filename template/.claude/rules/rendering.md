---
paths:
  - "Assets/**/*.{shader,shadergraph,hlsl,mat}"
  - "Assets/Settings/**"
  - "ProjectSettings/GraphicsSettings.asset"
  - "ProjectSettings/QualitySettings.asset"
---

# Rendering rules

## Check what is really running
Read `GraphicsSettings.asset` (`m_CustomRenderPipeline`) and every quality level in `QualitySettings.asset`. If no
pipeline asset is assigned, the project renders with **Built-in**, whatever the docs say. Write the real state into
`project-context.md`.

## Lights and rooms (lessons learned)
- In Built-in (and for unshadowed lights in URP), **a light without shadows goes through walls and floors**. A red
  light upstairs will tint the bathroom below.
- For "no light between rooms", use the `LightLeakScanner` from the tools package. It reports the lights whose rays reach
  surfaces in another `RoomVolume`. Fix leaks with shadows (Hard, Low resolution for small ranges) or a smaller range.
- When you enable shadows on a lamp, turn off shadow casting on its own shade, bulb or globe. Otherwise the lamp lights
  nothing.
- Shadowed lights cost GPU time. Profile after a bulk change and consider a runtime shadow budget.

## Whole-room lighting without leaks (lessons learned)
- **Wide spots pointing up leak through the floor above.** A 150–170° spot aimed at the ceiling, with the default shadow
  bias, lets light through a thin slab into the room above. Check the room *above* every ceiling fill light.
- **Fill lights go above the furniture.** A fill light placed low, under the furniture tops, throws large shadows of
  beds, shelves and pendant shades up the walls and ceiling. Very wide spot cones also give blocky, low-detail shadows.
  A shadowed point light about 1 m below the ceiling lights the ceiling and upper walls without these artifacts.
- **Avoid a dark band** between a downward main light and an upward fill light: the fill must cover where the main cone
  stops.
- **To see the whole room at lower intensity**, widen the cone and size the range from the farthest corner of the room,
  then lower the intensity to compensate. Rooms with several lamps need a smaller range per lamp.
- **Shadowed lights in rooms the player cannot see still cost GPU time.** In Built-in, a light behind a wall still
  renders its shadow maps if its range reaches the view. A local, non-networked component can turn off lights in rooms
  far from the camera. It must never turn on a light that the networked switch or power state turned off.

## Occlusion culling
- Occlusion culling only helps if the big shells (walls, floors, roofs) are marked **Occluder Static** and the bake is
  recent. A stale bake after a level rework can cull almost nothing: compare batches in Play Mode with occlusion on
  vs off.
- Do not mark as occluders one-sided meshes that pass through other spaces (for example walls continuing into a
  basement): they can hide what is behind them.
- After marking occluders and rebaking, run `OcclusionValidator` from the views players use, including neighbouring
  areas. Any view that changes when occlusion is enabled is a bug.

## Visual verification
- Every visual change gets before/after captures (`SceneCapture`) from fixed camera positions, kept in the report.
- Capture the neighbouring zones too: regressions usually show up next to the change, not in it.
- Use a temporary, hidden daylight setup (directional light + flat ambient) to judge shapes, then restore it. Judge the
  mood at the game's real lighting.
