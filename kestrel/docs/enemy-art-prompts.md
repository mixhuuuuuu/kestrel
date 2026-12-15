# KESTREL — single-sheet enemy art prompts

One image per character: a complete 8×8 sprite sheet in the same format as the
supplied hero sheet (64 equal square cells, transparent, all animations on one
sheet). Paste the master prompt, swap the CHARACTER block, use the negative prompt.

Drop the finished sheets in `kestrel\art\source\enemies\` named `thug-sheet.png`,
`brute-sheet.png`, `sentry-sheet.png`, `doom-sheet.png`. I will slice and wire them.

---

## MASTER PROMPT (humans: thug, brute, doom)

```
Complete 2D pixel-art character sprite sheet for a side-scrolling night-city
beat-em-up, ONE single square image containing EXACTLY 8 columns and 8 rows of equal
square cells (64 cells total), every cell holds one full-body pose of the SAME
character, all poses face RIGHT in three-quarter profile, identical scale,
proportions and costume in every cell, feet aligned to a common baseline in each
cell, full body never cropped, even margins inside each cell, no overlapping between
cells. Hand-painted pixel-art look, thick dark charcoal outlines, flat cel shading
in 2-3 tones, subtle dithering, muted noir palette, teal and amber rim accents,
clean readable silhouette. Transparent background across the whole sheet, no ground
shadows, no cell borders, no grid lines, no numbers, no letters, no labels, no
watermark.

CHARACTER: [see character blocks below]

SHEET LAYOUT, row 1 at the top:
Row 1 - idle: six standing breathing/guard variations, then two ready stances.
Row 2 - walk: eight-frame walk cycle, left foot forward through the full stride.
Row 3 - run: eight-frame run cycle, forward lean, arms pumping.
Row 4 - movement mix: three skid/brake frames, three dash/lunge frames, two hurt
         recoil frames (head snapped back, arms loose).
Row 5 - melee combo: wind-up, straight strike, second strike, heavy overhead strike,
         two follow-through frames, guard high, guard low.
Row 6 - low attacks: front kick, high kick, spinning kick, low sweep, crouched
         strike, two stagger frames, recovery.
Row 7 - knockdown and get-up: falling backwards, airborne fall, on the ground,
         rolling to all fours, pushing up, rising, standing, hurt standing.
Row 8 - victory and taunt: eight confident poses, fists raised, pointing, arms
         crossed, chest out, weapon flourished.

Every row must contain eight different poses in left-to-right order, evenly spaced,
same character, same lighting, same palette. One character per cell.
```

## CHARACTER blocks (swap this line only)

**Thug**
```
lean street enforcer, oxblood hooded jacket with dark reinforced straps, matte black
tactical trousers, scuffed work boots, fingerless gloves, short steel baton in the
right hand, amber goggle-visor over the eyes, no visible face, small teal strip on
the left sleeve.
```

**Brute**
```
massive riot enforcer, gunmetal plated armour with scuffed edges, amber hazard
chevrons on the shoulder plates, dark visored helmet with one horizontal amber eye
slot, riot shield strapped to the left forearm, short shock maul in the right hand,
heavy boots, hydraulic knee pistons, broken stripe on the chest plate.
```

**Doom (boss — the owner's own design)**

Doom's own design goes in the CHARACTER slot; a hero-sized boss still uses the same
8×8 sheet. Paste the master prompt above, replace the CHARACTER line with:

```
CHARACTER: [your Doom design / reference description]
```

and replace the whole `SHEET LAYOUT` block with the Doom rows below (64 poses, in
this exact order, left to right, row 1 at the top):

| Row | Cells 1-8 |
|---|---|
| 1 idle | breathing stance · weight shift · head turn · fist clench · shoulders roll · slow exhale · ready stance low · ready stance high |
| 2 walk | contact R · down · passing R · up · contact L · down · passing L · up |
| 3 run/charge | push-off · stride out · full stride · airborne · landing · gather · forward charge · charge impact |
| 4 mix | skid 1 · skid 2 · brake · lunge start · lunge · lunge follow · hurt recoil · hurt stagger |
| 5 combo | wind-up · straight strike · second strike · heavy overhead · follow-through 1 · follow-through 2 · guard high · guard low |
| 6 signature | charge glow · ground pound raise · ground pound impact · projectile wind-up · projectile release · spinning sweep · rising uppercut · recovery |
| 7 down | hit reaction · falling back · airborne fall · flat on ground · roll to all fours · push up · rising · hurt standing |
| 8 victory | chest out · fist raised · slow clap · point at camera · arms crossed · weapon flourish · laugh · settle stance |

The 64 poses are what the game needs frame-for-frame: idle 1-2, walk 1-8, run 1-8,
skid/lunge/hurt 1-8, the three-hit combo plus guards, the signature moves, the
knockdown/get-up, and the victory set. If your Doom is taller than the thug/brute,
say so and I will scale from a single shared factor instead of reusing the 512 px
cells.

---

## SENTRY SHEET (drone, custom rows)

```
Complete 2D pixel-art sprite sheet for a side-scrolling night-city beat-em-up, ONE
single square image containing EXACTLY 8 columns and 4 rows of equal square cells
(32 cells total), every cell holds one full-body pose of the SAME hovering
surveillance drone, all poses face RIGHT, identical scale and design in every cell,
even margins, no overlapping between cells. Hand-painted pixel-art look, thick dark
charcoal outlines, flat cel shading, subtle dithering, gunmetal shell with glowing
teal optics and amber status lights, clean readable silhouette. Transparent
background, no ground shadow, no grid lines, no borders, no text, no watermark.

CHARACTER: small hostile surveillance drone, no legs, brushed gunmetal shell, one
large round teal optic lens, two thin anti-grav rings around the body, stubby
underside gun pod, amber status light, antenna, dents and cable details.

Row 1 - hover: eight idle hover frames, rings level, subtle bob and tilt.
Row 2 - strafe: eight drifting frames, body banking left and right while facing
         right, rings shifting.
Row 3 - attack: lens flare, gun pod extending, muzzle flash, recoil, two recovery
         frames, sparks, cooling vents.
Row 4 - damage: hit flash, shell sparking, tilted, smoking, rings breaking, falling,
         broken on the ground, dead shell.
```

---

## NEGATIVE PROMPT (every generation)

```
text, letters, numbers, watermark, signature, logo, grid lines, cell borders, frame
lines, panel borders, background scenery, buildings, ground, drop shadow, gradient
backdrop, blur, depth of field, 3D render, photorealism, multiple characters in one
cell, missing cells, uneven cells, cropped feet, cut-off head, inconsistent costume,
different characters per row, anime face, chibi, extra limbs, deformed hands
```

## Generation settings that work best

- Square canvas 2048×2048 or 1536×1536, pixel-art style, guidance 6–8.
- Keep the seed fixed per character; if one row comes out scrambled, regenerate the
  whole sheet with the same seed rather than editing single cells.
- If transparency is unavailable, render on flat magenta `#FF00FF`.
- Do not add borders or a background grid — the engine slices on exact equal cells.

## Delivery

`kestrel\art\source\enemies\thug-sheet.png`, `brute-sheet.png`, `sentry-sheet.png`,
`doom-sheet.png` (optional). Any sheet size works as long as the cells are equal.
I align feet to the 128×128 engine pivot, drop baked shadows, and replace the
procedural enemy drawing in `Render.cs`.
