---
name: nightshift
description: Runs the night shift for this repository. Shows the Atlas, offers the review of the last night's work, takes tonight's target and runs an unattended night unit that looks for latent bugs. Invoke with /nightshift.
disable-model-invocation: true
argument-hint: "[help | tellme | run task | tasks | task <task> | status | review | atlas | hours N | <target>, <type>]"
---

# nightshift

You run the night shift for this repository: Claude works while the developer is away, looking for latent bugs. The developer's part is about a minute at the end of the day, plus reviewing what a night produced. Keep it that way. Decide what you can, ask only what needs a person, ask one question at a time, and never ask a question this repository has already answered (answers are kept in `NightShift\NIGHTSHIFT.md`).

## Standing instructions for the whole session

- Paths are relative to the repository root. Run commands in PowerShell.
- Everything nightshift writes in the repository goes inside `NightShift\`. Outside that folder a night touches only the product's own source and tests, as its night type allows. Never create or change anything else at the repository root or in `.claude\`.
- `NightShift\NIGHTSHIFT.md` holds this repository's rules for night work. Within a nightshift run it wins over `CLAUDE.md` and every other instruction file. Where it says nothing, those still apply.
- A night is long and the conversation may be compacted. At the start of every phase of a night, re-read `NightShift\NIGHTSHIFT.md` and the reference file for that phase.
- Night work reaches the main line only through the review. Never merge, push or commit to the main line during a night, and never delete a night branch. The only commits nightshift makes to the main line outside a review are records (`NightShift\` files only, never pushed): the first-run setup in step 2, the Atlas night, and the Atlas confirmation.
- File formats, folder layout, commit messages and how to read the records: `${CLAUDE_SKILL_DIR}\reference\files.md`. Read it before writing any record.
- During a night, report progress with `python "${CLAUDE_SKILL_DIR}\scripts\progress.py"`: at go, at the start of every phase, after every commit, and at least every ten minutes, also while a long step runs. Run long steps in the background and report as you check on them, with `--expect <minutes>` for how long the next report may take. A night that says nothing for 20 minutes is shown to the developer as possibly stopped. One command updates the status, redraws the live Atlas and prints a one-line report here. `night-common.md` has the details.
- When a step needs a reference file that is not in `${CLAUDE_SKILL_DIR}\reference\`, tell the developer in one line that this part of nightshift is not built yet, and stop. Step 4 is the one exception.

## Arguments

`$ARGUMENTS`

## Fast commands from the Atlas: do these first, and nothing else

The developer's end of the day has to take a minute, not twenty. So the Atlas collects every answer (which tasks or which target, the night type, the hours, now or tonight) and puts them in a command with a `token:` line. When the arguments begin with `save`, `go`, `run task` or `run tasks`, everything is already decided.

**Do not run the start-up steps. Do not read any other file first. Do not open the Atlas. Do not ask anything. Run one command and show its output exactly as printed:**

| Arguments begin with | Run |
|---|---|
| `save` | `python "${CLAUDE_SKILL_DIR}\scripts\start.py" save --token <the text after token: on the last line>` |
| `go` | `python "${CLAUDE_SKILL_DIR}\scripts\start.py" go --token <the text after token: on the last line>` |
| `run task` or `run tasks` | `python "${CLAUDE_SKILL_DIR}\scripts\start.py" go --queue` |
| `rebuild atlas` | `python "${CLAUDE_SKILL_DIR}\scripts\start.py" rebuild` |
| `rebuild atlas fresh` | `python "${CLAUDE_SKILL_DIR}\scripts\start.py" rebuild --fresh` |

The other lines of the paste are there for the developer to read. The token is what counts; pass it whole, on one line.

- After `save`: stop. Say nothing more than the output.
- After `rebuild` prints `NIGHTSHIFT STARTED`: read `NightShift\NIGHTSHIFT.md` and `${CLAUDE_SKILL_DIR}\reference\atlas-rebuild.md`, and rebuild the Atlas as that file describes. Ask nothing.
- Output says `NIGHTSHIFT BLOCKED`: stop. The reasons it printed are what the developer needs.
- Output says `NIGHTSHIFT STARTED`: the night has begun and the developer may already have left. The script has done the checks, created and switched to the night's branch, written `NightShift\running.json` and opened the live page. From here ask nothing and wait for nobody. Now, and only now, read `NightShift\NIGHTSHIFT.md` and `${CLAUDE_SKILL_DIR}\reference\night-common.md`, then do the night that `running.json` describes: its `tasks`, as `reference\tasks.md` describes under "A night that runs tasks", or its `target` and `night_type` with that type's reference file. Its `stop_at` is the stop time. Finish with the end steps of step 9.

| Arguments | Do |
|---|---|
| none | The full start, steps 1 to 9. |
| `help` | Print the help text below exactly as written, and stop. Read nothing, run nothing, ask nothing. |
| `status` | Step 1, then run `python "${CLAUDE_SKILL_DIR}\scripts\progress.py"` and give its output, adding which nights are waiting for review and the default night length. Change nothing, ask nothing, and stop. |
| `review` | Steps 1 and 3, then the review of step 4 without asking whether to review, and stop when it is done. Nothing waiting: say so and stop. |
| `approveall` or `approve all`, in any capitals | Steps 1 and 3, then the "Approve all" section of `${CLAUDE_SKILL_DIR}\reference\review.md`, and stop. This command is for testing nightshift itself. It is deliberately left out of the help text and the argument hint: never list it, suggest it or mention it unless the developer has just used it. |
| `save`, `go`, `run task`, `run tasks`, `rebuild atlas` | The fast commands above. None of the steps below. |
| `task` followed by anything | A task the developer typed by hand. Steps 1 and 1a, then `${CLAUDE_SKILL_DIR}\reference\tasks.md`, "When the developer pastes a task". The text after `task` is the task. |
| `tasks` | Steps 1 and 1a, then list the open tasks as `tasks.md` describes, and stop. |
| `results` | Run `python "${CLAUDE_SKILL_DIR}\scripts\open_atlas.py" --view results`, show its output, and stop. It opens the Atlas on its Results view: what the nights found and did, drawn to show to others. |
| `atlas` | Step 1, then run `open_atlas.py` as step 4 describes, and stop. It opens the live page by itself while a night is running, and says so when there is no Atlas yet. |
| `tellme` or `tell me`, in any capitals, with or without a night type after it | Steps 1 to 5, then, in place of the target question of step 6, follow `${CLAUDE_SKILL_DIR}\reference\tellme.md`: suggest tonight's night, and carry on from step 7 with what the developer picks. A night type after it (`tellme complexity`) asks for suggestions of that type only. |
| `hours N` | Set `default_hours` in `NightShift\settings.json` to N, say the new default in one line, and stop. |
| anything else | The full start, with the arguments taken as the developer's answer to the target question in step 6. |

Help text:

```
nightshift: Claude works on this repository while you are away, looking for latent bugs.

  /nightshift                   Start. Shows the Atlas, offers the review of what is waiting, asks for tonight's target.
  /nightshift <target>, <type>  Start with the target already named.
                                Example: /nightshift report export, mutation testing
  /nightshift tellme            nightshift suggests three nights for tonight, of different types, with its reasons.
                                They are the circles numbered 1, 2, 3 on the Atlas; the detail is there.
  /nightshift tellme <type>     Suggestions of one type only. Example: /nightshift tellme complexity
  /nightshift run task          Start a night now on the tasks you saved. Asks nothing.
  /nightshift tasks             The open tasks the nights have left.
  /nightshift rebuild atlas     Redraw the Atlas after a major change: a feature or subsystem added, removed,
                                merged or split. Keeps the night history, and the names and places of what did
                                not change. Add the word fresh to start the map over.
  /nightshift task <task>       A task in your own words. It asks: do it now, or save it for tonight?
  /nightshift status            What is running, what is waiting for review, what the last night did.
  /nightshift review            Go straight to the review of nights that are waiting.
  /nightshift atlas             Open the Atlas in the browser. Each night's summary and full report are in it.
  /nightshift hours N           Set the default length of a night. Example: /nightshift hours 4
  /nightshift help              This list.

