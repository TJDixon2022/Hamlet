# Nightly report: 2026-12-08, second night (tasks from the Atlas)

## 1. Summary

- **Target:** 19 tasks from the Atlas (T-1 to T-19), started with `/nightshift go` at 13:01, stop time 19:01.
- **Night type:** tasks (tests, static analysis, complexity and one refactor).
- **Branch:** `night/2026-12-08`, from `main` at `c8d7adaf`. **Kept local and not pushed:** question q5 (night branches against HM-DEC-113 and `CLAUDE.md` §9.5.1) is unanswered. The `go` command created the branch.
- **Ended:** all work done at about 13:50, well before the stop time of 19:01.

The night deleted the empty `CwPitchStripControl.cs` and wrote 26 tests in four files. Each test was shown to fail against a deliberate break of the code it guards. The four capture files T-1 named are now at 100% of lines, from 81 to 96%.

Static analysis of the 44 swallowed-exception findings (RCS1075) found 41 deliberate and 3 real risks. The cold review then found a worse one next to finding 2: **the CW catch scan writes the dial back while the radio is transmitting** (T-25). The worst of the static findings is the CW keyer's Stop, which sends one frame, swallows a failure and has no PTT-off fallback, while the FT8 path does both (T-20). Both are yours to rule on.

The complexity measurements show that the two most complex functions in the tree, `BankFind` and `HandOver`, do not run under the shipped defaults: `BankFind` is switched off in `CwRules`, and neither runs while the learned reader is built (finding 5). MainWindowViewModel.cs is now measured by area.

Six of the 13 report lines duplicated stored tasks and were dropped; seven wait on your answers.

## 2. Cold review

**Review of the night:** first verdict **object**, 4 objections; second review **accept**, 0 open. Full record: `cold-review-night.md`.

The reviewer's line: *the night answered all four objections; rule on T-25 first, because it is a tuning write while transmitting.*

1. Two capture tests pinned defects (a back-in-time chunk written twice, and a lost chunk counted nowhere). Answered: the tests were corrected in `0ab506fa`, and the defects became T-26 and T-27.
2. See 1.
3. Finding 5 blamed the learned reader alone. Answered: rewritten.
4. Missed: the CW catch scan writes the dial back while transmitting. Answered: finding 0 and T-25, the first question.

Per change:
- `f8cbc8f9` delete `CwPitchStripControl.cs`: **accept**, no objections. The reviewer's one note: the Atlas still names the file until its next update. This night's Atlas update removes it.

## 3. Counts

| Category | This night |
|---|---|
| missing_tests (filled) | 4 files (T-1), 3 view models (T-5) |
| tests_added | 26 |
| hidden_errors | 4 (T-20, T-21, T-22, T-27) |
| potential_bugs | 2 (T-25, T-26) |
| too_complex (measured, report only) | 26 functions over 15 in the six CW and parser files; 37 members of MainWindowViewModel over 15 by Lizard's count, 15 at 14 or more by the night's own count |
| proven defects | 0 |
| production changes | 1 (a deletion) |

## 4. Findings

0. **The CW catch scan writes the dial back while the radio is transmitting** (found by the cold review of the night; the most serious finding).
   - `CwCatchScan.RunAsync` restores the home frequency for every end except `LinkDropped` and `BandChanged` (around line 647).
   - A scan that stops with `CwScanEnd.Transmitting` therefore calls `SetFrequencyHzAsync` straight away, while the radio may still be keying.
   - §0.2.1 says tuning writes happen "never while transmitting". `BandScanner` leaves the dial alone in that case, and its line says "a scan never moves the dial while anything is going out".
   - Sure: high, from reading the code; no test proves it yet. A tuning write during a transmission is yours to rule on. Task: T-25.
1. **The CW keyer's Stop is a silent single shot.** (The attempt itself is logged by `FrameTrace` before the write; it is a failure that goes unrecorded.) `KeyerCwSender.Abort` calls `Ic7300Rig.AbortCw` (`Ic7300Rig.cs:462`), which writes `17 FF` once, swallows any exception, and returns nothing. `CLAUDE.md` §0.2 names PTT off as the fallback. `TransmitAbort.Fire` writes both and returns an `AbortRecord`, but only `Ft8ArmedSend` and `Ft8TransmitSequence` use it. `TransmitAbort.cs` itself says `AbortCw` "swallows its exception, so an abort that did nothing and an abort that worked leave the same trace".
   - Sure: high, from reading the code. Not proven with a test, because the fix would be a transmit change and that ruling is yours.
   - Task: T-20.
