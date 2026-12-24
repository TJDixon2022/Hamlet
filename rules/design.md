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

---

*From here on, whole sections moved from `CLAUDE.md` by unit 606 under the numbers they had there. A section number in the text is one of these or a heading left in `CLAUDE.md`, which names its file.*

## 0.0.1 Second principle — the app must be diagnosable

> **When a decode is wrong or missing, the app's own record must be enough to
> tell whether the fault is in the signal, the radio, or Hamlet itself.**

What that requires, at minimum: raw audio can be captured to WAV on demand;
every CI-V frame sent and received is loggable verbatim with a millisecond
timestamp; every decoder records the parameters it ran with (center pitch,
WPM estimate, threshold) alongside its output. A wrong decode that cannot be
replayed is an argument; a wrong decode with its input WAV attached is a
regression test (HM-DEC-007).

## 0. Governing principle — overrides everything below

> Default to: best usage by industry standard, cleanest to test and deliver,
> best result for the end user. **Tim's convenience does not figure into it.**

Consequences that follow directly, and are not to be re-litigated as
"overhead":

- Where a stricter setting and a permissive one both work, take the stricter.
- Where something can be **generated** from a source of truth, generate it.
  Hand-copied duplicates drift, and they drift silently. This applies to the
  CI-V command table, the band plan, and mode frequency conventions: data
  files with source marks, not constants sprinkled through code.
- Where a check can run in CI, run it in CI.
- Where a compiler can catch a class of error, let it. New projects enable
  `Nullable` and treat warnings as errors.
- "Faster to start" is not a reason. "Harder to maintain" and "harder to hand
  over" are reasons — this project is headed for public contributors.

When Claude presents options, it states the industry-standard answer and the
reason, rather than offering a convenience trade-off as an equal branch.

## 0.1 The engine owns radio knowledge — ABSOLUTE

Everything about the radio lives in `RadioEngine`. The UI knows only what the
engine exposes through its interfaces.

- `RadioEngine` references no UI assembly, no WPF/Avalonia type, no
  `Dispatcher`. Enforced at compile time by project references.
- CI-V framing, audio capture, DSP, decoders, band plan, mode conventions:
  engine. Views and ViewModels hold no radio facts.
- The one permitted exception is the waterfall pixel path (HM-DEC-006), which
  bypasses data binding for throughput. It is an exception in *mechanism*,
  not in *ownership* — the spectrum data still comes from the engine.

Practical test: could the engine be wrapped in a console app or a web service
without touching it? If not, something leaked.

## 0.5 Panels collapse — standing design principle

Every panel in the app is collapsible, and stays collapsed across restarts
(HM-DEC-021). New panels inherit this; it is not re-decided per panel.

- Built once, as `src/Hamlet.App/Controls/CollapsiblePanel.cs`. Seven copies
  of a header bar is seven places for it to drift.
- Header: chevron + title on the left in the panel's family color — amber
  tuning, blue spectrum, green decode — as **text color only**. The bar is
  never filled with the family color; a column of filled bars reads as
  stripes, not as structure. Panel bodies stay white on warm paper
  (HM-DEC-012). Summary right-aligned, subtle hover, whole bar clickable.
- **A collapsed panel still carries its summary.** Collapsing hides detail,
  never information: `▸ Happening now · 7 spots · updated 30s ago`,
  `▸ Field guide · 6 modes`, `▸ Waterfall · not yet receiving`. A shut panel
  that goes silent is the prime directive broken by omission.
- Expand/collapse state persists per panel in `settings.json`; an unknown
  panel is open.
- The rig display — the IC-7300's own face — is the one exception. It is the
  app's anchor, and **HM-DEC-086 widens that exemption to the whole top strip**
  it sits in: band, frequency, mode, where you are and whether you may transmit
  are not on the canvas, cannot be closed and cannot be moved.
- **A widget that is not on the canvas still carries its news** (HM-DEC-086).
  The same rule one level up: taking a panel off removes a display and never a
  subscription, so a quiet line says what is happening with one press to bring
  it back, and nothing accumulated while it was away is lost.

Practical test: could the operator shut this panel and still know what it
would have told them at a glance? If not, the summary is wrong.

## 0.5.1 What a control looks like — standing rule

**A control's resting appearance says it can be pressed. Grey is reserved for
what genuinely cannot be used** (HM-DEC-087). Fixed once, in the application's
own styles, and never again per screen: the same fault was fixed narrowly three
times before it was fixed here.

**A binding that does not resolve is a defect, not a diagnostic.** Avalonia
yields null on a failed cast rather than throwing, and a button whose command is
null renders and behaves exactly like a disabled one, so the failure is silent
and its symptom is indistinguishable from a design decision. `BindingHealthTests`
builds the real window headless and fails on any unresolved binding. There is no
acceptable number of them.

