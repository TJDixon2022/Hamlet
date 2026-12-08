# What every night does

Every night type starts here, then follows its own file. Re-read this file and `NightShift\NIGHTSHIFT.md` at the start of each phase: the night is long and the conversation may be compacted.

## 1. Before the first change

1. Read `NightShift\NIGHTSHIFT.md` (it wins) and the repository's own instruction files such as `CLAUDE.md` (they apply where `NIGHTSHIFT.md` is silent). Product rules, like a gate that must stay green, bind the night as they bind any session.
2. git: create and switch to `night/<date>`, from the main line or from the newest unreviewed night when stacking. svn: no branch; work in the working copy. A night started from the Atlas (`running.json` has `started_from`) already has its branch, named in `running.json`, and is on it: do not create another.
3. Baseline. Build the product and run all tests with the commands in `NIGHTSHIFT.md`. Record the commit, the test counts and the times.
   - Build fails: the night cannot prove anything. Write the report saying so, with what you could tell about the cause, and go to the end steps.
   - Tests fail: record each failing test as a finding. They are not the night's doing. From here on, a change is acceptable when it adds no new failure.

## 2. Scope

- The night works on the target's files (`target.files`) and on the tests that reach them. New tests go in the repository's test project, following its conventions.
- Outside the target it changes nothing except tests and `NightShift\` files.
- It never changes: the product's version number, project files, packages or references, build settings, warning levels, generated or designer files, other branches.
- It never deletes or weakens an existing test. A test that looks wrong is reported.
- Embedded and firmware code: a night never flashes a device, never talks to hardware, and builds and runs only what runs on this PC. What can only be exercised on the target is reported as never exercised.

The tools for this repository's language are in `NightShift\precheck.json`, with their paths. Use them from there.

## 3. Changes

One change, one commit, so the review can take or leave each. Kinds and commit messages are in `files.md`.

- Before every commit: the build passes and the tests pass (the affected test project at least; everything, before the end steps). Never commit red.
- svn: nothing is committed. Keep each change to its own set of files where you can, and list the files of every change in the report, so the review can commit or revert each alone.

A test the night writes has to be able to fail. Prove it: the mutant it was written for is killed, or the test fails when the line it guards is broken. Assert on behaviour a user of the code would care about, not on how the code happens to be written.

## 4. When the code looks wrong

Never write a test that locks in behaviour you believe is a defect.

- You can say what the right behaviour is: write the test for the right behaviour. If it fails on the code as it stands, that is a **proven defect**. Fix it as section 5 describes.
- You cannot be sure what is right: record it as a potential bug with your reasoning, and write no test that pins it either way.

## 5. Proven defects (crossover)

A night of any type may fix a defect it has proven, when the fix is small and stays inside the target's files:

1. The failing test, red, on the code as it stands. Keep its output for the report.
2. The smallest fix that makes it pass. Nothing else in the same change.
3. Build and all tests green.
4. Commit as `nightshift(fix)`, the fix and its test together, the finding named in the body.
5. Cold review of the change, as `cold-review.md` describes.

A proven defect whose fix is not small, or reaches outside the target: do not fix it. Commit the proving test marked ignored, with the reason and the finding number in the ignore text, as a `test` commit, and report it as a candidate for a bug fixing night.

Anything else that belongs to another night type, such as code that should be refactored, is reported, not done.

## 6. Unattended

From go to the end, never wait for a person. When something is unclear, blocked or failing: decide, record the decision and what you rejected in the report, and carry on. A tool that will not run is a problem to work around, and the way around goes under Tools in `NIGHTSHIFT.md` so the next night does not rediscover it. Stop early only when nothing useful can be done, and say why.

## 7. Time

Note the stop time from the pre-work statement. Measure how long the slow steps take (a build, a test run, a tool run) early, and plan the rest from the measurements. Keep the last fifth of the night, and never less than 30 minutes, for the cold review of the night and the end steps. At the stop time, finish or drop the change in hand and go to the end steps.

## 8. The cold review of the night

When the work is done and the report is drafted, and before the end steps, every night gets a cold review of everything it produced: `cold-review.md`, "Review of the night". This is in addition to the review each production change had on its own. A night that only wrote tests, or only wrote a report, gets it too. Its result goes into the report, the tally entry and the Atlas.

## 9. Progress

The developer may be watching, on the live Atlas or in a terminal, and a night that says nothing for an hour looks dead. Report with:

```
python "${CLAUDE_SKILL_DIR}\scripts\progress.py" --phase "<phase name>" --step <n> --of <phases> --note "<what is happening>" --set findings=<n> changes=<n> tests=<n>
```

- At the start of every phase: `--phase`, `--step`, `--of`.
- After every commit, and whenever a count changes: `--note` and `--set`. Use the counts that mean something for this night type (mutants killed, files measured, fixes); `findings` and `changes` always.
- Give the arguments that changed; the rest is kept.

**Never go silent for more than about ten minutes.** The status and the live Atlas warn that the night may have stopped when nothing has been reported for 20 minutes. A long tool run is the usual cause, and it is avoidable:

- Start any step that will take more than a few minutes in the background: a full build with tests, a mutation run, a coverage run, a long analysis. Claude Code can run a command in the background and read its output later. Do not sit inside one blocking command for an hour.
- While it runs, look at its output every five to ten minutes and report what it has reached, with how long is left: `--note "mutation run, 212 of 640 mutants" --expect 25`. `--expect` is the number of minutes within which the next report will come; the status then shows "in a long step, next report by" that time instead of a warning.
- When a step cannot be run in the background, such as a cold review by a subagent, report just before it with `--expect` set to the longest it could reasonably take.
- When the step ends, report again without `--expect`.

The command prints a one-line report in this window, updates `NightShift\running.json` and redraws `NightShift\live.html`. It never fails the night: if it complains, carry on.

## 10. The report

`NightShift\reports\<date>\NIGHTLY_REPORT.md`. As long as it needs to be, no shorter and no longer. Its reader is the Claude session that will go through it with the developer, so give it what it needs to answer questions without re-doing the night. In this order:

1. **Summary.** Target, night type, branch, start and end, how it ended, and three to six lines on what the night found and did.
2. **Cold review.** First the review of the night: its verdict, the reviewer's one sentence, each objection with the night's answer, and what is still open. Then one line per production change with its own review's verdict. If a review could not run, say so here. This section is never left out, and never says only "passed": the developer should be able to see what the reviewer looked at.
3. **Counts.** The tally categories with this night's numbers.
4. **Findings.** Numbered. For each: file and function, what is wrong or weak, the evidence, and what was done about it (fixed, test added, reported).
5. **Changes waiting for review.** For each: commit (or, on svn, its files), kind, the findings it answers, and its cold review verdict. Tests-only changes may be listed as a group with the tests named.
6. **Decisions.** Each decision the night made alone, and what it rejected.
7. **Left for later.** What was not done, and candidates for later nights, by night type. Each one that somebody could act on becomes a task (`tasks.md`); give the task's ID beside it.
8. **Questions.** Only what a person has to answer, each with a suggestion.
9. **Tools and timing.** What ran, how long the slow steps took, estimate against actual, and anything the next estimate should know.

Keep raw tool output the report cites in the same folder.

### The short version, for the Atlas

The developer reads about the night in the Atlas before the review: a summary beside the map, and the whole report behind a button. So the tally entry carries three more things, written when the report is done:

- `summary`: two to four plain sentences. What the night worked on, what it found, what it did. Numbers that matter, no jargon the report does not explain.
- `highlights`: up to eight, the most important first, each `{ "kind": ..., "text": ..., "file": ... }`. `kind` is `fix` for a production change, `test` for tests added, `finding` for something found and not changed, `question` for something the developer must answer, `review` for a cold review objection still open. `text` is one line a developer understands without opening anything. `file` is optional.
- `tests_added`: the number of tests the night wrote, as a number.
- `measures`: what the night moved, as numbers, each `{ "label": ..., "what": ..., "before": ..., "after": ..., "unit": "%" }`. For example the mutation score or the coverage of a file or of the target, before and after. The results page draws these; leave the list empty when nothing was measured twice.
- `waiting`: one sentence saying what the review will ask, for example "Three answers: one for the 41 tests, one for each of the two fixes." Leave it empty when nothing needs an answer.

Write the report in plain Markdown: headings, lists, tables, code blocks. The Atlas shows it as written.

## 11. Counting for the tally

Count what the night found in `found`. `closed` is filled in at the review, from what was approved. Use the team's own definitions if `NIGHTSHIFT.md` gives them; otherwise:

| Category | Counts |
|---|---|
| `bug_sev1` | Proven defect: wrong or lost data, or a crash, in normal use |
| `bug_sev2` | Proven defect: wrong behaviour in a case a user can reach |
| `bug_sev3` | Proven defect: minor, cosmetic, or a case unlikely in practice |
| `failed_mutation` | Mutants that survived or that no test covered |
| `missing_tests` | Functions or branches no test reaches |
| `could_be_stronger` | Tests that run the code but would not notice it breaking |
| `potential_bugs` | Suspected defects not proven with a failing test |
| `too_complex` | Functions over the complexity limits |
| `shared_state` | State shared in a way that can be changed from more than one place unexpectedly |
| `never_exercised` | Code that nothing reaches: dead, or reachable only by hand through the UI |
| `hidden_errors` | Errors swallowed, ignored or logged and lost |
| `built_in_assumptions` | Hard-coded sizes, orders, formats, paths or cultures the code trusts without checking |
| `tests_prove_nothing` | Tests that cannot fail |
| `threading_memory` | Races, unsafe cross-thread access, leaks, undisposed resources |
