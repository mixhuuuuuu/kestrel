using System;
using System.Collections.Generic;
using System.Drawing;

namespace Kestrel
{
    public sealed class Player
    {
        public const float Gravity = 2300f;
        public const float RunSpeed = 250f;
        public const float JumpSpeed = 860f;
        public const float BodyW = 44f, BodyH = 96f;

        public float X, Y, VX, VY;
        public bool OnGround;
        public int Health = MaxHealth;
        public const int MaxHealth = 100;

        public float Invuln, HurtT, DashT, DashCd, SpecialCd, BurstT, LandT, TrailT;
        public bool BurstDone;
        public int PunchIndex;
        public float AttackT, AttackDur;
        public bool ChainQueued;
        public int AttackSerial;
        public readonly HashSet<int> HitThisAttack = new HashSet<int>();

        public float Coyote, JumpBuffer;
        public float AnimT;
        public float Facing = 1f;
        public string Anim = "idle";
        public int Frame;
        public bool Dead;

        public static readonly float[] PunchDur = { 0f, 0.30f, 0.30f, 0.42f };
        public static readonly float[] PunchStart = { 0f, 0.07f, 0.07f, 0.12f };
        public static readonly float[] PunchEnd = { 0f, 0.17f, 0.17f, 0.26f };
        public static readonly int[] PunchDamage = { 0, 9, 11, 18 };

        public RectangleF BodyRect { get { return new RectangleF(X - BodyW / 2f, Y - BodyH, BodyW, BodyH); } }

        public bool AttackActive
        {
            get
            {
                if (AttackT <= 0f || PunchIndex <= 0) return false;
                float e = AttackDur - AttackT;
                return e >= PunchStart[PunchIndex] && e <= PunchEnd[PunchIndex];
            }
        }

        public int CurrentPunchDamage { get { return PunchIndex >= 1 && PunchIndex <= 3 ? PunchDamage[PunchIndex] : 0; } }

        public RectangleF AttackBox
        {
            get
            {
                float h = PunchIndex == 3 ? 76f : 72f;
                float w = PunchIndex == 3 ? 104f : 88f;
                float x = Facing >= 0f ? X + 2f : X - 2f - w;
                return new RectangleF(x, Y - 96f + (PunchIndex == 3 ? 0f : 2f), w, h);
            }
        }

        public void Reset(float x, float y)
        {
            X = x; Y = y; VX = 0f; VY = 0f; OnGround = true;
            Health = MaxHealth; Invuln = 0f; HurtT = 0f; DashT = 0f; DashCd = 0f;
            SpecialCd = 0f; BurstT = 0f; BurstDone = false; LandT = 0f; TrailT = 0f;
            PunchIndex = 0; AttackT = 0f; AttackDur = 0f; ChainQueued = false;
            Coyote = 0f; JumpBuffer = 0f; AnimT = 0f; Anim = "idle"; Frame = 0;
            Dead = false; HitThisAttack.Clear(); AttackSerial = 0;
        }

