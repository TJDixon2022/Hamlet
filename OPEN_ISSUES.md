# Open issues

Questions with owner and severity. `owner` is who must act next. Format in
`CLAUDE.md` §3.

---
id: HM-OPEN-099
status: closed
owner: claude
raised: 2026-12-25
severity: slows
closed: 2026-12-26
blocks: tests that wait for background work can fail on the engine line, so a red line there may mean nothing
refs: tests/Hamlet.RadioEngine.Tests/Cw/TheRecordingsScoreboardTests.cs (Score), tests/Hamlet.RadioEngine.Tests/Cw/TheW1awTableTests.cs (Score), docs/carry-forward-tests.txt, unit 609
---

The scoreboard tests hold every worker thread while they read, and tests beside them wait up to a minute for one.

Unit 609's engine line failed 7 of 425, each a wait that ran out: four cases of `WhatEachAnswerMeans`, `TheyStartAgainThreeTimesAndNoMore`,
`TheLibraryHasALineASession` and `ItGrowsWithTheLibrary`. All pass by themselves in 3 seconds or less. Beside `TheScoreboardFallsNowhere` the last two took 57
and 54 seconds; beside unit 609's own sound tests they took 3 and 2. `Parallel.ForEach` over long reads on the shared thread pool is the likely cause. Giving
those reads threads of their own, or a collection that runs alone, should end it. Neither was tried.

**Closed by unit 610.** The seven files that read long sounds in parallel now do it on threads of their own (`OwnThreads`), at a lower priority, and
`TheScoreboardsStarveNobodyTests` refuses the shared pool in them. The engine line then passed whole, 497 of 497 in 15 minutes.

---
id: HM-OPEN-098
status: closed
owner: claude
raised: 2026-12-22
severity: slows
closed: 2026-12-23
blocks: two tests on the engine line can fail on a busy PC, so a red line there may mean nothing
refs: tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs (ReadingsThatFailHoldNothingUp, InTheBackgroundTheyAnswerTheSame), docs/unit605-timing-tests.patch, HM-DEC-309, unit 605
---

Two of unit 605's own tests failed in its engine line, 219 of 221, and passed by themselves afterwards on the same code.

They push half a minute of sound in a second or two and expect the background work to keep pace. Beside other tests it could not, and the
check readings said `check_readings_behind`, which is what they are meant to say. The repair makes the tests wait for the work.
`docs/unit605-timing-tests.patch` holds it, **not compiled and not run**: the PC had no memory left to build. Apply it with
`git apply --ignore-whitespace`, build, run the class, and delete the patch.

**Closed by unit 606.** The patch was applied, with one method in place of the task it handed out, which the test analyzers refuse. The class passed three
times running, 24 of 24, and the patch file is deleted.

---
id: HM-OPEN-097
status: open
owner: claude
raised: 2026-12-22
severity: slows
blocks: seven red app tests on neither line, so what they guard is unguarded
refs: tests/Hamlet.App.Tests/Cw/TheTwoNamedPatternIsNamedAsTheTerminalIsSetTests.cs (six cases), tests/Hamlet.App.Tests/Cw/AClearKeepsWhatTheDecoderWorkedOutTests.cs (HmReq035AClearKeepsTheSpeedThePitchAndTheNoiseFloor), HM-OPEN-096, unit 605
---

Seven app tests feed the CW chain without telling it the radio's pitch and filter, so nothing prints and they fail.

The cause is HM-OPEN-096's. All seven fail the same way on `137b99f0`, before unit 605 changed any code. What they guard: how a pattern with two names
is shown, and that Clear keeps the speed, the pitch and the noise floor. Left alone under `CLAUDE.md` 12.6.

---
id: HM-OPEN-096
status: open
owner: claude
raised: 2026-12-22
severity: slows
blocks: three red tests on neither line. They hide whether the reader works before the radio has said its CW pitch and filter
refs: tests/Hamlet.RadioEngine.Tests/Cw/HamletDoesNotDecodeYourOwnSendingTests.cs (DecodingResumesWhenTheTransmitterDrops, NothingHeardWhileSendingIsReleasedAfterwards), tests/Hamlet.App.Tests/Telemetry/TheListenRowTests.cs (AMinuteOfRows), unit 604
---

Three tests that never set the radio's passband read nothing at all, so they fail.

All three fail the same way on unit 603's code. With no pitch and filter from the radio no
reader is built and only the old grid path runs, and it printed nothing in all three. What the operator sees in the
seconds before the radio answers was not looked at. Left alone under `CLAUDE.md` 12.6.

---
id: HM-OPEN-095
status: open
owner: claude
raised: 2026-12-22
severity: slows
blocks: nothing. The learned reader can print the last of the operator's own sending
refs: src/Hamlet.RadioEngine/Cw/CwDecoder.cs, src/Hamlet.RadioEngine/Cw/CwOwnSending.cs, HM-DEC-147, unit 604
---

The learned reader commits a letter up to about two seconds after it was sent, so a letter sent while the radio was
transmitting can print once it stops.

Read from the code, not yet shown. Unit 604 closed the same gap for DeepCW, which waits longer, by dropping letters by
the time they were sent. The learned reader prints only under a CW pitch of 450 Hz or with DeepCW switched off, so the
gap is small now. It was left alone so that the switch back prints exactly what it printed before.

---
id: HM-OPEN-094
status: open
owner: claude
raised: 2026-12-21
severity: slows
blocks: a red test on neither line. It hides whether the tuning scanner's dwell hears anything
refs: tests/Hamlet.RadioEngine.Tests/Scan/ScannerEndToEndTests.cs (ADwellReachesTheDecoderAndTheVerdictCarriesItsConfidence), unit 603
---

`ADwellReachesTheDecoderAndTheVerdictCarriesItsConfidence` fails: the dwell hears nothing.

It fails at the same line on a clean copy of `9d60fb1`, before unit 603. The cause was not looked for. Left alone
under `CLAUDE.md` 12.6.

---
id: HM-OPEN-093
status: open
owner: claude
raised: 2026-12-21
severity: slows
blocks: a red test nobody runs on a line. It hides whether a scan's catch names its stations
refs: tests/Hamlet.RadioEngine.Tests/Scan/TheCatchScanTests.cs (ThreePeaksAreVisitedAndCaught), HM-DEC-304, unit 603
---

`ThreePeaksAreVisitedAndCaught` fails: the positive catch lists no station, though its text reads.

It fails the same way on a clean export of `9d60fb1`, before unit 603. The likely cause, not proven, is that a
catch's stations come from the sequence reader's senders and the learned reader, on since HM-DEC-304, holds none. If
so, `scan.json` catches name no station in the app either. Left alone under `CLAUDE.md` 12.6.

