using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>The rules of the Move Techs that travel, step by step and without physics.</summary>
    public class MoveTechTests
    {
        private const float Dt = 0.02f;

        private sealed class Runner : IMoveTechUser
        {
            public Vector2 Position;
            public float Wall = 1000f;
            public bool IsGrounded { get; set; } = true;
            public Vector2 Velocity { get; set; }
            public Vector2 Aim { get; set; }
            public float? Foe;
            public bool FindFoe(out Vector2 way) { way = new Vector2((Foe ?? 0f) - Position.x, 0f); return Foe.HasValue; }
            public float ClearDistance(Vector2 direction, float maxDistance) =>
                direction.x > 0f ? Mathf.Clamp(Wall - Position.x, 0f, maxDistance) : direction.y < 0f ? Mathf.Clamp(Position.y, 0f, maxDistance) : maxDistance;
        }

        private Runner funky;
        [SetUp] public void SetUp() => funky = new Runner();

        /// <summary>One physics step, as the controller does it.</summary>
        private void Step(IMoveTech tech)
        {
            tech.Tick(funky, Dt);
            if (tech.IsActive) funky.Position += funky.Velocity * Dt;
        }

        private float Run(IMoveTech tech, float limit = 3f)
        {
            float t = 0f;
            for (; tech.IsActive && t < limit; t += Dt) Step(tech);
            Assert.IsFalse(tech.IsActive, "it ends");
            return t;
        }

        [TestCase(3f, 4.8f)]
        [TestCase(-6f, -7.8f)]
        [TestCase(12f, 4f)]    // too far away: just a few steps
        public void SpotlightStepEndsBehindTheBoss(float foe, float end)
        {
            var tech = new SpotlightStepTech();
            funky.Foe = foe;
            tech.Begin(funky, 1f);
            float top = 0f, seconds = 0f;
            while (tech.IsActive && seconds < 2f) { Step(tech); seconds += Dt; top = Mathf.Max(top, funky.Position.y); }
            Assert.AreEqual(end, funky.Position.x, 0.05f);
            Assert.AreEqual(0f, funky.Position.y, 0.05f);
            Assert.AreEqual(0.7f, top, 0.1f, "along a curve");
            Assert.AreEqual(foe < 8f, tech.ClaimArrival());
            Assert.IsFalse(tech.CanUse(funky), "then it rests");
            for (float t = 0f; t < 1.95f; t += Dt) tech.TickCooldown(funky, Dt);
            Assert.IsTrue(tech.CanUse(funky));
        }

        [Test]
        public void SpotlightStepFollowsABossWhoMovesAndStopsAtAWall()
        {
            var tech = new SpotlightStepTech();
            funky.Foe = 3f;
            tech.Begin(funky, 1f);
            for (int i = 0; i < 5; i++) Step(tech);
            funky.Foe = 4f;
            Run(tech);
            Assert.AreEqual(5.8f, funky.Position.x, 0.05f);

            tech = new SpotlightStepTech();
            funky.Position = Vector2.zero;
            funky.Foe = 3f;
            funky.Wall = 4f;
            tech.Begin(funky, 1f);
            Run(tech);
            Assert.AreEqual(4f, funky.Position.x, 0.01f);
        }

        [Test]
        public void OnePressOfScurryIsThreeBolts()
        {
            var tech = new ScurryTech();
            int further = 0;
            float seconds = 0f;
            Assert.AreEqual(1f, tech.Ready);
            tech.Begin(funky, 1f);
            Assert.IsFalse(tech.ClaimBolt(), "the press itself announces the first one");
            Assert.AreEqual(0, tech.ChargesLeft);
            while (tech.IsActive && seconds < 3f)
            {
                Step(tech);
                seconds += Dt;
                if (tech.ClaimBolt()) further++;
                if (tech.IsActive) Assert.AreEqual(0f, tech.Ready);
            }
            Assert.AreEqual(2, further);
            Assert.AreEqual(8.4f, funky.Position.x, 0.02f);
            Assert.AreEqual(0.52f, seconds, 0.07f);
            Assert.IsFalse(tech.CanUse(funky));
            tech.TickCooldown(funky, 1.1f);
            Assert.AreEqual(0.5f, tech.Ready, 0.01f);
            tech.TickCooldown(funky, 1.11f);
            Assert.IsTrue(tech.CanUse(funky));
            Assert.AreEqual(1f, tech.Ready, 0.01f);
            Assert.AreEqual(3, tech.ChargesLeft);
        }

        [Test]
        public void EachBoltLooksWhereTheStickPoints()
        {
            var tech = new ScurryTech();
            tech.Begin(funky, 1f);
            funky.Aim = Vector2.left;
            Run(tech);
            Assert.AreEqual(2.8f - 5.6f, funky.Position.x, 0.02f);
            Assert.AreEqual(-1f, tech.Direction);
        }

        [Test]
        public void EveryBoltIsSafeForAMomentAndCanThenBeLeft()
        {
            var tech = new ScurryTech();
            var starts = new List<bool>();
            tech.Begin(funky, 1f);
            Assert.IsTrue(tech.IsEvading);
            Assert.IsFalse(tech.CanCancel);
            bool was = true;
            for (float t = 0f; t < 2f && tech.IsActive; t += Dt)
            {
                Step(tech);
                if (tech.IsEvading && !was) starts.Add(tech.CanCancel);
                was = tech.IsEvading;
            }
            CollectionAssert.AreEqual(new[] { false, false }, starts, "safe again at the start of both further bolts, and not to be left at once");
        }

        [Test]
        public void ScurryKeepsItsHeightInTheAirAndFallsAgainAfterwards()
        {
            var tech = new ScurryTech();
            funky.IsGrounded = false;
            funky.Velocity = new Vector2(0f, -9f);
            tech.Begin(funky, 1f);
            for (float t = 0f; t < 2f && tech.IsActive; t += Dt)
            {
                Assert.IsTrue(tech.HoldsAltitude);
                Step(tech);
                Assert.AreEqual(0f, funky.Velocity.y);
            }
            Assert.IsFalse(tech.HoldsAltitude);
        }

        [Test]
        public void AWallEndsTheRunWithAllItsBolts()
        {
            var tech = new ScurryTech();
            funky.Wall = 3.5f;
            tech.Begin(funky, 1f);
            Run(tech);
            Assert.AreEqual(3.5f, funky.Position.x, 0.02f);
            Assert.AreEqual(0f, funky.Velocity.x);
            Assert.AreEqual(0, tech.ChargesLeft);
        }

        [Test]
        public void EndingItEarlyStartsTheRechargeOnce([Values(true, false)] bool scurry)
        {
            IMoveTech tech = scurry ? (IMoveTech)new ScurryTech() : new ShadowGlideTech();
            tech.Begin(funky, 1f);
            Step(tech);
            tech.Cancel();
            Assert.IsFalse(tech.IsActive || tech.IsEvading || tech.CanCancel || tech.HoldsAltitude);
            tech.TickCooldown(funky, 1f);
            float ready = tech.Ready;
            tech.Cancel();
            Assert.AreEqual(ready, tech.Ready, "ending it twice costs nothing");
            Assert.Greater(ready, 0f);
        }

        [Test]
        public void ShadowGlideGoesFarAndEndsSoftly()
        {
            var tech = new ShadowGlideTech();
            tech.Begin(funky, 1f);
            Step(tech);
            float first = funky.Velocity.x, last = first, safe = Dt, free = 0f, t = Dt;
            for (; tech.IsActive && t < 2f; t += Dt)
            {
                if (tech.IsEvading) safe = t;
                if (!tech.CanCancel) free = t;
                last = funky.Velocity.x;
                Step(tech);
            }
            Assert.AreEqual(6f, funky.Position.x, 0.02f);
            Assert.AreEqual(0f, funky.Position.y, 0.001f);
            Assert.AreEqual(0.55f, t, 0.05f);
            Assert.AreEqual(0.4f, safe, 0.03f);
            Assert.AreEqual(0.18f, free, 0.03f);
            Assert.Less(last, first * 0.6f, "it slows down");
            Assert.AreEqual(4f, funky.Velocity.x, 0.01f);
            tech.TickCooldown(funky, 1.6f);
            Assert.IsFalse(tech.CanUse(funky));
            tech.TickCooldown(funky, 0.11f);
            Assert.IsTrue(tech.CanUse(funky));
        }

        [Test]
        public void ShadowGlideCanBeSteeredUpAndDown([Values(1f, -1f)] float stick)
        {
            var tech = new ShadowGlideTech();
            funky.Position = new Vector2(0f, 5f);
            funky.Aim = new Vector2(1f, stick);
            tech.Begin(funky, 1f);
            Run(tech);
            Assert.AreEqual(5f + 3f * stick, funky.Position.y, 0.05f);
            Assert.AreEqual(6f, funky.Position.x, 0.02f);
            Assert.AreEqual(0f, funky.Velocity.y);
        }

        [Test]
        public void ShadowGlideStopsAtAWallAndAtTheFloor()
        {
            var tech = new ShadowGlideTech();
            funky.Wall = 2f;
            funky.Position = new Vector2(0f, 1f);
            funky.Aim = Vector2.down;
            tech.Begin(funky, 1f);
            Run(tech);
            Assert.AreEqual(2f, funky.Position.x, 0.01f);
            Assert.AreEqual(0f, funky.Position.y, 0.01f);
        }
    }
}
