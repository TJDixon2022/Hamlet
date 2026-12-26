# README FIRST: Hamlet

```
PROJECT:  Hamlet. Master copy: github.com/TJDixon2022/Hamlet (public)
CURRENT:  1.13.295, unit 610
UPDATED:  2026-12-26
OWNER:    Tim Dixon
KEPT BY:  the Hamlet project. This file is updated in the same commit as every unit and every night.
STANDARD: 9.1.0
STATE:    idle
```

Read this file first. It is how this project explains itself to Tim, to other projects and to any agent reviewing
it. What could not be confirmed from the repository says "not known". Written to `README-FIRST-RULES.md`.

**Who should read what**

| You are | Read |
|---|---|
| A Claude session working in this repository | all of it, then `CLAUDE.md` |
| A session or agent in another project | sections 1, 2, 7 and 8 |
| The status panel | sections 1, 4 and 9 |
| Tim | sections 1, 8 and 9 |

---

## 1. What it is

Hamlet is a Windows desktop application that controls an Icom IC-7300 amateur radio over its single USB cable. It
sends and receives Morse (CW), works the digital modes FT8, FT4, PSK31 and Olivia, shows the radio's spectrum, and
explains to a newcomer what is on the air. It is Tim's own project, meant for public release under GPL-3.0
(HM-DEC-004); it has not been released.

**A mistake here can key a transmitter.** Hamlet transmits on the air, into the operator's own antenna, on a licensed
station (HM-DEC-156). A fault could send something the operator did not ask for, fail to stop, or transmit outside
his licence. Short of that, a wrong decode can make him act on something nobody sent.

| Where | What |
|---|---|
| Repository | github.com/TJDixon2022/Hamlet, trunk `main` |
| Local folder | `C:\Source\HamLet` |
| LABMACHINE | Development PC. No radio has ever been attached (`SHACK_FACTS.md` FACT-004) |
| The shack PC | Runs Hamlet with the radio. Its computer name: not known |

## 2. Goals and rules

**Prime directive** (`CLAUDE.md` 0.0, HM-DEC-009, verbatim):

> **Never present a guess as a decode.** What Hamlet shows on screen is
> what was actually on the air. Uncertainty is displayed as uncertainty —
> a low-confidence character is marked, a failed decode is silence, and a
> mode identification below threshold says "unknown", not its best guess
> dressed as an answer.

**Second principle** (0.0.1): when a decode is wrong or missing, the app's own record must be enough to tell whether
the fault is in the signal, the radio or Hamlet.

**Current goal** (`PHASE_PLAN.md`, set 2026-09-25): Hamlet meets the CW requirements in `CW_REQUIREMENTS.md`.

**Lines never crossed**

| Line | Source |
|---|---|
| Every path that keys the transmitter has an abort on the same thread, with nothing awaited | `CLAUDE.md` 0.2 |
| One operator click, one transmission. Never on a timer, on a decode or by a scan | 0.2, HM-DEC-156 |
| Never outside the operator's licence privileges | 0.2, HM-DEC-029, HM-DEC-089 |
| A scan that moves the dial has a visible stop, and never runs while transmitting | 0.2.1, HM-DEC-107, HM-DEC-244 |
| Radio knowledge stays in the engine, never in the screens | `rules/design.md` 0.1 |
| A mode that reached or read the air before a unit still does after it | HM-DEC-165 |
| No callsign, name, location or message text in telemetry, and no upload | HM-DEC-018 |

**Engineering directives** (`CLAUDE_CODE.md` section 12) are optional and are not switched on here.

**Where Hamlet departs from the standard**

| Departure | Ruling |
|---|---|
| All work is on `main`: no unit branches, no merge queue. The one exception is a night's own `night/<date>` branch | HM-DEC-113, HM-DEC-306; the exception is answer q5 in `NightShift/NIGHTSHIFT.md` |
| No whole test suite: named tests, plus at most one engine line and one app line per unit | HM-DEC-155, HM-DEC-301 |

## 3. How it works

| Part | Does |
|---|---|
| `src/Hamlet.RadioEngine` | The radio link (CI-V), audio, CW decoding, PSK31, Olivia, scanning, transmit, band and licence data |
| `src/Hamlet.App` | The Avalonia windows, settings and telemetry |
| `src/Ft8Sharp` | The FT8 and FT4 codec, a port of `ft8_lib`, with its own licence and version (HM-DEC-152) |
| `src/Ft8Sharp.Deep` | Decoding improvements beyond the port, kept apart from it (HM-DEC-153) |
| `data/` | Cited facts: band conventions, US licence privileges, calling frequencies, word lists |