---
id: HM-OPEN-092
status: open
owner: claude
raised: 2026-12-21
severity: slows
blocks: nothing on a line. Read from the code, not yet proven by a test
refs: src/Hamlet.RadioEngine/Scan/BandScanner.cs (RunAsync's cancel handler, GoHome), CLAUDE.md 0.2.1, unit 603
---

A hand on the dial in the middle of a dwell may be undone by `BandScanner`.

Touching the dial cancels the dwell. The cancel handler then calls `GoHome` with `DialTouched`, which writes the
starting frequency back, while the sentence says the scan "left it where you put it". The path between dwells is
right: it calls `Leave`, which writes nothing. The existing test's listener does not honor the cancel, so it only
sees that second path. Left alone under `CLAUDE.md` 12.6: unit 603 kept every ending but a transmission as it was.

---
id: HM-OPEN-091
status: open
owner: claude
raised: 2026-12-21
severity: slows
blocks: the app line, now and then: the test host crashed after 114 of 278 tests on 2026-12-21
refs: src/Hamlet.RadioEngine/Telemetry/JsonlTelemetry.cs (Dispose, WriteLoop), unit 603
---

Closing the telemetry file can crash the process.

`Dispose` waits two seconds for the writer thread and then disposes its queue whether or not the thread has finished.
A writer still busy on a slow disk then throws `ObjectDisposedException` outside its own `try`, on a background
thread, which ends the process. Seen once in the app line on a loaded PC; the next run passed 278 of 278. The app
disposes the same object when it closes, so it could be hit there too. Left alone under `CLAUDE.md` 12.6.

---
id: HM-OPEN-090
status: open
owner: claude
raised: 2026-09-14
severity: slows
blocks: nothing the operator can see. It blocks reading a session's record by mode: a CQ press on the Olivia or PSK31 tab is written down as a press on FT8
refs: src/Hamlet.App/ViewModels/MainWindowViewModel.cs (SendMessage, the cq_pressed operator action), tests/Hamlet.App.Tests/ViewModels/TheOliviaSeamTests.cs (NoDecoderIsAttachedAndNoPathReachesAnythingThatKeys), work instruction 358 task 2
---

The CQ press's record names the decoder enum, not the tab.

**Measured on 2026-09-14 by `TheOliviaSeamTests`**, pressing CQ with Olivia chosen:
`{"category":"transmit","event":"operator_action","data":{"action":"cq_pressed","mode":"Digital","detail":"Ft8"}}`.
The `send_refused` line after it says `"detail":"Olivia"` correctly. `detail` on the press is
`DigitalMode`, which has two members and answers `Ft8` for every label that is not FT4, so the
same line reads `Ft8` under PSK31 too and did before work instruction 358.

**Nothing is keyed and nothing is wrong on the screen**; the fault is that a file recording an
evening on Olivia or PSK31 says FT8 at every press, which is the fault `NoteTheSubMode` was
written to end for the chip press (work instruction 312 task 2).

Left alone under `CLAUDE.md` §12.6. Work instruction 358 is the Olivia seam and does not own
the CQ record.

---
id: HM-OPEN-089
status: closed
owner: claude
raised: 2026-09-09
closed: 2026-09-10
severity: slows
blocks: nothing the operator can see. It blocks the character ceiling as a gate: two of its five tests are red before a unit starts, so a unit that grew a surface would land on a red that was already there and could not tell the difference
refs: tests/Hamlet.App.Tests/Views/HowMuchTheApplicationSaysTests.cs:171, tests/Hamlet.App.Tests/Views/HowMuchTheApplicationSaysTests.cs:210
---

The Digital tab is over its character ceiling, and the figure moves between runs of
the same code.

**Measured on 2026-09-09 with this unit's own changes stashed**, twice. At the
commit work instruction 300 opened on, `NoSurfaceSaysMoreThanItsCeiling` reported
`MainWindow - Digital tab holds 1281, ceiling 1250` and
`MainWindow - Digital tab, working holds 1233, ceiling 1200`. The rows were set from
1118 and 1087, so the surface has grown by 163 and 146 characters since somebody last
measured it. **`AddingASentenceToACappedSurfaceTurnsItRed` fails for the same reason
and is not a second defect**: it starts by asserting the tab is under its ceiling,
adds a sentence, and expects that to turn it red - and a tab already over cannot
demonstrate anything.

**The CW tab reads 528 and the Voice tab 518, both exactly the figures they were set
from.** So this is the Digital tab alone and nothing shared between the three.

**The second half is stranger and is why this is an issue rather than a re-measure.**
Two runs of the same tree an hour apart read **1281 and then 1293**, twelve characters
apart, while every other row held still. Something on that tab composes text from the
clock - a slot, an age, a countdown - so the figure is not a property of the code
alone. **A ceiling measured against a moving number cannot be set correctly**, and
raising the row to whatever it read this evening would only move the failure.

Left alone under `CLAUDE.md` §12.6. Work instruction 300 is about the achievement
mark and the achievements screen; the two rows it did touch were re-measured and are
green. **Whoever takes this has to find the moving string first**, because the
re-measure is worthless until the figure holds still.

**CLOSED 2026-09-10 BY WORK INSTRUCTION 302, TASK 1. There were four causes, not
one**, and none of them would have been found by reading the source:

1. **The slot countdown**, `Ft8Turn.CountText` off `DateTime.UtcNow` - 1 to 3
   characters, ticking every second. Found in 37 seconds by standing the tab up twice
   and diffing what it rendered.
2. **The card's relative age**, `Ft8ContactCard.Ago`, against a fixture whose slot was
   fixed and whose *now* was not. Worse than a width change: the card aged out of the
   list entirely and the empty-state prose it had been hiding came back, so the total
   **rose 16 while the block count fell 10**.
3. **A background reconnect.** `ReconnectOnStartup` ships on, so the fixture started
   the training radio; when that landed the waterfall summary stopped saying
   `not listening yet` and took **17 characters** with it. That is why both Digital
   rows fell by exactly 17 together on some class runs and not others.
4. **A live SNTP network call.** `QueryTheClockAsync` assigns whenever it answers, and
   `ClockIsConcerning` decides whether the offset line is on the strip at all - worth
   **46**. The first window built in a process measured 1240 and every later one 1194.

**The two that are real belong on screen and neither moved behind a hover**: the
countdown is Tim's own ask and a card's staleness is why its time line exists. The
sweep counts each live readout at its widest reading instead - countdown 3, time line
28, clock line 47 - and a readout that grows past its stated width fails loudly. The
other two were fixture nondeterminism and are pinned.

**All four MainWindow rows re-set** from figures reproduced across repeated class runs
and from a second test class: CW 426, Digital 1194, Digital working 1193, Voice 468.
Two rows that had been red for three units are green.

---
id: HM-OPEN-088
status: open
owner: claude
raised: 2026-09-08
severity: slows
blocks: nothing the operator can see. It blocks any future unit trusting `TheMessageReadsAsThreePartsTests` as a gate on the FT8 vocabulary, because ten of its cases assert wording the application stopped producing
refs: tests/Hamlet.App.Tests/ViewModels/TheMessageReadsAsThreePartsTests.cs:133, tests/Hamlet.App.Tests/ViewModels/TheMessageReadsAsThreePartsTests.cs:361, src/Hamlet.App/ViewModels/Ft8Vocabulary.cs:171
---

Ten cases in `TheMessageReadsAsThreePartsTests` assert wording units 271 and 281
replaced, and they were already red when work instruction 281 opened.

Measured on 2026-09-08 with this unit's own changes stashed: 91 tests in the five
tooltip classes, 81 green, **10 red before anything in this unit was applied.** They
are not in `docs/unit239-failing-set.txt` and work instruction 281 does not name
them among the inherited reds, so they are an inherited red nobody has recorded.

Two shapes:

- **Seven** expect *is telling W4WTM which grid square they are in* and *saying
  which grid square*. The application says *is telling W4WTM where he is
  transmitting from*, which is unit 271's own wording under HM-DEC-159 — the
  ruling that settled the pronoun and removed the no-gendered-pronoun rule from
  `Ft8Vocabulary`. The test was not brought along.
- **Three** expect `SenderHelp` to be exactly *Who sent it.* The application has
  appended the entity since unit 271, deliberately, and
  `TheSenderTooltipNamesTheEntityTests` asserts that it does. **The two classes
  assert opposite things about the same property**, which is the part worth
  reporting: one of them has to give, and which one is a question about what that
  tooltip is for rather than a typo.

Left alone under CLAUDE.md 12.6. Work instruction 281 rewrote the tests its own
changes broke — two of the twelve seen — and repairing eight more on the way past
is the drive-by repair that rule forbids. **Whoever takes it must decide the second
shape rather than just make the strings match**, or the contradiction comes back.

---
id: HM-OPEN-087
status: open
owner: tim
raised: 2026-09-08
severity: slows
blocks: nothing the operator can reach. It blocks any claim that the receive-help feature exists, and it leaves a live-looking button on the CW tab that does nothing
refs: src/Hamlet.App/Views/MainWindow.axaml:1277, src/Hamlet.App/Views/MainWindow.axaml:1647, src/Hamlet.App/ViewModels/MainWindowViewModel.cs:3080, src/Hamlet.RadioEngine/Rig/ReceiveAdvice.cs, docs/unit281-what-the-screens-say.md
---

Thirteen of the fifteen `widget.*` data templates in `MainWindow.axaml` are
referenced by nothing, and one of them is the whole of HM-DEC-084's receive help.

Only `widget.map` and `widget.terminal` are used. `widget.tape`, `widget.waterfall`,
`widget.autocall`, `widget.scan`, `widget.send`, `widget.phrasebook`,
`widget.receiveHelp`, `widget.heard`, `widget.lead`, `widget.spots`, `widget.story`,
`widget.guide` and `widget.contact` are declared and never instantiated. They are
what the canvas of HM-DEC-086 used before the tabs replaced it; nothing removed
them and nothing rehomed them.

**The consequence with a face on it**: the CW tab carries a *Have a look* button
bound to `OpenReceiveHelpCommand`, which sets `ReceiveHelpExpanded = true` on a
panel that is not in the tree. **Pressing it does nothing at all, and it looks
exactly like a button that works** - §0.5.1 and HM-DEC-087, which is the fault
`BindingHealthTests` was built for and cannot see, because the binding resolves
perfectly well onto a property nothing renders.

**And `ReceiveAdvice`'s eight sentences reach no screen.** Work instruction 281
was written believing they were on one; they are not. Whether the answer is to
rehome the widget, to delete the dead templates, or to fold the advice into the
Radio menu is a ruling, not a session's call, because it decides whether a
ratified feature is in the application or out of it.

Left alone under CLAUDE.md 12.6 - unit 281 was measuring, and repairing a feature
it found missing is exactly the drive-by repair that rule forbids.

---
id: HM-OPEN-086
status: closed
closed: 2026-09-08
owner: unassigned
raised: 2026-09-07
severity: slows
blocks: nothing the operator can see. It blocks the send chain having a green end-to-end test: both of that class's menu-opening tests go through one helper that cannot find its row, so the whole-chain claim rests on nothing until somebody watches it pass
refs: tests/Hamlet.App.Tests/ViewModels/TheWholeChainRunsFromOneRightClickTests.cs:895, src/Hamlet.App/ViewModels/MainWindowViewModel.cs:1413, docs/unit276-every-context-menu.md
---

`TheWholeChainRunsFromOneRightClickTests` carries the same defect unit 276 fixed
in `TheMenuIsUnderTheMouseTests`, and unit 276 did not reach it.

Its `RightClick` helper asks `DigitalDecodedRows` - the left list - for a realized
row whose `Addressee` is the operator. `MainWindowViewModel.WantsRow` is
`!IsForHim(row) && ...`, so no such row is ever on that list. The search cannot
succeed, and both tests in the class go through it. It went red the day unit 273
split the decoded area, for precisely the reason the other class did.

**This is read from the code and not from a run.** HM-DEC-155 rules that a unit
runs only the test it constructs, and unit 276 constructed the other class. The
red is asserted from the two lines quoted above and should be confirmed by
watching it fail before anything is changed.

**The repair looks like one line** - the same
`Where(c => c.Name is "DigitalDecodedRows" or "DigitalMineRows")` that task 3 put
in the sibling helper - but it wants its own unit, because a test nobody watched
go green is how this defect survived three units in the first place. It was left
alone here under CLAUDE.md 12.6.

**CLOSED 2026-09-08 by work instruction 279 task 5.** The helper now searches both
lists by name, the same fix units 276 and 277 made to the same shape, and **the
class is green for the first time since unit 273 split the decoded area**: 3 of 3,
in 59 seconds.

**It uncovered nothing.** The instruction said to report a real defect in the chain
and not repair it there; there is none. The whole chain has run from one right
click all along, behind a helper that could not reach it.

**And the red was read rather than run when it was found**, which unit 276 said at
the time. That was right and it is why this sat for two units: the standing rule of
HM-DEC-155 keeps a unit out of a class it did not write, so nobody was allowed to
look until an instruction named it.

---
id: HM-OPEN-085
status: open — measured by unit 251, 2026-09-05, and deliberately not corrected
owner: tim
raised: 2026-09-05
severity: slows
blocks: nothing decodes any worse for it — every figure in the `dt` column moves together, so comparing two stations is unaffected. What it blocks is reading the column as what it is called: an operator cannot tell from it whether a station is early or late
refs: tests/Hamlet.App.Tests/Audio/TheDtBiasIsMeasuredTests.cs, src/Hamlet.RadioEngine/Audio/Ft8Reception.cs:579, src/Ft8Sharp/Dsp/Ft8WaterfallGeometry.cs:263, work instruction 251 task 7
---

> **THE `dt` COLUMN IS NOT MEASURING WHAT ITS NAME SAYS, AND THE NUMBER NEEDED TO
> CORRECT IT IS NOT IN THIS TREE.**

**What was measured.** A transmission was synthesized at five known placements inside a slot
and put through the live route — `Ft8SlotCutter`, the resample to 12 kHz, the waterfall and
`Ft8Sharp.Deep` — with the clock offset set to zero. **The audio was never near a radio.**

```
placed      reported     error
-1.000      -0.880      +0.120
 0.000      +0.160      +0.160
+0.500      +0.640      +0.140
+1.000      +1.120      +0.120
+1.180      +1.360      +0.180

constant offset  +0.144 s     spread  0.060 s
```

**It is a constant offset and not a scale.** The spread across placements is 0.060 s, which is
one and a half steps of the decoder's own sub-symbol time search (0.04 s) — the reported figures
are quantized to that grid and the placements are not on it. **The reported offset tracks the
real placement one for one**, so the column can still be used to compare two stations.

**And it is not the +0.9 on the operator's screen.** That is the finding worth having. The
decode path contributes **+0.144 s**, not nine tenths of a second, so **most of what he is
seeing is not the decoder.** Three things add up on that column and only one of them is
measured here:

1. **+0.144 s, in the decode path**, and it is inside `Ft8Sharp`. The port's own comment on
   `Ft8WaterfallGeometry.TimeSeconds` says the block's position is *"the block's nominal position
   and not the centre of the window that produced it — the analysis frame is prefilled with zeros
   and slides, so the samples behind a block reach back before it. Task 2 could not settle the
   exact alignment by reading and it is not asserted as one here."* **`Ft8Sharp` is a faithful MIT
   port and nothing changes a line of it**, so this stands whatever else is decided.
2. **The reference point, which is Hamlet's own and is the biggest term.**
   `Ft8Decode.OffsetSeconds` is `Ft8Candidate.TimeSeconds`, documented as *seconds from the start
   of the analysis* — the slot boundary. **`dt` in this mode means how early or late a station
   was against the moment a transmission is supposed to begin**, which is some way into the slot.
   Those are different quantities and the column is showing the first under the name of the
   second.
3. **Whatever is left, in the live capture path** — the tap's anchor, the sample-to-moment
   mapping, or the audio latency between the antenna and the timestamp. **This is arithmetic on
   his reported cluster and not a measurement**: it is what remains of ~+0.9 after items 1 and 2,
   and it cannot be measured without a radio on the bench.

**WHY NOTHING WAS CORRECTED, WHICH IS THE ASK.** Item 2 is Hamlet's to fix and **the number it
needs is not in this repository.** `Ft8Slots` carries `SlotSeconds` 15 and `TransmissionSeconds`
12.64 and nothing about where inside the slot a transmission nominally starts. There are two
candidate zeros and this session may pick neither:

| Candidate | Where it comes from | What it would make a perfect station read |
|---|---|---|
| **0.5 s** | The on-air convention every station in this mode uses | about **+0.14** |
| **1.18 s** | `Ft8Waveform`'s own slot layout, which splits the 2.36 s of spare evenly across the two ends | about **-0.54** |

**The second is not the on-air convention and its own comment says so** — it is a choice made so
a written slot file lines up with upstream's, not a statement about when anybody transmits. The
first is almost certainly right and **almost certainly right is exactly what this project does
not put in a data file** (§0, §0.2.1: frequencies and timings are never asserted from a model's
memory). It needs a citation — the WSJT-X source or the FT8 protocol description — pinned in
`data/vendor/` the way the USNO files are.

**What is asked of the owner.** Whether to spend a unit pinning that citation and correcting the
reference point. **Not a fudge factor**: applying a constant that makes the column look right
without a source behind it is the thing task 7 forbade in its own words, and this session
declined it rather than doing it quietly.

---
id: HM-OPEN-084
status: open — recorded, not dropped, when step 6 was closed by Tim's ruling of 2026-09-05
owner: tim
raised: 2026-09-05
severity: slows
blocks: nothing that ships. Step 6 is closed and the phase is complete; this is the unmet half of one exit criterion, carried by name so it is not lost with the step's state
refs: PHASE_PLAN.md step 6 exit 2, docs/unit255-closing-measurement.md §5.5, docs/unit257-runs/, unit 257, work instruction 251 task 1
---

> **STEP 6 EXIT 2 IS CLOSED ON A CEILING RATHER THAN ON A BRACKET, FOR TWO OF ITS COLUMNS.**

**What is short.** Exit 2 asks every configuration to be bracketed — an interpolated 50 per
cent crossing with an interval either side of it. Sixteen of the eighteen cells have one. **The
two cell-centre combining-OFF columns do not.** They are reported against a *stated ceiling of
-19 dB*: nothing in them crosses 50 per cent anywhere at or below that rung, so the crossing,
wherever it is, is **above** -19 dB and the measurement never went there.

**What it would have shown.** Where the port and Deep-with-combining-off actually cross at the
cell centre — half a waterfall bin off the analysis grid, which is where a real station lands.
Today the closing document can say those two columns are worse than -19 dB and cannot say by
how much. **The figures that ARE bracketed are unaffected**: combining on crosses at
**-22.41 dB on grid** and **-20.60 dB at the cell centre**, each with its interval, and the
1.81 dB cost of landing off the grid is measured, not inferred.

**What it would take to run it.** Rungs **above** -19 dB at the cell centre — -18, -17 and
probably -16 dB — on the repeats ladder at 306 trials a cell, two configurations. Roughly the
cost of one of unit 257's walks per rung. **Unit 257's own instruction expressly forbade
walking upward**, which is why no session holding it could have closed this: the criterion and
the instruction disagreed, and that is a scoping conflict rather than a defect in the
measurement.

**Not a request for a ruling.** Tim has already ruled the step closed on the figure it reached
(2026-09-05). This is the register entry that keeps the shortfall visible afterwards.

---
id: HM-OPEN-083
status: open — recorded, not dropped, when step 6 was closed by Tim's ruling of 2026-09-05
owner: tim
raised: 2026-09-05
severity: slows
blocks: nothing that ships. It is the one step 6 criterion that has never been touched by any unit of this phase, because the material it needs does not exist on this machine
refs: PHASE_PLAN.md step 6 exit 5, SHACK_FACTS.md FACT-004, docs/unit255-closing-measurement.md §6.3, work instruction 251 task 1
---

> **STEP 6 EXIT 5 — THE FIXTURE CRITERIA — IS CLOSED UNTOUCHED, BECAUSE NEITHER THING IT NEEDS
> EXISTS HERE.**

**What is short.** Exit 5 asks for the decoder to be scored against a **real off-air capture**
and compared with **WSJT-X** on the same audio. Every figure this phase quotes — all
thirty-six cells of the closing table, all eighteen of the combining panel, both crossings — is
from **synthesized** audio on a ladder this project wrote. That is not a small caveat: a
synthesizer can only test the decoder against the model the synthesizer holds, and the whole
value of a fixture is that it holds a model nobody here chose.

**What it would have shown.** Whether the 1.81 dB off-grid penalty, the -22.41 dB crossing and
the zero-wrong record survive contact with real propagation, real receiver noise, real
neighbouring signals and real clock error — and whether Hamlet reads a slot the way the
reference implementation reads the same slot. **The thirteen messages decoded from one live
slot on 2026-09-04, five continents, down to -21 dB, are the closest thing this project has**,
and they are an existence proof rather than a score: nothing counted what was missed.

**What it would take to run it.** Two things this machine does not have, per `SHACK_FACTS.md`
FACT-004: **a recorded off-air WAV with ground truth** — a slot captured with a known list of
what was actually on it — and **a WSJT-X installation** to decode the same file. Getting the
first honestly means recording a busy slot and settling its ground truth from an outside
source, not from Hamlet's own output; the second is an install and a licence question. Neither
is a decode-side change and neither is measurable from the tree.

**Not a request for a ruling.** Tim ruled the step closed on 2026-09-05 and expressly forbade
building a fixture to close it. This entry exists so *closed on synthesized audio only* stays
on the record.

---
id: HM-OPEN-082
status: open — measured by unit 256, 2026-09-05, observed again at zero jitter by unit 257 the same day, and not closed by either
owner: tim
raised: 2026-09-05
severity: slows
blocks: nothing that any step 6 exit criterion depends on — the rung is two decibels below the deepest rung in the closing table and no published figure moves — but it makes the sentence "every column measured in this project reads zero wrong" untrue without a rung qualifier
refs: docs/unit255-closing-measurement.md §5.4 and §6.1 item 7, docs/unit256-runs/combining-panel-minus23.txt, tests/Ft8Sharp.Tests/Dsp/Ft8Unit256CombiningPanelTests.cs, unit 256
---

> **AT -23 dB ON THE REPEATS LADDER THE SHIPPING STACK RETURNED A MESSAGE NOBODY SENT.**
>
> ```
> trial    29  seed 220771  SENT "CQ PY2ABC GG66"  RETURNED "WN8ESU/P JG5HKE/P R AH58"
> ```
>
> **It reproduces.** Run a second time under the identical exact-name filter it returned the
> same wrong message on the same trial and the same seed. **Deterministic, not a flake.**
>
> **It is the first wrong decode measured anywhere in this phase** — against zero in all
> thirty-six cells of `docs/unit255-closing-measurement.md` §3 (11 016 scored slot decodes),
> zero in every table of its §5.1 to §5.3, and zero across unit 256's own 2 448 cell-centre
> slot decodes and its 918 at -22 dB on this same ladder.

**Where it came from, as far as the counts can say.** **Not from a combination.** At that rung
`CodewordsAccepted` is **1**, `CombinedDecodes` is **1** and `CombinedDecodesVerified` is
**1** — the single combination the port took past both its gates was the message that was
sent. So the wrong return came from the combined column's **inner** decoder acting on a single
slot: `new Ft8DeepSlotDecoder(osd: Ft8DeepOsdSettings.Default, fineSync:
Ft8DeepFineSyncSettings.Default, rememberHearings: true)` — **the stack
`Ft8Reception.cs:460` builds** — run on **all four slots of every trial**, four times the
exposure of the `single + OSD` row, which reads zero wrong at the same rung.

**Both of the port's gates were in the path when it happened**, which is the point rather than
a defect: **parity and CRC-14 are a filter and not a proof.** Over 632 submissions the naive
expectation of a message nobody sent was **0.039**, so one is about twenty-five times the
naive expectation and, as a single event, is not by itself extraordinary — the probability of
at least one at that rate is about 4 per cent. **Nothing in `Ft8Sharp.Deep` decided that
message was real.**

**What unit 256 did and did not do.** It measured it, printed the whole table before the
assertion ran so the red cost none of its own numbers, and **left
`Ft8Unit256CombiningPanelTests.TheCombiningPanelAtMinus23` RED in the tree with its assertion
unweakened.** It did not chase it, did not change a line under `src/`, and did not touch a
published figure. **A unit that weakened a zero-wrong assertion to make a night look clean
would be the unit that stopped checking, and this project's rule is that no unit may be that
one.**

**What would answer it, and it is not this unit's to spend.** Three questions, in the order
they are worth asking:

1. **Is it the rung or the exposure?** Walk the `single + OSD` row alone on all four slots at
   -23 dB. If it produces the same wrong return, the four-slot exposure explains it and the
   stack is no worse per slot than the record already says.
2. **Is it ordered statistics or fine sync?** The same rung with each stage alone on the inner
   decoder. Ordered statistics reprocesses failed codewords and is the stage with a mechanism
   for it.
3. **How often, at rungs anybody cares about?** One event at one rung is a rate of unknown
   size. **The rungs the closing table publishes read zero wrong over 11 016 slot decodes**,
   and the honest current statement is that the wrong-decode rate is below what those trial
   counts can resolve at -19 to -21 dB and is not zero at -23 dB.

**Why it is `slows` and not worse.** It is 2 dB below the deepest rung anything in this
project publishes and 1.5 dB below combining's own crossing. **No figure in
`docs/unit255-closing-measurement.md` moves**, and §6.1 item 7 now carries the qualification
on its face rather than the issue being the only place it is written.

### Second observation — unit 257, 2026-09-05. It reproduces at ZERO JITTER and ON GRID.

**A dated observation against this issue, not a new issue, and no cause is proposed** — which
of the three questions above it is remains outside step 6 and unspent.

**What was run.** `Ft8Unit257PlacementPanelTests.TheDownwardExtensionOnGridAtMinus23`, the
downward extension rung of unit 257's zero-jitter placement panel. **Same ladder** —
`RunRepeats`, four slots a trial, 306 trials, `Ft8Sharp.Deep` 0.8.0, `historyDepth: 3`,
`accumulationDepth: 3`, `combinedOsd` and `combinedFineSync` both `Default`. **Different in
exactly two arguments**: `frequencyJitterHz: 0.0` against unit 256's `2.0`, and
`offsetJitterSamples: 0` against unit 256's `480`.

| | |
|---|---|
| rung | **-23.0 dB** (delivered -23.000) |
| placement | **on grid** — 1000.0 Hz, three whole symbol periods in, **and every one of the four hearings sits there**, jitter being zero |
| row | **`summed x4`** |
| trial | **29** |
| seed | **220771** |
| sent | **`CQ PY2ABC GG66`** |
| returned | **`WN8ESU/P JG5HKE/P R AH58`** |

**That is byte for byte the same trial, the same seed, the same message sent and the same
message returned as unit 256's**, which was taken at 2.00 Hz and 480 samples of jitter between
hearings.

**What the second observation narrows.** It survived a change of **both** jitter axes and
therefore of the placement geometry every later hearing sits at. **So it is not a property of
the jitter, and not a property of the pairing geometry between hearings.** It is consistent
with what unit 256's counts already suggested — the combined column's **inner** decoder acting
on a single slot — and this run's counts say the same thing again, more strongly: at this rung
`CombinationsSubmitted` is **951**, `CodewordsAccepted` is **36**, `CombinedDecodes` is **32**
and `CombinedDecodesVerified` is **32**. **Every message the combining stage added was the
message that was sent**, so the second assertion passed and the wrong return did not come from
a combination.

**What it does not do.** It does not touch a published figure. -23 dB is **1.41 dB below
combining's own on-grid crossing** of -22.41 dB and **two decibels below the deepest rung** in
`docs/unit255-closing-measurement.md` §3. Unit 257's own panel reads **zero wrong across all
eighteen rows** at -19, -20 and -21 dB at both placements — 5 508 scored slot decodes — and
**zero wrong across the 918 at -22 dB on grid.**

**What unit 257 did and did not do.** It printed the whole table before the assertion ran, wrote
the artefact to `docs/unit257-runs/extension-on-grid-minus23.txt` before the assertion ran, and
**left `Ft8Unit257PlacementPanelTests.TheDownwardExtensionOnGridAtMinus23` RED in the tree with
its assertion unweakened**, as `Ft8Unit256CombiningPanelTests.TheCombiningPanelAtMinus23` is
left. **It did not run unit 256's test**, did not weaken, fix or delete it, did not change a
line under `src/`, and did not propose which of the three named causes this is.

*Refs added by unit 257: `docs/unit255-closing-measurement.md` §5.5 and §6.1 item 7,
`docs/unit257-runs/extension-on-grid-minus23.txt`,
`tests/Ft8Sharp.Tests/Dsp/Ft8Unit257PlacementPanelTests.cs`, `docs/unit257-combining-placement.md` §3.4.*

---
id: HM-OPEN-081
status: closed — measured by unit 255, 2026-09-05
owner: tim
raised: 2026-09-05
closed: 2026-09-05
severity: slows
blocks: nothing — the cell was run at 306 trials and reads 254 of 306; what remains is Tim's decision on whether combining ships at all, which is not this issue
refs: PHASE_PLAN.md step 5, docs/unit254-combining-depth.md §4b, §4c and §5.4, docs/unit255-closing-measurement.md §5.3, tests/Ft8Sharp.Tests/Dsp/Ft8Unit255RepeatsCellTests.cs, units 254 and 255
---

> **CLOSED BY UNIT 255. The run was made at the full 306 trials, in 145.3 s, and it reads
> 254 of 306 — 83.0 per cent, Wilson 78.4–86.8, zero wrong.**
> `docs/unit255-closing-measurement.md` §5.3, artefact at
> `docs/unit255-runs/accumulated-stacked-minus21.txt`.
>
> **The three things only that run could say, answered:**
>
> 1. **The two gains do NOT add — they compete.** 254 of 306 against 4b's 252, so
>    **+2 of 306**, not the "well above 252" the third bullet allowed for. With the stack
>    on, **48 trials of 306 decode from some single slot alone against 16 without it**, so
>    ordered statistics reads slots the combination would otherwise have had to rescue and
>    only-combined falls from 236 to 206 while the total rises. **Accumulation at four
>    hearings has already taken most of what there is to take**, which is why +11 of 306 at
>    two hearings becomes +2 at four.
> 2. **The worst observed slot is 109.6 ms, a 137× margin** — above the 99.6 ms bound §5.4
>    quoted and comfortably inside the range it bracketed. It carried 13 candidates and 2
>    combinations.
> 3. **The submission budget did not move at all.** 299 908 pairs offered, **2 232
>    submitted**, 736 accepted — **identical to the unit** to 4b's unstacked figures. Ordered
>    statistics and fine sync change *which* candidates decode, not *how many* combinations
>    are attempted, so the false-accept exposure is unchanged: **0 observed against 0.136
>    naively expected**, and **458 of 458** combined decodes verified against the message
>    that went in.
>
> **This closes the measurement question and nothing else. Combining still ships OFF**, and
> `docs/unit255-closing-measurement.md` §6.2 lists the seven surfaces that would have to
> move before any of it reached a radio. That decision is Tim's.

**The configuration unit 254 recommends is the one it did not measure: accumulated
combining at depth 3 WITH the stages Hamlet ships.**

Unit 254 measured accumulation without the stack (4b: **252 of 306**, 82.4 per cent,
Wilson 77.7–86.2, four hearings in the deepest sum, zero wrong) and the stack without
accumulation (4c: **79 of 306**, 25.8 per cent, 21.2–31.0, two hearings, zero wrong).
**It never ran the two together**, and that combination is what §5.6 recommends and what
step 6 would have to price.

**Three things only that run can say.**

1. **Whether the two gains add.** 4c's 11 extra decodes came entirely from the inner
   decoder reading slots alone, not from combining, so on a four-slot trial there are four
   chances at that gain rather than one — the stacked accumulated column could be well
   above 252 of 306, or could saturate.
2. **The worst observed slot, which is the only time figure that matters.** §5.4 bounds it
   between 85.4 ms (accumulated, stages off, 176×) and 99.6 ms (stages on, depth 1, 151×)
   and says plainly that it is a bound and not a figure. The recommendation in §5.6 quotes
   99.6 ms for exactly that reason.
3. **Whether the submission budget behaves.** Ordered statistics changes which candidates
   carry usable ratios, so the pairing may offer more; 4b spent 2 232 submissions at depth
   3 and 4c spent 516 at depth 1, and the product of the two effects has not been observed.

**What would settle it, and the price.** One call.
`Ft8LadderHarness.RunRepeats(-21.0, 306, repeats: 4, frequencyJitterHz: 2.0,
offsetJitterSamples: 480, combining: new Ft8DeepCombineSettings(historyDepth: 3,
accumulationDepth: 3), combinedOsd: Ft8DeepOsdSettings.Default, combinedFineSync:
Ft8DeepFineSyncSettings.Default)` — **every parameter already exists.** No new algorithm,
no change to the port, no change to `Ft8LadderHarness.Run`. From 4b's 3 m 41 s and 4c's
3 m 1 s the run is about five minutes at 306 trials and under a minute at 51, which fits
one foregrounded call inside the 480 s ceiling either way.

**Why unit 254 did not do it.** Its task 4 named three methods and this is a fourth, and
the unit's own drop discipline is that a column is cut before a measurement is shrunk.
Nothing was dropped and nothing was shrunk; this is a measurement that was never
commissioned, and it is logged rather than taken.

---
id: HM-OPEN-080
status: open
owner: tim
raised: 2026-09-05
severity: slows
blocks: nothing — subtraction is built, measured and off by default; what is missing is a measurement of the case the operator actually has
refs: PHASE_PLAN.md step 4, docs/unit253-subtraction.md §7 and §10.6, tests/Ft8Sharp.Tests/Dsp/Ft8Unit253MaskedLadderTests.cs, tests/Ft8Sharp.Tests/Dsp/Ft8LadderHarness.cs RunMasked, unit 253
---

**Every subtraction figure this project has is a two-station slot, and the band the
operator is on is not a two-station slot.**

Unit 253 measured 0 of 306 to 153 of 306 against a ceiling of 304 of 306, at one
separation (0.00 Hz) and one level difference (+6 dB), with both stations starting on
the same sample. **Tim's 21:58 capture returned 80 candidates and 7 distinct messages
from a single slot.** Nothing measured says what happens when six stations have to be
subtracted in sequence.

**Three specific things the two-station measurement cannot answer.**

1. **Whether the stopping rule still stops at two.** Unit 253's §9 reads `MaxPasses = 2`
   off a table where pass 3 buys zero — but it buys zero *because there is nothing left
   to find on a two-station slot*, and the three-pass column ran 2.50 passes a slot
   because the rule stopped it, not the budget. On a seven-station slot the third,
   fourth and fifth passes plausibly each buy something, and the pass count is a
   false-accept budget.
2. **Whether the errors compound.** Six subtractions write six fitted waveforms into the
   same buffer. Each leaves a residue; unit 253 measured one residue and never two in
   sequence.
3. **The time.** The shipping configuration at two passes measured 741.6 ms worst slot,
   a 20× margin. Six passes over a slot with seven stations, each pass fitting several
   messages, is a different arithmetic and it has not been done.

**What would settle it, and the price.** `Ft8LadderHarness.RunMasked` already takes a
separation, a level and a column list; a variant placing *n* stations from
`SearchFixture.ManySignals` and scoring the quietest is the same shape of change unit
253 made to `Run`. **No new algorithm and no change to the port.** One block of 51
trials at three station counts is about three minutes on the isolation and about fifteen
on the shipping configuration.

---
id: HM-OPEN-079
status: open
owner: tim
raised: 2026-09-05
severity: slows
blocks: nothing — the step closed on the figure it reached; this is the headroom it left
refs: PHASE_PLAN.md step 4, docs/unit253-subtraction.md §8.2 and §10.6, src/Ft8Sharp.Deep/Ft8DeepMessageSubtractor.cs, unit 253
---

**Half the messages the ceiling says were recoverable are still not recovered after
subtraction, and nothing says why.**

Unit 253's scoreboard: single pass **0 of 306**, two passes **153 of 306**, ceiling
**304 of 306**. Subtraction recovered **153 of the 304 that were there — 50.3 per
cent — and the other 151 are unaccounted for.** The gap is larger than the gain.

**Three candidate causes and the measurement does not separate them.**

1. **The fit is not good enough.** The cancellation floor is bounded by three things
   unit 253 named and only bounded one of: the FIR Hilbert transformer's amplitude
   ripple (predicted about -40 dB, never measured), the residual frequency error after
   the fine pass (0.00025 Hz, about -45 dB, derived), and one sample of residual time
   error (about -39 dB, derived). **None of the three was measured against the others.**
2. **The search does not find the quiet station in the residual.** After subtraction the
   residual is close to the ceiling audio, which decodes 304 of 306 — but the candidate
   list is re-derived from a *different* waterfall, and unit 246 §5 item 3 already
   records that about 4 per cent of trials have no candidate near the signal at all.
3. **The code cannot correct what is left.** The residue sits in the same bins as the
   quiet station and raises its noise floor, so a message that was marginal against
   thermal noise alone may be past the code's threshold against thermal noise plus
   residue.

**What would settle it, and it is cheap for cause 2.** The 151 trials are identifiable —
`Ft8LadderHarness.Result.Outcomes` now carries the per-trial flag — so a trace over
those trials alone, reporting for each whether the residual carried a candidate within
one cell of the quiet station and what `ParitySatisfiedCount` it reached, separates
cause 2 from causes 1 and 3 in one run of 151 slots. **Cause 1 needs the three floors
measured separately**, which is a different unit.

---
id: HM-OPEN-078
status: open
owner: tim
raised: 2026-09-05
severity: slows
blocks: nothing — the window is built, measured and available; what is missing is the statistic that would say whether to make it the default
refs: PHASE_PLAN.md step 3, docs/unit252-osd-window.md §7 and §8.4, tests/Ft8Sharp.Tests/Dsp/Ft8Unit252ScoreboardTests.cs, tests/Ft8Sharp.Tests/Dsp/Ft8LadderHarness.cs, src/Ft8Sharp.Deep/Ft8DeepOsdSettings.cs, unit 252, unit 246
---

**The ladder is a paired design and the only interval it computes is an
independent-sample one, so a real difference between two columns cannot be
separated from chance by anything in this tree.**

Unit 252 measured order 3 over a window of 60 against the shipping order 2 over the
full basis, 306 trials a rung, fine sync off, same audio to both, zero wrong on every
row: **-21 dB 33 of 306 against 41 of 306, -20 dB 125 against 144, -19 dB 276 against
277.** The 95 per cent Wilson intervals overlap at all three rungs, so **the default
was left where it is** — moving it on a point estimate would be tuning until a number
passed.

**But Wilson is the wrong statistic here and the right one was not recorded.**
`Ft8LadderHarness.Run` synthesises one audio array per trial and hands the *same*
array to every column — the harness's own remarks call that *worth far more than two
independent runs* — so the design is paired and an independent-sample interval
overstates the uncertainty of a difference. McNemar on the trials where exactly one
column decoded is the test, and it needs the **discordant pairs**, which
`Ft8LadderHarness.Result` does not carry: it holds totals only.

**There is evidence the difference is real and it is not a test.** On all three rungs
the increase in trials decoded exactly equalled the increase in codewords the port's
own gates accepted — **+1/+4, +19/+11 and +8/+2** — six deltas and six exact matches,
which is what a strictly additive change looks like. Equal deltas could in principle
hide a loss and a gain.

**What would settle it, and it is cheap.** One field on `Ft8LadderHarness.Result` — a
per-trial decoded flag, or just the discordant counts against a nominated reference
column — and one run. **No new algorithm, no new audio, no change to the port**, and
the same three rungs already cost about 200 s each. It bears directly on whether
Hamlet ships a decoder that reads 41 of 306 at -21 dB instead of 33.

**This is not the drop candidate.** Full-basis order 3 at 306 trials was *not*
dropped — it measured 305.9 ms a trial rather than the *about 25 minutes* unit 246 §5
item 4 predicted, and it is in unit 252's scoreboard on all three rungs at 281, 155
and 43 of 306. Unit 246's open question about order 3 is settled; this one is new.

**2026-09-05, unit 253 — the instrument now exists and the three rungs have not been
re-run.** Step 4's second exit criterion is the same paired claim on the same
instrument, so unit 253 built what this issue asks for: `Ft8LadderHarness.Result`
carries `Outcomes`, the per-trial decode in trial order, and
`Ft8LadderHarness.Discordance(first, second)` returns the two counts. **`Run` was not
changed and `AsRow`'s columns did not move**; the discordance prints on its own line.
Unit 253 used it on its own columns and read 0 and 153 — an unambiguous paired result
where two Wilson intervals would have needed a test.

**What remains is one run and it is not this unit's to make.** Re-walking unit 252's
three rungs — order 2 full basis against order 3 window 60, 306 trials, fine sync off —
now yields the discordant counts directly, at the same 200 s a rung it already cost. It
would settle whether Hamlet ships a decoder that reads 41 of 306 at -21 dB instead of 33.
**Deliberately not done tonight**: `Ft8DeepOsdSettings.Default` is parked by work
instruction 253 and moving a default on the strength of a statistic computed in the same
session that built the statistic is the shape of tuning this project refuses. **Tim's
call, and the arithmetic is now available to make it with.**

**Nothing here computes a p-value.** McNemar on the two counts is one line, but this
project has no ruling on a significance level and a unit that picked one after seeing
the data would be choosing a threshold to pass.

---
id: HM-OPEN-077
status: open
owner: tim
raised: 2026-09-05
severity: slows
blocks: nothing — the rulings are all in DECISIONS.md and in force; what is missing is the summary a session reads first
refs: CLAUDE.md §1, DECISIONS.md, PROJECT_STATUS.md RULES_AT, HM-DEC-153, HM-DEC-154, HM-DEC-155, docs/gate-set.md, unit 251
---

**`CLAUDE.md` §1's ruling table stops at `CPS-DEC-0152` while `DECISIONS.md` runs
to `HM-DEC-155`, so the three most recent rulings — including the one that governs
what every unit is allowed to run — are absent from the file a session reads
first.**

`PROJECT_STATUS.md`'s `RULES_AT` already says `HM-DEC-155`. 153, 154 and 155 were
never added to §1's table, and **155 supersedes 154** in the specific matter of
what a unit may run: a unit runs no test suite, and may run only the test it
constructs in its own work instruction, filtered by exact name, foregrounded, with
a stated timeout. `docs/gate-set.md` carries all three in full and is where the
last three units have taken them from.

**Logged and not chased.** Unit 251 was told not to edit `CLAUDE.md` and did not.
The gap is standing and it is Tim's to close.

---
id: HM-OPEN-076
status: open
owner: tim
raised: 2026-09-05
severity: slows
blocks: nothing — every figure this phase has recorded is correct at the placement it was taken at; this is about what those figures mean off it
refs: PHASE_PLAN.md steps 0 and 4, docs/unit248-baseband-resync.md §1 and §4.2, tests/Ft8Sharp.Tests/Dsp/Ft8Unit248PlacementTraceTests.cs, tests/Ft8Sharp.Tests/Dsp/Ft8Unit248ScoreboardTests.cs, unit 248
---

**Every number this phase has quoted was measured at the one placement where the
coarse analysis grid has nothing to lose, and the port loses almost all of its decode
rate anywhere else in that grid cell.**

`Ft8LadderHarness.DefaultFrequencyHz` is 1000.0 Hz, which is 320 transform bins
exactly, and `DefaultOffsetSamples` is 5760, which is six sub-blocks exactly. **Both
axes, exactly on the grid.** Unit 248 task 1 asserted that from the tree and then swept
16 placements across one cell at -20 dB.

At 306 trials at -20 dB the port reads **73 of 306 (23.9 per cent) on the grid and 0 of
306 at the centre of the same cell** — `+1.56 Hz, +480 samples`, which is an eightieth
of a second and one and a half hertz. At -19 dB it reads **248 of 306 (81.0 per cent)
on the grid and 6 of 306 (2.0 per cent)** at the cell centre. Zero wrong on every row.

**Averaged uniformly over the cell, which is what a real station delivers**, the port
reads **8.1 per cent (66 of 816) against the 23.5 per cent this phase has been
quoting** at -20 dB; the ordered statistics column reads 18.5 against 41.2.

**This is not a defect in the harness and no target should be changed on it by a
unit.** The ladder's placement is the one `Ft8Step6CurveTests` has always used and
every recorded figure is correct at that placement. **What is open is what those
figures mean**, and specifically whether `PHASE_PLAN.md`'s targets and
`HM-OPEN-067`'s published comparison are meant to be read against an on-grid
transmitter or against a uniformly placed one. **That is a ruling and it is Tim's or
the arbiter's, not a measurement.**

**What unit 248 did about it, so the next unit does not re-open it as a defect.** The
fine sync column reads **90.5 per cent at the cell centre at -19 dB against the port's
2.0**, and **23.9 per cent at -20 dB, which is the port's on-grid figure to one decimal
place**. Its crossing off the grid is -19.61 dB against the port's -19.54 on it. **So a
decoder that is flat across the cell now exists**; what has not been decided is which
column the phase's headline number should be read off.

**What would settle it.** A ruling on which placement the phase quotes at, and — if it
is the uniform one — a second scoreboard column at a placement drawn uniformly over the
cell rather than at the corner. That is one argument to `Ft8LadderHarness.Run`, which
already takes both, and no change to it.

---
id: HM-OPEN-075
status: open
owner: claude
raised: 2026-09-05
severity: slows
blocks: nothing — step 6 works and is measured either way; this is how much of it a real station's drift takes back, and it is an argument for step 4
refs: PHASE_PLAN.md steps 4 and 6, docs/unit247-combining.md §4, tests/Ft8Sharp.Tests/Dsp/Ft8Unit247ScoreboardTests.cs, unit 247
---

**Soft combining loses more than half its gain when the two slots are not on the same
sample and the same bin, and that loss is a synchronisation loss rather than a
combining one.**

Unit 247 measured the repeats ladder at -21 dB over 306 trials, two slots a trial,
both ways. With both slots on the same bin and the same sample the combined column
reads **217 of 306, 70.9 per cent, Wilson 65.6 to 75.7, zero wrong**, with **200 of
306** trials that no single slot decoded alone. With the later slot moved **2.00 Hz and
480 samples** — a third of an FT8 tone and a quarter of a symbol period, off the block
grid and off the sub-block grid — it falls to **68 of 306, 22.2 per cent, Wilson 17.9
to 27.2, zero wrong**, with **55 of 306** only-combined.

**That is 149 of 306 trials, about half the population, that combining reaches on the
same sample and does not reach a third of a tone away.** The tables are in
`docs/unit247-combining.md` §4.

**This is not either of the two things unit 247's task 7 was told to open an issue
for.** The summed distance did fall below the code's recovery threshold — 23 of 51
trials at -21 dB against 2 for the better single slot — and the pairing tolerance the
ladder needs is narrow, a median 0.00 Hz and 0.000 s apart with 49 of 51 trials inside
3.125 Hz and 0.16 s. **Both of those came out the good way.** This is a third thing the
numbers earned and it is logged rather than argued.

**Why it happens.** `Ft8SoftSymbols.Extract` reads a candidate's tone magnitudes out of
the waterfall at that candidate's own block and bin. Two hearings placed differently
are read at different sub-offsets, so the ratio at codeword position *i* in one slot
and the ratio at position *i* in the other are extracted from differently aligned
windows. They still describe the same transmitted bit — which is why combining works at
all — but each carries more of its own alignment error, and adding them adds that too.

**What it means for step 6.** Nothing is in the way. The step's gain is real, measured
and quoted with the jitter on, which is the conservative half of the pair. What the
number would be on air is somewhere between the two columns and this project has no
fixture that could say where.

**What it means for step 4.** *Each candidate is re-synced at baseband* is exactly the
work that would recover the difference: a re-synced candidate is read at its own true
alignment rather than at the waterfall's grid, so two hearings would arrive on the same
footing before they are added. **`HM-OPEN-074` already argues step 4 has something to
find for 4 per cent of trials that have no candidate near the signal at all. This is a
second, larger argument for the same step**, and the two together are the case for
taking step 4 next.

**What would settle it.** The repeats ladder already takes `frequencyJitterHz` and
`offsetJitterSamples`; walking a sweep of both at 306 trials would say how the gain
falls off with each separately, and whether it is the frequency or the time that costs
more. That is a measurement and not a build.

### Tested once by unit 248, and the claim about step 4 is NOT yet supported

**Not closed, because the number did not move — and the reason it did not move says the
test was the wrong one rather than the claim.** Unit 248 built the baseband re-sync,
put it underneath combining at -21 dB over 306 trials with the same 2.00 Hz and
480-sample jitter, and measured:

```
column                    DECODED   rate    lo 95   hi 95   WRONG   only-combined
combined x2                   68    22.2    17.9    27.2       0              55
combined x2 + fine sync       68    22.2    17.9    27.2       0              55
```

**Identical on every column.** The control ran through `Ft8LadderHarness.RunRepeats`
unmodified and reproduced unit 247 exactly, so the instrument is sound.

**Why it is identical, and it is arithmetic rather than a mystery.**
`Ft8DeepSlotDecoder` captures a hearing from the **coarse** ratios, before the port's
gate — where unit 247 put it, and deliberately, because `RemembersHearings` was
specified as changing no decision. Fine synchronisation produces a *second* set of
ratios at the re-synced position and submits those to the gate, but **it does not
rewrite the hearing**. So the combiner is still adding two coarse hearings and the
re-sync never reaches it.

**What would actually test this entry's claim** is capturing the hearing at the
re-synced position, so two hearings of one station arrive on the same footing before
they are added — which is exactly what this entry describes and is **a change to step
6's code**. Unit 248 was told in terms not to touch `Ft8DeepRepeatDecoder`,
`Ft8DeepSoftCombiner` or `Ft8DeepCombineSettings`, so it did not, and it is not closing
this on an argument.

**This entry stays open with its claim untested rather than refuted**, and the next
unit on step 4 or step 6 owns the one-line change that would test it.

### Tested again by unit 254, 2026-09-05, and it is still open for the same reason

**Unit 254 ran combining stacked with fine sync AND ordered statistics at their settled
defaults**, at -21 dB over 306 trials with the same 2.00 Hz and 480-sample jitter — the
configuration `src/Hamlet.RadioEngine/Audio/Ft8Reception.cs:460` actually builds, and the
one unit 247 §5 item 1 said had never been run:

```
column                                 DECODED   rate    lo 95   hi 95   WRONG   only-combined
combined x2, alone                          68   22.2     17.9    27.2        0              55
combined x2 + fine sync + OSD               79   25.8     21.2    31.0        0              46
```

**The stacked column wins 11 trials and loses none** — discordant 11 to 0 on identical
audio. **But none of the 11 came from combining.** The submission budget is identical in
both runs: 50 677 pairs offered, 516 submitted, 88 accepted, 62 combined decodes, 62
verified. **The combining stage did precisely the same thing with fine sync on as with it
off**, and the 11 came from the inner decoder reading a slot on its own that it could not
read before — *any slot alone* rose from 13 of 306 to 33, which is exactly what ordered
statistics adds to a single slot.

**So this entry is confirmed at a second turn of the same handle, and for the reason unit
248 already gave**: the hearing is still captured from the **coarse** ratios, and fine
sync's re-synced ratios never reach the combiner. Turning fine sync on around the combiner
does not test this claim; **capturing the hearing at the re-synced position is what would**,
and no unit has done it. Unit 254 was told the baseband and fine sync are settled and not
to be tuned, so it did not.

**Still open, still untested rather than refuted, and now with two runs saying the same
thing about the wrong knob.**

---
id: HM-OPEN-074
status: open
owner: claude
raised: 2026-09-05
severity: slows
blocks: nothing — it is a bound on step 2 and a measured argument for step 4, and no step waits on it
refs: PHASE_PLAN.md steps 2 and 4, docs/unit246-osd.md §1, tests/Ft8Sharp.Tests/Dsp/Ft8Unit246CeilingTests.cs, unit 246
---

**About four per cent of trials at -21 dB have no candidate near the signal at all,
so no amount of code searching can reach them and they belong to step 4.**

Unit 246 task 1 measured, over one whole 51-trial block at -21 dB with the harness's
own seed, the smallest hard-decision distance between any candidate the sync search
returned and **the codeword the ladder knows it transmitted**. For 49 of 51 trials
that distance was 15 to 45 of 174, plainly the signal. **For two it was 71 and 81**,
against a chance distance of 87 for a candidate unrelated to the transmission.

```
trial  3  a report acknowledged: closest 81 of 174
trial  7  a compound call:       closest 71 of 174
```

**What it means for step 2.** It is a floor. Ordered statistics decoding, subtraction
and any other coding work operate on a candidate's ratios, and for these two trials
the search never returned a place where the signal was, so there are no ratios to
work on. Step 2 cannot reach them and neither can step 3.

**What it means for step 4.** *Each candidate is re-synced at baseband* is the step
that could recover them, because the failure is a synchronisation failure and not a
coding one. **This entry is the measured argument that step 4 has something to find**,
and it says how much: about 4 per cent of the population at this rung, on 51 trials,
which is two trials and is therefore an estimate with a wide interval rather than a
figure. A unit taking step 4 should re-measure it over 306 before quoting it.

**And what it is not.** It is **not** where the missing 1.2 dB is. Forty-nine of 51
trials did have a candidate near the signal and were still not decoded; the ceiling
distribution in `docs/unit246-osd.md` §1 is where that sits. Two trials cannot
account for a decibel.

**No `Ft8Sharp` change is implied and none is permitted this phase.** The sync search
is the port's and the port is the instrument.

### Re-measured by unit 248 over 306 trials, as this entry asked

**Not closed, because the number did not go away — but it moved, and the reason it
moves is the placement rather than the rung.** Same measurement, six whole blocks at
-21 dB, at both the placement every figure in this phase was taken at and the centre of
one coarse grid cell:

```
placement      trials   none   >60 of 174   >=87 (chance)   median   worst
ON GRID           306      0      7 ( 2.3%)        0 ( 0.0%)       31      81
CELL CENTRE       306      0     57 (18.6%)        0 ( 0.0%)       47      84
```

**On the grid it is 2.3 per cent, not the four this entry estimated from two trials**,
and the median of 31 is exactly unit 222's and unit 246's figure, so the harness is
sound. **Off the grid it is 18.6 per cent — eight times as many.** No trial at either
placement returned no candidate at all, and none reached the chance distance of 87.

**And step 4 did not recover them, as this entry supposed it might.** Unit 248 built
the baseband re-sync and measured it: **refining a candidate the search never returned
cannot help**, and these trials are exactly that case. What step 4 did recover is the
much larger population where a candidate *was* returned but at the wrong corner of the
cell — `docs/unit248-baseband-resync.md` §4.2, where the -19 dB rate at the cell centre
goes from 6 of 306 to 277 of 306.

**So this entry now belongs to the candidate search rather than to candidate
refinement**, and `Ft8SyncSearch` is the port's and is untouchable this phase. It is
left open, owner unchanged, with the figure corrected and the wrong owner-step named.

---
id: HM-OPEN-073
status: open
owner: tim
raised: 2026-09-04
severity: slows
blocks: nothing — PHASE_PLAN.md marks it deferred and no step waits on it
refs: PHASE_PLAN.md step 0, docs/ft8-capture-fixture-format.md, tools/Ft8FixtureMaker/README.md, SHACK_FACTS.md FACT-004, unit 244
---

**One real capture fixture, generated by Tim at the shack. Recorded here by name
under the plan's ruling that recorded is not dropped.**

`PHASE_PLAN.md` step 0 lists seven exits and marks this one **deferred**: *one real
fixture exists, generated by Tim at the shack, committed* — with the note that *the
format, the reader and the generator are must-pass; the fixture itself arrives when
Tim runs it and no step waits on it.* **This entry is that record. It is not a
request and it does not gate anything.**

**What is ready for it, as of unit 244.** The format is written down and committed
(`docs/ft8-capture-fixture-format.md`). The reader refuses, loudly and with a test
each, on an absent capture, a hash mismatch, a malformed row and a request to score
against something that is not a real WSJT-X run. The harness scores a fixture
through the `Available()` seat. The command exists:

```
dotnet run --project tools/Ft8FixtureMaker -- <capture.wav>
```

**What is unexercised until this entry closes**, and it is the reason the entry is
worth carrying rather than assuming: **nothing on the development machine has ever
started WSJT-X.** The hashing, the parsing, the writing and both loud refusals are
unit-tested here; the invocation and the real rows coming back are not, and cannot
be. If the parser refuses a line WSJT-X actually prints, the refusal carries that
line verbatim and the parser is corrected against it — see
`tools/Ft8FixtureMaker/README.md`, *If the first run refuses*.

**Zero fixtures on this machine is FACT-004's expected state and is not a defect.**
`tests/fixtures/ft8/captured/` being empty is a clean pass and is watched as one.

---
id: HM-OPEN-072
status: open
owner: claude
raised: 2026-09-04
severity: slows
blocks: nothing — PHASE_PLAN.md step 3 marks it deferred
refs: PHASE_PLAN.md step 3, HM-OPEN-073, unit 244
---

**Step 3's criterion *decodes per slot within 10 per cent of WSJT-X's across twenty
slots* is deferred, and this is the record of it by name.**

It cannot be measured on the development machine at all: it is a comparison against
real air, twenty slots of it, and the only instrument that can produce the other
side of the comparison is WSJT-X on the shack machine. **It waits on `HM-OPEN-073`
and on nothing else** — the moment twenty captures and their fixtures are committed,
`Ft8LadderHarness.ScoreFixture` produces the figure with no further work.

**It does not gate step 3.** The plan's own wording is that fixtures improve the
step and do not gate it; subtraction can be built and shown on the ladder, which
knows what it transmitted.

**One thing to state before anyone measures it**, because the two are easy to
merge and the report must not: on a real capture the harness's third count —
*returned wrong* — is **weaker evidence than the ladder's**. The ladder knows what
it transmitted, so a message it did not send is an error. A fixture is *another
decoder's* list, so a message WSJT-X missed and Hamlet found is a decode this phase
is actively trying to produce. `Ft8LadderHarness.FixtureReport` prints that
qualification on every report and it is not to be dropped when the number is quoted.

---
id: HM-OPEN-071
status: open
owner: claude
raised: 2026-09-04
severity: slows
blocks: nothing — PHASE_PLAN.md step 5 marks it deferred
refs: PHASE_PLAN.md step 5, docs/unit244-trace.md §1, HM-OPEN-073, unit 244
---

**Step 5's criterion *SNR agreement with WSJT-X within 2 dB on real captures* is
deferred, and this is the record of it by name.**

**And there is a harder fact under it, measured by unit 244's trace: Hamlet has no
per-message SNR at all today.** `docs/unit244-trace.md` §1 walks it field by field.
`Ft8SlotMessage` carries `Text`, `FrequencyHz(geometry)` and
`TimeSeconds(geometry)` and nothing else; the nearest thing to a ratio anywhere in
the decode path is `Ft8Candidate.Score`, which the type's own remarks describe as
*small integers over tens of thousands of hypotheses* — a sync correlation, on no
calibrated scale and in no unit. The only decibel figure this tree produces about
FT8 audio is `SignalToNoise.DecibelsFor`, and it is a property of **a slot the test
synthesised**, computed from the signal power and the noise power the test itself
mixed in. It is not measured from a received signal and it is not per message.

**So this criterion has two halves and they are in order.** Step 5 must first
*produce* an SNR per message, which is its own work and is what the step is for;
only then can agreement with WSJT-X be measured, which additionally waits on
`HM-OPEN-073`.

**The fixture format already carries the column.** `docs/ft8-capture-fixture-format.md`
records `snrDb` per row and the reader parses it, so every fixture Tim generates
from now on holds the figure to compare against — and on the day Hamlet has one of
its own, the comparison needs no new captures. **Nothing compares that column
today**, and `Ft8LadderHarness.Compare` matches on message text alone, which the
code and the format document both state.

---
id: HM-OPEN-070
status: open
owner: unassigned
raised: 2026-09-03
severity: slows
refs: src/Hamlet.RadioEngine/Cw/KeyingEnvelope.cs, tests/Hamlet.RadioEngine.Tests/Audio/TheReadPathDoesNotAllocateTests.cs
---

The keying meter allocates 8.17 MB per reading, once a second, and none of it
is the audio it reads.

Found while proving work instruction 239 task 3, which set out to stop the
repeating readers of `AudioTap` allocating. That worked: the meter's read is now
exactly zero bytes, measured as the difference between analysing audio handed in
and reading the same audio from the tap. But the same measurement showed the
meter's own arithmetic allocating **8,170,296 bytes a reading** — seven times the
1.15 MB window it was reading, and the window was the thing unit 239 was worried
about.

`KeyingEnvelope.Best` sweeps every candidate pitch from `LowestToneHz` to
`HighestToneHz` and builds a fresh envelope for each: a `List<double>` per
candidate, plus `OrderBy(...).ToArray()`, plus a runs list and an elements list.
Roughly twenty-five candidates a reading, and none of it survives the call.

**Why it is not simply repaired on the way past** (§12.6). The envelope work is
arithmetic on the audio rather than a copy of it, task 3 asked about the read
path, and a session that fixes what it walked past produces a diff nobody can
review. It is also not obviously the same hazard: at about 48 KB a list these are
generation 0 allocations rather than large object heap ones, so they are
collected cheaply and often instead of rarely and expensively.

**Why it is still worth an entry.** 8 MB a second of generation 0 churn beside a
live audio callback is not free, every collection suspends every thread, and this
is now the largest allocator on the timer path by a wide margin. The buffers are
all fixed-length per reading and could be owned exactly as `ReusableWindow` owns
the window.

**What would settle it**: measure the meter's contribution to callback overruns
on the shack machine with the counters task 4 adds, and act on the number rather
than on the size of the allocation.

---
id: HM-OPEN-068
status: open
owner: tim
raised: 2026-09-02
severity: cosmetic
blocks: nothing — the Digital tab works with the column as it stands
refs: work instruction 037 task 6, unit 224, src/Ft8Sharp/porting-notes.md "The first consumer"
---

**The Digital tab's decoded table has an `snr` column and this decoder does not
produce a signal-to-noise ratio.** The column set — `utc / snr / dt / hz /
message` — was committed in work instruction 037 on the stated assumption that
all five are what the decoder produces. **Three of them are.**

**What the library actually returns** is `Ft8Candidate.Score`, the Costas sync
score: how far the expected tone stood above the average of the eight, over the
twenty-one sync symbols. It is a small integer, it is not decibels, it is not
calibrated against anything, and it is not the number WSJT-X prints in that
column.

**What unit 224 did, and why it is not the answer.** The cell carries an em dash.
That is honest — §0.0 forbids a plausible number that was not measured, and a
figure under a heading reading `snr` would be read as a measurement by every
reader of that screen — but a column of dashes is not a good answer, only a true
one.

**The three ways out, none of them taken:**

1. **Relabel the column `sync` and show the score.** Cheapest, honest, and shows
   something real. It changes what the screen says, which is why it was not done.
2. **Compute an SNR.** Signal power in the transmission's tone bins against noise
   power in the 2500 Hz reference bandwidth, which is how the figure is defined.
   Real work, and it belongs with step 6's calibration rather than with wiring.
   Note that upstream computes its own in `demo/decode_ft8.c` and not in `ft8/`,
   so porting it would inherit one application's estimate rather than a property
   of the mode.
3. **Leave the dash** until the operator has used the tab and says what he wants
   there.

**This is Tim's under §12.1** and is recorded rather than decided.

---
id: HM-OPEN-069
status: open
owner: claude
raised: 2026-09-02
severity: annoying
blocks: nothing — unit 230 measured the boundary and docs/full-suite-run.md reads
  the whole project around it in four commands. It blocked the owner's one
  full-suite run until 2026-09-03 and no longer does.
refs: PHASE_PLAN.md "what a unit runs", docs/test-baseline.md, docs/full-suite-run.md, unit 224, unit 230
---

**Unit 230 ran the census this entry asks for and the answer is not a class.** The
stall is confined to `Hamlet.App.Tests.Views` — 62 tests in 16 classes — and it
depends on **how many of them share one test host**, not on which. Ten runs, every
count from the TRX `ResultSummary.Counters` element:

| Filter | Recorded | Outcome |
|---|---|---|
| whole project | 251 / 557 | stalled |
| whole project, again | 170 / 557 | stalled |
| this phase's four classes excluded | 49 / 553 | stalled |
| `Views` only | 41 / 62 | stalled |
| `Views` classes 1–8 | 25 / 25 | **returned, exit 0, 4.4 s** |
| `Views` classes 9–16 | 34 / 37 | stalled |
| `Views` classes 9–12 | 20 / 20 | **returned, exit 0, 4.6 s** |
| `Views` classes 13–16 | 17 / 17 | **returned, exit 0, 2.7 s** |
| one `Views` class | 5 / 5 | **returned, exit 0, 3.2 s** |
| everything except `Views` | 495 / 495 | **returned, exit 0, 50 s** |

**Nothing failed in any of them.** 495 + 25 + 20 + 17 = 557, exactly the declared
count, so **`Hamlet.App.Tests` now has a complete run column for the first time:
557 of 557, all green, in four invocations.**

**Two things this settles that the entry above got wrong.** It is not *a run that
finishes and will not exit* — unit 228's reading — it **stops partway**, with
everything green behind it and no `All tests finished running`. And it is not one
class: six recorded runs named six different tests as in flight when the bound
fired, at 92, 251, 170, 49, 41 and 34 results deep. The tool's own words are that
the named test *may, or may not be the source of the crash*, and here it is not.

**It is inherited, not the FT8 phase's.** It reproduces with all four classes this
phase added excluded by filter, and it reproduces with the `Views` namespace
running entirely on its own after six seconds of work.

**The mechanism, named from reading and not proven.** `TestParallelism.cs` already
records it: *an Avalonia headless test runs on one process-wide dispatcher*, which
is why the assembly is serialized. Every one of the six named in-flight tests
carries `[AvaloniaFact]`. Each stalled run put **exactly the inactivity bound** —
3 m 00 s, or 2 m 00 s where that was the bound — between its last recorded result
and the abort, so nothing was slow; the dispatcher stopped. The nearest production
object a reading can name is `MainWindowViewModel`, whose constructor starts a
250 ms `DispatcherTimer` and a clock timer and fires an un-awaited SNTP query with
`ConfigureAwait(true)`, and which **cannot be shut down: it is not `IDisposable`
and has no `Shutdown`**, while 38 sites in this test project construct one.
**Named as the first place to look and not as a finding.** Unit 230 deliberately
did not change it — moving the application's timer lifetime the night before the
owner measures the decoder at the radio is the wrong trade.

**What is still open.** Which object holds the dispatcher, and therefore an actual
fix. What is closed is the operational problem: the project can be read.

---

### The original entry, kept as raised

**A `dotnet test` run over `Hamlet.App.Tests` filtered by
`FullyQualifiedName~Views` hung and never returned.** It produced no output at
all in twenty-five minutes, and it kept a `testhost` process alive holding a
write lock on `tests/Hamlet.App.Tests/bin/Debug/net8.0/Hamlet.App.dll`, which
then failed the next build with `MSB3027`.

**It is not this unit's change.** The same binaries, in the same state, ran
`TheTabsAndTheWorkspacesTests` (5 tests, 1.9 s) and
`EveryResourceKeyResolvesTests` (2 tests, 1.0 s) green while the hung run was
still going, and every named test in the run's own filter passes when named
individually. Something else under `~Views` does not terminate.

**Why it matters beyond the twenty-five minutes.** `PHASE_PLAN.md` records four
units eaten by this suite and rules that a unit runs the smallest set that
answers its question. This is the mechanism behind that ruling, caught in the
act, and it has a second cost nobody had recorded: **a hung run blocks the next
build**, so the damage outlives the run.

**What would settle it.** Run `Hamlet.App.Tests.Views` class by class with a TRX
logger until one does not return, and name it here. Nobody has done that, and
this entry does not claim to know which test it is.

**The workaround, recorded because it worked.** `-p:OutputPath=bin/unit224/`
builds the test assembly somewhere the dead process is not holding, and the run
proceeds normally.

**Unit 225: the hang did not recur and the workaround held.** Every run of this
unit used `-p:OutputPath=bin/unit225/`, no run was made with the `~Views` filter,
and no build was blocked. Eight runs across both Hamlet test projects and
`Ft8Sharp`, all by named class, and the longest of them returned in three
seconds. **That is not evidence the hang is gone** — it is evidence that naming
classes avoids it, which is what the plan's ruling already says. The class that
does not terminate is still unidentified and nobody has run the census this entry
asks for.

**One thing unit 225 can add, because it went looking.** The `~Views` filter
matches, among others, `ViewTestsActThroughControlsTests` and
`EveryResourceKeyResolvesTests`, both of which construct Avalonia controls. A run
that constructs a window and never gets a dispatcher to pump it would look
exactly like this. **Named as the first place to look and not as a finding** — it
was not tested, deliberately, because testing it means making the hanging run
again.

**Unit 226: the hang did not recur and the workaround held again.** Every run of
this unit used `-p:OutputPath=bin/unit226/`, no run was made with the `~Views`
filter, and no build was blocked. Twelve runs across all three test projects,
the longest of them the `Ft8Sharp` suite at 4 m 59 s and every other one under a
minute. **Still not evidence the hang is gone** — the class that does not
terminate remains unidentified and this unit did not run the census either, for
the same reason unit 225 gave. What unit 226 adds is that the workaround now has
three units of evidence behind it and that the sheet handed to the owner names
the filter he must not use.

---
id: HM-OPEN-067
status: open
owner: claude
raised: 2026-09-02
severity: blocks
blocks: step 6 criterion 2 — decode rate at -21 dB comparable to the published figure
refs: PHASE_PLAN.md step 6, unit 221, src/Ft8Sharp/porting-notes.md "Step 6's sensitivity curve"
---

**Step 6's criterion 2 is NOT MET and this entry is the record of it by name,
under the plan's ruling that recorded is not dropped.** Unit 221 measured the
curve, and criteria 1 and 3 are met; this is the one that is not.

**The number.** At a delivered **-21.001 dB**: **13 of 306, 4.2 per cent, 95 per
cent Wilson interval 2.5 to 7.1.** Against the verdict band fixed in writing and
committed before the run — 40 per cent or better MET, under 25 per cent NOT MET
— it is **NOT MET**. It reproduces unit 218's diagnostic of 2 of 52 on six times
the trials.

## Unit 243 reproduced it from a cold start, and not one decode moved

**Added by unit 244, because this entry carried unit 221's figure and nothing
said whether it still held.** It does. `Ft8Step6CurveTests`, fresh process,
`dotnet test`, **4 m 23 s**, 3519 slot decodes, passed —
`docs/unit243-baseline.md` has the whole printed curve.

| rung | delivered | trials | decoded | rate | 95 % Wilson | **wrong** | units 221–223 |
|---|---|---|---|---|---|---|---|
| −19 dB | −19.001 | 306 | 248 | 81.0 % | 76.3 – 85.0 | **0** | 248 / 306 ✔ |
| −20 dB | −20.000 | 306 | 73 | 23.9 % | 19.4 – 28.9 | **0** | 73 / 306 ✔ |
| **−21 dB** | **−21.001** | **306** | **13** | **4.2 %** | **2.5 – 7.1** | **0** | **13 / 306 ✔** |

**Not one decode different on any of the three rungs.** So the figure above is the
figure this machine produces today, the 1.5 dB shortfall stands unchanged, and the
plan's offset clause — *record both figures, adopt the new one, move every target
by the same offset* — **is not needed and no target moves.**

**Wrong decodes: 0 of 3519 trials, at every rung of the whole ladder.** That is
the number §0.0 says this phase may not trade against rate, and it is the baseline
step 2 will be judged against — OSD is exactly the machinery that can start
returning messages nobody sent, so its control number is measured rather than
assumed.

**The axis is where it was**: worst requested-versus-delivered error 0.0503 dB,
mean absolute 0.0006 dB, and `Unit222AxisTests`' independent periodogram still
agrees to 0.0098 dB mean.

**What it would have shown if met.** That this port hears as weakly as the
protocol allows, and therefore that a quiet band showing nothing on Hamlet's
screen is a quiet band rather than a deaf receiver. That is the whole reason step
6 exists: `PHASE_PLAN.md` says *a port that decodes at -15 dB and calls itself
finished is broken*.

**How far short, which is a smaller number than anyone expected.** The 50 per
cent crossing, interpolated between 81.0 per cent at -19.0 dB and 23.9 at -20.0,
is near **-19.5 dB**. **About 1.5 dB short**, not the two to three unit 218's
two-decibel ladder suggested. A decoder losing a decibel and a half is losing
something small and specific.

**Where the loss is, so this entry carries an address rather than a rate.** All
526 failing trials at -20 and -21 were bucketed. **The search is not the stage:**
7 of 526 — 1.3 per cent — found nothing at the true alignment, and in the other
98.7 per cent the transmission was found and the ratios extracted there were too
damaged for the code to close. At -20 dB the trials that returned agree with the
true codeword at **mean 157.0 of 174** and the trials found-and-failed at **mean
147.3**. **Ten bits out of 174.**

**What it would take.** In the order the evidence points:

1. **Soft-symbol extraction and scaling, against the pin.** The census says the
   loss is here and nowhere else. A fidelity re-read of `Ft8SoftSymbols` against
   upstream's own extraction and normalisation — not a tuned constant, and unit
   216 refused tuning in writing.
2. **The belief propagation's own arithmetic and its iteration bound**, read
   against the pin for fidelity rather than raised to buy decodes.
3. **`HM-OPEN-065`, the reference decoder.** Cited, not re-raised. It is the only
   instrument on the table that could say whether upstream's own decoder hears
   what this one cannot at the same ratio on the same samples, which would turn
   *this port is 1.5 dB short* into *this port is 1.5 dB short of upstream* or
   *upstream is short too and the figure is quoted differently*. It is still
   owner-class: a compiler run.

**What this entry is not.** It is not a request for a ruling and not a request to
move the band. The band was the arbiter's, fixed before the run, and the raw
rate and its trial count are published beside it so the owner can apply his own
reading of *comparable* and overrule it.

## Unit 222 — the shortfall taken apart, and it is not in any one stage

**Updated in place rather than duplicated.** The entry stays open, stays severity
*blocks*, and still blocks step 6 criterion 2 by name. What has changed is that it
now carries a budget rather than an address.

**The rate has not moved and was re-measured rather than inherited:** the -21 dB
rung alone, on the same population, seeds, frequency and offset, reads **13 of 306,
4.2 per cent, at a delivered -21.001 dB, 0 wrong** — a third process producing unit
221's figure exactly.

**The axis the verdict is quoted on was checked against a second instrument that
shares no line of code with the first**, and it holds: over 20 trials at -21 dB and
10 at -10, the two readings differ by a **mean of 0.0098 dB and a largest of
0.0398**, against a bound of 0.2 fixed before the run. The one-sided noise density
in force predicts the measured 2500 Hz band power to **-0.047 dB**; a two-sided one
would be 2.963 dB out and the sampled bandwidth taken for the reference one 3.828
dB out. **The 1.5 dB belongs to the receiver.**

**The budget, at -21 dB, 306 trials per row, one oracle-perfect stage each:**

```
  A. as-is                    13 of 306   4.2 %   (2.5 - 7.1)
  B. oracle alignment         14 of 306   4.6 %   +0.3 points
  C. unquantised magnitudes   13 of 306   4.2 %    0.0 points
  D. ratios from the physics  11 of 306   3.6 %   -0.7 points
  E. 100 iterations, not 25   15 of 306   4.9 %   +0.7 points
```

**Every row lies inside the as-is row's own 95 per cent interval. The confirmation
column at -20 dB is flat in the same way** — 73, 74, 74, 79, 79 of 306 against an
interval of 19.4 to 28.9 — **so there is no fixed loss and no cliff.** The largest
single effect anywhere is six decodes in 306, which the ladder values at about
0.03 dB against a shortfall of 1.5.

**The three routes this entry listed have all been taken, and the ranking is now
resolved:**

1. **Soft-symbol extraction and scaling — DISCHARGED as the stage.** Rows C and D
   substitute the store and the ratio rule and buy nothing. Read at the same oracle
   alignment, the three rules agree with the transmitted codeword at **143.1, 143.1
   and 143.5 of 174**: no rule closes the ten bits, and the best buys 0.4 of one.
   At -21 dB the hard decisions carry about **31 errors** against a code whose
   recovery unit 215 measured reaching **zero at 17**. The information is not in the
   ratios.
2. **The belief propagation and its bound — AUDITED AND FAITHFUL.** Fourteen terms
   of `bp_decode` read against `LdpcDecoder.Decode`; **thirteen SAME**, one
   DIFFERING and it is divergence 21, recorded, deliberate, and unable to cost a
   decode. **This port is faithful here and the loss is upstream's.**
3. **`HM-OPEN-065`, the reference decoder — RISES TO FIRST AND IS THE ONLY ROUTE
   LEFT.** Cited, not re-raised, and still owner-class because it is a compiler run.
   Everything else on the list has been discharged by measurement, and the one
   question nobody on this machine can answer is whether `ft8_lib` itself decodes
   these same samples at -21 dB. **That is the question this entry now turns on.**

**What follows, and it is named for the owner rather than resolved here.** Every
stage the budget could reach is faithful to the pin, so **criterion 2 may not be
reachable without a deliberate divergence from `ft8_lib`** — the byte-quantised
waterfall, the 25-iteration bound, and upstream's lowest-order `fast_tanh` with
three better approximations commented out beside it are the three places such a
divergence would live. **Whether this library may hear better than the code it was
ported from is the owner's ruling and no unit has taken it.** Nothing was tuned and
no divergence was added; the count stands at twenty-five.

## Unit 223 — the last unit-reachable route is closed by measurement

**Updated in place rather than duplicated.** The entry stays open, stays severity
*blocks*, and still blocks step 6 criterion 2 by name. What has changed is that
**route 2 is now finished** and the entry's central claim is a measurement rather
than an inference.

**The rate has not moved and was re-measured rather than inherited:** the -21 dB
rung alone, on the same population, seeds, frequency and offset, reads **13 of 306,
4.2 per cent, at a delivered -21.001 dB, 0 wrong** — a **fourth** process producing
unit 221's figure exactly.

**Route 2 — the belief propagation and its bound — is now COMPLETE.** Unit 222
audited `bp_decode` term by term and found the port faithful; what it could not do
was price the arithmetic *inside* that loop, because **every row of its budget
shared upstream's `fast_tanh` and `fast_atanh`** and a stage every row shares is a
stage no row can isolate. Unit 223 replaced them with the real functions, in the
test project, and asked the same 306 questions:

```
  A.  as-is                             13 of 306   4.2 %   (2.5 - 7.1)
  A'. as-is, TRANSCRIBED (control)      13 of 306   4.2 %    0.0 points
  F.  exact tanh/atanh, 25 iterations   15 of 306   4.9 %   +0.7 points
  G.  exact tanh/atanh, 100 iterations  17 of 306   5.6 %   +1.3 points
  H.  an INDEPENDENT soft decoder       17 of 306   5.6 %   +1.3 points
```

**All three substituted rows lie inside the as-is row's own 95 per cent interval**,
which is the reading fixed in writing before the run. The approximation is
nevertheless materially in play — `fast_atanh` caps every check-to-variable message
at **4.567** against exact arithmetic's 37.43, and **5.58 per cent** of `fast_tanh`
calls land on its ±4.97 clamp — so **it costs something, and what it costs is two
decodes in 306.**

**And the claim this entry has rested on since unit 222 is now measured rather than
inferred.** That unit concluded *the information is not in the ratios* by comparing
about 31 soft-decoded errors against a correcting power of 17 measured over **hard
bit flips**, which carry no reliability information — not the same kind of thing,
and a soft decoder is not bound by its hard-decision limit. Unit 223 measured it
directly. Over the **292** trials the library failed and the **288** the
independent decoder failed, at the oracle alignment, scoring each word by
`sum of ratio times (2*bit - 1)`:

**the true codeword scores higher than the word the decoder settled on in 0.0 per
cent of them — zero of 292 and zero of 288.** Mean gap **-86.7** and **-86.4**, and
the least negative gap anywhere is -7.2.

**THE RATIOS THEMSELVES PREFER THE WRONG ANSWER.** No decoder searching them for
the most likely codeword can recover the message, however patient or however exact.
That is a fact about the ratios and not about any decoder, and it means
**criterion 2 is not reachable by any change to the correction stage.**

**The routes, re-ranked a second time:**

1. **Soft-symbol extraction and scaling — DISCHARGED as the stage** by unit 222,
   and unit 223 adds that its **normalisation is a faithful port too** — ten of
   twelve terms identical to `ftx_normalize_logl`, the two differences being
   divergence 23 and a return type — and that upstream's target of 24 sits on a
   **broad plateau**, with the best of twelve swept values worth one decode and
   inside the 24 row's own interval.
2. **The belief propagation and its bound — COMPLETE.** Audited faithful by unit
   222, priced by unit 223 at two decodes in 306, and shown by an independent
   decoder over the identical ratios to be **not where the recovery is being lost**.
   **Nothing further a unit can do lives on this route.**
3. **`HM-OPEN-065`, the reference decoder — STILL FIRST AND STILL THE ONLY ROUTE
   LEFT.** Cited, not re-raised, still owner-class because it is a compiler run.

**What follows, and it is named for the owner rather than resolved here.** Two
routes remain and **both are the owner's**: the reference decoder under
`HM-OPEN-065`, and the ruling on whether this library may deliberately hear better
than the code it was ported from. **This unit has taken neither.** It adds a
**fourth** number to that ruling — exact `tanh` and `atanh`, worth +2 decodes in
306, beside unit 222's byte-quantised waterfall, 25-iteration bound and
lowest-order `fast_tanh`. **This is the first night a substituted row plainly
decoded better and nothing was moved.** No divergence was added; the count stands
at twenty-five.

## Unit 227 — the last unit-reachable route is now closed by measurement

**Updated in place rather than duplicated.** The entry stays open, stays severity
*blocks*, and still blocks step 6 criterion 2 by name. **What has changed is that
the shortfall now has a source, and it is not this port.**

**The measurement.** Upstream's own `decode_ft8.exe` — built from the pin by the
owner's `tools\build-ft8-oracle.bat` — read the *identical* slots. Each slot was
written once as a 12 kHz sixteen-bit mono WAV and both decoders read that same
file, so quantisation is common to both and this port's own number was re-taken
through the file rather than carried over from a float array.

```
  rung     ours              upstream          both  ours only  upstream only  neither
  -21 dB    14/306  4.6 %     14/306  4.6 %      14      0            0          292
  -20 dB    71/306 23.2 %     71/306 23.2 %      71      0            0          235
  -19 dB   248/306 81.0 %    248/306 81.0 %     248      0            0           58
```

**WRONG is 0 on both sides of all three rungs.** Delivered ratios -21.001,
-20.000 and -19.001 dB.

**The off-diagonal is empty on every rung, which is stronger than the reading the
instruction required.** World A was defined as *upstream's rate lies inside the 95
per cent Wilson interval of ours*. What was measured is not two rates that happen
to agree but **the same 918 slots decided identically, message for message, by
Karlis Goba's program and by this port.** There is no address for a defect because
there is no diagonal to list.

**So the decibel gap is not small — it is absent.** The two upper rungs exist to
turn a rate gap into a decibel gap, which is the number a ruling would actually be
about, and there is no offset between the two receivers to measure at all.

**The routes, re-ranked a third and final time:**

1. **Soft-symbol extraction and scaling — DISCHARGED as the stage** by unit 222,
   confirmed faithful by unit 223. Unchanged.
2. **The belief propagation and its bound — COMPLETE.** Unchanged.
3. **`HM-OPEN-065`, the reference decoder — TAKEN, AND IT IS NOW DISCHARGED.**
   It was raised to first by unit 219 and called *the only route left* by units
   222 and 223. Unit 227 ran it. **It is no longer a route because it has been
   travelled**, and what it found is that upstream is exactly as deaf here.

**THE LAST UNIT-REACHABLE ROUTE ON THIS CRITERION IS NOW CLOSED BY MEASUREMENT.**
Every stage inside this receiver was opened, substituted and priced by units 221
to 223 without moving the rate, and the one instrument outside it now says the
rate is what the code this library was ported from produces on the same audio.
**No change a unit may make can raise criterion 2**, because raising it means
decoding better than the pin, and that is not a port.

**ONE RULING REMAINS AND IT IS THE OWNER'S, NAMED HERE AND NOT ANSWERED:**
**may this library deliberately diverge from the pin in order to hear better than
it?** The plan's ruling that *inheriting Goba's bugs is accepted* is what licensed
this measurement and is equally what forbids acting on it — a row that decodes
better is evidence, never an adoption. Unit 223 already priced four such rows and
moved none. **This unit adds no fifth number and takes nothing.** It reports that
the question is now the only thing standing between step 6's criterion 2 and a
verdict.

**What this entry is still not.** It is not a request to move the verdict band.
The band was the arbiter's, fixed before unit 221's first trial, and it is
untouched. **This unit does not declare step 6 met, closed or unachievable.**

---
id: HM-OPEN-066
status: open
owner: claude
raised: 2026-09-02
severity: slows
blocks: nothing — step 5 closed on 2026-09-02; the raw count is a regression witness and is no longer a gate
refs: PHASE_PLAN.md step 5 criterion 3 as amended 2026-09-02, units 216, 217, 218, 219, 220
---

**`blocks:` changed by unit 220 and the reason is stated rather than left to be
inferred.** This entry was raised against criterion 3's *old* wording, which
asked that the reference WAVs decode **matching upstream's expected decode
lists**. The owner replaced that wording on 2026-09-02 with **no decode that is
present and recoverable is lost**, and unit 220 re-measured the new one and got
**zero**. So the criterion this entry names is met and the entry no longer
blocks a step. **It is not closed**, because the number it is about — 760 of
1298 — has not moved and is still worth understanding; it is now a **regression
witness** rather than a gate, and route 1 below is still the thing that would
answer it.

**Step 5's criterion 3 is partial and its residue has been carried in three
reports without living in any file.** Recorded here by name under the plan's
ruling that **recorded is not dropped**, with an id so the next unit inherits a
number rather than a paragraph.

**What the number is.** `ft8_lib`'s sixty reference recordings carry **1298
expected decode lines**. This library returns **760** of them, **58.6 per cent**,
with **538 missed** and **23 returned that are on no list**. Unit 216 measured
it, unit 217 reproduced it column for column, and unit 218 reproduced it a third
time and then a fourth through the SNR join. **The count has not moved in three
units and no measurement taken so far offers a way to move it.**

**What the buckets are.** Unit 217 gave every one of the 538 a name and they sum
exactly: **69** never had a candidate, **380** were transmissions the code could
not recover, **82** were recovered and validated and then refused by this
library's own message layer because the callsign was an unresolved hash, and
**7** are repeats inside upstream's own lists. Separately, **141 of the 1298
lines print `<...>` because the list's own writer lost the callsign**, so no
receiver can ever match them and the representable ceiling is **1157**, making
760 also **65.7 per cent** of what is reachable. **Both readings are given and
neither stands alone.**

**What unit 218's ladder measured.** Against calibrated noise, on signals this
library synthesizes itself, the whole path returns **every message down to
-18.0 dB** and stops between **-18.0 and -21.0** — 100 per cent at -10, -12,
-14, -16 and -18; **25.0 per cent at -20.0**; **3.8 per cent at -21.0**; and
**0.0 at -22 and below**, with **0 wrong messages in 520 trials** and **0
messages out of 18 slots of pure noise**. The 50 per cent crossing sits near
**-19 dB**. Off-grid timing, off-bin frequency and twenty transmissions sharing
the slot each cost **well under one rung**.

**Which of the three named outcomes applied, and it is not a clean one.** The
arbiter fixed three readings before the run. **Outcome 2 — the receiver is deaf
and the port has a defect — is ruled out**: a decoder returning everything at
-18 dB is not deaf. **Outcome 3's three tested impairments are ruled out** at
about a decibel each. **Outcome 1 is supported by one measurement and
contradicted by another**, and that is the state of the question:

- *supporting it* — unit 217's on-air miss mean of **122.8 of 174** hard
  decisions reads **about -23.7 dB** on unit 218's own measured agreement curve,
  three to five decibels below where this path stops answering;
- *contradicting it* — the decode rate against the lists' **own SNR column is
  nearly flat**, 85.7 per cent in the +18 dB bin to 53.5 per cent in the -24 dB
  bin over the 1157 representable lines, and **78 matchable expected lines at
  0 dB or better were missed, two of them at +19 dB**, with **169** at -5 dB or
  better.

## Unit 219 — the 78 taken one at a time, and route 1 is discharged

**The ambiguity recorded above is settled.** Unit 219 swept the alignment
neighbourhood of every one of the 78 against its re-encoded true codeword —
**600 points per line, 46 800 in all, over block offsets −10 to 19, both time
sub-offsets, two bins either side and both frequency sub-offsets** — and sorted
each into one of three outcomes fixed before the run.

**The split, and it is the number this entry now turns on:**

> **Of the 78 strong-SNR misses, 5 are present and recoverable, 35 are present
> and not recoverable, and 38 are not present at all as far as this receiver can
> see. Of the further 91 matchable misses between −5 and 0 dB, 0, 33 and 58.**

**And the reading that decides what the 5 mean: every one of them is a repeated
expected line.** The untold path returned that text for that file and
de-duplicated it by **upstream's own payload rule**, which unit 216 proved this
library keeps; the search kept the decoding point at ranks 1, 1, 4, 6 and 61.
They are the five of unit 217's seven H4 rows that sit at 0 dB or better.
**Outcome-A lines that are not a repeated expected line: zero, in both
populations.** **Not one of the 169 is a transmission this library could have
recovered and threw away.**

**The instrument was proved before it was trusted.** 12 of 12 expected lines the
untold path already matched found a decoding alignment, mean best agreement
**170.2 of 174**, every one at bin offset zero from the list's own frequency; 10
quiet neighbourhoods at frequencies the list places nothing within 30 Hz of
returned **0 messages and 0 recovered codewords** over the same 600 points; and
12 of 12 agreement figures **equalled** `Ft8MissAccountingTests`' own,
independently written, at the nearest kept candidate. The quiet control also
gave the night the null it needed: **best-of-600 agreement on empty air runs 106
to 115**, against unit 218's one-point chance figure of 84.8. The B bound of
**130** was fixed before the run and fell in a gap — **highest C 129, lowest B
132**.

**The sharpest single fact for the bar.** The two **+19 dB** lines at **2046 Hz**
are **outcome C at best agreement 120** — inside the quiet-air null's reach —
while the search **scores 27 to 29 there and keeps the point at ranks 5 and 6**.
**Something is transmitting at 2046 Hz and it is not the message the list
names.** That is the reading unit 218 could not choose between, and it is chosen.

**The search is not the stage.** Of the 40 outcome-A and outcome-B lines, **none
scores below `DefaultMinimumScore` of 10** — mean best score 23.4, lowest 13 —
and **the search kept between three and twelve points in every one of the 40
neighbourhoods**. `DefaultMessageLimit` of 50 is not in reach either: **no
recording returned more than 20 messages**. The saturated limit is
`DefaultCandidateLimit`, at **140 in 52 of the 60 recordings**, and unit 216
already swept it to 1120 for nothing.

**`191111_110115.wav` is accounted for.** It **carries exactly one expected
line**, so a whole file returning nothing is one missed message. 24 candidates,
best sync score **24** against a mean of 34.9 across the other 59, 0 reaching
parity — and its one line, `GJ0KYZ RK9AX MO05` at 1234 Hz and +6 dB, is
**outcome B at agreement 148 of 174 at rank 1**.

**What is now believed and what is still not.** The residue at the strong end is
**a mixture of the benchmark's reach and this code's correcting power, and not a
defect with an address in this port.** What this does **not** establish is that
the list is wrong: an outcome-C line could in principle be one whose text this
library packs to different bits than were on the air, and unit 217 measured that
at **76 of 2263, 3.4 per cent**, on messages this library itself decoded. Over 78
lines that is of the order of three, not thirty-eight. **Nothing from the sweep
was added to any total** and criterion 3 stands where it stood.

**What it would take to close it, re-ranked in the light of unit 219.**

1. **`decode_ft8.exe`.** `HM-OPEN-065`, and it is now **first** rather than
   third. Unit 219 established that 96 of 169 strong misses are not present as
   far as *this* receiver can see. **The one remaining question is whether they
   are present as far as the pin can see** — if the pinned decoder does not
   return them either, the benchmark's own lists are beyond the code this library
   was ported from and criterion 3's residue has a name. Nothing else can answer
   that.
2. **The 82 placeholder messages.** Reserved to the owner under `CLAUDE.md`
   §12.1 and in front of him from unit 217. **Not this issue's to decide**, and
   it is the largest single block of matches still on the table.
3. **The 2 dB.** This path's 50 per cent crossing is near −19 dB against a
   published FT8 figure near −21. **Step 6's to make as a verdict.** Unit 219's
   68 outcome-B lines are exactly the population two rungs of sensitivity would
   act on, which raises this from fourth to third.
4. **The 78.** **Discharged by unit 219 and no longer a route.** It was ranked
   first because a strong signal found and not recovered would have been a defect
   with an address; the sweep looked at every one of them individually and found
   no such defect. Kept here so the next reader can see that the route was taken
   rather than dropped.

## Unit 220 — the measurement re-taken under the amended criterion, and the count held still

**Unit 220 re-took the whole of the above rather than inheriting it, and every
figure reproduced.** The control group ran first and could have stopped the
night on its own: 12 of 12 already-matched lines found a decoding alignment at
mean best agreement **170.2 of 174**, lowest 156, mean best score 24.6, **all
twelve at bin offset zero**; 10 quiet neighbourhoods over 600 points each
returned **0 messages and 0 recovered codewords**, with best-of-600 agreement on
empty air running **106 to 115**, mean 110.1; and 12 of 12 agreements **equalled**
`Ft8MissAccountingTests`' separately written reading. **Nothing had come undone.**

**The outcome split reproduced exactly**, over the same two populations: the 78
at 0 dB or better split **5 A, 35 B, 38 C** with all five A lines repeated
expected lines and **outcome-A lines that are not a repeated line: 0**; the 91
from −5.0 up to but not including 0.0 dB split **0 A, 33 B, 58 C**. 78 + 91 =
**169**. **3703 belief propagations over 101 400 alignment points**, and **0
lines met divergence 22's passband refusal.** The bound fell in a gap in the 78
— highest C 129, lowest B 132 — and **adjacent in the 91, at 129 and 130**,
which is printed rather than hidden.

**So criterion 3 as amended is met, with the count stated as a count and not a
proportion: recoverable-and-lost is ZERO, out of 169.**

**The raw count did not move and that is why it is worth reporting.** 760 of
1298, 58.6 per cent, against the representable ceiling of **1157** which is 65.7
per cent — **identical column for column to units 216, 217, 218 and 219**: 7803
candidates, 2733 parity, 2733 checksum, 2263 text, 783 unique, 538 missed, **23
extra, still the same 23**, 60 files measured and 0 skipped. **A fifth
reproduction is what makes this a witness rather than an anecdote**, and it is
the number a future regression would show up in.

**What is NOT wanted.** Tuning. Unit 216 was offered a candidate-limit sweep and
refused it; unit 217 measured two fixes and built neither; unit 218 licensed a
fix under four conditions and none was met; **unit 219 licensed one under the
same four and condition 2 failed outright** — the only change the evidence points
at is not de-duplicating, which is a divergence *from* the pin and would put the
same message on the screen twice. **A fidelity fix restoring what the pin does,
or nothing.**

---
id: HM-OPEN-065
status: closed
owner: tim
raised: 2026-09-01
closed: 2026-09-02
severity: slows
blocks: nothing — discharged by unit 227: upstream's own decoder read 51 of 51 signals this library synthesized, all with the exact transmitted text
refs: PHASE_PLAN.md step 3 criterion 3, PHASE_PLAN.md ruling of 2026-09-01, units 210, 211, 212, 213, 219, 220, 227
---

**Step 3's nice-to-pass criterion 3 is not met: *audio synthesis produces a
signal the reference decoder decodes.*** Recorded here by name because the
plan's ruling of 2026-09-01 requires every unmet nice-to-pass criterion to be,
and because **recorded is not dropped**. Until unit 213 this file held nothing
about FT8 at all and the debt had been unpaid for four units.

**What it would have shown.** That a signal `Ft8Sharp` synthesizes is
*decodable by upstream's own decoder* — a different and stronger statement than
the one that was taken instead, which is that the samples are *identical to
upstream's own encoder output*. Identity to an encoder proves the port
reproduces the encoder. Only a decoder reading the signal proves the signal is
a valid FT8 transmission in the sense that matters on the air.

**What it would take.** `decode_ft8.exe` built on this machine. The pinned clone
at `C:\Source\ft8_lib` carries `demo/decode_ft8.c` and the Makefile names it as
a target, but the binary is not built here and **a unit may not build it** — a
compiler run is owner-class under `ARBITER.md` §6 and the permission scope has
no rule for one. The owner's own `tools\build-ft8-oracle.bat` builds only the
generator. Units 210, 211 and 212 each confirmed the absence and each left it
with the owner; unit 213 records it here rather than raising it a fourth time.

**What was taken instead, and what neither shows.** Unit 212 compared this
library's samples against the WAV upstream's own generator writes, over 51
messages and 9 180 000 samples, and found a **maximum absolute difference of one
count**. Unit 212 also recovered the tone of every one of 4424 symbols back out
of its own samples by frequency measurement, and unit 213 recovered 4424 of 4424
again through an independent spectrogram. **Neither of those is the decoder
decoding it, and neither is claimed to be.** Nothing has demodulated this
waveform — not this library, and not anybody else.

**Step 5 will want it.** Step 5 turns a found signal into a message, and the
first thing worth knowing there is whether the two directions agree on a signal
the other one made.

## Unit 220 — step 5 closed with this recorded rather than met

**Step 5 closed on 2026-09-02 with all five of its must-pass criteria met, and
this entry is named in that closure rather than resolved by it.** The plan's
ruling of 2026-09-01 is what makes that legitimate: *a step is done when its
must-pass criteria are met, and an unmet nice-to-pass criterion does not hold it
open, provided it is recorded here by name.* This is the record. **It was not
dropped and it was not silently satisfied.**

**Step 5 did want it, and said so in its own terms.** Unit 219 established that
**96 of 169** matchable strong misses are *not present as far as this receiver
can see*, and unit 220 reproduced that. **The question nothing on this machine
can answer is whether they are present as far as the pin can see.** That is why
unit 219 raised this from third to first among HM-OPEN-066's routes, and why it
is still first now that step 5 has closed.

**Step 6 will want it too, and for a different reason.** Step 6 measures
sensitivity against the *published* threshold rather than against `ft8_lib`, so
it does not need the reference decoder to run. But if step 6's number falls
short, the first question will be whether this library's synthesized signal is
what it believes it is — and only `decode_ft8.exe` reading one of them answers
that. **It is still `tim`'s: a compiler run is owner-class under `ARBITER.md`
§6 and no unit may build it.**

## Unit 227 — ASKED, AND DISCHARGED. 51 of 51.

**The debt this file has carried since unit 210 is paid.** Upstream's own
`decode_ft8.exe` read fifty-one noiseless slots synthesized by `Ft8Sharp`, one
per message of step 6's scoreable population, written as 12 kHz sixteen-bit mono
WAVs. **All 51 came back, all 51 with the exact transmitted text, and 0 wrong.**

**This is the statement that was never available before.** Unit 212's nine
million samples agreeing with upstream's own generator to a maximum of one count
proved the waveform is *identical to what upstream's encoder makes*. It could not
prove that anything could demodulate it, and unit 212 said so in those words —
*nothing has demodulated this waveform, not this library, not upstream, not
anybody*. **Something has now, and it is not us.** Step 3's nice-to-pass criterion
3 reads *audio synthesis produces a signal the reference decoder decodes*, and the
reference decoder has decoded it.

**Why it could be asked tonight and not before.** The blocker was environmental
and it was never the arbiter's to clear: a compiler run is owner-class under
`ARBITER.md` §6. **The owner cleared it himself**, by modifying
`tools\build-ft8-oracle.bat` at 18:05 on 2026-09-02 to build `decode_ft8.exe`
alongside the generator — three POSIX shims dated *measured 2026-09-02*, the two
`kiss_fft` sources the decoder alone needs, and a comment quoting this issue and
`ARBITER.md` §6 by name. Unit 227 measured the result rather than inferring it:
`decode_ft8.exe`, 227 328 bytes, last written 2026-09-02 18:05:57, one second
after `gen_ft8.exe`. **The script itself was neither edited, committed nor
deleted, and unit 227 did not run a compiler.**

**The instrument was shown working before it was believed.** Upstream's generator
into upstream's decoder, twelve messages, **12 of 12 back and 0 wrong** — nothing
this project wrote anywhere in that path, so a shortfall there would have been the
harness rather than a finding.

**Discharged as an open issue, not as step 3 being reopened.** Step 3 closed on
its four must-pass criteria and this was always the nice-to-pass one; the plan's
ruling of 2026-09-01 is what kept it recorded, and *recorded is not dropped* has
now been honoured in the only way that counts. **The entry is left here as the
record of a debt paid rather than deleted.**

**And it paid a second time on the way past.** The same binary answered
`HM-OPEN-067`'s question — see that entry — which is what unit 219 raised this to
first among the routes for.

---
id: HM-OPEN-064
status: open
owner: claude
raised: 2026-09-01
severity: slows
blocks: nothing — the must-pass half of step 2's criterion is met
refs: PHASE_PLAN.md step 2, PHASE_PLAN.md ruling of 2026-09-01, units 207, 208, 213
---

**Step 2's contest and DXpedition message types do not round-trip, because they
are not built.** Six types: `EU_VHF`, `ARRL_FD`, `ARRL_RTTY`, `WWROF`,
`DXPEDITION`, `CONTESTING`. Recorded here by name under the plan's ruling of
2026-09-01, for the same reason as HM-OPEN-065.

**The must-pass half of that criterion IS met, and the gap is exactly the
round-trip and nothing more.** The criterion has two halves: that supported
types round-trip, and that an unsupported type **fails as unsupported and never
as a wrong decode**. The second is the one that protects the operator — a
message this library cannot read must be reported as unread rather than reported
as something else — and it is met and tested. What is missing is only the
ability to carry these six.

**What it would have shown.** That `Ft8Sharp` can pack and unpack the full set
of message types the protocol defines, rather than the subset an ordinary QSO
uses. In practice these appear during contests and DXpeditions, which is when
the band is busiest and an operator most wants to read it.

**What it would take.** The packers and unpackers for six more message types,
against the field layouts in the pin's `ft8/message.c`. It is ordinary work of
the kind units 207 and 208 did for the standard, free-text, telemetry and
non-standard types; it is not blocked on anything, and it was left out of step 2
as scope rather than found to be impossible.

**MEASURED FOR THE FIRST TIME BY UNIT 217, AND NOTHING WAS BUILT.** Work
instruction 217 un-parked these six conditionally: if a census of step 5's
reference-WAV run showed them costing a must-pass criterion, their weight had
changed and they were to be built — but only the types the census named, and only
if they were worth at least **20 distinct expected messages**.

**The census named none of them, and the number is zero.** Over all sixty of
`ft8_lib`'s off-air recordings, 2733 candidates satisfied every parity check and
their own CRC-14, and 470 of those were refused by `Ft8MessageDecoder` without
becoming text. Split by refusal status: `UnresolvedCallsign` 277 occurrences and
109 distinct payloads, `MalformedField` 193 and 68, and **`UnsupportedType` 0 and
0.** Not one validated codeword on any of these recordings declared a type this
library has not built. **The bar of 20 was not approached, let alone cleared, so
task 7 did not run and no type was built.**

**And a second reading, taken independently, says the same thing.** Unit 217
read the pin's own message layer through the test process:
`ftx_message_decode` in `ft8/message.c` has a switch with **exactly four** cases —
`FREE_TEXT`, `TELEMETRY`, `STANDARD` and `NONSTD_CALL`, which are precisely the
four this library builds — and a default branch commented `// not handled yet`
returning `FTX_MESSAGE_RC_ERROR_TYPE`. **Upstream does not build these six
either.** That is pinned by an assertion in
`UpstreamMessageLayerInventoryTests` so a re-pin that starts decoding one of them
goes red.

**Which changes what this item would take, and it is worth recording plainly.**
This entry previously said the work was *against the field layouts in the pin's
`ft8/message.c`*. **Those layouts are not in `ft8/message.c`** — only the
comment table in `ft8/message.h` naming each type's field widths. Building them
would therefore be protocol work against the QEX paper rather than porting, with
no upstream behaviour to be faithful to and no upstream oracle to check a round
trip against. That does not make it impossible and it does not close this item;
it makes it a larger and differently-shaped job than the entry implied.

**Still open, still `owner: claude`, and still not blocking.** Nothing measured
tonight argues for building these; nothing measured tonight argues against
building them either, for the reason the entry already gives — these types appear
during contests and DXpeditions, and the sixty recordings in the pin are ordinary
band activity. **What the measurement settles is only that they are not what is
costing step 5's criterion 3.**

---
id: HM-OPEN-063
status: open
owner: claude
raised: 2026-08-29
severity: slows
blocks: any single-run acceptance figure for either suite
refs: HM-OPEN-061, work instruction 050 task 5, unit 050's report
---

The test host crash is in the app suite too, and HM-OPEN-061 names one engine
class.

**Measured this unit, batching the engine suite by folder.** Six folders ran to
completion with no crash at all: `Audio` 44, `Bands` 39, `Civ` 61, `Explore` 508,
`Licensing` 61, `Rig` 275 — **988 tests, nothing failing, no abort.** So the crash
is not diffuse across the suite; it lives in `Cw`.

**And inside `Cw` it is intermittent, on an unchanged tree.** The same filter,
`TheCapturesThatDecodeKeepDecodingTests`, ran twice within a few minutes: once to
completion with nine failures reported, once **aborting after a single passing
test** with `Test host process crashed`. Nothing was rebuilt between them.

**The app suite does it as well**, which HM-OPEN-061 does not say and which is the
reason for a separate entry rather than an edit. The `Views` batch of
`Hamlet.App.Tests` passed 35 tests and then aborted the host the same way. A full
app run does not come back at all; it has to be taken in three batches, and the
third is the one that dies.

So the shape is: **a crash that follows the CW decode path and the Avalonia view
path, is not tied to one test class, and does not fire every time.** A crash with
no exception message on Windows is usually a stack overflow or an out-of-memory —
neither can be caught, and neither leaves a message. Nobody has looked for which.

**What it costs**: three units running have reported a number they could not
measure, and no full-suite figure in this repository is a single run. The
workaround is batching, which is what unit 050 used, and it is a way of getting
further rather than a fix.

---
id: HM-OPEN-062
status: open
owner: tim
raised: 2026-08-29
severity: slows
blocks: nothing today; it is a ruling the tree has already acted on
refs: HM-DEC-149, HM-DEC-056, commit 46313cf, src/Hamlet.App/ViewModels/MainWindowViewModel.cs
---

The tune-in write carries a filter byte, and HM-DEC-149's text says it may not.

That ruling reads "ONLY THE MODE IS WRITTEN. Not the frequency, not the filter,
not the power, not the gain, not the preamp or the attenuator, not as a side
effect and not as a convenience. A sweep of the follow path asserts it." Since
`46313cf` on 2026-08-28 the mode write has sent `CivWrites.WidestFilterSlot`
wherever the block states the passband it needs, and the sweep that ruling names
does not catch it.

**The change was ordered and its evidence is real.** It landed as tasks 2 and 5 of
work instruction 040, after an evening on which the operator sat correctly tuned
to 14.074 MHz with a five hundred hertz window over a three kilohertz block and
heard nothing for an hour. And skipping the byte was never neutral: the manual is
explicit (p. 19-11, `CLAUDE.md` §4) that omitting the trailing bytes of a `26`
selects DATA OFF and the mode's own default filter, so a byte went out either way
and the only question was whether anybody chose it.

**What is missing is the ruling, not the reasoning.** Work instruction 050's task
5 then said to send no filter byte, which is the third document in the tree
holding a different answer, so this is recorded here rather than left to whichever
order is read next. Raised in unit 050's report as a decision ask.

Underneath it sits a question no session can settle from the tree: whether the
manual's p. 4-6 table gives SSB-D a FIL2 of 1.2 kHz where SSB's is 2.4. The manual
is cited and never committed (§2.1), so it takes somebody with the PDF open.

---
id: HM-OPEN-061
status: open
owner: claude
raised: 2026-08-28
severity: slows
blocks: assembling a full-suite acceptance figure in one run
refs: unit 044's report, section 2
---

`TheGateHasItsOwnWindowNowTests` crashes the test host, and it is not new.

Found while assembling unit 044's acceptance. Run on its own the class aborts
with `Test host process crashed` rather than failing, so it produces no result
for any test in it and takes the rest of the run down with it. **Checked against
the tree as it stood at `2fcbc33`, before unit 044 touched anything, and it
crashes there too** — the engine and the new test file were reverted, the suite
rebuilt, and the crash reproduced. So it is inherited rather than introduced.

**What makes it awkward rather than merely annoying**: unit 043's full run
completed, 28 failing of 1958, with this class not among the failures. So the
crash is not reproducible on every run or in every order, and a green full run is
not evidence that it has gone. Three full-suite runs in unit 044 ended early.

**AND IT IS NOT CONFINED TO THAT CLASS.** On 2026-08-28, running a filter that
did not include `TheGateHasItsOwnWindowNowTests` at all — `Explore`, the held-pitch
and the retune tests — the host crashed again after 544 tests had passed and none
had failed. So excluding that class is not a workaround, it is a way of getting
further before the same thing happens. Whatever this is, it is broader than one
test class.

Not investigated further, because it is outside the unit that found it (§12.6).
What it costs meanwhile is that acceptance has to be assembled from filtered
batches, which is slower and leaves gaps that nobody can see the shape of.

---
id: HM-OPEN-060
status: closed
owner: tim
raised: 2026-08-25
closed: 2026-08-25
severity: slows
refs: src/Hamlet.App/Views/MainWindow.axaml, HM-DEC-141
---

**CLOSED 2026-08-25 by Tim's ruling that the band display "needs to be shifted
down".** The row has a row of its own beneath the strip now, so it has the whole
window width and nothing to collide with. Hit-tested headless at 1400, 1200, 1000
and 820 pixels: every card answers its own rectangle at every width. Before the
move the same test named `15 m` and `10 m` unreachable at 1000 and three cards at
820, so it is the fix that closed this rather than the measurement changing.

**The original entry follows, unedited.**

**On a narrow window the rig readout covers the last band card, and it cannot be
clicked.**

Measured headless at the default window size: `10 m` sits at x 547 and a hit test
at its own centre reaches a `Border` belonging to the strip rather than the card.
At 1400 wide all seven cards answer their own clicks.

The band row is in a star column and the readout in an auto column beside it, and
the cards do not shrink because their widths carry the wavelength ratio, which is
the meaning rather than the size (HM-DEC-141). So at some width the row overflows
into the readout and the readout is drawn on top.

Found while fixing a different obstruction of the same shape — the best-bet badge
overhanging its neighbours — and left because that fix was ruled and this is not.
What the row should do when it runs out of room is a display question.

---
id: HM-OPEN-059
status: open
owner: claude
raised: 2026-08-23
severity: none
refs: HM-DEC-063, HM-DEC-150, Directory.Build.props, CHANGELOG.md
---

**Two files still describe the superseded meaning of the version number, and the
changelog stopped four minors ago.**

HM-DEC-150 made the minor the phase and the patch the work unit within it.
`Directory.Build.props`'s own comment still says minor adds a capability the
operator can see and patch fixes and polishes, and `CHANGELOG.md`'s opening
paragraph says the same thing and cites HM-DEC-063 for it. Both were true when
written and are not now.

The changelog's newest entry is `1.9.0` and the tree is at `1.11.1`, so the index
HM-DEC-063 created has not been kept for two minors and thirteen patches.

Named at packaging and left rather than fixed on the way past (§12.6). Neither is
a defect in anything that runs, and rewriting the changelog for releases nobody
recorded at the time would be composing a record rather than keeping one.

---
id: HM-OPEN-058
status: open
owner: claude
raised: 2026-08-23
severity: none
refs: src/Hamlet.RadioEngine/Cw/CwProbabilisticDecoder.cs
---

**`FastestWpm`'s own remarks argue for forty words a minute and the constant is
thirty-two.**

One of the two is stale and nothing says which. It matters because the constant
is the top of the speed grid and the ceiling on the measured-unit override, so a
sender above it is read at the wrong speed rather than refused.

Named at packaging and left rather than changed (§12.6): moving the ceiling is a
measurement, not an edit, and the evidence for what the fast end is worth is the
next unit's.

---
id: HM-OPEN-057
status: open
owner: tim
raised: 2026-08-22
severity: slows
blocks: any reading of the fragmenting signature, and the phase's own measurement
refs: HM-DEC-095, HM-DEC-120, §0.0, src/Hamlet.RadioEngine/Cw/CwProbabilisticStream.cs
---

**Almost every single-element letter Hamlet emits on the real captures is emitted
while its own keying verdict says nobody is sending.**

Measured on all nine captures, splitting the settled characters by whether
`CwToneTracker.HasKeying` was true at the moment each one settled:

| capture | while keying | while not |
|---|---|---|
| `cw-2026-08-17-013347` | 6 letters, E 0% | **51 letters, E 43%** |
| `cw-2026-08-17-013622` | **0 letters** | **44 letters, E 50%** |
| `cw-2026-08-17-134712` | **0 letters** | **25 letters, E 76%** |
| `cw-2026-08-18-003758` | 19 letters, E 11% | **28 letters, E 64%** |
| `cw-2026-08-18-004507` | 18 letters, E 28% | 33 letters, E 15% |
| `cw-2026-08-18-003016` | 35 letters, E 6% | 23 letters, E 17% |
| `cw-2026-08-18-003126` | 34 letters, E 18% | 15 letters, E 13% |

**The three captures with the worst signature emitted every letter outside the
keying verdict**, and their E shares outside it are 43, 50, 76 and 64 per cent
against 0, 0, 11 and 28 inside it.

**This changes what the signature measures.** The fragmenting signature — E and T
dominating, words falling to single characters — has been read for three units as
a decoder shredding a signal it heard correctly. On this corpus it is mostly a
decoder emitting letters on stretches its own independent witness says hold no
keying. Those are different faults with different repairs.

**What this does not prove.** The keying verdict is slow by construction: it needs
two agreeing surveys, about three seconds, and it expires about three seconds
after keying stops (HM-DEC-095). A short transmission can fall entirely outside it,
which is the likely case on `134712`, where the station sends a callsign and
little else. So the measurement shows where the letters are, not that the audio
under them is empty.

**Why it is not acted on here.** Gating emission on the keying verdict decides what
the display asserts and is Tim's (§12.1), and it cuts against HM-DEC-120 from the
other side: a verdict that has not formed yet would silence a real station's
opening. The decoder's own gate is a likelihood ratio against silence, which is a
different instrument from the survey's, and whether they should agree is the
question.

---
id: HM-OPEN-056
status: open
owner: tim
raised: 2026-08-22
severity: slows
blocks: any judgement made from a reported signal-to-noise figure
refs: src/Hamlet.RadioEngine/Cw/CwToneTracker.cs, HM-DEC-090, HM-DEC-091, §0.0
---

**The reported signal-to-noise figure is three or four times what an honest
narrowband measurement gives, and a recording holding no station at all reports
54.7 dB with the tone latched.**

Measured on the captures that are in the tree, with the decoder's own sixty hertz
quadrature filter used as the independent instrument and the median taken over the
whole file at each pitch:

| recording | Hamlet reports | median tone over median band noise |
|---|---|---|
| `cw-2026-08-18-004507` | 47.8 dB | 11.7 dB |
| `cw-2026-08-18-003016` | 42.4 dB | 14.7 dB |
| `cw-2026-08-20-014854`, **no station** | **54.7 dB, tone latched** | 14.9 dB, or 5.1 within 250 Hz |

**It is not the filter skirt.** An independent analysis of a capture that is not in
this repository attributed the inflation to the noise reference being sampled
outside the receiver's passband, about thirty decibels low. That mechanism does not
reproduce here: across the tracker's whole 300 to 900 hertz bank the bins at either
end sit within a few decibels of the middle on all three files, and confining the
reference to within 250 hertz of the station changes the answer by 1.1 dB on
`004507` and 2.4 dB on `003016`.

**What it is instead**: `SnrDb` is an instantaneous key-down power over a median
band noise, and the figure on the panel is a held peak of that ratio which decays
at 0.005 dB a hop. Three maxima stacked. HM-DEC-090 ruled the held peak
deliberately, because a station answering a call keys for a second and a half in
thirty seconds and an average is the answer to a question nobody asked. **The
ruling is not in question; what the peak is taken over is.**

**The empty-band case is the one that matters.** `cw-2026-08-20-014854` holds no
keying, the decoder correctly emits nothing from it, and the panel would say 54.7
dB. Noise has peaks too, so a held peak of noise over median noise is large, and
nothing in the chain says the signal was ever keyed.

The tracker already knows: its survey finds no keying candidate on that file. Both
candidate answers — latch the peak only while keying is found, or report the figure
as unknown when it is not — change what the display asserts, which is Tim's without
exception (§12.1).

---
id: HM-OPEN-055
status: open
owner: claude
raised: 2026-08-20
severity: none
refs: tests/Hamlet.RadioEngine.Tests/Rig/ModeFollowTests.cs, tests/Hamlet.RadioEngine.Tests/Rig/RigReadTests.cs
---

**Two rig tests fail intermittently under a full-solution run and pass on their
own.**

Seen twice in four full runs on the development machine, and never the same test
twice: `RigReadTests.EachSettingParsesToTheManualsOwnWords` with the squelch row
on one run, `ModeFollowTests.ARefusedWriteLeavesTheModeUnknown` on another. Both
were re-run on their own immediately afterwards and both passed, thirty-one and
fourteen tests green.

Named and left, per §12.6. Nothing was changed in the rig code this session and
neither test touches anything that was. What makes it worth writing down rather
than shrugging at is that this project's own expected-red baseline is counted
exactly: a suite whose failure count moves by one for reasons nobody can name
makes "anything above five is new" a weaker instrument than it reads as.

The likely shape is a wall-clock timeout in a test racing a loaded machine, since
both are rig tests with a poll or a write behind them. What would settle it is
running the solution's tests a dozen times and seeing whether the set of
offenders stays inside the rig folder.

---
id: HM-OPEN-054
status: open
owner: tim
raised: 2026-08-19
severity: slows
blocks: HM-DEC-143, which is ruled and unbuilt
refs: HM-DEC-143, HM-DEC-095, HM-OPEN-051, src/Hamlet.RadioEngine/Cw/CwSettledPass.cs
---

**HM-DEC-143 did not meet its own condition and is recorded unbuilt.**

That ruling has the settled pass judge for itself whether somebody is keying, from
the marks it has already extracted, and makes the carrier recording the gate:
*the carrier case must still produce silence, before any of it lands. If it cannot,
none of this ships and the finding comes back.*

**It cannot, on two attempts.**

| Attempt | Carrier recording `cw-2026-08-17-134712` |
|---|---|
| today, with the survey's verdict | **0 characters** |
| the survey's verdict removed, leaving the pass's existing structure tests | **33 characters** |
| plus a tightness test on the two mark clusters | **33 characters** |

**The pass's existing tests are not the judgement the ruling assumed it already
had.** `FitClock` requires eight marks, two populated clusters, a ratio inside the
legal band and a dit in range — and the carrier passes all four. HM-DEC-095 said it
would: *a window of band noise or of a steady carrier will eventually fit two levels
and a plausible clock.*

**And the obvious strengthening does not separate them either.** The test that
follows from that ruling's own reasoning — two clusters or one smear — was measured
as the average distance from each mark to its nearer centre against the distance
between centres. **A carrier chopped by noise is not a smear by that measure**: its
marks sit near two centres. Raising the requirement until the carrier goes quiet
would be tuning a constant against one recording with every fixture unadjudicated,
which is how the last two trades were made and reverted.

**Reverted; the tree holds the survey's verdict exactly as before.** The ruling is
in `DECISIONS.md` and its index row is in §1, unbuilt and saying so.

**What would carry it.** The distinguishing feature has to be something a carrier
cannot have. Candidates, none measured: the *gaps* rather than the marks — keying
alternates mark and gap at related lengths, a chopped carrier does not; the number
of distinct runs per second against the fitted speed; or requiring the mark clusters
to be separated by an actual ratio near three rather than merely inside a legal
band. Each is a decoder question with a measurable answer, and each needs the
carrier recording as its gate exactly as the ruling says.

---
id: HM-OPEN-053
status: open
owner: tim
raised: 2026-08-19
severity: slows
blocks: the text the operator watches arrive, which reads a third of the transcript
refs: HM-OPEN-049, HM-DEC-091, §12.5, src/Hamlet.RadioEngine/Cw/CwGate.cs
---

**The leading edge doubles on real off-air audio if one constant is raised, and
five synthesized fixtures break.**

**The streaming path's marks, published before anything was changed.** Ten
millisecond buckets, ARRL bulletin capture, dit 60 ms and dah 160:

| ms | 0 | 10 | 20 | 30 | 40 | 50 | **60** | 70–90 | 120–130 | **160** | 170–270 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| marks | 2 | **21** | 13 | 6 | 1 | 3 | **60** | 5 | 3 | **35** | 8 |

**43 of 157 marks are under fifty milliseconds** — twenty-seven per cent, against
seven per cent in the settled pass. `cw-2026-08-17-013347` is 20 of 72 with a dit
of 100.

**The floor is what binds, not the fraction.** `CwGate.FollowSpeed` wants
`round(ditHops / 3)`, which at twenty words a minute is two hops, so it clamps up
to `ShortestVote` every time. The fraction never decides anything at ordinary
speeds; the constant does.

**Measured, sweeping that constant, leading edge and settled pass in order against
the answer key:**

| `ShortestVote` | bulletin tip | bulletin settled |
|---|---|---|
| **5 (today)** | **13 of 43** | 33 |
| 6 | 27 | 32 |
| **7** | **27** | **34** |
| 9 | 27 | 32 |

**Seven is the best of both**, and it removes runs under forty milliseconds, two
thirds of a dit at that speed. A cap at the dit itself was added with it, because a
seven-hop median at forty words a minute would delete real elements.

**And it breaks five green tests**, all synthesized: `AStationElsewhereIsStillFound`
at 400 Hz, `TheTrackerDoesNotLeaveAStationForItsOwnImage`, `prosigns-easy` tone
finding, `coverage-easy` read whole, and the settled pass's callsign ratchet. Two of
those are about **finding the station at all**, which is upstream of everything.

**Reverted; nothing from the attempt is in the tree.**

**This is the trade, and it is a big one in both directions.** HM-DEC-091 says a
real capture outranks a synthetic one and §12.5 says a fixture the reference reads
well is evidence. Both apply here and they point opposite ways: the gain is on the
two recordings the operator actually made, and the cost is on fixtures that guard
the tone survey. **Doubling the accuracy of the text he watches arrive is the
largest single improvement measured this week**, and five red tests including two
about acquisition is the largest single cost.

What is wanted is a ruling on whether it ships as it stands, or whether the five
are adjudicated one at a time first — which is a day's work and is the safer
reading of §12.5.

---
id: HM-OPEN-052
status: open
owner: tim
raised: 2026-08-19
severity: slows
blocks: nothing; the behaviour HM-DEC-097 was written against does not reproduce
refs: HM-DEC-097, HM-DEC-090, tests/Hamlet.RadioEngine.Tests/Cw/CwRefusalFloorTableTests.cs
---

HM-DEC-097's floor was never built, and **the behaviour it was written against no
longer happens.** Both scales are now side by side so the floor can be ruled in one
sentence, and the first thing the table says is that it may not be needed.

**The sweep, four seeds a level, `CQ DE W1AW K` at eighteen words a minute:**

| Generated (broadband) | Decoder's own margin | Correct | **Invented** | Emitted |
|---|---|---|---|---|
| +18 to +4 dB | 36.8 down to 23.2 dB | 100% | **0%** | 9 |
| +2 dB | 21.5 dB | 97% | **0%** | 8 |
| **0 dB** | **19.8 dB** | 14% | **0%** | 1 |
| −2 dB | 19.5 dB | 3% | **0%** | 0 |
| −4 dB | 17.2 dB | 0% | **0%** | 0 |
| −6 dB | 16.8 dB | 0% | **0%** | 0 |

**The two scales line up at 0 dB broadband ≈ 19.8 dB on the decoder's own
measurement**, which is the number the ruling needed and never had. The seventeen
decibel offset it was estimated at is close: the measured difference is nineteen
point eight.

**And the decoder invents nothing, anywhere in the sweep.** HM-DEC-097 says that at
minus two decibels it emits a full message of which forty-four per cent is
invented. Today at minus two it emits **nothing at all**, and the invented share is
zero at every level. The coherence and speed gates already produce silence below
nought decibels rather than confident nonsense — **which is what that ruling
wanted, reached by other means.**

**What a floor would cost, from the same table:**

| Floor on the decoder's own scale | Levels it refuses | Best copy among them |
|---|---|---|
| 20 dB | 4 | 14% |
| 18 dB | 2 | 0% |
| 16 dB and below | 0 | — |

A floor at twenty costs one level that was reading fourteen per cent. It also buys
nothing measurable, because the invention it exists to stop is not occurring.

**The invention that does exist is at good signal levels and has a different
cause.** `STAAION` for `STATION` on the ARRL bulletin is a split mark surviving the
de-glitch (HM-OPEN-049), at a signal strength far above any floor. **A noise floor
would not have prevented it**, which is worth stating plainly because this ruling
has been carried for two days as the largest outstanding §0.0 failure.

**What is wanted from Tim**: whether HM-DEC-097 is satisfied by the silence the
existing gates produce, or whether an explicit floor goes in anyway as a guard
against a case this sweep does not cover. Either way the number is 19.8 on the
decoder's own scale, and the sweep is a test that will say so again whenever
somebody asks.

---
id: HM-OPEN-051
status: open
owner: tim
raised: 2026-08-19
severity: slows
blocks: the settled transcript on sparse or slow sending
refs: HM-DEC-095, HM-DEC-096, src/Hamlet.RadioEngine/Cw/CwToneTracker.cs, src/Hamlet.RadioEngine/Cw/CwDecoder.cs
---

The keying verdict expires while the operator is still sending, and everything the
settled pass has read is then discarded.

**The gate.** `CwDecoder.RunSettledPass` refuses to emit anything unless
`_tracker.KeyingRecently` is true. That gate is HM-DEC-095's and it is right: a
window of band noise or a steady carrier will eventually fit two levels and a
plausible clock, and on one recording that produced two hundred characters of
confident nonsense.

**The mechanism.** `KeyingRecently` is `_keyedProtects > 0`. The counter is set to
**6** whenever the survey finds keying and decremented once per survey, and a
survey runs every half second — **so the verdict is false three seconds after the
survey last saw keying.**

**Measured on `exchange-easy`, which the reference reads at 100%:**

| | `exchange-easy` | `coverage-easy` |
|---|---|---|
| audio | 32.0 s | 40.4 s |
| last character read by the leading edge | 31.3 s | 39.7 s |
| trailing silence | **0.7 s** | 0.7 s |
| keying protected when the pass drained | **false** | true |
| settled characters emitted | 3 | 0, for an unrelated reason |

**The trailing silence is not the cause** — it is the same on both. The protection
expired **while the station was still sending**, with the last character only
seven tenths of a second from the end.

**Why it expires.** The verdict comes from the survey's keying-structure detector,
which needs enough marks inside its three-second window to see two clusters rather
than one smear (HM-DEC-095). `exchange-easy` is twenty-seven characters spread over
thirty-two seconds — a slow, sparse fist with long gaps — so a three-second window
frequently holds two or three characters, too few to cluster. The survey reports no
keying, the counter runs down, and the settled pass throws away every window it
reads from then on.

**This is the one that matters for a beginner.** A slow sender with big gaps is
exactly who a newcomer works, and it is the case where the transcript silently
stops.

**Not repaired here, because the repair changes what the display asserts about
whether a signal is there** (§0.0, §12.1). The obvious candidates each have a real
cost: lengthening the protection weakens the carrier guard by the same amount;
exempting the final drain leaves the guard intact for live decoding but not for the
end of a recording; feeding the settled pass its own keying evidence rather than
the survey's is the largest change and the most principled.

**The clock refusal on the same fixture is recorded and not proved.** The settled
pass's last refusal there is `Clock` with a fitted dit of zero. Sparsity is the
obvious shared cause — too few marks in a window to fit a clock — but it was not
measured, and this project has been burned by naming a suspect without a mechanism.

---
id: HM-OPEN-050
status: open
owner: tim
raised: 2026-08-19
severity: none
blocks: nothing; the ruling stands on its own reasoning
refs: HM-DEC-115, HM-OPEN-049, tests/Hamlet.RadioEngine.Tests/Cw/Fixtures/CwFarnsworthTests.cs
---

A fact cited inside HM-DEC-115 has never been reproduced, and the next session
reading that ruling should not take it at face value.

**The claim.** That ruling says that cutting on the measured heaps instead of dit
multiples reads **`AT ARRL DOT NET <BT> EACH STATION HANDLING THIS MESSAGE P`**
from the bulletin capture, *every character correct after acquisition*.

**What the same audio has produced ever since**, on `cw-2026-08-18-004507`:

| When | Reading | Correct |
|---|---|---|
| 2026-08-17, the day after the ruling, `2ec922f` | — | 36 of 47 |
| 2026-08-17, `95de0a3` | — | 36, "unmoved" |
| 2026-08-19, today | `NL DOT NET ■I ECH STAAION HAND■ AHIS MESAGE P` | 36 of 47 |

**Three days, one number.** The reading in the ruling has not been seen since the
ruling was written, and the errors are not marginal: `STAAION`, `AHIS`, a dropped
`LING`, an unresolved prosign.

**The ruling itself is not in question and its text is not amended.** *No cuts
means no transcript rather than a guessed one* stands on its own reasoning, and
HM-DEC-142 narrowed rather than overturned it. What is wrong is one measurement
quoted inside it, and a ruling is never edited (§1). This entry is where that is
recorded.

**Why it matters.** It was cited again this week as evidence that the capture had
*degraded*, which sent a session looking for a regression that does not exist
(HM-OPEN-049). A number nobody can reproduce is worse than no number, because it
becomes the baseline everything else is measured against.

**What would close it**: either a session reproduces that reading and says how, or
Tim rules that the claim is withdrawn and the 36 of 47 stands as the recorded
figure for that capture.

---
id: HM-OPEN-049
status: open
owner: tim
raised: 2026-08-19
severity: slows
blocks: nothing; the test has been red since the day it was written
refs: HM-DEC-115, HM-DEC-114, tests/Hamlet.RadioEngine.Tests/Cw/Fixtures/CwFarnsworthTests.cs
---

The ARRL bulletin capture has **not** degraded. It reads today exactly as it read
the day the test was written, and the claim it is measured against comes from
somewhere else.

**Measured rather than bisected, because the history answers it directly.**

| When | Recorded | Reading |
|---|---|---|
| 2026-08-17, `2ec922f` — the test is written | "36 characters against 47" | red from birth |
| 2026-08-17, `95de0a3` | "unmoved: 36 characters against 45" | T read as A twice, dropped letters in EACH, MESSAGE, HANDLING |
| 2026-08-18, `d033e7c` | "30 of 44 correct" | a different metric: aligned against the key rather than counted |
| 2026-08-19, today | **36 characters against 47** | `NL DOT NET ■I ECH STAAION HAND■ AHIS MESAGE P` |

**There is no regression to find.** The count today is the count on the day the
test was introduced, and the intervening numbers moved in both directions because
one of them was measured a different way. A `git bisect` would have spent an
evening and landed nowhere.

**What actually disagrees is HM-DEC-115 and the test.** That ruling's text says the
same audio read `AT ARRL DOT NET <BT> EACH STATION HANDLING THIS MESSAGE P`, every
character correct after acquisition. The test written the next day already showed
36 of 47. One of the two is wrong about the same recording, and a day apart is not
rot — it is a measurement that was never reproduced.

**The errors are characterised and their mechanism is not spacing.** `STAAION` for
`STATION` and `AHIS` for `THIS` are both T read as A: a lone dah gaining a leading
dit. That is an element-level fault — a mark split in two, or a character boundary
missed so a preceding dit joins the dah — and it is untouched by HM-DEC-142, which
is about where the words are rather than what the letters are. The dropped letters
in `EACH` and `MESSAGE` and the unresolved `■` for the `BT` prosign sit with it.

**Naming the line needs the element-level investigation this order did not have
room for**, and this project has twice been burned by a diagnosis that named a
suspect without naming the mechanism. What is wanted is a ruling on which of the
two readings of that capture is believed, and then one order aimed at the T-to-A
substitution with the audio in front of it.

**MECHANISM AND LINE, 2026-08-19. It is a split mark, and the de-glitch does not
remove what it is asked to remove.**

**The patterns say a dit is created, not moved.** Every settled character was
dumped with its pattern from `cw-2026-08-18-004507`. `STATION` comes out
`S T A A I O N`: the second T's pattern is literally `.-`, a dit **before** the
dah. `THIS` the same. `<BT> EACH` comes out `■ I E C H` where the `■` is
`.-...-`, the prosign with a leading dit. Counting elements: fifteen where
fourteen were sent, seventeen where sixteen were sent. **Exactly one extra
element each time and never a missing one**, so nothing is being moved across a
boundary — a mark is being split.

**The fragments are measured.** Every mark the settled pass took, across the whole
recording, in ten millisecond buckets:

| ms | 20 | 30 | 40 | 50 | **60** | 70 | 90–150 | **160** | 170 |
|---|---|---|---|---|---|---|---|---|---|
| count | 475 | 275 | 325 | 425 | **6,841** | 1,774 | ~175 | **4,199** | 574 |

The dit is 60 ms and the dah 160. **1,075 marks sit between 20 and 50 ms** — a
seventh of everything — and every one of them is classified as a dit, because
`ClassifyMark` cuts at the geometric mean of dit and dah, about 98 ms.

**The line.** `CwSettledPass.Deglitch` is a median filter, and its width comes
straight from the duration it is handed:

```
var width = Math.Max(1, (int)Math.Round(shortestSeconds / _hopSeconds));
```

**A median filter removes runs shorter than half its window.** With a ten
millisecond hop, twenty milliseconds gives a three-hop window and removes ten;
four tenths of a dit — twenty-four milliseconds at twenty words a minute — also
rounds to three hops and also removes ten. **Both passes remove ten milliseconds,
whatever they are asked for**, so a 25 to 50 ms fragment survives both and becomes
a dit.

**The one-line repair was tried and measured, and it is a trade Tim has to make.**
Widening the window to `2n+1` so the filter removes what it is asked to:

| Capture | Before | After |
|---|---|---|
| ARRL bulletin | 36 of 47, `NL DOT NET ■I ECH STAAION HAND■ AHIS MESAGE P` | **37 of 47**, `NL DOT NET ■E ECH STATION HANDNG AHIS MESAGE P` |
| `cw-2026-08-17-013347` | the callsign and more | `■■■■VA3VRR` — the callsign intact, four characters ahead of it turned into placeholders |

**`STAAION` becomes `STATION` and `HAND■` becomes `HANDNG`.** `AHIS` survives, so
one of the two substitutions has a second cause. The cost is four characters on
another real capture becoming placeholders, which fails
`TheSettledPassNoLongerStopsShortOfTheCallsign`, a ratchet an earlier phase set
deliberately.

**Reverted, and nothing from the attempt is in the tree.** Placeholders are honest
where a wrong letter is not (§0.0), so this is not obviously a loss — but it is a
trade between two real off-air captures, which is §12.1 clause 3 and not a
session's to make.

---
id: HM-OPEN-048
status: open
owner: claude
raised: 2026-08-19
severity: slows
blocks: the transcript half of the CW terminal; the leading edge is unaffected
refs: HM-DEC-102, HM-DEC-114, DECODER_AND_SCANNER_BRIEF.md phase 4, tests/Hamlet.RadioEngine.Tests/Cw/Fixtures/CwSettledSilenceTests.cs
---

The settled pass is not reading worse than the leading edge. On two of three
proved fixtures it is barely reading at all, and **the two fail differently**.

Measured 2026-08-19, on fixtures the reference reads at 96 to 100 percent:

| Fixture | Leading edge | Settled | Last refusal | What it fitted |
|---|---|---|---|---|
| `exchange-easy` | 28 characters, `VV CQ CQ DE N0CALL N0CALL K` | **3** | `Clock`, keying verdict false | no clock, dit 0 |
| `coverage-easy` | 28 characters, `V 1234567890 QRZ? DE/N0CALL` | **0** | **None** | dit 100 ms at 23.6 dB, keying true |
| `tightfist-easy` | 11, correct | 10, garbled | — | — |

`DECODER_AND_SCANNER_BRIEF.md` phase 4 records 15 characters with 73 percent
unresolved on `exchange-easy`. It is three now. **Whatever moved between those two
measurements moved it a long way**, and nothing in the suite could see it, because
every existing measure was a share of what was emitted and a pass that emits
nothing has no share.

**The `coverage-easy` line is the one to start from.** The pass refused nothing,
fitted a hundred millisecond dit — twelve words a minute, which is the fixture's
own speed — measured 23.6 dB of contrast and passed the keying gate, **and handed
back an empty window.** That is not a sensitivity problem. A pass that reports it
read and produces no characters is contradicting itself, and the repair is in
extracting runs from a window it says it read rather than in making it hear
better.

`exchange-easy` fails earlier and differently: the clock is refused outright and
`KeyingRecently` is false at the end of the recording, so it never reaches the
reading at all. Two faults, not one.

**The lead the brief names is still the lead**: the reference de-glitches at 20 ms,
extracts runs, fits the clock, then de-glitches again at 0.4 of a dit and re-reads
every run. Hamlet's settled pass reads once.

**`CwSettledSilenceTests.APassThatReadSomethingEmitsSomething` is red on purpose**
and is the third standing failure. HM-DEC-114 is the precedent: a fixture the
reference reads at 100 percent, read by Hamlet as nothing, is a defect and a red
test is the correct state of the world rather than a ratchet to be tuned.

**The operator's evening is not blocked by this.** The leading edge reads both
fixtures perfectly and is what the terminal shows live; what is degraded is the
transcript the settled pass keeps.

**MECHANISM FOUND 2026-08-19, END TO END, AND THE REPAIR NEEDS A RULING.**

Tallied across the whole of `coverage-easy`, window by window: **258 windows
returned `None`** — read successfully — 63 said `NotYet` and 16 refused the clock.
Not one character was emitted.

The loss is in `Emit`, at its first line. It asks for the sender's gap classes and
returns without producing anything when there are none, which is HM-DEC-115 doing
exactly what it says: *no cuts means no transcript, not a guessed one.* There are
**80 gaps** to cluster, far past the ten `CwGapFit` needs. **The fit refuses
anyway, because it requires three non-empty heaps** — element, character and word
— and this message leaves almost no word gaps, so the top class comes back empty
and `Fit` returns null.

So the settled pass is silent on any transmission that does not contain several
word gaps. **That is not an exotic case**: a callsign, a contest exchange, a `V`
test string, anything sent without spaces. The leading edge reads all of it
perfectly.

**And the brief's lead was already built.** It says Hamlet reads once and the
reference de-glitches a second time at 0.4 of a dit and re-reads. `CwSettledPass`
has done that second de-glitch and refit since HM-DEC-096. That is not the gap.

**What a session may not decide.** Two honest answers exist and they assert
different things about where the words are:

- **Cluster two heaps when there is no third.** Element and character gaps are
  still the sender's own, so this is not a return to dit multiples; what it costs
  is that a genuine word gap, of which this fixture has two or three, is folded
  into the character class and the spaces disappear.
- **Say the transcript has no word boundaries here**, and render it without
  spaces, which is true to what was measured and reads badly.

Both change what a transcript asserts about where the words are, which §12.1 puts
outside a session's authority without exception. HM-OPEN-017's labelled
approximation is the third option and is likewise taken by ruling.

`CwSettledGapTests` and `CwSettledSilenceTests` now record the gap count and
whether classes were fitted, so whichever way it is ruled, the next session starts
from the mechanism rather than from a percentage.

**MEASURED 2026-08-19: IT IS A DEFECT AND NOT A RULING, AND THE NUMBERS SAY SO.**

The last session handed back the `coverage-easy` question as a ruling, on the
reasoning that the classes are named by position and the content might be
element and character-or-longer. **That reasoning was wrong and one measurement
settles it.** The eighty gaps are:

| Duration | How many | What it is |
|---|---|---|
| 110 ms | 61 | element gaps, one dit at twelve words a minute |
| 310 ms | 17 | **character gaps**, three dits |
| 710 ms | 2 | **word gaps**, seven dits |

**All three heaps are present, textbook spaced.** There was never a question about
what the transcript should assert. The fit refuses because the three seeds land on
110, 110 and 310: the percentiles are the quarter, three-quarter and
nineteen-twentieth marks, and with element gaps three quarters of everything a
sender produces, **the middle seed starts inside the element heap**. Its cluster
empties and the whole fit is refused.

**Ordinary sending is what does this.** The commoner the element gaps, the further
up the sorted list the three-quarter mark sits inside them. A fixture with short
words hides it; a callsign does not.

**Two repairs were tried and each traded one green test for another.** Moving a
collapsed seed to the first value standing clear of the one below fixed
`coverage-easy` — settled went from 0 characters to 14, with all three classes
fitted and the word gaps found — **and cost the clean recordings their word
space**: `CQDE W1AW K` for `CQ DE W1AW K`, on two fixtures, plus the training
radio and sample-rate tests. Re-seeding the middle at the gap standing furthest
from both neighbours fixed those and broke the two-class gate instead, because with
genuinely two heaps it manufactures a third.

**Both are reverted.** Nothing in the tree changed from this attempt. The
requirement is one rule that rescues a collapsed middle seed **only where a third
heap exists**, and telling those apart is the fit's own job rather than something
to patch at the seeds. That is its own work, with every fixture adjudicated, and
it is not a ruling ask.

---
id: HM-OPEN-047
status: open
owner: tim
raised: 2026-08-19
severity: slows
blocks: nothing; this is the size of the re-reading, not the re-reading
refs: HM-OPEN-042, HM-DEC-092, HM-DEC-084, HM-DEC-062, CLAUDE.md §1
---

The write-outcome sweep Tim ruled on 2026-08-18: which rulings reasoned from a
measurement that was wrong, and which of them survive it.

**The fault, in one sentence.** From HM-DEC-084 on 2026-08-15 until the repair on
2026-08-19, `SetSettingAsync` wrote, took the radio's `FB`, then read the setting
back to confirm it — and issued that read with no expected response command, so it
completed only on another `FB` or an `FA`. A read is answered with a value frame.
**Every readback timed out, so every setting write the radio took was reported as
`NoAnswer`.** Reads were never affected: `ReadAsync` passes its own command and
sub-command as the expected reply.

**Nothing here is re-ruled.** This is a documents pass, which is what makes it
cheap: it says how big the re-reading is so Tim can decide what deserves an
evening.

## Worst first

**HM-DEC-092, 2026-08-17 — materially affected, and part of it is already in the
queue.** It concluded two things. First, that the link should report commands
sent, answered and unanswered, reasoned from *five settings written one evening,
all five reported as unanswered, at least two actually in effect*, read as radio
frequency energy knocking the link about. **The counters survive and are worth
having** — they are what later proved the radio never broadcasts — but the
diagnosis they were built on was the readback fault wearing the link's clothes,
and the ruling's own text still attributes it to the link. Second, that `27 11`
may be written because attempting it and reporting the answer replaces a guess
with a measurement. **That reasoning does not survive**: the answer could not be
read, so Hamlet reported the write refused without knowing. The automatic write
was removed on 2026-08-18 restoring HM-DEC-062, and whether Hamlet may ever ask is
the unruled question already in the outstanding-asks queue.

**HM-DEC-084, 2026-08-15 — the rule survives; the evidence from its own window
does not.** "An acknowledgement says the radio understood the frame, not that the
setting moved… a write that cannot be confirmed by a read-back is reported as
unconfirmed and never as done." **That is exactly right and the fault proves it**,
since the mechanism it demanded was the one that broke. What does not survive is
anything in the record between 2026-08-15 and 2026-08-19 about which settings
took: every tier-one write in that window reported unconfirmed whatever the radio
did. The exclusion of `16 65` for being unreadable stands on the manual rather
than on any measurement, so it is untouched.

**HM-OPEN-041, mode follow — checked and clear.** Its eighteen writes were
reported as they happened: `SetModeAsync` does not read back at all, it folds the
new mode into the model on the acknowledgement, so this fault never reached it.
The repeats had their own cause and the last session named it.

**HM-DEC-056, mode writes — unaffected**, for the same reason.

**HM-DEC-107, the scanner — unaffected.** It aborts on an unanswered *read*, and
reads always carried their expected command.

**HM-DEC-093, the scope stage counts — unaffected.** It rests on frames received
rather than on any write's outcome, and it is the ruling that made the frame count
the thing nobody may report the waterfall working without.

## Where the sweep is limited, and it is not a small limit

**`CLAUDE.md` §1 rows 096 to 133 have no entries in `DECISIONS.md`**
(HM-OPEN-045), so for thirty-eight rulings the one-line summary is the whole of
what could be swept. I read every one of those rows for the fault's fingerprints —
an unanswered count, a write reported failed, a setting believed not to have taken
— and none carries them. **That is weaker than it sounds.** A summary is written to
say what was ruled, not what the reasoning leaned on, so a ruling in that range
could rest on a wrong write outcome without the row showing it. If the chat-side
recovery of those entries succeeds, this sweep is worth ten minutes again with the
full text.

---
id: HM-OPEN-046
status: closed
owner: tim
raised: 2026-08-19
closed: 2026-08-19
severity: slows
blocks: nothing; both rulings are in force and both are indexed
refs: CLAUDE.md §1, §2.1, HM-DEC-088, HM-OPEN-036, HM-OPEN-045
---

**Two different rulings both carry the id HM-DEC-088**, which §2.1 forbids
absolutely: never reuse an id, never renumber.

Both are dated 2026-08-16 and both are in `CLAUDE.md` §1, at what are now lines
399 and 400:

- **"The decoder measures the noise beside the tone, integrates over the element,
  keeps what it heard, and says what it can see when it decodes nothing."** This
  one has a full entry in `DECISIONS.md`.
- **"The top strip becomes one row."** Bands beside the readout, the privilege
  line and the way to your places on one line under them. This one exists only as
  its index row, since it falls inside the 096-to-133 window's neighbourhood of
  the same fault (HM-OPEN-045).

**How it was found.** Not by reading. The ordering sweep written for HM-OPEN-036
rebuilt the row block from a dictionary keyed by ruling id, and a dictionary keeps
the last of a duplicate key — so the decoder ruling's row was written out of the
file and six rows shifted to fill the space. The test written in the same phase
caught it within a minute, the change was reverted, and the reorder was redone on
positions rather than ids. **The duplicate had been sitting there since
2026-08-16 and nothing had looked.**

**Why no session should renumber it.** Every reference to HM-DEC-088 in the tree —
in code comments, in other rulings, in open items — points at one of the two, and
which one is not always readable from the citation. A renumber that guesses wrong
breaks a citation silently, which is worse than a duplicate that is visible.
Choosing the new id and re-pointing the references is Tim's.

**What is in place meanwhile.** `DecisionLogOrderTests` names 88 as the one known
reused id and fails on any other, so the defect stays visible and cannot spread.

**CLOSED 2026-08-19. Tim ruled A: the later ruling takes the next free id, and
the tiebreak comes from the history rather than from judgment.**

Both index rows arrived in the same commit, `49b844c`. Within it the decoder's
noise-measurement row is written first, and `DECISIONS.md`'s only HM-DEC-088 entry
is that same ruling. **So the decoder keeps 088** and **the top strip becoming one
row is now HM-DEC-141**, the next free id — 105 and 136 are not free, one being a
ruling whose entry is missing and the other deliberately absent.

Eleven citations were re-pointed, each classified by reading the comment it sits
in: the wheel hint retiring, the bands sitting beside the readout, the strip
costing one row rather than a third of the window, and the settings flag behind
the hint. Everything else citing 088 is about measuring noise beside the tone and
is untouched.

**This was a clerical correction and not a supersession.** An id that was never
valid is not a ruling being overturned, so nothing here needs a further ruling and
neither ruling's text changed.

`DecisionLogOrderTests` no longer allows a repeated id at all — the allowance went
with the thing it allowed for, rather than staying as a door somebody could walk
back through. What it names instead is that HM-DEC-141 is a 2026-08-16 ruling
carrying a later id, so the same-date id ordering cannot speak about it while the
date ordering still does.

---
id: HM-OPEN-045
status: open
owner: tim
raised: 2026-08-19
severity: slows
blocks: nothing today; every affected ruling is in force and indexed
refs: CLAUDE.md §1, §3, §5, §12.1, DECISIONS.md, HM-DEC-105, HM-DEC-112
---

Thirty-eight rulings between HM-DEC-096 and HM-DEC-133 have no entry in
`DECISIONS.md`, and the history says they were **never written** rather than
written and lost.

**The evidence, and it is binary.** `git log -S "id: HM-DEC-096"` across all paths
and all history returns nothing, and the same is true of 100, 113, 120, 129 and
133: those strings have never existed in this repository. `DECISIONS.md` has only
ever grown — 5,056 lines, then 5,174, then 5,331 at HM-DEC-095 on 2026-08-17, then
5,369 at HM-DEC-134 on 2026-08-18 — and no commit has shortened it. Between those
two the file was not touched at all.

**Where it started, and what the commits were doing.** `d6b4ce2`, 2026-08-17 at
16:26, added the §1 row for HM-DEC-096 along with `BATCH_BRIEF_AMENDMENT.md`,
`CLAUDE.md` and `SESSION_PROTOCOL.md`, and **did not touch `DECISIONS.md`**.
`83d58d1` and `c1a76f8` the same evening did the same for 097 and for the rulings
around 113. All three are commits of chat deliveries, which write `CLAUDE.md` and
brief files; the entry the row points at was simply not in the zip.

**The rule was already there and nothing enforced it.** §1 has said "Detailed
records live in `DECISIONS.md`; this table is the index" since before the first
missing row, in that wording, unchanged. §3 requires the file to hold rulings with
`id` and `date`, and §5's definition of done requires the records updated in the
same delivery. Nothing compares the two, which is the same shape as HM-OPEN-044:
a correct rule with no mechanism behind it.

**One ruling is worse off than the other thirty-seven.** **HM-DEC-105 has neither
an entry nor an index row.** It is cited by HM-DEC-112's row as having put the
half-amplitude correction in the settled pass, twice by
`DECODER_AND_SCANNER_BRIEF.md`, and by two entries in this file. It was ruled,
acted on, and recorded nowhere. Everything anybody knows about it is a sentence
inside another ruling's summary.

**What a repair may not be.** A ruling reconstructed from its own one-line index
row is a session writing Tim's reasoning for him and attributing it to him, which
§2.1 and §12.1's attribution rule forbid absolutely. That is worse than the hole,
because the hole is visible and a plausible forgery is not.

**Three shapes, none of them ruled here.**

- **Leave it and mark it.** `DECISIONS.md` gains a note at the 095/134 seam saying
  what is missing and why, so nobody reads the gap as rulings that were withdrawn.
  Cheapest and honest; the reasoning stays lost.
- **Restore from the chat transcripts**, if Tim still has the conversations those
  rulings were made in. That is recovery rather than reconstruction, and it is the
  only route to the actual text.
- **Promote the index rows as they stand**, each entry saying on its face that it
  is the index row and that the full reasoning was never recorded. Honest about
  what it is, and it makes the file complete without inventing a word.

HM-DEC-105 needs an answer under any of the three, since there is no row to
promote and nothing to point at.

---
id: HM-OPEN-044
status: closed
owner: tim
raised: 2026-08-19
closed: 2026-08-19
severity: slows
blocks: nothing today; the two known cases are now ruled
refs: HM-DEC-138, HM-DEC-113, CLAUDE.md §9.5, §12.2
---

A change ships carrying a ruling request, the request goes unanswered, and the
next session inherits the change as settled.

**The case that names it.** `099de5a` moved the frequency to the live poll. The
report that shipped it put the ruling ask in section 4, as §12.2 requires, and no
ruling came back. The next work order then withdrew a draft of that same ruling on
the grounds that its premise was disproved, while the change itself was already in
the tree and running. Two sessions later it was still unruled and still live, and
it took a third to notice. HM-DEC-138 has now ruled it, in favour of the code.

**It is HM-DEC-113's shape.** There, a session invented a branch and every session
after it inherited the invention as settled, four reports naming it without one
treating it as a question. Here a session built a thing it correctly asked about,
and the asking is what makes it invisible: section 4 was written properly, so
nothing looked wrong from inside any single session.

**What §9.5 already says, and what it lacks.** "A decision that is not in
`DECISIONS.md` is not made." The rule is right and it has no mechanism: nothing
compares the tree against the record, and a session reading `CLAUDE.md` §1 sees
only rulings that were made, never behavior that is waiting on one.

**Ways it could be closed, none of them ruled here.** A standing section in the
report for asks still outstanding from earlier sessions, so an unanswered question
is re-raised rather than aged out. A marker in the source at the site itself, in
the manner of §12.4's marked assumptions, that a test could sweep for and fail on
after some number of days. Or a rule that a change needing a ruling is not shipped
until it has one, which is the strictest and would have cost the operator a
working display for two evenings.

**Not a rule invented by a session.** It is Tim's to rule, which is why this is an
open item rather than an entry in `DECISIONS.md`.

**CLOSED 2026-08-19 by HM-DEC-139, which ruled the standing heading and ruled that
it starts now.** Every report's section four ends with `Asks still outstanding`,
present even when empty, carried verbatim until Tim rules and dropped by the report
that records the ruling; every work order carries the same list inbound. The marker
at the site was deferred rather than rejected, and refusing to ship without a ruling
was rejected on a measured cost.

---
id: HM-OPEN-043
status: open
owner: tim
raised: 2026-08-18
severity: slows
blocks: nothing; the read works or reports unknown, and either way it is marked
refs: CLAUDE.md §4, §12.4, HM-DEC-071, src/Hamlet.RadioEngine/Civ/CivReads.cs
---

`1A 05 0071` is read as the radio's transceive setting on the strength of a work
order rather than a page in `A7292-4EX-6`.

**Why it was built anyway.** Whether the radio announces its own changes decides
whether the frequency on screen follows the dial in a tenth of a second or by
Hamlet asking four times a second, and Hamlet had never asked. An app tracking at
poll speed and an app with a dead broadcast path look identical from the inside,
and §0.0 wants the condition stated rather than inferred.

**Why it is marked rather than cited.** §4's table carries `1A 05` rows for the
ACC/USB settings (19-4, 19-5) and for the CI-V USB port (19-5), and no row for
this one. The sub-command came from the work order of 2026-08-18. Writing a page
number nobody had read would be the fault HM-DEC-071 exists to prevent, on a table
whose whole worth is that a figure arrives with the page it was read from. So the
row's page reads `uncited (HM-OPEN-043)`, `CitationTests` accepts that shape and
**proves it names a live open item**, and nothing else in the file can quietly
join it.

**What a wrong sub-command would do.** Read a neighboring setting and report a
confident number about the wrong thing, which is why the read is the only thing
built on it: nothing is written, and the value only ever makes Hamlet say whether
the radio is announcing. If it is wrong, the sentence is wrong and no byte on the
radio moved.

**To close it:** one column-aware read of `A7292-4EX-6` around p. 19-4 and 19-5,
confirming the sub-command and its page, and the row cites it like every other.

---
id: HM-OPEN-042
status: open
owner: tim
raised: 2026-08-18
severity: slows
blocks: FACT-003's ladder beyond rung two, which needs a connected radio
refs: FACT-001, FACT-003, HM-DEC-092, HM-DEC-084, src/Hamlet.RadioEngine/Rig/Ic7300Rig.cs
---

The readback that confirms every setting write was waiting for an
acknowledgement the radio does not send, so a write the radio took reported as
unanswered.

**What the code did.** `SetSettingAsync` writes, gets `FB`, then reads the
setting back, because an acknowledgement says the radio understood the frame and
not that the setting moved (HM-DEC-084). That readback was issued with no
expected response command, and with none the dispatcher satisfies the request
only on `FB` or `FA` — while a read is answered with the value frame. **So every
readback timed out.** The write was reported as `NoAnswer`, and the setting had
moved anyway.

**HM-DEC-092 saw this from the other end and attributed it elsewhere.** Five
settings written one evening, all five reported unanswered, at least two actually
in effect: that was read as the link dropping commands, and the unanswered
counters were built. The counters are right and worth having; they were not the
fault.

**What it means for `27 11`.** `scope_output_requested` failed `noanswer` on all
six connects of session `9f9d23eb`. Under this code that is what a **successful**
write looked like as well as a silent one, so **rung one of FACT-003's ladder
was never actually answered** and rung two could not be reached. The readback now
waits for the value frame, and the two outcomes are separate:
`no_answer` is silence, `read_back_disagreed` is the radio saying yes and then
reporting the setting still off.

**What is still unknown, and needs the radio.** Whether `27 11` now confirms.
Nothing in this session is evidence about that (HM-DEC-093), and no session may
report the waterfall working without a nonzero received-frame count from a
connected radio (HM-DEC-093, FACT-003). The next connect answers it in one line
of the record.

---
id: HM-OPEN-041
status: closed
owner: claude
raised: 2026-08-18
closed: 2026-08-19
severity: slows
blocks: nothing; the writes have stopped, but what triggers them has not been seen
refs: HM-DEC-056, HM-DEC-077, src/Hamlet.RadioEngine/Explore/ModeFollowPlan.cs, src/Hamlet.App/ViewModels/MainWindowViewModel.cs
---

Mode follow wrote to the radio eighteen times in one evening, ten of them with
nothing the operator did anywhere near them, and the record cannot say what
recomputed it.

**What was measured.** Session `9f9d23eb`, app 1.9.0, 2026-08-18: eighteen
`mode_followed` events, ten with no `tune_requested` inside three seconds,
including an unbroken run at 20:30:39, :50, :51, :53, :56, :57, :59 and 20:31:02.

**What is understood, and is fixed.** `ModeFollowPlan.Decide` asked one question
before writing: is the radio already in this mode. That question is answered from
`RigState`, where an unread field reads as not-in-that-mode by design
(HM-DEC-056 wants an unknown data setting to be a reason to write). So any tick
that found the mode unread looked like a fresh arrival at a neighborhood, and
every trigger produced another write. The plan now also remembers the last write
the radio **confirmed**, with the frequency it was made at, and refuses to repeat
it. Nothing writes where the old test would have refused, so the memory can only
reduce what goes out, and a band change or the operator's own hand clears it.

**What is not understood.** `ScheduleModeFollow` has two callers, a band change
and the frequency changing, and the frequency handler runs for values the radio
reports as well as for the operator's own tuning. Something moved that value with
the dial standing still — a poll disagreeing with a broadcast, or a value
round-tripping through the clamp — and **that has not been seen**, because seeing
it needs a connected radio and this session had none (HM-DEC-093). The suppression
above means the symptom no longer reaches the transmitter, which also means the
next evening will not show it. `recent_dwell_short` is the instrument to watch:
a dial that is not moving files no near misses, so a run of them with nobody
touching anything names the fault directly.

**A refusal token that named the wrong branch, found beside it and fixed.** At
00:29:23.700 `send_buttons_enabled` carried `reason: "already_transmitting"` with
`readinessState: "OutsidePrivileges"` in the same event. Four states fell through
a catch-all to that token, so a refusal on the operator's license recorded the
radio as busy. Every state names its own branch now and a test proves no two
share a token, which is the whole worth of a stable token under HM-DEC-077: a
session months from now counting refusals by cause was going to be counting the
wrong thing and would have had no way to tell.

**CLOSED 2026-08-19. What recomputed it was the frequency changing, and what was
changing the frequency was the snap-back.**

`ScheduleModeFollow` has exactly two callers: a band change, and `FrequencyHz`
changing by any route, including a reading from the radio. In the build of that
evening a reading older than the operator's own tune dragged the display back and
the next poll moved it forward again, so the number changed twice per tune with
nobody touching anything, and each change restarted the six hundred millisecond
settle. **The one-to-eleven second gaps in the run are what a settle timer does
when it is restarted by a value that will not sit still.**

The instrument this issue named is the confirmation: `recent_dwell_short` fires
from the same handler, so four of them in a session with two tunes is four
frequency changes the operator did not make.

**The repair was already shipped** as `DialGuard` on 2026-08-19: a reading taken
before Hamlet's own tune cannot move the display, so the alternation stops at
source. What was missing was anything asserting the quiet case, and
`ModeFollowRecomputeTests` is that: forty polls reporting the frequency the
display already holds, and nothing recomputes; a stale reading after a tune,
nothing recomputes; a genuine move, exactly one. `ModeFollowReschedules` counts
the asks so the assertion is on the loop rather than on its symptom.

---
id: HM-OPEN-039
status: closed
owner: claude
raised: 2026-08-18
severity: slows
closed: 2026-08-18
blocks: nothing, but HM-DEC-072 and HM-DEC-134 cannot be shown to work
refs: HM-DEC-072, HM-DEC-134, CLAUDE.md §0.0.1, src/Hamlet.RadioEngine/Explore/RecentStation.cs
---

Nothing the recent list does appears in the app's own record, so its rulings
cannot be checked against a live session.

`favorite_saved` is emitted; its sibling emits nothing. There is no event for an
entry being added, for a visit folding into an existing entry under the two
hundred hertz tolerance, for the dwell threshold being met or missed, or for an
entry falling off the end of ten.

**What that cost today.** Session `9f9d23eb`, app 1.9.0, 2026-08-18. Six visits
met HM-DEC-072's twenty-second dwell:

| Arrived (UTC) | Frequency | Dwell |
|---|---|---|
| 20:30:22 | 7.047.00 | 43.5 s |
| 20:31:09 | 7.059.60 | 24.8 s |
| 20:31:34 | 7.030.10 | 35.6 s |
| 20:32:12 | 7.059.50 | 23.9 s |
| 20:32:36 | 7.030.10 | 20.2 s |
| 20:32:56 | 7.059.60 | 218.9 s |

Under HM-DEC-072 those are three places. The operator reported seeing near
duplicates. **Which of the two happened is not in the record, and the whole of
this issue is that both readings survive the evidence.** Dwell times are derived
from `tune_requested` timestamps, which is the arrival of a request and not a
statement that the entry was written.

Wanted, and each is one line: the entry written, with the frequency and whether
it was named; the fold, with both frequencies and the gap, since that is the
one that proves the tolerance; the dwell not met, with how long it fell short,
because a list that stays empty while somebody sits still looks identical to a
list that is broken; and the drop off the end of ten.

§0.0.1 is the standard being applied. A ruling whose behavior leaves no trace
cannot be told apart from its own absence, which is HM-DEC-072 and now
HM-DEC-134 both resting on a claim nobody can check.

**CLOSED 2026-08-18, and closed by measurement rather than by argument.** All
four events are in `AppEvents` and emitted from `MainWindowViewModel.NoteDwell`:
`recent_remembered` with the frequency and whether a station was named,
`recent_folded` with both frequencies and the gap between them,
`recent_dwell_short` with how far short the dial fell before it moved on, and
`recent_dropped` naming the place that fell off the end of ten. `recent_removed`
joins them for HM-DEC-134's own half. **The six dwells above are the test
fixture**, and they now produce three entries and three folds in the record
rather than a silence that reads the same either way.

---
id: HM-OPEN-001
status: closed
owner: tim
raised: 2026-08-12
severity: hard
blocks: solution scaffold — the App project cannot be created without it
closed: 2026-08-12
refs: HM-DEC-011
---

WPF or Avalonia for the UI shell?

| | WPF | Avalonia |
|---|---|---|
| Platform | Windows only | Windows/Linux/macOS |
| Maturity / tooling | Deepest, designer support | Good and improving |
| Tim's familiarity | High (old-school C#) | New |
| Open-source audience | Windows hams only | All — and Linux is common in ham shacks |
| WriteableBitmap waterfall | Native | Equivalent (WriteableBitmap exists; API differs slightly) |

Industry-standard answer for a public open-source ham tool: Avalonia, for the
Linux audience. Fastest-start answer: WPF. Per §0, "faster to start" is not a
reason, but "Tim ships phase 1" has weight too. Tim rules.

---
id: HM-OPEN-002
status: closed
owner: tim
raised: 2026-08-12
severity: slows
blocks: nothing yet; becomes hard when CI-V code is written
closed: 2026-08-14
refs: HM-DEC-049, HM-DEC-005, CLAUDE.md §4
---

Obtain the IC-7300 CI-V reference (the "Full Manual" / CI-V command tables
from Icom) so the command facts in CLAUDE.md §4 can be verified and the cited
pages vendored into data/vendor/.

Everything Claude currently holds about 0x17 (CW send), 0x27 (scope data),
frame format and BCD encoding is general knowledge, marked unverified. Code
must not depend on an unverified command byte. Tim downloads the PDF from
Icom and uploads it to the session; Claude extracts and vendors the cited
sections only.

**CLOSED 2026-08-14 (HM-DEC-049).** Tim supplied the Full Manual and section 19
CONTROL COMMAND was read directly. §4 now carries the verified facts with page
citations, two corrections and one precondition nobody had written down.

**The vendoring half was NOT done, and that is the ruling rather than an
omission.** Icom's terms permit individual use and prohibit redistribution, so
the repository cites pages and carries none of the PDF. §4's "vendor the cited
pages" rule stands for sources that allow it; this one does not, and §2.1 wins.

---
id: HM-OPEN-003
status: open
owner: tim
raised: 2026-08-12
severity: none
blocks: nothing; the app reads most of these itself now
refs: HM-DEC-050, HM-DEC-048
---

Station configuration facts from Tim's PC: the COM port the IC-7300
enumerates as, the exact audio device names ("USB Audio CODEC" variants),
the radio's CI-V baud and CI-V address menu settings, and CW sidetone pitch
setting.

These are config values, not constants. Needed before the first
connect-and-read-frequency test. Device Manager and the radio's SET menu
answer all of them in five minutes at the desk.

**NARROWED 2026-08-15 (HM-DEC-050), severity dropped from `slows` to `none`.**
The first live connection has happened, so this no longer blocks anything, and
the app now answers most of it itself:

- **CW sidetone pitch** is read from the radio (`14 09`) and shown on the
  diagnostics screen. Nobody has to walk over and look.
- **Audio device names** are enumerated and chosen automatically, preferring one
  whose name matches the radio's USB codec, with the operator's own choice
  remembered (HM-DEC-048). A machine with none says so and carries on.
- **CI-V address** is proved by the connection succeeding at all: the probe read
  only answers when the radio, the address and the baud agree.

What is genuinely left is the pair a person still has to supply, because nothing
can be read until they are right:

- **The COM port.** Hamlet lists the ports it can see and the operator picks;
  there is no way to know which one is the radio until something answers on it.
- **CI-V USB baud when it is not Auto.** The radio defaults to Auto (p. 12-11)
  and Hamlet has no way to discover a fixed setting except by failing to
  connect.

Both are answered by connecting once and writing down what worked, which is
configuration rather than a question anybody has to research.

---
id: HM-OPEN-004
status: open
owner: unassigned
raised: 2026-08-12
severity: none
blocks: phase 3 only
---

FT8 decode integration approach: P/Invoke wrap of ft8_lib, or shell out to a
WSJT-X jt9 subprocess?

ft8_lib is small, clean C, designed for embedding; jt9 is the reference
decoder with better weak-signal performance but a process boundary and
version coupling. Both are GPL (HM-DEC-004 already accounts for that).
Decide during phase 3 planning; nothing before then depends on it.

---
id: HM-OPEN-005
status: closed
owner: tim
raised: 2026-08-12
severity: slows
closed: 2026-08-18
refs: src/Hamlet.RadioEngine/Bands/HfBands.cs, data/privileges/us-part97-privileges.json, data/bands/us-neighborhoods.json, CLAUDE.md 0, 0.2.1, HM-DEC-107, HM-DEC-110
---

Move the band plan out of code into a source-marked data file in /data, with
citations (ARRL band plan, FCC Part 97) and per-license-class privileges.

The current BandPlan.cs carries US allocations marked [extrapolated] from
general knowledge. Fine for phase 1 tuning; not fine as the basis for FG-006
band-plan coaching or transmit-privilege warnings, which need cited,
class-aware data. Generate-don't-transcribe applies (§0).

**NARROWED 2026-08-13 (HM-DEC-029).** The privileges half is done:
`data/privileges/us-part97-privileges.json` carries 47 CFR 97.301, 97.305 and
97.307 transcribed from eCFR, cited per row, with its gaps declared as explicit
unknowns. Transmit-privilege warnings now rest on cited data.

What remains is `BandPlan.cs` itself, which still holds three kinds of number
in code:

- **Band edges** (`LowHz`, `HighHz`). Now redundant — the same edges are in the
  privileges file under the Extra class, which by definition reaches every band
  edge. These should be derived from it rather than kept in parallel.
- **CW segment boundaries** (`CwLowHz`, `CwHighHz`). Still [extrapolated].
  These are convention, not regulation, and they do NOT align with the
  privilege boundaries — both encodings are needed and neither derives from the
  other (HM-DEC-029).
- **Jump spots** (`JumpHz`). Editorial: QRP watering holes and activity
  conventions. A citation would be an ARRL band plan or a club convention, not
  a regulation.

So this stays open at severity `none`, now meaning: derive the band edges from
the cited data, and give the conventions a source mark of their own kind.

**NARROWED AGAIN 2026-08-14 (HM-DEC-054).** The neighborhood conventions are
now cited data in `data/bands/us-neighborhoods.json`, with the ARRL Considerate
Operator's Frequency Guide, WSJT-X's shipped frequency table, the JS8Call user
guide, the 070 Club's PSK31 list and QRP ARCI's centers of activity on the rows
that use them. The map derives its data-against-phone boundary from the
privileges file rather than carrying a copy.

What remains in `BandPlan.cs` and is still `[extrapolated]`:

- **Band edges** (`LowHz`, `HighHz`). Unchanged from above: derivable from the
  privileges file under the Extra class and still kept in parallel.
- **CW segment boundaries** (`CwLowHz`, `CwHighHz`). Now used by less than they
  were, since the map no longer builds itself from them, but they still drive
  the dial tape's "inside the CW segment" line.
- **Jump spots** (`JumpHz`). Now demonstrably wrong in at least one place: 20 m
  jumps to 14.030 and QRP ARCI puts the 20 m center of activity at 14.060. The
  neighborhood file has cited jump spots per block, so a band button could take
  its landing place from there instead of carrying its own number.

**MEASURED 2026-08-17, AND THE SEVERITY GOES UP.** Raised from `none` to
`slows` and the owner from `unassigned` to `tim`, because this is now load
bearing for a feature that moves the operator's dial: §0.2.1 forbids
frequencies asserted from a model's memory, so the scanner was built around
`BandPlan` rather than on it and its segments come from
`data/bands/us-neighborhoods.json` instead. Two band plans in one tree, one
cited and one not, is the state §0 exists to prevent, and the uncited one has
the friendlier name.

**Two of the three kinds of number are provably derivable and the third is
not.** Measured against the cited files rather than argued about:

- **Band edges: all seven match exactly.** The union of the Extra class ranges
  in `data/privileges/us-part97-privileges.json`, cited to `97.301(b)`, gives
  `LowHz` and `HighHz` for every band. 80 m is the CFR's 80 m and 75 m rows
  together, which is the only join needed.
- **CW segments: all seven match exactly.** The union of the ranges carrying
  `Data` in the same file, cited to `97.305(c)`, gives `CwLowHz` and
  `CwHighHz` for every band, down to the hertz. 40 m needs two rows joined,
  `(c)(3)(iv)` and `(c)(3)(vi)`, because the phone segment overlaps the first.
  This corrects the note above: they were thought not to derive from the
  privileges data, and they do.
- **Jump spots do not derive, and the reason is that a rule has to be chosen.**
  Five of the seven are exactly a "CW main street" block's `jumpHz` in the
  neighborhood file; 40 m is the QRP watering hole's rather than main street's;
  and **30 m matches nothing cited at all** — it lands on 10.110 where the
  blocks are 10.103, 10.106 and 10.120.

The neighborhood file on its own does **not** cover the CW segments and cannot
be made to. Its Morse rows fall short at the top of every band, by 10 kHz on
17 m up to 230 kHz on 10 m, and 40 m has a hole in the middle between 7.040
and 7.050. That is not a defect in it: those rows are places somebody
published a convention for, and the space between belongs to nobody
(HM-DEC-054). The CW segment is a regulatory boundary and its source is the
privileges file.

**What is needed is one ruling, on the jump spots.** At least three rules are
defensible and they land in different places: the first "CW main street"
block, the QRP watering hole (which is what the note above argues for on 20 m,
against QRP ARCI's 14.060), or keeping the current numbers and citing them as
editorial. Whichever is taken changes where a band button lands on between
three and seven bands, which is a trade-off between cited data and the
operator's muscle memory, and §12.1 puts that with Tim.

**CLOSED 2026-08-18 (HM-DEC-110).** `BandPlan` is deleted and `HfBands`
replaces it, deriving every number from a citation. The migration ran exactly
as the measurement above said it would.

**AND THE CORRECTION ABOVE BELONGS IN THE RECORD RATHER THAN BEING QUIETLY
DROPPED.** The 2026-08-14 entry said the CW segment boundaries are convention
rather than regulation and do not align with the privilege boundaries. That was
wrong. They are the union of the ranges carrying data in 47 CFR 97.305(c) and
they align to the hertz on all seven bands. Two of those rows say "Entire band"
rather than a range, 80 m and 30 m, and expanding them from 97.301's own edges
is what makes them look like conventions when they are not.

**The cited data was verified against the regulation itself before anything
re-pointed to it** (CLAUDE.md 4), from the eCFR versioner API for title 47 as of
2026-08-01 rather than from the file that quotes it. §97.301(b) gave every band
edge and §97.305(c) every data range, and all fourteen numbers matched. The
column-awareness that section insists on earned its keep twice: 97.301's tables
carry ITU Regions 1, 2 and 3 side by side and the United States is Region 2, so
reading Region 1 would have given 40 m as 7.000 to 7.200 and 75 m as 3.600 to
3.800; and a naive search for paragraph (b) lands first on a footnote reference
inside a table cell.

What moved: 40 m's landing spot from 7.030 to 7.028, and 30 m's from 10.110 —
which matched no cited source at all — to 10.103. The other five were already
the "CW main street" block they now derive from.

---
id: HM-OPEN-006
status: open
owner: tim
raised: 2026-08-14
severity: none
refs: FG-002, ONBOARDING.md ONB-C04, HM-DEC-058, src/Hamlet.RadioEngine/Explore/SpotRankWeights.cs
---

Hamlet has never asked the operator what Morse speed they can copy, so the spot
ranking may describe a station's sending speed and may not claim any speed suits
this person.

The ranking weighs sending speed where the source reports it, which RBN does.
What it cannot do is match that figure against the operator, because there is no
figure to match it against. A card reading "15 WPM, slow enough for you" would
be a confident match against a number nobody has ever measured, which is exactly
what §0.0 forbids, and it would be wrong in the direction that costs most: it
would send somebody to a contact they cannot make and let them conclude the
fault is theirs.

So the copy is descriptive and the preference in `SpotRankWeights` is a fact
about Morse rather than about this person: slower sending is easier for anybody
still learning, which is why the slow-speed clubs exist. `SpotRankingTests`
sweeps the reason lines for the phrasings that would cross back over.

What closes it is ONB-C04, which is the onboarding step that finds out, and its
own note says the honest form is probably a listening exercise rather than a
question: somebody who has never made a contact does not know what speed they
can copy either, and asking them to type a number invites a guess. FG-002 is the
other half, since a copy speed Hamlet knows is what turns the Elmer mode's
practice into something aimed at where this person actually is.

**Update 2026-08-14 (HM-DEC-066): the setting now exists and this stays open.**
The operator states a Morse speed in Settings, defaulting to 13, and the ranking
reads it. That is the weaker half of the answer. A stated preference is not a
measured ability, so what the app gained is permission to compare two stated
numbers and say a station is far over the one in the settings. It gained no
permission to say anybody can or cannot copy something, and `CopySpeedTests`
sweeps the composed card text for every phrasing that would.

What still closes this is ONB-C04, for the reason its own note gives: somebody
who has never made a contact does not know what speed they can copy either, and
asking them to type a number invites a guess. The setting takes an answer; the
listening exercise finds one out.

Severity `none`: the ranking works without it and says nothing untrue. It stays
open because the day somebody adds a speed filter without noticing this is the
day the app starts making a claim it cannot support. Nothing is filtered today
and a test holds that too.

---
id: HM-OPEN-007
status: open
owner: tim
raised: 2026-08-14
severity: none
refs: HM-DEC-060, HM-DEC-054, src/Hamlet.RadioEngine/Explore/Favorite.cs
---

Two questions about favorites that HM-DEC-060 deliberately did not answer.

**Do favorites ever sync to the radio's own memory channels?** The IC-7300 holds
ninety-nine of them and they survive being unplugged from the computer, which is
the one thing Hamlet's list cannot do. Writing to them would make a favorite
reachable from the radio's own front panel on a day the PC is switched off, which
is a real benefit to somebody who operates both ways.

Against it: memory channels are somebody's own, they may already hold things that
matter, and a program that quietly rewrote ninety-nine of them would be
unforgivable. If this is ever built it is one-way, explicit, per favorite, and it
says which channel it is about to overwrite before it does. It also needs its own
CI-V verification pass, since nothing about the memory commands has been read
from the manual yet.

**What happens to a favorite whose neighborhood changed underneath it?** A
favorite records what the map said when it was saved. The map is cited data now
and it will be corrected as sources are re-read (HM-DEC-054), so a favorite saved
as "14.070, PSK31 ribbons" could later sit in a block the file calls something
else. Three options, none obviously right: leave the saved text alone as a record
of what was true then, re-derive it every time it is shown, or show both and let
the operator notice. Leaving it alone is what the code does today, because it is
the only one of the three that cannot surprise anybody, and that is a default
rather than a decision.

Severity `none`: favorites work, nothing is wrong, and neither question has to be
answered before somebody uses them.

---
id: HM-OPEN-008
status: open
owner: unassigned
raised: 2026-08-14
severity: none
refs: HM-DEC-069, IC-7300 Full Manual p. 12-9 (publication A7292-4EX-5)
---

The IC-7300 will send its decoded RTTY out the USB port, and the manual never
says what those bytes look like.

It states that the setting exists, that "an RTTY decoded signal is output," and
that the rate is 4800, 9600, 19200 or 38400 bps with 9600 the default. It does
not say whether the characters are ASCII, what marks the end of a line, whether
anything frames or brackets the text, or how the decode screen's own display maps
onto what leaves the port. A read column-aware over the whole manual found no
fourth statement about it.

So a decoder written against it today would be guessing, and dressing a guess as
decoded text is what §0.0 exists to forbid.

What would close it is an observation rather than a document: setting USB Serial
Function to RTTY Decode, tuning an RTTY signal, and capturing the port. That
costs rig control for as long as it runs (HM-DEC-069), so it is an experiment
somebody chooses to do rather than something the app can find out on its own.

**Update 2026-08-14: open, and dormant.** Tim has ruled RTTY off the list
altogether and the thinking moved to FG-012. Nothing is waiting on this: if the
mode ever returns, the route recorded there is Hamlet demodulating the audio the
way it already does Morse, and that route never reads this port at all.

Severity `none`: nothing is blocked. HM-DEC-069 already rules that the mode is
not built, and for a reason this answer would not change on its own.

---
id: HM-OPEN-009
status: open
owner: tim
raised: 2026-08-15
severity: none
refs: HM-DEC-074, HM-DEC-049, src/Hamlet.RadioEngine/Cw/TransmitReadiness.cs
---

Holding TRANSMIT down is one of the three ways a command `17` message reaches the
air, and Hamlet refuses to send while the radio reports it is transmitting.

Footnote 2 on p. 19-7 says a CW message sent with `17` is transmitted when
TRANSMIT is on, **or** an external TX switch is on, **or** break-in is on.
`TransmitReadiness` returns `AlreadyTransmitting` and refuses whenever the radio
reports transmit status on, which closes off the first of those three.

The refusal is in the conservative direction: nothing goes out unexpectedly, and
break-in is the ordinary path for keyer sends and the one the panel now names.
So this costs an operator who prefers to hold the transmitter on himself, and it
costs nobody a signal they did not ask for.

Left alone deliberately on 2026-08-15 rather than fixed, because loosening a
transmit precondition hours before a live contact is not a change worth making
against a benefit this small (§0.2). What it needs is a decision about whether
Hamlet should distinguish "transmitting because the operator is holding it on",
which is permission, from "transmitting because a send is already in flight",
which is a reason to wait. The rig state model reads one flag for both.

**Update 2026-08-15 (HM-DEC-077): the refusal is now visible, which changes what
this costs.** Transmit status is checked before mode and before break-in, so it
refuses ahead of both, and until now nothing recorded that it had. Every readiness
evaluation now carries the transmit-status reading with its provenance and age, so
a session where this fired can be told from one where it did not, and it is one of
the things the next file will settle about the greyed-out buttons.

The ruling is unchanged and the gate is not loosened. What was missing was never
the strictness, it was the silence.

Severity `none`: the ordinary path works and the refusal explains itself.

---
id: HM-OPEN-010
status: open
owner: unassigned
raised: 2026-08-15
severity: slows
refs: HM-DEC-075, HM-DEC-038, FG-008
---

"Did anybody hear me" cannot say how far his signal went, because Hamlet has no
skimmer locations.

The reports carry the receiver's callsign, the signal-to-noise it measured and
the speed it read, which is what the RBN line format states. What would make the
panel land is the distance: "19 dB" means nothing to a newcomer and "your signal
reached Nevada, 2,050 miles" is the thing he would remember for the rest of his
life.

The obstacle is a ruling rather than an oversight. HM-DEC-038 says no grid means
no distance anywhere, and names this exact case: a callsign says where a license
was issued and not where its owner is standing, and stacking that guess under a
figure in miles would dress it as a measurement. So the prefix cannot be turned
into a location, and there is nothing else in the feed to use.

What closes it is a **cited file of skimmer locations under `data/`**, with a
source mark on every row in the shape `data/bands/` and `data/privileges/`
already use (§4). RBN's own node list is the obvious candidate and it was not
verified in this session. Skimmers that are not in the file get no distance,
exactly as a spot with no grid gets none today.

Severity `slows`: the panel works and says only true things, and it is doing half
of what it exists for.

---
id: HM-OPEN-011
status: open
owner: tim
raised: 2026-08-17
severity: slows
blocks: the real-signal regression corpus, and confirmation that HM-DEC-090 fixed the reported fault
refs: HM-DEC-090, HM-DEC-088
---

The three real captures HM-DEC-090 was written from are not in the repository.

The brief of 2026-08-17 described `cw-2026-08-16-225822`, `-225835` and
`-233446`, with hashes, tone frequencies and measured levels, and asked for all
of them to be committed as permanent regression fixtures. **They were never on
the machine the session ran on.** `%AppData%\Hamlet\captures` did not exist and a
search of the user profile and the repository found nothing.

Everything in HM-DEC-090 was therefore measured against synthesized audio built
to reproduce the one property those captures demonstrate: a strong narrow tone
present for a small fraction of the recording. That is a faithful stand-in and it
is not the evidence.

What is needed: the three WAV files and their sidecars, copied into
`tests/fixtures/cw/`. Once they are there, the decoder can be run against the
real thing and the claim that it now finds a tone near 627 Hz and 595 Hz can be
stated as a measurement rather than as a reasonable expectation. §2.1 makes an
off-air recording Tim's to review before it ships in a public repository, which
is the other reason this cannot be done without him.

---
id: HM-OPEN-012
status: open
owner: claude
raised: 2026-08-17
severity: slows
blocks: reading a real station, which is what the application is for
refs: HM-DEC-091, HM-DEC-090, HM-DEC-048
---

The keying gate's peak tracker cannot survive a station that keys five percent of
the time, and the fix that works breaks the one guarantee that cannot be traded.

**The mechanism, measured on `tests/fixtures/cw/captured`.** `CwGate` places its
threshold below a tracked peak that follows a signal down over a couple of
seconds, so a fade cannot strand it above the signal (HM-DEC-048). A station
answering a call sends short bursts seconds apart. Between them the peak decays
the whole way to the noise, `PeakDb - NoiseFloorDb` collapses to about eight
decibels against a `MinimumSpreadDb` of ten, and the gate stops deciding on a
signal that the narrowband measurement puts twenty-eight decibels above the band.
With the threshold that low the key also stays down through the gaps: eleven
seconds of key-down were measured in a recording containing roughly one and a
half.

It is the same duty-cycle fault HM-DEC-090 fixed in the reported ratio and the
located pitch, one layer further down.

**The fix that works.** Build the threshold from the held narrowband figure
rather than from the tracked peak: `NoiseFloorDb + heldSpread - drop`, with
`HasSignal` reading the same held figure. Measured:

- `cw-2026-08-17-013347`: one unreadable character becomes `I■E■N`
- `cw-2026-08-17-013622`: nothing becomes `■EI`
- key-down falls from 11.2 s to 7.1 s, marks from 138 to 72
- synthetic sensitivity improves from −4.0 dB to −5.0 dB

**Why it is not shipped.** It makes the decoder confidently wrong on
`fading-18wpm`, failing `NothingTheDecoderWasSureOfIsWrong`. A held peak is the
right answer for deciding whether a tone exists and the wrong one for deciding
where the threshold goes, because after a fade it strands the threshold above the
signal, which is exactly what the tracked peak was designed to prevent.

**Three narrower variants were tried and none is both safe and useful.** Falling
only while the key is down: two fade tests still fail. Falling normally unless
the held figure says a tone is still present: the held figure stays high through
a five-second fade, so it does not discriminate. Holding only once the power is
within six decibels of the noise: one fade test still fails. Holding only once
the tracked spread has already collapsed past `MinimumSpreadDb`: everything
passes and the real captures are unchanged, so it rescues nothing.

**What is probably needed.** The gate wants a threshold whose memory of the
signal is separate from its memory of the silence, which is the same shape of
answer as HM-DEC-090's held peak but applied to marks rather than to
measurements. Something like a peak over the last N *marks* rather than over
time. Whatever is tried, `fading-18wpm` and the two captures now fail in opposite
directions, so the corpus can tell a real fix from a trade.

---
id: HM-OPEN-013
status: closed
owner: tim
raised: 2026-08-17
closed: 2026-08-17
severity: slows
blocks: naming the CI-V USB Port setting as a reading rather than as a candidate
refs: HM-DEC-092, HM-DEC-093, HM-DEC-071, §4
---

**CLOSED 2026-08-17.** Tim supplied the citation: `1A 05 0074`, Full Manual
p. 19-5, "Send/read the CI-V USB port setting (00=Link to [REMOTE], 01=Unlink to
[REMOTE]) (Read only)". Recorded as FACT-002 in `SHACK_FACTS.md` and added to the
rig state model (HM-DEC-093). It is read so the precondition is a measurement and
never so that anybody is asked to go and look at it.

Is `1A 05 0074` the CI-V USB Port setting, and on which page of `A7292-4EX-6`?

The brief of 2026-08-17 states that `1A 05 0074` reads it, `00=Link to [REMOTE],
01=Unlink from [REMOTE]`, and asked for it to be added to the rig state model
with its citation. **It has not been added, because §4 requires a page number
from a column-aware read of the settled edition and this session had no access to
the manual.**

That discipline is not ceremony here. The command table is two columns, a
flattened read is what put the CW pitch on `14 08` instead of `14 09`, and that
error survived for weeks and would have moved somebody's passband while trying to
read a pitch (HM-DEC-050, HM-DEC-071). A sub-command taken on trust is exactly
the same shape of mistake.

What is needed: the row confirmed against `A7292-4EX-6` with a column-aware
extraction, and its page. It is almost certainly in the `1A 05` settings block
around pp. 19-4 to 19-6.

**What it unlocks.** The scope's data output has two documented preconditions
(p. 19-7, footnote 4). Hamlet knows the baud rate because it opened the port
itself. With this row it would know the other, and the refusal message could name
which condition failed as a reading rather than offering the remaining candidate
as something left to check (HM-DEC-092).

---
id: HM-OPEN-014
status: open
owner: claude
raised: 2026-08-17
severity: none
refs: HM-DEC-093, §8
---

`TheDecoderAggregationDoesNotAllocatePerCharacter` fails under concurrent load.

Seen once on 2026-08-17 while two `dotnet test` processes were running at the
same time, and passing on every isolated run and on three consecutive clean full
runs afterwards. It measures allocation with `GC.GetAllocatedBytesForCurrentThread`
and asserts a ceiling, which is a real and worthwhile property (§8: the decoder's
own record may not allocate per character) measured in a way that another busy
process can disturb.

Not urgent and not ignorable: it will flake in CI on a shared runner, and a
guard that cries wolf is one somebody eventually reruns without reading. Worth
either widening the ceiling with a stated margin or forcing the test onto its own
xUnit collection so nothing runs beside it.

---
id: HM-OPEN-015
status: open
owner: tim
raised: 2026-08-17
severity: slows
blocks: items 3, 3b and 4 of the 2026-08-17 work order
refs: HM-DEC-094, HM-DEC-090
---

The decoder work in the 2026-08-17 brief cannot start: three of its five
captures and both reference documents are absent from this machine.

The brief cites `CW_RECEIVE_BRIEF.md` and `cwdecoder.py` for the validated
receive chain, and names five captures. Present: `cw-2026-08-17-013347` and
`cw-2026-08-17-013622`. **Absent: the 22:58 pair, the 13:47 interference
capture, the 23:26 group, and both documents.**

What is blocked, and why each needs what is missing:

- **Item 3, the tone detector's frequency.** The comparison table covers four
  captures and two of them are not here. A detector tuned against the two
  present ones would be tuned against a quarter of the evidence.
- **Item 3b, the two-stage Goertzel chain.** The reference implementation and
  its measured parameters are in `cwdecoder.py` and `CW_RECEIVE_BRIEF.md`.
  Reimplementing from the brief's summary would be guessing at the numbers that
  matter, which is what the 20 Hz ENBW figure exists to prevent.
- **Item 4, interference.** The 501 Hz carrier lives in the 13:47 capture. There
  is nothing here to detect it in, and a detector for a thing nobody can
  reproduce is untestable by construction.

The brief's own warning applies and is worth repeating: the operator heard CW in
the 13:47 capture that independent analysis could not find. Human copy at low
signal-to-noise beats automatic detection, and an analysis finding nothing is not
evidence that nothing is there.

---
id: HM-OPEN-016
status: open
owner: claude
raised: 2026-08-17
severity: hard
blocks: merging feature/honest-cw-detection, and sessions 2 and 3 of the batch brief
refs: HM-DEC-095
---

The keying-structure detector regresses eleven tests against synthesized
fixtures, and must not merge until they pass or are shown to be wrong.

Nothing here is a real-signal failure. Every one is a synthetic fixture, and
the common cause is architectural: the old tracker retuned to the loudest bin
five times a second, which is perfect for one clean strong tone and wrong on
every real recording. The new survey wants three seconds of keying evidence
and two agreeing readings before it moves, which is right on the air and slow
on a fixture that lasts eight seconds.

| Test | What it does now |
|---|---|
| `ASignalAtTheWrongPitchIsStillFound` (400, 875 Hz) | `■ DE W1AW K` — loses the opening character to acquisition |
| `ASignalAtTheWrongPitchIsStillFound` (500, 750 Hz) | `■ B ■AW K` — worse, and `B` is a wrong character rather than a placeholder |
| `ACleanSignalDecodesExactly` (25 wpm) | fails; 12 and 18 pass |
| `TheCleanRecordingsDecodeExactly` / `EveryRecordingGivesBackTheShareItShould` (clean-25wpm) | as above |
| `TheSpeedEstimateFollowsAChangeWithinAFewCharacters` | speed adaptation across a change |
| `AFadingSignalComesBackRatherThanStayingDead` | fade recovery |
| `TheDecoderReadsAsFarDownAsItDidBefore` | reads to −2 dB and below, but the 17 and 18 dB rows are worse than the 10 dB row |
| `CwTerminalTests.ClearingTheTranscriptLeavesTheDecoderAlone` (app) | transcript content after a clear |

**The sensitivity one is the most interesting and should be read before the
others.** The decoder still returns better than half the characters correct at
minus two decibels. What broke is the top of the range: eighteen decibels out of
the noise returns a third right and a third wrong, which is worse than the same
decoder manages at ten. A strong signal failing where a weak one succeeds is not
a sensitivity problem, it is something firing on strong signals that does not
fire on weak ones, and the two candidates already found and fixed in that family
were the window switching without hysteresis at eighteen words a minute and the
speed being discarded whenever the tracker moved.

**The 500 and 750 Hz cases deserve their own look.** Those two produce a wrong
letter where 400 and 875 produce a placeholder, and they are the two nearest the
600 Hz starting pitch, which suggests the fine bank is being left straddling the
signal rather than moved onto it.

What must not be done to close this: loosening the separation limit, the
confirmation rule, or the plausibility bounds. Those are what stop a carrier
being announced as a station, and every one of them was set from a measurement
with margin on both sides (HM-DEC-095).

---

**ATTRIBUTED 2026-08-18, and the count is nine rather than eleven.** The two
`clean-25wpm` rows retired with that fixture. Each remaining failure was tested
rather than reasoned about, by giving the decoder a run-up of Morse before the
message under test and seeing whether the message then decoded. The theory in
the paragraph above says it should, and for six of the nine it does.

**SIX ARE THE FIXTURE, and all six are the same fixture fault: the signal is
too short for a detector that wants three seconds of keying before it moves.**

| Test | Bare | With a run-up |
|---|---|---|
| wrong pitch, 500 Hz | `■■EIW K` | `CQ DE W1AW K`, exactly |
| wrong pitch, 750 Hz | `■ ■ ■ ■ AW K` | `CQ DE W1AW K`, exactly |
| wrong pitch, 875 Hz | `■ DE W1AW K` | `CQ DE W1AW K`, exactly |
| clean, 25 wpm | `CQ D■ W1AW K` | `CQ DE W1AW K`, exactly |
| fade recovery | 0 letters in the last third | 7, against the 3 it asks for |
| speed after a change | 10 characters, final 24 wpm | 10 characters, final 24 wpm |

**The pitch is found correctly in every one of those**, to the hertz: asked to
start at 600 and given 400, 500, 750 or 875, the tracker lands on exactly the
right number. The test that fails is the text, not the pitch it is named for,
and what is lost is the characters that arrive while the detector is still
gathering its evidence.

**The speed one is not even that.** Its final estimate is 24 words a minute,
inside the 23 to 27 the test demands, and exactly ten characters arrive after
the change. The test then takes `Skip(10)` and asserts the remainder is not
empty, so it fails on an off-by-one in its own margin rather than on anything
the decoder did.

**THREE ARE HAMLET, and they are two distinct faults.**

- **`ASignalAtTheWrongPitchIsStillFound` at 400 Hz** is the only pitch that a
  longer signal does not fix. With twelve groups of run-up it still returns
  `■V VVV VVE ■ ■V VVV VVV VVV VVE ■ ■V ■ KB■ K`, breaking down and
  re-acquiring over and over. The tracker reports 400 Hz correctly throughout,
  so it finds the pitch and will not hold it.
- **`ClearingTheTranscriptLeavesTheDecoderAlone`** is the same shape from the
  other end. It runs at 12 words a minute at the expected pitch, where the bare
  fixture decodes perfectly, and it feeds fourteen seconds of a repeating
  message. Given a run-up, 12 wpm degrades from exact to `CQ D■ W1AW K`. **A
  longer signal decoding worse than a short one** is the observation
  HM-OPEN-016 already flagged as the interesting one, and this is a second
  instance of it away from the sensitivity sweep.
- **`ItGoesQuietRatherThanInventingLettersInTheNoise` is a ruling that was never
  built**, and it needs one more ruling before it can be. See below.

---

**THE SENSITIVITY ONE IS A SEPARATE PROBLEM AND IS NOT A REGRESSION AT ALL.**

The sweep reproduces HM-DEC-097's own published figures: perfect from 18 dB
down to 1 dB, and at minus two decibels a full message of which 0.44 is
invented. That ruling says the decoder **refuses below 0 dB** rather than
copying into the band where it is half wrong. Nothing in the decoder does that.
There is no SNR floor: the streaming pass gates on coherence and a plausible
speed, and the settled pass on six decibels of contrast, and neither is the
floor the ruling describes.

**And it cannot simply be added, because the ruling is stated in a unit the
decoder cannot measure.** HM-DEC-097's decibels are the broadband ratio the
fixture was generated at. The decoder measures inside a narrow tone filter and
reads about seventeen decibels higher for the same audio:

| Generated | What the decoder calls its own margin |
|---|---|
| 12.0 dB | 28.8 to 31.0 |
| 0.0 dB | 17.2 to 19.0 |
| −2.0 dB | 15.3 to 17.1 |
| −5.0 dB | 7.6 to 14.4 |

So implementing the floor means choosing what the decoder's own margin
corresponds to nought decibels broadband. That number decides what the display
asserts and is not a session's to pick (§12.1). The proposal is in the
2026-08-18 `OUTPUT.md`.

**Nothing was loosened to make any of this pass**, and no bound was moved. The
six fixture cases stay red until their fixtures are rebuilt long enough for the
detector, which is generator work rather than decoder work.


---
id: HM-OPEN-017
status: open
owner: tim
raised: 2026-08-17
severity: hard
blocks: finishing session 1 of the batch brief
refs: HM-OPEN-016, HM-DEC-095, HM-DEC-048, CW_RECEIVE_BRIEF.md, cwdecoder.py
---

The validated reference decodes in two passes over a whole recording and
Hamlet decodes in one pass as the audio arrives. Which of those Hamlet is
supposed to be is a ruling nobody has made.

`CW_RECEIVE_BRIEF.md` says to port the reference's behavior and not its
structure. Three attempts at that this session each made the real recording
worse, and the reason is that the behavior is not separable from the
structure:

**The reference fits the element clock and then goes back and re-reads the
whole recording with it.** `run()` de-glitches at twenty milliseconds, extracts
the runs, fits the clock from them, then de-glitches again at four tenths of a
dit and extracts every run in the recording a second time before a single
character is decoded. Its gate does the same thing at a coarser grain: it walks
the entire envelope in overlapping three-second blocks and fits a threshold to
each before any of them is used.

**Hamlet's decoder cannot do that and still be Hamlet.** It measures one hop at
a time, commits each element as it ends, and emits characters while the operator
watches. There is no second pass available, because the second pass would have
to run over audio that has already been shown to somebody. Everything Hamlet
holds back is latency on a live screen.

Measured this session, grafting the reference's pieces onto the streaming chain
one at a time:

| Change | Capture 1 (`013347`) |
|---|---|
| Start of session | `■ ■` — two characters |
| Fine bank read whole, loudest bin per hop | `■   ■W■RR ■` — seven characters |
| Plus the reference's clustering gate | `W■■` — three characters |
| Reference decoder itself, batch | `▯ ▯ ▯ ▯ ▯ ▯ MVRRVA3VRR`, confidence 0.74 to 1.00 |

The middle row is kept. The clustering gate is reverted, and it is not that the
gate is wrong: it is the right gate for a decoder that can fit a threshold to a
block and then apply it to that same block, and the wrong one for a decoder that
has to answer before it has heard the block.

**Three ways out, and the choice is not Claude's:**

- **Decode twice.** Keep the streaming pass for what is on screen now, and run a
  second, batch pass over the last half minute whenever the tap has it, revising
  the transcript behind the cursor. Honest about what it is doing and the most
  work; it also means characters change after they are displayed, which is its
  own §0.0 question.
- **Delay the display.** Hold everything for three seconds and decode the block
  that has just closed. Simple, matches the reference exactly, and puts a
  three-second lag on the one screen where the operator is trying to keep up with
  a live contact.
- **Accept the streaming approximation.** Take what a single pass can do, which
  today is about seven characters out of eleven with the rest as placeholders,
  and say so on screen. Nothing here breaks §0.0 — every character it will not
  stand behind is already a placeholder — but it does not meet the brief's own
  definition of done.

**What is not in doubt** is that the reference is right about this audio and
Hamlet is not yet. Its answer, `MVRRVA3VRR` at high confidence, matches the
independent hand analysis, and it is what the operator needs on the evening he
uses this.

---
id: HM-OPEN-018
status: open
owner: claude
raised: 2026-08-17
severity: slows
refs: HM-OPEN-016, HM-DEC-095, HM-DEC-048
---

The synthesized fixtures have no noise floor, which makes them unrepresentative
of every real receiver, and the reference decoder scores zero on all of them.

Run `cwdecoder.py` against this repository's own fixtures and it decodes nothing
at all:

| Fixture | What the reference does |
|---|---|
| `clean-12wpm` | active 20%, no clock, emits nothing |
| `clean-18wpm` | active 11%, no clock, emits nothing |
| `clean-25wpm` | **active 0%**, no tone found at all |
| `prosigns-18wpm` | active 10%, no clock, emits nothing |

The cause is the same one that cost this session an afternoon. Those fixtures
are tone-or-silence: between elements the samples are exact digital zero, which
measures about minus two hundred and forty decibels. Any transmit-mute guard
reading a level that low as "the receiver is muted" blocks the gaps between
every element, and there is nothing left to decode. The reference has no lower
bound and blocks all of them. Hamlet now has one at minus ninety, measured from
the real captures where the mutes bottom out around minus eighty-two, and passes
the ones the reference fails.

**A real receiver never hands over digital silence.** There is always band noise,
which is why `noisy-18wpm` and `fading-18wpm` are unaffected and why every
failure in HM-OPEN-016 is against a noiseless fixture. The fixtures encode an
assumption about the audio path that the audio path does not have.

`CW_RECEIVE_BRIEF.md` §4 anticipates this and specifies a replacement recipe:
noise shaped to a 500 Hz passband, 3 dB in-passband SNR, two-path QSB, an
interfering carrier, and a preamble of QSK-style mutes **at minus ninety
dBFS** rather than at zero. Building it is a session's work on its own and it
would replace, not join, the noiseless fixtures.

Recorded rather than acted on. Making failing tests pass by rewriting their
fixtures is exactly the move that deserves suspicion, and the case for it here
rests on a measurement anybody can repeat: run the reference against them.

---
id: HM-OPEN-019
status: open
owner: tim
raised: 2026-08-17
severity: slows
refs: HM-OPEN-018, HM-DEC-097, FIXTURE_BRIEF.md
---

Phase 6's retirement assessment ran and **nothing qualified**, so both fixture
sets stay in place.

`FIXTURE_BRIEF.md` phase 6 asks for superseded fixtures to be retired one at a
time with a reason each, and names leaving both sets in place as the safe
state. That is where this landed, and the reasoning is worth keeping so the
next session does not redo it:

| Old fixture | Tests | Retired? | Reason |
|---|---|---|---|
| `clean-12wpm` | all pass | no | Passing. Retiring it removes coverage and gains nothing |
| `clean-18wpm` | all pass | no | Passing |
| `prosigns-18wpm` | all pass | no | Passing, and the new `prosigns-*` set does not yet read well enough to replace it |
| `noisy-18wpm` | all pass | no | Passing |
| `fading-18wpm` | all pass | no | Passing |
| `interference-18wpm` | all pass | no | Passing |
| `clean-25wpm` | 2 fail | **no** | The only twenty-five words a minute coverage in the repository. The rebuilt suite is at twelve, so retiring this deletes the fast-fist case rather than replacing it |

**The one that fails is the one with no replacement**, which is the shape that
makes retirement destroy evidence rather than tidy up. A twenty-five word a
minute fixture on realistic audio would close it, and the measurement to do
that first is already in `CwAdjudicationTests`: at that speed Hamlet reads
`■ALL N0CALL K E` off a realistic signal against nothing at all off the
noiseless one, so the scenario is real and the fixture is what was wrong.

---
id: HM-OPEN-020
status: open
owner: tim
raised: 2026-08-17
severity: slows
refs: HM-OPEN-018, cwdecoder.py, CW_RECEIVE_BRIEF.md
---

The reference chain measures every mark about twenty-five milliseconds long,
and at high contrast that pushes a real fist below its own ratio floor.

Measured across the rebuilt fixtures, on the fist recorded off the air — dit
105 ms, dah 283 ms, a true ratio of **2.70**:

| Gate contrast | Measured dit | Measured dah | Ratio | Read? |
|---|---|---|---|---|
| 10 dB | 109 | 295 | 2.70 | yes |
| 13 dB | 112 | 294 | 2.63 | partly |
| 22 dB | 128 | 305 | **2.39** | **refused** |

The cause is arithmetic rather than mysterious. A twenty hertz detection
bandwidth needs a fifty millisecond window, and a window that long smears each
keyed edge over about the same. The gate crosses its threshold early on the
rise and late on the fall, so every mark measures long by roughly a constant,
and adding a constant to both lengths compresses their ratio. The stronger the
signal, the lower the threshold sits relative to the peak, and the earlier it
crosses.

`cwdecoder.py` refuses any clock outside 2.5 to 3.8, so **it refuses at fifteen
decibels a fist it reads perfectly at zero**. Three rebuilt fixtures are held
out of the phase 4 gate for this and none of them was edited to get round it:
`tightfist-easy`, `tightfist-working`, `qsk-preamble`.

This matters beyond the fixtures. `FIXTURE_BRIEF.md` phase 4 says a fixture the
reference cannot decode is a bad fixture rather than a Hamlet failure, and here
**the fixture is a measurement taken off the air and the floor is what fails**.
The rule is right about the common case and this is the case it does not cover.

Two things worth settling, neither of them Claude's:

- whether the 2.5 floor should be widened, or the bias corrected before the
  ratio is taken, in Hamlet's own clock fit — which uses the same floor
  (`CwToneSurvey.MinimumRatio`) and will meet the same wall;
- whether a held-out list is the right shape for phase 4's exception, or
  whether the gate should record a reason per fixture instead.

A separate finding from the same work, recorded so it is not rediscovered:
**five dahs in a row do not survive a tight fist.** `N0CALL` contains `0`, and
at sixty-five millisecond gaps read through a fifty millisecond window those
five dahs merge into a single mark of about one and two thirds of a second,
which dominates the clock fit and collapses it. The reference read
`K W BG EN` out of `N0CALL N0CALL`. The tight-fist message avoids digits for
that reason and the case deserves a fixture of its own.

---
id: HM-OPEN-021
status: open
owner: tim
raised: 2026-08-17
severity: slows
refs: HM-OPEN-019, HM-OPEN-020, HM-DEC-101, HM-DEC-103, HM-DEC-105, GENERATOR_BRIEF.md
---

The eleven re-adjudicated against the corrected fixtures. **Every entry decided
last session against defective audio has been re-tested and only one verdict
moved.**

Phase 6 of the generator brief. The table in HM-OPEN-019 predates the generator
fix and this supersedes it.

| Test | Fails on realistic audio? | Fault |
|---|---|---|
| `ASignalAtTheWrongPitchIsStillFound` (400) | no — found at 400, reads `N0CALL K` | fixture |
| `ASignalAtTheWrongPitchIsStillFound` (500) | no — found at 525, reads `■0CALL N0CALL K` | fixture |
| `ASignalAtTheWrongPitchIsStillFound` (750) | no — found at 750, reads `CALL N0CALL K` | fixture |
| `ASignalAtTheWrongPitchIsStillFound` (875) | no — found at 875, reads `DE N0CALL N0CALL K` | fixture |
| `ACleanSignalDecodesExactly(25)` | partly — reads `■ALL N0CALL K E` against nothing on the noiseless one | mostly fixture |
| `TheCleanRecordingsDecodeExactly(clean-25wpm)` | as above; **not retired**, its replacement `fast-easy` does not pass the gate | mostly fixture |
| `EveryRecordingGivesBackTheShareItShould(clean-25wpm)` | as above | mostly fixture |
| `AFadingSignalComesBackRatherThanStayingDead` | **yes** — on a twelve decibel fade it reads `■ ■ ■ S■ ■ F■ R D E` where the reference reads 53% | **Hamlet** |
| `ItGoesQuietRatherThanInventingLettersInTheNoise` | no — nothing emitted at −3, −6 or −10 dB | fixture; bound predates HM-DEC-097 |
| `TheSpeedEstimateFollowsAChangeWithinAFewCharacters` | **now adjudicated** — see below | **Hamlet**, and needs a ruling |
| `ClearingTheTranscriptLeavesTheDecoderAlone` (app) | no — 12 wpm at 625 Hz before and after the clear, 8 characters then 23 | fixture |

**Only the fade verdict was at risk and it survived.** It was attributed to
Hamlet last session on audio carrying a twenty-five decibel fade that deleted
most of the message rather than fading it. The fade is now twelve decibels, the
reference reads 53 percent of the same file, and Hamlet still returns mostly
placeholders. The attribution stands on better evidence than it was made on.

**The two that had never been adjudicated now have been**, which was the point
of HM-DEC-104. Clearing the transcript is a fixture fault. The speed estimate is
not, and it found something nobody had looked for.

---
id: HM-OPEN-022
status: open
owner: tim
raised: 2026-08-17
severity: slows
refs: HM-OPEN-021, HM-DEC-090, HM-DEC-104
---

Across a change of station the decoder names sending speeds belonging to
neither of them.

Measured on the two-station recording, a caller at eleven words a minute
handing over to an answerer at twenty-two:

- it names **16 and 18**, which is the average of the two and describes nobody;
- it names **24, 26, 27, 28, 29, 30, 31, 34, 36, 37, 41, 42 and 44**, all faster
  than either station;
- it comes to rest correctly, naming no speed at all rather than a wrong one.

Where it settles is already covered and asserted. What is not settled is whether
a streaming decoder may put a transitional speed on screen at all while its
clock re-acquires, or must withhold one until the new clock is proved.

HM-DEC-090 already ruled **one guarded answer, read by every surface**, on the
grounds that a speed is a fact about somebody's keying. A number that belongs to
no station on the band is not that, and it appears on the one screen a beginner
uses to judge whether they could have copied the exchange.

This is a question about what the display asserts, so §12.1 reserves it. Two
shapes it could take, neither of them Claude's to choose:

- **withhold** — name no speed between clock loss and the next confirmed clock,
  which costs nothing but a gap and matches the refusal machinery already in
  place;
- **mark it** — show the transitional reading as unsettled, the way the
  provisional tip already distinguishes itself from settled text.

---
id: HM-OPEN-023
status: open
owner: tim
raised: 2026-08-17
severity: slows
refs: HM-DEC-105, HM-OPEN-020
---

The half-amplitude correction is applied in the settled pass and deliberately
not in the tone survey, and the second half is unresolved.

HM-DEC-105 ruled that the dah-to-dit floor stays at 2.50 and what the ratio is
computed over gets fixed. In the settled pass that lands cleanly: deciding six
decibels below the keyed level rather than midway between the two clusters
measures a mark at the length it was, and unresolved characters fell from 73 to
50 percent on `exchange-easy` and from 75 to 33 on `coverage-easy`.

Applied in `CwToneSurvey` as well it costs:

- five noiseless fixtures, which is the class HM-OPEN-018 established encode a
  physical impossibility and would be weak evidence on its own; and
- **the real 13:47 off-air capture**, where the tone stops being found at all.
  That is not a fixture argument.

The reason is that the two are answering different questions. The settled pass
measures how long a mark is, and half amplitude is where an element's true edge
sits. The survey decides whether a bin holds anybody keying, judged on the
separation between two clusters of mark durations; moving the decision up the
leading edge shortens every mark and tightens that separation, which is exactly
the measurement the survey exists to make.

A correction that improves one measurement and breaks another is not one
correction. Whether the survey should be corrected differently, or left alone,
is Tim's.

---
id: HM-OPEN-024
status: closed
owner: claude
raised: 2026-08-18
closed: 2026-08-19
severity: none
refs: tests/Hamlet.App.Tests/ViewModels/BandCardStyleTests.cs, src/Hamlet.RadioEngine/Bands/HfBands.cs, HM-DEC-110
---

Three band-card style tests failed once in a combined run and have not failed
since: `DimmingIsVisible`, `StylesAreDeterministic` and
`WithoutALocation_NothingDimsAndNothingClaimsTheSun`.

Seen once, on 2026-08-18, in a `dotnet test` across both projects. Not
reproduced in the two combined runs and three app-only runs that followed, so
it is recorded rather than chased.

**The leading suspicion is the band plan going lazy** (HM-DEC-110). Those tests
share a static `AllBands` initialized from `HfBands.Bands`, which is now a
`Lazy` over two more lazies, `PrivilegeData.Current` and
`NeighborhoodData.Current`, each of which reads an embedded resource. Before
the retirement `BandPlan.Bands` was a plain array literal and could not be
empty or late. An empty `AllBands` would make all three of those assertions
fail together and leave every other test untouched, which is the shape that was
seen.

What would settle it: make the three tests state their own band list rather
than deriving one, or prove the lazy is safe under xunit's parallel
collections. It is `none` because the app builds the same list once on the UI
thread and no failure has been seen outside a parallel test run.

**Not chased further on purpose** (§12.6). It surfaced while running the
scanner end to end and is unrelated to that work.

**A second one, seen once, 2026-08-18.** `TheStopFrameIsCommand17CarryingFf`
failed in one full run and passed alone and in the two full runs either side of
it. It shares nothing with the band list, so what these two have in common is
only that both are intermittent and both appear under xunit's parallel
collections. Named and left (§12.6): one occurrence is not a diagnosis, and a
transmit test that fails intermittently is worth knowing about before it fails on
an evening that matters.

**A FOURTH SIGHTING, 2026-08-18, AND ITS NAMES WERE NOT CAPTURED.** One combined
run of both assemblies reported five app failures where every run either side of
it reported one; four consecutive app-only runs and three further combined runs all
gave the steady figure. The grep in use at that moment printed summary lines only,
so **which four they were is not known**, which is worth less than a named sighting
and is recorded rather than tidied away or guessed at. The pattern is the same as
the other three: intermittent, under xunit's parallel collections, in no one
subsystem.

**A THIRD, AND THE FIRST HAS NOT RECURRED, 2026-08-18.**
`RigReadTests.EachSettingParsesToTheManualsOwnWords` failed once in a full run and
passed alone and in every run either side; `TheStopFrameIsCommand17CarryingFf` did
not fail once across six full runs this session. So all three are still
intermittent rather than any of them becoming reliable, and they share nothing but
running under xunit's parallel collections. Still named and left (§12.6): three
single occurrences in three different subsystems is a property of the harness, and
chasing it from inside any one of them would be chasing the wrong thing.

**CLOSED 2026-08-19. The cause was the runner rather than the band plan, and it is
fixed for the whole assembly.**

The suspicion recorded here was a lazily-initialized static shared between those
three tests. What it actually was is simpler and covers the other sighting too:
**xUnit runs test classes in parallel, and an Avalonia headless test runs on one
process-wide dispatcher.** Several tests take turns on a thing there is only one
of, and under load one of them loses. Two classes in this assembly also set
`LayoutStore.Path`, a mutable static, for the same reason.

`tests/Hamlet.App.Tests/TestParallelism.cs` disables parallelization for the
assembly. It costs about two seconds — the app suite runs in four rather than two
— and three consecutive full runs afterwards reported the same two standing
failures each time, which is the point: **a suite that invents four failures under
load is a suite whose red count nobody reads.**

**The engine assembly is untouched and HM-OPEN-014 is not covered by this.** That
one measures allocation against a ceiling and is disturbed by another busy
process, which is a different fault with a different repair.

---
id: HM-OPEN-025
status: open
owner: tim
raised: 2026-08-18
severity: none
refs: HM-DEC-113, CLAUDE.md 9.5.1
---

Something on the development machine commits as `"save"` while a session is
running.

It caught the 2026-08-17 session's phase 1 work at `20c8ae5` and discarded the
commit message that session had written. Harmless to the content, which was
committed whole, and corrosive to the history: a one-word message on a change
that carried a measurement and its reasoning.

Recorded rather than chased, per the work order. Whatever it is — an editor
plugin, a file watcher, a scheduled task — it is Tim's machine and Tim's to
identify. What matters here is that a session cannot rely on its own commit
boundaries being the ones that end up in the log, and a report saying "committed
as X" may not describe what is on disk afterwards.

**Confirmed still cosmetic and still a single occurrence, 2026-08-18.** `20c8ae5`
is the only one-word `save` in the whole log; its diff is five files and 430
insertions, all of it the work that session did, so nothing was lost. This
session made four commits and all four kept the messages they were written with.
Whatever it is has not fired again, and nothing was found that would show it had.

---
id: HM-OPEN-026
status: closed
owner: tim
raised: 2026-08-18
closed: 2026-08-18
severity: slows
blocks: three of the four off-air fixtures the cleanup order asked for
refs: CLAUDE.md 2.1, HM-DEC-091, HM-DEC-126, tests/fixtures/cw/captured
---

**CLOSED 2026-08-18 BY HM-DEC-126: unobtainable, and this entry reopens if the
file appears.** Asked across four sessions without it arriving, and a sweep of the
tree confirmed nothing in the fixture set names it, so no fixture rests on absent
evidence.

**AND THE GAP IT LEAVES IS RECORDED RATHER THAN CLOSED WITH IT.** This suite has
**no regression test for a success at all.** Every ratchet in it is a ratchet on a
failure getting less bad: the settled pass reaching further into a callsign, the
bulletin's distance from its key shrinking, a tier coming back with fewer
strangers. Nothing in it asserts that something Hamlet reads correctly today is
still read correctly tomorrow, so **nothing in it can tell a repair from a
coincidence**. `cw-2026-08-18-003758` would have been the first, because Hamlet
read `DE AA4MP/4 QNIK` off it and somebody confirmed that independently. That is
worth naming without a candidate to fill it.

Three of the four 2026-08-18 off-air captures are not on the machine.

The work order names four and expects them "on `main` already or supplied
alongside". Only `cw-2026-08-18-004507` is present, which is the ARRL bulletin
that produced HM-DEC-115. Missing:

| Capture | What it would prove |
|---|---|
| `cw-2026-08-18-003758` | **A regression test for a success**, which the suite has none of. Hamlet read `DE AA4MP/4 QNIK` off this on screen and it was independently confirmed correct |
| `cw-2026-08-18-003126` | The half-amplitude evidence behind HM-DEC-112, and a key containing `<BT>`, `<AR>`, `VFB`, `MY`, `IT` |
| `cw-2026-08-18-003016` | Tone tracking only; no full key |

Searched for under `tests/fixtures/cw/captured`, the whole repository,
`%AppData%\Hamlet\captures` and Downloads. Nothing.

**The rule permits them and this is not a permission question.** §2.1 says
recorded off-air audio is public by nature and asks only that fixtures
committed to the public repository are reviewed by Tim first, which he did when
he committed `004507`. They are simply not here.

`003758` is the one worth chasing first. Two of these are the only evidence the
project has that Hamlet has ever read a real station correctly, and a suite with
no regression test for a success cannot tell a repair from a coincidence.

**Re-checked 2026-08-18, and the fixture set does not name it.** The work order
asks whether the reference should be removed, because the fixture records must
not name evidence that does not exist. Swept across the whole tree: `003758`
appears in this entry, in `OUTPUT.md`, and in the work order that asked the
question. **No test, no sidecar, no catalogue entry and no assertion refers to
it**, so nothing in the fixture set rests on a file that is absent and the
property the work order wanted is already true.

What remains is only this question. **The recommendation is to close it**: it has
been asked across four sessions, the file has not appeared, and an open issue
nothing depends on is a question with no work behind it. Closing it costs the
project the regression test for a success it has never had, which is a real loss
and is why the recommendation is not a decision. If the file turns up it is
committed and the entry is reopened.

---
id: HM-OPEN-027
status: closed
owner: tim
raised: 2026-08-18
closed: 2026-08-18
severity: slows
blocks: HM-DEC-116, which stays blocked until this is closed
refs: HM-DEC-116, HM-DEC-121, HM-DEC-123, HM-DEC-128, HM-OPEN-028, HM-OPEN-032, src/Hamlet.RadioEngine/Cw/CwDecoder.cs, src/Hamlet.RadioEngine/Cw/CwToneTracker.cs
---

**CLOSED 2026-08-18 BY HM-DEC-128, WHICH SUPERSEDES THE RULING THIS ENTRY WAS
BLOCKING.** Both halves are answered and neither is a question any more.

The coupling this entry traced is gone: HM-DEC-123 built the refining-versus-
following distinction, and with adoption applied on top of it
`cw-2026-08-17-013347` produces **three moves and one follow, identical to
adoption off**, where the whole diagnosis was that adoption turned one retune into
three. `MidCharacter` costs nothing because a refinement resets nothing.

And the ruling it was blocking is superseded rather than unblocked: HM-DEC-116's
premise dissolved when the streaming estimator began reading `CwGapFit`, so the
choice it was making no longer exists. **Confirmed by sweep 2026-08-18: no
`Adopt`, no `ForgetAdopted` and no adoption flag remains anywhere in the engine.**

**RULED, AND THE WORK IS ITS OWN ORDER: HM-DEC-123.** A retune that refines the
pitch of the station being read no longer resets the settled window; one that
follows a different station does. No session begins that in passing. This entry
stays open because the code is unchanged, and it is no longer a question — it is
queued work. The same ruling answers HM-OPEN-028. Seen again 2026-08-18 from a
third direction, HM-OPEN-032: any change to where the streaming pass divides
characters moves `MidCharacter` and pays this cost.

---

**BUILT 2026-08-18 AND THIS HALF IS ANSWERED.** `CwToneTracker.Follows` counts the
moves that go to a different station, the decoder acts only on those, and
`TheSettledPassNoLongerStopsShortOfTheCallsign` is green: the settled pass reads
`■■■ ■■VA3VRR` where it read `■■■ ■`.

**The criterion was measured and it is the survey's own grid.** Every move within
one station across every recording here is exactly one coarse bin — the capture's
two moves are 625 to 600 and 600 back to 625, the bulletin's is 525 to 500 — and
the one genuine station change, the caller at 615 handing to the answerer at 730,
is a hundred. Nothing lies between them. `ConfirmWithinHz` already carried that
number for the neighbouring question, whether two consecutive surveys are the same
signal, and its own note already called it "a station drifting or the survey
preferring its neighbor, rather than a different signal". A tracker that has not
yet reported a pitch has nothing to refine, so its first move is a follow.

The measurement is against the bank the tracker listens through rather than the
pitch it last reported: the fine bank answers a few hertz outside its own centre —
730 through a bank centred at 725 — and measuring from the report would make one
bin read as one and a bit.

---

**AND HM-DEC-116 WAS RE-ATTEMPTED ON TOP OF IT AND IS STILL NOT SHIPPED, FOR A
DIFFERENT REASON.** The chain this entry traced is genuinely broken: with the
streaming pass adopting the settled classes, `cw-2026-08-17-013347` shows **three
moves and one follow, identical to adoption off**, where the whole of HM-DEC-121's
diagnosis was that adoption turned one retune into three. `MidCharacter` no longer
costs anything, because a refinement no longer resets anything.

**The new path is direct and it is about the classes themselves.** Adoption now
changes only where the streaming pass divides characters, and on the two
recordings where it fires the settled pass's classes are the worse of the two
fits:

| | adoption off | adoption on |
|---|---|---|
| `013347` settled | `■■■ ■■VA3VRR` | `■■■ ■■VA3VRR` |
| **`013347` streamed** | **`■    ■VA3VRR`** | `■    ■■■■R` |
| `004507` settled | `NL DOT NET ■I ECH STAAION HAND■ AHIS MESAGE P` | unchanged |
| **`two-station` settled** | **`L DE W1XYZ K`** | `ATD■VTXYZ` |
| `ClearingTheTranscript…` | fails at `■ DE W1AW K` | **passes** |

Everything else in the corpus is unchanged, character for character. So the trade
is one synthetic looping training signal against the streaming pass losing the
callsign on the only real capture that carries one, and **a real capture outranks
a synthetic one** (HM-DEC-091). The work order said not to ship it if it still
costs a real capture. It does, so it is not shipped.

**And the ruling's premise has dissolved underneath it.** HM-DEC-116 says the
streaming pass "uses dit multiples only until those classes exist", which was true
when it was ruled and is not true now: the streaming estimator reads `CwGapFit`
like the settled pass does (HM-OPEN-032). Read literally against today's code —
adopt only where the estimator has no fit of its own — it was measured and **it is
a no-op on every recording here**, because wherever the settled pass has classes
the streaming pass already has its own. The full form overrides a working local fit
with a worse global one; the narrow form never fires. Whether that makes
HM-DEC-116 superseded rather than blocked is in `OUTPUT.md` section 4.

The path behind HM-DEC-121 is found, and it is not the dit hint.

**Traced 2026-08-18 on `cw-2026-08-17-013347`**, with the adoption applied and
then reverted:

| | without adoption | with adoption |
|---|---|---|
| tracker retunes | **1** | **3** |
| final tone | 610 Hz | 625 Hz |
| speed | 15 wpm | 14 wpm |
| settled text | `■■■ ■■VA3VRR` | `■■■ ■` |

The standing hypothesis was that the settled pass takes exactly one thing from
the estimator, the dit hint, and that the classes could be handed forward
without touching what the dit derives from. **That is wrong.** `Recompute`
computes the dit from the mark clusters and the shortest gap and reads none of
the gap cuts, so adoption cannot move it directly.

**The path runs through the tone tracker.** In `CwDecoder`:

```
_tracker.MidCharacter = _pattern.Length > 0 || _pending.Count > 0;
```

`MidCharacter` is the streaming pass's own segmentation state, and the tracker
uses it to decide when a held retune may be released:

```
if (!double.IsNaN(_heldSwitchHz) && !MidCharacter) { Switch(_heldSwitchHz); }
```

So: adopted gap classes change where the streaming pass divides characters,
which changes when `_pattern` and `_pending` are empty, which changes when the
tracker is allowed to retune. It retunes twice more and lands on a different
pitch.

**And every tracker switch calls `_settled.Reset()`**, which throws the settled
window away, because a switch means somebody else started transmitting
(HM-DEC-096 phase 3). Two extra resets on a thirty-second capture is enough to
lose the callsign.

The settled pass is also fed `reading.PowerDb` — the envelope measured at
whatever pitch the tracker is currently on — so a different retune history is
literally different audio arriving at the second pass.

**What this means for HM-DEC-116.** It cannot be made safe by keeping the
classes away from the dit, because the dit was never the coupling. Two
directions are open and both are Tim's:

- Stop the streaming segmentation steering the tracker. `MidCharacter` exists so
  a retune does not land in the middle of a character, which is a real
  protection; something that does not depend on the gap classification would
  have to replace it.
- Delay adoption until the tracker has settled, so the classes never move
  `MidCharacter` while a retune is pending. Cheaper, and it leaves the loop in
  place for whatever changes segmentation next.

Nothing was shipped. HM-DEC-121 keeps HM-DEC-116 blocked and this is the trace
it asked for.

---
id: HM-OPEN-028
status: answered
owner: tim
raised: 2026-08-18
severity: slows
blocks: ASignalAtTheWrongPitchIsStillFound at 400 Hz
refs: HM-OPEN-027, HM-DEC-096, HM-DEC-123, src/Hamlet.RadioEngine/Cw/CwToneTracker.cs
---

**RULED, AND THE WORK IS ITS OWN ORDER: HM-DEC-123**, the same ruling that
answers HM-OPEN-027. Recorded here so the next session reads it rather than
re-deriving it: the 400 Hz failure is not about 400 Hz, the cause is already in
this entry, and the fix belongs to that work order and to no other.

---

**BUILT 2026-08-18, AND THIS ENTRY'S OWN DIAGNOSIS WAS WRONG.** HM-DEC-123's
distinction is in the tree and it does not touch this failure, because **the
retunes never cost this case anything through the settled window at all.**
Measured by disabling every reset outright: the decode is unchanged, still
`■■ ■■■ ■ K DE W1AW K` with the `CQ` missing. This entry said "why the retunes
cost so much is HM-OPEN-027's finding"; they do not.

**What they cost is where the tracker went.** Traced with every survey verdict
printed, the three moves on a 400 hertz signal started from 600 are: from cold to
400, then **to 575, then back to 400**. The tracker spends about half a second
listening at 575 while the station sends `CQ`, and the characters are lost because
the filter was pointed away from the signal, not because anything was thrown away.

**And 575 hertz is the station's own image, thirty-five decibels down.** The
survey's verdicts either side of the move:

```
keyed 400  dit 77  dah 213  sep  8.7  lift 64.0  keyedDb -21.9
keyed 575  dit 83  dah 220  sep 30.8  lift 26.3  keyedDb -56.5
keyed 400  dit 80  dah 228  sep  5.6  lift 62.8  keyedDb -21.2
```

Same dit, same dah, same keying, thirty-five decibels quieter, and **clustering
three times more cleanly than the station itself** — separation 30.8 against 8.7.
On the reads where the 400 bin fails to score at all, that image is the only
candidate left and it wins twice running, which is all the confirmation rule asks
for.

**It is an artifact of a fixture with no band in it** (§12.5, HM-OPEN-018). The
same signal with noise in it:

| noise amplitude | moves | decode |
|---|---|---|
| 0 | 3 | `■■ ■■■ ■ K DE W1AW K` |
| 0.002 | 3 | `TT■ ■■■ ■Q DE W1AW K` |
| 0.01 | **1** | `T■ ■■■ ■Q DE W1AW K` |
| 0.03 | **1** | **`V VVV VVV CQ DE W1AW K`** |
| 0.06 | **1** | **`V VVV VVV CQ DE W1AW K`** |

`ASignalAtTheWrongPitchIsStillFound` generates its audio with no noise at all, so
between the elements there is digital silence and the sidelobe is a hard-limited
replica of the station with nothing to bury it. A receiver never hands that over,
which is the finding HM-OPEN-018 was opened for and the reason every fixture under
`tests/fixtures/cw/receiver` was rebuilt with a shaped band in it.

**Not fixed here.** Giving the test a band would turn it green, and changing a
fixture to turn a test green is the one move §12.5 exists to stop a session making
on its own authority. It is in `OUTPUT.md` section 4.

The 400 Hz pitch failure is not about 400 Hz, and it is the same root cause as
HM-OPEN-027.

**The tracker always finds the pitch.** Told to start at 600 and given a signal
at 400, it reports 400 at the end of every run. What differs is how many steps
it takes to get there, and each step costs the settled window.

Measured 2026-08-18, one signal at 400 Hz, varying only where the tracker was
told to start:

| told | retunes | decode |
|---|---|---|
| 300 Hz | 3 | broken |
| 350 Hz | **1** | good |
| 400 Hz | **1** | perfect |
| 500 Hz | 3 | broken |
| 550 Hz | 3 | broken |
| 600 Hz | 3 | broken |
| 700 Hz | **1** | good |
| 900 Hz | **1** | good |

**One retune decodes and three does not**, and it is not distance: starting 300
hertz above works while starting 100 above does not.

The shape suggests three regimes. Within a bin or two the tracker locks at once.
Far enough away that the starting filter sees nothing of the signal, the coarse
survey drives one decisive switch. **In between — roughly 100 to 200 hertz off —
enough of the signal leaks through the starting filter to look like evidence
where the tracker already is, and it converges in steps instead of in one jump.**

The cliff the original test found at 400 Hz is an artifact of its 600 Hz start,
not a property of 400 Hz. The same test at 425 passes because 425 is 175 hertz
from 600 rather than 200.

**Why the retunes cost so much is HM-OPEN-027's finding.** Every tracker switch
calls `_settled.Reset()`, because a switch means somebody else started
transmitting (HM-DEC-096 phase 3). On a signal that is one station throughout,
two extra switches throw the settled window away twice for nothing.

**Two investigations converged on one cause**, which is worth saying plainly:
phase 4 traced a decode failure to extra retunes, and phase 5 traced a different
decode failure to extra retunes. Whatever is done about one is likely to settle
the other.

Not fixed, because the fix is not unambiguous. Making the tracker converge in
one jump changes acquisition behaviour on real signals, and making a switch stop
resetting the settled window acts against HM-DEC-096 phase 3, which exists
because a switch usually does mean a different station. Both are Tim's.

---
id: HM-OPEN-029
status: closed
owner: claude
raised: 2026-08-18
closed: 2026-08-18
severity: slows
blocks: TheEasyTierIsReadWhole(prosigns-easy), TheEasyTierIsReadWhole(exchange-easy)
refs: CLAUDE.md §12.5; HM-DEC-101; HM-DEC-124; HM-OPEN-031; tests/Hamlet.RadioEngine.Tests/Cw/Fixtures/CwFixtureGenerator.cs
---

**Closed 2026-08-18 by HM-DEC-124.** The caret's separate branch is gone: the
caret now changes one thing and nothing else, which gap separates the letters,
so there is no opening edge to break the parity. The three prosign fixtures were
regenerated and HM-DEC-101's gate re-run over the whole set — **`prosigns-easy`
goes from 75% to 100% and the reference now reads `<BT> N0CALL <AR> <SK>` where
it read `EV N0CALL IR <SK>`**, which is the confirmation rather than a
coincidence. `prosigns-working` goes from 75% to 83%. Nothing else moved and no
fixture is held out.

**`exchange-easy` was re-checked after the fix and it is not the same defect.**
That fixture contains no caret, the generator was measured to render it exactly,
and the reference reads it at 100%. Hamlet reads `DE` as `B`, which is a
character gap being read as an element gap: HM-OPEN-031.


**Hamlet reads `IR` where `AR` was sent because the fixture generator sent `IR`.**
The caret that runs two letters together emits an unpaired key edge when the
joined pair begins a word, which swaps every mark and gap after it.

Chased on the instruction to chase it, and it is §12.5's exact pattern: the
fixture was built from a misunderstanding and the decoder was being blamed.

**The measurement.** Mark and gap lengths taken off `prosigns-easy.wav` itself by
complex demodulation at its stated tone, against the intended `^BT N0CALL ^AR ^SK`:

| word | intended | rendered as | reads |
|---|---|---|---|
| `^BT` | `-...-` | dit, **character gap**, dit dit dit dah | `EV` |
| `^AR` | `.-.-.` | dit dit, **character gap**, dit dah dit | `IR` |
| `^SK` | `...-.-` | correct | `SK` |

`EV` and `IR` are exactly what the reference implementation reads, which is the
confirmation: **two independent decoders agree, and they are both right.** The
audio genuinely says `EV` and `IR`. Nothing was wrong with either decoder.

**The path, and it is arithmetic rather than a hypothesis.** `KeyEdges` starts
with `edges = { messageStart }`, an opening edge with no closing partner yet. The
join branch's first act is `at += ElementGap; edges.Add(at);`, which assumes there
is a mark in progress to separate from. At the head of a word there is not, so
that edge closes a mark that never opened: **a phantom hundred-millisecond dit**,
and every edge after it lands on the opposite parity, so the dah that should have
opened `BT` becomes a three-hundred-millisecond gap and the element gaps become
marks. Predicted against the measurement for `^BT`, the model is exact at every
one of the nine edges.

`^SK` survives because its two letters carry six elements between them rather than
five, and the trailing-gap removal at the end of the branch restores the parity
that the opening edge broke. **An even-length prosign renders correctly and an
odd-length one does not**, which is why this has looked like a decoder fault on
some prosigns and not others.

**Not fixed, on the instruction to report it.** The fix is small, but it changes
what three prosign fixtures assert, so it needs HM-DEC-101's gate re-run and each
affected hold-out adjudicated individually with its reason recorded (§12.5), which
is the same discipline phase 3 was held to and is not a tail on another work unit.

**`exchange-easy` is likely the same defect**, since its text ends in a caret-joined
prosign, and it should be re-checked once this is fixed rather than investigated
separately.

---
id: HM-OPEN-030
status: closed
owner: tim
raised: 2026-08-18
closed: 2026-08-18
severity: slows
blocks: HM-DEC-122, which is built and measured and not live
refs: HM-DEC-122, HM-DEC-091, HM-DEC-095, HM-DEC-097, HM-DEC-120, src/Hamlet.RadioEngine/Cw/CwToneTracker.cs, tests/Hamlet.RadioEngine.Tests/Cw/CwAcquisitionWindowTests.cs
---

HM-DEC-122 was built exactly as ruled and does not survive its own measurement.
It is not live.

**What was built.** The tracker runs two extra coarse surveys during acquisition,
one over a twenty millisecond window and one over fifty, fed from the same ring
buffer on the same ten millisecond survey grid. Each is asked the question the
ruling names — two mark clusters inside the 2.5 to 3.8 ratio band, separated well
enough to be two lengths rather than a smear, which is `CwToneSurvey.Analyze`
unchanged. The shorter is preferred where both answer. The window it chooses
becomes the reading window, and an unproved speed estimate is no longer allowed to
lengthen the window, which is the death spiral the ruling names: runs merge, the
merged runs read as a slow fist, the slow fist asks for the long window, and the
long window merges the runs.

**The first finding is that the candidates name flukes for several seconds.**
Measured on a clean signal at 640 Hz, eighteen decibels over the noise, the short
candidate's answer across the first ten survey reads runs 325, 325, 325, 550, 550,
725, 725, 725, 650, 650 Hz. This is the fault the tracker's own two-agreeing-surveys
rule exists to prevent (HM-DEC-095), and the candidates were not subject to it.

**Settling on the first answer meets the ruling's acceptance and breaks §0.0.**
Tuned onto mid-transmission with no run-up, the fast end goes from about two thirds
of the message to about nine tenths:

| wpm, bare, 18 dB | before | after |
|---|---|---|
| 25 | 0.67 | 0.79 |
| 28 | 0.63 | 0.79 |
| 30 | 0.70 | 0.95 |
| 35 | 0.63 | 0.89 |

And `NothingIsEmittedAnywhereBelowTheFloor` fails: 2.8% of what comes back below
the refusal floor was never sent, where HM-DEC-120 measured zero at every level.
`ASignalAtTheWrongPitchIsStillFound(875)` also fails outright. **So a short window
taken early does not only cost sensitivity**, which is the premise the ruling's
tie-break rests on. It costs correctness, which §0.0 does not trade.

**Requiring the clock to belong to the confirmed station fixes both regressions
and leaves nothing behind.** Gating the settle on the tracker having confirmed
where the keying is — `_lastKeyedHz` known, and the candidate's answer within one
coarse bin of it — restores the refusal floor and the 875 Hz signal exactly. It
also arrives too late: on synthetic audio the confirmation takes about five and a
half seconds, by which time the message is nearly over, and **every cell of the
measurement matrix is then identical to the unmodified decoder**, at all nine
speeds and all five ratios, with and without a run-up. The window cap on its own
is likewise a no-op: it never binds.

**And where the gate does fire in time, it costs the only real recording seven
characters.** On `cw-2026-08-18-004507`, the ARRL bulletin at S4:

| | window | settled text | correct |
|---|---|---|---|
| unmodified | 40 ms | `JJ AOT NET ■I ECH STAAION HAND■ AHIS MESAGE P` | 36 of 47 |
| HM-DEC-122 | 20 ms | `T■E ECH STAAION HAND■ AHIS MESAGE P` | 29 of 47 |

Isolated by disabling the settle alone, which returns the bulletin to 36 character
for character. **Only the short candidate yields a clock there**, so the tie-break
is not even in play: the fifty millisecond window smears a 57 ms dit badly enough
to fail the cluster test while being the better window to read through, and the
forty millisecond window the ruling removes from consideration is better than
either. That is HM-DEC-095's measured table restated — 20 ms loses half a callsign
the same recording gives up whole at 40.

**What that leaves.** The ruling's diagnosis is sound and its remedy does not
follow from it. The window that yields the cleanest clock is not the window that
reads the signal best, and on the one real capture this repository holds those two
are different windows. Three directions, all Tim's:

- Keep the parallel run and change the selection to something that measures
  reading rather than clustering — the two candidates' own speed estimators at the
  tracked pitch, rather than the survey's per-bin scan.
- Keep the forty millisecond window as a third candidate, so the choice includes
  the one the evidence prefers.
- Take the acceptance figures above as the target and leave the mechanism alone.

Nothing was shipped. `CwAcquisitionWindowTests` pins the four fast-end figures and
the slow end so the next attempt is judged against a number.

**CLOSED 2026-08-18 BY HM-DEC-125**, which supersedes HM-DEC-122 and leaves it
unbuilt. Confirmed by sweep the same day: no candidate survey, no candidate window
constant, no clock-proved flag and no window-change counter remains anywhere in
`src`. `CwAcquisitionWindowTests` survives, because it is measurement rather than
mechanism, and still pins all three figures — the bare fast end, the same fist
with a run-up, and the slow end.

---
id: HM-OPEN-031
status: answered
owner: claude
raised: 2026-08-18
severity: slows
blocks: TheEasyTierIsReadWhole(prosigns-easy)
refs: HM-DEC-114, HM-DEC-115, HM-DEC-124, HM-OPEN-029, HM-OPEN-032, tests/fixtures/cw/receiver
---

**The `DE` half is fixed, 2026-08-18** (HM-OPEN-032). The streaming estimator was
carrying a second gap classifier and it was the one getting three heaps wrong.
`exchange-easy` and `coverage-easy` now read whole. The `prosigns-easy` half is
untouched and is still the four opening characters.

Two easy-tier fixtures the reference reads whole, and Hamlet does not. Both are
decoder faults with the fixture proved sound, which is what HM-DEC-114 exists to
surface.

**`exchange-easy`: Hamlet reads `DE` as `B`.** `D` is `-..` and `E` is `.`, so
`-...` is the two of them with the character gap between them read as an element
gap. The fixture is textbook spacing at twelve words a minute — element gap 100
ms, character gap 300 — and the reference reads the whole message. Measured
across a sweep of speeds and ratios it is not an edge case: **the same
substitution appears at 10, 12, 15, 18, 20, 22, 25 and 30 words a minute and from
eighteen decibels down to three**, which is the whole readable range. It is the
one error standing between the easy tier and HM-DEC-114's bar.

Two candidates, neither confirmed. `E` is a single dit, so `DE` is the shortest
character in the alphabet arriving immediately after a four-element one, and a
gap classifier fitted over a rolling window has very few character gaps to learn
from that early in a message. Or the boundary itself is misplaced: HM-DEC-115
fits the cuts by clustering the gaps, and where a message's gaps really are two
clean heaps at 100 and 300 the cut should be trivial, so a cut that still lands
above 300 says the fit is being pulled by something else.

**`prosigns-easy`: the opening `BT N0` is lost to acquisition.** With the caret
fixed the prosigns themselves read correctly — `CALLARSK` against `BTN0CALLARSK`
— so what is left is the four characters before the detector has found the
signal. Every other easy-tier fixture carries the ruled run-up for exactly this
(HM-DEC-103) and this one may not.

**And the run-up was re-tested after the caret fix rather than taken on trust.**
The recorded reason for excluding it was that `VVV` in front of a prosign gives
the mark-length clustering one smear rather than two groups, and that reason no
longer holds: a correctly rendered `^BT` is `-...-`, whose marks are the same two
lengths as `VVV`. Measured anyway, with the run-up in place: **the reference
reads the fixture at 100% and Hamlet emits a single placeholder.** So the
exclusion stands, and what stands behind it has changed from a fixture property
to a decoder one — a loud clean signal the reference reads whole and Hamlet
collapses on entirely.

Not chased further, per the work order. Both are named here rather than repaired
on the way past (§12.6).

---
id: HM-OPEN-032
status: closed
owner: tim
raised: 2026-08-18
closed: 2026-08-18
severity: slows
blocks: TheSettledPassNoLongerStopsShortOfTheCallsign, TheEasyTierIsReadWhole(tightfist-easy)
refs: HM-DEC-115, HM-DEC-123, HM-DEC-128, HM-OPEN-027, HM-OPEN-028, HM-OPEN-031, HM-OPEN-033, src/Hamlet.RadioEngine/Cw/CwTiming.cs, src/Hamlet.RadioEngine/Cw/CwGapClasses.cs
---

**CLOSED 2026-08-18 BY HM-DEC-128.** Both tests this blocked are settled.
`TheSettledPassNoLongerStopsShortOfTheCallsign` went green under HM-DEC-123 and
has stayed green. `tightfist-easy`'s placeholder is not this entry's to answer: it
was traced to one timing measurement inside one character and belongs to
HM-OPEN-033.

**And this entry's own finding is what superseded HM-DEC-116.** Handing the
streaming estimator the shared fitter is what removed the choice that ruling was
making — fitted classes against dit multiples — and left the live question as the
settled pass's global fit against the streaming pass's local one. On today's
evidence the local one wins, and if the two ever diverge that is the question to
ask rather than this one.

The streaming estimator now reads the one gap classifier, and two tests went red
in exchange for a substitution that was on every CQ call on the band.

**What was wrong.** `CwGapFit` carries the note "one implementation, read by both
passes, because two copies of a classifier is two classifiers", and there were
two: the settled pass used it and the streaming estimator had its own, which
split the gaps in two and then split the long half again. **A two-way split of
three heaps lands wherever the window's mixture puts it.** Traced on
`exchange-easy`, which is textbook spacing at twelve words a minute and about as
easy as this gets — element gaps 100 ms, character 295, word 695 — the first cut
wandered from 189 to 414 across one message, and wherever a couple of word gaps
crowded into the twenty-gap window it converged on the split between *character
and word* rather than between *element and character*. Every character gap then
read as an element gap and `DE` came back as `B`: one letter made out of two, at
every speed from ten to thirty words a minute and at every ratio from eighteen
decibels down to three.

**Two guards were needed and both were measured rather than reasoned.**

- **The element class has to be the crowded one**, tested at the streaming call
  site and not inside the fit. The gate flaps at the onset of the very first mark
  and leaves gaps of 25, 35 and 65 milliseconds behind; while those sit in the
  window the fit gives them a class of their own, puts the element boundary at 53
  milliseconds, and reads every real 100 millisecond element gap as a character
  gap — twelve elements came back as twelve letters. Applying the same test
  inside `CwGapFit`, where the settled pass would see it, costs the callsign on
  `cw-2026-08-17-013347`.
- **A lone gap far above everything else is a pause and not a class**, tested
  inside the fit because it is about the data. A looping training signal pauses
  two seconds between repeats, and that one silence took the whole top class:
  word gaps of 680 then had to share a class with character gaps of 290, the
  boundary went from 444 to 903 milliseconds, and every space between words
  disappeared.

**What it bought, measured:**

| | before | after |
|---|---|---|
| `exchange-easy` | `VVCQCQBN0CALL…` | reads whole |
| `coverage-easy` | reads whole | reads whole |
| bare fist at 25, 28, 30, 35 wpm | 0.67, 0.63, 0.70, 0.63 | 0.89, 0.89, 0.89, 0.88 |
| slow end with a run-up | 0.89 | 0.95 to 1.00 |
| `ClearingTheTranscript…` | `■ B■AW K` | `■ DE W1AW K` |
| bulletin, settled | `JJ AOT NET…` | `OT NET…` — same correct count, three fewer invented |
| `013347`, streaming | `■   ■<SK>3VRR` | `■    ■VA3VRR` |
| `013347`, settled | `■■■ ■■VA3VRR` | `■■■ ■` |

**And what it cost.** Two tests are red that were not:

- **`TheSettledPassNoLongerStopsShortOfTheCallsign`.** Changing where the
  streaming pass divides characters changes `MidCharacter`, which changes when
  the tracker may release a held retune: one retune becomes three,
  `_settled.Reset()` runs twice more, and the settled window is thrown away
  before it reaches the callsign. **This is HM-OPEN-027's coupling exactly, and
  HM-DEC-123 is the ratified fix for it**, in its own work order. The callsign
  did not disappear from the screen; it moved to the other pass, and the reading
  it moved from was `<SK>3VRR`, which is a confidently wrong prosign where `VA`
  was sent. §0.0 is better served on that recording than it was.
- **`tightfist-easy`** gains one placeholder, `TE■TDETESTK` against
  `TESTDETESTK`. Not the outlier trim, which was tested with the trim disabled
  and is unchanged; it is the fit itself on a fist whose element gaps are shorter
  than its dits. A placeholder is honest and this is the tier HM-DEC-114 says
  must be read whole, so it is a defect rather than a degradation.

**Why it shipped with those two red.** `DE` read as `B` is a wrong character
presented at full confidence, in the two commonest letters on the band, at every
speed a beginner will meet. What replaces it is a placeholder in one pass on one
recording, and a placeholder asserts nothing. §0.0 decides that one way.


---
id: HM-OPEN-033
status: open
owner: tim
raised: 2026-08-18
severity: slows
blocks: nothing red any more, and it is still the largest thing left
refs: HM-DEC-114, HM-DEC-095, HM-OPEN-028, HM-OPEN-031, src/Hamlet.RadioEngine/Cw/CwToneSurvey.cs
---

The last two bar failures are two different faults, and one of them is the same
fault as the 400 hertz test. Checked before treating them separately, as the work
order asked.

**`tightfist-easy` is a timing veto on one gap and nothing else.** The character
is the first `S` of the first `TEST`, its pattern is `...` — which is correct, and
the same pattern reads as `S` four seconds later — and it is suppressed because
its confidence comes back Unreadable:

```
'■' Unreadable score 0.11 snr 28.6 dB pat '...' at 5.31s
clarities [0.97, 0.11, 0.92, 0.49, 0.89, 0.97]
dit 93 ms, mark boundary 137 ms, element gap boundary 96 ms, 20 marks
```

**Twenty-eight decibels over the noise, so the signal is not the question**: one
timing measurement inside the character scores 0.11 against an element-gap
boundary of 96 milliseconds, on a fist whose element gaps are 80. Every other
measurement in the same character is between 0.49 and 0.97. This is the tight
fist's own shape — gaps shorter than its dits (HM-DEC-095) — meeting a boundary
fitted while the estimator is still filling its window. **A placeholder here is
honest and the character is genuinely marginal by the measurement**, which is why
this is a question about the boundary rather than about the veto.

**`prosigns-easy` loses its opening to acquisition, and the ruled remedy sends the
survey to the wrong bin.** The first character it emits is at 7.44 seconds on a
fixture whose message runs about four and a half, so `<BT> N0` is gone before the
detector has found the signal. Every other easy-tier fixture is given a `VVV`
run-up for exactly this (HM-DEC-103) and this one cannot take it: measured again
after the caret fix and after HM-DEC-123, with the run-up in front the tracker
makes two moves, **settles at 675 hertz on a fixture sitting at 615**, and emits
nothing at all.

**AND THAT IS THE THIRD SIGHTING OF ONE MECHANISM.** The coarse survey choosing a
bin that holds no station is now behind three separate failures:

| where | signal | survey chose | result |
|---|---|---|---|
| `ASignalAtTheWrongPitchIsStillFound(400)` | 400 Hz | 575 Hz, 35 dB down | `CQ` lost (HM-OPEN-028) |
| `prosigns-easy` with a run-up | 615 Hz | 675 Hz | nothing decoded |
| `two-station`, from cold | 615 Hz | 625, 600, 625 | three moves before it settles |

In the first two the chosen bin carries the same keying as the station, far
weaker, and clusters more cleanly than the station itself. HM-DEC-095 settled that
a note is chosen by how it is keyed and never by how loud it is, and that ruling
was about which of several signals to read on an empty-handed survey. **What is
not settled is whether a candidate may displace a station already being read when
it is thirty-five decibels quieter**, and that is the question all three of these
share. It is in `OUTPUT.md` section 4.

Neither bar failure was fixed here. Both are attributed, which is what the work
order asked for where a fix is not clear, and the shared mechanism is named rather
than repaired on the way past (§12.6).

---

**SCHEDULED AS ITS OWN WORK ORDER, 2026-08-18, AND NOTHING IS RED FOR IT ANY
MORE** (HM-DEC-129). `tightfist-easy` was fixed by HM-OPEN-035 — the fault there
was the confidence scale rather than the survey — and `prosigns-easy` no longer
asserts HM-DEC-114's bar, because a message whose opening is gone before the
detector has found it is a different claim from a loud clean signal read wrongly,
and **no real station produces it**, because a CQ repeats. The 400 hertz case was
closed by HM-DEC-127's floor.

**That leaves this entry with no red test behind it and it is still the largest
single defect in the decoder.** Three sightings stand: the 400 hertz image, the
prosigns fixture settling at 675 on a 615 signal, and the two-station recording
taking three moves from cold. HM-DEC-127's floor protects a station already
confirmed; **nothing protects the first choice.** A defect with nothing red
pointing at it is the kind that stays unfixed for a year, which is the reason this
paragraph exists.


---
id: HM-OPEN-034
status: open
owner: claude
raised: 2026-08-18
severity: none
refs: HM-DEC-127, src/Hamlet.RadioEngine/Cw/CwToneSurvey.cs, tests/Hamlet.RadioEngine.Tests/Cw/CwDisplacementFloorTests.cs
---

A station at 350 hertz is not read, and was not read before HM-DEC-127 either.

Found while writing the control for that ruling — the test that proves the new
floor has not made the tracker deaf to a real move. Every pitch
`ASignalAtTheWrongPitchIsStillFound` covers is found and read; 350 comes back as
`■■ ■■■■ ■` after two moves. **Measured either side of the change and identical
character for character**, so it is a pre-existing hole rather than one this
ruling made, and it is recorded here rather than asserted in a test that would
then be red for something nobody has decided to fix.

Fifty hertz above `MinimumToneHz`, so the likeliest cause is the bank's own edge:
the survey needs bins far enough from a candidate to sample the band beside it,
and near the bottom of the range there are fewer of them on one side. That is a
hypothesis and not a measurement.

**Severity none.** The IC-7300's CW pitch range is 300 to 900 hertz (Full Manual
p. 4-14) and the decoder's own default is 600, so a station at 350 is somebody
who has tuned a long way from where anybody normally sits. Named and left
(§12.6).

