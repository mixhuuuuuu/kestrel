using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace Kestrel
{
    /// <summary>One caption card: a painted backdrop, a small speaker tag and the line.</summary>
    public sealed class StoryBeat
    {
        public readonly string Scene;
        public readonly string Speaker;
        public readonly string Text;
        public readonly float Hold;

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

        /// <summary>
        /// Chapter 1 cold open, in Doom's voice. Written for this game: paraphrases the
        /// situation from the book, it does not quote the published script.
        /// </summary>
        public static List<StoryBeat> Chapter1()
        {
            return new List<StoryBeat>
            {
                new StoryBeat("peter", "QUEENS", "The last quiet morning of the summer. A boy with a secret and a borrowed costume.", 3.4f),
                new StoryBeat("peter", "QUEENS", "An invitation arrives with no sender and no return address. A circus. Front row. Tonight.", 4.2f),
                new StoryBeat("peter", "QUEENS", "He goes anyway. That is the first mistake of the evening.", 3.4f),
                new StoryBeat("queens", "DOOM", "Latveria does not request an audience. It arranges one.", 3.8f),
                new StoryBeat("queens", "DOOM", "A circus is a stage. A stage is a place to show a kingdom what a king can do.", 4.4f),
                new StoryBeat("queens", "DOOM", "Come, spider. Show me what this century mistakes for a hero.", 4.2f),
                new StoryBeat("queens", "QUEENS", "The audience is waiting.", 3.0f),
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
        }
    }
}
