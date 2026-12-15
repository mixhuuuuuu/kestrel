# KESTREL → CHALLENGES OF DOOM — adaptation plan (v1 proposal, nothing built)

Status: **proposal for approval**. No code, level or art changes made.
Base: `kestrel/` C#/.NET 10 WinForms engine, v0.4 vertical slice (single EXE, 60 FPS,
keyboard + mouse + pad, self-test bot, 4 gates, Doom boss).

---

## 1. What the comic gives us, and what a game needs

The issue is **three encounters plus an epilogue**, and only one of them is a real fight:

| Comic beat | Playable translation |
|---|---|
| Chessboard / "a new piece" | Cold open: Latveria vignette (non-interactive), then Queens |
| The offer in the abandoned building | Chapter 1: tutorial + **refuse** → Doombot ambush → building blows |
| "A day later", the trap gallery | Chapter 2: **hazard gauntlet**, 4 trap rooms, wave fights |
| Third encounter: masks, the argument | Chapter 3: **argument boss** — survive + answer, not just punch |
| Latveria epilogue / Mephisto | Non-interactive stinger, sequel hook |

The comic is ~80% dialogue, so the design rule is: **keep the brawler core, make the talk a
mechanic.** Combat stays the same feel as v0.4 (3-hit chain, burst, dash, tokens); the new
content is presentation (captions/panels), hazards, and one conversational boss.

**Target:** 3 chapters, ~25–35 minutes, same single-EXE pipeline, no audio (same as now).

---

## 2. Chapter design

### Chapter 1 — "A Circus Act" (~8 min)
1. **Queens, Peter's room** (600 px interior). Walk/jump tutorial disguised as messing with the
   web-shooters: a target lamp, a web-ball prop (procedural blob + "TWIP" text, **no new sheet**,
   no web-swing), Aunt May calls up the stairs, one dialogue beat.
2. **Rooftop run** (~2,200 px, daylight Queens). Movement/jump/dash tutorial; the "calling
   Spider-Man" broadcast as a looping caption + screen hum. Ends at the abandoned building.
