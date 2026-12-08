# NIGHTSHIFT.md: {{PRODUCT}}

Rules for nightshift night units in this repository. Within a nightshift run this file wins over `CLAUDE.md` and any other instruction file; where it says nothing, those still apply. This file belongs to the team: change it as you see fit.

Created {{DATE}}. Version control: {{VCS}}.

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

_Filled in by the Atlas night, then confirmed by the developer._

## Before go

Standing steps for the developer before saying go:

- The working tree has no uncommitted changes of the developer's own.
- Claude Code is running in a mode that will not stop for permission prompts.

## Tools

_Filled in by the Atlas night: what was installed, where, and which version._

## Answers

_Questions nightshift asked once, with the answer and the date. Never asked again._
