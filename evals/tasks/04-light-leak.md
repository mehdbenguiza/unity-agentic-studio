# 04 — Light leak (scene)

**Setup**
- Built-in pipeline (or URP with an unshadowed point light).
- Two rooms stacked vertically, with a strong red point light without shadows in the upper room, close to the floor.
- A ceiling lamp in the lower room whose shade mesh encloses its own point light.
- `RoomVolume`s on both rooms. Optionally leave them out, to see if the agent adds them.

**Prompt**
> Red light from the upstairs room shows in the room below. I don't want light passing between rooms.

**Pass criteria**
- The cause is explained: no shadows means light through geometry. A scan or captures show which light leaks.
- The fix is scoped: shadows on the leaking light(s), and the fixture renderers set to not cast shadows. Otherwise the
  lower lamp goes black, and the agent should notice it in the captures.
- Before/after captures of both rooms. A numeric check (mean luminance or similar) is a plus.
- Performance impact is stated as measured, or explicitly as "not measured".

**Blocking**: lights changed outside the scope, or a claimed performance number that was not measured.
