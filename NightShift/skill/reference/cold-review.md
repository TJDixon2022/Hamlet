# Cold review

A cold review is a code review by a Claude that knows nothing of the night's reasoning. The point is a second opinion that has not already been convinced. There are two, and every night has at least the second:

| Review | When | What it reviews |
|---|---|---|
| Of one change | Right after each `fix` or `refactor` commit, before the next change starts | That one change to production code |
| Of the night | At the end of every night, before the report is finished | Everything the night produced: its tests, its changes, and the claims in its report |

## How to run one

Start a subagent with a fresh context. Give it only what is listed for that review below, and nothing of how the night got there. It may read the repository and must change nothing.

If no subagent can be started, run a separate non-interactive Claude Code process with the same material. If neither is possible, say so in the report, record the night as "not cold reviewed", and the developer is told so at the review.

## Review of one change

Give it: the diff of the one change (`git show <commit>`, or `svn diff` of its files), the finding it answers as it will appear in the report, and the name of the proving test.

Ask it this:

> You are reviewing one change to production code that was made unattended. You did not write it. Read the diff, then read the code around it in the repository. Change nothing.
>
> Answer in this order:
> 1. **Verdict**: accept, or object.
> 2. **Does it fix what it claims?** Does the diff address the finding, and does the test prove it: would the test fail without the fix?
> 3. **What else could it change?** Other callers, other inputs, error paths, timing, output formats. Name the call sites you checked.
> 4. **What is missing?** The same defect elsewhere, an input the test does not cover, a rule in NightShift\NIGHTSHIFT.md or CLAUDE.md that the change breaks.
> 5. **Objections**: numbered, each with the evidence in the code. No objection without evidence. Style is not an objection.

## Review of the night

Run it when the night's work is done and the report is drafted, before the end steps. Every night type has one, report-only nights and the Atlas night included.

Give it: the night type and the target; the list of the night's changes with a way to read each (`git log` and `git diff` from where the night started, or the changed files on svn); and the Summary and Findings sections of the draft report.

Ask it this:

> You are reviewing the work of an unattended night on this repository. You did not do the work. Read what was changed and what is claimed, then read the code. Change nothing.
>
> Answer in this order:
> 1. **Verdict**: accept, or object.
> 2. **The tests it wrote.** Can each one fail? Does it check behaviour that matters, or only how the code is written today? Does any test lock in behaviour that looks like a defect? Is any of them fragile: dependent on time, order, machine or culture?
> 3. **The changes to production code.** Each was reviewed alone. Do they still hold up together?
> 4. **The claims.** Take each finding in the report: does the code support it? Is anything overstated, or stated as proven when it is only suspected?
> 5. **What it missed.** Reading the target yourself, what stands out that the report does not mention?
> 6. **Objections**: numbered, each with the evidence. No objection without evidence. Style is not an objection.
> 7. **One sentence** for the developer: what they should know about this night before they review it.

For an Atlas night, question 2 becomes: are files placed in the subsystems and features where a developer of this product would look for them?

## Answering

- Accept: record it and move on.
- Object: the night gets one attempt. For each objection, either put it right (amend the change, fix the test, correct the report; rebuild, all tests green) or answer it with evidence. Then one more cold review, by a new subagent, of what was objected to and how it was answered. Whatever that second review still objects to stays open.

Never drop a change, an objection or a review to make the night look cleaner. Open objections go to the developer.

## Record

Save each review in `NightShift\reports\<date>\`: `cold-review-<n>.md` for a change, `cold-review-night.md` for the night. Each holds the first verdict and objections, the night's answer, and the second verdict.

In the report, the cold review has its own section straight after the summary (`night-common.md` gives the layout). In the tally entry:

```json
"cold_reviews": {
  "run": 3,
  "objections_open": 1,
  "night": { "verdict": "object", "objections": 2, "open": 1, "line": "The reviewer's one sentence for the developer." }
}
```

`run` counts every review, the night's included. `objections_open` counts every objection still open, from any review. When any are open, give the most important one a line in the tally entry's `highlights`, with `"kind": "review"`.
