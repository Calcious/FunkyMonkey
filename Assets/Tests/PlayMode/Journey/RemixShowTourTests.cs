using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Every Remix Attack performed in real arenas: photographed, measured for flashes, and checked for where Funky and the boss are afterwards.</summary>
    public class RemixShowTourTests
    {
        private string save;
        private PlayerController player;
        private ScriptedPlayerInput input;
        private BossController boss;
        private CalmOption option;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "remix_show_tour.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) GameProgress.RecordVictory(id);
            GameProgress.RememberGathering();
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            SharedState.DropTestHandlers();
            option?.Dispose();
            option = null;
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            yield return EmptyStage.Clear();
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private IEnumerator Enter(string bossId)
        {
            EncounterDirector before = Object.FindFirstObjectByType<EncounterDirector>(), director = null;
            UiServices.Navigation.RetryBoss(bossId);
            yield return new WaitForSeconds(1f);
            for (float t = 0f; t < 15f && (director == null || director == before || director.State != EncounterState.Fighting); t += Time.deltaTime)
            {
                director = Object.FindFirstObjectByType<EncounterDirector>();
                yield return null;
            }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            boss = director.boss;
            boss.enabled = false;
            player.CriticalRoll = player.EchoRoll = () => 1f;
        }

        private void Stand(Vector2 spot)
        {
            player.transform.position = spot;
            player.GetComponent<Rigidbody2D>().position = spot;
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            Physics2D.SyncTransforms();
        }

        private IEnumerator Begin(string id)
        {
            player.EquipRemixAttack(id);
            player.FillRemixMeter();
            input.PressRemix();
            for (float t = 0f; t < 2f && !RemixPerformance.Playing; t += Time.unscaledDeltaTime) yield return null;
            Assert.IsTrue(RemixPerformance.Playing, id + " begins");
        }

        private IEnumerator ToTheStage()
        {
            for (float t = 0f; t < 5f && !RemixPerformance.OnStage; t += Time.unscaledDeltaTime) yield return null;
            Assert.IsTrue(RemixPerformance.OnStage);
        }

        /// <summary>Photographs the show about every quarter of a second of its own time.</summary>
        private IEnumerator Film(string label, string id, float every = 0.25f)
        {
            yield return Begin(id);
            yield return ToTheStage();
            var show = player.GetComponent<RemixPerformance>();
            float next = 0.05f;
            Vector3 stands = boss.transform.position;
            Sprite pose = boss.spriteRenderer.sprite;
            float health = boss.Health;
            while (RemixPerformance.Playing)
            {
                Assert.AreEqual(0f, Time.timeScale);
                Assert.AreEqual(stands, boss.transform.position, "he is held");
                Assert.AreSame(pose, boss.spriteRenderer.sprite);
                Assert.AreEqual(health, boss.Health);
                if (show.ShowTime >= next)
                {
                    string at = Mathf.RoundToInt(show.ShowTime * 100f).ToString("000");
                    next += every;
                    yield return JourneyTests.Capture($"RS_{label}_{at}");
                }
                else yield return null;
            }
            yield return JourneyTests.Capture($"RS_{label}_end");
            Assert.Less(boss.Health, health);
        }

        private static string[] Ids() => RemixAttacks.All.Select(a => a.Id).ToArray();

        [UnityTest, Timeout(400000)]
        public IEnumerator Photographs([ValueSource(nameof(Ids))] string id)
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            GameProgress.SetRemixAttack(id);
            yield return Enter(BossIds.MetalGoat);
            Stand((Vector2)boss.transform.position + new Vector2(-5f, 0.02f));
            yield return new WaitForSeconds(0.8f);
            yield return Film(id.Replace("special.", ""), id);
        }

        /// <summary>With Reduced flashing: the same dance, with a view and a light that hold still.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator PhotographsWithReducedFlashing()
        {
            option = new CalmOption();
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            foreach (string id in Ids())
            {
                GameProgress.SetRemixAttack(id);
                yield return Enter(BossIds.MetalGoat);
                Stand((Vector2)boss.transform.position + new Vector2(-5f, 0.02f));
                yield return new WaitForSeconds(0.8f);
                yield return Film(id.Replace("special.", "") + "_calm", id, 0.35f);
            }
        }

        /// <summary>The katana he wears must be the one that spins and flies.</summary>
        [UnityTest, Timeout(400000)]
        public IEnumerator PhotographsWithAnotherKatana([Values(KatanaIds.Hawk, KatanaIds.Goat)] string katana)
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            GameProgress.SetRemixAttack(RemixAttacks.FunkyExplosion);
            GameProgress.RecordVictory(Katanas.BossOf(katana));
            yield return Enter(BossIds.MetalGoat);
            KatanaInHand hand = KatanaInHand.For(player);
            GameServices.WearKatana(katana);
            yield return null;
            yield return null;
            Assert.AreEqual(Katanas.Find(katana).Art, hand.Art);
            Stand((Vector2)boss.transform.position + new Vector2(-5f, 0.02f));
            yield return new WaitForSeconds(0.8f);
            yield return Film(katana.Replace("katana.", "kat"), RemixAttacks.FunkyExplosion);
        }

        /// <summary>In the air, at the walls, close, far, over a pit: the show always plays, he ends on his feet and in the arena, and the blow is whole.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator EverywhereInTheseArenas([Values(BossIds.SynthHawk, BossIds.EmoOwl, BossIds.PunkRat, BossIds.MainstreamMantis)] string bossId)
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            int n = 0;
            foreach (string id in Ids())
            {
                GameProgress.SetRemixAttack(id);
                yield return Enter(bossId);
                if (n % 3 == 0) player.RemixCinematics = false;
                Vector2 ground = new Vector2((boss.MinX + boss.MaxX) * 0.5f, boss.FloorY);
                Vector2 at = n % 4 == 0 ? ground + new Vector2(0f, 4.5f) : n % 4 == 1 ? new Vector2(boss.MaxX, ground.y) : n % 4 == 2 ? new Vector2(boss.MinX, ground.y + 3f) : ground;
                boss.transform.position = at;
                boss.GetComponent<Rigidbody2D>().position = at;
                float x = n % 2 == 0 ? boss.MinX + 0.5f : boss.MaxX - 0.5f;
                Stand(new Vector2(x, ground.y + (n % 3 == 1 ? 2.5f : 0.05f)));
                yield return new WaitForSeconds(n % 3 == 1 ? 0.06f : 0.5f);

                float told = 0f, health = boss.Health, expected = boss.RemixLoss(RemixAttacks.Damage);
                System.Action<GameObject, float, Vector2> part = (who, amount, where) => told += amount;
                float? real = null;
                System.Action<GameObject, float, Vector2, DamageKind> shown = (who, amount, where, kind) => { if (who == boss.gameObject && real == null) real = amount; };
                GameEvents.RemixShowHit += part;
                GameEvents.DamageShown += shown;
                yield return Begin(id);
                yield return ToTheStage();
                Vector2 home = player.GetComponent<RemixPerformance>().Stage.Home;
                var show = player.GetComponent<RemixPerformance>();
                float strike = show.Show.Strike;
                while (RemixPerformance.Playing && show.ShowTime < strike + 0.1f) yield return null;
                yield return JourneyTests.Capture($"RS_{bossId.Replace("boss.", "")}_{id.Replace("special.", "")}_strike");
                while (RemixPerformance.Playing) yield return null;
                GameEvents.RemixShowHit -= part;
                GameEvents.DamageShown -= shown;
                string where_ = $"{bossId} {id} case {n}";
                Assert.IsTrue(real.HasValue, where_);
                if (id != RemixAttacks.GarbageDayId) Assert.AreEqual(expected, real.Value, 1f, where_);
                Assert.Less(told, real.Value * 0.25f, where_);
                Vector2 now = player.transform.position;
                Assert.That(now.x, Is.InRange(boss.arena.minX - 1f, boss.arena.maxX + 1f), where_);
                Assert.Less(Mathf.Abs(now.x - home.x), 0.8f, where_);
                float before = player.Vitals.Health;
                yield return new WaitForSeconds(0.4f);
                Assert.IsTrue(player.Vitals.IsAlive && player.IsGrounded, where_ + ": he stands");
                Assert.GreaterOrEqual(player.Vitals.Health, before, where_ + ": nobody hurts him");
                Assert.AreEqual(1f, Time.timeScale);
                Assert.IsTrue(player.spriteRenderer.enabled);
                Assert.AreEqual(Quaternion.identity, player.spriteRenderer.transform.localRotation);
                yield return new WaitForSecondsRealtime(0.4f);
                Assert.AreEqual(5.625f, Camera.main.orthographicSize, 0.01f, where_);
                Assert.AreEqual(0f, Camera.main.transform.eulerAngles.z, 0.01f, where_);
                n++;
            }
        }

        private const int Fine = 5;
        private const int CalmFlashes = 2;   // with Reduced flashing: the limit of three, with room to spare

        /// <summary>
        /// WCAG 2.3.1, measured on the picture: in no second may a quarter of the screen flash more than three times.
        /// A flash is a pair of opposite changes of at least a tenth of the brightest white.
        /// The show runs on real time, so the pictures are paced: sixty a second like on most screens, not as many as this computer happens
        /// to manage. Chance always falls the same way, and nothing else runs beside it (Quiet).
        /// </summary>
        [UnityTest, Timeout(600000), Category("Quiet")]
        public IEnumerator NeverMoreThanThreeFlashesInASecond([Values(false, true)] bool calm)
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            option = new CalmOption(calm);   // both are said out loud: a run that was stopped may have left the option behind
            var report = new List<string>();
            var tooMany = new List<string>();
            foreach (string id in Ids())
            {
                GameProgress.SetRemixAttack(id);
                Time.captureDeltaTime = 0f;   // loading takes the time it takes
                yield return Enter(BossIds.MetalGoat);
                int most = 0;
                yield return Flashes(id, (n, line) => { most = n; report.Add(line); });
                if (most > (calm ? CalmFlashes : 3)) tooMany.Add(report[report.Count - 1]);
            }
            Debug.Log("FLASHES calm=" + calm + "\n" + string.Join("\n", report));
            Assert.IsEmpty(tooMany, string.Join("\n", tooMany));
        }

        private IEnumerator Flashes(string id, System.Action<int, string> told)
        {
            var eye = new RenderTexture(64 * Fine, 36 * Fine, 24);
            var read = new Texture2D(64 * Fine, 36 * Fine, TextureFormat.RGB24, false);
            Time.captureDeltaTime = 1f / 60f;
            Random.InitState(60);
            Stand((Vector2)boss.transform.position + new Vector2(-5f, 0.02f));
            yield return new WaitForSeconds(0.6f);
            yield return Begin(id);
            for (float end = Time.realtimeSinceStartup + 10f; !RemixPerformance.OnStage && Time.realtimeSinceStartup < end;) yield return null;   // the stage is loaded, that too in real time
            Assert.IsTrue(RemixPerformance.OnStage);
            var extreme = new float[64 * 36];
            var way = new int[64 * 36];
            var turns = new List<float>[64 * 36];   // plus is brighter, minus is darker
            for (int i = 0; i < turns.Length; i++) { turns[i] = new List<float>(); extreme[i] = -1f; }
            var show = player.GetComponent<RemixPerformance>();
            float clock = 0f;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            double due = 0;
            int frames = 0;
            float whole = -1f;
            int wholeWay = 0;
            var wholeTurns = new List<float>();
            while (RemixPerformance.Playing || clock < show.Show.Length + 0.6f)
            {
                due = System.Math.Max(due + 1.0 / 60.0, watch.Elapsed.TotalSeconds - 0.005);   // a late picture is not made up for by a rush
                while (watch.Elapsed.TotalSeconds < due) System.Threading.Thread.Sleep(due - watch.Elapsed.TotalSeconds > 0.003 ? 1 : 0);
                yield return null;   // the end of a frame never comes without a screen
                clock += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                frames++;
                Camera cam = Camera.main;
                cam.targetTexture = eye;
                cam.Render();
                cam.targetTexture = null;
                RenderTexture.active = eye;
                read.ReadPixels(new Rect(0, 0, 64 * Fine, 36 * Fine), 0, 0);
                RenderTexture.active = null;
                Color32[] px = read.GetPixels32();
                float all = 0f;
                for (int i = 0; i < turns.Length; i++)
                {
                    // The mean of a small square: single pixels that only wander with the camera are no flash.
                    float light = 0f;
                    for (int y = 0; y < Fine; y++)
                        for (int x = 0; x < Fine; x++)
                        {
                            Color c = ((Color)px[(i / 64 * Fine + y) * 64 * Fine + i % 64 * Fine + x]).linear;
                            light += (0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b) / (Fine * Fine);
                        }
                    all += light / turns.Length;
                    if (extreme[i] < 0f) { extreme[i] = light; continue; }
                    float change = light - extreme[i];
                    if (way[i] != 0 && Mathf.Sign(change) == way[i] || way[i] == 0 && Mathf.Abs(change) < 0.1f) { if (way[i] != 0) extreme[i] = light; continue; }
                    if (Mathf.Abs(change) < 0.1f || Mathf.Min(light, extreme[i]) > 0.8f) continue;
                    way[i] = change > 0f ? 1 : -1;
                    extreme[i] = light;
                    turns[i].Add(clock * way[i]);
                }
                if (whole < 0f) whole = all;
                float swing = all - whole;
                if (wholeWay != 0 && Mathf.Sign(swing) == wholeWay) whole = all;
                else if (Mathf.Abs(swing) >= 0.1f) { wholeWay = swing > 0f ? 1 : -1; whole = all; wholeTurns.Add(clock); }
            }
            // Flashes only add up to an area when they happen together: a tenth of a second is taken as together.
            var swings = new List<float>();
            int last = 0;
            for (float now = 0f; now < clock; now += 0.02f)
                foreach (int side in new[] { 1, -1 })
                {
                    if (side == last) continue;
                    float since = Mathf.Max(now - 0.1f, swings.Count > 0 ? swings[swings.Count - 1] : -1f);   // what made the last swing does not make the next
                    int cells = turns.Count(t => t.Exists(x => x * side > since && x * side <= now));
                    if (cells < turns.Length / 4) continue;
                    last = side;
                    swings.Add(now);
                }
            int general = wholeTurns.Count == 0 ? 0 : wholeTurns.Max(a => wholeTurns.Count(b => b >= a && b < a + 1f)) / 2;
            int most = swings.Count == 0 ? 0 : swings.Max(a => swings.Count(b => b >= a && b < a + 1f)) / 2;
            told(most, $"{id}: at most {most} flashes in a second over a quarter of the picture or more, {general} of the whole picture ({swings.Count} swings: {string.Join(" ", swings.Select(s => s.ToString("0.00")))}; {frames / clock:0} pictures a second)");
            eye.Release();
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheMeterCallsOnceWithABurstAndWords()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            GameProgress.SetRemixAttack(RemixAttacks.HellOfASolo);
            yield return Enter(BossIds.MetalGoat);
            Stand((Vector2)boss.transform.position + new Vector2(-5f, 0.02f));
            yield return new WaitForSeconds(0.8f);
            int calls = 0;
            GameEvents.RemixMeterReady += who => calls++;
            var hud = Object.FindFirstObjectByType<BattleHud>();
            player.FillRemixMeter(0.6f);
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(0f, hud.RemixGlow);
            player.FillRemixMeter(0.33f);
            yield return new WaitForSeconds(0.8f);
            Assert.Greater(hud.RemixGlow, 0f);
            yield return JourneyTests.Capture("RS_meter_93");
            Assert.AreEqual(0, calls);
            player.FillRemixMeter();
            yield return new WaitForSeconds(0.12f);
            Assert.AreEqual(1, calls);
            Assert.IsTrue(hud.ShoutsReady);
            yield return JourneyTests.Capture("RS_meter_100a");
            yield return new WaitForSeconds(0.25f);
            yield return JourneyTests.Capture("RS_meter_100b");
            yield return new WaitForSeconds(2.2f);
            Assert.AreEqual(1, calls, "once per filling");
            Assert.IsFalse(hud.ShoutsReady);
            yield return JourneyTests.Capture("RS_meter_100c");
        }

        private void Wound(float amount) => boss.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Player, Amount = amount });

        /// <summary>Brings him close to the end of his act and plays the equipped attack, so that something is left over.</summary>
        private IEnumerator LeaveARest(BattleHud hud)
        {
            for (float t = 0f; t < 60f && !boss.CanBeRemixed; t += Time.deltaTime) { player.Vitals.GrantSafety(1f); yield return null; }
            int act = boss.Act;
            Wound(boss.Health - boss.definition.ActEndHealth(act) - 20f);
            Assert.IsFalse(hud.ShowsRest);
            player.FillRemixMeter();
            for (float t = 0f; t < 5f && !RemixPerformance.Playing; t += Time.unscaledDeltaTime) { player.Vitals.GrantSafety(1f); input.PressRemix(); yield return null; }
            Assert.IsTrue(RemixPerformance.Playing);
            while (RemixPerformance.Playing) yield return null;
            for (float t = 0f; t < 1f && boss.Act == act; t += Time.deltaTime) yield return null;
            yield return null;
            yield return null;
            Assert.IsTrue(boss.OwesRest);
            Assert.IsTrue(hud.ShowsRest, "the record waits at his bar");
        }

        [UnityTest, Timeout(400000)]
        public IEnumerator ARecordWaitsAtHisBarUntilTheRestArrives([Values(RemixAttacks.FunkyExplosion, RemixAttacks.GreatestHits)] string id)
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            GameProgress.SetRemixAttack(id);
            yield return Enter(BossIds.SynthHawk);
            string label = id == RemixAttacks.FunkyExplosion ? "rest" : "beats";
            boss.enabled = true;
            player.RemixCinematics = false;
            var hud = Object.FindFirstObjectByType<BattleHud>();
            int rests = 0;
            GameEvents.RemixAftershock += (who, what, amount, at) => rests++;
            yield return LeaveARest(hud);
            for (float t = 0f; t < 1.5f; t += Time.deltaTime) { player.Vitals.GrantSafety(1f); yield return null; }
            yield return JourneyTests.Capture($"RS_{label}_waiting");
            for (float t = 0f; t < 90f && boss.OwesRest; t += Time.deltaTime)
            {
                Assert.IsTrue(hud.ShowsRest);
                player.Vitals.GrantSafety(1f);
                yield return null;
            }
            Assert.IsFalse(boss.OwesRest);
            Assert.AreEqual(1, rests);
            yield return new WaitForSeconds(0.12f);
            yield return JourneyTests.Capture($"RS_{label}_arrives");
            yield return new WaitForSeconds(0.6f);
            Assert.IsFalse(hud.ShowsRest, "gone when it has arrived");

            // Funky loses while something waits: nothing stays behind, and the next try begins without it.
            yield return LeaveARest(hud);
            var director = Object.FindFirstObjectByType<EncounterDirector>();
            for (float t = 0f; t < 20f && player.Vitals.IsAlive; t += Time.deltaTime)
            {
                player.Vitals.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Boss, Amount = 10000f });
                yield return null;
            }
            for (float t = 0f; t < 5f && director.State != EncounterState.Defeat; t += Time.deltaTime) yield return null;
            Assert.AreEqual(EncounterState.Defeat, director.State);
            yield return null;
            yield return null;
            Assert.IsFalse(boss.OwesRest);
            Assert.IsFalse(hud.ShowsRest, "gone at defeat");
            yield return Enter(BossIds.SynthHawk);
            Assert.IsFalse(boss.OwesRest);
            Assert.IsFalse(Object.FindFirstObjectByType<BattleHud>().ShowsRest, "gone at a retry");
        }
    }
}
