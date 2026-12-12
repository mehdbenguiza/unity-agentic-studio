---
paths:
  - "Assets/**/*.cs"
  - "Packages/manifest.json"
---

# Networking rules (stack-agnostic)

Use the stack named in `project-context.md` and only that one. Never add or swap a networking package.

## Authority
- The server/host owns shared state. Clients send **requests** (ServerRpc/Command); the server validates them
  (distance, ownership, cooldown, current state) before changing anything.
- Lasting state (door open, item picked up) lives in replicated variables, so late joiners see it. One-shot events
  (sound, VFX) go through observer/client RPCs.
- Never trust a client value you can recompute on the server.

## Lifecycle
- Initialise networked behaviours in the stack's callbacks (e.g. FishNet `OnStartServer`/`OnStartClient`, NGO
  `OnNetworkSpawn`), and keep the `base.` calls.
- Every networked prefab must be registered in the stack's prefab list.

## Known pitfalls
- FishNet on a host: the client-side change callback can receive `prev == next`. Track the last applied value instead
  of relying on `prev`.
- Changing state from a client-only code path silently desyncs. Search for writes to replicated fields outside server
  methods.

## Verification
- A networking change is verified only with a host **and** at least one client (Multiplayer Play Mode or two builds),
  including a late join. Say exactly which scenario was run.
