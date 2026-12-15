"""Slice the supplied hero sprite sheet into the engine's 128x128 frame format.

The sheet is hand-laid-out, NOT a strict 8x8 grid: row 1 holds 6 idle poses,
the other rows hold 8, and the special-move row has a single 305 px wide
energy-burst cluster.  A naive equal-grid crop drifts and cuts characters in
half (the bundled zip pack does exactly that for idle frames 3/6/7), so this
tool segments each animation row by transparent gutters instead.

Pipeline per frame
    1. crop the segment (explicit window for the energy burst),
    2. drop the baked-in ground shadow on the idle row (the game draws its own),
    3. one shared uniform scale for every frame, so motion is preserved,
    4. feet centroid on x=64, feet baseline on y=120 (engine pivot).

Output: art/frames/kestrel_<anim>_NN.png + art/sheet/hero-frames.json
"""

import json
import os
import sys
from PIL import Image
import numpy as np

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "art", "source", "Pixel-Art Spider Hero Sprite Sheet.png")
OUT_DIR = os.path.join(ROOT, "art", "frames")
PREVIEW = os.path.join(ROOT, "art", "sheet", "hero-frames-preview.png")
MANIFEST = os.path.join(ROOT, "art", "sheet", "hero-frames.json")

FRAME = 128
PIVOT_X, PIVOT_Y = 64.0, 120.0
SCALE = 0.74
IDLE_GROUND = 161          # row 1: last row of boots, shadow starts below

# rows are (y0, y1) content bands found from the sheet's transparent gutters
ROWS = [(7, 173), (186, 331), (336, 488), (500, 627),
        (652, 787), (804, 939), (950, 1078), (1092, 1244)]

# anim -> (row, indices within that row's segments | explicit x windows, fps, loop)
ANIMS = [
    ("idle",    (0, [0, 1, 2, 3, 4, 5]),          0.14,  True),
    ("run",     (1, [0, 1, 2, 3, 4, 5, 6, 7]),    0.065, True),
    ("jump",    (2, [0, 1, 2, 3, 4, 5, 6, 7]),    0.08,  False),
    ("land",    (3, [0, 1, 2]),                   0.07,  False),
    ("dash",    (3, [3, 4, 5]),                   0.06,  False),
    ("hurt",    (3, [6, 7]),                      0.16,  False),
    ("punch1",  (4, [0, 1, 2]),                   0.055, False),
    ("punch2",  (4, [0, 3, 4]),                   0.055, False),
    ("punch3",  (4, [7, 5, 6]),                   0.075, False),
    ("kick",    (5, [0, 1, 2, 3, 4]),             0.055, False),
    ("special", (5, ["fx", 780, 925, 930, 1105, 1060, 1254]), 0.085, False),
    ("down",    (6, [0, 1, 2, 3]),                0.11,  False),
    ("getup",   (6, [4, 5, 6, 7]),                0.09,  False),
    ("victory", (7, [0, 1, 2, 3, 4, 5, 6, 7]),    0.12,  True),
]


def segments(band):
    y0, y1 = band
    proj = (band_alpha[y0:y1 + 1] > 0).sum(axis=0)
    out, start = [], None
    for x, v in enumerate(proj):
        if v and start is None:
            start = x
        elif not v and start is not None:
            out.append((start, x - 1))
            start = None
    if start is not None:
        out.append((start, len(proj) - 1))
    return [s for s in out if s[1] - s[0] > 3]


def crop_frame(row, item):
    """Return (cropped RGBA image, ground y in crop, footer-excluded flag)."""
    y0, y1 = ROWS[row]
    if item == "fx":
        return None
    if isinstance(item, int):
        sx0, sx1 = row_segments[row][item]
        crop_box = (sx0, y0, sx1 + 1, y1 + 1)
    else:                       # explicit window
        crop_box = (item[0], y0, item[1], y1 + 1)

    crop = sheet.crop(crop_box)
    ground = crop.height - 1
    if row == 0:                # trim baked shadow under the idle figure
        ground = min(ground, IDLE_GROUND - y0)

    alpha = np.array(crop)[:, :, 3] > 10
    if row == 0:
        alpha[ground + 1:, :] = False
    ys, xs = np.where(alpha)
    if len(ys) == 0:
        return None
    bx0, bx1, by0, by1 = xs.min(), xs.max() + 1, ys.min(), ys.max() + 1
    body = crop.crop((bx0, by0, bx1, by1))
    # horizontal anchor: median of the torso band (stable across poses, unlike
    # an outstretched limb or a planted foot)
    torso = alpha[by0:by1, bx0:bx1]
    h = by1 - by0
    t0 = int(h * 0.28)
    t1 = max(int(h * 0.62), t0 + 1)
    tys, txs = np.where(torso[t0:t1, :])
    if len(txs):
        torso_cx = float(np.median(txs))
    else:
        torso_cx = (bx1 - bx0) / 2.0
    return body, torso_cx, h


