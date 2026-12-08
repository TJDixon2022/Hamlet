# Tasks

A task is one piece of work a night found and did not do, or that the developer wants done, written so that it can be handed back to nightshift later: now, tonight, or never. Tasks are how a finding becomes a fix without anyone retyping it.

## What a task holds

```json
{
  "id": "T-14",
  "title": "Split LoadGroups into loading, filtering and binding",
  "night_type": "refactor",
  "files": ["MainWindow.cs"],
  "why": "Complexity 65, three jobs in one function, state shared with RefreshGrid.",
  "what": "Extract the filtering and the grid binding into their own functions. Behaviour unchanged.",
  "before": "Tests must reach the three paths first; today nothing tests it.",
  "done_when": "LoadGroups is under complexity 15, all tests green, output identical.",
  "from": { "date": "2026-12-02", "night_type": "complexity", "finding": 3 },
  "estimate_minutes": 90,
  "status": "open"
}
```

- `night_type` is the type of night that can do it: `tests`, `mutation`, `bugfix`, `refactor`, `complexity` or `static`.
- `status` is `open`, `done` or `dropped`. A finished task also gets `"done": { "date": ..., "branch": ..., "note": ... }`.
- Write every field so a developer understands it without opening the report. `title` is one line. `why`, `what`, `before` and `done_when` are one or two sentences each. `before` is left out when nothing has to come first.

All tasks live in `NightShift\tasks.json`, an array, most important first. It is a record like the tally: on git it is read from the newest records, as `files.md` describes, and changed only by a night.

Tasks saved for tonight are in `NightShift\queue.json`, an array of whole tasks, each with `"queued": "<date and time>"`. It belongs to this developer on this machine and is never committed.

## At the end of every night: write the tasks

After the report is written, go through its "Left for later" section and the findings that were reported and not fixed. Each one that somebody could act on becomes a task in `tasks.json`.

- One task, one night type, one clear aim. A refactoring that needs tests first is two tasks, the tests one before the other.
- Do not duplicate. If an open task already has the same aim on the same files, update it.
- Close what this night finished: set `status` to `done` with the date, the branch and a one-line note.
- Give new tasks the next free number. Put the list in the order you would do them.
- List the new tasks' IDs in the report's "Left for later" section.

A night that finds nothing to hand on writes no tasks.

## From the Atlas: no questions

The Atlas is where the developer chooses. Its buttons copy a command that begins with `save` or `go` and ends with a `token:` line, and the skill's fast commands hand it to `scripts\start.py`, which saves the tasks in `queue.json` or starts the night. Nothing in this file is needed for that until the night is running.

A task that came from a line of a report, not from `tasks.json`, arrives with `"needs_detail": true` and only its text in `what`. The night that runs it writes it out first: read the report named in its `from`, find the finding or recommendation the text comes from, and fill in `title`, `night_type`, `files`, `why`, `what`, `before` and `done_when`. That costs the night a few minutes and the developer nothing.

## When the developer pastes a task

This is the slower path, for a task the developer types by hand: `/nightshift task` followed by their own words, a bug from the field or a note from a meeting. Keep it short all the same.

The paste can take three forms, all from the Atlas:

- one task with its description (the Copy task button)
- any passage of a report (Copy as task)
- several at once, from the report's "Create tasks from this report" checklist: a line starting with `From:`, then one line per task starting with `- `. A line that begins with an ID, such as `- T-3: ...`, is that stored task. Any other line is a new task made from its text; the `From:` line says which night's report to read for its detail.

When the first word after `task` is `now` or `tonight`, the developer has already chosen: do not ask question 3 below. Say the tasks back as a short list and act on that word.

1. Work out which task it is. An ID that is in `tasks.json`: that task, and the stored version wins over the pasted text. No ID, or an unknown one: a new task, built from their words. Map what they named onto the Atlas for `files`; take `night_type` from their words, and ask once if it is not clear. Do not add aims they did not ask for.
2. Say the task back in four lines or fewer: title, night type, files, what done looks like.
3. Ask one question: do it now, or save it for tonight? Skip it when the paste already said `now` or `tonight`. Several tasks get one answer for all of them, and run in the order given.

**Now.** It is a nightshift run that starts now instead of tonight, and every rule of a night applies: its own branch, the cold review, the developer's review afterwards. Go to step 7 of the skill with the task as the target and its `night_type` as the type.

**Tonight.** Add each whole task to `NightShift\queue.json`, new ones written out in full (title, night type, files, what to do, done when) from the report they came from, so the night does not have to work them out again. Say in one line that it is saved and that the next `/nightshift` will offer it. Stop.

## At the start, when tasks are saved

In step 6 of the skill, before asking what tonight should work on: if `queue.json` holds tasks, say so. One task: its title, type and files, then ask whether to run it. Several: list them by title, then ask whether to run them, in that order.

- Yes: run `python "${CLAUDE_SKILL_DIR}\scripts\start.py" go --queue` and carry on as the skill's fast commands describe. No pre-work statement, no further question.
- No: ask the usual target question. The tasks stay saved and are offered again next time.
- They say to drop one: remove it from `queue.json`. It stays `open` in `tasks.json`.

`/nightshift run task` is the same without the question, and is one of the skill's fast commands.

## A night that runs tasks

- The tasks are in `NightShift\running.json` under `tasks`, in order. Write out any that has `needs_detail` first.
- Take them in order. For each, follow the reference file of its `night_type`, with the task as the instruction: its `what` is the aim, its `before` comes first, its `done_when` is the test of success. Everything in `night-common.md` applies.
- A task without an ID gets the next free number and goes into `tasks.json`.
- After each task: record the outcome in `tasks.json`. Finished: `done`. Partly: leave it `open`, and rewrite `what` and `why` to say what remains. Not possible as written: leave it `open` with the reason in `why`, and tell the developer in the report.
- Remove a task from `queue.json` when its outcome is recorded.
- At the stop time, tasks not started stay saved for the next night.

## `/nightshift tasks`

List the open tasks, most important first: ID, night type, title. Mark the ones saved for tonight. Say how to run one: copy it from the Atlas, or `/nightshift task T-14`. Change nothing.
