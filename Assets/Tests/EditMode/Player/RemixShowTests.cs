using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>The choreographies of the Remix Attacks as data: complete, different, inside the room, and home at the end.</summary>
    public class RemixShowTests
    {
        private static string[] Ids() => RemixAttacks.All.Select(a => a.Id).ToArray();

        private static IEnumerable<ShowStage> Stages()
        {
            var room = Rect.MinMaxRect(-10f, 0f, 10f, 11f);
            yield return new ShowStage(new Vector2(-4f, 0f), new Vector2(3f, 1.3f), 1f, room);
            yield return new ShowStage(new Vector2(4f, 0f), new Vector2(-3f, 1.3f), -1f, room);
            yield return new ShowStage(new Vector2(-9.4f, 0f), new Vector2(9.2f, 1.3f), 1f, room);          // at the walls
            yield return new ShowStage(new Vector2(0f, 0f), new Vector2(0.1f, 6f), 1f, room);                // right above him
            yield return new ShowStage(new Vector2(2f, 3f), new Vector2(-1f, 1.3f), -1f, Rect.MinMaxRect(-3.5f, 0f, 3.5f, 4.5f)); // small, from a platform
        }

        [Test]
        public void EveryAttackHasItsOwnShow()
        {
            Assert.AreEqual(RemixAttacks.All.Length, RemixShows.All.Length);
            foreach (string id in Ids()) Assert.IsNotNull(RemixShows.Find(id), id);
            Assert.AreEqual(RemixAttacks.All.Length, RemixShows.All.Select(s => string.Join(",", s.Moves.Select(m => m.Clip))).Distinct().Count());
            Assert.AreEqual(RemixAttacks.All.Length, RemixShows.All.Select(s => s.Cues.First(c => c.Kind == ShowCueKind.Effect && c.At >= s.Strike && c.Size >= 2f).Name).Distinct().Count(), "each its own finisher");
        }

        [Test]
        public void TimesAreInOrderAndAboutTwoToThreeSeconds([ValueSource(nameof(Ids))] string id)
        {
            RemixShow s = RemixShows.Find(id);
            Assert.That(s.Strike, Is.InRange(2f, 3f));
            Assert.That(s.Length - s.Strike, Is.InRange(0.5f, 0.8f), "the finisher is seen before the world moves");
            Assert.That(s.Length, Is.LessThanOrEqualTo(3.5f));
            Assert.Less(RemixShow.ShortStrike + RemixShow.ShortRest, 1f);
            Assert.That(s.ShortFrom, Is.InRange(1f, s.Strike - 0.3f));
            for (int i = 1; i < s.Moves.Count; i++) Assert.GreaterOrEqual(s.Moves[i].At, s.Moves[i - 1].At, "move " + i);
            Assert.IsTrue(s.Cues.TrueForAll(c => c.At >= 0f && c.At < s.Length));
            Assert.IsTrue(s.Cues.Exists(c => c.Kind == ShowCueKind.Shake && c.At == s.Strike));
            Assert.IsTrue(s.Cues.Exists(c => c.Kind == ShowCueKind.Dim) && s.Cues.Exists(c => c.Kind == ShowCueKind.Camera));
        }

        [Test]
        public void TheLastNumberIsByFarTheBiggest([ValueSource(nameof(Ids))] string id)
        {
            RemixShow s = RemixShows.Find(id);
            float before = s.SharesBefore(0f, s.Strike), biggest = s.Cues.Where(c => c.Kind == ShowCueKind.Hit).Max(c => c.Amount);
            Assert.IsFalse(s.Cues.Exists(c => c.Kind == ShowCueKind.Hit && c.At >= s.Strike));
            Assert.That(before, Is.InRange(0.05f, 0.2f));
            Assert.Greater(1f - before, 8f * biggest);
        }

        [Test]
        public void HeStaysInTheRoomAndEndsAtHome([ValueSource(nameof(Ids))] string id)
        {
            RemixShow s = RemixShows.Find(id);
            foreach (ShowStage stage in Stages())
            {
                for (float t = 0f; t <= s.Length; t += 0.02f)
                {
                    ShowPose p = s.PoseAt(t, stage);
                    Assert.IsFalse(float.IsNaN(p.Position.x) || float.IsNaN(p.Position.y));
                    bool wing = Mathf.Abs(p.Position.x - stage.Boss.x) > ShowStage.OffScreen - 3f || id == RemixAttacks.MidnightConvertible || id == RemixAttacks.GarbageDayId;   // these two come from beyond the screen
                    if (!wing) Assert.That(p.Position.x, Is.InRange(stage.Room.xMin, stage.Room.xMax), $"{id} at {t}");
                    Assert.GreaterOrEqual(p.Position.y, Mathf.Min(stage.Room.yMin, stage.Home.y) - 0.01f, $"{id} at {t}");
                }
                float end = Mathf.Min(s.Length, s.Strike + RemixShow.ShortRest);
                Assert.Less(Vector2.Distance(stage.Home, s.PoseAt(s.Length, stage).Position), 0.01f, id + " long");
                Assert.IsFalse(s.PoseAt(s.Length, stage).Hidden);
                Assert.Less(Vector2.Distance(stage.Home, s.PoseAt(end, stage).Position), 12f, id + " short");
            }
        }

        [Test]
        public void AllPicturesAndClipsExist([ValueSource(nameof(Ids))] string id)
        {
            RemixShow s = RemixShows.Find(id);
            VfxLibrary library = VfxLibrary.Load();
            foreach (ShowCue c in s.Cues) if (c.Kind == ShowCueKind.Effect) Assert.IsNotNull(library.Find(c.Name), c.Name);
            Assert.IsNotNull(library.Find(Vfx.ReadyBurst));
            foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:SpriteAnimSet", new[] { "Assets/Art/Characters" }))
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                if (!path.Contains("/funky")) continue;
                var set = UnityEditor.AssetDatabase.LoadAssetAtPath<SpriteAnimSet>(path);
                foreach (ShowMove m in s.Moves) Assert.IsNotNull(set.Find(m.Clip), path + " " + m.Clip);
            }
        }

        [Test]
        public void EverySoundIsNamedOnceAndListedInTheDocument()
        {
            string table = System.IO.File.ReadAllText("Docs/Production/24-remix-performances.md");
            foreach (RemixShow s in RemixShows.All)
            {
                var names = s.Cues.Where(c => c.Kind == ShowCueKind.Sound).Select(c => c.Name).ToList();
                Assert.GreaterOrEqual(names.Count, 4, s.Id);
                foreach (string name in names) StringAssert.Contains("`" + name + "`", table);
            }
        }

        [Test]
        public void TheMeterGlowsFromNinetyPercentAndStronglyWhenFull()
        {
            float near = 0f, least = 1f;
            for (float t = 0f; t < 3f; t += 0.02f)
            {
                Assert.AreEqual(0f, MeterGlow.StrengthAt(0.89f, t, false));
                Assert.Greater(MeterGlow.StrengthAt(0.9f, t, false), 0f);
                near = Mathf.Max(near, MeterGlow.StrengthAt(0.95f, t, false));
                least = Mathf.Min(least, MeterGlow.StrengthAt(1f, t, false));
            }
            Assert.GreaterOrEqual(least, near, "full is never weaker than nearly full");
            Assert.AreEqual(MeterGlow.StrengthAt(1f, 0f, true), MeterGlow.StrengthAt(1f, 0.3f, true), "calm does not pulse");
        }
    }
}
