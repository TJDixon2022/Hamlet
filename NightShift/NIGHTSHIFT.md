# NIGHTSHIFT.md: Hamlet

Rules for nightshift night units in this repository. Within a nightshift run this file wins over `CLAUDE.md` and any other instruction file; where it says nothing, those still apply. This file belongs to the team: change it as you see fit.

Created 2026-12-08. Version control: git.

## How a night works

- **Branches (git).** Each night works on its own branch, `night/<date>`, started from the main line or from the newest night still waiting for review. Nothing reaches the main line until the developer approves it in a review. If this repository has a branch policy, these branches are its one exception, created and merged by nightshift alone.
- **SVN.** A night commits nothing. Its changes wait in the working copy until the developer reviews them, and the review commits what is approved.
- **One commit per change.** Tests only: together, one review for the night. A fix with its proving test: on its own. A refactor: one file per commit, each on its own.
- **Crossover.** A night of any type may fix a defect it has proven with a failing test, as its own commit, reviewed on its own. Everything else outside its type it reports as a candidate for a later night.
- **Cold review.** Every change to production code gets a code review from a separate Claude session that sees the diff, the finding and the repository, and none of the night's reasoning. The night gets one attempt to answer an objection. Whatever remains goes into the review beside the diff; it is never hidden or dropped.
- **Unattended.** Between go and the end, the night never waits for a person. It decides, records each decision and what it rejected in the report, and carries on.
- **Stop time.** The night plans to finish before its stop time, keeping time for the end steps, and stops at the stop time even mid-task.
- **Estimates.** Every night records its estimate and its actual minutes in the tally. Estimates come from that record.
- **Tools.** Installed outside the repository. Analyzers and metrics packages are never added to this repository's project files. Coverage tools instrument copies in a folder of their own, never the build or test output folders.

## Build and test

Proved by the Atlas night, 2026-12-08, at commit `18bc0f2c`. All commands run from `C:\Source\HamLet` in Git Bash; .NET SDK 11.0.100 builds the net8.0 projects. Waiting for the developer's confirmation.

**Run budget.** This repository's own rule (HM-DEC-301, `UNIT_RUN_BUDGET.md`) allows one engine line and one app line per work unit, at the end. A night keeps to it: one build, then at most one engine line and one app line as its baseline, plus the specific tests it writes or touches, each run alone by filter. It never runs a whole test project. `Hamlet.RadioEngine.Tests` has thousands of tests and no whole run has ever finished (HM-DEC-155), and `Ft8Sharp.Tests` takes about fourteen minutes. Take the lock first: `tools\arbiter\lock.bat take C:\Source\HamLet`; release it with `tools\arbiter\lock.bat release C:\Source\HamLet`.

- **Build:** `dotnet build Hamlet.sln -c Debug -nologo -v q`. 33 s (incremental), 0 warnings, 0 errors. Warnings are errors in this solution.
- **Engine line:** line 9 of `docs\carry-forward-tests.txt`, run as written with `--no-build` added after the build. 176 of 176 passed in 10 min 19 s.
- **App line:** line 7 of `docs\carry-forward-tests.txt`, likewise. 278 of 278 passed in 2 min 52 s.
- **A test a night writes or touches:** `dotnet test <project> --no-build --filter "FullyQualifiedName~<Class>"`, foreground, with a timeout.
- **Never on a line:** the CW survey, `TheCwSurveyTests` (category `Survey`). It reads every CW recording and runs only by its own filter (line 15 of `docs\carry-forward-tests.txt`).
- `docs\carry-forward-tests.txt` is the source of truth for the two lines; read it fresh each night rather than copying the filters here.

## Before go

Standing steps for the developer before saying go:

- The working tree has no uncommitted changes of the developer's own.
- Claude Code is running in a mode that will not stop for permission prompts.

## Tools

Recorded by the Atlas night, 2026-12-08. Paths are in `NightShift\precheck.json`.

