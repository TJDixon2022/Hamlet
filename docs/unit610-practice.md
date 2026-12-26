# PRACTICE under DeepCW, the pitch move off and on

Work instruction 610, 2026-12-26, 1.13.295: `dotnet run -c Release --project tools/Hamlet.CwMeasure -- practice --move both --workers 12`, 212 sounds twice, 16 minutes. The move ships off.

- **Percentage = right less invented, out of the letters sent.** Sent = right + wrong + missed + doubtful. A dimmed letter counts as printed.
- **A doubtful letter gives a range**, every one wrong to every one right. Beside the count is how many of them Hamlet printed as the key has them. The board's low-confidence references are doubtful to a letter, and so are four letters unit 605 could not settle against the sound.
- **Ken's and Bryan's key is a draft.** Their figures are only as good as it is.
- These are recordings Hamlet was tuned on. They do not show how it reads a stranger.

## Where it differs from the boards

| Board | Says | The measure | Why |
|---|---|---|---|
| Ken N3AFS | 50 right, 22 wrong | 53 right, 19 wrong, 3 invented | the board's right has already lost a letter for each one invented, and its wrong counts them: 53 - 3, 19 + 3 |
| Bryan KB2UZK/M | 127 right, 9 wrong, 6 invented | 130 right, 9 wrong, 3 invented | the same, 130 - 3. The board's invented is every letter printed where its keying map shows nobody sending; the measure's is every letter among his that he did not send |
| The wild bank | 3323 right | 3346 right, 24 invented: 3322 | the same, and a made hand's key is all that was sent, so a letter lost or added at either end counts here and is free on the board |

Every line can be turned into the board's right that way: right less invented. The boards' score takes wrong and invented off once more, so it is lower than either.

## The table

