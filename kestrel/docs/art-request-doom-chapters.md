# Art request — DOOM chapters (what I need from you, and the prompts)

Status: **request only.** Nothing in the game depends on these files yet — every item below
has a procedural fallback, so you can deliver in any order, or not at all, without blocking
the build. What you already gave me (hero, thug, brute, sentry, doom) stays as-is; do **not**
regenerate those.

Drop files in `kestrel\art\source\doom\` (create the folder if it isn't there). Keep the exact
filenames below. PNG, transparent where stated, no text/watermark anywhere.

---

## 0. Priority (what to make first)

| # | Asset | Used in | Needed? | Why it matters |
|---|---|---|---|---|
| 1 | `doombot-sheet.png` | Ch1 ambush, Ch2 room 2 | **High** (fallback: palette-shifted Doom) | only genuinely new enemy; the 3 s faceplate countdown is the chapter's signature moment |
| 2 | `trap-props.png` | Ch2 | **High** | four trap rooms need readable hardware |
| 3 | `bg\queens-sky.png`, `bg\queens-near.png` | Ch1 rooftops | **High** | the comic opens in daylight Queens; the current city is night |
| 4 | `bg\warehouse-back.png`, `bg\warehouse-front.png` | Ch2 | **High** | trap course venue |
| 5 | `bg\roof-sky.png`, `bg\roof-near.png` | Ch3 | Medium | dusk finale |
| 6 | `bg\peter-room.png`, `bg\interior-back.png` | Ch1 opening | Medium | sets the "years ago" tone |
| 7 | `bg\throne-room.png`, `bg\hell.png` | Epilogue | Medium | the Mephisto hook only lands with a real Hell |
| 8 | `mephisto.png` | Epilogue last panel | Medium | one portrait, huge payoff |
| 9 | `decoy-spidey.png` | Ch2 room 4 gag | Low (fallback: recolored hero frame) | five-second joke |
| 10 | `cynthia.png` | Epilogue | Low | locket/photo beat |
| 11 | `caption-frame.png` | All chapters | Low (fallback: drawn in code) | comic caption boxes, 9-slice |

**Do not make:** web projectile art, web-swing, coins, medkits, HUD icons, particles, gates,
magic tentacles, explosion debris, screen effects. All of that is drawn procedurally and already
works. No audio yet either.

---

## 1. Sprite-sheet rules (read once, applies to every sheet below)

- **One image per character**, equal square cells, transparent background.
- All poses face **RIGHT**, three-quarter profile, identical scale/costume in every cell.
- **Feet on a common baseline** in each cell, full body never cropped, even margins, no overlaps.
- Style must match the sheets you already supplied: hand-painted pixel art, thick dark charcoal
  outlines, flat cel shading (2–3 tones), subtle dithering, muted noir palette, teal and amber
  rim accents, clean silhouette.
- If the generator can't do transparency, render on flat magenta `#FF00FF` and I'll key it out.
- No grid lines, borders, numbers, labels, text, watermark. I slice on exact cell boundaries.

**Row order is a contract** — cells are read left-to-right, row 1 at the top. If a row comes out
scrambled, regenerate the whole sheet with the same seed rather than editing cells by hand.

---

## 2. PROMPTS

### 2.1 Doombot — `doombot-sheet.png`

8 columns × 6 rows (48 cells), 2048×1536 or 1536×1152 canvas.

