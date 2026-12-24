# Unit 608, the cold read

Read on LABMACHINE on 2026-12-24, before any change. No radio is on this computer, and no recording made by `Park & record` is either.

## The instruction against the tree

| Claim | Found |
|---|---|
| The gate | Holds: `SHACK_FACTS.md` and `ParkSorter.cs` exist, `CoreHMI.sln` and `MURC.sln` do not. Hamlet confirmed |
| Standard 9.1.0 | `STANDARD: 9.1.0 current`. `CHANGES: none open`, so no process task comes first |
| Next free id HM-DEC-314 | It is |
| `Backed` says only yes or no | True. `CwCheckReadings` knows what each reading said and hands on only the answer |
| No file over 50 MB | Cannot happen as recorded: a piece is five minutes, so a kept file is under 5 MB. The limit is still checked |
| `InTheBackgroundTheyAnswerTheSame` | It pushes one more second of sound than it lets the readings catch up on, so on a busy PC a stall can outlast the ten seconds they are given |

## Where the instruction and the tree do not say the same

| Point | What is done |
|---|---|
| "With their sheets", and "never settings" | A kept recording's sheet carries the radio's state as Hamlet last read it (dial, mode, AGC, meters). It names no person, place or PC. The sheet goes whole; Hamlet's own settings file never does |
| "A night" of 200 MB | Nothing in the tree says where a night ends. Taken as any 24 hours, so a night that is sorted past noon is not two |
| "Strength" | Nothing kept today says how strong a station was. It has to be measured from the recording |
| "One stretch" | A call across two pieces is two files and one entry in `Caught`. It is one row in the index too, and travels whole |
| A row he pressed `Delete` on | Its files go only when the list closes, so sending has to leave it alone from the press, not from the closing |
| "One operator is never in two" | A contact holds two callsigns. A stretch whose operators already stand on different sides is `unknown` |

## How a night can be added without fetching the library

Tried against a repository on this disk: a fetch of depth 1 without file contents brings the list of files only; a commit made on top of
it pushes the new files and nothing else. The working copy is deleted after each sending.

## What it touches that is easy to forget

- The walk in `CallsignPrivacyTests` must cover any new event. Unit 607 forgot its own.
- `CaughtWindow` has a ceiling on its words in `HowMuchTheApplicationSaysTests`.
- Windows' git can ask for a sign-in by a window of its own (`core.askPass`, `SSH_ASKPASS`), whatever `GIT_TERMINAL_PROMPT` says. All three are shut.
- A hook in the PC's own git settings would run on Hamlet's push. It is pointed at an empty folder.
