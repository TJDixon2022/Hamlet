# Unit 605, the cold read

Read on LABMACHINE on 2026-12-22, before any change. No radio is on this computer.

## The instruction against the tree

| Claim | Found |
|---|---|
| The gate | Holds: `SHACK_FACTS.md` and `tests\fixtures\deepcw\deepcw-checks.csv` exist, `CoreHMI.sln` and `MURC.sln` do not |
| Standard 8.10.0 waiting | The sync took it: `STANDARD: 8.7.0 -> 8.10.0 updated, pushed to main` |
| The rule is in section 5 of the spec and in `reference.py` | It is. The file also holds letters before the two rules, so the port is compared before them |
| `deepcw-checks.csv` holds the short October recordings | 16 short ones, and also `cw-2026-10-19-141708` (Ken and Bryan) and W1AW piece 2 |
| HM-DEC-309 is free | It is |
| No `rules\` folder | None |
| 278 and 211 tests on the two lines | As unit 604 left them |

Two limits of the rule that the instruction does not name. The network hears 400 to 1200 Hz, and a check reading moves the pitch
with the speed. **Above 960 Hz the 1.25 reading hears nothing, and under about 444 Hz the 0.90 reading hears nothing**, so there
every letter would dim. The radio's CW pitch goes from 300 to 900 Hz, so only a station well off to one side, or a pitch set under
444 Hz, can meet them. Under 450 Hz the learned reader prints and the rule does not apply. Neither limit is tuned for.

## Where a letter is dimmed today, and what reads it

**Decided** in one place for each net: `CwDeepPrinter.Print` and `CwLearnedReader`, both under a probability of one half
(HM-DEC-305). A dimmed letter is `CwConfidence.Low`; the lookup table in `CwRunReader` passes that through.

| Reads it | What it does with a dimmed letter |
|---|---|
| Terminal (`CwTerminalControl`) | Draws it in the uncertain ink; the text is the same |
| Scope (`CwScopeControl`) | Draws the letter over its marks in italic and muted, not bold |
| Training graph (`CwTrainingGraph`) | Keeps the confidence beside the letter |
| Callsign reading (`CallsignResolver`) | **One dimmed letter in a word and the word is never claimed as a callsign** (HM-DEC-073) |
| Contact tracking (`ContactTracker`) | A word with a dimmed letter moves nothing |
| The scan's verdict (`ScanStop`) | Counts solid letters; still stops on a dimmed `CQ` or `DE` |
| The automatic call's stop (`AutoCallAnswers`) | Reads the score, not the dimming, so this unit changes nothing there |
| The scan's ear (`CwCatchEar`) | Keeps the text only |
| `CwDecoder` | Counts it as unsure, on the screen's own counts |
| The `cw_listen` row and the capture sheet | **Nothing.** Neither says how many letters were dimmed or why |
| The scoreboards | Nothing: right, wrong and invented are by the text |

**What the rule changes for callsigns.** A callsign holding one letter the check readings do not back is no longer claimed. That
is the wanted direction for a wrong letter. It also costs a right callsign now and then: the planner measured 3 of 901 right
letters dimmed on real recordings, and 16 of 99 on made calls 5 dB under the noise.

## The before-figures, once each

| Figure | Before |
|---|---|
| The twelve-plus-three | 297: 327 of 353 right, 17 wrong, 13 invented; spaces 87 of 110, 7 added |
| W1AW | 2133: 2141 of 2151, 8 wrong, 0 invented |
| Letters in silences | 11 |
| The first recording | `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA`, 27 of 27 |
| One second of audio, one thread | 0.13 s for both networks (0.128 to 0.136 in three) |
| Wrong letters dimmed on the twelve-plus-three | 0 of 17, unit 604's count |

## How it will be built

Two more `CwDeepReader`s hear the same sound, told its rate is 9/10 and 5/4 of what it is. A letter first passes the quiet rule
and the prosign join exactly as today, then waits in order for its verdict, so what is printed cannot change. In the app the two
readings run on their own background work, never on the audio thread; in the tests they run in step, so a reading comes out the
same every time. A letter waits at most 3 s of audio and then prints as today.
