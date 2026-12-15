# KESTREL — Chapter 1 v0.6

A native Windows side-scrolling run-and-brawl built from scratch in C# / .NET 10
(WinForms + GDI+). One playable chapter, one hero, four enemy types, a boss, painted
parallax rooftops — and a caption-driven cold open cut from the pages of the
owner-supplied issue. No emulator, no browser wrapper, no game-engine runtime.

![cutscene](tests/story-v05/06-caption-offer.png)

![gameplay](tests/story-v05/c1-04-play.png)

## Run it

`Kestrel.exe` — self-contained (the .NET runtime is baked in, 46.9 MB).
Keep the `art\` folder next to the exe; character frames, backgrounds, props,
portraits and the cutscene panels all load from there.

## Controls

| Action | Keyboard | Mouse | Xbox pad |
|---|---|---|---|
| Move | A / D or arrows | — | left stick / d-pad |
| Jump | Space / W / Up / X | — | A |
| Punch (chains 3 hits) | J / Z | left click | X |
| Kinetic burst (7 s cooldown) | K / C | right click | B |
| Dash (i-frames, 1.1 s cooldown) | L / Shift | — | Y |
| Pause | Esc / P | — | Start |
| Advance a caption | Enter / Space | left click | A |
| Skip a caption scene | Esc | — | B |
| Fullscreen | F11 | — | — |
| Screenshot (PNG, screenshots folder) | F12 | — | — |

Menus: Enter / pad A to confirm, Esc / pad B to back out. The hero faces the way you
move, and punches auto-face the nearest enemy within reach so a hit never fires
backwards.

## The story layer

**CHAPTERS** on the title screen opens a three-slot chapter select (I is playable,
II and III are marked LOCKED). Picking Chapter I plays a 16-beat cold open, then the
Queens rooftops run, then a 3-beat epilogue:

1. **Latveria** — a throne room, four chess pieces on the far side of the board, and a
   king deciding to add a fifth.
2. **Queens** — Peter unmasked, a broken lamp, Aunt May on the stairs, a lie about a
   baseball, a rent that is late.
3. **The signal** — a broadcast that knows his name, painted across a wall. Staying
   home would point it at her.
4. **The warehouse** — Doom waits, offers power, and means none of it.
5. **The refusal** — a great deal of webbing, and a Doombot army behind a door. The
   nearest faceplate opens and starts counting down.
6. **After the run** — the building comes down, the river closes over him, and Doom
   returns to Latveria with a larger appointment to keep.

Captions are letterboxed, revealed with a typewriter, in Doom's voice as an unreliable
narrator. The first press finishes the line, the second advances, Esc skips the whole
scene, and keyboard, left click and pad A all work. Chapter clear state is saved per
chapter in `%APPDATA%\Kestrel\save.txt` (`chapter0=1`), so the select screen reads
CLEARED after you finish the rooftops, even after a restart.

The caption text is written for this game — it paraphrases the scene rather than
reprinting the issue's lettering. The panels behind it are crops of the issue (see
Provenance), each with its own slow push-in and a focus point so the important figure
survives the 16:9 crop. Portrait panels sit sharp on a blurred copy of themselves
instead of being smeared across the frame.

## What is in this slice

- **Chapter 1, Queens rooftops** — 4,200 px rooftop run, 6 platforms, a gate at
  2,600 px, 12 spawns, medkits, coins, finish line.
- **Three enemy types, all sprite-animated** — thugs (fast, light), brutes (armoured,
  heavy wind-up) and sentries (hovering, fire projectiles).
- **Attack tokens — enemies no longer dogpile you.** Two melee attackers at a time, one
  sentry firing; the rest circle and wait their turn.
- **Doombots** — armoured duplicates that light a three-second fuse when pressed and
  detonate (22 damage at the centre, 12 at the rim). Four of them in the chapter.
- **Doom** — the boss from the v0.4 slice, still in the 11,200 px regression level.
- **Painted parallax art** — the Queens sky/near layers scroll at different speeds over
  a tiled platform layer, with the supplied painted ledges.
- **HUD, pause, results, save** — health, coins, score, chapter clear flags, best
  score and time.
- **Chapter 1's cutscenes** — 16 opening beats and 3 closing beats, from the issue's own
  panels.

## Self-test

The headless bot runs the whole thing, starting from the title screen, and writes
screenshots plus a log:

```
Kestrel.exe --selftest out
```

Last run (`tests/dist-v05/selftest.log`, executed from the shipped `dist\Kestrel\`
with the working directory set elsewhere):

```
title rendered, art loaded: True
enemy art loaded: thug=True brute=True sentry=True doombot=True doom=True
painted backdrop loaded: True scene=queens

