# radio.md - The radio

Read before touching the radio link, what is read from it or written to it, the bands, or sending. The transmit and tuning rules, 0.2 and 0.2.1, are in `CLAUDE.md` and stand above everything here.

Each rule carries its ruling. The ruling whole, with its reasons and what was rejected, is in `DECISIONS.md`: search it by id.

## The link and what is read

- CI-V is Hamlet's own code behind `IRig`. Hamlib is not a dependency. (HM-DEC-003)
- The spectrum comes from the radio (`27 00`); Hamlet computes no wideband transform of its own. (HM-DEC-005)
- What a radio can do is a capabilities record reported by its `IRig`, never configured. (HM-DEC-030)
- A command byte in code rests on a cited page of the Full Manual. The manual is cited and never committed. Command `17` sends only with TRANSMIT or break-in on. (HM-DEC-049)
- Unknown is a state and never a number. One command in flight; a timeout marks a value unknown. Nothing the radio volunteers is polled, but for the exceptions named here (138). (HM-DEC-050)
- A field the radio broadcasts is supported. `Unsupported` is for what the capabilities record says the radio lacks. (HM-DEC-053)
- Hamlet reconnects to the last radio when it opens: once, never in a loop, never blocking, falling back to the training radio with one sentence. (HM-DEC-052)
- The radio's own RTTY decoder is not read, because its port is the CI-V port. (HM-DEC-069)
- Every row of section 4 is cited to one edition, `A7292-4EX-6`, and a test pins it. (HM-DEC-071)
- The frequency is read on the live poll, because the radio does not broadcast it on the operator's station. (HM-DEC-138)
- Nothing that depends on the radio's state runs before the state is populated. The scope frame has three header bytes and its counts are BCD. (HM-DEC-094)
- A waterfall row is drawn only with its span read off the wire; a sweep with a hole is dropped and counted. (HM-DEC-062)
- Every stage of the scope path is counted, on the display too. No session says the waterfall works without a nonzero frame count from a connected radio. (HM-DEC-093)

## What Hamlet may write to it

- Settings are consequences of what the operator is doing, never controls he operates. Read before a write and read back after; announce it; what keys the radio is gated like a send. No byte without a citation. (HM-DEC-084)
- Entering a mode writes each condition it states once, and only where the radio is not there already. One component decides each field, and nothing asks the operator to undo what it set. (HM-DEC-174)
- Mode and data variant are written with command `26`. The operator's hand on the radio always wins. A write the radio did not confirm leaves the value unknown. (HM-DEC-056)
- The tab is the mode. The CW tab writes CW and its settings, the Digital tab USB-D and its settings, once each on selection or connect. The map writes nothing; the Voice tab alone follows the dial. (HM-DEC-207)
- Mode-follow, now the Voice tab's, writes the mode and nothing else. Working Morse is shown by a character read or a dial in a CW segment, never by the decoder being on. (HM-DEC-149)
- Where a receive setting stands between the operator and a signal, Hamlet says so and names the button. A value never read says so. (HM-DEC-148)
- The radio's 255 for RF gain and a read-back of 100 percent are the same value, and are not written again. (HM-DEC-172)
- Every block of the CW family sets the receiver as `CW` does. (HM-DEC-175)
- The preamp outside CW is the manual's: 1 below 30 MHz, 2 at 50 MHz, off when the receiver reports overload. (HM-DEC-177)
- After the tune-in only the preamp may be written, only when the overload flag changes, never while transmitting, and never after the operator has moved it. (HM-DEC-179)
- In CW the preamp is off on every band, and the operator's hand holds. (HM-DEC-191)
- In CW Hamlet sets AGC to SLOW (`16 12 03`), once on entering, as a setting. The hand wins until CW is next entered, and leaving puts back what was there. (HM-DEC-268)
- The CW condition turns the radio's scope output on. (HM-DEC-188)
- W1AW's Morse frequencies are one button per band, from `data/bands/w1aw-morse.json`. A button tunes, and claims nothing about times. (HM-DEC-199)

## Bands and privileges

- Part 97 privileges are cited data. Listening and tuning are never restricted. An unresolved class draws no overlay. (HM-DEC-029)
- The band map is cited data in `data/bands/`. What has no source is marked unknown. (HM-DEC-054)
- One out-of-band fact in the engine is read by every surface. A frequency the radio reports is never clamped. (HM-DEC-055)
- A band's jump spot is the first "CW main street" block of the cited conventions. (HM-DEC-110)
- The band map is checked against Hamlet's own frequencies: a W1AW frequency stands in a Morse row. (HM-DEC-203)

## Sending

