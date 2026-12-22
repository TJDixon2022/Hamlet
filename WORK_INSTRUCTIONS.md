PROJECT: Hamlet
ISSUED: 2026-12-21
UNIT: 602 - make Hamlet ready for its next unit

STANDARD: 8.6.0 current at planning (d92482b5); the executing session quotes the line it gets itself.

**Run budget: UNIT_RUN_BUDGET.md applies (HM-DEC-301). No survey, no engine line, no app line:** this unit
changes no file under `src` or `tests`, and unit 601 ran both lines on the same product code. The tests it
runs are named in the tasks.

## 1. The gate

```
STOP. Verify the project before reading any further.

PROJECT: Hamlet

Check the repository root:
  MUST EXIST:      SHACK_FACTS.md
  MUST EXIST:      src\Hamlet.RadioEngine\Cw\CwLearnedReader.cs
  MUST NOT EXIST:  CoreHMI.sln
  MUST NOT EXIST:  MURC.sln

If all four are not as stated, you are in the wrong repository.
REFUSE. Do not read the rest of this file, and change nothing.
Reply with only: the path you are in, which checks failed, and
"wrong project - nothing done."

If all four hold, say "Hamlet confirmed" and continue.
```

## 2. Why this unit exists

**The FT8 read guard: 0 of 1 run on LABMACHINE.** Unit 601 ended NOT READY: that guard was skipped because its
recordings are not on the PC, the planning prompt sent units to branches this project forbids, and
`README-FIRST.md` explains almost nothing. (Figures from unit 601's `output.md`.)

```
PHASE GOAL:   Hamlet meets the CW requirements
UNIT GOAL:    Clear unit 601's three reasons for NOT READY
ADVANCES:     none - this unit clears a blocker
```

Drift before this unit: 1 (unit 601's header).

## 3. Verify this instruction against the tree

**Nothing here describes the tree.** Check every claim against the files and report any mismatch. Do not edit this
file; the work follows the tree, and the report says where the two parted.

## 4. Rulings in force. Do not re-argue

- **HM-DEC-306, HM-DEC-113 - `main` only.** Tim, 2026-12-21: "Yes: Hamlet stays on main only, no unit branches."
  Rejected: `unit/<n>` branches, because three sessions once worked on a branch while `main` stood still. So the
  merge queue is not run. A `request/*` branch in another repository is not a unit branch.
- **HM-DEC-165 - no unit is complete if a mode that read the air before it reads less.** The FT8 guard shows it.
- **HM-DEC-155, HM-DEC-301 - no suite;** a test runs by its own filter, in the foreground, with a timeout.
- **Approved by Tim, 2026-12-21, for this unit:** installing `ft8_lib` from `https://github.com/kgoba/ft8_lib.git`
  at commit `9fec6ca39886edbf96f4f5e71edc76da5074e871` on this PC, outside the tree; running the standard's sync,
  which lifts the hold on syncs he gave earlier that evening; and this instruction on the public `main`. The public
  repository question itself (request Hamlet-001) stays open.

**One new ruling to record, in task 1.** Tim, 2026-12-21, in the planning chat: "these all need to be unattended.
We've moved to an unattended process. Don't make anything that I have to download or start or click OK once the
work unit is started." Take the next free id (HM-DEC-307 if nothing has taken it), newest first in both places:

- `DECISIONS.md`: **A unit is unattended once it is started.** Then his words above, verbatim. What follows: no unit
  asks him to download, start or approve anything while it runs. A step that would is not run; it goes in section 4 of
  `output.md`, and the rest of the unit carries on. *Rejected:* pausing for him, because nobody is watching.
- `CLAUDE.md` section 1: one row for it, in the form of the rows there.
- `CLAUDE.md`, under "Project lines read by the standard", one line, which the standard copies into every Claude
  Code prompt:
  `CC-RULE: Unattended (HM-DEC-307): nothing may wait for Tim. Skip a step that would open a prompt, a dialog or a window, report it, and carry on.`

## 5. Unattended

- Nobody is watching. Ask nothing, and offer no choice at the end: a question goes in `output.md` section 4.
- In every shell that runs git, set `GIT_TERMINAL_PROMPT=0` and `GCM_INTERACTIVE=never`, so a missing sign-in fails
  at once instead of opening a window.
- Start nothing elevated. Install nothing but `ft8_lib`.
- A failed task does not stop the unit. Report it and go on: the tasks do not depend on each other.

## 6. Status cadence

Write `PROJECT_STATUS.md` at each task boundary and every ten minutes while a task runs: STATE, TASK n of 5, BALL,
UPDATED from the clock, MACHINE from `COMPUTERNAME`, and NOTE saying what is moving, ending
`(step <elapsed> of <limit> min)` while a step that can hang runs. Each write is its own commit, pushed at once.
Set `RULES_AT` to the newest ruling: it still says HM-DEC-165.

**The one exception: the first status write comes after task 1.** The standard's update refuses to run while the
status says EXECUTING. Task 1 is short; say in the report that the first write was late, and that this is why.

## 7. Tasks

Commit and push each before the next. No `rules\` files exist yet; the project's rules are in `CLAUDE.md`.

**1. The ruling, and a planning prompt that keeps units on `main`.**
Record the ruling in section 4 and push it. Then regenerate `PLANNING_PROMPT.md`, which still names `unit/<n>`.
The sync will not do it: when the version is unchanged it prints `current` and exits before it writes the prompt.
If the sync did apply a newer release after the ruling was pushed, check the prompt; it may already be right.
Otherwise use the release's own updater, as the sync does. This recipe was tested on a scratch copy on 2026-12-21
(PowerShell 7 on Linux, so not yet on this PC) and changed only `PLANNING_PROMPT.md` and `STANDARD.md`. Limit 10 min:

```
$v = '<the version on the STANDARD: line of STANDARD.md>'
$t = Join-Path $env:TEMP ('standard-602-' + [guid]::NewGuid().ToString('N'))
git clone -q --depth 1 --branch "release/v$v" https://github.com/TJDixon2022/ProjectStandard.git $t
Remove-Item "$t\DRAFT.txt" -ErrorAction SilentlyContinue
'Hamlet | C:\Source\HamLet | TJDixon2022/Hamlet | main' | Set-Content "$t\this-repo.txt" -Encoding UTF8
powershell -NoProfile -ExecutionPolicy Bypass -File "$t\update-standard.ps1" -Commit -ProjectsFile "$t\this-repo.txt"
```

Check the commit holds only standard files, push `main`, and delete `$t`.
*True at the end:* `PLANNING_PROMPT.md` says "this project is trunk only", carries the CC-RULE line, and no longer
tells a session to create `unit/<n>`. Never hand-edit that file.

**2. The FT8 recordings, and the guard.**
If `C:\Source\ft8_lib` is absent, clone it there and check out the pinned commit (limit 20 min). If it is present
at the pin, leave it. If it is present at anything else, change nothing there and report it.
Do not open, port or quote `ft4_ft8_public\` inside it, run nothing from it, and commit none of it.
Then build, and run `RealOffAirAudioReachesTheTabTests.OffAirAudioAt48000ProducesRowsThroughTheTapAndTheWatch`
alone (limit 15 min). *True at the end:* it ran and was not skipped, and the report gives its result and row count.
A failure is reported as a failure, not fixed and not rerun.

**3. `README-FIRST.md`, all eleven sections.**
Write it to `README-FIRST-RULES.md`: measured or ruled, dated, under 500 lines, pointing at the records rather than
copying them. What cannot be confirmed from the tree says "not known". The prime directive is quoted verbatim from
`CLAUDE.md` 0.0, and transmit safety (0.2) is in sections 1 and 2, because a mistake here can key a transmitter.
Section 7 says only what the repository already says publicly about other projects.
*True at the end:* no `<placeholder>` text is left.

**4. A message to the Conductor. This is the drop candidate.**
Send `Hamlet-002` to ProjectStandard (check it is the next free number) from `tools\templates\request.template.md`,
KIND request, on branch `request/Hamlet-002` there. Work in a throwaway clone under TEMP, never in this tree. It says:
- `sync-standard.ps1` exits at `current` before `PLANNING_PROMPT.md` is rewritten, so a change to `PROJECT_CARD.md`
  or a `CC-RULE:` line never reaches the prompt until the next release. The request: rewrite it whenever the
  generated text differs.
- Hamlet is being worked again: Tim said on 2026-12-21 "I want to wake this project up". ProjectStandard's
  `README-FIRST.md` lists it as on hold.

**5. Proof and report.**
Run `DecisionLogOrderTests`, `TheTooltipSaysHeTests` and `TheRadioSheetQuotesTheScreenTests` (app) and
`CitationTests` (engine) by filter, because they read documents this unit changes (limit 10 min each project).
Then `output.md` per `CLAUDE_CODE.md` section 8, and `README-FIRST.md`'s header and section 9, in one commit:
`report: unit 602 <complete|blocked|failed|stopped>`. Section 3 opens with READY, or NOT READY and why.

## 8. Parked - do not touch, do not raise as new

- The size of `CLAUDE.md` and moving its decision log: its own unit, since every ruling must be sorted first.
- The old `CLAUDE.md` rules that contradict the standard, listed in unit 601's report: they go with that unit.
- `README.md`'s old project name, the missing CI and the 18 refused script folders: listed by unit 601.
- Night tasks T-20 to T-28, and the dimming line, which is the owner's to rule.
- Request Hamlet-001: waiting on the Conductor. Do not remove shared files or rewrite history.

## 9. What not to do

- Change nothing under `src`, `tests` or `data`, and no version number: this unit is about readiness.
- Write no decision-log row but the one named in section 4: a ruling is Tim's.
- Put no key, customer name or private detail in anything pushed: this repository is public.
- Nothing keys, transmits or opens the radio.

## 10. Asks still outstanding

Carried unchanged from unit 601's report.

- **Unit 587, 2026-10-22:** the IC-7300's CW rise time, the owner's setting and the manual's default. `KeyingEdgeMs` is 4 ms, the default as the author recalls it from `A7292-4EX-6` p. 4-21, not re-read; the owner's setting is on no sheet. Waiting on the owner. The constant sits in `CwColumnFinder`, marked.
- **Unit 575, 2026-10-19:** what could part a hand's letter gaps from his word gaps, since they overlap in length and no line drawn from his dit alone parts every hand. Waiting on the owner. `CwRules.StraddleSplit` sits in the tree, off.
- **Unit 562, 2026-10-08:** what next for the junk before a weak call, given the 0.4 start costs the start of every real call. Waiting on the owner. No change for it sits in the tree.
- **Unit 520, 2026-10-01:** how a mark finds its own tone beside a louder one. Partly answered by unit 524 and by the shadow rule. Still open before a sender stands, and for a sender 50 Hz or nearer.
- **Unit 440's item 1:** MET-COVERAGE counts wrong sure characters. Raised 2026-09-25 and waiting on the owner. No change for it sits in the tree.
- **Unit 440's item 2:** R72 is cited as HM-DEC-175. Raised 2026-09-25 and scheduled as step 8 record work under R80.
- **Unit 487, 2026-09-28:** whether the terminal shows only settled text, at the cost of seconds of lag.
  - The run path, the only path to the screen, already shows only settled text.
  - The ask stands only for the timing-only path.
  - No change for it sits in the tree.
- **Unit 597, 2026-11-05:** a learned letter is dimmed under the net's probability of one half, a line not measured against its errors. Waiting on the owner. The line sits at `CwLearnedReader.cs:526`.
  - Measured this unit (HM-DEC-305): under one half 3 right / 2 wrong, at or over 301 / 11 on the twelve-plus-three. Where the line sits is still the owner's to rule.
