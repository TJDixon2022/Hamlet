# Refactoring night

First read `night-common.md`. This night makes the target easier to understand and safer to change, without changing what it does. Every file is its own change, cold reviewed, and reviewed by the developer on its own.

## The safety net comes first

Refactor a function only when tests would notice its behaviour changing. Check before touching it: the tests that reach it, and its coverage or mutation score if an earlier night measured them.

- Net is thin: write the tests first, as `nightshift(test)` commits. Tests that record what the code does today are fine here, named so it is plain that is what they are.
- Still thin after that: do not refactor the function. Report it as a candidate for a test night.

## Rules for the change

- Behaviour stays the same: same results, same errors, same output formats, same public surface.
- One file per change. A refactoring that cannot be kept inside one file is reported as a candidate, not done.
- Small steps. After each: build and all tests green. Run any gate the product's rules name, such as an output-must-be-identical check.
- No fixes hidden in a refactor. A defect met on the way is a proven defect, handled as its own change, or reported.

## Phases

1. **Choose** the functions: from the developer's words, the complexity night's recommendations for the target, and the Atlas's baselines. Measure complexity before.
2. **Net**: check it, strengthen it.
3. **Refactor**, one file at a time, in the order of most gained for least risk.
4. Commit each file as `nightshift(refactor)`, with what changed and why in the body.
5. **Cold review** each, as `cold-review.md` describes. Ask the reviewer one more question: can it find any input for which the old and new code behave differently?
6. **Measure** complexity after.

## Counting

`too_complex` for what was over the limits at the start; proven defects and anything else seen while reading.

## In the report

Per file: what was done, complexity before and after per function, the tests that guard it, the cold review. Then what was left alone and why.
