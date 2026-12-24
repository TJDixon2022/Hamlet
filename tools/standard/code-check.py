#!/usr/bin/env python3
"""code-check.py - puts every line of code a unit added or changed through the five outside tools (STD-DEC-035).
Copied into every project as tools/standard/code-check.py. The rule is STANDARD_RULES.md section 4.

  python tools/standard/code-check.py                       run the tools on what this unit changed, write the record
  python tools/standard/code-check.py --keep F3 --why "..." answer a finding that stays (F3, a tool, a rule id or a file)
  python tools/standard/code-check.py --verify              is the record complete and current? (the merge queue asks this)
  python tools/standard/code-check.py --install             install the tools that are missing, with Night Shift's pre-check

  Lizard       complexity, every language it reads   a function touched here that is over 15 and new or more complex
  Roslynator   C# static analysis                    a diagnostic on a changed line
  AltCover     C# coverage                           a changed line no test runs
  Stryker.NET  C# mutation testing                   a change to a changed line that no test notices
  Cppcheck     C and C++ static analysis             a finding on a changed line

It measures the last commit, in a throwaway worktree beside the repository, so nothing here is built, instrumented or
mutated in place, and nothing is added to a product's project files. The tools are the ones Night Shift installs, in
~/.nightshift/tools. Lines it reads in CLAUDE.md:

  CODE-CHECK-TESTS: tests/Core.Tests | Category!=Timing   a test project AltCover and Stryker may run, and a filter; one a
                                                          line. Never one that takes the screen. "none - <why>" where
                                                          there is none. Without a line neither tool runs: no guess is safe
  CODE-CHECK-ENV: NAME=VALUE        set for those test runs; {root} is the worktree, {temp} an empty folder. One a line
  CODE-CHECK-LIMIT: 30              minutes for each tool, 30 where absent
  CODE-CHECK-WORKERS: 2             how many mutants Stryker tests at once, 2 where absent

The record is code-check/unit-<n>.md. A tool that stops at its limit, runs out of memory or fails leaves an OWED line, and
the next unit's run does that work after its own and writes PAID. Exit 0 when done or verified, 1 when something is still to do, 2 when it
could not run. Standard library only.
"""
import argparse
import csv
import datetime as dt
import fnmatch
import io
import json
import os
import platform
import re
import shutil
import signal
import subprocess
import sys
import tempfile
import time
import urllib.request
import xml.etree.ElementTree as ET
import zipfile
sys.dont_write_bytecode = True
from pathlib import Path

WIN = os.name == "nt"
TOOLS = ("Lizard", "Roslynator", "AltCover", "Stryker.NET", "Cppcheck")
C_EXT = {".c", ".h", ".cpp", ".cc", ".cxx", ".hpp", ".hh", ".hxx"}
LIZARD_EXT = C_EXT | {".cs", ".js", ".jsx", ".ts", ".tsx", ".py", ".java", ".swift", ".go", ".rb", ".php", ".rs", ".kt",
                      ".lua", ".m", ".mm", ".scala"}
# Code none of the five reads: named in the record, so it is never mistaken for checked.
UNREAD_EXT = {".ps1", ".psm1", ".bat", ".cmd", ".sh", ".xaml", ".axaml", ".html", ".css", ".sql", ".vb", ".razor"}
GENERATED = re.compile(r"(\.designer\.cs|\.g\.cs|\.g\.i\.cs|\.generated\.cs|assemblyinfo\.cs)$", re.I)
COPIES = ("tools/standard/", "tools/templates/", "NightShift/skill/")   # another repository's code; checked there
CCN_LIMIT = 15
ANALYZERS = "5.1.0"          # the Roslynator.Analyzers package --install fetches; any version already there is used
START_MB, FLOOR_MB = 1500, 400   # Windows: a test tool is not started below the first, and is stopped below the second
RECORDS = "code-check"


class Stop(Exception):
    """It could not run: printed, exit 2."""


def tools_dir():
    return Path(os.environ.get("USERPROFILE") or Path.home()) / ".nightshift" / "tools"


def free_mb():
    if not WIN:
        return None
    import ctypes

    class Status(ctypes.Structure):
        _fields_ = [("size", ctypes.c_ulong), ("load", ctypes.c_ulong)] + [
            (n, ctypes.c_ulonglong) for n in ("total", "free", "tpage", "fpage", "tvirt", "fvirt", "ext")]
    s = Status()
    s.size = ctypes.sizeof(s)
    return s.free // 1048576 if ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(s)) else None


def run(cmd, cwd, seconds, env=None, heavy=False):
    """Run a command at low priority. Returns (exit code or None when stopped, output, why it was stopped)."""
    if heavy and (free_mb() or START_MB) < START_MB:
        return None, "", f"only {free_mb()} MB of memory free, and it needs {START_MB} to start"
    if seconds <= 0:
        return None, "", "no time left within its limit"
    extra = {"creationflags": 0x00004000} if WIN else {"start_new_session": True}   # below normal: the PC stays usable
    with tempfile.TemporaryFile() as out:
        try:
            p = subprocess.Popen([str(c) for c in cmd], cwd=str(cwd), env=env, stdin=subprocess.DEVNULL, stdout=out,
                                 stderr=subprocess.STDOUT, **extra)
        except OSError as e:
            return None, "", f"could not be started: {e}"
        why = watch(p, seconds, heavy)
        if why:
            stop_tree(p)
        out.seek(0)
        return (None if why else p.returncode), out.read().decode("utf-8", "replace"), why


def watch(p, seconds, heavy):
    """Wait for a process. Returns why it has to be stopped, or nothing when it ended by itself."""
    end = time.monotonic() + seconds
    while True:
        try:
            p.wait(2)
            return ""
        except subprocess.TimeoutExpired:
            if time.monotonic() > end:
                return "stopped at its time limit"
            if heavy and (free_mb() or FLOOR_MB) < FLOOR_MB:
                return f"stopped: under {FLOOR_MB} MB of memory left"


