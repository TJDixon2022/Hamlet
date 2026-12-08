# Unit test sufficiency night

First read `night-common.md`. This night answers three questions about the target: are there enough tests, what does the coverage look like, and where should new tests be written. Then it writes the most valuable ones.

## Tool

Coverage with the recipe in `NIGHTSHIFT.md` under Tools. For C# with none, AltCover, installed into `tools_dir`. It weaves into assemblies, so instrument copies in a scratch folder of its own; instrumented files never go into the build or test output folders. Record the working recipe under Tools.

## Phases

1. **Coverage** of the target's files from the existing tests: lines and branches per file and per function. List the functions and branches nothing reaches.
2. **Read the tests that reach the target.** For each, ask whether it could fail:
   - cannot fail: no assertion, asserts a constant, swallows the failure, only checks that something is not null. Count as `tests_prove_nothing`.
   - runs the code but checks little of what it did. Count as `could_be_stronger`.
3. **Rank the gaps** by what breaking there would cost: complexity and findings from the Atlas, how many callers, how central the data. This ranked list is the answer to "where should new tests be written", and it goes in the report whole, not just the part the night got to.
4. **Write tests** down the ranked list. Prove each can fail. Commit in batches by function as `nightshift(test)`.
5. **Repair tests that prove nothing**, when what they meant to check is clear: give them a real assertion. Strengthen only. One `nightshift(test)` commit for repairs, listed separately in the report.
6. **Coverage again**, same numbers.

## Counting

`missing_tests`, `tests_prove_nothing`, `could_be_stronger`, `never_exercised`, plus proven defects and anything else seen while reading.

## In the report

Coverage before and after per file. The ranked gap list with what was done and what is left. The tests judged to prove nothing, each with the reason.