| sender | kind | key | sent | read by | right | wrong | missed | doubtful, agreeing | invented | **percentage** | spaces right, added |
|---|---|---|---|---|---|---|---|---|---|---|---|
| W1AW, bulletin of 6 October | computer | the board's | 44 | DeepCW, the move off | 43 | 1 | 0 | 0 | 0 | **97.7%** | 10 of 10, 0 |
| W1AW, bulletin of 6 October | computer | the board's | 44 | DeepCW, the move on | 43 | 1 | 0 | 0 | 0 | **97.7%** | 10 of 10, 0 |
| W1AW, code practice of 7 October | computer | the `w1aw` table | 2151 | DeepCW, the move off | 2142 | 7 | 2 | 0 | 0 | **99.6%** | 438 of 440, 4 |
| W1AW, code practice of 7 October | computer | the `w1aw` table | 2151 | DeepCW, the move on | 2142 | 7 | 2 | 0 | 0 | **99.6%** | 438 of 440, 4 |
| W1AW, bulletin of 22 August | computer | settled 2026-08-25, in part, with 1 unread | 260 | DeepCW, the move off | 249 | 9 | 2 | 0 | 2 | **95%** | 50 of 50, 0 |
| W1AW, bulletin of 22 August | computer | settled 2026-08-25, in part, with 1 unread | 260 | DeepCW, the move on | 248 | 10 | 2 | 0 | 2 | **94.6%** | 50 of 50, 0 |
| the six first fixtures | computer | exact | 71 | DeepCW, the move off | 63 | 3 | 5 | 0 | 0 | **88.7%** | 21 of 23, 0 |
| the six first fixtures | computer | exact | 71 | DeepCW, the move on | 62 | 4 | 5 | 0 | 0 | **87.3%** | 21 of 23, 0 |
| receiver fixtures, easy | computer | exact | 96 | DeepCW, the move off | 87 | 3 | 6 | 0 | 0 | **90.6%** | 17 of 21, 6 |
| receiver fixtures, easy | computer | exact | 96 | DeepCW, the move on | 87 | 3 | 6 | 0 | 0 | **90.6%** | 17 of 21, 6 |
| receiver fixtures, edge | computer | exact | 87 | DeepCW, the move off | 74 | 4 | 9 | 0 | 1 | **83.9%** | 15 of 18, 6 |
| receiver fixtures, edge | computer | exact | 87 | DeepCW, the move on | 74 | 4 | 9 | 0 | 1 | **83.9%** | 15 of 18, 6 |
| receiver fixtures, working | computer | exact | 87 | DeepCW, the move off | 70 | 5 | 12 | 0 | 0 | **80.5%** | 15 of 18, 6 |
| receiver fixtures, working | computer | exact | 87 | DeepCW, the move on | 70 | 5 | 12 | 0 | 0 | **80.5%** | 15 of 18, 6 |
| receiver fixtures, the rest | computer | exact | 98 | DeepCW, the move off | 96 | 1 | 1 | 0 | 0 | **98%** | 18 of 27, 2 |
| receiver fixtures, the rest | computer | exact | 98 | DeepCW, the move on | 98 | 0 | 0 | 0 | 0 | **100%** | 18 of 27, 2 |
| made CQs, 0 dB | computer | exact | 84 | DeepCW, the move off | 84 | 0 | 0 | 0 | 0 | **100%** | 21 of 24, 2 |
| made CQs, 0 dB | computer | exact | 84 | DeepCW, the move on | 84 | 0 | 0 | 0 | 0 | **100%** | 21 of 24, 2 |
| made CQs, 15 dB | computer | exact | 84 | DeepCW, the move off | 84 | 0 | 0 | 0 | 0 | **100%** | 24 of 24, 2 |
| made CQs, 15 dB | computer | exact | 84 | DeepCW, the move on | 84 | 0 | 0 | 0 | 0 | **100%** | 24 of 24, 2 |
| made CQs, 5 dB | computer | exact | 84 | DeepCW, the move off | 84 | 0 | 0 | 0 | 0 | **100%** | 23 of 24, 2 |
| made CQs, 5 dB | computer | exact | 84 | DeepCW, the move on | 84 | 0 | 0 | 0 | 0 | **100%** | 23 of 24, 2 |
| *off the air, 3 senders* | computer |  | 2455 | DeepCW, the move off | 2434 | 17 | 4 | 0 | 2 | **99.1%** | 498 of 500, 4 |
| *off the air, 3 senders* | computer |  | 2455 | DeepCW, the move on | 2433 | 18 | 4 | 0 | 2 | **99%** | 498 of 500, 4 |
| *made, a machine's timing, 8 senders* | computer |  | 691 | DeepCW, the move off | 642 | 16 | 33 | 0 | 1 | **92.8%** | 154 of 179, 26 |
| *made, a machine's timing, 8 senders* | computer |  | 691 | DeepCW, the move on | 643 | 16 | 32 | 0 | 1 | **92.9%** | 154 of 179, 26 |
| KC4ZGP, 2 October | hand | the board's | 27 | DeepCW, the move off | 27 | 0 | 0 | 0 | 0 | **100%** | 8 of 8, 0 |
| KC4ZGP, 2 October | hand | the board's | 27 | DeepCW, the move on | 27 | 0 | 0 | 0 | 0 | **100%** | 8 of 8, 0 |
| 3 October 14:39, 500 Hz | hand | the board's, low; the board's | 25 | DeepCW, the move off | 8 | 0 | 1 | 16, 14 | 1 | **28 to 92%** | 7 of 8, 1 |
| 3 October 14:39, 500 Hz | hand | the board's, low; the board's | 25 | DeepCW, the move on | 8 | 0 | 1 | 16, 14 | 1 | **28 to 92%** | 7 of 8, 1 |
| KG8V, 3 October | hand | the board's | 42 | DeepCW, the move off | 40 | 0 | 1 | 1, 0 | 0 | **95.2 to 97.6%** | 11 of 13, 1 |
| KG8V, 3 October | hand | the board's | 42 | DeepCW, the move on | 40 | 0 | 1 | 1, 0 | 0 | **95.2 to 97.6%** | 11 of 13, 1 |
| 3 October 22:15, 492 Hz | hand | the board's, low; the board's | 72 | DeepCW, the move off | 28 | 1 | 1 | 42, 33 | 1 | **37.5 to 95.8%** | 18 of 23, 3 |
| 3 October 22:15, 492 Hz | hand | the board's, low; the board's | 72 | DeepCW, the move on | 28 | 1 | 1 | 42, 33 | 1 | **37.5 to 95.8%** | 19 of 23, 3 |
| 3 October 22:15, 598 Hz | hand | the board's; the board's, low | 60 | DeepCW, the move off | 30 | 1 | 3 | 26, 24 | 0 | **50 to 93.3%** | 14 of 21, 0 |
| 3 October 22:15, 598 Hz | hand | the board's; the board's, low | 60 | DeepCW, the move on | 30 | 1 | 3 | 26, 24 | 0 | **50 to 93.3%** | 14 of 21, 0 |
| 3 October 22:17, 502 Hz | hand | the board's | 31 | DeepCW, the move off | 27 | 1 | 2 | 1, 1 | 1 | **83.9 to 87.1%** | 6 of 10, 0 |
| 3 October 22:17, 502 Hz | hand | the board's | 31 | DeepCW, the move on | 27 | 1 | 2 | 1, 1 | 1 | **83.9 to 87.1%** | 6 of 10, 0 |
| 3 October 22:18, 601 Hz | hand | the board's; the board's, low | 94 | DeepCW, the move off | 70 | 1 | 1 | 22, 18 | 2 | **72.3 to 95.7%** | 22 of 31, 3 |
| 3 October 22:18, 601 Hz | hand | the board's; the board's, low | 94 | DeepCW, the move on | 70 | 1 | 1 | 22, 18 | 2 | **72.3 to 95.7%** | 22 of 31, 3 |
| KM3STU, 8 October | hand | the board's | 72 | DeepCW, the move off | 71 | 0 | 1 | 0 | 0 | **98.6%** | 21 of 27, 1 |
| KM3STU, 8 October | hand | the board's | 72 | DeepCW, the move on | 71 | 0 | 1 | 0 | 0 | **98.6%** | 21 of 27, 1 |
| Ken N3AFS | hand | a draft, with 5 unread | 76 | DeepCW, the move off | 53 | 19 | 4 | 0 | 3 | **65.8%** | 7 of 16, 5 |
| Ken N3AFS | hand | a draft, with 5 unread | 76 | DeepCW, the move on | 55 | 17 | 4 | 0 | 3 | **68.4%** | 6 of 16, 6 |
| Bryan KB2UZK/M | hand | a draft, with 2 unread | 144 | DeepCW, the move off | 130 | 9 | 5 | 0 | 3 | **88.2%** | 34 of 40, 6 |
| Bryan KB2UZK/M | hand | a draft, with 2 unread | 144 | DeepCW, the move on | 131 | 9 | 4 | 0 | 3 | **88.9%** | 35 of 40, 5 |
| *off the air, 10 senders* | hand |  | 643 | DeepCW, the move off | 484 | 32 | 19 | 108, 90 | 11 | **73.6 to 90.4%** | 148 of 197, 20 |
| *off the air, 10 senders* | hand |  | 643 | DeepCW, the move on | 487 | 30 | 18 | 108, 90 | 11 | **74 to 90.8%** | 149 of 197, 20 |
| `mobile` | made hand | exact | 588 | DeepCW, the move off | 556 | 22 | 10 | 0 | 0 | **94.6%** | 92 of 184, 55 |
| `mobile` | made hand | exact | 588 | DeepCW, the move on | 557 | 21 | 10 | 0 | 0 | **94.7%** | 91 of 184, 54 |
| `bug` | made hand | exact | 588 | DeepCW, the move off | 491 | 90 | 7 | 0 | 23 | **79.6%** | 112 of 184, 14 |
| `bug` | made hand | exact | 588 | DeepCW, the move on | 494 | 87 | 7 | 0 | 20 | **80.6%** | 114 of 184, 12 |
| `farnsworth` | made hand | exact | 588 | DeepCW, the move off | 569 | 16 | 3 | 0 | 1 | **96.6%** | 160 of 184, 65 |
| `farnsworth` | made hand | exact | 588 | DeepCW, the move on | 571 | 14 | 3 | 0 | 0 | **97.1%** | 159 of 184, 68 |
| `tight` | made hand | exact | 588 | DeepCW, the move off | 560 | 26 | 2 | 0 | 0 | **95.2%** | 155 of 184, 37 |
| `tight` | made hand | exact | 588 | DeepCW, the move on | 561 | 25 | 2 | 0 | 0 | **95.4%** | 154 of 184, 37 |
| `steady` | made hand | exact | 588 | DeepCW, the move off | 582 | 3 | 3 | 0 | 0 | **99%** | 178 of 184, 28 |
| `steady` | made hand | exact | 588 | DeepCW, the move on | 582 | 3 | 3 | 0 | 0 | **99%** | 178 of 184, 29 |
| `machine` | made hand | exact | 588 | DeepCW, the move off | 588 | 0 | 0 | 0 | 0 | **100%** | 163 of 184, 0 |
| `machine` | made hand | exact | 588 | DeepCW, the move on | 588 | 0 | 0 | 0 | 0 | **100%** | 166 of 184, 0 |
| fists, a dah of 1.6 dits | made hand | exact | 1440 | DeepCW, the move off | 1333 | 97 | 10 | 0 | 3 | **92.4%** | 361 of 456, 2 |
| fists, a dah of 1.6 dits | made hand | exact | 1440 | DeepCW, the move on | 1342 | 90 | 8 | 0 | 2 | **93.1%** | 368 of 456, 2 |
| fists, a dah of 2.0 dits | made hand | exact | 1440 | DeepCW, the move off | 1419 | 15 | 6 | 0 | 0 | **98.5%** | 379 of 456, 2 |
| fists, a dah of 2.0 dits | made hand | exact | 1440 | DeepCW, the move on | 1424 | 10 | 6 | 0 | 0 | **98.9%** | 384 of 456, 3 |
| fists, a dah of 2.5 dits | made hand | exact | 1440 | DeepCW, the move off | 1424 | 10 | 6 | 0 | 0 | **98.9%** | 363 of 456, 20 |
| fists, a dah of 2.5 dits | made hand | exact | 1440 | DeepCW, the move on | 1429 | 6 | 5 | 0 | 0 | **99.2%** | 372 of 456, 20 |
| fists, a dah of 3.0 dits | made hand | exact | 1440 | DeepCW, the move off | 1433 | 4 | 3 | 0 | 0 | **99.5%** | 381 of 456, 18 |
| fists, a dah of 3.0 dits | made hand | exact | 1440 | DeepCW, the move on | 1436 | 3 | 1 | 0 | 0 | **99.7%** | 384 of 456, 18 |
| *the wild bank, 6 senders* | made hand |  | 3528 | DeepCW, the move off | 3346 | 157 | 25 | 0 | 24 | **94.2%** | 860 of 1104, 199 |
| *the wild bank, 6 senders* | made hand |  | 3528 | DeepCW, the move on | 3353 | 150 | 25 | 0 | 20 | **94.5%** | 862 of 1104, 200 |
| *the fist bank, 4 senders* | made hand |  | 5760 | DeepCW, the move off | 5609 | 126 | 25 | 0 | 3 | **97.3%** | 1484 of 1824, 42 |
| *the fist bank, 4 senders* | made hand |  | 5760 | DeepCW, the move on | 5631 | 109 | 20 | 0 | 2 | **97.7%** | 1508 of 1824, 43 |
| scan catch, 860 Hz | unknown | nobody has confirmed it | 152 | DeepCW, the move off | 0 | 0 | 0 | 152, 139 | 2 | **-1.3 to 98.7%** | 32 of 41, 1 |
| scan catch, 860 Hz | unknown | nobody has confirmed it | 152 | DeepCW, the move on | 0 | 0 | 0 | 152, 141 | 2 | **-1.3 to 98.7%** | 32 of 41, 1 |
| scan catch, 470 Hz | unknown | nobody has confirmed it | 35 | DeepCW, the move off | 0 | 0 | 0 | 35, 31 | 0 | **0 to 100%** | 8 of 8, 0 |
| scan catch, 470 Hz | unknown | nobody has confirmed it | 35 | DeepCW, the move on | 0 | 0 | 0 | 35, 31 | 0 | **0 to 100%** | 8 of 8, 0 |
| *off the air, 2 senders* | unknown |  | 187 | DeepCW, the move off | 0 | 0 | 0 | 187, 170 | 2 | **-1.1 to 98.9%** | 40 of 49, 1 |
| *off the air, 2 senders* | unknown |  | 187 | DeepCW, the move on | 0 | 0 | 0 | 187, 172 | 2 | **-1.1 to 98.9%** | 40 of 49, 1 |

Printed where nobody was sending, DeepCW, the move off: **36** letters, 23 of them among a sender's letters and counted in that line too. Printed over sending no key holds, not scored: 184.
Printed where nobody was sending, DeepCW, the move on: **41** letters, 24 of them among a sender's letters and counted in that line too. Printed over sending no key holds, not scored: 183.
