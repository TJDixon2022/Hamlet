# Hamlet — Project Instructions and Decision Record

<!-- STANDARD-BLOCK:BEGIN 9.1.0 -->
## Standard rules — identical in every project (standard 9.1.0)

The short form. The full text is `STANDARD_RULES.md`, read by section when the work needs it. This block is
replaced by `tools\standard\sync-standard.ps1`; do not edit it here. Below its end marker is this project's own.

**Always**

- **The gate.** Work instructions and prompts open with `PROJECT: <PROJECT_CARD.md's PROJECT line>`. Verify it against the tree first. Missing or another project's: say so and stop.
- **Tim decides, Claude does the rest.** Rulings and publishing are his; no session invents a ruling. Pick the recommendation, act, and say "Chose X because Y". Ask only what cannot be undone, reaches outside the project, is reserved to him, or changes a goal or ruling.
- **Tim is not a courier.** Every file is in GitHub: never ask him to fetch, paste, upload, merge or say "done".
- **Another project must know or do something?** Write it into that project's repository as `request/<FROM>-<nnn>` (`STANDARD_RULES.md` §3), never as a file for Tim to carry. The **Conductor**, who keeps the standard, is reached the same way in `ProjectStandard`; it does not speak for Tim (§2).
- **A rule to suggest, or a fault in the standard?** Post it yourself, at once: `tools\standard\suggest.ps1` (`STANDARD_RULES.md` §3). Never bring it to Tim to carry; he rules on it with the Conductor, and the answer comes back to you.
- **The repository is the work.** Nothing counts until it is pushed. Push your own branch before you stop, finished or not. Never push the trunk; the merge queue, the sync and Night Shift's landing do that.
- **Rulings bind though they are not loaded.** Before changing how something behaves, search `DECISIONS.md` for it by word and by id (the log is in this file's §1 until it has moved). Never read the log whole. Never edit a ruling: supersede it.
- **Process changes.** The Conductor posts what a project must do in `tools\standard\PROCESS_CHANGES.md`. It is done at the next unit (the sync's `CHANGES:` lines, right after the cold read) or the next review (the planner), then recorded (`STANDARD_RULES.md` §1). Tim is not asked.
- **Status.** Never typed by hand: `tools\standard\status.ps1` writes it, with the PC and the time, and pushes it at once (`STANDARD_RULES.md` §3). While a unit runs: at the start, after each task and every ten minutes.
- **Tim's to-do list.** What only he can do (a backup, a key to file, a call), and the items of a phase he sets, go on this project's list the moment they come up, and are closed when he says so: `tools\standard\todo.ps1` (`STANDARD_RULES.md` §3). Never left only in a chat or a report.
- **Everything has a limit.** Set a time limit before any build, test run, fetch, install or other wait; at the limit, stop it, report it and carry on (`STANDARD_RULES.md` §4).
- **The end of a unit** is the commit `report: unit <n> <complete|blocked|failed|stopped>`, made by `status.ps1 -End`, holding the report and `README-FIRST.md`. `complete` needs every changed line of code through the five outside tools first (`code-check.py`, `STANDARD_RULES.md` §4). Nothing is pushed to the unit's branch after it.
- **Never commit or print a key, password or token.**
- **Terse.** Point first, tables over prose, one question at a time, never a multiple-choice list.

**Read before doing that kind of work, and only then**

| Work | Read |
|---|---|
| Planning, or writing an instruction | `STANDARD_RULES.md` §1 to §3, `CLAUDE_CODE.md`, `PLANNING_PROMPT.md` |
| Executing a unit | `STANDARD_RULES.md` §4, `CLAUDE_CODE.md` §6 to §8, and the row below for each task |
| Design, or changing code | `rules\design.md`, `AI_CODE_GUARDRAILS.md` |
| Writing or running tests | `rules\test.md` |
| Reviewing, or answering a review | `rules\review.md` |
| Verifying, reporting, landing | `rules\verify.md`, `STANDARD_RULES.md` §5, `CLAUDE_CODE.md` §8 |
| Installing anything on a PC, or giving Tim a script or a zip (only with its `HANDOVER: OK`) | `STANDARD_RULES.md` §6 |
| Night work | `NightShift\NIGHTSHIFT.md`, which wins over this file during a night |

A `rules\` file that does not exist yet means this project's rules for that work are still below.
<!-- STANDARD-BLOCK:END -->

**Project lines read by the standard** (CLAUDE_CODE.md §0):

CARRY-ACROSS: NightShift\
PARTNERS: none
STANDARD-PUSH: trunk
CODE-CHECK-TESTS: tests/Hamlet.RadioEngine.Tests | (FullyQualifiedName~TheUnslottedSendTests|FullyQualifiedName~TheFt8AndFt4SendsAreByteIdenticalTests|FullyQualifiedName~TheVaricodeTests|FullyQualifiedName~ThePsk31ExchangeParserTests|FullyQualifiedName~ThePsk31MessageSplitTests|FullyQualifiedName~ThePsk31TurnTests|FullyQualifiedName~ThePsk31OfferTests|FullyQualifiedName~TheClustersAreOnTheSheetTests|FullyQualifiedName~Cw.TheLearnedReaderTests|FullyQualifiedName~Cw.TheDeepReaderTests|FullyQualifiedName~Cw.TheDeepRulesTests|FullyQualifiedName~Cw.TheCheckReadingsTests|FullyQualifiedName~Cw.TheSoundIsMovedTests|FullyQualifiedName~Capture.TheSortersRulesTests|FullyQualifiedName~Capture.TheParkedSoundIsAllThereTests|FullyQualifiedName~Capture.TheBackedReaderReadsTests|FullyQualifiedName~Capture.OnePressOnAndOnePressOffTests|FullyQualifiedName~Capture.WhatWasCaughtOvernightTests|FullyQualifiedName~Capture.WhatACrashLeavesIsSortedTests|FullyQualifiedName~Capture.WhatIsDeletedLeavesATraceTests|FullyQualifiedName~Capture.TheMorseIsKeptAndTheRestIsNotTests|FullyQualifiedName~Capture.TheNightReachesTheLibraryTests|FullyQualifiedName~Capture.TheLibraryIsAskedWithoutALoginTests|FullyQualifiedName~Capture.TheDraftIsADraftTests|FullyQualifiedName~Capture.TheIndexKeepsOperatorsApartTests|FullyQualifiedName~Capture.HowStrongItWasTests|FullyQualifiedName~Capture.ANightInOneLineTests|FullyQualifiedName~Capture.EveryW1awSessionIsCapturedTests|FullyQualifiedName~Capture.TheClockKeepsAMinuteTests|FullyQualifiedName~Cw.Measure|FullyQualifiedName~TheScoreboardsStarveNobodyTests)&FullyQualifiedName!~TheReferenceIsMatched
CODE-CHECK-TESTS: tests/Hamlet.App.Tests | FullyQualifiedName~TheOperatorsFolderIsNotOursTests|FullyQualifiedName~DecisionLogOrderTests|FullyQualifiedName~TheRecordNamesTheReaderTests|FullyQualifiedName~CallsignPrivacyTests|FullyQualifiedName~TheTestsStayOffTheNetworkTests|FullyQualifiedName~TheSettingsSurviveAnUpgradeTests|FullyQualifiedName~TheRefusalNamesTheFaultTests|FullyQualifiedName~ThePressingOfCqTests|FullyQualifiedName~TheStopIsAlwaysOnScreenTests|FullyQualifiedName~BindingHealthTests|FullyQualifiedName~ParkAndRecordIsOnePressTests|FullyQualifiedName~TheMorningListTests|FullyQualifiedName~TheLibraryInTheListTests|FullyQualifiedName~RadioWaitTests|FullyQualifiedName~SignInEntryTests|FullyQualifiedName~TheRadioIsAllHeTurnsOnTests
CODE-CHECK-LIMIT: 90
CODE-CHECK-WORKERS: 2
CC-RULE: Unattended (HM-DEC-307): nothing may wait for Tim. Skip a step that would open a prompt, a dialog or a window, report it, and carry on.

**Hamlet** is a C# desktop application that controls an Icom IC-7300 over its one USB connection. It is Tim's own project, meant for public
release. This part holds what every session needs; a heading with a file's name after it has moved there whole.

**Read these too, before that kind of work:**

| Work | Read |
|---|---|
| The radio: its link, commands, bands, sending, or any figure from its manual | `rules\radio.md` |
| The radio's menus or the operator's station | `SHACK_FACTS.md`, which outranks any inference |
| Reading Morse: the receive path, the terminal, captures, the scan | `rules\cw.md` |

## Rules every session keeps, from the log

- **Hamlet transmits on the operator's own antenna because the operator clicked, one click for one message, and for no other reason** (HM-DEC-156, HM-DEC-157; sections 0.2 and 13.4). No dummy load is asked for or proposed.
- **A send the license does not cover is not offered.** The control is disabled, says why, and names the nearest frequency that is covered (HM-DEC-089).
- **A tuning write keeps section 0.2.1** (HM-DEC-107). The CW catch scan differs from it on two points and no other: a dial moved by hand is carried on from, and its fence is the band's cited CW segment. While it runs, one lock shuts every path that keys (HM-DEC-244).
- **A picture asserts as much as a sentence**: a display draws what was measured (HM-DEC-092), and no guess is shown as a decode (HM-DEC-009).
- **The software can key a transmitter.** Section 13.4 says so in every session (HM-DEC-133).
- **`main` only: no unit branches** (HM-DEC-306, HM-DEC-113). Night Shift's `night/<date>` is the one exception.
- **A unit is unattended once it is started** (HM-DEC-307).
- **A prompt gated to another project is not executed, adapted or partly applied** (HM-DEC-099).
- **The license is GPL-3.0** (HM-DEC-004).

## 0.0 Prime directive — the reason everything below exists

> **Never present a guess as a decode.** What Hamlet shows on screen is
> what was actually on the air. Uncertainty is displayed as uncertainty —
> a low-confidence character is marked, a failed decode is silence, and a
> mode identification below threshold says "unknown", not its best guess
> dressed as an answer.

Practical test: could the operator, acting on what the screen says, be wrong
because the app was more confident than its input justified? If yes, the
display is wrong regardless of how much cleaner it looks.

**This binds pictures as hard as sentences** (HM-DEC-092). A waterfall, a meter,
a bar or a chart asserts that a signal is at a frequency, that a band is busy,
that one thing is louder than another. It is more persuasive than a sentence and
harder to catch, because nobody reads a picture sceptically and there is no
wording to object to. A display draws what was measured; an empty band renders as
an empty band; an axis is a claim and carries real values from one source of
truth; and "no data" and "data that is all noise" are different pictures.

This binds hardest exactly where it is most tempting to break: a Morse
decoder in noise, a mode classifier at low SNR, an S-meter reading
interpolated between polls. Show the confidence, or show nothing.

Proposed by Claude 2026-08-12; ratified by Tim's commit of this file.
HM-DEC-009.

### 0.0.1 The app must be diagnosable: `rules\design.md`

## 0. Governing principle: `rules\design.md`

> Default to: best usage by industry standard, cleanest to test and deliver,
> best result for the end user. **Tim's convenience does not figure into it.**

### 0.1 The engine owns radio knowledge: `rules\design.md`

### 0.2 Transmit safety — ABSOLUTE

- Every code path that keys the transmitter has a same-thread, no-await abort
  available (CI-V `0x17` with `0xFF`, and PTT off as the fallback).
- **One operator action, one transmission.** Hamlet transmits because the
  operator clicked, and for no other reason. It never transmits on a timer, on a
  decode, or because a contact "should" continue. A scan never transmits.
- **Hamlet never transmits outside the operator's licence privileges.** The
  Settings check is the gate and it is not bypassable from any send path.

**Tim operates a licensed station on an antenna and Hamlet transmits on the air.**
Ruled 2026-09-06, superseding HM-DEC-008 and HM-DEC-098, which required a dummy
load. **That requirement is withdrawn in full: it is not a stage, not a fallback,
and not to be referenced.** No unit reintroduces it, proposes it, or treats its
absence as a risk to be mitigated.

**What remains absolute is the abort and the one-click rule.** A transmission the
operator did not ask for is the fault this section exists to prevent, and it is
unaffected by where the RF goes.

### 0.2.1 Tuning writes — the scanner moves the operator's dial

Reading the radio is unrestricted. **Changing the VFO is a different category**:
it moves the dial out from under the person sitting at it, and a scanner does it
repeatedly and unasked. Proposed by Claude 2026-08-17; ratified by Tim's commit
of this file. HM-DEC-107.

- **Never while transmitting**, and never while a transmit path is armed.
- **The starting frequency is remembered and restored** when scanning stops, by
  any route including a crash-safe path on next connect.
- **Scanning stays inside a band-plan segment the operator configures in a data
  file he edits.** Frequencies are never asserted from a model's memory, per §0
  on generated-from-a-source-of-truth data.
- **Abort instantly** on: the operator touching the dial or PTT, rig state going
  unknown or stale, or the link failing to answer a read. Silence is a stop.
- **Refuse to start** unless `RigStateMonitor.Populated` is satisfied — the gate
  added after three separate faults raced the same poll sweep.
- **One obvious, always-visible stop control**, and the scan states plainly that
  it is moving the dial.
- A scan **never transmits** (§0.2), and never runs while an automatic transmit
  cycle is armed (HM-DEC-098).

Practical test: could the operator walk away mid-scan, come back, and be unable
to tell where his radio had been left or why? If yes, the scan is wrong.

### 0.3 Terse, and how questions are asked: the standard's block above
### 0.3.1 Every prompt is gated by project name: `rules\verify.md`

### 0.4 Rulings are Tim's

Tim is the architect and owns the outcome: rulings and publishing are his. Raise a thing once, then stop, and never ask him to confirm again
a rule he has given. Working inside an approved plan is not deciding. **Tim does not edit files**: a delivery that asks him to is redone. A
session records a ruling itself only where all four tests of 12.1 hold, and nothing on 0.0, 0.1, 0.2, transmit or what the display asserts.

### 0.5 Panels collapse: `rules\design.md`
### 0.5.1 What a control looks like: `rules\design.md`
### 0.6 Modes have one color language: `rules\design.md`
### 0.7 The voice: `rules\design.md`

## 1. Decision log: `DECISIONS.md`

Search it by word or id and never read it whole. A new row goes at the top of its table (STD-DEC-023).

## 2. What this project is: `rules\design.md`
### 2.1 Boundaries: `rules\design.md`
## 3. Records: `rules\verify.md`
## 4. Machine facts that constrain everything: `rules\radio.md`
## 5. Definition of done: `rules\verify.md`
## 6. Standards: `rules\design.md`
### 6.1 Spelling: `rules\design.md`
## 7. Source control: `rules\verify.md`
## 8. Evidence: `rules\design.md`
### 8.1 The record is a decision record: `rules\design.md`
## 9. Delivery: `CLAUDE_CODE.md`
### 9.0 What every session keeps when it changes a file: `rules\design.md`
### 9.1 to 9.4 Zips, lists, listings, get-files: removed (HM-DEC-312)
### 9.5.1 One branch, and it is `main`: `rules\verify.md`
### 9.5 Claude Code sessions: `rules\verify.md`
### 9.6 The work order: `rules\verify.md`
## 10. The dependency graph: removed (HM-DEC-312)
### 10.1 The dependency graph's blind spots: `rules\design.md`
## 11. The start of a session: `CLAUDE_CODE.md` section 6
## 12. How work units are scoped: `rules\verify.md`
### 12.1 What a session may record itself: `rules\verify.md`
### 12.2 The report: `rules\verify.md`
### 12.3 Work units are written wide: `rules\verify.md`
### 12.4 Marked assumptions: `rules\verify.md`
### 12.5 A fixture built from the same misunderstanding: `rules\test.md`
### 12.6 Do not repair unrelated things: `rules\verify.md`
## 13. Reporting status: `rules\verify.md`
### 13.1 The two status files: `rules\verify.md`
### 13.2 When a session writes: `rules\verify.md`
### 13.3 What is never written: `rules\verify.md`
### 13.3.1 Where this instruction lives: `rules\verify.md`

### 13.4 What this software can do to the physical world

**HAZARD: Hamlet keys an Icom IC-7300 HF transmitter via CI-V, on the air, into
the operator's own antenna (HM-DEC-156) — one transmission per operator click,
never on a timer and never on a decode — and it commands the operator's VFO under
§0.2.1.**

That line rules nothing. §0.2 and §0.2.1 rule it, and it is restated here because
the annunciator's card is five lines with no room for it, and a session that
learned where the repository is without learning that it can put a hundred watts on
somebody else's frequency has learned the wrong half.

**RATINGS: the cited machine limits are §4's and are not copied here** — command
`17` takes 30 characters, CW pitch runs 300–900 Hz in 5 Hz steps, the radio answers
at `94h`, the IF filter indexes 50 Hz to 3.6 kHz. Every one is page-cited to Full
Manual `A7292-4EX-6` and a second copy would be a second thing to drift (§0).

**The transmitter's power output is the one rating this file does not carry, and it
is not filled in here** (HM-OPEN-038). §4's header says "HF/50 MHz transceiver" and
names no wattage, and no page in that table cites one — partly because HM-DEC-074
and HM-DEC-082 rule that Hamlet reports power as a percentage of the radio's own
range and never as a wattage, so nothing in the application ever needed the figure.
A hazard line is a poor place to introduce this project's first uncited number
(§4, §12.4).