def stop_tree(p):
    if WIN:
        subprocess.run(["taskkill", "/PID", str(p.pid), "/T", "/F"], capture_output=True)
    else:
        os.killpg(p.pid, signal.SIGKILL)
    p.wait()


def last_line(text):
    """The line of a failed tool's output worth quoting: its first error, else its last line."""
    lines = [" ".join(l.split()) for l in text.splitlines() if l.strip()]
    errors = [l for l in lines if re.search(r"\berror\b|\bERR\b|exception|failed|not found|unable to|cannot|could not", l, re.I)]
    return (errors or lines or ["no output"])[0 if errors else -1][:200]


class Repo:
    def __init__(self, root):
        self.root = Path(root)

    def git(self, *a, check=True):
        r = subprocess.run(["git", "-C", str(self.root), "-c", "core.quotepath=off", *a], capture_output=True)
        if check and r.returncode:
            raise Stop(f"git {a[0]}: " + r.stderr.decode("utf-8", "replace").strip()[:300])
        return r.stdout.decode("utf-8", "replace") if r.returncode == 0 else ""

    def sha(self, ref):
        return self.git("rev-parse", "-q", "--verify", ref + "^{commit}", check=False).strip()

    def show(self, ref, path):
        r = subprocess.run(["git", "-C", str(self.root), "show", f"{ref}:{path}"], capture_output=True)
        return r.stdout if r.returncode == 0 else None

    def files(self, ref):
        return self.git("ls-tree", "-r", "-z", "--name-only", ref).strip("\0").split("\0")

    def keys(self, name, ref="HEAD"):
        text = (self.show(ref, "CLAUDE.md") or b"").decode("utf-8-sig", "replace")
        return [m.strip("` ") for m in re.findall(rf"(?m)^\s*\**{name}:\**[ \t]*(.+?)\s*$", text)]

    def trunk(self):
        m = re.search(r"(?m)^TRUNK:\s*([\w./-]+)\s*$", (self.show("HEAD", "PROJECT_CARD.md") or b"").decode("utf-8", "replace"))
        name = m.group(1) if m else ""
        if not name:
            name = self.git("symbolic-ref", "--short", "refs/remotes/origin/HEAD", check=False).strip()[7:] or "main"
        return name

    def changed(self, base, head):
        """Path -> set of line numbers added or changed between base and head, for files that exist at head."""
        out = {}
        names = self.git("diff", "--name-only", "-z", "--diff-filter=AMR", "-M", base, head).strip("\0")
        for path in names.split("\0") if names else []:
            lines = set()
            for s, n in re.findall(r"(?m)^@@ -\S+ \+(\d+)(?:,(\d+))? @@", self.git("diff", "-U0", "-M", base, head, "--", path)):
                lines.update(range(int(s), int(s) + int(n or 1)))
            out[path] = lines
        return out


def is_code(path):
    if path.startswith(COPIES):
        return False
    return Path(path).suffix.lower() in LIZARD_EXT | UNREAD_EXT and not GENERATED.search(path)


# ---- the record

def record_name(unit):
    return f"{RECORDS}/{unit}.md"


def unit_name(repo, given):
    if given:
        return f"unit-{given}" if re.match(r"\d", given) else re.sub(r"[^\w.-]", "-", given)
    branch = repo.git("rev-parse", "--abbrev-ref", "HEAD").strip()
    if branch in ("HEAD", repo.trunk()):
        raise Stop(f"on '{branch}': say which unit this is with --unit <n>")
    return branch.replace("unit/", "unit-", 1) if branch.startswith("unit/") else re.sub(r"[^\w.-]", "-", branch)


def parse_record(text):
    """A record as {CHECKED, BASE, files, tools: {name: (state, words)}, findings, owed, paid}."""
    r = {"files": [], "tools": {}, "findings": [], "owed": [], "paid": []}
    for line in text.splitlines():
        m = re.match(r"(CHECKED|BASE|FILE|OWED|PAID): (.*)$", line)
        cells = [c.strip().replace("\\|", "|") for c in re.split(r"(?<!\\)\|", line)[1:-1]] if line.startswith("|") else []
        if m and m.group(1) in ("CHECKED", "BASE"):
            r[m.group(1)] = m.group(2).strip()
        elif m:
            r[{"FILE": "files"}.get(m.group(1), m.group(1).lower())].append(m.group(2).strip())
        elif len(cells) == 3 and cells[0] in TOOLS:
            r["tools"][cells[0]] = (cells[1], cells[2])
        elif len(cells) == 5 and re.match(r"F\d+$", cells[0]):
            r["findings"].append(dict(zip(("id", "tool", "where", "what", "answer"), cells)))
    return r


def set_answers(text, answer):
    """Rewrite the answer column of each finding with answer(finding) where that gives one."""
    out = []
    for line in text.splitlines():
        f = parse_record(line)["findings"]
        new = answer(f[0]) if f else None
        out.append(finding_row(dict(f[0], answer=new)) if new else line)
    return "\n".join(out) + "\n"


def finding_row(f):
    return "| " + " | ".join(str(f[k]).replace("|", "\\|") for k in ("id", "tool", "where", "what", "answer")) + " |"


# ---- the five tools. Each returns (state, words, findings, owed files); state is ran, n/a, owed or missing.

