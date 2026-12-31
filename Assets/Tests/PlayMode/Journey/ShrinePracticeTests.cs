using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>The real Shrine: the practice dummy on its mat, and every device answering with its own words.</summary>
    public class ShrinePracticeTests
    {
        private string save;
        private Func<bool> usual;
        private PlayerController player;
        private PracticeDummy dummy;
        private ScriptedPlayerInput input;
        private ShrineUi ui;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "practice.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string boss in BossIds.Standard) GameProgress.RecordVictory(boss);
            GameProgress.RememberGathering();
            usual = ShrineGathering.CanEnter;
            ShrineGathering.CanEnter = () => true;   // the changed Shrine: everything works as before
            GameProgress.SetRemixAttack(RemixAttacks.HellOfASolo);
            SceneManager.LoadScene("Hub");
            yield return null;
            yield return new WaitForSeconds(0.6f);
            player = Object.FindFirstObjectByType<PlayerController>();
            dummy = Object.FindFirstObjectByType<PracticeDummy>();
            ui = Object.FindFirstObjectByType<ShrineUi>();
            player.Input = input = new ScriptedPlayerInput();
            player.CriticalRoll = player.EchoRoll = () => 1f;
            Camera.main.aspect = 16f / 9f;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            SharedState.DropTestHandlers();
            float end = Time.realtimeSinceStartup + 8f;
            while (RemixPerformance.Playing && Time.realtimeSinceStartup < end) yield return null;
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            ShrineGathering.CanEnter = usual;
            if (File.Exists(save)) File.Delete(save);
        }

        private static IEnumerator Until(Func<bool> done, float limit, string what)
        {
            float end = Time.realtimeSinceStartup + limit;
            while (!done()) { if (Time.realtimeSinceStartup > end) Assert.Fail("Timed out: " + what); yield return null; }
        }

        private IEnumerator Place(float x)
        {
            player.transform.position = new Vector3(x, 0.05f);
            player.GetComponent<Rigidbody2D>().position = new Vector2(x, 0.05f);
            yield return new WaitForSeconds(0.2f);
        }

        /// <summary>Beside the dummy, looking at it.</summary>
        private IEnumerator StepUp()
        {
            yield return Place(dummy.transform.position.x - 1.7f);
            input.Move = Vector2.right;
            yield return new WaitForSeconds(0.05f);
            input.Move = Vector2.zero;
            yield return new WaitForSeconds(0.3f);
        }

        private IEnumerator Walk(float x)
        {
            float side = Mathf.Sign(x - player.transform.position.x), end = Time.realtimeSinceStartup + 20f;
            input.Move = new Vector2(side, 0f);
            while ((x - player.transform.position.x) * side > 0f)
            {
                if (Time.realtimeSinceStartup > end) Assert.Fail($"Stuck at {player.transform.position} on the way to {x}");
                yield return null;
            }
            input.Move = Vector2.zero;
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator OnTheMatEverythingIsReadyAndElsewhereItIsNot()
        {
            Assert.IsFalse(player.Practicing, "the start is not on the mat");
            Assert.AreEqual(0f, player.RemixMeter);
            Assert.IsFalse(ui.Hud.IsOpen, "no fight, no HUD");
            int charges = player.OffHandCharges;
            input.PressOffHand();
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(charges - 1, player.OffHandCharges, "elsewhere a throw costs a charge");
            yield return JourneyTests.Capture("dummy_1_away");

            yield return StepUp();
            Assert.IsTrue(player.Practicing);
            Assert.AreEqual(1f, player.RemixMeter);
            Assert.AreEqual(charges, player.OffHandCharges);
            Assert.IsTrue(ui.Hud.IsOpen);
            int hits = 0;
            GameEvents.HitResolved += Count;
            for (int k = 0; k < charges + 3; k++)
            {
                input.PressOffHand();
                yield return new WaitForSeconds(0.45f);
                Assert.AreEqual(charges, player.OffHandCharges, "throw " + k);
            }
            yield return Until(() => hits >= charges + 1, 3f, "more throws land than he has charges, got " + hits);
            GameEvents.HitResolved -= Count;
            yield return JourneyTests.Capture("dummy_2_mat");

            yield return Walk(dummy.transform.position.x + dummy.matReach + dummy.matGrace + 1f);
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(player.Practicing);
            Assert.AreEqual(0f, player.RemixMeter, "the meter stays on the mat");
            Assert.IsFalse(ui.Hud.IsOpen);
            void Count(DamageInfo hit, HitOutcome outcome, GameObject who) { if (who == dummy.gameObject) hits++; }
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator ItTakesCombosLosesItsBalanceAndNeverFalls()
        {
            string before = File.ReadAllText(save);
            yield return StepUp();
            float health = player.Vitals.Health;
            int flasks = player.Vitals.Flasks;
            bool numbers = false, hitShown = false, pictured = false;
            var words = Object.FindFirstObjectByType<DamageNumbers>();
            float end = Time.realtimeSinceStartup + 50f;
            while (!dummy.IsStaggered)
            {
                if (Time.realtimeSinceStartup > end) Assert.Fail("Combos should stagger it, balance " + dummy.StaggerShare);
                // The Closer may carry him past it: back to work.
                if (player.State == PlayerState.Grounded && Mathf.Abs(player.transform.position.x - dummy.transform.position.x + 1.7f) > 1f) yield return StepUp();
                input.PressAttack();
                yield return new WaitForSeconds(0.1f);
                numbers |= words.Showing.Count > 0;
                hitShown |= dummy.animator.Current == "hit" || dummy.animator.Current == "spin";
                if (!pictured && dummy.StaggerShare > 0.3f && dummy.animator.Current == "hit") { pictured = true; yield return JourneyTests.Capture("dummy_3_combo"); }
            }
            Assert.IsTrue(numbers, "damage numbers");
            Assert.IsTrue(hitShown, "it reacts to hits");
            Assert.AreEqual("stagger", dummy.animator.Current);
            yield return JourneyTests.Capture("dummy_4_stagger");
            yield return Until(() => !dummy.IsStaggered, 6f, "it recovers");
            yield return Until(() => dummy.animator.Current == "idle", 3f, "and hangs there again");

            dummy.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Player, Amount = 1e9f, Direction = Vector2.right, Point = dummy.transform.position });
            yield return new WaitForSeconds(0.2f);
            Assert.IsTrue(dummy.IsAlive);
            Assert.AreEqual(dummy.definition.maxHealth, dummy.Health, "good as new");
            Assert.AreEqual(health, player.Vitals.Health, "it never strikes back");
            Assert.AreEqual(flasks, player.Vitals.Flasks);
            Assert.AreEqual(before, File.ReadAllText(save), "nothing done here is written down");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator PracticeFillsNoFlask()
        {
            yield return StepUp();
            while (player.Vitals.Flasks > 0)
            {
                int before = player.Vitals.Flasks;
                player.Vitals.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Boss, Amount = 30f, Direction = Vector2.left, Point = player.transform.position });
                yield return new WaitForSeconds(1.2f);
                input.PressHeal();
                yield return Until(() => player.Vitals.Flasks < before, 4f, "drinks");
                yield return new WaitForSeconds(0.3f);
            }
            yield return StepUp();
            float dealt = 0f;
            GameEvents.HitResolved += Count;
            void Count(DamageInfo hit, HitOutcome outcome, GameObject who) { if (who == dummy.gameObject) dealt += hit.Amount; }
            for (int k = 0; k < 6 && dealt < player.Vitals.flaskEarnDamage * 1.5f; k++)
            {
                input.PressRemix();
                yield return Until(() => player.IsPerforming, 3f, "remix " + k);
                yield return Until(() => !player.IsPerforming, 10f, "remix over");
                yield return new WaitForSeconds(0.6f);
                yield return StepUp();
            }
            GameEvents.HitResolved -= Count;
            Assert.Greater(dealt, player.Vitals.flaskEarnDamage, "enough for a flask in a fight");
            Assert.AreEqual(0, player.Vitals.Flasks);
            yield return Walk(dummy.transform.position.x + dummy.matReach + dummy.matGrace + 1f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(player.Vitals.maxFlasks, player.Vitals.Flasks, "off the mat he has everything again");
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator EveryRemixAttackWorksThereAgainAndAgain()
        {
            string music = AudioDirector.Instance != null ? AudioDirector.Instance.CurrentMusic : null;
            yield return StepUp();
            foreach (string id in RemixAttacks.All.Select(a => a.Id))
            {
                new GameServices().EquipRemix(id);
                yield return StepUp();
                float dealt = 0f;
                void Count(DamageInfo hit, HitOutcome outcome, GameObject who) { if (who == dummy.gameObject) dealt += hit.Amount; }
                GameEvents.HitResolved += Count;
                input.PressRemix();
                yield return Until(() => player.IsPerforming, 3f, id + " starts");
                if (id == RemixAttacks.HellOfASolo)
                {
                    yield return new WaitForSecondsRealtime(0.8f);
                    Assert.IsTrue(Object.FindFirstObjectByType<RemixCinema>().ShowsScene, "the scene plays");
                    yield return JourneyTests.Capture("dummy_5_remix");
                }
                yield return Until(() => !player.IsPerforming, 12f, id + " ends");
                yield return new WaitForSeconds(0.5f);
                GameEvents.HitResolved -= Count;
                Assert.Greater(dealt, 0f, id + " lands");
                Assert.AreEqual(1f, Time.timeScale, id);
                Assert.AreEqual(1f, player.RemixMeter, id + ": ready again at once");
                Assert.IsTrue(dummy.IsAlive);
                float from = player.transform.position.x;
                input.Move = Vector2.left;
                yield return new WaitForSeconds(0.8f);
                input.Move = Vector2.zero;
                Assert.Less(player.transform.position.x, from - 0.5f, id + ": he can walk again");
            }
            yield return JourneyTests.Capture("dummy_6_after_remix");
            if (music != null) Assert.AreEqual(music, AudioDirector.Instance.CurrentMusic, "the jukebox plays on");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator AChangedLoadoutCanBeTriedAtOnce()
        {
            yield return StepUp();
            yield return Walk(6.4f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(ShrineSpotKind.Loadout, ShrineSpot.Current?.kind);
            ShrineSpot.Current.Use();
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.IsTrue(ui.Loadout.IsOpen);
            var services = new GameServices();
            services.EquipOffHand(OffHands.Cowbell);
            services.EquipRemix(RemixAttacks.LastWord);
            ui.Loadout.Close();
            yield return new WaitForSecondsRealtime(0.4f);
            yield return Walk(dummy.transform.position.x - 2f);
            Assert.AreEqual(OffHands.Cowbell, player.OffHandId);
            Assert.AreEqual(OffHands.Find(OffHands.Cowbell).Charges, player.OffHandCharges);
            string used = null;
            GameEvents.RemixAttackStarted += (who, id, seconds, cinematic) => used = id;
            yield return new WaitForSeconds(0.3f);
            input.PressRemix();
            yield return Until(() => used != null, 3f, "the new Remix Attack");
            Assert.AreEqual(RemixAttacks.LastWord, used);
            yield return Until(() => !player.IsPerforming, 12f, "its end");
        }

        /// <summary>Some of the devices once kept silent: walk past all of them, both ways.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator EveryDeviceSpeaksFromBothSides()
        {
            string said = "";
            void Hear(string words) => said = words;
            UiSignals.InteractionPrompt += Hear;
            try
            {
                List<ShrineSpot> spots = Object.FindObjectsByType<ShrineSpot>(FindObjectsSortMode.None).Where(s => s.kind != ShrineSpotKind.Rival && s.kind != ShrineSpotKind.Mantis).OrderBy(s => s.transform.position.x).ToList();
                Assert.AreEqual(Enum.GetValues(typeof(ShrineSpotKind)).Length - 2, spots.Count);
                yield return Place(2f);
                foreach (bool back in new[] { false, true })
                {
                    foreach (ShrineSpot spot in back ? Enumerable.Reverse(spots) : spots)
                    {
                        yield return Walk(spot.transform.position.x + (back ? 0.4f : -0.4f));
                        yield return new WaitForSeconds(0.15f);
                        Assert.AreEqual(spot, ShrineSpot.Current, spot.kind + (back ? " from the right" : " from the left"));
                        Assert.AreEqual(spot.prompt, said);
                        if (spot.kind == ShrineSpotKind.Venture) continue; // leaves the Shrine
                        UiScreen screen = Screen(spot.kind);
                        spot.Use();
                        yield return new WaitForSecondsRealtime(0.5f);
                        Assert.IsTrue(screen.IsOpen, spot.kind + " opens");
                        Assert.AreEqual("", said, "no words behind an open screen");
                        screen.Close();
                        yield return new WaitForSecondsRealtime(0.5f);
                        Assert.AreEqual(spot.prompt, said, spot.kind + " speaks again after closing");
                    }
                    // Between the devices nobody speaks: the mat is quiet.
                    yield return Place(back ? 2f : spots[spots.Count - 1].transform.position.x + 2.5f);
                }
                yield return Place(dummy.transform.position.x);
                yield return new WaitForSeconds(0.2f);
                Assert.IsNull(ShrineSpot.Current);
                Assert.AreEqual("", said);
            }
            finally { UiSignals.InteractionPrompt -= Hear; }
        }

        private UiScreen Screen(ShrineSpotKind kind) => kind switch
        {
            ShrineSpotKind.Loadout => ui.Loadout,
            ShrineSpotKind.Rematch => ui.Rematch,
            ShrineSpotKind.Closet => ui.Closet,
            ShrineSpotKind.Relics => ui.Relics,
            ShrineSpotKind.Katanas => ui.Katanas,
            _ => ui.Jukebox
        };

        /// <summary>The mat keeps clear of the altar, so its prompt and practice never meet.</summary>
        [Test]
        public void TheMatIsClearOfEveryDevice()
        {
            foreach (ShrineSpot spot in Object.FindObjectsByType<ShrineSpot>(FindObjectsSortMode.None))
                Assert.Greater(Mathf.Abs(spot.transform.position.x - dummy.transform.position.x), dummy.matReach + 1.5f, spot.kind.ToString());
        }
    }
}
