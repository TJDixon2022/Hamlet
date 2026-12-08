# Cold review of the night: 2026-12-08, second night (tasks)

## First review (fresh agent, no access to the night's reasoning)

**Verdict: object, 4 objections.**

All four new test files can fail. They check outcomes rather than how the code is written, and none was judged fragile (fixed dates, invariant culture, GUID temp folders, a bounded thread wait). The deletion holds up. Findings 1 and 2 are accurate. Finding 1 slightly overstated "no record": `FrameTrace` logs the attempt, and it is the failure that is unrecorded.

Objections:

1. `AHoleInTheAudioIsCountedAndNotedOnItsPiecesSheet` locked in a defect. A chunk that arrives back in time is written twice, so the piece no longer adds up.
2. `TheFeedLivesThroughAPieceThatCannotBeOpened` asserted `DroppedChunks == 0` for a chunk that is lost and counted nowhere, because `_expectedNext` is set before `Open`.
3. Finding 5 blamed the learned reader. `BankFind` was already off through `CwRules.OffByDefault`, and `HandOver` is dead without a rig passband.
4. The night missed that `CwCatchScan.RunAsync` writes the dial back after `CwScanEnd.Transmitting`, against §0.2.1.

Also noted, not as objections:
- `RigStateMonitor.cs:349` may be under-ranked.
- A refused receive-help write stays undoable.

Its line: the deletion and most of the 26 tests are sound, but two capture tests pinned defects, and the scan's dial restore runs even when the scan stopped because the radio was transmitting.

## The night's answer

1. Put right in `0ab506fa`. The back-in-time chunk is no longer fed, and the test now checks the piece adds up. The defect is T-26.
2. Put right in `0ab506fa`. The drop assertion was removed, and the test says it proves only that the thread lived. The defect is T-27.
3. Put right: finding 5 was rewritten, and the summary line was corrected after the second review.
4. Raised as finding 0 and task T-25, first among the questions. Production code was not changed, because a tuning write around a transmission is the developer's to rule on (§0.2.1, §12.1).

Engine line 176/176 and app line 278/278 after the night's changes. The nine capture tests pass after the correction.

## Second review (a new fresh agent)

**Verdict: accept.** All four objections are resolved. It asked for two things:
- The summary line still had the old reasoning for finding 5. That line is now corrected.
- The tasks file and report were still uncommitted. They are committed in the end steps.

Its line: **the night answered all four objections; rule on T-25 first, because it is a tuning write while transmitting.**
