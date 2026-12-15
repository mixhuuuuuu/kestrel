"""Import the owner-supplied Doom-chapter art into game-ready files.

Inputs (already dropped in art/source/):
    doombot.png         8x6 sheet, black backdrop baked in
    trap-props.png      4x3 sheet, transparent
    bgqueens-sky.png, queens-near.png, warehouse-back.png, warehouse-front.png,
    roof-sky.png, roof near.png, peter room.png, interoior back.png,
    nterior-front.png, throne-room.png, hell.png
    mephisto.png

Outputs:
    art/frames/doombot/doombot_<anim>_NN.png   192x192, pivot (96,168)
    art/props/<name>.png                        trimmed sprites
    art/bg/<scene>_<layer>.png                  canonical names
    art/portraits/mephisto.png

Run: py -3 tools/import_doom_assets.py
"""

import os
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "art", "source")
FRAMES = os.path.join(ROOT, "art", "frames", "doombot")
PROPS = os.path.join(ROOT, "art", "props")
BG = os.path.join(ROOT, "art", "bg")
PORTRAITS = os.path.join(ROOT, "art", "portraits")

for d in (FRAMES, PROPS, BG, PORTRAITS):
    os.makedirs(d, exist_ok=True)

# ---------------------------------------------------------------- doombot

DOOMBOT_ROWS = ["idle", "walk", "strike", "countdown", "detonate", "down"]


def key_black(src):
    """Flood-fill the connected near-black backdrop from the border."""
    im = Image.open(src).convert("RGB")
    w, h = im.size
    # sentinel colour that cannot appear in the art
    sentinel = (255, 0, 255)
    for seed in ((0, 0), (w - 1, 0), (0, h - 1), (w - 1, h - 1), (w // 2, 0), (w // 2, h - 1)):
        try:
            ImageDraw.floodfill(im, seed, sentinel, thresh=26)
        except Exception:
            pass
    out = im.convert("RGBA")
    px = out.load()
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if r > 245 and g < 16 and b > 245:
                px[x, y] = (0, 0, 0, 0)
    return out


def trim(im):
    bb = im.getbbox()
    return im.crop(bb) if bb else im


def import_doombot():
    im = key_black(os.path.join(SRC, "doombot.png"))
    w, h = im.size
    cols, rows = 8, 6
    cells = []
    max_h = 1
    max_w = 1
    for r in range(rows):
        for c in range(cols):
            x0 = round(c * w / cols)
            x1 = round((c + 1) * w / cols)
            y0 = round(r * h / rows)
            y1 = round((r + 1) * h / rows)
            cell = trim(im.crop((x0, y0, x1, y1)))
            cells.append(cell)
            max_h = max(max_h, cell.height)
            max_w = max(max_w, cell.width)

    # one shared scale for the whole character so poses keep relative size
    scale = min(158.0 / max_h, 176.0 / max_w)
    out_w, out_h = 192, 192
    pivot_x, pivot_y = 96, 168

    for i, cell in enumerate(cells):
        r, c = divmod(i, cols)
        anim = DOOMBOT_ROWS[r]
        nw = max(1, int(round(cell.width * scale)))
        nh = max(1, int(round(cell.height * scale)))
        cell = cell.resize((nw, nh), Image.LANCZOS)
        canvas = Image.new("RGBA", (out_w, out_h), (0, 0, 0, 0))
        dx = int(round(pivot_x - nw / 2))
        dy = pivot_y - nh
        canvas.alpha_composite(cell, (dx, dy))
        canvas.save(os.path.join(FRAMES, "doombot_%s_%02d.png" % (anim, c)))

    print("doombot: %d frames, shared scale %.3f (max %dx%d)" % (len(cells), scale, max_w, max_h))


# ---------------------------------------------------------------- props

PROP_NAMES = [
    ["turret_idle", "turret_fire", "floor_off", "floor_live"],
    ["magnet_idle", "magnet_charge", "vent_closed", "vent_fire"],
    ["disintegrator_idle", "disintegrator_fire", "console", "siren"],
]


def import_props():
    im = Image.open(os.path.join(SRC, "trap-props.png")).convert("RGBA")
    w, h = im.size
    cols, rows = 4, 3
    for r in range(rows):
        for c in range(cols):
            cell = im.crop((round(c * w / cols), round(r * h / rows),
                            round((c + 1) * w / cols), round((r + 1) * h / rows)))
            cell = trim(cell)
            cell.save(os.path.join(PROPS, PROP_NAMES[r][c] + ".png"))
    print("props: 12 sprites")


# ---------------------------------------------------------------- backgrounds

BG_MAP = {
    "bgqueens-sky.png": "queens_sky.png",
    "queens-near.png": "queens_near.png",
    "warehouse-back.png": "warehouse_back.png",
    "warehouse-front.png": "warehouse_front.png",
    "roof-sky.png": "roof_sky.png",
    "roof near.png": "roof_near.png",
    "peter room.png": "peter_room.png",
    "interoior back.png": "interior_back.png",
    "nterior-front.png": "interior_front.png",
    "throne-room.png": "throne_room.png",
    "hell.png": "hell.png",
}


def import_bg():
    for src, dst in BG_MAP.items():
        p = os.path.join(SRC, src)
        if not os.path.exists(p):
            print("missing background:", src)
            continue
        im = Image.open(p).convert("RGBA")
        im.save(os.path.join(BG, dst))
    print("backgrounds: %d" % len(BG_MAP))


def import_portraits():
    im = Image.open(os.path.join(SRC, "mephisto.png")).convert("RGBA")
    im.save(os.path.join(PORTRAITS, "mephisto.png"))
    print("portraits: mephisto %dx%d" % im.size)


if __name__ == "__main__":
    import_doombot()
    import_props()
    import_bg()
    import_portraits()
