# PROCESS_CHANGES.md

Process changes the Conductor has posted that a project must act on, oldest first (STD-DEC-031). Golden copy in
github.com/TJDixon2022/ProjectStandard; the sync copies it to `tools\standard\` in every project. Do not edit it there.
How it is used: `STANDARD_RULES.md` §1, *Process changes*.

A release that asks nothing of a project has no entry here: the sync alone applies it. Each entry's heading is
`## <id> | <version> | <who: unit, planner or both> | <title>`, and it holds two lines: `DO:`, what the project does,
and `DONE WHEN:`, how it knows. An entry is never reworded once released; a later entry corrects it.

---

## PC-001 | 8.9.0 | both | Every status is written by status.ps1

WHY: Tim, 2026-12-22: "What I want is for the annunciator to tell me this status, not you." Hand-written statuses
named no PC, no unit, or a state that had passed. The contract is `STANDARD_RULES.md` §3, *Where a project is*.
DO: **This unit:** write its statuses with `tools\standard\status.ps1 -Write` and end it with `-End`, though the prompt
still describes the old way. Where this project's own `CLAUDE.md`, `rules\` files or scripts tell a session to write
a status or a report commit by hand, change them to name the script; a check of their own on the status file stays.
**The planner:** record where the project is now with `status.ps1 -Planner REVIEWED`, `PLAN_READY` or `STANDBY`, and
use it and the new prompt from then on. Where a ruling fixes another form for the report commit, leave the ruling and
send ProjectStandard a request.
DONE WHEN: `status.ps1 -Check` gives the project's true state and prints no `DISAGREES` line.


## PC-002 | 8.10.0 | planner | Post the rule suggestions still waiting here

WHY: Tim, 2026-12-22: "They ought to just post to a suggestion in your repository, and I come tell you to review it."
DO: Look through this project's last reports (section 4) and what you know of its chat for any suggested change to the
shared rules, or fault in the standard's files, that was never sent. Post each with `tools/standard/suggest.ps1`. Tell
Tim one line with how many, or nothing if there are none.
DONE WHEN: `suggest.ps1 -List` shows each of them.