- **Graphify** (Python Scripts, `graphify.EXE`): `graphify . --code-only` then `graphify cluster-only "C:\Source\HamLet"`, about 70 s and 25 s. 24,150 nodes. Its 806 communities are fragmented on this tree (282 hold product files), so subsystems were drawn from the folder layout, which matches how `CLAUDE.md` §6 describes the solution. No `.graphifyignore` yet (Atlas question q1). `graphify-out\` is already in `.gitignore`.
- **Lizard 1.26.1**: `python -m lizard --csv -f <list of product .cs files>`, 3 s, 4,082 functions in 424 files. `.axaml` files have no functions to measure.
- **Roslynator CLI 1.0.1.0** (`%USERPROFILE%\.nightshift\tools\roslynator\roslynator.exe`) with **Roslynator.Analyzers 5.0.1**, downloaded from nuget.org into `%USERPROFILE%\.nightshift\tools\analyzers\roslynator.analyzers.5.0.1\`. Run from the root: `roslynator analyze Hamlet.sln -a <that folder>\analyzers\dotnet\roslyn4.7\cs --ignored-projects Hamlet.RadioEngine.Tests Hamlet.App.Tests Ft8Sharp.Tests Ft8Sharp.Deep.Tests --severity-level info -o <out.xml>`, about 38 s. Exit code 1 means diagnostics were found, not a failure. **Count only analyzer ids (CA, RCS, SYSLIB, IDE), never `CS` ids**: Roslynator's design-time load does not see Avalonia's generated code, so it reports about 170 compiler errors (CS0103, CS1061 and others) that the real build does not have. 490 analyzer findings at baseline.
- **Maintainability index**: not measured; no working recipe yet.
- **MSBuild** is missing from this machine. `dotnet build` (SDK 11.0.100, building net8.0) builds the whole solution, so it is not needed.
- **Stryker.NET** and **AltCover** are installed by the pre-check and were not used by the Atlas night.
- **AltCover** (recorded 2026-12-08, second night). Copy the test project's `bin\Debug\net8.0` to a folder **inside the repository**, `NightShift\.cov\` (gitignored), because about 90 app and engine tests look for `Hamlet.sln` above their binary. Instrument: `altcover -i <copy> -o <copy-out> --assemblyFilter='?^Hamlet\.RadioEngine$' -r coverage.xml` (or `Hamlet\.App`). Run: `altcover runner -x dotnet -r <copy-out> -w . -- vstest <copy-out>\<tests>.dll "--TestCaseFilter:<filter>"`; running `dotnet vstest` alone records nothing. The app line under coverage takes about 2 min 35 s, 278 of 278 passing. The report is OpenCover XML. Never instrument the real output folder.

## Answers

_Questions nightshift asked once, with the answer and the date. Never asked again._

- **q2, 2026-12-08:** delete the empty `CwPitchStripControl.cs`? Yes: the developer chose it as a task for that night (T-18); done in `f8cbc8f9`.

- **q5, 2026-12-08:** may nightshift create and push `night/<date>` branches, despite HM-DEC-113? **Yes, and push them.** They are the one exception: created and pushed only by nightshift, and they reach `main` only through the review.
- **T-25, 2026-12-08:** when the CW catch scan stops because the radio transmitted, **leave the dial**: write no frequency and keep the home note for the next restore, as `BandScanner` does.
- **T-20, 2026-12-08:** the CW keyer's Stop **uses `TransmitAbort.Fire`** (stop, then PTT off, with the record), as the FT8 paths do.
- **T-21, 2026-12-08:** when the CW scan could not put the dial back, the line says `scan stopped · the dial could not be put back; it goes back on the next connect`, and `scan.json` carries `restored: false`.
- **T-23, 2026-12-08:** **retire** `BankFind`, `HandOver` and the code only they use, in a day work unit (not a night). There is no `before-learned-reader` tag: that unit tags the tree first.
