UNIT:       608 - complete at task 5 of 5 (The recordings' library) - 2026-12-25 02:02
STANDARD:   STANDARD: 9.1.0 current (CHANGES: none open)
TOOLS:      Lizard, Roslynator, AltCover and Stryker.NET ran; Cppcheck not for this code; 527 findings, all answered; nothing owed (`code-check/unit-608.md`)
PHASE GOAL: Hamlet meets the CW requirements
UNIT GOAL:  The Morse a night keeps reaches a private library by itself, with a draft of what was sent
ADVANCED:   yes - recordings of real hands can now be collected in one place; how well Hamlet reads has not changed
NUMBER:     in the proof, 2 of 2 recordings reached a library on this disk, and a second sending added nothing
DRIFT:      0 consecutive units without advance (was 0)

## 1. What Claude did

Unattended, 2026-12-24 16:42 to 2026-12-25 02:02, on LABMACHINE, branch `main`, from `c0e2d254`, gate confirmed. No radio is attached. Nothing keyed, transmitted or opened a serial port, and nothing was sent to a real library, so neither GitHub nor a radio has been part of any test.

| Task | Result |
|---|---|
| 1. Sending | Each sorted session goes by itself; a public address is refused (`f86b1a2c`) |
| 2. A draft of what was sent | Beside every recording, and it says at its top that nobody has checked it (`bb938704`) |
| 3. The index | One row a recording, split by operator (`653ff881`) |
| 4. A night in one line | In `Caught` and in the library (`860dbe43`) |
| 5. Proof, tools, records | The proof (`7249ec83`), the owed check of the recorder and sorter, version 1.13.293 |

**Tests**

| Run | Result | After |
|---|---|---|
| App line | 305 of 305 | |
| Engine line | 378 of 379 in 29 minutes | The one is a new test of mine, `ItsThreadIsWoken`. It waited a minute for a real sending while the tools kept the PC busy. It now needs no sending, takes a second, and passes |

Neither line was run again after that repair, the small tidying the tools asked for in the library, or the last tests (HM-DEC-301). I ran the tests of what had changed by themselves, and they pass.

**`InTheBackgroundTheyAnswerTheSame` no longer depends on how busy the PC is.** It gave the last readings one second by the clock. I made the work slow on purpose and got unit 607's failure; now silence carries the last answers out and the test waits for the work itself.

**The outside tools**

- **All of them finished in the last run, inside the 60 minutes, and nothing is owed.** That includes the check of unit 607's recorder and sorter that was still owed. It took 40 minutes.
- **Stryker makes small faults to see whether a test notices: 871 of 1,339 were caught.** To finish in time that run left out the tests that read real sound or use a real git, so many of the rest are lines those tests hold. Others are log words, or limits where equal is the same. Each has its reason in `code-check/unit-608.md`.
- **None of it was a fault in Hamlet, and none in what is deleted. It found rules without a test, and those that could cost you something now have one:**

| Rule | What could have gone wrong unseen |
|---|---|
| The read-back check before a delete, and a file that is not Hamlet's | Morse deleted without a good copy |
| The half minute of quiet kept each hour | Taken from another place than its name says, with Morse in it |
| The recorder with another sound card | A hole that is not there |
| Its notes beside each piece | Nothing to sort from after a crash |
| The folder full just as the sound stops | Not said |
| A place only the check readings heard | Written twice, or at the wrong second |
| Strength through a narrow filter | A station far stronger than it was |

- **By hand, where Stryker cannot follow the tests or had left them out:** I put in about 35 faults one at a time and took each out again. Five still go unnoticed. Three change nothing, one could change what a draft quotes beside a doubt, and one moves the measured strength by less than the 1.5 dB its test allows. None touches what is kept.
- **Tests run 935 of the 975 changed lines** (the last run, without the slower tests, 844). The rest are mostly the ways out when a disk or git fails partway.

**Decision recorded, HM-DEC-314, in full**

> **The kept Morse of `Park & record` may go to a private GitHub repository of the operator's own, `hamlet-recordings`** (work instruction 608). Tim, 2026-12-24, to the planner's question: "Yes." It covers the stretches kept from the sessions `Park & record` makes, each with its sheet, its letters and a draft of what was sent, and nothing else. It narrows "nothing is uploaded" in HM-DEC-018 for this and for nothing else: telemetry still carries no callsign, no text and no audio. For anybody else the feature does not exist until they give an address of their own. Hamlet asks that address without a login before every sending, and one that anybody can open is refused; it uses the sign-in git already has on that PC and asks for, keeps and writes no token. Once in the library a recording is never changed or deleted by the program, and neither is what the PC holds (HM-DEC-313). The draft says at its top that it is not known to be what was sent. In the index one operator is never in both `train` and `test`, and a stretch with no callsign is in neither until somebody says who it is. The October recordings stay the test and are never trained on.
>
> *Why:* Recordings that stay on the radio's PC cannot be trained on, and carrying them by hand is what Tim is not to do.

**Choices I made where the instruction was silent**

| Choice | Because |
|---|---|
| "A night" of 200 MB is any 24 hours | Nothing says where a night ends, and one sorted past noon would have counted as two |
| The recordings go as they are, not compressed | Compressing needs a new component. At 200 MB a day the library would pass the size GitHub advises within weeks |
| A recording's sheet goes whole | It holds the radio's state (dial, mode, meters) and names no person, place or PC |
| Strength is measured from the recording: the tone over the noise beside it, in decibels | Nothing kept it before. It is not a signal report |
| About one new operator in five is `test`, decided by the callsign alone | The same on any PC |
| Two operators already on different sides make a recording `unknown` | One operator is never on both |
| The groups in a night's line: 10 and 20 dB, 15 and 25 words a minute | The instruction named strength and speed, not the lines between |
| Another address gets everything again | A new library has none of it |

**Read:** `rules\cw.md`, `rules\design.md`, `rules\test.md`, `rules\verify.md`, `AI_CODE_GUARDRAILS.md`, `CLAUDE_CODE.md` from section 6.

## 2. What the owner should expect

- **Nothing is sent until you paste an address.** Until then Hamlet works as before.
- **A sending starts once a session is sorted,** up to 200 MB in any 24 hours, the best-agreed recordings first. The rest goes the next day.
- **With the network or the sign-in missing it waits,** says so in `Caught`, and tries every 15 minutes. Recording goes on.
- **A recording you delete before it is sent never goes.** One already sent stays in the library; delete it there yourself.
- **The drafts contain wrong letters, some of them agreed on by all the readings.** Do not train on them unchecked.
- **An operator from your October recordings could land in `train`.** Those recordings themselves are never used. If you want one kept out, write `test` in that row of `index.csv`; later rows follow it.

## 3. What you should see

**Once, on the radio's PC:**

1. On GitHub, make a repository named `hamlet-recordings` and choose **Private**.
2. Sign in to it once with git on that PC: in a command window type `git ls-remote ` and the repository's address, and finish the sign-in it opens.
3. In Hamlet, CW tab, `Caught`, paste the same address in the `Library` box. The line under it should change to say it is ready, or what is in the way.

![Sending on](assets/unit608-library-on.png)

*On.*

![Sending off](assets/unit608-library-off.png)

*Off, as it is until you paste an address.*

![An address refused](assets/unit608-library-refused.png)

*Refused, because the address is public. All three were made without a radio, from made recordings; the address shown is an example.*

**One night in the library, from the proof:** five minutes of made sound with two calls in it, one strong and one weak.

| File | What it is |
|---|---|
| `recordings/2026-12-24-020000/kept-0001-011.wav`, `.txt`, `.json` | The sound, its sheet and its letters |
| `recordings/2026-12-24-020000/kept-0001-011.draft.txt` | The draft |
| the same four for `kept-0002-036` | The second recording |
| `index.csv` | One row a recording |
| `nights.txt` | One line a session |

The index (`checked_by` is yours to fill):

| recording | seconds | strength | speed | callsigns | agreed | split |
|---|---|---|---|---|---|---|
| `kept-0001-011` | 99.27 | 35.0 dB | 16 WPM | W1AW | 15 of 20 | train |
| `kept-0002-036` | 108.81 | 10.9 dB | 16 WPM | K1ABC | 27 of 31 | train |

The night's line: "Agreement between readings, not letters right: 42 of 51 letters (82%). By strength: 10 to 20 dB 87% of 31, over 20 dB 75% of 20. By speed: 15 to 25 WPM 82% of 51."

A draft:

```
A DRAFT, AND NOT KNOWN TO BE WHAT WAS SENT. It is what Hamlet's readings made of this recording. Nobody has checked it by ear.

recording  kept-0001-011
started    2026-12-24 02:00:11 UTC
readings   one network, three times: the sound as it was, and played at 0.90 and 1.25 times the speed
agreed     15 of 20 letters, which is agreement between readings and not letters right
text       (U) (E) CQ CQ DE W1AW W1AW K (T) (D) (N)
```

It goes on to list each doubt and what every reading said there. Here the doubts are the hiss before and after the call.

**The rest of the proof:** with the network gone it waited and said so; a public address got nothing; a second sending, and one after Hamlet had lost its own list of what was sent, added nothing.

## 4. What's blocking us

Nothing blocks, and there is no question for Tim.

**Limits met and steps not finished**
- Stryker did not finish on the engine in the first two recorded runs: one reached 60 minutes, the other ran low on memory after 56. The third and fourth finished, with fewer tests. It puts its faults into the whole engine, whichever files are asked for, and that slows every test that reads sound. With 120 minutes the slower tests could stay in, so I suggest that limit.
- Claude Code stopped the first tools run when memory ran low, with five workers. I went back to three.
- One separate Stryker run hit my 50-minute limit and left no result. I ran it again with fewer tests.

**Not proved here**
- Nothing has gone to GitHub itself. Only its answers to somebody not signed in were checked, against Hamlet's own public repository. The first real sending is yours.
- The sending uses the git and the sign-in on the radio's PC, which I have not seen.

**Seen and left alone**
- The CW tab still says 723 characters against a limit of 550 (`HowMuchTheApplicationSaysTests`), as before this unit. `Caught` has a limit of its own now, 350, and says 231.

**Suggested next:** your first night with a library, then checking recordings by ear so that some can be trained on.

### Asks still outstanding

Carried unchanged from the work instruction.

- **Unit 587, 2026-10-22:** the IC-7300's CW rise time, the owner's setting and the manual's default. `KeyingEdgeMs` is 4 ms, the default as the author recalls it from `A7292-4EX-6` p. 4-21, not re-read; the owner's setting is on no sheet. Waiting on the owner. The constant sits in `CwColumnFinder`, marked.
- **Unit 575, 2026-10-19:** what could part a hand's letter gaps from his word gaps, since they overlap in length and no line drawn from his dit alone parts every hand. Waiting on the owner. `CwRules.StraddleSplit` sits in the tree, off.
- **Unit 562, 2026-10-08:** what next for the junk before a weak call, given the 0.4 start costs the start of every real call. Waiting on the owner. No change for it sits in the tree.
- **Unit 520, 2026-10-01:** how a mark finds its own tone beside a louder one. Partly answered by unit 524 and by the shadow rule. Still open before a sender stands, and for a sender 50 Hz or nearer.
- **Unit 440's item 1:** MET-COVERAGE counts wrong sure characters. Raised 2026-09-25 and waiting on the owner. No change for it sits in the tree.
- **Unit 440's item 2:** R72 is cited as HM-DEC-175. Raised 2026-09-25 and scheduled as step 8 record work under R80.
- **Unit 487, 2026-09-28:** whether the terminal shows only settled text, at the cost of seconds of lag.
  - The run path, the only path to the screen, already shows only settled text.
  - The ask stands only for the timing-only path.
  - No change for it sits in the tree.
- **Unit 597, 2026-11-05:** a learned letter is dimmed under the net's probability of one half, a line not measured against its errors. Waiting on the owner. The line sits at `CwLearnedReader.cs:526`.
  - Measured this unit (HM-DEC-305): under one half 3 right / 2 wrong, at or over 301 / 11 on the twelve-plus-three. Where the line sits is still the owner's to rule.
