# Rebuilding the Atlas

For after a major change to the product: a feature or a subsystem added, removed, merged or split. The end-of-night update only places new files; it never redraws the structure. A rebuild does.

It is started by `/nightshift rebuild atlas` (or `rebuild atlas fresh`), which runs `scripts\start.py rebuild`. When that prints `NIGHTSHIFT STARTED`, the checks are done and `NightShift\running.json` is written, with `"rebuild": "keep"` or `"rebuild": "fresh"`. From there ask nothing and wait for nobody.

A rebuild works like the Atlas night: on the main line, with no branch, changing only `NightShift\` files, committed locally and not pushed. It changes no product code and no test code. The script refuses to start while nights are waiting for review, so the records on the main line are the newest.

## What is kept, always

- `tally.json`, `tasks.json`, the reports, `settings.json`, `NIGHTSHIFT.md`. Night history is recorded by file path, so the Atlas's colours follow each file to wherever it lands.
- The answers already given in `NIGHTSHIFT.md`. Never ask one of them again.

## Mode "keep" (the usual one)

Before starting, copy the current `atlas.json` to `NightShift\atlas\atlas.before-rebuild.json` (never committed: add it to `NightShift\.gitignore`).

Then do the Atlas night's phases 1 to 9 from `atlas-night.md`, reading the code as it stands now, with these differences:

- **Start from what exists.** A subsystem or feature of the old Atlas that still matches the code keeps its `id`, its `name`, its `summary`, its `layer`, its `pos` and `slot`, and a feature keeps `"confirmed": true`. Matching is by what the code does and which files it holds, not by a file count: a subsystem that gained or lost a few files is still the same subsystem.
- **Change what the code has changed.** Add a subsystem or feature the code now has. Remove one whose code is gone. Merge or split where the code was merged or split. A new or changed one gets a new `id` where its meaning changed, no `pos` (the renderer places it in a free slot; nothing else moves), and a feature gets `"confirmed": false`.
- **Every built product file is placed again**, by reading it. Do not assume a file is where the old Atlas had it.
- **Phase 6** (build and test): prove the commands in `NIGHTSHIFT.md` still work. Change them only if they fail.
- **Phase 7** (baselines): measure every file again.
- **Phase 8** (questions): only what the rebuild itself raises.

## Mode "fresh"

For when the map itself has become wrong. Do the Atlas night's phases 1 to 9 as if no Atlas existed: new subsystems, new features, every feature `"confirmed": false`, no `pos`, `slot` or `map` carried over, so the renderer surveys the whole map again. Still keep everything under "What is kept, always".

## Record what changed

Write this into `atlas.json`, so the Atlas can show it and the confirmation knows what to ask:

```json
"rebuild": {
  "date": "2026-12-04",
  "mode": "keep",
  "pending": true,
  "changes": [
    { "kind": "added", "what": "subsystem", "name": "Site analysis", "note": "5 new files under Analysis\\Site" },
    { "kind": "removed", "what": "feature", "name": "Legacy report", "note": "LegacyReport.cs was retired" },
    { "kind": "split", "what": "subsystem", "name": "Data viewer", "note": "into Data viewer and Group grids" },
    { "kind": "moved", "what": "file", "name": "Viewer\\GroupGrid.cs", "note": "from Data viewer to Group grids" }
  ]
}
```

`kind` is `added`, `removed`, `merged`, `split`, `renamed` or `moved`. `what` is `subsystem`, `feature` or `file`. List every subsystem and feature change. For files, list the ones that moved between subsystems, up to 40; past that, give the count in one entry. When nothing changed, write an empty list and `"pending": false`, and say so in the report.

Set `atlas_confirmed` to false in `settings.json` when `pending` is true.

## End

The end steps of the skill's step 9, as the Atlas night does them: the cold review of the night (are files in the subsystems and features where a developer would look, and does each recorded change match the code), the report, the tally entry with `night_type` `atlas`, `target.name` `Atlas rebuild`, `target.files` empty and `review_status` `none`. Render with the graph:

```
python "${CLAUDE_SKILL_DIR}\scripts\render_atlas.py" --atlas NightShift\atlas\atlas.json --tally NightShift\tally.json --out NightShift\atlas\atlas.html --graph graphify-out\graph.json
```

Commit the `NightShift\` files to the main line as `nightshift(record): atlas rebuild <date>`, without pushing. Close the progress and delete `running.json`.

The report's summary says, in plain words: what was added, removed, merged and split, how many files moved, and what the developer will be asked to confirm.

## Confirmation, at the next /nightshift

Step 5 of the skill sends you here when `atlas.json` has `rebuild.pending` true. The Atlas on screen lists the changes. One question at a time:

1. The changed subsystems and features only: show the `changes` list, one line each. Ask the developer to correct it (rename, merge back, split differently, drop) or say it is right. Do not walk through the ones that did not change. After mode `fresh`, show the whole feature list, as the first Atlas confirmation did.
2. Each open question the rebuild raised, with its suggestion.

Apply the answers. Mark every feature `"confirmed": true`, set `rebuild.pending` to false and `atlas_confirmed` to true, write the answers into the Answers section of `NIGHTSHIFT.md`, render again, and commit the `NightShift\` files to the main line as `nightshift(record): atlas rebuild confirmed`, without pushing. Then carry on with step 6 of the skill.

To undo a rebuild before confirming it: copy `atlas.before-rebuild.json` back over `atlas.json` and render.
