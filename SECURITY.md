# Security

## Scope
This repository contains hooks and permission settings that limit what an AI agent can do in your project. Consider
it a security issue if a hook can be bypassed in a way that allows any of the following:
- destructive git;
- recursive deletion;
- `.meta` edits;
- a forbidden package.

Report it privately through GitHub's "Report a vulnerability" (Security tab). Please do not open a public issue.

## Known limits (not vulnerabilities)
- Hooks match command **text**. A sufficiently indirect command (a script file that runs `git reset --hard`) is not seen.
  Deny rules and the agent's rules are the second layer, and human review is the third.
- In `bypassPermissions` mode, "ask" decisions may pass without a prompt. Only "deny" is guaranteed.
- The agents run with your user's rights. Never run them in a folder that holds secrets they do not need, and keep
  `.env` files out of reach (`settings.json` denies reading them).

## What to keep out of a public fork
- API keys, server addresses, cloud account details.
- `.claude/settings.local.json` (personal permissions).
- Game assets you do not have the right to distribute.
