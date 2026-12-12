---
name: unity-change
description: "Procedure for any Unity code or component change: locate references (class name and .meta GUID), decide code vs editor work, write code in the file's conventions, give exact editor steps, verify, report. Use before writing Unity C#."
argument-hint: "<change description>"
user-invocable: true
---

# Unity change

1. **Locate**
   - Run `git status --short` and note the files the user already modified.
   - Read the script in full.
   - Find who uses it: grep the class name in `*.cs`, and the script GUID (from its `.meta`) in `*.prefab` / `*.unity`.
   - Serialized field names are keys: never rename them silently.
2. **Decide where the change goes**

   | Need | Where | Who |
   |---|---|---|
   | logic, new component | `.cs` | agent |
   | add component / wire reference in a prefab or scene | asset | scoped editor script (with agreement) or user steps |
   | design data | ScriptableObject | agent writes the class, the asset is created in the editor |
3. **Write**
   - Follow the folder's conventions and the lifecycle rules in `unity.md`.
   - Give a new serialized field a sensible default.
4. **Editor steps**: a numbered list (scene, object, component, fields, save) for anything not done by script.
5. **Verify**
   - Re-read the diff.
   - List what needs Unity (compile, Play Mode, host + client) and mark it done only if it was run.
6. **Report** the files, the steps, the checks done and not done, and the risks.
