using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Plays the rewards of the final boss in a real arena, to the right and to the left, in two outfits, and photographs every hit.</summary>
    public class HitmakerTourTests
    {
        private string save;
        private PlayerController player;
        private ScriptedPlayerInput input;
        private BossController boss;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "hitmaker_tour.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) GameProgress.RecordVictory(id);
            GameProgress.RememberGathering();
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
            GameProgress.SetLoadout(MoveIds.Mantis);
            GameProgress.SetMoveTech(MoveTechIds.StandStill);
            GameProgress.SetRemixAttack(RemixAttacks.GreatestHits);
            GameProgress.SetOffHand(OffHands.GoldRecord);
            GameProgress.SetOutfit(OutfitIds.Hitmaker);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            SharedState.DropTestHandlers();
            Time.timeScale = 1f;
            yield return EmptyStage.Clear();   // the next test must not begin in an arena
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private void Stand(float side, float away = 2.4f)
        {
            Vector3 spot = boss.transform.position + Vector3.left * side * away;
            player.transform.position = spot;
            player.GetComponent<Rigidbody2D>().position = spot;
            player.Face(side);
        }

        private static IEnumerator Shot(string name)
        {
            yield return null;
            yield return null;
            Time.timeScale = 0f;
            yield return JourneyTests.Capture("HM_" + name);
            Time.timeScale = 1f;
        }

        /// <summary>A fresh duel against a goat who only stands there. Every part starts one, or he would reach the end of an act and be untouchable.</summary>
        private IEnumerator Enter(string bossId = BossIds.MetalGoat)
        {
            EncounterDirector before = Object.FindFirstObjectByType<EncounterDirector>(), director = null;
            UiServices.Navigation.RetryBoss(bossId);
            yield return new WaitForSeconds(1f);
            for (float t = 0f; t < 12f && (director == null || director == before || director.State != EncounterState.Fighting); t += Time.deltaTime)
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
        }

        [UnityTest, Timeout(400000)]
        public IEnumerator EveryRewardPlaysInTheArena()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            yield return Enter();
            Assert.That(player.MoveTech.Id, Is.EqualTo(MoveTechIds.StandStill));
            Assert.That(player.RemixAttackId, Is.EqualTo(RemixAttacks.GreatestHits));
            Assert.That(player.OffHandId, Is.EqualTo(OffHands.GoldRecord));
            StringAssert.Contains("hitmaker", player.animator.set.name);

            Stand(1f, 6f);
            yield return new WaitForSeconds(0.6f);
            yield return Shot("outfit_stand");
            input.Move = Vector2.left;
            yield return new WaitForSeconds(0.35f);
            yield return Shot("outfit_run_left");
            input.Move = Vector2.right;
            yield return new WaitForSeconds(0.35f);
            yield return Shot("outfit_run_right");
            input.PressJump();
            yield return new WaitForSeconds(0.25f);
            yield return Shot("outfit_jump");
            input.Move = Vector2.zero;
            input.JumpHeld = false;
            yield return new WaitForSeconds(0.8f);

            string started = null;
            int swings = 0;
            GameEvents.PlayerAttackStarted += (p, id, slot) => { started = id; swings = 0; };
            GameEvents.AttackActive += (who, id, at, facing) => { if (player != null && who == player.gameObject) swings++; };
            for (int pass = 0; pass < 4; pass++)
            {
                if (pass > 0) yield return Enter();
                float side = pass % 2 == 0 ? 1f : -1f;
                Assert.That(player.SetLoadout(new ComboLoadout { moveIds = (string[])(pass < 2 ? MoveIds.Mantis : MoveIds.True).Clone() }, out _));
                Stand(side);
                yield return new WaitForSeconds(1.3f);
                for (int slot = 0; slot < 5; slot++)
                {
                    string expected = player.Loadout[(ComboSlot)slot];
                    if (started != expected) started = null;   // the press he has kept may have started it already, while the last photograph was taken
                    for (float t = 0f; t < 2.5f && started != expected; t += Time.deltaTime) { input.PressAttack(); yield return null; }
                    Assert.That(started, Is.EqualTo(expected));
                    int hits = player.library.Find(started).hits.Count;
                    for (int h = 1; h <= hits; h++)
                    {
                        for (float t = 0f; t < 2f && swings < h; t += Time.deltaTime) yield return null;
                        if (hits > 5 && h != 2 && h != 6 && h != hits) continue;
                        yield return Shot($"move{pass}_{slot}_{h}");
                    }
                }
                yield return new WaitForSeconds(1.2f);
            }

            yield return Enter();
            for (int pass = 0; pass < 2; pass++)
            {
                float side = pass == 0 ? 1f : -1f;
                yield return new WaitForSeconds(1.5f);
                Stand(side);
                yield return new WaitForSeconds(0.3f);
                input.PressMoveTech();
                for (float t = 0f; t < 1f && player.State != PlayerState.MoveTech; t += Time.deltaTime) yield return null;
                yield return new WaitForSeconds(0.1f);
                yield return Shot($"still{pass}_1");
                bool struck = false, slipped = false;
                void OnSlip(GameObject who, Vector2 a, Vector2 b, float f, bool moved) => slipped = moved;
                void OnStrike(GameObject who, Vector2 at, float f) => struck = true;
                GameEvents.StoodStill += OnSlip;
                GameEvents.StillStruck += OnStrike;
                var blow = new DamageInfo { AttackId = "test", Team = Team.Boss, Amount = 20f, Direction = Vector2.left * side, Point = player.transform.position };
                Assert.That(player.Vitals.ReceiveHit(blow), Is.EqualTo(HitOutcome.Evaded));
                for (float t = 0f; t < 1f && !slipped; t += Time.deltaTime) yield return null;
                yield return Shot($"still{pass}_2");
                for (float t = 0f; t < 1f && !struck; t += Time.deltaTime) yield return null;
                Assert.IsTrue(struck);
                yield return Shot($"still{pass}_3");
                GameEvents.StoodStill -= OnSlip;
                GameEvents.StillStruck -= OnStrike;
            }

            yield return Enter();
            int hitsSeen = 0;
            void OnHit(DamageInfo hit, HitOutcome outcome, GameObject target) { if (hit.Thrown) hitsSeen++; }
            GameEvents.HitResolved += OnHit;
            Stand(1f, 5f);
            yield return new WaitForSeconds(0.5f);
            input.PressOffHand();
            for (float t = 0f; t < 1f && player.InTheAir == 0; t += Time.deltaTime) yield return null;
            yield return Shot("record_1");
            for (float t = 0f; t < 2f && hitsSeen == 0; t += Time.deltaTime) yield return null;
            yield return Shot("record_2");
            yield return new WaitForSeconds(0.2f);
            yield return Shot("record_3");
            for (float t = 0f; t < 3f && hitsSeen < 3; t += Time.deltaTime) yield return null;
            Assert.That(hitsSeen, Is.EqualTo(3));
            GameEvents.HitResolved -= OnHit;

            yield return Enter();
            boss.enabled = true;   // he has to be able to be hurt
            yield return null;
            // The blow alone would end his first act, and the beats would wait for the next one: his acts end later here.
            boss.definition = Object.Instantiate(boss.definition);
            boss.definition.maxHealth = 600f;
            player.FillRemixMeter();
            int beats = 0;
            GameEvents.EncoreBeat += (who, id, at) => beats++;
            input.PressRemix();
            for (float t = 0f; t < 2f && !RemixPerformance.Playing; t += Time.unscaledDeltaTime) yield return null;
            Assert.IsTrue(RemixPerformance.Playing);
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSecondsRealtime(0.7f);
                if (RemixPerformance.Playing) yield return Scene($"special_{i}");
            }
            for (float t = 0f; t < 8f && RemixPerformance.Playing; t += Time.unscaledDeltaTime) yield return null;
            boss.enabled = false;
            int seen = 0;
            for (float t = 0f; t < 5f && beats < 8; t += Time.deltaTime)
            {
                if (beats > seen) { seen = beats; yield return Shot("encore_" + seen); }
                yield return null;
            }
            Assert.That(beats, Is.EqualTo(8));

            // Changing clothes in between changes the pictures, not the moves.
            GameProgress.RecordVictory(BossIds.EmoOwl);
            UiServices.Wardrobe.Wear(OutfitIds.Nocturne);
            yield return null;
            StringAssert.Contains("nocturne", player.animator.set.name);
        }

        /// <summary>The first blow or one of the beats may end his act. The beats still owed wait until he can be reached again; none is lost.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator NoBeatIsLostWhenHisActEndsInBetween()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            yield return Enter(BossIds.SynthHawk);   // his second act ends by itself; the goat has to be run away from
            boss.enabled = true;
            int beats = 0, atChange = -1;
            GameEvents.EncoreBeat += (who, id, at) => beats++;
            GameEvents.BossPhaseChanged += (id, act) => { if (act == 2) atChange = beats; };
            player.FillRemixMeter();
            input.PressRemix();
            for (float t = 0f; t < 2f && !RemixPerformance.Playing; t += Time.unscaledDeltaTime) yield return null;
            Assert.IsTrue(RemixPerformance.Playing);
            while (RemixPerformance.Playing) { Assert.AreEqual(0, beats, "no beat while the world stands still"); yield return null; }
            string seen = "";
            for (float t = 0f; t < 120f && beats < 8; t += Time.deltaTime)
            {
                string now = $"act {boss.Act} reach {boss.CanBeReached} alive {player.Vitals.IsAlive} same {Object.FindFirstObjectByType<PlayerController>() == player}";
                if (!seen.EndsWith(now)) seen += $"\n{t:0.0}s, beats {beats}, health {boss.Health:0}/{player.Vitals.Health:0}, " + now;
                player.Vitals.GrantSafety(1f);   // not RefillForEncounter: that begins a new fight, and with it everything owed is gone
                yield return null;
            }
            Assert.That(atChange, Is.InRange(0, 7), "his act ended before the last beat" + seen);
            Assert.That(beats, Is.EqualTo(8), seen);
        }

        private static IEnumerator Scene(string name) { yield return JourneyTests.Capture("HM_" + name); }

        [UnityTest, Timeout(120000)]
        public IEnumerator TheMenusHaveRoomForHim()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.8f);
            Camera.main.aspect = 16f / 9f;
            var go = new GameObject("Menus");
            var jukebox = go.AddComponent<JukeboxScreen>();
            jukebox.Open();
            yield return new WaitForSecondsRealtime(0.5f);
            jukebox.Browse(8);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(jukebox.Shown.Id, Is.EqualTo(BossIds.MainstreamMantis));
            yield return JourneyTests.Capture("HM_menu_jukebox");
            jukebox.Close();
            var cabinet = go.AddComponent<RematchScreen>();
            cabinet.Open();
            yield return new WaitForSecondsRealtime(0.5f);
            cabinet.Browse(8);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(cabinet.Shown.Id, Is.EqualTo(BossIds.MainstreamMantis));
            yield return JourneyTests.Capture("HM_menu_rematch");
            cabinet.Close();

            var closet = go.AddComponent<ClosetScreen>();
            closet.Open();
            yield return new WaitForSecondsRealtime(0.6f);
            Assert.That(closet.Shown.Id, Is.EqualTo(OutfitIds.Hitmaker));
            yield return JourneyTests.Capture("HM_menu_closet");
            closet.Close();

            var relics = go.AddComponent<RelicScreen>();
            relics.Show(false);
            yield return new WaitForSecondsRealtime(0.5f);
            int royalties = System.Array.FindIndex(Relics.All, r => r.Id == RelicIds.Royalties);
            for (int i = 0; i < royalties; i++)
            {
                var focus = EventSystem.current.currentSelectedGameObject.GetComponent<UiControl>();
                if (!focus.MoveOverride(MoveDirection.Down)) focus.navigation.selectOnDown.Select();
                yield return null;
            }
            Assert.That(relics.Current, Is.EqualTo(royalties));
            yield return new WaitForSecondsRealtime(0.5f);
            yield return JourneyTests.Capture("HM_menu_relic");
            relics.Close();

            var loadout = Object.FindFirstObjectByType<LoadoutScreen>(FindObjectsInactive.Include);
            foreach (var (set, shot) in new[] { (MoveIds.Mantis, "HM_menu_loadout_mantis"), (MoveIds.True, "HM_menu_loadout_true") })
            {
                GameProgress.SetLoadout(set);
                loadout.Open();
                yield return new WaitForSecondsRealtime(0.7f);
                yield return JourneyTests.Capture(shot);
                loadout.Close();
                yield return null;
            }

            var victory = go.AddComponent<VictoryScreen>();
            victory.Show(BossIds.MainstreamMantis, true, new DuelResult { Run = new DuelRun { stats = new DuelStats { seconds = 402f }, grade = DuelGrade.A, score = 82, step = 1 }, NewBest = true }, () => { });
            yield return JourneyTests.ShowOver(victory);
            yield return JourneyTests.Capture("HM_menu_victory");
            victory.Close();
            Object.Destroy(go);
        }
    }
}
