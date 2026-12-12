#!/usr/bin/env bash
# Installs the agentic template into a Unity project without overwriting anything.
# Usage: scripts/install.sh <unity-project-path> [--add-package]
set -euo pipefail
REPO="$(cd "$(dirname "$0")/.." && pwd)"
PROJECT="${1:-}"; ADD_PKG="${2:-}"
[ -n "$PROJECT" ] || { echo "usage: $0 <unity-project-path> [--add-package]"; exit 1; }
[ -f "$PROJECT/ProjectSettings/ProjectVersion.txt" ] || { echo "Not a Unity project (no ProjectSettings/ProjectVersion.txt): $PROJECT"; exit 1; }

copied=0; side=0
while IFS= read -r -d '' src; do
  rel="${src#"$REPO/template/"}"
  dst="$PROJECT/$rel"
  mkdir -p "$(dirname "$dst")"
  if [ -e "$dst" ]; then
    if ! cmp -s "$src" "$dst"; then cp "$src" "$dst.agentic-new"; side=$((side+1)); echo "  exists, wrote $rel.agentic-new"; fi
  else
    cp "$src" "$dst"; copied=$((copied+1))
  fi
done < <(find "$REPO/template" -type f -print0)
chmod +x "$PROJECT/.claude/hooks/"*.sh 2>/dev/null || true
echo "Template: $copied file(s) copied, $side side-by-side copies (*.agentic-new) to merge by hand."

if [ "$ADD_PKG" = "--add-package" ]; then
  M="$PROJECT/Packages/manifest.json"
  PKGDIR="$REPO/packages/com.agentic-studio.unity-tools"
  command -v cygpath >/dev/null 2>&1 && PKGDIR="$(cygpath -m "$PKGDIR")"   # Git Bash: C:/… path Unity understands
  PKG="file:$PKGDIR"
  if grep -q '"com.agentic-studio.unity-tools"' "$M"; then
    echo "Package already in manifest.json."
  else
    cp "$M" "$M.bak-agentic"
    # Portable (GNU/BSD): insert the entry right after the first "dependencies": {, with a trailing comma only if the
    # block is not empty, so a one-line or empty manifest stays valid JSON.
    awk -v entry="\"com.agentic-studio.unity-tools\": \"$PKG\"" '
      { s = s $0 "\n" }
      END {
        if (!match(s, /"dependencies"[ \t\r\n]*:[ \t\r\n]*\{/)) exit 3
        pre = substr(s, 1, RSTART + RLENGTH - 1); post = substr(s, RSTART + RLENGTH)
        rest = post; sub(/^[ \t\r\n]+/, "", rest)
        printf "%s\n    %s%s%s", pre, entry, (substr(rest, 1, 1) == "}" ? "" : ","), post
      }' "$M.bak-agentic" > "$M" \
      || { cp "$M.bak-agentic" "$M"; echo "No \"dependencies\" block found; manifest.json left unchanged."; exit 1; }
    echo "Added com.agentic-studio.unity-tools to manifest.json (backup: manifest.json.bak-agentic)."
  fi
fi
echo "Next: fill in CLAUDE.md, .claude/rules/project-context.md and .claude/hooks/config.sh."
