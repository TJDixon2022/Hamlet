# nightshift

Setting nightshift up on a repository for the first time? Read `START-HERE.md` first.

Claude works on this repository while you are away, looking for latent defects: the ones that are already in the code and have not bitten anyone yet. You name a target before you leave. You read what it found when you come back. Nothing it does reaches the main line without your approval.

## Set up, once per machine (about five minutes)

1. Extract the nightshift package into the root of the repository, the folder that holds the source code. The package contains one folder, `NightShift`, so it must end up as `<repository>\NightShift`, not as `NightShift\NightShift`. If a `NightShift` folder is already there, extract into the repository root all the same and let the files merge.
2. In that folder, double-click the pre-check for this repository:
   - `precheck-csharp.bat` for C#
   - `precheck-c.bat` for C or C++
3. It installs nightshift for Claude Code, checks the tools it needs and installs what it can. If it lists anything under "To do by hand", do it and run the pre-check again, until it says `RESULT: ready`.

Everything nightshift keeps in this repository is inside `NightShift`: the package, the Atlas, the reports, the tally. Two things are on your machine, outside the repository: the installed skill, in your Claude Code skills folder, and the tools, under `.nightshift` in your user folder. Deleting a file in the repository cannot break the installed skill; running the pre-check again repairs everything.

## The first night

1. Double-click `NightShift\start-claude.bat`. It starts Claude Code in the repository with permission prompts off, so the night does not stop to ask. The same from a terminal in the repository root: `claude --dangerously-skip-permissions`
2. Type `/nightshift`
3. It says the Atlas comes first. The Atlas is a map of this repository: its subsystems, features, files and tests, and where the risk is. Approve the plan, say `go`, and leave.

## Every night after that: one paste

1. Double-click `NightShift\atlas.bat`. The Atlas opens in your browser, showing what the last night did. This does not start Claude.
2. Choose tonight's work there. Either open the last report and tick tasks in **Create tasks from this report**, or click any part of the map and pick a night type and the hours.
3. Press the Copy button. Paste what it copied into Claude Code and press Enter.

It asks nothing. In about half a minute it says `NIGHTSHIFT STARTED` and `You can leave now`. If something stops it, it says `NIGHTSHIFT BLOCKED` and why.

You can also type `/nightshift` and answer its questions, or ask what it would do with `/nightshift tellme`. That works, and it is slower.

`/nightshift help` lists every command.

## Tasks

A night often finds more than it should do itself: a function that ought to be split, a suspected bug it could not prove, tests that should exist. Each of those becomes a task, listed in the Atlas with the night that found it.

Every task has two buttons, **Save for tonight** and **Do now**. Each copies a complete command; paste it into Claude Code. Save takes a few seconds. Do now starts a night on it, under the same rules as any night. `/nightshift run task` starts a night on everything you saved.

You can also write your own: `/nightshift task`, then the problem in your own words.

## Night types

| Night type | What it does | Changes code |
|---|---|---|
| complexity | Measures and reads the most complex code, says what should be done | No |
| static analysis | Runs the analyzers and separates real risks from noise | No |
| test sufficiency | Coverage, missing tests, tests that prove nothing. Writes the most valuable tests | Tests only |
| mutation testing | Finds where the tests would not notice the code breaking, and writes those tests | Tests only |
| bug fixing | Proves a defect with a failing test, then fixes it | Yes |
| refactoring | Makes code easier to change without changing what it does | Yes |

Every night ends with a review by a second Claude that had no part in the work. Its verdict is in the report and in the Atlas.

## On SVN

Nightshift never checks anything in to SVN. A night that writes tests or fixes leaves them in your working copy. In the review (`/nightshift review`) you approve or reject each change: rejected ones are reverted, approved ones stay in your working copy, and you check them in yourself with your usual SVN tool. Nightshift gives you the list and a check-in message for each.

Before a night that changes code, check in or set aside your own uncommitted work, so the night's changes are not mixed with yours. The Atlas, complexity and static analysis nights change no code and need no check-in.

This is how it works until the move to git. On git, each night works on its own branch and the review merges what you approve.

Leave the `NightShift` folder unversioned for now.

The Atlas, complexity and static analysis nights need no SVN command line. Nights that change code do: if the pre-check lists the SVN command line as missing, run the TortoiseSVN installer again, choose Modify, and tick "command line client tools".

## C and C++

The Atlas, complexity nights and static analysis nights work today. Bug fixing and refactoring nights work where the code builds and its tests run on your PC. Test sufficiency and mutation testing nights are not available yet for C and C++. A night never flashes a device and never needs the hardware.

## While a night runs

- `NightShift\live.html` is the Atlas, live: phase, findings so far, time used. Open it and leave it.
- `NightShift\status.bat` shows the same status in a window, without starting Claude.

## After a major change to the product

The Atlas keeps itself up to date night by night, but it does not redraw its structure. When a feature or a subsystem has been added, removed, merged or split, rebuild it: press **Copy: rebuild the Atlas** on the Atlas and paste into Claude Code, or type `/nightshift rebuild atlas`.

It starts at once and takes minutes. Night history, tasks and reports are kept, and so are the names and places of everything that did not change. The next `/nightshift` shows what changed and asks you to confirm only that. Review any waiting nights first; it will not start until you have.

`/nightshift rebuild atlas fresh` starts the map over, for when the map itself has become wrong.

## Showing what it found

The Atlas has two views, switched at the top: **Map** and **Results**. Results is everything the nights have found and done: the nights, the defects proven and fixed, the before and after, the second opinions, and what is waiting for a person. It is made to be shown to others.

At the bottom of the page, **7 d**, **30 d**, **90 d** and **All** set how far back it looks. The same buttons set the range of the Nights line.

Double-click `NightShift\results.bat` to open the Atlas straight on Results. It is drawn fresh each time, from every night including the ones not yet reviewed.

## When something goes wrong

- The pre-check fails: send `NightShift\precheck.log`.
- A night stops or behaves oddly: send `NightShift\reports\<date>\NIGHTLY_REPORT.md` if there is one, and say what the Claude Code window showed last.

## What nightshift will not do

- Reach the main line without your approval in the review.
- Change the version number, the project files, the packages or your existing tests.
- Fix anything it has not first proven with a failing test.
- Wait for you in the middle of the night. It decides, writes down what it decided, and carries on.

## Updating

Extract the new package over the repository root, then run the pre-check again. It installs the new version. If you forget, nightshift notices at the next `/nightshift`, installs it, and asks you to start a fresh Claude Code session.

The bottom right corner of the Atlas shows which version drew the page.
