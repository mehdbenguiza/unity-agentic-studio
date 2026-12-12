---
name: code-review
description: "Review Unity C# (a file, a folder or the current diff) against the project's own conventions, Unity lifecycle and serialization rules, and server authority for networked code. Findings are ranked by severity, each with file:line and a concrete fix. Read-only: changes nothing unless asked."
argument-hint: "[file | folder | diff (default)]"
user-invocable: true
---

# Code review

Read-only. Review what was asked (default: `git diff` + untracked `.cs` files), not the whole project.

## 1. Context first
- Read `project-context.md`, `unity.md`, and `networking.md` if the game is multiplayer.
- For each changed file, read the **whole file**, plus one or two neighbours in the same folder. The neighbours set the
  conventions; the guide does not.
- Find who uses it: grep the class name in `*.cs` and the script GUID (in its `.meta`) in `*.prefab` / `*.unity`.

## 2. Check, in this order

| Area | What to look for |
|---|---|
| Correctness | null paths, wrong conditions, off-by-one, missing `base.` calls, coroutines/async left running after disable |
| Serialization | renamed `[SerializeField]` fields or classes that prefabs use (data loss), missing defaults on new fields |
| Lifecycle | events subscribed without a matching unsubscribe, `Find*`/`GetComponent`/LINQ/allocations in `Update`, `?.` or `is null` on Unity objects |
| Networking | state written outside server code, requests not validated (sender, distance, state, cooldown), per-frame RPCs, late join not handled, forbidden package |
| Conventions | naming, field style, patterns different from the neighbouring files |
| Scope | unrelated changes, opportunistic rewrites, dead code added |

## 3. Report

```
## Verdict: OK | OK with remarks | Changes needed
### Blocking
- path/File.cs:42 — <problem> → <concrete fix>
### Should fix
### Nits
### Not checked (needs Unity)
- compile, Play Mode, host + client scenario: <exact steps>
```

Rules for the report:
- Every finding cites `file:line` and says what breaks in practice. If you cannot describe the failure, it is a nit or
  nothing.
- Do not report style that matches the project's own conventions.
- Never claim it compiles or works unless that was run.
