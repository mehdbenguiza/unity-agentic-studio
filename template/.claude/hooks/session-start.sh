#!/usr/bin/env bash
# SessionStart — shows the Git state and key rules. Informational only, never blocks.
DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
. "$DIR/lib.sh"
ROOT="${CLAUDE_PROJECT_DIR:-.}"
command -v git >/dev/null 2>&1 || { echo "$AS_PROJECT_NAME: git not found in PATH, Git state not shown."; exit 0; }
BR=$(git -C "$ROOT" branch --show-current 2>/dev/null)
ST=$(git -C "$ROOT" status --short 2>/dev/null)
N=$(printf '%s' "$ST" | grep -c . 2>/dev/null)
echo "$AS_PROJECT_NAME — branch: ${BR:-unknown} — modified/untracked files: ${N:-0}"
if [ -n "$ST" ]; then
  printf '%s\n' "$ST" | head -n 15 | sed 's/^/  /'
  [ "${N:-0}" -gt 15 ] && echo "  … (truncated)"
  echo "These changes belong to the user: never overwrite or commit them, no reset/clean/stash."
fi
echo "Reminders: scoped edits + dry run first · rollback log for every scene change · before/after renders · say what was NOT verified."
exit 0