```
Complete 2D pixel-art character sprite sheet for a side-scrolling beat-em-up, ONE single image
containing EXACTLY 8 columns and 6 rows of equal square cells (48 cells total), every cell holds
one full-body pose of the SAME robot duplicate of an armoured warlord, all poses face RIGHT in
three-quarter profile, identical scale, proportions and armour in every cell, feet aligned to a
common baseline in each cell, full body never cropped, even margins inside each cell, no
overlapping between cells. Hand-painted pixel-art look, thick dark charcoal outlines, flat cel
shading in 2-3 tones, subtle dithering, muted gunmetal palette with dull green cloak, teal eye
slits and amber status lights, visible panel seams, rivets and articulated joints, clean readable
silhouette. Transparent background across the whole sheet, no ground shadows, no cell borders,
no grid lines, no numbers, no letters, no labels, no watermark.

CHARACTER: humanoid robot duplicate of a green-cloaked, steel-masked tyrant. Brushed gunmetal
armour with a dull olive-green hooded cloak, riveted metal mask with a hinged faceplate, two
glowing amber eye slits, a circular chest plate with a small countdown display, heavy segmented
gauntlets, armoured boots, visible seams where the plating meets the cloak. Slightly stiff,
mechanical posture compared to a human. No human skin anywhere, no face under the mask.

SHEET LAYOUT, row 1 at the top:
Row 1 - idle: eight mechanical idle variations, cloak sway, head scanning left and right,
         fists opening and closing, chest light pulsing.
Row 2 - walk: eight-frame stiff marching cycle, straight legs, cloak swinging, arms rigid.
Row 3 - strike: wind-up, straight punch, backhand, two-handed grab, throw, follow-through,
         guard high, recover.
Row 4 - countdown: faceplate hinged OPEN in successive stages, interior circuitry and red light
         brightening, cloak blown back, arms spreading wide, chest display counting down,
         final frame with the whole torso glowing red.
Row 5 - detonation: white-hot flash, expanding shock ring, body breaking into plates, armour
         fragments flying, empty cloak collapsing, scorched shell, smoking debris, crater.
Row 6 - damage and down: hit flash, stagger, spin, falling backward, flat on the ground,
         sparking, twitching, dead shell with the faceplate open.
```

### 2.2 Trap props — `trap-props.png`

4 columns × 3 rows (12 props), 256 px cells, **transparent**, no character, no animation strip —
each cell is one object, centred, consistent 3/4 side view and lighting.

```
Complete 2D pixel-art prop sheet for a side-scrolling beat-em-up, ONE single image containing
EXACTLY 4 columns and 3 rows of equal square cells (12 cells total), each cell holds ONE
industrial hazard device, all drawn from the same three-quarter side view, same scale,
same lighting, same palette, centred in its cell with even margins, no overlapping between
cells. Hand-painted pixel-art look, thick dark charcoal outlines, flat cel shading, subtle
dithering, gunmetal and concrete greys with amber hazard stripes, teal energy glow and small
red warning lights, dents, bolts and cable details. Transparent background, no ground shadow,
no grid lines, no borders, no text, no numbers, no watermark.

Row 1: ceiling turret housing (closed) · ceiling turret firing (barrel out, muzzle flash) ·
       floor electrode tile (dormant, dark) · floor electrode tile (live, teal arcs above it)
Row 2: wall magnet emitter (dormant) · wall magnet emitter (charging, blue coil glow) ·
       floor heat vent (closed grille) · floor heat vent (erupting, orange flame column)
Row 3: disintegrator emitter pylon (idle) · disintegrator emitter pylon (firing, white beam) ·
       wall control console with lever and small screen · warning siren light (rotating red)
```

### 2.3 Backgrounds — master prompt + per-scene blocks

Every background is **1920×720**, side-on 2D platformer perspective (camera at chest height,
no dramatic vanishing point), pixel-art painted, no characters, no UI, no text.

**Opaque layers** (sky / back layer): fill the whole canvas, no alpha.
**Transparent layers** (near / foreground): PNG with alpha, only the silhouettes and props.

Ask for **horizontally seamless** edges where noted, so parallax can repeat without a visible seam.
Keep the top 120 px calm — the HUD sits there.

**MASTER PROMPT — opaque layer**

```
2D pixel-art platformer background, ONE wide 1920x720 image, side-on view, camera at chest
height, flat and readable with no dramatic perspective. Hand-painted pixel-art look, limited
palette, soft banding, subtle dithering, thick shapes, crisp silhouette. No characters,
no text, no UI, no logos, no watermark. The top 120 pixels stay calm and low-contrast so a HUD
can sit over them. [SCENE BLOCK]
```

**MASTER PROMPT — transparent near/foreground layer**

```
2D pixel-art platformer parallax layer, ONE wide 1920x720 image, PNG with a fully transparent
background, side-on view, only the near objects drawn, no sky, no ground fill, no distant
buildings. Hand-painted pixel-art look, thick dark charcoal outlines, flat cel shading,
subtle dithering, same palette and lighting as the scene, crisp readable silhouettes,
horizontally seamless left and right edges. No characters, no text, no UI, no watermark.
[SCENE BLOCK]
```

**Per-scene blocks**

`bg\queens-sky.png` (opaque) — *daylight Queens, warm*
```
SCENE: clear summer morning over a New York outer borough. Pale blue sky with a few soft white
clouds, warm haze near the horizon, distant Manhattan skyline as a low flat silhouette in dusty
blue-grey, red-brick water towers on the far roofline, telephone poles and wires. Warm daylight,
soft shadows, nostalgic and quiet. Palette: sky blue, cream, faded brick red, sage green.
```