---
id: HM-OPEN-035
status: closed
owner: claude
raised: 2026-08-18
closed: 2026-08-18
severity: slows
blocks: TheEasyTierIsReadWhole(tightfist-easy)
refs: HM-DEC-114, HM-DEC-115, HM-OPEN-033, src/Hamlet.RadioEngine/Cw/CwGapClasses.cs
---

`tightfist-easy`'s placeholder was the confidence scale rather than the boundary,
and it is fixed.

**The boundary was right and the centre was not.** Traced with the fit's own
numbers printed at the moment the character was judged. The fixture's element gaps
are 80 milliseconds and its character gaps 162; the gate measured the two gaps
inside the first `S` at 85 and 75, which is right; the fit's boundary was 89,
which classifies all of them correctly, and its element class **centre was 49**.
Confidence is measured from the boundary toward the centre, so:

```
Toward(85, cut 89, centre 49) = 4 / 40  = 0.10
Toward(75, cut 94, centre 55) = 19 / 39 = 0.49
```

A character whose pattern was `...` and whose elements were clean came back as a
placeholder at 28.6 decibels over the noise. Four seconds later, with the window
full of this fist's own gaps, the same pattern read as `S` at 0.98.

**What dragged the centre down was the detector, not the sender.** The rolling
window still held gaps of 15, 20, 30 and 35 milliseconds from before the signal
was acquired. **Twenty-five is the shortest dit this radio can send** —
`CwToneSurvey.ShortestDitMs`, forty-eight words a minute, the fastest its own
keyer goes — so nothing below that is a silence anybody left. They are dropped
before the fit rather than trimmed after it, because they spoil the class centres
and not merely their edges.

