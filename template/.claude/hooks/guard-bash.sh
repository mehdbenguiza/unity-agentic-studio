#!/usr/bin/env bash
# PreToolUse (Bash|PowerShell) — protects Git state and the user's uncommitted work.
# Blocks : reset --hard/--merge/--keep, clean, stash (except list/show), checkout -- / . / -f,
#          restore (worktree), branch -D, push --force, history rewrite, recursive deletion, forbidden packages.
# Asks   : commit, push, branch switch, merge, rebase, pull, cherry-pick, revert, tag, git rm/mv, any file deletion.
DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
. "$DIR/lib.sh"
as_read_input
CMD=$(as_json_str command)
[ -z "$CMD" ] && exit 0
C=$(printf '%s' "$CMD" | sed 's/\\"/"/g; s/\\\\/\\/g' | tr '[:upper:]' '[:lower:]' | tr -s ' \t' '  ')
G='(^|[;&|({ ]|\$\()git( -c [^ ]+| -C [^ ]+| --no-pager)* '
has() { printf '%s' "$C" | grep -Eq "$1"; }

if [ -n "$AS_FORBIDDEN_CODE" ]; then
  printf '%s' "$CMD" | grep -Eqi "$AS_FORBIDDEN_CODE" && as_deny "$AS_FORBIDDEN_REASON"
fi

# Recursive / forced deletions
has '(^|[;&|(]) ?rm +(-[a-z]*r[a-z]*f|-[a-z]*f[a-z]*r|-r +-f|-f +-r|--recursive|--force)' && as_deny "recursive/forced file deletion. Ask the user to do it."
has 'remove-item .*-r(ecurse)?' && as_deny "recursive deletion (Remove-Item -Recurse)."

# Destructive Git
has "${G}reset .*--(hard|merge|keep)" && as_deny "git reset --hard/--merge/--keep would overwrite the user's work."
has "${G}clean( |$)" && as_deny "git clean would delete untracked files."
if has "${G}stash( |$)"; then
  has "${G}stash (list|show)( |$)" || as_deny "git stash is not allowed (risk of losing uncommitted work)."
fi
has "${G}checkout( .*)? -- " && as_deny "git checkout -- <file> would overwrite working changes."
has "${G}checkout( +-[a-z]+)* +\.( |$)" && as_deny "git checkout . would overwrite all working changes."
has "${G}checkout .*(-f|--force)( |$)" && as_deny "git checkout --force would overwrite changes."
if has "${G}restore( |$)"; then
  has "${G}restore .*--staged" && ! has "${G}restore .*(--worktree|-w)( |$)" && as_ask "git restore --staged changes the index. Confirm?"
  as_deny "git restore would overwrite working changes."
fi
if has "${G}branch( |$)"; then
  printf '%s' "$CMD" | grep -Eq -- '(^| )-D( |$)|--delete +--force|--force +--delete|-d +-f( |$)' && as_deny "forced branch deletion (git branch -D)."
  has "${G}branch .*(-d|--delete|-m|-M|--move)( |$)" && as_ask "Branch deletion/rename. Confirm?"
fi
has "${G}push .*(--force|-f( |$)|--force-with-lease| \+)" && as_deny "git push --force is not allowed."
has "${G}(filter-branch|filter-repo|update-ref|reflog expire|gc .*--prune)" && as_deny "Git history rewrite/purge."

# Plain deletions always need the user's OK
has '(^|[;&|(]|xargs) ?(rm|rmdir|unlink|del|erase|rd|remove-item)( |$)' && as_ask "File deletion: nothing is deleted without the user's permission. Confirm?"

# Git operations that need an explicit request
has "${G}reset( |$)" && as_ask "git reset moves HEAD/the index. Confirm?"
has "${G}commit( |$)" && as_ask "git commit: only on the user's explicit request (git-safety rule). Confirm?"
has "${G}push( |$)" && as_ask "git push: only on the user's explicit request. Confirm?"
has "${G}(switch|checkout)( |$)" && as_ask "Branch switch / checkout: the active branch stays unchanged unless asked. Confirm?"
has "${G}(merge|rebase|pull|cherry-pick|revert|am|tag|rm|mv)( |$)" && as_ask "Git operation that changes history or the working tree. Confirm?"
exit 0
