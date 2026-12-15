"""Slice the supplied enemy/boss sheets into engine frames.

Sheets are 8x8 (sentry 8x4) equal cells. Each cell is cropped, the largest
connected sprite blob is found, and every frame of a character is scaled by ONE
shared factor and anchored so the blob's bottom-centre sits at the engine pivot.

Output: art/frames/<type>/<type>_<anim>_NN.png  (192x192, pivot 96,168)
        art/sheet/enemy-<type>-preview.png
        art/sheet/enemy-frames.json
"""
import json
import os
from collections import deque

import numpy as np
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "art", "source")
OUT = os.path.join(ROOT, "art", "frames")
SHEETDIR = os.path.join(ROOT, "art", "sheet")

FRAME = 192
PIVOT_X, PIVOT_Y = 96, 168

SHEETS = {
    "thug":   {"match": "thug",   "cols": 8, "rows": 8, "height": 92},
    "brute":  {"match": "BRUTE",  "cols": 8, "rows": 8, "height": 120},
    "sentry": {"match": "sentry", "cols": 8, "rows": 4, "height": 62},
    "doom":   {"match": "doom",   "cols": 8, "rows": 8, "height": 138},
}


def find_sheet(pattern):
    for name in sorted(os.listdir(SRC)):
        if pattern.lower() in name.lower() and name.lower().endswith(".png"):
            return name
    raise SystemExit("sheet not found: " + pattern)


GROUPS = {
    "thug": {
        "idle":   (0, [0, 1, 2, 3, 4, 5, 6, 7]),
        "walk":   (1, [0, 1, 2, 3, 4, 5, 6, 7]),
        "run":    (2, [0, 1, 2, 3, 4, 5, 6, 7]),
        "windup": (4, [0]),
        "strike": (4, [1, 2]),
        "hurt":   (3, [6, 7]),
        "down":   (6, [1, 2, 3]),
    },
    "brute": {
        "idle":   (0, [0, 1, 2, 3, 4, 5, 6, 7]),
        "walk":   (1, [0, 1, 2, 3, 4, 5, 6, 7]),
        "charge": (2, [0, 1, 2, 3, 4, 5, 6, 7]),
        "windup": (4, [0]),
        "strike": (4, [1, 2]),
        "hurt":   (3, [6, 7]),
        "down":   (6, [1, 2, 3]),
    },
    "sentry": {
        "hover":  (0, [0, 1, 2, 3, 4, 5, 6, 7]),
        "strafe": (1, [0, 1, 2, 3, 4, 5, 6, 7]),
        "attack": (2, [0, 1, 2, 3, 4, 5]),
        "down":   (3, [4, 5, 6, 7]),
    },
    "doom": {
        "idle":    (0, [0, 1, 2, 3, 4, 5, 6, 7]),
        "walk":    (1, [0, 1, 2, 3, 4, 5, 6, 7]),
        "run":     (2, [0, 1, 2, 3, 4, 5, 6, 7]),
        "windup":  (4, [0]),
        "strike":  (4, [1, 2]),
        "slam":    (5, [0, 1, 2]),
        "shoot":   (5, [3, 4]),
        "hurt":    (3, [6, 7]),
        "down":    (6, [1, 2, 3]),
        "victory": (7, [0, 1, 2, 3, 4, 5, 6, 7]),
    },
}


def largest_blob(mask):
    """Return (area, x0, y0, x1, y1) of the largest 8-connected blob."""
    h, w = mask.shape
    seen = np.zeros_like(mask, dtype=bool)
    best = (0, 0, 0, 0, 0)
    ys, xs = np.nonzero(mask)
    if len(ys) == 0:
        return best
    for sy, sx in zip(ys, xs):
        if seen[sy, sx]:
            continue
        q = deque([(sy, sx)])
        seen[sy, sx] = True
        area = 0
        minx = maxx = sx
        miny = maxy = sy
        while q:
            y, x = q.popleft()
            area += 1
            if x < minx: minx = x
            if x > maxx: maxx = x
            if y < miny: miny = y
            if y > maxy: maxy = y
            for dy in (-1, 0, 1):
                ny = y + dy
                if ny < 0 or ny >= h:
                    continue
                for dx in (-1, 0, 1):
                    nx = x + dx
                    if nx < 0 or nx >= w or seen[ny, nx] or not mask[ny, nx]:
                        continue
                    seen[ny, nx] = True
                    q.append((ny, nx))
        if area > best[0]:
            best = (area, minx, miny, maxx, maxy)
    return best