**The whole corpus was re-decoded either side of it.** Twenty-four recordings,
six of which move:

| recording | before | after |
|---|---|---|
| `tightfist-easy` | `TE■T DE TEST K` | **`TEST DE TEST K`** |
| `fast-working` | `■ D ■E ■AEL T I■ ALEK` | `V D ■E ■AEL T I■ ALEK` |
| `coverage-edge` | 7 moves | 5 moves, nothing decoded either way |
| `fast-edge` | 1 move | 3 moves, nothing decoded either way |
| `exchange-working` | `SE<AS> F EA R` | `ESE<AS> FEEA R` |
| `two-station-second` | `LL DE W1XYZ K` | `D DE W1XYZ K` |

One easy-tier bar goes green, one opening character comes back, two edge tiers
move their move counts around while decoding nothing, and two working-tier
transcripts shuffle within text that is unreadable either way. HM-DEC-114 makes
the easy tier pass-or-fail and says the working tiers assert how the decoder
degrades rather than that it reads everything, so nothing any test asserts moved
except the one that was meant to.

**Nothing here raises a confidence by adding a term to it** (HM-DEC-048). The
worst measurement still wins and no term may lift a score; what changed is the
population the scale is fitted to, and a scale fitted partly to the detector's own
flapping describes the detector rather than the sender.

