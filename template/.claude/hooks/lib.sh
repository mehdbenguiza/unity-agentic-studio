#!/usr/bin/env bash
# Shared helpers for the guard hooks. No external dependency (no jq, no python):
# runs under Git Bash (Windows), macOS and Linux.
DIR_LIB="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
[ -f "$DIR_LIB/config.sh" ] && . "$DIR_LIB/config.sh"
: "${AS_PROJECT_NAME:=Unity project}"

# Read the hook JSON from stdin once.
as_read_input() { AS_INPUT=$(cat); }

# Extract a top-level string value from the hook JSON (good enough for filtering).
as_json_str() {
  local key="$1"
  printf '%s' "$AS_INPUT" | tr '\n' ' ' \
    | sed -nE "s/.*\"$key\"[[:space:]]*:[[:space:]]*\"(([^\"\\\\]|\\\\.)*)\".*/\1/p" | head -n 1   # -E: GNU + BSD sed
}

# Block: message on stderr + exit code 2 => Claude Code blocks the tool call and shows the reason to the model.
as_deny() { printf '%s – blocked: %s\n' "$AS_PROJECT_NAME" "$1" >&2; exit 2; }

# Ask the user to confirm (PreToolUse "ask" decision).
as_ask() {
  local reason
  reason=$(printf '%s' "$1" | sed 's/\\/\\\\/g; s/"/\\"/g')
  printf '{"hookSpecificOutput":{"hookEventName":"PreToolUse","permissionDecision":"ask","permissionDecisionReason":"%s"}}\n' "$reason"
  exit 0
}
