# KESTREL — Chapter 1 vertical slice v0.5

A native Windows side-scrolling run-and-brawl built from scratch in C# / .NET 10
(WinForms + GDI+). One playable chapter, one hero, four enemy types, a boss, painted
parallax rooftops. No emulator, no browser wrapper, no game-engine runtime.

![gameplay](tests/story-v05/c1-04-play.png)

## Run it

`Kestrel.exe` — self-contained (the .NET runtime is baked in).
Keep the `art\` folder next to the exe; character frames, backgrounds, props and
portraits all load from there.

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

Menus: Enter / pad A to confirm, Esc / pad B to back out. The hero now faces the way
you move, and punches auto-face the nearest enemy within reach so a hit never fires
backwards.

## Story layer

The title screen now opens **CHAPTERS** — a three-slot chapter select (I is playable,
II and III are marked LOCKED). Picking Chapter I runs a cold open over the painted
Peter room and the Queens rooftops: seven caption cards in Doom's voice, typewriter
reveal, letterboxed, with the first press finishing a line and the second advancing.
Esc skips the whole scene.

Chapter clear state is saved per chapter in `%APPDATA%\Kestrel\save.txt`
(`chapter0=1`), so the select screen reads CLEARED after you finish the rooftops,
even after a restart. The narration is an adaptation written for this game, not text
lifted from the comic.

## What is in this slice

- **Chapter 1 opens on the Queens rooftops** — 4,200 px of painted parallax daylight
  (sky layer, near rooftop layer, foreground haze), three brick ledges and one lock-down
  gate. This is the run the game starts on.
- **Doombots**, the armoured duplicates: heavy telegraphed strikes, and a lit 3-second
  fuse once they take a solid hit or get within grabbing range of you. The blast hurts
  if you stay close; the frame-by-frame countdown and the empty cloak are straight from
  the supplied sheet. Hitting one is a decision, not a free kill.
- **Run / jump / land** with coyote time and jump buffering.
- **Three-hit punch chain** (jab, cross, heavy) with queued chaining and combo scoring.
- **Kinetic burst** radial attack and **dash** with invulnerability frames and after-images.
- **Three enemy types, all sprite-animated**: thugs (fast, light), brutes (armoured,
  heavy wind-up) and sentries (hovering, fire projectiles).
- **Attack tokens — enemies no longer dogpile you.** At most two melee enemies may
  commit to an attack at once and only one sentry may fire; the rest hold a short
  distance back and step in when a slot frees. The self-test measures the real maximum
  every frame.
- **Sentries fly at a fixed, reachable height** (~100 px above the ground), strafe to
  keep a firing lane, and telegraph their shot. A standing punch reaches them; jumping
  makes it comfortable.
- **Doom**, a boss with his own sprite sheet: melee reach, knockback resistance and a
  long-range energy shot, plus a dedicated boss health bar. His arena barrier closes
  *behind* you, so he can never be locked out of reach.
- **Four lock-down gates**: orange barriers that hold you in a small arena until every
  enemy inside is down, with a 15 s anti-softlock timeout (not used by the boss gate).
  Chapter 1 reuses the same gate at x=2600.
- **Medkits** before each arena, and one dropped when Doom goes down.
- Coins, score, combo counter, best-score save, health bar, pause menu, complete and
  game-over screens, victory pose.
- The regression level stays 11,200 px long with 38 spawns, 15 platforms and 4 gates
  (~64 s per run); chapter 1 is 4,200 px with 12 spawns and 1 gate (~31 s).

## Verified status

The headless self-test runs a scripted bot through the whole level, starting from the
title screen, and writes screenshots plus a log:

```
Kestrel.exe --selftest out
```

Last run (`tests/story-v05/selftest.log`) plays two acts in one process, starting with
the title screen, chapter select and the cold open:

```
=== ACT 1: chapter 1, Queens rooftops ===
painted backdrop loaded: True scene=queens
enemy art loaded: thug=True brute=True sentry=True doombot=True doom=True
chapter select: Chapters pick=0
after chapter 1 select: Cutscene beats=7 scene=queens
cold open: captions advanced=7 in 339 steps, final phase=Playing
level complete at step 1849
player x: 4082 / finish 4080
health: 100   kills: 12   coins: 47   score: 2547
enemies alive: 0
max simultaneous melee attackers: 2 (cap 2), sentry fire: 0 (cap 1)
gate x=2600 open=True blocked=0.0s
doombot detonated at x=1171 / 1948 / 2083 / 3136  (4 total)
chapter 1 cleared flag after run: True
ACT 1 Queens: PASS

