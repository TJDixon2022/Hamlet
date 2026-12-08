#!/usr/bin/env python3
"""Render the nightshift Atlas: atlas.json + tally.json -> one self-contained atlas.html.

Usage:
  python render_atlas.py --atlas NightShift/atlas/atlas.json --tally NightShift/tally.json
                         --out NightShift/atlas/atlas.html [--graph graphify-out/graph.json] [--today YYYY-MM-DD]

Standard library only. The page needs no network.

The Atlas is a map. Every file is a point, every subsystem a cluster of points with its riskiest file at
the centre. Colour is the night status (pink: no night yet, yellow: a night more than 30 days ago, green:
a night in the last 30 days), brightness is risk, size is length. Work waiting for review is outlined.
Atlas nights colour nothing.

With --graph the script also surveys the map and saves the result into atlas.json:
  links   connections between subsystems, counted from the graph (re-measured every time)
  layer   0 entry, 1 what the product does, 2 foundations (only guessed where the Atlas night left it out)
  pos     each subsystem's place on the map, chosen once and never moved afterwards
  map     the map's size, its layers and its slots
A subsystem added later is fitted into a free slot of its layer; nothing else moves.
"""
import argparse
import copy
import datetime as dt
import hashlib
import json
import math
import sys
from pathlib import Path


W = 1000
LAYER_NAMES = ["Entry", "What the product does", "Foundations"]
DEP_RELATIONS = {"calls", "references", "inherits", "implements", "imports"}


def norm(p):
    return str(p).replace("/", "\\").lower()


def is_quiet(sub, by_path):
    if sub.get("retired"):
        return True
    fs = [by_path.get(norm(p)) for p in sub.get("files", [])]
    fs = [f for f in fs if f]
    return bool(fs) and all((f.get("functions") or 0) == 0 and (f.get("lines") or 0) <= 5 for f in fs)


def measure_links(atlas, graph):
    """Count cross-subsystem dependencies. Returns {(a,b): [a_uses_b, b_uses_a]} with a < b."""
    sub_of = {norm(f["path"]): f.get("subsystem") for f in atlas.get("files", []) if f.get("subsystem")}
    file_of = {n["id"]: norm(n.get("source_file") or "") for n in graph.get("nodes", [])}
    out = {}
    for e in graph.get("links") or graph.get("edges") or []:
        if e.get("relation") not in DEP_RELATIONS:
            continue
        a = sub_of.get(file_of.get(e.get("source"), ""))
        b = sub_of.get(file_of.get(e.get("target"), ""))
        if not a or not b or a == b:
            continue
        k = (a, b) if a < b else (b, a)
        rec = out.setdefault(k, [0, 0])
        rec[0 if k[0] == a else 1] += 1
    return out


def guess_layer(sid, dep, quiet):
    """Fallback when the Atlas night has not assigned a layer: 0 entry, 1 what the product does, 2 foundations."""
    if quiet:
        return 2
    uses = sum(v[0] if k[0] == sid else v[1] for k, v in dep.items() if sid in k)
    used = sum(v[1] if k[0] == sid else v[0] for k, v in dep.items() if sid in k)
    users = sum(1 for k, v in dep.items() if sid in k and (v[1] if k[0] == sid else v[0]) >= 2)
    total = uses + used
    if total < 4:
        return 1
    if used / total <= 0.12 and uses >= 8:
        return 0
    if uses / total <= 0.3 and users >= 2:
        return 2
    return 1


def radius(sub, by_path, max_lines, quiet):
    fs = [by_path.get(norm(p)) for p in sub.get("files", [])]
    rs = [(2.2 if quiet else 6.2 + 12.5 * math.sqrt((f.get("lines") or 1) / max_lines)) for f in fs if f]
    gap = 1.4 if quiet else 2.4
    return max(12.0, 1.12 * math.sqrt(sum((r + gap / 2) ** 2 for r in rs))) if rs else 12.0


def jitter(sid, amp):
    h = hashlib.md5(sid.encode("utf-8")).digest()
    return ((h[0] / 255.0) - 0.5) * 2 * amp, ((h[1] / 255.0) - 0.5) * 2 * amp


def band_slots(n, y0, max_cols, top, row_gap, bottom):
    """Staggered slot grid for one layer. Returns (slots, band_height)."""
    rows = max(1, math.ceil(n / max_cols))
    cols = max(1, math.ceil(n / rows))
    span, slots = W - 130, []
    for r in range(rows):
        for c in range(cols):
            if rows == 1:
                x = 65 + span * (c + 0.5) / cols
            else:
                x = 65 + span * (c + 0.5 + (0.5 if r % 2 else 0)) / (cols + 0.5)
            slots.append([round(x, 1), round(y0 + top + r * row_gap, 1)])
    return slots, top + (rows - 1) * row_gap + bottom


def survey(atlas, graph):
    """Fill atlas['links'], each subsystem's 'layer' and 'pos', and atlas['map']. Existing positions are never moved."""
    by_path = {norm(f["path"]): f for f in atlas.get("files", [])}
    subs = atlas.get("subsystems", [])
    max_lines = max([f.get("lines") or 1 for f in atlas.get("files", [])] or [1])
    dep = measure_links(atlas, graph) if graph else {
        ((l["a"], l["b"]) if l["a"] < l["b"] else (l["b"], l["a"])):
        ([l.get("a_uses_b", 0), l.get("b_uses_a", 0)] if l["a"] < l["b"] else [l.get("b_uses_a", 0), l.get("a_uses_b", 0)])
        for l in atlas.get("links", [])}
    if graph:
        atlas["links"] = [{"a": a, "b": b, "weight": v[0] + v[1], "a_uses_b": v[0], "b_uses_a": v[1]}
                          for (a, b), v in sorted(dep.items(), key=lambda kv: (-(kv[1][0] + kv[1][1]), kv[0])) if v[0] + v[1] >= 2]
    quiet = {s["id"]: is_quiet(s, by_path) for s in subs}
    for s in subs:
        if s.get("layer") not in (0, 1, 2):
            s["layer"] = guess_layer(s["id"], dep, quiet[s["id"]])
    not_built = [f["path"] for f in atlas.get("files", []) if f.get("built") is False]
    amap = atlas.get("map") or {}
    todo = [s for s in subs if not s.get("pos")]
    if not amap.get("slots") or len(todo) == len(subs):
        # first survey: lay out everything
        counts = [sum(1 for s in subs if s["layer"] == L) for L in range(3)]
        counts[2] += 1 if not_built else 0
        y, slots, layers = 0, {}, []
        for L in range(3):
            sl, h = band_slots(max(1, counts[L] + (1 if L == 1 else 0)), y, (3, 5, 8)[L], (84, 92, 84)[L], 150, (112, 118, 112)[L])
            slots[str(L)] = sl
            layers.append({"name": LAYER_NAMES[L], "y": round(y, 1)})
            y += h
        amap = {"width": W, "height": round(y + 30, 1), "layers": layers, "slots": slots}
        todo = list(subs)
        for s in subs:
            s.pop("pos", None)
    w = lambda a, b: sum(dep.get((a, b) if a < b else (b, a), [0, 0]))
    placed = {s["id"]: s["pos"] for s in subs if s.get("pos")}

    def free(L):
        used = {tuple(p) for p in placed.values()}
        nb = amap.get("not_built_pos")
        if nb:
            used.add(tuple(nb))
        return [p for p in amap["slots"][str(L)] if tuple(p) not in used]

    # quiet clusters take the right-hand end of the foundations
    for s in [s for s in todo if quiet[s["id"]]]:
        f = free(2)
        if f:
            placed[s["id"]] = max(f, key=lambda p: (p[1], p[0]))
    if not_built and not amap.get("not_built_pos"):
        f = free(2)
        if f:
            amap["not_built_pos"] = max(f, key=lambda p: (p[1], p[0]))
    # everything else: start in order, then swap pairs while the weighted link length shrinks
    for L in (1, 0, 2):
        ids = [s["id"] for s in todo if s["layer"] == L and s["id"] not in placed]
        if not ids:
            continue
        slots = free(L)
        while len(slots) < len(ids):  # layer is full: open a slot beside the last one
            last = amap["slots"][str(L)][-1]
            new = [round(min(W - 60, last[0] + 60), 1), round(last[1] + 40, 1)]
            amap["slots"][str(L)].append(new)
            slots.append(new)
        if L != 1:  # one row: follow the middle layer, left to right
            def bary(i):
                ws = [(w(i, o), placed[o][0]) for o in placed if w(i, o)]
                return sum(a * b for a, b in ws) / sum(a for a, _ in ws) if ws else W / 2
            ids.sort(key=lambda i: (bary(i), i))
            slots = sorted(slots, key=lambda p: (p[1], p[0]))[:len(ids)] if L == 2 else sorted(slots, key=lambda p: abs(p[0] - W / 2))[:len(ids)]
            slots.sort(key=lambda p: (p[1], p[0]))
            for i, p in zip(ids, slots):
                placed[i] = p
            continue
        assign = dict(zip(sorted(ids), slots))
        spare = slots[len(ids):]
        anchor = {0: (W / 2, amap["layers"][0]["y"] + 84), 2: (W / 2, amap["layers"][2]["y"] + 84)}
        layer_of = {s["id"]: s["layer"] for s in subs}

        def cost(asg):
            c = 0.0
            for i in ids:
                x, y = asg[i]
                for o in layer_of:
                    ww = w(i, o)
                    if not ww or o == i:
                        continue
                    if o in asg:
                        ox, oy = asg[o]
                        c += 0.5 * ww * math.hypot(x - ox, y - oy)
                    elif o in placed:
                        c += ww * math.hypot(x - placed[o][0], y - placed[o][1])
                    else:
                        ax, ay = anchor.get(layer_of[o], (W / 2, y))
                        c += ww * abs(y - ay) * 0.6
            return c
        best, improved = cost(assign), True
        while improved:
            improved = False
            for i in sorted(ids):
                for j in sorted(ids):
                    if i >= j:
                        continue
                    assign[i], assign[j] = assign[j], assign[i]
                    c = cost(assign)
                    if c < best - 1e-6:
                        best, improved = c, True
                    else:
                        assign[i], assign[j] = assign[j], assign[i]
                for k, sp in enumerate(spare):
                    old = assign[i]
                    assign[i] = sp
                    c = cost(assign)
                    if c < best - 1e-6:
                        best, improved, spare[k] = c, True, old
                    else:
                        assign[i] = old
        placed.update(assign)
    for s in subs:
        if s["id"] in placed and not s.get("pos"):
            dx, dy = jitter(s["id"], 0 if quiet[s["id"]] else 9)
            s["pos"] = [round(placed[s["id"]][0] + dx, 1), round(placed[s["id"]][1] + dy, 1)]
            s["slot"] = list(placed[s["id"]])
    atlas["map"] = amap
    return atlas


