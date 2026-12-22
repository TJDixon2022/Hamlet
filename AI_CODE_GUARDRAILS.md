# AI_CODE_GUARDRAILS.md

**Version 1.9 — 2026-12-21. Guardrails for a project where an AI writes
the code.** Project-agnostic. Put it in the repository root on day one,
beside `CLAUDE_CODE.md`; sessions read it from the repository, never from
an upload (STD-DEC-007). Every rule here
was learned by not having it.

The premise: an AI writes code that passes the tests it wrote, in the
shape it was told to add to. Left alone that produces working features
on a base that gets steadily harder to trust. These rules make the
build, a second reader and a set of measurements push back from the
first commit, instead of after a defect ships.

Rule numbers are stable. A new rule takes the next free number and sits
in the section it belongs to, so a number quoted in a ruling or a report
never changes meaning.

---

## 0. The prime directives

Six rules. They go at the top of the project's `CLAUDE.md` as §0, so
every session loads them, and each is held by a mechanism, because a
rule that only asks will eventually be reasoned past. No session may
set one aside. A waiver is the owner's, in writing, for one unit of
work.

| # | Directive | Held by |
|---|---|---|
| 1 | **Nothing gets worse.** Warnings, complexity, coverage and duplication only move one way. | The quality gate in the build and CI; a session-end hook that takes only a gate pass |
| 2 | **No change without a test that fails first and bites.** | The red-first record; mutation testing on the diff |
| 3 | **No change without a cold review, every point answered with evidence.** | The gate fails without a current, fully answered review, or with an answer that quotes no evidence; safety points go to the owner |
| 4 | **Nothing is claimed that was not measured, at the last commit.** | A compliance block opening every report: each directive with its evidence or "NOT MET"; every result names the commit it was taken at, and the session-end hook refuses one older than the last |
| 5 | **Every defect is on the register, with its root cause.** | The gate fails a report naming a defect the register lacks, and a Fixed row with no root cause |
| 6 | **The owner decides.** What is built, by an approved design; what reaches main, by a merge that happens by itself only when every check passes on the merged result and nothing on the escalation list is touched, and on the owner's yes otherwise; the owner merges nothing himself. No invented rulings, no unnamed tools, no scope beyond the instruction. | The design note is the owner's; the merge script refuses unless every check passes; the pre-push hook refuses any other push to main; the cold review and the owner's sign-off |

**Five layers make them stick, strongest first:**

1. **The machine refuses.** Build, gate and CI fail on a violation; a
   session-end hook refuses a finish without a passing gate, a review
   and a report; a pre-push hook refuses what must never leave the
   machine (keys, licences, binaries, bulky tool output) and a direct
   push to main.
2. **Always loaded.** §0 of `CLAUDE.md`, and the project instructions
   of any chat-side workspace.
3. **In every prompt.** One line naming them in the standard paste
   block.
4. **In every report.** The compliance block.
5. **Only the owner waives.**

Sections 1 to 7 are the guardrails that hang off these six.

---

## 1. Measure from the first commit

1. **Turn static analysis on at project creation**, at full strength,
   in the build: the platform's own analyzers at their highest level
   plus one or two third-party rule sets. Triage the noise rules once,
   record why each is off, then treat the rest as errors.
2. **Set a cognitive-complexity limit per method (15)** and enforce it
   in the build from day one. It is far cheaper to never cross the
   line than to refactor back under it.
3. **Collect branch coverage every run** and record it per class.
   Coverage is a floor, never proof.
4. **Run mutation testing from the first week**, on changed files
   every unit and on everything in capped batches with a visible
   progress count. A test suite that has never been mutated is of
   unknown value.
5. **Measure duplication.**
6. **Keep a history row per unit of work and a dashboard** — warnings,
   complexity, duplication, coverage, mutation score, test count,
   defects open and fixed. If it is not plotted, nobody will notice it
   getting worse. **One command regenerates all of it** from committed
   data; a figure that is typed is not a measurement.