        public void Update(float dt, InputState input, World w)
        {
            if (Dead) return;

            if (Invuln > 0f) Invuln -= dt;
            if (HurtT > 0f) HurtT -= dt;
            if (DashCd > 0f) DashCd -= dt;
            if (SpecialCd > 0f) SpecialCd -= dt;
            if (LandT > 0f) LandT -= dt;
            if (DashT > 0f) DashT -= dt;
            AnimT += dt;

            if (AttackT > 0f)
            {
                AttackT -= dt;
                if (AttackT <= 0f)
                {
                    if (ChainQueued && PunchIndex < 3) StartPunch(PunchIndex + 1);
                    else { PunchIndex = 0; ChainQueued = false; AttackT = 0f; }
                }
            }

            if (BurstT > 0f)
            {
                BurstT -= dt;
                if (!BurstDone && BurstT <= 0.34f) { BurstDone = true; w.DoBurst(this); }
            }

            bool canAct = HurtT <= 0f;

            if (input.JumpPressed) JumpBuffer = 0.12f;
            if (JumpBuffer > 0f) JumpBuffer -= dt;
            if (OnGround) Coyote = 0.10f; else if (Coyote > 0f) Coyote -= dt;

            if (canAct && DashT <= 0f && JumpBuffer > 0f && Coyote > 0f)
            {
                VY = -JumpSpeed;
                OnGround = false;
                Coyote = 0f;
                JumpBuffer = 0f;
                w.SpawnDust(X, Y, 6);
            }

            if (!input.JumpHeld && VY < -320f) VY += Gravity * dt * 2.2f;

            if (canAct)
            {
                if (input.Left && !input.Right) Facing = -1f;
                else if (input.Right && !input.Left) Facing = 1f;

                if (input.PunchPressed && DashT <= 0f && BurstT <= 0f)
                {
                    if (AttackT <= 0f && PunchIndex == 0)
                    {
                        FaceNearest(w);
                        StartPunch(1);
                    }
                    else if (PunchIndex >= 1 && PunchIndex < 3) ChainQueued = true;
                }

                if (input.SpecialPressed && SpecialCd <= 0f && AttackT <= 0f && DashT <= 0f && BurstT <= 0f)
                {
                    BurstT = 0.55f;
                    BurstDone = false;
                    SpecialCd = 7f;
                    PunchIndex = 0; AttackT = 0f; ChainQueued = false;
                    w.SpawnRing(X, Y - 50f, Color.FromArgb(242, 166, 51));
                }

                if (input.DashPressed && DashCd <= 0f && DashT <= 0f && AttackT <= 0f && BurstT <= 0f)
                {
                    DashT = 0.20f;
                    DashCd = 1.10f;
                    w.SpawnDust(X, Y, 10);
                }
            }

            float target;
            if (DashT > 0f) target = 980f * Facing;
            else
            {
                target = 0f;
                if (input.Right && !input.Left) target = RunSpeed + 150f;
                else if (input.Left && !input.Right) target = -(RunSpeed + 150f);
                if (AttackT > 0f) target *= 0.30f;
                if (BurstT > 0f) target *= 0.15f;
                if (HurtT > 0f) target = 0f;
            }
            float accel = OnGround ? 3200f : 1600f;
            if (DashT > 0f) accel = 12000f;
            VX = Util.Approach(VX, target, accel * dt);

            if (DashT > 0f) VY = 0f;
            else
            {
                VY += Gravity * dt;
                if (VY > 1500f) VY = 1500f;
            }

            float prevY = Y;
            X += VX * dt;
            Y += VY * dt;

            bool wasAir = !OnGround;
            OnGround = false;

            foreach (var p in w.Level.Platforms)
            {
                if (VY >= 0f && prevY <= p.Top + 2f && Y >= p.Top && X + 18f > p.Left && X - 18f < p.Right)
                {
                    Y = p.Top;
                    VY = 0f;
                    OnGround = true;
                    break;
                }
            }
            if (Y >= w.Level.GroundY) { Y = w.Level.GroundY; VY = 0f; OnGround = true; }
            if (wasAir && OnGround) { LandT = 0.12f; w.SpawnDust(X, Y, 4); }

            if (X < 40f) { X = 40f; if (VX < 0f) VX = 0f; }

            if (DashT > 0f)
            {
                TrailT += dt;
                if (TrailT > 0.03f) { TrailT = 0f; w.SpawnGhost(X, Y, Anim, Frame); }
            }

            UpdateAnim(w.Art);
        }

        void FaceNearest(World w)
        {
            // small auto-face assist: never throw a punch away from the enemy you are touching
            Enemy best = null;
            float bestDx = 190f;
            foreach (var e in w.Enemies)
            {
                if (e.Dead || !e.Active) continue;
                float dx = e.X - X;
                float adx = Math.Abs(dx);
                if (adx > bestDx) continue;
                if (Math.Abs(e.Y - Y) > 120f) continue;
                best = e;
                bestDx = adx;
            }
            if (best != null) Facing = best.X >= X ? 1f : -1f;
        }

        void StartPunch(int i)
        {
            PunchIndex = i;
            AttackDur = PunchDur[i];
            AttackT = AttackDur;
            ChainQueued = false;
            HitThisAttack.Clear();
            AttackSerial++;
            AnimT = 0f;
            Anim = i == 1 ? "punch1" : i == 2 ? "punch2" : "punch3";
        }

