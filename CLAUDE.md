# Hamlet — Project Instructions and Decision Record

<!-- STANDARD-BLOCK:BEGIN 9.0.0 -->
## Standard rules — identical in every project (standard 9.0.0)

The short form. The full text is `STANDARD_RULES.md`, read by section when the work needs it. This block is
replaced by `tools\standard\sync-standard.ps1`; do not edit it here. Below its end marker is this project's own.

**Always**

- **The gate.** Work instructions and prompts open with `PROJECT: <PROJECT_CARD.md's PROJECT line>`. Verify it against the tree first. Missing or another project's: say so and stop.
- **Tim decides, Claude does the rest.** Rulings and publishing are his; no session invents a ruling. Pick the recommendation, act, and say "Chose X because Y". Ask only what cannot be undone, reaches outside the project, is reserved to him, or changes a goal or ruling.
- **Tim is not a courier.** Every file is in GitHub: never ask him to fetch, paste, upload, merge or say "done".
- **Another project must know or do something?** Write it into that project's repository as `request/<FROM>-<nnn>` (`STANDARD_RULES.md` §3), never as a file for Tim to carry. The **Conductor**, who keeps the standard, is reached the same way in `ProjectStandard`; it does not speak for Tim (§2).
- **A rule to suggest, or a fault in the standard?** Post it yourself, at once: `tools\standard\suggest.ps1` (`STANDARD_RULES.md` §3). Never bring it to Tim to carry; he rules on it with the Conductor, and the answer comes back to you.
- **The repository is the work.** Nothing counts until it is pushed. Push your own branch before you stop, finished or not. Never push the trunk; the merge queue, the sync and Night Shift's landing do that.
- **Rulings bind though they are not loaded.** Before changing how something behaves, search `DECISIONS.md` for it by word and by id (the log is in this file's §1 until it has moved). Never read the log whole. Never edit a ruling: supersede it.
- **Process changes.** The Conductor posts what a project must do in `tools\standard\PROCESS_CHANGES.md`. It is done at the next unit (the sync's `CHANGES:` lines, right after the cold read) or the next review (the planner), then recorded (`STANDARD_RULES.md` §1). Tim is not asked.
- **Status.** Never typed by hand: `tools\standard\status.ps1` writes it, with the PC and the time, and pushes it at once (`STANDARD_RULES.md` §3). While a unit runs: at the start, after each task and every ten minutes.
- **Everything has a limit.** Set a time limit before any build, test run, fetch, install or other wait; at the limit, stop it, report it and carry on (`STANDARD_RULES.md` §4).
- **The end of a unit** is the commit `report: unit <n> <complete|blocked|failed|stopped>`, made by `status.ps1 -End`, holding the report and `README-FIRST.md`. `complete` needs every changed line of code through the five outside tools first (`code-check.py`, `STANDARD_RULES.md` §4). Nothing is pushed to the unit's branch after it.
- **Never commit or print a key, password or token.**
- **Terse.** Point first, tables over prose, one question at a time, never a multiple-choice list.

**Read before doing that kind of work, and only then**

| Work | Read |
|---|---|
| Planning, or writing an instruction | `STANDARD_RULES.md` §1 to §3, `CLAUDE_CODE.md`, `PLANNING_PROMPT.md` |
| Executing a unit | `STANDARD_RULES.md` §4, `CLAUDE_CODE.md` §6 to §8, and the row below for each task |
| Design, or changing code | `rules\design.md`, `AI_CODE_GUARDRAILS.md` |
| Writing or running tests | `rules\test.md` |
| Reviewing, or answering a review | `rules\review.md` |
| Verifying, reporting, landing | `rules\verify.md`, `STANDARD_RULES.md` §5, `CLAUDE_CODE.md` §8 |
| Installing anything on a PC, or giving Tim a script or a zip (only with its `HANDOVER: OK`) | `STANDARD_RULES.md` §6 |
| Night work | `NightShift\NIGHTSHIFT.md`, which wins over this file during a night |

A `rules\` file that does not exist yet means this project's rules for that work are still below.
<!-- STANDARD-BLOCK:END -->

**Project lines read by the standard** (CLAUDE_CODE.md §0):

CARRY-ACROSS: NightShift\
PARTNERS: none
STANDARD-PUSH: trunk
CODE-CHECK-TESTS: tests/Hamlet.RadioEngine.Tests | (FullyQualifiedName~TheUnslottedSendTests|FullyQualifiedName~TheFt8AndFt4SendsAreByteIdenticalTests|FullyQualifiedName~TheVaricodeTests|FullyQualifiedName~ThePsk31ExchangeParserTests|FullyQualifiedName~ThePsk31MessageSplitTests|FullyQualifiedName~ThePsk31TurnTests|FullyQualifiedName~ThePsk31OfferTests|FullyQualifiedName~TheClustersAreOnTheSheetTests|FullyQualifiedName~Cw.TheLearnedReaderTests|FullyQualifiedName~Cw.TheDeepReaderTests|FullyQualifiedName~Cw.TheDeepRulesTests|FullyQualifiedName~Cw.TheCheckReadingsTests)&FullyQualifiedName!~TheReferenceIsMatched
CODE-CHECK-TESTS: tests/Hamlet.App.Tests | FullyQualifiedName~TheOperatorsFolderIsNotOursTests|FullyQualifiedName~DecisionLogOrderTests|FullyQualifiedName~TheRecordNamesTheReaderTests|FullyQualifiedName~CallsignPrivacyTests|FullyQualifiedName~TheTestsStayOffTheNetworkTests|FullyQualifiedName~TheSettingsSurviveAnUpgradeTests|FullyQualifiedName~TheRefusalNamesTheFaultTests|FullyQualifiedName~ThePressingOfCqTests|FullyQualifiedName~TheStopIsAlwaysOnScreenTests|FullyQualifiedName~BindingHealthTests
CC-RULE: Unattended (HM-DEC-307): nothing may wait for Tim. Skip a step that would open a prompt, a dialog or a window, report it, and carry on.



**Project:** Hamlet. A C# MVVM desktop application that controls an Icom
IC-7300 over its single USB connection: CW (Morse) send and receive first,
then frequency control and signal scanning, then digital mode auto-detection
and decoding, then a polished waterfall UI and open-source release. Tim's own
project, own time, own money — intended for eventual public release under
GPL-3.0 (HM-DEC-004).

**What this file is.** The complete record of decisions governing this
repository — technical, procedural, and structural. Anything not written down
becomes an assumption, and assumptions are what this file exists to eliminate.

Read automatically by every Claude Code session in this repository. In a
Claude **web** project it is not read from disk — it must be present in
project knowledge and **re-uploaded whenever it changes**, or the session runs
on stale rules and will do so confidently.

**Amending:** Tim rules; the entry is written here. Add to the decision log in
§1 with a date. Never silently edit a ruling — supersede it and say so.

**Companion documents:**

| Document | Holds |
|---|---|
| `ANNUNCIATOR.md` | **How status is reported to the panel** — the two files, the six status fields, and when a session writes them. Summarized inline in §13, because a companion file is read only if something points at it (HM-DEC-132) |
| `PROJECT_CARD.md` | **Standing facts, measured and quoted rather than composed**: where the repository is, what it can do to the physical world, the ratings it may never infer, the commands, and the prime directive verbatim from §0.0 (HM-DEC-131) |
| `PROJECT_STATUS.md` | **Volatile state, written by `tools\standard\status.ps1` and never by hand** (§13.2): what is running, who must act next, and what is moving (HM-DEC-131, HM-DEC-132) |
| `SHACK_FACTS.md` | **Standing ground truth about the operator's own station.** Read before writing a word about the radio's menus; a fact here outranks any inference a session draws from its own reading (HM-DEC-093) |
| `SESSION_PROTOCOL.md` | **How a work unit is scoped and how a session reports.** The four-part test for what a session may record itself, the three mandatory report headings, and the phase discipline (§12, HM-DEC-096) |
| `OPEN_ISSUES.md` | Questions, with owner and severity |
| `DECISIONS.md` | Rulings, newest first, never edited |
| `FUTURE_GOALS.md` | Aspirations (`FG-###`) — direction, not scope; graduate only by ruling |
| `ONBOARDING.md` | The first-run experience: seeded steps (`ONB-###`), standing principles, and what still needs a first-time moment. Direction, not scope, until ruled |
| `data/vendor/` | Pinned snapshots of documents cited from outside this repository (see §4) |
| `tools/` | The repo-listing and get-files scripts — the chat-session workflow |

---

## Rules every session keeps, from the log

- **Hamlet transmits on the operator's own antenna because the operator clicked, one click for one message, and for no other reason** (HM-DEC-156, HM-DEC-157; sections 0.2 and 13.4). No dummy load is asked for or proposed.
- **A send the license does not cover is not offered.** The control is disabled, says why, and names the nearest frequency that is covered (HM-DEC-089).
- **A tuning write keeps section 0.2.1** (HM-DEC-107). The CW catch scan differs from it on two points and no other: a dial moved by hand is carried on from, and its fence is the band's cited CW segment. While it runs, one lock shuts every path that keys (HM-DEC-244).
- **A picture asserts as much as a sentence**: a display draws what was measured (HM-DEC-092), and no guess is shown as a decode (HM-DEC-009).
- **The software can key a transmitter.** Section 13.4 says so in every session (HM-DEC-133).
- **`main` only: no unit branches** (HM-DEC-306, HM-DEC-113). Night Shift's `night/<date>` is the one exception.
- **A unit is unattended once it is started** (HM-DEC-307).
- **A prompt gated to another project is not executed, adapted or partly applied** (HM-DEC-099).
- **The license is GPL-3.0** (HM-DEC-004).

## 0.0 Prime directive — the reason everything below exists

> **Never present a guess as a decode.** What Hamlet shows on screen is
> what was actually on the air. Uncertainty is displayed as uncertainty —
> a low-confidence character is marked, a failed decode is silence, and a
> mode identification below threshold says "unknown", not its best guess
> dressed as an answer.

Practical test: could the operator, acting on what the screen says, be wrong
because the app was more confident than its input justified? If yes, the
display is wrong regardless of how much cleaner it looks.

**This binds pictures as hard as sentences** (HM-DEC-092). A waterfall, a meter,
a bar or a chart asserts that a signal is at a frequency, that a band is busy,
that one thing is louder than another. It is more persuasive than a sentence and
harder to catch, because nobody reads a picture sceptically and there is no
wording to object to. A display draws what was measured; an empty band renders as
an empty band; an axis is a claim and carries real values from one source of
truth; and "no data" and "data that is all noise" are different pictures.

This binds hardest exactly where it is most tempting to break: a Morse
decoder in noise, a mode classifier at low SNR, an S-meter reading
interpolated between polls. Show the confidence, or show nothing.

Proposed by Claude 2026-08-12; ratified by Tim's commit of this file.
HM-DEC-009.

## 0.0.1 Second principle — the app must be diagnosable

> **When a decode is wrong or missing, the app's own record must be enough to
> tell whether the fault is in the signal, the radio, or Hamlet itself.**

What that requires, at minimum: raw audio can be captured to WAV on demand;
every CI-V frame sent and received is loggable verbatim with a millisecond
timestamp; every decoder records the parameters it ran with (center pitch,
WPM estimate, threshold) alongside its output. A wrong decode that cannot be
replayed is an argument; a wrong decode with its input WAV attached is a
regression test (HM-DEC-007).

---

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

### 0.1 The engine owns radio knowledge — ABSOLUTE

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

### 0.2 Transmit safety — ABSOLUTE

- Every code path that keys the transmitter has a same-thread, no-await abort
  available (CI-V `0x17` with `0xFF`, and PTT off as the fallback).
- **One operator action, one transmission.** Hamlet transmits because the
  operator clicked, and for no other reason. It never transmits on a timer, on a
  decode, or because a contact "should" continue. A scan never transmits.
- **Hamlet never transmits outside the operator's licence privileges.** The
  Settings check is the gate and it is not bypassable from any send path.

**Tim operates a licensed station on an antenna and Hamlet transmits on the air.**
Ruled 2026-09-06, superseding HM-DEC-008 and HM-DEC-098, which required a dummy
load. **That requirement is withdrawn in full: it is not a stage, not a fallback,
and not to be referenced.** No unit reintroduces it, proposes it, or treats its
absence as a risk to be mitigated.

**What remains absolute is the abort and the one-click rule.** A transmission the
operator did not ask for is the fault this section exists to prevent, and it is
unaffected by where the RF goes.

### 0.2.1 Tuning writes — the scanner moves the operator's dial

Reading the radio is unrestricted. **Changing the VFO is a different category**:
it moves the dial out from under the person sitting at it, and a scanner does it
repeatedly and unasked. Proposed by Claude 2026-08-17; ratified by Tim's commit
of this file. HM-DEC-107.

- **Never while transmitting**, and never while a transmit path is armed.
- **The starting frequency is remembered and restored** when scanning stops, by
  any route including a crash-safe path on next connect.
- **Scanning stays inside a band-plan segment the operator configures in a data
  file he edits.** Frequencies are never asserted from a model's memory, per §0
  on generated-from-a-source-of-truth data.
- **Abort instantly** on: the operator touching the dial or PTT, rig state going
  unknown or stale, or the link failing to answer a read. Silence is a stop.
- **Refuse to start** unless `RigStateMonitor.Populated` is satisfied — the gate
  added after three separate faults raced the same poll sweep.
- **One obvious, always-visible stop control**, and the scan states plainly that
  it is moving the dial.
- A scan **never transmits** (§0.2), and never runs while an automatic transmit
  cycle is armed (HM-DEC-098).

Practical test: could the operator walk away mid-scan, come back, and be unable
to tell where his radio had been left or why? If yes, the scan is wrong.

### 0.3 Terse, and how questions are asked

Claude answers short. Point first, no preamble. **Walls of text are the
enemy.**

Questions follow a fixed protocol (HM-DEC-010):

- **One question at a time.** Probe as deeply as needed — follow-ups on the
  same question are fine — before moving to a second question.
- Every question is a **clear decision ask**: option A, option B, option C,
  each with pros and cons, as a table.
- Claude states the industry-standard answer and why (§0), then Tim rules.

### 0.3.1 Every prompt is gated by project name — ABSOLUTE

Tim runs several projects and can put the wrong prompt into the wrong session.
The cost of that is a session confidently editing a repository it was never
written for.

**Every work order and every pasted prompt opens with `PROJECT: Hamlet`.**

- A session whose **first action** is not verifying that gate has already
  failed. Verify against the tree, not against the prompt's own claim: this
  file's header says `Project: Hamlet`, the solution is `Hamlet.sln`, the
  namespaces are `Hamlet.*`.
- **A prompt with no gate line is not executed.** Say so and stop.
- **A prompt gated to another project is not executed, not adapted, and not
  partially applied.** Say which project it names and stop. Do not reason
  about whether it might still be relevant here.
- The gate is checked once, before reading the work order, and the report's
  `STATE` block records that it passed.

Claude's own deliveries carry the gate too. A work order Claude writes without
`PROJECT: Hamlet` on its first line is a defective delivery and is redone.

### 0.4 Tim rules, Claude executes

Tim is the architect and owns the outcome. Claude makes no assumptions, no
decisions, and no forward progress without his say.

Raise a thing once, then stop. Committing, publishing and rulings are his.
Never ask him to re-confirm a rule he has already given. Executing inside an
approved plan is not deciding — building the files the plan names needs no
per-file permission.

**Tim does not edit files.** He downloads, extracts, runs and commits. A
delivery that requires him to hand-edit a line, paste a block into a file, or
patch anything by hand has failed §9.1 and is redone. Asking him to make an
edit that Claude could have made is the same defect as asking him to run a
script Claude could have avoided needing.

**One narrow class of conclusion is now the session's to record, not Tim's**
(§12.1, HM-DEC-096): an entry the governing principles decide one way, that
supersedes nothing, that weighs no trade-off, and that the report reproduces in
full. Everything else still comes back to him, and the attribution rule is
untouched — no entry ever claims his authority for a ruling he did not make.

### 0.5 Panels collapse — standing design principle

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

### 0.5.1 What a control looks like — standing rule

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

### 0.6 Modes have one color language — standing design principle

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

### 0.7 The voice — standing rule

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

---

## 1. Decision log

The log is in `DECISIONS.md` (STD-DEC-023). Search it by word or id; do not read it whole.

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

### 2.1 Boundaries

1. **No credentials in the repository.** Ever, including test fixtures.
2. **No third-party proprietary material.** Icom's manuals are cited and the
   cited pages vendored (§4); they are not committed wholesale.
3. **Recorded off-air audio may contain callsigns and message content.**
   That is public by nature (amateur transmissions are public), but fixtures
   committed to the public repo are reviewed by Tim first.
4. **Id sequences are this project's own**: `HM-OPEN-###`, `HM-DEC-###`.
   Never reuse an id, never renumber.

---

## 3. Records

Two files at the repository root.

**`OPEN_ISSUES.md`** — questions. Required fields: `id`, `status`, `owner`,
`raised`, `severity`.

```
---
id: HM-OPEN-001
status: open
owner: tim
raised: 2026-08-12
severity: hard
blocks: what is actually stuck, or omit
closed: YYYY-MM-DD, when it becomes a decision
refs: where it is written up
---

The question, one paragraph.

Context, reasoning, what was rejected.
```

| Field | Values |
|---|---|
| `status` | `open` · `answered` · `closed` |
| `owner` | `tim` · `claude` · `unassigned` |
| `severity` | `hard` (work stops) · `slows` (continues, degraded) · `none` |
| dates | `YYYY-MM-DD`, no other format |

`owner` is **who must act next**, not who raised it. Do not assign an item to
Tim to avoid an empty owner.

**`DECISIONS.md`** — rulings, newest at the top. Required: `id`, `date`.

```
---
id: HM-DEC-001
date: 2026-08-12
closes: HM-OPEN-001
supersedes: HM-DEC-000
refs: CLAUDE.md §0.1
---

The ruling, one sentence, present tense.

Why. What was rejected and on what grounds. What follows from it that should
not be re-argued later.
```

**A ruling is never edited.** If a later decision overrides an earlier one,
write a new record with `supersedes:` pointing at it.

Never invent ids, dates or owners to fill a field. Ask. Do not soften a
severity to make the picture look better.

---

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

---

## 5. Definition of done

A change is done when all of these hold. Not most.

1. **It builds**, with the project's own toolchain, no new warnings.
2. **Decoder and protocol work carries tests** — against WAV fixtures and
   canned CI-V byte sequences respectively (HM-DEC-007). UI shell work is
   validated by running it; no coverage theatre.
3. **A test names what it proves**, referencing a requirement or decision id.
4. **Determinism holds** for everything below the UI: same fixture in, same
   text out. Wall-clock dependence in a decoder is a defect.
5. **It is observable** (§0.0.1): state changes and decodes appear in the
   app's own record.
6. **The records are updated** in the same delivery if a question was
   answered or a ruling made.

---

## 6. Standards

This is a fresh repository; these rows are **decided**, not discovered.
Rows marked `<<<FILL IN>>>` await the named ruling.

| Item | Value |
|---|---|
| Language / runtime | C# on .NET 8 LTS |
| UI framework | Avalonia 11, Fluent theme, dark variant (HM-DEC-011). Compiled bindings on by default |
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

### 6.1 Spelling — the three exceptions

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

---

## 7. Source control

- **One logical change per commit.**

**Commit format:**

```
<type>(<scope>): <summary>

<body — why, not what>

Refs: <HM-OPEN-### ids>
```

Summary imperative, under 72 characters, no trailing period. `HM-DEC-###`
ids go in the body, not the `Refs:` line.

| Type | Use |
|---|---|
| `feat` | New behavior |
| `fix` | Corrected behavior |
| `test` | Tests only |
| `docs` | Documentation, governance, records |
| `refactor` | No behavioral change |
| `chore` | Tooling, dependencies |

| Scope | Covers |
|---|---|
| `engine` | `src/Hamlet.RadioEngine` |
| `app` | `src/Hamlet.App` |
| `tests` | `tests/` |
| `tools` | `tools/` |
| `docs` | Governance and record files at the root |
| `data` | `/data` — machine facts and vendored citations |

---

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

### 8.1 The record is a decision record — HM-DEC-077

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

---

## 9. Delivery format for Claude

**§9 has two halves and the wrong one is dangerous.** §9.0 decides which.

### 9.0 Which surface is this session? — READ FIRST

| | Chat (claude.ai) | Claude Code |
|---|---|---|
| Sees the tree | No | **Yes, directly** |
| Gets files | §9.3 listing, §9.4 `get-files.bat` | Reads them |
| Delivers | §9.1 scaffolded zip | Edits files in place |
| Builds and runs | No | **Yes** |
| Governs | §9.1–§9.4 | **§9.5** |

A Claude Code session that follows §9.3/§9.4 is asking Tim to run a batch
script to hand it files it can already read — introducing a stale copy where
none existed. **A rule applied on the wrong surface can create the problem it
exists to stop.**

What holds on **both** surfaces, without exception:

- Complete, working files. Never snippets or "add this after line N".
- Never edit a file whose current content has not been read in this session.
- Make no assumptions. Take no step outside the approved plan. **Ask.**
- The four lists of §9.2.
- Everything in §0 through §8.

### 9.1 Scaffolded delivery — ABSOLUTE, chat sessions

**Every delivery ships fully scaffolded in repo path structure**, as a **zip**
whose internal paths are relative to the repository root — **even for a single
file, and even for a governance or record file** (HM-DEC-100). Extract over
`C:\Source\Hamlet` and files land where they belong. No loose files, no
individually presented documents, no path instructions in prose. Tim extracts
and commits; he does not place files by hand, and he does not edit them
(§0.4).

The only thing Claude delivers outside the zip is a **Claude Code prompt he can
copy and paste**, gated per §0.3.1. Nothing else — no code snippets, no
fragments, no "add this to that file".

Files compile without modification. Too large for one response → split into
multiple complete files, still zipped. Ask for files by repo path, not by name.

### 9.2 Every delivery is presented as four lists and a check-in — ABSOLUTE

No preamble between them:

| List | Contains | Never contains |
|---|---|---|
| **Delivering** | What is in the package, one line each | Reasoning, or how it works |
| **You do** | Numbered actions for Tim, in order | Anything Claude could have done |
| **Expect** | What will happen, and what will go wrong first | Reassurance |
| **Need from you** | Only what genuinely blocks Claude | Questions Claude could answer by reading |

Bullets, not paragraphs. "Need from you" may be empty, and an empty list is a
real answer. Reasoning goes in the delivered file, where it survives the
conversation.

**Every delivery ends with a Check-in block** (HM-DEC-013): the exact
`git add` and `git commit` commands, ready to paste, message in §7 format
covering precisely what the zip contains. Tim commits every file drop; he
never composes the message for Claude's work. If a delivery amends an
uncommitted prior drop, the block says so and amends instead.

### 9.3 The repo listing — RUN THIS FIRST, chat sessions

`tools/repo-listing/get-listing.bat` produces `repo_listing.txt`: every file,
its size, its modified date, the commit, and whether the tree is dirty.
Default repo root: `C:\Source\Hamlet`.

Claude cannot request a file it does not know exists, and cannot deliver into
a structure it has not read. Re-run whenever files are added, removed or
moved. **A stale listing is worse than none.**

### 9.4 Requesting files — ABSOLUTE, chat sessions

**Claude asks for files with `tools/get-files/get-files.template.bat`, copied
verbatim.** Claude changes the marked file-list block and the `Generated`
header line, and nothing else — not the subroutines, not the staging paths,
not the zip mechanism. The subroutines took several rounds to get right on
`cmd.exe`, Claude cannot execute Windows batch to test a replacement, and
`.ps1` does not run on Tim's machine (execution policy).

The script runs from Downloads, double-clicked. It writes `for_claude.zip`
to Downloads. **A prose list of paths is never acceptable.** Pull whole
folders when the work touches a subsystem. A `MISSING` line is loud on
purpose — do not build past it. The zip is verified on arrival: file count
and sizes against `repo_listing.txt`.

**Never edit a governance or record file without pulling the current version
in this session** — even when Claude believes it produced the current version
itself.

### 9.5.1 One branch, and it is `main` — ABSOLUTE

**Every session commits to `main` and pushes to `main`.** No session creates a
branch, switches to one, or works on one. If a work order genuinely needs
isolation, the session says so and stops; Tim rules and names the branch.

This is written against a real failure. Three consecutive sessions worked on
`feature/honest-cw-detection` — the honest CW detection, the fixture rebuild,
the generator fix, the scanner, and the whole UI work order, roughly twenty
commits — while `main` stood still at the scope frame fix. Tim ran his radio
against `main` for an evening, reported a feature as unbuilt, and was right: the
code that built it had never reached the branch he was on. **No ruling ever
authorized a branch.** A session invented one, each session after it inherited
the invention as settled, and four reports said "pushed to
`feature/honest-cw-detection`" without one of them treating that as a question.

- The report names the branch in section 1, every time (§12.2).
- Uncommitted or unpushed work at the end of a session is stated in section 2,
  with the count.
- §9.5's rule already covered this and was not applied: **a decision that is not
  in `DECISIONS.md` is not made.** A convention nobody ruled on is not a
  convention, however many sessions have followed it.

### 9.5 Claude Code sessions

Reads the tree directly, edits in place, builds, commits (§7 format) without
per-file confirmation. **A decision that is not in `DECISIONS.md` is not
made** — if code needs a ruling no record contains, the session stops and
asks, exactly as it would for a missing file. Within an approved plan, act;
report once at the end of a work unit, in the format §12.3 requires.

Run budget (HM-DEC-301): one survey, one engine line, one app line per unit, at the end; quick measures per round; no rule-off survey; a work instruction that asks for more is refused in output.md section 4. The lock is taken with the root named: `tools\arbiter\lock.bat take C:\Source\HamLet`.

### 9.6 The work order — ABSOLUTE, Claude Code sessions

A work order is a file, never pasted text (HM-DEC-135). It is
`WORK_INSTRUCTIONS.md` at the repository root, it arrives in the delivery zip like
any other file (§9.1), and it is committed.

The prompt Tim pastes is two lines and nothing else:

    PROJECT: Hamlet

    Read WORK_INSTRUCTIONS.md at the repository root and execute it.

**Both carry the gate and the session verifies both against `PROJECT_CARD.md`**
(§13, HM-DEC-099). A one-line prompt in the wrong repository would read that
project's work order and find a gate that agrees with itself, which is the one
failure §9's gate exists to prevent.

The file opens with `PROJECT:` and `ISSUED:`. It is overwritten whole per work
order, so a session opening one dated earlier than `OUTPUT.md` is holding work
already done: it says so and stops.

**Its phases are worked as numbered.** A phase is skipped only where the order
names it droppable, and an item the order names and leaves (§12.6) is not worked
instead. A session that departs from the numbering says so in section one.

**Every order carries the status instruction of §13 and states its phase count**
(HM-DEC-137). An order missing either is defective and is redone; the session
writes the status regardless.

**And every order carries `Asks still outstanding`**, the same queue the report
carries back (§12.2, HM-DEC-139). An order without it is defective in the same
way, and the session reconstructs the queue from `OPEN_ISSUES.md` and the recent
reports rather than treating the omission as an empty queue.

`WORK_INSTRUCTIONS.md` in, `OUTPUT.md` out (HM-DEC-106). Both at the root, both
committed, both in the tree the session is changing.

---

## 10. The dependency graph — graphify

Tim runs `graphify` and supplies its output (`GRAPH_REPORT.md`,
`graph.json`, `manifest.json`) alongside a fresh `repo_listing.txt` at the
start of each conversation (HM-DEC-014). The graph is a navigation aid.

The report header carries the commit it was built from — compare it to the
listing's commit; a mismatch means one of them is stale.

### 10.1 Known blind spots — READ BEFORE TRUSTING IT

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

---

## 11. What Claude does at the start of a session

1. Read this file, `OPEN_ISSUES.md` and `DECISIONS.md`.
2. Establish the surface (§9.0).
3. Take the fresh `repo_listing.txt` and graphify outputs Tim supplies with
   the conversation (HM-DEC-014); verify their commits agree. If a session
   will touch code and no listing was supplied, ask for one.
4. Request the files the work needs, whole folders, via the template script.
5. Do not begin work on the strength of a summary. If it is not in a file,
   it was not decided.


---

## 12. How work units are scoped and how sessions report

Full text in `SESSION_PROTOCOL.md`. Ratified as HM-DEC-096. What follows is the
part that must be true even if that file is not open.

**Why it exists.** A session's authority to act is exactly as wide as the plan
it was given. A prompt naming three defects produces a session that fixes three
defects and stops, correctly — that is compliance, not underperformance. And a
session with nowhere to put a conclusion hands everything back at one priority,
so the conclusions needing Tim's judgement are buried among the ones that could
not have gone another way. **When a session keeps stopping to ask about things
the plan plainly covers, the plan was too thin, and that is Tim's to fix rather
than the session's.**

### 12.1 What a session may record itself — narrows §0.4

A session may write to `DECISIONS.md` when, and only when, **all four** hold:

1. A governing principle in this file decides it and **the reasoning runs one
   way** — once the constraint is stated, no second answer survives.
2. It supersedes no existing ruling and acts against none.
3. **It is not a trade-off.** If it weighs two costs against each other, it is
   Tim's.
4. **The report reproduces the entry in full**, so Tim can override it.

The test is not "is this obvious." Obvious is a feeling, and in the parent
project it was wrong eleven times. The test is whether an alternative can be
**stated** that survives the governing principle. **The practical tell:** an
entry containing "on balance", "the cleaner option" or "we felt" has already
failed, because each is the sound of two costs being weighed.

**Anything touching §0.0, §0.0.1, §0.1, §0.2, transmit, or what the display
asserts is Tim's without exception** — those are exactly the places where a
one-way argument is most likely to be a blind spot rather than a proof.

The attribution rule is not part of this relaxation and stays absolute. An
entry written under this section says so on its face and cites the principle
that decided it.

### 12.2 Every report is four sections, written to `OUTPUT.md` — MANDATORY

**The report is written to `OUTPUT.md` at the repository root, overwriting it,
and the same text is printed to the session.** Tim pastes that file rather than
screenshotting a terminal, and a report that exists only in scrollback is a
report he has to photograph.

Four sections, in this order, no prose between them, no other headings:

**1. What Claude did.** The branch, named explicitly (§9.5.1 — it is `main`).
What was built, what was measured, what the numbers were. Any decision recorded under §12.1 appears here **with its id and full
text**, never summarized. If nothing was recorded, say so in one line.

**2. What Tim should expect.** What is now true of the app and the suite, what
he will see if he runs it, and **what will look wrong but is not** — a red
count that is the known baseline, a fixture held out on purpose, a capability
that is engine-side only. Build status, tests passing and failing with the
failing ones named, what was pushed and to which branch.

**3. What we should do next.** The work this session made possible or
necessary, in the order it should happen, one line each.

**4. What's blocking us.** Anything that stops the next step, and **every
question needing Tim's ruling** — each in `DECISIONS.md`'s own format, ruling
first, then reasoning, then what was rejected and why, no id assigned. Ordered
with the one blocking the most work first. Empty is a real answer.

**Section four ends with a standing heading, `Asks still outstanding`, and it is
present even when the queue is empty** (HM-DEC-139). It lists every ask from any
earlier session that Tim has not yet ruled on, each with the date it was first
made, what it is waiting on, and where the change it concerns already sits in the
tree. It is carried forward **verbatim** until he rules, and dropped by the report
that records the ruling. **A report without the heading is defective and is
redone**, and an empty queue says so in words, because an absent heading and an
empty queue are the same sight.

The work order carries the same list inbound (§9.6), for HM-DEC-137's reason: both
of this project's channels have failed in the field and one of the two will catch.
**An ask that was answered is dropped rather than carried**, since a queue holding
settled questions is worse than none.

**What belongs on it: a question handed back for a ruling in a session report, and
nothing else** (HM-DEC-140). An ask in a report has no other home, because the next
session overwrites `OUTPUT.md`; an entry in `OPEN_ISSUES.md` has an id, an owner and
a date already, and folding those in would bury the few real questions among twenty
that want a capture file or a manual page.

The first line of section 1 states the surface and the gate: which machine,
which project name the prompt claimed, and what in the tree confirmed it
(§0.3.1). A session on the development computer states there that **nothing in
its report is evidence about the radio** (`SHACK_FACTS.md`, HM-DEC-093).

The load-bearing split is between what a session settled and what it is handing
back. Section 1 is the first; section 4 is the second. **An unlabelled mixture
of them puts the triage back on Tim**, which is the cost this exists to remove.

### 12.3 Work units are written wide, in ordered phases — Tim's side

Five or six phases, each independently committable, ordered so each is
buildable when reached. **Every work order ends by requiring the report in
`OUTPUT.md`** per §12.2 — a plan that does not say so gets a report Tim has to
photograph. The plan **names the phase to drop** if the session
runs out of room, and the session **says it dropped one** rather than
half-building it. Every plan ends with what not to do next — "if you finish
every phase, stop and report; do not start the next work unit" — because a
session finishing early otherwise wanders into unscoped work. A phase that
cannot be built without a ruling says so in the plan, so the session raises it
first instead of discovering it at the phase boundary.

### 12.4 Marked assumptions

Where a value cannot be confirmed it goes in a data file under `/data` carrying
`source: guess` or `source: extrapolated` and a named `confirm` owner — never
omitted, never asserted. An unmarked wrong value is indistinguishable from a
right one; **a marked one is a question with an owner.** This is §0.0 applied
to the repository instead of the screen, and it is what makes proceeding
without ratification affordable rather than reckless.

### 12.5 A fixture built from the same misunderstanding as the code proves nothing

Two faults in this repository survived months of green tests that way: the
scope parser and the fixtures that certified it, and the CW noiseless fixtures
whose digital silence between elements no receiver ever produces
(HM-OPEN-018). **When a test passes and the instrument disagrees, suspect the
fixture.** Rebuilt fixtures land under new names, the old failures are
adjudicated one at a time with a recorded reason each, and a reference
implementation must score well on a fixture before that fixture is allowed to
judge Hamlet. A fixture the reference cannot decode is a bad fixture, not a
Hamlet failure.

### 12.6 Do not repair unrelated things on the way past

Name them in `OPEN_ISSUES.md` and leave them. A session that fixes what it
passed is a session whose diff nobody can review.

---

## 13. Reporting status to the panel — `ANNUNCIATOR.md`

Tim runs several projects at once, in separate sessions and separate windows. A
panel reads two small files from each repository and shows every project on one
screen, so he can see which window a clipboard belongs in before he pastes.

**The panel only knows what a session last wrote.** A project whose sessions never
write reads as dead while it is working — that has already happened elsewhere, an
hour of green tests behind a panel showing blocked, because nothing in that tree
told the session to write.

The full rules are in `ANNUNCIATOR.md` at the repository root. **The parts a
session must not have to go and look up are here**, because this file is read
automatically and a companion file is read only if something points at it.

### 13.1 Two files at the repository root

`PROJECT_CARD.md` — standing facts, five lines, **changed only by ruling**:
`PROJECT`, `ONE_LINE`, `REPO_PATH`, `REMOTE`, `TRUNK`.

`PROJECT_STATUS.md` — volatile state. **`tools\standard\status.ps1` writes it and nobody types it** (process change
PC-001, `STANDARD_RULES.md` §3). The fields below are what they mean; the script fills `UPDATED` and `MACHINE` itself
and keeps the lines it does not own:

| Field | Values |
|---|---|
| `STATE` | `PREPARING_PROMPT` · `ANSWERING_QUESTIONS` · `EXECUTING` · `COMPLETED` · `BLOCKED` — **one of those five words and nothing else** |
| `PHASE` | `n of m`, the phase reached and the total the prompt gave; `—` when no work order is running |
| `BALL` | `code` · `web` · `tim` · `unassigned` — who must act next. **`unassigned` means nobody has taken it** and is not a polite way of saying it is Tim's |
| `NEXT_PASTE` | `none`, or **what → where**: `OUTPUT.md -> Claude Web`. Name the destination even when it looks obvious; telling identical windows apart is the whole point |
| `UPDATED` | ISO 8601 **with a UTC offset, read from the clock**, never typed. A typed one has already claimed to be five minutes in the future |
| `NOTE` | One line, a caption rather than a record. Anything that must survive the session goes in the decision log and the report as usual |

**Both files are read as the leading run of `KEY: value` lines, stopping at the
first blank line, `---` or `#`.** So every value is one line and no value begins a
line with `#`. Prose goes below a `---`; nothing reads it.

**Never report branch, commit or working-tree state.** The panel reads those from
`.git` itself. A measured fact stays true when a session goes quiet and a typed one
does not.

### 13.2 When a session writes — supersedes HM-DEC-131 on the triggers

**With the script, at every trigger below.** It commits the file alone and pushes it; `-End` puts the report and the
last status in the one `report: unit <n> <outcome>` commit. By hand only where the script itself fails, and the report
says so.

    tools\standard\status.ps1 -Write -State EXECUTING -Unit "<n> - <title>" -Task "<n of m>" -Note "<what is moving>"
    tools\standard\status.ps1 -End <complete|blocked|failed|stopped> -Unit <n> -Report output.md -Note "<one line>"

- when it starts work
- at each phase boundary
- when it stops for a ruling
- when it finishes
- **every ten minutes while `STATE: EXECUTING`**

**The ten-minute rule is the one that matters, and it is why HM-DEC-131's "at each
state transition and at no other time" no longer holds.** Phases here run an hour —
a fixture rebuild, a corpus re-measurement — and **a long phase and a dead session
look identical** without it. On that write, `NOTE` says what is happening *inside*
the phase — `Phase 3 — rebuilding the AR/IR fixtures, 4 of 11 rebuilt` — so there
is something moving to look at.

Outside those triggers, do not rewrite the file to say the same thing again: a
rewrite with an unchanged state is a heartbeat, and a heartbeat makes staleness
meaningless.

### 13.3 What is never written

- **No invented state or `BALL`.** If neither fits, it goes in `NOTE` or it is a
  decision ask.
- **No count or timestamp that was not measured.** `none`, `—` and `not run` are
  real answers; a plausible number is not (§12.4).
- **The card is not edited during a work order.** It holds standing facts; if one
  is wrong that is a ruling, not an edit.

### 13.3.1 Where this instruction lives, and who is bound by it — HM-DEC-137

**The status-write instruction is carried twice: here, and in every Claude Code
work order. A session writes the status whether or not the order it was handed
says so.**

Neither channel has held alone, and both have now failed in the field. A rule only
in this file is read once at the start and forgotten across a phase that runs an
hour, **which is precisely the phase the ten-minute write exists for**: three
consecutive sessions did not apply §13.2, and one of them said so in its own report
— §13 was read, and not applied. A rule only in the prompt is lost whenever a
prompt is written in a hurry, and every order delivered to this project had been
missing the closing line `ANNUNCIATOR.md` already required of it.

- **An order that does not carry the status instruction, or does not state its
  phase count, is defective and is redone** (§9.6). That is HM-DEC-099's shape: a
  prompt without its gate is defective too, because the failure it prevents is one
  the session cannot detect from inside.
- **A defective order does not excuse the session.** It writes the status on
  §13.2's triggers with §13.2's script regardless, reports the missing line in section one, and gets
  on with the work.
- Nothing here changes what is written. HM-DEC-132's five triggers and six fields
  stand exactly as §13.1 and §13.2 have them.

### 13.4 What this software can do to the physical world

**HAZARD: Hamlet keys an Icom IC-7300 HF transmitter via CI-V, on the air, into
the operator's own antenna (HM-DEC-156) — one transmission per operator click,
never on a timer and never on a decode — and it commands the operator's VFO under
§0.2.1.**

That line rules nothing. §0.2 and §0.2.1 rule it, and it is restated here because
the annunciator's card is five lines with no room for it, and a session that
learned where the repository is without learning that it can put a hundred watts on
somebody else's frequency has learned the wrong half.

**RATINGS: the cited machine limits are §4's and are not copied here** — command
`17` takes 30 characters, CW pitch runs 300–900 Hz in 5 Hz steps, the radio answers
at `94h`, the IF filter indexes 50 Hz to 3.6 kHz. Every one is page-cited to Full
Manual `A7292-4EX-6` and a second copy would be a second thing to drift (§0).

**The transmitter's power output is the one rating this file does not carry, and it
is not filled in here** (HM-OPEN-038). §4's header says "HF/50 MHz transceiver" and
names no wattage, and no page in that table cites one — partly because HM-DEC-074
and HM-DEC-082 rule that Hamlet reports power as a percentage of the radio's own
range and never as a wattage, so nothing in the application ever needed the figure.
A hazard line is a poor place to introduce this project's first uncited number
(§4, §12.4).