---
id: HM-OPEN-036
status: closed
owner: tim
raised: 2026-08-18
closed: 2026-08-19
severity: none
refs: CLAUDE.md §1, HM-DEC-131
---

`CLAUDE.md` §1 is not strictly newest-first at its head.

Read out in file order, the first five rows are HM-DEC-128, **HM-DEC-130**,
HM-DEC-129, HM-DEC-127, HM-DEC-126. The table's own instruction is "every ruling,
most recent first", and 130 sitting second means the newest ruling is not the one
a reader's eye lands on.

**The cause is known and is Tim's own**: insertions went in at a fixed anchor
rather than at the true head, so each new row landed under whatever was already
there rather than above it.

**Reported and deliberately not corrected.** A ruling is never edited (§1), and
while re-ordering rows is not editing their content, doing it in passing during a
session that came to write two status files is exactly the kind of unrelated
repair §12.6 exists to stop. It is one move, it should be one deliberate move, and
whoever makes it should decide at the same time whether the anchor that caused it
gets fixed or whether the table simply gets read from the top each time.

Severity **none**: nothing is blocked and no ruling is lost. What it costs is that
`RULES_AT` cannot be taken from row one, and this session took it from the highest
id present instead.

**CLOSED 2026-08-19. The table is newest-first, the cause is named, and a test
holds it.**

