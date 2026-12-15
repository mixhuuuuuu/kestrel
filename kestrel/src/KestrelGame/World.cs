using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace Kestrel
{
    public enum Phase { Title, Help, Chapters, Cutscene, Playing, Paused, Complete, GameOver }

    public sealed class RunResult
    {
        public float Time;
        public int Score, Coins, Kills;
        public bool NewBest;
    }

    public sealed partial class World : IDisposable
    {
        public Phase Phase = Phase.Title;
        public int MenuIndex;
        public bool ExitRequested;

        public Level Level;
        public Player Player;
        public readonly List<Enemy> Enemies = new List<Enemy>();
        public readonly List<string> GateLog = new List<string>();
        public readonly List<Pickup> Pickups = new List<Pickup>();
        public readonly List<Projectile> Projectiles = new List<Projectile>();
        public readonly List<Particle> Particles = new List<Particle>();
        public readonly List<Ghost> Ghosts = new List<Ghost>();

        public float CamX, Time, Elapsed, Shake, HitFlash;
        public int Score, Coins, Kills, Combo;
        public float ComboT;
        public RunResult Result;

        public readonly Art Art;
        public readonly Dictionary<EnemyType, Art> EnemyArt = new Dictionary<EnemyType, Art>();
        public Backdrop Bg;
        public StoryPlayer Story;
        /// <summary>True when the current caption sequence is an epilogue that ends on the results screen.</summary>
        public bool StoryReturnsToComplete;
        public int Chapter;
        public int ChapterPick;
        public readonly SaveData Save;

        int nextEnemyId = 1;

        public World()
        {
            Save = SaveData.Load();
            Art = new Art(
                Path.Combine(AppContext.BaseDirectory, "art", "frames"),
                Path.Combine(Environment.CurrentDirectory, "art", "frames"),
                Path.Combine(Environment.CurrentDirectory, "kestrel", "art", "frames"));
            EnemyArt[EnemyType.Thug] = LoadEnemyArt("thug", 92);
            EnemyArt[EnemyType.Brute] = LoadEnemyArt("brute", 120);
            EnemyArt[EnemyType.Sentry] = LoadEnemyArt("sentry", 62);
            EnemyArt[EnemyType.Doom] = LoadEnemyArt("doom", 138);
            EnemyArt[EnemyType.Doombot] = LoadEnemyArt("doombot", 110);
            Level = Level.CreateQueens();
            Bg = Backdrop.Load(Level.Scene);
            Player = new Player();
            Player.Reset(220f, Level.GroundY);
        }

        static Art LoadEnemyArt(string dir, int height)
        {
            var defs = EnemyDefs(dir);
            return new Art(defs, 192, 192, 96, 168,
                Path.Combine(AppContext.BaseDirectory, "art", "frames", dir),
                Path.Combine(Environment.CurrentDirectory, "art", "frames", dir),
                Path.Combine(Environment.CurrentDirectory, "kestrel", "art", "frames", dir));
        }

        static Dictionary<string, AnimDef> EnemyDefs(string kind)
        {
            var d = new Dictionary<string, AnimDef>(StringComparer.OrdinalIgnoreCase);
            if (kind == "thug")
            {
                d["idle"] = new AnimDef(8, 0.17f, true);
                d["walk"] = new AnimDef(8, 0.10f, true);
                d["run"] = new AnimDef(8, 0.065f, true);
                d["windup"] = new AnimDef(1, 0.2f, false);
                d["strike"] = new AnimDef(2, 0.09f, false);
                d["hurt"] = new AnimDef(2, 0.12f, false);
                d["down"] = new AnimDef(3, 0.13f, false);
            }
            else if (kind == "brute")
            {
                d["idle"] = new AnimDef(8, 0.22f, true);
                d["walk"] = new AnimDef(8, 0.14f, true);
                d["charge"] = new AnimDef(8, 0.075f, true);
                d["windup"] = new AnimDef(1, 0.2f, false);
                d["strike"] = new AnimDef(2, 0.12f, false);
                d["hurt"] = new AnimDef(2, 0.14f, false);
                d["down"] = new AnimDef(3, 0.15f, false);
            }
            else if (kind == "sentry")
            {
                d["hover"] = new AnimDef(8, 0.10f, true);
                d["strafe"] = new AnimDef(8, 0.09f, true);
                d["attack"] = new AnimDef(6, 0.055f, false);
                d["down"] = new AnimDef(4, 0.10f, false);
            }
            else if (kind == "doombot")
            {
                d["idle"] = new AnimDef(8, 0.20f, true);
                d["walk"] = new AnimDef(8, 0.13f, true);
                d["strike"] = new AnimDef(8, 0.10f, false);
                d["countdown"] = new AnimDef(8, 0.37f, false);
                d["detonate"] = new AnimDef(8, 0.06f, false);
                d["down"] = new AnimDef(8, 0.12f, false);
            }
            else
            {
                d["idle"] = new AnimDef(8, 0.16f, true);
                d["walk"] = new AnimDef(8, 0.11f, true);
                d["run"] = new AnimDef(8, 0.07f, true);
                d["windup"] = new AnimDef(1, 0.2f, false);
                d["strike"] = new AnimDef(2, 0.10f, false);
                d["slam"] = new AnimDef(3, 0.12f, false);
                d["shoot"] = new AnimDef(2, 0.10f, false);
                d["hurt"] = new AnimDef(2, 0.12f, false);
                d["down"] = new AnimDef(3, 0.12f, false);
                d["victory"] = new AnimDef(8, 0.12f, true);
            }
            return d;
        }

        public void StartRun()
        {
            StartRun(Level.CreateQueens());
        }

        public void StartRun(Level level)
        {
            StoryReturnsToComplete = false;
            Level = level;
            if (Bg != null) { Bg.Dispose(); Bg = null; }
            Bg = Backdrop.Load(Level.Scene);
            GateLog.Clear();
            Player.Reset(220f, Level.GroundY);
            Enemies.Clear();
            Pickups.Clear();
            Projectiles.Clear();
            Particles.Clear();
            Ghosts.Clear();
            foreach (var c in Level.CoinSpots)
                Pickups.Add(new Pickup { X = c.X, Y = c.Y, Value = 1 });
            foreach (var c in Level.HealthSpots)
                Pickups.Add(new Pickup { X = c.X, Y = c.Y, HealthPack = true });
            CamX = 0f;
            Elapsed = 0f;
            Score = 0;
            Coins = 0;
            Kills = 0;
            Combo = 0;
            ComboT = 0f;
            Shake = 0f;
            HitFlash = 0f;
            Result = null;
            MenuIndex = 0;
            Save.Runs++;
            Save.Save();
            Phase = Phase.Playing;
        }

        public void Update(float dt, InputState input)
        {
            Time += dt;
            if (Shake > 0f) Shake = Math.Max(0f, Shake - dt * 26f);
            if (HitFlash > 0f) HitFlash = Math.Max(0f, HitFlash - dt * 3f);

            switch (Phase)
            {
                case Phase.Title: UpdateTitle(input); break;
                case Phase.Help:
                    if (input.BackPressed || input.ConfirmPressed) Phase = Phase.Title;
                    break;
                case Phase.Chapters: UpdateChapters(input); break;
                case Phase.Cutscene: UpdateCutscene(dt, input); break;
                case Phase.Playing: UpdatePlay(dt, input); break;
                case Phase.Paused: UpdatePause(input); break;
                case Phase.Complete: UpdateComplete(input); break;
                case Phase.GameOver: UpdateGameOver(input); break;
            }

            UpdateParticles(dt);
            UpdateGhosts(dt);
        }

        void UpdateTitle(InputState input)
        {
            if (input.Up || input.Down)
            {
                if (input.Up) MenuIndex = (MenuIndex + 2) % 3;
                else MenuIndex = (MenuIndex + 1) % 3;
            }
            if (input.BackPressed) { ExitRequested = true; return; }
            if (input.ConfirmPressed)
            {
                if (MenuIndex == 0) { Phase = Phase.Chapters; ChapterPick = 0; }
                else if (MenuIndex == 1) Phase = Phase.Help;
                else ExitRequested = true;
            }
        }

        void UpdateChapters(InputState input)
        {
            if (input.Up) ChapterPick = (ChapterPick + 2) % 3;
            else if (input.Down) ChapterPick = (ChapterPick + 1) % 3;

            if (input.BackPressed) { Phase = Phase.Title; MenuIndex = 0; return; }
            if (input.ConfirmPressed && ChapterPick == 0) BeginChapter1();
        }

        /// <summary>
        /// Chapter 1: cold open captions, then the Queens rooftops run the captions
        /// are talking about. Chapter 2 and 3 are selectable but locked in this build.
        /// </summary>
        public void BeginChapter1()
        {
            Chapter = 0;
            StoryReturnsToComplete = false;
            StartRun(Level.CreateQueens());
            Story = new StoryPlayer(StoryPlayer.Chapter1());
            Phase = Phase.Cutscene;
        }

        void UpdateCutscene(float dt, InputState input)
        {
            if (Story == null) { Phase = Phase.Playing; return; }
            Story.Update(dt, input.ConfirmPressed || input.PunchPressed, input.BackPressed);
            if (!Story.Done) return;
            Phase = StoryReturnsToComplete ? Phase.Complete : Phase.Playing;
            if (StoryReturnsToComplete) MenuIndex = 0;
        }

        /// <summary>True when the player has cleared the chapter that is loaded.</summary>
        public bool ChapterCleared
        {
            get
            {
                int i = Chapter;
                return i >= 0 && i < Save.ChapterClear.Length && Save.ChapterClear[i];
            }
        }

        void UpdatePause(InputState input)
        {
            if (input.Up) MenuIndex = (MenuIndex + 2) % 3;
            if (input.Down) MenuIndex = (MenuIndex + 1) % 3;
            if (input.BackPressed || input.PausePressed) { Phase = Phase.Playing; return; }
            if (input.ConfirmPressed)
            {
                if (MenuIndex == 0) Phase = Phase.Playing;
                else if (MenuIndex == 1) StartRun();
                else { Phase = Phase.Title; MenuIndex = 0; }
            }
        }

        void UpdateComplete(InputState input)
        {
            if (input.ConfirmPressed || input.BackPressed) { Phase = Phase.Title; MenuIndex = 0; }
        }

        void UpdateGameOver(InputState input)
        {
            if (input.BackPressed) { Phase = Phase.Title; MenuIndex = 0; return; }
            if (input.ConfirmPressed) StartRun();
        }

        void UpdatePlay(float dt, InputState input)
        {
            Elapsed += dt;

            if (input.PausePressed) { Phase = Phase.Paused; MenuIndex = 0; return; }

            Player.Update(dt, input, this);

            UpdateGates(dt);

            float camTarget = Player.X - 430f;
            CamX += (camTarget - CamX) * Math.Min(1f, dt * 7f);
            CamX = Math.Max(0f, Math.Min(CamX, Level.Length - 1280f));

            foreach (var sp in Level.Spawns)
            {
                if (!sp.Spawned && Player.X > sp.TriggerX)
                {
                    sp.Spawned = true;
                    var e = new Enemy { Id = nextEnemyId++, X = sp.X, Y = sp.Y };
                    e.Configure(sp.Type);
                    e.HomeY = sp.Type == EnemyType.Sentry ? Level.GroundY - 100f : sp.Y;
                    Enemies.Add(e);
                }
            }

            for (int i = Enemies.Count - 1; i >= 0; i--)
            {
                var e = Enemies[i];
                if (e.Dead)
                {
                    e.DeathT += dt;
                    if (e.DeathT > 0.9f) Enemies.RemoveAt(i);
                    continue;
                }
                e.Update(dt, this);
            }

            for (int i = Projectiles.Count - 1; i >= 0; i--)
            {
                var pr = Projectiles[i];
                pr.Life -= dt;
                pr.X += pr.VX * dt;
                pr.Y += pr.VY * dt;
                if (pr.Life <= 0f || pr.X < CamX - 200f || pr.X > CamX + 1500f)
                {
                    Projectiles.RemoveAt(i);
                    continue;
                }
                if (Player.Invuln <= 0f && Player.DashT <= 0f && !Player.Dead && pr.Rect.IntersectsWith(Player.BodyRect))
                {
                    DamagePlayer(pr.Damage, pr.X);
                    Projectiles.RemoveAt(i);
                }
            }

            for (int i = Pickups.Count - 1; i >= 0; i--)
            {
                var pk = Pickups[i];
                pk.T += dt;
                if (Math.Abs(pk.X - Player.X) < 42f && Math.Abs(pk.Y - (Player.Y - 48f)) < 58f)
                {
                    Pickups.RemoveAt(i);
                    if (pk.HealthPack)
                    {
                        Player.Health = Math.Min(Player.MaxHealth, Player.Health + pk.Heal);
                        SpawnSpark(pk.X, pk.Y, Color.FromArgb(80, 220, 200), 12);
                    }
                    else
                    {
                        Coins += pk.Value;
                        Score += 5 * pk.Value;
                        SpawnSpark(pk.X, pk.Y, Color.FromArgb(242, 196, 80), 6);
                    }
                }
            }

            ResolvePunchHits();

            if (ComboT > 0f)
            {
                ComboT -= dt;
                if (ComboT <= 0f) Combo = 0;
            }

            if (Player.Health <= 0 && !Player.Dead)
            {
                Player.Dead = true;
                Phase = Phase.GameOver;
                MenuIndex = 0;
                Save.Save();
            }
            else if (Player.X >= Level.FinishX)
            {
                FinishRun();
            }
        }

        void UpdateGates(float dt)
        {
            foreach (var gate in Level.Gates)
            {
                if (gate.Open) { gate.OpenT += dt; continue; }

                if (!gate.Armed)
                {
                    if (gate.Behind) { if (Player.X > gate.X + gate.ArmDist) gate.Armed = true; }
                    else if (Player.X > gate.X - gate.ArmDist) gate.Armed = true;
                }

                if (gate.Armed)
                {
                    bool anyAlive = false;
                    foreach (var e in Enemies)
                    {
                        if (e.Dead) continue;
                        if (e.X > gate.X - 700f && e.X < gate.X + 340f) { anyAlive = true; break; }
                    }

                    if (anyAlive) gate.ClearT = 0f;
                    else gate.ClearT += dt;

                    if (gate.ClearT > 0.45f || (!gate.Behind && gate.BlockT > 15f))
                    {
                        string left = "";
                        foreach (var e in Enemies)
                            if (!e.Dead && e.X > gate.X - 700f && e.X < gate.X + 340f)
                                left += e.Type + "@" + e.X.ToString("0") + " hp" + e.Health + " ";
                        GateLog.Add("gate " + gate.X.ToString("0") + " opened: blocked "
                            + gate.BlockT.ToString("0.0") + "s, still inside: " + (left.Length == 0 ? "none" : left.Trim()));
                        gate.Open = true;
                        gate.OpenT = 0f;
                        Shake = Math.Max(Shake, 5f);
                        SpawnSpark(gate.X, Level.GroundY - 110f, Color.FromArgb(242, 196, 80), 14);
                        continue;
                    }
                }

                if (gate.Behind)
                {
                    // barrier sits behind the hero: only stop them running back out
                    if (gate.Armed && Player.X > gate.X - 40f && Player.X < gate.X + 34f)
                    {
                        Player.X = gate.X + 34f;
                        if (Player.VX < 0f) Player.VX = 0f;
                    }
                    continue;
                }

                if (Player.X > gate.X - 50f && Player.X < gate.X + 44f)
                {
                    Player.X = gate.X - 50f;
                    if (Player.VX > 0f) Player.VX = 0f;
                    if (gate.Armed) gate.BlockT += dt;
                }
            }
        }

        void FinishRun()
        {
            int timeBonus = Math.Max(0, (int)((150f - Elapsed) * 4f));
            Score += timeBonus;

            Result = new RunResult
            {
                Time = Elapsed,
                Coins = Coins,
                Kills = Kills,
                Score = Score
            };

            if (Score > Save.BestScore) { Save.BestScore = Score; Result.NewBest = true; }
            if (Save.BestTime <= 0f || Elapsed < Save.BestTime) Save.BestTime = Elapsed;
            Save.TotalCoins += Coins;
            if (Level.Scene == "queens" && Chapter >= 0 && Chapter < Save.ChapterClear.Length)
                Save.ChapterClear[Chapter] = true;
            Save.Save();

            Shake = 6f;

            if (Level.Scene == "queens" && Chapter >= 0)
            {
                // chapter 1 ends on the blast: play the epilogue before the results card
                Story = new StoryPlayer(StoryPlayer.Chapter1Outro());
                StoryReturnsToComplete = true;
                Phase = Phase.Cutscene;
            }
            else
            {
                Phase = Phase.Complete;
                MenuIndex = 0;
            }
        }

        void ResolvePunchHits()
        {
            if (!Player.AttackActive) return;
            var box = Player.AttackBox;
            foreach (var e in Enemies)
            {
                if (e.Dead || !e.Active) continue;
                if (Player.HitThisAttack.Contains(e.Id)) continue;
                if (!box.IntersectsWith(e.BodyRect)) continue;
                Player.HitThisAttack.Add(e.Id);
                DamageEnemy(e, Player.CurrentPunchDamage, 1f, Player.PunchIndex == 3);
            }
        }

        public void DoBurst(Player p)
        {
            Shake = Math.Max(Shake, 10f);
            SpawnRing(p.X, p.Y - 50f, Color.FromArgb(242, 166, 51));
            foreach (var e in Enemies)
            {
                if (e.Dead || !e.Active) continue;
                float cy = e.BodyRect.Top + e.BodyRect.Height / 2f;
                if (Util.Dist2(e.X, cy, p.X, p.Y - 50f) <= 210f * 210f)
                    DamageEnemy(e, 55, e.X >= p.X ? 1f : -1f, true);
            }
        }

        public bool CanClaimAttack(Enemy e)
        {
            if (e.HasToken || e.Type == EnemyType.Doom) return true; // boss ignores the queue
            bool sentry = e.Type == EnemyType.Sentry;
            int cap = sentry ? 1 : 2;
            int used = 0;
            foreach (var o in Enemies)
                if (o != e && !o.Dead && o.HasToken && Math.Abs(o.X - Player.X) < 1300f
                    && (o.Type == EnemyType.Sentry) == sentry) used++;
            return used < cap;
        }

        public bool ClaimAttackToken(Enemy e)
        {
            if (!CanClaimAttack(e)) return false;
            e.HasToken = true;
            return true;
        }

        public void ReleaseAttackToken(Enemy e) { e.HasToken = false; }

        public void DamageEnemy(Enemy e, int dmg, float dir, bool heavy)
        {
            if (e.Dead) return;

            e.Health -= dmg;
            e.Flash = 1f;
            e.HurtT = heavy ? 0.36f : 0.22f;
            e.VX = dir * (heavy ? 560f : 230f);
            e.VY = heavy ? -300f : -70f;
            e.State = 0;
            e.StateT = 0f;
            e.HasToken = false;

            if (e.Type == EnemyType.Doom)
            {
                // the boss plants his feet: reduced knockback and stun
                e.VX = dir * 70f;
                e.VY = 0f;
                e.HurtT = Math.Min(e.HurtT, 0.14f);
            }

            // Doombot: a solid hit lights the fuse, so the fight is "hit it and back off".
            if (e.Type == EnemyType.Doombot && e.FuseT <= 0f && e.Health > 0 && (e.Health <= 20 || heavy))
                e.FuseT = Enemy.FuseTime;

            Combo++;
            ComboT = 2.2f;
            Score += 10 + Math.Min(40, Combo * 2);
            SpawnSpark(e.X, e.BodyRect.Top + e.BodyRect.Height * 0.4f,
                Color.FromArgb(255, 220, 120), heavy ? 14 : 8);

            if (e.Health <= 0)
            {
                if (e.Type == EnemyType.Doombot)
                {
                    ExplodeDoombot(e);
                    return;
                }

                e.Dead = true;
                e.DeathT = 0f;
                Kills++;
                Score += e.Type == EnemyType.Doom ? 1200 : 100;
                Pickups.Add(new Pickup
                {
                    X = e.X,
                    Y = e.Y - 30f,
                    Value = e.Type == EnemyType.Doom ? 25
                        : e.Type == EnemyType.Brute ? 5
                        : e.Type == EnemyType.Sentry ? 3 : 2
                });
                SpawnSpark(e.X, e.Y - 40f, Color.FromArgb(242, 166, 51), e.Type == EnemyType.Doom ? 46 : 20);
                if (e.Type == EnemyType.Doom)
                {
                    Pickups.Add(new Pickup { X = e.X, Y = e.Y - 40f, HealthPack = true, Heal = 40 });
                    HitFlash = 0.6f;
                }
                Shake = Math.Max(Shake, e.Type == EnemyType.Doom ? 14f : heavy ? 8f : 4f);
            }
        }

        /// <summary>
        /// A Doombot reaching the end of its fuse. Damages the hero inside the blast,
        /// throws armour plates around, and leaves a dead shell for the "down" row.
        /// </summary>
        public void ExplodeDoombot(Enemy e)
        {
            if (e.Dead) return;

            e.Dead = true;
            e.DeathT = 0f;
            e.FuseT = 0f;
            e.HasToken = false;
            e.Anim = "down";
            e.Frame = 7;
            Kills++;
            Score += 150;
            Pickups.Add(new Pickup { X = e.X, Y = e.Y - 30f, Value = 3 });

            float dist = Math.Abs(Player.X - e.X);
            if (!Player.Dead && dist < 170f && Math.Abs(Player.Y - e.Y) < 140f)
                DamagePlayer(dist < 80f ? 22 : 12, e.X);

            SpawnSpark(e.X, e.Y - 62f, Color.FromArgb(255, 244, 216), 26);
            SpawnSpark(e.X, e.Y - 50f, Color.FromArgb(242, 166, 51), 18);
            SpawnSpark(e.X, e.Y - 76f, Color.FromArgb(126, 222, 232), 10);
            Shake = Math.Max(Shake, 11f);
            HitFlash = Math.Max(HitFlash, 0.35f);
            GateLog.Add("doombot detonated at x=" + e.X.ToString("0"));
        }

        public void DamagePlayer(int dmg, float fromX)
        {            if (Player.Dead) return;
            if (Player.Invuln > 0f || Player.DashT > 0f) return;

            Player.Health -= dmg;
            Player.Invuln = 0.9f;
            Player.HurtT = 0.32f;
            Player.VX = -160f;
            Player.VY = -260f;
            Player.OnGround = false;
            Combo = 0;
            ComboT = 0f;
            Shake = Math.Max(Shake, 9f);
            HitFlash = 1f;
            SpawnSpark(Player.X, Player.Y - 50f, Color.FromArgb(220, 90, 80), 12);

            if (Player.Health < 0) Player.Health = 0;
        }

        public void SpawnDust(float x, float y, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float a = (float)(rng.NextDouble() * Math.PI);
                float sp = 40f + (float)rng.NextDouble() * 90f;
                Particles.Add(new Particle
                {
                    X = x + (float)(rng.NextDouble() * 20 - 10),
                    Y = y - 4f,
                    VX = (float)Math.Cos(a) * sp * (rng.NextDouble() < 0.5 ? -1f : 1f),
                    VY = -(float)Math.Sin(a) * sp * 0.6f,
                    Life = 0.35f + (float)rng.NextDouble() * 0.25f,
                    MaxLife = 0.6f,
                    Size = 2f + (float)rng.NextDouble() * 3f,
                    Color = Color.FromArgb(150, 190, 200, 205)
                });
            }
        }

        public void SpawnSpark(float x, float y, Color c, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float a = (float)(rng.NextDouble() * Math.PI * 2);
                float sp = 90f + (float)rng.NextDouble() * 320f;
                Particles.Add(new Particle
                {
                    X = x,
                    Y = y,
                    VX = (float)Math.Cos(a) * sp,
                    VY = (float)Math.Sin(a) * sp,
                    Life = 0.22f + (float)rng.NextDouble() * 0.3f,
                    MaxLife = 0.52f,
                    Size = 1.5f + (float)rng.NextDouble() * 3f,
                    Color = c
                });
            }
        }

        public void SpawnRing(float x, float y, Color c)
        {
            for (int i = 0; i < 26; i++)
            {
                float a = i / 26f * (float)Math.PI * 2f;
                float sp = 300f + (float)rng.NextDouble() * 160f;
                Particles.Add(new Particle
                {
                    X = x,
                    Y = y,
                    VX = (float)Math.Cos(a) * sp,
                    VY = (float)Math.Sin(a) * sp * 0.8f,
                    Life = 0.35f,
                    MaxLife = 0.35f,
                    Size = 3f,
                    Color = c
                });
            }
        }

        public void SpawnMuzzle(float x, float y, Color c)
        {
            SpawnSpark(x, y, c, 5);
        }

        public void SpawnProjectile(float x, float y, float tx, float ty, float speed, int damage)
        {
            float dx = tx - x;
            float dy = ty - y;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 1f) len = 1f;
            Projectiles.Add(new Projectile
            {
                X = x,
                Y = y,
                VX = dx / len * speed,
                VY = dy / len * speed,
                Damage = damage,
                Life = 4f
            });
        }

        public void SpawnSlash(float x, float y, float facing)
        {
            for (int i = 0; i < 6; i++)
            {
                Particles.Add(new Particle
                {
                    X = x,
                    Y = y + (float)(rng.NextDouble() * 26 - 13),
                    VX = facing * (120f + (float)rng.NextDouble() * 160f),
                    VY = (float)(rng.NextDouble() * 60 - 30),
                    Life = 0.18f,
                    MaxLife = 0.18f,
                    Size = 2f,
                    Color = Color.FromArgb(230, 230, 120, 90)
                });
            }
        }

        public void SpawnGhost(float x, float y, string anim, int frame)
        {
            Ghosts.Add(new Ghost { X = x, Y = y, Anim = anim, Frame = frame });
        }

        void UpdateParticles(float dt)
        {
            for (int i = Particles.Count - 1; i >= 0; i--)
            {
                var p = Particles[i];
                p.Life -= dt;
                if (p.Life <= 0f) { Particles.RemoveAt(i); continue; }
                p.X += p.VX * dt;
                p.Y += p.VY * dt;
                p.VY += 520f * dt;
                p.VX *= 1f - Math.Min(1f, 2.4f * dt);
            }
        }

        void UpdateGhosts(float dt)
        {
            for (int i = Ghosts.Count - 1; i >= 0; i--)
            {
                Ghosts[i].Life += dt;
                if (Ghosts[i].Life >= Ghosts[i].MaxLife) Ghosts.RemoveAt(i);
            }
        }

        readonly Random rng = new Random(20260101);

        public void Dispose()
        {
            Art.Dispose();
            if (Bg != null) { Bg.Dispose(); Bg = null; }
            DisposeVisuals();
        }

        partial void DisposeVisuals();
    }
}
