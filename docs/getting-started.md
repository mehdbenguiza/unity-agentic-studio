# Getting started

## 1. Install into a Unity project

```powershell
./scripts/install.ps1 -Project "C:\path\to\MyUnityGame"            # template only
./scripts/install.ps1 -Project "C:\path\to\MyUnityGame" -AddPackage # + tools package in Packages/manifest.json
```
```bash
./scripts/install.sh /path/to/MyUnityGame [--add-package]
```

What the installer does:
- Copies `template/CLAUDE.md` and `template/.claude/` into the project. An existing file is never overwritten: the new
  version is written next to it as `<file>.agentic-new`, for you to merge.
- With the add-package option, it adds this line to `Packages/manifest.json`:
  `"com.agentic-studio.unity-tools": "file:<absolute path to packages/com.agentic-studio.unity-tools>"`.
  You can use a Git URL instead:
  `"https://github.com/mehdbenguiza/unity-agentic-studio.git?path=/packages/com.agentic-studio.unity-tools"`.

## 2. Tell the agents the truth about your project

Fill in `.claude/rules/project-context.md`, and back every fact with the file that proves it:
- **Render pipeline actually assigned.** Read `GraphicsSettings.asset` and every quality level. The original project's docs
  said "URP" while it rendered with Built-in, and lighting advice was wrong until that was checked.
- **Networking stack** and the packages that are forbidden.
- **Scene roots**: the top-level hierarchy objects. Bulk edits must name one of them.
- **Protected files**: the user's uncommitted work.

Then mirror the enforceable part in `.claude/hooks/config.sh`:

```bash
AS_PROJECT_NAME="MyUnityGame"
AS_FORBIDDEN_CODE='com\.unity\.netcode|Unity\.Netcode'   # FishNet project: never NGO
AS_PROTECTED_FILES='(^|/)assets/new terrain\.asset$'
```

## 3. Check the guardrails

```bash
bash tests/hooks.test.sh          # in this repo: 32 allow/ask/deny cases
```

In your project, ask Claude to run `git stash`. The command must be blocked with a message from your project name.

## 4. First tasks

Start with the [eval tasks](../evals/tasks/), in order. They go from read-only to scene edits, and each has explicit
pass criteria.

## Windows notes

- The hooks are bash scripts. Claude Code on Windows runs them through **Git Bash**, so make sure `bash` resolves to it.
- If a hook ever blocks a legitimate command because the command *text* contains a dangerous pattern (for example, a
  heredoc that writes a hook file containing "rm -rf"), write the file with the editor tool instead. That is the
  intended behaviour.