class Check:
    def __init__(self, repo, head, base, lines, owed, narrow):
        self.repo, self.head, self.base, self.lines, self.owed = repo, head, base, lines, owed
        self.limit = int((re.findall(r"\d+", " ".join(repo.keys("CODE-CHECK-LIMIT"))) or [30])[0]) * 60
        self.workers = int((re.findall(r"\d+", " ".join(repo.keys("CODE-CHECK-WORKERS"))) or [2])[0])
        self.narrow = narrow
        self.temp = Path(tempfile.mkdtemp(prefix="code-check-"))
        main = Path(repo.git("rev-parse", "--path-format=absolute", "--git-common-dir").strip()).parent
        self.main, self.tree = main, main.parent / (main.name + ".units") / "code-check"
        self.env = dict(os.environ, MSBUILDDISABLENODEREUSE="1", DOTNET_CLI_USE_MSBUILD_SERVER="0", DOTNET_NOLOGO="1",
                        UseSharedCompilation="false", DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_CLI_UI_LANGUAGE="en")
        self.all = repo.files(head)
        self.projects = [p for p in self.all if p.lower().endswith(".csproj")]

    def open_tree(self):
        self.close_tree()
        self.tree.parent.mkdir(parents=True, exist_ok=True)
        self.repo.git("worktree", "add", "-q", "--detach", str(self.tree), self.head)
        for line in self.repo.keys("WORKTREE-COPY"):
            for p in re.split(r"[,;]", line):
                src, dst = self.main / p.strip(), self.tree / p.strip()
                if p.strip() and src.exists() and not dst.exists():
                    dst.parent.mkdir(parents=True, exist_ok=True)
                    (shutil.copytree if src.is_dir() else shutil.copy2)(src, dst)

    def close_tree(self):
        if self.tree.exists():
            self.repo.git("worktree", "remove", "--force", str(self.tree), check=False)
            shutil.rmtree(self.tree, ignore_errors=True)
        self.repo.git("worktree", "prune", check=False)

    def close(self):
        self.close_tree()
        shutil.rmtree(self.temp, ignore_errors=True)

    def for_tool(self, tool, exts):
        """This unit's files a tool reads, and the lines of each; then what earlier units owe it."""
        mine = {p: l for p, l in self.lines.items() if Path(p).suffix.lower() in exts and not GENERATED.search(p)}
        late = self.owed.get(tool, {})
        return {p: l | late.get(p, set()) for p, l in mine.items()}, {p: l for p, l in late.items() if p not in mine}

    def local(self, name):
        """A file name in a tool's output as a path in the repository."""
        try:
            return Path(os.path.realpath(name)).relative_to(os.path.realpath(self.tree)).as_posix()
        except ValueError:
            return Path(name).as_posix()

    # Lizard
    def lizard(self):
        mine, late = self.for_tool("Lizard", LIZARD_EXT)
        want = {**mine, **late}
        if not want:
            return "n/a", "no code it reads", [], []
        exe = [sys.executable, "-m", "lizard"]
        if run([*exe, "--version"], self.temp, 60)[0] != 0:
            return "missing", "not installed for " + sys.executable, [], list(want)

        was = self.complexity_before(exe, want)
        found, touched, standing = [], 0, 0
        for p, name, ccn, start, end in self.measure(exe, self.tree, want):
            if not want[p] & set(range(start, end + 1)):
                continue
            touched += 1
            old = was.get((p, name))
            if ccn > CCN_LIMIT and (old is None or ccn > old):
                found.append((p, start, f"complexity {ccn}, over {CCN_LIMIT}" + (f", was {old}" if old else "") + f": {name}"))
            elif ccn > CCN_LIMIT:
                standing += 1
        return "ran", f"{touched} functions touched" + (f"; {standing} already over {CCN_LIMIT}, not made worse" if standing else ""), found, []

    def measure(self, exe, folder, paths):
        """Each function in these files: (file, name, complexity, first line, last line)."""
        (self.temp / "list.txt").write_text("\n".join(str(folder / p) for p in paths), encoding="utf-8")
        code, out, why = run([*exe, "--csv", "-f", self.temp / "list.txt"], self.temp, self.limit)
        if code not in (0, 1):   # 1: a function is over its own limit
            raise Failed(why or last_line(out))
        rows = [r for r in csv.reader(io.StringIO(out)) if len(r) >= 11 and r[1].isdigit()]
        return [(Path(r[6]).relative_to(folder).as_posix(), r[8], int(r[1]), int(r[9]), int(r[10])) for r in rows]

    def complexity_before(self, exe, paths):
        folder, was = self.temp / "before", {}
        for p in paths:
            old = self.repo.show(self.base, p)
            if old is not None:
                (folder / p).parent.mkdir(parents=True, exist_ok=True)
                (folder / p).write_bytes(old)
        if folder.exists():
            for p, name, ccn, _, _ in self.measure(exe, folder, [p for p in paths if (folder / p).exists()]):
                was[(p, name)] = max(ccn, was.get((p, name), 0))
        return was

    # Roslynator
    def roslynator(self):
        mine, late = self.for_tool("Roslynator", {".cs"})
        want = {**mine, **late}
        if not want:
            return "n/a", "no C# changed", [], []
        exe = find_tool("roslynator", "roslynator")
        if not exe:
            return "missing", "not installed", [], list(want)
        rules = sorted((tools_dir() / "analyzers").glob("roslynator.analyzers.*/analyzers/dotnet/roslyn*/cs"),
                       key=lambda p: [int(n) for n in re.findall(r"\d+", str(p.relative_to(tools_dir())))])
        if not rules:
            return "missing", "its analyzers are not in " + str(tools_dir() / "analyzers"), [], list(want)
        targets = sorted({h for h in map(self.project_of, want) if h})
        if not targets:
            return "n/a", "the C# changed is in no project", [], []
        self.restore(targets)
        out = self.temp / "roslynator.xml"
        code, text, why = run([exe, "analyze", *(self.tree / t for t in targets), "-a", rules[-1], "--severity-level", "info",
                               "--ignore-compiler-diagnostics", "-o", out], self.tree, self.limit, self.env)
        if code not in (0, 1) or (code == 1 and not out.exists()):   # 1: diagnostics were found
            raise Failed(why or last_line(text))
        found = self.diagnostics(out, want) if out.exists() else []
        return "ran", f"{len(want)} files in {len(targets)} projects", found, []

    def diagnostics(self, report, want):
        found = set()
        for d in ET.parse(report).iter("Diagnostic"):
            at, name = d.find("Location"), d.findtext("FilePath")
            if at is None or not name or d.get("Id", "").startswith("CS"):
                continue
            p, line = self.local(self.tree / name), int(at.get("Line"))
            if line in want.get(p, ()):
                found.add((p, line, f"{d.get('Id')} {d.findtext('Message')}"))
        return sorted(found)

    # Cppcheck
    def cppcheck(self):
        mine, late = self.for_tool("Cppcheck", C_EXT)
        want = {**mine, **late}
        if not want:
            return "n/a", "no C or C++ changed", [], []
        exe = find_tool("cppcheck", "cppcheck")
        if not exe:
            return "missing", "not installed", [], list(want)
        dirs = sorted({str(Path(p).parent) for p in self.all if Path(p).suffix.lower() in (".h", ".hpp", ".hh", ".hxx")})[:100]
        code, text, why = run([exe, "--quiet", "--enable=warning,performance,portability", "--inline-suppr",
                               "--template={file}\t{line}\t{severity}\t{id}\t{message}", *("-I" + str(self.tree / d) for d in dirs),
                               *(self.tree / p for p in want)], self.tree, self.limit)
        if code != 0:
            raise Failed(why or last_line(text))
        found = set()
        for row in (l.split("\t") for l in text.splitlines()):
            if len(row) == 5 and row[1].isdigit() and int(row[1]) in want.get(self.local(row[0]), ()):
                found.add((self.local(row[0]), int(row[1]), f"{row[3]} ({row[2]}) {row[4]}"))
        return "ran", f"{len(want)} files", sorted(found), []

    # What AltCover and Stryker share: which test projects reach which product projects.
    def project_of(self, path):
        folder = Path(path).parent
        for d in (folder, *folder.parents):
            here = [p for p in self.projects if Path(p).parent == d]
            if here:
                return here[0]
        return None

    def reaches(self, project, seen=None):
        """A project and every project it references, however far."""
        seen = set() if seen is None else seen
        if project in seen or project not in self.projects:
            return seen
        seen.add(project)
        text = (self.tree / project).read_text(encoding="utf-8-sig", errors="replace")
        for ref in re.findall(r'<ProjectReference[^>]*Include="([^"]+)"', text):
            self.reaches(self.local((self.tree / project).parent / ref.replace("\\", "/")), seen)
        return seen

    def is_test(self, project):
        return "Microsoft.NET.Test.Sdk" in (self.tree / project).read_text(encoding="utf-8-sig", errors="replace")

    def restore(self, projects):
        if not hasattr(self, "restored"):
            self.restored = set()
        for p in projects:
            if p not in self.restored:
                code, out, why = run(["dotnet", "restore", self.tree / p], self.tree, self.limit, self.env)
                if code != 0:
                    raise Failed(f"dotnet restore {p}: " + (why or last_line(out)))
                self.restored.add(p)

    def test_plan(self, tool):
        """(mine, late, {test project: filter}, {product project: [test projects]}, findings), or a result to return."""
        mine, late = self.for_tool(tool, {".cs"})
        both = {**mine, **late}
        if not both:
            return "n/a", "no C# changed", [], []
        tests = self.named_tests()
        if isinstance(tests, str):
            return "missing", tests, [], list(both)
        reach = {t: self.reaches(t) for t in tests}
        plan, found = {}, []
        for p in both:
            home = self.project_of(p)
            if home and self.is_test(home):
                continue
            by = [t for t in tests if home in reach[t]]
            if by:
                plan.setdefault(home, by)
            elif p in mine and tool == "AltCover":   # said once, though it goes for both
                found.append((p, min(mine[p] or {1}), "no test project CODE-CHECK-TESTS names reaches this file, so nothing tests the change"))
        if not plan and not found:
            return "n/a", "only test code changed, or code no named test project reaches", [], []
        if not plan:
            return "ran", "nothing it could run", found, []
        return mine, late, tests, plan, found

    def named_tests(self):
        """{test project: filter} from the CODE-CHECK-TESTS lines, or what is wrong with them."""
        rows, tests = self.repo.keys("CODE-CHECK-TESTS", self.head), {}
        if not rows:
            return "CLAUDE.md has no CODE-CHECK-TESTS: line, so no test may be run"
        for row in rows:
            name, _, expr = (s.strip() for s in row.partition("|"))
            if re.match(r"none\b", name, re.I):
                continue
            want = name.replace("\\", "/").rstrip("/")
            hit = [p for p in self.projects if want in (p, Path(p).parent.as_posix())]
            if not hit:
                return f"CODE-CHECK-TESTS names {name}, which is not a project here"
            tests[hit[0]] = "&".join(f"({e})" for e in (expr, self.narrow) if e)
        return tests

    def test_env(self):
        # Where a project points USERPROFILE at an empty folder, NuGet and dotnet still find their own.
        home = os.environ.get("USERPROFILE") or str(Path.home())
        env = {"NUGET_PACKAGES": str(Path(home) / ".nuget" / "packages"), "DOTNET_CLI_HOME": home, **self.env}
        for line in self.repo.keys("CODE-CHECK-ENV", self.head):
            name, _, value = line.partition("=")
            value = value.strip().replace("{root}", str(self.tree)).replace("{temp}", str(self.temp / "env"))
            if "{temp}" in line and not Path(value).suffix:
                Path(value).mkdir(parents=True, exist_ok=True)
            env[name.strip()] = value
        return env

    # AltCover
    def altcover(self):
        plan = self.test_plan("AltCover")
        if len(plan) == 4:
            return plan
        mine, late, tests, plan, found = plan
        exe = find_tool("altcover", "altcover")
        both = {p: l for p, l in {**mine, **late}.items() if self.project_of(p) in plan}
        if not exe:
            return "missing", "not installed", [], list(both)
        end, env = time.monotonic() + self.limit, self.test_env()
        hits, reds = {}, []
        for i, t in enumerate(sorted({t for ts in plan.values() for t in ts})):
            report = self.temp / f"cover-{i}.xml"
            if not self.cover(exe, t, tests[t], [p for p, ts in plan.items() if t in ts], report, end, env):
                reds.append(t)
            for p, n, visits in self.visits(report):
                if n in both.get(p, ()):
                    hits[(p, n)] = max(hits.get((p, n), 0), visits)
        for p in sorted({p for p, _ in hits}):
            for a, b in spans(sorted(n for (q, n), v in hits.items() if q == p and not v)):
                found.append((p, a, "no test runs this line" if a == b else f"no test runs lines {a} to {b}"))
        ok = sum(1 for v in hits.values() if v)
        words = f"{ok} of {len(hits)} changed lines run by tests" if hits else "no executable line changed"
        return "ran", words + (f"; tests failed in {', '.join(reds)}" if reds else ""), found, []

    def cover(self, exe, test, expr, products, report, end, env):
        """Build one test project, instrument a copy of its output and run its tests. True when they all passed."""
        def step(what, cmd, use):
            code, out, why = run(cmd, self.tree, end - time.monotonic(), use, True)
            if code != 0:
                raise Failed(f"{what} {test}: " + (why or last_line(out)))
            return out
        self.restore([test])
        step("build of", ["dotnet", "build", self.tree / test, "--no-restore", "-nologo", "-v", "q"], self.env)
        dll = Path(step("reading", ["dotnet", "msbuild", self.tree / test, "-getProperty:TargetPath", "-nologo"], self.env).strip())
        if not dll.is_file():
            raise Failed(f"{test}: its built test assembly was not found (more than one target framework?)")
        names = "|".join(re.escape(self.assembly(p)) for p in products)
        woven = dll.parent.with_name(dll.parent.name + ".cov")
        step("instrumenting", [exe, "-i", dll.parent, "-o", woven, "-s", f"?^({names})$", "-r", report], env)
        args = ["vstest", woven / dll.name] + ([f"--TestCaseFilter:{expr}"] if expr else [])
        code, out, why = run([exe, "runner", "-x", "dotnet", "-r", woven, "-w", self.tree, "--", *args], self.tree, end - time.monotonic(), env, True)
        if code is None:
            raise Failed(f"tests of {test}: {why}")
        if not re.search(r"Total tests: *[1-9]|Total: *[1-9]", out):
            raise NoTest(f"no test of {test} matches the filter {expr or '(none)'}")
        return code == 0

    def visits(self, report):
        """Every line AltCover's report holds: (file, line, how often a test ran it)."""
        for mod in ET.parse(report).iter("Module"):
            files = {f.get("uid"): self.local(f.get("fullPath")) for f in mod.iter("File")}
            for sp in mod.iter("SequencePoint"):
                for n in range(int(sp.get("sl")), int(sp.get("el")) + 1):
                    yield files.get(sp.get("fileid")), n, int(sp.get("vc"))

    def assembly(self, project):
        code, out, why = run(["dotnet", "msbuild", self.tree / project, "-getProperty:AssemblyName", "-nologo"], self.tree, 120, self.env)
        if code != 0:
            raise Failed(f"{project}: " + (why or last_line(out)))
        return out.strip()

    # Stryker.NET
    def stryker(self):
        plan = self.test_plan("Stryker.NET")
        if len(plan) == 4:
            return plan
        mine, late, tests, plan, found = plan
        exe = find_tool("stryker", "dotnet-stryker")
        both = {p: l for p, l in {**mine, **late}.items() if self.project_of(p) in plan}
        if not exe:
            return "missing", "not installed", [], list(both)
        end, env, tally, owed, why_owed = time.monotonic() + self.limit, self.test_env(), {}, [], ""
        # This unit's own lines first, then what earlier units owe, for as long as the limit lasts.
        jobs = [(home, part) for part in (mine, late) for home in plan if any(self.project_of(p) == home for p in part)]
        for i, (home, part) in enumerate(jobs):
            files = {p: l for p, l in part.items() if self.project_of(p) == home}
            try:
                self.restore([home, *plan[home]])
                mutants = self.mutate(exe, home, {t: tests[t] for t in plan[home]}, files, self.temp / f"stryker-{i}", end, env)
            except Failed as e:
                owed += files
                why_owed = why_owed or f"{home}: {e}"
                continue
            for p, line, status, what in mutants:
                tally[status] = tally.get(status, 0) + 1
                if status in ALIVE:
                    found.append((p, line, what))
        alive = sum(tally.get(s, 0) for s in ALIVE)
        killed = tally.get("Killed", 0) + tally.get("Timeout", 0)
        words = f"{killed} of {killed + alive} mutants on the changed lines caught" if killed + alive else "no mutant on the changed lines"
        if owed:
            words = why_owed + (f"; {words} in the rest" if len(owed) < len(both) else "")
        return "owed" if owed else "ran", words, found, owed

    def mutate(self, exe, home, tests, files, out, end, env):
        """Run Stryker on these lines of one project: (file, line, status, what it changed) for each mutant on them."""
        folder = (self.tree / home).parent
        patterns = []
        for p, lines in files.items():
            rel = Path(os.path.relpath(self.tree / p, folder)).as_posix()
            patterns += [rel + "{%d..%d}" % s for s in char_spans((self.tree / p).read_bytes(), lines)]
        conf = {"project": Path(home).name, "test-projects": [str(self.tree / t) for t in tests], "mutate": patterns,
                "reporters": ["json"], "concurrency": self.workers, "thresholds": {"high": 80, "low": 60, "break": 0}}
        filters = "|".join(sorted({e for e in tests.values() if e}))
        if filters:
            conf["test-case-filter"] = filters
        out.mkdir(parents=True)
        (out / "config.json").write_text(json.dumps({"stryker-config": conf}), encoding="utf-8")
        code, text, why = run([exe, "-f", out / "config.json", "-O", out / "out"], folder, end - time.monotonic(), env, True)
        if code is not None and re.search(r"Number of tests found: 0 |No test (is available|matches)|no tests? (was|were)? ?found", text, re.I):
            raise NoTest(f"no test matches the filter {filters or '(none)'}")
        report = out / "out" / "reports" / "mutation-report.json"
        if code is None or not report.is_file():
            raise Failed(why or last_line(text))
        data = {self.local(k): v["mutants"] for k, v in json.loads(report.read_text(encoding="utf-8-sig"))["files"].items()}
        # A file Stryker never saw is not a file with nothing to mutate.
        lost = [p for p in files if p not in data]
        if lost:
            raise Failed("Stryker's report does not hold " + ", ".join(lost))
        return [(p, m["location"]["start"]["line"], m["status"], mutant_words(m)) for p, lines in files.items() for m in data[p]
                if m["status"] != "Ignored" and lines & set(range(m["location"]["start"]["line"], m["location"]["end"]["line"] + 1))]


