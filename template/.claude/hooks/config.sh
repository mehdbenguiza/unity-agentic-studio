#!/usr/bin/env bash
# Project-specific settings for the guard hooks. Edit this file for your project.

# Name shown in hook messages.
AS_PROJECT_NAME="MyUnityGame"

# Extended regex of package ids / namespaces the agents must never introduce (empty = none).
# Example for a FishNet project: 'com\.unity\.netcode|Unity\.Netcode'
AS_FORBIDDEN_CODE=''
AS_FORBIDDEN_REASON='this package is not allowed in this project (see .claude/rules/project-context.md).'

# Extended regex (lower-case, forward slashes) of files that hold the user's own uncommitted work.
# Writing to them asks for confirmation. Example: '(^|/)assets/new terrain\.asset$'
AS_PROTECTED_FILES=''
