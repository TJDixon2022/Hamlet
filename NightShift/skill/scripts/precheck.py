#!/usr/bin/env python3
"""nightshift pre-check: is this machine ready to run nightshift on this repository?

  python precheck.py --language csharp|c [--repo PATH] [--no-install]

Started by precheck-csharp.bat or precheck-c.bat in the repository's NightShift folder.
It installs the nightshift skill from NightShift/skill into this user's Claude Code skills folder, looks for
each tool nightshift needs, installs what it can without administrator rights, runs each tool once to prove
it works here, and says exactly what a person still has to do.

Everything nightshift keeps in a repository is inside its NightShift folder. The only things outside it are
on this machine, not in the repository: the installed skill (~/.claude/skills/nightshift) and the tools
(~/.nightshift/tools).

It writes NightShift/precheck.json (the language, each tool's path and version, which night types are ready)
and appends everything it printed to NightShift/precheck.log. When something fails, send that log.
Standard library only.
"""
import argparse
import datetime as dt
import json
import os
import shutil
import subprocess
import sys
from pathlib import Path

LANG_EXT = {"csharp": {".cs"}, "c": {".c", ".h", ".cpp", ".cc", ".cxx", ".hpp", ".hh", ".hxx"}}
LANG_NAME = {"csharp": "C#", "c": "C or C++"}
SKIP_DIRS = {".git", ".svn", ".vs", ".claude", "bin", "obj", "node_modules", "graphify-out", "NightShift",
             "packages", "Debug", "Release", "x64", "x86", "build", "out"}
OK, INSTALLED, MISSING, FAILED, INFO = "ok", "installed", "missing", "failed", "not found"

LOG = []


def say(text=""):
    print(text)
    LOG.append(text)


def run(cmd, timeout=180, cwd=None):
    """Run a command. Returns (exit code, combined output). Never raises."""
    try:
        r = subprocess.run(cmd, capture_output=True, timeout=timeout, cwd=cwd)
        out = (r.stdout or b"").decode("utf-8", "replace") + (r.stderr or b"").decode("utf-8", "replace")
        return r.returncode, out.strip()
    except FileNotFoundError:
        return 127, "not found"
    except subprocess.TimeoutExpired:
        return 124, f"no answer after {timeout} seconds"
    except OSError as e:
        return 126, str(e)


def first_line(text):
    for line in (text or "").splitlines():
        if line.strip():
            return line.strip()[:100]
    return ""


def which(*names):
    for n in names:
        p = shutil.which(n)
        if p:
            return p
    return None


def tools_dir():
    return Path(os.environ.get("USERPROFILE") or Path.home()) / ".nightshift" / "tools"


def skill_source():
    return Path(__file__).resolve().parent.parent


def skill_target():
    return Path(os.environ.get("USERPROFILE") or Path.home()) / ".claude" / "skills" / "nightshift"


def read_version(folder):
    try:
        return (Path(folder) / "VERSION").read_text(encoding="utf-8-sig").strip()
    except OSError:
        return ""


def install_skill(do_install):
    """Copy NightShift/skill into the user's Claude Code skills folder. Returns (ok, note)."""
    src, dst = skill_source(), skill_target()
    if not (src / "SKILL.md").exists():
        return False, f"SKILL.md not found in {src}"
    if src == dst:
        return True, "running from the installed copy"
    if not do_install:
        return dst.joinpath("SKILL.md").exists(), "not installed (look-only run)" if not dst.joinpath("SKILL.md").exists() else "installed earlier"
    try:
        if dst.exists():
            shutil.rmtree(dst)
        shutil.copytree(src, dst, ignore=shutil.ignore_patterns("__pycache__", "*.pyc"))
    except OSError as e:
        return False, f"could not copy to {dst}: {e}"
    return True, f"installed to {dst}"


