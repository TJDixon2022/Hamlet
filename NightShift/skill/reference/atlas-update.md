# Bringing the Atlas up to date

The last task of every night. The Atlas describes the code as this night leaves it, on the night's branch (git) or in the working copy (svn). Day changes made by the developer are picked up by the next night that runs this.

1. If the night changed any production or test file, or the code has changed since `atlas.json` was written (its `commit` differs from the current one):
   - Graphify, clean: delete `graphify-out\`, then `graphify . --code-only` and `graphify cluster-only "<repository root>"`.
   - Files added: place each in a subsystem and its features by reading it. If you cannot place one with confidence, place it as best you can and add a question.
   - Files removed or renamed: update the Atlas to match.
   - Test mapping: redo it for every production file the night's tests reach, and for every changed file.
   - Baselines: rerun code metrics and static analysis for the changed files, if the tools are installed.
   - Never rename, merge or split a confirmed subsystem or feature on your own. If the code suggests it, add a question.
   - If the structure has clearly moved since the Atlas was drawn (a tenth or more of the product's files added or removed, a whole folder of new code, or several files you could not place), say so in the report's "Left for later" section and suggest `/nightshift rebuild atlas`. Suggest only: whether to rebuild is the developer's call.
   - A subsystem without a `layer` gets one, as the Atlas night's Phase 3 describes. Leave `pos`, `slot`, `links` and `map` to the renderer.
2. A complexity or static analysis night: write its measurements into the baselines.
3. Set `generated` and `commit` in `atlas.json`, then render:

```
python "${CLAUDE_SKILL_DIR}\scripts\render_atlas.py" --atlas NightShift\atlas\atlas.json --tally NightShift\tally.json --out NightShift\atlas\atlas.html --graph graphify-out\graph.json
```

Given the graph, the renderer measures the connections again every night. Places on the map are never moved.

The renderer takes the colours and the pending marks from `tally.json`, so append the night's tally entry before rendering.