Six rows moved and none was edited: HM-DEC-135 down to its own day, and the
same-date runs 130/129/128, 104/103/102/101 and 83/82 put in descending order.
**The cause was two habits rather than one**, both visible in the history and
neither a script in this repository: `5d00bd4` and `303c4f4` inserted a row
immediately below the top row rather than above it, and `d263f95` pasted a block
of four rulings in the order they were ruled, which is oldest-first inside a
newest-first table. §1 now states the insertion point and the batch order in its
own header, where the next delivery will be composed, and
`DecisionLogOrderTests` fails on any inversion.

**Two things were found doing it and neither is corrected here.** HM-DEC-051's row
is dated 2026-08-14 and HM-DEC-050's is dated 2026-08-15, so their dates and their
ids disagree about which is newer; a row's date may be the day the ruling was made
rather than the day it was written down, and guessing which of the two is wrong
would falsify the record. And **two different rulings carry the id HM-DEC-088**,
which is HM-OPEN-046. Both are named in the test as known exceptions rather than
sorted away.

---
id: HM-OPEN-037
status: open
owner: tim
raised: 2026-08-18
severity: none
refs: CLAUDE.md §3, HM-OPEN-016, HM-OPEN-017
---

The two items marked `severity: hard` block work that no longer exists.

`HM-OPEN-016` blocks "merging `feature/honest-cw-detection`", a branch HM-DEC-113
brought back to `main` and whose whole practice that ruling ended.
`HM-OPEN-017` blocks "finishing session 1 of the batch brief", which finished
several work orders ago.

