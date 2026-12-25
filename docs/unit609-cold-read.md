# Unit 609, the cold read

Read on LABMACHINE on 2026-12-25, before any change. Hamlet was not running.

## The instruction against the tree

| Claim | Found |
|---|---|
| The gate | Holds: `SHACK_FACTS.md` and `ParkLibrary.cs` exist, `CoreHMI.sln` and `MURC.sln` do not. Hamlet confirmed |
| Standard 9.1.0 | `STANDARD: 9.1.0 current`. `CHANGES: none open`, so no process task comes first |
| Next free id HM-DEC-315 | It is |
| DeepCW hears nothing under 400, the 0.90 reading nothing under 444 | True, by the bins and by `CanHear` |
| The learned reader prints under a pitch of 450 | True, in `CwEnvelopeDetector.SetPassband`. A turn of the pitch across 450 throws one reader away and starts the other, so letters are lost there today |
| `ParkStrength` takes the quieter of two sides | True. It is not told the CW pitch, so it cannot know where the filter lies |
| Nothing is sent until Stop | True. A session goes only once every piece in it is decided, and while it records one is always open |

## Where the instruction and the tree do not say the same

| Point | What is done |
|---|---|
| "Where the pitch is not known, his setting" on the live screen | With no pitch from the radio DeepCW does not run at all: the sender gate prints. So the setting matters to the recorder only, and is written into each piece |
| "At 700 ... all three readings hear" 450 to 950 | They hear 444 to 960 at 700, so 456 to 960 less the move. The first reading alone hears 400 to 1200 |
| The two recordings | They, and a third session, are in this PC's own folder. They are read and never written to |
| This PC sends to the real library | Its `sent.json` is there. No test and no run of Hamlet here touches that folder |
| The Python reference | `onnxruntime` is not on this PC, and nothing is installed for it. The move is proved in the engine's own tests |

## What it touches that is easy to forget

- The move must come before all three readings, and the check readings must be asked at the pitch they heard, not the one on the air.
- A letter's pitch is taken back by the move that was in force when it was sent, not by the one in force when it prints.
- A pitch turned while recording must close the piece, as a filter turned does, so that a piece has one pitch.
- `CaughtWindow` has a ceiling on its words, and its sentences about sending say "once it is sorted".