def main():
    os.makedirs(SHEETDIR, exist_ok=True)
    manifest = {}
    for kind, cfg in SHEETS.items():
        path = os.path.join(SRC, find_sheet(cfg["match"]))
        im = Image.open(path).convert("RGBA")
        W, H = im.size
        cols, rows = cfg["cols"], cfg["rows"]
        xs = [round(i * W / cols) for i in range(cols + 1)]
        ys = [round(i * H / rows) for i in range(rows + 1)]

        cells = []
        for r in range(rows):
            for c in range(cols):
                cell = im.crop((xs[c], ys[r], xs[c + 1], ys[r + 1]))
                arr = np.array(cell)
                mask = arr[:, :, 3] > 12
                area, bx0, by0, bx1, by1 = largest_blob(mask)
                cells.append({
                    "row": r, "col": c, "image": cell,
                    "area": area,
                    "bbox": (bx0, by0, bx1, by1) if area else None,
                })

        heights = [c["bbox"][3] - c["bbox"][1] + 1 for c in cells if c["bbox"] and c["area"] > 400]
        heights.sort()
        ref_h = int(heights[len(heights) // 2]) if heights else 1
        scale = cfg["height"] / float(ref_h)

        outdir = os.path.join(OUT, kind)
        os.makedirs(outdir, exist_ok=True)
        for f in os.listdir(outdir):
            if f.endswith(".png"):
                os.remove(os.path.join(outdir, f))

        frames_meta = {}
        for anim, (row, idxs) in GROUPS[kind].items():
            entries = []
            for out_i, src_col in enumerate(idxs):
                cell = cells[row * cols + src_col]
                if not cell["bbox"]:
                    continue
                bx0, by0, bx1, by1 = cell["bbox"]
                ax = (bx0 + bx1) / 2.0
                ay = by1
                cw, chh = cell["image"].size
                nw, nh = max(1, round(cw * scale)), max(1, round(chh * scale))
                scaled = cell["image"].resize((nw, nh), Image.LANCZOS)
                out = Image.new("RGBA", (FRAME, FRAME), (0, 0, 0, 0))
                out.alpha_composite(scaled, (round(PIVOT_X - ax * scale), round(PIVOT_Y - ay * scale)))
                name = "%s_%s_%02d.png" % (kind, anim, out_i)
                out.save(os.path.join(outdir, name))
                entries.append({"file": name, "row": row, "col": src_col,
                                "blob_box": [bx0, by0, bx1, by1]})
            frames_meta[anim] = entries

        manifest[kind] = {
            "sheet": os.path.basename(path), "sheet_size": [W, H],
            "cell": [round(W / cols, 2), round(H / rows, 2)],
            "frame": FRAME, "pivot": [PIVOT_X, PIVOT_Y],
            "target_height": cfg["height"], "scale": round(scale, 5),
            "reference_height": ref_h, "anims": frames_meta,
        }
        print("%-6s cells=%d ref_h=%d scale=%.3f -> %s" % (kind, len(cells), ref_h, scale, outdir))

        # preview: all cells, scaled to fit the 192 canvas, on a dark backdrop
        cellw = round(W / cols * scale)
        cellh = round(H / rows * scale)
        prev = Image.new("RGBA", (cellw * cols, cellh * rows + 40), (20, 22, 28, 255))
        draw = ImageDraw.Draw(prev)
        for r in range(rows):
            for c in range(cols):
                cell = cells[r * cols + c]
                if not cell["bbox"]:
                    continue
                bx0, by0, bx1, by1 = cell["bbox"]
                ax = (bx0 + bx1) / 2.0
                ay = by1
                nw, nh = max(1, round(cell["image"].width * scale)), max(1, round(cell["image"].height * scale))
                scaled = cell["image"].resize((nw, nh), Image.LANCZOS)
                px = c * cellw + round(cellw / 2 - ax * scale)
                py = r * cellh + round(cellh - 12 - ay * scale) + 20
                prev.alpha_composite(scaled, (px, py))
        for c in range(cols + 1):
            draw.line([(c * cellw, 0), (c * cellw, prev.height)], fill=(50, 60, 70, 255))
        for r in range(rows + 1):
            y = r * cellh + 20
            draw.line([(0, y), (prev.width, y)], fill=(50, 60, 70, 255))
        prev.convert("RGB").save(os.path.join(SHEETDIR, "enemy-%s-preview.png" % kind))
        for c in range(cols):
            draw.line([(c * cellw, c * 0 + 20 + cellh - 12), (c * cellw + cellw, 20 + cellh - 12)], fill=(120, 90, 60, 255))

    with open(os.path.join(SHEETDIR, "enemy-frames.json"), "w", encoding="utf-8") as fh:
        json.dump(manifest, fh, indent=2, default=int)
    print("manifest:", os.path.join(SHEETDIR, "enemy-frames.json"))


if __name__ == "__main__":
    main()
