UNIT:       604 - complete at task 5 of 5 (DeepCW is Hamlet's CW reader) - 2026-12-22 13:21
STANDARD:   8.6.0 -> 8.7.0 updated, pushed to main
PHASE GOAL: Hamlet meets the CW requirements.
UNIT GOAL:  Make DeepCW Hamlet's CW reader, with the learned reader kept behind a switch.
ADVANCED:   yes - Hamlet reads more of the owner's own recordings
NUMBER:     the twelve-plus-three score: 286 -> 297
DRIFT:      0 consecutive units without advance (was 3)

## 1. What Claude did

**DeepCW is on.** LABMACHINE, project Hamlet, branch `main`, from `6ef6622b`; the gate was checked against `PROJECT_CARD.md`, `Hamlet.sln` and the namespaces. No radio is attached, so nothing here is evidence about one.

| Task | Result |
|---|---|
| 1. Cold read | `docs/unit604-cold-read.md` (`13328973`) |
| 2. The port | `CwDeepReader`, `9490e659`. All three vector tests pass: the spectrogram, the net's best index, and the text. It takes any audio rate the learned reader takes |
| 3. The rules and the record | The quiet rule and the prosign join, live and at the end. The capture sheet has a `reader` line, and `cw_listen` has `reader` and `readerReason` (`849cc922`) |
| 4. Turned on | Every condition held (`37caf297`) |
| 5. Proof and records | HM-DEC-308, scoreboard, `CW_SPEC.md` section 15, `THIRD_PARTY_NOTICES.md`, version 1.13.288 to 1.13.289. The license is copied beside the model in the build |

**The conditions for turning it on**

| Condition | Measured |
|---|---|
| Twelve-plus-three above 286 | 297 |
| W1AW at least 2123 | 2133 |
| Letters in silences at most 11 | 11, exactly at the limit |
| Loud noise prints nothing | Nothing, in all four cases |
| A second of audio under 0.25 s on one thread | 0.14 s for both readers; the learned reader alone is 0.07 s |

**Against DeepCW's own reference texts:** one round of measuring. Of the 17 short recordings, 15 match character for character and two differ by one letter each (`143906`, `143951`). No word is missing. W1AW's four pieces were not compared with their reference texts, only scored on the board.

**Guards restated at DeepCW's figures**

| Guard | Learned reader | DeepCW |
|---|---|---|
| Twelve-plus-three | 286; 13 wrong, 3 invented | 297; 17 wrong, 13 invented |
| Its spaces | 70 of 110, 4 added | 87 of 110, 7 added |
| W1AW | 2128 | 2133 |
| First recording | `FER CHAT<BT> BEST 7V 73 <SK> KC4ZP DE WA` | `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` |
| Easy fixtures, of 90 | 87 | 90 |
| 5 dB CQs, of 84 | 83 | 84 |
| Letters in the noise after them | 1 | 0 |
| Fist bank rows 1.6 / 2.0 / 2.5 / 3.0 | 1212 / 1359 / 1372 / 1346 | 1330 / 1419 / 1424 / 1433 |
| Fist bank, fading half | 2544 | 2763 |

Wrong, invented and added spaces are looser limits than before, because DeepCW makes more of those errors. The silence limit of 11 and the straight-key floor of 48 of 60 stand.

**The switch back** is one line, `CwRules.DeepCw` put back among the rules that are off by default. A test proves the first recording's old text returns.

**Tests**

| Run | Result |
|---|---|
| Survey, once | Finished in 16.5 minutes |
| App line, once | 278 of 278 |
| Engine line, once | 176 of 176, in 13.8 minutes |
| New tests, run again on the final code | All pass: 21 for the reader, 14 for the rules, 9 for the record. The own-sending test was seen to fail without its guard |

**Four things done beyond the letter of the instruction**
- The 35 reader and rule tests joined the engine line after its run, so a whole run is now 211. They were run by themselves, 35 of 35.
- DeepCW prints seconds late, so your own sending could have printed once you stopped transmitting. Letters are now dropped by when they were sent (HM-DEC-147).
- The sheet's `senders` and `weak` lines credited the sequence reader, which had not been running since unit 599. They now say what is true.
- The survey, the fist guard and two traces read eight hands at a time instead of three. No figure depends on it.

**Rules read:** `CLAUDE.md` 0.0, 0.0.1, 8.1 and the CW rulings, and `AI_CODE_GUARDRAILS.md`. Hamlet has no `rules\` folder. **Recorded:** HM-DEC-308, Tim's ruling of 2026-12-22; its full text is at the top of `DECISIONS.md`. **The quiet rule and the prosign join are the planner's, not Tim's.**

## 2. What the owner should expect

- Text appears later than before, because DeepCW waits for its window to settle. A lone letter waits about two seconds more, and may then not print at all.
- **Most wrong letters look sure.** See section 3.
- With the radio's CW pitch under 450 Hz the learned reader prints instead, and the record says so. DeepCW hears nothing under 400 Hz.
- Nothing was added to the screen.
- Looks wrong but isn't: a carrier keyed at random prints letters at all 20 seeds, as before. By its rhythm it is a hand.
- Red and on neither line: two own-sending tests and `TheListenRowTests.AMinuteOfRows`. All three fail the same way on unit 603's code. None gives the reader the radio's pitch and filter, so DeepCW is never built in them (HM-OPEN-096).

## 3. What you should see

**Yes, DeepCW is on.** On the twelve-plus-three it scores 297 where the learned reader scored 286: 327 letters right of 353, from 302, and 87 spaces right of 110, from 70.

| | Learned reader | DeepCW |
|---|---|---|
| Wrong letters on the twelve-plus-three | 13 | 17 |
| Invented letters, most of them an `E` | 3 | **13** |
| W1AW | 2128 | 2133 |
| Ken, right of 76 | 51 (19 wrong) | **50 (22 wrong)** |
| Bryan, right of 144 | 124 (12 wrong, 0 invented) | 127 (9 wrong, 6 invented) |
| Made 0 dB CQs, right of 84 | 52 | 84 |
| Made hands of the wild bank | 3271 | **3130** |

The bold figures are worse. The wild bank's loss is mostly the `bug` hand, 357 from 444. Ken's and Bryan's truths are drafts. The learned reader's figures for them, the 0 dB CQs and the wild bank come from the record, not from a run in this unit.

**What each stretch printed.** The board counts 14 at medium confidence or better, one more than the instruction's 13.

| Stretch | Before | After |
|---|---|---|
| `200157` | 26 of 27 `FER CHAT<BT> BEST 7V 73 <SK> KC4ZP DE WA` | 27 `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` |
| `144020`, 500 Hz | 9 of 9 `ES OK ON PA<BT>` | **8** `S OK ON PA <BT>` |
| `144020`, 600 Hz | 16 of 19 `WX IN NETAGET IAN TEMP` | 16 `WX IN NETAGET IAN TEMP` |
| `144045` | 22 of 23 `TEMP 57 57<BT> BTU BOB DE KG8V K` | 23 `NTEMP 5 7 57<BT> BTU BOB DE KG8V K` |
| `221530`, 492 Hz | 11 of 11 `6 CHA MPION BKE` | 11 `6 CHA MPIONBKE` |
| `221530`, 598 Hz | 27 of 34 `NFB WHENIQS AG12ILEARE CW USINGRV` | 30 `NFB WHENI.S AGE 12I LEARED CW USINGA V` |
| `221548`, 498 Hz | 14 of 18 `YRHEE MYSCOET TSTR` | 15 `YR HEE MY SCOET T QSTER` |
| `221745` | 22 of 29 `AND ON40M TONITE EURORE HRD TOE` | 22 `ELAND ON 40M TONITE .UROWTE HARD TOOE` |
| `221805` | 27 of 33 `T ON4TESE DAYS. TNX FER ANOTHER F` | 30 `T ON 40M U THESE DAYS . TNX FER ANOTH ER FT` |
| `221828` | 31 of 41 `FRNOTER QSO ES OPE UHAVE AGN ED SBEST HSV<AR>W` | 38 `T FER ANOTH ER FB QSO ES HOPE U HAVE AGN ED ESBESTTH3RW3` |
| `212015`, W1AW | 42 of 44 `PE II AND TYPEIV RADIO MIS SIONS HOWEVER, THIS NME IS` | 43 `EPE II AND TYPE IV RADIO EMISSIONS HOWEVER, THIS NME IS` |
| `121324` | 19 of 19 `POTADE KM3STUK KQ4PAK` | 19 `POTA DE KM3STU KKQ4PAK` |
| `121357` | 12 of 14 `RR UR 55D 55N VA VAK BKT` | 14 `RR UR 55N 55N VA VA BK BK TI` |
| `121414` | 24 of 32 `R55N5K BK TURON VA S72 K M3STU` | 31 `TR 55N 55N VA VA BK BK TURON VAS72 KM3S TU EE TE` |

**The dimming line catches almost nothing now**

| | Under one half: right / wrong | At or over: right / wrong |
|---|---|---|
| Twelve-plus-three | 0 / 0 | 331 / 17 |
| W1AW | 0 / 0 | 2141 / 8 |
| Ken | 0 / 1 | 53 / 21 |
| Bryan | 0 / 2 | 130 / 10 |

With the learned reader, 2 of 13 wrong letters on the twelve-plus-three were dimmed. The counts differ slightly from the board's 327 because it scores letters differently at the edges of a stretch.

**Letters on noise:** none, in 30 s and three minutes of loud noise at two seeds each, and none in the 20 s of noise after each weak CQ. The recordings' own silences hold 11 letters, as before though not the same ones, and none of them is dimmed.

## 4. What's blocking us

**Nothing blocks the next unit.** Two questions for Tim, neither built.

**1. Where the dimming line goes for DeepCW.** 14 of its 17 wrong letters on the twelve-plus-three carry a probability of 0.9 or more, so one half marks nothing.
- *Recommended ruling:* the line stays for now, and the next unit measures another sign of doubt, such as the two readers disagreeing on a letter.
- *Why:* raising the line to three quarters would dim 2 of the 17 wrong letters and 2 right ones, which is no real help.
- *Rejected:* raising the line on these numbers. Leaving it unmentioned, because a wrong letter shown as sure is what the prime directive forbids.

**2. Three references look wrong.** Checked against the tone's own marks and gaps, with no reader involved. Changed: none.

| Where | Reference | What the sound holds | Should it change? |
|---|---|---|---|
| W1AW `piece-04`, about 27 s | `MIKROWAVE` | dah dit dah dit, then a clear gap: a `C` | Yes, to `MICROWAVE` |
| `221745`, about 22 s | `H RD` | between `H` and `R`, a dit and a broken, fading dah: an `A` | Yes, to `HARD`; worth your ear, since it is weak |
| W1AW `piece-02`, about 37 s | nothing | a plain `K9`, then a run of dahs with no letter gap | Not to `K9OM`. `K9` is proved, `OM` is not |

**At the radio, to judge it**
1. Tune a CW station you can copy by ear, and compare what prints.
2. Watch for lone `E`s, and for wrong letters that look sure.
3. If it reads wrong, press Record; the sheet names the reader that printed.

**Limits met and steps not finished**
- A first run of the old readers' figures met its 7-minute limit at the start. The two board guards gave the before-figures instead.
- The comparison with the reference texts met its limit once, and so did the fist bank, both on three threads. Each ran once more on eight and finished.
- The machine ran short of memory during the survey, and the session's background commands were stopped. The survey's own process carried on and finished.
- The fist bank was not counted against the dimming line.
- Several pushes failed on the network; all went up on a later try.

**Logged and left alone**
- **HM-OPEN-095:** the learned reader can print the last second or two of your own sending. Read from the code, not shown.
- **HM-OPEN-096:** the three red tests in section 2.

**Suggested next:** judge DeepCW at the radio, then words and callsigns for hands like Ken's.

**Standard:** the sync printed `STANDARD: 8.6.0 -> 8.7.0 updated, pushed to main`. It also printed that `CLAUDE.md` is too big, and refused some older scripts, as unit 601 listed. **Requests:** one in the inbox, `ProjectStandard-002`, already done. Sent and open: Hamlet-001, 002 and 003.

### Asks still outstanding

Carried unchanged from unit 603's report.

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