ALIVE = ("Survived", "NoCoverage")


def mutant_words(m):
    new = " ".join((m.get("replacement") or "").split())[:80]
    return f"{m['mutatorName']}: no test {'notices' if m['status'] == 'Survived' else 'reaches'} it" + (f" as `{new}`" if new else "")


class Failed(Exception):
    """A tool did not finish: its files are owed."""


class NoTest(Exception):
    """No test was run, so nothing was measured: the filter or CLAUDE.md is put right, and it is run again."""


def spans(numbers):
    out = []
    for n in numbers:
        if out and n == out[-1][1] + 1:
            out[-1][1] = n
        else:
            out.append([n, n])
    return out


def char_spans(raw, lines):
    """Changed lines as Stryker's {start..end} character spans, counted as .NET counts them (UTF-16, no BOM)."""
    text = raw.decode("utf-8-sig", "replace")
    at, starts = 0, []
    for line in re.findall(r"[^\r\n]*(?:\r\n|\r|\n)|[^\r\n]+$", text):
        starts.append(at)
        at += len(line.encode("utf-16-le")) // 2
    starts.append(at)
    return [(starts[a - 1], starts[min(b, len(starts) - 1)]) for a, b in spans(sorted(lines)) if a < len(starts)]


def find_tool(folder, exe):
    for p in (tools_dir() / folder / (exe + ".exe"), tools_dir() / folder / exe):
        if p.exists():
            return p
    more = [Path(os.environ[v]) / "Cppcheck" / "cppcheck.exe" for v in ("ProgramFiles", "ProgramFiles(x86)") if exe == "cppcheck" and v in os.environ]
    return shutil.which(exe) or next((p for p in more if p.exists()), None)


