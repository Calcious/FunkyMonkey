using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>The pressing plant, checked by numbers: presses that let him through on the beat, trays within reach, records he can answer.</summary>
    public class PlantRulesTests
    {
        private const float RunSpeed = 7f, Jump = 17.5f, AirJump = 15.5f, Gravity = 50f, FallGravity = 75f, HalfBody = 0.35f, Body = 1.5f;
        private GameObject made;

        [TearDown]
        public void Clean() { if (made != null) Object.DestroyImmediate(made); }

        private PlantCourse Course()
        {
            made = new GameObject("Plant");
            var course = made.AddComponent<PlantCourse>();
            course.length = PlantLayout.Length;
            foreach (PlantLayout.Span s in PlantLayout.Spans) course.spans.Add(new BridgeSpan { from = s.From, to = s.To, push = s.Belt ? PlantLayout.Push : 0f });
            course.rests.AddRange(PlantLayout.Rests);
            foreach (PlantLayout.Line l in PlantLayout.Lines)
                course.lines.Add(new PlantLine { from = l.From, to = l.To, low = l.Low, high = l.High, trays = Enumerable.Range(0, course.TraysFor(l.To - l.From)).Select(_ => new PlantTray()).ToArray() });
            return course;
        }

        private static float AirTime(float rise) => Jump / Gravity + Mathf.Sqrt(2f * (Jump * Jump / (2f * Gravity) - rise) / FallGravity);

        [Test]
        public void TheCourseIsWhole()
        {
            var spans = PlantLayout.Spans;
            Assert.That(spans[0].From, Is.EqualTo(0f));
            Assert.That(spans[spans.Count - 1].To, Is.EqualTo(PlantLayout.Length));
            foreach (PlantLayout.Span s in spans) Assert.That(s.Width % BridgeLayout.SlabTile, Is.EqualTo(0f).Within(0.001f), $"whole tiles at {s.From}");
            float seconds = spans.Sum(s => s.Width / (s.Belt ? RunSpeed - PlantLayout.Push : RunSpeed)) + Gaps() / RunSpeed;
            Assert.That(seconds, Is.InRange(25f, 32f), "seconds without waiting");
            Assert.That(spans.Where(s => s.Belt).Sum(s => s.Width), Is.GreaterThan(PlantLayout.Length / 3f), "the belts are the idea of the place");
        }

        private static float Gaps() => Enumerable.Range(1, PlantLayout.Spans.Count - 1).Sum(i => PlantLayout.Spans[i].From - PlantLayout.Spans[i - 1].To);

        [Test]
        public void EveryGapCanBeCrossed()
        {
            for (int i = 1; i < PlantLayout.Spans.Count; i++)
            {
                float gap = PlantLayout.Spans[i].From - PlantLayout.Spans[i - 1].To;
                if (gap < 0.01f || PlantLayout.Lines.Any(l => Mathf.Abs(l.From - PlantLayout.Spans[i - 1].To) < 0.01f && Mathf.Abs(l.To - PlantLayout.Spans[i].From) < 0.01f)) continue;
                Assert.That(gap, Is.InRange(1.5f, RunSpeed * AirTime(0f) - 0.8f), $"gap at {PlantLayout.Spans[i - 1].To}");
            }
        }

        [Test]
        public void EveryPressLetsHimThroughOnce()
        {
            PlantCourse course = Course();
            float cross = (PlantLayout.PressHalf * 2f + HalfBody * 2f) / (RunSpeed - PlantLayout.Push), open = 0f;
            for (float b = 0f; b < PlantLayout.Bar; b += 0.01f) if (!course.IsShut(b)) open += 0.01f * PlantLayout.Beat;
            Assert.That(open, Is.GreaterThan(cross + 0.15f), "time to walk through against the belt");
            Assert.That(open, Is.LessThan(cross + 0.6f), "but nobody just walks through");
            Assert.That(course.warns * PlantLayout.Beat, Is.GreaterThan(0.5f), "the light comes in time");
            Assert.That(course.PressBottom(0f), Is.EqualTo(0f));
            Assert.That(course.PressBottom(2f), Is.EqualTo(course.raised));
            Assert.That(course.dipped, Is.GreaterThan(Body + 1f), "the light alone never hits him");
            float before = course.PressBottom(0f);
            for (float b = 0f; b < PlantLayout.Bar; b += 0.02f) { Assert.That(Mathf.Abs(course.PressBottom(b) - before), Is.LessThan(0.5f), $"no leap at {b}"); before = course.PressBottom(b); }
        }

        [Test]
        public void WaitingForAPressIsNotTheEnd()
        {
            PlantCourse course = Course();
            // He walks on the spot before a press for as long as it can be shut, and the machines come closer.
            float gap = course.comfortLast, wait = PlantLayout.Beat * PlantLayout.Bar;
            course.speed = RunSpeed - PlantLayout.Push;
            for (float t = 0f; t < wait; t += 0.01f) gap -= course.EdgeSpeed(gap, 1f) * 0.01f;
            Assert.That(gap, Is.GreaterThan(course.catchReach), "a whole bar");
            Assert.That(course.carrySpeed, Is.LessThan(RunSpeed - PlantLayout.Push), "being carried is slower than walking on a belt");
            Assert.That(course.comfortFirst, Is.InRange(4f, 6.5f), "the camera shows almost seven units behind him");
        }

        [Test]
        public void PressesStandOnBelts()
        {
            foreach (PlantLayout.Press p in PlantLayout.Presses)
            {
                Assert.IsTrue(PlantLayout.Spans.Any(s => s.Belt && p.At - 2.5f > s.From && p.At + 2.5f < s.To), $"press at {p.At}");
                Assert.IsFalse(PlantLayout.Presses.Any(q => q.At != p.At && Mathf.Abs(q.At - p.At) < 5f), "room to stand between two");
            }
            Assert.That(PlantLayout.Presses.Select(p => p.Beat).Distinct().Count(), Is.GreaterThanOrEqualTo(3), "not all at once");
        }

        [Test]
        public void ThereIsAlwaysATrayInReach()
        {
            PlantCourse course = Course();
            foreach (PlantLine l in course.lines)
                for (float t = 0f; t < 12f; t += 0.1f)
                {
                    // Every stand he can have over this pit, and the next one. A tray counts while it hangs low enough.
                    var stands = Enumerable.Range(0, l.trays.Length).Select(i => course.TrayAt(l, i, t)).Where(p => p.y < 3f && p.x > l.from && p.x < l.to).OrderBy(p => p.x).ToList();
                    float edge = l.from;
                    foreach (Vector2 s in stands)
                    {
                        Assert.That(s.x - course.trayHalf - edge, Is.LessThan(7f), $"{l.from} at {t:0.0}: reach with two jumps");
                        edge = s.x + course.trayHalf;
                    }
                    Assert.That(l.to - edge, Is.LessThan(7f), $"{l.from} at {t:0.0}: the other bank");
                }
            Assert.That(course.traySpeed, Is.InRange(1f, RunSpeed * 0.4f), "slower than he is");
        }

        [Test]
        public void ThePitsAreTooWideWithoutTrays()
        {
            float twice = RunSpeed * (Jump / Gravity + AirJump / Gravity + Mathf.Sqrt(2f * (Jump * Jump + AirJump * AirJump) / (2f * Gravity) / FallGravity));
            foreach (PlantLayout.Line l in PlantLayout.Lines) Assert.That(l.To - l.From, Is.GreaterThan(twice + 2f));
        }

        [Test]
        public void RecordsCanBeAnswered()
        {
            PlantCourse course = Course();
            Assert.That(course.rollSize * 0.5f + 0.85f, Is.LessThan(Jump * Jump / (2f * Gravity) - 1f), "one jump clears a rolling one");
            foreach (PlantLayout.Roll r in PlantLayout.Rolls)
            {
                Assert.That(r.From - r.At, Is.GreaterThan(13f), "it comes from outside of the picture");
                PlantLayout.Span under = PlantLayout.Spans.First(s => r.At >= s.From && r.At <= s.To);
                float pace = RunSpeed - (under.Belt ? PlantLayout.Push : 0f), meet = r.At + (r.From - r.At) * pace / (pace + course.rollSpeed);
                Assert.IsFalse(PlantLayout.Presses.Any(p => Mathf.Abs(p.At - meet) < PlantLayout.PressHalf + 1.5f), $"not under a press, {meet:0.0}");
            }
            foreach (float d in PlantLayout.Drops)
            {
                float last = d + RunSpeed * 4f * PlantLayout.Beat;
                Assert.IsTrue(PlantLayout.Spans.Any(s => !s.Belt && d >= s.From && last + 1.5f < s.To), "on solid ground");
                Assert.That((course.dropSize.x * 0.5f + HalfBody) / RunSpeed, Is.LessThan(PlantLayout.Beat * 0.5f), "there is room between two of them");
            }
        }

        [Test]
        public void MantisStrikesOverQuietGround()
        {
            PlantCourse course = Course();
            Assert.That(course.strikeAt.y + course.strikeSize.y * 0.5f, Is.LessThan(Jump * Jump / (2f * Gravity) - 0.5f), "one jump clears the claw");
            float over = 2f * Mathf.Sqrt(2f * (Jump * Jump / (2f * Gravity) - course.strikeAt.y - course.strikeSize.y * 0.5f) / FallGravity);
            Assert.That(over, Is.GreaterThan(PlantCourse.StrikeTo - PlantCourse.StrikeFrom + 0.08f), "and long enough");
            foreach (float s in PlantLayout.Strikes)
            {
                float until = s + RunSpeed * (PlantCourse.Telegraph + PlantCourse.StrikeTo);
                Assert.IsFalse(PlantLayout.Presses.Any(p => p.At > s - 2f && p.At - 2f < until));
                Assert.IsFalse(PlantLayout.Obstacles.Any(p => p.At > s - 2f && p.At - p.Half < until));
                Assert.IsTrue(until > PlantLayout.Length || PlantLayout.Spans.Any(x => !x.Belt && s >= x.From && until < x.To), $"solid ground at {s}");
            }
        }

        [Test]
        public void SafeGroundIsAlwaysAhead()
        {
            PlantCourse course = Course();
            for (float at = -5f; at < PlantLayout.Rests[PlantLayout.Rests.Count - 1] - 0.5f; at += 0.25f)
            {
                float safe = course.SafeAfter(at);
                Assert.That(safe, Is.GreaterThan(at), $"from {at}");
                Assert.IsTrue(PlantLayout.Spans.Any(s => safe > s.From + 0.9f && safe < s.To - 0.9f), $"solid ground from {at}");
                Assert.IsFalse(PlantLayout.Presses.Any(p => Mathf.Abs(p.At - safe) < PlantLayout.PressHalf + HalfBody), $"not under a press, {safe}");
                Assert.IsFalse(PlantLayout.Obstacles.Any(p => Mathf.Abs(p.At - safe) < p.Half + 0.8f), $"not inside of anything, {safe}");
            }
        }
    }
}
