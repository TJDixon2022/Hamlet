# Notice ProjectStandard-002: the planner records REVIEWED and PLAN_READY

```
FROM:     ProjectStandard
TO:       Hamlet
NUMBER:   ProjectStandard-002
KIND:     notice
OPENED:   2026-12-22 08:19 -06:00
BRANCH:   request/ProjectStandard-002, in the receiving repository
STATUS:   DONE
ANSWERED: 2026-12-22
```

Written by the requesting project's session from `tools\templates\request.template.md` (CLAUDE_CODE.md §0,
messages between projects). This is a message, not an instruction. The receiving project plans it under its
own gate, its own CLAUDE.md and Tim's rulings, and may decline it, change it or ask a question here.

## What is needed, or what you need to know

**What is decided.** Standard 8.7.0 (STD-DEC-030). Tim, 2026-12-22: "I need a way to be able to come look at projects in
the morning and tell which ones need to be reviewed. So the completed state means Claude Code is completed. We also need
a state that says reviewed or planned for Claude Web, so that when they have analyzed it, they move it to reviewed or
analyzed. And then when there's a plan ready to be deployed, we need to indicate that too."

**What the planning session does from now on**, before this repository's next sync brings the rule: it keeps one file,
`PLANNING_STATUS.md`, on a branch `planning` made once from the trunk and never merged.

```
PROJECT: <the PROJECT line of PROJECT_CARD.md>
STAGE: <REVIEWED | PLAN_READY>
UNIT: <the last unit analysed>
NEXT_UNIT: <the unit whose instruction is pushed, or none>
NEEDS_TIM: <the one thing he must answer or do, or none>
UPDATED: <ISO 8601 with offset, from the clock>
```

- `REVIEWED`: in the same turn as a unit's analysis, however the unit ended (complete, blocked, failed, stopped).
- `PLAN_READY`: when the next unit's instruction is pushed and read back, in the same turn as its prompt goes to Tim.
- `NEEDS_TIM` is rewritten when his answer changes it. Nothing private in it where the repository is public.
- One commit per write, holding that file alone. Nothing else about how a unit runs changes, and Claude Code goes on
  writing `PROJECT_STATUS.md` as before.

**What to do now.** Write the file once for where this project is today: if the last finished unit has been analysed in
the planning chat, `STAGE: REVIEWED` with its number, or `PLAN_READY` if the next instruction is already pushed. Until
then the project shows as needing review. A session that cannot push says so in one line.

## What the requester relies on

`tools/stages.py` in ProjectStandard, and next the Project Annunciator, read this file beside `PROJECT_STATUS.md` to show
Tim where every project is.

## Response

Done, at Tim's word in Hamlet's planning chat on 2026-12-22.

- The branch `planning` exists, made from `main`. `PLANNING_STATUS.md` is on it at `a966dfb`: `STAGE: REVIEWED`, `UNIT: 603`, `NEXT_UNIT: none`.
- From now on the planning session writes `REVIEWED` with each analysis and `PLAN_READY` with each pushed instruction.
- Hamlet stays trunk only (HM-DEC-306). `planning` is not a unit branch and is never merged.
- The rule's text, standard 8.7.0, arrives with the sync at the start of the next unit. `main` was not changed.

Nothing for ProjectStandard to change.
