#!/usr/bin/env python3
"""Draw the Atlas fresh from the newest records and open it in the browser.

  python open_atlas.py [--repo PATH] [--no-open]

The Atlas page's colours depend on today's date, and the newest records may sit on a night branch that is
waiting for review, so the page is drawn at the moment it is opened, into a temporary folder. Nothing in the
repository is written. While a night is running, the live page NightShift/live.html is opened instead.

The output says which records were used and which nights are waiting for review. Standard library only.
"""
import argparse
import datetime as dt
import json
import os
import subprocess
import sys
import tempfile
import webbrowser
from pathlib import Path

HERE = Path(__file__).resolve().parent


def git(repo, *args):
    try:
        r = subprocess.run(["git", "-C", str(repo), *args], capture_output=True)
    except OSError:
        return None
    return r.stdout.decode("utf-8", errors="replace") if r.returncode == 0 else None


def load_text(text, default=None):
    try:
        return json.loads(text.lstrip("\ufeff")) if text is not None else default
    except ValueError:
        return default


def load_file(path, default=None):
    try:
        return json.loads(Path(path).read_text(encoding="utf-8-sig"))
    except (OSError, ValueError):
        return default


def repo_root(start):
    start = Path(start).resolve()
    top = git(start, "rev-parse", "--show-toplevel")
    if top:
        return Path(top.strip()), True
    p = start
    while True:
        if (p / "NightShift").is_dir():
            return p, False
        if p.parent == p:
            return start, False
        p = p.parent


def fresh_records(repo):
    """Where the newest records are. On git, a night branch that is waiting for review holds newer records
    than the working tree; they are copied to a temporary folder. Returns a dict:
    root (folder that holds NightShift/), source (words), waiting (branches or dates), settings, product."""
    repo, is_git = repo_root(repo)
    ns = repo / "NightShift"
    settings = load_file(ns / "settings.json", {}) or {}
    product = settings.get("product") or repo.name
    use_git = is_git and settings.get("vcs", "git") == "git"
    out = {"repo": repo, "root": repo, "source": "the working tree", "waiting": [], "settings": settings,
           "product": product, "use_git": use_git}
    if not use_git:
        tally = load_file(ns / "tally.json", []) or []
        out["waiting"] = [n.get("date", "?") for n in tally if n.get("review_status") == "pending"]
        return out
    main_branch = settings.get("main_branch") or "main"
    main_tally = load_text(git(repo, "show", f"{main_branch}:NightShift/tally.json"), None)
    if main_tally is None:
        main_tally = load_file(ns / "tally.json", []) or []
    settled = {n.get("branch") for n in main_tally if n.get("review_status") in ("reviewed", "none")}
    names = (git(repo, "branch", "--list", "night/*", "--format=%(refname:short)") or "").split()
    dated = []
    for b in names:
        if b in settled:
            continue
        when = (git(repo, "log", "-1", "--format=%ct", b) or "0").strip()
        dated.append((int(when or 0), b))
    out["waiting"] = [b for _, b in sorted(dated)]
    if not out["waiting"]:
        return out
    newest = out["waiting"][-1]
    atlas_txt = git(repo, "show", f"{newest}:NightShift/atlas/atlas.json")
    tally_txt = git(repo, "show", f"{newest}:NightShift/tally.json")
    if not (atlas_txt and tally_txt):
        return out
    tmp = Path(tempfile.gettempdir()) / "nightshift" / product / "records"
    (tmp / "NightShift" / "atlas").mkdir(parents=True, exist_ok=True)
    (tmp / "NightShift" / "atlas" / "atlas.json").write_text(atlas_txt, encoding="utf-8")
    (tmp / "NightShift" / "tally.json").write_text(tally_txt, encoding="utf-8")
    tasks_txt = git(repo, "show", f"{newest}:NightShift/tasks.json")
    tasks_file = tmp / "NightShift" / "tasks.json"
    if tasks_txt is not None:
        tasks_file.write_text(tasks_txt, encoding="utf-8")
    elif tasks_file.exists():
        tasks_file.unlink()
    for n in load_text(tally_txt, []) or []:
        rp = str(n.get("report") or "").replace("\\", "/")
        if not rp:
            continue
        txt = git(repo, "show", f"{newest}:{rp}")
        if txt is not None:
            dest = tmp / rp
            dest.parent.mkdir(parents=True, exist_ok=True)
            dest.write_text(txt, encoding="utf-8")
    out["root"], out["source"] = tmp, f"the night branch {newest}"
    return out


