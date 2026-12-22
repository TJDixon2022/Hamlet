# README FIRST: Hamlet

```
PROJECT:  Hamlet. Master copy: github.com/TJDixon2022/Hamlet
CURRENT:  1.13.287, unit 601
UPDATED:  2026-12-21
OWNER:    Tim Dixon
KEPT BY:  the Hamlet project. This file is updated in the same commit as every unit and every night.
STANDARD: 8.6.0
STATE:    idle
```

Read this file first. It is how this project explains itself to Tim, to other projects and to any
agent reviewing it, without anyone having to be told. A section that is not known says "not known",
never blank. Written to `README-FIRST-RULES.md`; Night Shift's README-FIRST.md is the worked example.

**Who should read what**

| You are | Read |
|---|---|
| A Claude session working in this repository | all of it |
| A session or agent in another project | sections 1, 2, 7 and 8 |
| The Project Annunciator | sections 1, 4 and 9 |
| Tim | sections 1, 8 and 9 |

---

## 1. What it is
<the product in two or three sentences; who uses it; what harm a mistake does; where it lives: repository, local folder, PCs>

## 2. Goals and rules
<prime directive verbatim; goals; how the six directives apply here; lines never crossed; every deviation from the standard with its ruling>

## 3. How it works
<the parts; how a unit runs here; build, test and run commands>

## 4. Records
<every status or record file: where, who writes it, who reads it>

## 5. How it is implemented
<stack and versions; rules for the code; how a release is made>

## 6. Setting up a PC
<what a PC needs to build, test and run it>

## 7. Working with other projects
<interfaces, pins, shared files; rules for a session from another project>

## 8. What to watch out for
<each item something that happened or was found in testing, and what to do>

## 9. Where things stand (2026-12-21)
Sections 1 to 8 and 10 are still the template: until they are filled, read `CLAUDE.md`.

| Item | Value |
|---|---|
| State | idle |
| Last unit | 601, the check-up: complete, verdict NOT READY (see `output.md`) |
| Last night | 2026-12-08, second night: reviewed, approved and on `main` |
| Tests | app line 278 / 0 / 0; engine line 175 / 0 / 1 (the FT8 read guard, recordings not on this PC); product code at `d92482b5` |
| Open defects | not counted; the night's T-20, T-22 and T-25 to T-27 are the known ones, T-25 first (`NightShift/tasks.json`) |
| Open questions for Tim | one new: keep Hamlet trunk only and say so in `PROJECT_CARD.md`; older ones are listed at the end of `output.md` |
| Next | put `ft8_lib` on LABMACHINE and rerun the FT8 guard, settle the branch rule, fill in this file |

## 10. Version history
| Version or unit | Date | What changed |
|---|---|---|

## 11. Keeping this file current
Updated in the same commit as every unit's report and every night's record, to `README-FIRST-RULES.md`.
