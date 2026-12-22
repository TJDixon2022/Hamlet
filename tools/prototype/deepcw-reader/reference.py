"""The reference for Hamlet's DeepCW reader (work instruction 604). Run from the repository root:

    python3 -I tools/prototype/deepcw-reader/reference.py

decode_morse.py is DeepCW's own example, unchanged (MIT, DEEPCW_LICENSE.txt). This file adds Hamlet's two rules, the quiet
rule and the prosign join, and writes the vectors in tests/fixtures/deepcw. Needs numpy, scipy and onnxruntime.
"""
import csv, importlib.util, json, sys, wave
from pathlib import Path
import numpy as np, onnxruntime as ort
from scipy.signal import resample_poly

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]
CAP = ROOT / "tests/fixtures/cw/captured"
OUT = ROOT / "tests/fixtures/deepcw"
MODELS = ROOT / "src/Hamlet.RadioEngine/Cw/Model"

spec = importlib.util.spec_from_file_location("dcw", HERE / "decode_morse.py")
dcw = importlib.util.module_from_spec(spec); sys.modules["dcw"] = dcw; spec.loader.exec_module(dcw)
MD = json.load(open(HERE / "deepcw.onnx.json"))
DEEP = ort.InferenceSession(str(MODELS / "deepcw.onnx"))
NET = ort.InferenceSession(str(MODELS / "cwnet.onnx"))
ALPHABET = [None, " ", "<SK>", "<AS>", "<KN>", "<AR>", ",", ".", "/", *"0123456789", "<BT>", "?", *"ABCDEFGHIJKLMNOPQRSTUVWXYZ"]
PROSIGNS = {"<BT>": "BT", "<SK>": "SK", "<AR>": "AR", "<AS>": "AS", "<KN>": "KN"}
GROUP, GROUP_GAP, SURE, JOIN = 3, 2.0, 0.97, 0.5
SPEEDS, NEAR = ((9, 10), (5, 4)), 0.2  # the check readings, as times the speed; how near a letter must be, in seconds


def load(path):
    w = wave.open(str(path))
    return w.getframerate(), np.frombuffer(w.readframes(w.getnframes()), "<i2").astype(np.float32) / 32768


def deepcw(x):
    """Letters and spaces as (text, seconds, probability), streaming one step a second as decode_morse.py does."""
    dec = dcw.Decoder.__new__(dcw.Decoder)
    dec.metadata, dec.session, dec.stitcher, dec.transcript = MD, DEEP, dcw.PosteriorStitcher(MD), ""
    st, out, calls, box = dec.stitcher, [], [], {}
    lane, take, read = dcw.to_lane_text, st.take, st._read_scores

    def reading(a, b):
        box["at"], box["scores"] = a, read(a, b)
        return box["scores"]

    def taking(final=False):
        calls.clear()
        got = take(final)
        if got[0] is not None:
            spans = calls[0]
            if got[0].prepend_space and out:
                out.append((" ", spans[0].start_frame * 0.03, 1.0))
            for s in spans:
                rows = box["scores"][s.start_frame - box["at"]:s.end_frame + 1 - box["at"]]
                p = np.exp(dcw.log_softmax(rows)[:, st.chars.index(s.char)]).max()
                out.append((s.char, s.start_frame * 0.03, float(p)))
        return got

    st._read_scores, st.take = reading, taking
    dcw.to_lane_text = lambda s, p: (calls.append(list(s)), lane(s, p))[1]
    try:
        end = 2 * 3200
        while end < len(x):
            dec.step(x, end); end += 3200
        dec.finalize(x)
    finally:
        dcw.to_lane_text = lane
    return out


def cwnet(x):
    """The learned reader of CWNET_SPEC.md: (text, seconds)."""
    w, out, prev, done, n = 0.5 - 0.5 * np.cos(2 * np.pi * np.arange(256) / 256), [], 0, 0, len(x)
    for end in [*range(16000, n, 8000), n]:
        s = max(0, end - 96000); s += -s % 160
        fr = np.lib.stride_tricks.sliding_window_view(x[s:end], 256)[::80] * w
        L = 10 * np.log10(np.abs(np.fft.rfft(fr, axis=1)[:, 8:34] / 128) ** 2 + 1e-10)
        L -= np.median(L, 1, keepdims=True); L -= np.percentile(L, 10, axis=0, keepdims=True)
        L /= np.percentile(L, 97) - np.percentile(L, 10) + 3
        for j, i in enumerate(NET.run(None, {"feat": L.astype(np.float32)[None]})[0][0].argmax(1)):
            f = s // 160 + j
            if f < done: continue
            if end < n and f * 160 + 160 > end - 16000: break
            done = f + 1
            if i != prev and i: out.append((ALPHABET[i], f * 0.02))
            prev = i
    return out


