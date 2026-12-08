# nightshift files and records

## Folder layout (repository root)

Everything nightshift keeps in a repository is in this one folder. Nothing of nightshift's lives anywhere else in the repository.

```
NightShift\
  README.md              one page for a developer
  precheck-csharp.bat    pre-check for a C# repository
  precheck-c.bat         pre-check for a C or C++ repository
  status.bat             shows the running night's status without starting Claude
  atlas.bat              opens the Atlas, drawn fresh, without starting Claude
  results.bat            opens the Atlas on its Results view (what the nights found and did), drawn fresh, without starting Claude
  manifest.txt           what the installed package contains
  skill\                 the nightshift skill as delivered. The pre-check copies it to the user's Claude Code
                         skills folder, where Claude Code loads it from. Never edited by a night.
  NIGHTSHIFT.md          rules for night work in this repository (from the skill's template)
  settings.json          this repository's nightshift settings
  tally.json             one entry per night, oldest first
  tasks.json             the tasks the nights have left, most important first (format in tasks.md)
  queue.json             tasks this developer saved for tonight; never committed
  .gitignore             holds five lines: running.json, live.html, precheck.json, precheck.log, queue.json
  precheck.json          what the pre-check found on this machine: language, tools and paths, night types ready; never committed
  precheck.log           everything the pre-check printed, every run; the file to send when it fails; never committed
  running.json           exists only while a night runs; never committed
  live.html              the Atlas with the running night shown on it, redrawn at every progress report; never committed
  atlas\atlas.json       the Atlas data
  atlas\atlas.before-rebuild.json   the Atlas as it was before the last rebuild, to undo it; never committed
  atlas\atlas.html       the Atlas page as the last night left it, drawn by scripts\render_atlas.py; never edited by hand.
                         To look at the Atlas, use scripts\open_atlas.py: it draws the page fresh, for today's date and
                         from the newest records, into a temporary folder, and opens that.
  reports\<date>\NIGHTLY_REPORT.md
  reports\<date>\...     anything else the night keeps: cold reviews, tool output it cites
```

Two things live outside the repository, on each developer's machine: the installed skill (`%USERPROFILE%\.claude\skills\nightshift`, a copy of `NightShift\skill`) and the tools nightshift installs (`tools_dir`).

## precheck.json

