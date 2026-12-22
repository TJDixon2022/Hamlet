PROJECT: Hamlet
ISSUED: 2026-12-21
UNIT: 601 - the check-up

STANDARD: 8.6.0 current (5.3.0 -> 8.6.0 updated, pushed to main, 2026-12-21, commit d92482b5)

**Run budget: UNIT_RUN_BUDGET.md applies (HM-DEC-301). No survey, one engine line, one app line.**

## 1. The gate

```
STOP. Verify the project before reading any further.

PROJECT: Hamlet

Check the repository root:
  MUST EXIST:      SHACK_FACTS.md
  MUST EXIST:      src\Hamlet.RadioEngine\Cw\CwLearnedReader.cs
  MUST NOT EXIST:  CoreHMI.sln
  MUST NOT EXIST:  MURC.sln

If all four are not as stated, you are in the wrong repository.
REFUSE. Change nothing. Reply with only: the path you are in, which checks
failed, and "wrong project - nothing done."

If all four hold, say "Hamlet confirmed" and continue.
```

## 2. Why this unit exists

The repository went from standard 5.3.0 to 8.6.0 in one step on 2026-12-21, and nothing has been
built or tested since 2026-12-08. The question: is Hamlet ready for its next unit?
The number: engine line 176 of 176 and app line 278 of 278, last read on 2026-12-08.

```
PHASE GOAL:   Hamlet meets the CW requirements
UNIT GOAL:    Say READY or NOT READY, with the evidence
ADVANCES:     none - a check-up, asked for by Tim
```

## 3. Verify this instruction against the tree

Nothing here describes the tree. Check every claim and report any mismatch.

## 4. Rulings in force. Do not re-argue

- **HM-DEC-113, CLAUDE.md 9.5.1:** every session commits and pushes to `main`; no session creates a
  branch without Tim's ruling. The standard's `unit/<n>` gives way to it (CLAUDE_CODE.md 0). The one
  exception is Night Shift's `night/<date>` (the 2026-12-08 review).
- **HM-DEC-155, HM-DEC-301:** no whole-suite run; one engine line and one app line per unit, one test
  run at a time. "The project's existing tests" means those two lines, in `docs/carry-forward-tests.txt`.

## 5. Status cadence

Write PROJECT_STATUS.md at the start, at each task boundary and every ten minutes while a step runs:
STATE, TASK n of 5, BALL, UPDATED from the clock, MACHINE from COMPUTERNAME, NOTE saying what is moving
and ending `(step <elapsed> of <limit> min)`. Each write is its own commit, pushed at once.

## 6. Tasks

1. **The standard.** `main` updated; the sync's STANDARD, CLAUDE.md, REQUESTS and DELIVERY lines recorded.
2. **The files.** Every file the standard expects is present and matches the release by hash; every file
   CLAUDE.md points to exists, or is named as missing.
3. **Build and tests.** `dotnet build Hamlet.sln` (limit 10 min), the app line (limit 8 min), the engine
   line (limit 25 min), one after the other, and `DecisionLogOrderTests`, `TheTooltipSaysHeTests`,
   `TheRadioSheetQuotesTheScreenTests` and `CitationTests` by filter, because they read documents the
   sync could have touched. Results as they fall; a failure is not fixed and not rerun to make it pass.
4. **The list.** What is missing, out of date or contradictory, and every open request branch.
5. **The report.** output.md and README-FIRST.md (header and section 9 only), pushed as
   `report: unit 601 <outcome>`. The last line of output.md is READY, or NOT READY and why.

Nothing is droppable: the unit is the measurement.

## 7. Parked - do not touch, do not raise as new

The night's tasks T-20 to T-28 (known, answered in the 2026-12-08 review), and the dimming line (the
owner's to rule).

## 8. What not to do

- Change no file under `src`, `tests` or `data`, no version number, no decision-log row: this is a check-up.
- Fix nothing found; list it. The next unit is planned from the list.
- Put no key, customer name or private detail in anything pushed: the repository is public.
- Nothing keys, transmits or opens the radio.
- If the standard itself is wrong or missing something, send a request to ProjectStandard.

## 9. Asks still outstanding

Carried in the unit 600 report's list; unit 601 carries them on unchanged.
