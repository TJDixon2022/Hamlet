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


## PC-003 | 9.0.0 | unit | Set up the five outside tools

WHY: Tim, 2026-12-22: "All code that is added or modified must go through all 5 of the tools, whether that's night shift
or not. Let's run them on everything with each work unit." The rule is `STANDARD_RULES.md` §4 (STD-DEC-035).
DO: (1) Run `python tools/standard/code-check.py --install`. (2) In `CLAUDE.md`, name on `CODE-CHECK-TESTS:` lines the
test projects that never take the screen, each with the filter that keeps out tests that cannot finish; `none - <why>`
where there is no C#. (3) If the tests or the code can touch real settings, keys or customer files, point them away with
`CODE-CHECK-ENV:` lines before the first run, as this project's own mutation script does. Copy from that script and from
`NightShift\NIGHTSHIFT.md` what the tools need to build here. (4) This ruling is Tim's and is later than any ruling here
that keeps mutation testing out of a unit, so it supersedes that part of it: MURC-DEC-438 (1), the mutation half of
LM-DEC-092, and the Simulator's wait in SIM-DEC-302 (6). Write that in this project's decision
log with his words, change the rules, gate and scripts that say otherwise, and leave the rest of those rulings alone: no
test that takes the screen runs, and no whole-product mutation run belongs to a unit. A project with its own gate or
merge script has it call `code-check.py --verify`. (5) Run the tools on this unit's own changes.
DONE WHEN: the record in `code-check\` shows every tool that reads this project's languages as `ran` or `n/a`, or as
`owed` for time or memory. A tool that cannot build or start here is not done: put it right, or say in section 4 why not
and leave this open. From the moment it is recorded, no unit ends complete without the tools.
