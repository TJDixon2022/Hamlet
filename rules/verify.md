# verify.md - Verifying, reporting, landing

Read before measuring, reporting or recording.

Each rule carries its ruling. The ruling whole, with its reasons and what was rejected, is in `DECISIONS.md`: search it by id.

## Before and after

- No unit is complete if a mode that read or sent before it reads or sends less after it. The guards are in `docs/carry-forward-tests.txt`. (HM-DEC-165)
- Green means no new red. Inherited reds are named and counted, not only counted. (HM-DEC-151)
- One engine line, one app line and one survey in a unit, at the end; quick measures in a round; at most three rounds; no rule-off survey. The lock is taken with the root named. (HM-DEC-301)
- The five outside tools run in every unit over the lines it changed, and the budget does not count them. (HM-DEC-311)

## Records and versions

- The version is in `Directory.Build.props` alone. `CHANGELOG.md` lists rulings by release and not their reasons. (HM-DEC-063)
- Minor is the phase and patch is the unit. A session reads the version, bumps the patch and reports both. (HM-DEC-150)
- `PROJECT_CARD.md` changes only by ruling, and every fact in it is measured or quoted. (HM-DEC-131)
- The status is written at the start, at each task, at a stop, at the end and every ten minutes between, by `status.ps1` (13.2 below). (HM-DEC-132)
- A session writes the status whether or not its instruction says so. (HM-DEC-137)
- Every report and every work instruction carries `Asks still outstanding`, word for word, and says so when it is empty. (HM-DEC-139)
- That list holds questions handed back for a ruling in a report, and nothing else. (HM-DEC-140)

## How a unit is judged

- Work the instruction did not ask for is named and left. A value that cannot be confirmed is marked with its source and an owner (12.4 and 12.6 below). (HM-DEC-096)
- A figure the author sets from a measurement, with its reason, stands once it ships, unless Tim says otherwise. It is not an open ask. (HM-DEC-260)
- A unit names the fault and the yardstick, the measurement names the rule, and the unit builds that one rule. (HM-DEC-279)

---

*From here on, whole sections moved from `CLAUDE.md` by unit 606 under the numbers they had there. A section number in the text is one of these or a heading left in `CLAUDE.md`, which names its file.*

## 0.3.1 Every prompt is gated by project name — ABSOLUTE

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

## 9.5.1 One branch, and it is `main` — ABSOLUTE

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

## 9.5 Claude Code sessions

Reads the tree directly, edits in place, builds, commits (§7 format) without
per-file confirmation. **A decision that is not in `DECISIONS.md` is not
made** — if code needs a ruling no record contains, the session stops and
asks, exactly as it would for a missing file. Within an approved plan, act;
report once at the end of a work unit, in the format §12.3 requires.

Run budget (HM-DEC-301): one survey, one engine line, one app line per unit, at the end; quick measures per round; no rule-off survey; a work instruction that asks for more is refused in output.md section 4. The lock is taken with the root named: `tools\arbiter\lock.bat take C:\Source\HamLet`.

## 9.6 The work order — ABSOLUTE, Claude Code sessions

A work order is a file, never pasted text (HM-DEC-135). It is
`WORK_INSTRUCTIONS.md` at the repository root, the planning session commits it.

The prompt that starts it is the one in `CLAUDE_CODE.md`.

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

## 12.1 What a session may record itself — narrows §0.4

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

## 12.2 The report

Its shape, its header lines and its four sections are `CLAUDE_CODE.md` section 8's. What follows is Hamlet's own, on top of them.

- Section 1 names the branch, which is `main` (9.5.1), and gives any decision recorded under 12.1 **with its id and full text**, never
  summarized. If nothing was recorded, it says so in one line.
- What will look wrong but is not is said: a red count that is the known baseline, a fixture held out on purpose, a capability that is
  engine-side only.
- Section 4 gives **every question needing Tim's ruling** ruling first, then the reasoning, then what was rejected and why, with no id
  assigned, the one blocking the most work first. Empty is a real answer.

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

## 12.3 Work units are written wide, in ordered phases — Tim's side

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

## 12.4 Marked assumptions

Where a value cannot be confirmed it goes in a data file under `/data` carrying
`source: guess` or `source: extrapolated` and a named `confirm` owner — never
omitted, never asserted. An unmarked wrong value is indistinguishable from a
right one; **a marked one is a question with an owner.** This is §0.0 applied
to the repository instead of the screen, and it is what makes proceeding
without ratification affordable rather than reckless.

## 12.6 Do not repair unrelated things on the way past

Name them in `OPEN_ISSUES.md` and leave them. A session that fixes what it
passed is a session whose diff nobody can review.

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

## 13.1 Two files at the repository root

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

## 13.2 When a session writes — supersedes HM-DEC-131 on the triggers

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

## 13.3 What is never written

- **No invented state or `BALL`.** If neither fits, it goes in `NOTE` or it is a
  decision ask.
- **No count or timestamp that was not measured.** `none`, `—` and `not run` are
  real answers; a plausible number is not (§12.4).
- **The card is not edited during a work order.** It holds standing facts; if one
  is wrong that is a ruling, not an edit.

## 13.3.1 Where this instruction lives, and who is bound by it — HM-DEC-137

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

## Companion documents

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
