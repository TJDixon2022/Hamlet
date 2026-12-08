#!/usr/bin/env python3
"""What the Results view of the Atlas needs and the tally alone does not hold.

For each night: the defects it fixed and the ones it reported (from its highlights, or for older nights from
the bold finding lines of its report), what it measured before and after, and how many tests it wrote.
render_atlas.py calls night_extras() and puts the result in the page; the page does the rest, so the Results
view can be filtered by period in the browser. Standard library only.
"""
import argparse
import datetime as dt
import json
import re
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
BUGS = ("bug_sev1", "bug_sev2", "bug_sev3")
CAT = {"failed_mutation": "Mutants no test noticed", "missing_tests": "Missing tests", "could_be_stronger": "Tests that could be stronger",
       "potential_bugs": "Suspected defects", "too_complex": "Functions too complex", "shared_state": "Shared state",
       "never_exercised": "Code nothing exercises", "hidden_errors": "Errors hidden or swallowed",
       "built_in_assumptions": "Built-in assumptions", "tests_prove_nothing": "Tests that prove nothing",
       "threading_memory": "Threading and memory"}
TYPE = {"tests": "Test sufficiency", "mutation": "Mutation testing", "bugfix": "Bug fixing", "refactor": "Refactoring",
        "complexity": "Complexity", "static": "Static analysis", "atlas": "Atlas", "tasks": "Tasks"}


def load(path, default=None):
    try:
        return json.loads(Path(path).read_text(encoding="utf-8-sig"))
    except (OSError, ValueError):
        return default


def clean(t):
    t = re.sub(r"`([^`]*)`", r"\1", str(t or ""))
    t = re.sub(r"\*\*([^*]*)\*\*", r"\1", t)
    return " ".join(t.split()).strip()


def sentence(t):
    t = clean(t).strip(" .;:")
    first = t.split(" ", 1)[0] if t else ""
    return t[:1].upper() + t[1:] if first.isalpha() and first.islower() else t


def defects_from_report(text):
    """Older nights wrote no highlights. Their reports head each finding with a bold line: read those."""
    out = []
    for key, body in re.findall(r"^\*\*([A-Z]\d+)\.\s*(.+?)\*\*\s*$", text or "", re.M):
        low = body.lower()
        fixed = bool(re.search(r"\bfixed\b", low)) and "not fixed" not in low
        sev = re.search(r"bug_sev(\d)", low)
        if not (fixed or sev):
            continue
        file = re.search(r"`([^`]+\.[A-Za-z]{1,4})`", body)
        what = body.split(": ", 1)[1] if ": " in body else body
        what = re.split(r"\s*\(fixed|\.\s*Fixed,|\.\s*Tests committed|\.\s*bug_sev", what)[0]
        out.append({"text": sentence(what), "file": file.group(1) if file else "", "fixed": fixed,
                    "sev": int(sev.group(1)) if sev else None})
    return out


def measures_of(n):
    if isinstance(n.get("measures"), list) and n["measures"]:
        return [m for m in n["measures"] if isinstance(m, dict) and "before" in m and "after" in m]
    text = " ; ".join([h.get("text", "") for h in n.get("highlights") or [] if h.get("kind") == "test"] + [n.get("summary") or ""])
    out, seen = [], set()
    for label, a, b in re.findall(r"([A-Za-z][\w .]{2,60}?) (?:from )?(\d+(?:\.\d+)?)% to (\d+(?:\.\d+)?)%", text):
        label = re.sub(r"^(.*\b(mutation score|coverage)( of)?|raised|and|the)\s+", "", label.strip(), flags=re.I).strip()
        label = re.sub(r"^(of|the)\s+", "", label, flags=re.I).strip()
        if not label or label.lower().startswith(("are now", "now at")):
            continue
        if re.fullmatch(r"\d+ files", label):
            label = f"{(n.get('target') or {}).get('name', 'Target')} ({label})"
        if label.lower() in seen:
            continue
        seen.add(label.lower())
        kind = "coverage" if "coverage" in text.lower() and "mutation" not in text.lower() else "mutation score"
        out.append({"label": label, "before": float(a), "after": float(b), "unit": "%", "what": kind})
    return out


def tests_of(n, report):
    if isinstance(n.get("tests_added"), int):
        return n["tests_added"]
    text = " ; ".join([h.get("text", "") for h in n.get("highlights") or []] + [n.get("summary") or ""])
    m = re.search(r"(\d+) tests in \d+ files", text) or re.search(r"(\d+) (?:new )?test cases", (report or "")[:4000]) \
        or re.search(r"(\d+) new tests", text)
    return int(m.group(1)) if m else 0


def night_extras(tally, root):
    """One entry per tally entry, in the same order."""
    out = []
    for n in tally:
        if n.get("night_type") == "atlas":
            out.append({})
            continue
        rp = Path(root) / str(n.get("report") or "").replace("\\", "/")
        try:
            report = rp.read_text(encoding="utf-8-sig", errors="replace") if n.get("report") and rp.is_file() else ""
        except OSError:
            report = ""
        fixed, reported = [], []
        hl = n.get("highlights") or []
        if hl:
            for h in hl:
                item = {"text": sentence(re.sub(r"^[A-Z]\d+:\s*", "", h.get("text", ""))), "file": h.get("file") or "", "sev": None}
                if h.get("kind") == "fix":
                    fixed.append(item)
                elif h.get("kind") in ("finding", "review"):
                    reported.append(item)
        else:
            for d in defects_from_report(report):
                (fixed if d["fixed"] else reported).append({"text": d["text"], "file": d["file"], "sev": d["sev"]})
        out.append({"fixed": fixed, "open": reported, "measures": measures_of(n), "tests": tests_of(n, report)})
    return out