**CW reading** is done by DeepCW, a published neural network by `e04` (MIT), ported as `CwDeepReader` and on since
HM-DEC-308. Hamlet's own network, `CwLearnedReader`, hears the same audio: it names the prosigns, gives the panel its
pitch and speed, and prints instead when the radio's CW pitch is under 450 Hz. One line, `CwRules.DeepCw`, switches back
to it. The older sequence reader is kept, switched off.

**A doubted letter prints dimmed** (HM-DEC-309). DeepCW reads the same sound twice more, at 0.90 and 1.25 times the speed
(`CwCheckReadings`), and a letter is dimmed where a reading that can hear its pitch does not have it (HM-DEC-310). No
letter is changed or dropped for it. Readings that fall behind on a busy PC start again, three times at most.
`CwRules.CheckReadings` switches it.

**Park & record** (HM-DEC-313). Hamlet records everything it hears on one spot, five minutes at a time. It needs no press
(HM-DEC-316): Hamlet opens at sign-in, waits for the radio (`RadioWait`), and records when it answers, until Stop or the radio goes off. A second reading of each piece (`ParkSorter`) keeps the stretches with Morse in them and deletes the
rest. What it kept is in `captures\parked`, never in this repository, and in the `Caught` list. It never tunes or transmits.

**The clock's minutes** (HM-DEC-315). While it records, the minute from each :00 and :30 UTC is kept untouched and sent to the library,
chosen by the clock alone (`ParkClock`), so that what Hamlet cannot read is kept too.

**The measure** (unit 610). `tools/Hamlet.CwMeasure` says how well each sender is read, on PRACTICE (`tests/fixtures/cw/PRACTICE.md`) or on
any folder of recordings with keys. EXAM is kept outside every repository, and opening it is written down. Its guide is beside the tool.

**The recordings' library** (HM-DEC-314). Once the operator pastes the address of a private repository of his own in `Caught`,
each sorted session's kept Morse goes there by itself (`ParkLibrary`, over the git already on the PC). `LibraryGate` asks the
address without a login first, and a public one is refused. The library holds the recordings, a draft of what was sent, `index.csv`
with the split by operator, and `nights.txt`. Where its address is, is in the settings on the radio's PC and nowhere here.

**How a unit runs.** The planner commits `WORK_INSTRUCTIONS.md` to `main`. A Claude Code session runs it there,
unattended (HM-DEC-307), pushes status as it goes, and ends with one `report: unit <n> <outcome>` commit holding
`output.md` and this file. A session takes the lock first: `tools\arbiter\lock.bat take C:\Source\HamLet`.

| To | Command, from the repository root |
|---|---|
| Build | `dotnet build Hamlet.sln` (warnings are errors) |
| App line | line 7 of `docs/carry-forward-tests.txt` (328 tests, about 3 min) |
| Engine line | line 9 of the same file (497 tests, about 15 min) |
| How well each sender is read | `dotnet run -c Release --project tools/Hamlet.CwMeasure -- practice`, 8 min with 12 workers |
| The five outside tools | `python tools/standard/code-check.py --unit <n>`, about 30 min; commit `code-check/` |
| One test | `dotnet test <project> --no-build --filter "FullyQualifiedName~<name>"` |
| Run the app | `dotnet run --project src/Hamlet.App` (not run by this unit). A simulated "Training radio" needs no hardware (HM-DEC-026) |

Never run plain `dotnet test` on the solution, although `PROJECT_CARD.md` gives it as `TEST_CMD` (HM-DEC-155).

## 4. Records

| File | Holds | Written by | Read by |
|---|---|---|---|
| `CLAUDE.md` | What every session needs, and which rules file to read for what | Sessions, on Tim's ruling | Every session |
| `rules/` | The rules in force, by kind of work: `design.md`, `radio.md`, `cw.md`, `test.md`, `verify.md`. `RULINGS-SORTED.md` says which rulings are live | Sessions, on Tim's ruling | Before that kind of work |
| `DECISIONS.md` | Every ruling: the table, then the full entries, newest first, never edited | Sessions, on Tim's ruling | Search it by id or word |
| `PROJECT_CARD.md` | Standing facts; changed only by ruling | Sessions, on Tim's ruling | The status panel, the standard's scripts |
| `PROJECT_STATUS.md` | What is happening now | The running session | The status panel |
| `WORK_INSTRUCTIONS.md` | The current unit | The planner | The executing session |
| `output.md` | The last unit's report, and the asks still open | The executing session | Tim, the planner |
| `PHASE_PLAN.md`, `PHASE_STATUS.md`, `PHASE_OUTCOME.md` | The phase, its steps and where they stand | The planner and units | The planner |
| `RUN_LEDGER.md`, `PARKED.md` | Unattended runs, and questions they parked | Scripts in `tools/arbiter` | Tim, the planner |
| `OPEN_ISSUES.md` | Open questions, with owner and severity | Sessions | Every session |
| `SHACK_FACTS.md` | Facts about the real station | Sessions, from Tim | Read before advising on the radio |
| `CW_REQUIREMENTS.md`, `CW_SPEC.md` | What the CW reader must do | The planner | CW units |
| `docs/cw-scoreboard.md` | CW reading scores over time | CW units | CW units, a guard test |
| `NightShift/` | Night tasks, reports and answers | Night runs and reviews | Night runs, Tim |

