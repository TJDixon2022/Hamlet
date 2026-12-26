"""
second_method.py - what was sent, worked out without any reader Hamlet has (work instruction 610, task 5).

An EXAM key is never made from DeepCW, the learned reader or the sequence reader. Where no text was published it is made here, by
tools/reference-decoder/reference_decoder.py: its tone, its envelope, its likelihoods, its elements and its segmental search, which shares nothing with
Hamlet's readers. Nothing in src/ calls this.

    python second_method.py measure <folder> [--workers 6]   how often a letter it calls settled is right, on recordings whose text is exact
    python second_method.py key <minute.wav> [...]           write <minute>.key.txt beside each

HOW A LETTER IS SETTLED. The recording is read nine ways: through filters of 40, 60 and 90 Hz, at the speed the audio likes best and one step either side.
A letter's votes are how many of the nine have the same letter at the same time. It is settled at SETTLED votes or more. SETTLED is None unless a line was
found that is right at least 98 times in 100 on the made hands and on W1AW both; then nothing is settled and every letter is doubtful.

A key file marks a doubtful letter {R}. <minute>.doubtful.txt lists them by number and time, for anybody who wants to listen: write "<number> <letter>",
or "<number> -" where nothing was sent, in <minute>.heard.txt. It never says what Hamlet read, because nothing here knows.
"""
import argparse
import concurrent.futures
import math
import os
import re
import sys

import numpy as np

sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'reference-decoder'))
import reference_decoder as ref  # noqa: E402

WANTED = 0.98
BANDS = (60.0, 40.0, 90.0)
SPEEDS = np.arange(10, 34, 2.0)

# How many of the nine must agree. None: no line reached 98 in 100, so nothing is settled. Measured 2026-12-26 on the wild bank's 48 made hands and W1AW's 43
# stretches of 7 October: with all nine agreeing, 1174 of 1863 letters right on the hands, 63.0%, and 2091 of 2146 on W1AW, 97.4%. A hand whose gaps inside
# a letter are long is misread the same way nine times, so agreement does not find its errors.
SETTLED = None

PROSIGNS = {'=': '<BT>', '+': '<AR>', '%': '<SK>'}
CALLSIGN = re.compile(r'^(?:[A-Z]{1,2}|[0-9][A-Z]|[A-Z][0-9])[0-9][A-Z]{1,4}$')


def search(e, hop_ms, wpm, on_ll, off_ll):
    """ref.decode_at's search, whole spans at a time instead of one by one: the same score and the same path, with when each letter ended.

    Returns (score, [(letter, start hop, end hop, space before)]).
    """
    unit = (1200.0 / wpm) / hop_ms
    n = len(e)
    con = np.concatenate([[0.0], np.cumsum(on_ll)])
    cof = np.concatenate([[0.0], np.cumsum(off_ll)])
    # best[j] where the path to j ended key-down, and where it ended key-up: each path has one of the two, as in the original.
    ended_on = np.full(n + 1, -np.inf)
    ended_off = np.full(n + 1, -np.inf)
    ended_on[0] = ended_off[0] = 0.0
    from_j = np.zeros(n + 1, dtype=np.int64)
    kind_of = np.full(n + 1, -1, dtype=np.int64)
    total = np.full(n + 1, -np.inf)
    total[0] = 0.0
    kinds = []

    for units, is_on, _token in ref.KINDS:
        want = units * unit
        low = max(1, int(want * 0.45))
        high = max(low + 1, int(want * 2.2))
        d = np.arange(low, high + 1)
        z = np.log(d / want) / 0.35
        # Ordered by where the span starts, earliest first, to match a slice.
        kinds.append((is_on, low, high, (-0.5 * z * z)[::-1]))

    for i in range(1, n + 1):
        best, at, which = -np.inf, 0, -1

        for k, (is_on, low, high, cost) in enumerate(kinds):
            if low > i:
                continue

            first = max(0, i - high)
            stop = i - low + 1
            sums, before = (con, ended_off) if is_on else (cof, ended_on)
            score = before[first:stop] - sums[first:stop] + cost[len(cost) - (stop - first):]
            # The original takes the shortest span of equals, which is the last here.
            m = len(score) - 1 - int(np.argmax(score[::-1]))
            value = score[m] + sums[i]

            if value > best:
                best, at, which = value, first + m, k

        if which >= 0 and best > -np.inf:
            total[i], from_j[i], kind_of[i] = best, at, which

            if ref.KINDS[which][1]:
                ended_on[i] = best
            else:
                ended_off[i] = best

    path = []
    i = n

    while i > 0 and kind_of[i] >= 0:
        path.append((int(kind_of[i]), int(from_j[i]), i))
        i = int(from_j[i])

    path.reverse()
    letters, code, start, end, space = [], '', 0, 0, False

    def close():
        nonlocal code, space

        if code:
            letters.append((ref.MORSE.get(code, '#'), start, end, space))
            code, space = '', False

    for k, a, b in path:
        _units, is_on, token = ref.KINDS[k]

        if is_on:
            start = a if not code else start
            code, end = code + token, b
        elif token:
            close()
            space = space or token == ' '

    close()

    return total[n], letters


