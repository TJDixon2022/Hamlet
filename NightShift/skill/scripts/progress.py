#!/usr/bin/env python3
"""Progress of a night. One command keeps three things in step: the status in NightShift/running.json,
the live Atlas page NightShift/live.html, and a one-line report in the night's own window.

The night reports:
  python progress.py --phase "Sorting mutants" --step 2 --of 4 --note "61 of 96 sorted" --set findings=4 changes=2
  python progress.py --note "batch 3 committed" --set tests=38
  python progress.py --note "mutation run, 212 of 640 mutants" --expect 25     a long step: next report within 25 minutes
  python progress.py --end "3 defects fixed, 41 tests, waiting for review"

Anyone can look, without starting Claude:
  python progress.py                 the status now
  python progress.py --watch 30      the status, refreshed every 30 seconds

Run it from the repository root, or pass --repo. Standard library only.
"""
import argparse
import datetime as dt
import json
import sys
import time
from pathlib import Path

HERE = Path(__file__).resolve().parent
STALE_MINUTES = 20      # with no word for this long, and no longer step announced, the night may have stopped
EXPECT_GRACE = 10       # minutes allowed past the time a long step said it would report by


def now():
    return dt.datetime.now().replace(microsecond=0)


def parse(t):
    try:
        return dt.datetime.fromisoformat(str(t)[:19])
    except ValueError:
        return None


def hm(minutes):
    minutes = max(0, int(round(minutes)))
    return f"{minutes // 60} h {minutes % 60:02d}"


def quiet_until(p):
    """The time until which silence is normal: the usual allowance, or longer when a long step was announced."""
    upd = parse(p.get("updated"))
    if not upd:
        return None
    limit = upd + dt.timedelta(minutes=STALE_MINUTES)
    exp = parse(p.get("expect_until"))
    if exp:
        limit = max(limit, exp + dt.timedelta(minutes=EXPECT_GRACE))
    return limit


def load(path, default=None):
    if not path.exists():
        return default
    with path.open(encoding="utf-8-sig") as f:
        return json.load(f)


def ensure_ignored(ns):
    """running.json and live.html are never committed."""
    gi = ns / ".gitignore"
    have = gi.read_text(encoding="utf-8-sig").splitlines() if gi.exists() else []
    missing = [n for n in ("running.json", "live.html", "precheck.json", "precheck.log", "queue.json", "atlas/atlas.before-rebuild.json") if n not in [h.strip() for h in have]]
    if missing:
        gi.write_text("\n".join([h for h in have if h.strip()] + missing) + "\n", encoding="utf-8")


def counts_text(p):
    return " | ".join(f"{k.replace('_', ' ')} {v}" for k, v in (p.get("counts") or {}).items())


def one_line(run):
    p = run.get("progress") or {}
    t0, t1 = parse(run.get("started")), parse(run.get("stop_at"))
    bits = [f"[{now():%H:%M}] nightshift", f"{run.get('night_type', '?')} on {(run.get('target') or {}).get('name', '?')}"]
    if p.get("ended"):
        bits.append("finished")
    elif p.get("phase"):
        bits.append((f"phase {p['step']} of {p['of']}: " if p.get("step") and p.get("of") else "") + p["phase"])
    if p.get("note"):
        bits.append(p["note"])
    if counts_text(p):
        bits.append(counts_text(p))
    if t0 and t1:
        bits.append(f"{hm((now() - t0).total_seconds() / 60)} of {hm((t1 - t0).total_seconds() / 60)}"
                    + ("" if p.get("ended") else f", stops {t1:%H:%M}"))
    return " | ".join(bits)


def draw_live(repo, run, final=False):
    """Redraw NightShift/live.html. Never lets a drawing problem stop the night.

    During the night the page is drawn from the working tree. At the end (final) it is drawn from the newest
    records, which on git are on the night's branch by then: the page the developer left open turns into the
    finished Atlas, with the night's summary, its tasks and its report, without anyone asking for it."""
    ns = repo / "NightShift"
    try:
        sys.path.insert(0, str(HERE))
        import open_atlas
        rec = open_atlas.fresh_records(repo) if final else {
            "repo": repo, "root": repo, "product": (open_atlas.load_file(ns / "settings.json", {}) or {}).get("product") or repo.name}
        open_atlas.draw(rec, ns / "live.html", running=run)
    except Exception as e:  # the night matters more than its picture
        print(f"progress: live page not redrawn ({e})")