        void UpdateAnim(Art art)
        {
            string a;
            if (HurtT > 0f) a = "hurt";
            else if (DashT > 0f) a = "dash";
            else if (BurstT > 0f) a = "special";
            else if (AttackT > 0f) a = PunchIndex == 1 ? "punch1" : PunchIndex == 2 ? "punch2" : "punch3";
            else if (!OnGround) a = "jump";
            else if (LandT > 0f) a = "land";
            else if (Math.Abs(VX) > 40f) a = "run";
            else a = "idle";

            if (a != Anim) { Anim = a; AnimT = 0f; }

            if (a == "jump")
            {
                if (VY < -520f) Frame = 2;
                else if (VY < -200f) Frame = 3;
                else if (VY < 100f) Frame = 4;
                else if (VY < 420f) Frame = 6;
                else Frame = 7;
            }
            else Frame = art.FrameIndex(a, AnimT);
        }
    }

    public enum EnemyType { Thug, Brute, Sentry, Doombot, Doom }

    public sealed class Enemy
    {
        public int Id;
        public EnemyType Type;
        public float X, Y, VX, VY;
        public bool OnGround;
        public int Health, MaxHealth;
        public bool Dead, Active;
        public float DeathT, HurtT, StateT, Flash, AnimT, ShootCd = 1.6f, HomeY, HomeX;
        public int State;
        public bool HasToken;
        public float Facing = -1f;
        public int Damage;
        public float AttackRange, MoveSpeed, Windup, Recover;
        public string Anim = "idle";
        public int Frame;
        public float AnimClock, AttackT;
        public bool ShotFired;
        public float FuseT;          // Doombot self-destruct countdown, seconds left
        public const float FuseTime = 3f;

        public RectangleF BodyRect
        {
            get
            {
                if (Type == EnemyType.Brute) return new RectangleF(X - 28f, Y - 96f, 56f, 96f);
                if (Type == EnemyType.Sentry) return new RectangleF(X - 28f, Y - 34f, 56f, 68f);
                if (Type == EnemyType.Doom) return new RectangleF(X - 34f, Y - 130f, 68f, 130f);
                if (Type == EnemyType.Doombot) return new RectangleF(X - 24f, Y - 104f, 48f, 104f);
                return new RectangleF(X - 20f, Y - 74f, 40f, 74f);
            }
        }

        public void Configure(EnemyType t)
        {
            Type = t;
            if (t == EnemyType.Thug)
            {
                MaxHealth = 34; Damage = 8; AttackRange = 66f; MoveSpeed = 108f; Windup = 0.42f; Recover = 0.55f;
            }
            else if (t == EnemyType.Brute)
            {
                MaxHealth = 85; Damage = 16; AttackRange = 80f; MoveSpeed = 62f; Windup = 0.65f; Recover = 0.75f;
            }
            else if (t == EnemyType.Doom)
            {
                MaxHealth = 240; Damage = 15; AttackRange = 104f; MoveSpeed = 96f; Windup = 0.70f; Recover = 0.50f;
                ShootCd = 2.8f;
            }
            else if (t == EnemyType.Doombot)
            {
                MaxHealth = 55; Damage = 12; AttackRange = 72f; MoveSpeed = 84f; Windup = 0.55f; Recover = 0.60f;
            }
            else
            {
                MaxHealth = 26; Damage = 10; AttackRange = 0f; MoveSpeed = 0f; Windup = 0f; Recover = 0f;
            }
            Health = MaxHealth;
            HomeY = Y;
            HomeX = X;
            Anim = t == EnemyType.Sentry ? "hover" : "idle";
        }

