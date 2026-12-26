UNIT:       609 - complete at task 4 of 4 (Hear the whole filter) - 2026-12-25 23:24
STANDARD:   STANDARD: 9.1.0 current (CHANGES: none open)
TOOLS:      CODE-CHECK: OK - Lizard, Roslynator, AltCover ran; Cppcheck not for this code; Stryker.NET OWED to the next unit; 54 findings, 0 unanswered (code-check/unit-609.md)
PHASE GOAL: Hamlet meets the CW requirements
UNIT GOAL:  Hamlet reads, checks and keeps Morse anywhere in the radio's filter, low tones too
ADVANCED:   no - the way to do it is built and works, but it printed more letters in silences, so by the gate it ships off
NUMBER:     unchanged - 320 on October's recordings, before and after, as shipped
DRIFT:      1 consecutive unit without advance (was 0)

## 1. What Claude did

**Complete. The low tones can now be read, but that is switched off: it failed one of the gate's three conditions.** Strength and the hourly sending are in.

Unattended, 2026-12-25 from 18:26, on LABMACHINE, branch `main`, from `544fc7a7`, gate confirmed. No radio is attached. Nothing keyed, transmitted or opened a serial port. Nothing was sent to the real library or changed in it.

| Task | Result |
|---|---|
| 1. The move | Built, behind a switch (`6101a841`). The capture sheet, a kept recording's sheet and the record now name the part of the filter DeepCW does not hear |
| 2. The gate | Failed on noise, so the switch is off (`cf571384`). The learned reader still prints under 450 Hz |
| 3. Strength | Noise is measured only inside the filter (`a4484790`) |
| 4. Hourly sending, proof, tools | In (`9ace319c`), version 1.13.294 |

**Tests**

| Run | Result |
|---|---|
| App line | 305 of 305 |
| Engine line | **418 of 425.** Seven waits ran out |

- **The seven pass by themselves, in 4 seconds or less.** Beside the scoreboard test, which was there before, two of them took 54 and 57 seconds. Beside this unit's own tests they took 3 or less. So I think that test starves them, and logged it as HM-OPEN-099. I did not run the line again (HM-DEC-301).
- The scoreboard itself passed: 320, with 13 letters invented and 11 in silences, all as recorded.

**The outside tools.** On the final code Lizard, Roslynator and AltCover ran: 54 findings, all answered. **Stryker is owed to the next unit**: it stopped when under 400 MB of memory was left.

- Its last whole run was one commit earlier, on the same product code, before one test line was added. It caught 439 of 700 faults. The other 261 were not answered one by one, and the next unit's run will list them again.
- Most of those are in code whose tests read real sound, which I leave out because they make the run too slow, and in `ParkStation`, which this unit did not change.
- Its findings led to new tests for the recorder's pitch, the hour, strength beside the edge, and a pitch turned while listening.
- I put four faults in by hand where the slow tests are the guard. Three were caught, one of them only after I added a harder case. **One is not caught:** if the CW pitch turns while both edges of the filter stay where they were, no test would notice the turn being missed.

**Choices I made**

| Choice | Because |
|---|---|
| The gate counts as failed, though made noise stayed silent | October's real recordings printed 15 letters in silences where there were 11. The scoreboard guard refuses that, and loosening it is yours |
| No ruling HM-DEC-315 | With the switch off, HM-DEC-308 and 310 are still true |
| The hour counts from that session's last sending, or from its start | The instruction said once an hour, not from when |
| A turned CW pitch starts a new piece | Each piece then has one pitch to be read at |
| Two workers for the tools, not three (`CLAUDE.md`) | The PC ran low on memory with three |

**Read:** `rules\cw.md`, `rules\design.md`, `rules\test.md`, `rules\verify.md`, `AI_CODE_GUARDRAILS.md`, `DEEPCW_SPEC.md`, `STANDARD_RULES.md` section 4, `CLAUDE_CODE.md` sections 6 to 8.

## 2. What the owner should expect

