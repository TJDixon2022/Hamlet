# The review

Night work reaches the main line only here, on the developer's word. Keep it quick: a night of tests is one answer, and each change to production code is one answer. Ask one question at a time.

Review the unreviewed nights oldest first (`files.md` says how to find them). When nights are stacked, a later night's changes are only the ones made after the night it was built on.

## 1. Say what the night did

Read the night's `NIGHTLY_REPORT.md` and its tally entry. Tell the developer in five lines or fewer: the target and night type, what was found, the cold review's verdict and its one sentence, any objection it left open, and what is waiting for their answer. Do not read the report out: the Atlas on screen has the summary and the full report, and they may already have read both.

## 2. Ask, by kind

| Kind | Ask |
|---|---|
| Tests only (`test`) | Once for all of them: how many tests, for which files and functions, and what they changed (mutation score or coverage, before and after). |
| Fix (`fix`) | Each on its own: the finding, the proving test, the cold review's verdict and any open objection, then the diff. |
| Refactor (`refactor`) | Each file on its own: what changed and why, complexity before and after, the cold review, then the diff. |
| Report-only night | Nothing to approve. Give the top findings and what the night recommends doing first. |
| Records (`record`) | Never asked. Always taken. |

Show a diff short enough to read here in the conversation. For a long one, or when the developer wants a closer look, open their diff tool: `git difftool -d <commit>~1 <commit>`, or `svn diff` of the change's files through their tool. The answers are approve, reject, or look closer.

A change marked "not cold reviewed" is said so plainly before asking.

## 3. Questions the night left

Ask each question from the report, one at a time, with its suggestion. Write the answers into the Answers section of `NIGHTSHIFT.md` with the date.

## 4. Apply the answers

**git**

1. Note the main line's current commit, so the review can be undone.
2. Everything approved and nothing rejected: fast-forward the main line to the night branch when that is possible. Otherwise, switch to the main line and cherry-pick, in order, every `record` commit and every approved commit.
3. A cherry-pick that conflicts, or a build that breaks, because an approved change rests on a rejected one: stop, put the main line back, and tell the developer which change depends on which. Ask whether to take both or neither. With stacked nights, check the later night for work that rests on a rejected change of the earlier one and flag it the same way.
4. Build and run all tests on the main line. Red: put the main line back to the commit noted in step 1, tell the developer what failed, and leave the night unreviewed.
5. Green: update the night's tally entry (step 5 below), commit it as `nightshift(record): review <date>`, and push the main line. A failed push is said in one line and is not fatal.
6. The night branch stays. Rejected changes live on there.

**svn**

Nightshift commits nothing to SVN, at night or in the review. The developer checks in by hand.

1. For each rejected change: save it first as a patch in `NightShift\reports\<date>\rejected\`, then revert its files and remove the files it added.
2. Build and run all tests on what is left. Red: tell the developer what failed and stop.
3. Green: the approved changes stay in the working copy. List them for the developer, grouped the way they were approved, with the files of each and a suggested check-in message that names the finding. Say plainly that they are not checked in, and that checking them in is theirs to do with their usual SVN tool.

## 5. Records

In the night's tally entry set `review_status` to `reviewed`, fill `changes.approved` and `changes.rejected`, and fill `closed` with what the approved changes resolved, by category. Render the Atlas again, so the pending marks clear:

```
python "${CLAUDE_SKILL_DIR}\scripts\render_atlas.py" --atlas NightShift\atlas\atlas.json --tally NightShift\tally.json --out NightShift\atlas\atlas.html
```

## 6. Carry on

Say in one line what reached the main line and what did not; on svn, what is approved and waiting in the working copy for the developer to check in. Then continue with the skill from step 5.

If the developer stops partway, nothing is applied and the night stays unreviewed: answers are applied only when the night's questions have all been answered.

## Approve all

Reached only by `/nightshift approveall`. It exists for testing nightshift, and takes everything every waiting night produced without asking anything.

1. For each unreviewed night, oldest first: treat every change as approved. Ask nothing, show no diffs, and skip the night's questions, leaving them unanswered in the report.
2. Apply as in section 4. The safety checks stay: build and all tests on the main line, and if they are red, put the main line back, say what failed, and leave that night and any later ones unreviewed.
3. Records as in section 5, with two differences: every change counts as approved, and the tally entry gets `"review_note": "approved without review"`, so the record never claims a person looked.
4. Push as usual, run `open_atlas.py` so the Atlas shows the result, and say in two or three lines what reached the main line. Then stop.
