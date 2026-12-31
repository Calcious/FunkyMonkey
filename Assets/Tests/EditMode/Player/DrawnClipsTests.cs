using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace FunkyMonkey.Tests
{
    /// <summary>With the blade out it must never jump into the sheath for a moment because a clip has no twin.</summary>
    public class DrawnClipsTests
    {
        /// <summary>Agreed: these put the blade away, or never show it, although it was out.</summary>
        private static readonly string[] MaySheathe = { "remix_laser_draw", "remix_anarchy", "wall_hang", "wall_slide", "wall_jump", "wall_throw" };
        /// <summary>Agreed: after these the blade is in its sheath.</summary>
        private static readonly string[] EndInTheSheath = { "execution", "remix_laser_draw", "remix_silent_wing", "remix_final_goodbye" };

        private static IEnumerable<string> Moves()
        {
            MoveLibrary library = MoveLibrary.CreateStarting();
            string[] clips = library.moves.Select(m => m.clip).Distinct().ToArray();
            foreach (MoveDefinition move in library.moves) UnityEngine.Object.DestroyImmediate(move);
            UnityEngine.Object.DestroyImmediate(library);
            return clips;
        }

        /// <summary>Everything he can show while a duel goes on.</summary>
        private static IEnumerable<string> InADuel() => new[]
        {
            "idle", "run", "jump", "air_jump", "fall", "land", "hurt", "dizzy", "death", "heal", "throw", "throw_air", "wall_hang", "wall_slide", "wall_jump", "wall_throw",
            new DodgeTech().Clip, new IronGuardTech().Clip, new PhaseShiftTech().Clip, new ShoulderRushTech().Clip, new BassLeapTech().Clip, new ParryTech().Clip, ParryTech.SuccessClip,
            new ScurryTech().Clip, new ShadowGlideTech().Clip, new SpotlightStepTech().Clip, new StandStillTech().Clip, StandStillTech.StrikeClip
        }.Concat(Moves());

        private static KatanaPose?[] Poses(string clip) => KatanaFrames.Load().Poses(clip);
        private static bool Bare(KatanaPose? p) => p.HasValue && !p.Value.Sheathed;

        /// <summary>A sheathed picture before the last one with the blade out, or no blade at all. A picture without any sword, as in the light of Phase Shift, does not count.</summary>
        private static bool Sheathes(KatanaPose?[] poses)
        {
            int last = System.Array.FindLastIndex(poses, Bare);
            return poses.Take(last < 0 ? poses.Length : last).Any(p => p.HasValue && p.Value.Sheathed);
        }

        [Test]
        public void NoClipOfADuelSheathesTheBladeWithoutATwin()
        {
            var bad = new List<string>();
            foreach (string clip in InADuel().Distinct())
            {
                KatanaPose?[] usual = Poses(clip), twin = Poses(clip + PlayerController.DrawnClip);
                Assert.IsNotNull(usual, clip);
                // Execution is a cut from the sheath: its twin puts the blade there first
                bool jumps = clip == "execution" ? twin == null || !Bare(twin[0]) : Sheathes(twin ?? usual);
                if (jumps && !MaySheathe.Contains(clip)) bad.Add(clip);
            }
            Assert.IsEmpty(bad, "these need a twin with the blade out: " + string.Join(", ", bad));
        }

        [Test]
        public void OnlyTheAgreedMovesEndInTheSheath()
        {
            foreach (string clip in Moves())
            {
                KatanaPose?[] poses = Poses(clip + PlayerController.DrawnClip) ?? Poses(clip);
                bool ends = poses.Any(Bare) && !Bare(poses.Last());
                Assert.AreEqual(EndInTheSheath.Contains(clip), ends, clip);
            }
        }

        [Test]
        public void ATwinLastsAsLongAsTheUsualClip()
        {
            SpriteAnimSet set = OutfitLibrary.Load().Find(OutfitIds.Classic);
            foreach (SpriteClip twin in set.clips.Where(c => c.name.EndsWith(PlayerController.DrawnClip)))
            {
                SpriteClip usual = set.Find(twin.name.Substring(0, twin.name.Length - PlayerController.DrawnClip.Length));
                Assert.IsNotNull(usual, twin.name);
                Assert.AreEqual(usual.frames.Length, twin.frames.Length, twin.name);
                Assert.AreEqual(usual.fps, twin.fps, twin.name);
                Assert.AreEqual(usual.loop, twin.loop, twin.name);
            }
        }
    }
}
