# Project context — fill this in

This file is the single place for facts that are specific to your game. Agents read it first. Keep every fact backed by
a file path, and mark anything you have not checked as **unverified**.

## Identity
- Game: {{name, genre, single/multiplayer, camera}}
- Tone / references: {{e.g. "survival horror: RE2 remake, RE7"}}

## Technical truth (verified)
- Unity version: {{read ProjectSettings/ProjectVersion.txt}}
- Render pipeline actually assigned: {{GraphicsSettings → currentRenderPipeline; "none" means Built-in}}
- Networking: {{package + version from Packages/manifest.json, topology: host / dedicated / none}}
- Forbidden packages: {{e.g. "com.unity.netcode.gameobjects — FishNet is the only networking stack"}}
  → mirror this in `.claude/hooks/config.sh` (`AS_FORBIDDEN_CODE`).

## Where things live
- Playable reference scene: {{Assets/.../Main.unity}}
- Gameplay code: {{Assets/.../Scripts}}
- Network prefabs registry: {{e.g. DefaultPrefabObjects.asset}}
- Resources folder policy: {{"only code-loaded assets — everything in Resources ships in the build"}}

## Scene zones (used by the scope guard)
List the top-level hierarchy roots and what they are. Bulk edits must name one of these roots.
| Root | What it is |
|---|---|
| {{House2/}} | {{the second house, interior + yard}} |

## Files holding the user's own uncommitted work
{{list them, and add them to AS_PROTECTED_FILES in .claude/hooks/config.sh}}

## Known traps
- {{e.g. "Camera.main is null in play: no MainCamera tag"}}
