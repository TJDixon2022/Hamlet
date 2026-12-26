UNIT:       610 - complete at task 5 of 5 (Build the measure) - 2026-12-26 15:31
STANDARD:   STANDARD: 9.1.0 current (CHANGES: none open)
TOOLS:      CODE-CHECK: OK - Lizard, Roslynator, AltCover ran; Cppcheck not for this code; Stryker.NET OWED to the next unit; 266 findings, 0 unanswered (code-check/unit-610.md)
PHASE GOAL: Hamlet meets the CW requirements
UNIT GOAL:  One command says how well Hamlet reads each sender, and an exam exists that it has not been tuned on
ADVANCED:   no - nothing is read better; the measure works, and the exam is built but still empty
NUMBER:     unchanged - Hamlet reads, prints and dims as before, and no figure or reference on a board was changed
DRIFT:      2 consecutive units without advance (was 1)

## 1. What Claude did

**Complete. Hamlet can now be scored sender by sender, and once this version is on the radio's PC, turning the radio on is all it takes to record.** The exam has nothing in it yet.

Unattended, 2026-12-26, on LABMACHINE, branch `main`, from `a4bfe0c2`, gate confirmed. No radio is attached. Nothing keyed, transmitted or opened a serial port. Nothing was sent to the real library or changed in it, and nothing was added to what opens at sign-in on this PC.

| Task | Result |
|---|---|
| 1. The clock's minute | In (`6672d1a0`), HM-DEC-315. The minute from each :00 and :30 UTC is kept untouched and goes to the library first |
| 2. He turns the radio on | In (`38b9c0a1`), HM-DEC-316 |
| 3. The measure | `tools/Hamlet.CwMeasure` (`3354602b`) |
| 4. PRACTICE and EXAM | Listed, and shut (`3354602b`) |
| 5. Second method, proof, tools | Version 1.13.295 (`2639eab2`, `0e3f399c`, `da340544`) |

**Tests**

| Run | Result |
|---|---|
| App line | 328 of 328, 3 minutes |
| Engine line | **497 of 497, 15 minutes.** The seven waits that ran out in unit 609 all passed, so HM-OPEN-099 is closed |

**The outside tools.** Lizard, Roslynator and AltCover ran: 565 of 633 changed lines are run by tests. 266 findings, all answered: a few by reasons of their own, the rest in groups. **Stryker is owed to the next unit for the engine**; on the app it caught 49 of 274 faults.

- Most findings say no test reaches a line of the app's screens. Stryker does not follow window tests; AltCover does, and shows all but 23 of them run. Each has its answer in the record.
- The findings led to seven new tests: a port that hung, the five-minute wait, a press with the radio off, a refused sign-in line, settings from an older Hamlet, Connect pressed while a port is being asked, and a stopped radio off the screen. The last five found no fault.

**Choices I made**

| Choice | Because |
|---|---|
| Nothing at all is written to a radio that Hamlet found by waiting, not even the tab's mode | "He turns the radio on, and that is all"; Connect writes as before |
| Stop holds through a restart of Hamlet, and lapses when signing in to Windows opened it | Marked assumption: a new sign-in means the radio has been off |
| The second method settles nothing | It got 63% of the made hands' letters and 97.4% of W1AW's; the line was 98 in 100 |
| The tools' limit is back at 60 minutes | 90 did not finish the engine's part either |

**Read:** `rules\cw.md`, `rules\design.md`, `rules\test.md`, `rules\verify.md`, `AI_CODE_GUARDRAILS.md`, `STANDARD_RULES.md` section 4, `CLAUDE_CODE.md` sections 6 to 8.

## 2. What the owner should expect

- **What prints on the terminal has not changed.**
- **With this version on the radio's PC:** Hamlet opens when you sign in to Windows, waits for the radio, and records when it answers. If the radio goes off, it waits again.
- **The radio must be in CW.** If it is not, Hamlet changes nothing on it, says so, and records once it is.
- **Stop still stops,** until the radio has next been off. A radio you disconnect yourself stays disconnected until you press Connect or restart Hamlet.
- **The PC stays awake while Hamlet waits for the radio.** All of this is one switch in `Settings`; off, it also takes Hamlet out of what opens at sign-in.
- **Two minutes an hour go to your library whatever is in them,** about 46 MB a day.
- Off for under 30 seconds, the radio is not noticed as off. What a limit stopped is tried again every ten minutes.

## 3. What you should see

