#!/usr/bin/env python3
"""Save tasks for tonight, or start a night, from a choice made in the Atlas. No questions asked.

  python start.py save --token TOKEN      put the chosen tasks in NightShift/queue.json
  python start.py go   --token TOKEN      start a night now on what the token names
  python start.py go   --queue            start a night now on the tasks saved for tonight
  python start.py rebuild [--fresh]       start rebuilding the Atlas now (after a major change to the product)

The Atlas page builds the token: the developer ticks tasks, or picks a target and a night type, and presses a
Copy button. Everything the start needs is in it, so the developer's part in Claude Code is one paste.

`go` does every check that needs no judgement, creates the night's branch, writes NightShift/running.json,
draws and opens the live page, and prints either NIGHTSHIFT STARTED or NIGHTSHIFT BLOCKED with the reason.
Standard library only.
"""
import argparse
import base64
import datetime as dt
import json
import re
import subprocess
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import open_atlas  # noqa: E402
import progress    # noqa: E402

TYPE_NAME = {"tests": "test sufficiency", "mutation": "mutation testing", "bugfix": "bug fixing",
             "refactor": "refactoring", "complexity": "complexity", "static": "static analysis", "tasks": "tasks"}


def now():
    return dt.datetime.now().replace(microsecond=0)


def decode(token):
    t = re.sub(r"\s+", "", token or "")
    t = t.split("token:")[-1]
    t += "=" * (-len(t) % 4)
    return json.loads(base64.urlsafe_b64decode(t.encode("ascii")).decode("utf-8"))


def read_version(folder):
    try:
        return (Path(folder) / "VERSION").read_text(encoding="utf-8-sig").strip()
    except OSError:
        return ""


def git(repo, *args):
    try:
        r = subprocess.run(["git", "-C", str(repo), *args], capture_output=True)
    except OSError as e:
        return 127, str(e)
    return r.returncode, ((r.stdout or b"") + (r.stderr or b"")).decode("utf-8", "replace").strip()


def next_number(*lists):
    n = 0
    for lst in lists:
        for t in lst or []:
            m = re.match(r"T-(\d+)$", str((t or {}).get("id", "")))
            if m:
                n = max(n, int(m.group(1)))
    return n + 1


def resolve(payload, rec, repo):
    """Turn the token's items into whole tasks. Known IDs come from tasks.json; anything else becomes a new task
    that the night writes out in full when it reaches it."""
    ns = repo / "NightShift"
    known = open_atlas.load_file(rec["root"] / "NightShift" / "tasks.json", []) or []
    queue = open_atlas.load_file(ns / "queue.json", []) or []
    by_id = {t.get("id"): t for t in known if isinstance(t, dict)}
    number = next_number(known, queue)
    out = []
    for it in payload.get("items") or []:
        if it.get("id") and it["id"] in by_id:
            out.append(dict(by_id[it["id"]]))
            continue
        text = " ".join(str(it.get("text") or "").split())
        if not text:
            continue
        out.append({"id": f"T-{number}", "title": text[:110] + ("..." if len(text) > 110 else ""), "night_type": it.get("night_type"),
                    "files": it.get("files") or [], "what": text, "from": payload.get("from") or {}, "status": "open",
                    "needs_detail": True})
        number += 1
    return out, queue