## 2. Ratchets, not thresholds

7. **Nothing may get worse.** The build fails a change that adds a
   warning, raises any touched method's complexity, lowers coverage on
   a touched class, or raises duplication. Start from wherever the
   project is; only allow the numbers to move one way.
8. **No method grows.** New behaviour goes in its own small class or
   method. "Fix it in place" means the defect, not the shape.
9. **Refactor what you touch.** A change that touches a file holding
   an over-limit method reduces one first — with tests pinned and
   mutation-checked before the refactor, so behaviour is proven
   unchanged. Where no unit test can construct the code — a window's
   code-behind — the proof moves to the real interface: tests of the
   user interface pin it before and after, every mutant in it is shown
   reached by no test rather than surviving one, and the file's count
   of killed mutants does not fall. Moving the logic out to a class a
   test can build is still the better refactor.

## 3. A second reader on everything

10. **Every change set is reviewed cold** by a fresh AI session that
    has no memory of the work and sees only the diff and a fixed
    checklist: is there a simpler implementation; which path is
    untested; which project rule was bent; what was added to
    complexity; what would a maintainer misread. **Where possible the
    reviewer is started by a script, not by the author:** the script
    takes the diff from version control and writes the review itself,
    so the author chooses neither what the reviewer sees nor what is
    kept. The review runs at the end of the unit, so the unit can run
    unattended; the owner sets how many rounds it may take — in the
    pilot, three: after each, the author fixes what it found, test
    first, and the fix is read again.
11. **The author must answer every review point** — fixed, queued with
    a tracked id, or disputed with a reason — before the work is
    reported. **Every answer quotes the evidence it rests on**: the
    code line, the test or the requirement. A "fixed" names a test
    that failed before the fix and passes after it. A "disputed"
    quotes the evidence that the reviewer was wrong. Agreeing with a
    point is not evidence that it was right: a fix made for a wrong
    point is a new defect. The build fails if the review is missing,
    stale or unanswered, or if an answer quotes no evidence.
12. **The author never closes its own safety finding** — one the unit
    introduced. A safety point shown the same on main, by the same
    code or a failing test at the unit's base, is registered at its
    severity and does not hold the merge. A
    safety-class point that is queued or disputed goes to the human
    owner. **A safety point the author holds to be answered by a
    ruling already in force goes to a referee, not to the author**: a
    second fresh reader, started by a script, given only the point, the
    ruling's own words, the test that pins the behaviour and the code
    that test drives — never the author's reasoning or answers — and
    asked one question: do the ruling and the test fully cover what the
    point describes? Covered, and the point no longer holds the merge;
    not covered, unsure, or the referee could not run, and it is the
    owner's. One referee run in a unit, never repeated for a different
    answer; the gate rebuilds what the referee was given and checks it
    was nothing more.
13. **Review the whole codebase cold on a schedule**, not only diffs.
    The riskiest code first.
14. **Review the instructions too.** A cold reader checks each work
    instruction against the actual code before it is executed;
    instructions written from memory or from reports go stale.

## 4. Tests that would actually catch something

15. **Write the failing test first**, and make it fail for the right
    reason — quote the assertion. If the change was written before its
    test, the test must still be seen to fail: take the change out,
    run the test and record the failure, put the change back, run it
    and record the pass. A red-first record that never shows the test
    failing on the code without the change is refused.
16. **Test boundaries on purpose.** Every guard gets a test at the
    limit and one step either side. `>` versus `>=` is where defects
    live.
17. **Test parity, not just points.** When two things must behave
    alike — two commands, two device versions, two languages — one
    test compares them.
18. **Test every negative path.** Refused, timed out, reset,
    malformed, absent, full. If the code has a branch for it, a test
    drives it.
19. **A test that was compiled but never run is not a test.** UI and
    integration tests run against a real or simulated system every
    time, and the result is quoted.
