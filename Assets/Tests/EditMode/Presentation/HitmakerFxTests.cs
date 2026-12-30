using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Greatest Hits and the true style stay readable.</summary>
    public class HitmakerFxTests
    {
        [Test]
        public void OneLargeImpactAtATime()
        {
            var cap = new ImpactCap(0.5f);
            Assert.IsTrue(cap.Allow(10f));
            Assert.IsFalse(cap.Allow(10.3f));
            Assert.IsTrue(cap.Allow(10.4f, true), "the last blow is always large");
            Assert.IsFalse(cap.Allow(10.6f), "and counts itself");
            Assert.IsTrue(cap.Allow(10.95f));
            Assert.IsTrue(cap.Allow(1f), "a new scene may start the clock again");
        }

        [Test]
        public void TheEmblemsOfTheRivalsNeverLieOnEachOther()
        {
            for (int beat = 0; beat < BossIds.Standard.Length; beat++)
            {
                Vector2 now = PresentationRoot.EncoreSpot(beat);
                Assert.IsTrue(Mathf.Abs(now.x) > 2f || now.y > 3f, "beside the boss or above him, not behind him");
                if (beat > 0) Assert.Greater(Vector2.Distance(now, PresentationRoot.EncoreSpot(beat - 1)), 2.75f, "an emblem is that large");
                if (beat > 1) Assert.Greater(Vector2.Distance(now, PresentationRoot.EncoreSpot(beat - 2)), 2f);
            }
        }
    }
}
