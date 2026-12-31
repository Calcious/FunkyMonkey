using NUnit.Framework;

namespace FunkyMonkey.Tests
{
    /// <summary>The katana wheel: the short way, a small swing, and never late.</summary>
    public class WheelMotionTests
    {
        private static float Settle(WheelMotion wheel, float frame = 1f / 60f)
        {
            float t = 0f;
            while (!wheel.Tick(frame)) { t += frame; Assert.Less(t, 3f, "it must come to rest"); }
            return t;
        }

        [TestCase(0, 1, 1)]
        [TestCase(0, 9, -1)]
        [TestCase(9, 0, 1)]
        [TestCase(2, 6, 4)]
        [TestCase(2, 8, -4)]
        [TestCase(3, 3, 0)]
        public void ItTakesTheShortWay(int from, int to, int way)
        {
            var wheel = new WheelMotion(10);
            wheel.Set(from);
            Assert.AreEqual(way, wheel.TurnTo(to));
            Assert.AreEqual(to, wheel.Chosen);
            Assert.AreEqual(way == 0, wheel.Resting);
        }

        [Test]
        public void ItSwingsALittlePastItsPlaceAndSettles([Values(1, 5)] int places)
        {
            var wheel = new WheelMotion(10);
            wheel.TurnTo(places);
            float most = 0f, t = 0f;
            while (!wheel.Tick(1f / 60f)) { most = System.Math.Max(most, wheel.Position); t += 1f / 60f; Assert.Less(t, 1.2f); }
            Assert.That(most - places, Is.InRange(0.02f * places, 0.15f * places));
            Assert.AreEqual((float)places, wheel.Position);
        }

        [Test]
        public void QuickPressesDoNotQueueUp()
        {
            var wheel = new WheelMotion(10);
            for (int i = 1; i <= 7; i++) { Assert.AreEqual(1, wheel.TurnTo(i), "always on in the same direction"); wheel.Tick(1f / 60f); }
            Assert.AreEqual(7, wheel.Chosen);
            Assert.Less(Settle(wheel), 1.2f, "no longer than a single far turn");
            Assert.AreEqual(7f, wheel.Position);
        }

        [Test]
        public void ItCanTurnAroundOnTheWay()
        {
            var wheel = new WheelMotion(10);
            wheel.TurnTo(1);
            for (int i = 0; i < 5; i++) wheel.Tick(1f / 60f);
            Assert.AreEqual(-1, wheel.TurnTo(0));
            Settle(wheel);
            Assert.AreEqual(0f, wheel.Position);
        }

        [Test]
        public void SlowAndFastComputersSeeTheSame()
        {
            var fast = new WheelMotion(10);
            var slow = new WheelMotion(10);
            fast.TurnTo(3);
            slow.TurnTo(3);
            for (int i = 0; i < 24; i++) fast.Tick(1f / 120f);
            for (int i = 0; i < 6; i++) slow.Tick(1f / 30f);
            Assert.AreEqual(fast.Position, slow.Position, 0.02f);
        }
    }
}