So `TOP_SEVERITY` reads **hard** out of the record while nothing is actually
stopped, and any status file counting severities out of `OPEN_ISSUES.md` will keep
saying so.

**Not softened, and that is the point.** §3 is explicit that a severity is never
lowered to make the picture look better, and a session deciding on its own that
somebody else's `hard` has gone stale is doing exactly that with extra steps. What
is wrong here is not the severity but the `blocks:` line underneath it, which
names work that has been done — and whether either item still has a live blocker
under a different name is a reading of two long entries that deserves its own
sitting rather than a paragraph at the end of an unrelated session.

---
id: HM-OPEN-038
status: open
owner: tim
raised: 2026-08-18
severity: none
refs: CLAUDE.md §4, §13.4, §12.4; HM-DEC-074; HM-DEC-082; HM-DEC-133
---

The transmitter's power output is not stated anywhere in `CLAUDE.md`, and §13.4's
hazard line does not supply it.

Found while writing that line. §4's header calls the radio an "HF/50 MHz
transceiver" and names no wattage; no row in its table cites a page for one; and
`100 W` appears nowhere in the file. **The figure is genuinely absent rather than
merely uncited.**

**There is a good reason it never arrived.** HM-DEC-074 and HM-DEC-082 both rule
that Hamlet reports power as a percentage of the radio's own range and **never as
a wattage** — because it cannot know what a percentage means in watts at this
frequency into this load. So no part of the application has ever needed the
number, and §4 records what the application needs.

