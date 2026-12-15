using System.Collections.Generic;
using System.Drawing;

namespace Kestrel
{
    public sealed class SpawnDef
    {
        public float X, Y, TriggerX;
        public EnemyType Type;
        public bool Spawned;
        public SpawnDef(float x, float y, EnemyType t, float triggerX = float.NaN)
        {
            X = x; Y = y; Type = t;
            TriggerX = float.IsNaN(triggerX) ? x - 880f : triggerX;
        }
    }

    /// <summary>
    /// A city-block lock-down barrier. It holds the hero until the enemies in its
    /// arena are down (with a short timeout so a stuck spawn can never soft-lock).
    /// </summary>
    public sealed class Gate
    {
        public float X;
        public float ArmDist = 900f;
        public bool Armed, Open;
        public bool Behind;   // boss arena: the barrier closes behind the hero, not in front
        public float OpenT, BlockT, ClearT;
    }

    public sealed class Level
    {
        public float Length = 11200f;
        public float GroundY = 560f;
        public float FinishX = 10850f;
        public string Scene = "city";
        public readonly List<RectangleF> Platforms = new List<RectangleF>();
        public readonly List<SpawnDef> Spawns = new List<SpawnDef>();
        public readonly List<Vec2> CoinSpots = new List<Vec2>();
        public readonly List<Vec2> HealthSpots = new List<Vec2>();
        public readonly List<Gate> Gates = new List<Gate>();

