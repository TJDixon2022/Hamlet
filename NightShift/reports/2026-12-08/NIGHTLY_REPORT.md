# Nightly report: 2026-12-08, Atlas night

## 1. Summary

- **Target:** the whole repository. **Night type:** Atlas. **Branch:** none; the Atlas night works on `main` and commits only `NightShift\` files, locally, unpushed.
- **Started** 12:00, **ended** 12:23, stop time was 17:59. **Ended:** done.
- **Product code at:** `d4324127` (unit 600); the setup commit `18bc0f2c` sits on top and touches only `NightShift\`.
- Mapped 472 product files (170,396 lines, including the .axaml views) into 28 subsystems and 21 features. 471 are built by `Hamlet.sln`, one (`tools\Ft8FixtureMaker\Program.cs`) is not.
- Proved the build (`dotnet build Hamlet.sln`, 33 s, 0 warnings) and the repository's own two test lines: engine line 176 of 176, app line 278 of 278.
- Baselines: Lizard complexity for every C# file, and Roslynator analyzer findings, 490 across the product projects.
- First findings: 29 product files that no test file names (a starting point to verify, since some are reached indirectly), and one area of concentrated size and complexity. `MainWindowViewModel.cs` is 22,343 lines and 554 functions, and the CW receiver has the two most complex files in the tree.
- Five questions for the developer, each with a suggestion. The first, q5, matters before any night that changes code: `NIGHTSHIFT.md`'s night branches conflict with HM-DEC-113 until you rule.

## 2. Cold review

Full text in `cold-review-night.md`. Two reviews ran, each by a fresh agent with none of the night's reasoning.

- **First review: object, 7 objections.** (1) this section was unfinished; (2) capture was presented as untested though `CwAutoCapture`'s tests drive it; (3) `UnlockMoment.cs` was listed as unreached though `TheUnlockMomentTests` exists; (4) `SntpClock.cs` and `SincKernel.cs` had the CW feature, `HamletIdentity.cs` the wrong subsystem; (5) `tools\Hamlet.Bisect` was neither mapped nor excluded; (6) `NIGHTSHIFT.md`'s night branches conflict with HM-DEC-113 and the report did not say so; (7) mojibake in `NIGHTSHIFT.md`.
- **The night's answer:** 2 to 4 put right (finding 1 rewritten, T-1 now measures first, the mapping also counts a test class named for a type, three placements moved); 5 answered: Bisect is untracked and listed in `.git\info\exclude`, now said in finding 7; 6 raised as question q5, first; 7 answered with evidence: the file is valid UTF-8 and `§` reads as `Â§` only in a Windows-1252 viewer; 1 is this section.
- **Second review: accept, nothing open.** It added the 32-versus-29 note now in finding 1.
- **Reviewer's line:** the Atlas night's mapping and report hold up after the fixes; rule on q5 (night branches against HM-DEC-113) before any night that changes code.

## 3. Counts

An Atlas night finds, it does not fix. Counted under the tally's categories:

| Category | Count | What |
|---|---|---|
| missing_tests | 29 | Product files no test file names (section 4, finding 1); an upper bound |
| too_complex | 19 | Files whose most complex function has cyclomatic complexity of 25 or more |
| never_exercised | 1 | `CwPitchStripControl.cs`, emptied and still compiled |
| tests_prove_nothing | 0 | Not looked for by this night |

## 4. Findings

1. **Files no test names (29).** Measured by name: a test file "reaches" a product file when it names a type declared there, or when its test class is named for that type (`TheUnlockMomentTests` reaches `UnlockMoment.cs`; the second rule was added after the cold review found the first missed it). A file reached only indirectly (through another class) shows as unreached, so this list is an upper bound. Example: `SettingsMigrations.cs` is exercised through `SettingsStore.LoadFrom` by `TheSettingsSurviveAnUpgradeTests`, but no test names it. The list:
   - App, controls and converters: `AchievementRingControl.cs`, `CollapsiblePanel.axaml`, `FactBadgeControl.cs`, `FollowingScroll.cs`, `FreshnessBrushConverter.cs`, `ModeFamilyConverter.cs`, `ModeLineBrushConverter.cs`, `ReadingInkConverter.cs`, `SpeakerBrushConverter.cs`, `VerifiedInkConverter.cs`, `CwPitchStripControl.cs` (empty).
   - App, view models: `AchievementCard.cs` (376 lines), `AchievementWithinReach.cs`, `ContactShapeViewModel.cs`, `Ft8WaitingStation.cs`, `PhrasebookViewModel.cs`, `ReceiveHelpViewModel.cs` (250).
   - App, other: `Audio\ModeAudioPlayer.cs`, `Settings\SettingsMigrations.cs`.
   - Engine: `Audio\RecordingToneOverNoise.cs`, `Audio\SincKernel.cs`, `Capture\CaptureFeed.cs`, `Capture\ContinuousCapture.cs` (282), `Capture\TroubleWatch.cs` (192), `Capture\WavPieceWriter.cs`, `Cw\CwTextScore.cs`, `Explore\AzimuthalImage.cs`, `Explore\ModeFollowNote.cs`, `Psk31\Psk31ContactReport.cs`.
   - The capture group: four of the seven files in `Capture\` are named by no test. They are not untested: `CwAutoCapture` builds `ContinuousCapture`, `TroubleWatch` and `CaptureFeed`, and `TroubleIsCapturedWhereItHappensTests` (6 tests) and `EveryW1awSessionIsCapturedTests` (5) drive it. What is not known is how much of them those tests reach; capture is what §0.0.1 of `CLAUDE.md` relies on, so a coverage measurement there is worth having (T-1).
   - `atlas.json` shows 32 files with a test count of 0. The three not listed above are named only by test helpers with no tests of their own: `UiTimers.cs` (by `TimersStopWithTheirTest.cs`), `TextConnection.cs` (by `ScriptedConnection.cs`), and `OliviaSearchStream.cs` (393 lines, named only by an FT8 harness), which is probably not reached by any test.
   - Test counts for the shell mean little: every test that builds the main window names `MainWindowViewModel`, so its partials and `App.axaml` are credited with over a thousand tests each.
2. **The main window view model.** `src\Hamlet.App\ViewModels\MainWindowViewModel.cs`: 22,343 lines, 554 functions, highest function complexity 35, 42 analyzer findings (the most of any file). Its `.axaml` is 7,454 lines. It is in the shell subsystem with four partial files.
3. **The most complex files** (highest function complexity): `Cw\CwEnvelopeDetector.cs` 71 (4,459 lines), `Cw\CwSenderGate.cs` 70, `tools\Hamlet.PitchRank\Program.cs` 59, `Scan\ScopePeaks.cs` 50, `Scan\CwCatchScan.cs` 44, `Cw\CwSequenceReader.cs` 38, `MainWindowViewModel.cs` 35, `Civ\CivDecode.cs` 35, `Licensing\PrivilegeData.cs` 34, `Rsid\RsidCodes.cs` 33. Some of these (`CivDecode`, `RsidCodes`, `PrivilegeData`) may be large switch tables, which score high and read easily; a complexity night should tell them apart.
4. **The most analyzer findings:** `MainWindowViewModel.cs` 42, `PitchRank\Program.cs` 22, `CwEnvelopeDetector.cs` 17, `AchievementMarkControl.cs` 15, `CwPatternGate.cs` 15, `CwSenderGate.cs` 15, `RigDisplayControl.cs` 14. Most common rules: RCS1077 (LINQ call can be cheaper, 64), CA1859 (concrete type for performance, 47), RCS1123 (parentheses, 45), RCS1075 (empty catch-like handling, 44), CA1822 (could be static, 38). RCS1075 deserves a static analysis night: it is the rule that flags swallowed exceptions, the `hidden_errors` category.
5. **An emptied file still compiled.** `src\Hamlet.App\Controls\CwPitchStripControl.cs` holds only a comment: retired by work instruction 478, and "delete it by hand". It is the one file in the Retired subsystem. Question q2.
6. **Six test files are compiled out.** `Compile Remove` in the two test projects drops `AStationIsABinThatSwingsTests.cs`, `IsTheHertzABiasOrAFloorTests.cs`, `ThePeakAgainstASecondSignalTests.cs`, `ThePeakFindsThePitchTheTrackerMissedTests.cs`, `TheReferenceDecoderIsPortedFaithfullyTests.cs` and `ThePitchControlsAreOffThePanelTests.cs`. They are left out of the test map. Reported only; they are a retirement record, and whether to delete them is the developer's.
7. **A project outside the solution.** `tools\Ft8FixtureMaker` has a project file and is not in `Hamlet.sln`: marked not built. Question q3. `tools\Hamlet.Bisect\` also has a project and is not in the solution, but it is not under version control at all, so it is outside the Atlas.
8. **A stray file in the source tree.** `src\Hamlet.RadioEngine\Cw\CwSequenceReader.cs.new` is empty and untracked, dated 2026-10-27. Not compiled (wrong extension). Left alone; it is the developer's working tree.
9. **Branch policy conflict.** `NIGHTSHIFT.md` (from the nightshift template, committed at setup) says each night works on `night/<date>` and that it wins over `CLAUDE.md` within a night. `CLAUDE.md` §9.5.1 and HM-DEC-113 forbid any branch without the developer's ruling. Not resolved by the night: question q5.

## 5. Changes waiting for review

None. An Atlas night changes no product or test code.

## 6. Decisions

- **Subsystems from folders, not graph communities.** Graphify's clustering split product files across 282 communities, most of one to five files, which no developer would recognise. The folder layout matches `CLAUDE.md` §6's description of the solution, so subsystems follow it, merged and split by reading the code: engine folders by function, the App split by screen (shell, CW panel, digital panel, explorer, achievements, settings) with shared controls as a foundation. Rejected: taking communities as subsystems.
- **Engine and App kept apart in subsystems, joined in features.** `CLAUDE.md` §0.1 makes the engine/UI split absolute, so a subsystem never spans both, except telemetry, which is the one record both write. Features (for example "Reading Morse off the air") cut across both.
- **The repository's two test lines instead of a whole test run.** The Atlas asks for one full test run. This repository's own rules (HM-DEC-155, HM-DEC-301) forbid running whole test projects: `Hamlet.RadioEngine.Tests` has never completed one, and a unit runs one engine line and one app line. Within a nightshift run `NIGHTSHIFT.md` wins, but it says nothing here, so `CLAUDE.md` applies. The night ran the two lines from `docs\carry-forward-tests.txt` after one build, and recorded them as the night's baseline. Rejected: `dotnet test Hamlet.sln`, which would take hours. `Ft8Sharp.Tests` (about 14 minutes) and `Ft8Sharp.Deep.Tests` were not run either.
- **The arbiter lock taken** at the start (`tools\arbiter\lock.bat take C:\Source\HamLet`), per HM-DEC-301, and released at the end.
- **Test mapping by type reference.** Counts are of test methods (`[Fact]`, `[Theory]` and the Avalonia variants) in test files that name a type declared in the product file. Generic, widely used types (for example `CwRules`) make some counts high. Rejected: name matching (`FooTests` to `Foo`), which this repository's behaviour-named tests (`TheCaptureButtonTests`) would defeat.
- **Roslynator compiler diagnostics dropped.** About 170 `CS` diagnostics (CS0103, CS1061 and others) come from Roslynator's design-time load not seeing Avalonia's generated code. The real build has none. Only analyzer ids are counted.
- **Roslynator.Analyzers 5.0.1 downloaded** from nuget.org into the tools folder outside the repository; nothing added to any project file.
- **American spelling** in every name and summary the Atlas carries (`CLAUDE.md` §6).
- **Exclusions:** vendored reference code (`assets\reference\`), prototypes, the reference decoder, bench and arbiter scripts, fixtures, data, docs, `.run-unit\` and `graphify-out\`. `NightShift\` and `.claude\` are never part of the product.
- **Setup record repaired.** The setup commit's `NightShift\settings.json` had single backslashes in `tools_dir` (a shell heredoc ate one of each pair) and did not parse. Rewritten; it goes out with this night's record commit.

## 7. Left for later

Tasks are in `NightShift\tasks.json`.

- **Test sufficiency night on capture** (`Capture\` and the WAV round trip): four of seven files named by no test, on the path §0.0.1 depends on. T-1.
- **Static analysis night on swallowed errors** (RCS1075, 44 findings) across the engine. T-2.
- **Complexity night on the CW receiver** (`CwEnvelopeDetector.cs`, `CwSenderGate.cs`, `CwSequenceReader.cs`): report only, and the receiver is under active work, so its measurements are worth having before the next round of rules. T-3.
- **Complexity night on `MainWindowViewModel.cs`**: where the 22,343 lines sit, as the ground for q4. T-4.
- **Test sufficiency night on the App's untested view models** (`AchievementCard`, `ReceiveHelpViewModel`, `PhrasebookViewModel`, `AchievementWithinReach`). T-5.
- **Delete `CwPitchStripControl.cs`**, if q2 says so. T-6.

## 8. Questions

In `atlas.json`, asked at the next `/nightshift`:

- **q5, first.** Do nightshift's `night/<date>` branches have your ruling, as the one exception to HM-DEC-113? Suggestion: yes, created and pushed only by nightshift and merged only through the review. Without it only report-only nights can run.
- **q1.** Add a `.graphifyignore`? Suggestion: yes, with the lines listed in the question.
- **q2.** Delete the empty `CwPitchStripControl.cs`? Suggestion: yes, as its own reviewed commit.
- **q3.** Is `tools\Ft8FixtureMaker` still used? Suggestion: keep it out of the solution, marked not built.
- **q4.** Split the shell subsystem by the areas `MainWindowViewModel.cs` covers? Suggestion: not yet; measure first (T-4).

The features and the build and test commands are confirmed at the same time, as the Atlas confirmation does.

## 9. Tools and timing

| Step | Time |
|---|---|
| Graphify extract | 1 min 11 s |
| Graphify cluster | 24 s |
| Build | 33 s |
| Engine line | 10 min 19 s |
| App line | 2 min 52 s |
| Lizard | 3 s |
| Roslynator | 38 s |

Estimate: a first estimate, most of six hours. Actual: 23 minutes. The tree is large (472 files) but folder-organized, and the tests are filtered lines rather than whole projects. Most of the time went on the engine line. The next Atlas-style night (a rebuild) should be estimated at under an hour.
