# design.md - Design and code

Read before changing code or the screen, with `AI_CODE_GUARDRAILS.md`. Work on the CW receive path reads `rules\cw.md` too, and work on the radio `rules\radio.md`.

Each rule carries its ruling. The ruling whole, with its reasons and what was rejected, is in `DECISIONS.md`: search it by id.

## The shape of the code

- `RadioEngine` is a class library, strictly apart from the UI shell, so another front end can wrap it. (HM-DEC-002)
- The waterfall's pixels bypass data binding: a control owns the `WriteableBitmap` and takes the engine's spectrum event itself. The view model carries settings only. (HM-DEC-006)
- The waterfall control shares one frequency axis with the dial tape and the map, click-to-tune included. Mode audio in the field guide is synthesized, never a recording. (HM-DEC-027)
- The UI framework is Avalonia 11 on .NET 8. (HM-DEC-011)
- `src/Ft8Sharp/` is a work product of its own, with its own version and a `Directory.Build.props` that does not inherit Hamlet's. (HM-DEC-152)
- `Ft8Sharp` stays a faithful MIT port of upstream and is not improved in place; improvements go in `Ft8Sharp.Deep`, GPL-3.0. (HM-DEC-153)

## What the screen may claim

- A list ranked for the operator gives its reason on every card. The band-conditions line shows its evidence, softens on a thin sample, and says when Hamlet cannot see the bands. (HM-DEC-025)
- The simulated radio is a training feature. Its signals are labeled as simulated from the connection's own state, and no setting can remove the label. (HM-DEC-026)
- Band activity is a count of what was heard, never a claim about propagation. "No data" and "no spots" look and read differently, and a source limited to one band does not vouch for others. (HM-DEC-031)
- A distance is shown only where the source says where the *station* is. It is never worked out from a callsign prefix, a location's name or a receiver's place. (HM-DEC-038)
- A measured signal-to-noise figure is never turned into a signal report somebody gave. (HM-DEC-042)
- "Verified" on a settings field comes from stored provenance only, never inferred. A hand-set value that disagrees with a lookup shows an amber mark. (HM-DEC-044)
- Spots are kept in SQLite, each source with its own lifetime. "Checked" (the feed) and age (the opportunity) are kept apart, and an empty band looks to a busier one before saying there is nothing. (HM-DEC-045)
- The best-bet badge, the pips and the lead card come from one ranking of what was heard. The hour is only a tie-break, and says so. (HM-DEC-046)
- A station stands at the same frequency on the map, the dial tape and the waterfall, through one `FrequencyAxis`. (HM-DEC-047)
- The lines of a card are composed together, and no card says one thing twice. (HM-DEC-068)
- Skimmer reports of the operator's callsign: silence is said not to prove that nobody heard. No distance to a receiver whose place is not cited. (HM-DEC-075)
- The contact guide defaults to "lost". It moves only on what was sent and what was read cleanly, and its evidence goes stale at four minutes. (HM-DEC-076)
- A value's label carries its age: "read from the radio" without how long ago is not enough. (HM-DEC-111)
- The first spot refresh waits until the radio has said where it is. (HM-DEC-118)
- A grid a station sent beats the entity its prefix implies: the card says both, and no new entity is awarded on the prefix. (HM-DEC-180)

## How it looks and behaves