2. **The CW catch scan reports "scan stopped" when the dial was not put back.** In `CwCatchScan.RunAsync` (around line 645), a failed `SetFrequencyHzAsync` is swallowed. `SetFrequencyHzAsync` throws on a radio NG or on no answer. Neither the line nor `scan.json` records the failure. The home note stays on disk and the next connect restores it. `BandScanner.GoHome` does record the same case as `Restored`.
   - Sure: high.
   - What the line should say is yours (§0.2.1, what the display asserts). Task: T-21.
3. **A settings save that fails is neither counted nor recorded.** `AppSettings.cs:1005`. §8 says a failed write is "dropped and counted". This one is only dropped.
   - Task: T-22.
4. **The remaining 41 RCS1075 findings are deliberate**, by group:
   - never-throw logging and capture files (12)
   - teardown of a port, audio device, database or feed (12)
   - clipboard and shell (5)
   - render or timer threads (2)
   - spot store caching (4)
   - lookups where unreachable is a condition (2)
   - restore paths that keep a note on disk (2, apart from finding 2)
   - the poll loop, which stops and lets values go stale (1)
   - the schema migration that treats any error as "column already present" (1)

   The last two are the weakest of the deliberate ones, and neither records why it stopped. Full list with the reason for each: section 4a.
5. **BankFind (71) and HandOver (69) do not run by default.** Corrected after the cold review:
   - `BankFind` was already off by default before HM-DEC-304, because `BankFinds` is in `CwRules.OffByDefault`.
   - Both are also called only when `!ColumnsFinding && !SequenceReading && _learned is null` (`CwEnvelopeDetector.cs:2121`). Since HM-DEC-304 the learned reader is on, so when it is built neither runs, and `_bank?.Hop` does not run either.
   - The learned reader is built only when the rig's passband is known. Without it `_bank` is null and `HandOver` returns at its first line.

   The function named `Hop` (60), the detector's own step, still runs. The sequence reader's `Decode` (32) and `Lane.Decode` (38) are not built while the learned reader is on.
   - Whether to keep these behind their switches is yours (T-23). Refactoring them now would spend effort on code that does not run.
6. **CivDecode.Values (35), RsidCodes.Parse (33) and EmissionRange.Parse (34) are flat parse tables:** one decision per field or code, and they read easily. Not refactor candidates.
7. **MainWindowViewModel.cs, measured by member.** Lizard cannot parse it and counts it as one global function with complexity 35. The night's own brace-matching measure gives these figures (all approximate; areas are assigned by keyword):
   - 711 members, 12,869 lines inside members, 7,246 doc-comment lines, 2,798 blank lines.
   - Code lines by area:

     | Area | Code lines |
     |---|---|
     | rig/receive | 1,903 |
     | PSK31 | 1,206 |
     | transmit | 1,080 |
     | FT8/FT4 | 1,019 |
     | other | 886 |
     | audio/capture | 669 |
     | spots | 515 |
     | Olivia/RSID | 491 |
     | achievements | 431 |
     | settings | 353 |
     | CW | 193 |

   - Worst members: `ShowPsk31Cards` 31 and `ShowPsk31Channels` 30 (about 200 lines each), `ApplyRigState` 27, `SendUnslotted` 27, `NotePsk31` 20.
   - The table is `mainwindowviewmodel-members.tsv`. Task: T-24. This answers Atlas question q4: a split by area is possible, and PSK31 and transmit are the clearest seams.
8. **Capture coverage, before and after** (capture tests only, AltCover):

   | File | Lines before | Lines after |
   |---|---|---|
   | ContinuousCapture | 80.8% | 100% |
   | CaptureFeed | 85.2% | 100% |
   | TroubleWatch | 96.0% | 100% |
   | WavPieceWriter | 86.2% | 100% |
   | CwAutoCapture | 83.4% | 83.4% (not a T-1 file) |
   | AutoCaptureDisk | 85.2% | 85.2% (not a T-1 file) |

   The 18 existing capture tests all assert (21 to 39 assertions per file); none was judged to prove nothing.
8a. **Two capture defects the cold review found in tonight's own tests.** Both are now recorded as tasks, and the tests no longer pin them.
   - A chunk that arrives back in time is written as if it followed on, so the piece no longer adds up (T-26).
   - A chunk lost when a piece cannot be opened is counted neither as a drop nor as a hole, because `_expectedNext` is set before `Open` (T-27).
