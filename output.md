UNIT:       602 - complete at task 5 of 5 (make Hamlet ready for its next unit) - 2026-12-21 22:20
STANDARD:   8.6.0 current
PHASE GOAL: Hamlet meets the CW requirements.
UNIT GOAL:  Clear unit 601's three reasons for NOT READY.
ADVANCED:   no - it cleared a blocker; no product code, test or data was touched
NUMBER:     FT8 read guard run on LABMACHINE: 0 of 1 -> 1 of 1, passed
DRIFT:      2 consecutive units without advance (was 1)

## 1. What Claude did

**Complete, all five tasks.** LABMACHINE, project Hamlet, all four gate checks held, branch `main`, starting from `80348e4f`. Nothing here is evidence about the radio.

| Task | Result |
|---|---|
| 1. Ruling and planning prompt | HM-DEC-307 recorded (`6a400db4`). `PLANNING_PROMPT.md` regenerated with release 8.6.0's own updater (`2a4c5e8b`), which changed only that file and `STANDARD.md`. It now says "this project is trunk only" and carries the unattended rule |
| 2. FT8 recordings and guard | `ft8_lib` cloned to `C:\Source\ft8_lib` at `9fec6ca3`, 69 recordings, nothing in it run or committed. **The guard ran once and passed: 209 rows from 12 slots at 48 kHz**, 207 of them in upstream's own lists of 360. Slowest slot 2.5 s of its 15 |
| 3. `README-FIRST.md` | All eleven sections written, 202 lines, no placeholder left |
| 4. Message to the Conductor | `request/Hamlet-002` pushed to ProjectStandard (`c8d5063`) |
| 5. Proof | Document tests **16 of 16**: 13 app, 3 engine |

**Builds:** the engine and app test projects, 0 warnings, 0 errors. **Not run:** the engine line, the app line and the survey, as the instruction says.

**Decision recorded:** HM-DEC-307, *A unit is unattended once it is started*, Tim's ruling, in the instruction's text. No other.

**Where the work parted from the instruction**
- **One `unit/<n>` is left in `PLANNING_PROMPT.md`**, at line 148: "one above the highest unit/<n> branch". The release's template has it outside its trunk-only switch, and the file may not be edited by hand. It tells a session how to number a unit, not to create a branch. Reported in Hamlet-002.
- The rule appears in the prompt after the words "Project rule:", not `CC-RULE:`. The updater writes it that way.
- The clone was made while task 1 was still open, and task 4 was sent before task 3. No task depends on another.
- The document tests ran before `README-FIRST.md` was written. No test reads that file.
- The first status write came after task 1, as ordered, because the standard's updater refuses to run while a unit is EXECUTING.

**A mistake, corrected:** the first push of `request/Hamlet-002` was an empty branch, because the `requests` folder does not exist on ProjectStandard's trunk. The message was added to the same branch minutes later.

## 2. What the owner should expect

- The next planning session is told to work on `main`, and that nothing may wait for Tim.
- The FT8 guard now runs on this PC, so a unit that breaks FT8 reading will show it here.
- The app is unchanged.
- Looks wrong but isn't: a new folder, `C:\Source\ft8_lib`, 46 MB. The guard needs it.

## 3. What you should see

**READY.** All three reasons unit 601 gave are cleared: the FT8 guard runs and passes, the planning prompt and `CLAUDE.md` agree on `main`, and `README-FIRST.md` explains the project. No visible change in the app.

## 4. What's blocking us

**Nothing blocks the next unit.** No step was skipped for needing a person.

**Suggested next:** night findings T-25 and T-20, before more CW reading work. The CW catch scan writes the dial back while the radio is transmitting, and the CW Stop has no PTT-off fallback. Both concern transmit safety, Tim ruled both fixes on 2026-12-08, and neither is built. After that, phase step 3, the junk between words.

**Worth knowing:** drive C on LABMACHINE has about 15 GB free, 97 per cent full.

**Requests:** none waiting in Hamlet. Open in ProjectStandard: `Hamlet-001` (what the shared files may say in a public repository) and `Hamlet-002` (the stale planning prompt; Hamlet is being worked again).

### Asks still outstanding

Carried unchanged from the work instruction.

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
