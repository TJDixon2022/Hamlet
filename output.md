UNIT:       601 - complete at task 5 of 5 (the check-up) - 2026-12-21 21:20
STANDARD:   5.3.0 -> 8.6.0 updated, pushed to main (commit d92482b5); run again: 8.6.0 current
PHASE GOAL: Hamlet meets its CW requirements.
UNIT GOAL:  Say whether Hamlet is ready for its next unit, with the evidence, and fix nothing.
ADVANCED:   no - a check-up Tim asked for; no product code, test or data was touched
NUMBER:     app line 278 of 278 -> 278 of 278; engine line 176 of 176 -> 175 passed, 1 skipped, 0 failed
DRIFT:      1 consecutive unit without advance (was 0)

## 1. What Claude did

**Complete, all five tasks.** LABMACHINE, project Hamlet, all four gate checks held, branch `main`. One Claude Code session wrote the instruction (`c65b2716`) and ran it. Nothing here is evidence about the radio. No decision was recorded.

**The standard**
- `main` was one commit behind origin (5.3.0). It was fast-forwarded, then the sync applied 8.6.0 and pushed it.
- The sync's other lines: `CLAUDE.md: 1571 lines, 306,598 characters - TOO BIG`; `REQUESTS: inbox empty`; `REQUESTS: sent, none open`; and `DELIVERY: REFUSED` for scripts in 18 folders.

**The files**

| File | State |
|---|---|
| `CLAUDE_CODE.md` 8.5, `STANDARD_RULES.md` 8.6, `AI_CODE_GUARDRAILS.md` 1.9, `README-FIRST-RULES.md` 2.0 | Present; SHA-256 equal to release 8.6.0 |
| `CLAUDE.md` | Present; standard block 8.6.0; the project's own part is out of date (section 4) |
| `PLANNING_PROMPT.md`, `STANDARD.md`, `tools/standard`, `tools/templates` | Present, written by the 8.6.0 sync |
| `rules/design.md`, `test.md`, `review.md`, `verify.md` | **None exist.** The standard allows it until the rules move out of `CLAUDE.md` |
| `README-FIRST.md` | Present; **was the unfilled template**. The header and section 9 are now filled; sections 1 to 8 and 10 are not |
| `PROJECT_STATUS.md` | Present, but stood at unit 600 from 2026-11-07 and had no `MACHINE:` line; now current |

**Build and tests**

| Run | Result |
|---|---|
| `dotnet build Hamlet.sln` | Succeeded, 0 warnings, 0 errors, 2 min 5 s |
| Tests that read the governance files | 16 of 16 (13 app, 3 engine) |
| App line | **278 of 278**, 2 min 49 s |
| Engine line | **175 passed, 1 skipped, 0 failed**, 11 min 49 s |

- **The skip is the FT8 read guard**, `RealOffAirAudioReachesTheTabTests.OffAirAudioAt48000...`. It reads recordings from `C:\Source\ft8_lib`, which is not on this PC. It ran and passed in the 2026-12-08 runs.
- **Low memory:** Claude Code stopped the shell that launched the engine line. The test run itself survived and finished, so nothing was run twice. Another project's tests were running on the same PC.
- **Not run:** the four test projects whole, and the CW survey (HM-DEC-155, HM-DEC-301).

**Departures**
- The unit ran on `main`, not `unit/601`: `CLAUDE.md` 9.5.1 (HM-DEC-113) allows no branch, and `CLAUDE_CODE.md` section 0 lets that win. The merge queue was not run, because there is no unit branch to land.
- The two test lines ran one after the other, by this project's rule of one test run at a time.

## 2. What the owner should expect

- Hamlet is on standard 8.6.0, and it builds and tests with no failure.
- The app is unchanged.
- Looks wrong but isn't: `175 passed, 1 skipped`. No decoder fault was found; the recordings are missing from this PC.

## 3. What you should see

**Not ready: nothing is broken, but three things should be put right first.** No visible change in the app.

1. **FT8 reading can't be checked on this PC.** HM-DEC-165 says no unit is complete if a working mode reads less, and the guard that would show it skips here.
2. **The rules disagree about where a unit goes.** `PLANNING_PROMPT.md` tells the next session to use `unit/<n>`; `CLAUDE.md` 9.5.1 forbids it.
3. **`README-FIRST.md` doesn't explain the project.** Nine of its sections are still the template.

## 4. What's blocking us

**Suggested next unit, one unit for all three:** put `ft8_lib` at its pinned commit `9fec6ca3` on this PC and rerun the FT8 guard; settle the branch rule; fill in `README-FIRST.md`.

**One ruling is needed.** Proposed: *Hamlet stays trunk only (HM-DEC-113 stands), and `PROJECT_CARD.md` gains `BRANCH_POLICY: trunk only`.* The sync then writes a planning prompt that keeps units on `main`. The card changes only by ruling. Rejected: moving to `unit/<n>` branches, because it overturns a ruling made after work was lost to view on a branch.

**Missing**
- `C:\Source\ft8_lib` on LABMACHINE.
- The `rules/` files; the decision log is still inside `CLAUDE.md`.
- `FUTURE_GOALS.md` at the root, where `CLAUDE.md` points; it is in `docs/archive/`.
- CI: `CLAUDE.md` section 6 names GitHub Actions, and there is no `.github` folder.
- The answers from the 2026-12-08 night review are in `NightShift/NIGHTSHIFT.md` but not in `DECISIONS.md`, which ends at HM-DEC-305. One of them is the night-branch exception to HM-DEC-113.

**Out of date**
- `README.md`, the public front page, is one line: `# HamMAnager`, the old name.
- `PROJECT_STATUS.md` says `RULES_AT: HM-DEC-165`; the newest ruling is HM-DEC-305.
- `tools/get-files/` is still tracked; the standard retired it.

**Contradictory: `CLAUDE.md`'s own text against the standard**

| `CLAUDE.md` | The standard |
|---|---|
| 9.5.1: commit to `main`, no branches | Push your own branch, never the trunk |
| Header: re-upload the file to the web project | Read from GitHub, never an upload |
| 0.3: questions as options A, B, C in a table | Never a multiple-choice list |
| 9.3, 9.4: Tim runs listing and get-files scripts | Never ask Tim for a file |
| 9.6: the pasted prompt is two lines | The prompt is never shortened to that |
| 12.2: the report is `OUTPUT.md` | `output.md`, which is also the tracked name |

- `PROJECT_CARD.md` says `TEST_CMD: dotnet test`; HM-DEC-155 forbids the whole suite. The merge queue would run it, with a 20-minute limit, if Hamlet ever used the queue.
- The delivery check refuses scripts in 18 folders. Most are run by sessions or are test fixtures. A `NOT-HANDED:` line in `CLAUDE.md` would name them; any Tim still runs himself would need rebuilding.

**Requests**
- Waiting for an answer in Hamlet: **none**. No `request/*` branch exists.
- Sent: `Hamlet-001` to the Conductor in ProjectStandard, open. It asks for a rule on what the standard's shared files may say in a public repository, since the sync publishes them here automatically. No key, password or token was found in them.

**Not new, still open:** night tasks T-20 to T-28, except T-23 (done). T-25 (the scan writes the dial back while transmitting) and T-20 (the CW Stop has no PTT-off fallback) are ruled and, by the record, not yet built.

### Asks still outstanding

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

NOT READY: the FT8 read guard cannot run on this PC, the branch rules contradict each other, and README-FIRST.md is mostly unfilled; the build is clean and no test failed.
