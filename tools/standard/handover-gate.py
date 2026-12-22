#!/usr/bin/env python3
"""handover-gate.py - nothing reaches Tim to run unless it carries a pass (STD-DEC-027, standard 8.4).

Copied into every project as tools/standard/handover-gate.py. Two uses:

  python3 tools/standard/handover-gate.py verify <file> [...]
      Prints HANDOVER: OK or HANDOVER: REFUSED for each file. Exit 1 if any is refused.

  As a Claude Code PreToolUse hook (.claude/settings.json, matcher mcp__hearthbot__post_message|
  mcp__hearthbot__post_widget):  python3 tools/standard/handover-gate.py hook
      Reads the tool call on stdin. Any attached file that Tim could run is checked; a refused one blocks
      the call (exit 2) and the reason goes back to the session.

What it refuses:
  - a loose script (.bat .cmd .ps1 .vbs .exe .msi .sh): Tim is handed only zips (STD-DEC-006);
  - a zip holding a script, without <zip>.pass beside it, or whose bytes changed after the pass was
    written. The pass is written only by tools/standard/check-delivery.ps1 -Stamp, after the full check.
A zip with no script in it (a site preview, documents) passes without a stamp.

It needs only Python 3 and its standard library, so it runs in a web container that has no PowerShell.
It checks the stamp, not the contents: a pass written by hand would get through it. See STD-DEC-027.
"""
import hashlib
import json
import os
import re
import sys
import zipfile

RUNNABLE = ('.bat', '.cmd', '.ps1', '.vbs', '.exe', '.msi', '.sh', '.com', '.scr')


def sha256(path):
    h = hashlib.sha256()
    with open(path, 'rb') as f:
        for chunk in iter(lambda: f.read(1 << 20), b''):
            h.update(chunk)
    return h.hexdigest()


def check(path):
    """Returns None when the file may be handed to Tim, else the reason it may not."""
    name = os.path.basename(path)
    low = name.lower()
    if low.endswith(RUNNABLE):
        return name + ' is a loose script; Tim is handed only a checked zip (STD-DEC-006)'
    if not low.endswith('.zip'):
        return None
    if not os.path.isfile(path):
        return name + ' does not exist'
    try:
        with zipfile.ZipFile(path) as z:
            runnable = [n for n in z.namelist() if n.lower().endswith(RUNNABLE)]
    except zipfile.BadZipFile:
        return name + ' is not a readable zip'
    if not runnable:
        return None
    passfile = path + '.pass'
    if not os.path.isfile(passfile):
        return (name + ' holds ' + ', '.join(runnable[:3]) + ' and has no ' + name + '.pass; run '
                'tools/standard/check-delivery.ps1 -Stamp on it (STD-DEC-017, STD-DEC-027)')
    text = open(passfile, encoding='utf-8', errors='replace').read()
    m = re.search(r'(?m)^SHA256:\s*([0-9a-f]{64})\s*$', text)
    if not m or not re.search(r'(?m)^DELIVERY: OK ', text):
        return name + '.pass is not a pass written by check-delivery.ps1 -Stamp'
    if m.group(1) != sha256(path):
        return name + ' changed after its pass was written; check and stamp it again'
    return None


def attachments(tool_input):
    """File paths a hearthbot call would put in front of Tim."""
    out = []
    for a in tool_input.get('attached_outputs') or []:
        if isinstance(a, dict) and a.get('kind', 'file') == 'file' and a.get('ref'):
            out.append(a['ref'])
    return out


def main(argv):
    if len(argv) >= 2 and argv[1] == 'verify':
        bad = False
        for p in argv[2:]:
            why = check(p)
            if why:
                bad = True
                print('HANDOVER: REFUSED ' + os.path.basename(p) + ' - ' + why)
            else:
                print('HANDOVER: OK ' + os.path.basename(p))
        return 1 if bad else 0
    if len(argv) >= 2 and argv[1] == 'hook':
        try:
            event = json.load(sys.stdin)
        except ValueError:
            return 0
        reasons = [r for r in (check(p) for p in attachments(event.get('tool_input') or {})) if r]
        if reasons:
            sys.stderr.write('Blocked by the handover gate (STD-DEC-027): ' + '; '.join(reasons) + '\n')
            return 2
        return 0
    sys.stderr.write(__doc__)
    return 1


if __name__ == '__main__':
    sys.exit(main(sys.argv))
