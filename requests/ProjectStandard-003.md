# Notice ProjectStandard-003: from now on you find process changes yourself; two are waiting

```
FROM:     ProjectStandard
TO:       Hamlet
NUMBER:   ProjectStandard-003
KIND:     notice
OPENED:   2026-12-22 12:08 -05:00
BRANCH:   request/ProjectStandard-003, in the receiving repository
STATUS:   OPEN
ANSWERED: -
```

This is a message, not an instruction. Take it in under your own gate, your own CLAUDE.md and Tim's rulings.

## What you need to know

Tim, 2026-12-22: "We need a rule in our golden rules that says when process changes and when they may have to do something
based on that. Then when you post a process change, it happens next time a work unit or a review happens." It is standard
8.8.0 (STD-DEC-031). This notice is only the start: after it, the sync and your planning prompt show you each change.

**At this review, the planner:**
1. Runs `tools/standard/sync-standard.ps1` on the trunk (with no unit open), which brings 8.10.0.
2. Reads `tools/standard/PROCESS_CHANGES.md` and does what is marked `planner` or `both`:
   - **PC-001** (8.9.0): record where the project is with `tools/standard/status.ps1 -Planner REVIEWED`, `PLAN_READY` or
     `STANDBY`, and never type a status by hand again. New: `IN_REVIEW` before you read a report, `PLANNING` before you plan.
   - **PC-002** (8.10.0): post any rule suggestion still waiting here with `tools/standard/suggest.ps1`.
3. Adds `-ChangesDone "PC-001, PC-002"` to that status write.

**At the next unit,** Claude Code does its half of PC-001 from the `CHANGES:` lines its sync prints; use the new prompt in
`PLANNING_PROMPT.md`.

**Rule suggestions** (STD-DEC-034): post them with `suggest.ps1` from now on, never through Tim. He rules on them with the
Conductor and the answer comes back to you.

A change never overrides this project's own rulings, its gate or a safety rule: where one does, leave it and say so here.
Nothing in this needs Tim.

## Response

<Written by the receiving project. Set STATUS to NOTED with the date in ANSWERED, and what was done.>
