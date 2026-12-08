# Cold review of the night: 2026-12-08, Atlas night

## First review (fresh agent, no access to the night's reasoning)

**Verdict: object, 7 objections.**

Placement: about 30 files sampled across subsystems; folder-based subsystems match `CLAUDE.md` §6 and most placements are right. Production code: none changed by the night (four untracked items under `src` and `tests` are weeks older and the developer's).

Objections:

1. The report's section 2 pointed at this file, which did not yet exist.
2. The capture finding and T-1 overstated capture as untested: `CwAutoCapture` builds `ContinuousCapture`, `TroubleWatch` and `CaptureFeed`, and `TroubleIsCapturedWhereItHappensTests` (6) and `EveryW1awSessionIsCapturedTests` (5) drive it.
3. `UnlockMoment.cs` was listed as unreached though `TheUnlockMomentTests` exists for it.
4. `SntpClock.cs` and `SincKernel.cs` carried the CW receive feature; they serve FT8 slot timing and the FT8/PSK31 resamplers. `HamletIdentity.cs` sat in band knowledge; it is the identification header the spot sources send. (`TransmitPrivileges.cs` borderline.)
5. `tools\Hamlet.Bisect` is a project outside the solution, neither mapped nor excluded.
6. `NIGHTSHIFT.md`'s night branches conflict with `CLAUDE.md` §9.5.1 and HM-DEC-113, unflagged.
7. Mojibake (`Â§6`) in `NIGHTSHIFT.md`.

Its line: the map is broadly sound and no code was touched, but treat the untested list as a starting point to verify, and rule on the branch policy before any night that changes code.

## The night's answer

1. This file and the report's section 2 are written in the end steps, after the second review.
2. Put right: finding 1 now names the indirect route and the 11 tests; T-1 now measures coverage first.
3. Put right: the mapping also counts a test class named for a type. `UnlockMoment.cs` is reached (4 tests); the list is 29.
4. Put right: `SntpClock.cs` feature FT8/FT4; `SincKernel.cs` FT8/FT4 and PSK31; `HamletIdentity.cs` moved to Live activity spots. `TransmitPrivileges.cs` stays in CW sending and carries the license feature.
5. Answered: `tools\Hamlet.Bisect` is not under version control; the Atlas maps tracked files. Finding 7 now says so.
6. Raised, not resolved: question q5, listed first, and finding 9. A ruling on branches is the developer's.
7. Answered with evidence: the file is valid UTF-8; `§` is bytes C2 A7, shown as `Â§` only by a Windows-1252 reader.

## Second review (a new fresh agent)

**Verdict: accept. No objection open.**

Each answer verified against the files. Two notes, not objections: `atlas.json` shows 32 files with a test count of 0, three of them named only by test helpers (`UiTimers.cs`, `TextConnection.cs`, `OliviaSearchStream.cs`), now added to finding 1; `tools/Hamlet.Bisect/` is listed in `.git/info/exclude`, so it is kept out on purpose.

Its line: **the Atlas night's mapping and report hold up after the fixes; rule on q5 (night branches against HM-DEC-113) before any night that changes code.**