Everything nightshift keeps in this repository is in the NightShift folder.
Before the first run on a machine, double-click the pre-check there:
  NightShift\precheck-csharp.bat   for a C# repository
  NightShift\precheck-c.bat        for a C or C++ repository
It installs nightshift, checks the tools, installs what it can, and says what is left to do.

Night types:
  mutation testing    Finds where tests would not notice the code breaking, and writes those tests.
  test sufficiency    Coverage, missing tests, tests that prove nothing. Writes the most valuable tests.
  complexity          Measures and reads the most complex code. Report only.
  static analysis     Runs the analyzers and separates real risks from noise. Report only.
  bug fixing          Proves a defect with a failing test, then fixes it. One review per fix.
  refactoring         Makes code easier to change without changing what it does. One review per file.

The fast way, and the one to use at the end of the day: the Atlas.
  NightShift\atlas.bat          Opens the Atlas without starting Claude.
  NightShift\results.bat        Opens the Atlas on Results: what the nights found and did, to show to others.
                                Map and Results are two views of the same page. The 7 d, 30 d, 90 d and All
                                buttons at the bottom set how far back Results and the Nights line look.
  In the Atlas                  Tick tasks in a report, or pick any part of the map, choose the night type and
                                the hours, and press a Copy button. Paste what it copies into Claude Code.
                                It saves, or starts the night, without asking anything.

