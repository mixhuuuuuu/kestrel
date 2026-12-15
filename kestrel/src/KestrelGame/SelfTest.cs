using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Kestrel
{
    public static class SelfTest
    {
        static Bitmap bmp;
        static Graphics g;

        public static int Run(string outDir)
        {
            var log = new List<string>();
            int exitCode = 1;

            try
            {
                Directory.CreateDirectory(outDir);
                var world = new World();
                bmp = new Bitmap(1280, 720, PixelFormat.Format32bppPArgb);
                g = Graphics.FromImage(bmp);

                for (int i = 0; i < 40; i++) world.Update(1f / 60f, new InputState());
                Shot(world, outDir, "01-title.png");
                log.Add("title rendered, art loaded: " + world.Art.Loaded);
                log.Add("enemy art loaded: thug=" + world.EnemyArt[EnemyType.Thug].Loaded
                    + " brute=" + world.EnemyArt[EnemyType.Brute].Loaded
                    + " sentry=" + world.EnemyArt[EnemyType.Sentry].Loaded
                    + " doombot=" + world.EnemyArt[EnemyType.Doombot].Loaded
                    + " doom=" + world.EnemyArt[EnemyType.Doom].Loaded);
                log.Add("painted backdrop loaded: " + (world.Bg != null && world.Bg.Loaded)
                    + " scene=" + (world.Bg != null ? world.Bg.Scene : "none"));

                // ---------------------------------------------------------- act 1
                log.Add("");
                log.Add("=== ACT 1: chapter 1, Queens rooftops ===");
                log.Add("menu: " + world.Phase + " index=" + world.MenuIndex);

                world.Update(1f / 60f, new InputState { ConfirmPressed = true });
                log.Add("chapter select: " + world.Phase + " pick=" + world.ChapterPick);
                Shot(world, outDir, "02-chapters.png");

                world.Update(1f / 60f, new InputState { ConfirmPressed = true });
                log.Add("after chapter 1 select: " + world.Phase
                    + " beats=" + (world.Story != null ? world.Story.Beats.Count : 0)
                    + " scene=" + world.Level.Scene);
                Shot(world, outDir, "03-coldopen.png");

                int beatsSeen = 0, cutStep = 0, shotBeat = 0;
                int[] shotAt = { 1, 6, 11, 14 };
                string[] shotName = { "04-caption.png", "05-caption-queens.png",
                                      "06-caption-offer.png", "07-caption-doombots.png" };
                while (world.Phase == Phase.Cutscene && cutStep < 2400)
                {
                    var ci = new InputState();
                    if (cutStep % 26 == 0) ci.ConfirmPressed = true;
                    world.Update(1f / 60f, ci);
                    if (world.Story != null && world.Story.Seen > beatsSeen)
                        beatsSeen = world.Story.Seen;

                    // one frame per chosen beat, taken once the caption is fully typed out
                    if (shotBeat < shotAt.Length && world.Story != null && world.Story.Current != null
                        && world.Story.Index == shotAt[shotBeat]
                        && world.Story.Reveal >= world.Story.Current.Text.Length)
                    {
                        Shot(world, outDir, shotName[shotBeat]);
                        shotBeat++;
                    }
                    cutStep++;
                }
                log.Add("cold open: captions advanced=" + beatsSeen
                    + " in " + cutStep + " steps, final phase=" + world.Phase);
                log.Add("chapter 1 cleared flag: " + world.Save.ChapterClear[0]);

                int panelsWanted = 0, panelsFound = 0;
                foreach (var b in world.Story.Beats)
                {
                    if (string.IsNullOrEmpty(b.Panel)) continue;
                    panelsWanted++;
                    if (StoryArt.Get(b.Panel) != null) panelsFound++;
                }
                log.Add("cutscene panels: " + panelsFound + " / " + panelsWanted + " load from art/story/c1/panels");

                bool act1 = Play(world, outDir, "c1", 9000, log);
                log.Add("chapter 1 cleared flag after run: " + world.Save.ChapterClear[0]);
                act1 = act1 && beatsSeen >= 16;

                // ---------------------------------------------------------- act 2
                log.Add("");
                log.Add("=== ACT 2: v0.4 slice regression (11200px) ===");
                world.StartRun(Level.CreateSlice());
                log.Add("slice reloaded: length=" + world.Level.Length.ToString("0")
                    + "px scene=" + world.Level.Scene
                    + " backdrop=" + (world.Bg != null && world.Bg.Loaded));
                bool act2 = Play(world, outDir, "v4", 12000, log);

                log.Add("");
                log.Add("ACT 1 Queens: " + (act1 ? "PASS" : "FAIL"));
                log.Add("ACT 2 Slice: " + (act2 ? "PASS" : "FAIL"));
                bool pass = act1 && act2;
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

        /// <summary>
        /// One scripted run of whatever level the world currently holds. Returns true only
        /// when the level is actually completed by the bot.
        /// </summary>
        static bool Play(World world, string outDir, string tag, int maxSteps, List<string> log)
        {
            int shots = 2;
            bool shotSpecial = false;
            bool shotDoom = false;
            bool shotFuse = false;
            bool shotEpilogue = false;
            int epilogueSteps = 0;
            int maxMelee = 0, maxSentryFire = 0;
            int detonations = 0;

            for (int step = 0; step < maxSteps; step++)
            {
                if (world.Phase == Phase.Cutscene)
                {
                    // epilogue captions after the finish line: drive them to the results card
                    var ci = new InputState();
                    if (step % 26 == 0) ci.ConfirmPressed = true;
                    world.Update(1f / 60f, ci);
                    epilogueSteps++;
                    if (!shotEpilogue && epilogueSteps > 44)
                    {
                        Shot(world, outDir, tag + "-13-epilogue.png");
                        shotEpilogue = true;
                    }
                    if (world.Phase == Phase.Complete)
                    {
                        log.Add("level complete at step " + step + " (after epilogue)");
                        Shot(world, outDir, tag + "-99-complete.png");
                        break;
                    }
                    continue;
                }

                var input = new InputState();

                Enemy near = null;
                float nearDx = 9999f;
                Enemy fused = null;
                float fusedDx = 9999f;
                foreach (var e in world.Enemies)
                {
                    if (e.Dead || !e.Active) continue;
                    float dx = e.X - world.Player.X;
                    float adx = Math.Abs(dx);
                    if (Math.Abs(e.Y - world.Player.Y) > 150f) continue;
                    if (e.Type == EnemyType.Doombot && e.FuseT > 0f && adx < 300f && adx < fusedDx)
                    {
                        fusedDx = adx;
                        fused = e;
                    }
                    if (adx < 560f && adx < nearDx) { nearDx = adx; near = e; }
                }

                if (fused != null)
                {
                    // lit fuse in range: back away instead of trading the blast
                    if (fused.X > world.Player.X) input.Left = true;
                    else input.Right = true;
                }
                else if (near != null && near.X < world.Player.X - 24f) input.Left = true;
                else if (near == null || near.X > world.Player.X + 24f) input.Right = true;

                bool inReach = near != null && nearDx < 112f && Math.Abs(near.Y - world.Player.Y) < 110f;
                if (inReach && fused == null && step % 6 == 0) input.PunchPressed = true;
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
                    Shot(world, outDir, tag + "-10-special.png");
                    shotSpecial = true;
                }

                if (!shotFuse && world.Enemies.Exists(e => !e.Dead && e.Type == EnemyType.Doombot && e.FuseT > 0f))
                {
                    Shot(world, outDir, tag + "-12-doombot-fuse.png");
                    shotFuse = true;
                }

                if (!shotDoom && world.Enemies.Exists(e => e.Type == EnemyType.Doom && e.Active && !e.Dead))
                {
                    Shot(world, outDir, tag + "-11-doom.png");
                    shotDoom = true;
                }

                if (step % 600 == 300 && shots < 12)
                {
                    Shot(world, outDir, tag + "-" + (shots < 10 ? "0" + shots : shots.ToString()) + "-play.png");
                    shots++;
                }

                if (world.Phase == Phase.GameOver)
                {
                    log.Add("game over at step " + step);
                    Shot(world, outDir, tag + "-99-gameover.png");
                    break;
                }
                if (world.Phase == Phase.Complete)
                {
                    log.Add("level complete at step " + step);
                    Shot(world, outDir, tag + "-99-complete.png");
                    break;
                }
            }

            foreach (var line in world.GateLog)
                if (line.StartsWith("doombot detonated")) detonations++;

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
            log.Add("doombots detonated: " + detonations);
            log.Add("act " + tag + ": " + (world.Phase == Phase.Complete ? "PASS" : "FAIL"));

            return world.Phase == Phase.Complete;
        }

        static void Shot(World world, string dir, string name)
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
