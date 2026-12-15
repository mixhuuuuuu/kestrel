using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Kestrel
{
    public static class SelfTest
    {
        public static int Run(string outDir)
        {
            var log = new List<string>();
            int exitCode = 1;

            try
            {
                Directory.CreateDirectory(outDir);
                var world = new World();
                var bmp = new Bitmap(1280, 720, PixelFormat.Format32bppPArgb);
                var g = Graphics.FromImage(bmp);

                for (int i = 0; i < 40; i++) world.Update(1f / 60f, new InputState());
                Shot(world, g, bmp, outDir, "01-title.png");
                log.Add("title rendered, art loaded: " + world.Art.Loaded);
                log.Add("enemy art loaded: thug=" + world.EnemyArt[EnemyType.Thug].Loaded
                    + " brute=" + world.EnemyArt[EnemyType.Brute].Loaded
                    + " sentry=" + world.EnemyArt[EnemyType.Sentry].Loaded
                    + " doom=" + world.EnemyArt[EnemyType.Doom].Loaded);

                var start = new InputState { ConfirmPressed = true };
                world.Update(1f / 60f, start);
                log.Add("phase after start: " + world.Phase + "  player x=" + world.Player.X.ToString("0"));

                int shots = 2;
                bool shotSpecial = false;
                bool shotDoom = false;
                int maxMelee = 0, maxSentryFire = 0;
                for (int step = 0; step < 12000; step++)
                {
                    var input = new InputState();

                    Enemy near = null;
                    float nearDx = 9999f;
                    foreach (var e in world.Enemies)
                    {
                        if (e.Dead || !e.Active) continue;
                        float dx = e.X - world.Player.X;
                        float adx = Math.Abs(dx);
                        if (Math.Abs(e.Y - world.Player.Y) > 150f) continue;
                        if (adx < 560f && adx < nearDx) { nearDx = adx; near = e; }
                    }

                    if (near != null && near.X < world.Player.X - 24f) input.Left = true;
                    else if (near == null || near.X > world.Player.X + 24f) input.Right = true;

                    bool inReach = near != null && nearDx < 112f && Math.Abs(near.Y - world.Player.Y) < 110f;
                    if (inReach && step % 6 == 0) input.PunchPressed = true;
                    if (step % 170 == 0) input.JumpPressed = true;
                    if (step % 240 == 30 && near != null && nearDx < 240f) input.SpecialPressed = true;
                    if (step % 300 == 140 && near == null) input.DashPressed = true;

                    world.Update(1f / 60f, input);

                    int melee = 0, firing = 0;
                    foreach (var e in world.Enemies)
                    {
                        if (e.Dead) continue;
                        if (e.Type == EnemyType.Doom) continue;
                        if (e.Type == EnemyType.Sentry) { if (e.AttackT > 0f) firing++; }
                        else if (e.State == 1 || e.State == 2) melee++;
                    }
                    if (melee > maxMelee) maxMelee = melee;
                    if (firing > maxSentryFire) maxSentryFire = firing;

                    if (world.Player.Anim == "special" && !shotSpecial)
                    {
                        Shot(world, g, bmp, outDir, "10-special.png");
                        shotSpecial = true;
                    }

                    if (!shotDoom && world.Enemies.Exists(e => e.Type == EnemyType.Doom && e.Active && !e.Dead))
                    {
                        Shot(world, g, bmp, outDir, "11-doom.png");
                        shotDoom = true;
                    }

                    if (step % 600 == 300 && shots < 12)
                    {
                        Shot(world, g, bmp, outDir, (shots < 10 ? "0" + shots : shots.ToString()) + "-play.png");
                        shots++;
                    }

                    if (world.Phase == Phase.GameOver)
                    {
                        log.Add("game over at step " + step);
                        Shot(world, g, bmp, outDir, "99-gameover.png");
                        break;
                    }
                    if (world.Phase == Phase.Complete)
                    {
                        log.Add("level complete at step " + step);
                        Shot(world, g, bmp, outDir, "99-complete.png");
                        break;
                    }
                }

                log.Add("final phase: " + world.Phase);
                log.Add("player x: " + world.Player.X.ToString("0") + " / finish " + world.Level.FinishX);
                log.Add("health: " + world.Player.Health);
                log.Add("kills: " + world.Kills + "  coins: " + world.Coins + "  score: " + world.Score);
                log.Add("enemies alive: " + world.Enemies.Count);
                log.Add("max simultaneous melee attackers: " + maxMelee + " (cap 2), sentry fire: " + maxSentryFire + " (cap 1)");
                bool bossAlive = false;
                foreach (var e in world.Enemies)
                    if (e.Type == EnemyType.Doom && !e.Dead) bossAlive = true;
                log.Add("doom alive: " + bossAlive);
                foreach (var gt in world.Level.Gates)
                    log.Add("gate x=" + gt.X.ToString("0") + " open=" + gt.Open + " blocked=" + gt.BlockT.ToString("0.0") + "s");
                foreach (var line in world.GateLog)
                    log.Add(line);

                bool pass = world.Phase == Phase.Complete;
                log.Add(pass ? "RESULT: PASS" : "RESULT: FAIL");

                bmp.Dispose();
                g.Dispose();
                world.Dispose();
                exitCode = pass ? 0 : 1;
            }
            catch (Exception ex)
            {
                log.Add("EXCEPTION: " + ex);
                exitCode = 2;
            }

            try { File.WriteAllLines(Path.Combine(outDir, "selftest.log"), log); } catch { }
            return exitCode;
        }

        static void Shot(World world, Graphics g, Bitmap bmp, string dir, string name)
        {
            try
            {
                g.Clear(Color.Black);
                world.Render(g, 1280, 720);
                bmp.Save(Path.Combine(dir, name), ImageFormat.Png);
            }
            catch { }
        }
    }
}