**PRACTICE under DeepCW, with the pitch move off (as shipped) and on.** Percentage is right less added, out of the letters sent. A range runs from every doubtful letter wrong to every one right. Lines in italics are subtotals within one kind.

| Sender | Kind | Letters sent | **Off** | **On** | Right, off / on | Wrong | Added | Doubtful |
|---|---|---|---|---|---|---|---|---|
| W1AW, bulletin of 6 October | computer | 44 | **97.7%** | **97.7%** | 43 | 1 | 0 | 0 |
| W1AW, code practice of 7 October | computer | 2151 | **99.6%** | **99.6%** | 2142 | 7 | 0 | 0 |
| W1AW, bulletin of 22 August | computer | 260 | **95%** | **94.6%** | 249 / 248 | 9 / 10 | 2 | 0 |
| the six first fixtures | computer | 71 | **88.7%** | **87.3%** | 63 / 62 | 3 / 4 | 0 | 0 |
| receiver fixtures, easy | computer | 96 | **90.6%** | **90.6%** | 87 | 3 | 0 | 0 |
| receiver fixtures, edge | computer | 87 | **83.9%** | **83.9%** | 74 | 4 | 1 | 0 |
| receiver fixtures, working | computer | 87 | **80.5%** | **80.5%** | 70 | 5 | 0 | 0 |
| receiver fixtures, the rest | computer | 98 | **98%** | **100%** | 96 / 98 | 1 / 0 | 0 | 0 |
| made CQs, 0 dB | computer | 84 | **100%** | **100%** | 84 | 0 | 0 | 0 |
| made CQs, 15 dB | computer | 84 | **100%** | **100%** | 84 | 0 | 0 | 0 |
| made CQs, 5 dB | computer | 84 | **100%** | **100%** | 84 | 0 | 0 | 0 |
| *off the air, 3 senders* | computer | 2455 | **99.1%** | **99%** | 2434 / 2433 | 17 / 18 | 2 | 0 |
| *made, a machine's timing, 8 senders* | computer | 691 | **92.8%** | **92.9%** | 642 / 643 | 16 | 1 | 0 |
| KC4ZGP, 2 October | hand | 27 | **100%** | **100%** | 27 | 0 | 0 | 0 |
| 3 October 14:39, 500 Hz | hand | 25 | **28 to 92%** | **28 to 92%** | 8 | 0 | 1 | 16 |
| KG8V, 3 October | hand | 42 | **95.2 to 97.6%** | **95.2 to 97.6%** | 40 | 0 | 0 | 1 |
| 3 October 22:15, 492 Hz | hand | 72 | **37.5 to 95.8%** | **37.5 to 95.8%** | 28 | 1 | 1 | 42 |
| 3 October 22:15, 598 Hz | hand | 60 | **50 to 93.3%** | **50 to 93.3%** | 30 | 1 | 0 | 26 |
| 3 October 22:17, 502 Hz | hand | 31 | **83.9 to 87.1%** | **83.9 to 87.1%** | 27 | 1 | 1 | 1 |
| 3 October 22:18, 601 Hz | hand | 94 | **72.3 to 95.7%** | **72.3 to 95.7%** | 70 | 1 | 2 | 22 |
| KM3STU, 8 October | hand | 72 | **98.6%** | **98.6%** | 71 | 0 | 0 | 0 |
| Ken N3AFS | hand | 76 | **65.8%** | **68.4%** | 53 / 55 | 19 / 17 | 3 | 0 |
| Bryan KB2UZK/M | hand | 144 | **88.2%** | **88.9%** | 130 / 131 | 9 | 3 | 0 |
| *off the air, 10 senders* | hand | 643 | **73.6 to 90.4%** | **74 to 90.8%** | 484 / 487 | 32 / 30 | 11 | 108 |
| `mobile` | made hand | 588 | **94.6%** | **94.7%** | 556 / 557 | 22 / 21 | 0 | 0 |
| `bug` | made hand | 588 | **79.6%** | **80.6%** | 491 / 494 | 90 / 87 | 23 / 20 | 0 |
| `farnsworth` | made hand | 588 | **96.6%** | **97.1%** | 569 / 571 | 16 / 14 | 1 / 0 | 0 |
| `tight` | made hand | 588 | **95.2%** | **95.4%** | 560 / 561 | 26 / 25 | 0 | 0 |
| `steady` | made hand | 588 | **99%** | **99%** | 582 | 3 | 0 | 0 |
| `machine` | made hand | 588 | **100%** | **100%** | 588 | 0 | 0 | 0 |
| fists, a dah of 1.6 dits | made hand | 1440 | **92.4%** | **93.1%** | 1333 / 1342 | 97 / 90 | 3 / 2 | 0 |
| fists, a dah of 2.0 dits | made hand | 1440 | **98.5%** | **98.9%** | 1419 / 1424 | 15 / 10 | 0 | 0 |
| fists, a dah of 2.5 dits | made hand | 1440 | **98.9%** | **99.2%** | 1424 / 1429 | 10 / 6 | 0 | 0 |
| fists, a dah of 3.0 dits | made hand | 1440 | **99.5%** | **99.7%** | 1433 / 1436 | 4 / 3 | 0 | 0 |
| *the wild bank, 6 senders* | made hand | 3528 | **94.2%** | **94.5%** | 3346 / 3353 | 157 / 150 | 24 / 20 | 0 |
| *the fist bank, 4 senders* | made hand | 5760 | **97.3%** | **97.7%** | 5609 / 5631 | 126 / 109 | 3 / 2 | 0 |
| scan catch, 860 Hz | unknown | 152 | **-1.3 to 98.7%** | **-1.3 to 98.7%** | 0 | 0 | 2 | 152 |
| scan catch, 470 Hz | unknown | 35 | **0 to 100%** | **0 to 100%** | 0 | 0 | 0 | 35 |
| *off the air, 2 senders* | unknown | 187 | **-1.1 to 98.9%** | **-1.1 to 98.9%** | 0 | 0 | 2 | 187 |

