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
    /// <summary>Electro Pop Flamingo in the real scene: every act and every attack, photographed, through to the reward.</summary>
    public class ElectroPopFlamingoTests
    {
        private string save;
        private ElectroPopFlamingoBoss diva;
        private PlayerController player;
        private EncounterDirector director;
        private ScriptedPlayerInput input;
        private BossDefinition full;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "flamingo.json");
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

        private static IEnumerator Until(System.Func<bool> done, float limit, string what)
        {
            for (float t = 0f; t < limit; t += Time.deltaTime)
            {
                if (done()) yield break;
                yield return null;
            }
            Assert.Fail("Timed out: " + what);
        }

        private IEnumerator Begin()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.RetryBoss(BossIds.ElectroPopFlamingo);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            diva = (ElectroPopFlamingoBoss)director.boss;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            full = diva.definition;
            diva.definition = Object.Instantiate(full);
        }

        private HitOutcome Hit(float amount, float stagger = 0f) => diva.ReceiveHit(new DamageInfo { Amount = amount, Stagger = stagger, Source = player.gameObject, Team = Team.Player, AttackId = "test" });

        private IEnumerator Fell()
        {
            yield return Until(() => Hit(5000f) is HitOutcome.Hit or HitOutcome.Killed, 6f, "a blow that lands");
        }

        /// <summary>Makes her use one attack and photographs the warning and the moments given, in seconds after it starts.</summary>
        private IEnumerator Show(int act, string attack, params float[] moments)
        {
            diva.definition.attacks = full.attacks.Where(a => a.id == attack || a.id == ElectroPopFlamingoBoss.FollowSpot).Select(a =>
            {
                a = JsonUtility.FromJson<BossAttackDefinition>(JsonUtility.ToJson(a));
                a.minRange = 0f;
                a.maxRange = 99f;
                a.cooldown = 0f;
                return a;
            }).ToList();
            yield return Until(() => diva.State == BossState.Telegraph && diva.CurrentAttackId == attack, 16f, attack + " in act " + act);
            player.Vitals.RefillForEncounter();
            yield return new WaitForSeconds(diva.definition.FindAttack(attack).telegraph * 0.6f);
            yield return JourneyTests.Capture($"F{act}_{attack}_0");
            yield return Until(() => diva.State == BossState.Attacking, 4f, attack + " starts");
            float start = Time.time;
            for (int i = 0; i < moments.Length; i++)
            {
                while (Time.time - start < moments[i]) { player.Vitals.RefillForEncounter(); yield return null; }
                yield return JourneyTests.Capture($"F{act}_{attack}_{i + 1}");
            }
            yield return Until(() => diva.State != BossState.Attacking && diva.State != BossState.Telegraph, 20f, attack + " ends");
        }

        private IEnumerator Change(int act, string shot)
        {
            diva.definition.attacks = full.attacks.ToList();
            var stages = Object.FindFirstObjectByType<BossStages>();
            float next = 0f;
            int taken = 0;
            for (float t = 0f; t < 60f && !(diva.Act == act && diva.State != BossState.PhaseTransition); t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                if (ParadePilot.On(diva) != null) ParadePilot.Step(player, ParadePilot.On(diva), input);
                else input.Move = Vector2.zero;
                Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked), "Funky keeps control on the way");
                if (stages.Busy && taken < 12 && t >= next) { next = t + 0.45f; yield return JourneyTests.Capture($"{shot}_{taken++:00}"); }
                yield return null;
            }
            Assert.That(diva.Act, Is.EqualTo(act));
            Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked));
            Assert.That(player.transform.position.x, Is.InRange(diva.arena.minX - 2f, diva.arena.maxX + 2f), "Funky came along");
        }

        /// <summary>The dance floor, danced with real steps.</summary>
        private IEnumerator Dance(string shot)
        {
            yield return Until(() => diva.IsConducting, 9f, "the dance");
            Assert.That(diva.floor, Is.Not.Null, "the floor lights up");
            var pilot = new PopPilot(1f);
            int taken = 0, seen = 0;
            for (float t = 0f; t < 60f && diva.Act == ElectroPopFlamingoBoss.FloorAct; t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                input.Move = Vector2.zero;
                pilot.Step(player, diva, input);
                if (shot != null && diva.Hits > seen) { seen = diva.Hits; yield return JourneyTests.Capture($"{shot}_hit_{seen}"); }
                else if (shot != null && t > taken * 0.7f && taken < 14) yield return JourneyTests.Capture($"{shot}_{taken++:00}");
                yield return null;
            }
            pilot.Dispose();
            input.Move = Vector2.zero;
            Assert.That(diva.Hits, Is.EqualTo(diva.hitsNeeded), "every light can be reached on foot");
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheFirstThreeActs()
        {
            yield return Begin();
            yield return Show(1, ElectroPopFlamingoBoss.SpotlightStep, 0.05f, 0.16f, 0.34f);
            yield return Show(1, ElectroPopFlamingoBoss.FlashDance, 0.12f, 0.45f, 1.13f);
            yield return Show(1, ElectroPopFlamingoBoss.GlitterBurst, 0.2f, 0.6f, 1f, 1.35f);
            yield return Show(1, ElectroPopFlamingoBoss.PrismFan, 0.3f, 0.6f, 0.88f, 1.14f);
            yield return Until(() => diva.State != BossState.Attacking && diva.State != BossState.Telegraph, 6f, "no attack in the way");
            Hit(1f, 500f);
            yield return Until(() => diva.IsStaggered, 10f, "stagger");
            yield return new WaitForSeconds(0.3f);
            yield return JourneyTests.Capture("F1_stagger");
            yield return Until(() => !diva.IsStaggered, 5f, "back on her feet");
            diva.definition.attacks = full.attacks.ToList();
            yield return Fell();
            yield return Change(ElectroPopFlamingoBoss.FloorAct, "F2_drop");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Dance Floor"));
            yield return Dance("F2_floor");
            yield return Change(ElectroPopFlamingoBoss.PrismAct, "F3_float");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("Hall of Holograms"));
            Assert.That(diva.IsStaggered, "still dizzy");
            yield return JourneyTests.Capture("F3_landed");
            yield return Show(3, ElectroPopFlamingoBoss.Copycat, 0.2f, 0.45f, 0.9f, 1.75f, 2.6f);
            yield return Show(3, ElectroPopFlamingoBoss.StarSpin, 0.3f, 0.7f, 1.4f, 2f);
        }

        /// <summary>A real swing at a real hologram.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator FunkyCutsTheHolograms()
        {
            yield return Begin();
            int broken = 0;
            void Broke(GameObject who, Vector2 at) => broken++;
            GameEvents.CopyBroken += Broke;
            diva.definition.attacks.RemoveAll(a => a.id != ElectroPopFlamingoBoss.Copycat);
            BossAttackDefinition copycat = diva.definition.attacks.Single();
            copycat.acts.Add(1);
            copycat.cooldown = 0f;
            float next = 0f;
            for (float t = 0f; t < 40f && broken == 0; t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                PopHologram copy = diva.Copies.Where(c => c.CanBeCut).OrderBy(c => Mathf.Abs(c.Middle.x - player.transform.position.x)).FirstOrDefault();
                float gap = copy != null ? copy.Middle.x - player.transform.position.x : 0f;
                input.Move = Mathf.Abs(gap) > 1.2f ? new Vector2(Mathf.Sign(gap), 0f) : Vector2.zero;
                if (copy != null && Mathf.Abs(gap) < 1.8f && Time.time >= next) { player.Face(gap); input.PressAttack(); next = Time.time + 0.2f; }
                yield return null;
            }
            GameEvents.CopyBroken -= Broke;
            Assert.That(broken, Is.GreaterThan(0));
            yield return JourneyTests.Capture("F3_copy_broken");
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheSkyToVictory()
        {
            yield return Begin();
            yield return Fell();
            yield return Dance(null);
            yield return Change(ElectroPopFlamingoBoss.PrismAct, "F3_again");
            yield return PlatformsTakeTurns();
            yield return Fell();
            yield return Change(ElectroPopFlamingoBoss.SkyAct, "F4_lift");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("Sky Stage"));
            yield return JourneyTests.Capture("F4_landed");
            yield return Show(4, ElectroPopFlamingoBoss.Searchlights, 0.5f, 1f, 1.8f, 2.8f);
            yield return Show(4, ElectroPopFlamingoBoss.StarlightCascade, 0.35f, 0.8f, 1.2f, 1.6f);
            yield return Fell();
            yield return Change(ElectroPopFlamingoBoss.EncoreAct, "F5_ignite");
            yield return Show(5, ElectroPopFlamingoBoss.SupernovaFinale, 0.28f, 0.62f, 1.13f, 1.65f, 2.4f, 3f, 3.36f, 3.8f);
            yield return Fell();
            yield return Until(() => director.State == EncounterState.Victory, 3f, "victory");
            yield return new WaitForSeconds(1.2f);
            yield return JourneyTests.Capture("F6_defeat");
            Assert.That(GameProgress.IsCleared(BossIds.ElectroPopFlamingo));
            Assert.That(GameProgress.Knows(MoveTechIds.SpotlightStep));
            Assert.That(GameProgress.OwnsOutfit(OutfitIds.Headliner));
            var screen = Object.FindFirstObjectByType<VictoryScreen>();
            for (float t = 0f; t < 40f && !screen.IsOpen; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(screen.IsOpen);
            yield return new WaitForSecondsRealtime(1.8f);
            yield return JourneyTests.Capture("F7_victory");
        }

        /// <summary>Two rounds of the hologram platforms, with real colliders.</summary>
        private IEnumerator PlatformsTakeTurns()
        {
            var pair = Object.FindFirstObjectByType<HoloPlatforms>();
            Assert.That(pair, Is.Not.Null);
            var gone = new bool[pair.surfaces.Length];
            int shots = 0;
            for (float t = 0f; t < 9f; t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                Assert.That(pair.surfaces.Any(s => s.enabled), "one of them is always there");
                for (int i = 0; i < gone.Length; i++)
                    if (!pair.surfaces[i].enabled && !gone[i]) { gone[i] = true; yield return JourneyTests.Capture("F3_platforms_" + shots++); }
                yield return null;
            }
            Assert.That(gone.All(g => g), "both have been away");
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator TheLoungeLeadsToTheStudio()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.StartBoss(BossIds.ElectroPopFlamingo);
            yield return Until(() => SceneManager.GetActiveScene().name == "Pop", 8f, "the lounge");
            yield return new WaitForSeconds(0.8f);
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            director = Object.FindFirstObjectByType<EncounterDirector>();
            Camera.main.aspect = 16f / 9f;
            yield return JourneyTests.Capture("F0_lounge");
            input.Move = Vector2.right;
            yield return Until(() => director.State == EncounterState.GateOpening, 25f, "the gate");
            yield return new WaitForSeconds(0.6f);
            yield return JourneyTests.Capture("F0_gate");
            yield return Until(() => director.State == EncounterState.Intro, 25f, "walking right starts the duel");
            input.Move = Vector2.zero;
            yield return Until(() => director.IsDialoguePlaying, 8f, "the first line");
            yield return new WaitForSeconds(1f);
            yield return JourneyTests.Capture("F0_intro");
            for (float t = 0f; t < 30f && director.State == EncounterState.Intro; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
        }
    }
}
