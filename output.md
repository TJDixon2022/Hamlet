UNIT:       605 - complete at task 5 of 5 (Hamlet shows which letters to doubt) - 2026-12-22 19:44
STANDARD:   8.7.0 -> 8.10.0 updated, pushed to main
PHASE GOAL: Hamlet meets the CW requirements.
UNIT GOAL:  A letter Hamlet should doubt is shown dimmed, and the references are checked against the sound
ADVANCED:   yes - wrong letters that looked sure now show as doubtful, some of them
NUMBER:     wrong letters dimmed on the twelve-plus-three: 0 of 17 -> 3 of 17 (2 of 16 once a reference was corrected)
DRIFT:      0 consecutive units without advance (was 0)

## 1. What Claude did

**The check readings are on, and dim some of the letters Hamlet should doubt.** LABMACHINE, project Hamlet, branch `main`, from `137b99f0`; the gate was checked against `SHACK_FACTS.md`, `PROJECT_CARD.md`, `Hamlet.sln` and the namespaces. No radio is attached, so nothing here is evidence about one.

**One thing to know first: the bar for turning it on was met by one letter that has since changed sides.** The bar was at least 3 wrong letters dimmed and at most 6 right. Task 3 measured 3 and 0, so it went on. Task 4 then corrected `H RD` to `HARD`, as ordered, and the dimmed `A` it had lacked became a right letter: 2 and 1. I left it on because the instruction tests before it corrects. If you or the planner read the bar the other way, turning it off is one line: add `CheckReadings` to `CwRules.OffByDefault`.

| Task | Result |
|---|---|
| 1. Process change and trace | PC-001 done and recorded: `status.ps1` writes every status (`12c1a19f`). `docs/unit605-cold-read.md` says where dimming is decided and what reads it (`91ca3217`) |
| 2. The check readings | `CwCheckReadings`, `402e10d8`. Against `deepcw-checks.csv`: 5 of 586 letters differ, 23 allowed |
| 3. The screen and the record | On (`55775c72`). The capture sheets have a `dimmed` line; `cw_listen` counts letters dimmed and names the rule |
| 4. The references | Two corrected; 30 other letters checked by sound in `docs/unit605-references.md` (`1679d373`) |
| 5. Proof and records | HM-DEC-309, scoreboard, `CW_SPEC.md` section 15, HM-OPEN-097 and 098, version 1.13.289 to 1.13.290 (`ed076b45`) |

**The conditions for turning it on**

| Condition | Measured |
|---|---|
| Dims at least 3 letters the board calls wrong | 3 before the correction, 2 after |
| Dims at most 6 it calls right | 0 before, 1 after |
| No letter or space printed changes | None, on 21 recordings read with it on and off |
| A second of audio under 0.35 s on one thread | 0.24 s, everything together; 0.12 s without it |

**The five letters that differ from the reference file**

| Recording | Second | Difference |
|---|---|---|
| `143906` | 2.73 | `N` not read |
| `143951` | 19.53 | `I` read where the file has `E` (counts as two) |
| `221828` | 29.82 | `3` backed; the file says not |
| `212015` | 23.79 | a `,` the file does not have |

**Guards restated**, for the references and not for Hamlet

| Guard | Before | After |
|---|---|---|
| Twelve-plus-three | 297; 327 of 353, 17 wrong, 13 invented | 300; 329 of 354, 16 wrong, 13 invented |
| Its spaces | 87 of 110, 7 added | 87 of 109, 7 added |
| W1AW | 2133; 8 wrong | 2135; 7 wrong |

**Tests**

| Run | Result |
|---|---|
| Survey, once | Finished in 20 minutes. Apart from the two corrected references, no figure in it differs from unit 604's, on any recording |
| App line, once | 277 of 278. The one failure was this unit's: the new `cw_check_readings` event was missing from the test that proves no event can carry a callsign. Added (`8249746c`), and that test class now passes; the line was not run again |
| Engine line, once | **219 of 221**, in 15 minutes. The two failures are this unit's own timing tests; see section 4 |
| New record tests, on neither line | All pass: 17 in `TheRecordNamesTheReaderTests` and its neighbour |