| Printed where nobody was sending | Off | On |
|---|---|---|
| Letters | 36 | 41 |

- **These are recordings Hamlet was tuned on.** They do not show how it reads a stranger.
- **Ken's and Bryan's keys are drafts.** So are their figures.
- **The move:** three more right letters from hands off the air, one fewer from W1AW, and five more letters in silences.
- **Where it differs from the boards:** the boards' "right" has already lost a letter for each one added. Ken 53 less 3 is their 50, Bryan 130 less 3 their 127, and the wild bank 3346 less 24 is 3322 where the board has 3323. In made hands' keys a letter lost or added at either end also counts here and is free there.
- The whole table with keys, missed letters and spaces: `docs/unit610-practice.md`.

**EXAM holds nothing: 0 hand senders, 0 letters.** Your library's index has two rows, both from 2026-12-25: one marked `train` and one `unknown`, neither checked, and neither one of the clock's minutes. What is missing is recordings from operators not in PRACTICE, with keys that do not come from Hamlet's reading.

**What you do**

1. Update Hamlet on the radio's PC to 1.13.295, once.
2. Open it once, so that it opens by itself from then on.
3. Turn the radio on, in CW.

## 4. What's blocking us

**Nothing blocks the next unit.** What waits for you is what "80%" means: each sender or all together, and whether signals too weak to copy count. The table serves either. The goal unit is drafted and not issued.

**Limits met**

- **Stryker is owed to the next unit** for the engine's files. It ran out of time at 60, 90 and again 60 minutes.
- Its first run was started with a broken filter, and I stopped it.
- During its second run I read the hand recordings once beside it, for 4 minutes, to answer a question of yours.

**Not proved here**

- Nothing here has met a radio, a real sign-in or the real library. The radio, its ports and the sign-in list were made ones, and the library was a repository on this disk.
- The lines that write the real sign-in entry have not been run, as the instruction asked.

**Seen and left alone**

- Five tests on neither line failed before this unit too: two in `EveryControlSaysWhatItDoesTests`, two in `HowMuchTheApplicationSaysTests` (the CW tab says 727 words against a limit of 550), and one in `SettingsCarriesTheTransmitDriveTests`.
- `The354LayoutReadsTheSameNumbersTwiceRunning` failed twice while I worked, by 2 pixels. Alone it passed 10 of 10, and it never failed on the old code in about 15 runs. I do not know the cause.
- This PC has a parked session from 25 December (26 recordings, about 57 minutes) that is not in the library. I do not know why.

### Asks still outstanding

Carried unchanged from the work instruction. Task 3's figures for the first are now in section 3.

- **Unit 609, 2026-12-25:** shall the pitch move be turned on, at the cost of a few more stray letters? The planner has asked for the full
  figures first (task 3). A yes needs the scoreboard guard raised from 13 invented and 11 in silences to 17 and 15. `CwRules.PitchMove` sits in
  the tree, off.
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