Written by `scripts\precheck.py`, which the two pre-check `.bat` files in `NightShift\` start. It describes one machine, so it is never committed, and every developer runs the pre-check once.

```json
{
  "language": "csharp",
  "skill_version": "134 (2026-12-02)",
  "date": "2026-12-07T09:12:00",
  "vcs": "svn",
  "ok": true,
  "ready": { "atlas": true, "complexity": true, "static": true, "mutation": true, "tests": true, "bugfix": true, "refactor": true },
  "not_yet": {},
  "tools_dir": "C:\\Users\\dev\\.nightshift\\tools",
  "tools": { "Lizard": { "status": "ok", "path": "C:\\Python312\\python.exe -m lizard", "version": "1.26.1", "needed_for": "the Atlas, complexity nights", "required": true, "fix": "", "note": "measured Foo.cs" } }
}
```

- `language` is `csharp` or `c` (C and C++ together).
- `ok` is true when everything required is in place. `ready` says which night types can run; `not_yet` gives the reason for the ones this language does not support yet.
- A tool's `status` is `ok`, `installed` (by this run), `missing`, `failed` (present but did not work), or `not found` for optional ones. `fix` is what a person should do.

## settings.json

```json
{
  "product": "ExampleProduct",
  "vcs": "git",
  "main_branch": "main",
  "remote": "origin",
  "branch_prefix": "night/",
  "default_hours": 3.5,
  "tools_dir": "%USERPROFILE%\\.nightshift\\tools",
  "atlas_confirmed": false,
  "created": "2026-12-01"
}
```

- `product`: the solution or main project name, without extension.
- `vcs`: `git` or `svn`, from step 1 of the skill. Re-check it at every start; if the repository has moved to git, update it and say so in one line.
- `main_branch`: from `git symbolic-ref refs/remotes/origin/HEAD`, else the current branch at first run. Not used with svn.
- `remote`: `origin` unless the repository has no remote of that name. Not used with svn.

## tally.json

An array, one entry per night, appended at the end of the night. Never rewrite an old entry except to update its `review_status`, `changes` and `closed` during a review.

```json
{
  "date": "2026-12-02",
  "product": "ExampleProduct",
  "target": { "type": "subsystem", "name": "CSV import", "files": ["CsvImport.cs", "Converter.cs"] },
  "night_type": "mutation",
  "branch": "night/2026-12-02",
  "based_on": "main",
  "started": "2026-12-02T18:05:00",
  "ended": "2026-12-02T21:20:00",
  "ended_how": "done",
  "estimate_minutes": 180,
  "actual_minutes": 195,
  "found": {
    "bug_sev1": 0, "bug_sev2": 0, "bug_sev3": 0,
    "failed_mutation": 0, "missing_tests": 0, "could_be_stronger": 0,
    "potential_bugs": 0, "too_complex": 0, "shared_state": 0,
    "never_exercised": 0, "hidden_errors": 0, "built_in_assumptions": 0,
    "tests_prove_nothing": 0, "threading_memory": 0
  },
  "closed": {},
  "changes": { "total": 0, "approved": 0, "rejected": 0 },
  "cold_reviews": { "run": 1, "objections_open": 0,
                    "night": { "verdict": "accept", "objections": 0, "open": 0, "line": "The reviewer's one sentence." } },
  "review_status": "pending",
  "report": "NightShift/reports/2026-12-02/NIGHTLY_REPORT.md",
  "summary": "Two to four plain sentences on what the night worked on, found and did.",
  "highlights": [
    { "kind": "fix", "text": "Reads one byte past the header when the group count is zero", "file": "Parsing\\RecordParser.cs" },
    { "kind": "test", "text": "41 tests across 9 files; mutation score 54% to 83%" }
  ],
  "tests_added": 41,
  "measures": [ { "label": "RecordParser.cs", "what": "mutation score", "before": 54, "after": 83, "unit": "%" } ],
  "waiting": "Three answers: one for the 41 tests, one for each of the two fixes."
}
```

- `target.type`: `atlas`, `subsystem`, `feature`, `file` or `other`. `target.files` lists the files the night worked on, as paths in `atlas.json`; the Atlas colours come from it. Empty for an Atlas night.
- `review_status`: `pending` until reviewed, then `reviewed`. `none` for a night with nothing to review (the Atlas night). `review_note`, when present, says how the review was done if not by a person answering.
- `night_type`: `atlas`, `mutation`, `tests`, `complexity`, `static`, `bugfix` or `refactor`.
- `based_on`: the main line, or the night branch it stacked on. Not used with svn.
- `ended_how`: `done`, `stop-time` or `interrupted`.
- `found` keys are the categories of `LATENT_BUGS_AT_NIGHT.md` section 6. `closed` uses the same keys, for what the approved changes resolved.
- A second night on the same date gets `-2` on its date in `branch` and in the report folder.
- `summary`, `highlights` and `waiting` are what the Atlas shows about the night; `night-common.md` says how to write them. `report` is a path from the repository root with forward slashes: the Atlas page carries the report's text, taken from that path when the page is drawn.

## atlas.json

```json
{
  "product": "ExampleProduct",
  "generated": "2026-12-02T03:10:00",
  "commit": "85c5b9b",
  "complete": true,
  "phases_done": [1, 2, 3, 4, 5, 6, 7, 8, 9],
  "subsystems": [
    { "id": "csv-to-bin", "name": "CSV import", "summary": "One line.", "files": ["CsvImport.cs"],
      "layer": 1, "retired": false, "pos": [292.0, 452.0], "slot": [290.0, 446.0] }
  ],
  "links": [ { "a": "csv-to-bin", "b": "shared", "weight": 4, "a_uses_b": 4, "b_uses_a": 0 } ],
  "map": { "width": 1000, "height": 782, "layers": [ { "name": "Entry", "y": 0 } ], "slots": { "0": [[500.0, 84.0]] } },
  "features": [
    { "id": "conversion", "name": "Conversion", "summary": "One line.", "files": ["CsvImport.cs"], "confirmed": false }
  ],
  "files": [
    {
      "path": "CsvImport.cs",
      "subsystem": "csv-to-bin",
      "features": ["conversion"],
      "built": true,
      "lines": 1200,
      "functions": 48,
      "tests": ["Tests\\ExampleProduct.Tests\\CsvImportTests.cs"],
      "test_count": 40,
      "baseline": { "cyclomatic_max": 31, "maintainability_min": 42, "static_findings": 7 }
    }
  ],
  "excluded": [ { "path": "Vendor\\OtherProduct\\", "why": "Another product's working copy, not this product" } ],
  "questions": [
    { "id": "q1", "text": "The question.", "suggestion": "What nightshift would do.", "answer": null, "answered": null }
  ]
}
```

- Paths are repository-relative with backslashes, exactly as in `tally.json` `target.files`.
- `complete` is false until the Atlas night's last phase; `phases_done` lists the phases finished.
- `rebuild`, when present, records the last `/nightshift rebuild atlas`: its date, mode, the list of changes, and `pending` until the developer has confirmed them (`atlas-rebuild.md`).
- Leave a baseline value out when its tool did not run; the Atlas shows a dash.
- `layer` is the night's judgment: 0 entry (where the product starts), 1 what the product does, 2 foundations (what the rest relies on). `retired` is true for a subsystem of emptied or dead files that are still built.
- `pos`, `slot`, `links` and `map` are written by `render_atlas.py` when it is given the graph. Never write them by hand. A subsystem's place is chosen once and never moved; a new subsystem is fitted into a free slot of its layer. To have the whole map surveyed again, delete `map` and every `pos` and `slot`, then render.
- A file with `"built": false` has `"subsystem": null`. The Atlas page draws those files together as "Not built".

## running.json

Written at go, deleted as the last end step.

```json
{
  "started": "2026-12-02T18:05:00",
  "stop_at": "2026-12-02T21:35:00",
  "target": { "type": "subsystem", "name": "CSV import", "files": ["CsvImport.cs", "Converter.cs"] },
  "night_type": "mutation",
  "branch": "night/2026-12-02",
  "based_on": "main",
  "started_from": "atlas",
  "tasks": [],
  "session": "${CLAUDE_SESSION_ID}",
  "progress": {
    "phase": "Sorting mutants", "step": 2, "of": 4,
    "note": "61 of 96 sorted",
    "counts": { "findings": 4, "changes": 2, "tests": 38 },
    "updated": "2026-12-02T19:14:00",
    "expect_until": "2026-12-02T19:40:00",
    "log": [ { "time": "2026-12-02T19:14:00", "text": "Sorting mutants - 61 of 96 sorted" } ]
  }
}
```

The skill writes everything above `progress` at go. A night started from the Atlas is written by `scripts\start.py` instead: it sets `started_from`, creates the branch itself, and lists the night's tasks under `tasks` when the night runs tasks. `progress` is written only by `scripts\progress.py`, which also redraws `live.html` and keeps both names in `NightShift\.gitignore`. `updated` is the heartbeat: a night with no report for 20 minutes is shown as possibly stopped, which is a warning to the person watching, not a reason for nightshift to start another night. `expect_until` is set by `--expect` while a long step runs and moves that warning to ten minutes past the time given; the next report clears it.

## Commit messages (git)

`nightshift(<kind>): <one line>`, one commit per change, so a review can take or leave each:

| Kind | Holds | Reviewed |
|---|---|---|
| `test` | Tests only, no production code | Together with the night's other `test` commits |
| `fix` | One fix and the test that proves it | On its own |
| `refactor` | One production file | On its own |
| `record` | `NightShift\` files only | Never reviewed; always taken |

The body of a `fix` or `refactor` commit names the finding it answers.

## Reading the records

- svn: read `NightShift\` from the working copy. A night is unreviewed while its tally entry says `"review_status": "pending"`.
- git: a night is unreviewed when its branch exists (`git branch --list "night/*"`) and the main line's `tally.json` has no entry for that branch with `review_status` `reviewed`. Merged-or-not is not the test, because a review may take some of a night's changes and leave others on the branch. When there are unreviewed nights, the newest of them holds the newest records, so read `NightShift\` files from it with `git show <branch>:NightShift/<file>` (write the Atlas to a temporary folder to open it). With none, read them from the working tree. Work that is on a night branch and not yet reviewed shows in the Atlas as pending review.
- A night with `review_status` `none` (the Atlas night) has nothing to review and is never unreviewed.

## The report folder

```
NightShift\reports\<date>\
  NIGHTLY_REPORT.md        layout in night-common.md
  cold-review-night.md     the cold review of the whole night; every night has one
  cold-review-<n>.md       one per production change
  rejected\               svn only: patches of changes the developer rejected
  ...                      raw tool output the report cites
```