        public void Update(float dt, World w)
        {
            if (Dead) { DeathT += dt; return; }
            AnimT += dt;
            AnimClock += dt;
            if (Flash > 0f) Flash -= dt * 4f;
            if (HurtT > 0f) HurtT -= dt;
            if (AttackT > 0f) AttackT -= dt;

            var p = w.Player;
            if (!Active)
            {
                float actRange = Type == EnemyType.Doom ? 560f : 900f;
                if (Math.Abs(p.X - X) < actRange) Active = true;
                else return;
            }

            float dx = p.X - X;
            Facing = dx >= 0f ? 1f : -1f;

            if (HurtT > 0f)
            {
                if (HasToken) w.ReleaseAttackToken(this);
                VX = Util.Approach(VX, 0f, 1800f * dt);
                ApplyPhysics(dt, w);
                UpdateAnim(w);
                return;
            }

            // Doombot: a lit fuse means it stops fighting and blows up. Hit it to make
            // it happen sooner, run to make it happen to nobody.
            if (Type == EnemyType.Doombot && FuseT > 0f)
            {
                FuseT -= dt;
                VX = Util.Approach(VX, 0f, 2400f * dt);
                if (FuseT <= 0f) { w.ExplodeDoombot(this); return; }
                ApplyPhysics(dt, w);
                UpdateAnim(w);
                return;
            }

            if (Type == EnemyType.Sentry)
            {
                Y = HomeY + (float)Math.Sin(AnimT * 2.4f) * 7f;

                // strafe to keep a firing lane instead of piling onto the player
                float adist = Math.Abs(p.X - X);
                float want = adist < 220f ? -Facing * 70f : adist > 380f ? Facing * 70f : 0f;
                VX = Util.Approach(VX, want, 280f * dt);
                X = Math.Max(HomeX - 190f, Math.Min(HomeX + 190f, X + VX * dt));

                ShootCd -= dt;
                if (AttackT > 0f)
                {
                    if (!ShotFired && AttackT <= 0.22f)
                    {
                        ShotFired = true;
                        w.SpawnProjectile(X + Facing * 24f, Y, p.X, p.Y - 56f, 340f, Damage);
                        w.SpawnMuzzle(X + Facing * 26f, Y, Color.FromArgb(90, 220, 235));
                    }
                }
                else if (HasToken) w.ReleaseAttackToken(this);

                if (ShootCd <= 0f && AttackT <= 0f && Math.Abs(dx) < 720f && w.ClaimAttackToken(this))
                {
                    ShootCd = 2.8f;
                    AttackT = 0.42f;
                    ShotFired = false;
                }

                UpdateAnim(w);
                return;
            }

            float dist = Math.Abs(dx);
            float dy = Math.Abs(p.Y - Y);

            if (Type == EnemyType.Doombot && FuseT <= 0f && (Health <= 16 || (dist < 58f && dy < 56f)))
            {
                FuseT = FuseTime;
                if (HasToken) w.ReleaseAttackToken(this);
                VX = 0f;
                UpdateAnim(w);
                return;
            }

            if (Type == EnemyType.Doom && State == 0)
            {
                ShootCd -= dt;
                if (ShootCd <= 0f && dist > 170f && dist < 560f && dy < 120f)
                {
                    State = 3;
                    StateT = 0f;
                    ShotFired = false;
                    ShootCd = 3.6f;
                }
            }

            if (State == 3)
            {
                VX = Util.Approach(VX, 0f, 1400f * dt);
                StateT += dt;
                if (!ShotFired && StateT >= 0.30f)
                {
                    ShotFired = true;
                    w.SpawnProjectile(X + Facing * 40f, Y - 74f, p.X, p.Y - 56f, 400f, Damage);
                    w.SpawnMuzzle(X + Facing * 44f, Y - 74f, Color.FromArgb(120, 235, 150));
                }
                if (StateT >= 0.80f) { State = 0; StateT = 0f; }
                ApplyPhysics(dt, w);
                UpdateAnim(w);
                return;
            }

            if (State == 0)
            {
                // attack tokens: only a couple of enemies may commit at once, the rest
                // hold a short distance back instead of piling onto the player
                bool canClaim = w.CanClaimAttack(this);
                float desired = canClaim
                    ? (Type == EnemyType.Doom ? AttackRange - 22f : AttackRange + 4f)
                    : AttackRange + 95f;

                if (dist > desired + 8f)
                    VX = Util.Approach(VX, Facing * MoveSpeed * (canClaim ? 1f : 0.6f), 900f * dt);
                else if (dist < desired - 46f)
                    VX = Util.Approach(VX, -Facing * MoveSpeed * 0.55f, 900f * dt);
                else
                    VX = Util.Approach(VX, 0f, 1200f * dt);

                if (canClaim && dist <= AttackRange + 24f && dy < 70f && w.ClaimAttackToken(this))
                {
                    State = 1;
                    StateT = 0f;
                }
            }
            else if (State == 1)
            {
                VX = Util.Approach(VX, 0f, 1600f * dt);
                StateT += dt;
                if (StateT >= Windup)
                {
                    State = 2;
                    StateT = 0f;
                    if (dist < AttackRange + 28f && dy < 80f) w.DamagePlayer(Damage, X);
                    w.SpawnSlash(X + Facing * 42f, Y - 42f, Facing);
                    if (Type == EnemyType.Doom) w.Shake = Math.Max(w.Shake, 7f);
                }
            }
            else
            {
                VX = Util.Approach(VX, 0f, 1600f * dt);
                StateT += dt;
                if (StateT >= Recover)
                {
                    State = 0;
                    StateT = 0f;
                    if (HasToken) w.ReleaseAttackToken(this);
                }
            }

            ApplyPhysics(dt, w);
            UpdateAnim(w);
        }