# ---- the four commands

def start_of(repo, given, head):
    """The commit the unit started from: given, else where it left the trunk, else (on the trunk) after the last unit."""
    if given:
        return repo.sha(given)
    trunk = repo.trunk()
    if repo.git("rev-parse", "--abbrev-ref", "HEAD").strip() == trunk:
        return repo.git("log", "-1", "--format=%H", "--extended-regexp", "--grep=^report: unit ", head).strip()
    return repo.git("merge-base", head, repo.sha(f"origin/{trunk}") or trunk).strip()


def owed_work(repo, head):
    """What earlier units still owe at head: {tool: {file: lines}}, and the OWED rows it comes from."""
    here = set(repo.files(head))
    records = [parse_record(repo.show(head, n).decode("utf-8", "replace")) for n in here if re.match(rf"{RECORDS}/[^/]+\.md$", n)]
    rows = {o for r in records for o in r["owed"]} - {p for r in records for p in r["paid"]}
    out = {}
    for row in sorted(rows):
        tool, path, base, tip = row.split(" | ")
        if path in here and repo.sha(tip):
            ours = set(repo.git("rev-list", f"{base}..{tip}", check=False).split())
            blame = repo.git("blame", "-s", "-l", "--root", head, "--", path, check=False).splitlines()
            lines = {i for i, l in enumerate(blame, 1) if l[:40] in ours}
            if lines:
                out.setdefault(tool, {}).setdefault(path, set()).update(lines)
    return out, sorted(rows)