PAGE = r"""<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Atlas</title>
<!-- Written by nightshift's render_atlas.py from atlas.json and tally.json. Do not edit: it is rewritten every night. -->
<style>
:root{
  --bg:#f4f1ea;--panel:#fbfaf6;--ink:#1b2130;--muted:#6c7383;--faint:#d9d4c7;--line:#e4dfd3;
  --pink:#c2185b;--yellow:#c58a00;--green:#1c8a4d;--pending:#1667c5;--stub:#b9b3a4;--accent:#1b2130;
  --cool:#7f8ea8;--hot:#c62828;
  color-scheme:light;
}
:root[data-theme="dark"]{
  --bg:#090d16;--panel:#0e1320;--ink:#e9edf6;--muted:#8791a6;--faint:#2a3245;--line:#1b2233;
  --pink:#ff5c9a;--yellow:#ffc857;--green:#3ee6a0;--pending:#6cb6ff;--stub:#3a4257;--accent:#e9edf6;
  --cool:#4d5d7d;--hot:#ff5a4f;
  color-scheme:dark;
}
*{box-sizing:border-box}
html,body{height:100%}
body{margin:0;background:var(--bg);color:var(--ink);font:14px/1.45 "Segoe UI Variable Text","Segoe UI",system-ui,-apple-system,"Helvetica Neue",Arial,sans-serif;
  display:grid;grid-template-rows:auto minmax(0,1fr) auto;min-height:620px;overflow:auto}
#live{display:flex;gap:16px;align-items:center;flex-wrap:wrap;margin:0 22px 8px;padding:8px 14px;border:1px solid var(--pending);border-radius:10px;font-size:12.5px;color:var(--muted);background:var(--panel)}
#live[hidden]{display:none}
#live b{color:var(--ink);font-weight:600}
#live em{font-style:normal;color:var(--ink)}
#live.stale{border-color:var(--hot)}
#live.stale b{color:var(--hot)}
#live.ended{border-color:var(--line)}
.pulse{width:9px;height:9px;border-radius:50%;background:var(--pending);animation:pulse 1.6s ease-in-out infinite}
.stale .pulse{background:var(--hot);animation:none}
.ended .pulse{background:var(--muted);animation:none}
.tbar{flex:1;min-width:120px;height:4px;border-radius:2px;background:var(--faint);overflow:hidden}
.tbar i{display:block;height:100%;background:var(--pending)}
.liveorbit{fill:none;stroke:var(--pending);vector-effect:non-scaling-stroke;stroke-width:1.6;stroke-dasharray:3 7;transform-box:fill-box;transform-origin:center;animation:spin 14s linear infinite}
.logline{font-size:12px;color:var(--muted);margin:3px 0}
.logline b{color:var(--ink);font-weight:400;font-variant-numeric:tabular-nums;margin-right:8px}
@keyframes pulse{0%,100%{opacity:1;transform:scale(1)}50%{opacity:.35;transform:scale(.7)}}
@keyframes spin{to{transform:rotate(360deg)}}
button,input,select{font:inherit;color:inherit}
header{display:flex;align-items:center;gap:18px;padding:14px 22px 10px;flex-wrap:wrap}
.brand{display:flex;flex-direction:column;min-width:200px}
.brand b{font-size:19px;font-weight:600;letter-spacing:-.01em}
.brand span{font-size:12px;color:var(--muted)}
.headline{flex:1;min-width:240px;font-size:14px;color:var(--muted)}
.headline em{font-style:normal;color:var(--ink)}
.tools{display:flex;gap:10px;align-items:center;flex-wrap:wrap}
.seg{display:inline-flex;border:1px solid var(--line);border-radius:999px;padding:2px;background:var(--panel)}
.seg button{border:0;background:none;padding:4px 12px;border-radius:999px;cursor:pointer;color:var(--muted);font-size:12.5px}
.seg button.on{background:var(--ink);color:var(--bg)}
.search{border:1px solid var(--line);background:var(--panel);border-radius:999px;padding:5px 14px;width:190px;font-size:12.5px;outline:none}
.search:focus{border-color:var(--muted)}
.icon{border:1px solid var(--line);background:var(--panel);border-radius:999px;width:30px;height:30px;cursor:pointer;display:grid;place-items:center;font-size:14px}
main{display:grid;grid-template-columns:minmax(0,1fr) 340px;min-height:0}
#stage{position:relative;min-height:0;min-width:0}
#map{width:100%;height:100%;display:block;cursor:default}
#crumb{position:absolute;left:22px;top:6px;font-size:12.5px;color:var(--muted);display:flex;gap:6px;align-items:center}
#crumb a{color:var(--ink);cursor:pointer;text-decoration:none;border-bottom:1px solid var(--faint)}
#legend{position:absolute;left:22px;bottom:10px;font-size:11.5px;color:var(--muted);display:flex;gap:14px;flex-wrap:wrap;align-items:center;max-width:calc(100% - 44px)}
#legend i{display:inline-block;width:9px;height:9px;border-radius:50%;margin-right:5px;vertical-align:-1px}
#tip{position:fixed;pointer-events:none;background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:9px 11px;font-size:12px;
  box-shadow:0 8px 28px rgba(0,0,0,.22);max-width:290px;opacity:0;transition:opacity .12s;z-index:5}
#tip b{display:block;font-weight:600;font-size:12.5px;word-break:break-all}
#tip span{color:var(--muted)}
aside{border-left:1px solid var(--line);background:var(--panel);padding:16px 18px;overflow:auto;min-height:0}
aside h2{margin:0 0 2px;font-size:17px;font-weight:600;letter-spacing:-.01em;word-break:break-word}
aside h3{margin:20px 0 8px;font-size:11px;font-weight:600;letter-spacing:.08em;text-transform:uppercase;color:var(--muted)}
aside p{margin:4px 0 0;color:var(--muted);font-size:12.5px}
.big{font-size:40px;font-weight:300;letter-spacing:-.02em;line-height:1.05;margin-top:8px}
.big small{font-size:13px;font-weight:400;color:var(--muted);letter-spacing:0;margin-left:6px}
.stack{display:flex;height:6px;border-radius:3px;overflow:hidden;background:var(--faint);margin:10px 0 6px}
.stack span{display:block;height:100%}
.kv{display:grid;grid-template-columns:repeat(4,1fr);gap:8px;margin-top:12px}
.kv div{font-size:11px;color:var(--muted)}
.kv b{display:block;font-size:18px;font-weight:400;color:var(--ink);font-variant-numeric:tabular-nums}
.row{display:grid;grid-template-columns:10px minmax(0,1fr) 70px;gap:9px;align-items:center;padding:6px 6px;margin:0 -6px;border-radius:7px;cursor:pointer;font-size:12.5px}
.row:hover,.row.hl{background:color-mix(in srgb,var(--ink) 7%,transparent)}
.row .d{width:9px;height:9px;border-radius:50%}
.row .n{white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.row .n small{display:block;color:var(--muted);font-size:11px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.bar{height:4px;border-radius:2px;background:var(--faint);overflow:hidden}
.bar span{display:block;height:100%;background:var(--ink)}
.num{width:20px;height:20px;border-radius:50%;border:1px solid var(--ink);display:grid;place-items:center;font-size:11px;font-weight:600}
.cand{display:grid;grid-template-columns:22px minmax(0,1fr);gap:10px;padding:8px 6px;margin:0 -6px;border-radius:8px;cursor:pointer}
.cand:hover{background:color-mix(in srgb,var(--ink) 7%,transparent)}
.cand b{font-weight:600;font-size:13px}
.cand small{display:block;color:var(--muted);font-size:11.5px}
.chips{display:flex;flex-wrap:wrap;gap:6px}
.chip{border:1px solid var(--line);border-radius:999px;padding:3px 10px;font-size:11.5px;cursor:pointer;background:none;color:var(--muted)}
.chip:hover{color:var(--ink);border-color:var(--muted)}
.chip.on{background:var(--ink);color:var(--bg);border-color:var(--ink)}
.tag{display:inline-block;font-size:11px;border-radius:999px;padding:1px 8px;border:1px solid currentColor;margin-right:6px}
.btn{margin-top:14px;border:1px solid var(--ink);background:var(--ink);color:var(--bg);border-radius:8px;padding:7px 12px;cursor:pointer;font-size:12.5px}
.btn.ghost{background:none;color:var(--ink)}
.gauge{display:grid;grid-template-columns:118px minmax(0,1fr) 34px;gap:10px;align-items:center;font-size:12px;margin:7px 0;color:var(--muted)}
.gauge b{color:var(--ink);font-weight:400;text-align:right;font-variant-numeric:tabular-nums}
.nightcard{border-left:2px solid var(--ink);padding:2px 0 2px 10px;margin:8px 0;font-size:12.5px}
.nightcard small{color:var(--muted);display:block}
footer{border-top:1px solid var(--line);padding:8px 22px 12px;display:grid;grid-template-columns:auto minmax(0,1fr) auto;gap:16px;align-items:center}
footer .lab{font-size:11px;letter-spacing:.08em;text-transform:uppercase;color:var(--muted)}
#tl{position:relative;height:34px}
#tl svg{position:absolute;inset:0;width:100%;height:100%;overflow:visible}
#asof{position:absolute;inset:0;width:100%;margin:0;opacity:0;cursor:ew-resize}
#asoflab{font-size:12.5px;color:var(--ink);min-width:150px;text-align:right}
#asoflab a{color:var(--muted);cursor:pointer;margin-left:8px;border-bottom:1px solid var(--faint)}
.note{font-size:11px;color:var(--muted);margin-top:18px;border-top:1px solid var(--line);padding-top:10px}
#wait{display:flex;gap:14px;align-items:center;flex-wrap:wrap;margin:0 22px 8px;padding:8px 14px;border:1px solid var(--pending);border-radius:10px;font-size:12.5px;color:var(--muted);background:var(--panel)}
#wait[hidden]{display:none}
#wait b{color:var(--ink);font-weight:600}
#wait em{font-style:normal;color:var(--ink)}
#wait .sp{flex:1}
.mini{border:1px solid var(--ink);background:var(--ink);color:var(--bg);border-radius:7px;padding:4px 10px;cursor:pointer;font-size:12px}
.mini.ghost{background:none;color:var(--ink)}
.sumtext{font-size:12.5px;color:var(--ink);margin:6px 0 8px;line-height:1.5}
.hl{display:grid;grid-template-columns:44px minmax(0,1fr);gap:8px;font-size:12px;margin:5px 0;color:var(--muted)}
.hl .k{font-size:10.5px;border:1px solid currentColor;border-radius:999px;text-align:center;padding:0 4px;height:17px;line-height:15px;color:var(--muted)}
.hl .k.fix{color:var(--pink)}.hl .k.test{color:var(--green)}.hl .k.question{color:var(--pending)}.hl .k.review{color:var(--yellow)}
.cold{font-size:12.5px;margin:8px 0;padding:6px 10px;border-left:2px solid var(--green);color:var(--muted)}
.cold b{color:var(--ink);font-weight:600}
.cold.open{border-left-color:var(--hot)}
.cold.none{border-left-color:var(--faint)}
.hl span b{color:var(--ink);font-weight:400}
#reader{position:absolute;inset:0;background:var(--bg);overflow:auto;z-index:4;display:none}
#reader.float{position:fixed;inset:0;z-index:8}
#reader.on{display:block}
#reader .rbar{position:sticky;top:0;display:flex;gap:10px;align-items:center;padding:10px 34px;background:var(--bg);border-bottom:1px solid var(--line);font-size:12.5px;color:var(--muted)}
#reader .rbar b{color:var(--ink);font-weight:600}
#reader .rbar .sp{flex:1}
#reader article{max-width:880px;padding:10px 34px 70px;font-size:14px;line-height:1.6}
#reader h1{font-size:22px;font-weight:600;letter-spacing:-.01em;margin:22px 0 8px}
#reader h2{font-size:17px;font-weight:600;margin:28px 0 8px;padding-top:14px;border-top:1px solid var(--line)}
#reader h3{font-size:14.5px;font-weight:600;margin:20px 0 6px}
#reader h4,#reader h5{font-size:13.5px;font-weight:600;margin:16px 0 4px}
#reader p{margin:8px 0}
#reader ul,#reader ol{margin:8px 0;padding-left:22px}
#reader li{margin:3px 0}
#reader code{font-family:Consolas,"Cascadia Mono",monospace;font-size:12.5px;background:color-mix(in srgb,var(--ink) 9%,transparent);padding:1px 5px;border-radius:4px}
#reader pre{font-family:Consolas,"Cascadia Mono",monospace;font-size:12.5px;background:var(--panel);border:1px solid var(--line);border-radius:8px;padding:12px 14px;overflow:auto;line-height:1.45}
#reader table{border-collapse:collapse;margin:12px 0;font-size:13px;display:block;overflow-x:auto}
#reader th,#reader td{text-align:left;padding:6px 12px;border-bottom:1px solid var(--line);vertical-align:top}
#reader th{color:var(--muted);font-weight:600;white-space:nowrap}
#reader blockquote{margin:10px 0;padding:2px 14px;border-left:3px solid var(--faint);color:var(--muted)}
#reader hr{border:0;border-top:1px solid var(--line);margin:22px 0}
.task{border:1px solid var(--line);border-radius:8px;padding:8px 10px;margin:6px 0}
.task .thead{display:grid;grid-template-columns:auto minmax(0,1fr) auto;gap:9px;align-items:center}
.task .k{font-size:10.5px;border:1px solid currentColor;border-radius:999px;padding:0 7px;height:17px;line-height:15px;color:var(--muted);white-space:nowrap}
.task .k.bugfix{color:var(--pink)}.task .k.refactor{color:var(--yellow)}.task .k.tests,.task .k.mutation{color:var(--green)}
.task .tt{cursor:pointer;min-width:0}
.task .tt b{font-weight:600;font-size:12.5px;color:var(--ink);display:block}
.task .tt small{display:block;color:var(--muted);font-size:11px}
.task .tbody{margin-top:8px;font-size:13px}
.task .tbody p{margin:5px 0;color:var(--ink)}
.task .tbody b{font-weight:600;color:var(--muted);margin-right:6px}
aside .task .thead{grid-template-columns:auto minmax(0,1fr)}
#reader article .task{max-width:820px;padding:12px 14px}
#reader .rtasks{max-width:880px;margin:14px 34px 0;padding:12px 16px;border:1px solid var(--pending);border-radius:10px;background:var(--panel)}
#reader .rtasks h3{margin:0 0 4px;font-size:14px;font-weight:600;color:var(--ink)}
#reader .rtasks p{margin:4px 0;font-size:12.5px;color:var(--muted)}
.ck{display:grid;grid-template-columns:18px auto minmax(0,1fr);gap:9px;align-items:start;padding:6px 4px;border-radius:6px;font-size:13px;color:var(--ink);cursor:pointer}
.ck:hover{background:color-mix(in srgb,var(--ink) 6%,transparent)}
.ck input{margin:3px 0 0;width:15px;height:15px;accent-color:var(--pending)}
.ck .k{font-size:10.5px;border:1px solid currentColor;border-radius:999px;padding:0 7px;height:17px;line-height:15px;color:var(--muted);white-space:nowrap;margin-top:1px}
.ck .k.bugfix{color:var(--pink)}.ck .k.refactor{color:var(--yellow)}.ck .k.tests,.ck .k.mutation{color:var(--green)}
.ck small{color:var(--muted);font-size:11px}
.ckbar{display:flex;gap:12px;align-items:center;margin-top:10px;padding-top:10px;border-top:1px solid var(--line);font-size:12.5px;color:var(--muted)}
.ckbar a{cursor:pointer;color:var(--ink);border-bottom:1px solid var(--faint)}
.ckbar .sp{flex:1}
.mini:disabled{opacity:.35;cursor:default}
#toast{position:fixed;left:50%;bottom:64px;transform:translateX(-50%);z-index:7;display:none;max-width:560px;background:var(--panel);border:1px solid var(--pending);border-radius:10px;padding:10px 16px;font-size:13px;color:var(--ink);box-shadow:0 10px 30px rgba(0,0,0,.35)}
#toast b{font-weight:600}
#toast small{display:block;color:var(--muted);font-size:12px;margin-top:2px}
#ckdone{display:none;margin-top:12px;padding:10px 12px;border-left:3px solid var(--pending);background:color-mix(in srgb,var(--pending) 9%,transparent);border-radius:0 8px 8px 0;font-size:13px;color:var(--ink)}
#ckdone ol{margin:6px 0 8px;padding-left:20px}
#ckdone pre{margin:8px 0 0;font-size:12px;white-space:pre-wrap;word-break:break-word;background:var(--bg);border:1px solid var(--line);border-radius:6px;padding:8px 10px;color:var(--muted)}
#seltask{position:fixed;z-index:6;display:none;gap:6px;background:var(--panel);border:1px solid var(--line);border-radius:9px;padding:5px;box-shadow:0 6px 20px rgba(0,0,0,.3)}
.composer{display:flex;gap:6px;flex-wrap:wrap;align-items:center;margin-top:12px}
.composer select,.ckbar select{font:inherit;font-size:12px;color:var(--ink);background:var(--panel);border:1px solid var(--line);border-radius:7px;padding:4px 6px}
.cdone{display:none;margin-top:10px;padding:8px 10px;border-left:3px solid var(--pending);background:color-mix(in srgb,var(--pending) 9%,transparent);border-radius:0 8px 8px 0;font-size:12.5px;color:var(--ink)}
.task .tbtn{grid-column:1/-1;display:flex;gap:6px;margin-top:2px}
#reader article .task .tt b{font-size:14.5px}
#results{display:none;overflow:auto;min-height:0;--s1:var(--pink);--s2:var(--yellow);--s3:var(--cool);--good:var(--green)}
#results.on{display:block}
#results .wrap{max-width:1120px;margin:0 auto;padding:18px 32px 60px;font-size:15px;line-height:1.5}
#results section{margin-top:44px}
#results h2{margin:0 0 4px;font-size:12px;font-weight:600;letter-spacing:.1em;text-transform:uppercase;color:var(--muted)}
#results .lead{font-size:22px;font-weight:400;letter-spacing:-.01em;line-height:1.3;margin:6px 0 22px;max-width:860px}
#results .lead b{font-weight:600}
#results .hero{display:grid;grid-template-columns:repeat(auto-fit,minmax(150px,1fr));border-top:1px solid var(--line);border-bottom:1px solid var(--line)}
#results .hero div{padding:22px 18px 20px 0}
#results .hero b{display:block;font-size:46px;font-weight:300;letter-spacing:-.03em;line-height:1;font-variant-numeric:tabular-nums}
#results .hero b small{font-size:18px}
#results .hero span{display:block;color:var(--muted);font-size:13px;margin-top:8px;line-height:1.35}
#results .hero .hot b{color:var(--s1)}#results .hero .ok b{color:var(--good)}
#results .two{display:grid;grid-template-columns:minmax(0,1fr) minmax(0,1fr);gap:44px}
@media (max-width:860px){#results .two{grid-template-columns:1fr}}
#results .night{display:grid;grid-template-columns:150px minmax(0,1fr);gap:18px;padding:14px 0;border-bottom:1px solid var(--line);align-items:center}
#results .night .when{font-size:13px;color:var(--muted);font-variant-numeric:tabular-nums}
#results .night .when b{display:block;color:var(--ink);font-weight:600;font-size:14px}
#results .night .what{font-size:15px;font-weight:600}
#results .night .what small{font-weight:400;color:var(--muted);font-size:13px;margin-left:8px}
#results .track{position:relative;height:8px;border-radius:4px;background:var(--faint);margin:9px 0 8px;overflow:hidden}
#results .track i{position:absolute;left:0;top:0;bottom:0;border-radius:4px;background:var(--ink)}
#results .track u{position:absolute;top:0;bottom:0;width:2px;background:var(--muted)}
#results .meta{display:flex;gap:16px;flex-wrap:wrap;font-size:12.5px;color:var(--muted);align-items:center}
#results .dots{display:inline-flex;gap:4px;align-items:center}
#results .dot{width:11px;height:11px;border-radius:50%;border:1.6px solid var(--c);display:inline-block}
#results .dot.on{background:var(--c)}
#results .d1{--c:var(--s1)}#results .d2{--c:var(--s2)}#results .d3{--c:var(--s3)}
#results .unit{display:flex;gap:26px;flex-wrap:wrap;margin:6px 0 4px}
#results .unit .col b{display:block;font-size:13px;font-weight:600;margin-bottom:8px}
#results .unit .col .big{display:flex;gap:7px;flex-wrap:wrap;max-width:300px}
#results .unit .col .dot{width:22px;height:22px;border-width:2.2px}
#results .unit .col span{display:block;font-size:12.5px;color:var(--muted);margin-top:8px}
#results .item{display:grid;grid-template-columns:14px minmax(0,1fr);gap:11px;padding:9px 0;border-bottom:1px solid var(--line);font-size:14px}
#results .item .dot{margin-top:5px}
#results .item small{display:block;color:var(--muted);font-size:12px;margin-top:1px}
#results .more{margin-top:10px;font-size:13px;color:var(--muted);cursor:pointer;border-bottom:1px solid var(--faint);display:inline-block}
#results .rb{display:grid;grid-template-columns:230px minmax(0,1fr) 170px;gap:14px;align-items:center;padding:7px 0;font-size:13.5px}
#results .rb .t{position:relative;height:10px;border-radius:5px;background:var(--faint);overflow:hidden}
#results .rb .t i{position:absolute;left:0;top:0;bottom:0;background:var(--muted);border-radius:5px}
#results .rb .t em{position:absolute;left:0;top:0;bottom:0;background:var(--good);border-radius:5px}
#results .rb .n{text-align:right;color:var(--muted);font-variant-numeric:tabular-nums;font-size:12.5px}
#results .slope{display:grid;grid-template-columns:minmax(0,1fr) 54px minmax(0,2fr) 54px;gap:12px;align-items:center;padding:9px 0;font-size:13.5px}
#results .slope .t{position:relative;height:10px;border-radius:5px;background:var(--faint)}
#results .slope .t i{position:absolute;top:0;bottom:0;background:var(--good);opacity:.85;border-radius:5px}
#results .slope .t u{position:absolute;top:-4px;bottom:-4px;width:2px;background:var(--muted)}
#results .slope .a{color:var(--muted);text-align:right;font-variant-numeric:tabular-nums}
#results .slope .b{font-weight:600;font-variant-numeric:tabular-nums}
#results .quote{border-left:2px solid var(--pending);padding:4px 0 4px 16px;margin:16px 0;font-size:15px;line-height:1.5}
#results .quote small{display:block;color:var(--muted);font-size:12.5px;margin-top:6px}
#results .kpis{display:flex;gap:34px;flex-wrap:wrap;margin:6px 0 10px}
#results .kpis div b{display:block;font-size:30px;font-weight:300;letter-spacing:-.02em;font-variant-numeric:tabular-nums}
#results .kpis div span{font-size:12.5px;color:var(--muted)}
#results .rtag{font-size:11px;border:1px solid var(--faint);border-radius:999px;padding:1px 8px;color:var(--muted);margin-right:8px;white-space:nowrap}
#results .rleg{display:flex;gap:16px;flex-wrap:wrap;font-size:12.5px;color:var(--muted);margin:0 0 14px}
#results .rleg .dot{vertical-align:-1px;margin-right:5px}
#results .rfoot{margin-top:50px;padding-top:14px;border-top:1px solid var(--line);font-size:12px;color:var(--muted)}
#period button{padding:3px 10px;font-size:12px}
.lbl{font-size:12.5px;font-weight:600;fill:var(--ink);cursor:pointer}
.sub{font-size:10.5px;fill:var(--muted)}
.flabel{fill:var(--ink)}
.dot{cursor:pointer;transition:opacity .35s, fill .6s, r .7s cubic-bezier(.2,.8,.2,1)}
.glow{transition:opacity .5s, fill .6s}
.link{fill:none;stroke:var(--ink);transition:opacity .3s;vector-effect:non-scaling-stroke}
.layer{font-size:10.5px;fill:var(--muted);letter-spacing:.09em}
.cl{transition:opacity .35s}
@media (max-width:860px){body{overflow:auto;grid-template-rows:auto auto auto}main{grid-template-columns:1fr}#stage{height:62vh}aside{border-left:0;border-top:1px solid var(--line)}}
</style>
</head>
<body>
<div id="top">
<header>
  <div class="brand"><b id="product">Atlas</b><span id="counts"></span></div>
  <div class="headline" id="headline"></div>
  <div class="tools">
    <div class="seg" id="view" role="group" aria-label="View"><button data-view="map" class="on">Map</button><button data-view="results">Results</button></div>
    <div class="seg" id="lens" role="group" aria-label="Colour by">
      <button data-lens="nights" class="on">Nights</button><button data-lens="risk">Risk</button><button data-lens="tests">Tests</button>
    </div>
    <input class="search" id="q" type="search" placeholder="Find a file or feature" aria-label="Find a file or feature">
    <button class="icon" id="theme" aria-label="Switch day and night view" title="Day / night">&#9790;</button>
  </div>
</header>
<div id="live" hidden></div>
<div id="wait" hidden></div>
</div>
<main>
  <div id="stage">
    <svg id="map" role="img" aria-label="Map of the product: every point is a file, grouped by subsystem"></svg>
    <div id="crumb"></div>
    <div id="legend"></div>
    <div id="reader"></div>
  </div>
  <aside id="panel"></aside>
</main>
<div id="results"></div>
<footer>
  <span class="lab" title="Drag along the line to see the Atlas as it was on any date">Nights</span>
  <div id="tl"><svg></svg><input id="asof" type="range" step="1" aria-label="Show the Atlas as of a date"></div>
  <span style="display:flex;gap:12px;align-items:center"><span class="seg" id="period" role="group" aria-label="Period" title="How far back the Nights line and the Results view look"><button data-d="7">7 d</button><button data-d="30">30 d</button><button data-d="90">90 d</button><button data-d="0">All</button></span><span id="asoflab"></span></span>
</footer>
<div id="ver" style="position:fixed;right:10px;bottom:2px;font-size:10px;color:var(--muted);opacity:.7;z-index:3"></div>
<div id="tip"></div>
<div id="seltask"><button class="mini" data-when="tonight">Save for tonight</button><button class="mini ghost" data-when="now">Do now</button></div>
<div id="toast"></div>
<script type="application/json" id="data">__DATA__</script>
<script>
(function(){
"use strict";
const DATA=JSON.parse(document.getElementById('data').textContent);
(DATA.tally||[]).forEach((n,i)=>{n._x=(DATA.results||[])[i]||{};});
const A=DATA.atlas, TALLY=(DATA.tally||[]).slice().sort((a,b)=>a.date<b.date?-1:a.date>b.date?1:0);
const NS='http://www.w3.org/2000/svg', MAP=A.map||{}, W=MAP.width||1000, H=MAP.height||724;
const $=id=>document.getElementById(id);
const esc=s=>String(s==null?'':s).replace(/[&<>"]/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;'}[c]));
const day=s=>Math.round(Date.parse(String(s).slice(0,10)+'T00:00:00Z')/864e5);
const fmt=d=>new Date(d*864e5).toLocaleDateString(undefined,{day:'numeric',month:'short',year:'numeric',timeZone:'UTC'});
const key=p=>String(p).replace(/\//g,'\\').toLowerCase();
const base=p=>String(p).split(/[\\/]/).pop();
const css=v=>getComputedStyle(document.documentElement).getPropertyValue(v).trim();

/* ---------- model ---------- */
const files=A.files||[], byPath={}, subs=A.subsystems||[], subById={}, feats=A.features||[], links=A.links||[];
subs.forEach(s=>subById[s.id]=s);
files.forEach(f=>{byPath[key(f.path)]=f;const b=f.baseline||{};
  const retired=(subById[f.subsystem]||{}).quiet||f.built===false;
  const cx=Math.min((b.cyclomatic_max||0)/50,1), sf=Math.min((b.static_findings||0)/30,1);
  const thin=f.test_count>0?1/(1+f.test_count/8):1;
  f.retired=!!retired;
  f.risk=retired?0:Math.min(1,(0.7*cx+0.3*sf)*(0.55+0.45*thin));
});
const maxLines=Math.max(1,...files.map(f=>f.lines||1));
const TODAY=day(DATA.today||A.generated||new Date().toISOString());
const FIRST_ALL=TALLY.length?Math.min(day(TALLY[0].date),TODAY-1):TODAY-30;
let FIRST=FIRST_ALL;
let asOf=TODAY, lens='nights', sel={kind:'all'}, feature=null, query='', nightSel=null, hoverSub=null, K=1;
const RUN=DATA.running||null, RP=(RUN&&RUN.progress)||{}, RUNNING=!!RUN&&!RP.ended;
const runSet=new Set(RUN?(((RUN.target||{}).files)||[]).map(key):[]);
const store={get(k){try{return sessionStorage.getItem('atlas.'+k);}catch(e){return null;}},set(k,v){try{sessionStorage.setItem('atlas.'+k,v);}catch(e){}}};
if(store.get('lens'))lens=store.get('lens');

function statusAt(d){const st={};
  TALLY.forEach(n=>{ if(n.night_type==='atlas'||day(n.date)>d) return;
    ((n.target||{}).files||[]).forEach(p=>{const k=key(p), cur=st[k]||{nights:[]};cur.date=n.date;cur.type=n.night_type;cur.nights.push(n);st[k]=cur;});});
  Object.values(st).forEach(s=>{const l=s.nights[s.nights.length-1];
    s.pending=s.nights.some(n=>n.review_status==='pending'); s.colour=(d-day(l.date))<=30?'green':'yellow';});
  return st;}
let ST=statusAt(asOf);
const colourOf=f=>f.retired?'stub':((ST[key(f.path)]||{}).colour||'pink');
function lastNight(){let l=null;TALLY.forEach(n=>{if(day(n.date)<=asOf&&n.night_type!=='atlas')l=n;});
  if(!l)TALLY.forEach(n=>{if(day(n.date)<=asOf)l=n;});return l;}

/* ---------- layout: every subsystem is a packed seed head, riskiest file at its centre ---------- */
const GA=Math.PI*(3-Math.sqrt(5));
(function autoPlace(){const live=subs.filter(s=>!s.pos); if(!live.length)return;
  const n=live.length, cols=Math.ceil(Math.sqrt(n*1.6)), rows=Math.ceil(n/cols);
  live.forEach((s,i)=>{const c=i%cols,r=Math.floor(i/cols);s.pos=[W*(c+.5)/cols+((r%2)?1:-1)*W/cols*.1, 90+(H-230)*(rows>1?r/(rows-1):.5)];});})();
subs.forEach(s=>{
  const fs=(s.files||[]).map(p=>byPath[key(p)]).filter(Boolean).sort((a,b)=>b.risk-a.risk||(b.lines||0)-(a.lines||0));
  s.f=fs; const cx=s.pos[0], cy=s.pos[1];
  fs.forEach((f,i)=>{f.sub=s; f.r=s.quiet?2.2:6.2+12.5*Math.sqrt((f.lines||1)/maxLines);});
  const mean=fs.reduce((a,f)=>a+f.r,0)/Math.max(1,fs.length);
  fs.forEach((f,i)=>{const r=mean*1.9*Math.sqrt(i), a=i*GA-Math.PI/2; f.x=cx+r*Math.cos(a); f.y=cy+r*Math.sin(a);});
  for(let it=0;it<220;it++){
    for(let i=0;i<fs.length;i++){const p=fs[i], pull=.05*(1-.6*i/Math.max(1,fs.length));p.x+=(cx-p.x)*pull;p.y+=(cy-p.y)*pull;}
    for(let i=0;i<fs.length;i++)for(let j=i+1;j<fs.length;j++){const p=fs[i],q=fs[j];let dx=q.x-p.x,dy=q.y-p.y,d=Math.hypot(dx,dy)||.01,m=p.r+q.r+(s.quiet?1.4:2.4);
      if(d<m){const o=(m-d)/2;dx/=d;dy/=d;p.x-=dx*o*(i?1:.2);p.y-=dy*o*(i?1:.2);q.x+=dx*o;q.y+=dy*o;}}
  }
  s.R=Math.max(12,...fs.map(f=>Math.hypot(f.x-cx,f.y-cy)+f.r));
});
const maxW=Math.max(1,...links.map(l=>l.weight||1));

/* ---------- svg scaffold ---------- */
const svg=$('map'); let VB=[0,0,W,H];
const mk=(n,a,parent,t)=>{const e=document.createElementNS(NS,n);for(const k in a)e.setAttribute(k,a[k]);if(t!=null)e.textContent=t;(parent||svg).appendChild(e);return e;};
const defs=mk('defs',{});
const flt=mk('filter',{id:'glow',x:'-300%',y:'-300%',width:'700%',height:'700%'},defs);mk('feGaussianBlur',{stdDeviation:'9'},flt);
const gLayers=mk('g',{'pointer-events':'none'});
const gLinks=mk('g',{'pointer-events':'none'});
const gGlow=mk('g',{filter:'url(#glow)','pointer-events':'none'});
const gHit=mk('g',{});
const gDots=mk('g',{});
const gLab=mk('g',{});
const gOver=mk('g',{'pointer-events':'none'});
(MAP.layers||[]).forEach((l,i)=>{ if(i)mk('line',{x1:0,y1:l.y,x2:W,y2:l.y,stroke:'var(--line)','stroke-width':1},gLayers);
  mk('text',{class:'layer',x:14,y:l.y+20},gLayers,l.name.toUpperCase());});
links.forEach(l=>{const a=subById[l.a],b=subById[l.b]; if(!a||!b)return;
  const [x1,y1]=a.pos,[x2,y2]=b.pos, mx=(x1+x2)/2, my=(y1+y2)/2, dx=x2-x1, dy=y2-y1, t=(l.weight||1)/maxW;
  l.base=(l.weight||1)>=Math.max(4,maxW*.25)?.05+.17*Math.pow(t,.6):0; l.full=.1+.3*Math.pow(t,.6);
  l.el=mk('path',{class:'link',d:`M${x1} ${y1} Q${mx-dy*.14} ${my+dx*.14} ${x2} ${y2}`,'stroke-width':.6+1.9*Math.pow(t,.7),opacity:l.base},gLinks);});
function wrap(name){const w=name.split(' '); if(name.length<=22)return [name]; let a='',i=0;
  while(i<w.length&&(a+' '+w[i]).trim().length<=Math.max(12,name.length/2+3)){a=(a+' '+w[i]).trim();i++;}
  return [a,w.slice(i).join(' ')].filter(Boolean);}
subs.forEach(s=>{
  s.hit=mk('circle',{cx:s.pos[0],cy:s.pos[1],r:s.R+10,fill:'transparent',style:'cursor:pointer'},gHit);
  s.g=mk('g',{class:'cl'},gDots); s.gg=mk('g',{class:'cl'},gGlow);
  const on=()=>{hoverSub=s.id;paintLinks();}, off=()=>{hoverSub=null;paintLinks();};
  [s.hit,s.g].forEach(n=>{n.addEventListener('mouseenter',on);n.addEventListener('mouseleave',off);});
  s.hit.addEventListener('click',e=>{e.stopPropagation();select({kind:'sub',id:s.id});});
  s.f.forEach((f,i)=>{
    f.glow=mk('circle',{class:'glow',cx:f.x,cy:f.y,r:f.r*2.1,opacity:0},s.gg);
    f.el=mk('circle',{class:'dot',cx:f.x,cy:f.y,r:0},s.g);
    setTimeout(()=>f.el.setAttribute('r',f.r),80+i*22+Math.random()*120);
    f.el.addEventListener('mousemove',e=>tip(e,f));
    f.el.addEventListener('mouseleave',()=>{$('tip').style.opacity=0;hover(null);});
    f.el.addEventListener('mouseenter',()=>hover(f));
    f.el.addEventListener('click',e=>{e.stopPropagation();select({kind:'file',path:f.path});});
  });
  s.lines=wrap(s.name);
  s.lab=mk('text',{class:'lbl','text-anchor':'middle'},gLab);
  s.lines.forEach((ln,i)=>mk('tspan',{x:s.pos[0],dy:i?'1.2em':0},s.lab,ln));
  s.lab.addEventListener('click',e=>{e.stopPropagation();select({kind:'sub',id:s.id});});
  s.subl=mk('text',{class:'sub','text-anchor':'middle'},gLab);
  s.pin=mk('g',{style:'cursor:pointer'},gLab);
  s.pin.addEventListener('click',e=>{e.stopPropagation();select({kind:'sub',id:s.id});});
  s.pin.addEventListener('mousemove',e=>pinTip(e,s));
  s.pin.addEventListener('mouseleave',()=>{$('tip').style.opacity=0;});
});
svg.addEventListener('click',()=>select({kind:'all'}));
document.addEventListener('keydown',e=>{if(e.key!=='Escape')return; if($('reader').classList.contains('on'))closeReport(); else select({kind:'all'});});

/* ---------- colour ---------- */
function mix(a,b,t){const p=h=>[1,3,5].map(i=>parseInt(h.slice(i,i+2),16));const x=p(a),y=p(b);
  return '#'+x.map((v,i)=>Math.round(v+(y[i]-v)*t).toString(16).padStart(2,'0')).join('');}
let CAND=[];
function paint(){
  const C={pink:css('--pink'),yellow:css('--yellow'),green:css('--green'),stub:css('--stub'),cool:css('--cool'),hot:css('--hot'),pending:css('--pending'),bg:css('--bg')};
  const dark=document.documentElement.dataset.theme==='dark';
  const ln=lastNight(), lastSet=new Set(((ln&&ln.target&&ln.target.files)||[]).map(key));
  const fset=feature?new Set((feats.find(x=>x.id===feature)||{files:[]}).files.map(key)):null;
  const nset=nightSel?new Set(((nightSel.target||{}).files||[]).map(key)):null;
  const q=query.toLowerCase();
  files.forEach(f=>{ if(!f.el)return;
    const k=key(f.path), st=ST[k], col=colourOf(f), r=f.risk;
    let fill, op, stroke='none', sw=0, glow=0;
    if(f.retired){fill=C.stub;op=.5;}
    else if(lens==='nights'){fill=C[col];
      if(col==='pink'){op=.34+.66*Math.pow(r,.7);glow=r>.4?(r-.25)*1.15:0;}
      else if(col==='yellow'){op=.3+.5*r;glow=r>.6?(r-.5)*.7:0;}
      else{op=.26+.36*r;}}
    else if(lens==='risk'){fill=r<.5?mix(C.cool,C.yellow,r*2):mix(C.yellow,C.hot,(r-.5)*2);op=.4+.6*r;glow=r>.5?(r-.35):0;}
    else{ if(f.test_count>0){fill=C.green;op=.3+.7*Math.min(1,Math.log10(f.test_count+1)/2.4);}
          else{fill=C.bg;stroke=C.pink;sw=1.3;op=.4+.6*r;} }
    if(st&&st.pending&&lens==='nights'){stroke=C.pending;sw=1.5;}
    let dim=false;
    if(fset&&!fset.has(k))dim=true;
    if(nset&&!nset.has(k))dim=true;
    if(q){const m=f.path.toLowerCase().includes(q)||(f.features||[]).some(id=>((feats.find(x=>x.id===id)||{}).name||'').toLowerCase().includes(q))||f.sub.name.toLowerCase().includes(q); if(!m)dim=true;}
    f.lit=!dim;
    f.el.setAttribute('fill',fill);f.el.setAttribute('opacity',dim?.06:op);
    f.el.setAttribute('stroke',stroke);f.el.setAttribute('stroke-width',sw);
    f.glow.setAttribute('fill',fill);f.glow.setAttribute('opacity',(dark&&!dim)?Math.min(.8,glow):0);
  });
  CAND=candidates(); const rank={}; CAND.forEach((c,i)=>{rank[c.s.id]=i+1;}); subs.forEach(x=>{x.cand=null;}); CAND.forEach((c,i)=>{c.rank=i+1;c.s.cand=c;});
  const filtering=!!(fset||nset||q);
  subs.forEach(s=>{ s.pin.innerHTML=''; const n=s.f.length; let pend=false; s.unlit=filtering&&!s.f.some(f=>f.lit);
    if(s.orbit){s.orbit.remove();s.orbit=null;}
    s.f.forEach(f=>{if((ST[key(f.path)]||{}).pending)pend=true;});
    const isLast=s.f.some(f=>lastSet.has(key(f.path)));
    if(isLast)s.orbit=mk('circle',{cx:s.pos[0],cy:s.pos[1],r:s.R+8,fill:'none',stroke:css('--ink'),opacity:.55},gOver);
    if(RUNNING&&s.f.some(f=>runSet.has(key(f.path))))mk('circle',{class:'liveorbit',cx:s.pos[0],cy:s.pos[1],r:s.R+13},gOver);
    const isRun=RUNNING&&s.f.some(f=>runSet.has(key(f.path)));
    s.subl.textContent=`${n} file${n==1?'':'s'}`+(isRun?' · tonight':'')+(isLast?' · last night':'')+(pend?' · review pending':'');
    s.subl.setAttribute('fill',(pend||isRun)?C.pending:css('--muted'));
    s.lab.setAttribute('opacity',s.quiet?.5:1);
    if(rank[s.id]){s.pinc=mk('circle',{fill:css('--bg'),stroke:css('--ink'),'stroke-width':1.1},s.pin);
      s.pint=mk('text',{'text-anchor':'middle','font-weight':600,fill:css('--ink')},s.pin,rank[s.id]);}
  });
  place();
  $('legend').innerHTML = lens==='nights'
    ? `<span><i style="background:var(--pink)"></i>No night yet</span><span><i style="background:var(--yellow)"></i>Night more than 30 days ago</span><span><i style="background:var(--green)"></i>Night in the last 30 days</span><span><i style="background:none;border:1.6px solid var(--pending)"></i>Waiting for review</span><span><i style="background:none;border:1.2px solid var(--ink);width:11px;height:11px;vertical-align:-2px"></i>1, 2, 3: where tonight could go</span><span>Each point is a file. Brighter is riskier, larger is longer, and the riskiest sits at the centre.</span>`
    : lens==='risk' ? `<span><i style="background:var(--cool)"></i>Low risk</span><span><i style="background:var(--yellow)"></i>Medium</span><span><i style="background:var(--hot)"></i>High</span><span>Risk is complexity and static findings, weighted up where tests are thin.</span>`
    : `<span><i style="background:var(--green)"></i>Tested, brighter with more tests</span><span><i style="background:none;border:1.4px solid var(--pink)"></i>No test reaches it</span>`;
}
function paintLinks(){const focus=hoverSub||(sel.kind==='sub'?sel.id:sel.kind==='file'?byPath[key(sel.path)].sub.id:null);
  links.forEach(l=>{ if(!l.el)return; const on=focus&&(l.a===focus||l.b===focus); l.el.setAttribute('opacity',focus?(on?Math.min(hoverSub?.8:.45,l.full*(hoverSub?2:1.2)):l.base*.2):l.base);});}
function candidates(){
  return subs.filter(s=>!s.quiet).map(s=>{let score=0,never=0,cx=0,sf=0;
    s.f.forEach(f=>{const c=colourOf(f);const w=c==='pink'?1:c==='yellow'?.35:0;score+=f.risk*w;if(c==='pink')never++;
      cx=Math.max(cx,(f.baseline||{}).cyclomatic_max||0);sf+=(f.baseline||{}).static_findings||0;});
    return {s,score,never,cx,sf,untested:s.f.filter(f=>!f.test_count).length};}).filter(c=>c.score>0).sort((a,b)=>b.score-a.score).slice(0,3);
}
/* text and pins keep a steady size on screen while the map zooms */
function place(){const k=Math.pow(K,.86), focus=sel.kind==='sub'?sel.id:sel.kind==='file'?byPath[key(sel.path)].sub.id:null;
  subs.forEach(s=>{const fs=12.5/k, y=s.pos[1]+s.R+16/k;
    s.lab.style.fontSize=fs+'px'; s.lab.setAttribute('y',y); s.lab.querySelectorAll('tspan').forEach(t=>t.setAttribute('x',s.pos[0]));
    s.subl.style.fontSize=(10.5/k)+'px'; s.subl.setAttribute('x',s.pos[0]); s.subl.setAttribute('y',y+(s.lines.length-1)*fs*1.2+13.5/k);
    const hide=focus===s.id; s.lab.style.display=hide?'none':''; s.subl.style.display=hide?'none':'';
    const fade=(focus&&focus!==s.id)||(!focus&&s.unlit); s.g.style.opacity=(focus&&focus!==s.id)?.28:1; s.gg.style.opacity=(focus&&focus!==s.id)?.2:(focus===s.id?.4:1); s.lab.style.opacity=fade?.38:1; s.subl.style.opacity=fade?.38:1;
    s.pin.style.display=focus===s.id?'none':'';
    if(s.orbit){s.orbit.setAttribute('stroke-width',1/K);s.orbit.setAttribute('stroke-dasharray',`${2/K} ${4/K}`);s.orbit.style.display=focus===s.id?'none':'';}
    if(s.pinc){const px=s.pos[0]+s.R*.72+7/k, py=s.pos[1]-s.R*.72-7/k;
      s.pinc.setAttribute('cx',px);s.pinc.setAttribute('cy',py);s.pinc.setAttribute('r',9.5/k);
      s.pint.setAttribute('x',px);s.pint.setAttribute('y',py+3.8/k);s.pint.setAttribute('font-size',11/k);}
  });
  gLayers.style.opacity=focus?0:1;
  gOver.querySelectorAll('.flabel').forEach(t=>{t.setAttribute('font-size',10.5/k);});
}

/* ---------- hover, tooltip ---------- */
function tip(e,f){const t=$('tip'), st=ST[key(f.path)], b=f.baseline||{};
  t.innerHTML=`<b>${esc(f.path)}</b><span>${esc(f.sub.name)}</span><br>`+
   (f.retired?`<span>${f.built===false?'Not built by any project':'Retired stub'}</span>`:`complexity ${b.cyclomatic_max??'–'} · ${b.static_findings??'–'} findings · ${f.test_count||0} tests<br><span>${st?`last night ${esc(st.date)} (${esc(st.type)})${st.pending?', review pending':''}`:'no night yet'}</span>`);
  t.style.opacity=1; const w=t.offsetWidth,h=t.offsetHeight;
  t.style.left=Math.min(window.innerWidth-w-8,e.clientX+14)+'px'; t.style.top=Math.max(8,e.clientY-h-12)+'px';}
function pinTip(e,s){const c=s.cand, t=$('tip'); if(!c)return;
  const ord=['First','Second','Third'][c.rank-1]||('Number '+c.rank);
  t.innerHTML=`<b>${ord} suggestion for tonight</b><span>${esc(s.name)}</span><br>`+
    `${c.never?c.never+' file'+(c.never==1?'':'s')+' no night has reached':'its last night was over 30 days ago'} · complexity up to ${c.cx} · ${c.sf} static finding${c.sf==1?'':'s'} · ${c.untested} file${c.untested==1?'':'s'} with no tests<br>`+
    `<span>The numbers rank where a night would do the most good: the riskiest code that no night has reached, or not for over 30 days. Click to open it and start a night here. In Claude Code, /nightshift tellme turns these three into a night type and an estimate each.</span>`;
  t.style.opacity=1; const w=t.offsetWidth,h=t.offsetHeight;
  t.style.left=Math.min(window.innerWidth-w-8,e.clientX+14)+'px'; t.style.top=Math.max(8,e.clientY-h-12)+'px';}
function hover(f){gOver.querySelectorAll('.hv').forEach(n=>n.remove());
  document.querySelectorAll('.row.hl').forEach(n=>n.classList.remove('hl'));
  if(!f)return; mk('circle',{class:'hv',cx:f.x,cy:f.y,r:f.r+2.5,fill:'none',stroke:css('--ink'),'stroke-width':1.2/K},gOver);
  const row=document.querySelector(`.row[data-path="${CSS.escape(f.path)}"]`); if(row)row.classList.add('hl');}

/* ---------- zoom and drill-down ---------- */
function zoomTo(box,ms){const from=VB.slice(), t0=performance.now();
  if(!svg.clientWidth||!svg.clientHeight){VB=box.slice();svg.setAttribute('viewBox',VB.join(' '));return box;} // the map is hidden behind Results
  const ar=svg.clientWidth/Math.max(1,svg.clientHeight); let [x,y,w,h]=box;
  if(w/h<ar){const nw=h*ar;x-=(nw-w)/2;w=nw;}else{const nh=w/ar;y-=(nh-h)/2;h=nh;}
  const T=[x,y,w,h];
  function step(now){const k=Math.min(1,(now-t0)/(ms||700)), e=k<.5?4*k*k*k:1-Math.pow(-2*k+2,3)/2;
    VB=from.map((v,i)=>v+(T[i]-v)*e); svg.setAttribute('viewBox',VB.join(' ')); if(k<1)requestAnimationFrame(step);}
  requestAnimationFrame(step); return T;}
function select(s){sel=s; nightSel=null; gOver.innerHTML=''; subs.forEach(x=>x.orbit=null);
  if(s.kind==='all'){K=1;zoomTo([0,0,W,H]);}
  else{const sub=s.kind==='sub'?subById[s.id]:byPath[key(s.path)].sub, pad=Math.max(100,sub.R*2.1);
    const T=zoomTo([sub.pos[0]-sub.R-pad*1.4,sub.pos[1]-sub.R-pad*.72,2*(sub.R+pad*1.4),2*(sub.R+pad*.72)]); K=W/T[2];
    const k=Math.pow(K,.86), fs=10.5/k, top=sub.quiet?[]:sub.f.slice(0,Math.min(8,sub.f.length));
    const L=top.map((f,i)=>{let a=Math.atan2(f.y-sub.pos[1],f.x-sub.pos[0]); if(Math.hypot(f.x-sub.pos[0],f.y-sub.pos[1])<1.5)a=-Math.PI/2+i*GA;
      const R=sub.R+13/k; return {f,right:Math.cos(a)>=0,x:sub.pos[0]+R*Math.cos(a),y:sub.pos[1]+R*Math.sin(a)};});
    [true,false].forEach(side=>{const g=L.filter(l=>l.right===side).sort((a,b)=>a.y-b.y);
      for(let i=1;i<g.length;i++)if(g[i].y-g[i-1].y<fs*1.35)g[i].y=g[i-1].y+fs*1.35;});
    L.forEach(l=>{const ex=l.x+(l.right?5:-5)/k;
      mk('path',{d:`M${l.f.x} ${l.f.y} L${l.x} ${l.y} L${ex} ${l.y}`,fill:'none',stroke:css('--muted'),'stroke-width':.8/K,opacity:.75},gOver);
      mk('text',{class:'flabel',x:ex+(l.right?3:-3)/k,y:l.y+fs*.33,'text-anchor':l.right?'start':'end','font-size':fs},gOver,base(l.f.path));});
    if(s.kind==='file'){const f=byPath[key(s.path)];mk('circle',{cx:f.x,cy:f.y,r:f.r+3/k,fill:'none',stroke:css('--ink'),'stroke-width':1.6/K},gOver);}
  }
  paint(); paintLinks(); panel(); crumb();}
function crumb(){const c=$('crumb'); if(sel.kind==='all'){c.innerHTML='';return;}
  const sub=sel.kind==='sub'?subById[sel.id]:byPath[key(sel.path)].sub;
  c.innerHTML=`<a id="c0">Atlas</a> / `+(sel.kind==='file'?`<a id="c1">${esc(sub.name)}</a> / ${esc(base(sel.path))}`:esc(sub.name));
  $('c0').onclick=()=>select({kind:'all'}); if($('c1'))$('c1').onclick=()=>select({kind:'sub',id:sub.id});}

/* ---------- side panel ---------- */
const dotc=c=>`var(--${c})`;
const FOUND={bug_sev1:'severity 1 bugs',bug_sev2:'severity 2 bugs',bug_sev3:'severity 3 bugs',failed_mutation:'failed mutations',missing_tests:'missing tests',could_be_stronger:'tests that could be stronger',potential_bugs:'potential bugs',too_complex:'too complex',shared_state:'shared state',never_exercised:'never exercised',hidden_errors:'hidden errors',built_in_assumptions:'built-in assumptions',tests_prove_nothing:'tests that prove nothing',threading_memory:'threading and memory'};
function nightHtml(n){const f=Object.entries(n.found||{}).filter(([k,v])=>v).map(([k,v])=>`${v} ${FOUND[k]||k}`).join(' · ');
  return `<div class="nightcard"><b>${esc(fmt(day(n.date)))}</b> · ${esc(n.night_type)}${n.target&&n.target.name?` on ${esc(n.target.name)}`:''}<small>${f||'Atlas built'}</small><small>${n.review_status==='pending'?'<span style="color:var(--pending)">Waiting for review</span>':n.review_status==='reviewed'?(n.review_note?esc(n.review_note.charAt(0).toUpperCase()+n.review_note.slice(1)):'Reviewed'):''}${n.report?` · <a data-report="${esc(n.date)}|${esc(n.branch||'')}" style="cursor:pointer;color:var(--ink);border-bottom:1px solid var(--faint)">report</a>`:''}</small></div>`;}
function fileRows(list){return list.map(f=>{const c=colourOf(f),b=f.baseline||{};
  return `<div class="row" data-path="${esc(f.path)}"><span class="d" style="background:${dotc(c)}"></span><span class="n">${esc(base(f.path))}<small>${f.retired?(f.built===false?'not built':'retired'):`complexity ${b.cyclomatic_max??'–'} · ${b.static_findings??0} findings · ${f.test_count||0} tests`}</small></span><span class="bar"><span style="width:${Math.round(f.risk*100)}%"></span></span></div>`;}).join('');}
function bindRows(){document.querySelectorAll('.row[data-path]').forEach(r=>{const f=byPath[key(r.dataset.path)];
  r.onmouseenter=()=>hover(f); r.onmouseleave=()=>hover(null); r.onclick=()=>select({kind:'file',path:f.path});});
  document.querySelectorAll('[data-sub]').forEach(r=>r.onclick=()=>select({kind:'sub',id:r.dataset.sub}));
  document.querySelectorAll('.chip[data-f]').forEach(c=>c.onclick=()=>{feature=feature===c.dataset.f?null:c.dataset.f;if(sel.kind!=='all'){select({kind:'all'});}else{paint();panel();}});
  const cp=$('copy'); if(cp)cp.onclick=()=>{const t=cp.dataset.t, lab=cp.textContent; const done=()=>{cp.textContent='Copied';setTimeout(()=>cp.textContent=lab,1400);};
    (navigator.clipboard?navigator.clipboard.writeText(t):Promise.reject()).then(done,()=>{const i=document.createElement('input');i.value=t;document.body.appendChild(i);i.select();try{document.execCommand('copy');done();}catch(e){}i.remove();});};}
function panel(){const P=$('panel'); let h='';
  const live=files.filter(f=>!f.retired), tot=live.reduce((a,f)=>a+f.risk,0)||1, sh={green:0,yellow:0,pink:0};
  live.forEach(f=>sh[colourOf(f)]+=f.risk/tot);
  if(nightSel){h+=`<h2>Night of ${esc(fmt(day(nightSel.date)))}</h2><p>${esc(nightSel.night_type)}${nightSel.target&&nightSel.target.name?' on '+esc(nightSel.target.name):''}</p>`+nightHtml(nightSel)+nightSummary(nightSel)+
     (nightSel.actual_minutes?`<p>Ran ${nightSel.actual_minutes} minutes${nightSel.estimate_minutes?`, estimated ${nightSel.estimate_minutes}`:''}.</p>`:'')+
     `<h3>Files it worked on</h3>`+fileRows(((nightSel.target||{}).files||[]).map(p=>byPath[key(p)]).filter(Boolean));}
  else if(sel.kind==='all'&&feature){const ft=feats.find(x=>x.id===feature), fl=ft.files.map(p=>byPath[key(p)]).filter(Boolean).sort((a,b)=>b.risk-a.risk);
    const ss=[...new Set(fl.map(f=>f.sub.name))];
    h+=`<h2>${esc(ft.name)}</h2><p>${ft.summary?esc(ft.summary)+'<br>':''}Feature${ft.confirmed===false?' (unconfirmed)':''} · ${fl.length} files across ${ss.length} subsystem${ss.length==1?'':'s'}</p>`+
       `${composer({type:"feature",name:ft.name,files:ft.files||[]})}<button class="btn ghost" id="clr" style="margin-top:8px">Show everything</button><h3>Its files, riskiest first</h3>`+fileRows(fl);}
  else if(sel.kind==='all'){const ln=lastNight();
    h+=`<h2>${esc(A.product||'Atlas')}</h2><p>How much of the product\u2019s risk a night has reached</p>`+
       `<div class="big">${Math.round((sh.green+sh.yellow)*100)}%<small>${Math.round(sh.green*100)}% in the last 30 days</small></div>`+
       `<div class="stack"><span style="width:${sh.green*100}%;background:var(--green)"></span><span style="width:${sh.yellow*100}%;background:var(--yellow)"></span><span style="width:${sh.pink*100}%;background:var(--pink)"></span></div>`;
    h+=liveLog();
    const rb=A.rebuild; if(rb&&rb.pending){const ch=rb.changes||[], KIND={added:'Added',removed:'Removed',merged:'Merged',split:'Split',renamed:'Renamed',moved:'Moved'};
      h+=`<h3>The Atlas was rebuilt${rb.date?' on '+esc(fmt(day(rb.date))):''}</h3>`+(ch.length?ch.slice(0,12).map(c=>`<div class="hl"><span class="k">${esc(KIND[c.kind]||c.kind||'')}</span><span><b>${esc(c.name||'')}</b> <span style="color:var(--muted)">${esc(c.what||'')}</span>${c.note?'<br>'+esc(c.note):''}</span></div>`).join('')+(ch.length>12?`<p>and ${ch.length-12} more, in the report.</p>`:''):'<p>Nothing in the structure changed.</p>')+
        `<p style="margin-top:8px"><span style="color:var(--pending)">Waiting for you to confirm.</span> Type /nightshift and it asks about these changes only.</p>`;}
    if(ln)h+=`<h3>Last night</h3>`+nightHtml(ln)+nightSummary(ln);
    if(CAND.length){h+=`<h3>Where tonight could go</h3>`+CAND.map((c,i)=>`<div class="cand" data-sub="${esc(c.s.id)}"><span class="num">${i+1}</span><span><b>${esc(c.s.name)}</b><small>${c.never?c.never+' files no night has reached':'last night was over 30 days ago'} · complexity up to ${c.cx} · ${c.sf} findings · ${c.untested} untested</small></span></div>`).join('');}
    h+=tasksBlock(TASKS,'Tasks the nights have left',5);
    const qs=(A.questions||[]).filter(q=>q.answer==null); if(qs.length)h+=`<h3>Waiting for you</h3><p>${qs.length} question${qs.length==1?'':'s'} at the next /nightshift</p>`;
    h+=`<h3>Features</h3><div class="chips">`+feats.map(f=>`<button class="chip${feature===f.id?' on':''}" data-f="${esc(f.id)}">${esc(f.name)}</button>`).join('')+`</div>`;
    h+=`<h3>After a major change</h3><p>When a feature or a subsystem has been added, removed, merged or split, redraw the map. Night history is kept, and so are the names and places of what did not change.</p><div style="margin-top:8px"><button class="mini ghost" data-copy="/nightshift rebuild atlas" data-hint="rebuild">Copy: rebuild the Atlas</button></div><div class="cdone" id="rbdone"></div>`;
    if(A.complete===false)h+=`<div class="note">This Atlas is not complete yet. The next night continues it.</div>`;}
  else if(sel.kind==='sub'){const s=subById[sel.id], n=s.f.length, t=s.f.reduce((a,f)=>a+(f.test_count||0),0), cx=Math.max(0,...s.f.map(f=>(f.baseline||{}).cyclomatic_max||0)), sf=s.f.reduce((a,f)=>a+((f.baseline||{}).static_findings||0),0);
    const cnt={green:0,yellow:0,pink:0,stub:0}; s.f.forEach(f=>cnt[colourOf(f)]++);
    const nights=TALLY.filter(x=>x.night_type!=='atlas'&&day(x.date)<=asOf&&((x.target||{}).files||[]).some(p=>(byPath[key(p)]||{}).sub===s));
    const rel=links.filter(l=>l.a===s.id||l.b===s.id).map(l=>{const me=l.a===s.id;return {o:subById[me?l.b:l.a],uses:me?(l.a_uses_b||0):(l.b_uses_a||0),usedBy:me?(l.b_uses_a||0):(l.a_uses_b||0)};}).filter(r=>r.o);
    const usedBy=rel.filter(r=>r.usedBy>0).sort((a,b)=>b.usedBy-a.usedBy), uses=rel.filter(r=>r.uses>0).sort((a,b)=>b.uses-a.uses);
    const chipsOf=(list,k)=>`<div class="chips">`+list.slice(0,8).map(r=>`<button class="chip" data-sub="${esc(r.o.id)}" title="${r[k]} reference${r[k]==1?'':'s'}">${esc(r.o.name)}</button>`).join('')+`</div>`;
    h+=`<h2>${esc(s.name)}</h2><p>${esc(s.summary||'')}</p><div class="kv"><div><b>${n}</b>files</div><div><b>${t}</b>tests</div><div><b>${cx||'–'}</b>max complexity</div><div><b>${sf}</b>findings</div></div>`+
       (s.quiet?'':`<div class="stack"><span style="width:${cnt.green/n*100}%;background:var(--green)"></span><span style="width:${cnt.yellow/n*100}%;background:var(--yellow)"></span><span style="width:${cnt.pink/n*100}%;background:var(--pink)"></span></div>${composer({type:"subsystem",name:s.name,files:s.f.map(f=>f.path)})}`)+
       (usedBy.length?`<h3>Relied on by</h3>`+chipsOf(usedBy,'usedBy'):'')+(uses.length?`<h3>Relies on</h3>`+chipsOf(uses,'uses'):'')+
       tasksBlock(TASKS.filter(t=>(t.files||[]).some(p=>(byPath[key(p)]||{}).sub===s)),'Tasks here',4)+
       `<h3>Nights here</h3>`+(nights.length?nights.slice().reverse().map(nightHtml).join(''):'<p>None yet.</p>')+
       `<h3>Files, riskiest first</h3>`+fileRows(s.f);}
  else{const f=byPath[key(sel.path)], b=f.baseline||{}, st=ST[key(f.path)];
    const g=(lab,val,frac)=>`<div class="gauge"><span>${lab}</span><span class="bar"><span style="width:${Math.round(Math.max(0,Math.min(1,frac))*100)}%"></span></span><b>${val}</b></div>`;
    h+=`<h2>${esc(base(f.path))}</h2><p>${esc(f.path)} · <a data-sub="${esc(f.sub.id)}" style="cursor:pointer;border-bottom:1px solid var(--faint)">${esc(f.sub.name)}</a></p>`+
       `<div style="margin-top:10px"><span class="tag" style="color:${dotc(colourOf(f))}">${st?`night ${esc(st.date)}`:(f.retired?(f.built===false?'not built':'retired stub'):'no night yet')}</span>${st&&st.pending?'<span class="tag" style="color:var(--pending)">review pending</span>':''}</div>`+
       (f.retired?'':`<h3>Why it matters</h3>`+g('Risk',Math.round(f.risk*100),f.risk)+g('Max complexity',b.cyclomatic_max??'–',(b.cyclomatic_max||0)/80)+g('Maintainability',b.maintainability_min??'–',(b.maintainability_min||0)/100)+g('Static findings',b.static_findings??'–',(b.static_findings||0)/60)+g('Tests reaching it',f.test_count||0,Math.log10((f.test_count||0)+1)/3)+
       `<p>${f.lines||'–'} lines · ${f.functions||'–'} functions</p>${composer({type:"file",name:f.path,files:[f.path]})}`)+
       ((f.features||[]).length?`<h3>Features it serves</h3><div class="chips">`+f.features.map(id=>{const ft=feats.find(x=>x.id===id);return ft?`<button class="chip${feature===id?' on':''}" data-f="${esc(id)}">${esc(ft.name)}</button>`:'';}).join('')+`</div>`:'')+
       `<h3>Nights on this file</h3>`+(st?st.nights.slice().reverse().map(nightHtml).join(''):'<p>None yet.</p>');}
  P.innerHTML=h; P.scrollTop=0; bindRows(); bindReports(P); bindTasks(P);
  P.querySelectorAll('[data-start]').forEach(b=>b.onclick=()=>{const c=b.closest('.composer'), t=COMPOSE; if(!t)return;
    const nt=c.querySelector('.nt').value, hrs=+c.querySelector('.hrs').value, label=(NIGHT_TYPES.find(x=>x[0]===nt)||[])[1]||nt;
    const text=command('go',[`Start now: ${label.replace(/ \(.*\)/,'').toLowerCase()} on ${t.name}`,`${t.files.length} file${t.files.length==1?'':'s'}, for up to ${hrs} hours`],{target:t,night_type:nt,hours:hrs});
    copyText(text,b); const d=c.nextElementSibling; if(d){d.innerHTML=howTo('now');d.style.display='block';}}); const clr=$('clr'); if(clr)clr.onclick=()=>{feature=null;paint();panel();};
}

/* ---------- a night in progress ---------- */
const hm=m=>`${Math.floor(m/60)} h ${String(Math.round(m%60)).padStart(2,'0')}`;
const clock=t=>new Date(t).toLocaleTimeString(undefined,{hour:'2-digit',minute:'2-digit'});
function live(){const el=$('live'); if(!RUN){el.hidden=true;return;}
  const t0=Date.parse(RUN.started), t1=Date.parse(RUN.stop_at), ended=RP.ended?Date.parse(RP.ended):null, now=ended||Date.now();
  const upd=RP.updated?Date.parse(RP.updated):t0, age=Math.max(0,Math.round((Date.now()-upd)/60000));
  const exp=RP.expect_until?Date.parse(RP.expect_until):0, quietUntil=Math.max(upd+20*60000, exp?exp+10*60000:0), stale=!ended&&Date.now()>quietUntil;
  const longStep=!ended&&!stale&&exp>Date.now();
  const counts=Object.entries(RP.counts||{}).map(([k,v])=>`<em>${esc(v)}</em> ${esc(String(k).replace(/_/g,' '))}`).join(' · ');
  const phase=RP.phase?(RP.step&&RP.of?`phase ${esc(RP.step)} of ${esc(RP.of)}: `:'')+esc(RP.phase):'starting';
  el.hidden=false; el.className=ended?'ended':stale?'stale':'';
  el.innerHTML=`<span class="pulse"></span><b>${ended?'Night finished':stale?'Night may have stopped':'Night in progress'}</b>`+
    `<span><em>${esc(RUN.night_type||'')}</em> on <em>${esc((RUN.target||{}).name||'')}</em></span><span>${phase}${RP.note?' · '+esc(RP.note):''}</span>`+
    (counts?`<span>${counts}</span>`:'')+
    `<span class="tbar"><i style="width:${Math.max(0,Math.min(100,100*(now-t0)/Math.max(1,t1-t0)))}%"></i></span>`+
    `<span>${hm((now-t0)/60000)} of ${hm((t1-t0)/60000)}${ended?'':' · stops '+clock(t1)}</span>`+
    (ended&&lastNight()&&lastNight().report?`<button class="mini" id="liveread">Read the report</button><button class="mini" id="livetasks">Create tasks</button>`:'')+
    (ended?`<span>ended ${clock(ended)}</span>`:`<span>${stale?'no report for':'last report'} ${age} min${stale?'':' ago'}${longStep?' · in a long step, next report by '+clock(exp):''}${stale&&exp?' · it was expected by '+clock(exp):''}</span>`);}
function liveButtons(){const n=lastNight(), a=$('liveread'), b=$('livetasks'); if(!n)return;
  if(a)a.onclick=()=>openReport(n); if(b)b.onclick=()=>{openReport(n);const k=document.querySelector('#reader .rtasks'); if(k){k.style.boxShadow='0 0 0 3px var(--pending)';setTimeout(()=>{k.style.boxShadow='';},1600);}};}
function liveLog(){ if(!RUN)return ''; const log=(RP.log||[]).slice(-7).reverse();
  return `<h3>${RP.ended?'The night that just ended':'Tonight'}</h3>`+(log.length?log.map(l=>`<div class="logline"><b>${esc(String(l.time||'').slice(11,16))}</b>${esc(l.text||'')}</div>`).join(''):'<p>No report yet.</p>');}

/* ---------- reports: summary in the panel, the full report in a reader ---------- */
const REPORTS=DATA.reports||{};
const pendingNights=()=>TALLY.filter(n=>n.review_status==='pending'&&day(n.date)<=asOf);
function md(src){
  const L=String(src).replace(/\r/g,'').split('\n'), out=[]; let i=0;
  const inl=t=>esc(t).replace(/`([^`]+)`/g,'<code>$1</code>').replace(/\*\*([^*]+)\*\*/g,'<b>$1</b>').replace(/(^|[\s(])\*([^*\s][^*]*)\*/g,'$1<i>$2</i>').replace(/\[([^\]]+)\]\(([^)]+)\)/g,'$1');
  const isRow=l=>/^\s*\|.*\|\s*$/.test(l), cells=l=>l.trim().replace(/^\||\|$/g,'').split('|').map(c=>c.trim());
  const isItem=l=>/^\s*([-*+]|\d+[.)])\s+/.test(l), block=l=>/^(#{1,5}\s|```|\s*>|\s*([-*+]|\d+[.)])\s+)/.test(l)||isRow(l)||/^\s*(-{3,}|\*{3,})\s*$/.test(l);
  while(i<L.length){ const l=L[i]; let m;
    if(/^```/.test(l)){const b=[];i++;while(i<L.length&&!/^```/.test(L[i]))b.push(L[i++]);i++;out.push('<pre>'+esc(b.join('\n'))+'</pre>');continue;}
    if((m=l.match(/^(#{1,5})\s+(.*)$/))){out.push(`<h${m[1].length}>${inl(m[2])}</h${m[1].length}>`);i++;continue;}
    if(/^\s*(-{3,}|\*{3,})\s*$/.test(l)){out.push('<hr>');i++;continue;}
    if(isRow(l)&&i+1<L.length&&/^\s*\|[\s:|-]+\|\s*$/.test(L[i+1])){const h=cells(l);i+=2;const rows=[];while(i<L.length&&isRow(L[i]))rows.push(cells(L[i++]));
      out.push('<table><thead><tr>'+h.map(c=>`<th>${inl(c)}</th>`).join('')+'</tr></thead><tbody>'+rows.map(r=>'<tr>'+r.map(c=>`<td>${inl(c)}</td>`).join('')+'</tr>').join('')+'</tbody></table>');continue;}
    if(isItem(l)){const ord=/^\s*\d+[.)]\s+/.test(l), items=[];
      while(i<L.length&&(isItem(L[i])||(/^\s{2,}\S/.test(L[i])&&items.length))){ if(isItem(L[i])){const ind=L[i].match(/^\s*/)[0].length;items.push({ind,t:L[i].replace(/^\s*([-*+]|\d+[.)])\s+/,'')});}else items[items.length-1].t+=' '+L[i].trim(); i++;}
      out.push(`<${ord?'ol':'ul'}>`+items.map(it=>`<li${it.ind>=2?' style="margin-left:'+Math.min(60,it.ind*9)+'px"':''}>${inl(it.t)}</li>`).join('')+`</${ord?'ol':'ul'}>`);continue;}
    if(/^\s*>/.test(l)){const b=[];while(i<L.length&&/^\s*>/.test(L[i]))b.push(L[i++].replace(/^\s*>\s?/,''));out.push('<blockquote>'+inl(b.join(' '))+'</blockquote>');continue;}
    if(!l.trim()){i++;continue;}
    const p=[l];i++;while(i<L.length&&L[i].trim()&&!block(L[i]))p.push(L[i++]);out.push('<p>'+inl(p.join(' '))+'</p>');
  }
  return out.join('\n');
}
/* "Create tasks from this report": a checklist of what the night left, ticked and handed to nightshift in one paste */
function reportItems(n, src){
  const items=TASKS.filter(t=>(t.from||{}).date===n.date).map(t=>({id:t.id,kind:t.night_type||'task',text:t.title||'',sec:'Task'}));
  if(!src)return items;
  const L=String(src).replace(/\r/g,'').split('\n'); let sec='', take=false, cur=null;
  const clean=t=>t.replace(/`([^`]+)`/g,'$1').replace(/\*\*([^*]+)\*\*/g,'$1').replace(/\[([^\]]+)\]\([^)]+\)/g,'$1').replace(/\s+/g,' ').trim();
  const flush=()=>{if(cur){const t=clean(cur); if(t.length>=12&&!/\bT-\d+\b/.test(t)&&!items.some(x=>x.text===t))items.push({id:null,kind:'finding',text:t,sec}); cur=null;}};
  for(const l of L){ let m;
    if((m=l.match(/^#{1,4}\s+(.*)$/))){flush(); sec=clean(m[1]).replace(/^\d+[.)]\s*/,''); take=/finding|left for later|recommend|candidate|question/i.test(sec); continue;}
    if(!take)continue;
    if((m=l.match(/^([-*+]|\d+[.)])\s+(.*)$/))){flush(); cur=m[2]; continue;}
    if(cur!==null&&/^\s+\S/.test(l)&&!/^\s*([-*+]|\d+[.)])\s+/.test(l)){cur+=' '+l.trim(); continue;}
    if(!l.trim())continue;
    flush();
  }
  flush(); return items;}
function checklistHtml(items){ if(!items.length)return `<div class="rtasks"><h3>Create tasks from this report</h3><p>This report lists nothing to hand on. To make a task from any passage, select the text and press <b style="color:var(--ink)">Copy as task</b>.</p></div>`;
  return `<div class="rtasks" id="ckbox"><h3>Create tasks from this report</h3><p>Tick what you want done, then press one of the two Copy buttons. What it copies is a complete command with every answer in it: paste it into Claude Code and press Enter. It asks nothing.</p>`+
    items.map((x,i)=>`<label class="ck"><input type="checkbox" data-i="${i}"><span class="k ${esc(x.kind)}">${esc(x.id?x.kind:x.sec.toLowerCase().includes('later')?'later':x.kind)}</span><span>${esc(x.text.length>230?x.text.slice(0,227)+'...':x.text)}${x.id?` <small>${esc(x.id)}</small>`:''}</span></label>`).join('')+
    `<div class="ckbar"><a id="ckall">Select all</a><span id="ckn">None ticked</span><span class="sp"></span>${hoursSelect('ckh')}<button class="mini ghost" id="cknow" disabled>Copy: do now</button><button class="mini" id="cktonight" disabled>Copy: save for tonight</button></div><div id="ckdone"></div></div>`;}
function bindChecklist(n, items){const box=$('ckbox'); if(!box)return;
  const boxes=[...box.querySelectorAll('input[type=checkbox]')], picked=()=>boxes.filter(b=>b.checked).map(b=>items[+b.dataset.i]);
  const upd=()=>{const k=picked().length; $('ckn').textContent=k?k+' ticked':'None ticked'; $('cknow').disabled=$('cktonight').disabled=!k; $('ckall').textContent=k===boxes.length?'Clear all':'Select all';};
  boxes.forEach(b=>b.onchange=upd);
  $('ckall').onclick=()=>{const all=picked().length===boxes.length; boxes.forEach(b=>b.checked=!all); upd();};
  const text=when=>taskCommand(when,picked(),{date:n.date,night_type:n.night_type,report:n.report},+box.querySelector('.ckh').value);
  const done=when=>{const t=text(when), k=picked().length, d=$('ckdone');
    d.innerHTML=`<b>Copied ${k} task${k==1?'':'s'}, to ${when==='now'?'do now':'save for tonight'}.</b><ol><li>Go to Claude Code, in a session opened in this repository.</li><li>Paste, and press Enter.</li></ol>`+
      `You do not need to type <code>/nightshift</code> first: the command is the first line of what was copied. It asks nothing. `+
      (when==='now'?'It checks, starts the night, and tells you when you can leave: about half a minute.':'It saves them in a few seconds. Start them later with <code>/nightshift run task</code>.')+
      `<pre>${esc(t)}</pre>`;
    d.style.display='block';};
  $('cknow').onclick=e=>{copyText(text('now'),e.currentTarget);done('now');};
  $('cktonight').onclick=e=>{copyText(text('tonight'),e.currentTarget);done('tonight');};}
function openReport(n){const R=$('reader'), txt=REPORTS[n.report];
  R.innerHTML=`<div class="rbar"><b>Night of ${esc(fmt(day(n.date)))}</b><span>${esc(n.night_type)}${n.target&&n.target.name?' on '+esc(n.target.name):''}</span><span class="sp"></span>`+
    (n.review_status==='pending'?`<button class="mini ghost" id="rcopy">Copy /nightshift review</button>`:'')+`<button class="mini" id="rclose">Back to the Atlas</button></div>`+
    checklistHtml(reportItems(n,txt))+
    `<article data-night="${esc(n.date)}|${esc(n.branch||'')}">${txt?md(txt):'<p>The report is not in this page. It is at '+esc(n.report||'')+'.</p>'}<p style="color:var(--muted);font-size:12px;margin-top:30px">${esc(n.report||'')}</p></article>`;
  (VIEW==='results'?document.body:$('stage')).appendChild(R); R.classList.add('on'); R.classList.toggle('float',VIEW==='results'); R.scrollTop=0; $('rclose').onclick=closeReport; const c=$('rcopy'); if(c)c.onclick=()=>copyText('/nightshift review',c); bindTasks(R); bindChecklist(n,reportItems(n,txt));}
function closeReport(){$('reader').classList.remove('on');$('seltask').style.display='none';}
/* any passage of a report can be handed back to nightshift: select it, then Copy as task */
(function(){const bar=$('seltask'); let picked='', night=null;
  function check(){const sel=window.getSelection(), txt=sel?String(sel).trim():'';
    const art=document.querySelector('#reader.on article[data-night]');
    if(!art||txt.length<12||!sel.rangeCount||!art.contains(sel.getRangeAt(0).commonAncestorContainer)){bar.style.display='none';return;}
    const r=sel.getRangeAt(0).getBoundingClientRect(), [d,br]=art.dataset.night.split('|');
    picked=txt.replace(/\s*\n\s*/g,' ').replace(/\s{2,}/g,' '); night=TALLY.find(x=>x.date===d&&(x.branch||'')===br)||TALLY.find(x=>x.date===d);
    bar.style.display='flex'; bar.style.left=Math.max(8,Math.min(window.innerWidth-250,r.left))+'px'; bar.style.top=Math.min(window.innerHeight-48,r.bottom+8)+'px';}
  document.addEventListener('mouseup',e=>{if(bar.contains(e.target))return;setTimeout(check,0);}); document.addEventListener('keyup',e=>{if(e.shiftKey||e.key==='Shift')check();});
  $('reader').addEventListener('scroll',()=>{bar.style.display='none';});
  bar.addEventListener('mousedown',e=>e.preventDefault());
  bar.querySelectorAll('button').forEach(b=>b.addEventListener('click',()=>{ if(!picked)return; const n=night||{};
    copyText(taskCommand(b.dataset.when,[{text:picked}],{date:n.date,night_type:n.night_type,report:n.report}),b); pasteHint(b.dataset.when);
    setTimeout(()=>{bar.style.display='none';},1500);}));})();
function copyText(t,btn){const lab=btn.textContent, done=()=>{btn.textContent='Copied';setTimeout(()=>btn.textContent=lab,1400);};
  (navigator.clipboard?navigator.clipboard.writeText(t):Promise.reject()).then(done,()=>{const i=document.createElement('input');i.value=t;document.body.appendChild(i);i.select();try{document.execCommand('copy');done();}catch(e){}i.remove();});}
function coldOf(n){const c=n.cold_reviews||{}, g=c.night, open=+c.objections_open||0;
  if(g)return {cls:open?'open':'', head:open?`Cold review: ${open} objection${open==1?'':'s'} still open`:(g.verdict==='object'?'Cold review: objections raised, all answered':'Cold review: accepted'), line:g.line||'', open};
  if((+c.run||0)>0)return {cls:open?'open':'', head:`Cold review of ${c.run} change${c.run==1?'':'s'}: ${open?open+' objection'+(open==1?'':'s')+' still open':'no objection open'}`, line:'', open};
  return {cls:'none', head:'No cold review ran for this night', line:'', open:0};}
function nightSummary(n){ let h='';
  if(n.summary)h+=`<div class="sumtext">${esc(n.summary)}</div>`;
  if(n.night_type!=='atlas'||n.cold_reviews&&n.cold_reviews.night){const c=coldOf(n);h+=`<div class="cold ${c.cls}"><b>${esc(c.head)}</b>${c.line?'<br>'+esc(c.line):''}</div>`;}
  (n.highlights||[]).slice(0,8).forEach(x=>{h+=`<div class="hl"><span class="k ${esc(x.kind||'')}">${esc(x.kind||'note')}</span><span><b>${esc(x.text||'')}</b>${x.file?' · '+esc(base(x.file)):''}</span></div>`;});
  const left=TASKS.filter(t=>(t.from||{}).date===n.date).length; if(left)h+=`<p style="margin-top:8px">It left <b style="color:var(--ink);font-weight:600">${left} task${left==1?'':'s'}</b> for later, listed under Tasks.</p>`;
  if(n.review_status==='pending')h+=`<p style="margin-top:8px"><span style="color:var(--pending)">Waiting for your review.</span> ${esc(n.waiting||'')}</p>`;
  h+=`<div style="margin-top:10px;display:flex;gap:8px;flex-wrap:wrap">`+(n.report?`<button class="mini" data-report="${esc(n.date)}|${esc(n.branch||'')}">Read the report</button><button class="mini" data-report="${esc(n.date)}|${esc(n.branch||'')}" data-focus="tasks">Create tasks</button>`:'')+
     (n.review_status==='pending'?`<button class="mini ghost" data-copy="/nightshift review">Copy /nightshift review</button>`:'')+`</div>`;
  return h;}
function bindReports(scope){(scope||document).querySelectorAll('[data-report]').forEach(b=>b.onclick=e=>{e.stopPropagation();const [d,br]=b.dataset.report.split('|');
    const n=TALLY.find(x=>x.date===d&&(x.branch||'')===br)||TALLY.find(x=>x.date===d); if(n){openReport(n); if(b.dataset.focus==='tasks'){const k=document.querySelector('#reader .rtasks'); if(k){k.style.boxShadow='0 0 0 3px var(--pending)';setTimeout(()=>{k.style.boxShadow='';},1600);}}}});
  (scope||document).querySelectorAll('[data-copy]').forEach(b=>b.onclick=e=>{e.stopPropagation();copyText(b.dataset.copy,b);
    if(b.dataset.hint==='rebuild'){const d=$('rbdone'); if(d){d.innerHTML='<b>Copied.</b> Paste it into Claude Code and press Enter. It starts at once and asks nothing; the first Atlas took minutes. It will not start while nights are waiting for review. To start the map over, add the word <code>fresh</code>.';d.style.display='block';}}});}
function waiting(){const el=$('wait'), w=pendingNights(); if(!w.length||RUNNING){el.hidden=true;return;}
  const n=w[w.length-1], fd=n.found||{}, bugs=(+fd.bug_sev1||0)+(+fd.bug_sev2||0)+(+fd.bug_sev3||0), f=Object.values(fd).reduce((a,b)=>a+(+b||0),0)-bugs, c=(n.changes||{}).total;
  el.hidden=false;
  el.innerHTML=`<b>${w.length>1?w.length+' nights are':'The night of '+esc(fmt(day(n.date)))+' is'} waiting for your review</b>`+
    `<span><em>${esc(n.night_type)}</em> on <em>${esc((n.target||{}).name||'')}</em></span><span>${bugs?`<em>${bugs}</em> defect${bugs==1?'':'s'} proven · `:''}${f} ${bugs?'other ':''}finding${f==1?'':'s'}${c!=null?' · <em>'+c+'</em> change'+(c==1?'':'s')+' to review':''}</span><span>${esc(coldOf(n).head.toLowerCase())}</span>`+
    `<span class="sp"></span><button class="mini" data-report="${esc(n.date)}|${esc(n.branch||'')}">Read the report</button><button class="mini" data-report="${esc(n.date)}|${esc(n.branch||'')}" data-focus="tasks">Create tasks</button><button class="mini ghost" data-copy="/nightshift review">Copy /nightshift review</button>`;
  bindReports(el);}

/* ---------- tasks: what the nights left to do, each one copyable back into nightshift ---------- */
const TASKS=(DATA.tasks||[]).filter(t=>t&&t.status!=='done'&&t.status!=='dropped'), QUEUED=new Set(DATA.queued||[]);
const TYPE_NAME={tests:'test sufficiency',mutation:'mutation testing',bugfix:'bug fixing',refactor:'refactoring',complexity:'complexity',static:'static analysis'};
const taskById=id=>TASKS.find(t=>t.id===id);
const HOURS=+DATA.hours||4;
function tok(o){return btoa(unescape(encodeURIComponent(JSON.stringify(o)))).replace(/\+/g,'-').replace(/\//g,'_').replace(/=+$/,'');}
function command(kind,lines,payload){return [`/nightshift ${kind}`].concat(lines,['token:'+tok(Object.assign({v:1},payload))]).join('\n');}
function taskCommand(when,items,from,hours){
  const lines=[when==='now'?`Start now: ${items.length} task${items.length==1?'':'s'}, for up to ${hours||HOURS} hours`:`Save for tonight: ${items.length} task${items.length==1?'':'s'}`]
    .concat(items.map(x=>`- ${x.id?x.id+': ':''}${x.text.length>150?x.text.slice(0,147)+'...':x.text}`));
  return command(when==='now'?'go':'save',lines,{from:from||{},items:items.map(x=>x.id?{id:x.id}:{text:x.text}),hours:when==='now'?(hours||HOURS):undefined});}
function hoursSelect(cls){return `<select class="${cls}" title="How long the night may run">`+[1,2,3,4,5,6,8].concat([1,2,3,4,5,6,8].includes(HOURS)?[]:[HOURS]).sort((a,b)=>a-b).map(h=>`<option value="${h}"${h===HOURS?' selected':''}>${h} h</option>`).join('')+`</select>`;}
const NIGHT_TYPES=[['complexity','Complexity (report only)'],['static','Static analysis (report only)'],['tests','Test sufficiency'],['mutation','Mutation testing'],['bugfix','Bug fixing'],['refactor','Refactoring']];
let COMPOSE=null;
function composer(target){COMPOSE=target; return `<div class="composer"><select class="nt" title="Night type">`+NIGHT_TYPES.map(([k,n])=>`<option value="${k}">${n}</option>`).join('')+`</select>`+hoursSelect('hrs')+
  `<button class="mini" data-start="1">Copy: start a night here</button></div><div class="cdone"></div>`;}
function howTo(when){return when==='now'
  ?'<b>Copied.</b> Paste it into Claude Code and press Enter. It checks, starts the night, and tells you when you can leave: about half a minute. It asks nothing.'
  :'<b>Copied.</b> Paste it into Claude Code and press Enter. It saves in a few seconds and asks nothing. Start them later with <code>/nightshift run task</code>.';}
let toastTimer=null;
function pasteHint(when){const t=$('toast'); t.innerHTML=howTo(when)+'<small>Use a Claude Code session opened in this repository. Do not type /nightshift first: the command is the first line of what you copied.</small>';
  t.style.display='block'; clearTimeout(toastTimer); toastTimer=setTimeout(()=>{t.style.display='none';},9000);}
function taskText(t){const f=t.from||{}, L=[`/nightshift task ${t.id||''}`.trim(), t.title||''];
  L.push(`Night type: ${TYPE_NAME[t.night_type]||t.night_type||'not set'}`);
  if(f.date)L.push(`From: the ${TYPE_NAME[f.night_type]||f.night_type||''} night of ${f.date}${f.finding!=null?', finding '+f.finding:''}`);
  if((t.files||[]).length)L.push(`Files: ${t.files.join(', ')}`);
  if(t.why)L.push(`Why: ${t.why}`);
  if(t.what)L.push(`What to do: ${t.what}`);
  if(t.before)L.push(`Before changing it: ${t.before}`);
  if(t.done_when)L.push(`Done when: ${t.done_when}`);
  return L.join('\n');}
function taskRow(t,full){const q=QUEUED.has(t.id), fl=t.files||[];
  return `<div class="task"><div class="thead"><span class="k ${esc(t.night_type||'')}">${esc(t.night_type||'task')}</span><span class="tt"><b>${esc(t.title||'')}</b>`+
    `<small>${esc(t.id||'')}${fl.length?' · '+esc(fl.map(base).slice(0,3).join(', '))+(fl.length>3?' +'+(fl.length-3):''):''}${t.estimate_minutes?' · about '+t.estimate_minutes+' min':''}${q?' · <span style="color:var(--pending)">saved for tonight</span>':''}</small></span>`+
    `<span class="tbtn"><button class="mini" data-task="${esc(t.id||'')}" data-when="tonight" title="Copy the command that saves this task for tonight">Save for tonight</button><button class="mini ghost" data-task="${esc(t.id||'')}" data-when="now" title="Copy the command that starts a night on this task now">Do now</button></span></div>`+
    (full?`<div class="tbody">${t.why?`<p><b>Why</b> ${esc(t.why)}</p>`:''}${t.what?`<p><b>What to do</b> ${esc(t.what)}</p>`:''}${t.before?`<p><b>Before changing it</b> ${esc(t.before)}</p>`:''}${t.done_when?`<p><b>Done when</b> ${esc(t.done_when)}</p>`:''}</div>`:'')+`</div>`;}
function tasksBlock(list,title,limit){ if(!list.length)return '';
  const sorted=list.slice().sort((a,b)=>(QUEUED.has(b.id)?1:0)-(QUEUED.has(a.id)?1:0));
  return `<h3>${esc(title)} (${list.length})</h3>`+sorted.slice(0,limit).map(t=>taskRow(t,false)).join('')+
    `<p style="margin-top:8px"><a data-alltasks="1" style="cursor:pointer;color:var(--ink);border-bottom:1px solid var(--faint)">${list.length>limit?'All '+list.length+' tasks, with the detail':'The detail of each task'}</a></p>`+
    `<p>Press Save for tonight or Do now, then paste what it copies into Claude Code. It asks nothing.</p>`;}
function openTasks(list,title){const R=$('reader');
  R.innerHTML=`<div class="rbar"><b>${esc(title||'Tasks')}</b><span>${list.length} open</span><span class="sp"></span><button class="mini" id="rclose">Back to the Atlas</button></div>`+
    `<article><p style="color:var(--muted)">Each task is something a night found and did not do. Press Save for tonight or Do now on one, then paste what it copies into Claude Code. It asks nothing.</p>`+
    list.map(t=>taskRow(t,true)).join('')+`</article>`;
  R.classList.add('on'); R.scrollTop=0; $('rclose').onclick=closeReport; bindTasks(R);}
function bindTasks(scope){(scope||document).querySelectorAll('[data-task]').forEach(b=>b.onclick=e=>{e.stopPropagation();const t=taskById(b.dataset.task);if(t){copyText(taskCommand(b.dataset.when,[{id:t.id,text:t.title||''}],t.from),b);pasteHint(b.dataset.when);}});
  (scope||document).querySelectorAll('[data-alltasks]').forEach(a=>a.onclick=e=>{e.stopPropagation();openTasks(TASKS,'Tasks the nights have left');});
  (scope||document).querySelectorAll('.task .tt').forEach(x=>x.onclick=()=>{const id=x.parentElement.querySelector('[data-task]').dataset.task;openTasks(TASKS.filter(t=>t.id===id),'Task '+id);});}

/* ---------- Results: what the nights found and did, for the period chosen ---------- */
const RTYPE={tests:'Test sufficiency',mutation:'Mutation testing',bugfix:'Bug fixing',refactor:'Refactoring',complexity:'Complexity',static:'Static analysis',tasks:'Tasks'};
const RCAT={missing_tests:'Missing tests',could_be_stronger:'Tests that could be stronger',potential_bugs:'Suspected defects',too_complex:'Functions too complex',shared_state:'Shared state',never_exercised:'Code nothing exercises',hidden_errors:'Errors hidden or swallowed',built_in_assumptions:'Built-in assumptions',tests_prove_nothing:'Tests that prove nothing',threading_memory:'Threading and memory'};
const RBUG=['bug_sev1','bug_sev2','bug_sev3'];
let PERIOD=+(store.get('period')||30), VIEW=DATA.view==='results'?'results':'map';
const rhm=m=>m>=60?`${Math.floor(m/60)} h ${String(Math.round(m%60)).padStart(2,'0')}`:`${Math.round(m)}<small> min</small>`;
const rpl=(n,w)=>`${n} ${w}${n==1?'':'s'}`;
function inPeriod(){return TALLY.filter(n=>n.night_type!=='atlas'&&day(n.date)<=TODAY&&(!PERIOD||day(n.date)>TODAY-PERIOD));}
function drawResults(){const box=$('results'); if(!box.classList.contains('on'))return;
  const N=inPeriod(), sum=(f)=>N.reduce((a,n)=>a+(+f(n)||0),0), words=PERIOD?`the last ${PERIOD} days`:'all nights on record';
  const head=`<div class="wrap"><h2 style="margin-top:6px">Results · ${esc(words)}</h2>`;
  if(!N.length){box.innerHTML=head+`<p class="lead">No night has run in ${esc(words)}.${PERIOD?' Choose a longer period at the bottom of the page.':''}</p></div>`;return;}
  const found={}, closed={}; N.forEach(n=>{for(const k in (n.found||{}))found[k]=(found[k]||0)+(+n.found[k]||0);for(const k in (n.closed||{}))closed[k]=(closed[k]||0)+(+n.closed[k]||0);});
  const sev=RBUG.map(k=>found[k]||0), sevF=RBUG.map(k=>closed[k]||0), proven=sev[0]+sev[1]+sev[2], fixedN=sevF[0]+sevF[1]+sevF[2];
  const mins=sum(n=>n.actual_minutes), tests=sum(n=>(n._x||{}).tests), cold=sum(n=>(n.cold_reviews||{}).run), coldOpen=sum(n=>(n.cold_reviews||{}).objections_open);
  const appr=sum(n=>(n.changes||{}).approved), rej=sum(n=>(n.changes||{}).rejected);
  const label=n=>`${RTYPE[n.night_type]||n.night_type} on ${(n.target||{}).name||''}`;
  const tile=(v,l,c)=>`<div class="${c||''}"><b>${v}</b><span>${l}</span></div>`;
  let h=head+`<p class="lead">In <b>${rhm(mins).replace(/<\/?small>/g,'')}</b> of unattended work, ${rpl(N.length,'night')} proved <b>${rpl(proven,'defect')}</b> that nobody knew were in the code${fixedN?`, and fixed <b>${fixedN}</b> of them`:''}.</p>`+
    `<div class="hero">`+tile(N.length,'nights run')+tile(rhm(mins),'of unattended work')+tile(proven,'defects proven<br>with a failing test','hot')+tile(fixedN,'of them fixed','ok')+(tests?tile(tests,'tests written'):'')+tile(cold,'cold reviews by<br>a second Claude')+`</div>`;
  /* the nights */
  const maxMin=Math.max(1,...N.map(n=>Math.max(n.actual_minutes||0,n.estimate_minutes||0)));
  h+=`<section><h2>The nights</h2>`+N.map(n=>{const f=n.found||{},c=n.closed||{},ch=n.changes||{},cr=n.cold_reviews||{},x=n._x||{};
    const dots=RBUG.map((k,i)=>Array.from({length:+f[k]||0},(_,j)=>`<span class="dot d${i+1}${j<(+c[k]||0)?' on':''}"></span>`).join('')).join('');
    const t0=String(n.started||'').slice(11,16),t1=String(n.ended||'').slice(11,16),nf=((n.target||{}).files||[]).length;
    return `<div class="night"><div class="when"><b>${esc(fmt(day(n.date)))}</b>${esc(t0)}${t1?' to '+esc(t1):''}</div><div>`+
      `<div class="what">${esc(RTYPE[n.night_type]||n.night_type)}<small>${esc((n.target||{}).name||'')}${nf?' · '+rpl(nf,'file'):''}</small></div>`+
      `<div class="track"><i style="width:${100*(n.actual_minutes||0)/maxMin}%"></i>${n.estimate_minutes?`<u style="left:calc(${100*n.estimate_minutes/maxMin}% - 2px)" title="estimate"></u>`:''}</div>`+
      `<div class="meta"><span>ran ${rhm(n.actual_minutes||0).replace(/<\/?small>/g,'')}${n.estimate_minutes?' · estimated '+rhm(n.estimate_minutes).replace(/<\/?small>/g,''):''}</span>`+
      (dots?`<span class="dots">${dots}</span>`:'')+(x.tests?`<span>${rpl(x.tests,'test')} written</span>`:'')+(cr.run?`<span>${rpl(cr.run,'cold review')}${cr.objections_open?', '+cr.objections_open+' open':''}</span>`:'')+
      `<span>${n.review_status==='pending'?'waiting for review':n.review_status==='reviewed'?(n.review_note?esc(n.review_note):`${ch.approved||0} approved${ch.rejected?', '+ch.rejected+' rejected':''}`):''}</span>`+
      (n.report&&REPORTS[n.report]?`<a data-report="${esc(n.date)}|${esc(n.branch||'')}" style="cursor:pointer;color:var(--ink);border-bottom:1px solid var(--faint)">report</a>`:'')+`</div></div></div>`;}).join('')+`</section>`;
  /* defects */
  const SEV=['Severity 1','Severity 2','Severity 3'], SEVD=['wrong or lost data, or a crash, in normal use','wrong behaviour a user can reach','minor, or unlikely in practice'];
  const fixedL=[], openL=[]; N.forEach(n=>{const x=n._x||{};(x.fixed||[]).forEach(i=>fixedL.push(Object.assign({night:label(n)},i)));(x.open||[]).forEach(i=>openL.push(Object.assign({night:label(n)},i)));});
  fixedL.sort((a,b)=>(a.sev||9)-(b.sev||9));
  const row=(x,on)=>`<div class="item"><span class="dot d${x.sev||3}${on?' on':''}" style="${x.sev?'':'--c:var(--ink)'}"></span><span>${esc(x.text)}<small>${esc(x.file?base(x.file)+' · ':'')}${esc(x.night)}</small></span></div>`;
  const listHtml=(id,items,on,limit,title)=>items.length?`<div data-list="${id}"><div style="font-size:13px;font-weight:600;margin-bottom:4px">${title} (${items.length})</div>`+items.map((x,i)=>`<div${i>=limit?' class="extra" style="display:none"':''}>${row(x,on)}</div>`).join('')+(items.length>limit?`<span class="more" data-n="${items.length}">Show all ${items.length}</span>`:'')+`</div>`:'';
  if(proven)h+=`<section><h2>Defects proven with a failing test</h2><div class="two"><div><div class="rleg"><span><span class="dot d1 on"></span>fixed</span><span><span class="dot d1"></span>proven, not yet fixed</span></div><div class="unit">`+
    [0,1,2].map(i=>sev[i]?`<div class="col"><b>${SEV[i]}</b><div class="big">${Array.from({length:sev[i]},(_,k)=>`<span class="dot d${i+1}${k<sevF[i]?' on':''}"></span>`).join('')}</div><span>${sevF[i]} of ${sev[i]} fixed<br>${SEVD[i]}</span></div>`:'').join('')+
    `</div></div><div>${listHtml('fixed',fixedL,true,7,'What was fixed')}</div></div></section>`;
  /* before and after */
  const meas=[]; N.forEach(n=>((n._x||{}).measures||[]).forEach(m=>meas.push(m)));
  if(meas.length)h+=`<section><h2>Before and after</h2>`+meas.map(m=>`<div class="slope"><span>${esc(m.label)}<br><small style="color:var(--muted);font-size:12px">${esc(m.what||'')}</small></span><span class="a">${m.before}${esc(m.unit||'')}</span>`+
    `<span class="t"><i style="left:${Math.min(m.before,m.after)}%;width:${Math.abs(m.after-m.before)}%"></i><u style="left:${m.before}%"></u></span><span class="b">${m.after}${esc(m.unit||'')}</span></div>`).join('')+
    (found.failed_mutation?`<p style="color:var(--muted);font-size:13px;margin-top:14px">Mutation testing changes the code on purpose and checks whether any test notices. The nights found ${found.failed_mutation.toLocaleString()} changes no test noticed, and wrote tests that now catch ${(closed.failed_mutation||0).toLocaleString()} of them.</p>`:'')+`</section>`;
  /* what else */
  const cats=Object.keys(RCAT).filter(k=>found[k]).map(k=>({name:RCAT[k],found:found[k],closed:closed[k]||0})).sort((a,b)=>b.found-a.found);
  if(cats.length){const mx=Math.max(...cats.map(c=>c.found));
    h+=`<section><h2>What else the nights found</h2><div class="rleg"><span><span class="dot on" style="--c:var(--muted)"></span>found</span><span><span class="dot on" style="--c:var(--good)"></span>resolved</span></div>`+
      cats.map(c=>`<div class="rb"><span>${esc(c.name)}</span><span class="t"><i style="width:${100*c.found/mx}%"></i><em style="width:${100*c.closed/mx}%"></em></span><span class="n">${c.found} found${c.closed?', '+c.closed+' resolved':''}</span></div>`).join('')+`</section>`;}
  /* the second opinion */
  if(cold)h+=`<section><h2>The second opinion</h2><p class="lead" style="font-size:18px">Every night ends with a review by a second Claude that had no part in the work. Every change to production code gets one of its own.</p>`+
    `<div class="kpis"><div><b>${cold}</b><span>reviews run</span></div><div><b>${coldOpen}</b><span>objections left open</span></div><div><b>${appr}</b><span>changes approved by a person</span></div><div><b>${rej}</b><span>rejected</span></div></div>`+
    N.filter(n=>((n.cold_reviews||{}).night||{}).line).map(n=>`<div class="quote">${esc(n.cold_reviews.night.line)}<small>The reviewer, on ${esc(label(n))}</small></div>`).join('')+`</section>`;
  /* waiting for a person */
  const first=N.length?N[0].date:'', mine=TASKS.filter(t=>!PERIOD||!(t.from||{}).date||(t.from||{}).date>=first);
  if(openL.length||mine.length)h+=`<section><h2>Found, and waiting for a person</h2><div class="two"><div>${listHtml('open',openL,false,6,'Reported, not changed')}</div><div>`+
    (mine.length?`<div style="font-size:13px;font-weight:600;margin-bottom:4px">Tasks ready to hand back to a night (${mine.length})</div>`+mine.slice(0,8).map(t=>`<div class="item"><span></span><span><span class="rtag">${esc(RTYPE[t.night_type]||t.night_type||'task')}</span>${esc(t.title||'')}<small>${esc(t.id||'')}</small></span></div>`).join('')+(mine.length>8?`<div style="font-size:13px;color:var(--muted);margin-top:8px">and ${mine.length-8} more, under Tasks on the map</div>`:''):'')+`</div></div></section>`;
  const touched=new Set(); N.forEach(n=>((n.target||{}).files||[]).forEach(p=>touched.add(key(p)))); const live=files.filter(f=>!f.retired);
  h+=`<div class="rfoot">In this period, nights worked on ${live.filter(f=>touched.has(key(f.path))).length} of the product's ${live.length} files. Drawn ${esc(fmt(TODAY))}${DATA.version?' by nightshift '+esc(DATA.version):''}.</div></div>`;
  box.innerHTML=h; box.scrollTop=0; bindReports(box);
  box.querySelectorAll('.more').forEach(m=>m.onclick=()=>{const p=m.parentElement, open=m.dataset.open==='1'; p.querySelectorAll('.extra').forEach(e=>e.style.display=open?'none':''); m.dataset.open=open?'0':'1'; m.textContent=open?'Show all '+m.dataset.n:'Show fewer';});}
function setView(v){VIEW=v; document.querySelectorAll('#view button').forEach(b=>b.classList.toggle('on',b.dataset.view===v));
  document.querySelector('main').style.display=v==='results'?'none':''; $('results').classList.toggle('on',v==='results');
  $('lens').style.visibility=v==='results'?'hidden':''; $('q').style.visibility=v==='results'?'hidden':'';
  if(v==='results')drawResults(); else requestAnimationFrame(()=>select(sel));}
function setPeriod(d){PERIOD=d; store.set('period',d); document.querySelectorAll('#period button').forEach(b=>b.classList.toggle('on',+b.dataset.d===d));
  FIRST=PERIOD?Math.max(FIRST_ALL,TODAY-PERIOD):FIRST_ALL; const r=$('asof'); r.min=FIRST; if(asOf<FIRST){setAsOf(FIRST);}else{timeline();} drawResults();}

/* ---------- header ---------- */
function header(){const live=files.filter(f=>!f.retired), ln=lastNight(), ls=subs.filter(s=>!s.quiet);
  $('product').textContent=A.product||'Atlas'; document.title='Atlas: '+(A.product||'');
  $('counts').textContent=`${live.length} files · ${ls.length} subsystems · ${feats.length} features`;
  const never=ls.filter(s=>s.f.every(f=>colourOf(f)==='pink')).length;
  $('headline').innerHTML=(RUNNING?`A night is running on <em>${esc((RUN.target||{}).name||'')}</em>. `:'')+(ln&&ln.night_type!=='atlas'?`Last night worked on <em>${esc(ln.target.name)}</em>${ln.review_status==='pending'?', and its work is <em>waiting for review</em>':''}. `:(ln?'The Atlas is built and no night has run yet. ':''))+
    (never?`<em>${never}</em> of ${ls.length} subsystems have never had a night.`:'Every subsystem has had a night.');}

/* ---------- timeline ---------- */
function timeline(){const box=$('tl'), s=box.querySelector('svg'); s.innerHTML=''; const w=box.clientWidth||600, x=d=>10+(w-20)*(d-FIRST)/Math.max(1,TODAY-FIRST);
  s.setAttribute('viewBox',`0 0 ${w} 34`);
  mk('line',{x1:10,y1:17,x2:w-10,y2:17,stroke:css('--faint'),'stroke-width':1},s);
  mk('line',{x1:10,y1:17,x2:x(asOf),y2:17,stroke:css('--muted'),'stroke-width':1.4},s);
  TALLY.forEach(n=>{const d=day(n.date), on=d<=asOf, isAtlas=n.night_type==='atlas';
    const c=mk('circle',{cx:x(d),cy:17,r:isAtlas?3:4.2,fill:on?(n.review_status==='pending'?css('--pending'):css('--ink')):css('--bg'),stroke:css('--muted'),'stroke-width':1},s);
    mk('title',{},c,`${n.date}: ${n.night_type}${n.target&&n.target.name?' on '+n.target.name:''}`);});
  mk('circle',{cx:x(asOf),cy:17,r:7,fill:'none',stroke:css('--ink'),'stroke-width':1.4},s);
  mk('line',{x1:x(asOf),y1:2,x2:x(asOf),y2:10,stroke:css('--ink'),'stroke-width':1.4},s);
  $('asoflab').innerHTML=(asOf===TODAY?'Today':'As of')+' · '+esc(fmt(asOf))+(asOf===TODAY?'':'<a id="now">Today</a>');
  const now=$('now'); if(now)now.onclick=()=>setAsOf(TODAY);}
function setAsOf(d){asOf=d;$('asof').value=d;ST=statusAt(asOf);nightSel=null;paint();panel();header();waiting();timeline();}
document.querySelectorAll('#view button').forEach(b=>b.onclick=()=>setView(b.dataset.view));
document.querySelectorAll('#period button').forEach(b=>b.onclick=()=>setPeriod(+b.dataset.d));
const rng=$('asof'); rng.min=FIRST; rng.max=TODAY; rng.value=TODAY;
rng.addEventListener('input',()=>setAsOf(+rng.value));
rng.addEventListener('change',()=>{const n=TALLY.find(n=>day(n.date)===asOf&&n.night_type!=='atlas'); if(n){nightSel=n;paint();panel();}});

/* ---------- controls ---------- */
document.querySelectorAll('#lens button').forEach(b=>b.onclick=()=>{document.querySelectorAll('#lens button').forEach(x=>x.classList.remove('on'));b.classList.add('on');lens=b.dataset.lens;store.set('lens',lens);paint();});
$('q').addEventListener('input',e=>{query=e.target.value.trim();paint();});
const root=document.documentElement;
function setTheme(t){root.dataset.theme=t;store.set('theme',t);$('theme').innerHTML=t==='dark'?'&#9728;':'&#9790;';paint();timeline();panel();}
$('theme').onclick=()=>setTheme(root.dataset.theme==='dark'?'light':'dark');
let rz; window.addEventListener('resize',()=>{clearTimeout(rz);rz=setTimeout(()=>{timeline();if(VIEW==='map')select(sel);},120);});
root.dataset.theme=store.get('theme')||((window.matchMedia&&matchMedia('(prefers-color-scheme: light)').matches)?'light':'dark');
document.querySelectorAll('#lens button').forEach(b=>b.classList.toggle('on',b.dataset.lens===lens));
$('theme').innerHTML=root.dataset.theme==='dark'?'&#9728;':'&#9790;';
svg.setAttribute('viewBox',VB.join(' ')); svg.setAttribute('preserveAspectRatio','xMidYMid meet');
setTimeout(liveButtons,0); $('ver').textContent=DATA.version?'nightshift '+DATA.version:'drawn by an older nightshift'; header(); live(); waiting(); paint(); paintLinks(); panel(); timeline(); requestAnimationFrame(()=>select({kind:'all'}));
setPeriod(PERIOD); if(VIEW==='results')setView('results');
if(RUNNING){setInterval(()=>{live();liveButtons();},30000);setTimeout(()=>location.reload(),60000);}
})();
</script>
</body>
</html>
"""


