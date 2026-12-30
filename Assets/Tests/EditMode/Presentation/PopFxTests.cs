using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Electro Pop Flamingo's pictures and warnings, read from the list the forge writes.</summary>
    public class PopFxTests
    {
        [Serializable] private class Sheet { public List<Picture> effects = new List<Picture>(); }
        [Serializable] private class Picture { public string name, file; public int frames, frameWidth, frameHeight, pivotX, pivotY; public float fps; public bool loop; }

        private const string VfxFolder = "Assets/Art/VFX/";

        private static readonly string[] Loops = { Vfx.PopStepMark, Vfx.PopSpin, Vfx.PopDazzle, Vfx.PopSpotlight, Vfx.StarSpinLoop, Vfx.SpotlightAura, "hand_glow_sticks" };

        private static readonly string[] Once =
        {
            Vfx.MarkFlamingo, Vfx.HitPop, Vfx.PopRibbonLow, Vfx.PopRibbonHigh, Vfx.PopRing, Vfx.PopRayFlash, Vfx.PopHoloBreak, Vfx.PopCopyOut, Vfx.PopCheer, Vfx.PopMiss, Vfx.PopCascade, Vfx.PopNova, Vfx.PopCameraFlash,
            Vfx.PopPoseRing, Vfx.PopPoseOk, Vfx.SpotKick, Vfx.RibbonA, Vfx.RibbonB, Vfx.RibbonC, Vfx.RibbonTail, Vfx.GlitterRing, Vfx.GlitterGo, Vfx.StarSpinHit, Vfx.NovaLand, Vfx.NovaStars, Vfx.SpotOut, Vfx.SpotIn,
            Vfx.GlowFan, Vfx.GlowPop
        };

        private static Picture Find(string name) => JsonUtility.FromJson<Sheet>(File.ReadAllText(VfxFolder + "vfx.json")).effects.Find(e => e.name == name);

        [Test]
        public void EveryEffectExistsAndLoopsOnlyWhereItStays()
        {
            foreach (string name in Loops.Concat(Once))
            {
                Picture p = Find(name);
                Assert.IsNotNull(p, name);
                Assert.AreEqual(Loops.Contains(name), p.loop, name);
                Assert.IsTrue(File.Exists(VfxFolder + p.file), name);
                Assert.That(p.pivotX, Is.InRange(0, p.frameWidth), name);
                Assert.That(p.pivotY, Is.InRange(0, p.frameHeight), name);
            }
        }

        [Test]
        public void TheRingClosesExactlyWithTheFlash()
        {
            Picture p = Find(Vfx.PopPoseRing);
            Assert.AreEqual(PresentationRoot.PoseRingSeconds, p.frames / p.fps, 0.001f);
            Assert.AreEqual(0, PresentationRoot.PoseRingStart(0.6f));
            Assert.AreEqual(6, PresentationRoot.PoseRingStart(0.3f));
            Assert.AreEqual(0, PresentationRoot.PoseRingStart(2f));
            Assert.Less(PresentationRoot.PoseRingStart(0f), p.frames);
        }

        [Test]
        public void EveryAttackOfHersIsAnnounced()
        {
            var made = new GameObject("Telegraphs");
            List<TelegraphEntry> table = made.AddComponent<TelegraphFx>().table;
            foreach (string id in new[]
            {
                ElectroPopFlamingoBoss.SpotlightStep, ElectroPopFlamingoBoss.FlashDance, ElectroPopFlamingoBoss.GlitterBurst, ElectroPopFlamingoBoss.PrismFan, ElectroPopFlamingoBoss.StarSpin, ElectroPopFlamingoBoss.FollowSpot,
                ElectroPopFlamingoBoss.Copycat, ElectroPopFlamingoBoss.Searchlights, ElectroPopFlamingoBoss.StarlightCascade, ElectroPopFlamingoBoss.SupernovaFinale, ElectroPopFlamingoBoss.NovaLanding, ElectroPopFlamingoBoss.Paparazzi
            }) Assert.AreEqual(1, table.Count(e => e.attackId == id), id);
            Assert.AreEqual(TelegraphShape.Landing, table.Find(e => e.attackId == ElectroPopFlamingoBoss.NovaLanding).shape);
            UnityEngine.Object.DestroyImmediate(made);
        }

        [Test]
        public void HerMovesCarryHerMark()
        {
            foreach (string id in MoveIds.Flamingo.Concat(new[] { MoveTechIds.SpotlightStep }))
            {
                Assert.IsNotNull(MoveStyles.For(id), id);
                Assert.AreEqual(Vfx.MarkFlamingo, MoveStyles.MarkOf(id), id);
                Assert.AreEqual(Vfx.HitPop, MoveStyles.For(id).HitStar, id);
            }
            Assert.AreEqual(Vfx.GlowPop, OffHandFx.Hit(OffHands.GlowSticks));
            Assert.AreEqual(Vfx.HandHit, OffHandFx.Hit(OffHands.GuitarPick));
        }
    }
}
