# Bug fixing night

First read `night-common.md`. This night takes defects that are known or suspected in the target and fixes the ones it can prove. Every fix is its own change, cold reviewed, and reviewed by the developer on its own.

## What it works from

- what the developer said when choosing the target: a bug they saw, a behaviour they distrust
- the potential bugs and unfixed proven defects in earlier reports for the target (`NightShift\reports\`)
- what it finds while reading the target

List them in the order you will take them, the most damaging first, before starting.

## For each one

1. **Reproduce it with a failing test.** No fix without a red test first. Give it a fair time box; if it cannot be reproduced, record what you tried and what would be needed, and take the next.
2. **Find the cause**, not the nearest place to patch. Say in one or two sentences why the code does the wrong thing.
3. **The smallest fix** for that cause. Nothing else rides along: no clean-up, no renaming, no reformatting.
4. Build, all tests green. Run any gate the product's rules name.
5. Commit as `nightshift(fix)`, fix and test together, the finding and the cause in the body.
6. **Cold review**, as `cold-review.md` describes.
7. **Look for the same mistake** elsewhere in the target. Each further place is its own finding and its own change.

A fix that cannot be kept small, or that needs files outside the target: do not make it. Commit the proving test marked ignored, and report the defect with the cause and the fix you would propose.

## Counting

Proven defects by severity, `potential_bugs` for what could not be proven, and anything else seen while reading.

## In the report

Per defect: how it shows itself, the cause, the fix, the proving test, the cold review. Then what was tried and not proven.
