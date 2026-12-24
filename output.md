UNIT:       606 - complete at task 5 of 5 (Hamlet brought up to date) - 2026-12-23 23:09
STANDARD:   8.10.0 -> 9.0.0 updated, pushed to main
TOOLS:      CODE-CHECK: OK - Lizard, Roslynator, AltCover, Stryker.NET ran; Cppcheck not for this code; 3 findings, 0 unanswered (code-check/unit-606.md)
PHASE GOAL: Hamlet meets the CW requirements
UNIT GOAL:  Outside tools read every changed line, the dimming is right at every pitch, and `CLAUDE.md` is short
ADVANCED:   yes - a station near either edge of the audio is no longer printed with every letter dimmed
NUMBER:     board 300 -> 320, all of it from fairer references; Hamlet prints the same letters as before
DRIFT:      0 consecutive units without advance (was 0)

## 1. What Claude did

**Complete.** All four parts are done. LABMACHINE, branch `main`, from `a1ec1f3a`. No radio is attached and nothing keyed, transmitted or opened a serial port, so nothing here is evidence about a radio.

| Task | Result |
|---|---|
| 1. The outside tools | Installed. `CLAUDE.md` names their tests (`7956f3f8`, HM-DEC-311) |
| 2. The check readings and the references | A reading votes only on a letter it can hear; readings that fall behind start again; six references corrected; unit 605's two timing tests repaired (`7957a979`, HM-DEC-310) |
| 3. The log | Moved to `DECISIONS.md`, all 303 rulings unchanged; each one sorted (`ee2708fa`) |
| 4. `CLAUDE.md` | Shortened; the rest is in five `rules\` files (`f65d9210`, HM-DEC-312) |
| 5. Proof and records | The tools, both test lines, version 1.13.291, PC-003 recorded |

**Tests**, on the last commit that changed code, `a51e6279`

| Run | Result |
|---|---|
| App line, once | 278 of 278 |
| Engine line, once | 237 of 237 in 17 minutes; it was 221 before this unit's tests |
| New check-reading tests | 9 of 23 failed before the change; all pass after it |
| Dimming, voting on and off, on the owner's, W1AW, Ken and Bryan recordings | No letter's dimming differs, so the gain is only at the edges of the audio |

**The outside tools**

- The first full run gave 28 findings. I fixed them or closed them with tests, and ran the tools twice more. Three are left and answered in the record: one call that only runs with a live audio source open, which no test opens. What it calls is tested.
- Three runs before that one did not finish. Claude Code stopped the first when memory ran low; I stopped two that were too slow.
- **The tools ran fewer tests than `CLAUDE.md` names.** I used `--filter` to keep six classes and leave out six long tests in them, because Stryker reruns the chosen tests for every change it makes. This can only add findings. All six long tests pass in my own runs.
- One test of mine failed by chance during this work, because it asked whether background work had caught up before that work had begun. It is repaired and passed six times running.

**Done beyond the instruction**
- HM-DEC-312 also supersedes HM-DEC-106 and HM-DEC-135, about headings and prompts the standard now rules. It says so.
- Three `tools\arbiter` scripts read the log in `CLAUDE.md`; they now read `DECISIONS.md`.

**Read:** `CLAUDE.md`, `STANDARD_RULES.md` and `CLAUDE_CODE.md` in part, `README-FIRST-RULES.md`, `DEEPCW_SPEC.md`, and the new `rules\` files as I wrote them. I have no record of reading `AI_CODE_GUARDRAILS.md` before task 2; I read it in task 5 and checked the code against it then.

## 2. What the owner should expect

- **Sessions start lighter.** `CLAUDE.md` names the rules file to read for each kind of work, instead of holding it all.
- **Units take longer to close.** The tools need about 30 minutes, and from now on no unit ends complete without them.
- **Scores from before this unit are not comparable** unless marked against the same references. `docs\cw-scoreboard.md` gives both figures.

## 3. What you should see

| Part | Done | Figure |
|---|---|---|
| Outside tools | yes | 4 ran, Cppcheck had no C or C++ to read; 105 of 106 deliberate faults in the changed lines caught by tests |
| Check readings | yes | made calls at 420 and 1000 Hz: dimmed before, no letter dimmed now |
| Six references | yes | board 300 -> 320 |
| `CLAUDE.md` | yes | 310,532 -> 15,468 characters |

- **`CLAUDE.md`:** 1,586 lines before, 227 now. The aim was 200. The transmit and tuning rules stay word for word, and each old heading keeps a line saying where it went.
- **Rulings:** 174 live, 91 superseded, 38 history.

**On the CW tab, very little:**
- A station under about 444 Hz or over 960 Hz in the audio no longer prints with every letter dimmed.
- If the computer gets too busy to double-check letters, the status line says so once. Checking starts again by itself after 30 seconds, then 2 minutes, then 8. After a fourth stop it stays off until listening is restarted.

## 4. What's blocking us

Nothing blocks. One question for Tim.

**1. Are these eight old rulings in the right state?** One yes takes all of them. I marked all eight live; I recommend changing one, HM-DEC-276.

| Ruling | About | Recommended |
|---|---|---|
| HM-DEC-101 | When a test recording the reference decoder cannot read may be used | live |
| HM-DEC-130 | A message over thirty characters is refused | live |
| HM-DEC-149 | Hamlet changes the radio's mode and nothing else | live |
| HM-DEC-184 | No tuning against the old recordings | live; the later scoreboard rulings allow your own |
| HM-DEC-189 | Your report at the radio is the test | live, beside the standard's tests |
| HM-DEC-239 | The light claims no more than the printer | live |
| HM-DEC-276 | The `Weak stations` setting | **history**: it no longer steers what prints |
| HM-DEC-278 | A weak station that prints splinters | live |

**Limits met and steps not finished**
- No tool owes anything, and no step reached its limit. The three unfinished tools runs are in section 1.
- `.bat` files are read by none of the five tools. I ran the three I changed, and they work.

**Seen and left alone**
- `VoiceTests.NoOperatorFacingStringUsesABritishSpelling` fails on "centre" in `CwSenderGate.cs`, lines 336 and 339. This unit did not touch that file, and the test is on neither line.
- `MainWindow.axaml:1291`, the text for calling CQ on a cycle, still speaks of a dummy load, against HM-DEC-156.
- `SESSION_PROTOCOL.md` describes the old report headings. `CLAUDE.md` wins where they differ.

**Suggested next:** hear the dimming at the radio, then the wrong letters that are still bright.

**Requests:** two in the inbox, `ProjectStandard-002` and `-003`. Four of Hamlet's are open.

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
