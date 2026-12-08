# The Atlas night

The Atlas is the map every later night works from: subsystems, features, files, functions and tests, with a quick baseline of complexity and static analysis per file. This night builds it. It is a work unit in its own right: decide for yourself, use every means you have to work things out, and keep for the developer only what a person has to answer. It changes no product code and no test code.

## Part 1. Before go

The Atlas night has no target question. Do steps 7 and 8 of the skill with:

- target: the whole repository; night type: `atlas`
- what it changes: only `NightShift\` files, plus tools installed outside the repository
- review: none needed; it is committed to the main line locally, unpushed, as a record
- estimate: a first estimate, and say it will probably take all night
- stop time: now plus `default_hours`. Say that if it runs out of time it saves what it has, and the next `/nightshift` continues the Atlas.
- no branch: the Atlas night works on the main line and commits only `NightShift\` files.

## Part 2. The night

Do the phases in order. At the start of each, re-read this file and `NightShift\NIGHTSHIFT.md`, and report progress: `python "${CLAUDE_SKILL_DIR}\scripts\progress.py" --phase "<phase name>" --step <n> --of 9`. There is no live Atlas page during this night, since the Atlas does not exist yet; the report shows in this window and in the status. Save `atlas.json` with `"complete": false` after every phase, so a stop or a crash loses at most one phase. If `atlas.json` already exists with `"complete": false`, an earlier Atlas night was cut short: keep what it has and resume at the first phase it did not finish (recorded in `atlas.json` as `phases_done`).

### Phase 1. What is here

- Read what the repository already says about itself first: `CLAUDE.md` and other instruction files, README files, solution and project files, build scripts, CI files such as a `Jenkinsfile`.
- List the source files under version control (`git ls-files`; on SVN `svn list -R`, or, without the `svn` command line, the source files in the tree, leaving out build output and unversioned clutter), minus anything the repository's `.graphifyignore` excludes.
- Find the solutions and projects, and which are test projects.
- A source file that no project builds is marked `"built": false`. It is never counted as product code and never offered as a target. List those files in the report.
- Anything that is clearly not this product (a working copy of another product, vendored third-party code, generated code) goes in `excluded` with the reason, and is left out of everything else. `NightShift\` and `.claude\` are never part of the product: leave them out of the Atlas, whatever the graph contains.

### Phase 2. The graph

- Graphify, clean: delete `graphify-out\` first, then `graphify . --code-only` and `graphify cluster-only "<repository root>"`. If Graphify is not installed, install it (`pip install --user graphifyy`) and record that under Tools.
- If `graphify-out\` is not ignored by git, never commit it; ask about it as a question.
- If the graph contains files from Phase 1's `excluded` list, the repository's `.graphifyignore` is missing them: record that as a question with the lines you would add, and leave those nodes out of the Atlas.

### Phase 3. Subsystems

Use the graph's communities as the starting point, not the answer. Read the code, then merge, split and name the subsystems so a developer of this product would recognise each one. Every built product file belongs to exactly one subsystem. Give each subsystem a one-line summary.

Give each subsystem its `layer`, which decides where it sits on the Atlas map: 0 for the entry (where the product starts: the program entry and its main shell), 2 for foundations (what the rest relies on: shared helpers, settings, common controls), 1 for everything else, which is what the product does. Set `"retired": true` on a subsystem that only holds emptied or dead files that are still built. Do not set `pos`, `links` or `map`: the renderer measures and places.

### Phase 4. Features

Walk the files and read the functions. From them, derive the features: what the product does for its users, and the internal concerns that cut across files (a feature can span subsystems). Use menus, dialogs, help files and user-facing text as evidence. A file can belong to several features. Give each feature a one-line summary, and mark every feature `"confirmed": false`: the developer confirms them in Part 3.

### Phase 5. Tests

Map every test file to the production files it exercises, from what it references and calls, not from its name alone. Record per production file how many tests reach it. Files no test reaches are the Atlas's first finding.

### Phase 6. Build and test

Work out how to build the product and run its tests, preferring what the repository already documents. Prove it: one full build and one full test run. Record in `NIGHTSHIFT.md` under "Build and test": the exact commands, where to run them, how long each took, and the result (tests passed, failed, skipped). If the build or the tests fail, record it, note what you could tell, keep it as a question, and carry on: the Atlas is still useful.

### Phase 7. Baselines

The tools and their paths are in `NightShift\precheck.json`. Record what ran, with versions, under Tools in `NIGHTSHIFT.md`.

- **Complexity, every language: Lizard** (`python -m lizard`). It needs no build and no headers. Per file: highest cyclomatic complexity, number of functions, lines. Leave generated and designer files out.
- **Static analysis, C#:** Roslynator's command line with analyzer packages from the tools folder, passed with `--analyzer-assemblies`. Per file: number of findings.
- **Static analysis, C and C++: Cppcheck**, run on the source folders. Per file: number of findings, style findings left out.
- **Maintainability index, C# only, optional:** if this repository's Tools section already has a working recipe for Microsoft's code metrics, use it for the lowest maintainability index per file. Otherwise leave that value out.

Never add a package, analyzer or reference to the repository's project files; run the tools against them from outside. If a tool is not ready on this machine, or will not run, record why under Tools, leave its baseline values out, and carry on: the Atlas shows a dash.

### Phase 8. Questions

Collect what you could not decide and a person must answer: unclear feature boundaries, files you could not place, a failing build, missing ignore lines. Each question carries your suggestion. Keep it to what really needs a person; decide everything else and record the decision in the report.

### Phase 9. Write the Atlas

Write `NightShift\atlas\atlas.json` as `files.md` describes, with `"complete": true`, and render it:

```
python "${CLAUDE_SKILL_DIR}\scripts\render_atlas.py" --atlas NightShift\atlas\atlas.json --tally NightShift\tally.json --out NightShift\atlas\atlas.html --graph graphify-out\graph.json
```

Use `py` if `python` is not found. Given the graph, the renderer measures the connections between subsystems, places each subsystem on the map once, and saves both into `atlas.json`.

### End

Do the end steps of the skill's step 9, the cold review of the night included (it checks that files sit in the subsystems and features where a developer would look for them), with these differences: the report covers what the Atlas found (files without tests, the most complex files, the files with the most static findings, files no project builds, exclusions, decisions); the tally entry has `night_type` `atlas`, `target.files` empty and `review_status` `none`; for the Atlas update step, only render the Atlas again so it shows the tally entry; there is no branch, so commit the `NightShift\` files to the main line as `nightshift(record): atlas <date>`, without pushing.

## Part 3. Confirmation, at the next /nightshift

Step 5 of the skill sends you here when the Atlas exists and `atlas_confirmed` is false. One question at a time, in this order:

1. The features. Open the Atlas in the browser with `Start-Process`, then show the list here, one line each with its file count. Ask the developer to correct it: rename, merge, split, add or drop, or say it is right. Apply the changes, mark every feature `"confirmed": true`.
2. The build and test commands from `NIGHTSHIFT.md`. Ask whether they are right.
3. Each open question in `atlas.json`, with its suggestion.

Write every answer into `atlas.json` and into the Answers section of `NIGHTSHIFT.md`, with the date, so none is ever asked again. Set `atlas_confirmed` to true, render the Atlas again, commit the `NightShift\` files to the main line as `nightshift(record): atlas confirmed`, without pushing, and carry on to step 6 of the skill.
