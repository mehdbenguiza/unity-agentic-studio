# Contributing

Contributions are welcome, especially **eval results** from other projects and **incidents** that led to a new safeguard.

## Ground rules
- Every new safeguard says which real mistake it prevents (see `docs/safeguards.md`).
- Every hook change comes with test cases in `tests/hooks.test.sh` (allow, ask and deny).
- Package changes must pass `bash tests/compile-check.sh` (needs a local Unity install). Say which Unity version you used.
- Keep the template generic: no project names, personal paths, server addresses or game assets.
- New agents need a reason: a different tool list or model, not just a different topic (`docs/architecture.md`).

## Sharing eval results
Add `evals/results/<date>-<task>-<model>.md` with:
- the Claude Code version and model;
- your project type (genre, render pipeline, networking);
- the rubric score with evidence links;
- what failed.

Failures are as useful as successes.
