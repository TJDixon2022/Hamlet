# Code complexity night

First read `night-common.md`. This night measures the target, reads the worst of it, and says what should be done. It changes no code: its product is the report and the Atlas's baselines. The one exception is a defect it proves along the way.

## Tool

Lizard, for every language: `python -m lizard`, its path in `NightShift\precheck.json`. It reads the source directly, with no build and no headers, and gives each function's cyclomatic complexity, length, parameters and nesting. If `NIGHTSHIFT.md` has a recipe under Tools for further measures, such as the maintainability index for C#, use it as well. If a tool will not run on this machine, find another way to the same numbers and record it under Tools.

## Limits

Use the team's limits if `NIGHTSHIFT.md` gives them. Otherwise a function is too complex when its cyclomatic complexity is over 15, or, where it is measured, its maintainability index is under 20.

## Phases

1. **Measure** every function in the target: cyclomatic complexity, maintainability index, lines, nesting depth, parameters, class coupling.
2. **Read** each function over the limits, worst first. Say why it is complex in terms a developer can act on: several jobs in one function, flags steering behaviour, deep nesting, a long switch, state shared with other functions.
3. **While reading, record** what the numbers do not show: shared state, errors swallowed, hard-coded assumptions, threading and resource handling. Look hard for state that was written for one of something and is now used for many: a file-level or static variable, a global, a singleton, that one caller can change under another.
4. **Recommend**, per function: the shape of the refactoring, which tests must exist before anyone touches it, and whether the Atlas shows them existing. These are the candidates for refactoring nights and test nights.

## Counting

`too_complex`, `shared_state`, `hidden_errors`, `built_in_assumptions`, `threading_memory`, `potential_bugs`.

## In the report

The measured table for the functions over the limits. For each, the reading and the recommendation. The functions in the order you would tackle them, with the reason.

## Atlas

Write the measurements into the baselines of the target's files, as `atlas-update.md` describes.