3. **The offer** (1,200 px, two interior floors). Doom is present and **invulnerable** — the
   player can punch him and nothing happens (that's the joke and the lesson). Dialogue choices:
   *join him* (gag ending, 3 lines, back to title) or *refuse*.
4. **Ambush.** 3 Doombots spawn; one faceplate opens on a 3-second countdown and detonates.
5. **Escape.** Building starts collapsing: falling debris, floor sections drop, 20-second
   dash-and-jump exit. Ends in the river, Spidey's "he blew up a building because I made a joke"
   caption over the wreck.

New mechanics: dialogue UI, invulnerable boss state, **Doombot**, collapse sequence.

### Chapter 2 — "A Comedy of Errors" (~10 min)
Re-skins and retunes the existing 11k city level into a compressed **6,000 px** trap course.
The four existing gate arenas become four trap rooms, so the gate code, spawn tables and
anti-softlock timeout all get reused.

| Room | Trap | Fight |
|---|---|---|
| 1 | Fingertip blasters (ceiling turrets, telegraphed) | 2 thugs + 1 brute |
| 2 | Electric floor (alternating live panels) | Doombot pair (suicide bots) |
| 3 | Magnetic gloves (pulls you toward the wall) + heat geysers | 2 sentries |
| 4 | Disintegrator sweep + **visual disruptor** (screen smear, input scramble 2 s) | wave of 4 + decoy gag |

- The **decoy gag** is a scripted 5-second beat: a homemade Spider-Man mannequin gets shredded by
  a turret while the real one watches. No new AI, no new art.
- **FF arrival** is a single static panel + silhouettes on a rooftop; they do not fight.
- Ends with detonation #2 and the escape-run mechanic reused from Chapter 1 (shorter, 12 s).

New mechanics: generic hazard volumes, turrets, pull, disruptor overlay, suicide bot AoE.

### Chapter 3 — "The Jester and the King" (~7 min)
One rooftop arena, ~1,400 px. Two phases, no waves.

- **Phase A — the grip.** Magic tentacles (procedural bezier curves, no art) hold you; a struggle
  meter. Punch in rhythm / dash on the beat to tear free. Doom talks the whole time. This is the
  comic's "nobody has ever broken free from the grip of—" moment.
- **Phase B — the argument.** Doom attacks (melee + energy shot, existing `doom` anims) while he
  asks four questions. You answer with dialogue choices; a **conviction meter** replaces the
  usual boss HP bar:
  - joking / self-deprecating answers → Doom "wins" the point, he armours up (damage resistance).
  - the true answers ("I do it because I have to", "what are you for?") → stagger him.
  - land all four truths and he stops: *"Begone. Our battle is over."* — mercy, then the epilogue.
  - run out of conviction → he ends it anyway, but the "king" wins: alternate ending card.
- Reuses Doom's existing `windup/strike/slam/shoot/hurt/down/victory` animations 1:1.

New mechanics: restraint/struggle, dialogue-driven boss meter, two endings.

### Epilogue — "The larger picture" (~90 s, non-interactive)
Latveria throne → journal voice-over → console smash → ritual circle → Hell, Mephisto demand →
"CONTINUED IN CHALLENGES OF DOOM: DOCTOR STRANGE". Rendered as comic panels (if supplied) or
in-engine silhouettes/geometry with letterbox and caption boxes. Skinnable: skip button always on.

---

## 3. Reuse vs. new

**Reuse as-is (no work):** engine loop, camera/shake, player + all 14 hero animations, thug /
brute / sentry / doom sheets, HUD, pickups, save, gate barriers, token AI, self-test harness,
publish pipeline.

**New art — user-supplied (preferred):**
- **Doombot** — optional. Recommended: generate from Doom's existing frames by **palette shift +
  a procedurally drawn faceplate**, because the comic's joke is that they look exactly like him.
  Zero new sheets needed.
- **Mephisto** — one large illustration for the final panel (or a silhouette with glowing eyes;
  ask).
- **Aunt May / civilian Peter** — only if they appear as sprites; otherwise the room scene is
  captions + an off-screen voice.
- **Comic panels** for cutscenes — the owner's call, since they supply the book.

**New art — not needed:** environments (existing procedural city toolkit + palette per chapter:
daylight Queens, industrial interior, rooftop dusk, red Hell gradient), traps (geometry + glow,
same style as the gate barriers), magic tentacles (bezier), web-ball (blob + text).

---

## 4. Engineering work (in build order)

| # | System | Why |
|---|---|---|
| 1 | **Story layer**: caption timeline, letterbox, panels, hold-to-advance, skip, speaker styling (Doom's captions in his voice) | every chapter needs it; data in a text file so script edits don't touch code |
| 2 | **Dialogue + choices** (keyboard / mouse / pad), chapter select + per-chapter save | Ch1 choice, Ch3 argument |
| 3 | **Doombot** enemy: Doom palette shift, 3 s faceplate countdown, suicide AoE, shove | Ch1 ambush, Ch2 room 2 |
| 4 | **Collapse sequence** director: debris, dropping floors, timed exit, camera | Ch1 + Ch2 endings |
| 5 | **Hazard system**: generic volumes, telegraph → active → cooldown; turrets, live floor, pull, geysers, sweep | Ch2 |
| 6 | **Screen effects**: disruptor smear/duplicate bands, input scramble, vignette, hit-stop | Ch2 trap 4, Ch3 mood |
| 7 | **Argument boss**: restraint struggle + conviction meter + 4-question state machine | Ch3 |
| 8 | **Epilogue player** (non-interactive cutscene chain) + credits card | ending |
| 9 | **Self-test v2**: one bot per chapter, PASS per chapter, screenshots at story beats, hazard-damage log | keep the "no fabricated results" rule |
| 10 | Packaging: 3-chapter build, README, dist swap, dist selftest | ship |

---

## 5. Milestones (each one leaves a playable build)

- **M0 — approve plan + art decisions** (this document).
- **M1 — story layer + chapter select + save.** Deliverable: cold open plays, skippable,
  screenshot. Self-test still passes the old level.
- **M2 — Chapter 1 complete.** Deliverable: room → rooftops → offer → ambush → escape.
- **M3 — Chapter 2 complete.** Deliverable: 4 trap rooms, decoy gag, detonation escape.
- **M4 — Chapter 3 + epilogue.** Deliverable: both endings reachable, epilogue plays.
- **M5 — polish + publish.** HUD/README/credits, dist build, dist selftest, manual smoke
  (mouse, pad, fullscreen, alt-tab).

---

## 6. Risks and what I would cut first

1. **Art dependency** is the only real blocker. Mitigation: every new visual has a procedural
   fallback, so the game is complete without a single new sheet; supplied art is a swap-in.
2. **Tone drift into a visual novel.** Rule: no cutscene over 45 s, every chapter opens with
   gameplay within 10 s, and the argument boss still throws punches.
3. **Chapter 2 becomes a generic obstacle course.** Mitigation: the traps are the comic's own
   list, and each room keeps a fight so the brawler core carries it.
4. **Scope.** If time is tight, cut in this order: epilogue panels → Ch2 room 4 (disruptor) →
   Ch1 rooftop run → Ch3 alternate ending. Never cut the argument boss; it's the point.
5. **Rights/provenance.** The book is Marvel's; the owner states they have permission. README
   will state exactly which art is owner-supplied and which is procedural, as it does today.

---

## 7. Decisions needed before M1

1. **Scope:** full 3 chapters (recommended, ~2× current content) or Chapter 1 polished as a
   vertical slice first?
2. **Art:** procedural placeholders now + your sheets later (recommended), or wait for the
   Doombot/Mephisto/panel art before starting?
3. **Cutscenes:** in-engine silhouettes/geometry (recommended, no dependency) or comic panels
   cropped from the issue?
4. **Voice:** Doom narrates in captions only (recommended), or do you want recorded lines later?
