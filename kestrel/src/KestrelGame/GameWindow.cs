using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace Kestrel
{
    public sealed class GameWindow : Form
    {
        readonly World world = new World();
        readonly InputManager input = new InputManager();
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        readonly Stopwatch clock = Stopwatch.StartNew();
        readonly Bitmap back = new Bitmap(1280, 720, PixelFormat.Format32bppPArgb);
        readonly Graphics backG;

        bool fullscreen;
        bool wantShot;

        public GameWindow()
        {
            Text = "KESTREL — Vertical Slice";
            ClientSize = new Size(1280, 720);
            MinimumSize = new Size(880, 520);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black;
            KeyPreview = true;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

            backG = Graphics.FromImage(back);
            backG.SmoothingMode = SmoothingMode.AntiAlias;
            backG.InterpolationMode = InterpolationMode.NearestNeighbor;

            input.Attach(this);
            KeyDown += OnKeyDown;

            timer.Interval = 15;
            timer.Tick += (s, e) => Tick();
            timer.Start();
        }

        void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11) ToggleFullscreen();
            else if (e.KeyCode == Keys.F12) wantShot = true;
        }

        void Tick()
        {
            double elapsed = clock.Elapsed.TotalSeconds;
            clock.Restart();
            float dt = (float)Math.Clamp(elapsed, 0.0, 0.05);
            if (dt <= 0.0001f) dt = 1f / 60f;

            world.Update(dt, input.Build());
            if (world.ExitRequested) { Close(); return; }
            Invalidate();
        }

        void ToggleFullscreen()
        {
            fullscreen = !fullscreen;
            if (fullscreen)
            {
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                WindowState = FormWindowState.Normal;
                ClientSize = new Size(1280, 720);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            backG.Clear(Color.Black);
            world.Render(backG, 1280, 720);

            if (wantShot)
            {
                wantShot = false;
                try
                {
                    string dir = Path.Combine(AppContext.BaseDirectory, "screenshots");
                    Directory.CreateDirectory(dir);
                    back.Save(Path.Combine(dir, "shot-" + DateTime.Now.ToString("HHmmss") + ".png"), ImageFormat.Png);
                }
                catch { }
            }

            var g = e.Graphics;
            g.Clear(Color.Black);
            float s = Math.Min(ClientSize.Width / 1280f, ClientSize.Height / 720f);
            float w = 1280f * s, h = 720f * s;
            float x = (ClientSize.Width - w) / 2f, y = (ClientSize.Height - h) / 2f;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(back, x, y, w, h);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void Dispose(bool disposing)
        {
            timer.Stop();
            if (disposing)
            {
                backG.Dispose();
                back.Dispose();
                world.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
