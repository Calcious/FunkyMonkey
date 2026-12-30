using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>The course over the owl's bridge, checked by numbers: every jump within reach, room to breathe, a chase that is fair.</summary>
    public class OwlBridgeRulesTests
    {
        private const float RunSpeed = 7f, Jump = 17.5f, AirJump = 15.5f, Gravity = 50f, FallGravity = 75f, HalfBody = 0.35f;
        private GameObject made;

        [TearDown]
        public void Clean() { if (made != null) Object.DestroyImmediate(made); }

        private BridgeCourse Course()
        {
            made = new GameObject("Bridge");
            var course = made.AddComponent<BridgeCourse>();
            foreach (BridgeLayout.Span s in BridgeLayout.Spans) course.spans.Add(new BridgeSpan { from = s.From, to = s.To });
            return course;
        }

        /// <summary>How far his middle comes before he lands this much higher, with a second jump at the top of the first or without.</summary>
        private static float Reach(float rise, bool twice)
        {
            float top = Jump * Jump / (2f * Gravity), seconds = Jump / Gravity;
            if (twice) { top += AirJump * AirJump / (2f * Gravity); seconds += AirJump / Gravity; }
            return top < rise ? 0f : RunSpeed * (seconds + Mathf.Sqrt(2f * (top - rise) / FallGravity));
        }

        private struct Ground { public float From, To, Top; }

        private static Ground[] Grounds() => BridgeLayout.Spans.Select(s => new Ground { From = s.From, To = s.To })
            .Concat(BridgeLayout.Pieces.Where(p => p.Kind == BridgePieceKind.Crumble).Select(p => new Ground { From = p.At - p.Half, To = p.At + p.Half, Top = p.Top }))
            .OrderBy(g => g.From).ToArray();

        [Test]
        public void EveryGapCanBeJumped()
        {
            Ground[] all = Grounds();
            int plain = 0;
            for (int i = 1; i < all.Length; i++)
            {
                float gap = all[i].From - all[i - 1].To, rise = all[i].Top - all[i - 1].Top;
                Assert.That(gap, Is.GreaterThan(1f), "a gap is a gap");
                // His feet stand on the edge as long as a part of him does. A little is left over for late fingers.
                Assert.That(gap, Is.LessThan(Reach(rise, true) - 1.5f), $"gap at {all[i - 1].To}");
                if (gap < Reach(rise, false) - 0.4f) plain++;
            }
            Assert.That(plain, Is.GreaterThanOrEqualTo(all.Length - 3), "nearly all of them with one jump");
        }

        [Test]
        public void TheCourseIsWhole()
        {
            Assert.That(BridgeLayout.Spans[0].From, Is.EqualTo(0f));
            Assert.That(BridgeLayout.Spans[BridgeLayout.Spans.Count - 1].To, Is.EqualTo(BridgeLayout.Length));
            foreach (BridgeLayout.Span s in BridgeLayout.Spans) Assert.That(s.Width % BridgeLayout.SlabTile, Is.EqualTo(0f).Within(0.001f), $"whole slabs at {s.From}");
            Assert.That(BridgeLayout.Pieces.Select(p => p.Kind).Distinct().Count(), Is.EqualTo(4), "walls, arches, loose stones and censers");
            Assert.That(BridgeLayout.Length / RunSpeed, Is.InRange(25f, 35f), "seconds without a mistake");
            foreach (BridgeLayout.Piece p in BridgeLayout.Pieces.Where(p => p.Kind == BridgePieceKind.Wall)) Assert.That(p.Top, Is.LessThan(Jump * Jump / (2f * Gravity) - 0.5f), "one jump gets him up");
            Assert.That(BridgeLayout.ArchBottom, Is.GreaterThan(1.6f), "he fits under the arch");
        }

        [Test]
        public void ObstaclesStandOnTheWayWithRoomToLand()
        {
            foreach (BridgeLayout.Piece p in BridgeLayout.Pieces.Where(p => p.Kind != BridgePieceKind.Crumble))
            {
                BridgeLayout.Span under = BridgeLayout.Spans.Single(s => p.At > s.From && p.At < s.To);
                Assert.That(p.At - p.Half - under.From, Is.GreaterThan(1.7f), $"room before {p.Kind} at {p.At}");
                Assert.That(under.To - p.At - p.Half, Is.GreaterThan(1.1f), $"room after {p.Kind} at {p.At}");
                Assert.That(Mathf.Abs(under.From + BridgeLayout.SafeInset - p.At), Is.GreaterThan(p.Half + HalfBody - 0.01f), "nobody is set down inside of it");
            }
        }

        [Test]
        public void TheOwlDivesOnlyOverQuietSlabs()
        {
            foreach (float at in BridgeLayout.Dives)
            {
                BridgeLayout.Span under = BridgeLayout.Spans.Single(s => at > s.From && at < s.To);
                float crossing = at + RunSpeed * (EmoOwlBoss.Glint + 0.18f);
                Assert.That(at - under.From, Is.GreaterThan(1.5f));
                Assert.That(crossing, Is.LessThan(under.To + 0.5f), $"he crosses over the slab at {at}");
                Assert.IsFalse(BridgeLayout.Pieces.Any(p => p.At > under.From && p.At < under.To), "nothing else at the same time");
            }
        }

        [Test]
        public void TheCollapseWaitsForTheSlowAndFollowsTheFast()
        {
            BridgeCourse course = Course();
            Assert.That(course.EdgeSpeed(0.5f, 0f), Is.LessThan(5f), "right behind him it slows down");
            Assert.That(course.EdgeSpeed(20f, 0f), Is.GreaterThan(10f), "nobody runs out of its sight");
            // Somebody who runs without a stop settles in front of it, in sight on the left of the screen, and closer towards the end.
            float first = 9f, last = 9f;
            for (float t = 0f; t < 20f; t += 0.02f) { first += (RunSpeed - course.EdgeSpeed(first, 0f)) * 0.02f; last += (RunSpeed - course.EdgeSpeed(last, 1f)) * 0.02f; }
            Assert.That(first, Is.InRange(4.2f, 5.2f), "in the picture: the camera shows almost seven units behind him");
            Assert.That(last, Is.InRange(3.6f, first - 0.4f));
        }

        [Test]
        public void OneMistakeIsNotTheEnd()
        {
            BridgeCourse course = Course();
            // He stands still for a good half second at the end of the bridge, where it is closest.
            float gap = course.comfortLast;
            for (float t = 0f; t < 0.6f; t += 0.01f) gap -= course.EdgeSpeed(gap, 1f) * 0.01f;
            Assert.That(gap, Is.GreaterThan(course.catchReach + 0.2f));
            for (float t = 0f; t < 0.6f; t += 0.01f) gap -= course.EdgeSpeed(gap, 1f) * 0.01f;
            Assert.That(gap, Is.LessThan(course.catchReach), "but standing around is");
        }

        [Test]
        public void SafeGroundIsAlwaysAhead()
        {
            BridgeCourse course = Course();
            for (float at = -5f; at < BridgeLayout.Spans[BridgeLayout.Spans.Count - 1].From; at += 0.25f)
            {
                float safe = course.SafeAfter(at);
                Assert.That(safe, Is.GreaterThan(at), $"from {at}");
                Assert.IsTrue(BridgeLayout.Spans.Any(s => safe > s.From + 1f && safe < s.To - 1f), $"solid ground from {at}");
            }
        }

        [Test]
        public void TheCenserComesLowAndLetsHimPass()
        {
            BridgeCourse course = Course();
            var censer = new BridgePiece { kind = BridgePieceKind.Censer, distance = 72f };
            float lowest = 99f, free = 0f;
            for (float t = 0f; t < course.swingSeconds; t += 0.02f)
            {
                Vector2 at = course.CenserAt(censer, t);
                lowest = Mathf.Min(lowest, at.y - course.censerSize.y * 0.5f);
                Assert.That(Mathf.Abs(at.x - 72f), Is.LessThan(4.6f), "it stays over its slab");
                if (Mathf.Abs(at.x - 72f) > 1.5f) free += 0.02f;
            }
            Assert.That(lowest, Is.InRange(0.8f, 1.2f), "it hits whoever stands there");
            Assert.That(free, Is.GreaterThan(course.swingSeconds * 0.5f), "more often away than in the way");
        }
    }
}
