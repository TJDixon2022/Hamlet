UNIT:       607 - complete at task 5 of 5 (Park and record) - 2026-12-24 14:59
STANDARD:   9.0.0 -> 9.1.0 updated, pushed to main (CHANGES: none open)
TOOLS:      CODE-CHECK: OK - Lizard, Roslynator, AltCover ran; Cppcheck not for this code; Stryker.NET OWED to the next unit; 214 findings, 0 unanswered (code-check/unit-607.md)
PHASE GOAL: Hamlet meets the CW requirements
UNIT GOAL:  One press records everything heard until the next press, and only the Morse is kept
ADVANCED:   yes - Hamlet can now collect real hand-sent Morse overnight, which the reader needs; how well it reads has not changed
NUMBER:     long run without a radio: 30 of 30 calls kept; the CW board is unchanged, because nothing that reads was touched
DRIFT:      0 consecutive units without advance (was 0)

## 1. What Claude did

**Complete.** All five parts are done, the undo included. LABMACHINE, branch `main`, from `a5c91051`, gate confirmed. No radio is attached and nothing keyed, transmitted or opened a serial port, so nothing here is evidence about a radio.

| Task | Result |
|---|---|
| 1. The recorder | Every sample heard is written, five minutes a file, one frequency a file (`1b6f2086`) |
| 2. The sorter | Reads each file back, keeps the Morse, deletes the rest only once the Morse is written and read back (`426e27b5`) |
| 3. On and off | One button, `Park & record` (`eea308e2`) |
| 4. The morning list | `Caught`, with delete and undo (`03f309b2`) |
| 5. Proof and records | The long run, two repairs from unit 606, the tools, both test lines, version 1.13.292 |

**Tests: each line ran once, and each found something**

| Run | Result | After |
|---|---|---|
| App line | 297 of 298 | The failure was mine: the check that no callsign is logged did not cover this mode's new log entry. Now covered, and passes |
| Engine line | 273 of 276 in 24 minutes | Two were mine: they timed the sorter, which gives way to other work on purpose. Repaired, and pass with every core kept busy |
| | | The third, `InTheBackgroundTheyAnswerTheSame`, is unit 606's. It failed because the check readings fell behind; I was building at the time. It passes alone |

**Neither line was run again after those repairs,** because the budget is one of each (HM-DEC-301). I ran the repaired tests by themselves.

**The outside tools**

- **Stryker gave no result for the engine.** It makes small deliberate faults to see whether a test notices. It reached its 30 minutes on every run, so the recorder and the sorter have not had this check. It is owed to the next unit.
- **In the app it caught 79 of 260,** and cannot measure most of the rest, because it does not follow the headless window tests. I made 16 faults there by hand: 12 were caught, one changed nothing, and three showed real gaps, now closed. The rest of Stryker's findings there are answered as not measured.
- Tests run 1,348 of the 1,392 changed lines. The others are answered one by one in `code-check/unit-607.md`.
- I ran the tools with `--filter`, on the quick tests only.

**How I proved the PC stays awake:** Windows answers each request with the one it replaces, so asking twice reads back what is in force. The test does that. It has not been left overnight.

**Decision recorded, HM-DEC-313, in full**

> **Park & record: Hamlet may sit on one spot, record everything it hears in CW and keep the Morse, and what it records may be used for training** (work instruction 607). Tim, 2026-12-23: "I wanted a mode where I'd sit on a site that is known for activity and then stuff would record automatically for me. But that never has worked very well. It probably needs to happen." And of the plan put to him: "Yes, and make it easy for me to turn on and off." His yes covers this mode and the use of recordings made by it for training; his existing recordings stay the test and are never trained on. It narrows HM-DEC-303, whose nets hear made keying only, for these recordings and no others, and HM-DEC-253, whose 10 GB and whose deleting are `captures\auto`'s: `captures\parked` has 20 GB of its own, stops at its limit and never deletes kept Morse, and deletes only its own pieces once their Morse is written and read back. Kept is 30 seconds with at least five letters that DeepCW's check readings back, and 30 seconds either side; the five is the planner's. It only listens: it tunes nothing, writes no radio setting and never transmits.
>
> *Why:* The automatic captures wait for W1AW or for trouble, so an evening on a busy spot left nothing behind.

**Choices I made where the instruction was silent**