8b. **Two smaller notes from the review**, with no tasks:
   - `RigStateMonitor.cs:349`: one unexpected exception ends polling for the whole session, and `IsTransmitting` comes from that poll. Ranked "deliberate, weak" in 4a; it may deserve more.
   - `ReceiveHelpViewModel`: a refused write keeps a known `Was`, so it stays undoable, and Undo All writes the old value for a change the radio never took. Harmless but needless.
9. **App view models through the app line** (AltCover, 278 of 278 passing): AchievementWithinReach 0%, ReceiveHelpViewModel 24%, AchievementCard 62%, PhrasebookViewModel 86%. Tests were written for the first three. The app line is a subset of the app tests, so these figures are a lower bound.

### 4a. The 44 RCS1075 findings

| File:line | Decision | Why |
|---|---|---|
| App.axaml.cs:124 | deliberate | screen enumeration on restore |
| ModeAudioPlayer.cs:136 | deliberate | device teardown |
| AppSettings.cs:1005 | **risk (T-22)** | settings save lost uncounted |
| AppSettings.cs:1023, 1050 | deliberate | shell refuses to open a folder or file |
| StartupFacts.cs:95 | deliberate | telemetry write |
| MainWindowViewModel.cs:8302 | deliberate | callsign lookup, unreachable is a condition |
| MainWindowViewModel.cs:9853 | deliberate | feed teardown |
| MainWindowViewModel.cs:10572 | deliberate | telemetry write |
| MainWindowViewModel.cs:11101 | deliberate | clipboard |
| MainWindowViewModel.cs:21881 | deliberate | disconnect teardown (HM-DEC-051) |
| ScanViewModel.cs:355 | deliberate | scan already reported its own failure |
| BadgeWindow.axaml.cs:107 | deliberate | a notice not shown; the status bar still says it |
| DecisionLogWindow.axaml.cs:43, RigDiagnosticsWindow.axaml.cs:43 | deliberate | clipboard |
| WasapiAudioSource.cs:271, WasapiTransmitSink.cs:433 | deliberate | device teardown |
| WasapiTransmitSink.cs:267 | deliberate | no default endpoint is normal |
| ContinuousCapture.cs:277, CwAutoCapture.cs:317, CwCaseRoster.cs:376, CwCatchScan.cs:1266 | deliberate | never-throw record files. The capture's audio is kept even when its sheet is not (tested tonight) |
| RbnActivitySource.cs:246 | deliberate | a listener's fault never takes the feed down |
| SqliteSpotStore.cs:146 | deliberate, weak | ALTER TABLE treats every error as "already present" |
| SqliteSpotStore.cs:332, 415, 464 | deliberate | cache bookkeeping and close |
| StationDirectory.cs:129 | deliberate | unreachable, deliberately not cached |
| Ic7300Rig.cs:473 | **risk (T-20)** | the CW stop |
| Ic7300Rig.cs:635, 974 | deliberate | dispose and port close |
| RigStateMonitor.cs:197 | deliberate | bounded shutdown wait |
| RigStateMonitor.cs:349 | deliberate, weak | the poll loop stops on any fault; values go stale and the UI says so, but nothing records why it stopped |
| BandScanner.cs:530 | deliberate | restore failure is carried as `Restored` |
| BandScanner.cs:600, 616 | deliberate | home note write and delete |
| CwCatchScan.cs:654 | **risk (T-21)** | restore failure not reported |
| JsonlTelemetry.cs:117, 123, 153, 216 | deliberate | telemetry housekeeping |
| TrainingAudioSource.cs:168, TrainingSpectrumSource.cs:155 | deliberate | timer threads |
| (one with no file) | — | Roslynator reported it with no location |

## 5. Changes waiting for review

| Commit | Kind | Answers | Cold review |
|---|---|---|---|
| `f8cbc8f9` | refactor: delete `CwPitchStripControl.cs` | T-6, q2 | accept |
| `8cdbb30c` | test: `TheCapturePiecesHoldWhatArrivedTests` (9) | T-1 | review of the night |
| `bb699ba3` | test: `TheReceiveHelpWritesWhatItSaysTests` (8) | T-5 | review of the night |
| `df1dcf8c` | test: `WhoIsWithinReachTests` (5) | T-5 | review of the night |
| `5af99588` | test: `AnAchievementCardSaysWhatItHoldsTests` (4) | T-5 | review of the night |
| `0ab506fa` | test: stop pinning two capture defects | review objections 1, 2 | second review accept |

No product code changed apart from the deletion. The tests record what the code does today.

## 6. Decisions

