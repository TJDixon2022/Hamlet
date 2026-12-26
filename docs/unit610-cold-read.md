# Unit 610, the cold read

Read on LABMACHINE on 2026-12-26, before any change. Hamlet was not running.

## The instruction against the tree

| Claim | Found |
|---|---|
| The gate | Holds: `SHACK_FACTS.md` and `ParkLibrary.cs` exist, `CoreHMI.sln` and `MURC.sln` do not. Hamlet confirmed |
| Standard 9.1.0 | `STANDARD: 9.1.0 current`. `CHANGES: none open`, so no process task comes first |
| Next free ids | HM-DEC-315 and HM-DEC-316 |
| Recording resumes after a restart if it was on | True, in `OpenPark` |
| The PC is held awake only while recording | True, `ParkStation.TurnOn` and `TurnOff` |
| Startup tries the radio once | True, `ReconnectCoreAsync`; then the training radio |
| The first session to work and the planner are the same | True this time: Tim said "Start 610 here". So nobody else read the instruction before it was run |

## Where the instruction and the tree do not say the same

| Point | What is done |
|---|---|
| "Hamlet changes nothing on it" | **Every connection writes to the radio**: `ConnectToAsync` ends with `FollowTheTabAsync`, which sets the tab's mode and receive settings (R111). A connection Hamlet makes by itself while waiting leaves that out. The one at startup and the Connect button stay as they are |
| "Recording begins once the radio answers" | The recorder holds the last mode it was told, so **a radio switched off goes on being recorded as if in CW**. Left on for days that is silence kept every half hour. A radio that has not answered for a minute is now waited for, in the same session |
| "The port it remembers" | `LastPort` becomes the training radio once that is chosen by hand, so the port the radio last answered on is kept beside it |
| "Its split is `unknown`" | `ParkIndex` gives a stretch with no callsign that already. The minute is told apart by its name, `clock-`, in the index's `recording` column |
| Scores "through `CwChain`" | `CwScorer` is in the engine; the boards that use it are in the engine's tests, and so are the reference texts |

## What it touches that is easy to forget

- A piece kept whole because it could not be read still holds its part of a clock minute.
- A session's end is not always told to the sorter: after a crash with nothing left to sort, a minute's parts would wait for ever.
- `Caught` counts, lists and deletes by the name `kept-`, so a name of its own keeps the minutes out of all three.
- A test that builds the main window's model must never reach the real sign-in entry or a real port.