def run_tools(c):
    """All five, one after another: memory is short on the PCs, and some tests are timing-sensitive."""
    results = {}
    try:
        c.open_tree()
        for tool, call, exts in (("Lizard", c.lizard, LIZARD_EXT), ("Roslynator", c.roslynator, {".cs"}), ("Cppcheck", c.cppcheck, C_EXT),
                                 ("AltCover", c.altcover, {".cs"}), ("Stryker.NET", c.stryker, {".cs"})):
            t = time.monotonic()
            try:
                results[tool] = call()
            except NoTest as e:
                results[tool] = ("missing", str(e), [], [])
            except Failed as e:
                results[tool] = ("owed", str(e), [], [p for part in c.for_tool(tool, exts) for p in part])
            print(f"CODE-CHECK: {tool} {results[tool][0]} - {results[tool][1]} ({(time.monotonic() - t) / 60:.1f} min)", flush=True)
    finally:
        c.close()
    return results


def finding_key(repo, ref, f):
    """What makes a finding the same one in the next run: its line of code, wherever the line has moved to."""
    file, _, n = f["where"].rpartition(":")
    lines = (repo.show(ref, file) or b"").decode("utf-8-sig", "replace").splitlines()
    return f["tool"], file, re.sub(r"lines? [\d to]+", "", f["what"]), "".join(lines[int(n) - 1:int(n)]).strip()


