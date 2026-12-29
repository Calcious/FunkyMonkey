using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class EncounterDirectorTests
    {
        private BossTestRig rig;
        private BossGate gate;
        private EncounterDirector director;
        private FakeRewards sink;
        private List<EncounterState> states;

        [SetUp]
        public void SetUp()
        {
            rig = new BossTestRig();
            states = new List<EncounterState>();
            GameEvents.EncounterStateChanged += (id, s) => states.Add(s);
            gate = rig.Make("Test Gate").AddComponent<BossGate>();
            gate.transform.position = new Vector3(-14f, 0f);
            director = rig.Make("Test Director").AddComponent<EncounterDirector>();
            director.boss = rig.Boss;
            director.gate = gate;
            sink = new FakeRewards();
            director.Configure(sink, sink);
            rig.Player.transform.position = new Vector3(-16f, 0f);
            director.Begin();
        }

        [TearDown] public void TearDown() => rig.Dispose();

        private void Run(float seconds)
        {
            for (float t = 0f; t < seconds; t += BossTestRig.Step)
            {
                rig.Run(BossTestRig.Step * 0.5f);
                gate.Tick(BossTestRig.Step);
                director.Tick(BossTestRig.Step);
                director.ResolveOutcome();
            }
        }

        private void ReachFight()
        {
            director.NotifyGateReached();
            Run(2f);
            rig.Player.transform.position = new Vector3(-9f, 0f);
            Run(0.1f);
            Assert.AreEqual(EncounterState.Intro, director.State);
            director.SkipDialogue();
            Run(director.minIntroSeconds + 0.1f);
            Assert.AreEqual(EncounterState.Fighting, director.State);
        }

        /// <summary>This rig has no hallway, so the chase is skipped.</summary>
        private void BeatToFinale()
        {
            rig.Hit(5000f);
            Run(26f);
            Assert.AreEqual(4, rig.Boss.Act);
            rig.Hit(5000f);
            Run(3f);
            Assert.AreEqual(5, rig.Boss.Act);
        }

        /// <summary>Lets time pass with a player who clicks once a second.</summary>
        private void ClickThrough(float seconds)
        {
            for (float t = 0f; t < seconds; t += 1f) { Run(1f); director.AdvanceDialogue(); }
        }

        [Test]
        public void VictoryPath_RewardsOnceAndLeavesOnce()
        {
            ReachFight();
            BeatToFinale();
            rig.Hit(5000f);
            ClickThrough(40f);
            CollectionAssert.AreEqual(new[] { BossIds.MetalGoat }, sink.Victories);
            Assert.AreEqual(1, sink.Exits);
            CollectionAssert.AreEqual(new[]
            {
                EncounterState.OuterArea, EncounterState.GateOpening, EncounterState.Intro, EncounterState.Fighting,
                EncounterState.PhaseTransition, EncounterState.Fighting, EncounterState.PhaseTransition, EncounterState.Fighting,
                EncounterState.PhaseTransition, EncounterState.Fighting,
                EncounterState.Victory, EncounterState.Leaving
            }, states);
        }

        [Test]
        public void DefeatPath_NoRewardHazardsClearedAndLeavesOnce()
        {
            ReachFight();
            rig.Hit(5000f);
            for (int i = 0; i < 400 && rig.Boss.hazards.ActiveCount == 0; i++) Run(BossTestRig.Step * 0.5f);
            Assert.Greater(rig.Boss.hazards.ActiveCount, 0);
            rig.Player.alive = false;
            director.ResolveOutcome();
            Assert.AreEqual(EncounterState.Defeat, director.State);
            Assert.AreEqual(0, rig.Boss.hazards.ActiveCount);
            ClickThrough(20f);
            Assert.AreEqual(0, rig.Boss.hazards.ActiveCount);
            Assert.AreEqual(0, sink.Victories.Count);
            Assert.AreEqual(1, sink.Exits);
        }

        [Test]
        public void SimultaneousDeath_IsADefeat()
        {
            ReachFight();
            BeatToFinale();
            Assert.AreEqual(HitOutcome.Killed, rig.Hit(5000f));
            rig.Player.alive = false;
            Run(20f);
            Assert.Contains(EncounterState.Defeat, states);
            Assert.IsFalse(states.Contains(EncounterState.Victory));
            Assert.AreEqual(0, sink.Victories.Count);
        }

        [Test]
        public void GateTrigger_CountsOnce()
        {
            director.NotifyGateReached();
            director.NotifyGateReached();
            Run(2f);
            director.NotifyGateReached();
            Assert.AreEqual(1, states.Count(s => s == EncounterState.GateOpening));
        }

        [Test]
        public void ControlIsLockedDuringGateIntroAndEnding()
        {
            director.NotifyGateReached();
            Assert.IsFalse(rig.Player.controlled);
            Run(2f);
            Assert.IsTrue(rig.Player.controlled, "walks through the gate");
            Assert.AreEqual(EncounterState.GateOpening, director.State);
            rig.Player.transform.position = new Vector3(-9f, 0f);
            Run(0.1f);
            Assert.IsFalse(rig.Player.controlled);
            Assert.IsFalse(rig.Boss.IsFighting, "boss waits for the intro");
            Assert.IsFalse(gate.IsOpen);
            director.SkipDialogue();
            Run(1.5f);
            Assert.IsTrue(rig.Player.controlled);
            Assert.IsTrue(rig.Boss.IsFighting);
            rig.Player.alive = false;
            Run(0.1f);
            Assert.IsFalse(rig.Player.controlled);
        }

        [Test]
        public void Dialogue_WaitsForThePlayer()
        {
            int spoken = 0;
            GameEvents.DialogueLine += (who, text) => spoken++;
            director.NotifyGateReached();
            Run(2f);
            rig.Player.transform.position = new Vector3(-9f, 0f);
            Run(60f);
            Assert.AreEqual(1, spoken);
            Assert.IsTrue(director.IsDialoguePlaying);
            Assert.AreEqual(EncounterState.Intro, director.State);
        }

        [Test]
        public void Dialogue_AdvancesThenHides()
        {
            var spoken = new List<string>();
            GameEvents.DialogueLine += (who, text) => spoken.Add(text);
            director.NotifyGateReached();
            Run(2f);
            rig.Player.transform.position = new Vector3(-9f, 0f);
            Run(0.1f);
            int count = rig.Definition.introLines.Count;
            for (int i = 0; i < count; i++) director.AdvanceDialogue();
            Assert.AreEqual(count + 1, spoken.Count);
            Assert.AreEqual("", spoken[count]);
            Assert.IsFalse(director.IsDialoguePlaying);
        }

        [Test]
        public void QuittingMidFight_RecordsNothing()
        {
            ReachFight();
            Object.DestroyImmediate(director.gameObject);
            Assert.AreEqual(0, sink.Victories.Count);
            Assert.AreEqual(0, sink.Exits);
        }
    }
}