def count_sources(repo):
    counts, samples = {k: 0 for k in LANG_EXT}, {k: None for k in LANG_EXT}
    for root, dirs, files in os.walk(repo):
        dirs[:] = [d for d in dirs if d not in SKIP_DIRS]
        for f in files:
            ext = os.path.splitext(f)[1].lower()
            for lang, exts in LANG_EXT.items():
                if ext in exts:
                    counts[lang] += 1
                    p = Path(root) / f
                    if ext not in (".h", ".hpp", ".hh", ".hxx") and not f.lower().endswith(".designer.cs"):
                        try:
                            if samples[lang] is None or 2000 < p.stat().st_size < samples[lang].stat().st_size:
                                samples[lang] = p
                        except OSError:
                            pass
    return counts, samples


def find_vcs(repo):
    if (repo / ".git").exists():
        return "git"
    p = repo
    while True:
        if (p / ".svn").exists():
            return "svn"
        if p.parent == p:
            return None
        p = p.parent


class Check:
    def __init__(self, name, needed_for, required):
        self.name, self.needed_for, self.required = name, needed_for, required
        self.status, self.path, self.version, self.fix, self.note = MISSING, None, "", "", ""

    def row(self):
        return {"status": self.status, "path": self.path, "version": self.version, "needed_for": self.needed_for,
                "required": self.required, "fix": self.fix, "note": self.note}