def read(path):
    """Every letter, with when, how many of the nine readings have it, and whether a space stands before it."""
    tone = ref.find_tone(path)
    ways = []
    picked = None

    for band in BANDS:
        e, hop = ref.envelope(path, tone, bw_hz=band)
        on_ll, off_ll, _ = ref.loglik_streams(e, hop)

        if picked is None:
            found = {wpm: search(e, hop, wpm, on_ll, off_ll) for wpm in SPEEDS}
            picked = max(found, key=lambda w: found[w][0])

            if (found[picked][0] - off_ll.sum()) / len(e) < ref.GATE:
                return []

            ways += [found[w][1] if w in found else search(e, hop, w, on_ll, off_ll)[1] for w in (picked, picked - 2, picked + 2)]
        else:
            ways += [search(e, hop, w, on_ll, off_ll)[1] for w in (picked, picked - 2, picked + 2)]

    # The same letter at the same time: their middles within half a dah.
    near = 1.5 * (1200.0 / picked) / 5.0
    letters = []

    for letter, a, b, space in ways[0]:
        votes = sum(any(other == letter and abs((c + d) - (a + b)) / 2 <= near for other, c, d, _ in way) for way in ways)
        letters.append((letter, a * 0.005, b * 0.005, votes, space))

    return letters


def aligned(printed, sent):
    """Whether each printed letter is the sent one opposite it, by the fewest edits, free at both ends of what was printed."""
    m, n = len(sent), len(printed)
    cost = np.zeros((m + 1, n + 1), dtype=int)
    cost[:, 0] = np.arange(m + 1)

    for i in range(1, m + 1):
        for j in range(1, n + 1):
            cost[i, j] = min(cost[i - 1, j - 1] + (sent[i - 1] != printed[j - 1]), cost[i - 1, j] + 1, cost[i, j - 1] + 1)

    right = [None] * n
    i, j = m, int(np.argmin(cost[m]))

    while i > 0 and j > 0:
        if cost[i, j] == cost[i - 1, j - 1] + (sent[i - 1] != printed[j - 1]):
            right[j - 1] = sent[i - 1] == printed[j - 1]
            i, j = i - 1, j - 1
        elif cost[i, j] == cost[i - 1, j] + 1:
            i -= 1
        else:
            right[j - 1] = False
            j -= 1

    return right


def text_of(key_path):
    """A key file's text, one character a letter: a prosign as the decoder writes it."""
    with open(key_path, encoding='utf-8') as f:
        text = next(line[4:].strip() for line in f if line.startswith('text'))

    for mark, name in PROSIGNS.items():
        text = text.replace(name, mark)

    # Wait, which the decoder has no name for: a letter it cannot get right.
    return re.sub(r'<[A-Z]+>', '~', text).replace(' ', '')


def judge(wav):
    letters = read(wav)
    sent = text_of(wav[:-4] + '.key.txt')
    right = aligned([l[0] for l in letters], sent)

    # A letter outside the key's ends, printed where nothing of the key is, is wrong: the key is all that was sent.
    return os.path.basename(wav), len(sent), [(l[3], bool(r)) for l, r in zip(letters, right)]


def measure(folder, workers):
    wavs = sorted(os.path.join(folder, f) for f in os.listdir(folder) if f.endswith('.wav') and os.path.exists(os.path.join(folder, f[:-4] + '.key.txt')))
    groups = {}

    with concurrent.futures.ProcessPoolExecutor(workers) as pool:
        for name, sent, votes in pool.map(judge, wavs):
            who = name.split('-')[1] if name.startswith('wild-') else 'fists' if name.startswith('fist-') else 'w1aw'
            total, seen = groups.setdefault(who, [0, []])
            groups[who] = [total + sent, seen + votes]

    print('| what | letters sent | ' + ' | '.join(f'{v} of 9' for v in range(9, 4, -1)) + ' |')
    print('|---|---|' + '---|' * 5)

    def line(name, sent, seen):
        cells = []

        for v in range(9, 4, -1):
            these = [r for votes, r in seen if votes >= v]
            cells.append(f'{sum(these)} of {len(these)} right, {100 * sum(these) / max(1, len(these)):.1f}%')

        print(f'| {name} | {sent} | ' + ' | '.join(cells) + ' |')

    for who in sorted(groups):
        line(who, *groups[who])

    hands = [g for who, g in groups.items() if who not in ('w1aw',)]
    line('**every made hand**', sum(g[0] for g in hands), [x for g in hands for x in g[1]])


def write_key(wav):
    letters = read(wav)
    text, doubtful, number = '', [], 0

    # Nothing found is not nobody sending: such a recording has no key.
    if not letters:
        print('nothing found, no key written')
        return

    for letter, start, _end, votes, space in letters:
        name = PROSIGNS.get(letter, letter)

        if SETTLED is None or votes < SETTLED or letter == '#':
            number += 1
            doubtful.append(f'{number:4d}  at {start:5.1f} s')
            name = '{?}' if letter == '#' else '{' + name + '}'

        text += (' ' if space and text else '') + name

    # A sender has a name only where every letter of a callsign is settled.
    calls = [w for w in text.split() if CALLSIGN.match(w)]
    base = wav[:-4]

    # Written once: a key that is sealed is not changed.
    with open(base + '.key.txt', 'x', encoding='utf-8') as f:
        f.write(f'sender   {calls[-1] if calls else "unknown"}\nkind     unknown\nkey      the second method\ntext     {text}\n')

    with open(base + '.doubtful.txt', 'w', encoding='utf-8') as f:
        f.write('# Doubtful letters. Write "<number> <letter>", or "<number> -", in the .heard.txt of the same name.\n' + '\n'.join(doubtful) + '\n')

    print(f'{len(letters)} letters, {number} doubtful, sender {"settled" if calls else "unknown"}')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('what', choices=['measure', 'key'])
    parser.add_argument('paths', nargs='+')
    parser.add_argument('--workers', type=int, default=6)
    asked = parser.parse_args()

    if asked.what == 'measure':
        measure(asked.paths[0], asked.workers)
    else:
        for each in asked.paths:
            write_key(each)
