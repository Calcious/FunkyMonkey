using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FunkyMonkey.Tests.BossPlay
{
    public class HitCounter : MonoBehaviour, IDamageable, IControllable
    {
        public readonly List<DamageInfo> Hits = new List<DamageInfo>();
        public Team Team => Team.Player;
        public bool IsAlive => true;
        public HitOutcome ReceiveHit(in DamageInfo hit) { Hits.Add(hit); return HitOutcome.Hit; }
        public void SetControlEnabled(bool enabled) { }
    }

    /// <summary>Checks the parts that need real physics: hit queries, triggers and FixedUpdate driving.</summary>
    public class BossPhysicsTests
    {
        private readonly List<Object> owned = new List<Object>();
        private MetalGoatBoss boss;
        private BossDefinition definition;
        private HitCounter player;

        [SetUp]
        public void SetUp()
        {
            SharedState.DropTestHandlers();
            // A scene test may have run before this one. Only a scene of the game: the test runner lives in a scene of its own.
            UnityEngine.SceneManagement.Scene left = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (left.path.StartsWith("Assets/Scenes")) foreach (GameObject root in left.GetRootGameObjects()) Object.DestroyImmediate(root);
            var go = Make("Test Player");
            go.tag = "Player";
            go.layer = BossHits.PlayerLayer;
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.7f, 1.5f);
            box.offset = new Vector2(0f, 0.75f);
            player = go.AddComponent<HitCounter>();

            var arena = Make("Test Arena").AddComponent<BossArena>();
            definition = ScriptableObject.CreateInstance<BossDefinition>();
            MetalGoatContent.Fill(definition);
            owned.Add(definition);
            boss = (MetalGoatBoss)BossFactory.Configure(Make("Test Goat"), definition, null);
            boss.arena = arena;
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            foreach (Object o in owned)
                if (o != null) Object.Destroy(o);
            owned.Clear();
            SharedState.DropTestHandlers();
        }

        private GameObject Make(string name)
        {
            var go = new GameObject(name);
            owned.Add(go);
            return go;
        }

        private void PlayerAt(float x)
        {
            player.transform.position = new Vector3(x, 0f);
            Physics2D.SyncTransforms();
        }

        private IEnumerator Until(System.Func<bool> done, float limit)
        {
            for (float t = 0f; t < limit && !done(); t += Time.fixedDeltaTime) yield return new WaitForFixedUpdate();
            Assert.IsTrue(done(), "timed out");
        }

        [UnityTest]
        public IEnumerator CleaveHitsOncePerSwing()
        {
            definition.attacks.RemoveAll(a => a.id != MetalGoatBoss.IronCleave);
            PlayerAt(-2f);
            boss.StartFight();
            yield return Until(() => boss.State == BossState.Recovering, 6f);
            Assert.AreEqual(1, player.Hits.Count);
            Assert.AreEqual(MetalGoatBoss.IronCleave, player.Hits[0].AttackId);
            Assert.Less(player.Hits[0].Direction.x, 0f, "pushed away from the goat");
        }

        [UnityTest]
        public IEnumerator HornRushStopsAtWallWithLongRecovery()
        {
            definition.attacks.RemoveAll(a => a.id != MetalGoatBoss.HornRush);
            PlayerAt(-6f);
            boss.StartFight();
            yield return Until(() => boss.State == BossState.Recovering, 8f);
            Assert.AreEqual(boss.MinX, boss.Position.x, 0.05f);
            Assert.AreEqual(1, player.Hits.Count);
            float recovering = 0f;
            while (boss.State == BossState.Recovering && recovering < 5f)
            {
                recovering += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }
            Assert.Greater(recovering, 1.7f);
        }

        [UnityTest]
        public IEnumerator ShockwaveReachesAGroundedPlayerButNotAJumper()
        {
            definition.attacks.RemoveAll(a => a.id != MetalGoatBoss.ForgeHammer);
            PlayerAt(-5f); // outside the hammer, inside its attack range
            boss.StartFight();
            yield return Until(() => player.Hits.Count > 0, 6f);
            Assert.AreEqual("forge_hammer_wave", player.Hits[0].AttackId);

            boss.StopFight();
            player.Hits.Clear();
            player.transform.position = new Vector3(-5f, 1.5f);
            Physics2D.SyncTransforms();
            boss.hazards.Spawn(new BossHazardSpec
            {
                Kind = BossHazardKind.Shockwave, Position = new Vector2(-2f, 0.4f), Velocity = Vector2.left * 8f,
                Size = boss.shockwaveSize, Life = 1f, Bounds = Rect.MinMaxRect(-20f, 0f, 20f, 20f),
                Hit = new DamageInfo { Team = Team.Boss, Amount = 1f }
            });
            yield return Until(() => boss.hazards.ActiveCount == 0, 3f);
            Assert.AreEqual(0, player.Hits.Count);
        }

        [UnityTest]
        public IEnumerator WalkingIntoTheZoneOpensTheGate()
        {
            var gate = Make("Test Gate").AddComponent<BossGate>();
            gate.transform.position = new Vector3(-14f, 0f);
            gate.openSeconds = 0.1f;
            var blocker = gate.gameObject.AddComponent<BoxCollider2D>();
            gate.blocker = blocker;
            var director = Make("Test Director").AddComponent<EncounterDirector>();
            director.boss = boss;
            director.gate = gate;
            GameObject zone = Make("Test Zone");
            zone.transform.position = new Vector3(-17f, 1f);
            var trigger = zone.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1f, 3f);
            zone.AddComponent<EncounterTrigger>().director = director;

            PlayerAt(-20f);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(EncounterState.OuterArea, director.State);
            player.GetComponent<Rigidbody2D>().position = new Vector2(-17f, 0f);
            yield return Until(() => director.State == EncounterState.GateOpening, 2f);
            yield return Until(() => gate.IsOpen, 2f);
            Assert.IsFalse(blocker.enabled);
            Assert.AreEqual(BossState.Dormant, boss.State);
        }
    }
}
