# Unit 606: where each part of `CLAUDE.md` went

Work instruction 606, task 4. One row for each section `CLAUDE.md` had once the log had left it. "Whole" means every paragraph is in the new
file word for word, compared by script. A section that moved left its heading and number behind.

| Section | Where it is now |
|---|---|
| The standard's block | `CLAUDE.md`, untouched: the sync owns it |
| Project lines read by the standard | `CLAUDE.md`, with the two `CODE-CHECK-TESTS:` lines added |
| What the project is, what the file is, amending | `CLAUDE.md` in two sentences; section 2 has the rest. Re-uploading to a web project is removed (HM-DEC-312) |
| Companion documents | `rules\verify.md`, without the row for the repo-listing and get-files scripts (HM-DEC-312) |
| Rules every session keeps, from the log | `CLAUDE.md`, word for word |
| 0.0 Prime directive — the reason everything below exists | `CLAUDE.md`, word for word |
| 0.0.1 Second principle — the app must be diagnosable | `rules\design.md`, whole |
| 0. Governing principle — overrides everything below | `rules\design.md`, whole; its first sentence stays in `CLAUDE.md` too |
| 0.1 The engine owns radio knowledge — ABSOLUTE | `rules\design.md`, whole |
| 0.2 Transmit safety — ABSOLUTE | `CLAUDE.md`, word for word |
| 0.2.1 Tuning writes — the scanner moves the operator's dial | `CLAUDE.md`, word for word |
| 0.3 Terse, and how questions are asked | Removed: the standard's block says it (HM-DEC-312 supersedes HM-DEC-010) |
| 0.3.1 Every prompt is gated by project name — ABSOLUTE | `rules\verify.md`, whole |
| 0.4 Tim rules, Claude executes | `CLAUDE.md`, shortened. "Makes no assumptions, no decisions" removed (HM-DEC-312) |
| 0.5 Panels collapse — standing design principle | `rules\design.md`, whole |
| 0.5.1 What a control looks like — standing rule | `rules\design.md`, whole |
| 0.6 Modes have one color language — standing design principle | `rules\design.md`, whole |
| 0.7 The voice — standing rule | `rules\design.md`, whole |
| 1. Decision log | `CLAUDE.md`, still the pointer to `DECISIONS.md` |
| 2. What this project is | `rules\design.md`, whole |
| 2.1 Boundaries | `rules\design.md`, whole |
| 3. Records | `rules\verify.md`, whole |
| 4. Machine facts that constrain everything | `rules\radio.md`, whole |
| 5. Definition of done | `rules\verify.md`, whole |
| 6. Standards | `rules\design.md`, whole, "dark variant" now "light variant"; two sentences about unfilled rows removed, since none is left |
| 6.1 Spelling — the three exceptions | `rules\design.md`, whole |
| 7. Source control | `rules\verify.md`, whole |
| 8. Evidence | `rules\design.md`, whole |
| 8.1 The record is a decision record — HM-DEC-077 | `rules\design.md`, whole |
| 9. Delivery format for Claude | Heading only; `CLAUDE_CODE.md` |
| 9.0 Which surface is this session? — READ FIRST | Its table of surfaces removed (HM-DEC-312); what holds everywhere is in `rules\design.md` |
| 9.1 Scaffolded delivery — ABSOLUTE, chat sessions | Removed (HM-DEC-312 supersedes HM-DEC-100) |
| 9.2 Every delivery is presented as four lists and a check-in — ABSOLUTE | Removed (HM-DEC-312 supersedes HM-DEC-013) |
| 9.3 The repo listing — RUN THIS FIRST, chat sessions | Removed (HM-DEC-312) |
| 9.4 Requesting files — ABSOLUTE, chat sessions | Removed (HM-DEC-312) |
| 9.5.1 One branch, and it is `main` — ABSOLUTE | `rules\verify.md`, whole |
| 9.5 Claude Code sessions | `rules\verify.md`, whole |
| 9.6 The work order — ABSOLUTE, Claude Code sessions | `rules\verify.md`; the two-line prompt and the zip removed (HM-DEC-312 supersedes HM-DEC-135 on the prompt) |
| 10. The dependency graph — graphify | Removed (HM-DEC-312 supersedes HM-DEC-014) |
| 10.1 Known blind spots — READ BEFORE TRUSTING IT | `rules\design.md`, whole |
| 11. What Claude does at the start of a session | Removed (HM-DEC-312 supersedes HM-DEC-014) |
| 12. How work units are scoped and how sessions report | `rules\verify.md`, whole |
| 12.1 What a session may record itself — narrows §0.4 | `rules\verify.md`, whole |
| 12.2 Every report is four sections, written to `OUTPUT.md` — MANDATORY | `rules\verify.md`; the four headings removed (HM-DEC-312 supersedes HM-DEC-106 on them), the rest kept |
| 12.3 Work units are written wide, in ordered phases — Tim's side | `rules\verify.md`, whole |
| 12.4 Marked assumptions | `rules\verify.md`, whole |
| 12.5 A fixture built from the same misunderstanding as the code proves nothing | `rules\test.md`, whole |
| 12.6 Do not repair unrelated things on the way past | `rules\verify.md`, whole |
| 13. Reporting status to the panel — `ANNUNCIATOR.md` | `rules\verify.md`, whole |
| 13.1 Two files at the repository root | `rules\verify.md`, whole |
| 13.2 When a session writes — supersedes HM-DEC-131 on the triggers | `rules\verify.md`, whole |
| 13.3 What is never written | `rules\verify.md`, whole |
| 13.3.1 Where this instruction lives, and who is bound by it — HM-DEC-137 | `rules\verify.md`, whole |
| 13.4 What this software can do to the physical world | `CLAUDE.md`, word for word |

| | Lines | Characters |
|---|---|---|
| Before unit 606 | 1,586 | 310,532 |
| After the log left (task 3) | 1,282 | 73,925 |
| Now | 227 | 15,468 |

The aim was under 200 lines and 20,000 characters. The characters are met. The lines are missed because 0.0, 0.2, 0.2.1 and 13.4 stay word for
word and 40 headings of moved or removed sections keep a line each.