`bg\queens-near.png` (transparent) — *the rooftops you run across*
```
SCENE: near rooftops of a Queens neighbourhood: red-brick tenements with tar-paper roofs,
wooden water towers, iron fire escapes, chimney stacks, TV antennas, laundry lines, a few
pigeons. Strong warm sunlight from the left, hard clean shadows, readable silhouettes.
Palette: brick red, warm brown, cream, dark slate shadow.
```

`bg\peter-room.png` (opaque, single room, not parallax) — *the opening*
```
SCENE: a small suburban attic bedroom in the 1960s, seen side-on as a stage set: sloped ceiling
with a small dormer window, patterned wallpaper, a narrow bed, a wooden desk with school books,
glass beakers and a lamp, a shelf of paperbacks, a corkboard with newspaper clippings and a
homemade costume sketch, a rug. Late afternoon light through the window, dust in the air, warm
and modest. Palette: mustard, cream, faded green, oak brown.
```

`bg\interior-back.png` (opaque) — *the empty building where they meet*
```
SCENE: interior of an abandoned industrial building used as a hideout, side-on: concrete
columns, tall broken windows with hard daylight shafts and dust, cracked floor, rubble, peeling
paint, faded advertising painted on the wall, exposed pipes and conduits, a large dark doorway,
a few crates. Cold daylight, long shadows, green-teal tint in the shade, dusty amber in the
light shafts. Palette: concrete grey, teal shadow, dusty amber.
```

`bg\interior-front.png` (transparent) — *same room, near layer*
```
SCENE: foreground of the same abandoned building: a broken steel railing, hanging severed
cables, a tilted pillar edge, dangling chains, a fallen girder, occasional floating dust.
Silhouettes only, dark and simple.
```

`bg\warehouse-back.png` (opaque) — *the trap course*
```
SCENE: a vast industrial testing hall, side-on: steel gantries overhead, rows of tall dirty
windows, huge hazard-striped columns, crane rails, stacked crates, cable spools, numbered bay
markings on the floor, vents and ducts, a distant control booth. Cold fluorescent light with
amber emergency lamps, teal shadows, prominent orange hazard stripes. Palette: steel grey,
amber, teal, dirty white.
```

`bg\warehouse-front.png` (transparent) — *same hall, near layer*
```
SCENE: foreground pipes and cable bundles, a hanging chain hoist, a half-open security gate,
warning cones, a sparking junction box, silhouette crates. Dark, simple, readable.
```

`bg\roof-sky.png` (opaque) — *the third encounter, dusk*
```
SCENE: a New York rooftop at sunset, side-on: deep orange and violet gradient sky, a low sun
behind the skyline, long streaked clouds, distant towers in silhouette, a few lit windows,
birds. Dramatic but flat and readable. Palette: burnt orange, magenta, deep violet, slate.
```

`bg\roof-near.png` (transparent) — *the arena*
```
SCENE: near rooftop furniture for a duel: parapet wall with coping stones, a big ventilation
unit, a wooden water tower on steel legs, a satellite dish, a fire-escape ladder, a chimney,
loose cables snapping in the wind. Strong rim light from the setting sun on the right edges.
```

`bg\throne-room.png` (opaque, 1920×720) — *epilogue, Latveria*
```
SCENE: a gothic stone throne hall in a European castle, side-on: towering stained-glass windows,
green banners with a simple iron mask emblem, gold-trimmed columns, a raised dais with an
iron throne, a long red carpet, candle stands, an ornate chess table with small figures, a
perched hunting bird. Cold light through the glass, warm candle pools, deep green and gold.
Palette: stone grey, emerald, antique gold, blood red, candle amber.
```

`bg\hell.png` (opaque, 1920×720) — *final panel*
```
SCENE: a hellish cavern throne room, side-on: jagged red rock spires, rivers of lava glow,
a bone-white arched hall, an enormous throne carved from dark stone, chained pillars, ember
sky, ash falling. Ominous, grand, readable. Palette: crimson, ember orange, black, bone white,
sickly yellow highlights. No characters.
```

### 2.4 Mephisto — `mephisto.png`

One portrait, **1024×1024, transparent**, pixel-art style matching the game (not painted comic
art — it has to sit next to the sprites).

