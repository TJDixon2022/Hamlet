# The CW scoreboard

**The owner's recordings are the yardstick** (work instruction 534, HM-DEC-238). The owner, 2026-10-03: *"Right now we
suck."* And: *"I want to run it against all the recordings that we've done over the last two days."*

`TheRecordingsScoreboardTests.TheRecordingsScoreboard` reads the owner's twelve recordings in
`tests\fixtures\cw\captured\` through the live path, as the app wires it (the detector, the sender's window, the gate and
the reader), at the radio's state from each recording's own sheet. It then scores what printed against the web session's
references.

- **A stretch's score:** the reference's letters read right, spaces ignored, by the scorer's edit distance with free ends.
  A prosign counts as one letter. A printed letter belongs to the stretch of its recording nearest its pitch, within
  60 Hz and within a second of the stretch's span.
- **The total:** the sum over every stretch of confidence `medium` or better. `low` stretches are scored and reported but
  not totalled; `none` is reported only.
- **Two hard limits, whatever the score:**
  - loud noise, 30 s and three minutes at two seeds each, prints nothing;
  - `cw-2026-10-02-200157` reads `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA`.
- **The carrier limit, restated** (the owner's ruling on HM-DEC-285, 2026-10-20): the carrier keyed at random at twenty seeds prints at no more than two, 5195 and 5207 as measured with the short dah on; a steady carrier prints at none. A carrier keyed at random from 30 to 300 ms makes dits and dahs that stand like a hand's by timing, and the short dah's five conditions leave no margin between them. The easy receiver fixtures' bar is 77 of 90.
- **The strays bar, restated** (work instruction 572, HM-DEC-276): no capture above the owner's line of six lone one- or two-element words per 10 s; the summed figure over the 65 old captures is reported beside the board, not a condition. It was 21.9 summed at the handover's ship, and the survey prints it.
- **The references are not certain.** They were read offline with thresholds set by hand per station. A unit is better if
  the total rises.

**Every later unit appends a row** to the totals table and adds its own stretch table below the others.

## Totals

| unit | date | total (medium or better) | hard limits | what changed | spaces right (medium or better) |
|---|---|---|---|---|---|
| 534 baseline | 2026-10-03 | 169 of 240 | hold | before any change; tag `before-scoreboard` | not scored |
| 534 after | 2026-10-03 | 185 of 240 | hold | thirteen shape-side rules removed, each measured (see below); tag `before-scoreboard` holds them | not scored |
| 535 task 1 | 2026-10-04 | 185 of 240 | hold | the light reads the gate: green only while a sender is printed or qualified and waiting; display only, the reading unchanged | not scored |
| 535 task 2 | 2026-10-04 | 185 of 240 | carrier limit red: 2 of 5 seeds print | a carrier keyed at random added as a third hard limit; no rule found closes it without lowering the total, so none shipped (best: two kinds held over the last ten marks, each kind recurring, 185 and 2 of 20 seeds still printing) | not scored |
| 535 task 3, before the correction | 2026-10-04 | 185 of 240 | carrier limit red | the yardstick as it was | not scored |
| 535 task 3, after the correction | 2026-10-04 | 185 of 244 | carrier limit red | two references corrected, not Hamlet: the sign-off of 221828 and 221851 reads 73 <AR> W2L where the web session wrote EEV CW; 221828 gains 4 reference letters and reads 26 of 41 | not scored |
| 535 task 4 | 2026-10-04 | 205 of 244 | carrier limit red, as before | a mark is not dropped as the last one read again unless it overlaps it or is itself a piece under half a dit: the F of FER keeps its second dit on heavy keying, and FER reads | not scored |
| 536 task 1 | 2026-10-04 | 205 of 244 | carrier limit red: 1 of 5 seeds print (2 of 20 in the test) | a sender qualifies only on two kinds held over its last ten marks, each kind recurring | not scored |
| 536 task 2 | 2026-10-04 | 205 of 244 | carrier limit red: 1 of 5 seeds print (1 of 20 in the test) | and its gaps fall into kinds: a clean jump of √3 among the nine gaps, at least two either side | not scored |
| 537 | 2026-10-04 | 205 of 244 | carrier limit red: 1 of 5, as before | the cleanup: the repo, the capture sheet and three reds; nothing that reads was changed, and the scoreboard read 205 after every task | not scored |
| 538 task 1 | 2026-10-04 | 205 of 244 | carrier limit red: 1 of 5, as before | the scoreboard scores spaces: printed letters aligned to the reference letter by letter, and each reference boundary read between the letters aligned either side; nothing that reads was changed | **54 of 77**, 6 added |
| 538 task 2 | 2026-10-04 | 206 of 244 | carrier limit red: 1 of 5, as before | a word line is where the sender's own letter and word gaps cross: where they show no clean jump they are split in two where they overlap, and the line is the equal-error point given each cluster's centre and spread | **58 of 77**, 4 added |
| 538 task 3 | 2026-10-04 | 206 of 244 | carrier limit red: 1 of 5, as before | the sender who spaced its letters: on 221530 at 598 Hz a wide word cluster pulled the spread-count boundary to 160 ms, under letter gaps to 171; at the crossing (task 2's rule, shipped with it) the line is 241 ms and no space is added, at the cost of two real spaces there (7 to 5 of 12); no further change | **58 of 77**, 4 added |

## Stretches at the baseline (unit 534, before any change)

| recording | pitch | stretch | confidence | reference | printed | right |
|---|---|---|---|---|---|---|
| `cw-2026-10-02-200157` | 662.8 | 0-30 s | verified | `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` | `FERCHAT<BT>BEST7V73<SK>KC4ZGPDEWA` | 27 of 27 |
| `cw-2026-10-03-143906` | 514.2 | 0-30 s | none | `` | `` | 0 of 0 |
| `cw-2026-10-03-143951` | 499.5 | 14.5-30 s | low | `O WAEIIEURD U AGN ES` | `` | 0 of 16 |
| `cw-2026-10-03-144020` | 499.5 | 0-12.5 s | medium | `ES OK ON PA <BT>` | `ESOKONPA<BT>` | 9 of 9 |
| `cw-2026-10-03-144020` | 599.9 | 9.5-30 s | medium | `WX IN NETAGIT IUN TEMP E` | `WXINNETAGITIENTEMP` | 17 of 19 |
| `cw-2026-10-03-144045` | 599.9 | 0-30 s | high | `N TEMP 57 57<BT> BTU BOB DE KG8V K` | `NTEMP5757<BT>BTUBOBD` | 17 of 23 |
| `cw-2026-10-03-221502` | 491.5 | 0-30 s | low | `ED OF ITS OWN HEE BK BK WHAT BUG AE US E ENIE EE ITS A 66 K` | `EDOFITSOWNHEENEKESKESITHAHDEN` | 20 of 42 |
| `cw-2026-10-03-221530` | 491.5 | 0-9.5 s | medium | `6 CHAMPION BK` | `BCSAMENION` | 5 of 11 |
| `cw-2026-10-03-221530` | 598.4 | 9-30 s | medium | `EN FB WHEN I WAS AGE 12 I LEARNED CW USING A V` | `IIESMHENI■SAGE12ILE<AR>EDCWUSINGAV` | 25 of 34 |
| `cw-2026-10-03-221548` | 597.7 | 0-18.5 s | low | `2 I LEARNED CW USING A V BPLX Z EPS` | `IMRIUSINGAVBPLXZEPS` | 17 of 26 |
| `cw-2026-10-03-221548` | 498.0 | 18-30 s | medium | `YRHEE MY SCOUT MASTER` | `EYRHSCOMASTEN` | 11 of 18 |
| `cw-2026-10-03-221745` | 501.7 | 0-28 s | medium | `E E DAND ON 40M TONITE . EUR EE H RD TOO` | `IANDTMN4MEMMTONI` | 8 of 29 |
| `cw-2026-10-03-221805` | 601.3 | 5-30 s | medium | `ET ON 40T S THESE DAYS . TNX FER ANOTHER FT` | `MEUMTTSTHESEDAYI.TNXENERANOTHERF` | 24 of 33 |
| `cw-2026-10-03-221828` | 601.3 | 0-30 s | medium | `FER ANOTHER FB QSO ES HOPE U HAVE AGN ED ES BEST` | `ENERANOTHERFNEQSMESHMWIEVEATNEDESBESTEHEEIER` | 26 of 37 |
| `cw-2026-10-03-221851` | 601.3 | 0-30 s | low | `BEST EEV CW 2L CQ DE NA8SB K` | `SESTILCTADENAME` | 8 of 21 |

**Total (medium or better): 169 of 240.** Printed outside every stretch: `MEEI` in `cw-2026-10-03-221745`. Hard limits hold:
the first recording reads `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA`, and all four noise runs print nothing.

## Stretches after unit 534 (thirteen rules removed)

| recording | pitch | stretch | confidence | reference | printed | right |
|---|---|---|---|---|---|---|
| `cw-2026-10-02-200157` | 662.8 | 0-30 s | verified | `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` | `FERCHAT<BT>BEST7V73<SK>KC4ZGPDEWA` | 27 of 27 |
| `cw-2026-10-03-143906` | 514.2 | 0-30 s | none | `` | `SEIIENUVIQSYQSYDEWB2FUVEE` | 0 of 0 |
| `cw-2026-10-03-143951` | 499.5 | 14.5-30 s | low | `O WAEIIEURD U AGN ES` | `EOMTTTOMOTMOEES` | 4 of 16 |
| `cw-2026-10-03-144020` | 499.5 | 0-12.5 s | medium | `ES OK ON PA <BT>` | `ESOKONPA<BT>` | 9 of 9 |
| `cw-2026-10-03-144020` | 599.9 | 9.5-30 s | medium | `WX IN NETAGIT IUN TEMP E` | `WXINNETAGITIENTEMP` | 17 of 19 |
| `cw-2026-10-03-144045` | 599.9 | 0-30 s | high | `N TEMP 57 57<BT> BTU BOB DE KG8V K` | `NEMP5757<BT>BTUBOBDEKG8VK` | 22 of 23 |
| `cw-2026-10-03-221502` | 491.5 | 0-30 s | low | `ED OF ITS OWN HEE BK BK WHAT BUG AE US E ENIE EE ITS A 66 K` | `EDOFITSMTWNHEEBKBKWHATBUGAEIEUIE■■` | 27 of 42 |
| `cw-2026-10-03-221530` | 491.5 | 0-9.5 s | medium | `6 CHAMPION BK` | `HCSAMENIONNEN` | 5 of 11 |
| `cw-2026-10-03-221530` | 598.4 | 9-30 s | medium | `EN FB WHEN I WAS AGE 12 I LEARNED CW USING A V` | `IHESMHENI■SAGE12ILEAREDCWUSINGAV` | 27 of 34 |
| `cw-2026-10-03-221548` | 597.7 | 0-18.5 s | low | `2 I LEARNED CW USING A V BPLX Z EPS` | `IMEEEAREDCWUSINGAVBPLXZEPS` | 22 of 26 |
| `cw-2026-10-03-221548` | 498.0 | 18-30 s | medium | `YRHEE MY SCOUT MASTER` | `EWRHEEMYSCOETTQSTEN` | 13 of 18 |
| `cw-2026-10-03-221745` | 501.7 | 0-28 s | medium | `E E DAND ON 40M TONITE . EUR EE H RD TOO` | `TEMMTONITE.EIEEMESIRDTOTT` | 14 of 29 |
| `cw-2026-10-03-221805` | 601.3 | 5-30 s | medium | `ET ON 40T S THESE DAYS . TNX FER ANOTHER FT` | `E40TUTHESEDAYI.TNXENERANOTHERF` | 25 of 33 |
| `cw-2026-10-03-221828` | 601.3 | 0-30 s | medium | `FER ANOTHER FB QSO ES HOPE U HAVE AGN ED ES BEST` | `ENERANOTHERFNEQSMESHMWETEIEVEATNEDESBEST` | 26 of 37 |
| `cw-2026-10-03-221851` | 601.3 | 0-30 s | low | `BEST EEV CW 2L CQ DE NA8SB K` | `TTTMEEEUIEMTICWJLKTADENAMEEENEK■DETSKETEER5SEXIEEESIIIIEEEI` | 8 of 21 |

**Total (medium or better): 185 of 240.** Hard limits hold: the first recording reads `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA`, and all four
noise runs print nothing.

## What each rule was worth (unit 534)

Each rule switched off alone at the baseline (169), then removed best first and re-measured, then every remaining rule
switched off again with the removed ones out, until no removal raised or held the total. "Broke" is a hard limit broken.
For a removed rule, "after" is the total once it came out; for a kept rule, the total with all thirteen out and it off too.

| rule | off alone at baseline | after | fate |
|---|---|---|---|
| the 0.2 standing line | 182 | 182 with it out | removed, round 1 |
| three lone letters dropped | 172 | 184 | removed, round 1 |
| quieter-mark admission inside a letter | 172 | 184 | removed, round 1 |
| the pause that is not a word | 169 | 184 | removed, round 1 |
| a hand's two kinds | 165 | 185 (sweep with four out) | removed, round 2 |
| key-up | 159 | 185 (sweep with four out) | removed, round 2 |
| five-dit floor | 167 | 185 | removed, round 2 |
| shape: inside-letter gap tightness | 160 | 185 | removed, round 2 |
| rectangle fit | 165 | 185 | removed, round 2 |
| narrowness | 166 | 185 | removed, round 2 |
| neighbour judgement of gaps | 174 | 185 (sweep with ten out) | removed, round 3 |
| shape: letter-gap tightness | 168 | 185 (sweep with ten out) | removed, round 3 |
| neighbour split of marks | 169 | 185 (sweep with twelve out) | removed, last |
| lone letter | 173, broke | 182 with it off | kept |
| cold-start word line at √21 | 169, broke | 185, broke (`F ER C H AT`) | kept for a hard limit |
| retry over newer marks when speed changes | 161 | 152 | kept |
| settle at key-down | 155 | 179 | kept |
| the sender's own window | 149, broke | 148, broke | kept |
| release under 0.1 | 181 | 180 | kept |
| first pick waits one word gap | 169 | 181 | kept |
| handover backlog | 169 | 185 | kept: off means putting back the skip it replaced, a rule added rather than removed |
| a silent sender is not a candidate | 141 | 155 | kept |
| edges | 144 | 113, broke (noise prints) | kept |
| a mark's own shape | 151 | 162, broke (noise prints) | kept |

Task 3, gap lines from the sender's own gaps rather than its dit (the gap unit from the median of its gaps inside letters):
185 of 240, held, did not rise, so not kept.

## Stretches after unit 535 (references corrected at the sign-off; FER keeps its F)

| recording | pitch | stretch | confidence | reference | printed | right |
|---|---|---|---|---|---|---|
| `cw-2026-10-02-200157` | 662.8 | 0-30 s | verified | `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` | `FERCHAT<BT>BEST7V73<SK>KC4ZGPDEWA` | 27 of 27 |
| `cw-2026-10-03-143906` | 514.2 | 0-30 s | none | `` | `SEIIENUVIQSYQSYDEWB2FUHEE5` | 0 of 0 |
| `cw-2026-10-03-143951` | 499.5 | 14.5-30 s | low | `O WAEIIEURD U AGN ES` | `EOMTTTOOOTMGEES` | 4 of 16 |
| `cw-2026-10-03-144020` | 499.5 | 0-12.5 s | medium | `ES OK ON PA <BT>` | `ESOKONPA<BT>` | 9 of 9 |
| `cw-2026-10-03-144020` | 599.9 | 9.5-30 s | medium | `WX IN NETAGIT IUN TEMP E` | `WXINNETAGITIENTEMP` | 17 of 19 |
| `cw-2026-10-03-144045` | 599.9 | 0-30 s | high | `N TEMP 57 57<BT> BTU BOB DE KG8V K` | `NEMP5757<BT>BTUBOBDEKG8VK` | 22 of 23 |
| `cw-2026-10-03-221502` | 491.5 | 0-30 s | low | `ED OF ITS OWN HEE BK BK WHAT BUG AE US E ENIE EE ITS A 66 K` | `EDOFITSMTWNHEEBKBKWHATBUGAEIEUIE■■` | 27 of 42 |
| `cw-2026-10-03-221530` | 491.5 | 0-9.5 s | medium | `6 CHAMPION BK` | `HCHAMPIMTNBK` | 8 of 11 |
| `cw-2026-10-03-221530` | 598.4 | 9-30 s | medium | `EN FB WHEN I WAS AGE 12 I LEARNED CW USING A V` | `IHESMHENI■SAGE12ILEAREDCWUSINGAV` | 27 of 34 |
| `cw-2026-10-03-221548` | 597.7 | 0-18.5 s | low | `2 I LEARNED CW USING A V BPLX Z EPS` | `IMEEEAREDCWUSINGAVBPLXZEPS` | 22 of 26 |
| `cw-2026-10-03-221548` | 498.0 | 18-30 s | medium | `YRHEE MY SCOUT MASTER` | `EWRHEEMYSCOETTQSTEN` | 13 of 18 |
| `cw-2026-10-03-221745` | 501.7 | 0-28 s | medium | `E E DAND ON 40M TONITE . EUR EE H RD TOO` | `TEMMTONITE.EUROWEEHIRDTOO` | 17 of 29 |
| `cw-2026-10-03-221805` | 601.3 | 5-30 s | medium | `ET ON 40T S THESE DAYS . TNX FER ANOTHER FT` | `E40TUTHESEDAYS.TNXFERANOTHERF` | 28 of 33 |
| `cw-2026-10-03-221828` | 601.3 | 0-30 s | medium | `FER ANOTHER FB QSO ES HOPE U HAVE AGN ED ES BEST 73 <AR> W` | `FERANOTHERFBQSOESHOPEUHAVEAGNEDESBESTEVAMU` | 37 of 41 |
| `cw-2026-10-03-221851` | 601.3 | 0-30 s | low | `BEST 73 <AR> W2L CQ DE NA8SB K` | `TTTMEESSTEARWJLCQDENA8SBN■DET■EIETEERHIESESEEIEEIISEEI` | 13 of 20 |

**Total (medium or better): 205 of 244.** Loud noise prints nothing and the first recording reads whole. The carrier limit
is red: seeds 5195 and 5197 of the five print.

## Stretches at unit 538 task 1 (spaces scored)

A stretch's spaces: each boundary between two reference letters, read on the printed side between the letters aligned to them. The references' spaces are the sender's timing as the web session read it, less certain than their letters.

| recording | pitch | stretch | confidence | reference | printed | right | spaces right | missing | added |
|---|---|---|---|---|---|---|---|---|---|
| `cw-2026-10-02-200157` | 662.8 | 0-30 s | verified | `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` | `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` | 27 of 27 | 8 of 8 | 0 | 0 |
| `cw-2026-10-03-143906` | 514.2 | 0-30 s | none | `` | `IEE II E NIEEE IET TAEEKEEIEEII IMESE ITT` | 0 of 0 | 0 of 0 | 0 | 0 |
| `cw-2026-10-03-143951` | 499.5 | 14.5-30 s | low | `O WAEIIEURD U AGN ES` | `EWAE IIEWRK I AGN ES` | 12 of 16 | 3 of 4 | 1 | 1 |
| `cw-2026-10-03-144020` | 499.5 | 0-12.5 s | medium | `ES OK ON PA <BT>` | `ES OK ON PA <BT>` | 9 of 9 | 4 of 4 | 0 | 0 |
| `cw-2026-10-03-144020` | 599.9 | 9.5-30 s | medium | `WX IN NETAGIT IUN TEMP E` | `WX IN NETAGIT IEN TEMP` | 17 of 19 | 4 of 5 | 1 | 0 |
| `cw-2026-10-03-144045` | 599.9 | 0-30 s | high | `N TEMP 57 57<BT> BTU BOB DE KG8V K` | `N E MP 57 57<BT>BTUBOB DEKG8V K` | 22 of 23 | 5 of 8 | 3 | 1 |
| `cw-2026-10-03-221502` | 491.5 | 0-30 s | low | `ED OF ITS OWN HEE BK BK WHAT BUG AE US E ENIE EE ITS A 66 K` | `ED OF ITS OWN HEE BK BK WHATBUGAEI EUI E■ ■` | 29 of 42 | 8 of 17 | 9 | 0 |
| `cw-2026-10-03-221530` | 491.5 | 0-9.5 s | medium | `6 CHAMPION BK` | `H CHA MPIMTN` | 6 of 11 | 1 of 2 | 1 | 1 |
| `cw-2026-10-03-221530` | 598.4 | 9-30 s | medium | `EN FB WHEN I WAS AGE 12 I LEARNED CW USING A V` | `IHES MHENI■S AGE 12ILEAR E D CW U SIN G A V` | 27 of 34 | 7 of 12 | 5 | 3 |
| `cw-2026-10-03-221548` | 597.7 | 0-18.5 s | low | `2 I LEARNED CW USING A V BPLX Z EPS` | `I M IEE IEE E USINGA V BPLX Z E PS` | 18 of 26 | 6 of 9 | 3 | 3 |
| `cw-2026-10-03-221548` | 498.0 | 18-30 s | medium | `YRHEE MY SCOUT MASTER` | `E WRHEE MYSCOA TQSTEN` | 13 of 18 | 1 of 3 | 2 | 1 |
| `cw-2026-10-03-221745` | 501.7 | 0-28 s | medium | `E E DAND ON 40M TONITE . EUR EE H RD TOO` | `E IAND TMN 4MEMM TONITE . EUROWEE H IRD TOO` | 19 of 29 | 9 of 11 | 2 | 0 |
| `cw-2026-10-03-221805` | 601.3 | 5-30 s | medium | `ET ON 40T S THESE DAYS . TNX FER ANOTHER FT` | `E 40T U THESE DAYS. TNX FERANOTHERF` | 28 of 33 | 7 of 10 | 3 | 0 |
| `cw-2026-10-03-221828` | 601.3 | 0-30 s | medium | `FER ANOTHER FB QSO ES HOPE U HAVE AGN ED ES BEST 73 <AR> W` | `FER ANOTHER FBQSOES HOPE U HAVE AGN ED ESBEST EV A MU` | 37 of 41 | 8 of 14 | 6 | 0 |
| `cw-2026-10-03-221851` | 601.3 | 0-30 s | low | `BEST 73 <AR> W2L CQ DE NA8SB K` | `SES E IE E IEA E I GE EI E NAFE I BK` | 5 of 20 | 3 of 7 | 4 | 6 |

**Total (medium or better): 205 of 244 letters; 54 of 77 spaces, 6 added.** Hard limits as before: the first recording reads whole with its spaces, noise prints nothing, the carrier prints on seed 5195.

## Word lines at unit 538, before and after task 2

Each stretch's word line beside its letter and word clusters, as the gate held them when the stretch's last letter printed, with the line's median and range over the stretch.

**Before** (HEAD, both rules off):

| recording | pitch | letter gaps | word gaps | word line at the last letter | spaces |
|---|---|---|---|---|---|
| `cw-2026-10-02-200157` | 663 | 18 gaps, 170-430 ms, centre 292 | 8 gaps, 579-2296 ms, centre 911 | 457 ms (median 458, 327-605) | 8 of 8, 0 added |
| `cw-2026-10-03-143951` | 500 | 2 gaps, 345-390 ms, centre 367 | 1 gaps, 1050-1050 ms, centre 1050 | 561 ms (median 561, 561-561) | 3 of 4, 1 added |
| `cw-2026-10-03-144020` | 500 | 4 gaps, 274-420 ms, centre 338 | 4 gaps, 968-1068 ms, centre 1012 | 654 ms (median 584, 529-681) | 4 of 4, 0 added |
| `cw-2026-10-03-144020` | 600 | 13 gaps, 187-583 ms, centre 372 | 4 gaps, 895-1018 ms, centre 955 | 770 ms (median 543, 458-770) | 4 of 5, 0 added |
| `cw-2026-10-03-144045` | 600 | 22 gaps, 195-1163 ms, centre 546 | none | 958 ms (median 958, 298-1194) | 5 of 8, 1 added |
| `cw-2026-10-03-221502` | 492 | 19 gaps, 118-264 ms, centre 168 | 10 gaps, 368-1328 ms, centre 562 | 267 ms (median 275, 216-309) | 8 of 17, 0 added |
| `cw-2026-10-03-221530` | 492 | none | none | 292 ms (median 279, 277-328) | 1 of 2, 1 added |
| `cw-2026-10-03-221530` | 598 | 11 gaps, 111-171 ms, centre 141 | 20 gaps, 184-1361 ms, centre 274 | 160 ms (median 296, 159-333) | 7 of 12, 3 added |
| `cw-2026-10-03-221548` | 598 | 16 gaps, 130-200 ms, centre 168 | 12 gaps, 231-1590 ms, centre 513 | 208 ms (median 318, 208-389) | 6 of 9, 3 added |
| `cw-2026-10-03-221548` | 498 | 18 gaps, 123-661 ms, centre 229 | none | 394 ms (median 319, 296-422) | 1 of 3, 1 added |
| `cw-2026-10-03-221745` | 502 | 22 gaps, 65-311 ms, centre 182 | 7 gaps, 390-929 ms, centre 558 | 325 ms (median 298, 287-325) | 9 of 11, 0 added |
| `cw-2026-10-03-221805` | 601 | 25 gaps, 137-424 ms, centre 233 | 3 gaps, 665-713 ms, centre 684 | 530 ms (median 341, 240-530) | 7 of 10, 0 added |
| `cw-2026-10-03-221828` | 601 | 40 gaps, 137-1011 ms, centre 270 | none | 470 ms (median 378, 235-470) | 8 of 14, 0 added |
| `cw-2026-10-03-221851` | 601 | 1 gaps, 155-155 ms, centre 155 | 2 gaps, 320-460 ms, centre 384 | 240 ms (median 240, 240-240) | 3 of 7, 6 added |

**After** (both rules on):

| recording | pitch | letter gaps | word gaps | word line at the last letter | spaces |
|---|---|---|---|---|---|
| `cw-2026-10-02-200157` | 663 | 18 gaps, 170-430 ms, centre 292 | 8 gaps, 579-2296 ms, centre 911 | 477 ms (median 479, 327-669) | 8 of 8, 0 added |
| `cw-2026-10-03-143951` | 500 | 2 gaps, 345-390 ms, centre 367 | 1 gaps, 1050-1050 ms, centre 1050 | 561 ms (median 561, 561-561) | 3 of 4, 1 added |
| `cw-2026-10-03-144020` | 500 | 4 gaps, 274-420 ms, centre 338 | 4 gaps, 968-1068 ms, centre 1012 | 651 ms (median 584, 529-675) | 4 of 4, 0 added |
| `cw-2026-10-03-144020` | 600 | 13 gaps, 187-583 ms, centre 372 | 4 gaps, 895-1018 ms, centre 955 | 739 ms (median 543, 458-739) | 4 of 5, 0 added |
| `cw-2026-10-03-144045` | 600 | 15 gaps, 195-709 ms, centre 403 | 7 gaps, 925-1163 ms, centre 1051 | 815 ms (median 640, 298-815) | 8 of 8, 1 added |
| `cw-2026-10-03-221502` | 492 | 19 gaps, 118-264 ms, centre 168 | 10 gaps, 368-1328 ms, centre 562 | 275 ms (median 279, 216-309) | 8 of 17, 0 added |
| `cw-2026-10-03-221530` | 492 | none | none | 292 ms (median 279, 277-328) | 1 of 2, 1 added |
| `cw-2026-10-03-221530` | 598 | 23 gaps, 111-226 ms, centre 168 | 8 gaps, 252-1361 ms, centre 447 | 241 ms (median 296, 230-333) | 5 of 12, 0 added |
| `cw-2026-10-03-221548` | 598 | 17 gaps, 130-231 ms, centre 171 | 11 gaps, 290-1590 ms, centre 552 | 239 ms (median 318, 239-383) | 6 of 9, 2 added |
| `cw-2026-10-03-221548` | 498 | 14 gaps, 123-283 ms, centre 185 | 4 gaps, 388-661 ms, centre 481 | 313 ms (median 312, 296-322) | 2 of 3, 1 added |
| `cw-2026-10-03-221745` | 502 | 20 gaps, 97-311 ms, centre 187 | 7 gaps, 390-929 ms, centre 558 | 312 ms (median 298, 287-312) | 9 of 11, 0 added |
| `cw-2026-10-03-221805` | 601 | 25 gaps, 137-424 ms, centre 233 | 3 gaps, 665-713 ms, centre 684 | 513 ms (median 341, 240-513) | 7 of 10, 0 added |
| `cw-2026-10-03-221828` | 601 | 27 gaps, 137-285 ms, centre 203 | 13 gaps, 304-1011 ms, centre 488 | 291 ms (median 293, 243-358) | 10 of 14, 1 added |
| `cw-2026-10-03-221851` | 601 | 1 gaps, 155-155 ms, centre 155 | 2 gaps, 320-460 ms, centre 384 | 237 ms (median 237, 237-237) | 4 of 7, 2 added |

**Each rule alone** (medium or better): both on, letters 206 and spaces 58 of 77 with 4 added; the split alone, 206 and 59 with 8 added; the crossing alone, 205 and 52 with 3 added; both off, 205 and 54 with 6 added.

## The score counts wrong and invented (work instruction 539, HM-DEC-243)

The owner, 2026-10-04: *"We are still having way too much false character."* Letters right alone cost nothing for a letter never sent. From unit 539 the scoreboard's number is:

**score = letters right - wrong - invented.**

- **wrong:** a printed letter the alignment counts as not the reference's, wrong in its place or extra, inside a stretch of medium confidence or better, and not invented.
- **invented:** a printed letter, in any recording, whose marks overlap no keying on the keying map (`docs\cw-keying-map.md`) within one bin either side of its pitch.
- **a hard limit:** nothing prints inside a silence of two seconds or more on the keying map.

### Score totals

| unit | date | right | wrong | invented | score | printed in silence | spaces right | what changed |
|---|---|---|---|---|---|---|---|---|
| 539 baseline | 2026-10-04 | 206 of 244 | 18 | 2 | **186** | 1 (`221502` 21.4-24.5 s, `■` at 21.46 s) | 58 of 77, 4 added | the score as HEAD reads it; tag `before-false-characters` |

### Stretches at the 539 baseline

| recording | pitch | stretch | confidence | reference | printed | right | spaces right | missing | added | wrong | invented |
|---|---|---|---|---|---|---|---|---|---|---|---|
| `cw-2026-10-02-200157` | 662.8 | 0-30 s | verified | `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` | `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` | 27 of 27 | 8 of 8 | 0 | 0 | 0 | 0 |
| `cw-2026-10-03-143906` | 514.2 | 0-30 s | none | `` | `IEE II E NIEEE IET TAEEKEEIEEII IMESE ITT` | 0 of 0 | 0 of 0 | 0 | 0 | 0 | 0 |
| `cw-2026-10-03-143951` | 499.5 | 14.5-30 s | low | `O WAEIIEURD U AGN ES` | `EWAE IIEWRK I AGN ES` | 12 of 16 | 3 of 4 | 1 | 1 | 3 | 1 |
| `cw-2026-10-03-144020` | 499.5 | 0-12.5 s | medium | `ES OK ON PA <BT>` | `ES OK ON PA <BT>` | 9 of 9 | 4 of 4 | 0 | 0 | 0 | 0 |
| `cw-2026-10-03-144020` | 599.9 | 9.5-30 s | medium | `WX IN NETAGIT IUN TEMP E` | `WX IN NETAGIT IEN TEMP` | 17 of 19 | 4 of 5 | 1 | 0 | 1 | 0 |
| `cw-2026-10-03-144045` | 599.9 | 0-30 s | high | `N TEMP 57 57<BT> BTU BOB DE KG8V K` | `N E MP 57 57<BT> BTU BOB DE KG8V K` | 22 of 23 | 8 of 8 | 0 | 1 | 0 | 0 |
| `cw-2026-10-03-221502` | 491.5 | 0-30 s | low | `ED OF ITS OWN HEE BK BK WHAT BUG AE US E ENIE EE ITS A 66 K` | `ED OF ITS OWN HEE BK BK WHATBUGAEI EUI E■ ■` | 29 of 42 | 8 of 17 | 9 | 0 | 1 | 1 |
| `cw-2026-10-03-221530` | 491.5 | 0-9.5 s | medium | `6 CHAMPION BK` | `H CHA MPIMTN` | 6 of 11 | 1 of 2 | 1 | 1 | 1 | 0 |
| `cw-2026-10-03-221530` | 598.4 | 9-30 s | medium | `EN FB WHEN I WAS AGE 12 I LEARNED CW USING A V` | `IHES MHENI■S AGE12ILEARED CW USINGA V` | 27 of 34 | 5 of 12 | 7 | 0 | 3 | 0 |
| `cw-2026-10-03-221548` | 597.7 | 0-18.5 s | low | `2 I LEARNED CW USING A V BPLX Z EPS` | `I M IEE IEE E USINGA V BPLX Z EPS` | 18 of 26 | 6 of 9 | 3 | 2 | 5 | 0 |
| `cw-2026-10-03-221548` | 498.0 | 18-30 s | medium | `YRHEE MY SCOUT MASTER` | `E WRHEE MYSCOET T MASTEN` | 14 of 18 | 2 of 3 | 1 | 1 | 3 | 0 |
| `cw-2026-10-03-221745` | 501.7 | 0-28 s | medium | `E E DAND ON 40M TONITE . EUR EE H RD TOO` | `E IAND TMN 4MEMM TONITE . EUROWEE H IRD TOO` | 19 of 29 | 9 of 11 | 2 | 0 | 9 | 0 |
| `cw-2026-10-03-221805` | 601.3 | 5-30 s | medium | `ET ON 40T S THESE DAYS . TNX FER ANOTHER FT` | `E 40T U THESE DAYS. TNX FERANOTHERF` | 28 of 33 | 7 of 10 | 3 | 0 | 1 | 0 |
| `cw-2026-10-03-221828` | 601.3 | 0-30 s | medium | `FER ANOTHER FB QSO ES HOPE U HAVE AGN ED ES BEST 73 <AR> W` | `FER ANOTHER FB QSO ES HOPE U HA VE AGN ED ESBEST EV A MU` | 37 of 41 | 10 of 14 | 4 | 1 | 0 | 0 |
| `cw-2026-10-03-221851` | 601.3 | 0-30 s | low | `BEST 73 <AR> W2L CQ DE NA8SB K` | `SES E IE E IEA E I GE EI E NAERE I BK` | 4 of 20 | 4 of 7 | 3 | 2 | 6 | 0 |

Invented at the baseline: `143951`, an `E` at 16.6 s at 500 Hz, and `221502`, a `■` at 21.5 s at 500 Hz, the second printed 60 ms after the station's last mark, inside the silence that follows.

### Every rule alone on the new score, from HEAD (work instruction 539, task 3)

Each of the kept and added rules taken out, and each of the thirteen removed in work instruction 534 brought back from the tag `before-scoreboard` behind a switch, one at a time. The carrier is counted over the twenty seeds of its own test.

| change | right | wrong | invented | score | spaces | first | noise prints | carriers print | silence prints |
| none (the base) | 206 | 18 | 2 | **186** | 58 | reads | 0 | 1 of 20 | 1 |
| out: first pick waits one word gap | 205 | 14 | 3 | **188** | 54 | reads | 0 | 2 of 20 | 2 |
| back in: narrowness | 209 | 17 | 4 | **188** | 58 | reads | 0 | 1 of 20 | 1 |
| back in: three lone letters dropped | 204 | 16 | 1 | **187** | 55 | reads | 0 | 1 of 20 | 1 |
| back in: key-up | 207 | 17 | 3 | **187** | 59 | reads | 0 | 1 of 20 | 3 |
| back in: the neighbour judgement of gaps | 207 | 18 | 2 | **187** | 58 | reads | 0 | 1 of 20 | 1 |
| out: cold-start word line at √21 | 206 | 18 | 2 | **186** | 58 | `F ER C H AT<BT> BEST 7V 73 <SK> KC4ZGP DEWA` | 0 | 1 of 20 | 1 |
| out: handover backlog | 206 | 18 | 2 | **186** | 58 | reads | 0 | 1 of 20 | 1 |
| out: gap kinds | 206 | 18 | 2 | **186** | 58 | reads | 0 | 2 of 20 | 1 |
| out: word line at the clusters' crossing | 206 | 18 | 2 | **186** | 59 | reads | 0 | 1 of 20 | 1 |
| back in: the pause | 206 | 18 | 2 | **186** | 58 | reads | 0 | 1 of 20 | 1 |
| back in: the five-dit floor | 206 | 18 | 2 | **186** | 59 | reads | 0 | 1 of 20 | 1 |
| back in: the rectangle fit | 206 | 18 | 2 | **186** | 60 | reads | 0 | 1 of 20 | 1 |
| back in: the neighbour split of marks | 206 | 18 | 2 | **186** | 58 | reads | 0 | 1 of 20 | 1 |
| out: split overlapping letter and word gaps | 205 | 18 | 2 | **185** | 52 | reads | 0 | 1 of 20 | 1 |
| back in: the shape's inside-letter tightness | 205 | 18 | 2 | **185** | 58 | reads | 0 | 1 of 20 | 1 |
| back in: the shape's letter-gap tightness | 205 | 18 | 2 | **185** | 58 | reads | 0 | 1 of 20 | 1 |
| out: lone letter | 208 | 21 | 4 | **183** | 58 | reads | 0 | 1 of 20 | 2 |
| out: settle at key-down | 200 | 18 | 2 | **180** | 56 | reads | 0 | 1 of 20 | 1 |
| out: release under 0.1 | 203 | 21 | 2 | **180** | 59 | reads | 0 | 1 of 20 | 1 |
| back in: the 0.2 standing line | 197 | 15 | 5 | **177** | 53 | reads | 0 | 1 of 20 | 3 |
| back in: quieter marks | 199 | 17 | 5 | **177** | 56 | reads | 0 | 1 of 20 | 4 |
| out: a mark's own shape | 184 | 12 | 0 | **172** | 50 | reads | 0 | 1 of 20 | 0 |
| out: two kinds held over the last ten marks | 206 | 16 | 21 | **169** | 55 | reads | 0 | 9 of 20 | 2 |
| back in: a hand's two kinds | 210 | 18 | 24 | **168** | 58 | reads | 0 | 5 of 20 | 16 |
| out: a silent sender is not a candidate | 175 | 14 | 2 | **159** | 52 | reads | 0 | 1 of 20 | 1 |
| out: a mark crowds the last only where it overlaps it or is a piece | 187 | 38 | 2 | **147** | 60 | reads | 0 | 1 of 20 | 1 |
| out: retry over newer marks when speed changes | 156 | 11 | 1 | **144** | 42 | reads | 0 | 0 of 20 | 1 |
| out: edges | 95 | 3 | 3 | **89** | 27 | reads | 0 | 1 of 20 | 1 |
| out: the sender's own window | 146 | 56 | 2 | **88** | 50 | `FER C HAT<BT> BESI THV EEE4 <SK>IDC4ZMPDEAA` | 0 | 1 of 20 | 0 |

### The search, one change at a time

A change is taken only where no hard limit is worse than at HEAD: the first recording reads, noise prints nothing, the carrier prints at no more than 1 of 20 seeds, and no more letters print in a silence.

| step | change | right | wrong | invented | score | carriers print | silence prints |
|---|---|---|---|---|---|---|---|
| 0 | HEAD | 206 | 18 | 2 | 186 | 1 of 20 | 1 |
| 1 | narrowness back in | 209 | 17 | 4 | 188 | 1 of 20 | 1 |
| 2 | three lone letters dropped back in | 207 | 15 | 2 | 190 | 1 of 20 | 1 |
| 3 | the neighbour judgement of gaps back in | 208 | 15 | 2 | **191** | 1 of 20 | 1 |
| - | no further change raises the score with the limits held | | | | | | |
| (B) | and gap kinds out | 208 | 15 | 0 | **193** | **2 of 20** | 0 |

**Neither set meets the bar, so none shipped:** set A (step 3) raises the score to 191 but invented does not fall (2, as at HEAD) and one letter still prints in a silence; set B reaches 193 with nothing invented and nothing printed in a silence, but the carrier prints at seed 5206 as well as 5195. No single change from B brings the carrier back to 1 of 20. Taking out the handover backlog or the gap crossing leaves the score the same at every step; neither was taken out, since nothing shipped. The search's first pass counted the carrier over five seeds and walked to B; the twenty seeds caught it.

**The CW guard** (work instruction 552, HM-DEC-256; the owner's yes, 2026-10-07). `TheScoreboardGuardsCwTests.TheScoreboardFallsNowhere`, on the engine carry-forward line, reads the last unit row below and holds the board to it: the score not below it, spaces right not below it and spaces added not above it, no more letters in a silence; the first recording whole and loud noise silent; and the random carrier at no more seeds than this line records. A unit that raises the board appends its row, and the guard holds it there. **Restated by the owner's ruling on HM-DEC-295, 2026-10-27**, when the sequence reader shipped on: wrong and invented held not above the row too; the first recording held as the reader reads it, `FF C HAT<BT> BEST 7V 73 <SK> KC4ZGP ■`, the `ER` of `FER` merged across the hand's 151 ms letter gap a known loss; at most one letter in a silence, the one on `221502`; loud noise and the steady carrier silent; the random carrier reported and not a condition, since by its rhythm it is a hand and only what it sends would part them. A row the owner ruled is labelled `ruled`. **Restated again by the owner's ruling of 2026-11-06, HM-DEC-304**, when the learned reader shipped on: the board held at the `599 ruled` row, 286, 13 wrong, 3 invented, 70 of 110 spaces with 4 added; the first recording held as the learned reader reads it, `FER CHAT<BT> BEST 7V 73 <SK> KC4ZP DE WA`, 26 of 27; at most 11 letters in a silence; the w1aw table held at its `599 ruled` row, 2128, 4 wrong, 0 invented. The sequence reader, now off, read 308, 2101 and one letter in a silence.

guard: the random carrier prints at 20 of 20 seeds, reported and not a condition by the owner's ruling on HM-DEC-295, 2026-10-27 (2 of 20, 5195 and 5207, under the ruling on HM-DEC-285; 1 of 20, 5195, recorded at unit 552)


| unit | date | right | wrong | invented | score | printed in silence | spaces right | what changed |
|---|---|---|---|---|---|---|---|---|
| 539 task 3 | 2026-10-04 | 206 of 244 | 18 | 2 | **186** | 1 | 58 of 77, 4 added | the thirteen removed rules back in the tree behind switches, off; every rule measured; no set met the bar, so the reading is HEAD's |
| 541 task 1 | 2026-10-05 | 208 of 244 | 15 | 2 | **191** | 1 (`221502`, an `S` at 21.46 s) | 55 of 77, 2 added | set A ships: narrowness, three lone letters dropped, and a gap judged against its neighbours on by default (the owner, 2026-10-05: *ship it*); every hard limit as at HEAD |
| 541 task 2 | 2026-10-05 | 208 of 244 | 15 | 2 | **191** | 1, as task 1 | 55 of 77, 2 added | the ten rules that did not earn their place leave the tree, 844 lines of decoder source net; every stretch reads as after task 1 |
| 541 task 3 | 2026-10-05 | 208 of 244 | 15 | 2 | **191** | 1, as task 1 | 55 of 77, 2 added | the scan remembers its length and stays in Hamlet's settings; nothing that reads was changed |
| 544 task 1 | 2026-10-05 | 208 of 244 | 15 | 2 | **191** | 1, as at HEAD | 55 of 77, 3 added | a sender keeps the dot and dash line it last showed while a few marks hide the jump between its two kinds, the line redrawn from the marks now; a piece of a mark left out of the line and joined to its neighbour was measured at 188 (and 190 without the join) and not shipped |
| 544 task 2 | 2026-10-05 | 208 of 244 | 15 | 2 | **191** | 1, as at HEAD | 55 of 77, 3 added | the scan centres the tone at the CW pitch before the stay, measuring again after each move and learning which way the tone moves; nothing that reads was changed |
| 544 task 3 | 2026-10-05 | 208 of 244 | 15 | 2 | **191** | 1, as at HEAD | 55 of 77, 3 added | the scan calls a tone that never keys a carrier after 8 s (key-up under 0.15 of its 20 ms frames), leaves it, and passes by any peak within 400 Hz of its true frequency; nothing that reads was changed, and both noise limits print nothing |
| 544 task 4 | 2026-10-05 | 208 of 244 | 15 | 2 | **191** | 1, as at HEAD | 55 of 77, 3 added | a survey lists a place only where its tops at some height outnumber what noise that high gives by chance (under one false station in a hundred surveys, three sweeps at least); a tone is judged over all its pieces and over their strongest quarter; a peak drawn at 20 or higher earns a 6 s listen before it is empty; nothing that reads was changed |
| 546 task 1 | 2026-10-06 | 208 of 244 | 15 | 2 | **191** | 1, as at HEAD | 55 of 77, 3 added | the nine broken dahs are a real dip of 8 to 20 dB, 8 to 24 ms long, on the sender's own envelope, so the detector stands two marks; a gap under half the sender's own inside gap joined to one mark was measured at 154 (from the sender's first gaps) and 186 (once it had shown two kinds, its letter gaps and ten inside gaps), joined 2 of the nine and dits of the owner's fists, and was not shipped |
| 546 task 2 | 2026-10-06 | 208 of 244 | 15 | 2 | **191** | 1, as at HEAD | 55 of 77, 3 added | W1AW's form at 5 and 7.5 WPM overall reads as words from cold; after 18 WPM ordinary sending it prints letter by letter, because the sender's old letter and word gaps stay in its window and the line falls between them, under the new letter gaps. Three gaps in a row past the word line, each by √(7/3), taken as a new spacing, read the slow section as words and measured 191, 55 of 77, 2 added: spaces right did not rise, so not shipped |
| 546 task 3 | 2026-10-06 | 208 of 244 | 15 | 2 | **191** | 1, as at HEAD | 55 of 77, 3 added | the three spaces were lost to three lone letters dropped, not to the neighbour judgement (off: 55 of 77, 4 added): the opening `E` of 221745 and of 221805, and the space beside each with it; that rule off reads 191 (210 right, 17 wrong), 58 of 77, 4 added, so spaces added rises and it is not shipped; task 2's change does not bring them back |
| 546 task 4 | 2026-10-06 | 208 of 244 | 15 | 2 | **191** | 1, as at HEAD | 55 of 77, 3 added | traced, not fixed: on 143906 and on a synthetic 25 WPM call at 10 dB the detector stands 68 and 70 marks where the plain read hears 102 and 110, and keeps about 5 dahs of about 40; with the edge test off the 10 dB call keeps 34 dahs and reads its second half, so the flat-top test breaks the dahs into pieces the edge test then refuses; at 12 dB 98 marks stand and the call reads from its second QSY |
| 546 task 5 | 2026-10-06 | 208 of 244 | 15 | 2 | **191** | 1, as at HEAD | 55 of 77, 3 added | tidy: `neighbour` in the rule's name and `centre` in the scan's advancing line become American and `VoiceTests` passes; the edge test on noise candidates retires with the ten rules (HM-DEC-245); nothing that reads changed |
| 547 task 1 | 2026-10-06 | 248 of 288 (208 of 244 without W1AW) | 19 (15) | 2 | **227** (191) | 1, as at HEAD | 65 of 87, 3 added (55 of 77, 3 added) | W1AW's `cw-2026-10-06-212015` joins the board, high confidence, reading 40 of 44 and 10 of 10 spaces; nothing in Hamlet changed. The shadow hypothesis was not borne out by the recording: read cold or heard six times end to end the gate holds one sender, and the detector's 4 and 7 candidates at 550 and 650 Hz are noise-level and never in step with W1AW; a hard-keyed strong call holds one sender and reads whole. No shadow rule was built |
| 547 task 2 | 2026-10-06 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the Farnsworth rule ships at the owner's word: three gaps in a row, each past the sender's word line by √(7/3), are a new spacing and its gaps are taken from the first of them; W1AW's slow section after ordinary sending reads `XT IS FROM OCTOBER 2024 QST PAGE 50 5 WPM TEXT FOLLOWS` where HEAD read letter by letter; one added space on 221745 goes |
| 547 task 3 | 2026-10-06 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the six points traced and not shipped: keeping the gap that ends where a sender's newer-speed marks begin reads 233 (251 right, 16 wrong), 64 of 87 spaces, 3 added, all on 221745 at 502 Hz, where that gap is a 685 ms pause that becomes the sender's word cluster, its 390 ms word gaps become letter gaps, the word line rises from 298 to 456 ms and the letter line from 87 to 99-113 ms, so the dahs of `0` hold together (`4MEMM` to `40M`) and the space before `4` goes; a pause redrawing the clusters, not the sender's spacing |
| 547 task 4 | 2026-10-06 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the depths separate in part: on the sender's own window no real gap inside a letter of 966 falls less than 0.65 of its sender's contrast towards key-up (median 1.51), while five of the nine dips fall less than 0.6 (two fall to key-up, two to 0.66 and 0.83); a held stretch joined across a dip under 0.6 measured 226 with one invented `E` on 221745 and joined none of the nine, most likely because the joined stretch then fails the mark's own shape with the dip in its top; the main catch rose from 109 to 112 of 152; not shipped |
| 547 task 5 | 2026-10-06 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | found, not fixed: a weak dah's top does break the flat-top tolerance, rebuilt offline on the bin's own window: at 25 WPM and 10 dB 3 of 66 dahs hold inside 1.5 dB (spread median 2.40 dB), at 12 dB 14, at 20 dB 65; a tolerance taking the noise's extreme over a run's looks, exceeded once in twenty, read 230 and 68 of 87 spaces with 4 added, but the first recording read `FEN` for `FER`, a hard limit, and the 10 dB call still kept 5 dahs; not shipped |
| 548 task 1 | 2026-10-06 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the live chain runs behind a queue, off the capture's thread, the tap still fed on it; nothing that reads from a recording changed. W1AW fed as live: 10, 50 and 100 ms chunks with nothing lost read clean; one 50 ms chunk lost a second reads `TYAEE IEA RADIO EMII EEIOTS`, 200 ms stalls `IND TYPE ■` and `HWWEUERT■`: the live junk's kind. Telling the gate where audio went missing read worse as often as better and was not built |
| 548 task 2 | 2026-10-06 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | audio continuity counted on the sheet, the verdict rows and the story line; nothing that reads changed |
| 548 task 3 | 2026-10-06 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | Record keeps 30 s to 5 minutes, a setting; nothing that reads changed |
| 548 task 4 | 2026-10-06 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | W1AW after five minutes of band noise and a weaker 650 Hz station that stops: no sender held from before took the terminal; nothing changed |
| 550 task 1 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the shape score taken apart on four classes; nothing that reads changed. Rectangle ranks junk over real keying (junk 0.88, W1AW 0.73, hands 0.63); separation (junk 1.00, hands 0.89) and evidence (junk 0.93, hands 0.92) do not rank; dit and dah tightness, consistency and the tightness of gaps inside letters do |
| 550 task 2 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the shape score is dits, dahs and gaps inside letters each tight, times consistency; rectangle, separation and evidence out of the score and still reported; W1AW 0.94, real hands 0.76, synthetic 0.95, junk 0.11 (medians); release 0.1, a candidate at 0.1 too, the gauge's green 0.4. Every hard limit and every scored stretch reads as at HEAD; the unscored `143906` prints `ITT` more |
| 550 task 3 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | a handover at a pause needs a challenger qualified for 15 s (about one call) and scoring 0.16 over the printed sender (a real hand's median spread over a minute); the QSO handover recordings read as at HEAD; W1AW after a minute of a 650 Hz station calling beside it keeps the terminal and reads as clean, but it does so with the margin off and at HEAD too, so that case does not prove the margin |
| 551 task 1 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the map follows the tab: on the CW tab every block the licence lets the operator send both Morse and data in is painted and named CW, on the Digital tab Data, on the Voice tab as the data says; the header's word agrees; nothing that reads changed |
| 551 task 2 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the owner's two yeses recorded on HM-DEC-253: stray letters each printed alone, and W1AW within half the filter or 250 Hz; no code changed |
| 551 task 3 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the scan's ear reads behind a queue, off the sound card's thread; the callback records the catch's WAV and hands the chunk over; drops and holes counted on each catch; a slow ear catches the same positive with the same text and a whole WAV; nothing the terminal reads changed |
| 552 task 1 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | a key-down term in the shape score: one up to Morse's ceiling, 15 of 22 (a run of zeros), falling to nought at a key never up, over the sender's sending to a word gap; the noise burst 0.69 to 0.26, junk's p75 0.40 to 0.29 and p90 0.67 to 0.61; the carrier catch, key-down 0.64, stays 0.68; every scored stretch and hard limit as at HEAD |
| 552 task 2 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | traced, not shipped: W1AW read cold prints `E NE II AEED`, and every letter is labelled at its pick as the sender's lines at the end would label it (split 117 then, 119 at the end); the detector never called P's first dah, before it had a gap level, and called N's dah as 60 ms of 205; re-reading the backlog cannot bring back a mark never called; nothing changed |
| 552 task 3 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | on the CW tab a shared block the band data names for a digital mode keeps its name (RTTY, FT4, PSK31, FT8, JS8, auto, Data) in CW's colour; open ground is named CW; the Digital and Voice tabs unchanged; nothing that reads changed |
| 552 task 4 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the scoreboard is the CW guard: TheScoreboardGuardsCwTests on the engine carry-forward line holds the board to its last unit row; the three CW read guards retired at the owner's yes; nothing that reads changed |
| 553 task 1 | 2026-10-07 | 248 of 288 | 19 | 2 | **227** | 1, as at HEAD | 65 of 87, 2 added | the sender's own window measured: real gaps fall 0.64 of the station's contrast or more nineteen times in twenty (synthetic never under 0.65); dips inside marks, median 0.30, the strong catch's never past 0.77, weak hands' up to full depth; the level path, the waiting-sender window and the cold re-read are in the tree, all off; reads as HEAD |
| 553 task 2 | 2026-10-07 | 247 of 288 | 20 | 0 | **227** | 0 | 65 of 87, 2 added | inside a standing station's own window a mark is read by level, up at 0.4 and down at 0.6 of its contrast under the key-down level, at least half its dit, with no per-hop test; invented 2 to 0 and nothing in a silence; the strong catch 108 to 136 of 152, the second catch 25 to 23 of 35; 4 of the nine broken dahs whole; the cold re-read measured at 208 with the first recording broken and left off |
| 553 task 3 | 2026-10-07 | 252 of 288 | 13 | 1 | **238** | 0 | 65 of 87, 2 added | the window opens on the sender waiting for its first pick (two keyed runs, two kinds, its own letter gaps), 0.25 to 1 s sooner on most stretches and 12 s on 221851; a mark read by level is at least half the dit the window opened on; W1AW cold `E NE II AND`, 42 of 44; the strong catch 136 of 152, the second 22 of 35 (25 at HEAD) |
| 554 task 1 | 2026-10-07 | 252 of 288 | 13 | 1 | **238** | 0 | 65 of 87, 2 added | three one-mark letters in a row are dropped only where they do not lie inside a word, a letter of two marks or more just before and after with no word gap between: DETECT, DETERMINED, KILOMETERS, ATTEMPT and BETTER LETTER read whole at 30 WPM, five lone E and T still print nothing; the random carrier prints at seed 5195 only, its text longer |
| 554 task 2 | 2026-10-07 | 252 of 288 | 14 | 0 | **238** | 0 | 65 of 87, 2 added | a mark read by level is trimmed to where it stands at its sender's level: an end comes in where two hops or more lie under half the sender's amplitude, and only where what is left stands within 3 dB of the key-down level; W1AW's 2026-10-07 replay read AND as TND because the AGC lifts a word gap's noise over the window's up line, and now reads its fast text whole (DETECT, DETERMINED, ATTEMPT, EFFECTIVE, SPECTRUM, PRETTY), 19 places differing from live where there were 74; `221745`'s invented letter becomes a wrong one; the strong catch 137 of 152 with 12 wrong (136 and 10 at HEAD), the second 22 of 35 as at HEAD |
| 554 task 3 | 2026-10-07 | 252 of 288 | 14 | 0 | **238** | 0 | 65 of 87, 2 added | W1AW's four pieces of 2026-10-07 join as their own `w1aw` table below, 2151 letters from an offline read anchored on the live text and English, 2044 at HEAD, 2059 after task 1, 2097 after task 2; the guard holds it; nothing that reads changed |
| 555 task 1 | 2026-10-07 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | three one-mark letters in a row are dropped only where each is printed alone as a word: ADVOCATE TILL, LAST TEN, LEGITIMATE TO and AT THE TEST read whole at 30 WPM, five lone E and T still print nothing; **237, one under 238, at the owner's ruling, who accepted that cost (work instruction 555)**; spaces 65 to 67 right, added 2 to 3; the random carrier prints at seed 5195 only, as at HEAD; the w1aw table 2097 to 2112 |
| 555 task 2 | 2026-10-07 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | a passband already known is held until a new reading replaces it: an unread pitch or filter changes nothing; another mode or a radio with nothing read gives the whole band. On W1AW's session with the pitch read dropped for one tick every 20 s and three ticks every 20 s, the text differed from the steady replay in 101 places and stray senders stood at 375 and 475 Hz; held, 0 places, the same senders, one rebuild. No 550 Hz sender either way. The sheet and the 10-second row carry the app's version and the rebuilds, the sheet the senders at the capture's start; nothing that reads changed |
| 555 task 3 | 2026-10-07 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | H at 35 WPM traced, not changed: in piece 2's 35 WPM text 5 of 6 H read whole, every dit 34 to 41 ms; the H of LAY THE at 257.8 s opens with a dit broken into pieces 6 to 10 dB under the key-down level, the offline read loses it too (`TSE`) and the gate makes `I`; `THE HELD HABITS OF HIS SMITH` at 35 WPM reads whole steady and with a 6 dB fade; nothing that reads changed |
| 556 task 1 | 2026-10-07 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | a reply begins where the other ends: a sender given the terminal prints only what it sent since the printed one last keyed, less one word gap, and none of its past where it stood over 10 s while that one kept keying; such a sender is not picked while the printed one has been silent under 10 s. A synthetic W1AW with a 2 s pause and a sender beside it the whole time: at HEAD 56 letters keyed before the pause printed in a burst and W1AW never resumed; now none, and W1AW's second half reads whole. The QSO reply tests read as at HEAD; nothing on either table changed |
| 556 task 2 | 2026-10-07 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | the owner's ruling recorded: a measured figure that ships stands; the asks list cleared of such figures; no code changed |
| 556 task 3 | 2026-10-07 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | word spaces found, not changed: of 20 missing, 6 are word gaps as short as the sender's own letter gaps (137 to 252 ms against clusters of 171 to 222), 5 sit beside a letter not printed, 5 are word gaps under the line with the word cluster shown and 4 before any word cluster; the 3 added are letter gaps over the line. The largest group cannot be told from a letter gap by any gap, so nothing shipped |
| 556 task 4 | 2026-10-07 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | the broken dahs traced, not changed: on the strong catch 7 of 9 dahs stand in two pieces on this tree; 6 dip past the 0.6 down line (0.60, 0.76, 0.85, 1.03, 1.04 and 1.14 of the contrast), the 2 whole ones dip 0.52 and 0.45, the window had not opened at the ninth. The sender's own gaps on the same window run p1 0.78, p5 0.91. A down step at its gaps' fifth percentile joined all but one dah and read 196 on the twelve, the first recording broken, and 783 on w1aw: a gap shallower than the step no longer ends a mark, is never counted, and the step climbs. Not shipped |
| 556 task 5 | 2026-10-07 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | the weak fast station traced, not changed: on `143906` the sender at 515 Hz qualifies at 7 s on 19 marks, most of them noise blips of 20 to 35 ms where the plain read's dit is 47 ms; silent from 7 to 15 s it is not picked until 19 s, when its backlog prints the blips as `I E E I I E N I E E`; its lines, drawn partly from them, split QS into `T T A E E` at 15 to 18 s; its window opens at 18.26 s at 12.5 dB of contrast and from there it reads `DE WB2FU`. No plain fix: telling the blips from its dits needs a figure set from this recording |
| 557 task 1 | 2026-10-08 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | a floor under the fastest dit, measured and not shipped. The tree's ceiling is 48 WPM (`CwDecoder.FastestPlausibleWpm`, the fastest the radio's keyer sends, a 25 ms dit; the detector's shortest bar is the same 25 ms); no 40 WPM ceiling exists. No mark under that dit counted toward any sender: 235, w1aw 2112, `143906` reads `I I E NEEE E ITTKIWDEWB2FU`. At 40 WPM (30 ms): 230 with 2 invented, w1aw 2108, `143906` prints nothing. Counted only toward senders not yet qualified: 230 and 227, each with 5 invented, a junk sender on `221851` qualifying once its blips are stripped. The engine is as at HEAD |
| 557 task 2 | 2026-10-08 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | the carrier and noise with each floor: the random carrier prints at seed 5195 only in every variant (at 40 WPM `TGTE TEAETOTTNEAIT TAN`), and the four loud-noise runs print nothing; the guard line is unchanged |
| 558 task 1 | 2026-10-08 | 254 of 288 | 17 | 0 | **237** | 0 | 67 of 87, 3 added | a candidate's provisional window, built and measured, in the tree off (tag `before-candidate-windows`): a sequence of 3 marks or more, two lengths and some shape, gets its own window read by level, the 4 loudest at once, kept 2 bins clear of a station's window and of each other, lost after 4.4 s without a mark. On, the twelve read 234 (254 right, 19 wrong, 1 invented, 69 of 87 spaces) and w1aw 2111; without two lengths and shape 234 with 3 invented; without the 2-bin rule 221 with 4 in a silence and w1aw 2072; as first built 147 and 1314. `143906` reads `IEE I I E NUVEE T QIKEEIEWB2FU AEE`; the synthetic 13 dB POTA call reads whole on and off; the QSO replies read as at HEAD |
| 559 task 1 | 2026-10-08 | 304 of 353 | 29 | 0 | **275** | 0 | 79 of 110, 6 added | KM3STU's three recordings join the table (R88 lifted for them): the board reads 275 with them and 237 without, as at HEAD. His first recording printed nothing because the grid read his dahs at 800 Hz, 200 Hz off the pitch, broken or not at all, and called 20 to 35 ms noise humps beside his 45 ms dits, so his sequence's shape stayed at 0.03 to 0.2, under the 0.1 he is let go at; the candidate windows read his dahs whole but called the humps too, and their pitch pulled his own window 31 Hz off. A mark in a provisional window must now stand within 3 dB of its candidate's level. With the windows on: 297 with his three (`121324` 18 of 19, `INOTA DE KM3STU K KQ4PAK`) and 234 without, w1aw 2111, so the windows stay off |
| 560 task 1 | 2026-10-08 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the candidate windows ship at the owner's word, accepting their cost (work instruction 560, HM-DEC-264): 297 with KM3STU's three, **234 without**, from 275 and 237; `121324` reads `INOTA DE KM3STU K KQ4PAK`, 18 of 19; `143906` `QSY DE WB2FU`; one letter invented on `221851`; noise nothing, the carrier at seed 5195 only, the first recording whole. **The guard holds the board here, by the owner's ruling** |
| 560 task 2 | 2026-10-08 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the cold re-read in a candidate's window, built and reverted: reading the audio from a candidate's first mark through its window when it opens, the sender rebuilt from those marks, read 230 with KM3STU's three and 169 without, w1aw 1887, many first letters `■` and whole stretches empty, and `121324` still `INOTA DE KM3STU`; the engine is as at task 1 |
| 561 task 1 | 2026-10-08 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | a station is first printed only once its shape has reached the green line, 0.4, and held to 0.1 as before (work instruction 561, HM-DEC-265): every stretch reads as at HEAD, 234 without KM3STU's three. Measured first, every station given the terminal on both tables and the scan catches had reached 0.4 by the time it was picked; the two that printed under it (`221502` at 0.26, `221745` at 0.16) had passed it before. The junk before a call (`143906` `IEE I I E NUVEE T`) is the backlog of a sender already over 0.4, read as before |
| 561 task 2 | 2026-10-08 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the low-confidence stretches read offline again at envelope cutoffs of 30, 40 and 60 Hz: `143951` reads `EUAK` where the reference has `EURD`; `221548` at 598 Hz `LEARED` and `US■GA`; `221851` `TH3` for `73`, and keying after `K` the reference does not hold. None agrees at any cutoff, so all stay low and the totals stand |
| 562 task 1 | 2026-10-08 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the owner's rule, a station's backlog from the mark at which its shape first reached 0.4 (work instruction 562), built and **not shipped**: 301 right, 15 wrong, **285**, 75 of 110 spaces, and the first recording read `ER C HAT`, a hard limit broken. The shape reaches 0.4 one to three letters into a real station's sending, so the cut took `F` of `FER`, `ES` of `ES OK`, `N TE` of `N TEMP`, W1AW's `PE`, KM3STU's `NOT` and a reply's first letters, while `143906` kept `NUVEE T`, its junk sender having passed 0.4 during the junk. Started a word gap earlier it read 287. The engine is as at HEAD |
| 562 task 2 | 2026-10-08 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | `221851`'s stretch cut at its `K`, 16.5 s: offline it reads `IBESTTH3<AR>W2LCQ DE NA8SBK` against `BEST 73 <AR> W2L CQ DE NA8SB K`, a leading `I` and `TH3` for `73`, so it stays low; live it reads `SESE E IE EIEA2LCQ DE NA8SBN`. The totals stand |
| 563 task 1 | 2026-10-08 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the app's tests stop their timers (work instruction 563, HM-DEC-267); nothing in the engine changed and every stretch reads as at HEAD |
| 564 task 1 | 2026-10-08 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | Hamlet sets the radio's AGC to SLOW on the CW tab (work instruction 564, HM-DEC-268); a receive setting, nothing in reading changed and every stretch reads as at HEAD |
| 566 task 2 | 2026-10-08 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the dah that comes apart (work instruction 566, HM-DEC-270): a dip inside a dah joined where the gap between two dit pieces is under the sender's inside-gap bottom and the three together are a dah, measured and **not shipped**: with the bottom at his p10, 240 (47 wrong, 4 letters in silences, the first recording `FER C DAT`); at two spreads under his centre, 289 (23 wrong, 4 in silences, `KKTURON` on KM3STU). The front-lost rule was not tried, the table showing none of that kind. The engine is as at HEAD |
| 567 | 2026-10-09 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the survey (work instruction 567, HM-DEC-271): every CW recording in the tree read once, `docs\cw-survey-2026-10-09.md`; this board read by its own scoring inside it, 297 exactly; nothing promoted |
| 568 | 2026-10-09 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the weak end (work instruction 568, HM-DEC-272): the grid breaks a 5 dB station into pieces of one length, so it never earns a window; a window for a station in pieces, judged on its own key-down, measured and **not shipped**: 299 here but invented 1 to 2, w1aw 2109, and two of the four 5 dB CQs still junk (`I H E EE IOEE EES`, `AT E0CA I N`). The engine is as at HEAD |
| 569 task 1 | 2026-10-09 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the lane bank (work instruction 569, HM-DEC-273): a lane every 25 Hz across the rig's passband at dits of 100, 60 and 40 ms, its marks in gates of its own, handed to nobody; every stretch as at HEAD. On `cq-18wpm-5db` its lanes at 600 and 625 Hz read 55 to 65 and 185 to 205 ms marks, two lengths from 1.8 s, shape 0.88; noise none; 15 per cent of the chain's CPU |
| 569 task 2 | 2026-10-09 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the handover, a bank lane's station to the sender gate where the grid has nothing within 50 Hz, built and kept **off by default**: on, the four 5 dB CQs read 17, 19, 19 and 20 of 21 where they read nothing, but this board fell to 281 (313 right, 17 wrong, **15 invented**), `221530` lost `EN FB WHEN I WA`, the carrier at seed 5195 printed one more letter, and none of the five working fixtures read half. Off, every stretch as at HEAD |
| 570 | 2026-10-12 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | the handover narrowed (work instruction 570, HM-DEC-274): a lane waits 3 s clear of the grid, the grid takes a station back, and a lane key-up under the scan's carrier line hands nothing on. On, it read 297 (317 right, 19 wrong, 1 invented, 86 of 110 spaces) and the four 5 dB CQs 13, 14, 16 and 19 of 21, but the carrier keyed at random printed at 5195 and 5209, so it ships off and this row is the board as at HEAD |
| 571 | 2026-10-13 | 318 of 353 | 20 | 1 | **297** | 0 | 83 of 110, 3 added | a shadow is told by its timing (work instruction 571, HM-DEC-275): a pitch two thirds of whose last ten marks start within 30 ms of a stronger station's, more than 50 Hz away, is a shadow and never picked, and a lane picked soon after a shadow is let go hands on no backlog. On, it read 297 (318 right, 20 wrong, 1 invented, 86 of 110 spaces) with the carrier at 5195 only and the four 5 dB CQs 13, 14, 16 and 19 of 21; but the stray figure on the 65 old captures rose from 21.6 to 21.9, so it ships off and this row is the board as at HEAD |
| 572 | 2026-10-14 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the handover ships on (work instruction 572, HM-DEC-276), the owner: *ship the lane handover on*; the board as shipped, 318 right, 20 wrong, 1 invented, 86 of 110 spaces with 3 added; the carrier at seed 5195 only of twenty; the four 5 dB CQs 13, 14, 16 and 19 of 21; the strays bar restated: no capture above six lone one- or two-element words per 10 s, the summed figure over the 65 old captures reported beside the board and not a condition |
| 573 | 2026-10-19 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the shadow rule reaches the grid, to 25 Hz (work instruction 573, HM-DEC-277): judged, the board held at 297 with the carrier at one seed and nothing in a silence, but W1AW fell to 2079 and the lockstep fixture's station did not read whole, so it ships off behind `CwShadow.JudgesTheGrid` and this row is the board as shipped, as at HEAD |
| 574 | 2026-10-19 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | a found weak station prints dits (work instruction 574, HM-DEC-278): traced, and none of the three rules offered was the one the table names, so none was built; the board as shipped, the four 5 dB CQs 13, 14, 16 and 19 of 21 |
| 565 | 2026-10-19 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the word line between the sender's two gap clusters (work instruction 565, HM-DEC-269): measured on, spaces fell to 73 of 110 with 2 added and letters held at 297, the missed word gaps already inside the letter cluster; it ships off and this row is the board as shipped, as at HEAD |
| 575 | 2026-10-19 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the split and a held lane (work instruction 575, HM-DEC-279): a letter cluster across √21 gap dits split there read 316 of 353 and 91 of 110 spaces with 20 added and broke the first recording; a held lane reading under its floor read 297 and 86 of 110 here; both ship off and this row is the board as shipped, as at HEAD |
| 576 | 2026-10-20 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | a held lane keeps reading, and the hold ends in a pause (work instruction 576, HM-DEC-280): a lane holding a weak station reads under its 12 dB floor and is let go once it has handed on no mark of half its sender's dit or longer for three of his word gaps; ships on, the board unchanged |
| 577 | 2026-10-20 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the hand whose dah is not twice his dit (work instruction 577, HM-DEC-281): two kinds from stable clusters under a jump of two, the dah at least 1.5 times the dit; chosen it read 293, KM3STU's reply 11 of 14, so it ships off and the board is unchanged |
| 578 | 2026-10-20 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the grid steps aside for a lane that reads a station whole (work instruction 578, HM-DEC-282): chosen it read 297 too, but the working receiver fixtures 6 of 81 with none at half and Ken nothing, so it ships off and the board is unchanged |
| 579 | 2026-10-20 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the hold waits for the station, and the lane that fits is handed on (work instruction 579, HM-DEC-283): with the grid stepping aside it read 297 too, but W1AW fell, so it ships off and the board is unchanged |
| 580 | 2026-10-20 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the fist bank (work instruction 580, HM-DEC-284): no engine change, the board unchanged |
| 581 | 2026-10-20 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the short dah measured on the fist bank (work instruction 581, HM-DEC-285): left off for the owner's ruling, the board unchanged |
| 581, ruled | 2026-10-20 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the short dah ships on with its dit floor at the owner's ruling on HM-DEC-285; the board as at 581 with the floor chosen, the random carrier within the restated limit of two (5195 and 5207 as measured at 581), a steady carrier silent |
| 582 | 2026-10-21 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the fade traced (work instruction 582, HM-DEC-286): a sender followed through a fade at its own pace, left off; the board unchanged |
| 583 | 2026-10-21 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the marks of a held lane its station's (work instruction 583, HM-DEC-287): measured with the grid stepping aside, both left off; the board unchanged |
| 584 | 2026-10-21 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | one finder, the bank finds every station (work instruction 584, HM-DEC-288): three rounds, 239 with it on, left off; the board unchanged |
| 585 | 2026-10-21 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | one finder, loudest first (work instruction 585, HM-DEC-289): three rounds, 253 with it on, left off and the one-finder line ended for now; the board unchanged |
| 586 | 2026-10-21 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | one finder, the opening (work instruction 586, HM-DEC-290): three rounds, 275 with it on, under 294, so the hard stop: left off and the one-finder line ended; the board unchanged |
| 587 | 2026-10-22 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | a mark is a column (work instruction 587, HM-DEC-291): three rounds, 153 with Columns on (22, 91, 153), left off; the board unchanged |
| 588 | 2026-10-26 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the sequence reader (work instruction 588, HM-DEC-292): three rounds, 187 with SequenceReader on (177, 231, 187), left off; the board unchanged |
| 589 | 2026-10-27 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the sequence reader, finished (work instruction 589, HM-DEC-293): three rounds, 275 with SequenceReader on (210, 275, 275), left off; the board unchanged |
| 590 | 2026-10-27 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the sequence reader, the cold read by pattern, silence as noise, a second station (work instruction 590, HM-DEC-294): three rounds, 293 with SequenceReader on (275, 285, 293), left off; the board unchanged |
| 591 | 2026-10-27 | 318 of 353 | 20 | 1 | **297** | 0 | 86 of 110, 3 added | the sequence reader, the opening and the silences (work instruction 591, HM-DEC-295): two rounds, 308 with SequenceReader on (300, 308), left off; the board unchanged |
| 591 ruled | 2026-10-27 | 325 of 353 | 13 | 4 | **308** | 1, on `221502` | 92 of 110, 13 added | the owner's ruling on HM-DEC-295: the sequence reader ships on, the board held at the figures it reads; the first recording reads `FF C HAT<BT> BEST 7V 73 <SK> KC4ZGP ■`, the random carrier reported |
| 593 | 2026-11-03 | 325 of 353 | 13 | 4 | **308** | 1, on `221502` | 92 of 110, 13 added | the reader learns a hand's gaps (HM-DEC-297): with `GapLearning` on 313, 328 of 353, 15 wrong, 0 invented, 91 of 110, 14 added, the first recording whole; left off; unchanged as shipped |
| 594 | 2026-11-03 | 325 of 353 | 13 | 4 | **308** | 1, on `221502` | 92 of 110, 13 added | the gap fit alone (HM-DEC-298): with `GapLearning` on 291, 309 of 353, 15 wrong, 3 invented, 89 of 110, 13 added, the first recording whole; left off; unchanged as shipped |
| 595 | 2026-11-04 | 325 of 353 | 13 | 4 | **308** | 1, on `221502` | 92 of 110, 13 added | validity is words (HM-DEC-299): with `GapLearning` on 286, 317 of 353, 21 wrong, 10 invented, 93 of 110, 16 added; left off; unchanged as shipped |
| 596 | 2026-11-04 | 325 of 353 | 13 | 4 | **308** | 1, on `221502` | 92 of 110, 13 added | two judges (HM-DEC-300): with `GapLearning` on 308, 328 of 353, 18 wrong, 2 invented, 94 of 110, 13 added; left off; unchanged as shipped |
| 597 | 2026-11-05 | 325 of 353 | 13 | 4 | **308** | 1, on `221502` | 92 of 110, 13 added | *learned reader, switch off* (HM-DEC-302): on 238, 251 of 353, 12 wrong, 1 invented, 9 in silence, 56 of 110, 3 added; unchanged as shipped |
| 598 | 2026-11-05 | 325 of 353 | 13 | 4 | **308** | 1, on `221502` | 92 of 110, 13 added | *learned reader, second model, switch off* (HM-DEC-303): on 286, 302 of 353, 13 wrong, 3 invented, 11 in silence, 70 of 110, 4 added, KM3STU 55 of 65; unchanged as shipped |
| 599 ruled | 2026-11-06 | 302 of 353 | 13 | 3 | **286** | 11 | 70 of 110, 4 added | *learned reader on - shipped*: the owner's ruling of 2026-11-06, HM-DEC-304; the learned reader, second model, is what Hamlet reads with, and the board is held at the figures it reads, KM3STU 55 of 65; the first recording reads `FER CHAT<BT> BEST 7V 73 <SK> KC4ZP DE WA`; the random carrier reported. Under the sequence reader, now off, 308 |
| 600 | 2026-11-07 | 302 of 353 | 13 | 3 | **286** | 11 | 70 of 110, 4 added | *probability plumbed - unchanged* (HM-DEC-305): the net's probability travels with each learned letter to the board, which keeps it beside its right/wrong; nothing printed changed, KM3STU 55 of 65, the first recording 26 of 27; the dimming line measured below |
| 604 ruled | 2026-12-22 | 327 of 353 | 17 | 13 | **297** | 11 | 87 of 110, 7 added | *DeepCW on - shipped*: the owner's ruling of 2026-12-22, HM-DEC-308; a published net, DeepCW, is what Hamlet reads with, and the board is held at the figures it reads, KM3STU 64 of 65; the first recording reads all 27, `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA`; the random carrier reported. Wrong and invented rise with it, from 13 and 3. Under the learned reader, now behind the switch, 286 |
| 605 task 3 | 2026-12-22 | 327 of 353 | 17 | 13 | **297** | 11 | 87 of 110, 7 added | *check readings on* (HM-DEC-309): nothing printed moves; dimmed 3 wrong and 0 right, from none of either, and 1 of the 11 in silences |
| 605 task 4 | 2026-12-22 | 329 of 354 | 16 | 13 | **300** | 11 | 87 of 109, 7 added | *a reference corrected, not Hamlet*: `H RD` to `HARD` on `221745`. The dimmed `A` it lacked is now right, so dimmed 2 wrong and 1 right. With the 13 rows of `docs\unit605-references.md` taken it would read 320; none is |
| 606 task 2 | 2026-12-23 | 343 of 363 | 10 | 13 | **320** | 11 | 92 of 114, 6 added | *six references corrected: fairer marking, not better reading*. The same printed letters score 300 against the references as they were: 329 of 354, 16 wrong, 87 of 109 spaces, 7 added. Which check readings vote changed too (HM-DEC-310); no letter, space or dimming moves on the board |

### The dimming line (work instruction 600, HM-DEC-305)

A learned letter is dimmed where the net's probability for it, the softmax at the first output frame it was emitted on, is under one half. Counted on the board's own alignment: wrong is substituted or inserted, a letter on a free end is not scored, a truth letter never printed is not a letter. Measured, not moved: the line stays at one half for the owner.

| set | letters scored | line | under: right / wrong | at or over: right / wrong |
|---|---|---|---|---|
| the twelve-plus-three | 317 (304 right, 13 wrong) | 0.25 | 0 / 0 | 304 / 13 |
| | | **0.50** | **3 / 2** | **301 / 11** |
| | | 0.75 | 22 / 6 | 282 / 7 |
| the fist bank, every row | 5513 (5310 right, 203 wrong) | 0.25 | 2 / 11 | 5308 / 192 |
| | | 0.50 | 97 / 99 | 5213 / 104 |
| | | 0.75 | 553 / 174 | 4757 / 29 |
| W1AW | 2137 (2133 right, 4 wrong) | 0.50 | 2 / 0 | 2131 / 4 |
| Ken N3AFS, 0-120 s | 73 (54 right, 19 wrong) | 0.50 | 2 / 4 | 52 / 15 |
| Bryan KB2UZK/M, 120-300 s | 138 (126 right, 12 wrong) | 0.50 | 1 / 3 | 125 / 9 |
| the first recording | 26 (26 right) | 0.50 | 0 / 0 | 26 / 0 |

**The 11 letters printed in the board's silences: none under one half.** `B` 0.989 (`200157`), `Q` 0.983, `E` 0.791, `E` 0.642 (`143906`), `I` 0.945, `C` 0.514, `E` 0.985 (`143951`), `W` 0.999 (`144020`), `I` 0.699 (`221502`), `E` 0.891, `C` 0.986 (`121414`).

The twelve-plus-three by probability, right / wrong: under 0.3 none; 0.3-0.4 1 / 1; 0.4-0.5 2 / 1; 0.5-0.6 6 / 2; 0.6-0.7 7 / 2; 0.7-0.8 14 / 0; 0.8-0.9 30 / 2; 0.9-1.0 244 / 5.

### The dimming line under DeepCW (work instruction 604, HM-DEC-308)

Counted the same way, with DeepCW's own probability for each letter. The line stays at one half for the owner. The fist bank was not counted.

| set | letters scored | line | under: right / wrong | at or over: right / wrong |
|---|---|---|---|---|
| the twelve-plus-three | 348 (331 right, 17 wrong) | 0.25 | 0 / 0 | 331 / 17 |
| | | **0.50** | **0 / 0** | **331 / 17** |
| | | 0.75 | 2 / 2 | 329 / 15 |
| W1AW | 2149 (2141 right, 8 wrong) | 0.50 | 0 / 0 | 2141 / 8 |
| Ken N3AFS, 0-120 s | 75 (53 right, 22 wrong) | 0.50 | 0 / 1 | 53 / 21 |
| Bryan KB2UZK/M, 120-300 s | 142 (130 right, 12 wrong) | 0.50 | 0 / 2 | 130 / 10 |
| the first recording | 27 (27 right) | 0.50 | 0 / 0 | 27 / 0 |

**The line catches almost nothing.** On the twelve-plus-three 14 of the 17 wrong letters carry 0.9 or more, and none of the 11 letters in the board's silences is under one half.

## Scans (work instruction 544, HM-DEC-248)

R88 is lifted for the scan catches work instruction 544 names; three are in the tree. `TheStrongStationsOverTests.TheScansTable` reads each station catch through the app's chain at the scan's passband (pitch 600 Hz, filter 500 Hz) and scores it against the session's offline read. **Every reference is pending until the owner confirms it by ear: pending stretches are scored and reported, never totalled.** When he confirms one, it joins the total.

| unit | catch | tone | reference | right | wrong | printed |
|---|---|---|---|---|---|---|
| 544 before (as at HEAD) | `catch-153810-7033367` | 860 Hz | **pending** | 103 of 152 | 39 | `A S A H HE MATRESS ISSOFT ESCANT FIN IA SAFESAEMTWI IEOUT WAE EHEE<BT> IV VER H TG SACK PAIN SOTHIW TIEUGODAY HAVE RM OTINE6 KKUAEESMG STT FMEEU RMYT MSEE WHATITA ISTE IHEE<BT> <BT>IREMEMBER AT M` |
| 544 task 1 | `catch-153810-7033367` | 860 Hz | **pending** | 109 of 152 | 33 | `A S A H HE MATRESS ISSOFT ESCANT FIN IA SAFESAEMTWI IEOUT WAE EHEE<BT> IV VER H TD SACK PAIN SOTHIS TIEURSDAY HAVE RM UTINE6 KKUAEESMG STT FMEEU RAYT MSEE WHATITA ISTE IHEE<BT> <BT>IREMEMBER AT I` |
| 544 before (as at HEAD) | `catch-154819-7050903` | 470 Hz | **pending** | 25 of 35 | 6 | `N E ANEI BTW■ I E GG IRIATE YOUR NICE KEYI N` |
| 544 task 1 | `catch-154819-7050903` | 470 Hz | **pending** | 25 of 35 | 6 | as before |

**The references, for the owner to confirm by ear:**

- `catch-153810-7033367`, 860 Hz: `THE MATRESS IS SOFT ES CANT FIND A SAFE SPOT WITHOUT PAIN HEE IVE NEVER HAD BACK PAIN SO THIS THURSDAY HAVE ROUTINE X EEE KK UW ESGG TO ASK FOR XRAY TO SEE WHAT I TWINTED HEE<BT> I REMEMBER AT AGE`
- `catch-154819-7050903`, 470 Hz: `KS AND BTW, I AGGREIRIATE YOUR NICE KEYIE R`

## W1AW, the session of 2026-10-07 (work instruction 554, HM-DEC-258)

R88 is lifted for the four pieces of W1AW's 20:00 UTC fast code practice of 2026-10-07, captured automatically
(`tests\fixtures\cw\captured\w1aw-2026-10-07\piece-01` to `piece-04`, five minutes each, 19:59 to 20:18 UTC): the
preamble at 14 WPM, the 35 WPM text and the 30 WPM text. `TheW1awTableTests.TheW1awTable` reads each piece cold through
the live path, as the twelve are read, and scores it stretch by stretch. A letter belongs to the stretch its last mark
ends in. **Invented** is a letter whose marks overlap none of the offline read's, at any pitch, since no other station keyed
through the session. The table is its own, with its own total, because at two thousand letters it would swamp the twelve.
**The guard holds it**: `TheScoreboardGuardsCwTests.TheW1awTableFallsNowhere` fails if its score falls below the last row
here.

**The reference** is the offline read of each piece, `TheW1awTableTests.EachPieceReadOffline`. The read is non-causal: an
envelope at the sheet's pitch, cut at half the key-down level of each ten seconds, and a mark kept only where its top
reaches within 3 dB of it. The AGC lifts the noise in a word gap over the old midpoint cut. Marks and gaps are classed
against the forty marks around each one. The reference is anchored on the live text (`TheOfflineReadAgainstLive` sets the
two side by side) and on English where either stumbled. A stretch is **high** where the offline read and the live text agree
on every word, and **medium** where any word differed or was put to English. Left out, unscored: piece 1's first QST; the
west coast station's call in piece 2, a run of dahs after K that neither read can part; the `E` and the `TEA` sent between
`<AS>` and `<BT>`, which the reads do not agree on; and the Y the boundary cuts between pieces 3 and 4. 43 stretches, 18
high and 25 medium, 2151 letters, all totalled.

| unit | date | score | right | wrong | invented | spaces right | what changed |
|---|---|---|---|---|---|---|---|
| 554 baseline | 2026-10-07 | **2044** | 2081 of 2151 | 37 | 0 | 437 of 440, 20 added | HEAD before the unit (`f4bd0d96`) |
| 554 task 1 | 2026-10-07 | **2059** | 2096 of 2151 | 37 | 0 | 437 of 440, 20 added | E and T inside a word are not noise |
| 554 task 2 | 2026-10-07 | **2097** | 2116 of 2151 | 19 | 0 | 438 of 440, 11 added | a mark read by level stands at its sender's level |
| 554 task 3 | 2026-10-07 | **2097** | 2116 of 2151 | 19 | 0 | 438 of 440, 11 added | the table and its guard; nothing that reads changed |
| 555 task 1 | 2026-10-07 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | three one-mark letters in a row are dropped only where each is printed alone as a word |
| 555 task 2 | 2026-10-07 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | a passband already known is held until a new reading replaces it; nothing that reads changed |
| 555 task 3 | 2026-10-07 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | H at 35 WPM traced; nothing that reads changed |
| 556 task 1 | 2026-10-07 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | a reply begins where the other ends; nothing that reads changed |
| 556 task 2 | 2026-10-07 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | the owner's ruling recorded; no code changed |
| 556 task 3 | 2026-10-07 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | word spaces found by cause on the twelve; nothing changed |
| 556 task 4 | 2026-10-07 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | the broken dahs traced; a down step from the sender's own gaps read 783 here and did not ship; nothing changed |
| 556 task 5 | 2026-10-07 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | the weak fast station traced; nothing changed |
| 557 task 1 | 2026-10-08 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | a floor under the fastest dit measured (2112 at 48 WPM, 2108 at 40 counted for every sender) and not shipped; nothing changed |
| 557 task 2 | 2026-10-08 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | the carrier and noise under each floor reported; nothing changed |
| 558 task 1 | 2026-10-08 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | a candidate's provisional window measured at 2111 on and kept off; nothing that reads changed |
| 559 task 1 | 2026-10-08 | **2112** | 2131 of 2151 | 19 | 0 | 438 of 440, 11 added | KM3STU traced; the candidate windows measured at 2111 on and kept off; nothing that reads changed |
| 560 task 1 | 2026-10-08 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the candidate windows ship at the owner's word, accepting their cost of one letter here (HM-DEC-264); **the guard holds the table here, by the owner's ruling** |
| 560 task 2 | 2026-10-08 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the cold re-read in a candidate's window read 1887 here and was reverted; nothing that reads changed |
| 561 task 1 | 2026-10-08 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | a station is first printed only once its shape has reached 0.4 (HM-DEC-265); W1AW reached it before every pick, nothing changed |
| 561 task 2 | 2026-10-08 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | test only; nothing that reads changed |
| 562 task 1 | 2026-10-08 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the backlog from where the shape reached 0.4 read 2112 here (437 of 440 spaces) but 285 on the twelve-plus-three with the first recording broken, and was not shipped |
| 562 task 2 | 2026-10-08 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | test only; nothing that reads changed |
| 563 task 1 | 2026-10-08 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the app's tests stop their timers; nothing that reads changed |
| 564 task 1 | 2026-10-08 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | AGC SLOW in CW; nothing that reads changed |
| 566 task 2 | 2026-10-08 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the dip join measured and not shipped: 1776 with the bottom at the sender's p10, 2107 at two spreads under his centre; none of this table's 20 wrong is a dah with a dip |
| 567 | 2026-10-09 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the survey read this table by its own scoring, 2111 exactly; nothing promoted |
| 568 | 2026-10-09 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | windows for stations in pieces read 2109 here (21 wrong) and were not shipped |
| 569 task 1 | 2026-10-09 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the lane bank runs beside the grid and hands nothing on; the same text read |
| 569 task 2 | 2026-10-09 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the handover read 2111 here too, on; it ships off, as the twelve-plus-three fell |
| 570 | 2026-10-12 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the handover narrowed read 2111 here too, on; it ships off, as the carrier keyed at random printed at a second seed |
| 571 | 2026-10-13 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the shadow rule read 2111 here too, on; it ships off, as the stray figure on the old captures rose 0.3 |
| 572 | 2026-10-14 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the handover ships on (HM-DEC-276); the same text read, on as shipped |
| 573 | 2026-10-19 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the shadow rule judging the grid to 25 Hz read 2079 here (2115 of 2151, 36 wrong, 0 invented), most of it piece 1's 13 and 10 WPM stretch at 198 to 240 s; it ships off, and this row is as shipped |
| 574 | 2026-10-19 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | traced, no rule shipped (HM-DEC-278); as shipped |
| 565 | 2026-10-19 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the word line between the clusters read 2111 here too, on; it ships off (HM-DEC-269); as shipped |
| 575 | 2026-10-19 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the split at the word midpoint read 2111 here, unchanged; a held lane reading under its floor read 2101 (2129 of 2151, 20 wrong, 8 invented, 437 of 440), printing `M T TAT TM E` in the pause after `W1AW <AS>` on piece 2; both off (HM-DEC-279); as shipped |
| 576 | 2026-10-20 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | a held lane keeps reading, and the hold ends in a pause (HM-DEC-280): on piece 2 the 800 Hz lane is let go during `W1AW <AS>`, before the pause, and the pause prints nothing; ships on, unchanged |
| 577 | 2026-10-20 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the hand whose dah is not twice his dit (HM-DEC-281): chosen it read 2111 too; it ships off for the twelve-plus-three, the CQs and the carrier, unchanged |
| 578 | 2026-10-20 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the grid steps aside for a lane that reads a station whole (HM-DEC-282): chosen it read 2111 too; it ships off for the working fixtures and Ken, unchanged |
| 579 | 2026-10-20 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the hold waits for the station, and the lane that fits is handed on (HM-DEC-283): chosen with the grid stepping aside it read 2103 with 8 invented in the pause after `W1AW <AS>`, so it ships off, unchanged |
| 580 | 2026-10-20 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the fist bank (HM-DEC-284): no engine change, unchanged |
| 581 | 2026-10-20 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440, 11 added | the short dah (HM-DEC-285): left off, unchanged |
| 581, ruled | 2026-10-20 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | the short dah ships on (HM-DEC-285, the owner's ruling); unchanged |
| 582 | 2026-10-21 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | the fade (HM-DEC-286): left off, unchanged |
| 583 | 2026-10-21 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | the marks of a held lane (HM-DEC-287): left off, unchanged |
| 584 | 2026-10-21 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | one finder (HM-DEC-288): 2111 with 3 invented on, left off; unchanged |
| 585 | 2026-10-21 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | one finder, loudest first (HM-DEC-289): 2098 with 8 invented on, left off; unchanged |
| 586 | 2026-10-21 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | one finder, the opening (HM-DEC-290): 2124 with 1 invented on, left off by the hard stop; unchanged |
| 587 | 2026-10-22 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | a mark is a column (HM-DEC-291): 1758 with Columns on (-52, 1468, 1758), left off; unchanged |
| 588 | 2026-10-26 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | the sequence reader (HM-DEC-292): 1764 with SequenceReader on (2024, 1526, 1764), left off; unchanged |
| 589 | 2026-10-27 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | the sequence reader, finished (HM-DEC-293): 2070 with SequenceReader on (1882, 1910, 2070), left off; unchanged |
| 590 | 2026-10-27 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | the cold read by pattern, silence as noise, a second station (HM-DEC-294): 2104 with SequenceReader on (2104, 2104, 2104), left off; unchanged |
| 591 | 2026-10-27 | **2111** | 2131 of 2151 | 20 | 0 | 438 of 440 | the opening and the silences (HM-DEC-295): 2101 with SequenceReader on (2101, 2101), left off; unchanged |
| 591 ruled | 2026-10-27 | **2101** | 2125 of 2151 | 24 | 0 | 440 of 440, 8 added | the owner's ruling on HM-DEC-295: the sequence reader ships on, the table held at the figures it reads |
| 593 | 2026-11-03 | **2101** | 2125 of 2151 | 24 | 0 | 440 of 440, 8 added | the reader learns a hand's gaps (HM-DEC-297): 2098 with `GapLearning` on, 26 wrong, 10 added; left off; unchanged as shipped |
| 594 | 2026-11-03 | **2101** | 2125 of 2151 | 24 | 0 | 440 of 440, 8 added | the gap fit alone (HM-DEC-298): 2098 with `GapLearning` on, 26 wrong, 10 added; left off; unchanged as shipped |
| 595 | 2026-11-04 | **2101** | 2125 of 2151 | 24 | 0 | 440 of 440, 8 added | validity is words (HM-DEC-299): 2103 with `GapLearning` on, 23 wrong; left off; unchanged as shipped |
| 596 | 2026-11-04 | **2101** | 2125 of 2151 | 24 | 0 | 440 of 440, 8 added | two judges (HM-DEC-300): 2099 with `GapLearning` on, 25 wrong, 440 of 440, 9 added; left off; unchanged as shipped |
| 597 | 2026-11-05 | **2101** | 2125 of 2151 | 24 | 0 | 440 of 440, 8 added | *learned reader, switch off* (HM-DEC-302): on 2048, 2063 of 2151, 15 wrong, 0 invented, 368 of 440, 9 added; unchanged as shipped |
| 598 | 2026-11-05 | **2101** | 2125 of 2151 | 24 | 0 | 440 of 440, 8 added | *learned reader, second model, switch off* (HM-DEC-303): on 2128, 2132 of 2151, 4 wrong, 0 invented, 402 of 440, 3 added; unchanged as shipped |
| 599 ruled | 2026-11-06 | **2128** | 2132 of 2151 | 4 | 0 | 402 of 440, 3 added | *learned reader on - shipped*: the owner's ruling of 2026-11-06, HM-DEC-304; the table held at the figures the learned reader reads. Under the sequence reader, now off, 2101 |
| 600 | 2026-11-07 | **2128** | 2132 of 2151 | 4 | 0 | 402 of 440, 3 added | *probability plumbed - unchanged* (HM-DEC-305): at one half 2 letters under, both right; 2131 right and 4 wrong at or over |
| 604 ruled | 2026-12-22 | **2133** | 2141 of 2151 | 8 | 0 | 438 of 440, 4 added | *DeepCW on - shipped*: the owner's ruling of 2026-12-22, HM-DEC-308; the table held at the figures DeepCW reads. Under the learned reader 2128 |
| 605 task 4 | 2026-12-22 | **2135** | 2142 of 2151 | 7 | 0 | 438 of 440, 4 added | *a reference corrected, not Hamlet*: `MIKROWAVE` to `MICROWAVE` in `piece-04`. Check readings on (HM-DEC-309), nothing printed moved: dimmed 1 wrong and 0 right, from none |

**The fist bank** (work instruction 580, HM-DEC-284): ninety-six hands with a truth, every dah over dit of 1.6, 2.0, 2.5 and 3.0 at 10, 15, 20 and 25 WPM, 5, 10 and 20 dB, flat and fading, generated at test time from their recipes (`tests\Hamlet.RadioEngine.Tests\Cw\Fixtures\CwFistBank.cs`) and read by the survey as a group of its own, its matrices in `docs\cw-survey-2026-10-09.md` under `The fist bank`. A yardstick, not yet a guard.

**A trace recording, not scored** (work instruction 574, HM-DEC-278): `cw-2026-10-19-141708`, Ken's QSO with KB2UZK on 7.0519 MHz, placed by the owner's order of 2026-10-19 (*"put it in"*), is on neither table. Nobody wrote down what Ken sent, so it has no truth; the survey reads it with the old captures.

### W1AW stretches at unit 554 task 3

| piece | stretch | confidence | reference | printed | right | spaces right | missing | added | wrong | invented |
|---|---|---|---|---|---|---|---|---|---|---|
| `piece-01` | 64.5-103.7 s | medium | `QST QST DE W1AW W1AW W1AW QST QST QST DE W1AW W1AW` | `QST QST DE W1AW W1AW W1AW QST QST QST DE W1AW W1AW` | 39 of 39 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-01` | 103.7-150.6 s | medium | `W1AW QST QST QST DE W1AW W1AW W1AW THE COMPLETE W1AW SCHEDULE` | `W1AW QST QST QST DE W1AW W1AW W1AW THE COMPL W1AW SCHEDULE` | 47 of 50 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-01` | 150.6-198.1 s | medium | `APPEARS IN THE SEPTEMBER 2026 ISSUE OF QST ON PAGE 28. PRACTICE AT` | `APPEARS IN THE SEPTEMBER 2026 ISSUE OF QST ON PAGE 28. PRACTICE AT` | 54 of 54 | 12 of 12 | 0 | 0 | 0 | 0 |
| `piece-01` | 198.1-240.3 s | medium | `35 30 25 20 15 13 AND 10 WPM FOLLOWS. THE NEXT` | `35 30 25 20 15 13 AND 10 WPM FOLLOWS. THE NEXT` | 35 of 35 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-01` | 240.4-279.9 s | high | `QUALIFYING RUNS SENT BY W1AW WILL BE ON OCTOBER 5 AT 4` | `QUALIFYING RUNS SENT BY W1AW WILL BE ON OCTOBER 5 AT 4` | 43 of 43 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-01` | 279.9-299.9 s | medium | `PM EDT, OCTOBER 7 AT 7 PM ED` | `PM EDT, OCTOBER 7 AT 7 PM ED` | 21 of 21 | 7 of 7 | 0 | 0 | 0 | 0 |
| `piece-02` | 0-36 s | medium | `T, AND OCTOBER 8 AT 10 PM EDT. WEST COAST STATION` | `T, AT IOCTOBER 8 AT 10 PM EDT. WEST COAST STATION` | 37 of 39 | 9 of 10 | 1 | 1 | 2 | 0 |
| `piece-02` | 41-95.2 s | high | `WILL TRANSMIT THE OFFICIAL ARRL QUALIFYING RUN ON THURSDAY, OCTOBER 29 AT` | `WILL TRANSMIT THE OFFICIAL ARRL QUALIFYING RUN ON THURSDAY, OCTOBER 29 AT` | 62 of 62 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-02` | 95.2-144.6 s | high | `9 PM PDT, OR OCTOBER 30 AT 0400Z, ON 3581.5. THE SPEEDS` | `9 PM PDT, OR OCTOBER 30 AT 0400Z, ON 3581.5. THE SPEEDS` | 44 of 44 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-02` | 144.7-188.1 s | medium | `WILL RUN FROM 10 TO 35 WPM. <AR> TEXT IS FROM OCTOBER` | `WILL RUN FROM 10 TO 35 WPM. <AR> TEXT IS FROM OCTOBER` | 39 of 39 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-02` | 188.1-226.7 s | high | `2024 QST PAGE 51 35 WPM TEXT FOLLOWS <AR> <BT> QST DE` | `2024 QST PAGE 51 35 WPM TEXT FOLLOWS <AR> <BT> QST DE` | 36 of 36 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-02` | 226.7-236.9 s | high | `W1AW <AS>` | `W1AW <AS>` | 5 of 5 | 1 of 1 | 0 | 0 | 0 | 0 |
| `piece-02` | 237.6-251.1 s | medium | `<BT> NOW 35 WPM <BT> 8 FEET LONG AND AT LEAST 30` | `<BT> NOW 35 WPM <BT> 8 F LONG AND AT LEAST 30` | 28 of 31 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-02` | 251.1-267.5 s | medium | `INCHES DEEP. THEN LAY THE GROUND ROD AT THE BOTTOM OF THE` | `INCHES DEEP. THEN LAY T IE GROUND ROD AT THE BOTTOM OF THE` | 45 of 46 | 11 of 11 | 0 | 1 | 1 | 0 |
| `piece-02` | 267.5-287.6 s | high | `TRENCH AND MAKE YOUR CONNECTION USING A CRIMP OR WELDED NOT SOLDERED` | `TRENCH AND MAKE YOUR CONNECTION USING A CRIMP OR WELDED NOT SOLDERED` | 57 of 57 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-02` | 287.7-299.9 s | medium | `CONNECTOR. PACK THE BOTTOM OF THE TRENC` | `CONNECTOR. PACK THE BOTTOM OF THE TRENC` | 33 of 33 | 6 of 6 | 0 | 0 | 0 | 0 |
| `piece-03` | -0.1-21.9 s | medium | `H WITH GROUND ENHANCEMENT MATERIAL GEM BEFORE BURYING THE GROUND ROD. YOU` | `S WITH GROUND ENHANCEMENT MATERIAL GEM BEFORE BURYING THE GROUND ROD. YOU` | 61 of 62 | 11 of 11 | 0 | 0 | 1 | 0 |
| `piece-03` | 22-41.8 s | medium | `CAN GET GEM FROM AN ELECTRICAL SUPPLY HOUSE. ATTACH THE GROUND TO` | `CAN GET GEM FROM AN ELECTRICAL SUPPLY HOUSE. ATTAC I THE GROUND TO` | 53 of 54 | 11 of 11 | 0 | 1 | 1 | 0 |
| `piece-03` | 41.8-58.1 s | high | `THE ANTENNA S RADIAL PLATE AND BOND CONNECT IT TO YOUR MAIN` | `THE ANTENNA S RADIAL PLATE AND BOND CONNECT IT TO YOUR MAIN` | 48 of 48 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-03` | 58.1-79.8 s | high | `STATION GROUND ROD. THIS BONDING SHOULD ALSO INCLUDE THE HOME S ELECTRIC` | `STATION GROUND ROD. THIS BONDING SHOULD ALSO INCLUDE THE HOME S ELECTRIC` | 61 of 61 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-03` | 79.8-112.6 s | high | `UTILITY GROUND ROD. MICROWAVELENGTHS THE LAST THREE MICROWAVELENGTHS COLUMNS DESCRIBED MICROWAVE TRANSVERTERS` | `UTILITY GROUND ROD. MICROWAVELENGTHS THE LAST THREE MICROWAVELENGTI I COLUMNS DESCRIBED MICROWAVE TRANSVERTERS` | 96 of 98 | 11 of 11 | 0 | 1 | 2 | 0 |
| `piece-03` | 112.7-138.4 s | high | `THE BASIC TRANSVERTER, THE LOCAL OSCILLATOR, AND TESTING AND TROUBLESHOOTING. I HOPE` | `THE BASIC TRANSVERTER, THE LOCAL OSCILLATOR, AND TESTING AND TROUBLESHOOTING. I HOPE` | 73 of 73 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-03` | 138.4-157.5 s | medium | `THAT YOU HAVE BEEN INSPIRED TO ATTEMPT A TRANSVERTER. AT SOME POINT,` | `THAT YOU HAVE BEEN INSPIR D TO ATTEMPT A TRANSVERTER. AT SOME POINT,` | 56 of 57 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-03` | 157.5-177.3 s | high | `YOU WILL WANT TO VERIFY ITS PERFORMANCE. AFTER BENCH DASH TESTING A` | `YOU WILL WANT TO VERIFY ITS PERFORMANCE. AFTER BENCH DASH TESTING A` | 56 of 56 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-03` | 177.3-194.3 s | high | `TRANSVERTER, IT S TIME TO MAKE SOME CONTACTS. THE FIRST ONE IS` | `TRANSVERTER, IT S TIME TO MAKE SOME CONTACTS. THE FIRST ONE IS` | 51 of 51 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-03` | 194.4-219.4 s | high | `USUALLY ACROSS THE BACKYARD, WITH VERY LOUD SIGNALS, WHICH CAN BE MISLEADING.` | `USUALLY ACROSS THE BACKYARD, WITH VERY LOUD SIGNALS, WHICH CAN BE MISLEADING.` | 66 of 66 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-03` | 219.4-236.3 s | medium | `INCREASE THE DISTANCE TO DOWN THE ROAD, THEN A FEW MILES, AND` | `INTNR TSE THE DISTANCE TO DOWN THE ROAD, THEN A FEW MILES, AND` | 46 of 50 | 11 of 11 | 0 | 1 | 4 | 0 |
| `piece-03` | 236.3-252.5 s | medium | `FINALLY, SOME REAL DX AT TENS OR <BT> END OF 35WPM TEXT` | `FINALLY, SOME REAL DX A NS OR <BT> END OF 35WPM TEXT` | 38 of 41 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-03` | 252.5-258 s | high | `<BT> QST DE W1AW <AS>` | `<BT> QST DE W1AW <AS>` | 11 of 11 | 4 of 4 | 0 | 0 | 0 | 0 |
| `piece-03` | 261.4-283.4 s | medium | `<BT> NOW 30 WPM <BT> HUNDREDS OF KILOMETERS. IF YOU CAN OPERATE` | `<BT> NOW 30 WPM <BT> HUNDREDS OF KILOMETEA S. IF YOU CAN OPERATE` | 45 of 46 | 11 of 11 | 0 | 1 | 1 | 0 |
| `piece-03` | 283.4-299.9 s | high | `NEXT TO ANOTHER STATION, PERHAPS AT A ROVER SITE,` | `NEXT TO ANOTHER STATION, PERHAPS AT A ROVER SITE,` | 41 of 41 | 8 of 8 | 0 | 0 | 0 | 0 |
| `piece-04` | 1.7-23.7 s | high | `CAN COMPARE SIGNALS. THE NORTH EAST WEAK SIGNAL GROUP AND THE SAN` | `CAN COMPARE SIGNALS. THE NORTH EAST WEAK SIGNAL GROUP AND THE SAN` | 54 of 54 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-04` | 23.7-48.5 s | medium | `DIEGO MIKROWAVE GROUP GET TOGETHER TO COMPARE AND MEASURE STATIONS. IT IS` | `DIEGO MIK ROWAVE GROUP G OGETHER TO COMPARE AND MEASURE STATIONS. IT IS` | 59 of 62 | 11 of 11 | 0 | 1 | 0 | 0 |
| `piece-04` | 48.5-76.4 s | medium | `A CHANCE TO COMPARE MINIMUM DISCERNABLE SIGNAL AND TRANSMIT EFFECTIVE RADIATED POWER` | `A CHANCE TO COMPARE MINIMUM DISCERNABLE SIGNAL AND TRANSMIT EFFECTIVE RADIATED POWER` | 73 of 73 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-04` | 76.4-97 s | medium | `ERP TESTS ON 10 GHZ AND HIGHER BANDS. THESE TESTS REQUIRE SOME` | `ERP TESTS ON 10 GHZ AND I EGHER BANDS ■ THES STS REQUIRE SOME` | 45 of 51 | 11 of 11 | 0 | 2 | 3 | 0 |
| `piece-04` | 97-120.8 s | high | `DEDICATED EQUIPMENT THAT MOST MICROWAVERS DON T HAVE. SO, WHAT CAN BE` | `DEDICATED EQUIPMENT THAT MOST MICROWAVERS DON T HAVE. SO, WHAT CAN BE` | 58 of 58 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-04` | 120.9-148.5 s | medium | `DONE WITH SIMPLE EQUIPMENT AT A LOW COST? VERIFYING PERFORMANCE RELATIVE TRANSMIT` | `DONE WITH SIMPLE EQUIPMENT AT A LMWCOST? VERIFYING PERFORMANCE RELATIVE TRANSMIT` | 69 of 70 | 10 of 11 | 1 | 0 | 1 | 0 |
| `piece-04` | 148.6-174.2 s | medium | `ERP IS PRETTY STRAIGHTFORWARD. DETECT THE RADIATED SIGNAL WITH A SECOND ANTENNA` | `ERP IS PRETTY STRAIGHTFORWARD. DETECT THE RADIATED SIGNAL WITH A SECOND ANTENNA` | 68 of 68 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-04` | 174.2-196.3 s | high | `AT A REASONABLE DISTANCE USING A POWER INDICATOR OR THE TINYSA ULTRA` | `AT A REASONABLE DISTANCE USING A POWER INDICATOR OR THE TINYSA ULTRA` | 57 of 57 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-04` | 196.3-227.5 s | medium | `SPECTRUM ANALYZER AND ADJUST FOR THE MAXIMUM. AT MICROWAVE FREQUENCIES, PERFORMANCE IS` | `SPECTRUM ANALYZER AND ADJUST FOR THE MAXIMUM. AT MICROWAVE FREQUENCIES, PERFORMANCE IS` | 75 of 75 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-04` | 227.5-248.3 s | medium | `DETERMINED BY THE NOISE FIGURE NF MORE THAN GAIN. MEASURING NF IS` | `DETERMINED BY THE NOISE FIGURE NF MORE THAN GAIN. MEASURING NF IS` | 54 of 54 | 11 of 11 | 0 | 0 | 0 | 0 |
| `piece-04` | 248.3-272.3 s | medium | `DIFFICULT. THE TINYSA ULTRA CAN MEASURE NF BUT REQUIRES A CALIBRATED <BT>` | `DIFFICULT. THE TINK SA ULTRE CAN MEASURE NF BUT REQUIRES A CALIBA ATED <BT>` | 56 of 59 | 11 of 11 | 0 | 2 | 3 | 0 |
| `piece-04` | 272.3-299.9 s | medium | `END OF 30WPM TEXT <BT> QST DE W` | `END OF 30WPM TEXT <BT> QST DE WE` | 21 of 21 | 7 of 7 | 0 | 0 | 0 | 0 |

## Wild hands

Work instruction 592, HM-DEC-296. Two real hands on `cw-2026-10-19-141708`, scored against `cw-2026-10-19-141708.truth.md`, **a draft the owner corrects by ear, so these are reported and not guarded**. Every later unit that touches the reader appends a row.

| unit | date | Ken N3AFS, 0-120 s: right | wrong | invented | spaces | Bryan KB2UZK/M, 120-300 s: right | wrong | invented | spaces |
|---|---|---|---|---|---|---|---|---|---|
| 592 baseline | 2026-11-03 | 43 of 76 | 25 | 0 | 11 of 16, 7 added | 118 of 144 | 17 | 0 | 36 of 40, 19 added |
| 593, as shipped | 2026-11-03 | 43 of 76 | 25 | 0 | 11 of 16, 7 added | 118 of 144 | 17 | 0 | 36 of 40, 19 added |
| 593, `GapLearning` on, not shipped | 2026-11-03 | 37 of 76 | 30 | 1 | 12 of 16, 9 added | 123 of 144 | 15 | 1 | 35 of 40, 12 added |
| 594, as shipped | 2026-11-03 | 43 of 76 | 25 | 0 | 11 of 16, 7 added | 118 of 144 | 17 | 0 | 36 of 40, 19 added |
| 594, `GapLearning` on, not shipped | 2026-11-03 | 43 of 76 | 25 | 0 | 12 of 16, 7 added | 122 of 144 | 15 | 1 | 36 of 40, 11 added |
| 595, as shipped | 2026-11-04 | 43 of 76 | 25 | 0 | 11 of 16, 7 added | 118 of 144 | 17 | 0 | 36 of 40, 19 added |
| 595, `GapLearning` on, not shipped | 2026-11-04 | 43 of 76 | 25 | 0 | 12 of 16, 8 added | 123 of 144 | 14 | 1 | 35 of 40, 12 added |
| 596, as shipped | 2026-11-04 | 43 of 76 | 25 | 0 | 11 of 16, 7 added | 118 of 144 | 17 | 0 | 36 of 40, 19 added |
| 596, `GapLearning` on, not shipped | 2026-11-04 | 43 of 76 | 25 | 0 | 12 of 16, 7 added | 123 of 144 | 14 | 1 | 36 of 40, 11 added |
| 597, as shipped, *learned reader, switch off* | 2026-11-05 | 43 of 76 | 25 | 0 | 11 of 16, 7 added | 118 of 144 | 17 | 0 | 36 of 40, 19 added |
| 597, *learned reader* on, not shipped | 2026-11-05 | 51 of 76 | 20 | 0 | 8 of 16, 2 added | 127 of 144 | 9 | 0 | 29 of 40, 1 added |
| 598, as shipped, *learned reader, second model, switch off* | 2026-11-05 | 43 of 76 | 25 | 0 | 11 of 16, 7 added | 118 of 144 | 17 | 0 | 36 of 40, 19 added |
| 598, *learned reader, second model* on, not shipped | 2026-11-05 | 51 of 76 | 19 | 0 | 7 of 16, 2 added | 124 of 144 | 12 | 0 | 34 of 40, 1 added |
| 599, *learned reader on - shipped* (HM-DEC-304) | 2026-11-06 | 51 of 76 | 19 | 0 | 7 of 16, 2 added | 124 of 144 | 12 | 0 | 34 of 40, 1 added |
| 600, *probability plumbed - unchanged* (HM-DEC-305) | 2026-11-07 | 51 of 76 | 19 | 0 | 7 of 16, 2 added | 124 of 144 | 12 | 0 | 34 of 40, 1 added |
| 604, *DeepCW on - shipped* (HM-DEC-308) | 2026-12-22 | 50 of 76 | 22 | 0 | 7 of 16, 5 added | 127 of 144 | 9 | 6 | 34 of 40, 6 added |
| 605, *check readings on* (HM-DEC-309) | 2026-12-22 | 50 of 76 | 22 | 0 | 7 of 16, 5 added | 127 of 144 | 9 | 6 | 34 of 40, 6 added |

## Wild bank

Work instruction 592, HM-DEC-296. Forty-eight hands from six recipes (`CwWildBank`), 588 letters a recipe. **The figures are the baseline and nothing guards them.** Every later unit that touches the reader appends a row.

**Read the last six columns with care** (work instruction 610). They do not hold the same figure in every row, and no old figure was changed. Each row was added up:

| rows | what the columns from `mobile` to `machine` hold |
|---|---|
| 592 to 596, all of them; 597 and 598 *as shipped* | letters right: they add up to **total** |
| 597 and 598 *on, not shipped*; 599; 600; 604 | right less errors: they add up to **score** |

So a column cannot be read from top to bottom across those two. For `bug`, 459 in 592's row is letters right, and 357 in 604's is letters right less errors.

| unit | date | total | wrong | invented | score | spaces | `mobile` | `bug` | `farnsworth` | `tight` | `steady` | `machine` |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 592 baseline | 2026-11-03 | 3133 of 3528 | 274 | 0 | 2859 | 923 of 1104, 400 added | 522 | 459 | 567 | 489 | 524 | 572 |
| 593, as shipped | 2026-11-03 | 3133 of 3528 | 274 | 0 | 2859 | 923 of 1104, 400 added | 522 | 459 | 567 | 489 | 524 | 572 |
| 593, `GapLearning` on, not shipped | 2026-11-03 | 3207 of 3528 | 263 | 0 | 2944 | 950 of 1104, 267 added | 528 | 410 | 562 | 541 | 578 | 588 |
| 594, as shipped | 2026-11-03 | 3133 of 3528 | 274 | 0 | 2859 | 923 of 1104, 400 added | 522 | 459 | 567 | 489 | 524 | 572 |
| 594, `GapLearning` on, not shipped | 2026-11-03 | 3277 of 3528 | 186 | 0 | 3091 | 928 of 1104, 263 added | 550 | 450 | 573 | 542 | 576 | 586 |
| 595, as shipped | 2026-11-04 | 3133 of 3528 | 274 | 0 | 2859 | 923 of 1104, 400 added | 522 | 459 | 567 | 489 | 524 | 572 |
| 595, `GapLearning` on, not shipped | 2026-11-04 | 3225 of 3528 | 236 | 0 | 2989 | 928 of 1104, 273 added | 537 | 425 | 579 | 542 | 571 | 571 |
| 596, as shipped | 2026-11-04 | 3133 of 3528 | 274 | 0 | 2859 | 923 of 1104, 400 added | 522 | 459 | 567 | 489 | 524 | 572 |
| 596, `GapLearning` on, not shipped | 2026-11-04 | 3298 of 3528 | 187 | 0 | 3111 | 941 of 1104, 258 added | 550 | 466 | 573 | 548 | 573 | 588 |
| 597, as shipped, *learned reader, switch off* | 2026-11-05 | 3133 of 3528 | 274 | 0 | 2859 | 923 of 1104, 400 added | 522 | 459 | 567 | 489 | 524 | 572 |
| 597, *learned reader* on, not shipped | 2026-11-05 | 3398 of 3528 | 91 | 0 | 3307 | 850 of 1104, 32 added | 548 | 469 | 583 | 540 | 581 | 586 |
| 598, as shipped, *learned reader, second model, switch off* | 2026-11-05 | 3133 of 3528 | 274 | 0 | 2859 | 923 of 1104, 400 added | 522 | 459 | 567 | 489 | 524 | 572 |
| 598, *learned reader, second model* on, not shipped | 2026-11-05 | 3372 of 3528 | 101 | 0 | 3271 | 858 of 1104, 31 added | 548 | 444 | 584 | 535 | 583 | 577 |
| 599, *learned reader on - shipped* (HM-DEC-304) | 2026-11-06 | 3372 of 3528 | 101 | 0 | 3271 | 858 of 1104, 31 added | 548 | 444 | 584 | 535 | 583 | 577 |
| 600, *probability plumbed - unchanged* (HM-DEC-305) | 2026-11-07 | 3372 of 3528 | 101 | 0 | 3271 | 858 of 1104, 31 added | 548 | 444 | 584 | 535 | 583 | 577 |
| 604, *DeepCW on - shipped* (HM-DEC-308) | 2026-12-22 | 3323 of 3528 | 176 | 17 | 3130 | 858 of 1104, 199 added | 531 | 357 | 544 | 534 | 576 | 588 |
