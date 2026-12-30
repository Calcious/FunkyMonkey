using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>The flamingo's parade, checked by numbers: every way up and across within reach, room to land, a ball that is fair.</summary>
    public class ParadeRulesTests
    {
        private const float RunSpeed = 7f, Jump = 17.5f, AirJump = 15.5f, Gravity = 50f, FallGravity = 75f, MaxFall = 22f, HalfBody = 0.35f, Body = 1.5f;
        private GameObject made;

        [TearDown]
        public void Clean() { if (made != null) Object.DestroyImmediate(made); }

        private ParadeCourse Course()
        {
            made = new GameObject("Parade");
            var course = made.AddComponent<ParadeCourse>();
            course.length = ParadeLayout.Length;
            foreach (ParadeLayout.Span s in ParadeLayout.Spans) course.spans.Add(new BridgeSpan { from = s.From, to = s.To, top = s.Top });
            return course;
        }

        /// <summary>Seconds until he is at this height again on his way down, after leaving the ground at this speed.</summary>
        private static float AirTime(float speed, float rise, bool twice = false)
        {
            float top = speed * speed / (2f * Gravity), seconds = speed / Gravity;
            if (twice) { top += AirJump * AirJump / (2f * Gravity); seconds += AirJump / Gravity; }
            if (top < rise) return -1f;
            float fall = top - rise, quick = MaxFall / FallGravity, far = MaxFall * quick * 0.5f;
            return seconds + (fall <= far ? Mathf.Sqrt(2f * fall / FallGravity) : quick + (fall - far) / MaxFall);
        }

        private struct Ground { public float From, To, Top, End; public bool Shot; }

        private static Ground[] Grounds() => ParadeLayout.Spans.Select(s => new Ground { From = s.From, To = s.To, Top = s.Top, End = s.Top, Shot = Cannon(s) })
            .Concat(ParadeLayout.Pieces.Where(p => p.Kind == BridgePieceKind.Lift).Select(p => new Ground { From = p.At - p.Half, To = p.At + p.Half, Top = p.Top, End = p.Top + p.Power }))
            .OrderBy(g => g.From).ToArray();

        private static bool Cannon(ParadeLayout.Span s) => ParadeLayout.Pieces.Any(p => p.Kind == BridgePieceKind.Cannon && p.At > s.From && p.At < s.To);

        [Test]
        public void EveryGapCanBeCrossed()
        {
            ParadeCourse course = Course();
            Ground[] all = Grounds();
            for (int i = 1; i < all.Length; i++)
            {
                Ground from = all[i - 1], to = all[i];
                float gap = to.From - from.To;
                Assert.That(gap, Is.GreaterThan(1f), "a gap is a gap");
                if (from.Shot)
                {
                    // The blast comes 1.4 before the edge, and he needs no second jump.
                    float reach = RunSpeed * course.flyRush * AirTime(ParadeLayout.CannonPower, to.Top) - 1.4f + HalfBody;
                    Assert.That(reach, Is.GreaterThan(gap + 1f), $"the cannon at {from.To} carries him over");
                    Assert.That(reach + 1.4f, Is.LessThan(to.To - from.To - 1f), $"and not over what comes after {from.To}");
                    continue;
                }
                // He may jump from a star at once, before it has risen at all, or from where it stops.
                Assert.That(gap, Is.LessThan(RunSpeed * AirTime(Jump, to.Top - from.Top, true) - 1.5f), $"gap at {from.To}");
                Assert.That(gap, Is.LessThan(RunSpeed * AirTime(Jump, to.Top - from.End) - 1f), $"gap at {from.To} with one jump");
            }
        }

        [Test]
        public void CannonsAreNeededAndStandAtTheEdge()
        {
            foreach (ParadeLayout.Piece p in ParadeLayout.Pieces.Where(p => p.Kind == BridgePieceKind.Cannon))
                Assert.That(ParadeLayout.Spans.Single(s => p.At > s.From && p.At < s.To).To, Is.EqualTo(p.At + p.Half).Within(0.001f));
            Ground[] all = Grounds();
            Assert.That(Enumerable.Range(1, all.Length - 1).Count(i => all[i - 1].Shot && all[i].From - all[i - 1].To > RunSpeed * AirTime(Jump, all[i].Top, true)), Is.GreaterThanOrEqualTo(2), "nobody jumps there");
        }

        [Test]
        public void TheCourseIsWhole()
        {
            Assert.That(ParadeLayout.Spans[0].From, Is.EqualTo(0f));
            Assert.That(ParadeLayout.Spans[ParadeLayout.Spans.Count - 1].To, Is.EqualTo(ParadeLayout.Length));
            foreach (ParadeLayout.Span s in ParadeLayout.Spans) Assert.That(s.Width % BridgeLayout.SlabTile, Is.EqualTo(0f).Within(0.001f), $"whole tiles at {s.From}");
            Assert.That(ParadeLayout.Length / RunSpeed, Is.InRange(25f, 35f), "seconds without a mistake");
            Assert.IsFalse(ParadeLayout.Pieces.Any(p => p.Kind is BridgePieceKind.Censer or BridgePieceKind.Crumble or BridgePieceKind.Arch), "it is not the owl's bridge again");
        }

        [Test]
        public void DrumsThrowHimOverTheScreens()
        {
            foreach (ParadeLayout.Piece wall in ParadeLayout.Pieces.Where(p => p.Kind == BridgePieceKind.Wall))
            {
                ParadeLayout.Piece drum = ParadeLayout.Pieces.Last(p => p.Kind == BridgePieceKind.Drum && p.At < wall.At);
                ParadeLayout.Span under = ParadeLayout.Spans.Single(s => wall.At > s.From && wall.At < s.To);
                Assert.That(drum.At - drum.Half - under.From, Is.GreaterThan(2f), "room to land before it");
                Assert.That(under.To - wall.At - wall.Half, Is.GreaterThan(2.4f), "and behind the screen");
                float near = wall.At - wall.Half - HalfBody - drum.At, seconds = near / RunSpeed;
                Assert.That(DrumHeight(seconds), Is.GreaterThan(wall.Top), "high enough from the middle of the drum");
                Assert.That(drum.At + RunSpeed * AirTime(ParadeLayout.DrumPower, wall.Top), Is.GreaterThan(wall.At + wall.Half), "and across");
                Assert.That(wall.Top, Is.LessThan((Jump * Jump + AirJump * AirJump) / (2f * Gravity) - 1.5f), "two jumps do it as well");
                Assert.That(Mathf.Abs(under.From + BridgeLayout.SafeInset - wall.At), Is.GreaterThan(wall.Half + 1f), "nobody is set down inside of it");
            }
        }

        private static float DrumHeight(float t) => ParadeLayout.DrumPower * t - 0.5f * Gravity * t * t;

        [Test]
        public void HerSpinsComeOverQuietTiles()
        {
            ParadeCourse course = Course();
            Assert.That(ParadeLayout.Spins.Select(s => s.high).Distinct().Count(), Is.EqualTo(2), "low and high");
            foreach (ParadeSpin spin in ParadeLayout.Spins)
            {
                ParadeLayout.Span under = ParadeLayout.Spans.Single(s => spin.at > s.From && spin.at < s.To);
                float meet = spin.at + RunSpeed * (spin.from - spin.at) / (RunSpeed + course.spinSpeed);
                Assert.That(spin.from, Is.LessThan(under.To));
                Assert.That(meet, Is.LessThan(under.To - 3f), $"he meets her over the tiles at {spin.at}");
                Assert.IsFalse(ParadeLayout.Pieces.Any(p => p.At > under.From && p.At - p.Half < meet + 2f && p.At + p.Half > under.From), "nothing else at the same time");
            }
            Assert.That(course.spinHigh, Is.GreaterThan(Body + 0.2f), "whoever stays down is safe");
            Assert.That(course.spinSize.y, Is.LessThan(Jump * Jump / (2f * Gravity) - 1f), "and one jump clears the low one");
        }

        [Test]
        public void TheBallWaitsForTheSlowAndFollowsTheFast()
        {
            ParadeCourse course = Course();
            Assert.That(course.EdgeSpeed(0.5f, 0f), Is.LessThan(5f));
            float first = 9f, last = 9f;
            for (float t = 0f; t < 20f; t += 0.02f) { first += (RunSpeed - course.EdgeSpeed(first, 0f)) * 0.02f; last += (RunSpeed - course.EdgeSpeed(last, 1f)) * 0.02f; }
            Assert.That(first, Is.InRange(3.8f, 5.2f), "the camera shows almost seven units behind him");
            Assert.That(last, Is.InRange(3.4f, first - 0.3f));
            float gap = course.comfortLast;
            for (float t = 0f; t < 0.6f; t += 0.01f) gap -= course.EdgeSpeed(gap, 1f) * 0.01f;
            Assert.That(gap, Is.GreaterThan(course.catchReach + 0.2f), "one mistake is not the end");
            Assert.That(course.carrySpeed, Is.LessThan(RunSpeed), "being carried is slower than running");
        }

        [Test]
        public void TheBallRollsOnEveryRoadAndHopsOverEveryGap()
        {
            ParadeCourse course = Course();
            foreach (ParadeLayout.Span s in ParadeLayout.Spans) Assert.That(course.BallHeight((s.From + s.To) * 0.5f), Is.EqualTo(s.Top).Within(0.001f));
            float before = 0f;
            for (float at = 0f; at < ParadeLayout.Length; at += 0.1f)
            {
                float h = course.BallHeight(at);
                Assert.That(h, Is.GreaterThanOrEqualTo(-0.01f));
                Assert.That(Mathf.Abs(h - before), Is.LessThan(0.5f), $"no leap at {at}");
                before = h;
            }
        }

        [Test]
        public void SafeGroundIsAlwaysAhead()
        {
            ParadeCourse course = Course();
            for (float at = -5f; at < ParadeLayout.Spans[ParadeLayout.Spans.Count - 1].From; at += 0.25f)
            {
                float safe = course.SafeAfter(at);
                Assert.That(safe, Is.GreaterThan(at), $"from {at}");
                Assert.IsTrue(ParadeLayout.Spans.Any(s => safe > s.From + 1f && safe < s.To - 1f), $"solid ground from {at}");
            }
        }
    }
}