```
2D pixel-art character portrait for a side-scrolling game, ONE single 1024x1024 image, a
full-body seated demon lord of Hell, centred, facing the viewer three-quarter, transparent
background, no ground shadow, no text, no watermark. Hand-painted pixel-art look, thick dark
charcoal outlines, flat cel shading in 2-3 tones, subtle dithering, crimson skin, long dark
hair, curved horns, pointed ears, sharp teeth, clawed hands, a simple dark red robe, sitting
on a dark stone throne, one hand raised in a lazy welcoming gesture, glowing amber eyes.
Palette: crimson, blood red, black, bone, amber. Menacing but composed, clean readable
silhouette.
```

### 2.5 Decoy Spider-Man — `decoy-spidey.png`

One sprite, **192×192 cell**, transparent. Deliberately wrong: homemade costume.

```
2D pixel-art sprite for a side-scrolling beat-em-up, ONE single 192x192 cell containing one
full-body standing pose of a crude homemade Spider-Man decoy, facing right, centred, feet on
the bottom baseline, transparent background, no shadow, no text, no watermark. Hand-painted
pixel-art look, thick dark charcoal outlines, flat cel shading, muted palette. The costume is
obviously fake: baggy red and blue tracksuit, hand-painted black web lines that don't line up,
asymmetric white eye lenses cut from plastic, a visible seam down the middle, a mop of hair
poking out of the neck, slumped embarrassed posture. Slightly smaller and sadder than the real
hero.
```

### 2.6 Cynthia von Doom — `cynthia.png`

One small portrait, **512×512**, transparent. Used as a locket/photo in the epilogue, so it reads
at thumbnail size.

```
2D pixel-art portrait, ONE single 512x512 image, framed like an old photograph, head and
shoulders of a stern Romani woman in her thirties, dark hair, a simple shawl, a serious
unsmiling face, aged paper and slight sepia tone, thin decorative border. Hand-painted
pixel-art look, thick outlines, flat cel shading, subtle dithering. Transparent background
outside the frame, no text, no watermark.
```

### 2.7 Caption frame — `caption-frame.png` (optional)

A 9-slice-friendly comic caption box, **256×128**, transparent centre.

```
2D pixel-art UI asset, ONE 256x128 image: a single comic-book caption box with a heavy dark
charcoal border, slightly worn paper-cream interior, subtle halftone dots and a thin inner
rule, transparent outside the box and a flat empty centre for text, no text, no letters, no
watermark. Slight grunge on the corners.
```

---

## 3. Shared negative prompt (use on every sprite/prop generation)

```
text, letters, numbers, watermark, signature, logo, grid lines, cell borders, frame lines,
panel borders, background scenery, buildings, ground, drop shadow, gradient backdrop, blur,
depth of field, 3D render, photorealism, multiple characters in one cell, missing cells,
uneven cells, cropped feet, cut-off head, inconsistent costume, different characters per row,
anime face, chibi, extra limbs, deformed hands, human skin on a robot
```

For backgrounds add: `characters, people, creatures, text, signs with readable words, UI,
framing, border, vignette, lens flare, fisheye, extreme perspective`.

## 4. Generation settings that worked last time

- Sprite sheets: square canvas **2048×2048** (or 2048×1536 for 8×6), pixel-art style, guidance 6–8,
  fixed seed per character. Regenerate the whole sheet if one row scrambles.
- Backgrounds: **1920×720**, same fixed seed per scene across its layers so lighting matches.
- If transparency fails: flat magenta `#FF00FF`, I key it.
- Keep every sheet free of borders and background grids — the slicer reads exact cells.

## 5. What I do with each file

| File | Pipeline |
|---|---|
| `doombot-sheet.png` | run through `slice_enemies.py` as a new 8×6 entry → 48 frames → `art/frames/doombot/`; add row map to the manifest; wire countdown row to the 3 s fuse |
| `trap-props.png` | sliced into 12 named props, drawn as static props with procedural glow/flash overlays |
| `bg\*.png` | new parallax blitter (opaque layer + alpha layer), one palette/scroll factor per scene |
| `mephisto.png`, `cynthia.png` | drawn into the epilogue panel sequence |
| `decoy-spidey.png` | single sprite, one scripted gag |
| `caption-frame.png` | 9-slice caption boxes; skipped if not supplied |

If a file arrives in a different grid than specified, don't worry — tell me the grid and I'll map
it. If you'd rather deliver fewer, the priority order in §0 is the order I'd build in.
