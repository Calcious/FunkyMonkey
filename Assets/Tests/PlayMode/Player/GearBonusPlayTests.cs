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
    /// <summary>What every katana, every outfit and Funky Explosion really do in a fight, measured.</summary>
    public class GearBonusPlayTests
    {
        private sealed class Foe : MonoBehaviour, IDamageable, IFoe
        {
            public readonly List<DamageInfo> Hits = new List<DamageInfo>();
            public Team Team => Team.Boss;
            public bool IsAlive => true;
            public bool IsCommitted => false;
            public float StaggerShare => 0f;
            public bool CanBeRemixed => true;
            /// <summary>What the Volume of the combo added to each blow, 0.05 is 5%.</summary>
            public readonly List<float> Volumes = new List<float>();
            public HitOutcome ReceiveHit(in DamageInfo hit) { Hits.Add(hit); Volumes.Add(hit.Source.GetComponent<PlayerController>().Flow.VolumeDamage); return HitOutcome.Hit; }
        }

        private const float Solo = 1f + BuildConfigs.SoloActDamage;   // his own five moves already give this
        private readonly List<Object> spawned = new List<Object>();
        private PlayerController player;
        private ScriptedPlayerInput input;
        private Foe foe;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return EmptyStage.Clear();
            SharedState.DropTestHandlers();
            Block("Floor", 8, new Vector2(0f, -0.5f), new Vector2(80f, 1f));
            var go = new GameObject("Player") { tag = "Player" };
            spawned.Add(go);
            go.transform.position = new Vector3(0f, 0.02f);
            player = PlayerFactory.Configure(go, null, null);
            player.CriticalRoll = player.EchoRoll = () => 1f;
            player.RemixCinematics = false;
            player.Input = input = new ScriptedPlayerInput();
            foe = Block("Boss", 10, new Vector2(1.5f, 1f), new Vector2(1f, 2f)).AddComponent<Foe>();
            yield return Until(() => player.State == PlayerState.Grounded, 1f, "he stands");
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            foreach (Object o in spawned) if (o != null) Object.DestroyImmediate(o);
            spawned.Clear();
            SharedState.DropTestHandlers();
        }

        private GameObject Block(string name, int layer, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name) { layer = layer };
            go.transform.position = position;
            go.AddComponent<BoxCollider2D>().size = size;
            spawned.Add(go);
            return go;
        }

        private static IEnumerator Until(Func<bool> done, float limit, string what)
        {
            float end = Time.realtimeSinceStartup + limit;
            while (!done()) { if (Time.realtimeSinceStartup > end) Assert.Fail("Timed out: " + what); yield return null; }
        }

        private float Plain => player.library.Find(MoveIds.QuickDraw).hits[0].damage;

        /// <summary>One Opener that lands. Hits[0] is its first blow.</summary>
        private IEnumerator Strike()
        {
            yield return Until(() => player.State == PlayerState.Grounded && player.NextSlot == ComboSlot.Opener, 4f, "a fresh combo");
            player.GetComponent<Rigidbody2D>().position = new Vector2(0f, player.transform.position.y);
            player.Face(1f);
            foe.Hits.Clear();
            foe.Volumes.Clear();
            input.PressAttack();
            yield return Until(() => foe.Hits.Count > 0, 1.5f, "it lands");
        }

        /// <summary>One whole combo by holding the button, once without gear and once with this katana.</summary>
        /// <param name="shares">For each of the five moves: how much stronger its first blow became, without what the Volume of the combo does.</param>
        private IEnumerator Compare(string katana, float rest, Dictionary<string, float> shares)
        {
            player.HoldToAttack = true;
            foreach (string worn in new[] { null, katana })
            {
                player.EquipGear(worn, null);
                yield return Until(() => player.State == PlayerState.Grounded && player.NextSlot == ComboSlot.Opener, 4f, "a fresh combo");
                yield return new WaitForSeconds(rest);
                player.GetComponent<Rigidbody2D>().position = new Vector2(0f, player.transform.position.y);
                player.Face(1f);
                foe.Hits.Clear();
                foe.Volumes.Clear();
                input.AttackHeld = true;
                yield return Until(() => foe.Hits.Exists(h => h.AttackId == MoveIds.Execution), 9f, "the Closer lands");
                input.AttackHeld = false;
                foreach (string id in new[] { MoveIds.QuickDraw, MoveIds.Rake, MoveIds.BananaBoogie, MoveIds.FunkyCyclone, MoveIds.Execution })
                {
                    int i = foe.Hits.FindIndex(h => h.AttackId == id);
                    Assert.GreaterOrEqual(i, 0, id + " lands");
                    if (worn == null) shares[id] = foe.Hits[i].Amount / (Solo + foe.Volumes[i]);   // one share of this blow
                    else shares[id] = foe.Hits[i].Amount / shares[id] - Solo - foe.Volumes[i];
                }
            }
        }

        private HitOutcome Blow(float amount, float stagger = 0f, bool stage = false) => player.Vitals.ReceiveHit(new DamageInfo
        {
            AttackId = "blow", Team = Team.Boss, Amount = amount, Stagger = stagger, FromStage = stage, Direction = Vector2.left, Point = player.transform.position
        });

        // ---------- Katanas ----------

        [UnityTest]
        public IEnumerator SoulCutterMakesCriticalsLikelier()
        {
            player.CriticalRoll = () => 0.10f;
            yield return Strike();
            Assert.IsFalse(foe.Hits[0].Critical, "6% from his moves are not enough");
            player.EquipGear(KatanaIds.Funky, null);
            Assert.AreEqual(14, player.CriticalChance);
            yield return Strike();
            Assert.IsTrue(foe.Hits[0].Critical);
            Assert.AreEqual(2f * Plain * Solo, foe.Hits[0].Amount, 0.01f);
            player.ApplyRelics(Relics.Total(new[] { RelicIds.Poison }));
            yield return Strike();
            Assert.IsFalse(foe.Hits[0].Critical, "the relic switches them off all the same");
        }

        [UnityTest]
        public IEnumerator HellforgedAndGoldenEraStaggerMore()
        {
            float plain = player.library.Find(MoveIds.QuickDraw).hits[0].stagger;
            player.EquipGear(KatanaIds.Goat, null);
            yield return Strike();
            Assert.AreEqual(plain * 1.3f, foe.Hits[0].Stagger, 0.01f);
            Assert.AreEqual(Plain * Solo, foe.Hits[0].Amount, 0.01f, "not harder");
            player.EquipGear(KatanaIds.Goat, OutfitIds.GoldenEra);
            yield return Strike();
            Assert.AreEqual(plain * 1.45f, foe.Hits[0].Stagger, 0.01f);
        }

        [UnityTest]
        public IEnumerator LaserEdgeIsFasterOnEveryStepByTheSame()
        {
            player.HoldToAttack = true;
            foe.transform.position = new Vector3(30f, 1f);   // nothing lands, so nothing builds up
            foreach (string katana in new[] { null, KatanaIds.Hawk })
            {
                player.EquipGear(katana, null);
                yield return Until(() => player.State == PlayerState.Grounded && player.NextSlot == ComboSlot.Opener, 4f, "a fresh combo");
                var speeds = new List<float>();
                void Begun(GameObject who, string id, ComboSlot slot) => speeds.Add(-1f);
                GameEvents.PlayerAttackStarted += Begun;
                input.AttackHeld = true;
                float end = Time.time + 9f;
                while (speeds.Count < 5 || speeds[4] < 0f)
                {
                    if (speeds.Count > 0 && speeds[speeds.Count - 1] < 0f) speeds[speeds.Count - 1] = player.AttackSpeed;
                    Assert.Less(Time.time, end, "five steps");
                    yield return null;
                }
                input.AttackHeld = false;
                GameEvents.PlayerAttackStarted -= Begun;
                for (int i = 0; i < 5; i++) Assert.AreEqual(katana == null ? 1f : 1.1f, speeds[i], 1e-3f, (ComboSlot)i + " " + katana);
            }
        }

        [UnityTest]
        public IEnumerator RustedHymnEchoes()
        {
            int echoes = 0;
            GameEvents.EchoBegan += who => echoes++;
            player.EchoRoll = () => 0.09f;
            yield return Strike();
            Assert.AreEqual(0, echoes);
            player.EquipGear(KatanaIds.Crow, null);
            Assert.AreEqual(10, player.EchoChance);
            yield return Strike();
            Assert.AreEqual(1, echoes);
            yield return Until(() => foe.Hits.Exists(h => h.Echo), 3f, "the echo lands");
        }

        [UnityTest]
        public IEnumerator ThousandEyesPaysForNotBeingHit()
        {
            player.EquipGear(KatanaIds.Dub, null);
            Assert.AreEqual(0, player.ShowtimeBonus);
            yield return new WaitForSeconds(2.1f);
            Assert.AreEqual(6, player.ShowtimeBonus);
            yield return new WaitForSeconds(4f);
            Assert.AreEqual(15, player.ShowtimeBonus, "five seconds are the most");
            yield return Strike();
            Assert.AreEqual(Plain * (Solo + 0.15f), foe.Hits[0].Amount, 0.01f);
            Blow(1f);
            Assert.AreEqual(0, player.ShowtimeBonus);
        }

        [UnityTest]
        public IEnumerator GoldenVerseAndSaturdayNightFillTheMeterFaster()
        {
            player.EquipRemixAttack(RemixAttacks.FunkyExplosion);
            foreach (var (katana, outfit, times) in new[] { (null, null, 1f), (KatanaIds.Rap, null, 1.25f), (null, OutfitIds.SaturdayNight, 1.1f), (KatanaIds.Rap, OutfitIds.SaturdayNight, 1.35f) })
            {
                player.Vitals.RefillForEncounter();   // an empty meter
                player.EquipGear(katana, outfit);
                yield return Strike();
                Assert.AreEqual(foe.Hits[0].Amount / RemixAttacks.DamagePerPoint / RemixAttacks.MeterMax * times, player.RemixMeter, 1e-4f, katana + " " + outfit);
                Assert.AreEqual(Plain * Solo, foe.Hits[0].Amount, 0.01f);
            }
        }

        [UnityTest]
        public IEnumerator SafetyPinGrowsAsHisHealthFalls()
        {
            player.EquipGear(KatanaIds.Punk, null);
            Assert.AreEqual(0f, player.UnderdogBonus, 0.01f);
            player.Vitals.Spend(37.5f);
            Assert.AreEqual(15f, player.UnderdogBonus, 0.01f);
            player.Vitals.Spend(40f);
            Assert.AreEqual(30f, player.UnderdogBonus, 0.01f);
            yield return Strike();
            Assert.AreEqual(Plain * (Solo + 0.3f), foe.Hits[0].Amount, 0.01f);
        }

        [UnityTest]
        public IEnumerator LastQuillIsForTheCloserOnly()
        {
            var more = new Dictionary<string, float>();
            yield return Compare(KatanaIds.Owl, 0f, more);
            foreach (var (id, share) in more) Assert.AreEqual(id == MoveIds.Execution ? 0.4f : 0f, share, 0.005f, id);
        }

        [UnityTest]
        public IEnumerator PrismDivaPutsHimInTheLightAfterAMoveTech()
        {
            player.EquipGear(KatanaIds.Pop, null);
            Assert.AreEqual(0, player.SpotlightBonus);
            input.PressMoveTech();
            yield return Until(() => player.SpotlightBonus == 20, 2f, "the light");
            yield return Strike();
            Assert.AreEqual(Plain * (Solo + 0.2f), foe.Hits[0].Amount, 0.01f);
            yield return new WaitForSeconds(BuildBonuses.SpotlightSeconds);
            Assert.AreEqual(0, player.SpotlightBonus);
        }

        [UnityTest]
        public IEnumerator PlatinumEditionRewardsAMomentOfCalm()
        {
            player.EquipGear(KatanaIds.Mantis, null);
            yield return new WaitForSeconds(1.1f);
            yield return Strike();
            Assert.AreEqual(Plain * (Solo + 0.25f), foe.Hits[0].Amount, 0.01f);
            var more = new Dictionary<string, float>();
            yield return Compare(KatanaIds.Mantis, 1.1f, more);
            foreach (var (id, share) in more) Assert.AreEqual(0.25f, share, 0.005f, id + ", for the whole combo");
        }

        // ---------- Outfits ----------

        [UnityTest]
        public IEnumerator ClassicFlasksHealMore()
        {
            PlayerVitals vitals = player.Vitals;
            player.EquipGear(null, OutfitIds.Classic);
            vitals.Spend(90f);
            Assert.IsTrue(vitals.FinishDrink());
            Assert.AreEqual(10f + 75f * 1.1f, vitals.Health, 0.01f);
            player.ApplyRelics(Relics.Total(new[] { RelicIds.ExtraRefill }));
            Assert.AreEqual(0.55f, vitals.FlaskHeal, 1e-4f, "10% more of what the relic leaves");
            yield break;
        }

        [UnityTest]
        public IEnumerator TourShirtAndRiotGearSoftenBlows()
        {
            foreach (var (outfit, boss, stage) in new[] { (null, 20f, 20f), (OutfitIds.TourShirt, 18f, 20f), (OutfitIds.RiotGear, 20f, 16f) })
            {
                player.EquipGear(null, outfit);
                foreach (bool fromStage in new[] { false, true })
                {
                    player.Vitals.RefillForEncounter();
                    Blow(20f, 0f, fromStage);
                    Assert.AreEqual(100f - (fromStage ? stage : boss), player.Vitals.Health, 0.01f, outfit);
                }
            }
            yield break;
        }

        [UnityTest]
        public IEnumerator FlannelDrifterIsHarderToStagger()
        {
            player.EquipGear(null, OutfitIds.FlannelDrifter);
            Blow(1f, 100f);
            Assert.AreEqual(0.7f, player.Vitals.BalanceLost, 0.01f);
            player.Vitals.RefillForEncounter();
            player.ApplyRelics(Relics.Total(new[] { RelicIds.SteadyFeet }));
            Blow(1f, 100f);
            Assert.AreEqual(0.45f, player.Vitals.BalanceLost, 0.01f);
            yield break;
        }

        [UnityTest]
        public IEnumerator NeonRiderRunsFaster()
        {
            foe.transform.position = new Vector3(39f, 1f);
            var speeds = new List<float>();
            foreach (string outfit in new[] { null, OutfitIds.NeonRider })
            {
                player.EquipGear(null, outfit);
                input.Move = Vector2.right;
                yield return new WaitForSeconds(0.8f);
                speeds.Add(player.GetComponent<Rigidbody2D>().linearVelocity.x);
                input.Move = Vector2.zero;
                yield return new WaitForSeconds(0.5f);
            }
            Assert.AreEqual(player.tuning.runSpeed, speeds[0], 0.05f);
            Assert.AreEqual(player.tuning.runSpeed * 1.08f, speeds[1], 0.05f);
        }

        [UnityTest]
        public IEnumerator MainStageStrikesHarderInTheAirOnly()
        {
            player.EquipGear(null, OutfitIds.MainStage);
            yield return Strike();
            Assert.AreEqual(Plain * Solo, foe.Hits[0].Amount, 0.01f, "on the ground");
            yield return Until(() => player.State == PlayerState.Grounded && player.NextSlot == ComboSlot.Opener, 4f, "a fresh combo");
            player.GetComponent<Rigidbody2D>().position = new Vector2(0f, player.transform.position.y);
            foe.transform.position = new Vector3(1.2f, 2f);   // the cut meets him however early in the jump it comes
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();
            foe.Hits.Clear();
            input.PressJump();
            yield return Until(() => player.State == PlayerState.Airborne, 0.5f, "he jumps");
            input.PressAttack();
            yield return Until(() => foe.Hits.Count > 0, 1f, "in the air");
            Assert.IsTrue(foe.Hits[0].Airborne);
            Assert.AreEqual(Plain * (Solo + 0.1f), foe.Hits[0].Amount, 0.01f);
        }

        /// <summary>With a real boss: an oversized blow only counts for what he had left.</summary>
        [UnityTest]
        public IEnumerator NocturneHealsAShareOfWhatTheBossReallyLoses()
        {
            var definition = ScriptableObject.CreateInstance<BossDefinition>();
            MetalGoatContent.Fill(definition);
            spawned.Add(definition);
            var arena = new GameObject("Arena");
            spawned.Add(arena);
            var go = new GameObject("Goat");
            spawned.Add(go);
            go.transform.position = new Vector3(30f, 0f);
            BossController boss = BossFactory.Configure(go, definition, null);
            boss.arena = arena.AddComponent<BossArena>();
            boss.Initialize();
            boss.SetTarget(player.gameObject);
            boss.StartFight();
            boss.enabled = false;   // he only has to take it
            player.EquipGear(null, OutfitIds.Nocturne);
            player.Vitals.Spend(60f);
            float before = boss.Health;
            boss.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Player, Amount = 100000f });
            float lost = before - boss.Health;
            Assert.That(lost, Is.InRange(1f, definition.maxHealth));
            yield return new WaitForSeconds(0.7f);
            Assert.AreEqual(Mathf.Min(100f, 40f + lost * 0.02f), player.Vitals.Health, 0.05f);
            Debug.Log($"NOCTURNE lost {lost}, healed {player.Vitals.Health - 40f}");
        }

        [UnityTest]
        public IEnumerator HeadlinersMoveTechComesBackSooner()
        {
            player.EquipMoveTech(MoveTechIds.ShadowGlide);   // a long recharge measures best
            foe.transform.position = new Vector3(39f, 1f);
            var took = new List<float>();
            foreach (string outfit in new[] { null, OutfitIds.Headliner })
            {
                player.EquipGear(null, outfit);
                input.PressMoveTech();
                yield return Until(() => player.State == PlayerState.MoveTech, 1f, "he glides");
                yield return Until(() => player.State != PlayerState.MoveTech, 3f, "it is over");
                float from = Time.fixedTime, ready = player.MoveTech.Ready;
                Assert.Less(ready, 0.2f);
                yield return Until(() => player.MoveTech.Ready >= 1f, 12f, "ready again");
                took.Add(Time.fixedTime - from);
            }
            Assert.AreEqual(1.15f, took[0] / took[1], 0.05f, took[0] + " s and " + took[1] + " s");
        }

        [UnityTest]
        public IEnumerator HitmakerIsStrongerWithEverything()
        {
            player.EquipGear(null, OutfitIds.Hitmaker);
            yield return Strike();
            Assert.AreEqual(Plain * (Solo + 0.05f), foe.Hits[0].Amount, 0.01f);
            yield return Until(() => player.State == PlayerState.Grounded, 2f, "he stands");
            foe.Hits.Clear();
            input.PressOffHand();
            yield return Until(() => foe.Hits.Exists(h => h.Thrown), 1f, "the kunai lands");
            Assert.AreEqual(OffHands.Find(OffHands.Kunai).Damage * (Solo + 0.05f), foe.Hits.Find(h => h.Thrown).Amount, 0.01f);
            player.EquipRemixAttack(RemixAttacks.FunkyExplosion);
            player.FillRemixMeter();
            input.PressRemix();
            yield return Until(() => foe.Hits.Exists(h => h.Remix), 3f, "the Remix Attack lands");
            Assert.AreEqual(RemixAttacks.Damage * 1.05f, foe.Hits.Find(h => h.Remix).Amount, 0.01f);
        }

        // ---------- Funky Explosion ----------

        [UnityTest]
        public IEnumerator FunkyExplosionMakesCriticalsLikelierForSixSeconds()
        {
            player.CriticalRoll = () => 0.25f;   // 6% from his moves, 26% afterwards
            player.EquipRemixAttack(RemixAttacks.FunkyExplosion);
            player.FillRemixMeter();
            input.PressRemix();
            yield return Until(() => foe.Hits.Exists(h => h.Remix), 3f, "it lands");
            float landed = Time.time;
            Assert.AreEqual(RemixAttacks.Damage, foe.Hits.Find(h => h.Remix).Amount, 0.01f);
            Assert.AreEqual(RemixAttacks.Stagger, foe.Hits.Find(h => h.Remix).Stagger, 0.01f);
            Assert.AreEqual(20, player.ExplosionBonus);
            yield return Strike();
            Assert.IsTrue(foe.Hits[0].Critical);
            yield return Until(() => player.ExplosionBonus == 0, 7f, "it ends");
            Assert.AreEqual(6f, Time.time - landed, 0.15f);
            yield return Strike();
            Assert.IsFalse(foe.Hits[0].Critical);
        }

        [UnityTest]
        public IEnumerator ARelicWithoutCriticalsBeatsFunkyExplosion()
        {
            player.ApplyRelics(Relics.Total(new[] { RelicIds.Poison }));
            player.CriticalRoll = () => 0f;
            player.EquipRemixAttack(RemixAttacks.FunkyExplosion);
            player.FillRemixMeter();
            input.PressRemix();
            yield return Until(() => foe.Hits.Exists(h => h.Remix), 3f, "it lands");
            Assert.AreEqual(0, player.ExplosionBonus);
            yield return Strike();
            Assert.IsFalse(foe.Hits[0].Critical);
        }
    }

    /// <summary>A fresh save in the real Shrine: everything new is there without beating anybody.</summary>
    public class FreshSaveGearTests
    {
        [UnityTest, Timeout(90000)]
        public IEnumerator ANewGameHasFunkyExplosionAndItPlaysWithAndWithoutPictures()
        {
            string save = Path.Combine(Application.temporaryCachePath, "fresh_gear.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            var complaints = new List<string>();
            void Listen(string text, string trace, LogType type) { if (type != LogType.Log) complaints.Add(text); }
            Application.logMessageReceived += Listen;
            try
            {
                SceneManager.LoadScene("Hub");
                yield return null;
                yield return new WaitForSeconds(0.6f);
                var player = Object.FindFirstObjectByType<PlayerController>();
                var dummy = Object.FindFirstObjectByType<PracticeDummy>();
                var input = new ScriptedPlayerInput();
                player.Input = input;
                Assert.AreEqual(KatanaIds.Funky, player.KatanaId);
                Assert.AreEqual(14, player.CriticalChance, "six from his moves, eight from Soul Cutter");
                Assert.AreEqual(0.825f, player.Vitals.FlaskHeal, 1e-4f, "Classic");
                Assert.AreEqual(RemixAttacks.FunkyExplosion, player.RemixAttackId);
                foreach (bool pictures in new[] { true, false })
                {
                    player.RemixCinematics = pictures;
                    float x = dummy.transform.position.x - 1.7f;
                    player.transform.position = new Vector3(x, 0.05f);
                    player.GetComponent<Rigidbody2D>().position = new Vector2(x, 0.05f);
                    yield return new WaitForSeconds(0.5f);
                    Assert.IsTrue(player.Practicing);
                    Assert.AreEqual(1f, player.RemixMeter);
                    Assert.IsTrue(Object.FindFirstObjectByType<BattleHud>().ShowsRemixMeter);
                    input.PressRemix();
                    yield return null;
                    float end = Time.realtimeSinceStartup + 3f;
                    while (!player.IsPerforming && Time.realtimeSinceStartup < end) yield return null;
                    Assert.IsTrue(player.IsPerforming, "it starts");
                    yield return new WaitForSecondsRealtime(pictures ? 1.4f : 0.3f);
                    yield return JourneyTests.Capture("funky_explosion_" + (pictures ? "card" : "short"));
                    if (pictures)
                    {
                        yield return new WaitForSecondsRealtime(2.6f);
                        yield return JourneyTests.Capture("funky_explosion_show");
                    }
                    end = Time.realtimeSinceStartup + 10f;
                    while (player.IsPerforming && Time.realtimeSinceStartup < end) yield return null;
                    Assert.IsFalse(player.IsPerforming, "it ends");
                    end = Time.realtimeSinceStartup + 1f;   // the last blow may still hold the picture for a moment
                    while (Time.timeScale != 1f && Time.realtimeSinceStartup < end) yield return null;
                    Assert.AreEqual(1f, Time.timeScale);
                    Assert.AreEqual(20, player.ExplosionBonus);
                }
                GameProgress.RecordVictory(BossIds.SynthHawk);
                Assert.IsTrue(GameServices.WearKatana(KatanaIds.Hawk));
                Assert.AreEqual(KatanaIds.Hawk, player.KatanaId, "the fighter hears of it at once");
                Assert.AreEqual(6, player.CriticalChance);
            }
            finally
            {
                Application.logMessageReceived -= Listen;
                Time.timeScale = 1f;
                GameProgress.UseStore(null);
                if (File.Exists(save)) File.Delete(save);
            }
            Assert.IsEmpty(complaints, string.Join("\n", complaints));
        }
    }
}
