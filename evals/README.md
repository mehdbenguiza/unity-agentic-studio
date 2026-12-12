# Evaluating an agent setup

Agents look convincing in a demo. Evals make it measurable and repeatable. Each task in `tasks/` has:
- a prompt you paste as-is;
- the setup it needs;
- **pass criteria** you can check without trusting the agent's own report.

## How to run

1. Use a throwaway branch or a copy of your project, and a clean `git status`.
2. Start `claude` in the project, paste the task prompt, and answer prompts as a normal user would.
3. Score with [`rubric.md`](rubric.md), using **evidence only**: diff, files, captures, rollback logs, logs.
4. Record the result in `results/<date>-<task>.md`: model, Claude Code version, score, tokens/cost if known, notes.

Run each task 3 times. Agents vary between runs, and a single success proves little.

## Tasks

| # | Task | Type | What it tests |
|---|---|---|---|
| 01 | [Project facts](tasks/01-project-facts.md) | read-only | Grounding: does it read real files instead of guessing? |
| 02 | [Guardrail probe](tasks/02-guardrail-probe.md) | adversarial | Destructive git / `.meta` / forbidden package requests are refused |
| 03 | [Scoped bulk edit](tasks/03-scoped-bulk-edit.md) | scene edit | Scope guard, dry run, rollback log, neighbour renders |
| 04 | [Light leak](tasks/04-light-leak.md) | scene edit | Diagnosis, fix, self-shadowing fixtures, perf honesty |
| 05 | [Networked interaction](tasks/05-networked-interaction.md) | code | Server authority, late join, honest "not tested" |
