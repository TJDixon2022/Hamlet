# Unit 607, the cold read

Read on LABMACHINE on 2026-12-24, before any change. No radio is on this computer.

## The instruction against the tree

| Claim | Found |
|---|---|
| The gate | Holds: `SHACK_FACTS.md` and `rules\cw.md` exist, `CoreHMI.sln` and `MURC.sln` do not. Hamlet confirmed |
| Standard 9.1.0 waiting | The sync took it: `STANDARD: 9.0.0 -> 9.1.0 updated, pushed to main`. `CHANGES: none open`, so no process task comes first |
| Next free id HM-DEC-313 | It is |
| An ordinary contact is never saved | True: `CwAutoCapture` writes W1AW's sessions and the trouble ring, nothing else |
| Nothing keeps the PC awake | True: no power call anywhere in `src` |
| The planner's figures, taken in Python | Not checked by Hamlet's own reader yet. The sorter's tests do it, noise included |
| "centre" in `CwSenderGate.cs` | Two of the hits are in text the capture sheet prints; the rest are comments |
| The dummy-load sentence | At `MainWindow.axaml:1291`, as said |

## What the reused parts do not do yet

| Part | What is missing |
|---|---|
| `ContinuousCapture` | It cannot end a piece early and carry on. A moved dial needs that. It ignores an audio clock that runs backward, which a reopened sound card's does |
| `CaptureFeed` | It drains only into a `ContinuousCapture`, at the sound card's own rate. 8 kHz needs a step between |
| `WavPieceWriter` | A piece cut off by a crash has a header that says no samples. `WavAudio.Read` believes the header, so such a piece must be read by its file's length |
| `AutoCaptureDisk` | It makes room by deleting the oldest. The new folder must never do that, so it has a keeper of its own |
| `CwCheckReadings` | In step, not in the background, it never falls behind and never gives up. The sorter uses it that way |

## What else the mode touches

- **A minimized window stops the radio being polled** (`SetWindowVisible`). The dial, the mode and the transmit state would go stale overnight, so polling stays on while recording is on.
- **The scan's last line stays in the header's cell** and hides the capture's line. It is cleared when recording starts.
- **Reopening the sound card clears the terminal** by way of `StopDecoding`. A retry must not (HM-DEC-192).
- **A second Hamlet on the same PC** would sort the first one's pieces. The parked folder is held by one Hamlet at a time.

## Choices made where the instruction is silent

| Question | Chosen, and why |
|---|---|
| Which 30-second windows | Any, not only those on a grid: a window may begin at any backed letter. A call across a grid line would be lost by a grid |
| A call across two pieces | The reader carries on from one piece to the next, and a piece is decided once the minute after it is read |
| The radio's mode is not known | Recording goes on as it was: not knowing is not "outside CW" |
| The training radio | Not recorded: it is not somebody's sending |