        void UpdateAnim(World w)
        {
            Art art;
            if (!w.EnemyArt.TryGetValue(Type, out art)) art = w.Art;

            if (Type == EnemyType.Doombot)
            {
                if (FuseT > 0f)
                {
                    Anim = "countdown";
                    Frame = Math.Min(7, (int)((1f - FuseT / FuseTime) * 8f));
                    return;
                }

                string da;
                if (HurtT > 0f) da = "down";
                else if (State == 1 || State == 2 || State == 3) da = "strike";
                else if (Math.Abs(VX) > 24f) da = "walk";
                else da = "idle";

                if (da != Anim) { Anim = da; AnimClock = 0f; }
                Frame = art.FrameIndex(Anim, AnimClock);
                return;
            }

            string a;
            if (Type == EnemyType.Sentry) a = AttackT > 0f ? "attack" : "hover";
            else if (HurtT > 0f) a = "hurt";
            else if (State == 1) a = "windup";
            else if (State == 2) a = StateT < 0.26f ? "strike" : "idle";
            else if (State == 3) a = "shoot";
            else if (Math.Abs(VX) > 90f) a = Type == EnemyType.Brute ? "charge" : "run";
            else if (Math.Abs(VX) > 24f) a = "walk";
            else a = "idle";

            if (a != Anim) { Anim = a; AnimClock = 0f; }
            Frame = art.FrameIndex(Anim, AnimClock);
        }

        void ApplyPhysics(float dt, World w)
        {
            VY += Player.Gravity * dt;
            float prevY = Y;
            X += VX * dt;
            Y += VY * dt;

            bool grounded = false;
            foreach (var pl in w.Level.Platforms)
            {
                if (VY >= 0f && prevY <= pl.Top + 2f && Y >= pl.Top && X + 16f > pl.Left && X - 16f < pl.Right)
                {
                    Y = pl.Top; VY = 0f; grounded = true; break;
                }
            }
            if (Y >= w.Level.GroundY) { Y = w.Level.GroundY; VY = 0f; grounded = true; }
            OnGround = grounded;
            if (X < 20f) X = 20f;
        }
    }

    public sealed class Projectile
    {
        public float X, Y, VX, VY, Life = 4f;
        public int Damage;
        public RectangleF Rect { get { return new RectangleF(X - 7f, Y - 7f, 14f, 14f); } }
    }

    public sealed class Pickup
    {
        public float X, Y, T;
        public int Value = 1;
        public bool HealthPack;
        public int Heal = 30;
    }

    public sealed class Particle
    {
        public float X, Y, VX, VY, Life, MaxLife, Size;
        public Color Color;
    }

    public sealed class Ghost
    {
        public float X, Y, Life, MaxLife = 0.22f;
        public string Anim;
        public int Frame;
    }
}