**Why it is worth having now, and only now.** §0.2 is about what this software can
do to the physical world, and "keys a transmitter" and "keys a hundred-watt
transmitter" are different warnings to somebody who has just arrived. The hazard
line currently says the first.

What would close it: the page in Full Manual `A7292-4EX-6` that states the RF
output, added to §4 as a cited row, after which §13.4 can name it. **Not filled in
from general knowledge** — §4's whole discipline is that a figure comes with the
page it was read from, and a hazard line is the worst place in this file to break
that (§12.4).

Severity **none**: nothing is blocked, no ruling depends on it, and the hazard is
correctly stated without it.

---
id: HM-OPEN-040
status: closed
owner: claude
raised: 2026-08-18
closed: 2026-08-18
severity: slows
blocks: the operator finding the calling cycle at all
refs: HM-DEC-098, HM-DEC-063, HM-DEC-072, HM-DEC-086, HM-DEC-113
---

"Repeat send every 30 seconds" cannot be done because **no control is called
that**, the widget that does it is on no preset, and the version number cannot
tell the operator whether his build has it.

**It is not HM-DEC-113 and that was checked first.** The cycle is on `main`:
`5d00bd4` built the engine at 13:34 and `d8f6ce9` the face at 13:44 on
2026-08-18, with `29df4b2` after them. No branch is involved.

Three separate faults, each on its own enough to produce the report:

**The name.** Nothing in the application contains the string "repeat". The
widget is `Call CQ on a cycle`, and its interval is a field inside it rather
than part of its name. An operator hunting for the words he was told are the
feature finds nothing.

**No preset carries it.** `Widgets.AutoCall` was registered in the tray and
placed on none of the three layouts — not "Getting started", not "Listening
around", and not "Making contacts", which is the one with the terminal, the send
controls and "did anybody hear me" on it. So it was reachable only by somebody
who already knew to go to the tray and look, **which is HM-DEC-072's own shape:
ruled, built, and never invoked.** Fixed by appending it to "Making contacts",
appended rather than fitted in so nothing already there moves.

**The version could not have told him.** `Directory.Build.props` last changed on
2026-08-17 and still read `1.9.0` after a whole feature landed on the 18th, so
today's telemetry reads `appVersion 1.9.0` on builds that both do and do not
contain the cycle. HM-DEC-063 rules that a minor version "adds a capability the
operator can see and use", and three landed since 1.9.0: the calling cycle, scan
results that tune, and favourite notes. **The session that shipped them did not
bump it, and that session was mine.** Now 1.10.0.

Closed by the three fixes above. What it cost is recorded rather than tidied
away: an operator was told a feature existed, could not find it, and nothing on
his screen or in his telemetry could have told him whether he had it.
