using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Kestrel
{
    public sealed partial class World
    {
        Bitmap skyBmp, farBmp, midBmp, nearBmp;
        Font fHuge, fBig, fMid, fSmall, fMono;
        bool visualsReady;

        static readonly Color Ink = Color.FromArgb(255, 10, 16, 21);
        static readonly Color Bone = Color.FromArgb(255, 232, 226, 210);
        static readonly Color Amber = Color.FromArgb(255, 242, 166, 51);
        static readonly Color AmberDim = Color.FromArgb(255, 190, 120, 30);
        static readonly Color Teal = Color.FromArgb(255, 30, 74, 87);
        static readonly Color TealLit = Color.FromArgb(255, 74, 150, 168);

        void EnsureVisuals()
        {
            if (visualsReady) return;
            visualsReady = true;

            fHuge = new Font("Segoe UI", 108f, FontStyle.Bold, GraphicsUnit.Pixel);
            fBig = new Font("Segoe UI", 46f, FontStyle.Bold, GraphicsUnit.Pixel);
            fMid = new Font("Segoe UI", 25f, FontStyle.Bold, GraphicsUnit.Pixel);
            fSmall = new Font("Segoe UI", 17f, FontStyle.Regular, GraphicsUnit.Pixel);
            fMono = new Font("Consolas", 18f, FontStyle.Bold, GraphicsUnit.Pixel);

            skyBmp = BuildSky();
            farBmp = BuildCity(2400, Color.FromArgb(255, 20, 35, 45), Color.FromArgb(255, 242, 180, 90), 70, 240, 101, 0.13f);
            midBmp = BuildCity(2000, Color.FromArgb(255, 13, 24, 32), Color.FromArgb(255, 242, 200, 110), 130, 350, 202, 0.20f);
            nearBmp = BuildCity(1700, Color.FromArgb(255, 8, 14, 19), Color.FromArgb(255, 110, 190, 205), 190, 460, 303, 0.26f);
        }

        static Bitmap BuildSky()
        {
            var bmp = new Bitmap(1280, 720, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var lg = new LinearGradientBrush(new Rectangle(0, 0, 1280, 720),
                    Color.FromArgb(255, 5, 9, 16), Color.FromArgb(255, 26, 68, 78), 90f))
                    g.FillRectangle(lg, 0, 0, 1280, 720);

                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(-260f, 330f, 1800f, 520f);
                    using (var pgb = new PathGradientBrush(path))
                    {
                        pgb.CenterColor = Color.FromArgb(150, 242, 166, 51);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, 242, 166, 51) };
                        g.FillPath(pgb, path);
                    }
                }

                using (var b = new SolidBrush(Color.FromArgb(80, 232, 226, 210)))
                    g.FillEllipse(b, 944, 62, 190, 190);
                using (var b = new SolidBrush(Color.FromArgb(235, 236, 230, 214)))
                    g.FillEllipse(b, 980, 96, 118, 118);

                var r = new Random(7);
                for (int i = 0; i < 110; i++)
                {
                    int x = r.Next(0, 1280), y = r.Next(0, 400);
                    int a = 30 + (int)(r.NextDouble() * 120);
                    using (var b = new SolidBrush(Color.FromArgb(a, 220, 235, 245)))
                        g.FillRectangle(b, x, y, 2, 2);
                }
            }
            return bmp;
        }

        static Bitmap BuildCity(int width, Color body, Color win, int minH, int maxH, int seed, float windowChance)
        {
            var bmp = new Bitmap(width, 720, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.None;
                var r = new Random(seed);
                int x = 0;
                while (x < width)
                {
                    int bw = r.Next(46, 126);
                    int bh = r.Next(minH, maxH);
                    int top = 560 - bh;

                    using (var b = new SolidBrush(body))
                        g.FillRectangle(b, x, top, bw, 720 - top);

                    if (r.NextDouble() < 0.30)
                        using (var b = new SolidBrush(body))
                            g.FillRectangle(b, x + bw / 3, top - 16, Math.Max(8, bw / 3), 16);

                    if (r.NextDouble() < 0.22)
                        using (var p = new Pen(body, 2f))
                            g.DrawLine(p, x + bw / 2, top, x + bw / 2, top - r.Next(18, 52));

                    for (int wy = top + 14; wy < 528; wy += 22)
                    {
                        for (int wx = x + 9; wx < x + bw - 10; wx += 17)
                        {
                            if (r.NextDouble() > windowChance) continue;
                            int a = 40 + (int)(r.NextDouble() * 150);
                            using (var b = new SolidBrush(Color.FromArgb(a, win)))
                                g.FillRectangle(b, wx, wy, 5, 8);
                        }
                    }

                    x += bw + r.Next(5, 26);
                }
            }
            return bmp;
        }

        public void Render(Graphics g, int w, int h)
        {
            EnsureVisuals();
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawBackground(g);

            if (Phase == Phase.Title || Phase == Phase.Help)
            {
                DrawTitleScene(g);
                if (Phase == Phase.Help) DrawHelp(g);
                return;
            }

            if (Phase == Phase.Chapters) { DrawChapterSelect(g); return; }
            if (Phase == Phase.Cutscene) { DrawCutscene(g); return; }

            float shakeX = 0f, shakeY = 0f;
            if (Shake > 0.2f)
            {
                shakeX = (float)(rng.NextDouble() * 2.0 - 1.0) * Shake;
                shakeY = (float)(rng.NextDouble() * 2.0 - 1.0) * Shake * 0.6f;
            }

            var state = g.Save();
            g.TranslateTransform(shakeX, shakeY);

            DrawLevel(g);
            DrawPickups(g);
            DrawGhosts(g);
            DrawEnemies(g);
            DrawPlayer(g);
            DrawProjectiles(g);
            DrawParticles(g);

            if (Bg != null && Bg.Loaded) Bg.DrawFront(g, CamX);

            g.Restore(state);

            DrawHud(g);

            if (HitFlash > 0.01f)
                using (var b = new SolidBrush(Color.FromArgb((int)(62f * Util.Clamp01(HitFlash)), 220, 60, 50)))
                    g.FillRectangle(b, 0, 0, 1280, 720);

            if (Phase == Phase.Paused) DrawPause(g);
            else if (Phase == Phase.Complete) DrawComplete(g);
            else if (Phase == Phase.GameOver) DrawGameOver(g);
        }

        void DrawBackground(Graphics g)
        {
            if (Bg != null && Bg.Loaded)
            {
                Bg.DrawBack(g, CamX);
                return;
            }
            g.DrawImageUnscaled(skyBmp, 0, 0);
            DrawLayer(g, farBmp, 0.12f, 0);
            DrawLayer(g, midBmp, 0.28f, 0);
            DrawLayer(g, nearBmp, 0.52f, 0);
        }

        void DrawLayer(Graphics g, Bitmap bmp, float factor, int y)
        {
            if (bmp == null) return;
            float w = bmp.Width;
            float off = -(CamX * factor) % w;
            if (off > 0f) off -= w;
            for (float x = off; x < 1280f; x += w)
                g.DrawImageUnscaled(bmp, (int)x, y);
        }

        void DrawLevel(Graphics g)
        {
            float cam = CamX;
            float ground = Level.GroundY;
            bool painted = Bg != null && Bg.Loaded;

            if (Bg != null && Bg.Loaded)
            {
                // painted backdrop: only a soft shadow band so the floor reads, no flat fill
                using (var lg = new LinearGradientBrush(new RectangleF(0, ground, 1280, 720 - ground),
                    Color.FromArgb(150, 8, 12, 16), Color.FromArgb(238, 8, 12, 16), 90f))
                    g.FillRectangle(lg, 0, ground, 1280, 720 - ground);
            }
            else
            {
                using (var b = new SolidBrush(Color.FromArgb(255, 13, 19, 24)))
                    g.FillRectangle(b, 0, ground, 1280, 720 - ground);
            }

            using (var p = new Pen(painted ? Color.FromArgb(150, 12, 12, 14) : Teal, painted ? 2.5f : 4f))
                g.DrawLine(p, 0, ground + 1f, 1280, ground + 1f);

            using (var p = new Pen(Color.FromArgb(painted ? 60 : 110, 242, 166, 51), 1.5f))
                g.DrawLine(p, 0, ground + 6f, 1280, ground + 6f);

            float seamStart = -(cam % 120f);
            using (var p = new Pen(Color.FromArgb(40, 120, 160, 170), 1f))
                for (float x = seamStart; x < 1280f; x += 120f)
                    g.DrawLine(p, x, ground + 8f, x, 720f);

            using (var p = new Pen(Color.FromArgb(22, 255, 255, 255), 1f))
                for (float x = seamStart + 60f; x < 1280f; x += 120f)
                    g.DrawLine(p, x, ground + 8f, x, 720f);

            foreach (var pl in Level.Platforms)
            {
                float x = pl.Left - cam;
                if (x + pl.Width < -40f || x > 1320f) continue;

                if (painted)
                {
                    // rooftop ledge: warm brick slab, lit coping, shadow underneath
                    using (var b = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                        g.FillRectangle(b, x + 5f, pl.Top + 10f, pl.Width, pl.Height + 8f);
                    using (var b = new SolidBrush(Color.FromArgb(242, 58, 38, 32)))
                        g.FillRectangle(b, x, pl.Top, pl.Width, pl.Height);
                    using (var b = new SolidBrush(Color.FromArgb(255, 152, 104, 76)))
                        g.FillRectangle(b, x, pl.Top, pl.Width, 4f);
                    using (var b = new SolidBrush(Color.FromArgb(120, 24, 14, 12)))
                        for (float bx = x + 10f; bx < x + pl.Width - 8f; bx += 26f)
                            g.FillRectangle(b, bx, pl.Top + 8f, 14f, 2f);
                    using (var b = new SolidBrush(Color.FromArgb(150, 242, 166, 51)))
                    {
                        g.FillRectangle(b, x + 6f, pl.Top + 9f, 5f, 3f);
                        g.FillRectangle(b, x + pl.Width - 11f, pl.Top + 9f, 5f, 3f);
                    }
                    continue;
                }

                using (var b = new SolidBrush(Color.FromArgb(255, 18, 30, 38)))
                    g.FillRectangle(b, x, pl.Top, pl.Width, pl.Height);
                using (var b = new SolidBrush(Color.FromArgb(255, 34, 78, 92)))
                    g.FillRectangle(b, x, pl.Top, pl.Width, 4f);
                using (var b = new SolidBrush(Color.FromArgb(120, 242, 166, 51)))
                    g.FillRectangle(b, x + 6f, pl.Top + 9f, 5f, 3f);
                using (var b = new SolidBrush(Color.FromArgb(120, 242, 166, 51)))
                    g.FillRectangle(b, x + pl.Width - 11f, pl.Top + 9f, 5f, 3f);
            }

            foreach (var gate in Level.Gates)
            {
                float gx = gate.X - cam;
                if (gx < -80f || gx > 1360f) continue;
                if (gate.Behind && !gate.Armed && !gate.Open) continue;
                float fade = gate.Open ? 1f - Util.Clamp01(gate.OpenT / 0.45f) : 1f;
                if (fade <= 0f) continue;

                float top = ground - 200f;
                bool hot = !gate.Open && gate.Armed && Math.Abs(Player.X - gate.X) < 560f;
                float w = 46f;

                // emitter caps top and bottom
                using (var b = new SolidBrush(Color.FromArgb((int)(255 * fade), 18, 26, 33)))
                {
                    g.FillRectangle(b, gx - w / 2f - 8f, top, 8f, ground - top);
                    g.FillRectangle(b, gx + w / 2f, top, 8f, ground - top);
                }

                // hazard stripes on the posts
                using (var b = new SolidBrush(Color.FromArgb((int)(235 * fade), hot ? Color.FromArgb(242, 150, 80) : Color.FromArgb(242, 186, 60))))
                    for (float yy = top + 6f; yy < ground - 6f; yy += 22f)
                    {
                        g.FillRectangle(b, gx - w / 2f - 8f, yy, 8f, 10f);
                        g.FillRectangle(b, gx + w / 2f, yy, 8f, 10f);
                    }

                using (var b = new SolidBrush(Color.FromArgb((int)(255 * fade), hot ? Color.FromArgb(240, 120, 72) : Color.FromArgb(242, 176, 60))))
                {
                    g.FillRectangle(b, gx - w / 2f - 12f, top - 9f, w + 24f, 9f);
                    g.FillRectangle(b, gx - w / 2f - 12f, ground - 6f, w + 24f, 6f);
                }

                // energy field
                Color field = hot ? Color.FromArgb(255, 128, 86) : Color.FromArgb(255, 212, 120);
                var fieldRect = new RectangleF(gx - w / 2f, top + 4f, w, ground - top - 10f);
                using (var lg = new LinearGradientBrush(fieldRect,
                    Color.FromArgb((int)(84 * fade), field), Color.FromArgb((int)(20 * fade), field), 90f))
                    g.FillRectangle(lg, fieldRect);

                // vertical filaments with one travelling highlight
                using (var p = new Pen(Color.FromArgb((int)(120 * fade), 255, 240, 190), 1.4f))
                    for (float xx = fieldRect.Left + 4f; xx < fieldRect.Right - 2f; xx += 7f)
                        g.DrawLine(p, xx, fieldRect.Top + 2f, xx, fieldRect.Bottom - 2f);

                float hl = fieldRect.Left + (float)((Time * 110f) % Math.Max(10f, fieldRect.Width - 6f));
                using (var p = new Pen(Color.FromArgb((int)(210 * fade), 255, 246, 220), 3f))
                    g.DrawLine(p, hl, fieldRect.Top + 2f, hl, fieldRect.Bottom - 2f);

                // outer glow
                using (var p = new Pen(Color.FromArgb((int)(46 * fade), field), 9f))
                {
                    g.DrawLine(p, fieldRect.Left, fieldRect.Top + 4f, fieldRect.Left, fieldRect.Bottom - 4f);
                    g.DrawLine(p, fieldRect.Right, fieldRect.Top + 4f, fieldRect.Right, fieldRect.Bottom - 4f);
                }

                // bright edges
                using (var p = new Pen(Color.FromArgb((int)(235 * fade), field), 2f))
                {
                    g.DrawLine(p, fieldRect.Left, fieldRect.Top, fieldRect.Left, fieldRect.Bottom);
                    g.DrawLine(p, fieldRect.Right, fieldRect.Top, fieldRect.Right, fieldRect.Bottom);
                }

                if (hot)
                {
                    // hazard plate warning while the arena is locked
                    using (var p = new Pen(Color.FromArgb((int)(120 * fade), Color.FromArgb(250, 140, 90)), 2f))
                    {
                        p.DashStyle = DashStyle.Dash;
                        g.DrawRectangle(p, gx - w / 2f, top + 20f, w, 74f);
                    }
                }
            }

            float fx = Level.FinishX - cam;
            if (fx > -160f && fx < 1440f)
            {
                float pulse = 0.55f + 0.45f * (float)Math.Sin(Time * 3.2f);

                using (var b = new SolidBrush(Color.FromArgb(255, 22, 34, 42)))
                    g.FillRectangle(b, fx - 52f, ground - 168f, 104f, 168f);
                using (var p = new Pen(Color.FromArgb(220, 242, 166, 51), 4f))
                    g.DrawRectangle(p, fx - 52f, ground - 168f, 104f, 168f);
                using (var b = new SolidBrush(Color.FromArgb((int)(120 * pulse), 242, 166, 51)))
                    g.FillRectangle(b, fx - 40f, ground - 156f, 80f, 156f);
            }
        }

        void DrawPickups(Graphics g)
        {
            float cam = CamX;
            foreach (var pk in Pickups)
            {
                float x = pk.X - cam;
                if (x < -40f || x > 1320f) continue;
                float y = pk.Y + (float)Math.Sin(pk.T * 3.4f) * 4f;

                if (pk.HealthPack)
                {
                    using (var b = new SolidBrush(Color.FromArgb(50, 90, 220, 200)))
                        g.FillEllipse(b, x - 16f, y - 16f, 32f, 32f);
                    using (var b = new SolidBrush(Color.FromArgb(255, 24, 92, 100)))
                        g.FillRectangle(b, x - 8f, y - 9f, 16f, 18f);
                    using (var b = new SolidBrush(Color.FromArgb(255, 120, 238, 222)))
                        g.FillRectangle(b, x - 8f, y - 9f, 16f, 4f);
                    using (var b = new SolidBrush(Color.FromArgb(255, 240, 252, 248)))
                    {
                        g.FillRectangle(b, x - 2f, y - 5f, 4f, 11f);
                        g.FillRectangle(b, x - 5.5f, y - 1.5f, 11f, 4f);
                    }
                    using (var p = new Pen(Color.FromArgb(200, 16, 66, 74), 1.5f))
                        g.DrawRectangle(p, x - 8f, y - 9f, 16f, 18f);
                    continue;
                }

                using (var b = new SolidBrush(Color.FromArgb(45, 242, 196, 80)))
                    g.FillEllipse(b, x - 16f, y - 16f, 32f, 32f);
                using (var b = new SolidBrush(Color.FromArgb(255, 242, 180, 60)))
                    g.FillEllipse(b, x - 9f, y - 9f, 18f, 18f);
                using (var b = new SolidBrush(Color.FromArgb(255, 255, 230, 160)))
                    g.FillEllipse(b, x - 5f, y - 6f, 5f, 5f);
                using (var p = new Pen(Color.FromArgb(200, 150, 100, 30), 1.5f))
                    g.DrawEllipse(p, x - 9f, y - 9f, 18f, 18f);
            }
        }

        void DrawGhosts(Graphics g)
        {
            float cam = CamX;
            foreach (var gh in Ghosts)
            {
                float t = 1f - gh.Life / gh.MaxLife;
                int a = (int)(70 * t);
                if (a <= 0) continue;
                using (var b = new SolidBrush(Color.FromArgb(a, 242, 166, 51)))
                    g.FillEllipse(b, gh.X - cam - 20f, gh.Y - 88f, 40f, 88f);
            }
        }

        void DrawPlayer(Graphics g)
        {
            float x = Player.X - CamX;
            float y = Player.Y;

            DrawShadow(g, x, y, 30f);

            bool blink = Player.Invuln > 0f && ((int)(Player.Invuln * 22f) % 2 == 0);
            if (!blink)
            {
                string anim = Phase == Phase.Complete ? "victory" : Player.Anim;
                int frame = Phase == Phase.Complete ? Art.FrameIndex("victory", Time) : Player.Frame;

                // the sheet's third burst frame is the energy shell on its own: keep a body under it
                if (anim == "special" && frame >= 2)
                {
                    Art.Draw(g, "dash", 0, x, y, 1f, Player.Facing < 0f);
                    Art.DrawCentered(g, "special", frame, x, y - 58f, 1f, 1f, 0f);
                }
                else if (!Art.Draw(g, anim, frame, x, y, 1f, Player.Facing < 0f))
                {
                    using (var b = new SolidBrush(Teal))
                        g.FillRectangle(b, x - 18f, y - 84f, 36f, 84f);
                    using (var b = new SolidBrush(Amber))
                        g.FillRectangle(b, x - 18f, y - 90f, 36f, 10f);
                }
            }

            if (Player.BurstT > 0f)
            {
                float k = Util.Clamp01(Player.BurstT / 0.55f);
                float r = 40f + (1f - k) * 150f;
                using (var p = new Pen(Color.FromArgb((int)(160 * k), 242, 166, 51), 3f))
                    g.DrawArc(p, x - r, y - 56f - r, r * 2f, r * 2f, -70f, 210f);
            }
        }

        void DrawEnemies(Graphics g)
        {
            float cam = CamX;
            foreach (var e in Enemies)
            {
                float x = e.X - cam;
                if (x < -160f || x > 1440f) continue;

                Art art;
                EnemyArt.TryGetValue(e.Type, out art);
                bool sprite = art != null && art.Loaded;
                float y = e.Type == EnemyType.Sentry ? e.Y + 28f : e.Y;

                if (e.Dead)
                {
                    if (sprite)
                    {
                        float t = Util.Clamp01(e.DeathT / 0.9f);
                        art.Draw(g, "down", art.LastFrame("down"), x, y, 1f, e.Facing < 0f, 1f - 0.72f * t);
                    }
                    else
                    {
                        float t = Util.Clamp01(e.DeathT / 0.9f);
                        int a = (int)(200 * (1f - t));
                        if (a > 0)
                            using (var b = new SolidBrush(Color.FromArgb(a, 90, 40, 46)))
                                g.FillEllipse(b, x - 22f, e.Y - 20f - 26f * t, 44f, 26f);
                    }
                    continue;
                }

                bool drawn = sprite && art.Draw(g, e.Anim, e.Frame, x, y, 1f, e.Facing < 0f, 1f, e.Flash * 0.9f);
                if (!drawn)
                {
                    if (e.Type == EnemyType.Sentry) DrawSentry(g, e, x);
                    else if (e.Type == EnemyType.Brute) DrawBrute(g, e, x);
                    else if (e.Type == EnemyType.Doombot) DrawBrute(g, e, x);
                    else if (e.Type == EnemyType.Doom) DrawBrute(g, e, x);
                    else DrawThug(g, e, x);
                }

                if (e.Health < e.MaxHealth && e.Type != EnemyType.Doom)
                {
                    float w = e.Type == EnemyType.Brute ? 54f : 40f;
                    float top = e.BodyRect.Top - 12f;
                    using (var b = new SolidBrush(Color.FromArgb(170, 8, 12, 16)))
                        g.FillRectangle(b, x - w / 2f, top, w, 6f);
                    using (var b = new SolidBrush(Color.FromArgb(230, 232, 92, 72)))
                        g.FillRectangle(b, x - w / 2f, top, w * (e.Health / (float)e.MaxHealth), 6f);
                }
            }
        }

        void DrawThug(Graphics g, Enemy e, float x)
        {
            float y = e.Y;
            float bob = Math.Abs(e.VX) > 8f ? (float)Math.Sin(e.AnimT * 14f) * 2f : 0f;
            float top = y - 74f + bob;

            Color body = Util.Lerp(Color.FromArgb(255, 96, 44, 52), Color.White, e.Flash * 0.75f);
            Color dark = Util.Lerp(Color.FromArgb(255, 58, 26, 32), Color.White, e.Flash * 0.75f);
            Color trim = e.State == 1 ? Util.Lerp(Amber, Color.White, 0.35f + 0.35f * (float)Math.Sin(e.StateT * 40f)) : AmberDim;

            DrawShadow(g, x, y, 24f);

            using (var p = new Pen(dark, 9f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLine(p, x - 7f, y - 28f, x - 10f, y - 3f);
                g.DrawLine(p, x + 7f, y - 28f, x + 10f, y - 3f);
            }

            FillRound(g, x - 15f, top + 16f, 30f, 38f, 9f, body);
            using (var b = new SolidBrush(dark))
                g.FillRectangle(b, x - 15f, top + 40f, 30f, 8f);

            using (var b = new SolidBrush(body))
                g.FillEllipse(b, x - 12f, top, 24f, 24f);
            using (var b = new SolidBrush(dark))
                g.FillPie(b, x - 13f, top - 3f, 26f, 22f, 180f, 180f);

            using (var b = new SolidBrush(trim))
            {
                g.FillRectangle(b, x + 1f, top + 10f, 6f, 3f);
                g.FillRectangle(b, x - 8f, top + 10f, 5f, 3f);
            }

            using (var p = new Pen(dark, 7f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                float swing = e.State == 1 ? -0.5f : (float)Math.Sin(e.AnimT * 9f) * 0.35f;
                g.DrawLine(p, x + 10f, top + 22f, x + 18f, top + 40f + swing * 10f);
                g.DrawLine(p, x - 10f, top + 22f, x - 18f, top + 38f - swing * 10f);
            }
        }

        void DrawBrute(Graphics g, Enemy e, float x)
        {
            float y = e.Y;
            float bob = Math.Abs(e.VX) > 8f ? (float)Math.Sin(e.AnimT * 11f) * 1.6f : 0f;
            float top = y - 96f + bob;

            Color body = Util.Lerp(Color.FromArgb(255, 58, 70, 82), Color.White, e.Flash * 0.75f);
            Color dark = Util.Lerp(Color.FromArgb(255, 34, 42, 50), Color.White, e.Flash * 0.75f);
            Color visor = e.State == 1
                ? Util.Lerp(Color.FromArgb(255, 232, 92, 72), Color.White, 0.3f + 0.3f * (float)Math.Sin(e.StateT * 34f))
                : Color.FromArgb(255, 232, 92, 72);

            DrawShadow(g, x, y, 34f);

            using (var p = new Pen(dark, 13f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLine(p, x - 11f, y - 38f, x - 15f, y - 4f);
                g.DrawLine(p, x + 11f, y - 38f, x + 15f, y - 4f);
            }

            FillRound(g, x - 25f, top + 22f, 50f, 48f, 12f, body);
            using (var b = new SolidBrush(dark))
                g.FillRectangle(b, x - 25f, top + 54f, 50f, 10f);

            FillRound(g, x - 30f, top + 18f, 16f, 22f, 7f, dark);
            FillRound(g, x + 14f, top + 18f, 16f, 22f, 7f, dark);

            using (var b = new SolidBrush(body))
                g.FillEllipse(b, x - 15f, top, 30f, 26f);
            using (var b = new SolidBrush(dark))
                g.FillRectangle(b, x - 15f, top + 2f, 30f, 9f);
            using (var b = new SolidBrush(visor))
                g.FillRectangle(b, x - 9f, top + 11f, 18f, 4f);

            using (var p = new Pen(dark, 10f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                float swing = e.State == 1 ? -0.55f : (float)Math.Sin(e.AnimT * 7f) * 0.3f;
                g.DrawLine(p, x + 22f, top + 30f, x + 32f, top + 56f + swing * 12f);
                g.DrawLine(p, x - 22f, top + 30f, x - 32f, top + 54f - swing * 12f);
            }
        }

        void DrawSentry(Graphics g, Enemy e, float x)
        {
            float y = e.Y;
            Color body = Util.Lerp(Color.FromArgb(255, 40, 54, 64), Color.White, e.Flash * 0.8f);
            Color glow = e.ShootCd < 0.5f ? Color.FromArgb(255, 240, 110, 90) : Color.FromArgb(255, 90, 220, 235);

            using (var b = new SolidBrush(Color.FromArgb(40, 90, 220, 235)))
                g.FillEllipse(b, x - 34f, y - 34f, 68f, 68f);

            using (var b = new SolidBrush(body))
                g.FillEllipse(b, x - 22f, y - 15f, 44f, 30f);
            using (var b = new SolidBrush(Color.FromArgb(255, 22, 30, 38)))
                g.FillEllipse(b, x - 12f, y - 9f, 24f, 18f);

            using (var p = new Pen(glow, 2f))
                g.DrawEllipse(p, x - 27f, y - 19f, 54f, 38f);

            using (var b = new SolidBrush(glow))
                g.FillEllipse(b, x - 5f, y - 5f, 10f, 10f);

            float rotor = (float)Math.Sin(e.AnimT * 26f) * 8f;
            using (var p = new Pen(Color.FromArgb(120, 190, 235, 245), 2f))
            {
                g.DrawLine(p, x - 24f, y - 20f, x - 24f + rotor, y - 20f);
                g.DrawLine(p, x + 24f, y - 20f, x + 24f - rotor, y - 20f);
            }
        }

        void DrawProjectiles(Graphics g)
        {
            float cam = CamX;
            foreach (var pr in Projectiles)
            {
                float x = pr.X - cam;
                using (var b = new SolidBrush(Color.FromArgb(70, 90, 220, 235)))
                    g.FillEllipse(b, x - 14f, pr.Y - 14f, 28f, 28f);
                using (var b = new SolidBrush(Color.FromArgb(255, 190, 245, 255)))
                    g.FillEllipse(b, x - 5f, pr.Y - 5f, 10f, 10f);
            }
        }

        void DrawParticles(Graphics g)
        {
            float cam = CamX;
            foreach (var p in Particles)
            {
                float k = Util.Clamp01(p.Life / Math.Max(0.01f, p.MaxLife));
                int a = (int)(255 * k);
                if (a <= 4) continue;
                using (var b = new SolidBrush(Color.FromArgb(a, p.Color)))
                    g.FillEllipse(b, p.X - cam - p.Size / 2f, p.Y - p.Size / 2f, p.Size, p.Size);
            }
        }

        static void DrawShadow(Graphics g, float x, float y, float w)
        {
            using (var b = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                g.FillEllipse(b, x - w / 2f, y - 8f, w, 12f);
        }

        static void FillRound(Graphics g, float x, float y, float w, float h, float r, Color c)
        {
            using (var path = new GraphicsPath())
            {
                float d = Math.Min(r * 2f, Math.Min(w, h));
                path.AddArc(x, y, d, d, 180, 90);
                path.AddArc(x + w - d, y, d, d, 270, 90);
                path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
                path.AddArc(x, y + h - d, d, d, 90, 90);
                path.CloseFigure();
                using (var b = new SolidBrush(c)) g.FillPath(b, path);
            }
        }

        partial void DisposeVisuals()
        {
            if (skyBmp != null) { skyBmp.Dispose(); skyBmp = null; }
            if (farBmp != null) { farBmp.Dispose(); farBmp = null; }
            if (midBmp != null) { midBmp.Dispose(); midBmp = null; }
            if (nearBmp != null) { nearBmp.Dispose(); nearBmp = null; }
            if (fHuge != null) { fHuge.Dispose(); fHuge = null; }
            if (fBig != null) { fBig.Dispose(); fBig = null; }
            if (fMid != null) { fMid.Dispose(); fMid = null; }
            if (fSmall != null) { fSmall.Dispose(); fSmall = null; }
            if (fMono != null) { fMono.Dispose(); fMono = null; }
        }
    }
}
