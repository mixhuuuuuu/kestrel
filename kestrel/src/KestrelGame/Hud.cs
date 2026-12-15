using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Kestrel
{
    public sealed partial class World
    {
        static void Text(Graphics g, string s, Font f, Color c, float x, float y)
        {
            using (var b = new SolidBrush(c))
                g.DrawString(s, f, b, x, y);
        }

        static void TextC(Graphics g, string s, Font f, Color c, float cx, float y)
        {
            var sz = g.MeasureString(s, f);
            using (var b = new SolidBrush(c))
                g.DrawString(s, f, b, cx - sz.Width / 2f, y);
        }

        static void TextR(Graphics g, string s, Font f, Color c, float right, float y)
        {
            var sz = g.MeasureString(s, f);
            using (var b = new SolidBrush(c))
                g.DrawString(s, f, b, right - sz.Width, y);
        }

        void DrawHud(Graphics g)
        {
            float hp = Player.Health / (float)Player.MaxHealth;
            bool low = hp <= 0.3f;
            float pulse = 0.6f + 0.4f * (float)Math.Sin(Time * 9f);

            using (var b = new SolidBrush(Color.FromArgb(170, 6, 10, 14)))
                g.FillRectangle(b, 26f, 22f, 304f, 24f);

            Color hpColor = low
                ? Color.FromArgb((int)(180 + 60 * pulse), 210, 70, 55)
                : hp > 0.55f ? Color.FromArgb(255, 30, 150, 170) : Color.FromArgb(255, 212, 152, 60);

            using (var b = new SolidBrush(hpColor))
                g.FillRectangle(b, 28f, 24f, 300f * Util.Clamp01(hp), 20f);
            using (var b = new SolidBrush(Color.FromArgb(110, 210, 245, 250)))
                g.FillRectangle(b, 28f, 24f, 300f * Util.Clamp01(hp), 5f);

            using (var p = new Pen(Color.FromArgb(90, 6, 10, 14), 1f))
                for (int i = 1; i < 4; i++)
                    g.DrawLine(p, 28f + i * 75f, 26f, 28f + i * 75f, 42f);

            using (var p = new Pen(Color.FromArgb(210, 170, 220, 230), 1f))
                g.DrawRectangle(p, 26f, 22f, 304f, 24f);

            Text(g, "HP " + Player.Health, fMono, Color.FromArgb(235, 8, 14, 18), 34f, 27f);

            using (var b = new SolidBrush(Color.FromArgb(255, 242, 180, 60)))
                g.FillEllipse(b, 30f, 58f, 16f, 16f);
            using (var b = new SolidBrush(Color.FromArgb(255, 255, 230, 160)))
                g.FillEllipse(b, 34f, 61f, 5f, 5f);
            Text(g, Coins.ToString(), fMono, Bone, 54f, 55f);

            TextR(g, "SCORE " + Score.ToString("000000"), fMono, Bone, 1252f, 24f);
            TextR(g, "KILLS " + Kills, fMono, Color.FromArgb(200, 200, 220, 225), 1252f, 50f);

            float prog = Util.Clamp01(Player.X / Level.FinishX);
            using (var b = new SolidBrush(Color.FromArgb(140, 6, 10, 14)))
                g.FillRectangle(b, 440f, 30f, 400f, 10f);
            using (var b = new SolidBrush(Color.FromArgb(220, 242, 166, 51)))
                g.FillRectangle(b, 440f, 30f, 400f * prog, 10f);
            using (var b = new SolidBrush(Color.FromArgb(255, 232, 226, 210)))
                g.FillEllipse(b, 440f + 400f * prog - 5f, 25f, 10f, 10f);
            using (var p = new Pen(Color.FromArgb(160, 150, 220, 230), 1f))
                g.DrawRectangle(p, 440f, 30f, 400f, 10f);

            float spec = 1f - Util.Clamp01(Player.SpecialCd / 7f);
            bool ready = Player.SpecialCd <= 0f;
            using (var b = new SolidBrush(Color.FromArgb(140, 6, 10, 14)))
                g.FillRectangle(b, 28f, 660f, 220f, 14f);
            using (var b = new SolidBrush(ready
                ? Color.FromArgb(220 + (int)(35 * Math.Sin(Time * 8f)), 242, 166, 51)
                : Color.FromArgb(200, 120, 86, 30)))
                g.FillRectangle(b, 28f, 660f, 220f * spec, 14f);
            Text(g, ready ? "KINETIC BURST — READY" : "KINETIC BURST", fMono,
                ready ? Bone : Color.FromArgb(170, 220, 220, 210), 30f, 638f);

            float dash = 1f - Util.Clamp01(Player.DashCd / 1.1f);
            using (var b = new SolidBrush(Color.FromArgb(140, 6, 10, 14)))
                g.FillRectangle(b, 28f, 684f, 140f, 10f);
            using (var b = new SolidBrush(Color.FromArgb(200, 90, 190, 205)))
                g.FillRectangle(b, 28f, 684f, 140f * dash, 10f);
            Text(g, "DASH", fMono, Color.FromArgb(170, 220, 230, 235), 176f, 676f);

            if (Combo > 1)
            {
                float a = Util.Clamp01(ComboT / 2.2f);
                int alpha = (int)(255 * Math.Min(1f, a * 1.6f));
                TextC(g, "x" + Combo, fBig, Color.FromArgb(alpha, 242, 166, 51), 640f, 150f);
                TextC(g, "COMBO", fSmall, Color.FromArgb((int)(alpha * 0.7f), 232, 226, 210), 640f, 200f);
            }

            Enemy boss = null;
            foreach (var e in Enemies)
                if (e.Type == EnemyType.Doom && e.Active && !e.Dead) { boss = e; break; }
            if (boss != null)
            {
                float bw = 520f, bx = 380f, by = 76f;
                TextC(g, "DOOM", fMono, Color.FromArgb(240, 236, 214, 200), 640f, by - 24f);
                using (var b = new SolidBrush(Color.FromArgb(195, 8, 10, 14)))
                    g.FillRectangle(b, bx, by, bw, 16f);
                using (var b = new SolidBrush(Color.FromArgb(240, 196, 56, 64)))
                    g.FillRectangle(b, bx + 2f, by + 2f, (bw - 4f) * (boss.Health / (float)boss.MaxHealth), 12f);
                using (var p = new Pen(Color.FromArgb(210, 240, 214, 200), 1.5f))
                    g.DrawRectangle(p, bx, by, bw, 16f);
            }

            if (Elapsed < 9f)
            {
                int a = (int)(200 * Util.Clamp01((9f - Elapsed) / 2f));
                TextC(g, "A/D move   SPACE/X jump   J or LMB punch   K or RMB burst   L dash   ESC pause",
                    fSmall, Color.FromArgb(a, 232, 226, 210), 640f, 690f);
            }
        }

        void DrawTitleScene(Graphics g)
        {
            using (var b = new SolidBrush(Color.FromArgb(110, 4, 8, 12)))
                g.FillRectangle(b, 0, 0, 1280, 720);

            float ground = 640f;
            using (var b = new SolidBrush(Color.FromArgb(255, 9, 14, 19)))
                g.FillRectangle(b, 0, ground, 1280, 720 - ground);
            using (var p = new Pen(Teal, 3f))
                g.DrawLine(p, 0, ground, 1280, ground);

            using (var b = new SolidBrush(Color.FromArgb(50, 242, 166, 51)))
                g.FillEllipse(b, 760f, 420f, 480f, 260f);

            Art.Draw(g, "idle", Art.FrameIndex("idle", Time), 980f, ground + 4f, 3.0f, false);

            Text(g, "KESTREL", fHuge, Bone, 96f, 118f);
            using (var b = new SolidBrush(Amber))
                g.FillRectangle(b, 100f, 254f, 360f, 6f);
            Text(g, "A SIDE-SCROLLING RUN-AND-BRAWL", fSmall, Color.FromArgb(210, 220, 230, 235), 102f, 272f);

            string[] items = { "CHAPTERS", "CONTROLS", "QUIT" };
            for (int i = 0; i < items.Length; i++)
            {
                bool sel = i == MenuIndex;
                float y = 372f + i * 58f;
                if (sel)
                {
                    using (var b = new SolidBrush(Color.FromArgb(210, 242, 166, 51)))
                        g.FillRectangle(b, 100f, y + 6f, 8f, 26f);
                }
                Text(g, items[i], fMid, sel ? Amber : Color.FromArgb(170, 232, 226, 210), 124f, y);
            }

            Text(g, "ENTER select    UP / DOWN move    F11 fullscreen", fSmall,
                Color.FromArgb(150, 220, 230, 235), 100f, 600f);
            Text(g, "v0.5 chapter one - engine, story and level original; character art supplied", fSmall,
                Color.FromArgb(110, 200, 215, 220), 100f, 668f);

            if (Save.BestScore > 0)
                TextR(g, "BEST " + Save.BestScore, fMono, Color.FromArgb(180, 220, 230, 235), 1200f, 118f);
        }

        void DrawHelp(Graphics g)
        {
            Dim(g, 165);

            var panel = new RectangleF(300f, 96f, 680f, 528f);
            Panel(g, panel);
            TextC(g, "CONTROLS", fBig, Bone, 640f, 124f);

            string[,] rows =
            {
                { "Move",        "A / D  or  Left / Right  or  Left stick" },
                { "Jump",        "Space / W / Up  or  (A)" },
                { "Punch",       "J  or  (X) — press again to chain 3 hits" },
                { "Kinetic burst","K  or  (B) — radial attack, 7 s cooldown" },
                { "Dash",        "L / Shift  or  (Y) — i-frames, 1.1 s cooldown" },
                { "Pause",       "Esc / P  or  (Start)" },
                { "Story",       "ENTER / (A) next line  -  ESC skips the scene" },
                { "Fullscreen",  "F11" },
            };

            for (int i = 0; i < rows.GetLength(0); i++)
            {
                float y = 196f + i * 48f;
                Text(g, rows[i, 0], fMid, Amber, 344f, y);
                Text(g, rows[i, 1], fSmall, Color.FromArgb(220, 232, 226, 210), 560f, y + 6f);
            }

            TextC(g, "ENTER / ESC — back", fSmall, Color.FromArgb(160, 220, 230, 235), 640f, 578f);
        }

        void DrawPause(Graphics g)
        {
            Dim(g, 170);
            var panel = new RectangleF(420f, 176f, 440f, 340f);
            Panel(g, panel);
            TextC(g, "PAUSED", fBig, Bone, 640f, 208f);

            string[] items = { "RESUME", "RESTART RUN", "QUIT TO TITLE" };
            for (int i = 0; i < items.Length; i++)
            {
                bool sel = i == MenuIndex;
                float y = 300f + i * 52f;
                if (sel)
                    using (var b = new SolidBrush(Color.FromArgb(220, 242, 166, 51)))
                        g.FillRectangle(b, 452f, y + 6f, 7f, 22f);
                TextC(g, items[i], fMid, sel ? Amber : Color.FromArgb(170, 232, 226, 210), 640f, y);
            }

            TextC(g, "ESC — resume", fSmall, Color.FromArgb(150, 220, 230, 235), 640f, 470f);
        }

        void DrawComplete(Graphics g)
        {
            Dim(g, 185);
            var panel = new RectangleF(360f, 120f, 560f, 470f);
            Panel(g, panel);

            TextC(g, "SECTOR CLEAR", fBig, Amber, 640f, 148f);
            TextC(g, "The hero reached the safehouse", fSmall, Color.FromArgb(200, 220, 230, 235), 640f, 202f);

            if (Result != null)
            {
                string[,] rows =
                {
                    { "TIME",   Result.Time.ToString("0.00") + " s" },
                    { "KILLS",  Result.Kills.ToString() },
                    { "COINS",  Result.Coins.ToString() },
                    { "SCORE",  Result.Score.ToString() },
                };
                for (int i = 0; i < rows.GetLength(0); i++)
                {
                    float y = 252f + i * 40f;
                    Text(g, rows[i, 0], fMono, Color.FromArgb(190, 220, 230, 235), 430f, y);
                    TextR(g, rows[i, 1], fMono, Bone, 850f, y);
                }

                if (Result.NewBest)
                    TextC(g, "NEW BEST SCORE", fMid, Amber, 640f, 424f);
            }

            TextC(g, "ENTER — back to title", fSmall, Color.FromArgb(160, 220, 230, 235), 640f, 500f);
            TextR(g, "BEST " + Save.BestScore, fMono, Color.FromArgb(150, 200, 215, 220), 900f, 532f);
        }

        void DrawGameOver(Graphics g)
        {
            Dim(g, 190);
            var panel = new RectangleF(400f, 190f, 480f, 300f);
            Panel(g, panel);

            TextC(g, "YOU'RE DOWN", fBig, Color.FromArgb(232, 92, 72), 640f, 220f);
            TextC(g, "The city still needs you.", fSmall, Color.FromArgb(200, 220, 230, 235), 640f, 276f);
            TextC(g, "ENTER — retry", fMid, Amber, 640f, 350f);
            TextC(g, "ESC — title", fSmall, Color.FromArgb(160, 220, 230, 235), 640f, 400f);
        }

        static void Dim(Graphics g, int alpha)
        {
            using (var b = new SolidBrush(Color.FromArgb(alpha, 3, 6, 10)))
                g.FillRectangle(b, 0, 0, 1280, 720);
        }

        static void Panel(Graphics g, RectangleF r)
        {
            FillRound(g, r.X, r.Y, r.Width, r.Height, 18f, Color.FromArgb(235, 12, 20, 27));
            using (var p = new Pen(Color.FromArgb(190, 42, 96, 112), 2f))
            {
                using (var path = new GraphicsPath())
                {
                    float d = 36f;
                    path.AddArc(r.X, r.Y, d, d, 180, 90);
                    path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                    path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                    path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                    g.DrawPath(p, path);
                }
            }
            using (var b = new SolidBrush(Color.FromArgb(200, 242, 166, 51)))
                g.FillRectangle(b, r.X + 28f, r.Y + 12f, 54f, 4f);
        }

        // ------------------------------------------------------------ story layer

        static readonly string[] ChapterNames =
        {
            "A CIRCUS ACT",
            "A COMEDY OF ERRORS",
            "THE JESTER AND THE KING"
        };

        static readonly string[] ChapterRoman = { "I", "II", "III" };

        static void Cover(Graphics g, Bitmap bmp, float zoom, float dx, float dy)
        {
            if (bmp == null) return;
            float s = Math.Max(1280f / bmp.Width, 720f / bmp.Height) * zoom;
            float w = bmp.Width * s, h = bmp.Height * s;
            var old = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(bmp, new RectangleF((1280f - w) / 2f + dx, (720f - h) / 2f + dy, w, h));
            g.InterpolationMode = old;
        }

        static readonly Dictionary<Bitmap, Bitmap> blurCache = new Dictionary<Bitmap, Bitmap>();

        /// <summary>Tiny upscale-friendly copy of a panel, used as an ambient fill behind it.</summary>
        static Bitmap Blur(Bitmap src)
        {
            Bitmap blurred;
            if (blurCache.TryGetValue(src, out blurred)) return blurred;

            // two-stage downscale: thumbnail -> mid -> screen, so the fill is a soft wash
            int tw = Math.Max(8, src.Width / 12), th = Math.Max(8, src.Height / 12);
            using (var small = new Bitmap(tw, th, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
            {
                using (var sg = Graphics.FromImage(small))
                {
                    sg.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    sg.DrawImage(src, new Rectangle(0, 0, tw, th));
                }
                blurred = new Bitmap(200, Math.Max(2, (int)(200f * src.Height / src.Width)),
                    System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
                using (var mg = Graphics.FromImage(blurred))
                {
                    mg.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    mg.DrawImage(small, new Rectangle(0, 0, blurred.Width, blurred.Height));
                }
            }
            blurCache[src] = blurred;
            return blurred;
        }

        Art StoryArtFor(string kind)
        {
            switch (kind)
            {
                case "doom": return EnemyArt[EnemyType.Doom];
                case "doombot": return EnemyArt[EnemyType.Doombot];
                case "thug": return EnemyArt[EnemyType.Thug];
                case "brute": return EnemyArt[EnemyType.Brute];
                case "sentry": return EnemyArt[EnemyType.Sentry];
                default: return Art;
            }
        }

        void DrawBeatBackground(Graphics g, string scene, float t)
        {
            Bitmap baseBmp = null, nearBmp = null;
            switch (scene)
            {
                case "peter": baseBmp = StoryArt.Get("peter_room"); break;
                case "throne": baseBmp = StoryArt.Get("throne_room"); break;
                case "warehouse":
                    baseBmp = StoryArt.Get("warehouse_back");
                    nearBmp = StoryArt.Get("warehouse_front");
                    break;
                default:
                    baseBmp = StoryArt.Get("queens_sky");
                    nearBmp = StoryArt.Get("queens_near");
                    break;
            }

            if (baseBmp == null)
            {
                using (var lg = new LinearGradientBrush(new RectangleF(0, 0, 1280, 720),
                    Color.FromArgb(255, 26, 24, 22), Color.FromArgb(255, 8, 9, 11), 90f))
                    g.FillRectangle(lg, 0, 0, 1280, 720);
                return;
            }

            Cover(g, baseBmp, 1f, 0f, 0f);
            if (nearBmp != null) Cover(g, nearBmp, 1f, (float)Math.Sin(t * 0.1f) * 12f, 0f);
        }

        void DrawStoryScene(Graphics g, string scene, float t)
        {
            DrawBeatBackground(g, scene, t);
        }

        void DrawCutscene(Graphics g)
        {
            var beat = Story != null ? Story.Current : null;
            if (beat == null) return;

            float prog = Util.Clamp01(Story.T / Math.Max(0.6f, beat.Hold));
            float ease = prog * prog * (3f - 2f * prog);
            float zoom = beat.ZoomFrom + (beat.ZoomTo - beat.ZoomFrom) * ease;
            float pan = beat.PanFrom + (beat.PanTo - beat.PanFrom) * ease;
            float sceneT = Story.Index * 5f + Story.T;

            Bitmap panelBmp = string.IsNullOrEmpty(beat.Panel) ? null : StoryArt.Get(beat.Panel);

            using (var black = new SolidBrush(Color.FromArgb(255, 4, 5, 7)))
                g.FillRectangle(black, 0, 0, 1280, 720);

            if (panelBmp != null)
            {
                // blurred copy of the panel fills the frame; the panel itself sits sharp on top
                var soft = Blur(panelBmp);
                float cs = Math.Max(1280f / soft.Width, 720f / soft.Height);
                g.DrawImage(soft, new RectangleF((1280f - soft.Width * cs) / 2f, (720f - soft.Height * cs) / 2f,
                    soft.Width * cs, soft.Height * cs));
                using (var dim = new SolidBrush(Color.FromArgb(150, 4, 5, 8)))
                    g.FillRectangle(dim, 0, 0, 1280, 720);

                float fit = Math.Min(1280f / panelBmp.Width, 720f / panelBmp.Height) * zoom;
                float w = panelBmp.Width * fit, h = panelBmp.Height * fit;
                float x = w >= 1280f ? (1280f - w) * beat.FocusX : (1280f - w) / 2f;
                float y = h >= 720f ? (720f - h) * beat.FocusY : (720f - h) / 2f;
                var old = g.InterpolationMode;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(panelBmp, new RectangleF(x, y, w, h));
                g.InterpolationMode = old;

                using (var edge = new Pen(Color.FromArgb(90, 8, 10, 14), 2f))
                    g.DrawRectangle(edge, x, y, w, h);

                // scrims: caption card below, chapter tag above
                using (var lg = new LinearGradientBrush(new RectangleF(0, 400, 1280, 320),
                    Color.FromArgb(0, 4, 6, 9), Color.FromArgb(210, 4, 6, 9), 90f))
                    g.FillRectangle(lg, 0, 400, 1280, 320);
                using (var lg = new LinearGradientBrush(new RectangleF(0, 0, 1280, 120),
                    Color.FromArgb(190, 4, 6, 9), Color.FromArgb(0, 4, 6, 9), 90f))
                    g.FillRectangle(lg, 0, 0, 1280, 120);
            }
            else
            {
                var st = g.Save();
                g.TranslateTransform(640f + pan, 360f);
                g.ScaleTransform(zoom, zoom);
                g.TranslateTransform(-640f, -360f);

                DrawBeatBackground(g, beat.Scene, sceneT);

                if (beat.Actors != null)
                {
                    foreach (var a in beat.Actors)
                    {
                        var art = StoryArtFor(a.Kind);
                        if (art == null || !art.Loaded) continue;
                        int frame = a.Frame >= 0 ? a.Frame : art.FrameIndex(a.Anim, sceneT + a.Phase);
                        art.Draw(g, a.Anim, frame, a.X, a.Y, a.Scale, a.Flip, a.Alpha);
                    }
                }

                g.Restore(st);

                // depth haze along the very bottom so feet sit on the floor
                using (var lg = new LinearGradientBrush(new RectangleF(0, 540, 1280, 180),
                    Color.FromArgb(0, 4, 6, 9), Color.FromArgb(120, 4, 6, 9), 90f))
                    g.FillRectangle(lg, 0, 540, 1280, 180);
            }

            float lb = Story.Letterbox;
            int bar = (int)(86 * lb);
            using (var b = new SolidBrush(Color.FromArgb(238, 5, 7, 10)))
            {
                g.FillRectangle(b, 0, 0, 1280, bar);
                g.FillRectangle(b, 0, 720 - bar, 1280, bar);
            }

            // top strip: chapter tag and caption counter
            Text(g, "CHAPTER " + ChapterRoman[Chapter] + "  \u00b7  " + ChapterNames[Chapter],
                fSmall, Color.FromArgb(215, 242, 166, 51), 40f, 30f);
            TextR(g, (Story.Index + 1) + " / " + Story.Beats.Count, fMono,
                Color.FromArgb(160, 220, 230, 235), 1240f, 30f);

            // caption card: bottom of frame over a panel, top of frame over sprite staging
            float cardY = panelBmp != null ? 432f : 96f;
            var card = new RectangleF(96f, cardY, 1088f, 176f);
            FillRound(g, card.X, card.Y, card.Width, card.Height, 10f, Color.FromArgb(214, 7, 11, 15));
            using (var b = new SolidBrush(Color.FromArgb(220, 242, 166, 51)))
                g.FillRectangle(b, card.X, card.Y, 5f, card.Height);

            Text(g, beat.Speaker, fSmall, Amber, card.X + 28f, card.Y + 18f);

            var lines = Wrap(g, beat.Text, fMid, card.Width - 56f);
            int reveal = (int)Story.Reveal;
            float ty = card.Y + 52f;
            foreach (var line in lines)
            {
                if (reveal <= 0) break;
                string part = reveal >= line.Length ? line : line.Substring(0, reveal);
                reveal -= line.Length;
                Text(g, part, fMid, Color.FromArgb(236, 236, 230, 214), card.X + 28f, ty);
                ty += 32f;
            }

            TextR(g, "ENTER / (A)  NEXT     ESC  SKIP", fSmall,
                Color.FromArgb(170, 210, 222, 228), 1240f, 688f);

            Text(g, "Panels: Marvel, Challenges of Doom: Spider-Man #1  \u00b7  captions written for this game", fSmall,
                Color.FromArgb(110, 200, 215, 220), 40f, 688f);
        }
        static string[] Wrap(Graphics g, string text, Font f, float width)
        {
            var words = text.Split(' ');
            var lines = new System.Collections.Generic.List<string>();
            string cur = "";
            foreach (var w in words)
            {
                string test = cur.Length == 0 ? w : cur + " " + w;
                if (cur.Length > 0 && g.MeasureString(test, f).Width > width)
                {
                    lines.Add(cur);
                    cur = w;
                }
                else cur = test;
            }
            if (cur.Length > 0) lines.Add(cur);
            return lines.ToArray();
        }

        void DrawChapterSelect(Graphics g)
        {
            DrawStoryScene(g, "queens", Time * 0.4f);
            Dim(g, 120);

            var panel = new RectangleF(238f, 104f, 804f, 512f);
            Panel(g, panel);
            TextC(g, "SELECT A CHAPTER", fBig, Bone, 640f, 132f);

            for (int i = 0; i < 3; i++)
            {
                bool sel = i == ChapterPick;
                bool locked = i != 0;
                float y = 238f + i * 104f;
                var row = new RectangleF(292f, y, 696f, 82f);
                if (sel)
                {
                    FillRound(g, row.X, row.Y, row.Width, row.Height, 8f,
                        Color.FromArgb(locked ? 120 : 190, 30, 46, 56));
                    using (var b = new SolidBrush(Color.FromArgb(230, 242, 166, 51)))
                        g.FillRectangle(b, row.X, row.Y, 6f, row.Height);
                }

                Color nameColor = locked ? Color.FromArgb(120, 200, 212, 218)
                    : sel ? Bone : Color.FromArgb(190, 232, 226, 210);
                Text(g, "CHAPTER " + ChapterRoman[i], fSmall,
                    locked ? Color.FromArgb(110, 200, 212, 218) : Amber, row.X + 24f, y + 10f);
                Text(g, ChapterNames[i], fMid, nameColor, row.X + 24f, y + 34f);

                string state = locked ? "LOCKED"
                    : Save.ChapterClear[i] ? "CLEARED" : "READY";
                Color stateColor = locked ? Color.FromArgb(110, 200, 212, 218)
                    : Save.ChapterClear[i] ? Amber
                    : Color.FromArgb(200, 120, 220, 210);
                TextR(g, state, fSmall, stateColor, row.Right - 26f, y + 30f);
            }

            TextC(g, "ENTER / (A)  SELECT      ESC  BACK", fSmall,
                Color.FromArgb(160, 210, 222, 228), 640f, 578f);
            TextC(g, "Chapters II and III are planned, not built yet", fSmall,
                Color.FromArgb(110, 200, 215, 220), 640f, 640f);
        }
    }
}