def quiet(letters):
    """The quiet rule: letters no more than GROUP_GAP s apart, start to start, are a group (spaces do not count). A group of
    fewer than GROUP letters prints only where the mean of its probabilities is at least SURE."""
    named, keep, i = [k for k, l in enumerate(letters) if l[0] != " "], set(), 0
    while i < len(named):
        j = i
        while j + 1 < len(named) and letters[named[j + 1]][1] - letters[named[j]][1] <= GROUP_GAP: j += 1
        g = named[i:j + 1]
        if len(g) >= GROUP or np.mean([letters[k][2] for k in g]) >= SURE: keep.update(g)
        i = j + 1
    return [l for k, l in enumerate(letters) if l[0] == " " or k in keep]


def join(letters, net):
    """The prosign join: where the learned reader names a prosign at t and two neighbouring letters, no space between, spell it
    with the second starting within JOIN s of t, the two are that prosign."""
    letters = list(letters)
    for text, t in net:
        for i in range(len(letters) - 1):
            if text in PROSIGNS and letters[i][0] + letters[i + 1][0] == PROSIGNS[text] and abs(letters[i + 1][1] - t) <= JOIN:
                letters[i:i + 2] = [(text, letters[i][1], min(letters[i][2], letters[i + 1][2]))]
                break
    return letters


def check_readings(x48):
    """The same sound read at other speeds: played n/d times as fast, its times put back on the sound's own clock."""
    return [[(c, t * n / d, p) for c, t, p in deepcw(resample_poly(x48, d, 15 * n).astype(np.float32))] for n, d in SPEEDS]


def backed(letter, readings):
    """Whether every check reading has the same letter within NEAR s of this one."""
    return all(any(o[0] == letter[0] and abs(o[1] - letter[1]) <= NEAR for o in r) for r in readings)


def text(letters): return " ".join("".join(l[0] for l in letters).split())


def write_checks():
    """deepcw-checks.csv: every letter DeepCW reads, before the two rules, and whether the check readings back it."""
    names = sorted(p.stem for p in CAP.glob("cw-2026-10-*.wav")) + ["w1aw-2026-10-07/piece-02"]
    with open(OUT / "deepcw-checks.csv", "w", newline="") as f:
        out = csv.writer(f, lineterminator="\n"); out.writerow(["recording", "seconds", "letter", "backed"])
        for n in names:
            _, a = load(CAP / f"{n}.wav")
            r = check_readings(a)
            for l in deepcw(resample_poly(a, 1, 15).astype(np.float32)):
                if l[0] != " ": out.writerow([n, f"{l[1]:.2f}", l[0], int(backed(l, r))])


if __name__ == "__main__" and sys.argv[1:] == ["checks"]:
    write_checks()
elif __name__ == "__main__":
    OUT.mkdir(exist_ok=True)
    _, a = load(CAP / "cw-2026-10-08-121414.wav")
    v = np.clip(np.round(resample_poly(a, 1, 15) * 32768), -32768, 32767).astype("<i2")
    with wave.open(str(OUT / "deepcw-vector.wav"), "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(3200); w.writeframes(v.tobytes())
    x = v.astype(np.float32) / 32768
    s = dcw.audio_to_spectrogram(x[:12 * 3200], MD)
    np.savetxt(OUT / "deepcw-vector-spectrogram.csv", s[0, 0], fmt="%.6g", delimiter=",")
    np.savetxt(OUT / "deepcw-vector-ids.txt", DEEP.run(None, {"spectrogram": s})[0][0].argmax(1), fmt="%d")
    raw = deepcw(x)
    with open(OUT / "deepcw-vector-letters.csv", "w", newline="\n") as f:
        f.write("text,seconds,probability\n" + "".join(f'"{c}",{t:.2f},{p:.4f}\n' for c, t, p in raw))
    (OUT / "deepcw-vector-text.txt").write_text(text(raw) + "\n", newline="\n")
    names = sorted(p.stem for p in CAP.glob("cw-2026-10-*.wav")) + [f"w1aw-2026-10-07/piece-0{i}" for i in (1, 2, 3, 4)]
    with open(OUT / "deepcw-expected.csv", "w", newline="") as f:
        out = csv.writer(f, lineterminator="\n"); out.writerow(["recording", "deepcw_raw", "hamlet_prints"])
        for n in names:
            rate, a = load(CAP / f"{n}.wav")
            assert rate == 48000
            raw = deepcw(resample_poly(a, 1, 15).astype(np.float32))
            out.writerow([n, text(raw), text(join(quiet(raw), cwnet(resample_poly(a, 1, 6).astype(np.float32))))])
            print(n)
