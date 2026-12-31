using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Mainstream Mantis in his real scene. Opened by its path, so that it also runs where the build list is older.</summary>
    public class MainstreamMantisTests
    {
        public const string ScenePath = "Assets/Scenes/Main.unity";
        private string save;
        private MainstreamMantisBoss mantis;
        private PlayerController player;
        private EncounterDirector director;
        private ScriptedPlayerInput input;
        private BossDefinition full;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "mantis.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        public static void Load()
        {
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#endif
        }

        private static IEnumerator Until(System.Func<bool> done, float limit, string what)
        {
            for (float t = 0f; t < limit; t += Time.deltaTime)
            {
                if (done()) yield break;
                yield return null;
            }
            Assert.Fail("Timed out: " + what);
        }

        private IEnumerator Begin(bool pictures)
        {
            Load();
            yield return null;
            yield return null;
            director = Object.FindFirstObjectByType<EncounterDirector>();
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            if (pictures) yield return JourneyTests.Capture("N0_lounge_left");
            input.Move = Vector2.right;
            yield return Until(() => player.transform.position.x > 14f, 8f, "the middle of the lobby");
            if (pictures) yield return JourneyTests.Capture("N0_lounge_middle");
            yield return Until(() => director.State == EncounterState.Intro, 14f, "the introduction");
            input.Move = Vector2.zero;
            yield return new WaitForSeconds(0.8f);
            if (pictures) yield return JourneyTests.Capture("N1_intro");
            for (float t = 0f; t < 10f && director.State == EncounterState.Intro; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            mantis = (MainstreamMantisBoss)director.boss;
            full = mantis.definition;
            mantis.definition = Object.Instantiate(full);
        }

        private HitOutcome Hit(float amount, float stagger = 0f) => mantis.ReceiveHit(new DamageInfo { Amount = amount, Stagger = stagger, Source = player.gameObject, Team = Team.Player, AttackId = "test" });

        private IEnumerator Fell() { yield return Until(() => Hit(9000f) is HitOutcome.Hit or HitOutcome.Killed, 8f, "a blow that lands"); }

        /// <summary>Makes him use one attack and photographs the warning and the moments given, in seconds after it starts.</summary>
        private IEnumerator Show(string attack, params float[] moments)
        {
            int act = mantis.Act;
            string[] always = { attack, MainstreamMantisBoss.Hook, MainstreamMantisBoss.LeafStrike };
            mantis.definition.attacks = full.attacks.Select(a =>
            {
                a = JsonUtility.FromJson<BossAttackDefinition>(JsonUtility.ToJson(a));
                a.minRange = 0f; a.maxRange = 99f; a.cooldown = 0f;
                a.followUps.Clear();
                bool filler = (MainstreamMantisBoss.IsCover(attack) || attack == MainstreamMantisBoss.Medley) && a.id is MainstreamMantisBoss.SignHere or MainstreamMantisBoss.FinePrint;   // after a cover he owes something of his own
                a.weight = a.id == attack ? Mathf.Max(1f, a.weight) : filler ? 0.3f : 0f;
                return a;
            }).Where(a => a.weight > 0f || a.weight == 0f && (System.Array.IndexOf(always, a.id) >= 0 || attack == MainstreamMantisBoss.Medley || MainstreamMantisBoss.IsStolen(a.id))).ToList();
            yield return Until(() => mantis.State == BossState.Telegraph && mantis.CurrentAttackId == attack, 20f, attack + " in act " + act);
            player.Vitals.RefillForEncounter();
            yield return new WaitForSeconds(mantis.definition.FindAttack(attack).telegraph * 0.6f);
            yield return JourneyTests.Capture($"N{act}_{attack}_0");
            yield return Until(() => mantis.State == BossState.Attacking, 4f, attack + " starts");
            float start = Time.time;
            for (int i = 0; i < moments.Length; i++)
            {
                while (Time.time - start < moments[i]) { player.Vitals.RefillForEncounter(); yield return null; }
                yield return JourneyTests.Capture($"N{act}_{attack}_{i + 1}");
            }
            yield return Until(() => mantis.State != BossState.Attacking && mantis.State != BossState.Telegraph, 20f, attack + " ends");
        }

        /// <summary>Act 3 is a run across the plant. Its own pilot takes Funky through.</summary>
        private bool CrossPlant()
        {
            var course = PlantPilot.On(mantis);
            bool runs = course != null;
            if (runs) PlantPilot.Step(player, course, input);
            else if (crossing) { input.Move = Vector2.zero; input.JumpHeld = false; }
            return crossing = runs;
        }
        private bool crossing;

        private IEnumerator Change(int act, string place, bool pictures = true)
        {
            mantis.definition.attacks = full.attacks.ToList();
            yield return Fell();
            var stages = Object.FindFirstObjectByType<BossStages>();
            float next = 0f;
            int taken = 0, plant = 0;
            for (float t = 0f; t < 90f && !(mantis.Act == act && mantis.State != BossState.PhaseTransition); t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                if (CrossPlant())
                {
                    if (pictures && t >= next) { next = t + 2.5f; yield return JourneyTests.Capture($"N3_plant_{plant++:00}"); }
                    yield return null;
                    continue;
                }
                Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked), "Funky keeps control on the way");
                if (pictures && stages.Busy && taken < 12 && t >= next) { next = t + 0.3f; yield return JourneyTests.Capture($"N{act}_way_{taken++:00}"); }
                yield return null;
            }
            Assert.That(mantis.Act, Is.EqualTo(act));
            Assert.That(player.transform.position.x, Is.InRange(mantis.arena.minX - 2f, mantis.arena.maxX + 2f), "Funky came along");
            Assert.That(player.transform.position.y, Is.GreaterThan(-0.5f));
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo(place));
            if (pictures) yield return JourneyTests.Capture($"N{act}_arrived");
        }

        [UnityTest, Timeout(280000)]
        public IEnumerator ActsOneAndTwo()
        {
            yield return Begin(true);
            yield return Show(MainstreamMantisBoss.SignHere, 0.09f, 0.25f);
            yield return Show(MainstreamMantisBoss.FinePrint, 0.6f, 0.8f);
            yield return Show(MainstreamMantisBoss.LeafSway, 0.4f, 1.4f);
            yield return Show(MainstreamMantisBoss.Pounce, 0.5f, 0.84f, 1.22f);
            yield return Until(() => mantis.State != BossState.Attacking && mantis.State != BossState.Telegraph, 6f, "no attack in the way");
            Hit(1f, 500f);
            yield return Until(() => mantis.IsStaggered, 10f, "stagger");
            yield return JourneyTests.Capture("N1_stagger");
            yield return Until(() => !mantis.IsStaggered, 5f, "back on his feet");
            yield return Change(MainstreamMantisBoss.SideAAct, "The Hitmaker Awards");
            yield return Show(MainstreamMantisBoss.CoverGoat, 0.7f, 1.6f, 2.7f, 3.5f);
            yield return Show(MainstreamMantisBoss.CoverHawk, 0.5f, 1f, 1.3f);
            yield return Show(MainstreamMantisBoss.CoverCrow, 0.8f, 2f, 3f);
            yield return Show(MainstreamMantisBoss.CoverPeacock, 0.6f, 1.05f, 1.9f);
        }

        /// <summary>Through the acts without looking.</summary>
        private IEnumerator Skip(params int[] acts)
        {
            foreach (int act in acts)
            {
                yield return Fell();
                yield return Until(() => { player.Vitals.RefillForEncounter(); CrossPlant(); return mantis.Act >= act && mantis.State != BossState.PhaseTransition; }, 100f, "act " + act);
            }
        }

        [UnityTest, Timeout(280000)]
        public IEnumerator ActsFourAndFive()
        {
            yield return Begin(false);
            yield return Skip(2);
            yield return Change(MainstreamMantisBoss.SideBAct, "The Tower Roof");
            yield return Show(MainstreamMantisBoss.CoverBamboo, 0.3f, 1.3f, 3f);
            yield return Show(MainstreamMantisBoss.CoverRat, 0.5f, 1.65f, 2.65f);
            yield return Show(MainstreamMantisBoss.CoverOwl, 0.9f, 1.18f);
            yield return Show(MainstreamMantisBoss.CoverFlamingo, 0.6f, 1.4f);
            yield return Show(MainstreamMantisBoss.ExclusiveDeal, 0.5f, 1.02f, 1.8f);
            yield return Change(MainstreamMantisBoss.CoverAct, "Cover Version");
            foreach (string id in MainstreamMantisBoss.StolenOrder)
            {
                yield return Until(() => mantis.State == BossState.Attacking && mantis.CurrentAttackId == id, 25f, id);
                yield return new WaitForSeconds(mantis.definition.FindAttack(id).windows[0].start + 0.02f);
                yield return JourneyTests.Capture("N5_" + id);
                player.Vitals.RefillForEncounter();
            }
        }

        /// <summary>The full Remix Meter, its words and a whole performance have to be readable in the white studio too.</summary>
        [UnityTest, Timeout(280000)]
        public IEnumerator TheRemixMeterReadsInTheWhiteStudio()
        {
            yield return Begin(false);
            yield return Skip(2, MainstreamMantisBoss.SideBAct, MainstreamMantisBoss.CoverAct);
            player.Vitals.RefillForEncounter();
            player.EquipRemixAttack(RemixAttacks.GreatestHits);
            player.FillRemixMeter(0.95f);
            yield return new WaitForSeconds(0.6f);
            yield return JourneyTests.Capture("RS_white_95");
            player.Vitals.RefillForEncounter();
            player.FillRemixMeter();
            var hud = Object.FindFirstObjectByType<FunkyMonkey.UI.BattleHud>();
            yield return Until(() => hud.ShoutsReady, 2f, "the words");
            yield return new WaitForSeconds(0.1f);
            yield return JourneyTests.Capture("RS_white_ready1");
            yield return new WaitForSeconds(0.3f);
            yield return JourneyTests.Capture("RS_white_ready2");
            float health = mantis.Health;
            for (float t = 0f; t < 20f && !RemixPerformance.Playing; t += Time.unscaledDeltaTime) { player.Vitals.RefillForEncounter(); player.FillRemixMeter(); input.PressRemix(); yield return null; }
            Assert.IsTrue(RemixPerformance.Playing);
            var show = player.GetComponent<RemixPerformance>();
            float next = 0.05f;
            while (RemixPerformance.Playing)
            {
                if (!RemixPerformance.OnStage || show.ShowTime < next) { yield return null; continue; }
                yield return JourneyTests.Capture("RS_white_" + Mathf.RoundToInt(show.ShowTime * 100f).ToString("000"));
                next += 0.4f;
            }
            Assert.Less(mantis.Health, health);
        }

        /// <summary>
        /// With Reduced flashing, measured on the picture itself: through the whole scene the view never swings between light and dark
        /// more than three times within a second (a swing is a tenth of full brightness there and back, over the whole view).
        /// </summary>
        [UnityTest, Timeout(400000)]
        public IEnumerator ReducedFlashingIsCalmInEveryAct()
        {
            var calm = new CalmOption();
            var target = new RenderTexture(64, 36, 16);
            var read = new Texture2D(64, 36, TextureFormat.RGB24, false);
            var swings = new System.Collections.Generic.List<float>();
            var perAct = new int[8];
            float turn = -1f, worst = 0f;
            int way = 0;
            void Look()
            {
                Camera eye = Camera.main;
                RenderTexture had = eye.targetTexture, active = RenderTexture.active;
                eye.targetTexture = target;
                eye.Render();
                eye.targetTexture = had;
                RenderTexture.active = target;
                read.ReadPixels(new Rect(0, 0, 64, 36), 0, 0);
                RenderTexture.active = active;
                float light = 0f;
                foreach (Color32 c in read.GetPixels32()) light += (0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b) / 255f;
                light /= 64 * 36;
                if (turn < 0f) turn = light;
                if (way > 0 && light > turn || way < 0 && light < turn) turn = light;   // the outermost value of the swing in progress
                if (way == 0 && Mathf.Abs(light - turn) >= 0.1f || way > 0 && turn - light >= 0.1f || way < 0 && light - turn >= 0.1f)
                {
                    way = light > turn ? 1 : -1;
                    turn = light;
                    swings.Add(Time.time);
                    perAct[mantis.Act]++;
                }
                swings.RemoveAll(s => s < Time.time - 1f);
                worst = Mathf.Max(worst, swings.Count * 0.5f);
            }
            Time.captureDeltaTime = 1f / 30f;
            try
            {
                yield return Begin(false);
                int act = 0;
                while (true)
                {
                    act = mantis.Act;
                    for (float t = 0f; t < 14f; t += Time.deltaTime) { player.Vitals.RefillForEncounter(); Look(); yield return null; }
                    if (act == MainstreamMantisBoss.FinaleAct) break;
                    for (float t = 0f; t < 120f && !(mantis.Act > act && mantis.Act != MainstreamMantisBoss.PlantAct && mantis.State != BossState.PhaseTransition); t += Time.deltaTime)
                    {
                        player.Vitals.RefillForEncounter();
                        if (!CrossPlant() && mantis.Act == act) Hit(act == MainstreamMantisBoss.ChartAct ? 1f : 9000f);
                        Look();
                        yield return null;
                    }
                    Assert.That(mantis.Act, Is.GreaterThan(act), "the next act");
                }
                yield return Fell();
                for (float t = 0f; t < 4f; t += Time.deltaTime) { Look(); yield return null; }
            }
            finally
            {
                Time.captureDeltaTime = 0f;
                calm.Dispose();
                Object.Destroy(target);
                Object.Destroy(read);
            }
            Debug.Log($"Mantis, calm: at most {worst:0.0} flashes in a second; swings by act " + string.Join(", ", perAct));
            Assert.That(worst, Is.LessThanOrEqualTo(3f));
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator HeWinsAndNothingIsRecorded()
        {
            yield return Begin(false);
            yield return Until(() => player.Vitals.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Boss, Amount = 9999f }) == HitOutcome.Killed, 5f, "the last blow");
            yield return Until(() => director.State == EncounterState.Defeat, 10f, "Funky's defeat");
            for (int i = 0; i < 3; i++) { yield return new WaitForSeconds(0.8f); yield return JourneyTests.Capture("N8_funky_falls_" + i); }
            Assert.IsFalse(GameProgress.IsCleared(mantis.definition.id), "a lost duel counts for nothing");
        }

        [UnityTest, Timeout(280000)]
        public IEnumerator ActsSixAndSeven()
        {
            yield return Begin(false);
            yield return Skip(2, 4, 5);
            yield return Change(MainstreamMantisBoss.ChartAct, "Number One");
            for (int i = 0; i < 4; i++) { yield return new WaitForSeconds(1f); yield return JourneyTests.Capture("N6_chart_" + i); player.Vitals.RefillForEncounter(); }
            var stages = Object.FindFirstObjectByType<BossStages>();
            yield return Until(() => { player.Vitals.RefillForEncounter(); Hit(1f); return mantis.Act == MainstreamMantisBoss.FinaleAct; }, 45f, "act 7");
            for (int i = 0; i < 9; i++) { yield return new WaitForSeconds(0.25f); yield return JourneyTests.Capture("N7_way_" + i); }
            yield return Until(() => mantis.State != BossState.PhaseTransition, 15f, "the last act");
            yield return Show(MainstreamMantisBoss.Swarm, 0.5f, 0.7f, 1.2f, 1.5f);
            yield return Show(MainstreamMantisBoss.FinalCut, 0.2f, 0.45f, 0.95f, 1.45f, 2.2f, 2.55f);
            yield return Show(MainstreamMantisBoss.Medley, 1f, 2f, 3f, 4f);
            yield return Show(MainstreamMantisBoss.SignHere, 0.09f);
            yield return Show(MainstreamMantisBoss.LeafSway, 0.4f);
            yield return Fell();
            yield return new WaitForSeconds(1.7f);
            yield return JourneyTests.Capture("N7_defeat");
            yield return Until(() => director.State == EncounterState.Victory || director.State == EncounterState.Leaving, 30f, "the victory");
            yield return JourneyTests.Capture("N8_victory");
            yield return new WaitForSeconds(1f);
            yield return JourneyTests.Capture("N8_victory_later");
        }
    }
}
