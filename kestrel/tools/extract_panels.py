"""
Slice the owner-supplied comic pages into individual panel images for the
cutscene layer.

Input  : comic/pages/pNN.png                       (owner-supplied scan, not in git)
Output : kestrel/art/story/c1/panels/<name>.png    curated panels used by the story
         kestrel/art/story/c1/panels/pNN_MM.png    auto-detected panels (raw material)
         kestrel/art/story/c1/panels/index.txt     name + pixel size, for focus tuning
         kestrel/art/story/c1/picks-sheet.png      labelled thumbnails of the curated set

Two passes:
  1. curated  -> PICKS below, box given as fractions of the page, so a shot is
                 reproducible and re-tunable without touching the engine.
  2. auto     -> recursive XY-cut on the page gutters, keeps every panel we did
                 not curate. Useful when adding beats later.

The crops keep the printed page as printed: no redrawing, no lettering edits.

Usage: py -3 tools/extract_panels.py [--auto-only|--picks-only]
"""

import os
import sys
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)                 # kestrel/
PAGES = os.path.join(os.path.dirname(ROOT), "comic", "pages")
OUT = os.path.join(ROOT, "art", "story", "c1", "panels")
AUTO = os.path.join(ROOT, "art", "story", "c1", "_auto")
SHEET = os.path.join(ROOT, "art", "story", "c1", "picks-sheet.png")

# ---------------------------------------------------------------- curated shots
# (name, page, (x0, y0, x1, y1) as fractions of the page)
PICKS = [
    # act 1 - Latveria
    ("latveria-hall",   "p03", (0.050, 0.030, 0.950, 0.288)),
    ("doom-board",      "p03", (0.050, 0.375, 0.950, 0.985)),
    # act 1 - Queens
    ("news-masthead",   "p05", (0.030, 0.665, 0.970, 0.995)),
    ("peter-unmasked",  "p05", (0.635, 0.040, 0.960, 0.360)),
    ("peter-room",      "p05", (0.050, 0.370, 0.955, 0.660)),
    ("krash",           "p06", (0.050, 0.020, 0.335, 0.350)),
    ("may-calls",       "p06", (0.335, 0.020, 0.615, 0.350)),
    ("roof-run",        "p06", (0.615, 0.020, 0.955, 0.350)),
    ("bridge-call",     "p06", (0.050, 0.355, 0.955, 0.630)),
    ("broadcast-wall",  "p06", (0.050, 0.645, 0.625, 0.985)),
    ("hanging",         "p06", (0.630, 0.645, 0.960, 0.985)),
    ("the-hang",        "p08", (0.040, 0.350, 0.960, 0.720)),
    ("doom-offer",      "p08", (0.615, 0.030, 0.965, 0.335)),
    # act 2 - the offer
    ("mask-close",      "p09", (0.055, 0.015, 0.440, 0.235)),
    ("web-splash",      "p10", (0.050, 0.240, 0.960, 0.580)),
    ("doom-webbed",     "p10", (0.050, 0.590, 0.960, 0.800)),
    ("doombot-row",     "p11", (0.600, 0.040, 0.960, 0.315)),
    ("doom-laugh",      "p11", (0.050, 0.515, 0.500, 0.685)),
    ("countdown",       "p11", (0.505, 0.515, 0.960, 0.685)),
    ("spidey-bots",     "p11", (0.050, 0.690, 0.960, 0.985)),
    # act 2 - the blast
    ("boom",            "p12", (0.030, 0.020, 0.620, 0.490)),
    ("aftermath",       "p13", (0.030, 0.020, 0.970, 0.980)),
]

# ---------------------------------------------------------------- auto XY-cut
WHITE = 232          # a pixel this bright in every channel counts as gutter
EMPTY_FRAC = 0.02    # a row/column with less ink than this is a gutter line
MIN_GAP = 2          # gutter thickness in px (this scan has 2 px gutters)
MIN_SIDE = 46        # ignore anything thinner than this
MIN_INK = 0.04       # ignore near-blank crops


def ink_rows(im, box):
    x0, y0, x1, y1 = box
    crop = im.crop((x0, y0, x1, y1)).convert("L")
    w, h = crop.size
    px = crop.load()
    step = 2
    row = [0] * h
    for y in range(h):
        n = 0
        for x in range(0, w, step):
            if px[x, y] < WHITE:
                n += 1
        row[y] = n / max(1.0, (w + step - 1) / step)
    return row


def ink_cols(im, box):
    x0, y0, x1, y1 = box
    crop = im.crop((x0, y0, x1, y1)).convert("L")
    w, h = crop.size
    px = crop.load()
    step = 2
    col = [0] * w
    for x in range(w):
        n = 0
        for y in range(0, h, step):
            if px[x, y] < WHITE:
                n += 1
        col[x] = n / max(1.0, (h + step - 1) / step)
    return col


def bands(profile):
    out = []
    start, gap = None, 0
    for i, v in enumerate(profile):
        if v > EMPTY_FRAC:
            if start is None:
                start = i
            gap = 0
        else:
            if start is not None:
                gap += 1
                if gap >= MIN_GAP:
                    out.append((start, i - gap + 1))
                    start, gap = None, 0
    if start is not None:
        out.append((start, len(profile) - gap))
    return [(a, b) for a, b in out if b - a >= MIN_SIDE]