def draw(rec, out_path, running=None, view=None):
    """Draw the Atlas page from the records fresh_records() found. Returns False when there is no Atlas."""
    atlas_path = rec["root"] / "NightShift" / "atlas" / "atlas.json"
    tally_path = rec["root"] / "NightShift" / "tally.json"
    if not atlas_path.exists():
        return False
    out_path = Path(out_path)
    work = Path(tempfile.gettempdir()) / "nightshift" / rec["product"]
    work.mkdir(parents=True, exist_ok=True)
    work_atlas = work / "atlas.work.json"   # a survey, if one runs, must not write into the repository
    work_atlas.write_text(atlas_path.read_text(encoding="utf-8-sig"), encoding="utf-8")
    sys.path.insert(0, str(HERE))
    import render_atlas
    render_atlas.render(str(work_atlas), str(tally_path), str(out_path), running=running, quiet=True,
                        root=str(rec["root"]), tasks_path=str(rec["root"] / "NightShift" / "tasks.json"),
                        queue_path=str(rec["repo"] / "NightShift" / "queue.json"), view=view)
    return True


def open_page(path, do_open):
    if not do_open:
        return
    try:
        os.startfile(str(path))  # Windows
    except AttributeError:
        webbrowser.open(Path(path).as_uri())


def main():
    ap = argparse.ArgumentParser(description="Draw the nightshift Atlas fresh and open it.")
    ap.add_argument("--repo", default=".")
    ap.add_argument("--no-open", action="store_true", help="draw the page and report, without opening the browser")
    ap.add_argument("--view", choices=["map", "results"], default="map", help="which view of the Atlas to open on")
    a = ap.parse_args()
    repo, _ = repo_root(a.repo)
    ns = repo / "NightShift"

    run = load_file(ns / "running.json")
    if run and not (run.get("progress") or {}).get("ended"):
        stop = None
        try:
            stop = dt.datetime.fromisoformat(str(run.get("stop_at"))[:19])
        except ValueError:
            pass
        if a.view != "results" and (stop is None or dt.datetime.now() < stop + dt.timedelta(minutes=60)):
            live = ns / "live.html"
            if live.exists():
                open_page(live, not a.no_open)
                print(f"open_atlas: a night is running; opened the live page {live}")
            else:
                print("open_atlas: a night is running; there is no live page yet")
            return

    rec = fresh_records(repo)
    out = Path(tempfile.gettempdir()) / "nightshift" / rec["product"] / ("results.html" if a.view == "results" else "atlas.html")
    if not draw(rec, out, view=a.view):
        print("open_atlas: there is no Atlas yet")
        return
    open_page(out, not a.no_open)

    tally = load_file(rec["root"] / "NightShift" / "tally.json", []) or []
    print(f"open_atlas: Atlas drawn from {rec['source']} and opened: {out}")
    if rec["waiting"]:
        print("open_atlas: waiting for review: " + ", ".join(rec["waiting"]))
        for n in tally:
            if n.get("review_status") == "pending":
                found = sum(int(v or 0) for v in (n.get("found") or {}).values())
                ch = (n.get("changes") or {}).get("total")
                print(f"  {n.get('date')}: {n.get('night_type')} on {(n.get('target') or {}).get('name', '?')}, "
                      f"{found} findings" + (f", {ch} changes" if ch is not None else ""))
    else:
        print("open_atlas: nothing is waiting for review")
    last = [n for n in tally if n.get("night_type") != "atlas"] or tally
    if last:
        n = last[-1]
        print(f"open_atlas: last night {n.get('date')}: {n.get('night_type')} on {(n.get('target') or {}).get('name', '?')}, "
              f"review {n.get('review_status', '?')}")
    queue = load_file(ns / "queue.json", []) or []
    if queue:
        print("open_atlas: tasks saved for tonight: " + "; ".join(f"{t.get('id', '?')} {t.get('title', '')}" for t in queue))


if __name__ == "__main__":
    main()