def number_findings(repo, head, results, path):
    """The findings as rows of the record, each with the answer the last run's record had for it."""
    old = parse_record(path.read_text(encoding="utf-8")) if path.exists() else {}
    then = repo.sha(old.get("CHECKED", "")) if old else ""
    kept = {finding_key(repo, then, f): f["answer"] for f in old["findings"] if f["answer"]} if then else {}
    rows = [{"tool": tool, "where": f"{p}:{n}", "what": what} for tool in TOOLS for p, n, what in results[tool][2]]
    for i, f in enumerate(rows, 1):
        f.update(id=f"F{i}", answer=kept.get(finding_key(repo, head, f), "") if kept else "")
    return rows


def record_text(unit, head, base, a, lines, results, due, rows, minutes):
    # A row an earlier unit owes stays in that unit's record; what this run did of it is named here as paid.
    still = {(t, p) for t in TOOLS for p in results[t][3]}
    exts = {Path(p).suffix.lower() for p in lines}
    out = [f"# Outside tools: {unit}", "", "Written by `tools/standard/code-check.py` (STD-DEC-035). Not edited by hand.", "",
           f"CHECKED: {head}", f"BASE: {base}", f"WHEN: {dt.datetime.now().astimezone():%Y-%m-%d %H:%M %z} on {platform.node()}, {minutes:.0f} min"]
    if a.filter:
        out.append(f"FILTER: only the tests matching {a.filter}")
    out += [f"FILE: {p}" for p in sorted(lines)] or ["No code changed."]
    if exts & UNREAD_EXT:
        out.append(f"NOT READ BY ANY OF THE FIVE: {', '.join(sorted(exts & UNREAD_EXT))}")
    if exts & C_EXT:
        out.append("C AND C++: no coverage and no mutation testing; no tool is chosen for them yet")
    out += [f"OWED: {t} | {p} | {base} | {head}" for t, p in sorted(still) if p in lines]
    out += [f"PAID: {row}" for row in due if tuple(row.split(" | ")[:2]) not in still and results[row.split(" | ")[0]][0] != "missing"]
    out += ["", "| Tool | State | Result |", "|---|---|---|"]
    out += [f"| {t} | {results[t][0]} | {results[t][1].replace('|', chr(92) + '|')} |" for t in TOOLS]
    out += ["", "| Finding | Tool | Where | What | Answer |", "|---|---|---|---|---|", *map(finding_row, rows)] if rows else ["", "No findings."]
    return "\n".join(out) + "\n"


def do_run(repo, a):
    unit, head = unit_name(repo, a.unit), repo.sha("HEAD")
    dirty = [l[3:] for l in repo.git("status", "--porcelain", "--untracked-files=no").splitlines() if is_code(l[3:].strip('"'))]
    if dirty:
        raise Stop("commit first; the tools read the last commit, and these are changed since: " + ", ".join(dirty[:5]))
    base = start_of(repo, a.base, head)
    if not base:
        raise Stop("where did this unit start? say it with --base <commit>")
    lines = {p: l for p, l in repo.changed(base, head).items() if is_code(p)}
    owed, due = owed_work(repo, head)
    started = time.monotonic()
    results = run_tools(Check(repo, head, base, lines, owed, a.filter))
    name = record_name(unit)
    path = repo.root / name
    rows = number_findings(repo, head, results, path)
    text = record_text(unit, head, base, a, lines, results, due, rows, (time.monotonic() - started) / 60)
    path.parent.mkdir(exist_ok=True)
    path.write_bytes(text.encode("utf-8"))
    open_ = [r for r in rows if not r["answer"]]
    for r in open_[:40]:
        print(f"CODE-CHECK: {r['id']} {r['tool']} {r['where']} {r['what']}")
    if len(open_) > 40:
        print(f"CODE-CHECK: and {len(open_) - 40} more in {name}")
    missing = [t for t in TOOLS if results[t][0] == "missing"]
    print(f"CODE-CHECK: {summary(parse_record(text))}; record {name}, commit it")
    if missing:
        print(f"CODE-CHECK: TO DO - {', '.join(missing)} did not run: --install puts a missing tool in, and CLAUDE.md names the tests")
    return 1 if open_ or missing else 0


def summary(r):
    states = {s: [t for t in TOOLS if r["tools"].get(t, ("missing",))[0] == s] for s in ("ran", "n/a", "owed", "missing")}
    parts = [f"{', '.join(v)} {w}" for s, w in (("ran", "ran"), ("n/a", "not for this code"), ("owed", "OWED to the next unit"), ("missing", "MISSING")) for v in [states[s]] if v]
    n = len(r["findings"])
    left = sum(1 for f in r["findings"] if not f["answer"])
    return "; ".join(parts) + (f"; {n} findings, {left} unanswered" if n else "; no findings")


def do_keep(repo, a):
    if not a.why or len(a.why.split()) < 3:
        raise Stop("--why needs the reason this finding stays, in words")
    path = repo.root / record_name(unit_name(repo, a.unit))
    if not path.exists():
        raise Stop(f"there is no {path.name} yet; run the tools first")
    want, hit = a.keep.replace("\\", "/"), []

    def answer(f):
        file = f["where"].rpartition(":")[0]
        if want in (f["id"], f["tool"], f["where"], f["what"].split(" ")[0]) or fnmatch.fnmatch(file, want):
            hit.append(f["id"])
            return "Kept: " + " ".join(a.why.split())
        return None
    text = set_answers(path.read_text(encoding="utf-8"), answer)
    if not hit:
        raise Stop(f"no finding matches {a.keep}")
    path.write_bytes(text.encode("utf-8"))
    print(f"CODE-CHECK: {', '.join(hit)} answered; {summary(parse_record(text))}")
    return 0


