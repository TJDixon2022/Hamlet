# test.md - Tests

Read before writing or running a test.

Each rule carries its ruling. The ruling whole, with its reasons and what was rejected, is in `DECISIONS.md`: search it by id.

## What may be run

- No whole test project is run in a unit, nothing is run in the background and polled, and every run has a time limit. The two lines and named tests only. (HM-DEC-155)
- The outside tools run only the tests on the `CODE-CHECK-TESTS:` lines of `CLAUDE.md`. A test that needs a radio, a sound card or a real window never goes on them, and `TheOperatorsFolderIsNotOursTests` stays on them. (HM-DEC-311)
- The CW survey runs by its own filter and is on neither line. (HM-DEC-271)
- A test is added with the breakage it would catch named. (HM-DEC-154)
- Every timer the app starts is in `UiTimers`, and each test stops them when it ends. (HM-DEC-267)

## What a test may rest on

- Decoders are built and tested against WAV fixtures before live audio. (HM-DEC-007)
- A recording made on the air asserts what was measured and what the prime directive forbids, never a transcript nobody knows. Its header names the radio's frequency. (HM-DEC-091)
- A fixture the reference cannot read is a fault in the generator. The gate is not lowered to admit it. (HM-DEC-101)
- Nothing is diagnosed against audio that has not itself been proved. (HM-DEC-102)
- A loud clean signal, 15 dB or better with a steady fist, is read whole or it is a defect. (HM-DEC-114)
- `cw-2026-08-17-134712` holds a station, `N4L`, and not a carrier. (HM-DEC-144)
- `cw-2026-08-17-013347` holds a station, `VA3VRR`. (HM-DEC-145)
- `CW_REQUIREMENTS.md` and `CW_SPEC.md` are the CW specification, and a CW test names the requirement it proves. (HM-DEC-183)
- No unit reads, tunes or tests on a recording under the fixtures unless the owner has lifted the ban for that recording. (HM-DEC-184)
- The owner's report at the radio is the test of a change to the CW tab. (HM-DEC-189)
- The owner's own recordings are the CW scoreboard, `docs/cw-scoreboard.md`. (HM-DEC-238)
- The score is letters right, less wrong, less invented. Nothing should print in a silence of two seconds or more, and what does is counted. (HM-DEC-243)
- `TheScoreboardGuardsCwTests` holds the boards to their last row. (HM-DEC-256)
- A rule ships against a truth. A recording without one is looked at afterwards and never shipped on. (HM-DEC-284)

---

*From here on, whole sections moved from `CLAUDE.md` by unit 606 under the numbers they had there. A section number in the text is one of these or a heading left in `CLAUDE.md`, which names its file.*

## 12.5 A fixture built from the same misunderstanding as the code proves nothing

Two faults in this repository survived months of green tests that way: the
scope parser and the fixtures that certified it, and the CW noiseless fixtures
whose digital silence between elements no receiver ever produces
(HM-OPEN-018). **When a test passes and the instrument disagrees, suspect the
fixture.** Rebuilt fixtures land under new names, the old failures are
adjudicated one at a time with a recorded reason each, and a reference
implementation must score well on a fixture before that fixture is allowed to
judge Hamlet. A fixture the reference cannot decode is a bad fixture, not a
Hamlet failure.