- One door to the transmitter, which calls the guard first. The abort is on the same thread and awaits nothing. Break-in is checked before a send. (HM-DEC-059)
- Break-in off refuses the send buttons and names the setting. Power is a percentage, never a wattage. (HM-DEC-074)
- SWR is read only during a send, is unknown once it stops, and never says what is connected. (HM-DEC-081)
- After a send Hamlet reports link by link what happened. An unread link is not a failed link. (HM-DEC-082)
- A transmission is one state from the press to the last dah. The transmit line may lengthen it and never shorten it. (HM-DEC-085)
- A message over thirty characters is refused until the gap between two sends has been measured on the bench. (HM-DEC-130)

---

*From here on, whole sections moved from `CLAUDE.md` by unit 606 under the numbers they had there. A section number in the text is one of these or a heading left in `CLAUDE.md`, which names its file.*

## 4. Machine facts that constrain everything

**Icom IC-7300** — HF/50 MHz transceiver. One USB cable to the PC carrying
two functions: a virtual COM port for CI-V CAT control, and a USB audio
codec for RX/TX audio. No external interface hardware is needed or used.

**EVERY ROW BELOW WAS RE-VERIFIED 2026-08-14 AGAINST ONE EDITION**, and the
edition is part of the citation rather than a detail:

> **IC-7300 Full Manual, publication `A7292-4EX-6`, © 2016–2018.** Chapter 19
> runs 19-1 to 19-13, chapter 12 runs 12-1 to 12-12. Read with a column-aware
> extraction (`pdftotext -table`), which is not optional: the command table is
> two columns, and a flattened read is what put the CW pitch on the wrong
> sub-command and cost weeks (HM-DEC-050, HM-DEC-071).

This table used to span three printings, with each block naming its own, and
that seam produced two defects. It now points at one document. **A page number
here is a page number in `A7292-4EX-6` and nowhere else**; a different printing
paginates differently, so a figure checked against another edition is checked
against a different book. The earlier page numbers are not deleted from the
rulings that carry them, because a ruling is never edited (§1). They are
corrected in place with a dated note, which is what the entries below the table
are.

The PDF is **cited and never committed**: Icom's terms permit individual use and
prohibit redistribution, and §2.1 forbids third-party proprietary material in
this repository. Anybody checking a figure downloads the manual free from Icom
and turns to the page named.

**TWO NOTATIONS, AND MISREADING ONE FOR THE OTHER IS A REAL HAZARD.** Where a
row below writes a value as byte pairs like `01 28`, that is the BCD on the wire.
The manual writes the same value in its own column as the decimal `0128`. They
are the same number in two alphabets, and reading `02 55` as hexadecimal gives
597 rather than 255. Where both appear below, the manual's decimal is in
parentheses.

