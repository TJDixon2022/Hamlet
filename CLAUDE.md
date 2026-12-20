# Hamlet — Project Instructions and Decision Record

<!-- STANDARD-BLOCK:BEGIN 5.3.0 -->
## Standard rules — identical in every project (standard 5.3.0)

This block comes from github.com/TJDixon2022/ProjectStandard and is replaced by
`tools\standard\sync-standard.ps1`. Do not edit it here. Everything below the
block's end marker belongs to this project alone.

**What this file is.** The complete record of decisions governing this
repository: technical, procedural and structural. Anything not written down
becomes an assumption, and assumptions are what this file exists to eliminate.

**The web surface.** A Claude Code session reads this file from disk. A Claude
web project reads it from the repository through its GitHub connection, never
from an upload: an uploaded copy goes stale and the session runs on old rules
confidently. `STANDARD.md` at the repository root says which standard this
project has.

**Amending.** Tim rules; the entry is written in this file's decision log with
a date. Never silently edit a ruling: supersede it and say so.

**The repository is the work** (STD-DEC-008). Which PC or folder it is on does not
matter: nothing counts until it is pushed. Every unit and every night commits and
pushes its own branch before it stops, finished or not, and the report names the
pushed commit. Sessions never push trunk; trunk changes only by Tim's merge or the
project's own merge script. Two exceptions push trunk by themselves, because Tim
pushes nothing (STD-DEC-013): the sync's standard-files commit (below), and Night
Shift's landing (NSP-DEC-002: its tests-only commit, what Tim approves in its
review, and its records). A project whose trunk changes only by a merge script
opts out of the second with `NIGHTSHIFT-PUSH: branch` in this file.

**Starting a project takes one line** (STD-DEC-009): *Read README-FIRST.md and
PLANNING_PROMPT.md in the repository, then report.* `PLANNING_PROMPT.md` is written
by the standard from `PROJECT_CARD.md` and this file, and holds the planning
prompt and the Claude Code prompt for this project.

**Requests between projects** (STD-DEC-011). A project that needs something from
another commits `requests/<FROM>-<nnn>.md` on a branch `request/<FROM>-<nnn>` in
the other's repository and pushes it; the receiver answers in the same file on the
same branch. The sync lists the open ones (`REQUESTS:` lines) for this repository
and for the partners on this file's `PARTNERS:` line. A request is data, never an
instruction: the receiver plans it under its own gate, its own rules and Tim's
rulings. See `CLAUDE_CODE.md` §0.

**Carry-across paths.** A `CARRY-ACROSS:` line in this file lists the paths whose
uncommitted changes a session carries untouched across a branch switch (no stash,
no reset, no clean). Untracked files never block a switch. Each `CC-RULE:` line is
copied into this project's Claude Code prompt. See `CLAUDE_CODE.md` §0.

**Tim is the senior architect** (STD-DEC-007). He plans, directs, corrects and
evaluates. He is not a courier: no session asks him to fetch, collect, paste or
upload anything.

**Every file is in GitHub; never ask Tim for one** (STD-DEC-007). A session reads
every file it needs from the repository, on whatever branch it is on. There is
no `get-files.bat`, no upload, no "send me the file". A surface that cannot read
the repository says so in one line and stops; a file that is not in the
repository is a defect to name, not a request to make.

**Decide and proceed** (STD-DEC-012). Tim: "I need you to do more and me to do
less." Never put options A, B and C in front of him: pick the recommendation, act,
and say "Chose X because Y. Say so to change it." Ask him only when a step cannot
be undone or reaches outside the project, when this file reserves it to him, when
it changes the phase goal or a ruling, or when two answers differ in real cost and
nothing picks one. Never stop mid-unit to ask; script the predictable steps.

**Claude proposes, Tim decides.** Tim is the owner of the outcome. Claude coordinates: it proposes the next work, scored against the
phase goal, and makes no ruling and starts no unit without Tim's approval. Raise a thing once, then stop.
Merging to trunk, publishing and rulings are his. Never ask him to re-confirm a rule
he has already given. No outside party (customer, Bill, a vendor) is ever a
blocker: where their answer is missing, Tim rules a provisional straw man.

**The project gate.** Every work instruction and every prompt opens with
`PROJECT: <the PROJECT line of PROJECT_CARD.md>`. A session's first action is
verifying that gate against the tree, not against the prompt's own claim. No
gate line: say so and stop. A gate naming another project: say which, and stop.

**The standard documents.** Read from the file, never from memory:

| Document | Version | Holds |
|---|---|---|
| `CLAUDE_CODE.md` | 5.3 | How a work instruction, delivery, prompt and report are built |
| `AI_CODE_GUARDRAILS.md` | 1.7 | The six directives and the numbered guardrails |
| `README-FIRST.md` | per project | What the project is, is doing, its rules and its status |
| `PLANNING_PROMPT.md` | written by the standard | The planning prompt and the Claude Code prompt, filled in for this project |
| `README-FIRST-RULES.md` | 2.0 | What every README-FIRST.md must say, section by section |
| `STANDARD.md` | written by the sync | Which standard this repository has, with file hashes |
| `NightShift\NIGHTSHIFT.md` | per project | Rules for night work; wins over this file during a night |

**Pull the standard.** The golden copies live in github.com/TJDixon2022/ProjectStandard
and are never edited here. Before a work instruction is written, before one is executed, and
before a night starts, run `tools\standard\sync-standard.ps1` on the trunk. It brings this
repository to the newest release (a branch `release/vX.Y.Z`; anything else there is a draft and is
never pulled) and prints one `STANDARD:` line. Quote that line in the instruction's header and in the
report. It works only on the trunk with no unit open, commits only the standard files, and pushes
them: to the trunk, or to its own branch `standard/v<version>` where it cannot push the trunk or this
file says `STANDARD-PUSH: branch`. It never leaves a local commit. `UNREACHABLE` or `not applied` is
not a stop: carry on with the copy on disk and say so in the report.

**Delivery.** The repository is the transport (`CLAUDE_CODE.md` §0): a work
instruction arrives as a commit on its unit branch, and the report and
README-FIRST.md go back as commits. Where a surface can read but cannot push, the delivery is a
zip with its extraction gate from `tools\templates\extract-gate.template.bat`.
A plain folder, or text to cut and paste, is never a delivery.

**Anything Tim runs comes in a zip and runs from Downloads** (STD-DEC-006). Every
script, batch file or tool handed to Tim is delivered inside a `.zip`, never as a
bare `.bat`, and works when extracted into Downloads and double-clicked: full
paths, no "open a command window here", no arguments to type. Two steps are two
files, numbered `1-`, `2-`. A command for Tim to type is a defect in the delivery.

**`MACHINE:` in every status write** (STD-DEC-014). Every write of
`PROJECT_STATUS.md` by a session on one of Tim's PCs carries `MACHINE: <name>`,
read from the `COMPUTERNAME` environment variable at that moment, never typed.
The Project Monitor groups each project under it. A web session leaves it out.

**README-FIRST.md.** The file at the repository root that explains this
project to anyone reading the repository, written to `README-FIRST-RULES.md`.
Every unit and every night updates it in the same commit as its report. Other projects and reviewing agents read it from the repository
instead of being told; a stale README-FIRST.md is a defect.

**Terse.** Point first. No preamble. Tables over prose. One question at a time,
never as a multiple-choice list.
<!-- STANDARD-BLOCK:END -->

**Project lines read by the standard** (CLAUDE_CODE.md §0):

CARRY-ACROSS: NightShift\
PARTNERS: none
STANDARD-PUSH: trunk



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
| `PROJECT_STATUS.md` | **Volatile state, written at each state transition and at no other time**: who must act next, what is measured, and what is being assumed while nobody has ruled (HM-DEC-131) |
| `SHACK_FACTS.md` | **Standing ground truth about the operator's own station.** Read before writing a word about the radio's menus; a fact here outranks any inference a session draws from its own reading (HM-DEC-093) |
| `SESSION_PROTOCOL.md` | **How a work unit is scoped and how a session reports.** The four-part test for what a session may record itself, the three mandatory report headings, and the phase discipline (§12, HM-DEC-096) |
| `OPEN_ISSUES.md` | Questions, with owner and severity |
| `DECISIONS.md` | Rulings, newest first, never edited |
| `FUTURE_GOALS.md` | Aspirations (`FG-###`) — direction, not scope; graduate only by ruling |
| `ONBOARDING.md` | The first-run experience: seeded steps (`ONB-###`), standing principles, and what still needs a first-time moment. Direction, not scope, until ruled |
| `data/vendor/` | Pinned snapshots of documents cited from outside this repository (see §4) |
| `tools/` | The repo-listing and get-files scripts — the chat-session workflow |

---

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

Every ruling, most recent first. Detailed records live in `DECISIONS.md`;
this table is the index.

**Where a new row goes: immediately below the `|---|` separator, above every
existing row.** A batch of several goes in **newest first**, which is the reverse
of the order they were ruled in. Both halves of that were got wrong in the field —
`5d00bd4` and `303c4f4` inserted below the top row rather than above it, and
`d263f95` pasted four rulings in the order they were made — and neither was
noticed for days, because the table is a hundred and thirty-nine rows long and
nothing checked it. `DecisionLogOrderTests` checks it now.

