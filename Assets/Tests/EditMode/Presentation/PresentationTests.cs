using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    public class HitstopTimerTests
    {
        private const float Held = HitstopTimer.HeldScale;

        [Test]
        public void HoldsThenRestoresPreviousScale()
        {
            var t = new HitstopTimer();
            float scale = t.Request(0.05f, 0.8f);
            Assert.AreEqual(Held, scale);
            scale = t.Tick(0.03f, scale);
            Assert.AreEqual(Held, scale);
            Assert.AreEqual(0.8f, t.Tick(0.03f, scale));
            Assert.IsFalse(t.Holding);
        }

        [Test]
        public void TakesLongestRequestAndCapsIt()
        {
            var t = new HitstopTimer();
            float scale = t.Request(5f, 1f);
            scale = t.Request(0.02f, scale);
            scale = t.Tick(0.11f, scale);
            Assert.AreEqual(Held, scale);
            Assert.AreEqual(1f, t.Tick(0.02f, scale));
        }

        [Test]
        public void NeverUnpauses()
        {
            var t = new HitstopTimer();
            Assert.AreEqual(0f, t.Request(0.1f, 0f));
            t.Request(0.1f, 1f);
            Assert.AreEqual(0f, t.Tick(0.01f, 0f)); // a menu paused during the hitstop
            Assert.AreEqual(0f, t.Tick(1f, 0f));
            Assert.AreEqual(0f, t.Release(0f));
        }

        [Test]
        public void RecoversWhenMenuRestoresTheHeldScale()
        {
            var t = new HitstopTimer();
            t.Request(0.1f, 1f);
            t.Tick(0.01f, 0f);
            Assert.AreEqual(1f, t.Tick(0.01f, Held));
            Assert.AreEqual(1f, t.Tick(0.01f, 1f));
        }

        [Test]
        public void ReleaseRestoresOnSceneChange()
        {
            var t = new HitstopTimer();
            float scale = t.Request(0.1f, 1f);
            Assert.AreEqual(1f, t.Release(scale));
        }
    }

    public class FlashBudgetTests
    {
        [Test]
        public void NeverMoreThanThreeFlashesInAnySecond()
        {
            var budget = new FlashBudget();
            var allowed = new System.Collections.Generic.List<float>();
            for (float t = 0f; t < 10f; t += 0.1f)
                if (budget.Allow(t, (int)(t * 10f) % 3 == 0)) allowed.Add(t);
            Assert.Greater(allowed.Count, 10);
            for (int i = 3; i < allowed.Count; i++) Assert.GreaterOrEqual(allowed[i] - allowed[i - 3], 0.999f);
        }

        [Test]
        public void KeepsOneFlashForFunkyBeingHurt()
        {
            var budget = new FlashBudget();
            Assert.IsTrue(budget.Allow(0f));
            Assert.IsTrue(budget.Allow(0.3f));
            Assert.IsFalse(budget.Allow(0.6f));
            Assert.IsTrue(budget.Allow(0.6f, true));
            Assert.IsFalse(budget.Allow(0.9f, true));
        }

        [Test]
        public void EffectsInTheSameInstantCountOnce()
        {
            var budget = new FlashBudget();
            for (int i = 0; i < 5; i++) Assert.IsTrue(budget.Allow(1f));
            Assert.IsTrue(budget.Allow(1.3f));
        }
    }

    public class HitReactTests
    {
        [Test]
        public void RefusesAnythingThatIsNotPurelyVisual()
        {
            var fighter = new GameObject("Fighter");
            var onRoot = fighter.AddComponent<SpriteRenderer>();
            var child = new GameObject("Visual").AddComponent<SpriteRenderer>();
            child.transform.SetParent(fighter.transform);
            Assert.IsNull(HitReact.For(onRoot, fighter));
            Assert.IsNotNull(HitReact.For(child, fighter));

            var solid = new GameObject("Solid").AddComponent<SpriteRenderer>();
            solid.transform.SetParent(fighter.transform);
            solid.gameObject.AddComponent<BoxCollider2D>();
            Assert.IsNull(HitReact.For(solid, fighter));
            Object.DestroyImmediate(fighter);
        }
    }

    public class CameraMathTests
    {
        [Test]
        public void ClampKeepsViewInsideAndCentersSmallBounds()
        {
            var half = new Vector2(10f, 5f);
            Vector2 c = CameraMath.Clamp(new Vector2(-50f, 3f), half, new Rect(-20f, -1f, 40f, 6f));
            Assert.AreEqual(-10f, c.x, 1e-4f);
            Assert.AreEqual(2f, c.y, 1e-4f);
        }

        [Test]
        public void FramingLeansToBossButKeepsPlayerInView()
        {
            Assert.AreEqual(2f, CameraMath.Frame(0f, 4f, 0.5f, 10f, 3f), 1e-4f);
            Assert.AreEqual(7f, CameraMath.Frame(0f, 100f, 0.5f, 10f, 3f), 1e-4f);
        }

        [TestCase(4f, 0f, 10f, 4f)]    // he is in the picture: nothing changes
        [TestCase(6.3f, 0f, 15f, 7.2f)]
        [TestCase(-6.3f, 0f, -15f, -7.2f)]
        [TestCase(7f, 0f, 30f, 9.2f)]    // too far away: the player stays in the picture
        public void AtTheFirstMeetingAllOfTheBossIsSeen(float usual, float player, float boss, float expected) =>
            Assert.AreEqual(expected, CameraMath.Meet(usual, player, boss, 10f, 0.8f, 2.2f), 1e-4f);

        [Test]
        public void ShakeStrengthZeroIsStill() => Assert.AreEqual(0f, CameraMath.ShakeAmount(1f, 0f, 0.4f));

        [Test]
        public void SnapLandsOnPixels() => Assert.AreEqual(1f / 32f, PixelMath.Snap(0.03f), 1e-6f);
    }

    public class TelegraphMathTests
    {
        [Test]
        public void LaneRunsToTheWallInTheFacingDirection()
        {
            TelegraphMath.Span(TelegraphShape.Lane, 2f, -1f, 0.7f, 1.8f, 23f, -9f, 9f, 0f, out float from, out float to);
            Assert.AreEqual(2.2f, from, 1e-4f);
            Assert.AreEqual(-10.6f, to, 1e-4f);
        }

        [Test]
        public void LandingIsCenteredOnTheTargetInsideTheArena()
        {
            TelegraphMath.Span(TelegraphShape.Landing, 0f, 1f, 0f, 4f, 0f, -9f, 9f, 50f, out float from, out float to);
            Assert.AreEqual(7f, from, 1e-4f);
            Assert.AreEqual(11f, to, 1e-4f);
        }
    }

    public class VfxLibraryTests
    {
        [Test]
        public void MissingEffectIsNullNotAnError()
        {
            var library = ScriptableObject.CreateInstance<VfxLibrary>();
            Assert.IsNull(library.Find("nope"));
            Assert.IsNull(library.Find(null));
            Assert.IsNull(library.Frame("nope"));
            Object.DestroyImmediate(library);
        }
    }
}