def main():
    ap = argparse.ArgumentParser(description="nightshift pre-check")
    ap.add_argument("--language", required=True, choices=sorted(LANG_EXT))
    ap.add_argument("--repo", default=".")
    ap.add_argument("--no-install", action="store_true", help="look only; install nothing")
    a = ap.parse_args()
    repo = Path(a.repo).resolve()
    lang, install = a.language, not a.no_install
    py = sys.executable
    tdir = tools_dir()
    checks = []

    say(f"nightshift pre-check for a {LANG_NAME[lang]} repository")
    say(f"  repository : {repo}")
    say(f"  date       : {dt.datetime.now():%Y-%m-%d %H:%M}")
    say("")

    # ---- is this the right kind of repository?
    counts, samples = count_sources(repo)
    if repo.name.lower() == "nightshift" and (repo.parent / "NightShift").resolve() == repo:
        # the package was extracted inside an existing NightShift folder: NightShift\NightShift\...
        say("STOP: this NightShift folder is inside another NightShift folder.")
        say(f"      It is here      : {repo / 'NightShift'}")
        say(f"      It should be here: {repo}")
        say("      The package was extracted one level too deep. Delete the inner NightShift folder, then extract")
        say(f"      the package into {repo.parent}")
        say("      so that its files land in the NightShift folder that is already there.")
        say("      Nothing was written.")
        return 2
    if counts[lang] == 0:
        other = [LANG_NAME[k] for k, v in counts.items() if v and k != lang]
        say(f"STOP: no {LANG_NAME[lang]} source files were found under this folder.")
        if other:
            say(f"      It has {', '.join(other)} files. Run the pre-check for that language instead.")
        else:
            say("      The NightShift folder has to sit in the root of the repository, beside the source code.")
        say("      Nothing was written.")
        return 2
    say(f"  source     : {counts[lang]} {LANG_NAME[lang]} files"
        + "".join(f", {v} {LANG_NAME[k]} files" for k, v in counts.items() if v and k != lang))
    vcs = find_vcs(repo)
    say(f"  versioning : {vcs or 'none found'}")
    say("")

    def add(name, needed_for, required=False):
        c = Check(name, needed_for, required)
        checks.append(c)
        return c

    def pip_tool(c, module, package, version_args=("--version",)):
        code, out = run([py, "-m", module, *version_args])
        if code != 0 and install:
            say(f"  installing {package} ...")
            icode, iout = run([py, "-m", "pip", "install", "--user", package], timeout=600)
            code, out = run([py, "-m", module, *version_args])
            if code == 0:
                c.status = INSTALLED
            else:
                c.note = first_line(iout)
        if code == 0:
            c.status = c.status if c.status == INSTALLED else OK
            c.path, c.version = f"{py} -m {module}", first_line(out)
        else:
            c.status = MISSING
            c.fix = f'"{py}" -m pip install --user {package}'
        return c

    def dotnet_tool(c, folder, package, exe):
        target = tdir / folder
        found = which(exe) or next((str(p) for p in [target / (exe + ".exe"), target / exe] if p.exists()), None)
        if not found and install and which("dotnet"):
            say(f"  installing {package} ...")
            icode, iout = run(["dotnet", "tool", "install", "--tool-path", str(target), package], timeout=900)
            found = next((str(p) for p in [target / (exe + ".exe"), target / exe] if p.exists()), None)
            if found:
                c.status = INSTALLED
            else:
                c.note = first_line(iout)
        if found:
            c.status = c.status if c.status == INSTALLED else OK
            c.path = found
        else:
            c.fix = f'dotnet tool install --tool-path "{target}" {package}'
        return c

    # ---- the skill itself
    c = add("nightshift skill", "everything", True)
    ok_skill, note = install_skill(install)
    c.version, c.note, c.path = read_version(skill_source()), note, str(skill_target())
    c.status = (INSTALLED if note.startswith("installed to") else OK) if ok_skill else FAILED
    if not ok_skill:
        c.fix = f"Copy the folder {skill_source()} to {skill_target()} by hand"
    old = repo / ".claude" / "skills" / "nightshift"
    old_copy = old.exists() and old.resolve() != skill_target().resolve()

    # ---- needed by every repository
    c = add("Python 3.8 or later", "everything", True)
    if sys.version_info >= (3, 8):
        c.status, c.path, c.version = OK, py, sys.version.split()[0]
    else:
        c.status, c.version, c.fix = FAILED, sys.version.split()[0], "Install Python 3.8 or later from python.org"

    c = add("pip", "installing the other tools", True)
    code, out = run([py, "-m", "pip", "--version"])
    if code == 0:
        c.status, c.version = OK, first_line(out)[:40]
    else:
        c.fix = f'"{py}" -m ensurepip --user'

    c = add("Claude Code", "everything", True)
    p = which("claude")
    if p:
        code, out = run([p, "--version"], timeout=60)
        c.status, c.path, c.version = (OK if code == 0 else FAILED), p, first_line(out)
        if code != 0:
            c.fix = "Claude Code is installed but did not answer 'claude --version'. Start it once by hand."
    else:
        c.fix = "Install Claude Code, then open a new terminal so it is on the PATH"

    if vcs == "git":
        c = add("git command line", "everything", True)
        p = which("git")
        if p:
            code, out = run([p, "--version"])
            c.status, c.path, c.version = (OK if code == 0 else FAILED), p, first_line(out)
        else:
            c.fix = "Install Git for Windows"
    elif vcs == "svn":
        c = add("svn command line", "nights that change code: the review uses it to show and revert changes")
        p = which("svn")
        if p:
            code, out = run([p, "--version", "--quiet"])
            c.status, c.path, c.version = (OK if code == 0 else FAILED), p, first_line(out)
        else:
            c.fix = ("Run the TortoiseSVN installer again, choose Modify, and tick 'command line client tools'. "
                     "Then open a new terminal.")
    else:
        c = add("version control", "everything", True)
        c.fix = "This folder is not a git or SVN working copy. Run the pre-check from the repository root."

    c = add("Graphify", "the Atlas", True)
    p = which("graphify")
    if not p and install:
        say("  installing graphifyy ...")
        icode, iout = run([py, "-m", "pip", "install", "--user", "graphifyy"], timeout=600)
        p = which("graphify")
        if p:
            c.status = INSTALLED
        else:
            c.note = first_line(iout)
    if p:
        c.status, c.path = (c.status if c.status == INSTALLED else OK), p
    else:
        c.fix = (f'"{py}" -m pip install --user graphifyy   (if it is installed already, its Scripts folder is '
                 "not on the PATH)")

    lizard = pip_tool(add("Lizard", "the Atlas, complexity nights", True), "lizard", "lizard")
    if lizard.status in (OK, INSTALLED) and samples[lang]:
        code, out = run([py, "-m", "lizard", str(samples[lang])], timeout=120)
        if code not in (0, 1):  # 1 means it ran and found a function over its limit
            lizard.status, lizard.note = FAILED, "ran, but failed on " + samples[lang].name + ": " + first_line(out)
        else:
            lizard.note = "measured " + samples[lang].name

    # ---- C#
    if lang == "csharp":
        c = add(".NET SDK", "installing the C# tools; building SDK-style projects")
        p = which("dotnet")
        if p:
            code, out = run([p, "--version"])
            c.status, c.path, c.version = (OK if code == 0 else FAILED), p, first_line(out)
        else:
            c.fix = "Install the .NET SDK from dotnet.microsoft.com"

        c = add("MSBuild", "building the product: every night that builds or runs tests")
        vswhere = Path(os.environ.get("ProgramFiles(x86)", r"C:\Program Files (x86)")) / "Microsoft Visual Studio" / "Installer" / "vswhere.exe"
        found = which("msbuild")
        if not found and vswhere.exists():
            code, out = run([str(vswhere), "-latest", "-products", "*", "-requires", "Microsoft.Component.MSBuild",
                             "-find", r"MSBuild\**\Bin\MSBuild.exe"])
            found = first_line(out) if code == 0 and first_line(out).lower().endswith("msbuild.exe") else None
        if found:
            c.status, c.path = OK, found
            code, out = run([found, "-version", "-nologo"])
            c.version = first_line(out.splitlines()[-1] if out else "")
        else:
            c.fix = "Install Visual Studio or the Build Tools for Visual Studio, with MSBuild"

        dotnet_tool(add("Stryker.NET", "mutation testing nights"), "stryker", "dotnet-stryker", "dotnet-stryker")
        dotnet_tool(add("AltCover", "test sufficiency nights"), "altcover", "altcover.global", "altcover")
        dotnet_tool(add("Roslynator", "static analysis nights"), "roslynator", "roslynator.dotnet.cli", "roslynator")

    # ---- C and C++
    if lang == "c":
        c = add("Cppcheck", "the Atlas, static analysis nights")
        p = which("cppcheck") or next((str(x) for x in [
            Path(os.environ.get("ProgramFiles", r"C:\Program Files")) / "Cppcheck" / "cppcheck.exe",
            Path(os.environ.get("ProgramFiles(x86)", r"C:\Program Files (x86)")) / "Cppcheck" / "cppcheck.exe"] if x.exists()), None)
        if not p and install and which("winget"):
            say("  installing Cppcheck with winget (Windows may ask for permission) ...")
            run(["winget", "install", "-e", "--id", "Cppcheck.Cppcheck", "--accept-source-agreements",
                 "--accept-package-agreements", "--silent"], timeout=900)
            p = which("cppcheck") or next((str(x) for x in [
                Path(os.environ.get("ProgramFiles", r"C:\Program Files")) / "Cppcheck" / "cppcheck.exe"] if x.exists()), None)
            if p:
                c.status = INSTALLED
        if p:
            code, out = run([p, "--version"])
            c.status = (c.status if c.status == INSTALLED else OK) if code == 0 else FAILED
            c.path, c.version = p, first_line(out)
            if code == 0 and samples[lang]:
                code2, out2 = run([p, "--quiet", "--enable=warning", str(samples[lang])], timeout=180)
                if code2 != 0:
                    c.status, c.note = FAILED, "ran, but failed on " + samples[lang].name + ": " + first_line(out2)
                else:
                    c.note = "checked " + samples[lang].name
        else:
            c.fix = "Install Cppcheck with the Windows installer from cppcheck.sourceforge.io, then run this again"

        c = add("C or C++ compiler", "building the product: bug fixing and refactoring nights")
        p = which("cl", "gcc", "g++", "clang", "clang++", "arm-none-eabi-gcc")
        if p:
            c.status, c.path = OK, p
        else:
            c.status = INFO
            c.note = "none on the PATH. The Atlas night will look for how this repository builds."
        c = add("gcov", "coverage, once test sufficiency nights support C and C++")
        p = which("gcov", "gcovr")
        if p:
            c.status, c.path = OK, p
        else:
            c.status = INFO

    # ---- result
    by = {c.name: c for c in checks}
    good = lambda *names: all(by[n].status in (OK, INSTALLED) for n in names if n in by)
    base = all(c.status in (OK, INSTALLED) for c in checks if c.required)
    ready = {"atlas": base, "complexity": base}
    if lang == "csharp":
        build = good(".NET SDK") or good("MSBuild")
        ready.update({"static": base and good("Roslynator"), "mutation": base and build and good("Stryker.NET"),
                      "tests": base and build and good("AltCover"), "bugfix": base and build, "refactor": base and build})
    else:
        ready.update({"static": base and good("Cppcheck"), "mutation": False, "tests": False,
                      "bugfix": base, "refactor": base})
    not_yet = {"mutation": "no mutation testing tool is chosen for C and C++ yet",
               "tests": "coverage for C and C++ is not set up yet"} if lang == "c" else {}
    if vcs == "svn" and not good("svn command line"):
        # reading nights need no version control command; nights that change code do
        for k in ("mutation", "tests", "bugfix", "refactor"):
            if ready.get(k):
                ready[k] = False
                not_yet[k] = "needs the SVN command line tools"

    say("")
    width = max(len(c.name) for c in checks) + 2
    for c in checks:
        mark = {OK: "ok       ", INSTALLED: "installed", MISSING: "MISSING  ", FAILED: "FAILED   ", INFO: "not found"}[c.status]
        say(f"  {mark}  {c.name:<{width}}{c.version or ''}{('  ' + c.note) if c.note else ''}")
    todo = [c for c in checks if c.status in (MISSING, FAILED)]
    if todo:
        say("")
        say("To do by hand:")
        for c in todo:
            say(f"  - {c.name} (needed for {c.needed_for}):")
            say(f"      {c.fix or c.note}")
    if old_copy:
        say("")
        say(f"Note: an older copy of the skill is in {old}.")
        say("      Delete that folder. nightshift now runs from your profile, and its files in this repository")
        say("      are all inside the NightShift folder.")
    say("")
    names = {"atlas": "Atlas", "complexity": "complexity", "static": "static analysis", "mutation": "mutation testing",
             "tests": "test sufficiency", "bugfix": "bug fixing", "refactor": "refactoring"}
    say("Nights this machine can run here:")
    say("  ready     : " + (", ".join(names[k] for k, v in ready.items() if v) or "none"))
    waiting = [names[k] + (f" ({not_yet[k]})" if k in not_yet else "") for k, v in ready.items() if not v]
    if waiting:
        say("  not ready : " + "; ".join(waiting))
    say("")
    if base:
        say("RESULT: ready. Start Claude Code in the repository root and type /nightshift")
    else:
        say("RESULT: not ready. Do the items under 'To do by hand', then run this pre-check again.")

    ns = repo / "NightShift"
    ns.mkdir(exist_ok=True)
    gi = ns / ".gitignore"   # what this machine found is not for the repository
    have = gi.read_text(encoding="utf-8-sig").splitlines() if gi.exists() else []
    add_lines = [n for n in ("running.json", "live.html", "precheck.json", "precheck.log", "queue.json", "atlas/atlas.before-rebuild.json") if n not in [h.strip() for h in have]]
    if add_lines:
        gi.write_text("\n".join([h for h in have if h.strip()] + add_lines) + "\n", encoding="utf-8")
    result = {"language": lang, "date": dt.datetime.now().replace(microsecond=0).isoformat(), "repo": str(repo),
              "skill_version": read_version(skill_source()), "skill_dir": str(skill_target()),
              "vcs": vcs, "ok": base, "ready": ready, "not_yet": not_yet, "tools_dir": str(tdir),
              "sources": counts, "tools": {c.name: c.row() for c in checks}}
    (ns / "precheck.json").write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    with (ns / "precheck.log").open("a", encoding="utf-8") as f:
        f.write("\n".join(LOG) + "\n" + "-" * 78 + "\n")
    print(f"\nWritten: {ns / 'precheck.json'}   Log: {ns / 'precheck.log'}")
    return 0 if base else 1


if __name__ == "__main__":
    sys.exit(main())