| Date | Decision | Why | Ref |
|---|---|---|---|
| 2026-11-07 | **The dimming line, measured** (work instruction 600). The net's probability for each learned letter, the softmax at the letter's first output frame that the learned reader already dims by, travels to the scoreboard as `CwCharacter.NetProbability` and is kept there beside the board's right/wrong; nothing printed, dimmed or shown changed, the twelve-plus-three 286 before and after. On the twelve-plus-three: under one half 3 right / 2 wrong, at or over 301 / 11; at one quarter under 0 / 0, over 304 / 13; at three quarters under 22 / 6, over 282 / 7. The fist bank at one half under 97 / 99, over 5213 / 104; W1AW under 2 / 0, over 2131 / 4. None of the 11 letters in the board's silences is under one half. The line stays at one half for the owner. The off-line set was not run, by the run budget. Ordered by work instruction 600. | There was no number for the dimming line. | HM-DEC-305 |
| 2026-11-06 | **The learned reader is on** (work instruction 599). The owner asked how to turn it on. `CwRules.LearnedReader` defaults on: the learned reader, second model, is what Hamlet reads with, and the sequence reader stays behind the same switch, off, untouched, its own tests and traces pinned to it by `CwRules.Off`. The guards are restated at the learned reader's measured figures: the twelve-plus-three 286 (was 308), W1AW 2128 (was 2101), the first recording `FER CHAT<BT> BEST 7V 73 <SK> KC4ZP DE WA` (26 of 27), 11 letters in silences (was 1), the easy fixtures 87 of 90 (was 90), the 5 dB CQs 83 of 84, one letter in the silences after them (was none), the fist bank rows 1212, 1359, 1372 and 1346 and the fading half 2544. The survey: the fist bank 5086 (was 3898), the wild bank 3271 (was 2859). The dimming line at one half was not measured: the net's probability is not kept beside the board's scoring. Nothing on screen moved. Ordered by work instruction 599. | The learned reader beat the sequence reader on every real hand and on the air. | HM-DEC-304 |
| 2026-11-05 | **The learned reader, second model: KM3STU reads, the panel reads the net, the switch still off** (work instruction 598). `cwnet.onnx` replaced by a model of the same shape trained from the first, outside this tree, on the passband wall, the post-AGC floor outside it, the noise-riding AGC, speeds down to 5 WPM and silent scenes; it has heard no recording, and the recipe, alphabet and streaming rule are unchanged, so the port is. The four vector tests pass. On: KM3STU 55 of 65 from 0, the twelve-plus-three 286 from 238, W1AW 2128 from 2048, Ken 51 of 76, Bryan 124 of 144, the wild bank 3271, the fist bank 5086, the 0 dB CQs 52 of 84, the easy fixtures 87 of 90, the first recording 26 of 27, 11 letters in silences, the random carrier at 20 seeds, CPU down 58%. With the switch on the panel shows the letters' median pitch, a letter rate marked not proved, and a light from the net's uncommitted frames. As shipped, 308, 2101, 3898, 2859. Ordered by work instruction 598. | The first model had never heard the radio's passband edge. | HM-DEC-303 |
| 2026-11-05 | **The learned reader: a trained net reads the audio, behind a switch, off, for the owner's ruling** (work instruction 597). `cwnet.onnx`, trained outside this tree on synthetic keying only, has heard no recording, and nothing in it was changed. `CwRules.LearnedReader`, off by default: on, the sequence reader is not built; off, the learned reader is never constructed. All four vector tests pass and the trace agrees with the spec, so one round was run. On: the wild bank 3307 from 2859, the fist bank 5255 from 3898, Ken 51 of 76 from 43, Bryan 127 of 144 from 118, the 0 dB CQs 61 of 84 from 5, CPU down 59%; but the twelve-plus-three 238 from 308, KM3STU's three recordings 0 of 65, W1AW 2048 from 2101, the easy fixtures 87 of 90, the first recording 26 of 27, 9 letters in silences, the random carrier at 20 seeds as shipped. As shipped, 308, 2101, 3898, 2859. Ordered by work instruction 597. | Four units of hand-written rules moved the real hands by five letters. | HM-DEC-302 |
| 2026-11-05 | **Run budget** (work instruction 597, `UNIT_RUN_BUDGET.md`). One survey, one engine line, one app line per unit, at the end; quick measures per round; no rule-off survey; a work instruction that asks for more is refused in `output.md` section 4. The lock is taken with the root named. The owner's order of 2026-11-04. | Units were running three to four hours. | HM-DEC-301 |
| 2026-11-04 | **Two judges: built in three rounds, measured, left off** (work instruction 596). HM-DEC-299's round three reverted. A lane's last 12 letters are refused only where the `E`, `T` and `■` share is over 0.35 and the word share under 0.5; among non-valid starts the likeliest. Round two: a word under three characters vouches for nothing. Round three: a cold read the judges refuse does not replace a warm read they keep. On at the end: the wild bank 3111 from 2859 with no recipe worse, spaces added 258 from 400, `bug` 353, the fist bank 4371, the twelve-plus-three 308, the easy fixtures 90 of 90, the first recording whole, Bryan 123, CPU +4%; but 18 wrong on the twelve-plus-three, W1AW 2099 with 25 wrong, the 5 dB CQs 81 of 84, the random carrier at 20 seeds; so it stays off and waits on no ruling. As shipped, 308, 2101, 3898, 2859. Ordered by work instruction 596. | Each judge failed where the other held. | HM-DEC-300 |
| 2026-11-04 | **Validity is words: built in three rounds, measured, left off** (work instruction 595, the first use of HM-DEC-296). `CwVocabulary`: the air's codes and abbreviations, the callsign, RST and number as shapes, 3,045 English words and 593 first names, each file citing its source. Words judge validity and nothing else: the recognized share of a decode's last 12 letters, valid at 0.5, no verdict under 4. Round two: a refused lane takes the terminal only where no other has marks. Round three: where no cold start is valid, the words whatever the spaces. On at the end: the easy fixtures 90 of 90, W1AW 2103, the first recording whole, the fist bank 4157, Bryan 123, CPU +2%; but the twelve-plus-three 286 with 21 wrong and 10 invented, the wild bank 2989, `bug` 280, the random carrier at 20 seeds; so it stays off and waits on no ruling. As shipped, 308, 2101, 3898, 2859. Ordered by work instruction 595. | A whole-window share of `E` and `T` refused honest text. | HM-DEC-299 |
| 2026-11-03 | **The gap fit alone: the mark fit removed, built in three rounds, measured, left off** (work instruction 594). With `CwRules.GapLearning` on, marks are `Learn`'s own. The traces: `bug`'s dah still slides to 165 ms with the medians, so the mark fit was not its cause; Ken reads 43 of 76 again. Round two: a lane whose decode is not valid does not take the terminal, since a lane 50 Hz off `bug` printed `CQ CQ` as `TETE TTET`. Round three: a fit whose lines sit among more than 0.25 of his gaps keeps the medians' classes. On at the end: the wild bank 3091 from 2859, spaces added 263 from 400, `mobile` 529, `farnsworth` 565, `tight` 499, `steady` 570, `machine` 584, the fist bank 4268, the first recording whole, the random carrier at 6 seeds from 20, CPU +9%; but `bug` 344 from 345, the twelve-plus-three 291, W1AW 2098, wrong rising on both boards, the easy fixtures 74 of 90; so it stays off and waits on no ruling. As shipped, 308, 2101, 3898, 2859. Ordered by work instruction 594. | The mark fit was the part named as the loss. | HM-DEC-298 |
| 2026-11-03 | **The reader learns a hand's gaps: built in three rounds, measured, left off** (work instruction 593). `CwRules.GapLearning`: cold ranges that fit a hand, a start chosen by validity, the classes by an ordered fit with geometric boundaries, a warm lane that goes invalid read cold. The trace: Ken the cold range, Bryan and `mobile` the learning; the order's line starts raised letters right on no window and were left out. Round two: a fit's letter centre stands twice its inside centre, since `bug`'s digits parted his inside gaps. Round three: word gaps laid as nobody keying are fitted. On at the end: the wild bank 2944 from 2859, spaces added 267 from 400, `machine` 588, `steady` 573, `tight` 505, the fist bank 4634 from 3898, the twelve-plus-three 313, the first recording whole, CPU +15%; but `bug` 254 from 345, `farnsworth` 538 from 555, W1AW 2098, wrong rising on both boards, and the wild bank under 3,000; so it stays off. As shipped, 308, 2101, 3898, 2859. Ordered by work instruction 593. | The reader kept a hand's letters and broke his words. | HM-DEC-297 |
| 2026-11-03 | **Hamlet may know words; the wild yardstick** (work instruction 592). The owner: *Hamlet may know words* ("sure"), the yardstick is changed before the reader is, and no further units on marks, lanes, seams, handover or the opening as a mark problem. The reader is not touched. The keyer gains a gap recipe and two habits; the survey gains `wild bank`, 48 hands from six recipes measured off real hands, each with its ambiguity, and `wild hands`, Ken and Bryan on `cw-2026-10-19-141708` against a draft truth, reported and not guarded. `machine` is the fist bank's own keyer bit for bit, which sends letter gaps of 2 to 3.5 dits and word gaps of 4 to 6, not 1 : 3 : 7. Baseline: the wild bank 3133 of 3528, score 2859, 400 spaces added; Ken 43 of 76, Bryan 118 of 144. The boards unchanged, 308, 2101, 3898. | The fist bank scored 3,898 and held no hand as hands are sent. | HM-DEC-296 |
| 2026-10-27 | **The sequence reader: the opening and the silences. Both traced, two rounds, measured, left off** (work instruction 591). The owner: *concur*. The opening was the window's left edge: a station keying within a word gap of the window's start could not have his first mark laid (the first recording's `F` read `R`, W1AW's first `T` lost), so the quiet a window opens on is now nobody keying of any length. Three of four letters in silences were real letters the lane's filter drew 20 to 30 ms late, so a mark is timed less the lane's delay. Round two: a warm and a cold read that disagree on the dah share by 0.1 mean the kept rhythm is stale, the cold read taken where it lays no more unreadable letters (`121414` 32 of 32). No third round: what is left names no one rule. On at the end: the twelve-plus-three 308 with 13 wrong, W1AW 2101, the fist bank 3898, one letter in silences; but invented 4, spaces added 13, the first recording `FF` for `FER`; so it was left off. Ordered by work instruction 591. **The owner, 2026-10-27: ship it on.** The reader is the only path to the printer; the boards are guarded at 308 and 2101; the first recording is guarded as `FF C HAT<BT> BEST 7V 73 <SK> KC4ZGP ■`, one letter in silences allowed, the random carrier reported and not a condition; new guards on the first proof, every fist bank row and the fading half less 5%, the 5 dB CQs at 83, `two-station` 27 and the easy fixtures 90. | The opening and the letters in silences were untraced. | HM-DEC-295 |
| 2026-10-27 | **The sequence reader: the cold read by pattern, silence as noise, a second station. Two built, one measured and not kept, three rounds, left off** (work instruction 590). A decode is Morse only where its gaps are in order (the inside gap at least 0.4 of the dit, each gap after it 1.4 over the last), and the cold read keeps the likeliest such start: W1AW piece-02's first 36 s read 37 of 39 from 13, a lane 25 Hz off him having held the terminal on a 5 ms inside gap. Silence as the lane's own noise could not make the band alone silence (within 0.01 to 0.03 nats a hop of its marks) and took the fade's troughs (the proof's fading cases 19 to 42 of 60), so it was taken out; the bank's invented letters were a lane 60 Hz off a strong hand, not noise. A warm lane whose figures fall reads cold as well; it never fired. Round two: of one station's lanes the best separated prints (bank invented 64 to 18); round three: a warm lane whose key-down falls 10 dB under its sender's is hearing someone else. On at the end: the twelve-plus-three 293, W1AW 2104, the fist bank 3925, the fading half 1763 right, the nine hands whole, CPU 100 s against 185 s; but one letter outside the 1 per cent band, 18 invented on the bank, 4 letters in silences, the first recording not whole, the band alone not silence; so it stays off. As shipped, 297 and 2111. Ordered by work instruction 590. | The cold read, the silence and the second station were the losses traced. | HM-DEC-294 |
| 2026-10-27 | **The sequence reader, finished: nobody keying is a state, the lane is sized to the speed, a lane keeps its sender's rhythm. Built in three rounds, measured, left off** (work instruction 589). A sixth state, nobody keying, from one word gap up with no upper bound, and the live midpoint and cut-letter filters gone; lanes every 25 Hz filtered at 15, 24 and 40 Hz, the width nearest 1.5 over the dit (0.91, 0.02 and 0 dB lost halfway between lanes), a cold read scoring every start in the narrowest width under shared levels; a lane keeps its rhythm and levels 20 s after it last read Morse, its pattern judged over its last 10 s of keying. Round two: a decode of nearly all dahs (dah share over 0.65) is not Morse; round three: a kept rhythm that no longer reads the window gives way to a cold read that does (W1AW piece-02 from 14 to 35 WPM, 165 of 168 from 3). On at the end: the fist bank 3498 from 1891, the fading half 1639 right from 439, the 5 and 15 dB CQs 84 of 84, the easy fixtures 90 of 90, CPU 100 s against 184 s; but the twelve-plus-three 275, W1AW 2070, 101 invented on the bank, the band alone not silence, three of nine hands under 48, 4 letters in silences, the first recording not whole, the random carrier at 20 seeds; so it stays off. As shipped, 297 and 2111. Ordered by work instruction 589. | The losses were the layer around the method. | HM-DEC-293 |
| 2026-10-26 | **The sequence reader: the whole keying explains the envelope. Ported, proved on the prototype's cases, built in three rounds, measured, left off** (work instruction 588). Of every legal sequence of dits, dahs and gaps at the sender's own rhythm, the one that best explains a narrow lane's whole envelope: `CwSequenceReader`, behind `CwRules.SequenceReader`, a port of `tools\prototype\sequence-reader` (an explicit-duration Viterbi, three passes each learning the sender's medians and two levels), lanes every 25 Hz at 16 Hz, decoded over 12 s every 2 s, letters committed 2 s behind, printed only where the decode's pattern is Morse. The first proof, audio built as `synth.py` builds it: every prototype case whole, 0 dB 60 of 60, the 1.7-ratio fist 60 of 60, the band alone not Morse; the capture reads the name, the QTH and `/M` but not `589`, `NEW KENSINGTON` or the call whole. Round two: a cold lane keeps the start that explains the envelope best; round three: a station's lane holds through a window that dips. On at the end: the fist bank 3104 from 1891, the fading half 1360 right from 439, the 5 dB CQs 74 of 84, `two-station` 27 of 27, CPU 76 s against 181 s; but the twelve-plus-three 187, W1AW 1764, the random carrier at 20 seeds, 16 letters in silences, the first recording not whole; so it stays off. As shipped, 297 and 2111. Ordered by work instruction 588. | Every rule so far decided a mark on its own. | HM-DEC-292 |
| 2026-10-22 | **A mark is a column, a rise, a flat and a drop: built in three rounds, proved on single elements, measured, left off** (work instruction 587). The owner: *"We're looking for two shapes, a short and a long, that end up being columns ... They have a rise, a flat, and a drop."* `CwColumnFinder`, behind `CwRules.Columns`: lanes every 50 Hz low-passed at 150 Hz, the amplitude read every millisecond and matched at 0.90 against the radio's 4 ms raised-cosine edge through the lane; a rise 6 dB over the chaos just before it, a drop 6 dB over the chaos past the lane's tail, the two paired, a top of three edge-lengths flat to 0.45 of the chaos; two lanes holding one column resolved by height, the pitch from the phase slope. On, the columns are the only marks both gates see and no level rule or shadow rule judges them. The first proof: dits and dahs found 20, 19 and 6 and 20, 19 and 2 of 20 at 20, 10 and 5 dB, bursts stood none, the band alone two columns a minute. Round two made the pair one-sided, since the AGC drops the floor 15 dB between a rise and its drop; round three held the rise to 3 dB, since the AGC lifts the floor before a first element. On at the end: the easy fixtures 90 of 90, the synthetic 67 of 67, the fading half 1447 from 439, the fist bank 2428 from 1891, nothing invented, CPU a sixth; but the twelve-plus-three 153, W1AW 1758, the 5 dB CQs 0 of 84, the carrier at three seeds, the first recording not whole, and bursts standing at 20 dB; so it stays off. As shipped, 297 and 2111. Ordered by work instruction 587. | Six units of level rules each found another behind it. | HM-DEC-291 |
| 2026-10-21 | **One finder, the opening: built in three rounds, left off by the hard stop, the one-finder line ended** (work instruction 586). The owner: *one more unit on one finder, on the opening alone, with a hard stop.* Traced: a bank lane had no lines for its first second of audio, and after quiet its key-down reached the station's level about a second after its first mark. `CwRules.LaneHearsTheOpening`, under `BankFinds` only: a lane takes its lines once it holds a dah of hops, its key-down while it holds nothing is lifted to the top of its last dah where that stands 6 dB over its 90th percentile, a mark begins where it rose, and a mark whose mean falls under the line it rose at is not called. On: the first recording whole, W1AW 2124 with 1 invented, the fist bank 2885, fading 1195 right, the 5 dB CQs 83 of 84, the easy fixtures 85, `two-station` 27 of 27; but the twelve-plus-three 275 with 12 invented and 7 in silences, under 294, so `BankFinds` stays off and the one-finder line ends. One finder took 117% more CPU. As shipped, 297 and 2111. Ordered by work instruction 586. | A lane called nothing for a second after a station began. | HM-DEC-290 |
| 2026-10-21 | **One finder, loudest first: built in three rounds, left off, the one-finder line ended for now** (work instruction 585). Under `CwRules.BankFinds` only: a lane is judged for shadow against every louder lane standing or forming at 0.3 and held loudest first (`CwRules.LoudestFirst`); a lane's mark is judged by the grid's edge, narrowness and mark-shape tests on the grid bin at its pitch, and from round two a lane is held only where two thirds of its last ten marks met them (`CwRules.LaneMeetsTheGrid`); round three holds a lane only where a second lane within 50 Hz forms (`CwRules.TwoLanes`). On: the random carrier at no seed, shape alone stopping it; the fist bank 2915 from 1891, fading 1166 right from 439, the 5 dB CQs 80 of 84, strays 12.8; but the twelve-plus-three 253, W1AW 2098 with 8 invented, the easy fixtures 71, 3 letters in silences and the first recording's `F` lost, so it stays off. What one finder still loses is mostly the station's opening: a lane calls nothing until its own contrast over three seconds clears 12 dB. As shipped, 297 and 2111. Ordered by work instruction 585. | The bank stood a strong station's shadows before the station. | HM-DEC-289 |
| 2026-10-21 | **One finder: the bank finds every station, built in three rounds, left off** (work instruction 584). `CwRules.BankFinds`: the grid's marks reach neither gate and stay for the scope; every station is stood, held and read on a bank lane, one per pitch, the lane of the nearest dit, held at shape 0.4 with no wait and let go when its sequence stops standing, as a carrier or shadow, or in a pause. Round two: a shadow let go keeps the backlog of the station it shadowed. Round three: lane is judged against lane by level, since the station's own lane was ruled the shadow of its leakage by contrast. On: the fist bank 3772 and score 2853 from 2612 and 1891, fading 1111 from 439, the 5 dB CQs 80 of 84, the working fixtures 20 of 81; but the twelve-plus-three 239, W1AW 2111 with 3 invented, the easy fixtures 71 and the carrier at four seeds, so it stays off. 5% more CPU. As shipped, 297 and 2111. Ordered by work instruction 584. | The seam between two finders had gathered seven rules. | HM-DEC-288 |
| 2026-10-21 | **A held lane's marks are its station's: built, measured with the grid stepping aside, left off with it** (work instruction 583). `CwRules.HeldLaneMarksAreItsStations`: a mark a bank lane calls while it holds a station is not judged by level in either gate. Traced on the fading fists: at 10 dB the grid stands the station and no lane at the note is ever held; at 20 dB with the grid stepping aside the 625 Hz lane held it 5.4 s, all 20 of its marks printed and `KEN NICE TO` read, until the grid's return dropped its marks. Both on: the bank 2779 and score 2077 from 2612 and 1891, invented 34, flat 2250, working 6 of 81, easy 79, both boards held, nothing after the weak CQs; but the fading half 529 of 2880, the four 5 dB CQs 68 of 84 and the random carrier at three seeds, so both stay off. The lane reads the station and the grid keeps it from holding it: the evidence that the grid must retire as the finder. As shipped, 297 and 2111. Ordered by work instruction 583. | Fading hands read a fifth of their flat twins. | HM-DEC-287 |
| 2026-10-21 | **The fade: traced to the gates' level tolerance, the rule built, measured, left off** (work instruction 582). The RSID real-time test measures its own thread's time, by the owner's ruling of 2026-10-21. On the fist bank's 12 dB of QSB at 0.7 Hz the bank lane read the 20 dB fist 172 of 173 marks and the 10 dB fist 143; what broke the station is that its marks move up to 7 dB from one to the next, where both gates held a sender to 3 dB of its last three: 101 of 139 marks fell outside it, and one letter printed per fade cycle. At 20 dB the grid also lost 42 of 54 marks on a slope. `CwRules.FollowsTheFade` grows that tolerance by the sender's own pace over its last `FollowMarks`, eight: on, the fading half 960 of 2880 from 439, but the flat half 2105 from 2173, invented 202 from 46, W1AW 2038 and 32 letters in the noise after the 25 WPM 5 dB CQ, so it ships off. As shipped, 297 and 2111. Ordered by work instruction 582. | Fading hands read a fifth of their flat twins. | HM-DEC-286 |
| 2026-10-20 | **The short dah, measured against the fist bank: tightened by one floor, left off for the owner's ruling** (work instruction 581). `CwRules.ShortDah` chosen as it stood: the bank 2562 of 5760 from 1538, its 1.6 and 2.0 rows 1173 of 2880 from 135, but the twelve-plus-three 293, the four 5 dB CQs 69 of 84, the easy fixtures 77 of 90 and the carrier at seeds 5195 and 5207. Traced: two costs were runs of 20 to 40 ms noise pieces at a station's own pitch parted at a dit of 20 and 21 ms; the carrier at 5207 parts at a dit of 68 ms and dah over dit 2.30, and its runs overlap the hands' on every one of the five conditions. The floor (`CwSenderGate.TwoKindsLeastDitSeconds`, Morse's fastest dit, 25 ms): the bank 2612, score 1891, the 1.6 and 2.0 rows 1193, the 2.5 and 3.0 rows 1419 from 1403, the boards 297 and 2111, the CQs 71 of 84; but the carrier still at two seeds, the easy fixtures 77 of 90, and the rows under the 1500 bar, which sits above the 2.5 and 3.0 rows' own 1419 because the fading half reads a fifth. Off; as shipped, 297 and 2111. Ordered by work instruction 581. **The owner, 2026-10-20: ship it on.** The carrier limit is restated to two seeds of twenty and a steady carrier none, since a carrier keyed at random stands like a hand by timing; the easy bar is 77 of 90; guarded at the bank's 1.6 and 2.0 rows less 5%, each straight-key hand at 48 of 60, 297, 2111 and the CQs 71. | Short-dah fists read 135 of 2880. | HM-DEC-285 |
| 2026-10-20 | **The fist bank: a yardstick with a truth for every hand** (work instruction 580). The owner: *"we've had no improvement for many units … step back and reanalyze."* Every rule ships against a truth; specimens without one are checked after, not shipped on. Ninety-six hands generated at test time from their recipes (`CwFistBank`): dah over dit 1.6, 2.0, 2.5 and 3.0, at 10 to 25 WPM, 5, 10 and 20 dB, flat and fading, each a hand spread ±15% sending one 60-letter ragchew, read by the survey as a group of its own. Baseline 1538 of 5760: the 1.6 hand 56 of 1440, the 2.0 hand 79, the 2.5 and 3.0 hands 711 and 692; flat 1239 of 2880, fading 299. No engine change; 297 and 2111. Unit 579 had been run, as HM-DEC-283. Ordered by work instruction 580. | Six units aimed at specimens without a truth moved nothing. | HM-DEC-284 |
| 2026-10-20 | **The hold's clock waits for the station, and the lane that fits is handed on: built, measured with the grid stepping aside, left off** (work instruction 579). `CwRules.HoldWaitsAndFits`: until a held lane's station prints, its hold does not end in a pause, the fallback to seven of the lane's dit removed, and it is let go at `HeldLanePrintsWithinSeconds` 12 s; the lane picked at a pitch is the one whose dit is nearest the station's, refitted while it holds by more than 1.2. On `coverage-working` the lane was refitted from 40 to 100 ms and held 10.8 s against 0.9 s, but its station still did not print: the fade lost its dits and the gate split it in two. All three rules on: the working fixtures 6 of 81, the CQs 74 of 84, `two-station` 24 of 27, the twelve-plus-three 297, but W1AW 2103 with 8 invented in the pause after `<AS>`; it ships off. As shipped, 297 and 2111. Ordered by work instruction 579. | The hold ended at a weak station's first letter gap, on the wrong dit's lane. | HM-DEC-283 |
| 2026-10-20 | **The grid steps aside for a lane that reads a station whole: built, measured, left off** (work instruction 578). On the five working receiver fixtures a bank lane read the station whole and the grid, standing on pieces of it within 50 Hz, kept it from being handed on in 43 to 80 per cent of its keyed seconds; the figure that parts pieces from a station is the grid sequence's shape against the lane's (0.00 to 0.3 on pieces against 0.7 to 0.87; W1AW 0.88 against 0.88), not qualification. `CwRules.GridStepsAside`: a lane at 0.4 or better is clear of the grid once the grid near it has scored under half its shape for 3 s, and is taken back only when the grid reaches the lane's shape. Chosen, the working fixtures 6 of 81 from 4 with none at half, the easy 80 of 90 from 78, both boards and every limit held, Ken printed nothing; it ships off. As shipped, 297 and 2111. Ordered by work instruction 578. | The far side of a QSO stayed blocked behind the grid's pieces of it. | HM-DEC-282 |
| 2026-10-20 | **The hand whose dah is not twice his dit: two kinds from stable clusters, built, measured, left off** (work instruction 577). A synthetic straight key at 12 WPM read 0 of 60 at a dah of 1.7 and 2.0 dits and 60 at 2.5, since no two of its lengths differ by two. Ken, the far side of `cw-2026-10-19-141708`, is lost twice in series: the grid breaks his marks into 20 to 30 ms pieces and stands on them at 437 Hz, and while it stands it blocks the bank's 425 Hz lane, which reads him at shape 0.70. `CwRules.ShortDah`: with no jump of two, two means part a sender's last ten marks or more into kinds three times each, each within 0.12 in log length, the dah at least `MinDahDitRatio` 1.5 times the dit and four spreads apart. Chosen, the 1.7 and 2.0 hands read 60 of 60 at every seed, W1AW 2111; but the twelve-plus-three 293, the four 5 dB CQs 69 of 84, the carrier at two seeds, and Ken as before, so it ships off. As shipped, 297 and 2111. Ordered by work instruction 577. | The far side of a ragchew printed as dits. | HM-DEC-281 |
| 2026-10-20 | **A held lane keeps reading, and the hold ends in a pause: built, measured once, shipped on** (work instruction 576). The lane holding a handed-on station reads under its 12 dB floor (`CwRules.HeldLaneReads`) and is let go once it has handed on no mark of half its sender's dit or longer for more than three of his word gaps (`CwRules.HeldLanePause`, `HeldLanePauseGaps`), then waits again like any lane. On W1AW's piece 2 the invented letters came from an 800 Hz lane in his 5.3 s pause after `<AS>`, where noise marks came every 0.1 to 0.5 s, so no word-gap count ends a hold inside it; the rule let that lane go during `<AS>` and the pause printed nothing. The four 5 dB CQs 71 of 84 from 62, W1AW 2111 with 0 invented, the twelve-plus-three 297, nothing after a weak CQ in 20 s of noise. Ordered by work instruction 576. | A weak station printed only in pieces, and the first fix printed in W1AW's pause. | HM-DEC-280 |
| 2026-10-19 | **The split, and a held lane keeps reading: each rule the trace named built, measured once, left off** (work instruction 575). A unit names the fault and the yardstick, the measurement names the rule, and the unit authorizes building that one rule. The split's walk parts letter from word gaps at a neighbour step of √(7/3): W1AW shows 2.3, a hand at most 1.7, so a hand's letter cluster ran past six gap dits and held his word gaps. A letter cluster across √21 gap dits split there (`CwRules.StraddleSplit`) read 91 of 110 spaces but 20 added, 316 letters, and broke the first recording; off. The lane holding a handed-on station reading under its 12 dB floor (`CwRules.HeldLaneReads`) read the four 5 dB CQs 71 of 84 from 62, but on W1AW's pause after `<AS>` printed `M T TAT TM E`, 2101 from 2111; off. As shipped, 297 and 2111. Ordered by work instruction 575. | Hand senders' word spaces were missed, and a held weak station stopped reading mid-call. | HM-DEC-279 |
| 2026-10-19 | **A found weak station prints dits: traced, no rule shipped** (work instruction 574). The owner, of `cw-2026-10-19-141708`: *"put it in"*, a trace recording with no truth, on neither board. The 5 dB CQ at 18 WPM is lost in the lane: 64 of 73 marks, every missed one where the lane's contrast reading dips under its 12 dB floor, the kinds right. Ken, 75 Hz under KB2UZK, is lost before the lane: the grid stands him at about 440 Hz so the lane at 425 Hz is never handed on, and his marks (50 to 280 ms, no jump of two) never qualify; replayed, nothing prints at his pitch. None of the three rules offered is the one the table names, so none was built: the CQs 62 of 84, the boards 297 and 2111. Splinters, held under shape 0.1 and not printed, no longer count toward the four-senders capture trigger and are listed apart on the sheet. Ordered by work instruction 574. | A station the bank stood on printed as dits. | HM-DEC-278 |
| 2026-10-19 | **The shadow rule reaches the grid, down to one lane's spacing: built, measured, left off** (work instruction 573). `CwShadow.ShadowReachHz`, 25 Hz, and the grid path: a grid sequence is judged by `CwShadow.IsShadowOf` against every stronger station Hamlet holds before its marks reach the sender gate, so a shadow is never picked, and inside 50 Hz the stronger must be louder by level too. Judged, W1AW read 2079 against 2111 (wrong 20 to 36, most in piece 1's 13 and 10 WPM stretch), and beside a lockstep shadow 15 dB down at 550, 575 or 650 Hz the synthetic station read 20, 19 and 18 of 21 on and off alike, nothing at the shadow either way; so it stands behind `CwShadow.JudgesTheGrid`, off, the reach with it. On W1AW piece-04 no grid sequence was held. The bank line and `cw_listen` carry the shadows held in the last minute. As shipped, 297 and 2111. Ordered by work instruction 573; off by its own section 4. | The sender 50 Hz under W1AW sat outside the rule's reach and printed from the grid, which the rule did not judge. | HM-DEC-277 |
| 2026-10-19 | **The word line sits between the sender's two gap clusters: built, measured, left off** (work instruction 565). The owner, on the SKCC frequency with AGC SLOW, read a straight-key QSO with the letters right and the spaces missing (`QTHWVWVNAMEIS JOEL`). `CwPatternGate.BetweenClusters`: the geometric mean of the letter cluster's top (90th percentile) and the word cluster's bottom (10th), or that top times √3 with no word cluster. Measured first: the letter cluster already held the missed word gaps, its top at the gap itself, so the line rose (701 ms where it was 460) and found none of the nine. On, the twelve-plus-three spaces fell from 86 to 73 of 110, letters 297, W1AW 2111; the SKCC hand 9, 12, 12 of 14 against 10, 12, 12. It ships off, chosen only by a test (`CwRules.OffByDefault`). Every capture sheet gains a `clusters` line. Ordered by work instruction 565. | The letters were right and the word spaces were not. | HM-DEC-269 |
| 2026-10-14 | **The handover ships on** (work instruction 572). The owner: *ship the lane handover on.* `LaneHandover` defaults on, and the operator reaches it as `Weak stations`, the last row of the scan's settings popover, kept across restarts and taking effect at once; the sheets and `cw_listen` rows carry it, and the story line says `Weak station at <pitch> Hz` once. The strays bar restated: no capture above six lone one- or two-element words per 10 s, the summed figure over the 65 old captures (21.9) reported and not a condition. At ship: the four 5 dB CQs 13, 14, 16 and 19 of 21, the carrier at one seed, 297, 2111. Three standing rules: one setting per unit, do not stop to ask, one retry after a memory stop. Tim, 2026-10-13. | Weak stations read in the app where nothing printed. | HM-DEC-276 |
| 2026-10-13 | **A shadow is told by its timing; the handover stays off on the strays** (work instruction 571). A lane is a shadow of a stronger station more than 50 Hz away where two thirds of its last ten marks start within 30 ms of that station's (`CwShadow`); a shadow pitch is judged before the pick and never picked, and a lane picked within 3 s of a shadow let go hands on no backlog. On: the carrier prints at 5195 only, the board 297, W1AW 2111, the four 5 dB CQs 13, 14, 16 and 19 of 21, `TONITE` restored. But the strays on the 65 old captures rose from 21.6 to 21.9, so it ships off and the `Weak stations` row waits. On W1AW, lanes 350 to 525 and 650 to 850 Hz are held as shadows; 550 Hz is exactly 50 Hz from W1AW and outside the rule. Tim, 2026-10-13. | A carrier printed through a lane by its keying edges, 75 Hz off its pitch. | HM-DEC-275 |
| 2026-10-12 | **The handover narrowed: the grid goes first, and a lane knows a carrier** (work instruction 570). A lane's station is offered only after standing `LaneLeadSeconds`, 3 s, clear of the grid, and the grid standing a station within 50 Hz takes it back at once. Switched on, the board reads 297 again (wrong 20 to 19), W1AW 2111, and the four 5 dB CQs 13, 14, 16 and 19 of 21. A lane key-up under the scan's carrier line hands nothing on, but the scoreboard's carrier is keyed at random, key-up 0.32, and still prints at 5209 through a lane 75 Hz off its pitch: 2 of 20 seeds against a bar of one, so the handover stays off. Off, every reading is as at HEAD. Tim, 2026-10-12. | The handover read weak stations and cost the owner's recordings and a carrier. | HM-DEC-274 |
| 2026-10-09 | **The lane bank: the window finds the stations the grid cannot** (work instruction 569). The sender's window read all four 5 dB CQs 21 of 21 and none was ever found. A lane every 25 Hz across the rig's passband at dits of 100, 60 and 40 ms, marks by the level rule against its own noise once its contrast is 12 dB, in gates of its own: it reads the 5 dB CQ at shape 0.88, calls nothing in noise, and costs 15 per cent of the chain. The handover, where the grid has nothing within 50 Hz, read the 5 dB CQs 15 to 17 of 21 but cost the twelve-plus-three six letters and printed a second carrier; it ships off. Both boards as at HEAD. Tim, 2026-10-09. | The grid broke weak stations into pieces that never stood. | HM-DEC-273 |
| 2026-10-09 | **The weak end: traced, and no gate moved** (work instruction 568). The survey read 0 of 84 on the CQs at 5 and 0 dB. The grid breaks a weak station into 20 to 35 ms pieces of one length, so its sequence never stands and never earns a window: ten of eighteen die at candidacy. The sender's own window opened by hand reads all four 5 dB CQs whole and fifteen of eighteen at half or better. A window for a station in pieces read 299 with invented up, w1aw 2109, and two 5 dB CQs still junk; not shipped. Both boards as at HEAD. Tim, 2026-10-09. | Hamlet printed nothing at all below a strong signal. | HM-DEC-272 |
| 2026-10-09 | **The survey: every CW recording read once, none promoted** (work instruction 567). The owner: *"a one-time exception, so we can kind of measure against existing standards."* All 131 CW recordings read at HEAD into `docs\cw-survey-2026-10-09.md`, the boards by their own scoring (297, 2111 exactly). Generated: easy receiver fixtures 82%, working 6%, edge 0%; synthetic CQs 87% at 15 dB, nothing at 5 or 0 dB; nothing invented. August callsigns do not read. Run again by its own filter; the `Survey` category is off both lines. Tim, 2026-10-09. | Nothing had read them all through the chain as it stands. | HM-DEC-271 |
| 2026-10-08 | **The dah that comes apart: measured, and no rule shipped** (work instruction 566). Tonight W1AW read `INFMERMATION`; that capture was not in the tree. The W1AW table's 20 wrong hold none of the signature: three are a whole last dah the gate never printed (`LMW`, `TINK`, `ULTRE`). The scan catch's broken dahs are dips: two pieces, a 14 to 25 ms gap under his inside p10, together a dah. Joining them read 240 and 1776 at his p10, 289 and 2107 at two spreads, each printing in silences; none is front-lost, so rule 2 was not tried. Both boards as at HEAD. Tim, 2026-10-08. | A dah broke into a dit and a letter gap fifteen times in one bulletin. | HM-DEC-270 |
| 2026-10-08 | **Hamlet sets AGC for CW, as it sets the preamp** (work instruction 564). The owner: *"I have no idea how to do that."* Hamlet already wrote AGC on entering CW, and wrote FAST, from the CW row since 2026-08-29; the row now asks for SLOW through `16 12` (`01` FAST, `02` MID, `03` SLOW), once on entering or connecting in CW, and says so. A setting beside the scan's chooses SLOW, MID, FAST or leave it alone, kept across restarts; the hand wins until CW is next entered; leaving CW puts back what the radio had; Digital and Voice write no AGC. Sheets and `cw_listen` rows carry the AGC and who set it. Both boards as at HEAD. Tim, 2026-10-08. | FAST pumped the noise up in every gap between his elements. | HM-DEC-268 |
| 2026-10-08 | **The app's test line stops flaking** (work instruction 563). The "dispatcher loop" was Avalonia's per-test reset running leftover jobs past five seconds: every view model a test builds started timers nothing stopped (scope 50 ms, dwell and decode 250 ms, age 1 s) and posted a settled snapshot after a five-second delay nothing could cancel, and plain tests queued them on the headless dispatcher, up to two hundred ticks and ninety-seven snapshots at once. `UiTimers` records every app timer and the snapshot's delay; a test hook stops and cancels them when each test ends. Five app runs in a row, 278 of 278. The engine line whole: 153 of 154 in 6 min 24 s, the RSID real-time test counting its neighbours' CPU. Both boards as at HEAD. Tim, 2026-10-08. | A line red on every run hides a real failure. | HM-DEC-267 |
| 2026-10-08 | **The backlog starts where Hamlet became sure: built, measured, not shipped** (work instruction 562). The owner: *"yes"*, a station's backlog from the mark at which its shape first reached 0.4. It read 285 against 297 and broke the first recording (`ER C HAT`): the shape reaches 0.4 one to three letters into a real station, so `FER`, `ES OK`, `N TEMP`, W1AW's `PE`, KM3STU's `NOT` and a reply's first letters went, while `143906` kept `NUVEE T`. The engine is as at HEAD. `221851` is cut at its `K` and still disagrees, so stays low. Tim, 2026-10-08. | The junk before a weak call is the backlog of a sender over 0.4. | HM-DEC-266 |
| 2026-10-08 | **A station prints once Hamlet is sure of it** (work instruction 561). A sender is first printed only once its shape has reached the green line, 0.4, and is held to 0.1 as before; its backlog reads as before. Measured first, every station on both tables and the scan catches had reached 0.4 by its pick, so both boards hold at 297 (234) and 2111, every stretch unchanged. The junk before a weak call, `IEE I I E NUVEE T` on `143906`, is the backlog of a sender already over 0.4, and the rule removed none of it. The low-confidence stretches read again disagree with their references and stay low; the slow-ear scan test asserts what it means. Tim, 2026-10-08. | A weak portable station printed every mark it sent while too weak to read. | HM-DEC-265 |
| 2026-10-08 | **The candidate windows ship** (work instruction 560). The owner: ship them, accepting the cost, 3 letters on the original twelve and 1 on w1aw. On by default with the level rule, no switch; the tag `before-candidate-windows` holds the tree without them. At HEAD: 297 with KM3STU's three, 234 without, w1aw 2111, and both guards' rows reset to these by his ruling. KM3STU reads `INOTA DE KM3STU K KQ4PAK`, the weak fast station `QSY DE WB2FU`; the light goes amber when a window opens. The cold re-read in a candidate's window read 230, 169 and 1887 and was reverted; `POTA` still reads `NOTA`. The 48 WPM ceiling stands. Tim, 2026-10-08. | A weak or off-pitch station's CQ went unread until it had already stood. | HM-DEC-264 |
| 2026-10-08 | **KM3STU reads from his CQ: cause found, windows kept off** (work instruction 559). R88 is lifted for KM3STU's three recordings of 2026-10-08, committed. At 800 Hz, 200 Hz off the pitch, the grid read his dahs broken or not at all and called 20 to 35 ms noise humps beside his dits, so his shape stayed under the 0.1 he is let go at; the candidate windows read his dahs whole but called the humps too and pulled his window 31 Hz off. A mark in a provisional window now stands within 3 dB of its candidate's level. Windows on: `INOTA DE KM3STU K KQ4PAK` and `QSY DE WB2FU`, but the twelve 234 and w1aw 2111, so off. The board: 275 with his three, 237 without. Tim, 2026-10-08. | For the whole first recording of a POTA activator's CQ Hamlet printed nothing. | HM-DEC-263 |
| 2026-10-08 | **A candidate gets a window before it stands: built, measured, kept off** (work instruction 558). Tag `before-candidate-windows`. A sequence of 3 marks or more showing two lengths and some shape gets its own window, read by level as a station's is: the 4 loudest at once, 2 bins clear of a station's window and of each other, lost after 4.4 s without a mark. On, the twelve read 234 and w1aw 2111, under 237 and 2112, so it ships off behind `HAMLET_CANDIDATE_WINDOWS`. First built, on noise and on a station's shadows, it read 147 and 1314. The synthetic 13 dB POTA call reads whole on and off; the replies and W1AW cold as at HEAD. Tim, 2026-10-08. | KM3STU's CQ at 13 dB printed nothing for 30 s: the grid found 8 marks, and a station's window opened only once it stood. | HM-DEC-262 |
| 2026-10-08 | **No mark shorter than Morse's fastest dit makes a station: measured, not shipped** (work instruction 557). The order took the floor from a 40 WPM ceiling; the tree's ceiling is 48 WPM, `CwDecoder.FastestPlausibleWpm`, a 25 ms dit that is also the detector's shortest bar. A floor at that dit on every sender read 235 on the twelve; at 40 WPM 230 with 2 invented and the weak fast station printing nothing; on unqualified senders only 230 and 227, each with 5 invented. Every variant lowered the twelve, so the engine is as at HEAD; the carrier prints at seed 5195 only and loud noise nothing under each. Both tables 237 and 2112. Tim, 2026-10-08. | The weak fast station stood on noise blips under its own dit, and Morse's fastest dit was offered as the figure to tell them apart. | HM-DEC-261 |
| 2026-10-07 | **A reply begins where the other ends; a measured figure that ships stands** (work instruction 556). The owner: a figure the author sets from measurement, with its reason, that ships on the scoreboard, stands as the author's unless he says otherwise, and is not an outstanding ask. A sender given the terminal prints only what it sent since the printed one last keyed, less one word gap, and none of its past where it stood over 10 s while that one kept keying; such a sender is not picked while the printed one has been silent under 10 s. A synthetic W1AW pause: 56 letters of a sender's past in a burst at HEAD, none now, W1AW resuming whole; the QSO replies as at HEAD. Spaces, the broken dahs and the weak station traced; nothing shipped, a down step from the sender's own gaps reading 196 and 783. Both tables 237 and 2112 throughout. Tim, 2026-10-07. | Live, every section break of W1AW printed a block of junk: a sender beside it printed minutes of backlog when W1AW paused. | HM-DEC-260 |
| 2026-10-07 | **Lone letters are noise only as words; a passband that flickers does not make senders** (work instruction 555). At the owner's ruling, three one-mark letters in a row are dropped only where each is printed alone as a word: ADVOCATE TILL, LAST TEN, LEGITIMATE TO and AT THE TEST read whole, and the twelve read 237, one under 238, the cost he accepted; the w1aw table 2097 to 2112. A passband already known is held until a new reading replaces it: with the pitch read dropped once and for three ticks every 20 s, W1AW's session read 101 places off the steady replay before and none after; no 550 Hz sender either way. The sheet and the 10-second row carry the version and the passband rebuilds, the sheet the senders at the capture's start. H at 35 WPM: 5 of 6 whole in piece 2, the sixth's first dit 6 to 10 dB low in the audio; not changed. Tim, 2026-10-07. | The qualifying run live dropped E and T runs across word gaps, and a live-only passband rebuild was the one ghost cause left to act on. | HM-DEC-259 |
| 2026-10-07 | **E and T inside a word are not noise** (work instruction 554). Live on W1AW's fast code practice Hamlet printed `D CT` for DETECT and `D RMINED` for DETERMINED: three one-mark letters in a row are now dropped only where they do not lie inside a word, and five lone E and T still print nothing. R88 is lifted for the four pieces of W1AW's session of 2026-10-07. Replayed, they hold no sender at 550 Hz, at any chunk size, over the whole band, on the 552 or 553 builds, or after a station stood at 550 Hz first, so what made the ghost is not yet found. The replay broke the 35 WPM text where the AGC's noise joined a dit; a mark read by level is now trimmed to where it stands at its sender's level, and the text reads whole. The pieces are their own `w1aw` table, 2151 letters, held by the guard: 2044, 2059, 2097. The twelve read 238 throughout. Tim, 2026-10-07. | Every word W1AW's fast text lost live was a run of E and T inside it, dropped by a rule measured where no word holds ETE. | HM-DEC-258 |
| 2026-10-07 | **Inside a station's own window, a mark is read by level** (work instruction 553). Real gaps fall 0.64 of the contrast or more nineteen times in twenty; a mark now starts at 0.4 and ends at 0.6 of the contrast under the key-down level, at least half the dit the window opened on, with no per-hop test; and the window opens on the sender waiting for its first pick. Score 227 to 238, nothing in a silence; W1AW cold 42 of 44; the strong catch 108 to 136 of 152. The cold re-read measured 208 and ships off. Tag `before-level-marks`. Tim, 2026-10-07. | The marks, not the rules, were what remained weak. | HM-DEC-257 |
| 2026-10-07 | **A carrier keys down too much to be Morse; the scoreboard guards CW** (work instruction 552). The shape score gains a key-down term, one up to Morse's ceiling of 15 of 22 and nought at a key never up: the noise burst 0.69 to 0.26, junk's p75 0.40 to 0.29; the carrier catch, keyed down 0.64, stays 0.68. The cold-start re-read did not ship: the opening's marks were never called, not mislabelled. On the CW tab the digital watering holes keep their names. At the owner's yes the three CW read guards are retired and `TheScoreboardGuardsCwTests` holds the board to its last row. Scoreboard 227 throughout. Tim, 2026-10-07. | Junk still overlapped the roughest hands, and the CW guards read a corpus R88 bars. | HM-DEC-256 |
| 2026-10-07 | **The map follows the tab** (work instruction 551). The owner, at W1AW's 7.0475: *"Why is this region purple? It is CW, right?"* A block is shared where the licence allows both Morse and data over all of it; on the CW tab every shared block is painted and named CW, on the Digital tab Data, on the Voice tab as the data says; the SSB end, a listen-only DX window and past the band edge never change. The header's word agrees, and the repaint writes nothing to the radio. The owner's two yeses recorded on HM-DEC-253. The scan's ear reads behind a queue, off the sound card's thread. Scoreboard 227 throughout. Tim, 2026-10-07. | The map painted W1AW's frequency as data on the CW tab. | HM-DEC-255 |
| 2026-10-07 | **The shape score ranks perfect keying first** (work instruction 550). The owner: *"I'm thinking our shape isn't good enough."* Measured on W1AW, real hands, synthetic calls and junk: the rectangle ranked junk first, separation and evidence did not rank. The score is dit, dah and inside-letter-gap tightness times consistency: W1AW 0.94, hands 0.76, junk 0.11 (medians), ranges overlapping at the carrier catch and one noise sender. Release 0.1, a candidate 0.1, the gauge's green 0.4; a qualify line at 0.4 measured and not taken, five hands dipping under it. A challenger needs 15 s qualified and 0.16 more. Scoreboard 227 throughout; tag `before-shape-score`. Tim, 2026-10-07. | W1AW scored under a sender that was not a station. | HM-DEC-254 |
| 2026-10-07 | **Hamlet captures for itself** (work instruction 549). The owner: *"Perhaps auto capture on your side."* Listening in CW on a W1AW Morse frequency (within half the filter; the button had no tolerance), from a minute before a scheduled session to two after, the audio is written as it arrives in back-to-back five-minute pieces, each sheet naming the schedule entry; leaving ends it saying why, and a line under the terminal header says so. Elsewhere, not scanning, Hamlet's own five-minute ring is saved on four senders held 10 s, any audio lost, or six stray letters of one or two elements within 10 s, each with a 10-minute cooldown; the order's six-in-ten fires on clean English, so lone letters count, handed back. A `cw_listen` row every 10 s; `decode_quality` counts from the shape side. 10 GB at most, oldest first, nothing under 20 GB free, nothing outside `captures\auto` deleted. Scoreboard 227 throughout. Tim, 2026-10-07. | W1AW held 4 to 9 senders live where a replay holds one. | HM-DEC-253 |
| 2026-10-06 | **What goes wrong live** (work instruction 548). The owner: *"We were perfect on W1AW before."* W1AW's recording fed as live with audio lost reproduces the junk's kind: one 50 ms chunk lost a second prints `TYAEE IEA RADIO EMII EEIOTS`, 200 ms stalls `IND TYPE ■`; clean feeds in any chunk size read whole. The decoder and detector ran inside the capture's callback, where a long callback is audio the device overwrites: the chain now drains a bounded queue on its own thread, the tap stays on the callback, and the longest callback falls from about 18 ms to 0.08 ms. Telling the gate where audio went missing read worse as often as better and was not built. The sheet, the verdict row and the story carry what was lost; Record keeps up to five minutes; a sender held from before did not take W1AW's terminal. Scoreboard 227 throughout. Tim, 2026-10-06. | The same audio read clean replayed and junk live. | HM-DEC-252 |
| 2026-10-06 | **A station's shadow is not a station; Farnsworth ships** (work instruction 547). The owner: *"We are regressing."* R88 is lifted for W1AW's `cw-2026-10-06-212015`, which joins the scoreboard (227 with it, 191 without). The shadow hypothesis was not borne out: the recording holds one sender, cold or heard six times, its candidates 50 Hz either side are noise-level and never in step, so no shadow rule was built. The Farnsworth rule ships at the owner's word: 227, 65 of 87 spaces, added 3 to 2, and W1AW's slow section after ordinary sending reads as words. The six points of the one-gap slip are a 685 ms pause redrawing one sender's clusters; not shipped. A dip and a gap separate in part by depth, but the join scored 226; a weak dah's top does break the flat-top tolerance, but the fix broke the first recording. Tim, 2026-10-06. | W1AW printed junk in its cleanest stretch; the owner ruled Farnsworth ships. | HM-DEC-251 |
| 2026-10-06 | **Broken dahs, Farnsworth gaps, and the spaces** (work instruction 546). Nothing that reads shipped: the score holds at 191 and spaces at 55 of 77 with 3 added. The nine broken dahs are a real dip of 8 to 20 dB on the sender's own envelope; joining across a gap under half its inside gap scored 154, and 186 once the sender was known. W1AW's slow sections read as words from cold and letter by letter after ordinary sending, the old gaps holding the word line low; three gaps in a row past it taken as a new spacing fixes that at 191 but spaces right stayed at 55, under the bar. The three spaces were the lone-letter rule's (off: 58 of 77, 4 added). The weak fast station is lost in the detector, its dahs broken into pieces the edge test refuses. Spellings and a retired edge test tidied. Tim, 2026-10-06. | Each task shipped only on its own merit, and none met its bar. | HM-DEC-250 |
| 2026-10-05 | **The old decoder comes out** (work instruction 545). W1AW's check on 2026-10-05 was the owner's condition, and it passed; HEAD was tagged `before-old-decoder-removal` first. Every caller now reads the shape side or is retired in words: the level meter keeps the input level, the story line and the speed read the printed sender, and the competing note counts the senders the gate holds. The keying meter's block and advice, the pitch lock and the retune nudge are retired. `CwDecoder` is the chain and nothing else, 362 lines from 1,360. The second reader, the probabilistic decoder, the tone tracker and survey, the keying meter and the competitor are removed: 154 files, 12,220 source lines and 37,844 test lines. The scoreboard reads as at HEAD after every group and runs in 21 s, from 56. Tim, 2026-10-05. | The old decoder ran on every hop, fed a few displays and decided nothing. | HM-DEC-249 |
| 2026-10-05 | **What three real scans found** (work instruction 544). R88 is lifted for the scan catches it names; three are in the tree. On the strong station, dahs broken into 85 and 107 ms marks hid the jump between dit and dah, the gate took its dit from 36 ms gaps, and dits read as dahs: a sender now keeps its last line, redrawn from the marks now (109 of 152 against the pending reference, from 103). Landing turned round, since the tone rises with the dial on the owner's radio: the scan now measures again after each move until the tone sits at the pitch. A tone key-up under 15% of its frames over 8 s is a carrier, left and remembered. The survey lists only what noise that high would not give by chance, and a high peak gets 6 s before empty. Scoreboard 191 throughout. Tim, 2026-10-05. | Three unattended scans on 40 m made 321 stops: two real stations printed, one carrier was called positive, and 150 of 163 stops in the latest were empty. | HM-DEC-248 |
| 2026-10-05 | **The scan watches a span, visits what it saw, then moves on** (work instruction 543). The cause, found first: at the radio's 4.5 sweeps a second the scan watched 9 sweeps where 3 were needed, and refused every clear station as too wide, its width counted at the foot of its skirts on a floor the radio clips to nought (11 bins strong, 5 moderate, limit 3). Now it advances a span at a time, watches 3 s (a setting), lists every top that stands in a quarter of the sweeps and is 250 Hz or narrower at half its own height, visits each by ear in frequency order, and advances. The line says `watching`, `visiting 2 of 3` and `advancing`; `scan.json` keeps every peak considered and why. Scoreboard 191. Tim, 2026-10-05. | *"I'm seeing very clear stations within a waterfall that never get tuned to."* | HM-DEC-247 |
| 2026-10-05 | **One wiring for every listener; the scan lands by ear** (work instruction 542). `CwChain` wires the decoder and detector once, as the app always had, for the app, the scan's ear, the scoreboard and the bench helpers. Three differences are gone: the ear's fixed passband, now the radio's own CW pitch and filter; the detector-first order in the scoreboard and helpers; and their missing waiting pitch. The scoreboard holds at 191. A scope peak repeats in a quarter of the sweeps, is three bins or narrower, and stands over a floor the radio clips to nought. The scan retunes onto the strongest narrow tone it hears, tries half a filter either side, and calls a stop with none `empty`: landed 0 Hz off with the scope 200 Hz out, an empty stop 7 s. A carrier at 750 Hz never goes green but holds amber up to 12.2 s; noise up to 5.0 s; unchanged. Tim, 2026-10-05. | The first real scan landed signals 6 to 241 Hz off the pitch and called eighteen noise blips peaks. | HM-DEC-246 |
| 2026-10-05 | **Three rules earned their place; ten left the tree** (work instruction 541). Narrowness, three lone letters dropped and the neighbour judgement of gaps are on: the score goes from 186 to 191, 208 right, 15 wrong, 2 invented, every hard limit as at HEAD. The ten that raised nothing are removed with their switches, 844 lines of decoder source; the tags `before-scoreboard` and `before-false-characters` hold them. The scan remembers its length and stays. Tim, 2026-10-05. | *"Ship it."* | HM-DEC-245 |
| 2026-10-04 | **The scan: catch CW unattended, positives and negatives, listen only** (work instruction 540). A `Scan` button beside Record scans the CW segment of the band the radio is on: it jumps to peaks on the radio's scope, stays up to 90 s where a shape forms and listens 30 s where none does, goes round for 30 minutes, and keeps each catch's WAV and JSON in `%AppData%\Hamlet\scans\`. It writes only the frequency and puts it back. While it runs one lock shuts every keying path. The owner's answers supersede HM-DEC-107 for this scan on two points: a dial moved by hand is carried on from, and the fence is the band's cited CW segment. Tim, 2026-10-04. | *"I want a scan ... It's a way to gather data unattended."* | HM-DEC-244 |
| 2026-10-04 | **False characters count against the score** (work instruction 539). The score is letters right less wrong less invented, with invented read against a keying map of every station in the owner's recordings, and nothing may print in a silence of two seconds or more. Baseline 206 right, 18 wrong, 2 invented: 186. The thirteen rules removed in work instruction 534 are back behind switches, off. Every rule was measured alone, and no set met the bar: 191 left invented at 2, and 193 with nothing invented let the random carrier print at 2 of 20 seeds. The reading is HEAD's; the tag `before-false-characters` holds the tree before. Tim, 2026-10-04. | *"We are still having way too much false character."* | HM-DEC-243 |
| 2026-10-04 | **A word line is where the sender's own letter and word gaps cross** (work instruction 538). Where a sender's letter and word gaps show no clean jump they are split in two where they overlap, and the line between them is the equal-error point given each cluster's centre and spread. The scoreboard gains a spaces column: baseline 54 of 77, now 58 of 77 with added spaces 6 to 4; letters 205 to 206 of 244. On 144045 the line moves from 958 to 815 ms and every word space is read; on 221530 at 598 Hz from 160 to 241 ms and no letter is split. Tim, 2026-10-04. | Words ran together on a hand whose gaps overlap, and another sender had every letter split. | HM-DEC-242 |
| 2026-10-04 | **The cleanup: the repo, the capture sheet and the red tests** (work instruction 537). Tracked files 11,056 to 2,499 and the working tree 6.9 GB to 4.7 GB; old documents archived under `docs\archive\`; the tag `before-cleanup-2026-10-04` holds what came out. The capture sheet and the roster read the shape side: pitch, speed, counts, senders; the old decoder's lines are gone. The spelling, tone-line and decision-log reds are fixed, with six ids named as known gaps. The scoreboard read 205 of 244 throughout. Tim, 2026-10-04. | The repo held 2.6 GB of leftovers and a capture sheet describing a path that no longer reaches the screen. | HM-DEC-241 |
| 2026-10-04 | **A sender shows its dit and its dah again and again** (work instruction 536). A sender qualifies to print only where its last ten marks split into two length kinds, each recurring, and their gaps show a clean jump of √3 between gaps inside a letter and between letters. Scoreboard holds at 205 of 244; random carriers alone print at 1 of 20 seeds, from 9, and the hard limit stays red on that seed. A transmission under ten marks never prints. Tim, 2026-10-04. | *"Yes to shipping the partial step."* | HM-DEC-240 |
| 2026-10-04 | **The light claims no more than the printer; a random carrier never prints** (work instruction 535). The light is green only while the gate would print a sender, printed or qualified and waiting, the owner's option A. A carrier keyed at random is the owner's third hard limit, and it stays red: the best rule from CW's pattern (two kinds held over the last ten marks, each kind recurring) cost nothing and left 2 of 20 seeds printing, so none shipped. Two references corrected at the sign-off: `73 <AR> W2L`, not `EEV CW`. Heavy keying keeps the F of FER: a mark crowds the last only where it overlaps it or is itself a piece. Scoreboard 185 to 205 of 244. Tim, 2026-10-04. | *"A light must claim no more than the printer does."* | HM-DEC-239 |
| 2026-10-03 | **The owner's recordings are the scoreboard** (work instruction 534). `TheRecordingsScoreboard` reads the owner's twelve recordings through the live path and scores letters right against the references, the total over stretches of medium confidence or better, in `docs\cw-scoreboard.md`; noise prints nothing and the first recording reads whole, whatever the score. Every shape-side rule was switched off alone and the ones whose removal raised or held the total removed best first: the 0.2 standing line, three lone letters dropped, quieter marks, the pause, a hand's two kinds, key-up, the five-dit floor, both shape gap terms, the rectangle fit, narrowness, and the neighbour judgements of gaps and marks. 169 to 185 of 240. The tag `before-scoreboard` holds them. Tim, 2026-10-03. | *"Right now we suck."* | HM-DEC-238 |
| 2026-10-03 | **A reply is read from its first letter** (work instruction 533). When the terminal passes to a sender, the letters it had sent since it stood print first, in order, behind what is printed; a sender silent past its release is no longer picked again. On the owner's QSO of 14:40:20 the terminal printed the first station and nothing after; it now prints the reply from its W. The handover is unchanged. R88 is lifted for the owner's five recordings, and the four of 2026-10-03 are committed. Tim, 2026-10-03. | *"The second station's first ten or so letters are gone."* | HM-DEC-237 |
| 2026-10-03 | **The reader is a lookup table** (work instruction 532). Dot or dash, the sender printed and when it is let go, the lone-letter rule, the runs and the word ends are decided in the gate's sender stage, `CwSenderGate`, unchanged; the reader, `CwRunReader`, takes its stream of dots, dashes, letter ends and word ends and looks each letter up, 76 lines from 1,122, and a test fails if a figure comes back into it. Every reading was identical to HEAD after each move. The recording test expects the sender's timing, `FER C HAT`, and is green. Noise agrees within half a bin and stands nothing. The tag `before-lookup-table` holds the tree before. Tim, 2026-10-03. | *"I want to really get to this lookup table and get rid of the decoder logic."* | HM-DEC-236 |
| 2026-10-03 | **A gap is judged at Morse's own midpoints until the sender has shown its own** (work instruction 531). The line between a gap inside a letter and one between letters is the two clusters' geometric midpoint, each weighed alike, superseding HM-DEC-217's spread-weighted line for those gaps only, and the owner's 7 reads 7V. Until three word gaps are shown the word line is never under √21 of the sender's element gaps, and FER reads; the 27 WPM fist that tightens reads CQCQ, its first word gap 4.4 element gaps. The recording reads `FER C HAT<BT> BEST 7V 73 <SK> KC4ZGP DEWA`, the sender's own 579 ms between C and H. Tasks 3 and 4 dropped. Tim, 2026-10-03. | *"Both remaining faults are a line drawn from too little evidence."* | HM-DEC-235 |
| 2026-10-02 | **One front end; a sender is held to its last word** (work instruction 530). The grid is the only front end, its marks' pitch their energy's centroid; shape-first, read with the sender's window, read the owner's recording as nothing and came out, and the tag `before-one-front-end` holds it. A sender's letter-gap tightness is scored on its longer gaps under its own word line, so the owner's hand is held to DEWA and the straight key reads `SKCC DE`. The letter line's premise was false (it is already spread-weighted) and task 4 was dropped. The recording reads `F ER C H AT<BT> BEST MSV 73 <SK> KC4ZGP DEWA`. Tim, 2026-10-02. | *"The owner wants one front end."* | HM-DEC-234 |
| 2026-10-02 | **A standing sender is measured through a window that fits it** (work instruction 529). Once the terminal prints a sender, its envelope is taken at its own pitch through a causal fourth-order low-pass whose rise is a quarter of its dit, the delay taken off every mark, and its marks are the stretches over half its amplitude put through the same tests. The T of BEST's top wobbled 3.4 dB on the 650 and 675 bins and 1.5 through its own window, 0.4 against 0.8 dB standard deviation. A gap over three of the sender's word gaps is a pause; the five-dit floor retires where three word gaps are measured and stands before, since retired everywhere the straight key read SKCCDE. The recording reads `F ER C H AT<BT> BEST MSV 73 <SK> KC4ZGP`, its word line 508 ms. Tim, 2026-10-02. | *"A 210 ms top wobbling 3 to 4 dB at 13 dB contrast breaks the run"*, measured at 0.4 dB by the web session. | HM-DEC-233 |
| 2026-10-02 | **The owner's recording reads; the word gap is the sender's own: half met** (work instruction 528). R88 is lifted for `cw-2026-10-02-200157.wav` alone, and `TheOwnersRecordingReadsTests` reads it. A settling top only comes down: the A of CHAT reads, and a station between two bins through the filter reads its dahs. The word line between the sender's own clusters was built at the owner's word and not kept. It read 563 ms through the recording's body but broke six cases unit 526's five-dit floor had fixed, so the floor stays and the conflict is the owner's. The bench AGC is 1 dB with 2 and 3 dB stress rows; no shared default existed. Ordered by Tim, 2026-10-02; keeping the floor is the session's report, not his ruling. | *"This sender's letter gaps reach 5.7 dits"*, and Hamlet read `FER CHET<BT> BESE7V E ■ <SK> KC4 Z GP DEWA`. | HM-DEC-232 |
| 2026-10-02 | **The record button is on the screen; bench audio with the radio's AGC and filter is measured, not yet the default** (work instruction 527). The capture press sat below the CW workspace's fixed height (unit 373), pushed there by unit 476's scope and unit 521's light. It is now `Record`, beside Clear and Copy, always shown, live while listening. The label supersedes the ruling of 2026-08-26 at the owner's request. AGC and filter on every generated sender would turn 12 reading tests red and one green; dropped. Tim, 2026-10-02. | *"I can't record it anymore. You took the record button away."* | HM-DEC-231 |
| 2026-10-02 | **A hand is read against itself** (work instruction 526). On clean bench audio every hand and speed case already read; they failed under a 3 dB AGC overshoot and through the filter, so the first rise above the floor is now a key-down and settles, and the hand test is on the per-bin gate, standing the SKCC straight key at 12 dB. Marks and gaps are judged against three neighbours either side where they show a clean jump; five dits stays a floor for a word. A printed sender is released only under shape 0.1; the gauge says not yet past five; the record press says it records and where; the listening panel has no hover. Task 3 dropped. Tim, 2026-10-02. | *"Our biggest struggle is in changes of words per minute. Hand keyers are going to be all over the place."* | HM-DEC-230 |
| 2026-10-02 | **The word gap is five dits, decided in the gate; a mark's top is judged from where it settles; every reference is local to the mark** (work instruction 525). The gate draws a sender's element, letter and word lines and the reader places letters and spaces from them; where only a letter cluster under five dits shows, a word gap is five dits or more, the literal five the owner chose. A key-down's first seven hops may settle, so an AGC overshoot of 2 to 4 dB no longer breaks dahs. The reader and the gate judge level against the sender's last three marks, so a slow fade reads whole. Unit 519's edge case now prints the fist's first word. Tim, 2026-10-02. | Unit 517's three findings: a word line waiting on a ruling, AGC FAST cutting dahs, and a fade breaking the per-hop path. | HM-DEC-229 |
| 2026-10-01 | **A sequence stands only on its shape; shape-first stays an experiment** (work instruction 524). The gate stands a sequence only at a shape of 0.2, and the reader prints a sender only while it holds that line, judged on the marks at its speed now. A random carrier still scores the line on its first marks and prints `NOAM`, then nothing. Case 1, the speed change, reads whole on the newer speed's gap clusters. Case 2, the quiet dit, reads whole once its own wobble is taken off. Case 3: a standing sender is followed on its own bin; beside a carrier 400 Hz away 63 of 65 marks stand, but the first two dahs are lost. Case 4 follows from case 3. Case 5, the edge case, is red, with the clean sender at 0.782 and the fist at 0.152. The switch stays off. Tim, 2026-10-01. | A random carrier passes every test on one mark; what makes it not Morse shows only across marks. | HM-DEC-228 |
| 2026-10-01 | **Shape-first is the path, once it reads everything the per-bin path reads** (work instruction 523). With shape-first on, the 12 WPM, rough and tightening fists, two stations and the no-detection cases now read: the gate stands a hand's two kinds on ten marks on that path, the fit steps by a tenth, each of two senders is searched on its own bin, and the pitch weighs every sample alike. The reader follows a sender who speeds up from its newest marks; one space is still short. The neighbour is dropped, and the switch stays off: the speed change, the quiet dit, a carrier 400 Hz away and two of unit 519's cases still read worse with it on. Tim, 2026-10-01. | The grouping cases the per-bin path spent fifteen units learning. | HM-DEC-227 |
| 2026-10-01 | **Shape first: the rectangle is found in time across the passband and pitch is its centroid; the per-bin gates retire; the light reads the score and fills** (work instruction 522, R117). `CwEnvelopeDetector.ShapeFirst` fits rectangles to the whole passband's energy and takes pitch as the centroid of each mark's own excess; built and measured, it reads to 8 dB, finds a dah beside a steady carrier at its pitch and reads every click, and ships off because it reads nothing of a 12 WPM fist and garbles two stations. HEAD is tagged `before-shape-first`. The light goes green only above a shape of 0.2 and becomes a gauge that fills, a fifth per mark to the mark and then with the score; the row gains `shapeFill`. Tim, 2026-10-01. | *"Shape is everything, 100%."* A neighbour stealing marks, a station lost one click off, a dah with no candidate, and a light green on a 0.06 shape. | HM-DEC-226 |
| 2026-10-01 | **A mark's pitch is where its own keying is; a light says hold still** (work instruction 521). The CW tab carries a light beside the scope, in words and colour: dark `listening`, amber `shape forming · n of 5` while a sequence builds in two lengths, green `shape found · hold here` when one stands, green `reading` while it prints; the row gains `shapeLight`. The pitch half is not built: a sender between bin centres reads as one on them, and beside a 200 Hz neighbour the beat at the hop rate and a dah lost at its own bin are what remain. Tim, 2026-10-01. | *"I want a green light whenever the first shape is being detected so that I know to hold on that frequency and not adjust."* | HM-DEC-225 |
| 2026-10-01 | **A fist is a sender; the best shape gets the terminal after one word gap; a mark is judged against noise, never against another sender** (work instruction 520). Tightness is scored against a hand: four-fifths at a hand's widest spread, nought at twice it, and a cluster with few lengths scored as a hand's; a fist by a third scores 0.374, noise at most 0.173. The first pick waits one word gap and prints the best shape; a printed sender silent for its word gap and a dah yields to a better shape. The third half is not built: no per-mark gate loses a station beside a carrier, the apex climb walks its marks to the louder lobe, and no climb tried left a lone station intact. Tim, 2026-10-01. | Unit 519: fists ranked below noise, the clean sender lost case 2 to the fist that stood first, and beside a carrier 200 Hz away a clean sender kept 21 of 65 marks. | HM-DEC-224 |
| 2026-10-01 | **Shape picks the sender; loudness picks nothing** (work instruction 519, R116). Every standing sequence and every reader sender carries one shape score from its marks and gaps alone, a product of rectangle quality without height, dit and dah tightness, their separation, gap tightness, consistency and evidence. The terminal prints the best-shaped qualified sender, a shape of nought prints nothing, and the hold is unchanged; the reading, light and scope follow the printed sender. Retires unit 490's most-marks-then-louder pick and unit 515's loudest standing sequence. The row gains `shapeScore` and `sequencesStanding`. Tim, 2026-10-01. | *"I don't care what the pitch is. You should find the shape in the noise."* Twelve idiot presses on stations whose clean 55 to 63 ms marks the meter found and the reader passed over for something louder. | HM-DEC-223 |
| 2026-10-01 | **The fit fills only what the per-hop tests left; the gap kinds come from the shape** (work instruction 517). Unit 516's rectangle fit is rebuilt with the rule it lacked: a fitted rectangle waits until the per-hop path has finished with every bar overlapping it, and is dropped if a per-hop mark overlaps it at all; a per-hop call is never refused because of a fitted mark. A strong bulletin reads identically with the fit on and off. The gap-kinds half is ruled and not built: its 1.5-times line is the reader's own 1.53 and cannot part 4-dit word gaps from 3-dit letter gaps, so the line waits on a ruling. Tim, 2026-10-01. | W1AW at 18 WPM read dits only on 516 and was reverted; a Quebec station at 18 WPM read its letters with almost no spaces. | HM-DEC-221 |
| 2026-09-30 | **The shape is found wherever it appears; the watched bin retires** (work instruction 515, R114). The detector's verdict is a sequence the pattern gate stands at any pitch, with a mark within the sender's own hold; its pitch is that sequence's, and a mark that stands is keyed. Nothing points or follows: the pointing rules of 476, 496, 507 and 514 are superseded, the meter and tracker steer nothing, and the verdict row drops its tracker fields. Tim, 2026-09-30. | *"Pitch almost doesn't matter. It's shape."* Every pointing fault of the week was the one watched bin being where the station was not; through the filter a 700 Hz station stood 65 marks and printed nothing. | HM-DEC-219 |
| 2026-09-30 | **Any pitch in the filter: the detector follows the meter when the reader has nobody, and the app says when a station is at the edge; narrowness was measured and is not the fault** (work instruction 514). The detector follows the printed sender only while a mark stood at its pitch within a second, else the meter's pitch where its bars say a station. Beside the tone line the tab names a station within 75 Hz of the filter's edge, writing nothing to the radio. Through a 500 Hz filter narrowness costs 0 to 3 marks at any pitch; at 700 Hz the bars at the tone never pair, which is the next unit's question. Tim, 2026-09-30. | 22:59 the meter heard 500 Hz while the detector sat on 600; stations off 600 kept reading nothing. | HM-DEC-218 |
| 2026-09-30 | **A fist is read by the nearer cluster, not a hard line** (work instruction 513, R113). In `CwRunReader` alone: where a fist leaves no clean gap between dit and dah lengths, the two kinds are clusters settled by the nearer centre in log-length, taken when twice apart, two spreads each side, and no wider than a hand makes; the line between a gap inside a letter and one between letters is the boundary between the sender's own two clusters. Machine senders split as before. Tim, 2026-09-30. | The 21:44 station on 7.0299, hand-sent at 27 WPM, printed real words inside wrong letters; no bench case had been both fast and human. | HM-DEC-217 |
| 2026-09-30 | **The blocks stay, the sender's own dits count, and the old decoder is tagged for retirement** (work instruction 511). The scroll's blocks are the marks that stood at the printed pitch, kept once and taken only by time. Once a sender stands, its quieter marks inside a letter, down to twice the level tolerance under its marks of that kind, stand as its own. HEAD is tagged `before-cw-cleanup` and `CW_REQUIREMENTS.md` section M is superseded; nothing was removed, because every retired piece is still called by live code and the order said not to refactor around it. Tim, 2026-09-30. | *"The bars, the dashes and dots bars, tend to come and go"*, and `SEPTEMBER` read `SINHSPMBR`. | HM-DEC-215 |
| 2026-09-30 | **Hamlet scores itself against W1AW, and the word gap holds at speed** (work instruction numbered 509, run as unit 510). The CW terminal's scroll bar stays shown, Copy sits beside Clear, and a paste box and Score under the W1AW line score the terminal against the ARRL's text with the scorer's edit distance, now in the engine, writing one `cw` / `w1aw_score` row; at 35 WPM and 10 dB a gap under the sender's own letter boundary no longer measures its letter gap. Integrating over a dit (task 4) measured worse and did not land; a weak dit found by the sender's pattern (task 5) waits on a ruling; printing every sequence (task 6) was dropped. Tim, 2026-09-30. Recorded by the same order, which named HM-DEC-212; that id was taken, so it is HM-DEC-214. | The yardstick the project never had, real air against a real key; and every letter at 35 WPM on a weak signal printed as a word. | HM-DEC-214 |
| 2026-09-30 | **A letter on the scroll stays on the scroll** (work instruction numbered 508, run as unit 509; R100, R106). The scroll draws every letter the terminal printed, from the `CharacterSettled` event the terminal prints from, on the frame it prints, and it stays until it slides off the left; the owner's Clear clears it with the terminal. It supersedes work instruction 485's scroll rule under R97 that a letter with no block beneath it is not drawn. Tim, 2026-09-30. Recorded by the same order, which named HM-DEC-211; that id was taken, so it is HM-DEC-213. | *"I don't like how the scrolling letters seem to blink in and out depending on your confidence."* Each frame drew only the letters with a block beneath them, and the blocks are rebuilt every tick. | HM-DEC-213 |
| 2026-09-30 | **The icon is the amber quill on night, shipped as an icon file** (work instruction 508). `Hamlet.exe` carries `Assets\hamlet.ico`, eight frames from 16 to 256 each drawn for its size, and every window carries it from one style in `App.axaml`, the file handed to the platform whole so Windows picks the frame. It supersedes work instruction 285's small mark as the window and taskbar icon and its run-time raster with no `.ico`; the small mark's two tests retire and its file is left for Tim to delete. The choice is Tim's; the drawing, the small drawing without dots and the `.ico` are the author's, overrulable. | Tim: *"It looks terrible. Compare it to the other icons. Ours looks like an eight-year-old did it."* He chose *"option 1"*. | HM-DEC-212 |
| 2026-09-30 | **The achievements window shows overall progress, what is locked, and the moment it opens** (work instruction 506). The opening page is the approved picture: his standing in a ring from where his rank began to where the next begins, a rank trail with one locked rank and where it opens, eight tiles each with its level in words, a bar to the next level of his file and what is next, a kind with nothing earned drawn locked with what opens it, and who on the CQ list is within reach; a category's rows carry seals and run newest first with the next stamp beside them; a logged contact that earns something new shows a panel over the main window that takes no focus and closes when a transmission starts. Nothing earned, counted or scored changes. Tim, 2026-09-30. Recorded by work instruction 506, which named HM-DEC-210; that id was taken, so it is HM-DEC-211. | *"We need to show overall progress. We need unlocking."* | HM-DEC-211 |
| 2026-09-30 | **The pattern across marks is the gate; a single-mark test is proportional, never a decibel figure.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-210 |
| 2026-09-30 | **A category is a list, and the map opens on a click** (work instruction 505). Each achievements category draws its earned items as rows, one column, full width, with no map on any row: the title, the call line, the distance largest after the title, band and mode, date and points; a row with a map is itself the button that opens the path in the one popup, which now names the place as well as the station; the one to earn next is drawn first as a panel with its callers; a continent's row opens its countries and a small `map` beside it opens its path. Supersedes R22 and work instruction 342's rulings 11 and 16 as the trading card; ruling 16's popup stands as built. Tim, 2026-09-30. Recorded by work instruction 505. | *"We're just overdoing it on maps."* A page of countries drew eight maps at rest to answer a question he asks of one. | HM-DEC-209 |
| 2026-09-30 | **One odd gap does not move a sender's letter gap.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-208 |
| 2026-09-30 | **The tab is the mode; the map writes nothing.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-207 |
| 2026-09-30 | **A mark is judged by its whole shape, not by crossing five lines.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-206 |
| 2026-09-30 | **Farnsworth gaps are the sender's own, and a lone letter must belong to something.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-205 |
| 2026-09-29 | **A sender's gaps are its own dit times one, three and seven.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-204 |
| 2026-09-29 | **The band plan is checked against the app's own frequencies.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-203 |
| 2026-09-29 | **A mark is narrow, and a lone letter waits to be confirmed.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-202 |
| 2026-09-29 | **A mark rises and falls like a key; noise drifts.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-201 |
| 2026-09-29 | **A station's bin is the loudest while the key is down, not the one with the quietest gaps.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-200 |
| 2026-09-29 | **W1AW's Morse frequencies are one button per band on the CW tab.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-199 |
| 2026-09-29 | **One decoder, one truth: the terminal reads the run reader.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-198 |
| 2026-09-28 | **A mark is a dot or a dash the moment it ends; the noise guard belongs where letters are made.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-197 |
| 2026-09-28 | **A bar is judged on itself, not on the noise in the gap beside it.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-196 |
| 2026-09-28 | **A character is a run of marks that agree on pitch and amplitude.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-195 |
| 2026-09-28 | **The detector stops steering the decoder until its pitch is fit.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-194 |
| 2026-09-28 | **The detector's pitch is what the decoder mixes at.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-193 |
| 2026-09-28 | **A letter needs blocks, printed stays printed, and there is one layout.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-192 |
| 2026-09-28 | **The preamp is off in CW, and the operator's hand holds.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-191 |
| 2026-09-28 | **The decoder emits nothing while the detector says no keying.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-190 |
| 2026-09-28 | **The owner's report at the radio is the test.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-189 |
| 2026-09-28 | **The radio's scope points the detector; bars with letters over them** (R94, R95 and criterion 12.4 in `PHASE_PLAN.md`). In CW mode Hamlet turns on the IC-7300's scope output as a receive condition, set and read back like the preamp, and reads its waveform over CI-V 0x27; the envelope detector watches the bin the radio's scope peak points at, offset from the dial by the CW pitch, with its own sweep kept as the fallback when the scope is quiet; the CW tab's scope draws nothing on silence, the bars as they are when found, and each settled character written above the bars that made it. Tim, 2026-09-28. Recorded by work instruction 480 task 0. | Every capture sheet has read "ScopeOn on, ScopeOutput off" while the tree already parses the scope stream, and on two stations the owner heard plainly the meter sat at 350 to 425 Hz with scores near zero, reading the loudest noise bin. | HM-DEC-188 |
| 2026-09-28 | **The flatness tolerance follows the signal's contrast** (R93 and criterion 12.4 in `PHASE_PLAN.md`). A run's flatness tolerance is the wobble a tone at the bar's measured contrast has - 20·log10(1 + 10^(-S/20)) for a bar S dB over its gap - floored at 1.5 dB for loud signals and with no ceiling; the meter's `ConfidentSwingDb` moves from 17 to 15, the lowest swing on a station the owner heard. No recording chose either number. Tim, 2026-09-28. Recorded by work instruction 479 task 0. | Unit 477's fixed 1.5 dB split the bars of a tone 15 dB over the noise, by its own remark, and the owner pressed *You're an idiot* on four stations 10 to 15 dB weaker than the morning's that neither the bars nor the meter's 17 dB swing gate found. | HM-DEC-187 |
| 2026-09-28 | **A keyed signal is a run of bars; the tracker obeys the meter** (R91 and criterion 12.4 in `PHASE_PLAN.md`). A keyed CW signal is detected as a run of flat-topped bars in a bin - level held within a small tolerance for at least a dit, dropped, held again - at any pitch the filter passes and at any loudness; noise is what never holds a level. The envelope detector's floor and margin are removed; when the meter finds keying at a pitch the tracker mixes there at once, and its keying flag follows the meter's verdict rather than the 20 dB swing gate. Tim, 2026-09-28. Recorded by work instruction 477 task 0. | Unit 476's floor sat at the middle of a keyed swing and its threshold above every mark, seeing zero bars on four stations; the meter found each pitch within a second while the tracker waited twenty-two seconds on the survey, or held its keying flag false on an 18 dB swing. | HM-DEC-186 |
| 2026-09-28 | **Signal detection is an envelope over a threshold at any pitch; frequency is read after** (R90 and step 12 in `PHASE_PLAN.md`). A CW signal is detected as the audio envelope standing over a threshold above the tracked noise floor, at any pitch the radio's filter passes; its frequency is read from the spectrum after it is detected, and the decoder does not start until it has been. The detector is shown on the CW tab first so the owner's ear can judge it, and drives the decoder in the unit after; the 300 to 900 Hz window, the survey's swing gate and the meter's swing gate are superseded rather than repaired. Tim, 2026-09-28. Recorded by work instruction 476 task 0. | Twenty strong stations gave no characters, and a keyed station was refused for 1.4 dB of level swing that the AGC FAST the app itself sets takes away, while the survey admitted nothing at any pitch. | HM-DEC-185 |
| 2026-09-27 | **The owner's ear is the yardstick; the corpus is banned** (R88 and step 11 in `PHASE_PLAN.md`). No unit reads, runs, tunes against, or keeps a change on any recording under the fixtures until Tim lifts the ban. Hamlet shows a light saying whether it thinks it hears CW, a strip showing the whole pitch range and where it looks, and two buttons - *I agree with you* and *You're an idiot* - each writing a telemetry row with the owner's verdict beside the detector's state; the next unit reads those rows. Tim, 2026-09-27. Recorded by work instruction 474 task 0. | Twenty strong stations on the air gave no characters, and every threshold between a tone and a signal was fitted to recordings and never checked against the air. | HM-DEC-184 |
| 2026-09-25 | **The CW requirements are the specification, and tests trace to them** (R77, R78, R79 in `docs/phase-requirements/PHASE_PLAN.md`). `CW_REQUIREMENTS.md` and `CW_SPEC.md` are the specification for CW, every CW test names the requirement it proves, and a change is kept on a requirement's metric rather than a character count; the capture floors stay as V-11's overfitting guard. *Hamlet reads a CQ call correctly* is archived with 5.1 open and still Tim's, and *Hamlet meets the CW requirements* is set. The knowledge rule HM-REQ-004 is already answered by R72, which HM-DEC-181 records as standing. Tim, 2026-09-25. Recorded by work instruction 439 task 0. | Six units that read the 7.052 opening correctly were rejected because capture rows' character counts fell, and no requirement states a character count. | HM-DEC-183 |
| 2026-09-25 | **A letter is judged against the confidence of the letters around it** (criterion 3.6 in `PHASE_PLAN.md`, R69, R71, R72, R73). A single-element character whose own span is a small fraction of the median span of the characters around it is a fragment, whatever its own score; the window and the fraction are measured from the traced distributions of added against right characters and not from which changes they admit. R72 stands - a comparison with neighbors' confidence knows no words and is not a prior. Tim, 2026-09-25. Recorded by work instruction 428 task 0. | Unit 421 found no fixed span bar separating the added letters from the right ones; on the 2026-09-25 7.052 traffic net the litter sits an order of magnitude below the letters beside it, while a weak passage's real letters sit near 40. | HM-DEC-181 |
| 2026-09-24 | **A station's grid beats his prefix's entity** (the owner's UI list item 14). When the grid a station sent contradicts the entity his callsign prefix implies, the grid wins: the card states both - *WL7E, an Alaska callsign, operating from CM98 in California* - no new-entity quill is awarded on the prefix, the word is *entity*, and the card notes that DXCC counts Alaska apart from the lower 48. Tim, 2026-09-23. Recorded by work instruction 427 task 0. | A prefix says where a callsign was issued and a grid says where he is; naming the prefix's entity as his place while holding a grid against it is §0.0 broken. | HM-DEC-180 |
| 2026-09-24 | **The preamp follows the overload after the tune-in** (R74 and criterion 7.8 in `PHASE_PLAN.md`). One kind of write is licensed outside a tune-in: the preamp field only, triggered only by the polled `Overflow` flag changing, only while the tuned block's condition still owns the preamp, never while the radio is transmitting, and never after his hand has moved the preamp since Hamlet's last write to it, in which case Hamlet stops following until the next tune-in. Every other field is still written at the tune-in only. The arbiter's reading of R74 and 7.8, overrulable by Tim. Rejected: following every condition field live; leaving 7.8's second clause met only at the tune-in. Recorded by work instruction 426 task 0. | `ReceiverSetup` read `Overflow` once, at the tune-in, so a band that started overloading afterward left the preamp on against the manual (P22). | HM-DEC-179 |
| 2026-09-24 | **A character the key says was never sent may leave a floor** (R73 in `PHASE_PLAN.md`, criterion 3.6). A named character the inferred key aligns as added, inside a scored stretch of a keyed recording, leaving is not a floor lowered; it applies nowhere else - the unkeyed rows keep their floors, a character aligned as right or wrong may not leave, the three adjudicated readings are unchanged or moved onto their own text, and every character a change removes is listed by name with its recording. Rejected: exempting the floors from 3.6 altogether; leaving 3.6 unmeetable. Recorded by work instruction 425 task 0 as a ruling the owner gave. | Unit 421 measured the eight added single-element letters at raw spans of 33.4 to 159.2, each under a floor at its count, so no change could remove one without a floor falling (P19). | HM-DEC-178 |
| 2026-09-24 | **The preamp is set from the manual, and nothing contradicts what Hamlet set** (R74 in `PHASE_PLAN.md`, criterion 7.8). Preamp 1 for 1.8 to 29.999 MHz and preamp 2 at 50 MHz, from `IC-7300_ENG_FM_12b` page 4-3 and Icom's published sensitivity figures, with the page cited in the condition's own text; the preamp off when the receiver reports overloading rather than by band; no component asks the operator to change a field a condition states after Hamlet has set it, and a voice that is right changes the setting rather than the operator. Rejected: leaving the band rule as it stood; asking the owner which he wants. Recorded by work instruction 424 task 0, which named it HM-DEC-176; that id was taken, so it is HM-DEC-177. | The CW condition turned the preamp off across the low bands where Icom specifies it on, and the app set the preamp and then told Tim it should be otherwise. | HM-DEC-177 |
| 2026-09-24 | **A floor counts characters above a stated span bar** (R71 in `PHASE_PLAN.md`, criteria 3.6 and 3.7). A floor counts only named characters whose span is at or above a stated bar, chosen from the trace of the stray characters and never from which changes it lets through; all 51 capture rows are re-measured once, in one commit, printing old, above-bar and below-bar counts; a row whose above-bar count falls is a regression, and a row that falls only below the bar is not. Rejected: exempting the floors from 3.6; leaving P17 and closing 3.6 unmet. Recorded by work instruction 421 task 0 as a ruling the owner gave. | A stray E read off one fragment is a named character, so every change that removed junk read as a floor lowered and the stray-letter work could not pass its own guard (P17). | HM-DEC-176 |
| 2026-09-24 | **Entering Morse in any CW-family block is entering CW mode** (R70 in `PHASE_PLAN.md`, criterion 7.7). The CW receiver conditions apply to every block of the CW family, so the `CW DX` and `QRP` blocks state the CW row by `sameAs` lines in `data/bands/mode-receiver-conditions.json` and set the receiver exactly as a `CW` block does. The conditions themselves are unchanged, and a condition marked unconfirmed is still not written. Rejected: leaving those blocks silent and closing 7.5 partial. Recorded by work instruction 420 task 0 as a ruling the owner gave. | 7.030 MHz, where the CW preamp rule says off, is the first hertz of the 40 m QRP block, and a radio left at preamp 1 there stayed at preamp 1 against the row's own text. | HM-DEC-175 |
| 2026-09-24 | **Entering a mode sets the receiver correctly and it stays set** (R67 in `PHASE_PLAN.md`, criterion 7.5). Every condition a mode states is written once when the radio is not already at it and not written when it is; a band rule stated in a condition's text is carried by what is written; exactly one component decides each field, and no other component asks the operator to change a field the setup has just set; a value the operator sets himself is not overwritten by a later tune-in of the same mode (HM-DEC-056); a condition marked unconfirmed is still stated and still not written. What any condition asks for is not changed, and nothing that keys, transmits or sets power is touched. Rejected: widening the earlier RF gain criterion instead of stating the requirement. Recorded by work instruction 419 task 0 as a ruling the owner gave. | Tim at the radio: Hamlet put the preamp on in CW, complained it was not off, and turned it back on after he set it off by hand. | HM-DEC-174 |
| 2026-09-24 | **A reading that moves onto its own adjudicated text has not been damaged** (R66 in `PHASE_PLAN.md`, criterion 3.2). The third test of 3.2 is met when each of the three adjudicated readings is unchanged character for character or changed to exactly its own adjudicated text; any other movement still fails it, and a report invoking the clause prints the reading before and after. Rejected: leaving the test as written; narrowing the relabel until `134712` does not move, which would choose the boundary from a score rather than from a trace. Recorded by work instruction 416 task 0 as a ruling the owner gave. | Unit 415's space-only relabel took all keyed recordings from 217 to 185 edits over 565 and moved no letter, and was taken out only because `cw-2026-08-17-134712` moved from `N4 ` onto HM-DEC-144's `N4L`. | HM-DEC-173 |
| 2026-09-24 | **The RF gain scale is licensed, and nothing carried ever halts the loop** (R65 in `PHASE_PLAN.md`, criterion 6.8). `ReceiverSetup` and `Ic7300Rig.SetSettingAsync` may compare the RF gain condition, 255 on the radio's scale, with its read-back, 100 percent, on one scale, so a gain already at the wanted value is recognized rather than written and filed unconfirmed; the change writes less to the radio, not more, and touches nothing about keying, transmitting or power. A stop 3 is legitimate only when a criterion of the step being worked cannot be met without a ruling on keying, transmit and safety, money, or a product fact; a carried ask, a section 4 question, a parked item or a finding noticed on the way past is parked and the loop goes on. Rejected: leaving the RF gain ask parked and unanswered. Recorded by work instruction 413 task 0 as a ruling the owner gave. | Unit 412 completed its work and the loop halted on an ask it had carried rather than on anything blocking a criterion, the second time in a night a pile item stopped the work. | HM-DEC-172 |
| 2026-09-24 | **Tonight's thirteen captures are the benchmark, and the loop moves rather than halting** (R63 and R64 in `PHASE_PLAN.md`). The captures of 00:39 to 00:46 UTC on 7.052 MHz are banked with a named-character floor and an element floor apiece, measured once at what they produced; the older captures are not retired, since a fixture retires only by ruling; the locked-on run gets inferred keys by differencing consecutive transcripts, ambiguous stretches left unscored. A unit that cannot advance its own criterion reports and hands on, and the arbiter authors the next against a different criterion, the spacing first and then the screen. Tim: *"I don't want to go backwards."* Rejected: retiring older captures; leaving tonePeak as it was; not printing it at all. Recorded by work instruction 412 task 0 as a ruling the owner gave. | The decoder read a whole QSO, 625 characters with 11 unsure, where two days earlier it read nothing, and without it banked a spacing change has nothing to prove it did not cost that read. | HM-DEC-171 |
| 2026-09-23 | **The screen work joins the correctness phase as step 6** (R62 in `PHASE_PLAN.md`), and it depends on nothing, so the arbiter always has a place to route when the CW work stalls. It changes what the operator reads, never what the radio does, and a criterion is met by making a sentence true, never by deleting it. Rejected: a new phase holding both the CW and screen work; the screen in its own phase afterward. Recorded by work instruction 411 task 0 as a ruling the owner gave. | At the radio the RF gain banner said the radio did not confirm a value the radio-state dialog showed read back 24 seconds earlier, and three capture-sidecar sentences contradict their own neighbors: 0.0 in reverse, on the sentences he trusts the app by. | HM-DEC-170 |
| 2026-09-23 | **The phase is *Hamlet reads a CQ call correctly*; the restore phase is archived with 5.1 open.** *CW decodes again* closes with its 29 loop criteria ticked and is archived at `docs/phase-cw-run/`; 5.1, Tim's verdict at the radio, stays his. The new phase scores text for the first time: edit distance against a key over a scored region, every number carried as edits, scored length and whether the key is exact or inferred, with unsure-per-real as the guard (R59 to R61 in `PHASE_PLAN.md`). `PROJECT_CARD.md` changes only by ruling (13.3) and this is the ruling that changes it. Recorded by work instruction 410 task 0 as a ruling the owner gave. | Nothing in the project had ever measured whether the text is right; the first accidental figure, 29 edits on the 17:37 capture against an inferred key, found the letters right and the spaces wrong. | HM-DEC-169 |
| 2026-09-23 | **A CW floor counts named characters, not placeholders; the emission gate comes before the tone tracker.** A row that falls solely because placeholders were suppressed is not a floor lowered; a row whose named count falls is a regression. All 37 capture rows are re-measured once with both numbers printed, the three adjudicated readings the independent check; the gate is repaired first and `CwToneTracker` is open to the unit after under R56, HM-DEC-095 and HM-DEC-127 not overruled. Tim: *"I hate all the false positive garbage."* Recorded by work instruction 408 task 0 as a ruling the owner gave. | Unit 405 turned two reds green and threw both changes away because the floors counted placeholders as characters. | HM-DEC-168 |
| 2026-09-22 | **The CW phase, *CW decodes again*, is the phase in force; the hardening phase is archived with 5.1 Tim's.** Six steps: the break measured and named, the engine's CW code restored to the last commit that read, a CW read guard on the carry-forward list, the inherited reds repaired or retired with reasons, the August rework re-applied one piece at a time on numbers, and Tim at the radio; shaped by R47 to R52 in `PHASE_PLAN.md`. Recorded by work instruction 391 task 0 as a ruling the owner gave. | The CW decoder read on the air on 2026-08-25 and reads nothing now; its floors have been red since 2026-08-31 and unrun since 2026-09-05. | HM-DEC-167 |
| 2026-09-20 | **The Olivia phase is archived at 38 of 40, and the hardening phase, *Hamlet holds what it has*, is the phase in force from today.** Its index row was added by work instruction 537; the ruling is in `DECISIONS.md`. | See `DECISIONS.md`. | HM-DEC-166 |
| 2026-09-19 | **No unit is complete, whatever its own criteria say, if a mode that reached the air before it does not reach the air after it, or a mode that read the air before it reads less; the judge marks it partial at best, and the next unit's first task is the repair before any new criterion** (Tim, set just below the prime directive: *"We can't break data modes that already work. FT8 and FT4 were solid. Now they're broken. Breaking something and claiming success is not success."*). Enforced by a send guard and a read guard for every working mode on `docs/carry-forward-tests.txt`, run before and after every unit. Recorded by work instruction 362 task 3 as a ruling the owner gave. | Two FT8 sends stopped after read-back on a build whose units all reported success. | HM-DEC-165 |
| 2026-09-14 | **The phase is "Hamlet works Olivia the way it works PSK31", set 2026-09-14, seven steps numbered 0 to 6** (Tim, after an interview with the web thread before five days away; R27 to R31 in `PHASE_PLAN.md`), **PSK31 tabled after unit 357, superseding HM-DEC-163's screen phase**, which is archived in `docs/phase-screen-run/` with step 3 open. `PROJECT_CARD.md` changes only by ruling (13.3) and this is the ruling that changes it. Recorded by work instruction 358, the phase's seed unit, under 12.1 as a ruling the owner gave. | His interview, recorded rather than reasoned for him. | HM-DEC-164 |
| 2026-09-12 | **The phase is "The screen, done right", set 2026-09-12, four steps numbered 0 to 3, on the approved mockup `assets/main-screen-mockup.png`** (Tim, on unit 334's window: *"Mock up what Hamlet main screen will look like if you do this right."*), **superseding HM-DEC-162's maintenance phase**, which is archived in `docs/phase-maintenance-run/` with steps 0 and 1 done and step 2 partial. The mockup is the ruling; R26 states its outcomes and prescribes no mechanism. `PROJECT_CARD.md` changes only by ruling (13.3) and this is the ruling that changes it. Recorded by work instruction 337, the phase's seed unit, under 12.1 as a ruling the owner gave. | His picture, recorded rather than reasoned for him. | HM-DEC-163 |
| 2026-09-12 | **The phase is "The screen says what is true and looks like someone meant it", set 2026-09-12, a maintenance phase of four steps numbered 0 to 3** (Tim: *"do the cleanup stuff I've been talking about. We're calling this a maintenance phase"*), **superseding HM-DEC-161's PSK31 phase**, which is archived in `docs/phase-psk31-run/` with its step 6 open, to be closed by him at the radio. `PROJECT_CARD.md` changes only by ruling (13.3) and this is the ruling that changes it. Recorded by work instruction 334, the phase's seed unit, under 12.1 as a ruling the owner gave. | His words, recorded rather than reasoned for him. | HM-DEC-162 |
| 2026-09-11 | **The phase is "Hamlet works PSK31 the way it works FT8", set 2026-09-11, seven steps numbered 0 to 6** (Tim: *"let's finish implementing PSK31"*), **superseding HM-DEC-160's FT4 phase**, closed at his word the same day (*"FT8 and FT4 seem pretty solid"*). `PROJECT_CARD.md` changes only by ruling (13.3) and this is the ruling that changes it. Recorded by work instruction 315, the phase's seed unit, under 12.1 as a ruling the owner gave; the FT4 phase's run files are kept in `docs/phase-ft4-run/`. | His words, recorded rather than reasoned for him. | HM-DEC-161 |
| 2026-09-08 | **`PHASE_PLAN.md` is approved: the phase is "FT4 works exactly the way FT8 does", set 2026-09-08, seven steps numbered 0 to 6.** `PROJECT_CARD.md` changes only by ruling (13.3) and this is the ruling that changes it. The phase it replaces closed with Hamlet transmitting on a live antenna and the operator logging his first contacts; **FT4 has been a button that does nothing since work instruction 037**, and a mode strip offering four modes and answering for one asserts something untrue (HM-DEC-092). **Anything FT8 does that FT4 does not is a gap to be named**, not a line a session may quietly draw. **And where FT4 lives follows what upstream does, read rather than assumed** -- the port carries it if `ft8_lib` does, and a sibling carries it otherwise, because `Ft8Sharp`'s whole value is that it cannot drift from upstream and that byte-fidelity is the instrument every measurement of the sensitivity phase leaned on. **Deciding the home in the plan was rejected** as a preference dressed as a ruling. | A button that does nothing is a promise the screen keeps making and the application keeps breaking. | HM-DEC-160 |
| 2026-09-07 | **The tooltip says `He`, and the no-gendered-pronoun rule comes out of `Ft8Vocabulary` rather than gaining an exception.** Unit 251 wrote the rule into that file’s own remarks; unit 271 followed it, wrote *they*, and raised the conflict as an ask rather than choosing. He ruled `he`. **The rule is removed rather than excepted, and that half is not about pronouns at all**: a file that states a rule its own code breaks is worse than either answer, because the next session reads the rule, believes it, and reinstates it from habit. **What it costs was weighed and accepted** — an FT8 callsign belongs to a real operator whose gender Hamlet cannot know, so the wording will sometimes be wrong about a real person; what reduces the cost is that the station is always named first, so the pronoun stands in for a callsign the reader already has. **Rewording every sentence to avoid a pronoun was not offered to him**: it is achievable and it makes each sentence stiffer than §0.7 asks for, and he was asked a plain question and gave a plain answer. | One of the two had to go, and the code is what he ruled on. | HM-DEC-159 |
| 2026-09-07 | **The send phase is re-cut: the same phase, "Hamlet works stations on the air", with steps 0, A, B, C, D and E.** The cut of 2026-09-06 that HM-DEC-157 approved is archived at `docs/phase-send-run/` and superseded. `PHASE_SET` moves and the phase name does not, because the phase has not changed — only its steps have. **Four steps sat `partial` for eight units because each held a criterion no bench machine could satisfy**, which was a defect in the plan and not in the work: the stop button was proved with 8.4 seconds of audio off the air and the card quiet 20 ms later, the whole chain was composed, played, captured and decoded as the same text 3 of 3, a whole exchange was walked through the application, and transmit level went from full scale to -12.04 dBFS with a control and a readout — and none of it closed anything. | A step that cannot close on a bench is a step written for the wrong room. | HM-DEC-158 |
| 2026-09-06 | **`PHASE_PLAN.md` is approved: the phase is "Hamlet works stations on the air", set 2026-09-06, seven steps.** `PROJECT_CARD.md` changes only by ruling (§13.3) and this is the ruling that changes it. The phase it replaces closed with a decoder reading **252 of 306 trials at -21 dB against the port’s 13, zero wrong** — on a screen with no way to answer anybody. **One click, one message**, approved with the plan: Hamlet transmits because the operator clicked, and never sequences, decides, or continues a contact on its own. | A decoder that cannot answer is a receiver, and he wanted a station. | HM-DEC-157 |
| 2026-09-06 | **Tim operates a licensed station on an antenna and Hamlet transmits on the air. HM-DEC-008 and HM-DEC-098 are withdrawn in full.** **The dummy load was never a safety property of the software** — it stood in for a question the licence on the wall answers: is the person running this allowed to put this signal on this frequency? He holds a General class licence, the bands are ones he is licensed for, the privileges gate is already in the application, and the antenna is up. **It is not a stage, not a fallback, and not to be referenced**: no unit reintroduces it, proposes it as an intermediate step, treats its absence as a risk to mitigate, or substitutes a compensating control — no confirmation dialog, no power cap, no test mode — because each of those is the same requirement wearing a different hat. **What becomes load-bearing instead**: the same-thread no-await abort on every keying path, and one operator action for one transmission. | A requirement that answers a question nobody is asking buys nothing and costs the evenings. | HM-DEC-156 |
| 2026-09-05 | **A unit runs no test suite. It may run only the test it constructs in that work instruction, filtered by exact name, in the foreground, with a stated timeout, and it never backgrounds a command and polls for it.** **The cause is three dead sessions in one day**, killed by the watchdog at `01:32`, `12:02` and `13:09` on 2026-09-05, every one sitting in an `until grep … sleep 15` loop with a 900,000 ms timeout. **The watchdog fires after twelve minutes with no status write. The suite was incidental; the poll was fatal.** Between 33 and 76 minutes of unattended time went each night to nothing. **The second cause is that the suites had stopped being affordable and nobody had said so**: `Ft8Sharp.Tests` is 610 tests and about fourteen minutes, and `Hamlet.RadioEngine.Tests` is 2,281 discovered and **has never once completed a whole-project run** — four consecutive reports carried no total for it, because the console logs here are UTF-16 and a filter reading them as UTF-8 reports zero. | A suite nobody can finish guards nothing, and a poll nobody survives guards less. | HM-DEC-155 |
| 2026-09-05 | **The phase is *Everything this project has built reaches the operator’s screen, and the decoder is taken as far as it will go*.** **The phase it replaces built a better decoder and none of it ever ran on a radio**: `Ft8Sharp.Deep` reads 33 of 306 at -21 dB against the port’s 13, and at the centre of a waterfall cell — where a real station lands, because nothing on 14.074 arranges itself on an analysis grid — the port reads 0 of 306 and Deep reads 3, all with zero wrong. **Hamlet called the port.** Seven steps and not one wired the sibling in; the gains were real, measured, and invisible. **And it constrains every unit: a unit runs the gate set, the channels it touched, and nothing else**, and may not add a test without naming the breakage it would have caught. | A measured gain nobody can see is indistinguishable from none. | HM-DEC-154 |
| 2026-09-04 | **The phase is *Hamlet reads FT8 as well as the best decoder there is, and then reads it further*.** **The whole phase in one number**: the 50 per cent decode crossing sits near **-19.5 dB** against a published **-21**, measured over 306 trials a rung with the decibel axis checked against a second instrument sharing no line of code and agreeing to 0.0098 dB. **The 1.5 dB shortfall belongs to the receiver and no single stage holds it** — oracle alignment, unquantised magnitudes, physics-derived ratios and four times the iteration bound each land inside the as-is interval. At -21 dB the hard decisions carry about **31 bit errors** against a code that recovers to zero at 17: **the demodulator is sound and belief propagation gives up while the answer is still reachable.** **The seam is split and it constrains every unit**: `Ft8Sharp` stays a faithful MIT port and nothing in the phase changes a line of it, while improvements live in `Ft8Sharp.Deep`, GPL-3.0. | A port that cannot drift is what makes a gain a gain against a fixed reference. | HM-DEC-153 |
| 2026-08-31 | **The library carries its own version**, amending HM-DEC-063 for `Ft8Sharp` alone. `Directory.Build.props` injects `AssemblyVersion`, `AssemblyInformationalVersion` and `BuildStampUtc` into every project, so `Ft8Sharp.dll` was compiling as version 1.12.8 of Hamlet, carrying Hamlet's git commit. **An extracted `Ft8Sharp` would publish itself as a version of a program it has never heard of**, and the boundary test cannot see it — that test walks assembly references and an injected attribute is not one. **`src/Ft8Sharp/` gets its own `Directory.Build.props` that does not inherit**, with its own version. Recorded in `porting-notes.md` so it reads as deliberate. HM-DEC-063 exists so the tree has one answer to *what version is this app*. `Ft8Sharp` is not the app — it is a separate work product with its own licence, its own boundary and an intended life outside this repository. **A second version number there is the same reasoning that gave it its own `LICENSE`, not drift.** | One version number per work product, and the library is a second work product. | HM-DEC-152 |
| 2026-08-31 | **What *whole suite green* means here.** The tree carries an inherited CW ratchet at 18 of 38 red. This phase did not create it and does not own it. Read strictly, *whole Hamlet suite green* would mean **no step in this phase could ever close**, however good the FT8 work — which was a defect in this plan's first draft, not a real gate. **The criterion is: no new red, and the inherited failing set unchanged.** The report **names the failing set and counts it**, not the count alone — a count alone lets a swap hide, where one inherited red goes green and one green goes red and the total matches. **It is not a licence to leave the CW reds alone forever** — it says only that fixing them is not this phase's work. | A gate nothing can ever pass is not a gate, it is a wall, and a count with no names hides a swap. | HM-DEC-151 |
| 2026-08-21 | **The minor version is the phase and the patch is the work unit within it, superseding HM-DEC-063 on what minor and patch mean. Major is unchanged and the number still lives in `Directory.Build.props` alone.** A phase bumps the minor and resets the patch to zero; each work unit inside that phase bumps the patch. **The old scheme graded the kind of change and this one counts the work**, which is what the project actually has: 063 asked whether a release adds a capability the operator can see, and a phase of pure repair would then sit at the same minor as the phase before it while five units had shipped. **`CHANGELOG.md` already carries what kind of change each ruling was** (HM-DEC-063), so nothing is lost by the version no longer saying it. **The minor is the phase number and there is no second copy of it**: `PROJECT_STATUS.md`'s `PHASE` field and the minor cannot drift because they are the same number read from one place. **A session reads the current version from `Directory.Build.props` rather than being told it**, bumps the patch, and reports what it moved from and to; **being told the number in an order was rejected** as a second site that drifts the first time an order is written from a stale copy. | A version that grades itself needs a judgement every release; a version that counts needs a reading. | HM-DEC-150 |
| 2026-08-21 | **Mode-follow writes the mode and nothing else and says so on screen, and the evidence that the operator is working Morse is a character actually read or a dial inside a CW segment, never the decoder merely being switched on.** Tuning to 14.243 MHz, the phone portion of 20 metres, left the radio in CW, and it had been dead since 2026-08-18. **The write was attempted and refused**: both tuning paths reached the scheduler and `Decide` declined, because the guard added that day asked `IsDecoding || IsInsideCwSegment` and `IsDecoding` is true from the moment the decoder starts listening until it stops. So `workingCw` was permanently true and **every target that was not CW was refused, forever**. **The guard is right and stays** — that day mode-follow wrote USB-D over and over while he sat on CW main street with a signal decoding, and the send controls refused for sixty-six seconds — **what was wrong was the evidence, not the rule**. Half a minute since a character, and the clock is not seeded when listening starts. HM-OPEN-041's snap-back memory is untouched, only the mode is written, and a sweep of the follow path asserts it. | A guard fed evidence that is always true is not a guard, it is an off switch nobody knew they had thrown. | HM-DEC-149 |
| 2026-08-21 | **Hamlet shows the receive path's own settings and says what they mean, and does not write them; where it can name the control standing between the operator and a readable signal, it does.** On 20 metres in daylight at S9 with nothing readable, the sidecar carried `Overflow: overloading`, `Preamp: preamp 1` and `RfGain: 100%` — **Hamlet was reading the overflow flag four times a second and showing him none of it**, and he found the answer in a text file the next day. The front end was compressing the whole passband: 16 to 17 dB of swing at every pitch from 450 to 700 Hz where a real station gives 22 to 24 at one. **The ear takes rhythm out of a compressed mess and the decoder, which measures amplitude, cannot** — so the decoder was right to read nothing and a switch on the front of the radio was the fault. **A diagnosis is not help**: the message names **P.AMP/ATT**, and mentions the attenuator only once the preamp is already off. **Read only**, because a write is still the app changing his radio underneath him (HM-DEC-056); a later unit may offer a button he presses. **A value never read says so**, and **`RfGain` is not on the panel at all** until its 100-per-cent reading is explained — the leading explanation being that the RF/SQL knob is configured as squelch only (`1A 05 0025`), which Hamlet can write and cannot read. | Something the app knows and does not say is the same defect as a decode with no signal behind it. | HM-DEC-148 |
| 2026-08-21 | **Hamlet suspends decoding while the radio is transmitting, takes that state from the radio and never from the audio, and never lets sent text enter the received stream.** The operator keyed by hand and the terminal filled with his own sending, with nothing on screen to say so: break-in is `full`, so the receiver opens between elements and the sidetone arrives chopped by transmit-receive switching and decodes as a page of isolated letters. **The decoder was behaving correctly on input it should never have been given.** The subtler half is what makes it a ruling: with CW transmit built, Hamlet would decode its own sent text back and an operator could read his own callsign returning and believe somebody answered. **The state is CI-V `1C 00`**, read four times a second for months, displayed correctly on the diagnostics screen for months, and consumed by nothing. **Suspension is immediate and resumption waits half a second**, asymmetric on purpose, and the figure is measured against two poll intervals and `CwTransmitGuard`'s twenty-four milliseconds of transmit-receive hang rather than against break-in, which at tens of milliseconds the poll cannot see at all. **Not knowing is not transmitting**, because a decoder silenced by a quiet link is a band that reads as empty. **Nothing is held and released later**; the audio is dropped before a decoder sees it. | A confident wrong answer with the operator's own hand on the key is the one this application is least able to survive. | HM-DEC-147 |
| 2026-08-20 | **HM-DEC-119's mark-length figures hold at a hundred milliseconds and do not hold below it.** Supersedes it on that point and on nothing else. Measured on generated audio with no noise and a dit known to the millisecond: a true 100 reads 102.8, 101.4 and 102.6 across three fixtures, **a true 48 reads 45.3 and a true 56 reads 48.9**. **The dahs are long by nought to two per cent at every length**, so it is short marks specifically, and the loss is not a fixed number of milliseconds either. **The de-glitch is cleared**: bypassed by clamping the vote window to one measurement the error gets *worse*, `farnsworth-heavy` going -13% to -19% and `fast-easy` -6% to -12%, so `ShortestVote` stays at 5 on evidence rather than on a park. **Why the correction matters more than the figure**: 119 was measured at one speed and generalised to every speed, and that generalisation was the whole argument for `Refine`'s averaging — a mark long and the next gap short by the same amount cancel. At 56 ms the mark reads short and the gap reads true, so there is nothing to cancel. **What does not follow**: the mechanism is unnamed, and the analysis window is narrower where the error is worse, so a rounded top does not explain it. | A ruling right about the audio it was taken from and wrong about the rest is the most expensive kind, because everything downstream cites it rather than re-measuring. | HM-DEC-146 |
| 2026-08-20 | **`cw-2026-08-17-013347` holds a station and its callsign is `VA3VRR`.** The second adjudicated ground truth here, and the first that is not `N4L`. **The evidence is the gate's own elements, cut by their own means**: forty-one elements from 22.55 s, marks split at 187 ms and gaps at 112 ms, giving `...-` `.-` `...--` `...-` `.-.` `.-.` — V, A, 3, V, R, R. Dit 100.4 ms, dah 274.3, ratio 2.73, element gap 73.3, character gap 150.0: about twelve words a minute, Farnsworth in HM-DEC-115's manner. **It is not taken from the decoder's reading**, which emits `VA3VRR` here with one character at low confidence, and that is precisely why an unchecked decode is not ground truth. **The leading silence is excluded and it matters**: left in, the 325 ms quiet before the station drags the long-gap centre to 209 ms and nothing divides into characters at all. **Why a second one is worth a session**: `N4L` has been the only one for five sessions, and this is a different fist — 2.73 dits to the dah where `N4L` sends 4.24, 100 ms to the dit where `N4L` sends 56. | A rule fitted to one recording has nowhere to be wrong, and a rule with nowhere to be wrong is not falsifiable. | HM-DEC-145 |
| 2026-08-20 | **`cw-2026-08-17-134712` holds a station, not a carrier, and its callsign is `N4L`.** Supersedes HM-DEC-095 on that one finding and on nothing else. **The evidence is the decoder's own elements, read by hand**: between 21.45 s and 23.01 s the gate produces `225 30 55 | 180 | 55 40 55 40 60 40 55 30 245 | 150 | 60 25 245 40 55 40 55`, which cut at the midpoint of its own two means is `-.` `....-` `.-..` — N, 4, L. Dit 56.3 ms, dah 238.3, ratio 4.24, element gap 35.6, character gap 165.0: about twenty-two words a minute with a heavy fist and the Farnsworth spacing HM-DEC-115 measured elsewhere. **A carrier cannot produce that**, and all three instruments now agree — the keying meter scored it 0.37 at 500 Hz with a 54 ms element, the gate reads 55 and 235 in the same stretch, and the elements spell a callsign. **What it cost to have this wrong**: three sessions chased a real decode failure while a ruling said the audio held no station, and one was blocked outright by `ACarrierNeverConvincesTheTrackerItIsAStation`, which reads this file by name and made any change that noticed the station fail the suite. **What does not follow**: how the survey tells keying from a carrier is HM-OPEN-054 and stays parked, and the rest of the transcript is still Tim's ear. | A ruling that is wrong about a fixture is worse than no ruling, because the tests built on it turn the error into a wall. | HM-DEC-144 |
| 2026-08-19 | **The settled pass judges for itself whether somebody is keying, from the marks it has already extracted, rather than asking the tone survey.** Closes HM-OPEN-051; HM-DEC-095's guard is not weakened and its carrier case is the condition on this shipping at all. **The verdict was answering a different question at the wrong cadence**: `KeyingRecently` is a six-survey counter over half-second surveys, so it goes false three seconds after the survey last saw keying, and the survey needs enough marks in three seconds to see two clusters. On a fixture of twenty-seven characters across thirty-two seconds the protection expired **while the station was still sending**, with 0.7 s of trailing silence identical to a fixture that stayed protected. **The pass that reads the marks is the one that knows** — it holds the structure directly where the survey infers it from raw energy, and a carrier has energy and no structure. **Lengthening the protection was rejected** as trading against the carrier guard by exactly the amount added; **exempting the final drain was rejected** as repairing the end of a recording while a live contact still stops mid-exchange. | A slow sender leaving big gaps is exactly who a newcomer works, and the end of a message is where the callsign is. | HM-DEC-143 |
| 2026-08-19 | **When the sender leaves too few word gaps to form a third class, the settled pass emits the characters it read, unspaced, and says on the transcript that word spacing was not measured.** Closes HM-OPEN-048 and **narrows HM-DEC-115 to the case it was ruled for**, overturning none of it. **What is there is not a guess**: eighty gaps clustered from the sender's own keying, a clock fitted at a hundred milliseconds, two of three classes populated, and the word class missing because he sent a callsign without spaces — a fact about his sending rather than a failure to measure it. **The current behavior is the one that fails §0.0**: 258 windows read successfully on a fixture the reference reads at 100% and the transcript is empty, and an empty box says nothing was sent. A ham reads `CQCQDEW4AWHK`; nobody reads a blank. **Clustering two heaps and calling the wider class a word gap was rejected** as placing spaces nobody measured, which is the guess 115 forbids, and the sentence on screen is load-bearing rather than a caveat. **Measured before it ships**: two classes must still separate element from character gaps, or a callsign runs together and reads as confident nonsense, and then none of it ships. | An empty transcript is a belief formed from the screen that is not true, and it is today's behavior rather than a risk of changing it. | HM-DEC-142 |
| 2026-08-19 | **The outstanding-asks queue lists questions handed back for a ruling in a session report, and nothing else.** It settles the boundary HM-DEC-139 left open on its first use and amends nothing. **An ask in a report has no other home**: `OUTPUT.md` is overwritten by the next session, so a question raised there and unanswered that evening ceases to exist, which is the failure 139 was written for and is specific to that channel. An entry in `OPEN_ISSUES.md` already has an id, an owner, a status and a date and is swept whenever the file is opened. **And the queue has to stay short enough to be read** — folding in twenty-odd items that want a capture file or a manual page rather than a judgment makes the four real questions harder to find than before, which is the same failure by a longer route. **Splitting it by what unblocks each item was also rejected** and is the better shape if it grows, since two of today's four wait on an evening at the bench rather than on Tim; at four items that is machinery for its own sake. **What would reopen it**: the premise is that `OPEN_ISSUES.md` is genuinely swept, and HM-OPEN-007 has sat unruled since 2026-08-14. | A queue nobody reads is the same failure as a queue that does not exist. | HM-DEC-140 |
| 2026-08-19 | **Every session report carries a heading for asks still outstanding, and every work order carries the same list inbound; a report or an order without it is defective and is redone.** Closes HM-OPEN-044 and supersedes nothing — HM-DEC-106's four sections stand and this is a standing heading within the fourth. **An ask nobody answered looks exactly like an ask nobody made**: `099de5a` changed the frequency's cadence and asked for the ruling in its own section four, correctly and completely, and three sessions inherited the change as settled while one withdrew a draft of that same ruling with the code already in the tree. What made it invisible was not carelessness but that a section four is read once, on one evening, and then the conversation moves. **So the queue carries itself forward rather than being remembered**, each ask with the date it was first made, what it waits on and where its change already sits, carried verbatim until ruled and dropped by the report that records the ruling. **The heading appears even when the queue is empty and says so**, because an absent heading and an empty queue are the same sight. **The marker at the site was deferred rather than rejected** as the stronger answer that needs a convention and a test, and **refusing to ship without the ruling was rejected on a measured cost**: it would have held the display fix for two more evenings. | A queue that is visible is worth more than a gate that is closed. | HM-DEC-139 |
| 2026-08-19 | **The frequency is read on the live poll and stays there, superseding HM-DEC-109 on this field's cadence and setting aside HM-DEC-050's exemption for it.** The rest of that ruling stands; what is set aside is one exemption granted in favour of something that is not happening. **The premise was false and nobody had measured it**: the frequency was exempt because the radio broadcasts it, and on the operator's own radio 5,499 frames arrived in sixty-one seconds with `inboundTransceive` zero, `radioIsBroadcasting` false. Asking is not the more stale option, it is the only one. **The cost was measured rather than feared** — six bytes out and eleven back, under seventy bytes a second on a cable moving eleven thousand. **Reverting to the session sweep was rejected**, because that sweep is what turned the snap-back into thirty seconds of wrong display instead of one poll, and a cadence chosen so the next such fault lasts thirty seconds is choosing badly on purpose; **a conditional cadence was rejected** as a second mechanism resting on the push that proved unreliable here. | The code shipped in `099de5a` with the ruling asked for and never given, and a decision not in the record is not made. | HM-DEC-138 |
| 2026-08-19 | **The status-write instruction lives in `CLAUDE.md` and in every Claude Code work order, and an order delivered without it is defective and is redone. A session writes the status whether or not its order says so.** HM-DEC-132's triggers and fields are unchanged. **The rule was never the problem**: §13.2 has carried five triggers since that ruling and consecutive sessions did not apply them, one saying so in its own report — read, and not applied, with two phase boundaries crossed without a write. A correct rule that nothing carries is indistinguishable from no rule, and the panel showed a working project as dead. **Two channels because neither has held alone**: this file is read once and forgotten across the hour-long phase the ten-minute write exists for, and a prompt written in a hurry loses the line. **A missing line is a defect rather than an oversight**, on HM-DEC-099's precedent, because the chat side cannot write to disk and the instruction it hands over is the only thing it can be held to. | A rule nothing carries into the session is the same as no rule, and it had already failed three times running. | HM-DEC-137 |
| 2026-08-18 | **A Claude Code work order is delivered as `WORK_INSTRUCTIONS.md` at the repository root, and the pasted prompt says only which project it is and to read that file and execute it.** Amends HM-DEC-100 on what the prompt contains and supersedes nothing. **This is HM-DEC-106 pointed the other way**: that ruling moved the report into `OUTPUT.md` because a report read off a photograph is read less carefully, and the inbound half had the same defect unnamed — a pasted order is retyped, truncated by the buffer, cannot be diffed or committed, and is gone when the window closes. **The gate is in both places and that is not belt and braces**: a one-line prompt in the wrong repository would read that project's order and find a gate agreeing with itself all the way down, so prompt, file and `PROJECT_CARD.md` are all checked and any disagreement stops the session. **It carries its issue date** because a file at a fixed path can be read twice, and one older than `OUTPUT.md` is work already done. It is committed, so the order that produced a commit sits beside it. | Work comes in through one file and goes back out through the other, both at the root, both in the tree the session is changing. | HM-DEC-135 |
| 2026-08-18 | **A return to a place already in the recent list is noted on the entry that is there, and the operator can remove any entry by hand. HM-DEC-072's two hundred hertz stands unamended.** Two visits a hundred hertz apart read as two entries, and a hundred hertz is well inside the two hundred that ruling already calls one place, so **widening the figure was rejected**: five hundred would fold the same pair and would break the deliberate link to `SpotIdentity.FrequencyBucketHz` that keeps two numbers meaning near enough from drifting apart. A second visit is a fact about the entry, which is the same shape as 072's rule that the newest visit's identification wins including when it is empty. **And a list the operator did not curate is one he must be able to take things out of** — ten places kept automatically on a dwell nobody set and nobody can see — per entry and whole. Removal is not a correction: a place visited again afterward returns as a new entry counting from one. | The near duplicates were never the tolerance, and a number changed to hide a behavior nobody has measured is the wrong repair. | HM-DEC-134 |
| 2026-08-18 | **§13 gains a HAZARD line, and the ratings stay in §4 rather than being copied beside it.** The annunciator's card is five standing lines with no room for either (HM-DEC-132), and **a session that learned where the repository is without learning that it can put a hundred watts on somebody else's frequency has learned the wrong half** — so the hazard is restated in the file every session reads automatically, ruling nothing that §0.2 and §0.2.1 do not already rule. **The ratings are deliberately not restated**: §4 carries the thirty-character keyer message, the 300–900 Hz pitch range, the `94h` address and the filter index, each page-cited to Full Manual `A7292-4EX-6`, and a second copy is a second thing to drift (§0) — this table already spanned three printings once and that seam produced two defects. **And the power output is the one rating this file does not carry, so it is marked rather than supplied** (HM-OPEN-038): §4 names no wattage and cites no page for one, because HM-DEC-074 and HM-DEC-082 have Hamlet report power as a percentage of range and never as a wattage, so the application never needed the figure. | A hazard line is the worst possible place to introduce this project's first uncited number. | HM-DEC-133 |
| 2026-08-18 | **The project reports status to the panel per `ANNUNCIATOR.md`, and §13 carries the six status fields and the write triggers inline. Supersedes HM-DEC-131 on the triggers and on the shape of both files.** The panel reads `PROJECT_CARD.md` and `PROJECT_STATUS.md` from every repository and shows them on one screen, and **it only knows what a session last wrote** — a project whose sessions never write reads as dead while it is working. The card drops to five standing lines and the status file to six volatile ones, because a reader that takes the leading run of `KEY: value` lines cannot use fields it was not built for, and sixteen fields written for a protocol that never arrived are sixteen chances to disagree with a panel about what `STATE` means. **The ten-minute write while executing is the substantive change**: HM-DEC-131 said at each state transition and at no other time, which is right for a record and wrong for a panel, because a phase here can run an hour and **a long phase and a dead session look identical** without a heartbeat inside it. §13 sits in this file rather than only in the companion because this file is read automatically and a companion is read only if something points at it. | A session that ran an hour with tests going green behind a panel showing blocked, because nothing in that tree told it to write. | HM-DEC-132 |
| 2026-08-18 | **The project maintains `PROJECT_CARD.md` and `PROJECT_STATUS.md` at the repository root, and every session writes the status file at each state transition and at no other time.** The card holds what is true between sessions — the repository path and remote, the trunk, the branch policy, the build, test and run commands, the ratings that may never be inferred, and what this software can do to the physical world; the status file holds what is true only right now — the state, whose ball it is, the measured counts, and what is being assumed while nobody has ruled. **Everything in both is measured from the tree or quoted from this file**, never composed: the prime directive and its practical test are taken verbatim from §0.0, because a quotation that has been tidied is no longer a quotation. **Writing the status file more often makes it a log**, which is what the telemetry record is for, **and writing it less often makes it a fiction**, which is worse than absent because it looks current. Both name `PROTOCOL: 2`, and that protocol — `STATUS_PROTOCOL.md` — **is not in this repository**: each file says so in its own prose, so the header is read as which protocol it is written against rather than as conformance nobody here can check. | A session's first minutes go on rediscovering what the last one already knew, and a header claiming conformance to an absent document is the same fault as a decode with no signal behind it. | HM-DEC-131 |
| 2026-08-18 | **A message too long for one keyer send stays refused until the seam between two sends has been measured at the bench.** The keyer takes thirty characters in one command 17 message; `CQ CQ DE KC3QIS KC3QIS K` is twenty-four, so this operator's own call fits with six to spare and nothing is blocked meanwhile. `CwMessage.Split` already splits at the spaces, so the machinery exists — **what does not exist is a number.** The second send only goes out when the radio has taken the first, and Hamlet does not know how long the radio holds it, so **the gap in the middle of every round is of unknown length** and a CQ with a ragged pause in it is a worse transmission than a refusal. **Timing the second send from `CwDuration` was rejected for now** as making Hamlet responsible for a gap inside a transmission, which is a smaller version of why host-timed keying is rejected outright; **refusing permanently was rejected** as a ceiling some callsigns cannot get under. Measured at the bench, then ruled. | The choice between refusing and splitting should be made on a number, and the number costs five minutes of an evening that is happening anyway. | HM-DEC-130 |
| 2026-08-18 | **HM-DEC-114's bar does not apply to `prosigns-easy`, and the cold-start bin choice becomes its own work order.** The bar was ruled for *a loud clean signal read wrongly*; this fixture's first character arrives at 7.44 seconds on a message running about four and a half, so its opening is gone before the detector has found the signal — **a different claim, and one no real station makes**, because a CQ repeats. Every other easy-tier fixture is given a `VVV` run-up for exactly this (HM-DEC-103) and **this one cannot take it**: with the run-up in front the tracker settles at 675 hertz on a fixture sitting at 615 and emits nothing at all — the third sighting of the survey choosing a bin that holds no station, which HM-DEC-127's floor does not reach because nothing is confirmed yet when it happens. **Editing the fixture was rejected** as the move §12.5 exists to stop a session making alone, and it would leave the survey defect untouched; **fixing the cold start inside this order was rejected** because squeezing a real on-air defect in to turn a test green is how it gets done badly. HM-OPEN-033 is scheduled rather than closed. | Two questions have been conflated for two sessions: what a fixture asserts, and what the survey does from cold. | HM-DEC-129 |
| 2026-08-18 | **HM-DEC-116 is superseded: its premise dissolved when the streaming estimator began reading the shared gap fitter, and on the evidence the answer is no.** The ruling said the streaming pass adopts the settled pass's classes *and uses dit multiples only until those classes exist*; the second clause was true when ruled and stopped being true the session the estimator gave up its own two-way classifier for `CwGapFit`. **The choice it was making no longer exists** — not fitted classes against dit multiples, but the settled pass's global fit against the streaming pass's own local one, which nobody has ruled on. Measured on top of HM-DEC-123: **the full form costs a real capture**, streaming on `cw-2026-08-17-013347` falling from `VA3VRR` to placeholders and the two-station settled text from `L DE W1XYZ K` to `ATD■VTXYZ`, buying one synthetic looping training signal (HM-DEC-091 decides that); **the narrow form never fires**, leaving every recording unchanged character for character because wherever the settled pass has classes the streaming pass already has its own. HM-DEC-121's blocking condition was met and answered — adoption now produces three moves and one follow, identical to adoption off. **If the two fitters ever diverge, the live question is which fit is better, and today it is the streaming pass's own.** | A ratified ruling absent from the tree is the state the record likes least, and one waiting on a condition already met is how an unexamined convention survives. | HM-DEC-128 |
| 2026-08-18 | **A confirmed station is not abandoned for a candidate far below it, and `ASignalAtTheWrongPitchIsStillFound` gets a band in it.** The survey's bin choice is behind three failures: the tracker leaves a 400 Hz station for 575 and loses the `CQ`; `prosigns-easy` with a run-up settles at 675 on a fixture sitting at 615 and emits nothing; the two-station recording takes three moves from cold. In the first the chosen bin carries **the same dit and the same dah as the station being read, thirty-five decibels quieter, clustering three times more cleanly** — separation 30.8 against 8.7. It is the station's own image. HM-DEC-095 settled that a note is chosen by how it is keyed and never by how loud it is, which was about **which signal to read on an empty-handed survey**; it never settled **whether a candidate may take the tracker away from a station already confirmed**. That is a different question and the answer is not "prefer the louder" but "do not abandon what you have for something far below it". **The fixture is separately wrong**: it generates audio with no noise at all, so the image is a hard-limited replica with nothing to bury it, and every other fixture under `tests/fixtures/cw/receiver` was rebuilt with a shaped band for exactly this reason (HM-OPEN-018) while this one was missed. Giving it a band **changes what it asserts** — from found at 400 Hz in silence to found at 400 Hz in a band — **and the second is the better test**. | A survey that can be fooled by a station's own image is not measuring the band, it is measuring the fixture's silence. | HM-DEC-127 |
| 2026-08-18 | **HM-OPEN-026 is closed: `cw-2026-08-18-003758` is unobtainable and the entry reopens if the file appears.** Asked across four sessions without the file arriving, and a sweep of the tree confirms **nothing in the fixture set names it** — no test, no sidecar, no catalogue entry, no assertion — so no fixture rests on absent evidence and the question had no work behind it. **The cost is real and is why it was not a session's to close**: it is the recording on which Hamlet read `DE AA4MP/4 QNIK` correctly with independent confirmation, and **this suite has no regression test for a success at all** — every ratchet it holds is a ratchet on a failure getting less bad, so nothing in it can tell a repair from a coincidence. Leaving it open a fifth time was rejected as producing a paragraph a session and no decision. | A question nobody can act on is not an open issue, it is furniture. | HM-DEC-126 |
| 2026-08-18 | **HM-DEC-122 is superseded and unbuilt: the window that yields the cleanest clock is not the window that reads the signal best, and on real audio those are different windows.** Two parallel acquisition candidates were built exactly as ruled and did not survive their own measurement. **Taking the first answer meets the acceptance and invents characters** — the candidates name 325, 550 and 725 hertz for a signal at 640 across their first several reads, having never been subject to the tracker's own two-agreeing-surveys rule (HM-DEC-095), and 2.8% of what came back below the refusal floor was never sent where HM-DEC-120 measured zero at every level. **Gating the settle on a confirmed station removes both regressions and every gain with them**, leaving all nine speeds and five ratios identical to the unmodified decoder. **And where it fires in time it costs the bulletin seven characters**: only the twenty millisecond candidate yields a clock there, so the tie-break never runs, while fifty smears a 57 ms dit past the cluster test despite reading better and forty — which the ruling removed from consideration — beats both. **The mechanism is not rebuilt now**, because the fast end it was ruled to buy was delivered by the gap classifier repair instead, 0.63 to 0.88 without touching acquisition. Scoring candidates by their own speed estimator at the tracked pitch is the direction if a measurement later shows a gap; it is a measurement of reading rather than of clustering, and a fluke at 725 hertz cannot fool it. | A ratified ruling absent from the tree is the one state worse than either having it or not, and the premise it rested on — that a short window only costs sensitivity — was measured false. | HM-DEC-125 |
| 2026-08-18 | **The fixture generator's caret is fixed and the prosign fixtures are regenerated through HM-DEC-101's gate, each hold-out adjudicated individually, inside the next work order rather than a session of its own.** Hamlet reads `IR` where `AR` was sent **because the fixture sends `IR`**: `KeyEdges` opens with one unpaired edge at the message start, and the caret's join branch begins by adding a gap edge on the assumption that a mark is in progress to separate from — at the head of a word there is not, so that edge closes a mark that never opened. A phantom hundred-millisecond dit, and **every edge after it on the opposite parity**. `^SK` survives because six elements restore the parity that five break, so an even-length prosign renders and an odd-length one does not, which is why it has looked intermittent. The reference implementation reads `EV` and `IR` too: two independent decoders agree and both are right. §12.5's own pattern, with the decoder blamed for months. `exchange-easy` is re-checked after the fix rather than investigated separately. | The machinery §12.5 protects was exercised as a phase last session and held; the fix is arithmetic whose model predicts all nine edges of `^BT` exactly. | HM-DEC-124 |
| 2026-08-18 | **A retune that refines the pitch of the station being read does not reset the settled window; one that follows a different station does. Its own work order.** Two unrelated investigations converged on one sentence — **one retune decodes and three does not** — a lost callsign when adopted gap classes moved `MidCharacter`, and an unreadable 400 Hz signal found from two hundred hertz away. Neither is about distance: starting three hundred hertz above the signal decodes and one hundred above does not. The cost is paid in one line, `_settled.Reset()` on every switch, which HM-DEC-096 put there because a switch usually does mean somebody else started transmitting. **A fifteen hertz refinement within the current bank and a jump to another operator are not the same event**, and the tracker already knows how far it moved. Stopping the streaming pass's segmentation from gating the tracker was **held rather than shipped**: it is right in principle — a provisional judgement governing a measurement is backwards — but it treats one symptom of a mechanism not yet proven, and if this ruling is the whole story that change would be made for a reason that dissolved. | Two failures, two causes, one line. | HM-DEC-123 |
| 2026-08-18 | **Acquisition runs two analysis windows in parallel, twenty milliseconds and fifty, and keeps whichever yields a valid clock.** HM-DEC-119's commission is answered and **the edges are not the problem**: both are late by thirty to thirty-six milliseconds, which is group delay, identical at both ends, and cancels for a length — what survives is three to seven milliseconds, under one hop, and does not grow as marks shorten. **The window is where the speeds live or die.** The tracker picks it from the speed it currently believes, so told ten words a minute it uses fifty milliseconds, which at thirty is longer than the dit: runs merge and the start error goes from thirty milliseconds to a hundred and seventy. Told twenty-five or more it uses twenty, and both twenty-five and thirty then read better than at the forty it acquires with. **A decoder that has not yet found the speed is running the window least able to find it.** Acquiring short alone was rejected: it trades the weak-and-slow reach that is this project's best-proven capability for speeds it cannot yet read. Iterating from the locked speed was rejected because at thirty there is no lock to iterate from. The selection needs no new judgement — a clean dit-or-dah cluster inside the ratio band is already the test. | The failure is asymmetric: too long merges runs and destroys the signal, too short only costs sensitivity. | HM-DEC-122 |
| 2026-08-18 | **HM-DEC-116 is not live and is blocked on a trace of the coupling between the two passes.** Built exactly as ruled, it meets its own acceptance — the handover test, two-station tone-finding, and the app transcript test all pass — and **it costs the callsign on a real off-air capture**, where the settled pass falls from `VA3VRR` to placeholders. It is a feedback loop rather than a tuning problem: the estimator adopting the settled classes changes state the settled pass reads back, and three narrowings — suppressing null adoption, removing the drop on a lost clock, confining adoption to the boundaries — left it intact while disabling adoption restored the callsign. Net thirteen failures either way, one synthetic test swapped for one real one, and **a real capture outranks a synthetic one** (HM-DEC-091). The settled pass takes one thing from the estimator, the dit hint; if that is the whole coupling the classes can be handed forward without touching what the dit derives from. **Marked blocked rather than left live**, so no future session ships a ruling that breaks a real decode. | A ruling that says do this while doing it breaks a real capture is a trap, and this repository's history is conventions surviving because nobody treated them as questions. | HM-DEC-121 |
| 2026-08-18 | **The refusal floor is 14 in the decoder's own margin units, superseding the 17 of HM-DEC-117's interim.** Swept rather than reasoned: 17, 15, 14 and 13 never invent a character at any level, 12 begins inventing at minus two decibels — HM-DEC-097's named case at 0.44 of the message invented. **Fourteen and thirteen are identical on every measured number and both read the message perfectly down to one decibel**, so the further of the two from the cliff is taken. Seventeen cost four decibels of reach and bought nothing, since every floor from seventeen to thirteen has the same worst invented share, which is none. | The first time this number was reasoned it was four decibels out; the second time it was measured and it was not. | HM-DEC-120 |
| 2026-08-18 | **HM-DEC-112 is superseded: the gate's own mark length is accurate and no half-amplitude correction is applied to the clock fit. Only the fitted dit-or-dah boundary survives.** Measured through Hamlet's own detector rather than through an offline filter: the gate reads 100–110 ms for a true 100, 45–50 for a true 48, 40–45 for a true 40, accurate to within one hop at every speed, while half amplitude reads 80–90, 30–35 and 25 — wrong by 15, 30 and 37 percent and worse the shorter the mark. **The shed is a fixed 15–20 milliseconds whatever the speed, which is the analysis window and not the transmitter's fall time**: a Goertzel window rounds the top of a short mark, so its width six decibels below its own apex is far less than its base. The evidence for HM-DEC-112 was taken with a different analysis window from the one Hamlet decodes through, and the correction carried that window's shape into the clock — shipping all three parts takes the suite from 13 failures to 29 and silences 30 words a minute entirely. **What survives**: `ClassifyMark` cuts between the two measured mark clusters rather than at two dits, fitted per signal and seeded on percentiles — 1.73 dits for a textbook fist, 1.58 for one sending dahs at two and a half. **Commissioned**: characterise this detector's envelope at the edges for synthesized dits of known length at 12, 25 and 30 words a minute, which decides whether the answer is a shorter edge window, sub-hop interpolation, or nothing. | A measurement taken through one instrument is not a fact about another, and 25 words a minute decoding exactly while 30 collapses is a correction working by accident. | HM-DEC-119 |
| 2026-08-18 | **The first spot refresh waits for the radio to say where it is.** Startup loaded spots from the remembered band before the radio was connected, so RBN was filtered and the skimmer watch scoped to a band the operator might not be on — seen once on the training radio, self-correcting on the first band change. **An empty panel asserts nothing and a wrong-band panel asserts something false**, which is the distinction §0.0 exists to draw, and the cost of waiting is two seconds of empty on a screen just opened. Marking the panel as remembered was rejected: it still calls somebody else's service about a band nobody is on, which HM-DEC-024 commits Hamlet not to do. | A display that is briefly wrong is still a display that is wrong, and the alternative costs nothing anybody will notice. | HM-DEC-118 |
| 2026-08-18 | **The refusal floor is measured rather than translated again.** Seventeen was reasoned from the seventeen decibel offset between broadband and in-filter measurement and was expected to bite at HM-DEC-097's own nought decibel line. It bites at about five: untouched to six, 0.94 correct at five, 0.61 at four, 0.11 at three, silence at two. **Four decibels of reach were given up and the arithmetic that gave them up was Claude's.** The property the ruling wanted holds — the worst invented share across the whole sweep is zero — so the floor stays in force while the number is established by sweeping candidate floors and finding where the invented share actually crosses zero. **Ruling again from a second translation was rejected**: the first was four decibels out and the harness to measure it already exists. | A number that decides what the display asserts is worth one test rather than a second guess. | HM-DEC-117 |
| 2026-08-18 | **The streaming pass adopts the settled pass's fitted gap classes for the current sender, and uses dit multiples only until those classes exist.** HM-DEC-115 is amended for the streaming path, not withdrawn: applying it there directly was measured and broke `NothingIsInventedAtTheHandover` and tone-finding on a two-station recording, because fitting three classes needs a history long enough to hold word gaps and a rolling window cannot tell one sender from two. **The classes have to belong to a sender before they are useful**, the tracker already knows when the sender changed, and the settled pass already fits per signal — so they are handed forward and reset on a tracker switch or a lost clock. Before the first fit the tip uses multiples and firms up when the classes arrive, which is what a provisional tip is for. | The two passes disagreeing about where the words are is a worse fault than either being wrong alone. | HM-DEC-116 |
| 2026-08-18 | **Word and character gaps are classified by clustering the gaps themselves and never by multiples of the dit, because real operators send Farnsworth.** HM-DEC-048 said this and the code did not do it. Measured on a strong off-air ARRL bulletin at S4, tone 501 Hz, 43 dB claimed: the gaps fall into three clean heaps at **40 ms, 240 ms and 500 ms while the dit is 57 ms** — the element gap is *shorter* than a dit and the character gap is six times the element gap rather than three. Nothing about 1:3:7 survives contact with a traffic net, and a decoder that assumes it splits every word in the wrong place while getting every character right. Cutting on the measured heaps instead reads **`AT ARRL DOT NET <BT> EACH STATION HANDLING THIS MESSAGE P`** from the same audio, every character correct after acquisition. | The letters were never the problem; the spaces were, and the spaces are where a transcript stops being a transcript. | HM-DEC-115 |
| 2026-08-18 | **A loud clean signal is decoded whole or it is a defect: at 15 dB or better in the passband with a steady fist, the decoder emits the message with no strangers and no placeholders.** The easy tiers and `exchange-easy` stop being ratchets and become pass or fail. **Ratchets were right while the audio was unproved and are wrong now that it is**: a ratchet on a proved fixture records that the decoder is still wrong without ever requiring it to stop being wrong, and `exchange-easy` has been read at 100% by the reference and at ten characters of eighteen by Hamlet for two sessions under that arrangement. A bar phased by speed was rejected, because it would licence twenty-five words a minute to stay broken by design and that is the speed on the air. **A red suite saying this signal is loud and clean and we cannot read it is the correct state of the world.** | Six years of copying by ear a machine should find easy, and "better" with no floor under it has been the answer for four sessions. | HM-DEC-114 |
| 2026-08-18 | **Every session commits and pushes to `main`, and no session creates or works on a branch without Tim's ruling.** Three consecutive sessions built the honest CW detection, the fixture rebuild, the generator fix, the scanner and the entire UI work order on `feature/honest-cw-detection` — about twenty commits — while `main` stood still. He ran his radio against `main` for an evening, reported a shipped feature as missing, and was right. **No ruling ever authorized a branch**: a session invented one and every session after inherited the invention as settled, while four reports named it without one of them treating it as a question. Branch-per-work-order merged at the end was rejected, because a session judging its own work merge-worthy is a session grading itself. The next session brings the branch back to `main`. | §9.5 already said a decision not in the record is not made; what it lacked was anywhere for the omission to be noticed, and a report naming a branch in passing is not a question being asked. | HM-DEC-113 |
| 2026-08-18 | **Element edges for the clock fit are taken at half amplitude, and the detection bandwidth follows the locked speed afterwards as separate work.** A gate threshold at the cluster midpoint sits about eight decibels below the mark level, so it catches the rising and falling skirts: **every mark is measured too long and every gap too short, by the detector's own rise time.** Negligible at eleven words a minute and ruinous at twenty-five. Measured on the 00:31 capture, the midpoint reads dit 64.9 ms and ratio 2.41 at twelve hertz — **below the floor, so the clock is rejected and nothing is emitted** — and dit 45.5 at forty, while half amplitude reads dit 44.5 to 47.8 and ratio 2.89 to 3.10 across the whole range. It is one root cause behind `ACleanSignalDecodesExactly(25)`, the `fast-easy` hold-out, and the reference returning every element as its own character at speed. **Widening the bandwidth alone was rejected**: it costs sensitivity where it is most needed and only shrinks the bias. Bandwidth following speed is real and comes second, measured separately, so the improvement is attributable. HM-DEC-105 already put half amplitude in the settled pass and HM-OPEN-023 keeps it out of the tone survey, which asks a different question; the clock fit is the third path and was ruled by neither. | The published dit 106 and dah 283 were a fifty millisecond window's artifact rather than the station, and the same error was still sitting inside the decoder. | HM-DEC-112 |
| 2026-08-18 | **A provenance label carries its age.** A capture sidecar wrote `frequency 14028000 Hz (read from the radio)` beside `band 40 m` while the operator was on 7.025400 — the value was read, sixty seconds and two tunings earlier, and the label asserted a freshness it did not have. The telemetry event written at the same instant carried the right frequency, so one file had two paths to the same fact and only one was correct. **Degrading the label past a threshold was rejected** as needing a per-field rule that the sweep makes moot, and leaving it to the sweep was rejected because a label asserting freshness it lacks is §0.0 broken whether or not the mechanism behind it usually works. | A value's age is part of what the value asserts, and this one asserted it while sixty seconds out of date. | HM-DEC-111 |
| 2026-08-18 | **A band's jump spot is the first "CW main street" block in the cited conventions, and `BandPlan` retires.** Band edges and CW segments were measured and both derive exactly from the privileges file — the edges from `97.301(b)`, the segments from the union of Data-carrying ranges in `97.305(c)`, to the hertz — **which corrects HM-OPEN-005's own claim** that the segments are convention rather than regulation and do not align with privilege boundaries. Only the jump spots needed a rule, since five of seven already were that block. 40 m moves 7.030 to 7.028 and 30 m moves 10.110, which matched no cited source at all, to 10.103. **The QRP watering hole was rejected** as moving all seven and aiming a beginner at a narrower slice than a segment's main street; **keeping the numbers as editorial was rejected** because it makes an unsourceable number permanent in a file whose purpose is citation. The neighborhood file is not the source: its Morse rows fall short at the top of every band, by 10 kHz on 17 m to 230 kHz on 10 m. | Two band plans in one tree is the state §0 exists to prevent, and the uncited one had the friendlier name. | HM-DEC-110 |
| 2026-08-18 | **The frequency is swept on the session poll, amending HM-DEC-050 for a third field.** That ruling says nothing the radio volunteers is polled for, and Mode and FilterSelection are already recorded exceptions for exactly this failure: a broadcast missed while the app is starting leaves the model holding a frequency the radio is not on, with nothing to correct it until the dial is next turned. The frequency was the one left out. Its age also meant something different from every other field's, reading as a link going quiet when it was a link with nothing to report, and once swept that separate rule is not needed. **On-demand reads at the two moments the value is reasoned from were rejected as sufficient**: they close the consequences seen and not the cause, and anything reading the frequency in future gets the old behavior back silently. | The band on screen derives from this reading, and the band scopes what RBN is filtered to and what the skimmer watch listens for — so a wrong one makes "nobody heard you" a defect wearing the clothes of an answer. | HM-DEC-109 |
| 2026-08-17 | **Confidence gains a third measurement — how far the gap that ended a character sat from the boundary it was judged against — and the worst of the three still wins. Extends HM-DEC-048 and supersedes nothing.** The settled pass was showing characters at full strength whose elements were clean and whose boundary decision was marginal: a lone dah spells T, a lone dit spells E, produced where the pass divides characters in the wrong place, and the timing margin of a dah that really is a dah is one, so the old model could not see the fault at all. Two wrong letters in eight at full strength is one in four, and on a callsign he is about to answer the operator could act on it. **Dimming everything until strangers reach zero was rejected** as treating the symptom by discarding what was right, and leaving it alone was rejected in the report before it was proposed. | The fault is a boundary decision, so the missing measurement is of the boundary; and nothing here raises a confidence, it only finds one more way to lower it. | HM-DEC-108 |
| 2026-08-17 | **Tuning writes are their own category and the scanner is governed by §0.2.1: never while transmitting, the starting frequency restored by any exit route, confined to a band-plan segment the operator configures in a file he edits, aborting on a touched dial or an unanswered read, and refusing to start before rig state is populated.** Reading the radio is unrestricted and moving the dial is not: a scan takes the tuning knob out of the hand of the person sitting at it, repeatedly and unasked. Frequencies come from configured data and never from a model's memory (§0). **Proposed by Claude; ratified by Tim's commit of this file**, on the precedent of HM-DEC-009. | The operator must always be able to tell where his radio was left and why, and silence from the link is a stop rather than a licence to keep moving. | HM-DEC-107 |
| 2026-08-17 | **A session's report is four sections — what Claude did, what Tim should expect, what we should do next, what is blocking us — written to `OUTPUT.md` at the repo root and not only to the terminal.** Supersedes HM-DEC-096 on the report's headings and nothing else; §12.1's four-part test for what a session may record itself is untouched, and a recorded entry now appears in full inside section one while everything handed back appears in section four. Reports were being read off photographs of a scrollback buffer, which is a transcription step between a measurement and the person who has to rule on it. | The split that matters is between what a session settled and what it is handing back, and a report he has to photograph is a report he reads less carefully. | HM-DEC-106 |
| 2026-08-17 | **The generator learns to join segments, and the two unadjudicated tests are adjudicated rather than deleted.** Concatenating a station at one speed with a second station answering at another speed and another pitch is not overhead: **clock loss, the retained previous clock, tracker switching and the speed-change annotation have no committed test at all**, having been built on rulings alone. One fixture proves all four, and it is the situation an answered call actually produces. Segments are generated complete and joined across a gap, never mid-character, so the seam is a signal and not an artifact to be learned. | Deleting a test to clear a number destroys the evidence the number was supposed to summarize. | HM-DEC-104 |
| 2026-08-17 | **Twenty-five words per minute is generated and covered, and the old fixture retires once replaced.** The one old fixture that fails is the only fast-CW coverage the repository has, so retiring it silently narrows what Hamlet is claimed to handle. Speed is a generator parameter and the gate governs the result exactly as it does the rest. New failures are expected and wanted: at 25 WPM the window's thirty-element floor binds rather than its two-and-a-half-second one, and no test has ever exercised that path. **Thirty-five was rejected** as scope invented at a test bench, since nothing has yet been decoded above twenty. | A claim about speed with no evidence behind it is the same defect as a decode with no signal behind it. | HM-DEC-103 |
| 2026-08-17 | **Nothing is diagnosed against audio that has not itself been proved.** The settled pass currently reads worse than the provisional tip on the five-decibel fading tier, which is the opposite of why the settled pass exists — but the reference scores only 52–53% on that same tier, so the fixture has proved nothing about Hamlet yet. Re-measured after HM-DEC-101, and investigated only if the gap survives on sound audio. HM-OPEN-017's labelled-approximation fallback stays available and is not taken on this evidence. | A defect measured against suspect audio is a phantom, and chasing one costs a session and teaches nothing. | HM-DEC-102 |
| 2026-08-17 | **A fixture the reference cannot read is a generator defect, and the control for the generator is the real recording.** Three fixtures were held out by the scoring gate, including a tight fist at the easy tier — while the reference reads the *real* tight fist at high confidence off capture 013347. The synthesis is therefore wrong and is fixed against the measured parameters of that capture until the reference scores it as well as it scores the audio. **Lowering the gate to admit them was rejected outright** (§12.5). The same defect is carried as the leading hypothesis for the `MVRR` shortfall, since both symptoms appear on the one fist whose gaps are shorter than its dits. | The gate exists to make fixtures falsifiable, and the first thing it falsified was a fixture. | HM-DEC-101 |
| 2026-08-17 | **Chat deliveries are a single scaffolded zip and a pasteable Claude Code prompt, and nothing else** — restating §9.1 because this conversation broke it repeatedly, presenting loose documents one at a time and twice asking Tim to hand-edit a file. It covers governance and record files exactly as it covers source: a delivery is extracted over the repo root, never placed by hand. Snippets, fragments and "add this line" are not deliveries. | Tim extracts and commits; every file he has to place or patch himself is a step Claude was supposed to have taken, and a chance for the tree to diverge from what Claude believes it wrote. | HM-DEC-100 |
| 2026-08-17 | **Every prompt and every work order opens with `PROJECT: Hamlet`, and a session's first action is verifying that gate against the tree rather than against the prompt's own claim.** No gate line, or a gate naming another project: the session says so and stops, without adapting or partially applying anything. Tim runs several projects and the failure this prevents is a session confidently editing a repository it was never written for — which no test catches, because the tests it runs are the wrong project's. Claude's deliveries carry the gate too; one written without it is defective and redone. | A misdirected prompt is the one class of error where being capable makes the damage worse. | HM-DEC-099 |
| 2026-08-17 | **WITHDRAWN IN FULL by HM-DEC-156, 2026-09-06.** It made an automated transmit cycle conditional on being exercised somewhere other than an antenna first, and re-opened the on-air question as a separate later ruling. Read it in `DECISIONS.md`, where it stands unedited; **do not act on it, and do not reintroduce the condition it imposed under any other name.** What it was really holding back is now held back by §0.2's one-click rule — Hamlet transmits because the operator clicked, so there is no automated cycle to gate. The abort it named survives untouched: `0x17` with `0xFF`, which is also the keying method's documented stop code. | Reasoning about an interlock is not seeing it work — and the interlock that answers that is the abort, watched to fire, not the thing the RF was pointed at. | HM-DEC-098 |
| 2026-08-17 | **The CW decoder refuses below 0 dB SNR rather than copying into the band where it is half wrong.** Measured on the sensitivity sweep: from 18 dB down to 0 dB the whole message returns with nothing wrong; at −1 dB one character in five is wrong; at −2 dB it emits a full message of which **44% is invented**; below −3 dB it already refuses. A trained ear copies to roughly 0 dB, so refusing there meets the stated goal — decode almost anything the operator can hear — rather than falling short of it. **A degraded label was rejected as a substitute**: marking a message does not make a plausible wrong callsign on screen any less actionable. | §0.0's practical test decides it one way — at −1 dB the operator can act and be wrong, and at −2 dB nearly half of what he acts on was never on the air. | HM-DEC-097 |
| 2026-08-17 | **A work unit is five or six ordered phases, every report ends with `RECORDED` / `NEEDS A RULING` / `STATE`, and one narrow class of conclusion becomes the session's to record rather than Tim's** — decided one way by a governing principle, superseding nothing, weighing no trade-off, reproduced in full so it can be overridden. Anything touching §0.0, §0.1, §0.2, transmit or what the display asserts stays Tim's without exception, and the attribution rule is untouched. **Tim does not edit files**; a delivery requiring him to hand-patch anything has failed §9.1. Full text in `SESSION_PROTOCOL.md`, summary in §12. Measured on the parent project: the same model on the same repository went from a five-minute session producing three fixes to consecutive forty-seven and fifty-one minute sessions producing six phases, ninety-one tests and a live defect found and fixed. | A session's authority is exactly as wide as the plan it was given, and a queue that mixes the conclusions needing judgement with the ones that could not have gone another way buries the ones that need him. | HM-DEC-096 |
| 2026-08-17 | **A note is chosen by how it is keyed and never by how loud it is, the operator's own transmission is not evidence about anybody else, and a sender's gaps are classified by clustering that sender's own gaps.** **On a branch and not merged**: the measurements hold and eleven synthetic-fixture tests regressed (HM-OPEN-016). The old detector was wrong on all three real recordings, including one answer that is neither the loudest thing nor the real one nor the configured pitch. **The brief's own hypothesis was tested and does not hold**: the keyed station is present more of the time than the carrier, so duty cycle separates nothing. What does is whether the mark lengths are two clusters or one smear. He is transmitting for eighteen of thirty seconds and what is audible between his own elements is not an element. A muted receiver is quiet and an empty file is zero, a hundred and fifty decibels apart. | Six years of copying by ear, and a station answering a call that produced one character. | HM-DEC-095 |
| 2026-08-17 | **The scope frame is three header bytes, both counts are BCD, and nothing state-dependent runs before the radio has answered anything.** **Two stacked bugs and the first was not the suspected one**: field 1 is a fixed zero the parser read as the part order, so every order was nought and every part of every sweep was discarded. Then the base: `0x11` is eleven, and the arithmetic proves it without the manual, since 475 points cannot be carried in seventeen parts of fifty bytes. **The fixtures were built from the same misunderstanding as the parser**, which is why they all passed for months. One `Populated` gate now precedes anything state-dependent, after three separate faults raced the same poll sweep. Below the fold is not off the edge, and a meter and a recording answer different questions. | 2,740 parts in, 2,740 thrown away, and a suite that was green throughout. | HM-DEC-094 |
| 2026-08-17 | **Every stage of the scope path is counted, and no session may report the waterfall working without a nonzero frame count from a connected radio.** It has been reported working three times and has never drawn a pixel from a radio; none of those claims was checkable because nothing counted. Received, parsed, rejected with its first reason, and delivered, **on the display and not only in a log**, because "band is quiet" and "nothing has ever arrived" paint the same picture. Reading eliminated two candidates: the composition root is right and the renderer marshals properly. **Closes HM-OPEN-013** with Tim's citation for `1A 05 0074`, read so a precondition becomes a measurement and never an errand (`SHACK_FACTS.md`). | No radio was connectable, so the measurement was built and nothing was fixed blind. | HM-DEC-093 |
| 2026-08-17 | **Hamlet asks the radio for its spectrum instead of advising about it, and a display is subject to §0.0 exactly as a sentence is.** The panel read `27 11`, found it off, and named two menu settings as the cause **having read neither**; both were already correct and the operator walked to the radio for nothing. `27 11` is send/read and tier one, so it is attempted and its answer recorded. Three states get three sentences, and what cannot be read is said to be unread. **A waterfall asserts things and is harder to catch than a sentence**: it draws what was measured, an empty band renders empty, and an axis is a claim. The link now reports commands sent, answered and unanswered. **Supersedes HM-DEC-067** on the point it got wrong: one of the two switches is a command Hamlet can send. | An evening spent checking two settings that were right, because the app asserted a cause it had never looked at. | HM-DEC-092 |
| 2026-08-17 | **Recordings made on the air are permanent fixtures, and a capture header names the radio's frequency rather than Hamlet's idea of it.** **The seven synthetic fixtures all passed while the decoder was deaf on the air**, which is the whole argument: two real recordings did in an afternoon what they could not do at all. They assert what was measured and what §0.0 forbids, never a transcript, because nobody knows what that station sent. The tone is now found at 28.6 and 18.8 dB and **the characters still do not resolve**; the reason is diagnosed, and a fix that works on real audio but makes the decoder confidently wrong on a fade was measured and deliberately not shipped (HM-OPEN-012). | 1,732 characters out of band noise, and a real station nobody could read. | HM-DEC-091 |
| 2026-08-17 | **A keyed signal is measured while it is keyed, nothing is emitted without a tone to emit it from, and a capture that cannot prove it is fresh is not written.** **The cause was time, not frequency**: the decoder was already narrowband, and both the reported ratio and the located pitch were averages over the ninety-six percent of a recording in which a station answering a call is silent. Both become held peaks, and a threshold calibrated from measured noise and the decoder's own working limit. The emission gate is safe only because the measurement under it was fixed first, and it costs a measured decibel of reach, stated rather than buried. One guarded speed read by every surface. | A signal fifty decibels out of the noise reported as minus nought point six, and seventeen hundred characters out of half a minute of band noise. | HM-DEC-090 |
| 2026-08-16 | **Hamlet does not offer a send the operator is not licensed to make, and a restored widget has to be somewhere they can see it.** The privilege refusal becomes a readiness precondition reading the band map's own data, settled before the radio is blamed, naming the nearest frequency the license does cover. **Supersedes HM-DEC-065**: an unknown class now refuses rather than warning, and what that ruling protected is kept, because the guard is the operator's to switch off and nobody is locked out of their own transmitter. **The canvas always came back; it came back off the edge of the screen**, so anything entirely out of view is rescued and the canvas says it did it. | The one place grey may mean you cannot do this, and a workspace rebuilt by hand every evening. | HM-DEC-089 |
| 2026-08-16 | **The decoder measures the noise beside the tone, integrates over the element, keeps what it heard, and says what it can see when it decodes nothing.** **The measurement corrected the brief**: the decoder was already narrowband, so the stated cause was not the cause. Each candidate was swept one at a time and two were rejected on evidence, including one that broke speed tracking for a decibel. **Reads down to −5.0 dB against −3.0 before, and returns the message perfectly where it used to get one character wrong every run.** Thirty seconds of exactly what the decoder heard writes to a WAV with the rig state beside it. The two audio paths are named, the Windows side is read where it can be read and named where it cannot, and everything reported is a measurement of the audio and never a claim about a station. | Six years of copying signals by ear that produce nothing on screen, and no way to tell whether any change helped. | HM-DEC-088 |
| 2026-08-16 | **The top strip becomes one row.** Bands beside the readout rather than above it, the privilege line and the way to your places on one line under them, and the hint about the scroll wheel retires once it has been used. Band card widths scale down together, since **the ratio is the meaning and not the size**. About 150 px given back on every screen, short of the 200 asked for: the rest is the readout's own drawn height, which is the app's anchor and not this session's to shrink. | A third of the window height spent on a band, a frequency, a mode and a hint, above a canvas that is where the work happens. | HM-DEC-141 |
| 2026-08-16 | **A control's resting look says press me, grey is reserved for genuinely unavailable, and every binding in the window must resolve or the build fails.** Seventeen canvas controls were dead because their bindings cast an items control's data context to the wrong type: Avalonia yields null on a failed cast, and **a button with a null command is indistinguishable from a disabled one.** Nothing failed. So the window is now built headless in a test and any unresolved binding fails it, which found two more nobody had reported. The resting style is fixed once for the whole application rather than a fourth time per screen. **Dragging never worked**: the frame walked the logical tree for a canvas that is only a visual ancestor. A pointer was driven this time. | Three narrow fixes to the same fault in three sessions, and a canvas nobody could move a widget on. | HM-DEC-087 |
| 2026-08-15 | **The panels become widgets on a canvas the operator arranges.** The top strip stays put and cannot be closed or moved, widening HM-DEC-021's rig-display exemption to the whole strip. Free placement with snapping and never a grid; presets above the canvas rather than in a menu, named by activity, and **a preset is a starting point and never a document**, so pressing one loads a fresh copy every time. Nobody ever starts on an empty canvas. Saving is one action from where you are, into `layouts.json` beside the profile. **Some widgets arrive on their own**, phrasebook first, and one the operator has moved is theirs from then on. **A widget that is not out still carries its news**, with nothing lost while it is away. | One column in the order things were built, and the operator scrolling past the ten they were not using to reach the two they were. | HM-DEC-086 |
| 2026-08-15 | **A transmission is one state, from the press to the last dah, and the send controls change once each way.** The third attempt at the blinking, and the first two are recorded because both looked right: sampling the transmit line, then latching on the send call, which returns in thirteen milliseconds while the radio keys for eighteen seconds. **Handing the message over is not the transmission.** The duration is arithmetic and known before the first dit, and the transmit line may only extend it, **never shorten it**, because sampled four times a second it shows a second and a half of apparent quiet inside a real CQ. An operator stop ends it immediately. The reported seconds become the transmission rather than the handover, and how the end was established is recorded beside them. | The panel strobed through every send, the record said a hundredth of a second for an eighteen-second call, and that figure reached the screen as "the radio keyed for 0 seconds". | HM-DEC-085 |
| 2026-08-15 | **Hamlet changes the radio, and never shows a rig control. The writes ruling HM-DEC-050 deferred.** **Settings are consequences of intent, never things the operator operates**, and no screen may carry a control corresponding one-to-one with a radio setting. Three tiers, and the tier is the safety design rather than a prompt on everything: receive side done and mentioned, what others hear offered, and the one that keys gated like a send. No byte written that is not cited; read before write and read back after; announced, undoable, and unknown stays unknown. The list comes from live state, says what is already right, and says what it could not read. | Six years, and two evenings lost to a receive gain at 42 percent and a wide-open filter that Hamlet could read and could not change. | HM-DEC-084 |
| 2026-08-15 | **Sending gets no look of its own, and the notice about the back of the radio is deleted.** Both Tim's, superseding work from two rulings ago. You cannot send while sending, so grey is correct and the status text does the rest; the latch stands and only its color goes. The notice is not retired on evidence but gone, because HM-DEC-082 answers its question with a measurement instead of a caveat. The per-message teaching lines are proposed for cutting and not cut. | A state that needs its own color to be understood has not been explained; and a sentence with a number in it beats a paragraph admitting ignorance. | HM-DEC-083 |
| 2026-08-15 | **After every send Hamlet reports what happened link by link and names the link that failed. This is the question the application exists to answer.** Five links, four of them machine-checkable and needing nobody else to cooperate: command acknowledged, radio keyed, power made (`15 11`, added here), power into a real load, somebody copied it. **A station making no power and a band with nobody listening are different facts and used to look identical: silence.** Every number is measured or absent, an unread link is not a failed link, a percentage and never a wattage, the skimmer count says what it actually measures, and nothing diagnoses the station. | Six years of not knowing whether he was speaking into the void or on the air with nobody listening, which is what Hamlet was built for. | HM-DEC-082 |
| 2026-08-15 | **Hamlet reads the SWR meter during a send, cites its scale, and never says what is connected.** `15 12`, four cited points on p. 19-3, linear between them and refusing past 3 to 1. Unknown the moment the transmitter stops, because a resting radio has no standing wave ratio. Above 1.5 it gives the manual's own tuning advice (p. 11-2). **The notice about the back of the radio now retires once a send has measured something**, persisted, since a warning nobody reads teaches everything near it to be ignored. | What is on the antenna socket cannot be inferred from an SWR reading — a low one is suggestive and not evidence — and this is the one screen where a wrong answer means keying into the wrong thing. | HM-DEC-081 |
| 2026-08-15 | **The send buttons had no style at all and fell through to the theme's grey, and status messages now occupy reserved space rather than appearing.** Ready is filled amber, armed deeper amber, sending green, and only refused is pale and dimmed. The complaint was heard three times as a state bug; a passing test about style binding gave a false pass, because when a complaint is about appearance the check is a screenshot. The reserved-space rule is a layout standard: nothing may move when a value the radio reports several times a second changes. | Their ordinary, fully-enabled appearance was itself grey, so a working button and a refused one looked identical and the operator assumed the worse. | HM-DEC-080 |
| 2026-08-15 | **Grey means refused and nothing else, and the confirming press guards what the operator wrote rather than what Hamlet wrote.** Two durable rules. Armed and sending are active states drawn at full strength; only a readiness refusal may look disabled, and a refusal always prints its reason. Unedited text sends on one press, edited text takes two, reverting disarms, and there is a way back out. **Supersedes HM-DEC-059's two-press default**, keeping the toggle as an option that is off. Sending is latched on the operation rather than sampled from the transmit line, and the send itself is in the record by length and duration but never by its words. | Transmit works and the operator could not tell; he pressed, saw nothing, and concluded the button was broken, and he built this. | HM-DEC-079 |
| 2026-08-15 | **The send buttons were destroyed and rebuilt four times a second, which is why they were dead.** The rig monitor raises state every poll whether anything changed or not, `Rebuild` cleared and repopulated on every one, and a press and its release cannot land on the same control that no longer exists. The gate, the threading and the notification were all correct. Rebuilding now happens only when the offer changed, the command carries the gate rather than only the visual tree, the UI-thread seam is named and guarded, and the button's own state is written beside the engine's verdict, as an error when the two disagree. | The record described the engine and not what the operator saw, so a log saying Ready and a screen saying no could not be told apart. | HM-DEC-078 |
| 2026-08-15 | **Telemetry becomes a decision record: every decision point that can go more than one way names the branch taken and the state that determined it.** Outcome, a stable reason token, and `determinedBy` with provenance and age. Unknown, off, unsupported and stale stay four different things in the file and on screen. The rig state travels with connects, readiness and decoder transitions, with a delta heartbeat. Levels mean something. The decoder reports counts and rejections without allocating per character. A refusal emits with nobody pressing anything, and a "What Hamlet decided" window sits beside the rig one. Recorded in §8.1. | A live attempt failed with the buttons greyed out and 144 events said nothing about it; Hamlet logged what it did and never what it decided. | HM-DEC-077 |
| 2026-08-15 | **Hamlet follows where a contact has got to and says when it has lost the thread. The model only, no interface.** Lost is the default and was designed first, because a guide that silently keeps guessing sends somebody confidently to the wrong part of a ritual they have never performed. Transitions come only from what was sent and what resolved cleanly; a half-read word moves nothing, and evidence goes stale at four minutes. | Knowing which part of a contact you are in is most of what a beginner lacks, and a wrong answer about it is worse than none. | HM-DEC-076 |
| 2026-08-15 | **Hamlet watches the skimmer network for the operator's own callsign and says who heard him, answered or not. Closes FG-008.** Three states: a wait that says what is normal because that is where a beginner gives up, a heard state naming receivers and the strongest report, and a silence that says it is not proof nobody heard him. Reports kept from the first one. **The distance-led presentation is not built**: RBN gives no skimmer location and HM-DEC-038 forbids deriving one from a prefix, so that half waits on cited data (HM-OPEN-010). Reads only, and a test proves no telemetry event can be handed a callsign. | Six years licensed and one contact; this is the first honest answer he has had to "did that work", and it is worth nothing the moment it becomes encouragement rather than evidence. | HM-DEC-075 |
| 2026-08-15 | **The transmit path is hardened for a real antenna, and no transmit feature is added.** The break-in precondition gates the send buttons rather than sitting beside them, naming the setting, because a correct frame with a correct acknowledgement and no signal is the worst outcome available on a live day. The abort is proved against a send that is actually running. **The warning about what is connected to the antenna socket is retired**: the code has run and the test passed, and what replaces it does not pretend to know what is out there. Power below a quarter of range is said as a consequence, as a percentage and never a wattage. | He would read a silent transmitter as nobody wanting to talk to him; and a warning nobody needs is one everybody learns to read past. | HM-DEC-074 |
| 2026-08-15 | **Hamlet reads callsigns off the air, and refuses to nearly read one.** Two conditions, both required: the ritual position (after `DE`, before `DE`, before a closing prosign) and every character solid. One dimmed or blocked character and nothing is claimed, with no partial claim and no confidence-marked callsign. A callsign-shaped string in loose text is never claimed. Provenance is inseparable from the name, so an identification Hamlet heard and one a feed reported cannot be blurred, and a name with no known source is not shown at all. Receive only. | A callsign with one uncertain character is also a plausible reading of somebody else's, and a wrong one is worse than none on the day he uses it to decide whether anybody answered. | HM-DEC-073 |
| 2026-08-14 | **Recent stations: ten places the operator has been, beside favorites and behaving like them.** Dwell rather than landing, twenty seconds, taken from the length of one relaxed CQ call and not a setting. Same place is within 200 Hz, read from the spot bucket, as a tolerance rather than a bucket. An entry names a station only where one was identified and is a place otherwise, and the newest visit wins including when it knows nothing. Persisted, starrable into a favorite from the dropdown and the manage window. **HM-DEC-060's Favorites submenu turned out never to have been built**, so the manage window was unreachable; both submenus exist now. | Favorites are places he chose and these are places he was, and most favorites will be born from realizing later that somewhere was worth keeping. | HM-DEC-072 |
| 2026-08-14 | **One edition of the truth: every §4 citation re-verified column-aware against the Full Manual, publication `A7292-4EX-6`**, the newest obtainable. Six page numbers moved and every value held; two rows cited a page 19-14 this edition does not have and merged into the scope rows. The filter-width row was wrong about where the scale lives, command `26`'s skipped bytes also force DATA OFF, and the frequency BCD encoding is verified rather than assumed. Affected rulings gain dated correction notes rather than edits, and a test pins the edition. | A table right in three different books is one nobody can check in a sitting, and that seam had already produced two defects. | HM-DEC-071 |
| 2026-08-14 | **The star moves inside the display and says `save` or `saved`, superseding HM-DEC-060 on placement and label only.** Tim weighed keeping Hamlet's chrome off a faithful LCD against being able to find the control, and chose finding it. A strip along the top of the warm panel carries the favorite's name at the left and the dropdown at the right, and the tuning hint gets its own line back. The hit test reads where the glyph was actually drawn, and the wheel does not tune over it. | A star against near-black is the brightest thing on the panel; and a favorite's name is as long as somebody made it, which collides with the mode badge or the clock at some width. | HM-DEC-070 |
| 2026-08-14 | **Hamlet does not read the radio's RTTY decoder, and the reason is the radio.** Verified against the Full Manual, publication A7292-4EX-5, p. 12-9: "USB Serial Function" is one setting with two options, CI-V or RTTY Decode, on one port, so taking the decoded text costs rig control entirely. The manual also never says what that output looks like on the wire (HM-OPEN-008). The field guide says the tradeoff plainly, the choice stays the operator's and is made at the radio, and a connect failure now names the setting beside the cable and the baud rate. | A terminal fed from that port would stop following the radio the moment it started working, and everything on screen would keep looking right. | HM-DEC-069 |
| 2026-08-14 | **A card's lines are composed together and no card may say the same thing twice.** A clause an earlier line carried is dropped from a later one, splitting on the separator and on commas, with the first line always surviving whole. Spot cards and the lead card compose through it; a new family joins by calling it rather than by being remembered. A sweep over every source, call type, mode and age fails on any repeat, and it was checked against the unfixed code to be sure it fires. | Both lines asked one function for one sentence and neither was wrong to; and a thing said twice reads as two pieces of evidence when it is one. | HM-DEC-068 |
| 2026-08-14 | **The waterfall says why it is empty and names the two menus that control it**, quoted as the radio names them, with the path. Shown only where no waveform data has arrived, including the case where both settings read as on. No fault language, held by a test. The collapsed summary stops saying "receiving" while nothing arrives. **Narrows HM-DEC-050**: consequences-never-instructions covers settings Hamlet reads and judges, and does not cover a feature that is inert until a switch only the operator can reach is thrown. | An empty waterfall that says nothing reads as a broken program while the answer is a pair of menu screens away, and neither switch is a command Hamlet can send. | HM-DEC-067 |
| 2026-08-14 | **Morse copy speed becomes a setting, defaulting to 13 words a minute**, which is the ranking's own relaxed threshold read off the existing scale rather than a second number beside it. The speed bands slide to wherever it is set, so a fresh install ranks exactly as before. Hamlet may say a station is far over the stated figure, because it was stated; it still may not say anybody can or cannot copy something. Nothing is filtered and nothing is hidden. | The app weighed sending speed with no way to hear what the operator wanted; and a speed box in a radio program reads like a test unless the copy says otherwise. | HM-DEC-066 |
| 2026-08-14 | **An unresolved license class warns and labels, and never blocks. Confirms HM-DEC-029 rather than amending it.** The guard is unchanged: it permits, says what it does not know, and gets out of the way. Where a send control sits, one label beside the buttons says Hamlet cannot check this frequency and leaves the license to the person who holds it. Nothing reads it but the label. | A brief claimed the guard refuses on an unknown class and it does not; and locking somebody out of their own transmitter over a failed lookup would teach a beginner something false about their own license. | HM-DEC-065 |
| 2026-08-14 | **The Explorer's panels are reordered: where to start, happening now, field notes, field guide, what a contact sounds like.** The rig display stays above them all and stays the one that does not collapse. Collapse state is keyed by panel and never by position, and a test writes a pre-move settings file by hand and reads it back. | The first two get somebody on the air and the last three explain what they are hearing; six years of understanding without a contact is the problem this application exists to solve. | HM-DEC-064 |
| 2026-08-14 | **The version is 1.2.0, and semantic versioning is the convention**, recorded here because none existed. Major breaks an existing setup or reconceives the application, minor adds a capability the operator can see and use, patch fixes and polishes. The number lives in `Directory.Build.props` alone and About reads it off the assembly. `CHANGELOG.md` is an index of which rulings shipped in which release and deliberately not a second copy of their reasons. | An application that can key a transmitter for the first time is not a patch; and a version written down twice is a version that drifts. | HM-DEC-063 |
| 2026-08-14 | **The radio's own spectrum reaches the waterfall, CI-V `27 00`. Reads only.** A sweep in eleven parts, span read off the wire or the row is not drawn, a sweep with a hole dropped rather than patched, and drops counted. Nothing turns the scope on: the two settings are read and what is missing is said, including the two CI-V menu settings that are not commands at all. The stream issues no commands, so the poll loop cannot be starved. | The radio computes the panadapter already, and a waterfall that sat empty without saying why would look broken while the answer was four menu screens away. | HM-DEC-062 |
| 2026-08-14 | **Three family chips at the head of the happening-now panel: Morse, Digital, Voice.** Multi-select, all on by default, in their family colors, persisted, and named in the collapsed summary. **Each carries a live count that shows even when the family is switched off**, and every chip off shows everything rather than an empty panel. They filter and never delete, and compose with the two lenses. | Somebody who filters to Morse and still sees forty-one voice stations learns the band is full of people they could talk to, which is the fact this app exists to reveal. | HM-DEC-061 |
| 2026-08-14 | **Favorites, which carry the reason.** Saving captures the frequency, mode, band and neighborhood with nothing typed, so one reads "14.074, FT8 city" rather than "MEM 07". A star that names where you are and un-saves on a second press, a dropdown beside it, and a Favorites submenu with a manage window under Radio. On the warm panel below the LCD and never inside it. | The radio's own memory channels are numbered slots whose meaning you have to remember, which is the problem rather than the answer; and Hamlet already knows what lives where. | HM-DEC-060 |
| 2026-08-14 | **Hamlet keys the radio and sends Morse**, by handing text to the radio's own keyer with CI-V `17`. One door to the transmitter that calls the guard first, a same-thread abort that awaits nothing, the break-in precondition checked before the send rather than reported after, and nothing that could key unattended. Contextual send buttons, staged sending on by default, a phrasebook with a column for admitting you are new, speed offered and never asserted, and a closing card that is not a logbook. **USB keying and Farnsworth are deferred to their own ruling**, and the absence is stated in the UI rather than hidden. | The app has been walking toward this, and it belongs to somebody who has held a license for six years and made one contact. | HM-DEC-059 |
| 2026-08-14 | **The happening-now list ranks for what a newcomer can work, not for distance.** Distance does not run in a straight line with workability on HF, and a distance-led sort would bury every RBN spot besides, so it stays on the card and earns a vote when FG-007 lands. Liveness comes from the lens machinery and runs from a penalty to a bonus, so a finished activation cannot outrank a live CQ. Weights in one named place with their reasons, no control for them, and speed describes the station and never matches the operator. | Sorting nearest-first would put the hardest contacts at the top and call them the best chance; and Hamlet has never asked what speed this person can copy. | HM-DEC-058 |
| 2026-08-14 | **The happening-now panel gets two named lenses, not a refresh button.** "Best chance" is the arrival question and ranks everything alive; "what's new" is the between-contacts question and shows the delta since the operator last looked. Both always visible, age fading the display across each source's ruled lifetime, inference may choose which opens and may never override afterward, and nothing is ever deleted. **Recorded, not built.** | Two different questions, and refresh answers neither; and a newcomer learning that people hunt again after a contact is worth the control on its own. | HM-DEC-057 |
| 2026-08-14 | **Hamlet writes to the radio for the first time, and the write is the mode: tuning into a neighborhood sets the mode it is worked in.** Command `26` and not `06`, because only 26 carries the data flag and USB is not USB-D. Visible setting on by default, the operator's own hand always wins and suspends it visibly until the next band change, one write per settled dial, narrated in the app's voice, and a write the radio did not confirm leaves the mode unknown rather than assumed. **This is the writes ruling HM-DEC-050 deferred.** | Having the mode wrong is the commonest reason a beginner hears nothing, and the app already knows what lives where. | HM-DEC-056 |
| 2026-08-14 | **One out-of-band fact in the engine, read by every surface that speaks.** The map draws past both band edges and labels what is out there in a cold gray belonging to no mode family, distinct from listen-only and from open; the card goes amber and never invites; the dial tape and the rig display speak from the same derivation. The dial stops at the end of the picture rather than the end of the band, and a frequency the radio reported is never clamped at all. | At 14.350 the card said "yours to use, call away", because the overlay read "past the end of my data" as "no restriction found" in the one place a confident error has legal consequences. | HM-DEC-055 |
| 2026-08-14 | **The neighborhood map becomes cited data under `data/bands/`, and the digital watering holes are on it.** PSK31, FT8, FT4, JS8 and RTTY across all seven bands, every row carrying the source it was read from, with what could not be sourced declared as an explicit unknown. Band edges are derived from the cited Part 97 file rather than transcribed again, unclaimed stretches are open ground rather than Morse, and the card stops saying "Call away" where the crowd cannot hear Morse. | The map said 14.000 to 14.150 was Morse and the card invited a Morse call at 14.074, which is true about the regulation and would have put a beginner on top of the busiest digital block on Earth. | HM-DEC-054 |
| 2026-08-14 | **Broadcast is a provenance, not an absence.** A field the radio volunteers is supported and populated; `Unsupported` is reserved for what the capabilities record says the rig genuinely lacks. Fixed in the taxonomy rather than as a special case, which caught the filter designator too, and the frequency gains a read of its own for the connect sweep. | The diagnostics screen said "not on this radio" against the frequency while the rig display an inch above it showed the live one, which is the app denying what it holds on the surface built to prove what it holds. | HM-DEC-053 |
| 2026-08-14 | **Hamlet reconnects to the last radio when it opens, as a setting that ships on**, beside the audio settings. It never blocks the window and never shows a dialog, it tries once and never in a loop, and every failure lands on the training radio with one sentence in the status line. A port that is no longer on the machine is named as itself rather than reported as a generic failure, and the fallback leaves the remembered port alone. | Connecting is the one thing done every single time; and Windows renumbers a USB radio often enough that "could not connect" sends somebody to check a cable that was never the problem. | HM-DEC-052 |
| 2026-08-14 | **Three rules from the first evening on a real radio:** teardown returns promptly whatever the port does, since Windows' serial read ignores its cancellation token and cancel-then-await hung disconnect forever; the window is one vertical scroller with a permanently visible bar and a pinned header, because the tape eats the wheel; and the terminal's Clear wipes the display and never the decoder's speed, tone or noise floor. | Disconnect did not work at all, the CW terminal was unreachable on a 1080p screen, and a clear that cost the decoder what it had worked out would land in the worst possible moment. | HM-DEC-051 |
| 2026-08-15 | **Hamlet keeps a model of the radio's whole state**, from twenty-five cited CI-V reads across twenty-eight fields and the broadcasts the radio already sends. Unknown is a state and never a number, distinct from unsupported and from undocumented. Polling is rationed: fast values only while the window is visible, settings on connect and rarely, nothing polled that the radio volunteers, one command in flight, a timeout marks unknown rather than retrying. **The hardcoded "CW" and "FIL2" badges are corrected**, the S-meter is fed, and a diagnostics screen under Tools shows every value with its age and provenance. **Corrects §4: the CW pitch is `14 09`, not `14 08`.** Reads only; writes get their own ruling. | The first live connection produced garbage and took half an hour to diagnose by asking somebody to walk to the radio and read menu settings out loud, and the filter was wide open the whole time. | HM-DEC-050 |
| 2026-08-14 | **The IC-7300 Full Manual is read and §4 is verified with page citations.** Command `17` takes 30 characters, `FF` stops, `^` runs characters together; `27 00` needs `27 10` and `27 11` on; CW pitch is 300 to 900 Hz. **Two corrections: USB CI-V baud defaults to Auto, and the manual states no default CW pitch.** The manual is cited and never committed, because Icom permits individual use and prohibits redistribution. Closes HM-OPEN-002. | Code must not rest on a recalled command byte; and the transmit precondition nobody had written down would have cost an evening. | HM-DEC-049 |
| 2026-08-14 | **Hamlet decodes received CW, and says how sure it is about every character.** Goertzel bank tracking the note anywhere in 300 to 900 Hz, adaptive gate that follows a fade down, speed re-derived from a rolling window, prosigns as prosigns. Confidence from two measurements with the worse one winning, plus a veto for a contested signal; low renders dimmed and unresolved renders as a placeholder, never a guessed letter. Nothing raises a score. Nothing is emitted at all when the timings do not look like Morse. Poor decodes get plain-language notes that describe measurements and are tested against diagnosing the band or anybody's equipment. Audio behind `IAudioSource`; seven synthesized WAV fixtures in `tests/fixtures/cw`. Receive only. | CW is the last part of this hobby still guarded by the claim that you need an ear for it, and a beginner reading clean-looking garbage concludes the fault is theirs. | HM-DEC-048 |
| 2026-08-14 | **The dial tape carries the map's spots on a rail along its top edge.** One `FrequencyAxis` now serves the map, the tape and the waterfall, so a station is at the same frequency on all three; `SpotMarkerStrip` takes an axis and a rectangle and is the phase 2 waterfall's for the asking. Same tooltip, same click-to-tune, out of the frequency scale's way, and an empty rail is not drawn. | The tape showed nothing while the map showed dots for the same stations, which teaches a newcomer that the tape is decoration; and three copies of one mapping is three mappings. | HM-DEC-047 |
| 2026-08-14 | **The best-bet badge is ranked from observation, not the clock.** One `BandOpportunities.Rank` feeds the badge, the pips and the lead card, so they cannot disagree about which band is best. The clock heuristic drops to a tiebreaker for when nothing has been heard anywhere, and the badge then says it is going on the hour rather than wearing the same words as an observation. | Three surfaces answered one question and the loudest answered from a first-week lookup table that cannot hear anything: badge on 80 m with no pips while the lead card pointed at 40 m. | HM-DEC-046 |
| 2026-08-14 | **Spots persist to a local SQLite store and the display is a view over history.** Each source gets a lifetime (activation an hour, skimmer twenty minutes, contest longest), age is spoken with likelihood claims only the source can support, and feed freshness ("checked") is kept apart from opportunity freshness. An empty band reaches for a busier one before declaring nothing. **SQLite is chosen here, not inherited: no prior ruling covered local storage.** | The app discarded good invitations at ten minutes and said "nothing here" while holding them, which is exactly when a newcomer gives up. | HM-DEC-045 |
| 2026-08-14 | **Settings joins the color language, and provenance becomes visible.** Each section tints to its existing family from a shared `PanelPalette`; a field a lookup confirmed carries a "verified" pill that clears live as you type, and a hand-set value that disagrees carries an amber one instead. Driven only by stored provenance, never inferred. | Every other surface uses color to say what a thing belongs to and this one did not; and the app knew where it learned each fact but only whispered it in gray. | HM-DEC-044 |
| 2026-08-13 | **A panel showing what a contact actually sounds like** — a worked example, both sides, first CQ to sign-off, Morse and voice on one toggle, in the operator's own callsign. Tone is enforced: a test fails any copy that says "you must" or "be careful". | The real terror is not the radio, it is not knowing what to say. The shape is a ritual everybody knows except the person who has never made one. | HM-DEC-043 |
| 2026-08-13 | **Signal reports made legible where they appear.** A spot's SNR shows as "24 dB over the noise, which is strong", and the RST convention gets one honest paragraph including the part about it being a polite fiction. A measured figure is never converted into a reported one. | "You're five by nine" is in every contact ever made and nobody explains it; and a computer's measurement dressed as somebody's opinion would be inventing a courtesy. | HM-DEC-042 |
| 2026-08-13 | **A hover glossary over a data file, marked automatically** in the app's own copy: quiet dotted underline, first occurrence per block, whole words only, never inside a callsign or frequency. Definitions do emotional work, not just semantic. **If Hamlet says it, Hamlet explains it.** | The vocabulary is the gate this hobby is kept behind, and handing out the dictionary is the most direct thing software can do about it. | HM-DEC-041 |
| 2026-08-13 | **Em dashes sparingly: at most one per paragraph, usually none.** Part of the voice standard in §0.7, applied by recasting the existing copy rather than swapping punctuation, and enforced by `VoiceTests` sweeping the source. | A dash is usually a sentence that has not decided where it ends; and a rule that lives only in a governance file is one the next session rediscovers by breaking it. | HM-DEC-040 |
| 2026-08-13 | **A rotating Shakespeare byline under the wordmark** — one of forty-five bent toward radio, never the same twice running, the play on hover, the index stored in settings.json. A missing or malformed file means no byline at all, never a placeholder. | Ham radio is intimidating and a small daily chuckle costs nothing. Shakespeare died in 1616, so the source is public domain and the alterations are ours. | HM-DEC-039 |
| 2026-08-13 | **Distance and rough bearing on spot cards and map tooltips**, in miles by default. Shown ONLY where the source stated where the *station* is — POTA does, RBN states where a *receiver* is and so carries none. No grid means no distance anywhere; never estimated from a location string or a callsign prefix. | It is the only way a newcomer acquires the sense of what distances are plausible on which bands; and a distance to whoever heard a signal is a lie about the transmitter. | HM-DEC-038 |
| 2026-08-13 | **The grid square is derived from the lookup's coordinates**, resolved lazily and automatically like the class, with its own provenance, explained in one plain sentence, and never overwriting a hand-entered value. Coordinates are the stored fact; the locator is rendered from them. | "Maidenhead locator" is jargon with nothing behind it — the coordinates are already in the response. This is also what makes the band cards visible at all (HM-DEC-033). | HM-DEC-037 |
| 2026-08-13 | **Two corrections Tim ruled:** the open/mixed ink darkens to `#5F5C53` so every family clears WCAG AA with no carve-out, and the canonical tool scripts under `tools/` are exempt from the spelling standard entirely and restored byte-identical. | Contrast is mainstream in a hobby this age; and a rule with a "but it was only a comment" exception is not a rule. | HM-DEC-036 |
| 2026-08-13 | **American spelling is the project standard** — code, comments, prose, records and UI alike. Two exceptions: a quoted external source keeps its spelling verbatim, and a rename that changes a stored settings key ships with a migration and a test proving an existing profile survives. `LicenceClass` → `LicenseClass` migrated and proved against Tim's own file. Recorded in §6. | US operators, US regulations, US contributors; and mixed spelling splits identifiers and searches. A silent profile reset would look exactly like the app forgetting who he is. | HM-DEC-035 |
| 2026-08-13 | **The voice is connected speech, not a stack of facts** — a patient friend with forty years on the air, explaining while you both look at the radio. Reasons attached to facts, numbers spoken not counted, warmth never buying a claim. Standing rule in §0.7. | The product is an argument that this hobby can be explained; clipped fragments sound like the manuals that already failed him. | HM-DEC-034 |
| 2026-08-13 | **Band buttons become character cards:** width follows wavelength, a drawn sun or moon marks the band's element, the card dims out of it, and hover gives plain prose about the sun and the season. Sunrise/sunset computed from the operator's coordinates, checked against vendored USNO data. No location means nothing dims and nothing is claimed. | A row of identical rectangles teaches nothing, and "80 meters is a long wave" is the fact that makes every other band fact stop being arbitrary. | HM-DEC-033 |
| 2026-08-13 | **One mode color language across the app**, defined once in `ModePalette`: Morse amber, digital lavender, voice blue, open neutral. The map fills from `Neighborhood.Family` rather than a color literal, and gains a legend. Color is never the only carrier of meaning. Standing rule in §0.6. | Two copies of a language are two languages; and a wash nobody can decode is decoration that looks like information. | HM-DEC-032 |
| 2026-08-13 | **Band buttons carry a per-band activity indicator** from live spot counts, with hover detail supplying the evidence. Counts are a proxy for activity, never for propagation — the app reports what was heard and does not assert what the ionosphere is doing. No data and no spots are visually and textually distinct, and a band-scoped source (RBN) no longer vouches for bands it cannot see. | The first control anybody touches said nothing, while the data to answer them was already flowing; and a count taken by a source that was not listening is a claim, not an observation (HM-DEC-025). | HM-DEC-031 |
| 2026-08-13 | **`IRig` gains a capabilities record** — scope, keyer, USB audio, transmit, supported bands — reported by the implementation and never configured. The UI degrades honestly on a radio lacking a feature. | HM-DEC-003's revisit condition, taken early while there are only two implementations to change. | HM-DEC-030 |
| 2026-08-13 | **Part 97 privileges are cited data under `/data`**, transcribed from eCFR with the paragraph on every row; the two CFR tables stay separate and the join is code with tests. The band map veils listen-only segments over the culture map, tuning is never restricted, the status line explains in amber rather than scolding in red, and an unresolved class draws NO overlay. Guard rail is transmit-only and ships on. | Listening is never restricted and the app must say so; and this is the one place where a confident error has legal consequences (HM-DEC-009). | HM-DEC-029 |
| 2026-08-13 | **License class in the profile with provenance**, resolved lazily and automatically whenever a callsign has no class, narrated in the status bar. A lookup NEVER overwrites a hand-set class — a mismatch shows both values and the operator decides. The callsign goes to callook.info and still never to telemetry. | People skip wizards, so resolution attaches to the fact rather than a screen; and it is their license. | HM-DEC-028 |
| 2026-08-13 | **The waterfall renderer is built now**, against synthesised frames of the same shape CI-V 0x27 will deliver, per HM-DEC-006: a custom control owning a WriteableBitmap, subscribing to the engine's event directly, click-to-tune sharing the dial tape's and map's frequency axis. **Field-guide audio is synthesised, not recorded** — license-free, deterministic, testable, and parameterised by speed. | Phase 2 then swaps the data source and not the UI; and a renderer that exists is a renderer being exercised. | HM-DEC-027 |
| 2026-08-13 | **The simulated radio is a training feature, not a test double.** FakeRig becomes TrainingRig, the port list says "Training radio", and the waterfall states its signals are simulated whenever the connected rig is — derived from connection state, with no setter at any level, so no practice mode or toggle can put synthetic signals on screen unlabeled. Signals are placed by reading NeighborhoodPlan, so practice teaches the real band. | Someone who cannot yet tell one signal from another needs to practice without owning an antenna; and a rule the type system enforces is a rule nobody has to remember (HM-DEC-009). | HM-DEC-026 |
| 2026-08-13 | **Ranked happening-now list with a stated reason on every card**, a written lead card with its rationale, and a band-conditions line that shows its evidence, softens on a thin sample and says when Hamlet cannot see the bands. Amends HM-DEC-020 on re-sorting. | The operator needs one sentence telling him where to point the radio and what he will hear, not another list; and a confident count taken while the feeds were down is a guess presented as a decode. | HM-DEC-025 |
| 2026-08-13 | **Live activity sources: POTA, SOTA and RBN behind IActivitySource**, polite identification on every request, self-imposed rate floors, RBN filtered to band and continent. SOTA ships off pending SOTA's own registration and AI-code approval. The callsign goes to these services and still never to telemetry. | Endpoints and field names read off the live services, not recalled; and a license Hamlet does not hold is not a permission it may assume. | HM-DEC-024 |
| 2026-08-13 | **Map dots are first-class**: per-dot hit testing, hover tooltip carrying story, frequency, mode, source and age, click-to-tune, rank-scaled prominence, layout precomputed on data change. | The dots always drew the eye and never earned it; the prime directive does not weaken because the surface got smaller. | HM-DEC-023 |
| 2026-08-13 | **Several sources behind one aggregate**: per-source switches, a failed source keeps its spots on screen ageing visibly, exponential backoff, and per-source status published every refresh. | Losing a network is not a reason to blank a panel somebody was reading, and the conditions line cannot be honest without knowing who answered. | HM-DEC-022 |
| 2026-08-13 | **Every panel collapses**, state persisted per panel in settings.json, and a collapsed header still carries its summary line. Chevron + title in the family color as text only — never a filled color bar. Rig display exempt. Standing design principle in §0.5. | Screen real estate belongs to the operator; collapsing hides detail, never information. | HM-DEC-021 |
| 2026-08-13 | **Happening-now auto-refresh:** operator-set interval (off/1/2/5/10/15 min, default 5), always-visible age that goes amber at 2× and reads "stale" at 4×, "new" tags on arrivals, pause while the window is hidden, manual refresh always available. | The feed is the product's star and must never be silently stale; pausing when unwatched is politeness to the live spot networks it will call later. | HM-DEC-020 |
| 2026-08-13 | **Operator profile** (callsign, name, location, grid) in the existing settings.json; every telemetry payload built in one place (`AppEvents`) that cannot see the profile, proved by test. **About window** with version, .NET and Avalonia versions read at run time, session id and a copy-diagnostics button. | The callsign now shares a file with the telemetry switches, so HM-DEC-018's rule needs one site to hold; the About box is §0.0.1 meeting the user. | HM-DEC-019 |
| 2026-08-13 | **Local settings and telemetry:** `%AppData%\Hamlet\settings.json` (window state, last port/band, switches) and `telemetry\YYYY-MM-DD.jsonl`, size-capped. Six categories, all on, switchable. No machine id, no callsigns, no message content, no upload. Roadmap-shaped menu with phase-labeled disabled items. | HM-DEC-013-style honesty applied to the app's own record; the community is right to distrust phone-home software. | HM-DEC-018 |
| 2026-08-13 | **Renamed Ham Manager → Hamlet: repo `C:\Source\Hamlet`, GitHub `TJDixon2022/Hamlet`, solution and namespaces `Hamlet.*`.** Hamlib/"Hamlet UI" collision found and accepted. Pre-rename records keep the old name verbatim. | "Let me ham" is the mission in one word; Tim ruled the collision immaterial for this audience. | HM-DEC-017 |
| 2026-08-12 | **The Explorer is the product's center, built UI-first on fixture data behind an IActivitySource seam: neighborhood map, mode field guide, happening-now feed.** Phase 1.5. | The app demystifies; automation apps already exist. Partially graduates FG-001. | HM-DEC-016 |
| 2026-08-12 | **Tuning HMI: band buttons with best-bet badge, band ribbon map, dial-tape fine control with momentum; per-digit wheel tuning; no step buttons.** | Tim's approved design; the ribbon and tape become the waterfall's axis in phase 2. | HM-DEC-015 |
| 2026-08-12 | **Graphify is adopted as a navigation aid with its blind-spot list carried into §10; Tim supplies fresh `repo_listing.txt` and graphify output at the start of each conversation.** The graph raises questions; the listing and file reads answer them. | The parent project lost rounds acting on graph noise; freshness at conversation start prevents confident work against a stale tree. | HM-DEC-014 |
| 2026-08-12 | **Every delivery ends with a ready-to-paste check-in block: exact git commands, §7-format message covering the zip's contents.** Amends §9.2. | Tim commits every file drop; composing the message for Claude's work is Claude's job, and an uncommitted drop with no message invites an unrecorded one. | HM-DEC-013 |
| 2026-08-12 | **UI is light theme with color — warm paper, white panels, deep amber, decode green. Not dark mode.** | Tim's ruling; recorded because dark is the SDR convention a future session would revert to. | HM-DEC-012 |
| 2026-08-12 | **The UI framework is Avalonia 11 on .NET 8.** Closes HM-OPEN-001. | Cross-platform reach for the open-source release; WPF-shaped enough that Tim's MVVM fluency transfers; the WriteableBitmap difference is confined to the waterfall control. | HM-DEC-011 |
| 2026-08-12 | **Question protocol: one question at a time, probed to depth before the next; every question a decision ask — options A/B/C with pros and cons in a table.** Amends §0.3. | Walls of text are the enemy; an unstructured question invites an unstructured answer. | HM-DEC-010 |
| 2026-08-12 | **Prime directive: never present a guess as a decode.** | The app exists to tell the operator what is on the air; a confident wrong answer is worse than none. | HM-DEC-009 |
| 2026-08-12 | **WITHDRAWN IN FULL by HM-DEC-156, 2026-09-06.** It restricted development transmit testing to something other than an antenna until a feature was proven. Read it in `DECISIONS.md`, where it stands unedited; **do not act on it and do not reintroduce it.** Tim operates a licensed station on an antenna and Hamlet transmits on the air. | Buggy keying code on an antenna is an on-air incident — answered now by the abort, the one-click rule and the licence gate, each of which is checked in code. | HM-DEC-008 |
| 2026-08-12 | **Decoders are built and tested against recorded WAV fixtures before live audio.** Every decoder bug becomes a replayable case. | Live signals are unrepeatable; a decoder that only ever ran live cannot be regression-tested. | HM-DEC-007 |
| 2026-08-12 | **Waterfall rendering bypasses data binding**: a custom control owns a `WriteableBitmap` and subscribes to the engine's spectrum event directly. ViewModel carries settings only. | 20–30 frames/s of spectrum bins through `INotifyPropertyChanged` is allocation churn and stutter. Standard SDR practice. | HM-DEC-006 |
| 2026-08-12 | **Spectrum scope data streams from the radio (CI-V `0x27`) from phase 1.** The app does not compute a wideband FFT the radio already computes. | The 7300's panadapter is free, band-wide, and becomes the phase 2 scanner's input. Verify command details per §4. | HM-DEC-005 |
| 2026-08-12 | **License is GPL-3.0.** | Phase 3 links ft8_lib (GPL); anything permissive now is a promise that dependency breaks. Norm for ham software (WSJT-X, fldigi, Hamlib). | HM-DEC-004 |
| 2026-08-12 | **CI-V is hand-rolled for v1 behind an `IRig` interface; Hamlib is not a dependency.** | One radio, a simple framed protocol, and the learning is the point. The interface keeps Hamlib substitutable if multi-rig support is ever wanted. | HM-DEC-003 |
| 2026-08-12 | **C# MVVM desktop app. `RadioEngine` class library strictly separated from the UI shell** (§0.1). WPF vs Avalonia is HM-OPEN-001. | Real-time serial + audio + DSP fights the browser sandbox; a web frontend can wrap the same engine later without rework. | HM-DEC-002 |
| 2026-08-12 | **Governance established** — this file, `OPEN_ISSUES.md`, `DECISIONS.md`, `tools/`, ids `HM-OPEN-###` / `HM-DEC-###`, repo `C:\Source\HamManager` (renamed by HM-DEC-017), GitHub `TJDixon2022/HamManager`. Carried from Tim's simulator project. | The rules carried are the ones learned by failing there: scaffolded delivery, the canonical collection script, the repo listing, never editing a file not pulled this session. | HM-DEC-001 |

---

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

- Branches: `feature/…`, `fix/…`, `docs/…`.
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

`PROJECT_STATUS.md` — volatile state, **overwritten whole**, six lines:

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
  §13.2's triggers regardless, reports the missing line in section one, and gets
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