=== ACT 2: v0.4 slice regression (11200px) ===
level complete at step 3811
health: 100   kills: 38   coins: 159   score: 10326
enemies alive: 0
max simultaneous melee attackers: 2 (cap 2), sentry fire: 1 (cap 1)
doom alive: False
gate 3000 / 7150 / 9950 / 10280 all open, blocked 0.0 / 0.9 / 0.1 / 0.0 s
ACT 2 Slice: PASS

RESULT: PASS
```

Act 1 walks the real menus: title → chapter select → cold open → seven captions →
gameplay → complete, and only counts as a pass when all seven captions played and the
clear flag was written. Act 2 keeps the original 11,200 px level as a regression test
so art, story or AI changes cannot silently break it. All spawns die, no gate falls
back on its timeout, and the attacker cap is measured, not asserted.

`tests/story-v05/*.png` are frames captured during the run: the chapter select
(`02-chapters.png`), the Peter-room cold open (`04-caption.png`), the Queens caption
card (`05-caption-queens.png`), the rooftops (`c1-02-play.png`), a lit fuse
(`c1-12-doombot-fuse.png`) and the kinetic burst (`c1-10-special.png`).
`tests/dist-v05/selftest.log` is the same test executed from the shipped
`dist\Kestrel\Kestrel.exe` with the working directory set elsewhere, which verifies the
art and the painted backdrops resolve from the shipped `art\` folder.

Mouse input (left punch / right burst), the X jump key and hero flipping were checked
by hand in a live window; the bindings are read every frame and the punch box follows
the hero's facing.

## Not in this slice (honest list)

- No audio yet.
- Chapters 2 and 3 are not built: the trap rooms, the argument boss and its two
  endings are planned in `docs/challenges-of-doom-plan.md`. Their slots exist in the
  chapter select and are marked LOCKED.
- No branching dialogue yet. The caption system is linear; the choice UI belongs with
  chapter 3's argument, so it has not been faked in for chapter 1.
- The 12 trap props and 10 painted backgrounds are imported and loadable, but only the
  Queens pair and the Peter-room card are wired into a scene so far.
- Enemies share one simple state machine (approach → wind-up → strike → recover); the
  boss adds a ranged state but no phase change.
- They do not flank or use the environment; the token queue is the only crowd control.
- No web-swinging or web shot — the supplied hero sheet has no web pose, and the
  owner chose to skip a web animation for now.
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
  art/source/             the supplied hero, enemy, boss, doom-chapter sheets + slice pack
  art/sheet/              slicing previews and manifests (hero + enemies)
  tools/slice_hero.py     hero sheet -> frames pipeline
  tools/slice_enemies.py  enemy/boss sheets -> frames pipeline
  tools/import_doom_assets.py  doombot sheet, props, backgrounds, portraits -> game files
  docs/enemy-art-prompts.md    the sheet prompts used for the enemy art
  docs/art-request-doom-chapters.md  the prompts for this chapter art pack
  docs/challenges-of-doom-plan.md    the three-chapter adaptation plan
  tests/story-v05/        self-test evidence for v0.5 (menus, captions, both acts)
  tests/dist-v05/         the same v0.5 test run from the shipped exe, foreign cwd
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

> The hero, thug, brute, sentry, Doom and Doombot sprite sheets, the 12 trap props, the
> 10 background paintings and the Mephisto portrait in `art/source/` were supplied by the
> project owner, who states they hold the rights to them; Doom is the owner's own boss
> design. Everything else here (engine, level, enemies' behaviour, HUD, tools) is
> original work written for this project. No assets from the original mobile game are
> included.
