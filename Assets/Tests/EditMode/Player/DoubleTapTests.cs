using FunkyMonkey;
using NUnit.Framework;

namespace FunkyMonkey.Tests
{
    public class DoubleTapTests
    {
        private const float Frame = 1f / 60f;
        private DoubleTap taps;

        [SetUp] public void SetUp() => taps = new DoubleTap();

        /// <summary>Holds a direction for a while; true if a double tap was reported.</summary>
        private bool Hold(float x, float seconds)
        {
            bool found = false;
            for (float t = 0f; t < seconds; t += Frame) found |= taps.Tick(x, Frame);
            return found;
        }

        [Test]
        public void TwoQuickTapsTheSameWayCount([Values(-1f, 1f)] float side)
        {
            Assert.IsFalse(Hold(side, 0.08f));
            Assert.IsFalse(Hold(0f, 0.08f));
            Assert.IsTrue(Hold(side, 0.08f));
        }

        [Test]
        public void RunningOnAfterTheSecondTapReportsOnce()
        {
            Hold(1f, 0.08f); Hold(0f, 0.08f); Hold(1f, 0.08f);
            Assert.IsFalse(Hold(1f, 1f));
            Assert.IsFalse(Hold(0f, 0.08f));
            Assert.IsFalse(Hold(1f, 0.08f), "A long run is not a first tap");
        }

        [Test]
        public void SlowOrOppositeTapsDoNotCount()
        {
            Hold(1f, 0.08f); Hold(0f, 0.4f);
            Assert.IsFalse(Hold(1f, 0.08f), "Too slow");
            taps.Reset();
            Hold(1f, 0.08f); Hold(0f, 0.05f);
            Assert.IsFalse(Hold(-1f, 0.08f), "Other way");
            taps.Reset();
            Hold(1f, 0.08f);
            Assert.IsFalse(Hold(-1f, 0.08f), "Rolling across without letting go");
        }

        [Test]
        public void StoppingARunAndSettingOffAgainDoesNotCount()
        {
            Hold(1f, 0.6f); Hold(0f, 0.08f);
            Assert.IsFalse(Hold(1f, 0.08f));
        }

        [Test]
        public void ATremblingStickDoesNotCount()
        {
            Hold(0.7f, 0.05f); Hold(0.5f, 0.05f);
            Assert.IsFalse(Hold(0.7f, 0.05f));
        }
    }
}
