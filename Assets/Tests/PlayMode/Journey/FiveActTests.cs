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
    /// <summary>The later acts of Metal Goat in the real scene, with health untouched where it matters.</summary>
    public class FiveActTests
    {
        private string save;
        private MetalGoatBoss goat;
        private PlayerController player;
        private EncounterDirector director;
        private ScriptedPlayerInput input;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "five_acts.json");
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

        private IEnumerator Until(System.Func<bool> done, float limit, string what)
        {
            for (float t = 0f; t < limit; t += Time.deltaTime)
            {
                if (done()) yield break;
                yield return null;
            }
            Assert.Fail("Timed out: " + what);
        }

        /// <summary>Opens the arena and jumps ahead: the solo is cut short, the chase is the real one.</summary>
        private IEnumerator ReachChase()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.RetryBoss(BossIds.MetalGoat);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            goat = (MetalGoatBoss)director.boss;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            goat.definition = Object.Instantiate(goat.definition);
            goat.definition.FindAttack(MetalGoatBoss.InfernalSolo).active = 0.3f;
            Hit(5000f);
            var stages = Object.FindFirstObjectByType<BossStages>();
            bool covered = false;
            int shots = 0;
            float next = 0f;
            for (float t = 0f; t < 25f && !(goat.Act == 3 && goat.State != BossState.PhaseTransition); t += Time.deltaTime)
            {
                input.Move = new Vector2(stages.Under != null ? stages.Under.direction : 0f, 0f);
                covered |= stages.Under != null;
                if (stages.Under != null && shots < 10 && t >= next) { next = t + 0.8f; yield return JourneyTests.Capture("29_break_" + shots++); }
                yield return null;
            }
            Assert.That(covered, "Funky runs through the broken wall himself");
            input.Move = Vector2.zero;
            Assert.That(goat.Act, Is.EqualTo(3), "the chase");
            player.Vitals.RefillForEncounter();
        }

        /// <summary>Keeps running while the way leads somewhere.</summary>
        private IEnumerator RunOn(string shot)
        {
            var stages = Object.FindFirstObjectByType<BossStages>();
            yield return Until(() => stages.Under != null, 5f, "the way out");
            float next = Time.time;
            for (int i = 0; stages.Under != null; )
            {
                input.Move = new Vector2(stages.Under.direction, 0f);
                if (i < 10 && Time.time >= next) { next = Time.time + 0.8f; yield return JourneyTests.Capture(shot + "_" + i++); }
                yield return null;
            }
            input.Move = Vector2.zero;
        }

        private void Hit(float amount) => goat.ReceiveHit(new DamageInfo { Amount = amount, Source = player.gameObject, Team = Team.Player, AttackId = "test" });

        [UnityTest, Timeout(150000)]
        public IEnumerator AllFiveActsPlayToVictory()
        {
            yield return ReachChase();
            Assert.That(player.transform.position.x, Is.InRange(120f, 320f), "Funky is in the hallway");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("Backstage Hallway"));
            float start = Time.time;
            var hurt = new System.Collections.Generic.List<string>();
            System.Action<DamageInfo, HitOutcome, GameObject> note = (hit, outcome, target) => { if (hit.Team == Team.Boss && outcome == HitOutcome.Hit) hurt.Add($"{hit.AttackId} {hit.Amount:0} at {goat.chase.Along(player.transform.position.x):0}"); };
            GameEvents.HitResolved += note;
            int shot = 0;
            float nextShot = 1.5f;
            while (goat.Act == 3 && Time.time - start < 60f)
            {
                Assert.That(player.Vitals.IsAlive, "The runner should survive the chase");
                ChaseRunner.Step(player, goat, input);
                if (Time.time - start > nextShot && shot < 6) { nextShot += 4.5f; yield return JourneyTests.Capture("30_chase_" + shot++); }
                yield return null;
            }
            GameEvents.HitResolved -= note;
            float seconds = Time.time - start;
            Assert.That(goat.Act, Is.EqualTo(4), "Reaching the exit should end the chase");
            yield return RunOn("31_tunnel");
            Assert.That(seconds, Is.InRange(20f, 45f));
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/chase.txt", $"chase: {seconds:0.0}s, Funky {player.Vitals.Health:0}, smashed {goat.chase.obstacles.Count(o => o.Broken)}/{goat.chase.obstacles.Count}, hurt by: {string.Join(", ", hurt)}\n");

            yield return Until(() => goat.State == BossState.Staggered, 8f, "the opening of act 4");
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
            Assert.That(player.transform.position.x, Is.InRange(360f, 390f), "Funky is at the concert");
            Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked), "Funky has control");
            Assert.That(goat.IsInvulnerable, Is.False);
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("Hell Stage Arena"));
            yield return JourneyTests.Capture("31_concert");
            yield return Watch("32_concert", 12f, 4);

            var stages = Object.FindFirstObjectByType<BossStages>();
            Hit(5000f);
            yield return Until(() => stages.Busy, 8f, "the stage catches fire");
            float lit = Time.time;
            for (int i = 0; stages.Busy;)
            {
                Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked), "Funky keeps control");
                if (i < 3 && Time.time - lit > 0.2f + i * 0.35f) yield return JourneyTests.Capture("33_ignite_" + i++);
                yield return null;
            }
            yield return Until(() => goat.Act == 5 && goat.State != BossState.PhaseTransition, 8f, "act 5");
            Assert.That(player.transform.position.x, Is.InRange(360f, 390f));
            yield return JourneyTests.Capture("33_inferno");
            yield return Watch("34_inferno", 24f, 8);

            Hit(5000f);
            yield return Until(() => director.State == EncounterState.Victory, 3f, "victory");
            Assert.That(GameProgress.IsCleared(BossIds.MetalGoat));
            DuelRecord record = GameProgress.Record(BossIds.MetalGoat);
            Assert.That(record.wins, Is.EqualTo(1));
            Assert.That(record.best.stats.seconds, Is.InRange(50f, 200f));
            Assert.That(record.best.stats.hitsTaken, Is.GreaterThan(0));
            Assert.That(record.best.stats.act, Is.EqualTo(5));
            var screen = Object.FindFirstObjectByType<VictoryScreen>();
            for (float t = 0f; t < 40f && !screen.IsOpen; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(screen.IsOpen);
            yield return new WaitForSecondsRealtime(1.8f);
            yield return JourneyTests.Capture("37_graded");
        }

        private IEnumerator Watch(string name, float seconds, int shots)
        {
            float start = Time.time;
            int taken = 0;
            while (Time.time - start < seconds)
            {
                player.Vitals.RefillForEncounter();
                // Catch attacks in the act rather than the pauses between them.
                if (taken < shots && goat.State == BossState.Attacking && Time.time - start > taken * seconds / shots)
                {
                    yield return new WaitForSeconds(0.55f);
                    yield return JourneyTests.Capture(name + "_" + taken++);
                }
                yield return null;
            }
        }

        /// <summary>Standing still must hurt but never trap: he is pushed along and the fight goes on or ends cleanly.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator StandingStillGetsTrampledAndLosesCleanly()
        {
            yield return ReachChase();
            float before = player.Vitals.Health;
            yield return Until(() => player.Vitals.Health < before, 12f, "the goat should catch a player who stands still");
            yield return Until(() => !player.Vitals.IsAlive, 40f, "and finish the job");
            yield return Until(() => director.State == EncounterState.Defeat, 3f, "defeat");
            Assert.That(goat.hazards.ActiveCount, Is.Zero);
            Assert.That(GameProgress.IsCleared(BossIds.MetalGoat), Is.False);
            Assert.That(GameProgress.Record(BossIds.MetalGoat).losses, Is.EqualTo(1));
            var screen = Object.FindFirstObjectByType<DefeatScreen>();
            for (float t = 0f; t < 40f && !screen.IsOpen; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            yield return new WaitForSecondsRealtime(1f);
            yield return JourneyTests.Capture("38_defeat");
        }

        /// <summary>Unmarked floor is safe: the second set of lanes only shows once the first has erupted.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator FireLanesAreMarkedOneSetAtATime()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.RetryBoss(BossIds.MetalGoat);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            goat = (MetalGoatBoss)director.boss;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            player.CriticalRoll = () => 0f;
            Camera.main.aspect = 16f / 9f;
            goat.definition = Object.Instantiate(goat.definition);
            BossAttackDefinition gate = goat.definition.FindAttack(MetalGoatBoss.Hellgate);
            gate.acts = new System.Collections.Generic.List<int> { 1 };
            goat.definition.attacks.RemoveAll(a => a != gate);
            var pillars = new System.Func<System.Collections.Generic.List<BossHazard>>(() => goat.hazards.All.Where(h => h.InUse && h.Spec.Kind == BossHazardKind.Pillar).ToList());
            yield return Until(() => pillars().Count > 0, 10f, "the first lanes");
            int first = pillars().Count;
            yield return new WaitForSeconds(0.4f);
            Assert.That(pillars().Count, Is.EqualTo(first));
            Assert.That(pillars().All(p => !p.Launched));
            yield return JourneyTests.Capture("39_lanes_marked");
            yield return Until(() => pillars().Any(p => p.Launched), 1f, "the eruption");
            yield return new WaitForSeconds(0.2f);
            Assert.That(pillars().Count(p => p.Launched), Is.EqualTo(first));
            Assert.That(pillars().Count(p => !p.Launched), Is.EqualTo(first - 1), "Now the gaps are marked");
            foreach (BossHazard p in pillars()) Assert.That(p.Spec.Hit.FromStage);
            yield return JourneyTests.Capture("39_lanes_erupt");

            player.transform.position = goat.transform.position + Vector3.left * 1.6f;
            player.GetComponent<Rigidbody2D>().position = player.transform.position;
            player.Face(1f);
            var confetti = Object.FindFirstObjectByType<ConfettiFx>();
            for (float t = 0f; t < 4f && confetti.Live == 0; t += Time.deltaTime) { player.Vitals.RefillForEncounter(); input.PressAttack(); yield return null; }
            Assert.That(confetti.Live, Is.GreaterThan(10), "A lucky hit throws confetti");
            yield return new WaitForSecondsRealtime(0.12f);
            yield return JourneyTests.Capture("41_critical");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator LoadoutAlwaysShowsTheBuildBonuses()
        {
            GameProgress.RecordVictory(BossIds.MetalGoat);
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            Camera.main.aspect = 16f / 9f;
            UiServices.Loadout.Assign(ComboSlot.Solo, MoveIds.SteelTempestRemix);
            UiServices.Loadout.Assign(ComboSlot.Closer, MoveIds.ApocalypseRemix);
            var screen = Object.FindFirstObjectByType<LoadoutScreen>();
            screen.Show(false);
            yield return new WaitForSecondsRealtime(0.5f);
            string Text() => string.Join("|", screen.GetComponentsInChildren<PixelText>().Select(t => t.Text));
            Assert.That(Text(), Does.Contain("3% critical chance").And.Contain("Take 10% less from bosses").And.Contain("Fire and traps: 20% less"));
            yield return JourneyTests.Capture("45_bonuses");
            foreach (UiControl row in screen.GetComponentsInChildren<UiControl>())
                if (row.GetComponentsInChildren<PixelText>().Any(t => t.Text == "Horn Rush Remix")) UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(row.gameObject);
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.That(Text(), Does.Contain("If you equip this move").And.Contain("2% critical chance").And.Contain("Take 15% less from bosses"));
            yield return JourneyTests.Capture("45_bonuses_preview");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator ComboPopUpsCanBeTurnedOff()
        {
            bool before = GameplaySettings.ComboCallouts;
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.RetryBoss(BossIds.MetalGoat);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            player = Object.FindFirstObjectByType<PlayerController>();
            var callout = Object.FindFirstObjectByType<MoveCallout>();
            try
            {
                GameplaySettings.ComboCallouts = false;
                GameEvents.PlayerAttackStarted(player.gameObject, MoveIds.QuickDraw, ComboSlot.Opener);
                Assert.That(callout.Showing, Is.Null);
                GameplaySettings.ComboCallouts = true;
                GameEvents.PlayerAttackStarted(player.gameObject, MoveIds.QuickDraw, ComboSlot.Opener);
                yield return null;
                Assert.That(callout.Showing, Is.EqualTo("Quick Draw"));
            }
            finally { GameplaySettings.ComboCallouts = before; }
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator ShrineShowsComboNamesAndTheClosetChangesClothes()
        {
            bool before = GameplaySettings.ComboCallouts;
            GameplaySettings.ComboCallouts = true;
            try
            {
                SceneManager.LoadScene("Hub");
                yield return new WaitForSeconds(0.5f);
                player = Object.FindFirstObjectByType<PlayerController>();
                player.Input = input = new ScriptedPlayerInput();
                Camera.main.aspect = 16f / 9f;
                ShrineSpot spot = Object.FindObjectsByType<ShrineSpot>(FindObjectsSortMode.None).Single(s => s.kind == ShrineSpotKind.Closet);
                player.GetComponent<Rigidbody2D>().position = spot.transform.position;
                player.transform.position = spot.transform.position;
                yield return new WaitForSeconds(2.5f);
                input.PressAttack();
                yield return new WaitForSeconds(0.12f);
                var names = Object.FindFirstObjectByType<MoveCallout>();
                Assert.That(names.Showing, Is.EqualTo("Quick Draw"), "The very first attack in the Shrine names the move");
                yield return JourneyTests.Capture("42_shrine_callout"); // sizes the new canvas for the picture
                input.PressAttack();
                for (float t = 0f; t < 1f && names.Showing != "Rake"; t += Time.deltaTime) yield return null;
                Assert.That(names.Showing, Is.EqualTo("Rake"));
                yield return JourneyTests.Capture("42_shrine_callout");
                yield return new WaitForSeconds(1.2f);

                SpriteAnimSet classic = player.animator.set;
                spot.Use();
                var closet = Object.FindFirstObjectByType<ClosetScreen>();
                Assert.That(closet.IsOpen);
                yield return new WaitForSecondsRealtime(0.6f);
                yield return JourneyTests.Capture("43_closet");
                UiServices.Wardrobe.Wear(OutfitIds.SaturdayNight);
                closet.Close();
                yield return new WaitForSecondsRealtime(0.6f);
                Assert.That(player.animator.set, Is.Not.EqualTo(classic));
                Assert.That(player.animator.set.clips.Select(c => c.name), Is.EquivalentTo(classic.clips.Select(c => c.name)), "Both outfits have every clip");
                yield return JourneyTests.Capture("44_saturday");
                SceneManager.LoadScene("Hub");
                yield return new WaitForSeconds(0.5f);
                player = Object.FindFirstObjectByType<PlayerController>();
                Assert.That(player.animator.set, Is.Not.EqualTo(classic), "The outfit is remembered");
            }
            finally { GameplaySettings.ComboCallouts = before; }
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator BossSelectOffersOnlyBeatenBosses()
        {
            GameProgress.RecordVictory(BossIds.MetalGoat);
            GameProgress.RecordDuel(BossIds.MetalGoat, new DuelStats { seconds = 97f, hitsTaken = 6, flasksUsed = 1, act = 3 }, false, 300f);
            GameProgress.RecordDuel(BossIds.MetalGoat, new DuelStats { seconds = 341f, hitsTaken = 9, flasksUsed = 2, act = 5 }, true, 300f);
            GameProgress.RecordDuel(BossIds.MetalGoat, new DuelStats { seconds = 263f, hitsTaken = 2, flasksUsed = 0, act = 5 }, true, 300f);
            SceneManager.LoadScene("MainMenu");
            yield return new WaitForSeconds(2.2f);
            yield return JourneyTests.Capture("39_title");
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            ShrineSpot spot = Object.FindObjectsByType<ShrineSpot>(FindObjectsSortMode.None).Single(s => s.kind == ShrineSpotKind.Rematch);
            Object.FindFirstObjectByType<PlayerController>().transform.position = spot.transform.position;
            yield return new WaitForSeconds(0.6f);
            yield return JourneyTests.Capture("35_jukebox");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("Funky Shrine"));
            foreach (var (type, shot) in new[] { (typeof(RecordsScreen), "40_records"), (typeof(OptionsMenu), "41_options") })
            {
                var host = new GameObject("Menu");
                var menu = (UiScreen)host.AddComponent(type);
                menu.Open();
                yield return new WaitForSecondsRealtime(0.5f);
                yield return JourneyTests.Capture(shot);
                menu.Close();
                Object.Destroy(host);
                yield return null;
            }
            spot.Use();
            var rematch = Object.FindFirstObjectByType<RematchScreen>();
            Assert.That(rematch.IsOpen);
            Assert.That(rematch.Records.Select(r => r.Id), Is.EqualTo(new[] { BossIds.MetalGoat }));
            yield return new WaitForSecondsRealtime(0.8f);
            yield return JourneyTests.Capture("36_rematches");
            UiServices.Navigation.StartBoss(BossIds.MetalGoat);
            yield return Until(() => SceneManager.GetActiveScene().name == "Metal", 8f, "the rematch");
            Assert.That(GameProgress.RecordVictory(BossIds.MetalGoat), Is.False, "a rematch is not a first clear");
        }
    }
}
