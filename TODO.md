# To do: Hamlet

Tim's phases with the items under each, and his one-off tasks. Written by `tools\standard\todo.ps1`, never by hand
(STD-DEC-036). He says a thing is done in any chat of the project. Never a key, password or token here.

PROJECT: Hamlet
OPEN: 4
UPDATED: 2026-12-25T23:26:46-05:00

## P-1 [OPEN] Get CW up to 80%

GOAL: CW reads at 80%, whether it is computer-generated Morse code or Morse code in the wild

| Id | State | Who | Since | Due | Where | What | How | Closed |
|---|---|---|---|---|---|---|---|---|
| T-002 | OPEN | Claude | 2026-12-24 | - | - | Analyze the recordings | - | - |
| T-003 | OPEN | Claude | 2026-12-24 | - | - | Add the recordings to the library | - | - |
| T-005 | OPEN | Tim | 2026-12-24 | - | - | Say how CW reads on the air with the new reader | Tune to a live Morse station for a few minutes, then tell the Hamlet chat what looked right and what looked wrong. A Record press saves the last seconds. | - |
| T-010 | OPEN | Claude | 2026-12-25 | - | - | Build the measure, keep a minute every half hour, and record with nothing but the radio turned on: unit 610 | - | - |
| T-001 | DONE | Tim | 2026-12-24 | - | - | Turn on recording mode | Get the latest Hamlet on the radio's PC. On the CW tab tune to a busy Morse spot, press Park & record, and leave Hamlet running overnight. In the morning press Stop recording, then Caught. | 2026-12-25, recording since 15:26 on 2026-12-25 |
| T-007 | DONE | Tim | 2026-12-24 | - | - | Make the private repository for the recordings | 1. Open https://github.com/new?name=hamlet-recordings&visibility=private, check it says Private, press Create repository. 2. On the radio's PC, in PowerShell: git ls-remote https://github.com/TJDixon2022/hamlet-recordings and finish the sign-in it opens. 3. In Hamlet: CW tab, Caught, paste https://github.com/TJDixon2022/hamlet-recordings in the Library box; the line under it should say it is ready. | 2026-12-25, the library is private and holds its first 2 recordings |
| T-008 | DONE | Claude | 2026-12-24 | - | - | Build the library that collects the recordings: unit 608 | - | 2026-12-25, unit 608 |
| T-004 | DONE | Claude | 2026-12-24 | - | - | Build the recording mode: unit 607, Park & record | - | 2026-12-24, Park & record is built, unit 607 |
| T-006 | DROPPED | Claude | 2026-12-24 | - | - | Teach Hamlet callsigns and common phrases, so rough hands read better | - | 2026-12-24, measured 2026-12-24: weighing readings by words and callsigns did not lower the errors; real recordings come first |

## One-offs

| Id | State | Who | Since | Due | Where | What | How | Closed |
|---|---|---|---|---|---|---|---|---|
| T-009 | DROPPED | Tim | 2026-12-24 | - | the radio's PC | Give Hamlet's recordings a private home | On GitHub make a repository named hamlet-recordings and choose Private. On the radio's PC, sign in to it once with git. In Hamlet: CW tab, Caught, paste its address under Library. The steps are in section 3 of output.md, unit 608. | 2026-12-25, same as T-007, which now has all three steps |
