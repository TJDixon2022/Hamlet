# verify.md - Verifying, reporting, landing

Read before measuring, reporting or recording.

Each rule carries its ruling. The ruling whole, with its reasons and what was rejected, is in `DECISIONS.md`: search it by id.

## Before and after

- No unit is complete if a mode that read or sent before it reads or sends less after it. The guards are in `docs/carry-forward-tests.txt`. (HM-DEC-165)
- Green means no new red. Inherited reds are named and counted, not only counted. (HM-DEC-151)
- One engine line, one app line and one survey in a unit, at the end; quick measures in a round; at most three rounds; no rule-off survey. The lock is taken with the root named. (HM-DEC-301)
- The five outside tools run in every unit over the lines it changed, and the budget does not count them. (HM-DEC-311)

## Records and versions

- The version is in `Directory.Build.props` alone. `CHANGELOG.md` lists rulings by release and not their reasons. (HM-DEC-063)
- Minor is the phase and patch is the unit. A session reads the version, bumps the patch and reports both. (HM-DEC-150)
- `PROJECT_CARD.md` changes only by ruling, and every fact in it is measured or quoted. (HM-DEC-131)
- Every report and every work instruction carries `Asks still outstanding`, word for word, and says so when it is empty. (HM-DEC-139)
- That list holds questions handed back for a ruling in a report, and nothing else. (HM-DEC-140)

## How a unit is judged

- Work the instruction did not ask for is named and left. A value that cannot be confirmed is marked with its source and an owner (12.4 and 12.6 below). (HM-DEC-096)
- A figure the author sets from a measurement, with its reason, stands once it ships, unless Tim says otherwise. It is not an open ask. (HM-DEC-260)
- A unit names the fault and the yardstick, the measurement names the rule, and the unit builds that one rule. (HM-DEC-279)