        public static Level CreateSlice()
        {
            var l = new Level();

            l.Platforms.Add(new RectangleF(900, 440, 230, 22));
            l.Platforms.Add(new RectangleF(1460, 402, 260, 22));
            l.Platforms.Add(new RectangleF(2060, 372, 210, 22));
            l.Platforms.Add(new RectangleF(2600, 432, 300, 22));
            l.Platforms.Add(new RectangleF(3560, 386, 250, 22));
            l.Platforms.Add(new RectangleF(4100, 330, 220, 22));
            l.Platforms.Add(new RectangleF(4480, 424, 280, 22));
            l.Platforms.Add(new RectangleF(5160, 388, 240, 22));
            l.Platforms.Add(new RectangleF(5680, 444, 210, 22));
            l.Platforms.Add(new RectangleF(6320, 400, 220, 22));
            l.Platforms.Add(new RectangleF(7500, 430, 260, 22));
            l.Platforms.Add(new RectangleF(8120, 382, 240, 22));
            l.Platforms.Add(new RectangleF(8700, 340, 220, 22));
            l.Platforms.Add(new RectangleF(9300, 420, 260, 22));
            l.Platforms.Add(new RectangleF(10400, 440, 220, 22));

            // lock-down barriers: [3000] first Brute, [7150] mid-level brawl,
            // [9950] last stand, [10220] Doom's arena (closes behind the hero)
            l.Gates.Add(new Gate { X = 3000f });
            l.Gates.Add(new Gate { X = 7150f });
            l.Gates.Add(new Gate { X = 9950f });
            l.Gates.Add(new Gate { X = 10280f, ArmDist = 100f, Behind = true });

            float g = l.GroundY;

            // section 1 - warm-up thugs and the first platform
            l.Spawns.Add(new SpawnDef(760, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(1180, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(1560, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(1720, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(2130, 372, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(2460, g, EnemyType.Brute));
            l.Spawns.Add(new SpawnDef(2830, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(2910, g, EnemyType.Thug));

            // section 2 - sentries, platforms, mixed squads
            l.Spawns.Add(new SpawnDef(3700, 386, EnemyType.Sentry));
            l.Spawns.Add(new SpawnDef(4040, g, EnemyType.Brute));
            l.Spawns.Add(new SpawnDef(4180, 330, EnemyType.Sentry));
            l.Spawns.Add(new SpawnDef(4720, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(4860, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(5250, 388, EnemyType.Sentry));
            l.Spawns.Add(new SpawnDef(5520, g, EnemyType.Brute));
            l.Spawns.Add(new SpawnDef(5880, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(6000, g, EnemyType.Sentry));
            l.Spawns.Add(new SpawnDef(6250, g, EnemyType.Thug));

            // gate 2 arena
            l.Spawns.Add(new SpawnDef(6400, 400, EnemyType.Sentry));
            l.Spawns.Add(new SpawnDef(6520, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(6700, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(6840, g, EnemyType.Brute));
            l.Spawns.Add(new SpawnDef(6970, g, EnemyType.Thug));

            // section 3 - the long climb toward the last stand
            l.Spawns.Add(new SpawnDef(7560, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(7720, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(7900, g, EnemyType.Brute));
            l.Spawns.Add(new SpawnDef(8200, 382, EnemyType.Sentry));
            l.Spawns.Add(new SpawnDef(8450, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(8620, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(8780, 340, EnemyType.Sentry));
            l.Spawns.Add(new SpawnDef(9000, g, EnemyType.Brute));

            // gate 3 arena - final stand
            l.Spawns.Add(new SpawnDef(9250, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(9450, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(9580, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(9700, g, EnemyType.Brute));
            l.Spawns.Add(new SpawnDef(9830, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(9880, g, EnemyType.Sentry));

            // boss arena - Doom holds the safehouse approach
            l.Spawns.Add(new SpawnDef(10520, g, EnemyType.Doom, 10100f));

            for (float x = 380; x < 10700; x += 150)
            {
                if (((int)(x / 150) % 5) == 0) continue;
                l.CoinSpots.Add(new Vec2(x, g - 62));
            }

            foreach (var p in l.Platforms)
            {
                float cx = p.Left + p.Width / 2f;
                l.CoinSpots.Add(new Vec2(cx - 40f, p.Top - 46f));
                l.CoinSpots.Add(new Vec2(cx, p.Top - 64f));
                l.CoinSpots.Add(new Vec2(cx + 40f, p.Top - 46f));
            }

            // medkits: one before each lock-down arena and two before Doom
            l.HealthSpots.Add(new Vec2(2820f, g - 54f));
            l.HealthSpots.Add(new Vec2(6940f, g - 54f));
            l.HealthSpots.Add(new Vec2(9080f, g - 54f));
            l.HealthSpots.Add(new Vec2(10120f, g - 54f));
            l.HealthSpots.Add(new Vec2(10260f, g - 54f));

            return l;
        }

        /// <summary>
        /// Chapter 1 playground: daylight Queens rooftops, Doombot prototypes and a
        /// single lock-down gate. Story/dialogue hooks land on top of this.
        /// </summary>
        public static Level CreateQueens()
        {
            var l = new Level
            {
                Scene = "queens",
                Length = 4200f,
                GroundY = 560f,
                FinishX = 4080f
            };

            float g = l.GroundY;

            l.Platforms.Add(new RectangleF(700, 440, 200, 22));
            l.Platforms.Add(new RectangleF(1200, 392, 220, 22));
            l.Platforms.Add(new RectangleF(1700, 430, 240, 22));
            l.Platforms.Add(new RectangleF(2300, 380, 220, 22));
            l.Platforms.Add(new RectangleF(3000, 420, 260, 22));
            l.Platforms.Add(new RectangleF(3500, 392, 200, 22));

            l.Gates.Add(new Gate { X = 2600f });

            l.Spawns.Add(new SpawnDef(640, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(980, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(1350, g, EnemyType.Doombot));
            l.Spawns.Add(new SpawnDef(1750, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(2100, g, EnemyType.Doombot));

            l.Spawns.Add(new SpawnDef(2430, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(2520, g, EnemyType.Doombot));
            l.Spawns.Add(new SpawnDef(2560, g, EnemyType.Thug));

            l.Spawns.Add(new SpawnDef(2960, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(3300, g, EnemyType.Doombot));
            l.Spawns.Add(new SpawnDef(3620, g, EnemyType.Thug));
            l.Spawns.Add(new SpawnDef(3800, g, EnemyType.Thug));

            for (float x = 320; x < 4000; x += 150)
            {
                if (((int)(x / 150) % 4) == 0) continue;
                l.CoinSpots.Add(new Vec2(x, g - 62));
            }

            foreach (var p in l.Platforms)
            {
                float cx = p.Left + p.Width / 2f;
                l.CoinSpots.Add(new Vec2(cx - 34f, p.Top - 44f));
                l.CoinSpots.Add(new Vec2(cx + 34f, p.Top - 44f));
            }

            l.HealthSpots.Add(new Vec2(2180f, g - 54f));
            l.HealthSpots.Add(new Vec2(3350f, g - 54f));

            return l;
        }
    }
}
