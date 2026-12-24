# Unit 606, the cold read

Read on LABMACHINE on 2026-12-23, before any change. No radio is on this computer.

## The instruction against the tree

| Claim | Found |
|---|---|
| The gate | Holds: `SHACK_FACTS.md` and `docs\unit605-references.md` exist, `CoreHMI.sln` and `MURC.sln` do not. Hamlet confirmed |
| Standard 9.0.0 waiting | The sync took it: `STANDARD: 8.10.0 -> 9.0.0 updated, pushed to main` |
| Free memory | 3.6 GB of 15.8 GB, under the 4 GB line, so **task 3 goes first**. The PC was restarted at 09:35 today |
| The log is 77 per cent of `CLAUDE.md` | `CLAUDE.md` is 1,586 lines and 310,532 characters; the log holds 303 rows |
| 41 rulings are only in the table | 41, the ones named. `DECISIONS.md` holds 262 entries, all of them in the table too |
| "Which readings vote" is in section 5 of the spec | It is |
| `split-log.ps1 -Move` refuses because `DECISIONS.md` exists | It does, by its own line |
| No `rules\` folder | None |
| Next free id HM-DEC-310 | It is; ids 105, 136, 182, 216, 220 and 222 are the known gaps |
| The tools are to be installed | Lizard, Roslynator, AltCover and Stryker are in `~\.nightshift\tools` already, from Night Shift. `--install` is run anyway, for Cppcheck and the analyzers |

## What reads the log out of `CLAUDE.md`

| File | What it reads |
|---|---|
| `tests\Hamlet.App.Tests\DecisionLogOrderTests.cs` | The rows, their order and the gaps |
| `tools\arbiter\rules-at.bat` | The highest id and its date |
| `tools\arbiter\reload.bat` | The same. It then looks for that id under another project's prefix, `CPS-DEC-` |
| `tools\arbiter\layer-check.bat` | The newest date |

Other scripts and tests only look for `CLAUDE.md` to find the root, or name one of its sections in a comment or a message. So the
sections keep their numbers.

## One thing the table form costs

The order test takes a row by `| HM-DEC-nnn |` at the end of a line. The new `DECISIONS.md` is the table first and the present file under
it, so the 262 rulings that are in both are there twice: once as the row, once as the full entry. Nothing is merged or reworded.