**The one exception is the law** (HM-DEC-089). Where the operator's license
does not cover transmitting at this frequency, the send controls are disabled and
that is the answer rather than a fault. It still says why, and it still says what
would change it.

Practical test: can the operator tell a live control from a dead one without
pressing it? If not, the style is wrong, whatever the state machine says.

## 0.6 Modes have one color language — standing design principle

Every surface that shows a mode family uses the same four colors, defined once
in `src/Hamlet.App/Controls/ModePalette.cs` (HM-DEC-032). New surfaces read
from it; they do not carry color literals.

| Family | Fill | Ink | Covers |
|---|---|---|---|
| Morse | `#EDC375` | `#5E3800` | CW |
| Digital | `#BFB6E4` | `#2B2360` | FT8, RTTY, PSK31, JS8 |
| Voice | `#A3CBE8` | `#0B3B5C` | SSB, AM, FM |
| Open / mixed | `#E4E0D5` | `#5F5C53` | Unclaimed space, or several at once |

- **Color carries meaning, so it may never be the ONLY carrier of meaning.**
  Roughly one man in twelve has a color vision deficiency, and this hobby's
  demographics make that a real slice of the people who will use this. Every
  colored thing also says what it is: map segments are labeled, the legend
  names each family in words, the listen-only veil hatches as well as tints,
  the band cards carry an icon and a width beside their hue.
- **A map that uses color needs a legend.** A wash nobody can decode is
  decoration, and decoration that looks like information is worse than none.
- **Every ink clears WCAG AA — 4.5:1 — against its own fill**, with no
  exceptions (HM-DEC-036). This hobby's median age makes contrast a mainstream
  requirement here, not an accessibility footnote.
- The family is declared on the data — `Neighborhood.Family`, `ModeInfo.Family`
  — never on the control. A per-control literal is a second copy of the
  language, and a second copy drifts silently.

Practical test: print the screen in grayscale. Can the operator still tell what
each region is? If not, color is doing work nothing else is doing.

## 0.7 The voice — standing rule

Hamlet's explanatory prose is written as **connected speech**: a patient friend
with forty years on the air explaining it while you both look at the radio
(HM-DEC-034). This governs tooltips, blurbs, status lines, panel summaries and
anything else the operator reads.

- Thoughts run into one another. A stack of short declarative sentences reads
  as machine-written, and the person this is for has had enough of being told
  things by machines.
- The reason is attached to the fact, not left implied. "80 m is a night band"
  is a fact; "daylight thickens a layer that soaks up low frequencies, and
  after dark it thins" is the same fact with its reason, and only the second
  one teaches.
- Ordinary words beat correct ones where they differ.
- Numbers are spoken, not counted: "the sun went down about an hour and a half
  ago", never "sunset was 94 minutes ago".
- **Warmth never buys a claim.** It is a matter of how a thing is said and
  never of what is asserted (§0.0). A friendly sentence that overstates what
  Hamlet knows is worse than a cold one, because it is more readily believed.
- **If Hamlet says it, Hamlet explains it** (HM-DEC-041). Any term a
  six-year licensee might not know earns a glossary entry, and the marking
  finds it automatically wherever it already appears.

**Em dashes are used sparingly: at most one in a paragraph, and usually none**
(HM-DEC-040). A dash is usually a sentence that has not decided where it ends.
Prefer a comma, or a full stop and a fresh sentence. Warm writing breathes with
periods, short sentences are allowed to land on their own, and a pause where the
reader should reflect is worth more than a clause bolted on with a dash.

The rule is enforced rather than remembered: `VoiceTests` sweeps every string
the operator can read and fails on the second dash in one passage. Records,
comments and code are outside it, and this file is deliberately full of them.

Copy written before a voice ruling is corrected where it is touched rather than
in one sweep, so the change arrives with the work that gives it context.

Practical test: read it aloud. Does it sound like a person, or like a manual?

## 2. What this project is

Four phases, each delivering something usable on the air:

| Phase | Delivers | Exit criterion |
|---|---|---|
| 1 | CW terminal: connect, key CW from typed text via the radio's keyer, decode received CW to text. Foundation: solution, `RadioEngine`, CI-V serial, audio capture, crude scope display | Call CQ; read the reply on screen |
| 1.5 | The Explorer (HM-DEC-016): neighborhood map with activity dots, mode field guide with waterfall fingerprints, happening-now feed with one-click tune — fixture data behind IActivitySource | A newcomer clicks a story and the rig goes there |
| 2 | Frequency control and scanning: tune, band presets, peak detection on scope data, CW-keying discrimination, click/auto-hop to a found signal | The app finds a CW signal Tim did not tune to |
| 3 | Digital modes: `IModeDecoder` plugins (FT8 via ft8_lib wrap, PSK31, RTTY), auto-detection by convention + spectral signature + parallel probe decode | The app names the mode and decodes it without Tim guessing |
| 4 | Polish and release: waterfall palettes/zoom, decoded-text overlays, settings persistence, installer, docs, public GitHub | A stranger installs it and works a QSO |

