# KESTREL — vertical slice v0.4

A native Windows side-scrolling run-and-brawl built from scratch in C# / .NET 10
(WinForms + GDI+). One level, one hero, three enemy types, a boss, four lock-down
arenas. No emulator, no browser wrapper, no game-engine runtime.

![gameplay](tests/run-v09/11-doom.png)

## Run it

`Kestrel.exe` — self-contained (the .NET runtime is baked in).
Keep the `art\frames\` folder next to the exe; all character frames load from there.

## Controls

| Action | Keyboard | Mouse | Xbox pad |
|---|---|---|---|
| Move | A / D or arrows | — | left stick / d-pad |
| Jump | Space / W / Up / X | — | A |
| Punch (chains 3 hits) | J / Z | left click | X |
| Kinetic burst (7 s cooldown) | K / C | right click | B |
| Dash (i-frames, 1.1 s cooldown) | L / Shift | — | Y |
| Pause | Esc / P | — | Start |
| Fullscreen | F11 | — | — |
| Screenshot (PNG, screenshots folder) | F12 | — | — |

Menus: Enter / pad A to confirm, Esc / pad B to back out. The hero now faces the way
you move, and punches auto-face the nearest enemy within reach so a hit never fires
backwards.

## What is in this slice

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
- **Medkits** before each arena, and one dropped when Doom goes down.
- Coins, score, combo counter, best-score save, health bar, pause menu, complete and
  game-over screens, victory pose.
- Level is 11,200 px long with 38 spawns, 15 platforms and 4 gates (~64 s per run).

## Verified status

The headless self-test runs a scripted bot through the whole level, starting from the
title screen, and writes screenshots plus a log:

```
Kestrel.exe --selftest out
```

Last run (`tests/run-v09/selftest.log`):

```
title rendered, art loaded: True
enemy art loaded: thug=True brute=True sentry=True doom=True
level complete at step 3811 (63.5 s)
health: 100   kills: 38   coins: 159   score: 10326
enemies alive: 0
max simultaneous melee attackers: 2 (cap 2), sentry fire: 1 (cap 1)
doom alive: False
gate 3000 open=True (blocked 0.0 s)
gate 7150 open=True (blocked 0.9 s)
gate 9950 open=True (blocked 0.1 s)
gate 10280 open=True (blocked 0.0 s, Doom arena)
RESULT: PASS
```

All 38 spawns die, no gate falls back on its timeout, and the attacker cap is measured,
not asserted. `tests/run-v09/*.png` are frames captured during that run, including the
kinetic burst (`10-special.png`) and the Doom arena (`11-doom.png`).
`tests/dist-final/selftest.log` is the same test executed from the shipped
`dist\Kestrel\Kestrel.exe` with the working directory set elsewhere, which verifies the
art resolves from the shipped `art\frames` folder.

Mouse input (left punch / right burst), the X jump key and hero flipping were also
checked by hand in a live window: see `tests/input-smoke/`.

## Not in this slice (honest list)

- No audio yet.
- One level, one playable character, no story or cutscenes.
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
                          Level, GameWindow, SelfTest, Program)
  art/frames/             hero frames + thug/ brute/ sentry/ doom/ subfolders
  art/source/             the supplied hero, enemy and boss sheets + slice pack
  art/sheet/              slicing previews and manifests (hero + enemies)
  tools/slice_hero.py     hero sheet -> frames pipeline
  tools/slice_enemies.py  enemy/boss sheets -> frames pipeline
  docs/enemy-art-prompts.md  the sheet prompts used for the enemy art
  tests/run-v09/          self-test evidence (log + screenshots)
  tests/input-smoke/      live-window screenshots of jump, punch and burst
  tests/dist-final/       the same test run from the shipped build
  dist/Kestrel/           single-file build + art/frames + README
```

## Art pipeline

`py -3 tools/slice_hero.py` regenerates the hero frames from
`art/source/Pixel-Art Spider Hero Sprite Sheet.png`; `py -3 tools/slice_enemies.py`
regenerates the enemy and boss frames from the four supplied 8×8 sheets.

The hero sheet is hand laid out, not a strict 8×8 grid (row 1 has 6 idle poses, the
special-move row contains one 305 px wide energy-burst cluster), so that tool segments
each animation row by transparent gutters. The enemy sheets are clean 8×8 grids
(sentry 8×4), so their tool crops equal cells, keeps the largest connected sprite as
the alignment reference, and applies one shared scale per character before anchoring
feet on y=168. `art/sheet/hero-frames.json` and `art/sheet/enemy-frames.json` record
the exact rows, cells, timing and scale used for every animation.

> The hero, thug, brute, sentry and Doom sprite sheets in `art/source/` were supplied
> by the project owner, who states they hold the rights to them; Doom is the owner's
> own boss design. Everything else here (engine, level, enemies' behaviour, HUD,
> tools) is original work written for this project. No assets from the original
> mobile game are included.