On the operator's PC, `%AppData%\Hamlet` holds his settings, contact log (`contacts.adi`), telemetry, captures and
scans. None of it belongs in this public repository.

## 5. How it is implemented

- **Stack:** C# on .NET 8, Avalonia 11.3.0, CommunityToolkit.Mvvm 8.4.0, NAudio 2.2.1, System.IO.Ports 8.0.0,
  Microsoft.Data.Sqlite 8.0.10, Microsoft.ML.OnnxRuntime 1.31.1. Tests: xUnit 2.9.2, no mocking framework.
- **Rules for the code:** `AI_CODE_GUARDRAILS.md`, and `rules/design.md`. American spelling.
- **Machine facts** are cited to a page of Icom's manual in `rules/radio.md` section 4, never recalled from memory.
- **Version:** one number, in `Directory.Build.props`. The minor is the phase, the patch is the unit (HM-DEC-150).
- **Releases:** none yet. There is no installer and no CI. How a release will be made: not known.

## 6. Setting up a PC

| Need | Detail |
|---|---|
| Windows | The audio layer is Windows only. LABMACHINE runs Windows 11 |
| .NET SDK | One that builds `net8.0`. LABMACHINE has 11.0.100-rc.3 and builds with 0 warnings |
| Git | Clone to `C:\Source\HamLet`; scripts name that path |
| `ft8_lib` | Needed by the FT8 read guard, which skips without it. Clone `https://github.com/kgoba/ft8_lib.git` to `C:\Source\ft8_lib` at `9fec6ca39886edbf96f4f5e71edc76da5074e871`. Never committed here |
| Python | For the status and night scripts. Minimum version: not known |
| To use a radio | An IC-7300 on USB. CI-V USB port "Unlink from [REMOTE]", 115200 baud (`SHACK_FACTS.md` FACT-001) |

## 7. Working with other projects

- **Partners:** none (`PARTNERS: none` in `CLAUDE.md`). No other project's interface is used, and none is known to
  use Hamlet's.
- **Pins:** `ft8_lib`, at the commit in section 6.
- **Shared files:** the standard's, applied from ProjectStandard by `tools\standard\sync-standard.ps1`. Never edit
  them here; `STANDARD.md` lists them.
- **To ask Hamlet for something,** push a branch `request/<FROM>-<nnn>` to this repository, using
  `tools/templates/request.template.md`.
- **This repository is public.** Put no key, customer name or other project's private detail in anything pushed
  here, a request included.
- Do not run Hamlet against the radio, or change its transmit code, from another project's session.

## 8. What to watch out for