- **What prints on the terminal has not changed.** A station with a low tone is still read badly or not at all: with a CW pitch of 600, that is one under about 400 Hz. `Park & record` can still delete one.
- **What `Park & record` keeps now goes to your library about once an hour while it records,** and the rest when it stops. A stretch that may still be going on waits. Everything promised before holds: a public address gets nothing, nothing goes twice, what you deleted never goes, and no more than 200 MB goes in 24 hours.
- **New recordings show a lower, truer strength** where the station sat near the filter's edge. Rows already in the library keep their old figure.

## 3. What you should see

| Made keying, 40 letters, CW pitch 600 | As it is now | With the move |
|---|---|---|
| 350 Hz: clean, 6 dB, 6 dB | 5, 0, 0 | 40, 40, 40 |
| 375 Hz: clean, 6 dB, 6 dB | 5, 2, 0 | 40, 40, 40 |
| Each of 400, 425, 450, 475, 500, 550, 600, 650, 700, 750, 800, 825, 850, 875, 900, 925, 950, 1000 Hz | 40, 40, 40 | 40, 40, 40 |

| October | As it is now | With the move |
|---|---|---|
| Hand sent, right of 363 | 343 | 343 |
| Bryan, right of 144 | 127 | 128 |
| Ken, right of 76 | 50 | 52 |
| W1AW, right of 2151 | 2142 (from the scoreboard) | 2142 |
| **Letters in silences** | **11** | **15** |

| Noise | As it is now | With the move |
|---|---|---|
| 24 minutes of made noise | 0 letters | 0 letters |
| 48 times ten seconds of noise before a call | 9 letters | 12 letters |

**Your two recordings from today,** read again here and not checked by ear. Brackets mark letters the check readings doubt.

| Recording | | Text |
|---|---|---|
| 20:29:57 UTC | now | `MI? [Z]Q W1AW/0 [D]E [Q][H] W1AW/0 NE CQ W1AW/0 NE W1AW/0 NE` |
| | with the move | `[K][E]8MI? CQ W1AW/0 NE KE8NI 5I TU W1AW/0 NE CQ W1AW/0 NE CQ W1AW/0 NE` |
| 20:26:37 UTC, the part that differs most | now | `KD2EP[N] 5NN [B] TU` |
| | with the move | `KD2EPM 5NN NE TU` |

**Strength:** a station made 15 dB strong now reads 14.8 to 15.8 dB at six places in the filter, two of them 50 Hz from its edge.

**What you do**

1. Answer the one question in section 4.
2. Update Hamlet on the radio's PC to 1.13.294.
3. After an hour of `Park & record`, look at the line in `Caught`: it should say what was sent, if anything was kept.

## 4. What's blocking us

**One question for Tim: shall the move be turned on, at the cost of a few more stray letters?**

- **I recommend yes.** It loses no right letter in any of the four groups, and on today's recording it reads `KE8NI`, which Hamlet missed. Nobody has checked that by ear.
- **The cost, on October's recordings, is four more stray letters** in silences: `E`, `G`, `V`, `E`. Three print dimmed and one does not. The sound has no keying at any of them. Each came just before a station started.
- A yes also needs the scoreboard guard raised from 13 invented and 11 in silences to 17 and 15. The next unit then flips the switch and records the ruling.

**Limits met**
- Two test runs reached their limits early on (8 minutes together) because I ran too much at once. Four later parts did too, and I split them. The noise run had printed its result before its limit.
- The outside tools took seven runs. The first I stopped, because I had left out the filter. Claude Code stopped the second when memory ran low. The third I stopped short of its hour, because slow window tests held it up. The next three finished; I ran them again because I had added tests. The seventh is the one that ran out of memory.

**Not proved here**
- The hourly sending has run against a repository on this disk only, from made recordings, with git real and the clock made.
- Nothing here has met a radio.

**Seen and left alone**
- The CW tab says 723 words against a limit of 550, as at the commit this unit started from.
- A callsign can still lose a broken dash (`L1AW`); that is parked.

**Suggested next:** the yes or no above, then checking recordings by ear.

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
