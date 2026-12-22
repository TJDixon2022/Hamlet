# Unit 602 - cold read of WORK_INSTRUCTIONS.md

Read 2026-12-21 22:07 -0500 on LABMACHINE at `80348e4f`, before any work. Gate: all four checks hold.

## Checked against the tree and true

| Claim | Found |
|---|---|
| Standard 8.6.0 current | The sync printed `STANDARD: 8.6.0 current`, exit 0 |
| The sync does not rewrite the prompt at the same version | It exited at `current`; `PLANNING_PROMPT.md` did not change |
| `PLANNING_PROMPT.md` still names `unit/<n>` | It does |
| `PROJECT_CARD.md` is trunk only | `BRANCH_POLICY: trunk only` (HM-DEC-306) |
| `RULES_AT` is stale | It says HM-DEC-165 |
| HM-DEC-307 is free | No record or row carries it |
| `C:\Source\ft8_lib` is absent | It is; the pin is still upstream's HEAD |
| Hamlet-002 is the next number | Only Hamlet-001 exists in ProjectStandard |

## What may not go as written

1. **Task 1's end condition can be met only in part.** The 8.6.0 prompt template has one `unit/<n>` outside its
   trunk-only switches: step 2, "one above the highest unit/<n> branch". No setting removes it, and the file may not
   be edited by hand. It counts branches; it does not tell a session to create one. Task 4 should say so.
2. **The `CC-RULE:` prefix will not appear in the prompt.** The updater writes the same words after "Project rule:".
   The words are what is checked.
3. **The guard's row count is printed only with a detailed logger**, so the test is run with one. It is one run.
4. **The clone's line endings.** Git on this PC may convert them. The clone is made with `core.autocrlf=false`, so
   its files are upstream's bytes.
5. **"Nothing is pushed after the report".** Task 3 is therefore its own commit, and the report commit then updates
   only `README-FIRST.md`'s header and section 9. The last status write comes before the report.

## Not in doubt

No product file is touched, nothing keys the radio, and no step needs a person. The three tasks that matter do not
depend on each other.