20. **Kill mutants with assertions about behaviour**, never with a
    test that merely executes the line.
21. **A flaky test is a defect** with an owner and a fix date. Never
    retry it into green.
22. **Prove it on the real interface.** A simulator or bench with an
    independent grader checks what the code actually sends, not what
    the code believes it sent. Units prove the code; the bench proves
    the wire; neither substitutes for the other.

## 5. Know what is wrong

23. **One defect register**, one row per defect from every source —
    reviews, mutation survivors, bench findings, logs, tickets — with
    severity, where it lives, status, root cause, and the test that
    proves the fix. A report that names a defect not on the register fails the
    build.
24. **Class every defect by what has shipped** versus what has not, so
    a customer can be told exactly what a release fixes.
25. **Severity by consequence**, decided by rule, not mood: can it
    cause the dangerous thing; does it hide a fault; is it wrong but
    visible; is it cosmetic. **Every serious row also says how likely
    it is** — *likely* in ordinary use; *unlikely*, needing a
    particular configuration, an action at a particular moment or one
    fault; *edge*, needing rare timing, two things at once, a fault at
    one instant, or being a missing test rather than a fault — with a
    reason. Likelihood never lowers a severity. The scoreboard counts
    the open serious rows by it, what the customer has apart from what
    was written since.
40. **No fix without its root cause.** Before a defect is fixed, its
    register row says what failed, why it failed, and how it was
    reproduced. The failing test reproduces that cause, not only the
    symptom. A fix that makes the symptom go away without a stated
    cause is not a fix. The gate fails a row marked Fixed with no root
    cause.

## 6. Keep the human in charge of the right things

26. **The AI does not decide what to build or what counts as done.**
    The owner sets the goal; every unit of work states the goal it
    advances and is scored against it. Count consecutive units that
    did not advance it.
27. **Decisions are written down as rulings**, with what was rejected
    and why. A session may not invent one; a question that needs one
    goes to the owner with options and a recommendation.
28. **Two sessions, each checking the other.** The session that writes
    the instruction and the session that executes it are different,
    and the executor may disagree — in writing, with the reason.
29. **Every report is measured, not narrated.** Numbers come from the
    instruments. "Not measured" is an acceptable answer; an estimate
    presented as a result is not. **Every result names the commit it
    was measured at, and that is the unit's last commit.** A test run,
    gate run or smoke run from before a later change is not evidence
    that the later change works. The session-end hook refuses a report
    carrying a result older than the last commit.
30. **Every new tool, dependency or standing cost is named to the
    owner before it is added.**
31. **Standards are re-read from the source document every time they
    are applied**, never reproduced from memory or from a summary.
41. **An approved design before any plan.** A unit that adds or
    changes behaviour starts with a short design note: the request in
    the AI's own words, two or three ways to meet it with what each
    costs, and the one recommended. Nothing is planned or built until
    the owner approves it. A unit that only adds tests, takes
    measurements, refactors without changing behaviour or fixes a
    defect the owner has already ruled on needs none. A request
    misread at this point is built, tested and reviewed as if it were
    right.

## 7. Operate it so it survives contact

32. **Nothing runs without a visible progress count and a cap.** A
    long job that cannot say how far it has got will eventually run
    for two days and produce nothing.
33. **Commit and push after every step**, to the unit's own branch
    (rule 42). A crash or reboot loses one step, not the day.
34. **Every exit writes the report** — finished, blocked, failed or
    stopped early.
35. **The real system and real data are never written by a test.**
    Tests run against scratch copies; the real files are hashed before
    and after.
36. **Preconditions are checked by the machine, not assumed.** If the
    work needs a service running, the first step verifies it and stops
    if it is not.
37. **Every step of the process leaves evidence, and the gate checks
    it.** The steps are a list the gate reads. A step that left no
    evidence was not done, whatever the report says.
38. **Pilot, then roll out.** Prove the guardrails on one project until
    its gate has refused a deliberate violation of each rule, then copy
    the kit to the next.
