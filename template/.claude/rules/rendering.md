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

## Visual verification
- Every visual change gets before/after captures (`SceneCapture`) from fixed camera positions, kept in the report.
- Capture the neighbouring zones too: regressions usually show up next to the change, not in it.
- Use a temporary, hidden daylight setup (directional light + flat ambient) to judge shapes, then restore it. Judge the
  mood at the game's real lighting.