| Choice | Because |
|---|---|
| Only the sound card in use when it was turned on is recorded | With the radio's gone, Windows offers a microphone, and a room must not be recorded |
| The training radio is not recorded | It is not on the air |
| If the radio is off when Hamlet restarts, it waits until you connect | It never opens the port by itself |
| The radio is still asked its frequency while the window is minimized | Each file must name its frequency |
| If the radio's mode is not known, it goes on as it was | A missed answer is not a mode change |
| Kept stretches may start at any letter, and reading carries on across files | A call across a file's edge is not lost |
| One Hamlet at a time uses the folder | Two would sort each other's files |
| The counts on top of the list cover the sessions since you last looked, or the newest | |
| Speed is shown as "about" | It is estimated from the letters' times |

**Read:** `rules\cw.md`, `rules\test.md`, `rules\design.md`, `AI_CODE_GUARDRAILS.md`, `rules\verify.md` 12.2 to 12.4, `STANDARD_RULES.md` sections 4 and 5, `CLAUDE_CODE.md` section 8, and `README-FIRST-RULES.md` in part.

## 2. What the owner should expect

- **It keeps more than the Morse.** Each kept stretch has 30 seconds either side, so a ten-second call is about a minute and a half.
- **Sorting runs behind, and can run far behind on a busy PC.** It gives way to everything else on purpose. The files wait and nothing is lost.
- **It stops at 20 GB, or when the disk has under 20 GB free,** and says so. It never deletes Morse to make room.
- **Your own sending is not recorded,** and the W1AW and trouble captures stand aside while it is on.
- What it keeps stays on your PC, in `captures\parked`.

## 3. What you should see

![The button off, on and sorting](assets/unit607-park-and-record.png)

*Off, on, and sorting after it is turned off. Made without a radio. The list is in `assets/unit607-caught.png`.*

**The long run:** three hours of made audio, with noise, your recordings, a dial move, a gap in the sound, a stop and a restart.

| Measured | Result |
|---|---|
| Calls put in | 30, each 10 to 30 seconds |
| Calls kept | 30 |
| Kept, of 3 hours heard | 52 min, for 11.5 min of calls; most of the rest is the 30 seconds either side |
| Kept with no call in it | 1 stretch, 56 s, just after the gap in the sound |
| Deleted | 2 h 6 min, plus 2 min kept in `quiet` to check the rule |
| Memory, start and end | 144 MB and 19 MB; steady at 146 MB between |
| Work per second of sound | 0.24 s of processor |

- **The run's own report said 29 of 30.** The last second of one call fell in the gap I had put in the sound, so it never reached the recorder. All its letters were kept. I corrected that sum in the test and did not repeat the run.
- The sorter ran at normal priority for this, because other work on the PC had starved the first attempt. The run was before the last small changes to the code.

**The first night**

1. On the CW tab, tune to a busy Morse spot and press `Park & record`. Check that the button says `Stop recording` and the line names your frequency.
2. Leave Hamlet running and the radio on. The screen may go dark.
3. In the morning press `Stop recording`, then `Caught`.

## 4. What's blocking us

Nothing blocks, and there is no question for Tim.

**Limits met and steps not finished**
- Stryker, on the engine, at 30 minutes each time. Owed to the next unit. It needs a higher `CODE-CHECK-LIMIT` or fewer engine tests to finish.
- Claude Code stopped one tools run and the first watch on the long run when the PC ran low on memory. The tools were run again; the long run itself carried on and finished.

**Seen and left alone**
- These fail on the code from before this unit too, and are on neither line: `TheTwoNamedPatternIsNamedAsTheTerminalIsSetTests` (6), `EveryControlSaysWhatItDoesTests` (2) and `ClippingTests` (1).
- Two more fail that I did not run on the old code, though what they name is older: `EveryResourceKeyResolvesTests`, on the achievements window, and `HowMuchTheApplicationSaysTests`. The second counts 725 characters on the CW tab against a limit of 550; my two buttons add about 19.

**Suggested next:** your first night, then how the recordings travel from the radio's PC.

**Requests:** two in the inbox, `ProjectStandard-002` and `-003`, not touched by this unit. I posted `Hamlet-005` to the standard: the tools' record says no test reaches lines that tests do run.

### Asks still outstanding

Carried unchanged from the work instruction.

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