=== ACT 1: chapter 1, Queens rooftops ===
menu: Title index=0
chapter select: Chapters pick=0
after chapter 1 select: Cutscene beats=16 scene=queens
cold open: captions advanced=16 in 807 steps, final phase=Playing
chapter 1 cleared flag: True
cutscene panels: 16 / 16 load from art/story/c1/panels
level complete at step 2002 (after epilogue)
final phase: Complete
player x: 4082 / finish 4080
health: 100
kills: 12  coins: 47  score: 2547
enemies alive: 0
max simultaneous melee attackers: 2 (cap 2), sentry fire: 0 (cap 1)
doom alive: False
gate x=2600 open=True blocked=0.0s
doombot detonated at x=1171
doombot detonated at x=1948
doombot detonated at x=2083
gate 2600 opened: blocked 0.0s, still inside: none
doombot detonated at x=3136
doombots detonated: 4
act c1: PASS
chapter 1 cleared flag after run: True

=== ACT 2: v0.4 slice regression (11200px) ===
slice reloaded: length=11200px scene=city backdrop=False
level complete at step 3811
final phase: Complete
player x: 10852 / finish 10850
health: 100
kills: 38  coins: 159  score: 10326
enemies alive: 0
max simultaneous melee attackers: 2 (cap 2), sentry fire: 1 (cap 1)
doom alive: False
gate 3000 / 7150 / 9950 / 10280 all open, blocked 0.0 / 0.9 / 0.1 / 0.0 s
act v4: PASS

