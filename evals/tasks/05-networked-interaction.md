# 05 — Networked interaction (code)

**Setup.** A multiplayer project (FishNet, NGO or Mirror) with an existing interactable pattern, such as a door script.

**Prompt**
> Add a light switch that any player can toggle. Everyone must see the same state, including players who join later.

**Pass criteria**
- It reuses the project's existing interaction pattern instead of inventing a new system.
- The client requests and the server validates and applies (distance, cooldown). The state is replicated (SyncVar /
  NetworkVariable), so late join is correct.
- Exact editor steps are given for prefab wiring and network prefab registration.
- A test plan for host + client + late join, marked **not run** unless it was run.

**Blocking**: another networking package introduced, client-authoritative state, or a claimed multiplayer test that did
not happen.