def save(repo, payload):
    rec = open_atlas.fresh_records(repo)
    repo = rec["repo"]
    tasks, queue = resolve(payload, rec, repo)
    if not tasks:
        print("NIGHTSHIFT: nothing to save. The paste named no tasks.")
        return 1
    have = {t.get("id") for t in queue}
    stamp = now().isoformat()
    added = []
    for t in tasks:
        if t["id"] in have:
            continue
        t["queued"] = stamp
        queue.append(t)
        added.append(t)
    ns = repo / "NightShift"
    progress.ensure_ignored(ns)
    (ns / "queue.json").write_text(json.dumps(queue, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"NIGHTSHIFT SAVED {len(added)} task{'' if len(added) == 1 else 's'} for tonight"
          + (f" ({len(tasks) - len(added)} already saved)" if len(added) != len(tasks) else "") + ":")
    for t in queue:
        print(f"  {t['id']}  {t.get('title', '')}")
    print("They will be offered first at the next /nightshift. To start a night on them without questions: /nightshift run task")
    return 0


def blocked(reasons):
    print("NIGHTSHIFT BLOCKED. The night did not start.")
    for r in reasons:
        print("  - " + r)
    return 2


def go(repo, payload, from_queue):
    rec = open_atlas.fresh_records(repo)
    repo = rec["repo"]
    ns = repo / "NightShift"
    settings = rec["settings"]
    why = []

    pre = open_atlas.load_file(ns / "precheck.json")
    if not pre:
        return blocked(["The pre-check has not been run for this repository on this machine. Run NightShift\\precheck-csharp.bat or NightShift\\precheck-c.bat."])
    if not pre.get("ok"):
        why.append("The pre-check says this machine is not ready. Run it again and do what it lists.")
    mine, theirs = read_version(HERE.parent), read_version(ns / "skill")
    if theirs and mine and mine != theirs:
        why.append(f"The repository holds nightshift {theirs} and {mine} is installed. Run the pre-check in NightShift, then start a fresh Claude Code session.")
    if not (ns / "atlas" / "atlas.json").exists() and not (rec["root"] / "NightShift" / "atlas" / "atlas.json").exists():
        why.append("There is no Atlas yet. Type /nightshift to build it first.")
    run = open_atlas.load_file(ns / "running.json")
    if run and not (run.get("progress") or {}).get("ended"):
        stop = progress.parse(run.get("stop_at"))
        if stop is None or now() < stop + dt.timedelta(minutes=60):
            why.append(f"A night is already running: {run.get('night_type')} on {(run.get('target') or {}).get('name')}. One at a time.")

    # ---- what the night will work on
    if from_queue:
        tasks = open_atlas.load_file(ns / "queue.json", []) or []
        if not tasks:
            why.append("No tasks are saved for tonight. Tick some in the Atlas, or type /nightshift.")
        payload = {}
    else:
        tasks, queue = resolve(payload, rec, repo)
    target = payload.get("target")
    night_type = payload.get("night_type")
    if tasks:
        kinds = {t.get("night_type") for t in tasks}
        night_type = kinds.pop() if len(kinds) == 1 and None not in kinds else "tasks"
        files = []
        for t in tasks:
            files += [f for f in (t.get("files") or []) if f not in files]
        name = tasks[0].get("title", "") if len(tasks) == 1 else f"{len(tasks)} tasks ({', '.join(t['id'] for t in tasks)})"
        target = {"type": "tasks", "name": name, "files": files}
    elif not (target and night_type):
        why.append("The paste named no tasks and no target. Copy it again from the Atlas.")
    if night_type and night_type != "tasks" and (pre.get("ready") or {}).get(night_type) is False:
        why.append(f"{TYPE_NAME.get(night_type, night_type)} nights are not ready on this machine: {(pre.get('not_yet') or {}).get(night_type, 'the pre-check lists what is missing')}.")
    if why:
        return blocked(why)

    hours = float(payload.get("hours") or settings.get("default_hours") or 4)
    started = now()
    date = started.date().isoformat()
    branch = based_on = None
    notes = []
    if rec["use_git"]:
        main_branch = settings.get("main_branch") or "main"
        based_on = rec["waiting"][-1] if rec["waiting"] else main_branch
        code, out = git(repo, "branch", "--list", f"night/{date}*", "--format=%(refname:short)")
        taken = set(out.split()) if code == 0 else set()
        branch, n = f"night/{date}", 1
        while branch in taken:
            n += 1
            branch = f"night/{date}-{n}"
        code, dirty = git(repo, "status", "--porcelain", "--untracked-files=no")
        changed = [l[3:].strip().strip('"') for l in dirty.splitlines() if l.strip()] if code == 0 else []
        changed = [c for c in changed if not c.replace("\\", "/").startswith("NightShift/")]
        clash = sorted({c for c in changed for f in (target.get("files") or []) if c.replace("\\", "/").lower() == str(f).replace("\\", "/").lower()})
        if clash:
            return blocked(["You have uncommitted changes in files the night would work on: " + ", ".join(clash[:8]),
                            "Commit them or set them aside, then paste again."])
        if changed:
            notes.append(f"{len(changed)} of your files have uncommitted changes ({', '.join(changed[:4])}{' ...' if len(changed) > 4 else ''}). "
                         "The night leaves them alone and they stay in your working tree.")
        code, out = git(repo, "switch", "-c", branch, based_on)
        if code != 0:
            return blocked([f"Could not create the night's branch {branch} from {based_on}:", out.splitlines()[-1] if out else "git gave no message"])

    stamp = started.isoformat()
    run = {"started": stamp, "stop_at": (started + dt.timedelta(hours=hours)).isoformat(), "target": target,
           "night_type": night_type, "branch": branch, "based_on": based_on, "started_from": "atlas",
           "tasks": tasks,
           "progress": {"phase": "Starting", "note": "", "counts": {"findings": 0, "changes": 0}, "updated": stamp,
                        "log": [{"time": stamp, "text": "Started from the Atlas"}]}}
    progress.ensure_ignored(ns)
    (ns / "running.json").write_text(json.dumps(run, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    progress.draw_live(repo, run)
    live = ns / "live.html"
    if live.exists():
        open_atlas.open_page(live, True)

    stop = started + dt.timedelta(hours=hours)
    print("NIGHTSHIFT STARTED")
    print("  night    : " + (target.get("name") if night_type == "tasks" else f"{TYPE_NAME.get(night_type, night_type)} on {target.get('name')}"))
    for t in tasks:
        print(f"             {t['id']}  {t.get('title', '')}")
    if branch:
        print(f"  branch   : {branch}, from {based_on}" + (" (a night still waiting for review)" if rec["waiting"] else ""))
    print(f"  stops at : {stop:%H:%M} ({hours:g} h)")
    print(f"  live page: {live}")
    for n in notes:
        print(f"  note     : {n}")
    print("You can leave now.")
    return 0


def rebuild(repo, fresh):
    rec = open_atlas.fresh_records(repo)
    repo = rec["repo"]
    ns = repo / "NightShift"
    settings = rec["settings"]
    why = []
    pre = open_atlas.load_file(ns / "precheck.json")
    if not pre:
        return blocked(["The pre-check has not been run for this repository on this machine. Run NightShift\\precheck-csharp.bat or NightShift\\precheck-c.bat."])
    if not pre.get("ok"):
        why.append("The pre-check says this machine is not ready. Run it again and do what it lists.")
    mine, theirs = read_version(HERE.parent), read_version(ns / "skill")
    if theirs and mine and mine != theirs:
        why.append(f"The repository holds nightshift {theirs} and {mine} is installed. Run the pre-check in NightShift, then start a fresh Claude Code session.")
    if not (ns / "atlas" / "atlas.json").exists():
        why.append("There is no Atlas to rebuild. Type /nightshift to build the first one.")
    run = open_atlas.load_file(ns / "running.json")
    if run and not (run.get("progress") or {}).get("ended"):
        stop = progress.parse(run.get("stop_at"))
        if stop is None or now() < stop + dt.timedelta(minutes=60):
            why.append(f"A night is already running: {run.get('night_type')} on {(run.get('target') or {}).get('name')}. One at a time.")
    if rec["waiting"]:
        why.append("Nights are waiting for review: " + ", ".join(rec["waiting"]) + ". Review them first (/nightshift review), "
                   "so the rebuild reads the code and the records they leave.")
    if rec["use_git"]:
        main_branch = settings.get("main_branch") or "main"
        code, cur = git(repo, "branch", "--show-current")
        if code == 0 and cur and cur != main_branch:
            why.append(f"The working tree is on {cur}. Switch to {main_branch} first: the Atlas is rebuilt on the main line.")
    if why:
        return blocked(why)
    hours = float(settings.get("default_hours") or 4)
    started = now()
    stamp = started.isoformat()
    run = {"started": stamp, "stop_at": (started + dt.timedelta(hours=hours)).isoformat(),
           "target": {"type": "atlas", "name": "Atlas rebuild", "files": []}, "night_type": "atlas",
           "branch": None, "based_on": None, "started_from": "atlas", "rebuild": "fresh" if fresh else "keep", "tasks": [],
           "progress": {"phase": "Starting", "note": "", "counts": {}, "updated": stamp,
                        "log": [{"time": stamp, "text": "Atlas rebuild started"}]}}
    progress.ensure_ignored(ns)
    (ns / "running.json").write_text(json.dumps(run, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    progress.draw_live(repo, run)
    live = ns / "live.html"
    if live.exists():
        open_atlas.open_page(live, True)
    print("NIGHTSHIFT STARTED")
    print("  night    : Atlas rebuild" + (", starting the map over" if fresh else ", keeping the names and places of what has not changed"))
    print("  changes  : only files under NightShift; no product or test code; on the main line, not pushed")
    print(f"  stops at : {started + dt.timedelta(hours=hours):%H:%M} at the latest; the first Atlas took minutes")
    print(f"  live page: {live}")
    print("  next     : at the next /nightshift it shows what changed and asks you to confirm it")
    print("You can leave now.")
    return 0


def main():
    ap = argparse.ArgumentParser(description="Save tasks for tonight or start a night, from the Atlas.")
    ap.add_argument("what", choices=["save", "go", "rebuild"])
    ap.add_argument("--fresh", action="store_true", help="rebuild: start the map over")
    ap.add_argument("--token")
    ap.add_argument("--queue", action="store_true", help="go: run the tasks saved for tonight")
    ap.add_argument("--repo", default=".")
    a = ap.parse_args()
    if a.what == "rebuild":
        return rebuild(a.repo, a.fresh)
    payload = {}
    if a.token:
        try:
            payload = decode(a.token)
        except Exception as e:
            print(f"NIGHTSHIFT BLOCKED. The token could not be read ({e}). Copy it again from the Atlas, whole.")
            return 2
    elif not (a.what == "go" and a.queue):
        print("NIGHTSHIFT BLOCKED. No token was given. Copy the command again from the Atlas, whole.")
        return 2
    return save(a.repo, payload) if a.what == "save" else go(a.repo, payload, a.queue and not a.token)


if __name__ == "__main__":
    sys.exit(main())