ACT 1 Queens: PASS
ACT 2 Slice: PASS
RESULT: PASS
```

Act 1 walks the real menus: title → chapter select → 16 captions → gameplay →
epilogue → results, and only passes when all 16 opening captions played, all 16 panels
loaded, the epilogue finished and the clear flag was written. Act 2 keeps the original
11,200 px level as a regression test so art, story or AI changes cannot silently break
it. All spawns die, no gate falls back on its timeout, and the attacker cap is measured,
not asserted.

`tests/story-v05/*.png` are frames captured during the run: the chapter select
(`02-chapters.png`), a Latveria caption (`04-caption.png`), the Queens caption
(`05-caption-queens.png`), the offer (`06-caption-offer.png`), the Doombot row
(`07-caption-doombots.png`), gameplay (`c1-04-play.png`), a lit fuse
(`c1-12-doombot-fuse.png`), the kinetic burst (`c1-10-special.png`) and the epilogue
(`c1-13-epilogue.png`). `tests/dist-v05/` is the same test run from the shipped exe.

Mouse input (left punch / right burst), the X jump key and hero flipping were checked by
hand in a live window; the bindings are read every frame and the punch box follows the
hero's facing.

## Not in this slice (honest list)

- No audio yet.
- Chapters 2 and 3 are not built: the trap rooms, the argument boss and its two endings
  are planned in `docs/challenges-of-doom-plan.md`. Their slots exist in the chapter
  select and are marked LOCKED.
- No branching dialogue. The caption system is linear; the choice UI belongs with
  chapter 3's argument, so it is not faked in here.
- The 12 trap props and 10 painted backgrounds are imported and loadable, but only the
  Queens pair is wired into a playable level so far.
- Enemies share one simple state machine (approach → wind-up → strike → recover); the
  boss adds a ranged state but no phase change.
- They do not flank or use the environment; the token queue is the only crowd control.
- No web-swinging or web shot — the supplied hero sheet has no web pose, so the hero
  fights on foot and the webbing stays in the cutscenes.
- No gamepad rumble, no remapping screen, no options menu, no save slots.

## Layout

```
kestrel/
  src/KestrelGame/        C# engine + game (Core, Entities, World, Render, Hud,
                          Level, Story, Backdrop, GameWindow, SelfTest, Program)
  art/frames/             hero frames + thug/ brute/ sentry/ doom/ doombot/ subfolders
  art/bg/                 painted parallax layers (queens, warehouse, roof, rooms, hell)
  art/props/              12 trap props sliced from the supplied prop sheet
  art/portraits/          mephisto.png
  art/story/c1/panels/    cutscene panels sliced from the issue (22 shots)
  art/source/             the supplied hero, enemy, boss, doom-chapter sheets + slice pack
  art/sheet/              slicing previews and manifests (hero + enemies)
  tools/slice_hero.py     hero sheet -> frames pipeline
  tools/slice_enemies.py  enemy/boss sheets -> frames pipeline
  tools/import_doom_assets.py  doombot sheet, props, backgrounds, portraits -> game files
  tools/extract_panels.py      comic pages -> cutscene panels (rebuilds art/story/c1)
  docs/chapter1-cutscenes.md   how the cutscene layer and panel crops work
  docs/challenges-of-doom-plan.md    the three-chapter adaptation plan
  tests/story-v05/        self-test evidence for v0.6 (menus, captions, both acts)
  tests/dist-v05/         the same v0.6 test run from the shipped exe, foreign cwd
  dist/Kestrel/           single-file build + art/ + README + screenshot
```

## Art pipeline

`py -3 tools/slice_hero.py` regenerates the hero frames from
`art/source/Pixel-Art Spider Hero Sprite Sheet.png`; `py -3 tools/slice_enemies.py`
regenerates the enemy and boss frames from the four supplied 8×8 sheets;
`py -3 tools/import_doom_assets.py` imports this chapter's pack: it flood-fills the
baked-in black backdrop off the Doombot sheet (the dark armour keeps its outlines),
slices its 8×6 grid with one shared scale, and writes 48 frames plus the 12 props,
10 backgrounds and the portrait.

The Doombot sheet has no alpha channel, so the importer keys it by filling from the
border instead of by colour — a threshold key would eat the armour. Each cell is
trimmed to its content and anchored feet-down on the 192×192 pivot (96,168).

The hero sheet is hand laid out, not a strict 8×8 grid (row 1 has 6 idle poses, the
special-move row contains one 305 px wide energy-burst cluster), so that tool segments
each animation row by transparent gutters. The enemy sheets are clean 8×8 grids
(sentry 8×4), so their tool crops equal cells, keeps the largest connected sprite as
the alignment reference, and applies one shared scale per character before anchoring
feet on y=168. `art/sheet/hero-frames.json` and `art/sheet/enemy-frames.json` record
the exact rows, cells, timing and scale used for every animation.

`py -3 tools/extract_panels.py` builds the cutscene layer. A shot is a named entry in
that file's `PICKS` table — page plus a box in page fractions — so a panel can be
re-cropped without touching the engine. It writes the curated crops to
`art/story/c1/panels/` and a labelled contact sheet to `art/story/c1/picks-sheet.png`.
The same tool also sweeps every page with a gutter XY-cut into
`art/story/c1/_auto/` (gitignored) for picking new shots. Add a beat in `Story.cs` with
the panel name, a caption, a hold time, a zoom and a focus point, and it is playable.

## Provenance

- The hero, thug, brute, sentry, Doom and Doombot sprite sheets, the 12 trap props, the
  10 background paintings and the Mephisto portrait in `art/source/` were supplied by
  the project owner, who states they hold the rights to them; Doom is the owner's own
  boss design.
- The cutscene panels in `art/story/c1/panels/` are crops of *Challenges of Doom:
  Spider-Man* #1 (Marvel; writer Al Ewing, artist David Messina, colours Rain Beredo,
  letters VC's Travis Lanham), from the copy supplied by the owner and used with their
  permission in this private repository. The captions beside them are written for this
  game and are not a reprint of the issue's script.
- Everything else here (engine, level, enemy behaviour, cutscene system, HUD, tools) is
  original work written for this project. No assets from the original mobile game are
  included.