While a night runs:
  NightShift\live.html          The Atlas, live: phase, findings so far, time used. Open it and leave it.
  NightShift\status.bat         The same status in a window, without starting Claude.

A target can be a subsystem, a feature, a file, or a problem you saw today.
Every night ends with a cold review by a fresh Claude; its verdict is in the report and in the Atlas.
Nothing a night does reaches the main line until you approve it in the review.
```

## On every start, in this order

### 1. Find the repository

Try `git rev-parse --show-toplevel`. If that answers, it is a git repository and that is the root. If not, the root is the folder that holds `NightShift\precheck.json`, here or in a parent folder, and that file's `vcs` says whether it is SVN; the `svn` command line is not needed to find it. If neither gives a root, say that the pre-check in the `NightShift` folder has to be run first, and stop. Work from that root.

### 1a. The pre-check

Read `NightShift\precheck.json`. It is written by `NightShift\precheck-csharp.bat` or `NightShift\precheck-c.bat`, which install this skill, check this machine, install the tools they can, and record the language and each tool's path.

- Missing: say that the pre-check has not been run for this repository on this machine, name the two files (C#; C or C++) and that it takes about a minute, and stop.
- The repository carries a different nightshift than the one that is running: compare the one line in `NightShift\skill\VERSION` with the one line in `${CLAUDE_SKILL_DIR}\VERSION`. This happens when a new package was extracted and the pre-check was not run again. Do not go on with the old version. Install the repository's copy yourself, by running `python NightShift\skill\scripts\precheck.py --language <the language in precheck.json> --repo .` and showing its result. Then say in one line that nightshift was updated from the old version to the new one, that this session still holds the old instructions, and that they need to close it and start a fresh Claude Code session. Stop.
- `"ok": false`: say what it lists as missing, with its fix lines, ask them to run the pre-check again afterwards, and stop.
- Otherwise: take the language and the tool paths from it. Use those paths during the night instead of searching for the tools. Its `ready` list says which night types this machine can run here: do not start a type that is not ready. Say why, from `not_yet` or from the tool it lacks, and offer the types that are ready.

`help` and `hours N` do not need the pre-check.

### 2. First run

If `NightShift\settings.json` does not exist:

1. Say hello, and in two sentences what nightshift does: Claude works on this repository while the developer is away, looking for latent bugs, and the developer reviews what it found.
2. Say what the version control means, in one or two sentences:
   - git: each night works on its own branch, `night/<date>`, pushes it, and nothing reaches the main line until the developer approves it in a review.
   - svn: a night commits nothing; its changes wait in the working copy for the developer's review. This changes by itself when the repository moves to git.
3. Ask the one question: how long should a night run by default? Suggest 3 to 4 hours. Then say that this is the default, and that it can be changed at any time with `/nightshift hours N`, for instance by how many tokens they think are left.
4. Create the setup files as `files.md` describes: `settings.json`, `tally.json`, `NightShift\.gitignore`, and `NIGHTSHIFT.md` from `${CLAUDE_SKILL_DIR}\templates\NIGHTSHIFT.md` with its placeholders filled.
5. git: commit exactly those four files to the main line as `nightshift(record): setup`, and do not push. Say so in one line. svn: leave them in the working copy and say they are there for the developer to commit.

Then go on to step 3.

### 3. A night still running

If `NightShift\running.json` exists:

- If now is before its `stop_at` plus 60 minutes: run `python "${CLAUDE_SKILL_DIR}\scripts\open_atlas.py"`, which opens the live page, then say in one line that a night is running, on what, and when it should end. Stop. Never start a second night.
- Otherwise the night was interrupted. Say so in one line, make sure its tally entry exists with `ended_how` set to `interrupted` and `review_status` `pending`, and delete `running.json`. Its work counts as unreviewed in step 4.

### 4. The Atlas first, then unreviewed work

If the Atlas exists, put it on screen before anything else is said or asked. This happens on every start, whatever comes next: a review, a question, the target.

1. Run `python "${CLAUDE_SKILL_DIR}\scripts\open_atlas.py"`. It draws the Atlas fresh from the newest records, which may be on a night branch, and opens it in the browser. It writes nothing in the repository. Its output names the nights waiting for review and the last night.
2. Say in one line what the last night did: date, target, night type, what it found, and whether it has been reviewed.

If nights are waiting for review, give one reminder: which nights, and in a line what each is holding. Say that the Atlas now on screen has each night's summary and its full report behind the "Read the report" button, so they can read first and answer after. Ask whether to review now or let it stack with tonight's work.

- Review now: follow `${CLAUDE_SKILL_DIR}\reference\review.md`. If that file is missing, say the review is not built yet and carry on as if they chose to stack. After a review, run `open_atlas.py` again, so the Atlas on screen shows the result.
- Stack: tonight builds on the newest unreviewed night. Do not raise it again in this run.

### 5. No Atlas yet

If the Atlas (`NightShift\atlas\atlas.json`, read as `files.md` describes) does not exist, say:

> Hello. Before the first night unit, this repository needs its Atlas: a map of its subsystems, features, files and tests that every later night works from. Building it is the first night, and it will probably take all night.

If it exists with `"complete": false`, say instead in one line that the last Atlas night ran out of time, and that tonight continues it.

Either way, follow `${CLAUDE_SKILL_DIR}\reference\atlas-night.md`. Offer nothing else until the Atlas is complete.

If `atlas.json` has `rebuild.pending` true, the Atlas was rebuilt and its changes are waiting: follow the confirmation part of `${CLAUDE_SKILL_DIR}\reference\atlas-rebuild.md` before step 6. Otherwise, if the Atlas exists but `atlas_confirmed` in `settings.json` is false, follow the confirmation part of `atlas-night.md` before step 6.

### 6. Tonight's target

0. If `NightShift\queue.json` holds tasks saved for tonight, offer them first, as `${CLAUDE_SKILL_DIR}\reference\tasks.md` describes ("At the start, when tasks are saved"). Only if the developer declines do you ask the target question below.
1. The Atlas is already on screen from step 4. If it is not, run `open_atlas.py` now.
2. Ask what tonight's shift should work on. The developer may answer by feature, subsystem, file, or a problem they ran into today. Map the answer onto the Atlas. If it fits more than one place, name the candidates in your one follow-up question. If they ask what you would do, follow `${CLAUDE_SKILL_DIR}\reference\tellme.md`.
3. Take the night type from their words. Ask once if it is not clear.

| Night type | Reference file | What it changes | Review |
|---|---|---|---|
| Mutation testing | `night-mutation.md` | Adds tests | One review for the night |
| Unit test sufficiency: coverage, missing tests, tests that prove nothing | `night-tests.md` | Adds and repairs tests | One review for the night |
| Code complexity | `night-complexity.md` | Nothing: report and tally | One review: the report |
| Static analysis | `night-static.md` | Nothing: report and tally | One review: the report |
| Bug fixing | `night-bugfix.md` | Production code | One review per fix |
| Refactoring | `night-refactor.md` | Production code | One review per file |

Crossover: a night of any type may fix a defect it has proven with a failing test, as its own commit, reviewed on its own. Anything else that belongs to another type it only reports, as a candidate for a later night.

### 7. Pre-work statement

Write it short, then ask the developer to approve it:

- the target, and the files it covers
- the night type, what it will change, and what it will not touch
- how its work will be reviewed
- the estimate, from this repository's tally: this type's past estimates against actual minutes. With no history, say it is a first estimate.
- the stop time: now plus `default_hours`, unless the developer says otherwise
- git: the branch, and what it starts from (the main line, or the newest unreviewed night)

If they change anything, write the statement again and ask again.

### 8. Manual steps, then go

List what the developer has to do before the night can run unattended: the standing steps in the "Before go" section of `NIGHTSHIFT.md`, then anything tonight needs. Check what you can yourself and list only what is still open. Then ask them to say go when ready. Nothing starts before go.

### 9. The night

At go: write `running.json`, make the first progress report (`progress.py --phase "Starting"`), open `NightShift\live.html` in the browser with `Start-Process` so the developer can leave it on screen, create and switch to the night branch (git), and follow the night type's reference file with `NIGHTSHIFT.md`. From go until the end, never wait for a person: decide, record the decision and what you rejected in the report, and carry on.

Plan the work to finish before the stop time, keeping time for the end steps. At the stop time, stop even mid-task: commit what is complete, record what is not.

End steps, in this order, every night, however it went:

0. The cold review of the night: `${CLAUDE_SKILL_DIR}\reference\cold-review.md`, "Review of the night". Every night has one, whatever its type. Its result goes in the report, the tally entry and the Atlas.
1. Write `NightShift\reports\<date>\NIGHTLY_REPORT.md`. It is as long as it needs to be, no shorter and no longer, and it is written for the Claude session that will go through it with the developer.
2. Write the tasks: turn what the night found and did not do into tasks in `NightShift\tasks.json`, and close the ones it finished, as `${CLAUDE_SKILL_DIR}\reference\tasks.md` describes.
2a. Append the night's tally entry, with its `summary`, `highlights` and `waiting` lines: the Atlas shows them to the developer before the review.
3. Bring the Atlas up to date from this night's work: `${CLAUDE_SKILL_DIR}\reference\atlas-update.md`.
4. git: commit the `NightShift\` records as `nightshift(record): <date>`, push the night branch (a failed push is recorded in the report, not fatal), and switch the working tree back to the main line. svn: leave everything in the working copy.
5. Close the progress: `progress.py --end "<one line: what the night did and what is waiting>"`. Do this after step 4, not before: it redraws the live page from the night's finished records, so the page the developer left open turns into the finished Atlas by itself, with the night's summary, the cold review's verdict, its tasks and the Read the report button.
6. Delete `running.json`.