- **Six report lines from the Atlas were dropped as duplicates** of stored tasks: T-7 duplicated T-1 and T-5, T-8 duplicated T-4, T-9 was folded into T-3, T-10 duplicated T-2 and T-4, T-11 duplicated T-6, and T-18 duplicated T-6. Rejected: running each twice.
- **T-18 (q2) was taken as the developer's yes to deleting the file**, since it was chosen as a task for this night. Rejected: waiting for a separate answer.
- **The night branch was not pushed.** q5 is unanswered, and HM-DEC-113 forbids a branch without the developer's ruling. Rejected: pushing as the template says, which would publish a branch the project's own rules have not allowed.
- **Coverage for the app line ran from a copy under `NightShift\.cov\`** (gitignored), because 93 tests look for `Hamlet.sln` above their binary. Rejected: instrumenting the real test output folder.
- **No whole test project was run** (HM-DEC-155, HM-DEC-301): one engine line and one app line, and each new test file alone by filter.

## 7. Left for later

- **Bug fixing**, each needing a ruling first:
  - T-20: CW keyer Stop, transmit.
  - T-21: CW scan restore wording.
- **Bug fixing**, needing a ruling first: T-25, the dial written while transmitting.
- **Bug fixing**, ready to run: T-22, the uncounted settings save; T-26 and T-27, the capture's backward and lost chunks.
- **Tests:** T-24, `ShowPsk31Cards` and `ShowPsk31Channels`. Also `CwAutoCapture.Listen` and `SaveTrouble`, at 83% (no task; small).
- **Refactor:** T-23 waits on whether the bank finder and lane handover stay.
- **Waiting on answers:** T-12 (six compiled-out tests), T-13 and T-19 (Ft8FixtureMaker), T-14 (stray `.new` file), T-15 and T-16 (q5), T-17 (q1, `.graphifyignore`).

## 8. Questions

1. **T-25: may the CW catch scan stop writing the dial back when it ended because the radio transmitted**, leaving the home note for the next restore as BandScanner does? Suggestion: yes; §0.2.1 already says never while transmitting.
2. **q5: may nightshift use `night/<date>` branches?** Suggestion: yes, as the one named exception to HM-DEC-113, created and pushed only by nightshift and merged only through the review. Tonight's branch is local until you answer.
3. **T-20: should the CW keyer's Stop use `TransmitAbort.Fire`** (stop, then PTT off, with the record logged), as the FT8 paths do? Suggestion: yes, since §0.2 already names PTT off as the fallback.
4. **T-21: what should the CW scan's line say when the dial was not put back?** Suggestion: `scan stopped · the dial could not be put back; it goes back on the next connect`.
5. **T-23: keep the bank finder and lane handover behind their switches, or retire them?** Suggestion: keep them until the learned reader has had its own review on the air; then retire them in a day unit.

## 9. Tools and timing

- **Build:** 26 s, 0 warnings.
- **AltCover** (new recipe, now under Tools):
  - Instrument a copy of the test output with `altcover -i <copy> -o <out> --assemblyFilter='?^Hamlet\.RadioEngine$'` (or `Hamlet\.App`).
  - Run `altcover runner -x dotnet -r <out> -w . -- vstest <out>\<tests>.dll "--TestCaseFilter:<filter>"`.
  - App tests need the copy inside the repository (`NightShift\.cov\`) to find `Hamlet.sln`.
  - Timings: engine capture tests 2 s; app line 2 min 34 s.
- **Roslynator:** 38 s. **Lizard:** under 5 s.
- **Mutation spot checks:** about 30 builds of one test project at 15 to 20 s each.
- **Engine line:** 176/176 in 10 min 33 s. **App line:** 278/278 in 3 min 3 s. Both were run once, after the test commits and before the review's correction; the correction touched one test file, which was rerun alone (9/9).
- **Estimate against actual:** see the tally.

## 10. Review, 2026-12-08

- **Approved:** the deletion and all 26 tests (6 commits), with `main` fast-forwarded from `c8d7adaf` to the night branch.
- **Answers:** q5 yes, pushed; T-25 leave the dial; T-20 use `TransmitAbort.Fire`; T-21 the suggested wording; T-23 retire in a day unit. All are in NIGHTSHIFT.md, Answers.
- **Tests on main:** build 0 warnings; engine line 176/176.
  - App line, first run: **273/278**. Five tests failed in `TheStopIsAlwaysOnScreenTests` and `ThePsk31OfferTests` (`review-app-line.txt`).
  - Run alone, the same tests passed at both `c8d7adaf` and `main`. The rerun passed 278/278 (`review-app-line-2.txt`).
  - The failures come and go with the order or the time of day, and were not caused by the night: the app line runs none of its tests, and its only product change was an empty file. Recorded as T-28.
