# Chapter 1 cutscenes — how they are built

Chapter I ships a 16-beat cold open and a 3-beat epilogue. Both are drawn from the
panels of the owner-supplied issue, cropped and re-framed for a 1280 × 720 screen.

There is no video and no runtime video decode: a beat is one panel plus a camera move,
a caption card and a hold time.

---

## The beat model

`StoryBeat` (`src/KestrelGame/Story.cs`) is the whole format:

| Field | Meaning |
|---|---|
| `Panel` | file name under `art/story/c1/panels`, e.g. `the-hang` |
| `Speaker` | the small gold tag on the card: `DOOM`, `QUEENS`, `AUNT MAY`, `BROADCAST` |
| `Text` | caption, written for this game |
| `Hold` | seconds the finished line is held before it auto-advances |
| `ZoomFrom` / `ZoomTo` | slow push across the panel |
| `FocusX` / `FocusY` | which part of the panel survives the 16:9 crop (0 = left/top) |

`StoryPlayer` drives it: typewriter at ~38 characters per second, first confirm press
finishes the line, second advances, auto-advance after the hold, Esc ends the sequence.
Keyboard Enter/Space, left mouse click and pad A are all wired to confirm.

`StoryPlayer.Chapter1()` returns the 16 opening beats; `Chapter1Outro()` returns the
3 that play when the rooftops run is cleared. `World.FinishRun()` starts the epilogue,
and `StoryReturnsToComplete` sends the player to the results card when it finishes
instead of back into gameplay.

---

## Panel presentation

`Hud.DrawCutscene` does two things per beat:

1. **Ambient fill** — a two-stage-downscaled copy of the same panel is drawn to cover
   the frame, then dimmed. Portrait panels therefore sit on a wash of their own colours
   instead of leaving hard black bars.
2. **The panel itself** — contained in the frame (`min(1280/w, 720/h) * zoom`). Panels
   wider than 16:9 fill the frame and `FocusX/FocusY` pick the surviving slice; taller
   panels are centred sharp and only crop once the zoom passes 1.0.

On top of that: a 2 px edge, a bottom scrim under the caption card, a top scrim under
the chapter tag, then the letterbox bars animated in over 0.25 s.

Captions are never printed over the panel's speech balloons on purpose — the balloons
are part of the scan, and the card is deliberately a heavy dark slab so the two layers
stay separable.

---

## Rebuilding the panels

```
py -3 tools/extract_panels.py            # curated picks + auto sweep
py -3 tools/extract_panels.py --picks-only
py -3 tools/extract_panels.py --auto-only
```

* `PICKS` in the tool is the shot list: `(name, page, (x0, y0, x1, y1))` in **page
  fractions**, so a crop is reproducible and re-tunable without touching C#.
* Curated crops land in `art/story/c1/panels/<name>.png`, plus `index.txt` with pixel
  sizes (useful when choosing a focus point) and `picks-sheet.png`, a labelled contact
  sheet for reviewing the whole set at a glance.
* The auto sweep cuts every page on its white gutters into `art/story/c1/_auto/`
  (gitignored) and is the pool you pick new shots from.
* `trim_white` shaves page margin off each curated crop (max 6 % a side), which is what
  keeps bright scan edges out of the frame.

The source pages live in `comic/` at the repository root and are not tracked — the
panels are the only thing that ships.

---

## Adding a beat

1. Find the panel: run the auto sweep, look at `art/story/c1/_auto/` (or
   `picks-sheet.png` for what is already curated).
2. Add a `PICKS` line with a page-relative box, re-run with `--picks-only`.
3. Add a `Beat(...)` entry in `Story.cs`, in story order, with a caption and a hold.
4. `dotnet build`, then `Kestrel.exe --selftest out` — the test fails if any beat's
   panel does not load, so a typo cannot ship silently.

---

## The shots currently used

| # | Panel | Beat |
|---|---|---|
| 1 | `latveria-hall` | Latveria, years ago; a king sits down to a chess problem |
| 2 | `doom-board` | Four pieces on the far side of the board |
| 3 | `news-masthead` | A fifth piece, printed on every front page |
| 4 | `peter-unmasked` | An ocean away, a boy takes his mask off |
| 5 | `peter-room` | Broken lamp, late rent, drying glue |
| 6 | `krash` | The small accident he should have seen coming |
| 7 | `may-calls` | A voice from the stairs, and a boy who lies quickly |
| 8 | `roof-run` | Out the window; the rooftops are where the lying stops |
| 9 | `bridge-call` | A signal keyed to something behind his eyes |
| 10 | `broadcast-wall` | An invitation with his name already on it |
| 11 | `hanging` | Anyone who answers can be followed home |
| 12 | `the-hang` | The offer: power, a place at the table, a speech he does not mean |
| 13 | `web-splash` | The refusal, with his hands and a great deal of webbing |
| 14 | `doom-webbed` | Pinned to a wall and still amused |
| 15 | `doombot-row` | An army that wears his face and never asks why |
| 16 | `countdown` | The faceplate opens and begins to count |
| E1 | `boom` | The building comes down behind him |
| E2 | `aftermath` | He did not truly fear Doom before |
| E3 | `latveria-hall` | A circus act concludes; a larger appointment to keep |

Unused but curated, ready for chapter 2's gallery beat: `doom-offer`, `doom-laugh`,
`spidey-bots`, `mask-close`.

---

## Provenance

The panels are crops of *Challenges of Doom: Spider-Man* #1 (Marvel; Al Ewing, David
Messina, Rain Beredo, VC's Travis Lanham), from the copy the owner supplied, used with
their permission in this private repository. The captions are original writing for this
game — they follow the scene, they do not reprint the issue's script. If this
repository is ever made public, the panels must be removed or replaced with the
original stills described in the earlier asset brief.
