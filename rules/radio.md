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