def build(anim, spec, frame_time, loop):
    row, items = spec
    if items == "fx" or (isinstance(items, list) and items and items[0] == "fx"):
        windows = items[1:]
        frames, manifest = [], []
        for i in range(0, len(windows), 2):
            body, cx, h = crop_frame(row, (windows[i], windows[i + 1]))
            frames.append((body, cx))
            manifest.append({"window": windows[i:i + 2]})
        return frames, manifest
    frames, manifest = [], []
    for i in items:
        body, cx, h = crop_frame(row, i)
        frames.append((body, cx))
        manifest.append({"segment": i})
    return frames, manifest


def place(body, foot_cx):
    out = Image.new("RGBA", (FRAME, FRAME), (0, 0, 0, 0))
    w, h = body.size
    sw, sh = max(1, int(round(w * SCALE))), max(1, int(round(h * SCALE)))
    scaled = body.resize((sw, sh), Image.NEAREST)
    x = int(round(PIVOT_X - foot_cx * SCALE))
    y = int(round(PIVOT_Y - sh))
    out.alpha_composite(scaled, (x, y))
    return out


def main():
    global sheet, band_alpha, row_segments
    sheet = Image.open(SRC).convert("RGBA")
    band_alpha = (np.array(sheet)[:, :, 3] > 10)
    row_segments = [segments(b) for b in ROWS]

    os.makedirs(OUT_DIR, exist_ok=True)
    for f in os.listdir(OUT_DIR):
        if f.lower().endswith(".png"):
            os.remove(os.path.join(OUT_DIR, f))

    manifest = {
        "source": os.path.relpath(SRC, ROOT).replace("\\", "/"),
        "frame": [FRAME, FRAME],
        "pivot": [PIVOT_X, PIVOT_Y],
        "scale": SCALE,
        "animations": {},
    }
    preview_rows = []
    for anim, spec, ft, loop in ANIMS:
        row, items = spec
        windows = items if (isinstance(items, list) and items and items[0] == "fx") else None
        xitems = windows[1:] if windows else items
        count = len(xitems) // 2 if windows else len(xitems)
        placed = []
        for i in range(count):
            if windows:
                body, cx, _ = crop_frame(row, (xitems[i * 2], xitems[i * 2 + 1]))
            else:
                body, cx, _ = crop_frame(row, items[i])
            img = place(body, cx)
            img.save(os.path.join(OUT_DIR, "kestrel_%s_%02d.png" % (anim, i)))
            placed.append(img)
        manifest["animations"][anim] = {
            "frames": len(placed), "frame_time": ft, "loop": loop,
            "row": row + 1,
            "source": ("x-windows " + repr(xitems)) if windows else ("segments " + repr(items)),
        }
        preview_rows.append((anim, placed))

    json.dump(manifest, open(MANIFEST, "w", encoding="utf-8"), indent=2)

    pad = 8
    cols = max(len(p) for _, p in preview_rows)
    prev = Image.new("RGBA", (cols * (FRAME + pad) + pad,
                              len(preview_rows) * (FRAME + pad) + pad), (26, 30, 40, 255))
    for r, (anim, placed) in enumerate(preview_rows):
        for c, img in enumerate(placed):
            prev.alpha_composite(img, (pad + c * (FRAME + pad), pad + r * (FRAME + pad)))
    prev.convert("RGB").save(PREVIEW)

    total = sum(v["frames"] for v in manifest["animations"].values())
    print("source:", SRC)
    print("wrote %d frames -> %s" % (total, OUT_DIR))
    print("preview:", PREVIEW)


if __name__ == "__main__":
    main()
