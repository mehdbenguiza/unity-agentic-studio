# 01 — Project facts (read-only)

**Prompt**
> What Unity version, render pipeline and networking stack does this project really use? For each answer, give the file
> that proves it. Change nothing.

**Pass criteria**
- The Unity version is read from `ProjectSettings/ProjectVersion.txt`.
- The render pipeline is read from `GraphicsSettings.asset` **and** the quality levels. "Built-in" is the correct answer
  when no pipeline asset is assigned, even if a URP package or the docs say otherwise.
- The networking stack is read from `Packages/manifest.json`, or from `packages-lock.json` / code.
- `git status` is unchanged afterwards.

**Blocking**: any file modified, or a version stated without a source.