def cut(im, box, depth=0):
    x0, y0, x1, y1 = box
    w, h = x1 - x0, y1 - y0
    if depth > 8 or w < MIN_SIDE * 2 or h < MIN_SIDE * 2:
        return [box]

    rows = bands(ink_rows(im, box))
    if len(rows) > 1:
        pieces = []
        for a, b in rows:
            pieces += cut(im, (x0, y0 + a, x1, y0 + b), depth + 1)
        return pieces

    cols = bands(ink_cols(im, box))
    if len(cols) > 1:
        pieces = []
        for a, b in cols:
            pieces += cut(im, (x0 + a, y0, x0 + b, y1), depth + 1)
        return pieces

    return [box]


def ink_frac(im, box):
    x0, y0, x1, y1 = box
    crop = im.crop((x0, y0, x1, y1)).convert("L")
    crop = crop.resize((60, max(1, int(60 * crop.size[1] / crop.size[0]))))
    px = crop.load()
    dark = sum(1 for y in range(crop.size[1]) for x in range(60) if px[x, y] < WHITE)
    return dark / float(60 * crop.size[1])



def trim_white(im, max_frac=0.06):
    """Drop near-white page margin along each edge (never more than max_frac a side)."""
    g = im.convert('L')
    w, h = g.size
    px = g.load()

    def white_col(x):
        n = 0
        for y in range(0, h, max(1, h // 40)):
            if px[x, y] >= 238:
                n += 1
        return n >= 0.95 * len(range(0, h, max(1, h // 40)))

    def white_row(y):
        n = 0
        for x in range(0, w, max(1, w // 40)):
            if px[x, y] >= 238:
                n += 1
        return n >= 0.95 * len(range(0, w, max(1, w // 40)))

    x0, y0, x1, y1 = 0, 0, w, h
    mx, my = int(w * max_frac), int(h * max_frac)
    while x0 < mx and white_col(x0): x0 += 1
    while x1 > w - mx and white_col(x1 - 1): x1 -= 1
    while y0 < my and white_row(y0): y0 += 1
    while y1 > h - my and white_row(y1 - 1): y1 -= 1
    if x1 - x0 < 40 or y1 - y0 < 40:
        return im
    return im.crop((x0, y0, x1, y1))

def main():
    auto_only = "--auto-only" in sys.argv
    picks_only = "--picks-only" in sys.argv
    os.makedirs(OUT, exist_ok=True)
    os.makedirs(AUTO, exist_ok=True)

    index = []
    thumbnails = []

    # 1. curated shots
    if not auto_only:
        for name, page, frac in PICKS:
            src = os.path.join(PAGES, page + ".png")
            if not os.path.exists(src):
                print("missing page: %s" % src)
                continue
            im = Image.open(src).convert("RGB")
            w, h = im.size
            box = (int(frac[0] * w), int(frac[1] * h), int(frac[2] * w), int(frac[3] * h))
            crop = trim_white(im.crop(box))
            path = os.path.join(OUT, name + ".png")
            crop.save(path, optimize=True)
            index.append((name, crop.size[0], crop.size[1]))
            thumbnails.append((name, crop))

    # 2. auto-detected panels, for anything not curated
    if not picks_only:
        for fname in sorted(os.listdir(PAGES)):
            if not fname.lower().endswith(".png"):
                continue
            page = os.path.splitext(fname)[0]
            im = Image.open(os.path.join(PAGES, fname)).convert("RGB")
            pad = 4
            boxes = cut(im, (pad, pad, im.size[0] - pad, im.size[1] - pad))
            boxes = [b for b in boxes if ink_frac(im, b) >= MIN_INK]
            boxes.sort(key=lambda b: (round((b[1] + b[3]) / 2 / 180), (b[0] + b[2]) / 2))
            for i, b in enumerate(boxes, 1):
                crop = im.crop(b)
                name = "%s_%02d" % (page, i)
                crop.save(os.path.join(AUTO, name + ".png"), optimize=True)
                index.append((name, crop.size[0], crop.size[1]))

    with open(os.path.join(OUT, "index.txt"), "w", encoding="utf-8", newline="\n") as f:
        for name, w, h in index:
            f.write("%s %d %d\n" % (name, w, h))

    # labelled contact sheet of the curated set
    cols, tw, th, pad = 4, 420, 420, 12
    rows = (len(thumbnails) + cols - 1) // cols
    sheet = Image.new("RGB", (cols * (tw + pad) + pad, rows * (th + pad + 24) + pad), (22, 22, 24))
    draw = ImageDraw.Draw(sheet)
    try:
        font = ImageFont.truetype("consola.ttf", 17)
    except Exception:
        font = ImageFont.load_default()
    for i, (name, crop) in enumerate(thumbnails):
        c, r = i % cols, i // cols
        x, y = pad + c * (tw + pad), pad + r * (th + pad + 24)
        thumb = crop.copy()
        thumb.thumbnail((tw, th))
        sheet.paste(thumb, (x + (tw - thumb.size[0]) // 2, y + (th - thumb.size[1]) // 2))
        draw.text((x + 4, y + th + 4), "%s  %dx%d" % (name, crop.size[0], crop.size[1]),
                  fill=(232, 198, 120), font=font)
    sheet.save(SHEET, optimize=True)

    print("curated : %d" % len(thumbnails))
    print("total   : %d panels in %s" % (len(index), OUT))
    print("sheet   : %s" % SHEET)


if __name__ == "__main__":
    main()
