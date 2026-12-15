using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Kestrel
{
    /// <summary>
    /// Owner-supplied painted parallax backdrop. Layers are looked up as
    /// &lt;scene&gt;_sky.png / _back.png (far), _near.png (mid), _front.png (over the action).
    /// Every layer is scaled to the 720 px playfield height and tiled horizontally.
    /// </summary>
    public sealed class Backdrop : IDisposable
    {
        sealed class Layer
        {
            public Bitmap Img;
            public float Factor;
            public bool Front;
        }

        readonly List<Layer> layers = new List<Layer>();
        public bool Loaded { get { return layers.Count > 0; } }
        public string Scene = "";

        public static Backdrop Load(string scene)
        {
            if (string.IsNullOrEmpty(scene)) return null;
            string dir = FindDir();
            if (dir == null) return null;

            var b = new Backdrop { Scene = scene };
            b.Add(dir, scene + "_sky", 0.08f, false);
            b.Add(dir, scene + "_back", 0.10f, false);
            b.Add(dir, scene + "_near", 0.34f, false);
            b.Add(dir, scene + "_front", 1.04f, true);
            return b.Loaded ? b : null;
        }

        static string FindDir()
        {
            var dirs = new[]
            {
                Path.Combine(AppContext.BaseDirectory, "art", "bg"),
                Path.Combine(Environment.CurrentDirectory, "art", "bg"),
                Path.Combine(Environment.CurrentDirectory, "kestrel", "art", "bg")
            };
            foreach (var d in dirs)
                if (Directory.Exists(d)) return d;
            return null;
        }

        void Add(string dir, string name, float factor, bool front)
        {
            string p = Path.Combine(dir, name + ".png");
            if (!File.Exists(p)) return;
            try
            {
                var bmp = new Bitmap(p);
                layers.Add(new Layer { Img = bmp, Factor = factor, Front = front });
            }
            catch { }
        }

        public void DrawBack(Graphics g, float camX) { Draw(g, camX, false); }
        public void DrawFront(Graphics g, float camX) { Draw(g, camX, true); }

        void Draw(Graphics g, float camX, bool front)
        {
            foreach (var l in layers)
            {
                if (l.Front != front) continue;
                float s = 720f / l.Img.Height;
                float w = l.Img.Width * s;
                if (w < 1f) continue;

                float off = -(camX * l.Factor) % w;
                if (off > 0f) off -= w;

                var old = g.InterpolationMode;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
                for (float x = off; x < 1280f; x += w)
                    g.DrawImage(l.Img, new RectangleF(x, 0f, w, 720f));
                g.InterpolationMode = old;
            }
        }

        public void Dispose()
        {
            foreach (var l in layers) { if (l.Img != null) { l.Img.Dispose(); l.Img = null; } }
            layers.Clear();
        }
    }
}
