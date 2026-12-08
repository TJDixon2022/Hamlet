# nightshift: setting it up on a project

For the person putting nightshift on a repository for the first time. It takes about ten minutes, plus one unattended run to build the Atlas. `README.md` in this folder is the day-to-day page for every developer after that.

## What you need first

| Need | Why |
|---|---|
| Windows PC with the repository checked out (git or SVN) | nightshift works on the working copy |
| The product builds and its tests run on this PC | Nights that write tests or fixes must be able to prove them |
| Claude Code, installed and signed in | nightshift is a Claude Code skill |
| Python 3 | The pre-check and the Atlas are Python scripts |
| Visual Studio or its Build Tools (MSBuild) and the .NET SDK, for a C# repository | To build the product, and to install the C# tools |

The pre-check tells you which of these is missing. It installs the rest itself: Graphify, Lizard, and Stryker.NET, AltCover and Roslynator for C#, or Cppcheck for C and C++. The tools go under `.nightshift` in your user folder, not into the repository.

## Steps

1. **Extract** the zip into the root of the repository, the folder that holds the source code. It must end up as `<repository>\NightShift`, not `NightShift\NightShift`.
2. **Run the pre-check** in that folder: `precheck-csharp.bat` for C#, `precheck-c.bat` for C or C++. Do what it lists under "To do by hand" and run it again until it says `RESULT: ready`.
3. **Start Claude Code** with `NightShift\start-claude.bat`. It opens Claude Code in the repository with permission prompts off, so a night does not stop to ask. With prompts off, Claude can read and change any file under the repository without asking: keep secrets and other products' files out of the folder.
4. **Type `/nightshift`.** On the first run it asks one question, the default length of a night (3 to 4 hours is a good start), and creates its settings and its rules file, `NightShift\NIGHTSHIFT.md`. It works out git or SVN by itself.
5. **Let it build the Atlas.** It says the Atlas comes first, shows its plan, and waits for `go`. Then leave. The Atlas is the map of the product every later night works from; building it also finds how the product is built and tested. It changes no product code. It is planned as a whole night; on the pilot project (about 130 files) it took 11 minutes.
6. **Next time, type `/nightshift` once more.** It shows the Atlas and asks you to confirm the list of features it found. Correct the names; that list is what developers will pick from.

From here on a night is one paste: see "Every night after that" in `README.md`.

## What to tell the team

- A night is started in about a minute and needs nobody while it runs.
- Nothing reaches the main line without the developer's approval in the review. On SVN nightshift never checks in.
- A defect counts only when a failing test proves it.
- `NightShift\results.bat` opens a page of what the nights found and did, made to be shown to others.

## Version control

- **git:** commit the `NightShift` folder so the Atlas and the reports are shared. nightshift keeps its own scratch files out of git.
- **SVN:** leave the `NightShift` folder unversioned for now.

## If it does not work

- The pre-check does not reach `RESULT: ready`: send `NightShift\precheck.log`.
- `/nightshift` is not recognised: the pre-check installs the skill, so run it, then start a fresh Claude Code session.
- A night stops or behaves oddly: send the night's `NIGHTLY_REPORT.md` from `NightShift\reports` and the last lines of the Claude Code window.

## Updating

Extract the newer zip over the repository root and run the pre-check again. Each zip is the whole package; the highest number replaces all earlier ones. Records (Atlas, reports, tally, settings) are never in the zip and are left untouched.