| Fact | Value | Page |
|---|---|---|
| CI-V frame, controller to radio | `FE FE 94 E0 Cn Sc <data> FD` | 19-2 |
| CI-V frame, radio to controller | `FE FE E0 94 Cn Sc <data> FD` | 19-2 |
| Acknowledged / not acknowledged | `FE FE E0 94 FB FD` / `... FA FD` | 19-2 |
| Radio address | `94h` default; range `02h ~ 94h ~ DFh` | 12-8 |
| CW message send | Command `17`, **up to 30 characters** | 19-11 |
| Stop sending | `FF` as the message | 19-11 |
| Run characters together | `^` sends a string with no inter-character space | 19-11 |
| CW message character set | 0-9, A-Z, a-z, and `/ ? . - , : ' ( ) = + " @` and space, as ASCII codes | 19-11 |
| CW pitch range | 300–900 Hz | 4-14 |
| CW pitch over CI-V | `14 09`; `00 00`=300 Hz (0000), `01 28`=600 Hz (0128), `02 55`=900 Hz (0255), 5 Hz steps | 19-3 |
| S-meter | `15 02`; `00 00`=S0 (0000), `01 20`=S9 (0120), `02 41`=S9+60 dB (0241) | 19-3 |
| Writes: receive side | `16 41` auto notch, `16 48` manual notch, `14 0D` notch position, `16 22` NB, `14 12` NB level, `16 40` NR, `14 06` NR level, `16 12` AGC (**`00 to 03`, 00=off**), `16 02` preamp, `11` attenuator (00/20), `14 02` RF gain, `14 03` squelch, `14 09` CW pitch, `14 01` AF, `14 0F` break-in delay | 19-3 |
| Writes: receive side, cont. | `1A 03` filter width, `16 56` DSP filter shape, `1A 05 0059` ACC/USB output, `1A 05 0060` ACC/USB AF level, `1A 05 0025` RF/SQL function | 19-4 |
| Writes: `1A 05 0061` | ACC/USB squelch gate. **On 19-5, not 19-4 with its neighbors** | 19-5 |
| Writes: keys the radio | `1C 01`: 00=tuner off, 01=tuner on, **02=start a tuning cycle, which transmits** | 19-7 |
| `16 65` IP+ | **WRITE ONLY. Reads "Send the IP+ function setting" where neighbors read "Send/read".** Excluded from the write table: a write that cannot be read back cannot be confirmed or undone (HM-DEC-084) | 19-4 |
| ALC / Vd / Id meters | `15 13`, `15 15`, `15 16`. Meaningful only while transmitting | 19-3 |
| Po meter | `15 11`; `00 00`=0%, `01 43`=50%, `02 13`=100%. **Only meaningful while transmitting** (HM-DEC-082). Not the same as `14 0A`, which is where the power control is set | 19-3 |
| SWR meter | `15 12`; `00 00`=1.0, `00 48`=1.5, `00 80`=2.0, `01 20`=3.0. **Only meaningful while transmitting** (HM-DEC-081). Matched at or below 1.5, and above that hold TUNER (p. 11-2) | 19-3, 11-2 |
| IF filter width | `1A 03`, an index `00` to `49`. The table gives the **endpoints** (`00`=50 Hz, `31`/`40`=2700/3600 Hz, AM `00`=200 Hz to `49`=10 kHz); the **step scale** is on p. 4-6 | 19-4, 4-6 |
| IF filter scale | SSB/SSB-D/CW 50–500 Hz in 50 Hz steps then 600 Hz–3.6 kHz in 100 Hz; RTTY the same to 2.7 kHz; AM 200 Hz–10 kHz in 200 Hz; **FM fixed**, FIL1 15 kHz / FIL2 10 kHz / FIL3 7 kHz | 4-6 |
| Read operating mode and filter | `04`; command table on 19-3, data content on 19-8. Filter byte `01`=FIL1, `02`=FIL2, `03`=FIL3 | 19-3, 19-8 |
| CI-V USB baud | **Default Auto**; 4800/9600/19200/38400/57600/115200 | 12-9 |
| CI-V USB port | **Default "Link to [REMOTE]"**; the other option is "Unlink from [REMOTE]" | 12-8 |
| CW keyer menu | `MENU > KEYER > EDIT/SET > CW-KEY SET`: side tone level, side tone limit, keyer repeat time, dot/dash ratio, rise time, paddle polarity, key type, MIC up/down keyer. **No character spacing, so no Farnsworth**, and the word appears nowhere in the manual | 4-21 |
| USB keying (CW) | Connectors set screen; OFF / DTR / RTS. The second keying path, not built | 12-9 |
| Scope waveform data | `27 00`. First part is header only; parts 2 and later carry waveform. Division current `01`–`11`, division maximum `11` over USB, center-or-fixed flag, waveform information, out-of-range flag, then the data. **Data range 0–160, data length 475** | 19-12 |
| Scope preconditions | `27 10` scope ON and `27 11` wave data output ON. **`27 11` needs CI-V USB Port = "Unlink from [REMOTE]" and CI-V USB Baud Rate 115200** (footnote 4) | 19-7 |
| Command `17` precondition | In CW mode a `17` message transmits **only** when TRANSMIT or an external TX switch is on, or Break-in is on (footnote 2) | 19-7 |
| Set operating mode | `06`, mode byte then optional filter byte; **no data variant**. Omitting the filter selects that mode's default | 19-8 |
| Set mode, data variant and filter | `26`, VFO selector then mode then `00`/`01` data mode then optional filter. **Omitting them selects DATA OFF and that mode's default filter**, so the data byte must be sent to get a data mode | 19-11 |
| Read mode, data variant and filter | `26` with the VFO selector alone; the only read that tells USB from USB-D | 19-11 |
| Mode bytes | `00`=LSB, `01`=USB, `02`=AM, `03`=CW, `04`=RTTY, `05`=FM, `07`=CW-R, `08`=RTTY-R | 19-8 |
| Frequency encoding | Commands `00`, `03`, `05`, `1C 03`. **Five bytes, least significant pair first**, two BCD digits per byte with the more significant in the high nibble: `[10 Hz][1 Hz] [1 kHz][100 Hz] [100 kHz][10 kHz] [10 MHz][1 MHz] [1000 MHz][100 MHz]`, the last pair fixed at zero. **Verified 2026-08-14, no longer carried from general knowledge** | 19-8 |
| USB serial function | **One setting, two options, one port: `CI-V` or `RTTY Decode`.** Choosing the decoded text means CI-V stops (HM-DEC-069) | 12-9 |
| RTTY decode baud rate | Default 9600; 4800/9600/19200/38400 | 12-9 |
| RTTY mark frequency / shift | `1A 05 0036` (`00`=1275, `01`=1615, `02`=2125 Hz) and `1A 05 0037` (`00`=170, `01`=200, `02`=425 Hz) | 19-4 |
| RTTY decode output format | **NOT STATED ANYWHERE IN THE MANUAL.** Explicit known-unknown: HM-OPEN-008 | — |

