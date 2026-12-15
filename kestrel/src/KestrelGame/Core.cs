using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Kestrel
{
    public struct Vec2
    {
        public float X, Y;
        public Vec2(float x, float y) { X = x; Y = y; }
    }

    public sealed class InputState
    {
        public bool Left, Right, Up, Down;
        public bool JumpPressed, JumpHeld;
        public bool PunchPressed, SpecialPressed, DashPressed;
        public bool PausePressed, ConfirmPressed, BackPressed;
    }

    public sealed class InputManager
    {
        const ushort PAD_UP = 0x0001, PAD_DOWN = 0x0002, PAD_LEFT = 0x0004, PAD_RIGHT = 0x0008;
        const ushort PAD_START = 0x0010, PAD_BACK = 0x0020;
        const ushort PAD_A = 0x1000, PAD_B = 0x2000, PAD_X = 0x4000, PAD_Y = 0x8000;

        readonly HashSet<Keys> now = new HashSet<Keys>();
        readonly HashSet<Keys> prev = new HashSet<Keys>();
        ushort padNow, padPrev;
        short padLX, padLY;
        bool padEnabled = true;
        bool padSeen;
        int mouseNow, mousePrev;

        public void Attach(Form form)
        {
            form.KeyPreview = true;
            form.KeyDown += (s, e) => { now.Add(e.KeyCode); };
            form.KeyUp += (s, e) => { now.Remove(e.KeyCode); };
            form.Deactivate += (s, e) => { now.Clear(); };
            form.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) mouseNow |= 1;
                else if (e.Button == MouseButtons.Right) mouseNow |= 2;
            };
            form.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) mouseNow &= ~1;
                else if (e.Button == MouseButtons.Right) mouseNow &= ~2;
            };
        }

        public InputState Build()
        {
            PollPad();
            var s = new InputState();

            s.Left = Held(Keys.Left, Keys.A) || padLX < -8000 || (padNow & PAD_LEFT) != 0;
            s.Right = Held(Keys.Right, Keys.D) || padLX > 8000 || (padNow & PAD_RIGHT) != 0;
            s.Up = Held(Keys.Up, Keys.W) || padLY > 8000 || (padNow & PAD_UP) != 0;
            s.Down = Held(Keys.Down, Keys.S) || padLY < -8000 || (padNow & PAD_DOWN) != 0;

            s.JumpPressed = Edge(Keys.Space) || Edge(Keys.Up) || Edge(Keys.W) || Edge(Keys.X) || PadEdge(PAD_A);
            s.JumpHeld = Held(Keys.Space, Keys.Up, Keys.W, Keys.X) || (padNow & PAD_A) != 0;

            s.PunchPressed = Edge(Keys.J) || Edge(Keys.Z) || MouseEdge(1) || PadEdge(PAD_X);
            s.SpecialPressed = Edge(Keys.K) || Edge(Keys.C) || MouseEdge(2) || PadEdge(PAD_B);
            s.DashPressed = Edge(Keys.L) || Edge(Keys.ShiftKey) || PadEdge(PAD_Y);

            s.PausePressed = Edge(Keys.Escape) || Edge(Keys.P) || PadEdge(PAD_START);
            s.ConfirmPressed = Edge(Keys.Enter) || Edge(Keys.Space) || PadEdge(PAD_A);
            s.BackPressed = Edge(Keys.Escape) || Edge(Keys.Back) || PadEdge(PAD_BACK);

            prev.Clear();
            foreach (var k in now) prev.Add(k);
            padPrev = padNow;
            mousePrev = mouseNow;
            return s;
        }

        bool Edge(Keys k) { return now.Contains(k) && !prev.Contains(k); }
        bool MouseEdge(int bit) { return (mouseNow & bit) != 0 && (mousePrev & bit) == 0; }
        bool Held(params Keys[] ks)
        {
            for (int i = 0; i < ks.Length; i++) if (now.Contains(ks[i])) return true;
            return false;
        }
        bool PadEdge(ushort b) { return (padNow & b) != 0 && (padPrev & b) == 0; }

        void PollPad()
        {
            if (!padEnabled) return;
            try
            {
                XINPUT_STATE st;
                if (XInputGetState(0, out st) == 0)
                {
                    padNow = st.Gamepad.wButtons;
                    padLX = st.Gamepad.sThumbLX;
                    padLY = st.Gamepad.sThumbLY;
                    padSeen = true;
                }
                else if (!padSeen) padNow = 0;
            }
            catch (DllNotFoundException) { padEnabled = false; }
            catch (EntryPointNotFoundException) { padEnabled = false; }
        }

        [StructLayout(LayoutKind.Sequential)]
        struct XINPUT_GAMEPAD
        {
            public ushort wButtons;
            public byte bLeftTrigger, bRightTrigger;
            public short sThumbLX, sThumbLY, sThumbRX, sThumbRY;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct XINPUT_STATE
        {
            public uint dwPacketNumber;
            public XINPUT_GAMEPAD Gamepad;
        }

        [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
        static extern uint XInputGetState(uint index, out XINPUT_STATE state);
    }

    public struct AnimDef
    {
        public int Frames;
        public float FrameTime;
        public bool Loop;
        public AnimDef(int frames, float time, bool loop) { Frames = frames; FrameTime = time; Loop = loop; }
    }

    public sealed class Art : IDisposable
    {
        public readonly Dictionary<string, AnimDef> Defs;
        public int FrameW = 128, FrameH = 128, PivotX = 64, PivotY = 120;

        public static Dictionary<string, AnimDef> HeroDefs()
        {
            return new Dictionary<string, AnimDef>(StringComparer.OrdinalIgnoreCase)
            {
                { "idle",    new AnimDef(6, 0.14f, true) },
                { "run",     new AnimDef(8, 0.065f, true) },
                { "jump",    new AnimDef(8, 0.08f, false) },
                { "land",    new AnimDef(3, 0.07f, false) },
                { "dash",    new AnimDef(3, 0.06f, false) },
                { "hurt",    new AnimDef(2, 0.16f, false) },
                { "punch1",  new AnimDef(3, 0.055f, false) },
                { "punch2",  new AnimDef(3, 0.055f, false) },
                { "punch3",  new AnimDef(3, 0.075f, false) },
                { "kick",    new AnimDef(5, 0.055f, false) },
                { "special", new AnimDef(3, 0.12f, false) },
                { "down",    new AnimDef(4, 0.12f, false) },
                { "getup",   new AnimDef(4, 0.10f, false) },
                { "victory", new AnimDef(8, 0.10f, true) },
            };
        }

        readonly Dictionary<string, Bitmap[]> frames = new Dictionary<string, Bitmap[]>(StringComparer.OrdinalIgnoreCase);
        public bool Loaded { get { return frames.Count > 0; } }

        public Art(params string[] dirs) : this(HeroDefs(), 128, 128, 64, 120, dirs) { }

        public Art(Dictionary<string, AnimDef> defs, int frameW, int frameH, int pivotX, int pivotY, params string[] dirs)
        {
            Defs = defs;
            FrameW = frameW;
            FrameH = frameH;
            PivotX = pivotX;
            PivotY = pivotY;
            foreach (var dir in dirs)
            {
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) continue;
                LoadDir(dir);
            }
        }

        void LoadDir(string dir)
        {
            foreach (var file in Directory.GetFiles(dir, "*.png"))
            {
                var parts = Path.GetFileNameWithoutExtension(file).Split('_');
                if (parts.Length < 3) continue;
                string anim = parts[1];
                int idx;
                if (!int.TryParse(parts[parts.Length - 1], out idx)) continue;
                if (idx < 0 || idx >= 16) continue;
                Bitmap[] arr;
                if (!frames.TryGetValue(anim, out arr)) { arr = new Bitmap[16]; frames[anim] = arr; }
                if (arr[idx] == null)
                {
                    try { arr[idx] = new Bitmap(file); } catch { }
                }
            }
        }

        public int FrameIndex(string anim, float t)
        {
            AnimDef d;
            if (!Defs.TryGetValue(anim, out d)) return 0;
            int f = (int)(t / Math.Max(0.01f, d.FrameTime));
            if (d.Loop) { f %= Math.Max(1, d.Frames); if (f < 0) f += d.Frames; }
            else f = Math.Min(f, d.Frames - 1);
            return Math.Max(0, f);
        }

        public int LastFrame(string anim)
        {
            AnimDef d;
            return Defs.TryGetValue(anim, out d) ? Math.Max(0, d.Frames - 1) : 0;
        }

        public bool Draw(Graphics g, string anim, int frame, float x, float y, float scale, bool flip)
        {
            return Draw(g, anim, frame, x, y, scale, flip, 1f, 0f);
        }

        public bool Draw(Graphics g, string anim, int frame, float x, float y, float scale, bool flip, float alpha)
        {
            return Draw(g, anim, frame, x, y, scale, flip, alpha, 0f);
        }

        public bool Draw(Graphics g, string anim, int frame, float x, float y, float scale, bool flip, float alpha, float flash)
        {
            Bitmap bmp;
            if (!TryGet(anim, frame, out bmp)) return false;
            var state = g.Save();
            g.TranslateTransform(x, y);
            if (flip) g.ScaleTransform(-1f, 1f);
            DrawBitmap(g, bmp, new RectangleF(-PivotX * scale, -PivotY * scale, FrameW * scale, FrameH * scale), alpha, flash);
            g.Restore(state);
            return true;
        }

        /// <summary>Draws a frame centred on its pivot instead of anchored by it (effects).</summary>
        public bool DrawCentered(Graphics g, string anim, int frame, float cx, float cy, float scale, float alpha, float flash)
        {
            Bitmap bmp;
            if (!TryGet(anim, frame, out bmp)) return false;
            var state = g.Save();
            g.TranslateTransform(cx, cy);
            DrawBitmap(g, bmp, new RectangleF(-FrameW * scale / 2f, -FrameH * scale / 2f, FrameW * scale, FrameH * scale), alpha, flash);
            g.Restore(state);
            return true;
        }

        static void DrawBitmap(Graphics g, Bitmap bmp, RectangleF dest, float alpha, float flash)
        {
            if (alpha >= 0.999f && flash <= 0.01f)
            {
                g.DrawImage(bmp, dest);
                return;
            }

            float t = Util.Clamp01(flash) * 0.55f;
            float s = 1f - t * 0.6f;
            using (var attrs = new ImageAttributes())
            {
                var cm = new ColorMatrix(new float[][]
                {
                    new float[] { s, 0, 0, 0, t },
                    new float[] { 0, s, 0, 0, t },
                    new float[] { 0, 0, s, 0, t },
                    new float[] { 0, 0, 0, alpha, 0 },
                    new float[] { 0, 0, 0, 0, 1 }
                });
                attrs.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                g.DrawImage(bmp, Rectangle.Round(dest), 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, attrs);
            }
        }

        bool TryGet(string anim, int frame, out Bitmap bmp)
        {
            bmp = null;
            Bitmap[] arr;
            if (!frames.TryGetValue(anim, out arr)) return false;
            if (frame < 0) frame = 0;
            if (frame >= arr.Length) frame = arr.Length - 1;
            for (int i = frame; i >= 0; i--) if (arr[i] != null) { bmp = arr[i]; return true; }
            for (int i = frame + 1; i < arr.Length; i++) if (arr[i] != null) { bmp = arr[i]; return true; }
            return false;
        }

        public void Dispose()
        {
            foreach (var kv in frames)
                foreach (var b in kv.Value)
                    if (b != null) b.Dispose();
            frames.Clear();
        }
    }

    public sealed class SaveData
    {
        public int TotalCoins;
        public int BestScore;
        public float BestTime;
        public int Runs;
        public readonly bool[] ChapterClear = new bool[3];

        static string FilePath
        {
            get
            {
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kestrel");
                Directory.CreateDirectory(dir);
                return Path.Combine(dir, "save.txt");
            }
        }

        public static SaveData Load()
        {
            var s = new SaveData();
            try
            {
                if (!File.Exists(FilePath)) return s;
                foreach (var line in File.ReadAllLines(FilePath))
                {
                    int i = line.IndexOf('=');
                    if (i <= 0) continue;
                    string k = line.Substring(0, i).Trim();
                    string v = line.Substring(i + 1).Trim();
                    if (k == "coins") int.TryParse(v, out s.TotalCoins);
                    else if (k == "best_score") int.TryParse(v, out s.BestScore);
                    else if (k == "best_time") float.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out s.BestTime);
                    else if (k == "runs") int.TryParse(v, out s.Runs);
                    else if (k.StartsWith("chapter") && k.Length == 8)
                    {
                        int ci;
                        if (int.TryParse(k.Substring(7), out ci) && ci >= 0 && ci < s.ChapterClear.Length)
                            s.ChapterClear[ci] = v == "1";
                    }
                }
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                File.WriteAllLines(FilePath, new[]
                {
                    "coins=" + TotalCoins,
                    "best_score=" + BestScore,
                    "best_time=" + BestTime.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                    "runs=" + Runs,
                    "chapter0=" + (ChapterClear[0] ? 1 : 0),
                    "chapter1=" + (ChapterClear[1] ? 1 : 0),
                    "chapter2=" + (ChapterClear[2] ? 1 : 0),
                });
            }
            catch { }
        }
    }

    public static class Util
    {
        public static float Approach(float v, float target, float delta)
        {
            if (v < target) { v += delta; if (v > target) v = target; }
            else if (v > target) { v -= delta; if (v < target) v = target; }
            return v;
        }

        public static float Clamp01(float v) { return v < 0f ? 0f : (v > 1f ? 1f : v); }

        public static Color Lerp(Color a, Color b, float t)
        {
            t = Clamp01(t);
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        public static float Dist2(float x1, float y1, float x2, float y2)
        {
            float dx = x2 - x1, dy = y2 - y1;
            return dx * dx + dy * dy;
        }
    }
}