NOT_BUILT = "__not_built"


def skill_version():
    try:
        return (Path(__file__).resolve().parent.parent / "VERSION").read_text(encoding="utf-8-sig").strip()
    except OSError:
        return ""


def read_reports(tally, root, keep=6, cap=400_000):
    """The text of the reports the page lets the developer read: every night waiting for review, and the latest few."""
    wanted = [n for n in tally if n.get("report") and n.get("review_status") == "pending"]
    wanted += [n for n in tally[-keep:] if n.get("report") and n not in wanted]
    out = {}
    for n in wanted:
        p = Path(root) / str(n["report"]).replace("\\", "/")
        try:
            if p.is_file() and p.stat().st_size <= cap:
                out[n["report"]] = p.read_text(encoding="utf-8-sig", errors="replace")
        except OSError:
            pass
    return out


def page_data(atlas, tally, today, running=None, reports=None, tasks=None, queued=None, settings=None, results=None, view=None):
    """The data the page draws: the Atlas plus what the page needs and atlas.json does not keep."""
    a = copy.deepcopy(atlas)
    by_path = {norm(f["path"]): f for f in a.get("files", [])}
    for s in a.get("subsystems", []):
        s["quiet"] = is_quiet(s, by_path)
    not_built = [f for f in a.get("files", []) if f.get("built") is False]
    if not_built:
        for f in not_built:
            f["subsystem"] = NOT_BUILT
        for s in a.get("subsystems", []):
            s["files"] = [p for p in s.get("files", []) if (by_path.get(norm(p)) or {}).get("built") is not False]
        amap = a.get("map") or {}
        pos = amap.get("not_built_pos") or [amap.get("width", W) - 70, amap.get("height", 724) - 90]
        a.setdefault("subsystems", []).append({
            "id": NOT_BUILT, "name": "Not built", "quiet": True, "layer": 2, "pos": pos,
            "summary": "Source files that no project builds. Never product code, never a target.",
            "files": [f["path"] for f in not_built]})
    known = {s["id"] for s in a.get("subsystems", [])}
    loose = [f["path"] for f in a.get("files", []) if f.get("subsystem") not in known]
    if loose:
        print(f"render_atlas: {len(loose)} file(s) belong to no subsystem and are not drawn: {', '.join(loose[:5])}"
              + (" ..." if len(loose) > 5 else ""))
    data = {"atlas": a, "tally": tally, "today": today.isoformat(), "version": skill_version()}
    if running:
        data["running"] = running
    if reports:
        data["reports"] = reports
    if tasks:
        data["tasks"] = tasks
    if queued:
        data["queued"] = queued
    if settings:
        data["hours"] = settings.get("default_hours")
    if results:
        data["results"] = results
    if view:
        data["view"] = view
    return data


