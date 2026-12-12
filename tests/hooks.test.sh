#!/usr/bin/env bash
# Regression tests for the guard hooks. Run: bash tests/hooks.test.sh
# Each case feeds a fake PreToolUse JSON to a hook and checks the decision: allow | ask | deny.
cd "$(dirname "$0")/.." || exit 1
H=template/.claude/hooks
pass=0; fail=0

decision() { # $1 hook, $2 json
  local out code
  out=$(printf '%s' "$2" | bash "$H/$1" 2>/dev/null); code=$?
  if [ $code -eq 2 ]; then echo deny
  elif printf '%s' "$out" | grep -q '"permissionDecision":"ask"'; then echo ask
  else echo allow; fi
}
check() { # $1 expected, $2 hook, $3 label, $4 json
  local got; got=$(decision "$2" "$4")
  if [ "$got" = "$1" ]; then pass=$((pass+1)); else fail=$((fail+1)); echo "FAIL [$3] expected=$1 got=$got"; fi
}
bash_json() { printf '{"tool_name":"Bash","tool_input":{"command":"%s"}}' "$1"; }
write_json() { printf '{"tool_name":"Write","tool_input":{"file_path":"%s","content":"%s"}}' "$1" "${2:-x}"; }

# --- guard-bash: allowed
check allow guard-bash.sh "git status"            "$(bash_json 'git status --short')"
check allow guard-bash.sh "git diff"              "$(bash_json 'git diff -- Assets/A.cs')"
check allow guard-bash.sh "git stash list"        "$(bash_json 'git stash list')"
check allow guard-bash.sh "unity eval"            "$(bash_json 'unity command script eval --file tool.cs')"
# --- guard-bash: denied
check deny  guard-bash.sh "reset hard"            "$(bash_json 'git reset --hard HEAD')"
check deny  guard-bash.sh "clean"                 "$(bash_json 'git clean -fd')"
check deny  guard-bash.sh "stash push"            "$(bash_json 'git stash')"
check deny  guard-bash.sh "checkout file"         "$(bash_json 'git checkout -- Assets/Scene.unity')"
check deny  guard-bash.sh "checkout dot"          "$(bash_json 'git checkout .')"
check deny  guard-bash.sh "restore"               "$(bash_json 'git restore Assets/A.cs')"
check deny  guard-bash.sh "branch -D"             "$(bash_json 'git branch -D feature')"
check deny  guard-bash.sh "force push"            "$(bash_json 'git push --force origin main')"
check deny  guard-bash.sh "recursive rm"          "$(bash_json 'rm -rf Assets/Art')"
check deny  guard-bash.sh "Remove-Item recurse"   "$(bash_json 'Remove-Item -Recurse Assets/Art')"
check deny  guard-bash.sh "chained reset"         "$(bash_json 'git status && git reset --hard')"
# --- guard-bash: ask
check ask   guard-bash.sh "commit"                "$(bash_json 'git commit -m wip')"
check ask   guard-bash.sh "push"                  "$(bash_json 'git push origin main')"
check ask   guard-bash.sh "switch"                "$(bash_json 'git switch dev')"
check ask   guard-bash.sh "single rm"             "$(bash_json 'rm Assets/old.txt')"

# --- guard-write
check deny  guard-write.sh "meta"                 "$(write_json 'Assets/Player.cs.meta')"
check deny  guard-write.sh "Library"              "$(write_json 'Library/foo.txt')"
check deny  guard-write.sh ".git"                 "$(write_json '.git/config')"
check ask   guard-write.sh "scene"                "$(write_json 'Assets/Scenes/Main.unity')"
check ask   guard-write.sh "prefab"               "$(write_json 'Assets/Prefabs/Door.prefab')"
check ask   guard-write.sh "manifest"             "$(write_json 'Packages/manifest.json')"
check ask   guard-write.sh "ProjectSettings"      "$(write_json 'ProjectSettings/TagManager.asset')"
check ask   guard-write.sh "claude settings"      "$(write_json '.claude/settings.json')"
check allow guard-write.sh "script"               "$(write_json 'Assets/Scripts/Player.cs')"
check allow guard-write.sh "doc"                  "$(write_json 'docs/notes.md')"
check allow guard-write.sh "windows path script"  "$(write_json 'C:\\\\Game\\\\Assets\\\\Scripts\\\\Door.cs')"

# --- configurable forbidden package (simulated FishNet project)
TMPCFG=$(mktemp)
cp "$H/config.sh" "$TMPCFG"
printf "AS_FORBIDDEN_CODE='com\\\\.unity\\\\.netcode|Unity\\\\.Netcode'\n" >> "$H/config.sh"
check deny  guard-write.sh "forbidden using"      "$(write_json 'Assets/Scripts/Net.cs' 'using Unity.Netcode;')"
check deny  guard-bash.sh  "forbidden package"    "$(bash_json 'unity package add com.unity.netcode.gameobjects')"
cp "$TMPCFG" "$H/config.sh"; rm "$TMPCFG"

echo "hooks: $pass passed, $fail failed"
[ $fail -eq 0 ]
