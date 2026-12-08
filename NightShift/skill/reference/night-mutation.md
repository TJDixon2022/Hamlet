# Mutation testing night

First read `night-common.md`. This night finds where the tests would not notice the code breaking, and writes the tests that would.

## Tool

Use the repository's own mutation testing setup if it has one: look in `NIGHTSHIFT.md` under Tools and Build and test, then in the repository's instruction files and tool folders. For C# with none, install Stryker.NET into `tools_dir` (`dotnet tool install --tool-path "<tools_dir>\stryker" dotnet-stryker`) and record it under Tools. For C and C++ no tool is chosen yet: `precheck.json` lists mutation testing as not ready, and the skill does not start this night there.

Mutate only the target's files, with the test projects that reach them. Leave generated and designer files out.

## Phases

1. **Baseline run** on the target. Record per file: mutants killed, survived, not covered, timed out, and the score. Measure seconds per mutant: the rest of the night is planned from it.
2. **Sort every mutant that was not killed:**
   - a test can kill it: it goes on the list for phase 3
   - equivalent: the mutation changes no behaviour. Record why.
   - logging or diagnostics only: record, write no test
   - nothing can reach it: record as never exercised
   - it shows a defect: the test for the right behaviour fails on the code as it stands. Handle as a proven defect.
3. **Write the tests**, the riskiest files and functions first (the Atlas has complexity and findings per file). Work in batches by function. After each batch, re-run the mutants for that file and confirm each test kills what it was written for. A test that kills nothing is rewritten or removed. Commit each batch as `nightshift(test)`.
4. **Final run** on the target. Record the same numbers as the baseline.

A test drives the code directly. When the only way to reach a line is by hand through the UI, record it as never exercised and move on.

## Counting

- `failed_mutation`: survived plus not covered, at the baseline
- `missing_tests`: functions or branches behind the not-covered mutants
- `could_be_stronger`: existing tests that covered a surviving mutant
- proven defects by severity; `never_exercised`; anything else you saw while reading

## In the report

Per file: score before and after, and the mutants still alive with the reason for each group. The tests added, by function. Seconds per mutant and how long each run took.