def load(path, default=None):
    p = Path(path)
    if not p.exists():
        return default
    with p.open(encoding="utf-8-sig") as f:
        return json.load(f)


def render(atlas_path, tally_path, out_path, graph_path=None, today=None, running=None, quiet=False, root=None,
           tasks_path=None, queue_path=None, view=None):
    """Draw the Atlas page. With a graph, survey first and save the survey into atlas.json.
    root is the repository root the tally's report paths are relative to (default: two folders above the tally)."""
    say = (lambda *a: None) if quiet else print
    atlas = load(atlas_path)
    if atlas is None:
        raise FileNotFoundError(f"{atlas_path} not found")
    tally = load(tally_path, [])
    today = today or dt.date.today()
    graph = None
    if graph_path:
        graph = load(graph_path)
        if graph is None:
            say(f"render_atlas: {graph_path} not found; drawing without re-measuring connections")
    before = json.dumps(atlas, sort_keys=True)
    if graph is not None or any(not s.get("pos") for s in atlas.get("subsystems", [])):
        survey(atlas, graph)
    if json.dumps(atlas, sort_keys=True) != before:
        with Path(atlas_path).open("w", encoding="utf-8", newline="\n") as f:
            json.dump(atlas, f, indent=2, ensure_ascii=False)
            f.write("\n")
        say(f"render_atlas: survey saved into {atlas_path}")
    reports = read_reports(tally, root or Path(tally_path).resolve().parent.parent)
    ns = Path(tally_path).resolve().parent
    tasks = load(tasks_path or ns / "tasks.json", []) or []
    queue = load(queue_path or ns / "queue.json", []) or []
    queued = [t.get("id") for t in queue if isinstance(t, dict) and t.get("id")]
    known = {t.get("id") for t in tasks if isinstance(t, dict)}
    tasks = [t for t in tasks if isinstance(t, dict)] + [t for t in queue if isinstance(t, dict) and t.get("id") not in known]
    settings = load(Path(queue_path).parent / "settings.json" if queue_path else ns / "settings.json", {}) or {}
    try:
        import render_results
        results = render_results.night_extras(tally, root or Path(tally_path).resolve().parent.parent)
    except Exception as e:  # the map must still draw if the reports cannot be read
        say(f"render_atlas: results detail left out ({e})")
        results = None
    blob = json.dumps(page_data(atlas, tally, today, running, reports, tasks, queued, settings, results, view), ensure_ascii=False).replace("</", "<\\/")
    out = Path(out_path)
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(PAGE.replace("__DATA__", blob), encoding="utf-8")
    say(f"render_atlas: wrote {out_path} ({len(atlas.get('files', []))} files, {len(atlas.get('subsystems', []))} subsystems)")


def main():
    ap = argparse.ArgumentParser(description="Render the nightshift Atlas.")
    ap.add_argument("--atlas", required=True)
    ap.add_argument("--tally", required=True)
    ap.add_argument("--out", required=True)
    ap.add_argument("--graph", help="Graphify's graph.json; surveys the map and saves it into atlas.json")
    ap.add_argument("--running", help="running.json of a night in progress; the page then shows it live")
    ap.add_argument("--today")
    a = ap.parse_args()
    try:
        render(a.atlas, a.tally, a.out, a.graph, dt.date.fromisoformat(a.today) if a.today else None,
               load(a.running) if a.running else None)
    except FileNotFoundError as e:
        sys.exit(f"render_atlas: {e}")


if __name__ == "__main__":
    main()