Work stays scoped to the current phase. Adjacent work that looks obviously
worth doing is outside the plan: name it and stop (§0.4).

## 2.1 Boundaries

1. **No credentials in the repository.** Ever, including test fixtures.
2. **No third-party proprietary material.** Icom's manuals are cited and the
   cited pages vendored (§4); they are not committed wholesale.
3. **Recorded off-air audio may contain callsigns and message content.**
   That is public by nature (amateur transmissions are public), but fixtures
   committed to the public repo are reviewed by Tim first.
4. **Id sequences are this project's own**: `HM-OPEN-###`, `HM-DEC-###`.
   Never reuse an id, never renumber.

## 6. Standards

| Item | Value |
|---|---|
| Language / runtime | C# on .NET 8 LTS |
| UI framework | Avalonia 11, Fluent theme, light variant (HM-DEC-011, HM-DEC-012). Compiled bindings on by default |
| MVVM toolkit | CommunityToolkit.Mvvm (source-generated `[ObservableProperty]`, `[RelayCommand]`) |
| Solution layout | `Hamlet.sln` at root; `src/` and `tests/` solution folders. Engine: `src/Hamlet.RadioEngine`. Shell: `src/Hamlet.App`. Live activity sources: `src/Hamlet.RadioEngine/Explore`. Signal synthesis and mode audio: `src/Hamlet.RadioEngine/Training`. Audio input and the WAV round trip: `src/Hamlet.RadioEngine/Audio`. CW decoding: `src/Hamlet.RadioEngine/Cw`. Rig state, polling and the CI-V read table: `src/Hamlet.RadioEngine/Rig` and `Civ` (HM-DEC-050). Tests: `tests/Hamlet.RadioEngine.Tests`, `tests/Hamlet.App.Tests` (settings, telemetry payloads, freshness rule — app-layer facts with public promises attached) |
| Project settings | `Nullable` enabled, `ImplicitUsings` enabled, `TreatWarningsAsErrors` true — all new projects |
| Test framework | xUnit, no mocking framework; seams are hand-rolled interfaces (`IRig`, `IAudioSource`, `FakeRig`) |
| Audio | NAudio (WASAPI), in the engine behind `IAudioSource` (HM-DEC-048) |
| Decoder fixtures | `tests/fixtures/cw` — synthesized WAV, 8 kHz 16-bit mono, regenerated byte for byte from the request beside each one (HM-DEC-007, HM-DEC-048). **`tests/fixtures/cw/captured` holds recordings made on the air**, each with the sidecar written at the moment of capture, and they assert what was measured rather than a transcript nobody knows (HM-DEC-091) |
| FFT | **None, and that is the answer rather than a deferral** (HM-DEC-048). The audio pipeline is scaffolded and the CW decoder wants a couple of dozen known frequencies rather than a whole spectrum, which is a Goertzel filter bank: a handful of multiplies per bin per sample, nothing to allocate, no dependency. The question reopens if phase 3 needs a wideband transform in software, and the waterfall does not count because the radio computes that itself (HM-DEC-005) |
| CI | GitHub Actions, build + engine tests, added once the solution exists |
| Data files | `/data` at repo root; vendored citations in `data/vendor/`; cited Part 97 privileges in `data/privileges/` (HM-DEC-029). A source whose terms forbid redistribution is cited by page and never vendored (HM-DEC-049) |
| Spelling | **American English throughout** — identifiers, comments, prose, records, UI text (HM-DEC-035) |
| Versioning | Semantic, set once in `Directory.Build.props` (HM-DEC-063). Major breaks an existing setup or reconceives the app. **Minor is the phase; patch is the work unit within it** (HM-DEC-150) — a phase bumps the minor and resets the patch to zero, each work unit bumps the patch, and the minor is the same number as `PROJECT_STATUS.md`'s `PHASE`. A session reads the current version from `Directory.Build.props`, bumps it, and reports what it moved from and to. `CHANGELOG.md` indexes which rulings shipped in which release and carries none of their reasoning |

## 6.1 Spelling — the three exceptions

American spelling is the standard everywhere, with exactly three exceptions:

1. **A quoted external source keeps its own spelling, verbatim.** SOTA's terms
   of service, the CFR, a vendored manual page: a quotation that has been
   tidied is no longer a quotation (§4). This covers `data/vendor/` entirely.