- Light theme with color: warm paper, white panels, deep amber, decode green. Not dark mode. (HM-DEC-012)
- Tuning is by band buttons, the band map, the dial tape and the wheel over a digit. No step buttons. (HM-DEC-015)
- The Explorer is the product's center: neighborhood map, field guide, happening-now, behind `IActivitySource`. (HM-DEC-016)
- Happening-now refreshes on the operator's interval, always shows its age (amber at twice, "stale" at four times), and pauses while the window is hidden. (HM-DEC-020)
- Every panel collapses, stays collapsed across restarts, and its header still carries its summary. Section 0.5 below. (HM-DEC-021)
- Map dots are hit-tested one by one, with a tooltip and click-to-tune. (HM-DEC-023)
- Mode families have one color language, in `ModePalette`, and color is never the only carrier. Section 0.6 below. (HM-DEC-032)
- Band cards: width follows wavelength, sun or moon marks the band. Without a location nothing dims and nothing is claimed. (HM-DEC-033)
- Every ink clears 4.5 to 1 against its own fill, with no exception. The scripts under `tools/` keep their spelling. (HM-DEC-036)
- The Shakespeare byline never repeats twice running; a missing or malformed file means no byline. (HM-DEC-039)
- The contact example uses the operator's own callsign and never says "you must" or "be careful". (HM-DEC-043)
- Closing the port returns promptly whatever the port does. The window is one vertical scroller with a visible bar. The terminal's Clear wipes the display and never what the decoder has learned. (HM-DEC-051)
- Happening-now has two lenses, "best chance" and "what's new". Nothing is deleted by either. (HM-DEC-057)
- Best chance ranks by what a newcomer can work, not by distance. The weights are in one place with their reasons. (HM-DEC-058)
- A favorite keeps frequency, mode, band and neighborhood with nothing typed. (HM-DEC-060)
- The Morse, Digital and Voice chips filter and never delete. Each shows its live count even when off, and all off shows everything. (HM-DEC-061)
- The operator's Morse speed is a setting, 13 by default. Hamlet may say a station is far over it, never that somebody can or cannot copy. (HM-DEC-066)
- The star sits inside the rig display and reads `save` or `saved`; the wheel does not tune over it. (HM-DEC-070)
- Recent places: ten, kept after a 20 s dwell, one place within 200 Hz. An entry names a station only where one was identified. (HM-DEC-072)
- A list or button is rebuilt only when what it offers has changed. A poll that changed nothing rebuilds nothing. (HM-DEC-078)
- Grey means refused, and a refusal prints its reason. The operator's own edited text takes a second press to send; Hamlet's own text goes on one. (HM-DEC-079)
- Nothing moves when a value the radio reports changes: status text has reserved space. (HM-DEC-080)
- Sending has no look of its own. The notice about the back of the radio stays deleted. (HM-DEC-083)
- The top strip (band, frequency, mode, where you are, whether you may transmit) cannot be collapsed, closed or moved. (HM-DEC-086)
- A control's resting look says it can be pressed. A binding that does not resolve fails the build's tests. Section 0.5.1 below. (HM-DEC-087)
- A return to a place already in the recent list is noted on its entry, and the operator can remove any entry or all. (HM-DEC-134)
- The top strip is one row. Band cards keep their width ratios when they shrink. (HM-DEC-141)
- The FT8 tooltip says `He`, and the station is named first. (HM-DEC-159)
- What is printed stays printed until the operator clears it or it scrolls away. There is one layout, for every mode, band and width. (HM-DEC-192)
- An achievements category is a list of rows; a map opens on a click. (HM-DEC-209)
- The achievements window shows overall progress, what is locked and what opens it. The panel for a new one takes no focus and closes when a transmission starts. (HM-DEC-211)
- The icon is the amber quill on night, `Assets\hamlet.ico`, on the program and on every window. (HM-DEC-212)
- `Record` stands beside Clear and Copy, always shown, live while listening. (HM-DEC-231)
- The map follows the tab: a block shared by Morse and data is painted and named for the tab. The repaint writes nothing to the radio. (HM-DEC-255)

## Words

- Prose the operator reads is connected speech, reasons attached to facts. Section 0.7 below. (HM-DEC-034)
- American spelling everywhere, with the exceptions in section 6.1 below. (HM-DEC-035)
- At most one em dash in a paragraph, usually none; `VoiceTests` checks it. (HM-DEC-040)
- If Hamlet says a term, Hamlet explains it: a glossary entry, marked automatically. (HM-DEC-041)

## Settings, records and other people's services

- Telemetry stays on the PC: no callsign, no name, no place, no message content, no machine id, no upload. Categories can be switched off. (HM-DEC-018)
- Every telemetry payload is built in `AppEvents`, which cannot see the operator's profile. A test proves it. (HM-DEC-019)
- A source that fails keeps its spots on screen, ageing. Each source has a switch, a status and a backoff. (HM-DEC-022)
- Hamlet names itself to every service it asks and holds to its own rate floors. SOTA ships off until SOTA registers it. (HM-DEC-024)
- A lookup never overwrites a license class set by hand; a mismatch shows both. (HM-DEC-028)
- The grid is worked out from the lookup's coordinates and never overwrites one typed by hand. (HM-DEC-037)
- Every decision point records the branch taken and what decided it, with stable reason tokens. Section 8.1 below. (HM-DEC-077)