39. **An automation key is a secret.** It lives outside the repository,
    is handed to the one process that needs it, and is never printed,
    logged or committed. The push hook refuses anything shaped like
    one.
42. **Each unit works on its own branch, and reaches main only when
    every check passes.** The branch starts from main with the tests
    green. When the unit's full gate run passes, every process step is
    evidenced, no directive is unmet, its review is answered with no
    safety point left open, the suite has no failure that is not
    already on the register, and main has not moved (or, where it has,
    every check has been run again on the unit merged with it), and
    nothing the unit changed is on the escalation list, the unit's
    branch is merged by the merge script or the merge queue, with no
    one's hand needed. If any
    one of those fails, nothing is merged: the branch waits, the
    report says which check failed, and only the owner's yes can put
    it on main. The pre-push hook refuses any push to main that is not the
    merge script's or the merge queue's. Guardrails that hold need no hand; a guardrail
    that is hit is the owner's to look at.

---

## The short version

Measure everything from day one. Let nothing get worse. Have a
stranger read every change, and answer it with evidence. Write tests
that fail when the code is wrong, and prove it by breaking the code on
purpose. Find the cause before the fix. Keep one list of what is
broken. Keep the human deciding what is built, and let nothing reach
main unless every check passed or the human put it there.

---

## Changes in 1.3 to 1.6

1.3 joins two lines of change: the pilot project's 1.1 and 1.2 (rules
37 to 39, and the edits to rules 6 and 10), and the owner's revision
taken from the practices of the Superpowers skills for coding agents.
The owner's three new rules were drafted as 37 to 39; the pilot's
rulings already cited those numbers, so by the rule above they take
the next free ones, 40 to 42. Each change was adopted by the owner's
ruling and each is held by a mechanism, not by asking.

| Rule | Change |
|---|---|
| 40 | New: no fix without its root cause on the register |
| 41 | New: an approved design before any plan, for behaviour changes |
| 42 | New: a branch per unit; only the owner merges to main |
| 10 | The cold review runs once, at the end of the unit; started by a script where possible (1.2) |
| 11 | Every review answer quotes its evidence |
| 15 | A change written before its test must still be shown failing without it |
| 23 | The register carries the root cause |
| 29 | Every result names the commit it was measured at, which is the last |
| 33 | Pushes go to the unit's branch |
| 6 | One command regenerates every statistic (1.1) |
| 37 | Every process step leaves evidence the gate checks (1.1) |
| 38 | Pilot, then roll out (1.1) |
| 39 | An automation key is a secret (1.2) |
| §0 | Directives 3 to 6 restated to match |

**1.6:** rules 9, 12 and 25. A refactor of code no unit test can
build is proved on the real interface. A safety point the author holds
to be answered by a ruling in force goes to a referee that sees only
the point, the ruling, the test and the code — covered no longer holds
the merge; anything else is the owner's. Every serious defect says how
likely it is. The owner's reason: of five refused merges, the owner
had a decision to make in two; and "I want to be able to know what to
tell the customer about what they have currently and what they're
getting."

**1.5:** rules 10 and 12. The review takes up to three rounds, the
author fixing between them; a safety point that is the same on main is
registered and does not hold the merge; and a session may take the
plainly cautious answer to a behaviour question nobody ruled on, as a
provisional ruling the owner confirms — never one that puts load on,
delays a stop or loosens a check. The owner's reason: three of five
units did their work, found a problem late and were not allowed to
finish it.

**1.4:** rule 42 and directive 6. A unit that passes every check now
merges itself; the owner merges by hand only when a check failed. The
owner's ruling, the day rule 42 took effect: the point of a guardrail
is that work which stays inside it needs no hand, and work that hits
it stops for the owner.

Not adopted: a review after every task (it would stop units running
unattended); throwing away a change written before its test (proving
the test fails without it was judged enough).
