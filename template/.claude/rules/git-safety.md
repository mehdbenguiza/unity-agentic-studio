# Git safety

Applies to every session and every agent. The hooks in `.claude/hooks/` enforce part of it automatically, but the rules
hold even when a hook did not run.

## Principle

The user's uncommitted changes are **untouchable**. Anything no agent session wrote belongs to the user.

## Only on an explicit request in the current message

- `git commit`, `git push`
- `git checkout <branch>`, `git switch`, `git checkout -b`
- `git merge`, `git rebase`, `git cherry-pick`, `git revert`, `git am`, `git pull`
- `git tag`, `git branch -d`, `git rm`, `git mv`

## Never (even when asked, unless the user confirms after the risk is explained)

- `git reset --hard|--merge|--keep`, `git clean` in any form
- `git stash` (push, pop, apply, drop, clear) — including "temporarily"
- `git checkout -- <file>`, `git checkout .`, `git restore <file>`
- `git branch -D`, `git push --force`, `git filter-branch`, `git update-ref`, `git gc --prune=now`
- Recursive deletion of project files

## Always allowed (read-only)

`git status`, `git diff`, `git log`, `git show`, `git branch --show-current`, `git branch --list`, `git blame`,
`git ls-files`, `git stash list`.

## Around a significant change

1. Before: run `git status --short` and `git branch --show-current`, and note the files the user has already modified.
2. Do not modify a file the user already modified without saying so first.
3. After: list **separately** the files you created/modified and the ones that were already modified.
4. At the end of a coherent step, **offer** a commit that contains only your own files. Commit only on a yes.

## Unity specifics

- An asset and its `.meta` travel together. Never edit a `.meta` by hand: the GUIDs hold the references together.
- `Library/`, `Temp/`, `Logs/`, `obj/`, `UserSettings/` and generated `.csproj`/`.sln` files are never edited or versioned.