**WHAT CHANGED WHEN THE TABLE WAS BROUGHT ONTO ONE EDITION (HM-DEC-071).** Six
page numbers moved, and every value they pointed at was confirmed unchanged. The
radio address is on 12-8 rather than 12-10; the CI-V USB baud rate on 12-9 rather
than 12-11; the three command `17` rows on 19-11 rather than 19-13; command `04`'s
data content on 19-8 rather than 19-9; footnote 2 on 19-7 rather than 19-8; and
`1A 03` on 19-4 rather than 19-3. **Two rows cited a page 19-14 that does not
exist in this edition**, whose chapter 19 ends at 19-13, and both were duplicates
of the scope rows already read from `A7292-4EX-6`, so they merged. The old `00`–`A0`
and the current `0–160` are the same range in hexadecimal and decimal; the manual
writes decimal, so the table now does.

**THE ONE PLACE THE TABLE WAS SIMPLY WRONG** was the IF filter width. It said the
scale is on p. 4-6 "and not in the command table", and the command table does
carry the endpoints: `00`=50 Hz, `31`/`40`=2700/3600 Hz, and AM `00`=200 Hz to
`49`=10 kHz. Only the step scale needs p. 4-6. The code was already right about
this and its comment said so, which is how the row was caught.

**AND ONE ROW GAINED A CLAUSE THAT MATTERS.** Command `26`'s skippable bytes were
recorded as "skipping the filter selects that mode's default". The manual says
both settings can be skipped, and that "DATA OFF" **and** the default filter are
then selected. So a `26` sent without the data byte turns the data variant off
rather than leaving it alone, which is the opposite of harmless for HM-DEC-056's
mode writes.

**A SECOND TYPO IN THE MANUAL.** Page 19-12 says "See page 19-14 for Scope Fixed
edge frequency settings" and this edition's chapter 19 ends at 19-13. The
settings themselves are on 19-13. Recorded for the same reason as the one below:
the next session to read that page will see it too.

**A TYPO IN THE MANUAL, FOUND AND RECORDED.** The `27 00` row's own description
says the waveform data is output only when `27 10` and **`27 20`** are on. There
is no `27 20`: the sub-command list on the same page runs 00, 10, 11, 12, 13, 14,
15, 16, 17, 19, 1A, 1B, and `11` is "Send/read the Scope wave data output". So
`27 10` and `27 11` is right, which is what HM-DEC-049 already recorded, and the
cross-reference beside it is wrong. Worth writing down because the next session
to read that page will see the same contradiction.

**WHY THE `26` ROWS ARE THE ONES THAT MATTER (HM-DEC-056).** Command `06` sets a
mode and a filter and has no way at all to say whether the data variant is
wanted, so a radio told "USB" by `06` lands in voice USB with the microphone live
rather than in USB-D routing the computer's audio, which is the difference
between hearing FT8 and hearing nothing useful.

**CORRECTION 2026-08-15 (HM-DEC-050), CONFIRMED AGAIN 2026-08-14 against
`A7292-4EX-6` p. 19-3: the CW pitch was recorded here as `14 08` and it is
`14 09`.** Sub-command 08 is the outer Twin PBT position. The command
table is two columns and the extraction that verified it had been flattened into
one, so the description landed against the wrong row. Issuing 08 with a payload
would move the passband while trying to read a pitch. **A citation is only as
good as the extraction it came from: use a column-aware read on a two-column
table, and check a value against a second mention of it where one exists.**

**THE PRECONDITION ON COMMAND `17`, which is not optional and cost nothing only
because it was found before the transmit work started:** in CW mode a message
sent with `17` is transmitted **only when TRANSMIT or an external TX switch is
on, or Break-in is on** (p. 19-7, footnote 2, corrected from 19-8 by HM-DEC-071).
Without it the app sends a correct frame, gets a correct acknowledgement, and the
radio stays silent.

Still unverified, and marked so rather than filled in:

- **What Windows calls the audio codec.** The manual describes the USB
  connection and never names the device as an operating system enumerates it.
  This is configuration, not a constant: HM-OPEN-003. `LooksLikeRadioCodec`
  matches "USB Audio CODEC" to **preselect** a device and never to claim one is
  the radio.
- **The factory default CW pitch.** The manual states the range and the CI-V
  encoding and no default. The decoder starts at 600 Hz because that is the
  midpoint of what this radio produces, which is a citation and not a
  recollection.

**A figure the source does not state is an explicit known-unknown** — marked
in the data file as `value: null, confirmed: false, reason`, loaded loud, and
never silently filled with a plausible number.

**Tim's station facts** (COM port number, audio device names as enumerated on
his PC, radio menu settings) are configuration, not constants: HM-OPEN-003.