def update(repo, a):
    ns = repo / "NightShift"
    path = ns / "running.json"
    run = load(path)
    if run is None:
        print("progress: NightShift/running.json not found; no night is running, nothing recorded")
        return
    ensure_ignored(ns)
    p = run.setdefault("progress", {})
    stamp = now().isoformat()
    if a.phase is not None:
        p["phase"] = a.phase
        p["note"] = ""
    for k in ("step", "of"):
        if getattr(a, k) is not None:
            p[k] = getattr(a, k)
    if a.note is not None:
        p["note"] = a.note
    p.pop("expect_until", None)
    if a.expect:
        p["expect_until"] = (now() + dt.timedelta(minutes=a.expect)).isoformat()
    counts = p.setdefault("counts", {})
    for item in a.set or []:
        k, _, v = item.partition("=")
        if k:
            counts[k.strip()] = int(v) if v.strip().lstrip("-").isdigit() else v.strip()
    if a.end is not None:
        p["ended"] = stamp
        p["note"] = a.end or p.get("note", "")
    p["updated"] = stamp
    text = a.end if a.end else " - ".join(x for x in (a.phase, a.note) if x) or counts_text(p)
    log = p.setdefault("log", [])
    if text:
        log.append({"time": stamp, "text": text})
        del log[:-40]
    path.write_text(json.dumps(run, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    draw_live(repo, run, final=a.end is not None)
    print(one_line(run))


def show(repo):
    ns = repo / "NightShift"
    run = load(ns / "running.json")
    if run is None:
        tally = load(ns / "tally.json", [])
        print("nightshift: no night is running.")
        if tally:
            n = tally[-1]
            print(f"  Last night: {n.get('date')}, {n.get('night_type')} on {(n.get('target') or {}).get('name', '?')}, "
                  f"review {n.get('review_status', '?')}.")
        waiting = [n for n in tally if n.get("review_status") == "pending"]
        if waiting:
            print(f"  Waiting for review: {', '.join(n.get('date', '?') for n in waiting)}.")
        return
    p = run.get("progress") or {}
    t0, t1, upd = parse(run.get("started")), parse(run.get("stop_at")), parse(p.get("updated")) or parse(run.get("started"))
    age = (now() - upd).total_seconds() / 60 if upd else 0
    ended = bool(p.get("ended"))
    limit = quiet_until(p)
    stale = not ended and limit is not None and now() > limit
    exp = parse(p.get("expect_until"))
    print("nightshift: " + ("night finished" if ended else "the night may have stopped" if stale else "night in progress"))
    print(f"  {run.get('night_type', '?')} on {(run.get('target') or {}).get('name', '?')}"
          + (f" (branch {run['branch']})" if run.get("branch") else ""))
    if p.get("phase"):
        print("  " + (f"Phase {p['step']} of {p['of']}: " if p.get("step") and p.get("of") else "") + p["phase"]
              + (f". {p['note']}" if p.get("note") else ""))
    if counts_text(p):
        print("  " + counts_text(p))
    if t0 and t1:
        print(f"  Started {t0:%H:%M}, {hm((now() - t0).total_seconds() / 60)} of {hm((t1 - t0).total_seconds() / 60)}, stops {t1:%H:%M}")
    if not ended:
        print(f"  {'No report for' if stale else 'Last report'} {int(age)} min{'' if stale else ' ago'}"
              + (f". In a long step: next report expected by {exp:%H:%M}" if exp and not stale and exp > now() else "")
              + (f". It was expected by {exp:%H:%M}" if exp and stale else ""))
    recent = (p.get("log") or [])[-6:]
    if recent:
        print("  Recent:")
        for line in recent:
            print(f"    {str(line.get('time', ''))[11:16]}  {line.get('text', '')}")


def main():
    ap = argparse.ArgumentParser(description="Report or show the progress of a nightshift night.")
    ap.add_argument("--repo", default=".", help="repository root (default: the current folder)")
    ap.add_argument("--phase", help="name of the phase now starting")
    ap.add_argument("--step", type=int, help="number of this phase")
    ap.add_argument("--of", type=int, help="number of phases in the night")
    ap.add_argument("--note", help="what is happening inside the phase")
    ap.add_argument("--set", nargs="*", metavar="NAME=VALUE", help="running counts, e.g. findings=4 tests=38")
    ap.add_argument("--expect", type=int, metavar="MINUTES",
                    help="a long step is running: the next report may take this many minutes")
    ap.add_argument("--end", nargs="?", const="", help="the night is over; optional closing line")
    ap.add_argument("--watch", type=int, metavar="SECONDS", help="show the status again every so many seconds")
    a = ap.parse_args()
    repo = Path(a.repo).resolve()
    if any(v is not None for v in (a.phase, a.step, a.of, a.note, a.set, a.end, a.expect)):
        update(repo, a)
    elif a.watch:
        try:
            while True:
                print("\n" * 2 + f"--- {now():%H:%M:%S} ---")
                show(repo)
                time.sleep(max(5, a.watch))
        except KeyboardInterrupt:
            pass
    else:
        show(repo)


if __name__ == "__main__":
    main()
