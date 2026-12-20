# README-FIRST-RULES.md

**Version 2.0. Byte-identical in every project; golden copy in github.com/TJDixon2022/ProjectStandard.**

The directive every project's `README-FIRST.md` follows. Modelled on Night Shift's README-FIRST.md,
which is the reference example (github.com/TJDixon2022/NightShift).

## The directive

> **README-FIRST.md lets a reader who has never seen this project, human or agent, act correctly
> after reading it once, without asking Tim anything.** Every statement in it is measured or ruled,
> dated, and true at the commit it is in.

**Test:** could another project's session, reading only this file, (a) say what this project is and
what harm a mistake here does, (b) say what it is doing today, (c) avoid breaking it, and (d) know
what is waiting on Tim? If not, the file is wrong.

## Rules

1. **Same eleven sections, same numbers, in every project.** Other projects quote them by number. A
   section with nothing to say says "none" and why. New material goes inside the section it belongs to.
2. **Updated in the same commit as every unit's report and every night's record.** A unit without its
   README-FIRST update is not finished. The update changes the header, section 9, and any section the
   unit changed.
3. **Measured, not remembered.** Test counts, versions and commit ids come from an instrument at a
   named commit. "Not measured" is an acceptable answer; a guess is not.
4. **Short.** Under 500 lines. It points to CLAUDE.md, the decision log and the specs; it does not copy
   them.
5. **Safe to share between projects.** No secrets, no keys, no paths under `%USERPROFILE%\MurcLicense\`.
   Customer-confidential detail stays in the customer's documents; this file names them.
6. **Rulings are named, never invented.** A rule stated here cites its ruling id.

## The sections and what each must say

| # | Section | Must say |
|---|---|---|
| | Header block | PROJECT and master repository; CURRENT (version or unit); UPDATED; OWNER; KEPT BY; STANDARD; STATE |
| | Who should read what | A table: reader type to sections |
| 1 | What it is | The product in two or three sentences; who uses it; what harm a mistake does; where it lives (repository, local folder, PCs) |
| 2 | Goals and rules | The prime directive verbatim; goals; how the six directives apply here; lines never crossed; every deviation from the standard with its ruling |
| 3 | How it works | The parts; how a unit runs here; build, test and run commands |
| 4 | Records | Every status or record file, where it is, who writes it, who reads it |
| 5 | How it is implemented | Stack and versions; rules for the code; how a release is made |
| 6 | Setting up a PC | What a PC needs to build, test and run it |
| 7 | Working with other projects | Interfaces, pins and shared files; rules for a session from another project |
| 8 | What to watch out for | Each item something that happened or was found in testing, with what to do |
| 9 | Where things stand (dated) | State; last unit and night with results; tests; open defects; open questions for Tim, oldest first; next |
| 10 | Version history | One row per release or unit that changed behaviour |
| 11 | Keeping this file current | These rules, by reference, plus anything project-specific |