def do_verify(repo, a):
    """Reads commits only, never the working tree, so the merge queue can ask about a unit it has not checked out."""
    head = repo.sha(a.head)
    base = start_of(repo, a.base, head) if head else ""
    if not base:
        raise Stop("where did this unit start? say it with --base <commit>")
    base = repo.git("merge-base", base, head).strip()
    code = [p for p in changed_names(repo, base, head) if is_code(p)]
    if not code:
        print("CODE-CHECK: OK - no code changed")
        return 0
    why, name, r = judge(repo, base, head, code)
    print(f"CODE-CHECK: NOT DONE - {why}" if why else f"CODE-CHECK: OK - {summary(r)} ({name})")
    return 1 if why else 0


def changed_names(repo, a, b, *where):
    names = repo.git("diff", "--name-only", "-z", "--diff-filter=AMR", a, b, *where).strip("\0")
    return names.split("\0") if names else []


def judge(repo, base, head, code):
    """(what is missing or nothing, the record's name, the record) for a unit that changed this code."""
    names = changed_names(repo, base, head, "--", RECORDS)
    records = [(p, parse_record(repo.show(head, p).decode("utf-8", "replace"))) for p in names]
    records = [(p, r) for p, r in records if set(code) <= set(r["files"])]
    if not records:
        return f"no record in {RECORDS}/ covers the {len(code)} code files changed; run tools/standard/code-check.py and commit it", "", None
    name, r = max(records, key=lambda x: int(repo.git("rev-list", "--count", x[1].get("CHECKED", ""), check=False).strip() or 0))
    at = repo.sha(r.get("CHECKED", ""))
    if not at or repo.git("merge-base", at, head, check=False).strip() != at:
        return f"{name} was made at a commit that is not in this branch", name, r
    since = [p for p in repo.git("diff", "--name-only", "-z", at, head).strip("\0").split("\0") if p and is_code(p)]
    missing = [t for t in TOOLS if r["tools"].get(t, ("missing",))[0] == "missing"]
    left = [f["id"] for f in r["findings"] if not f["answer"]]
    why = ""
    if since:
        why = f"code changed after the tools ran at {at[:8]}: {', '.join(since[:5])}; run them again"
    elif missing:
        why = f"{', '.join(missing)} did not run and could have: {name}"
    elif left:
        why = f"{len(left)} findings are neither fixed nor answered: {', '.join(left[:10])} in {name}"
    return why, name, r


def do_install(repo, a):
    """The pre-check Night Shift ships does the installing; it is run on a stub, so nothing is written here."""
    for near in repo.root.parent.glob("*/NightShift/running.json"):
        raise Stop(f"a night is running ({near}); nothing is installed under it")
    home = Path(os.environ.get("USERPROFILE") or Path.home())
    check = next((p for p in (home / ".claude/skills/nightshift/scripts/precheck.py", repo.root / "NightShift/skill/scripts/precheck.py") if p.exists()), None)
    if not check:
        raise Stop("Night Shift is on neither this PC nor in this repository; its pre-check is what installs the tools")
    kinds = {Path(p).suffix.lower() for p in repo.files("HEAD")}
    for lang, exts, name, text in (("csharp", {".cs"}, "a.cs", "class A { }\n"), ("c", C_EXT, "a.c", "int a(void) { return 0; }\n")):
        if not kinds & exts:
            continue
        with tempfile.TemporaryDirectory() as t:
            subprocess.run(["git", "init", "-q", t], check=True)
            (Path(t) / name).write_text(text, encoding="utf-8")
            code, out, why = run([sys.executable, check, "--language", lang, "--repo", t], t, 3600)
            print(out if code is not None else f"CODE-CHECK: the pre-check {why}")
    rules = tools_dir() / "analyzers"
    if ".cs" in kinds and not list(rules.glob("roslynator.analyzers.*/analyzers/dotnet/roslyn*/cs")):
        url = f"https://api.nuget.org/v3-flatcontainer/roslynator.analyzers/{ANALYZERS}/roslynator.analyzers.{ANALYZERS}.nupkg"
        try:
            with urllib.request.urlopen(url, timeout=120) as r:
                zipfile.ZipFile(io.BytesIO(r.read())).extractall(rules / f"roslynator.analyzers.{ANALYZERS}")
        except (OSError, zipfile.BadZipFile) as e:
            raise Stop(f"Roslynator's analyzers could not be fetched: {e}")
        print(f"CODE-CHECK: Roslynator.Analyzers {ANALYZERS} put in {rules}")
    return 0


def main():
    ap = argparse.ArgumentParser(description="Every line a unit changed, through the five outside tools (STD-DEC-035)")
    ap.add_argument("--unit", help="the unit's number; read from the branch unit/<n> where it is one")
    ap.add_argument("--base", help="where the unit started; where absent, where it left the trunk, or on the trunk the last unit's report")
    ap.add_argument("--filter", default="", help="run only the tests matching this, on top of CODE-CHECK-TESTS")
    ap.add_argument("--keep", metavar="WHICH")
    ap.add_argument("--why", default="")
    ap.add_argument("--verify", action="store_true")
    ap.add_argument("--head", default="HEAD", help="with --verify: the commit to ask about")
    ap.add_argument("--install", action="store_true")
    a = ap.parse_args()
    for s in (sys.stdout, sys.stderr):
        s.reconfigure(encoding="utf-8", errors="replace")
    try:
        r = subprocess.run(["git", "rev-parse", "--show-toplevel"], capture_output=True, text=True, encoding="utf-8")
        if r.returncode:
            raise Stop("not inside a git repository")
        repo = Repo(r.stdout.strip())
        return (do_verify if a.verify else do_install if a.install else do_keep if a.keep else do_run)(repo, a)
    except Stop as e:
        print(f"CODE-CHECK: CANNOT RUN - {e}")
        return 2


if __name__ == "__main__":
    sys.exit(main())