| What happened | What to do |
|---|---|
| The CW Stop sent one silent frame, with no PTT-off fallback (T-20, fixed in unit 603) | Send every stop through `TransmitAbort.Fire`, and raise logs only after both frames have gone |
| Both scanners could move the dial while the radio was transmitting (T-25, fixed in unit 603) | Before any tuning write a scan makes, ask the radio with `IsTransmittingNowAsync`; the last poll is not enough |
| A scan that left the dial keeps a note, and the next scan overwrites it (unit 603) | Not changed. A question for Tim in `output.md` |
| DeepCW is sure of itself when it is wrong (unit 604) | Do not take a bright letter as proof. Since unit 605 some wrong letters are dimmed; most are still bright |
| Six board references were corrected (unit 606), so 300 became 320 | Fairer marking, not better reading. Compare a score only with one marked the same way |
| Claude Code stopped a background tools run when memory ran low (unit 606) | Another project's run was using the PC too. Stop only your own leftover processes, then watch free memory while it runs |
| Mutation testing reruns the chosen tests for every change it makes (unit 606) | Give `code-check.py` a `--filter` without the long recordings, or it hits 30 minutes and measures nothing |
| A test asked whether background work had caught up before the work had begun, and failed by chance (unit 606) | Wait for the work to say it has started |
| Test runs and builds ran out of memory while McAfee's `mc-fw-host` held 21 GB (unit 605) | Check free memory first, run one test line at a time, and build with `-m:1 -nodeReuse:false` |
| `sed -i` and `grep -r` over `bin` folders time out while tests run (unit 604) | Search with `git grep` |
| Three sessions worked on a branch, and Tim ran his radio against code without their work (HM-DEC-113) | Commit and push to `main` |
| Three sessions died waiting in polling loops (HM-DEC-155) | Run tests in the foreground with a time limit; no whole suite |
| The FT8 guard skipped quietly in unit 601, because `ft8_lib` was missing | Read the skipped count, not only "Passed" |
| Months of green tests hid a fault, because the fixtures repeated the code's mistake (HM-DEC-094) | When a test passes and the radio disagrees, suspect the fixture |
| Two units chased a fault in an empty folder on a PC with no radio (FACT-004) | Nothing on LABMACHINE is evidence about the radio |
| Sessions advised changing radio settings that were already right (FACT-001) | Read `SHACK_FACTS.md` first |
| The app line's test host crashed once after 114 of 278 tests (HM-OPEN-091) | Read the total, not only the failures; 305 is a whole run since unit 608 |
| Five app-line tests failed once inside the line and passed alone (T-28) | Report such a failure; do not rerun until it passes |
| Park & record's sorting took about 8 minutes for a 5-minute piece while other work filled the PC (unit 607) | It runs at the lowest priority on purpose. Nothing is lost: pieces wait. Leave the PC to it overnight |
| The sorter's tests with the real network took minutes, too slow for mutation testing (unit 607) | Test its rules through `MakeReader` with a stand-in, and leave a few tests with the network |
| Avalonia's test host paints nothing, so a picture needs Skia (unit 607) | Make it in a throwaway project outside the repository with `UseSkia()` and `UseHeadlessDrawing = false` |
| Stryker does not follow the headless window tests, and says no test reaches code they run (unit 607) | Read AltCover for the app's screens, and make a few faults by hand |
| Two tests timed a thread that runs at the lowest priority, and starved in the engine line (unit 607) | Give such a thread normal priority in a timed test, and build nothing while a line runs |
| Windows' sign-in helper words a missing login differently from git (unit 608) | `LibraryGit` knows both. A new wording shows as "did not answer": add it there |
| Readings that agree can all be wrong, being one network (unit 608) | Say "agreement between readings", never accuracy. In the proof the strongest made call agreed less than a weak one |
| A test let background work finish within one second by the clock, and a busy PC outlasted it (unit 608) | Wait for the work itself, and carry the last answers out with silence |
| Stryker switches its faults into the whole engine, whichever files it is given (unit 608) | Every test that reads sound becomes ten times slower. Leave out the tests with the real reader or a real git: then it finishes in 40 minutes |
| Five Stryker workers ran the PC out of memory (unit 608), and three ran it low (unit 609) | Two, and even then one run of four that got that far stopped for memory |
| A gate of made noise passed while October's own recordings printed four more letters in silences (unit 609) | Judge noise on real recordings too, and just before a call, where the quiet rule lets strays through |
| `code-check.py` was started without a filter and stopped after a few minutes (unit 609) | Copy the filter from the last `code-check\` file and add the unit's own fast tests |
| The scoreboard tests slow whatever runs beside them, and seven waits on the engine line ran out (unit 609, HM-OPEN-099) | Run the failed ones by themselves before believing a red line |
| Test runs that read sound took over 8 minutes when put together (unit 609) | Build Release, split them by test case and run two at a time: 2 to 3 minutes each |
| The wild bank's last six columns hold letters right in some rows and right less errors in others (unit 610) | Read the note above that table before comparing two rows |
| A long parallel read on the shared thread pool starves every test beside it (HM-OPEN-099, unit 610) | Use `OwnThreads.ForEach`; a test refuses `Parallel.For` in the scoreboards |
| `SESSION.lock` is not in `.gitignore` | Never commit it |
| The sync leaves `PLANNING_PROMPT.md` alone when the version is unchanged (unit 602) | After changing the card or a `CC-RULE:` line, regenerate it as unit 602's `output.md` says |

## 9. Where things stand (2026-12-26)

| Item | Value |
|---|---|
| State | idle; **ready** for the next unit |
| Phase | CW requirements: steps 0 to 2 done; 3 to 7, 9 and 11 partial; 8 and 12 not started (`PHASE_STATUS.md`) |
| Last unit | 610: `tools/Hamlet.CwMeasure` says how well each sender is read, on PRACTICE; EXAM is built and empty. One untouched minute every half hour goes to the library. Hamlet opens at sign-in, waits for the radio and records by itself |
| Last night | 2026-12-08, second night: reviewed, approved and on `main` |
| Tests (passed / failed / skipped) | Unit 610: app line 328 / 0 / 0; engine line 497 / 0 / 0. Tests on neither line that fail: HM-OPEN-093, 094, 096 and 097, and `output.md` section 4 |
| Open defects | Night findings T-22, T-26, T-27 and T-28 (`NightShift/tasks.json`); HM-OPEN-091 to 097. HM-OPEN-092 concerns the dial |
| Open questions for Tim | The state of eight old rulings (unit 606's `output.md`), the asks at the end of `output.md`, and the open entries in `OPEN_ISSUES.md` that name him |
| Waiting on others | Requests Hamlet-001, 002, 004 and 005, in ProjectStandard |
| Next | Tim: update the radio's PC to 1.13.295 and open it once; say what "80%" means (each sender or all together, and whether signals too weak to copy count); yes or no to the pitch move (`output.md` section 3) |

## 10. Version history

One row per change in behaviour since the CW reader was last replaced; `DECISIONS.md` has the rest, and
`CHANGELOG.md` stops at 1.9.0.

| Version or unit | Date | What changed |
|---|---|---|
| 1.13.295, unit 610 | 2026-12-26 | Hamlet opens at sign-in, waits for the radio and records with no press, writing nothing to it (HM-DEC-316). One untouched minute every half hour goes to the library first (HM-DEC-315). The measure, PRACTICE and EXAM. Nothing that reads, prints or dims changed |
| 1.13.294, unit 609 | 2026-12-25 | What is kept goes to the library once an hour while recording. Strength is measured only inside the filter. The capture sheet, a kept recording's sheet and the record name the part of the filter DeepCW does not hear. A turned CW pitch starts a new piece. Moving the sound to where DeepCW hears is built and off |
| 1.13.293, unit 608 | 2026-12-24 | The kept Morse goes by itself to a private repository of the operator's own, with a draft, an index split by operator and a line a night (HM-DEC-314). Off until he pastes its address. Nothing that reads, prints, dims or keeps changed |
| 1.13.292, unit 607 | 2026-12-24 | `Park & record` and `Caught` on the CW tab: everything heard on one spot is recorded and only the Morse kept (HM-DEC-313). Nothing that reads, prints or dims changed |
| 1.13.291, unit 606 | 2026-12-23 | A check reading votes only on a letter it can hear, so a station under 444 Hz or over 960 Hz is no longer dimmed throughout. Readings that fall behind start again by themselves, and the status line says so once (HM-DEC-310) |
| 1.13.290, unit 605 | 2026-12-22 | A letter DeepCW's check readings do not have prints dimmed (HM-DEC-309): 3 of 17 wrong letters on the owner's recordings, from none. Letters print about half a second later. The capture sheet and the record count the dimmed |
| 1.13.289, unit 604 | 2026-12-22 | DeepCW reads CW (HM-DEC-308): 297 from 286 on the owner's recordings. The capture sheet and the record name the reader that printed |
| 1.13.288, unit 603 | 2026-12-21 | The CW Stop sends PTT off after the stop code and records both; no scan moves the dial while the radio transmits, and a CW scan says when the dial was not put back |
| Unit 602 | 2026-12-21 | No product change. Units are unattended (HM-DEC-307); the FT8 guard runs on LABMACHINE; this file written |
| Unit 601 | 2026-12-21 | No product change. Standard 8.6.0; Hamlet stays on `main` only (HM-DEC-306) |
| 1.13.287, unit 600 | 2026-11-07 | The network's probability is kept per letter; nothing on screen changed (HM-DEC-305) |
| 1.13.286, unit 599 | 2026-11-06 | The learned CW reader is on (HM-DEC-304) |
| 1.13.285, unit 598 | 2026-11-05 | Its second model, still off (HM-DEC-303) |
| 1.13.284, unit 597 | 2026-11-05 | The learned reader added, off (HM-DEC-302); the run budget (HM-DEC-301) |

## 11. Keeping this file current

Updated in the same commit as every unit's report and every night's record, to `README-FIRST-RULES.md`. Hamlet adds
one rule: it is public, so another project's private detail never goes in it.
