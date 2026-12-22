UNIT:       603 - complete at task 5 of 5 (the CW Stop unkeys, and a scan leaves the dial alone while the radio transmits) - 2026-12-21 23:48
STANDARD:   8.6.0 current
PHASE GOAL: Hamlet meets the CW requirements.
UNIT GOAL:  Close T-20 and T-25, the two open transmit-safety faults, each proved by a test that failed first.
ADVANCED:   no - it closed two safety faults; no CW requirement moved
NUMBER:     open transmit-safety night findings: 2 -> 0
DRIFT:      3 consecutive units without advance (was 2)

## 1. What Claude did

**Complete, all five tasks, the drop candidate T-21 included.** LABMACHINE, project Hamlet, branch `main`, starting from `9d60fb1`. Every test used a fake radio, so nothing here is evidence about the real one.

| Task | Result |
|---|---|
| 1. Trace | `docs/unit603-cold-read.md` (`de7feffd`) |
| 2. T-20, the CW Stop | Done (`df91136d`). Stop code, then PTT off, through `TransmitAbort.Fire`, on the calling thread. PTT off goes out even if the stop code failed, and a trace or record handler that throws can no longer lose either |
| 3. T-25, the dial | Done (`f94c51aa`). Both scanners ask the radio before every tuning write. A transmission ends the scan, the dial is left, and the home note is kept |
| 4. T-21, say so | Done (`0f93ae75`). The ruled line, word for word, and `restored` true or false in `scan.json`. Older files still load |
| 5. Proof and records | Version 1.13.287 to 1.13.288 (`c15f09ae`). T-20, T-21 and T-25 marked done |

**The Stop's record.** Each CW Stop writes a `cw_stop` row with one of four reasons: `stop_and_ptt_off_sent`, `cw_stop_not_sent`, `ptt_off_not_sent`, or, at error level, `nothing_reached_the_radio`. It holds no message text and no callsign.

**Tests**

| Run | Result |
|---|---|
| New tests before the code | Failed as intended: 9 of 10 for T-20, all 7 for T-25, all 3 for T-21. The tenth checks that the training radio leaves no row, which was already so |
| The eight named classes, plus three this unit touched or that sit beside its changes | App 20 of 20. Engine 103 of 104; the failure is older than this unit, see below |
| App line | **First run crashed at 114 of 278, with 1 failure. Second run 278 of 278** |
| Engine line, run once | 176 of 176, in 12 minutes. It was 175 with the FT8 guard skipped; that guard now runs |
| Other scan test classes | 14 of 15; the failure is older than this unit, see below |

**Two older failures:** `TheCatchScanTests.ThreePeaksAreVisitedAndCaught` (HM-OPEN-093) and `ScannerEndToEndTests.ADwellReachesTheDecoderAndTheVerdictCarriesItsConfidence` (HM-OPEN-094). Both fail the same way on a clean copy of `9d60fb1`. Neither is on the app or engine line.

**The app line's first run.** The test host crashed in the telemetry file's shutdown, code last changed on 2026-08-13 (HM-OPEN-091). `TheOliviaRowsTests.EachRowIsRetiredWithinItsWindowAndStaysListedAsEnded` had also failed on timing: 48.5 s against a limit of 38.5 s. It is not one of T-28's five. I ran the line a second time because 164 tests had not run at all. That is one run more than the instruction allows.

**The gap that remains on the dial.** The radio is asked, answers, and then the tuning command goes out. That is normally one short exchange. If other commands are already waiting their turn, it is up to 750 ms for each. A transmission that starts inside the gap can still have the dial moved under it once.

**Where the work parted from the instruction**
- The transmit state is asked of the radio, not re-read from the last poll. The poll is at least a quarter of a second old and stops while the window is hidden.
- The guard also covers three writes the instruction did not name: every tune inside a running scan, `BandScanner`'s moves between places, and the restore on connect.
- `BandScanner` said "the dial is back where you left it" even when it was not. It now says that only when it is true, and otherwise uses the ruled T-21 words.
- `CwTransmitTests.TheStopFrameIsCommand17CarryingFf` asserted exactly one frame. It now asserts both, in order. Its name is kept because the traceability table cites it. `CallsignPrivacyTests` now covers the new row.
- The line that connects the Stop's record to a live radio has no test, because running it would open a port.

T-21 and the `BandScanner` half were added to this unit by the planner, not by Tim. No decision was recorded, as instructed.

## 2. What the owner should expect

- CW Stop now also tells the radio to stop transmitting, not only to stop its keyer.
- If a serial port has hung, Stop can hold the calling thread for up to 4 seconds, 2 for each frame. It was 2. The FT8 Stop already behaves this way.
- Ending an automatic calling cycle now sends PTT off too. Pressing Stop during one sends the pair twice, which does no harm.
- Looks wrong but isn't: after a transmission ends a scan, the dial stays where the scan had it. It goes back on the next connect.

## 3. What you should see

**Yes: both faults are closed, against fake radios.** A CW Stop sends PTT off as well, and no scan moves your dial once the radio says it is transmitting, apart from the short gap above. When a CW scan could not put the dial back, its line reads:

> scan stopped · the dial could not be put back; it goes back on the next connect

Neither has been tried on the IC-7300.

## 4. What's blocking us

**Nothing blocks the next unit.** No step was skipped for needing a person. Three questions for Tim, most important first. None is built.

**1. A new scan replaces a kept home note.** After a transmission stops a scan, your original frequency is on disk. If you scan again before reconnecting, the note is overwritten with wherever the dial is then, and the original is lost. Both scanners share the one note.
- *Recommended ruling:* a scan that finds a kept note keeps it, and goes back to that frequency when it ends. A hand on the dial between scans clears the note.
- *Why:* the first note is the only record of where you left the radio. Clearing it on a hand on the dial also stops a later reconnect from moving a dial you have since tuned yourself.
- *Rejected:* refusing to scan while a note is kept, which blocks you for something Hamlet can handle. Leaving it as it is, which loses the frequency.

**2. The CW screen says "Stopped." whatever happened.** The FT8 Stop says so when nothing reached the radio.
- *Recommended ruling:* when neither frame got out, the CW screen says: "Hamlet told the radio to stop and neither command got out. If it is still transmitting, stop it at the radio."
- *Why:* that is the one case where you must act, and the screen says the opposite.
- *Rejected:* also reporting when only one of the two failed. The other normally stops the radio, and the record has it.

**3. The line shown on reconnect is not always true.** It says "A scan was running when Hamlet last closed". The note can now be there because the radio was transmitting.
- *Recommended ruling:* "The last scan could not put the dial back, so it has gone back to 7.031 MHz now, where you left it."
- *Why:* it is true for every way the note can be left behind.
- *Rejected:* a different line for each cause, since the note does not store the cause.

**Suggested next:** HM-OPEN-092, then HM-OPEN-091, then phase step 3.

**Found on the way past, logged and left alone**
- **HM-OPEN-092:** a hand on the dial in the middle of a `BandScanner` dwell may be undone, while the screen says the dial was left where you put it. Read from the code, not yet proven.
- **HM-OPEN-091:** closing the telemetry file can crash the process. The app closes it the same way.
- **HM-OPEN-093:** a CW scan's catch lists no stations, though its text reads.
- **HM-OPEN-094:** a test in which the tuning scanner's dwell should hear something hears nothing. Cause not looked for.

**Standard:** the sync printed `STANDARD: 8.6.0 current`. No requests are waiting in Hamlet. The sync also printed that `CLAUDE.md` is too big, 1,573 lines, as unit 601 listed.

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