2. **A rename that changes a stored settings key ships with a migration**, and
   a test that proves an existing profile survives it. `LicenceClass` →
   `LicenseClass` renamed the key in `settings.json`; without
   `SettingsMigrations`, the first launch after the upgrade would silently take
   the default and forget the operator's class and its provenance.
3. **The canonical tool scripts under `tools/` are exempt entirely**
   (HM-DEC-036). §9.4 makes `get-files.template.bat` verbatim, and their whole
   value is being known-good and untouched — a rule with a "but it was only a
   comment" exception is not a rule. Their spelling is frozen at whatever it
   is, including `rem --- normalise`.

The second is the one that bites. A spelling change to a *public* identifier is
not cosmetic — check whether it is persisted, sent over a wire, or written into
the telemetry record before making it.

## 8. Evidence

The app's own record exists to prove what it heard and what it did (§0.0.1):

1. **Replay** — any decode can be reproduced from a captured WAV plus the
   recorded decoder parameters.
2. **Debugging** — the CI-V log says what was sent and received, verbatim,
   with millisecond timestamps.
3. **Test authoring** — a captured failure becomes a fixture.

**Never-throw discipline**: logging that can crash the app is worse than no
logging. A failed write is dropped and counted, never propagated. This binds
hardest on the decoder's own record, which runs on the audio thread: aggregate
over an interval and allocate nothing per character, because a decoder that
stutters to write its diagnostics has traded the thing for the record of it.

## 8.1 The record is a decision record — HM-DEC-077

> **Every decision point that can go more than one way emits an event naming the
> branch taken and the state that determined it. Significant events carry the
> rig state as Hamlet believed it at that moment.**

The fault this replaces, in one sentence: **Hamlet logged what it did and never
what it decided.** Every event was a completed action, so there was no record
anywhere of a thing Hamlet chose not to do or tried and failed at. A refusal is
an outcome. A failure is an outcome. Both are as loggable as success and more
useful, because success is the case nobody ever has to diagnose.

What follows, and is not to be re-argued:

- **Every outcome event carries the same three things.** `outcome` — proceeded,
  refused, failed or degraded. `reason` — a **stable machine token**, never a
  display string, because a display string gets reworded the next time somebody
  improves the copy and takes every comparison across sessions with it.
  `determinedBy` — the state values that decided it, each with its provenance
  and the age of the reading.
- **Unknown, off, unsupported and stale stay four different things**, in the
  file and on the screen. Refusing on unknown is correct (HM-DEC-050); refusing
  on off is something the operator can walk across the room and fix. A record
  that conflates them is worth nothing on the evening it is needed.
- **A row nobody read says unknown and never zero.**
- **Levels mean something.** A refusal is a warning, a failure is an error, a
  reconnect nobody asked for is a warning however well it went. Anything a
  person would want to find by scanning is not `info`.
- **A decision emits when it is made, not when a button is pressed.** A disabled
  control fires no handler, so a record that only listens to handlers cannot
  tell "Hamlet refused" from "Hamlet is broken" from "nobody pressed it".
- **The reason reaches the operator, not only the file.** A file somebody has to
  upload is the second line of defense; the screen is the first.
- **HM-DEC-018 holds without exception.** No callsign, no name, no location, no
  message content, no decoded text, no upload. The payload shapes have nowhere
  to put them, which is stronger than every call site remembering.

## 9.0 What every session keeps when it changes a file

- Complete, working files. Never snippets or "add this after line N".
- Never edit a file whose current content has not been read in this session.
- Take no step outside the approved plan. **A decision that is not in `DECISIONS.md` is not made** (9.5, in `rules\verify.md`).

## 10.1 Known blind spots — READ BEFORE TRUSTING IT

Recorded from real use in the parent project, where they produced wrong
conclusions that survived several sessions:

- **Static-class member calls produce no edges.** Graph isolation of a
  static class is NOT evidence of dead code; acting as though it were has
  already proposed deleting live code.
- **Service-locator and reflection calls produce no edges**, likewise
  XAML→ViewModel wiring (`DataContext` set in code, compiled bindings) —
  expect the App's views to look less connected than they are.
- **The file scan has missed files that exist.** Absence from the graph is
  not absence from the repository — the listing is authoritative for what
  exists.
- **Thin communities are omitted from the report.** A node can be in
  `graph.json` and not in `GRAPH_REPORT.md`. Query the JSON before
  concluding something is missing.
- **The graph goes stale silently**, and low cohesion scores on governance
  prose (this file) are noise, not a refactoring signal.

**Rule: the graph raises questions, it does not answer them.** Anything it
suggests about dead code or orphaned classes is verified against the real
tree — the listing or a file read — before it is acted on.
