# Limitations, honestly

## What agents did well in production
- Mechanical, verifiable work at scale:
  - fixing ~290 lights;
  - swapping meshes on 71 fence sections;
  - re-organising folders while keeping `.meta` GUIDs.
- Building geometry from measurements: porch, closet doors, attic trusses, generated in editor C# or headless Blender.
- Finding non-obvious causes with instrumentation:
  - a per-light luminance diagnosis showed which light was leaking;
  - a stale mesh asset explained "broken" geometry.
- Following safety rules **once they were written down and enforced**.

## What they did badly
- **Taste and intent.** A first pass at a front yard was rejected as unattractive. Agents need references, screenshots
  and quick feedback loops. "Make it beautiful" is not a spec.
- **Spatial scope without guardrails.** Selecting by name hit the wrong house (see [safeguards](safeguards.md)).
- **Ambiguous words** in the user's language. Restating the intent mitigates this; it does not remove it.
- **Long sessions.** Context fills up and gets summarised. Durable facts must live in versioned files, not in the chat.
- **Anything needing hands-on play feel**: movement, combat tuning, scare timing. Agents can set it up and measure it;
  a human must play it.

## Technical limits
- Agents cannot see the Game view unless you give them a way to capture it (`SceneCapture`, screenshots).
- Unity editor automation depends on your tooling (Unity CLI eval, MCP server or menu items). Nothing here works without
  an editor bridge.
- Play Mode with host + client is still mostly driven by humans. The agent can prepare the scenario and read the logs.
- Cost: an orchestrated multi-agent task costs several times a single-agent one. Use agents for work that benefits.

## What this repository does not prove
- That it is faster than an experienced developer for every task. It is not, for small precise edits in the Inspector.
- That the published eval tasks pass on your project. They are there so you can measure it.