**Done beyond the letter of the instruction**
- The scan's own ear does not run the check readings, because it keeps only the text.
- The sheet's letter counts stood at zero while a network printed. They now count.
- The tests' keying map reads three pitches at a time instead of one per core. It had run out of memory. No figure depends on it.

**Rules read:** `CLAUDE.md` 0.0, 0.0.1 and 8.1, the CW rulings, and `AI_CODE_GUARDRAILS.md`. Hamlet has no `rules\` folder. **Recorded:** HM-DEC-309. It says the planner put the rule to Tim with its figures and told him that starting this unit is his yes; its full text is at the top of `DECISIONS.md`.

## 2. What the owner should expect

- Some letters now print dimmed, in the look dimmed letters already had. Nothing was added to the screen.
- Letters appear about half a second later: 0.5 s in the middle case, 1.75 s at most.
- With the radio's CW pitch under 450 Hz the learned reader prints and dims as before.
- **A station more than about 960 Hz up in the audio prints with every letter dimmed**, because the faster check reading cannot hear it. The same happens under about 444 Hz.
- If the PC cannot keep up, letters print undimmed as before, and the record says so once.
- Looks wrong but isn't: a carrier keyed at random prints letters at all 20 seeds, as before.
- Red before this unit and still red, on neither line: seven app tests (HM-OPEN-097), besides the five already logged.

## 3. What you should see

**Does Hamlet now dim the letters it should doubt? Some of them.** When it dims a letter it is usually right to, but most wrong letters still look sure.

| | Before: wrong / right dimmed | After: wrong / right dimmed | Wrong letters in all |
|---|---|---|---|
| Twelve-plus-three | 0 / 0 | 3 / 0; **2 / 1** with `HARD` corrected | 17; 16 corrected |
| Ken | 1 / 0 | 8 / 3 | 22 |
| Bryan | 2 / 0 | 4 / 0 | 9, and 6 invented |
| W1AW | 0 / 0 | 1 / 0 | 7 |

Of the 11 letters printed in the recordings' silences, 1 is dimmed. Ken's and Bryan's truths are drafts. The before column is unit 604's count.

**Each hand stretch as it prints**, dimmed letters in brackets

| Stretch | Prints |
|---|---|
| `200157` | `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` |
| `143906`, no reference | `T 7[E]R[B]W[G][2]FUVEE QSY QSYDEWB2FUVEEE` |
| `143951`, low | `O WAE E[I][I]EU[R] [K] U AGNS` |
| `144020`, 500 Hz | `S OK ON PA <BT>` |
| `144020`, 600 Hz | `WX IN NETAGET IAN TEMP` |
| `144045` | `NTEMP 5 7 57<BT> BTU BOB DE KG8V K` |
| `221502`, low | `ID OF ITS OWN HEE BK BK WHATBUGA[A] EU USING? ITH A 66 K` |
| `221530`, 492 Hz | `6 CHA MPIONBKE` |
| `221530`, 598 Hz | `NFB WHENI[.]S AGE 12I LEARED CW USINGA V` |
| `221548`, 598 Hz, low | `E2I LEARED CW USINGA V BPLX Z EP[H]` |
| `221548`, 498 Hz | `YR HEE MY SCOET T QSTER` |
| `221745` | `ELAND ON 40M TONITE .UROWTE H[A]RD TOOE` |
| `221805` | `T ON 40M [U] THESE DAYS . TNX FER ANOTH ER FT` |
| `221828` | `T FER ANOTH ER FB QSO ES HOPE U HAVE AGN ED ESBESTTH3RW3` |
| `221851`, low | `IBESTTH3RW2LCQ DE NA8S BK` |
| `121324` | `POTA DE KM3STU KKQ4PAK` |
| `121357` | `RR UR 55N 55N VA VA BK BK TI` |
| `121414` | `TR 55N 55N VA VA BK BK TURON VAS72 KM3S TU EE TE` |
| Ken | `UF N[C]ALLBT WWNST SI89 58N [X]THI I NWKENSINGTON ,P[T] PA NRPITT[S]NIURGH TU NAME [T]U KEN [K]EN UGV [?].K[X]2UZ[W] T[E]EN[3]A[N]S [U] N3AFS DE KB2UZY / M` |
| Bryan | `LLO GM KEN NICE TO MEET UES TNXFER RPRT UR [M][E]579 57N LIL QSB [S]AM IN MOBILE STN TUWY NAME BRYAN BRYANS Q TH IS I CHICOP E , MA CHICOP E E M[W] MA PARKED IN MY MOBILE BT SO BTU KEN N3AFS DE KB2UZY/ M K R D` |

**The references against the sound:** of 30 disputed letters, the reference is wrong on 13, the reader on 6, and the sound cannot tell on 11. If all 13 were taken the board would read 320, from 300: 343 of 363 right, 10 wrong, 13 invented. The message on commit `1679d373` says 14 and 10; the table is right.

**What changes for callsigns:** a callsign holding a dimmed letter is not claimed. A wrong letter now stops a false claim more often, and a doubted right letter will now and then stop a true one. Both hands' `KB2UZY` shows the limit: the last letter should be `K`, and it is not dimmed either time.

## 4. What's blocking us

**The next unit needs memory freed on LABMACHINE first:** restart it. Otherwise nothing blocks. One question for Tim.

**1. Shall these six references be changed?** One yes takes all of them. Changed so far: none.

| Recording | Now | Recommended | What the sound holds |
|---|---|---|---|
| `144020`, 600 Hz | `IUN` | `IAN` | +120 -45 +285: a dit and a dah |
| `221548`, 498 Hz | `SCOUT MASTER` | `SCOET T MASTER` | +70 -105 +185, then +190 alone. He meant SCOUT; this is what he sent |
| `221745` | `DAND`, `EUR EE` | `LAND`, `EURO EE` | L: +40 -25 +220 -40 +80 -25 +100. O: +215 -45 +215 -20 +255 |
| `221805` | `40T` | `40M` | +490, twice his dah, with a dip at its middle |
| `121357` | `55N 55N ... BK BK` | `RR UR 55N 55N ... BK BK T` | R +90 -55 +225 -60 +85; R +80 -65 +215 -60 +85; U +85 -60 +85 -60 +220; R +85 -55 +225 -60 +85; T +165 |
| `121414` | `... KM3STU` | `... KM3STU EE` | +65, then +60 alone 175 ms later: a sign-off |

`+` is key down and `-` key up, in milliseconds.
- *Recommended:* yes. The board would then stop charging Hamlet for letters that were sent.
- *Weakest of the six:* `40M`, since the two dahs run together, and `SCOET T`, which scores what was sent and not what was meant.

**Limits met and steps not finished**
- **LABMACHINE is short of memory.** McAfee's firewall process, `mc-fw-host`, grew from 21 to 23 GB during the unit and left under 1 GB by the end. Test runs and builds ran out of memory several times, and at the end none would build. I did not touch that process; restarting the PC would probably free it, and **the next unit needs that first**. Another project's tests were also running here.
- The first read of Ken and Bryan failed that way twice, and was done after the keying map was changed.
- **Two of this unit's tests are not repaired on `main`.** `ReadingsThatFailHoldNothingUp` and `InTheBackgroundTheyAnswerTheSame` failed in the engine line and passed by themselves on the same code, 10 of 10 in their class. They push sound far faster than a radio does, and beside other tests the background work fell behind. I found no fault in Hamlet.
- The repair is written but was never compiled, because no build would run in the memory left. I waited 25 minutes for room and stopped at that limit. It is in `docs/unit605-timing-tests.patch`, logged as HM-OPEN-098, for the next unit.
- Apart from that, everything on `main` was built and tested. The final build was `8249746c`'s, with no warnings.

**Logged and left alone:** HM-OPEN-098, above, and HM-OPEN-097, seven app tests that never set the radio's pitch, so nothing prints in them. They fail the same way on `137b99f0`.

**Suggested next:** apply the saved patch, hear the dimming at the radio, then the wrong letters that are still bright.

**Standard:** the sync printed `STANDARD: 8.7.0 -> 8.10.0 updated, pushed to main`, and that `CLAUDE.md` is too big. **Requests:** two in the inbox, `ProjectStandard-002` and `-003`. Sent and open: Hamlet-001, 002 and 003.

### Asks still outstanding

Carried unchanged from unit 604's report.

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
