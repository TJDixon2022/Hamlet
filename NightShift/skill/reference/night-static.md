# Static analysis night

First read `night-common.md`. This night runs the analyzers on the target and separates what matters from what does not. It changes no code: its product is the report and the Atlas's baselines. The one exception is a defect it proves along the way.

## Tool

The recipe in `NIGHTSHIFT.md` under Tools, if there is one. Otherwise, with the paths from `NightShift\precheck.json`:

- C#: Roslynator's command line with the analyzer packages from the tools folder, never added to the repository's project files.
- C and C++: Cppcheck on the target's files, with its warning, performance and portability checks, and the include paths the build uses if you can find them. It works without them, with fewer findings.

If a tool will not run on this machine, find another way to run the same checks and record it under Tools.

## Phases

1. **Run** the analyzers on the target. Keep the raw output in the report folder.
2. **Group** the findings by rule. For each group decide, and say why: a real risk, a matter of style, or a false alarm here.
3. **Read the code** at every real-risk finding. A finding is worth the developer's time when you can say what goes wrong, for which input or sequence, and what the user would see.
4. **Sort what survives** into the tally's categories: potential bugs, hidden errors, threading and memory, built-in assumptions, shared state.
5. **Prove what you can.** Where a finding can be shown with a failing test, that is a proven defect.

## Counting

The tally categories above, plus proven defects. Style findings are counted in the report, not in the tally.

## In the report

Findings by rule with the decision for each group. The real-risk findings one by one: file, function, what goes wrong, how sure you are. What you would do first.

## Atlas

Write the number of findings per file into the baselines, as `atlas-update.md` describes.
