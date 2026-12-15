using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace Kestrel
{
    /// <summary>A sprite placed in a cutscene: hero, Doom, Doombot and friends.</summary>
    public sealed class StageActor
    {
        public string Kind = "hero";     // hero, doom, doombot, thug, brute, sentry
        public string Anim = "idle";
        public float X = 640f;           // screen x, 1280x720 space
        public float Y = 600f;           // feet line
        public float Scale = 2f;
        public bool Flip;
        public float Alpha = 1f;
        public int Frame = -1;           // -1 = animate
        public float Phase;              // seconds of animation offset
    }

    /// <summary>
    /// One caption card: a painted backdrop, a small speaker tag and the line.
    /// </summary>
    public sealed class StoryBeat
    {
        public readonly string Scene;
        public readonly string Speaker;
        public readonly string Text;
        public readonly float Hold;

        // optional staging: sprites placed in the painted room, with a slow camera move
        public System.Collections.Generic.List<StageActor> Actors;
        public float ZoomFrom = 1f, ZoomTo = 1.04f;
        public float PanFrom, PanTo;      // horizontal camera drift in pixels

        /// <summary>Panel drawn full-bleed behind the caption. Null means use the painted scene.</summary>
        public string Panel;
        /// <summary>Which part of the panel survives the 16:9 crop (0 = left/top, 1 = right/bottom).</summary>
        public float FocusX = 0.5f, FocusY = 0.5f;

        public StoryBeat(string scene, string speaker, string text, float hold)
        {
            Scene = scene;
            Speaker = speaker;
            Text = text;
            Hold = hold;
        }
    }

    /// <summary>
    /// Runs a caption sequence: typewriter reveal, advance on confirm (or click),
    /// automatic advance after the hold time, back to skip the whole thing.
    /// </summary>
    public sealed class StoryPlayer
    {
        public readonly List<StoryBeat> Beats;
        public int Index;
        public float T;
        public float Reveal;
        public float Letterbox;
        public bool Done;
        public int Seen;

        public StoryPlayer(List<StoryBeat> beats) { Beats = beats; }

        public StoryBeat Current { get { return Index < Beats.Count ? Beats[Index] : null; } }

        const float RevealRate = 0.026f;   // seconds per character (~38 cps)

        public void Update(float dt, bool next, bool skip)
        {
            Letterbox = Math.Min(1f, Letterbox + dt * 4f);
            if (Done || Beats.Count == 0) { Done = true; return; }
            if (skip) { Done = true; return; }

            var b = Current;
            T += dt;
            if (Reveal < b.Text.Length) Reveal = Math.Min(b.Text.Length, Reveal + dt / RevealRate);

            bool complete = Reveal >= b.Text.Length;
            if (next)
            {
                if (!complete) Reveal = b.Text.Length;   // first press finishes the line
                else Advance();
                return;
            }
            if (complete && T > b.Hold + b.Text.Length * RevealRate) Advance();
        }

        void Advance()
        {
            Seen++;
            Index++;
            T = 0f;
            Reveal = 0f;
            if (Index >= Beats.Count) Done = true;
        }

        static StoryBeat Beat(string panel, string speaker, string text, float hold,
            float zoomFrom, float zoomTo, float fx, float fy)
        {
            return new StoryBeat("panel", speaker, text, hold)
            {
                Panel = panel, ZoomFrom = zoomFrom, ZoomTo = zoomTo, FocusX = fx, FocusY = fy
            };
        }

        /// <summary>
        /// Chapter 1 cold open: sixteen beats cut from the issue's own pages, narrated by
        /// Doom. The captions are written for this game - they follow the scene, they do
        /// not reprint the comic's lettering.
        /// </summary>
        public static List<StoryBeat> Chapter1()
        {
            return new List<StoryBeat>
            {
                Beat("latveria-hall", "LATVERIA",
                    "Years ago, in a stone hall that has never known a warm season, a king sits down to a chess problem.",
                    4.4f, 1.00f, 1.05f, 0.50f, 0.35f),
                Beat("doom-board", "DOOM",
                    "Four pieces on the far side of the board. Richards and his family. They vex Doom. That will not last.",
                    4.8f, 1.02f, 1.09f, 0.50f, 0.30f),
                Beat("news-masthead", "DOOM",
                    "A fifth piece, printed on every front page of that city. A masked man the papers cannot decide about.",
                    4.8f, 1.00f, 1.05f, 0.50f, 0.50f),
                Beat("peter-unmasked", "QUEENS",
                    "An ocean away a boy takes his mask off because his aunt calls him by name. The mask is not the boy. Doom has not learned that yet.",
                    5.0f, 1.00f, 1.06f, 0.50f, 0.06f),
                Beat("peter-room", "PETER",
                    "The lamp is broken, the rent is late, and the glue in his web-shooters is drying faster than he can spend it.",
                    4.4f, 1.04f, 1.00f, 0.50f, 0.50f),
                Beat("krash", "PETER",
                    "Every hero carries one small accident he should have seen coming.",
                    3.6f, 1.00f, 1.07f, 0.50f, 0.10f),
                Beat("may-calls", "AUNT MAY",
                    "A voice from the stairs, and a boy who has learned to lie quickly and well.",
                    3.8f, 1.03f, 1.00f, 0.50f, 0.14f),
                Beat("roof-run", "PETER",
                    "Out the window, down the fire escape, up. The rooftops are where the lying stops.",
                    3.8f, 1.00f, 1.05f, 0.50f, 0.35f),
                Beat("bridge-call", "DOOM",
                    "Then a signal, keyed to something behind his eyes. Doom does not shout. Doom broadcasts.",
                    4.4f, 1.04f, 1.00f, 0.50f, 0.50f),
                Beat("broadcast-wall", "BROADCAST",
                    "Calling Spider-Man, painted across a wall like an invitation with his name already on it.",
                    4.2f, 1.00f, 1.06f, 0.50f, 0.35f),
                Beat("hanging", "DOOM",
                    "Anyone who answers can be found. Anyone who can be found can be followed home. Doom's patience is a machine that does not tire.",
                    5.2f, 1.02f, 1.08f, 0.50f, 0.30f),
                Beat("the-hang", "DOOM",
                    "The offer: power, a place at the table, and a speech Doom does not mean. The boy listens anyway.",
                    4.8f, 1.00f, 1.05f, 0.50f, 0.45f),
                Beat("web-splash", "SPIDER-MAN",
                    "The boy says no. Not with a speech. With his hands, and a great deal of webbing.",
                    4.0f, 1.00f, 1.06f, 0.50f, 0.50f),
                Beat("doom-webbed", "DOOM",
                    "Pinned to a wall and still amused. Let him have this one. Doom did not come here to win a fight.",
                    4.6f, 1.03f, 1.00f, 0.45f, 0.50f),
                Beat("doombot-row", "DOOM",
                    "Behind the door, an army that wears his face and never asks why.",
                    4.2f, 1.00f, 1.08f, 0.50f, 0.45f),
                Beat("countdown", "DOOM",
                    "The nearest faceplate opens and begins to count. Doom does not stay to watch the number reach zero.",
                    4.8f, 1.00f, 1.07f, 0.50f, 0.50f),
            };
        }

        /// <summary>Chapter 1 epilogue, played when the rooftops run is cleared.</summary>
        public static List<StoryBeat> Chapter1Outro()
        {
            return new List<StoryBeat>
            {
                Beat("boom", "DOOM",
                    "The building comes down behind him. He hits the river, and for a moment nothing follows.",
                    4.4f, 1.06f, 1.00f, 0.30f, 0.12f),
                Beat("aftermath", "DOOM",
                    "He did not truly fear Doom before. That has been corrected.",
                    4.2f, 1.00f, 1.05f, 0.30f, 0.24f),
                Beat("latveria-hall", "DOOM",
                    "A circus act concludes. Doom has a larger appointment to keep.",
                    4.6f, 1.00f, 1.04f, 0.50f, 0.35f),
            };
        }
    }

    /// <summary>Loads the painted cutscene backdrops straight from art/bg.</summary>
    public static class StoryArt
    {
        static readonly Dictionary<string, Bitmap> cache = new Dictionary<string, Bitmap>();

        public static Bitmap Get(string file)
        {
            if (string.IsNullOrEmpty(file)) return null;
            Bitmap bmp;
            if (cache.TryGetValue(file, out bmp)) return bmp;
            foreach (var dir in Dirs())
            {
                try
                {
                    string p = Path.Combine(dir, file + ".png");
                    if (!File.Exists(p)) continue;
                    bmp = new Bitmap(p);
                    cache[file] = bmp;
                    return bmp;
                }
                catch { }
            }
            cache[file] = null;
            return null;
        }

        static IEnumerable<string> Dirs()
        {
            yield return Path.Combine(AppContext.BaseDirectory, "art", "bg");
            yield return Path.Combine(Environment.CurrentDirectory, "art", "bg");
            yield return Path.Combine(Environment.CurrentDirectory, "kestrel", "art", "bg");
            yield return Path.Combine(AppContext.BaseDirectory, "art", "story", "c1", "panels");
            yield return Path.Combine(Environment.CurrentDirectory, "art", "story", "c1", "panels");
            yield return Path.Combine(Environment.CurrentDirectory, "kestrel", "art", "story", "c1", "panels");
        }
    }
}
