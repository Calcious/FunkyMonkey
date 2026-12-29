using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Emo Owl's pictures and warnings, read from the lists the forges write.</summary>
    public class EmoOwlFxTests
    {
        [Serializable] private class Sheet { public List<Picture> effects = new List<Picture>(); }
        [Serializable] private class Picture { public string name, file; public int frames, frameWidth, frameHeight, pivotX, pivotY; public float fps; public bool loop; }

        private const string VfxFolder = "Assets/Art/VFX/", AtlasMap = "Assets/Art/UI/Resources/UI/ui_atlas_map.txt";

        private static readonly string[] Loops = { Vfx.OwlHold, Vfx.OwlEyes, Vfx.WaltzPartner, Vfx.GlideShadow, Vfx.LongPauseAura };

        private static readonly string[] Once =
        {
            Vfx.MarkEmoOwl, Vfx.HitOwl, Vfx.OwlGlint, Vfx.SilenceBroken, Vfx.WingCut, Vfx.FeatherFall, Vfx.FeatherLand, Vfx.LamentRingSmall, Vfx.LamentRing, Vfx.LamentRingBig, Vfx.WaltzCut, Vfx.GoodbyeX, Vfx.SongLand,
            Vfx.BellWave, Vfx.BellDull, Vfx.MothDust, Vfx.CandleOut, Vfx.OwlFeathers, Vfx.LateCut, Vfx.QuillDrop, Vfx.LamentSmall, Vfx.LamentMid, Vfx.LamentBig, Vfx.WaltzA, Vfx.WaltzB, Vfx.GoodbyeCut, Vfx.GoodbyeLate,
            Vfx.GlideOut, Vfx.QuillTurn, Vfx.BinBlowout
        };

        private static Picture Find(string name) => JsonUtility.FromJson<Sheet>(File.ReadAllText(VfxFolder + "vfx.json")).effects.Find(e => e.name == name);

        [Test]
        public void EveryEffectExistsAndLoopsOnlyWhereItHangsOnSomebody()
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
        public void TheGlintLastsExactlyAsLongAsItIsAnnounced()
        {
            Picture p = Find(Vfx.OwlGlint);
            Assert.AreEqual(EmoOwlBoss.Glint, PresentationRoot.GlintSeconds, 0.001f);
            Assert.AreEqual(PresentationRoot.GlintSeconds, p.frames / p.fps, 0.001f);
            Assert.AreEqual(0, PresentationRoot.GlintStart(0.3f));
            Assert.AreEqual(3, PresentationRoot.GlintStart(0.2f));
            Assert.AreEqual(0, PresentationRoot.GlintStart(1f));
            Assert.Less(PresentationRoot.GlintStart(0f), p.frames);
        }

        [Test]
        public void NothingIsDrawnOverTheGlint()
        {
            foreach (int order in new[] { FxOrder.Night, FxOrder.Slash, FxOrder.Spark, FxOrder.Eyes, FxOrder.ScreenEdge, FxOrder.Telegraph, FxOrder.Glint }) Assert.Greater(FxOrder.Signal, order);
            Assert.Greater(FxOrder.Eyes, FxOrder.Night);
            Assert.Greater(FxOrder.Telegraph, FxOrder.Night);
            Assert.Less(FxOrder.Dim, FxOrder.Behind);
        }

        /// <summary>His warnings include a hidden pause. A mark that fills would give it away.</summary>
        [Test]
        public void OnlyHisLandingsAreMarkedOnTheFloor()
        {
            var made = new GameObject("Telegraphs");
            List<TelegraphEntry> table = made.AddComponent<TelegraphFx>().table;
            var definition = ScriptableObject.CreateInstance<BossDefinition>();
            EmoOwlContent.Fill(definition);
            EmoOwlContent.Learn(definition, BossGrowth.Ability);
            foreach (BossAttackDefinition attack in definition.attacks)
            {
                TelegraphEntry entry = table.Find(e => e.attackId == attack.id);
                Assert.IsNotNull(entry, attack.id);
                Assert.AreEqual(TelegraphShape.Glint, entry.shape, attack.id);
            }
            foreach (var (landing, attack, window) in new[] { (EmoOwlBoss.FeatherLanding, EmoOwlBoss.FallingFeather, 0), (EmoOwlBoss.SongLanding, EmoOwlBoss.LastSong, 3) })
            {
                TelegraphEntry entry = table.Find(e => e.attackId == landing);
                Assert.IsNotNull(entry, landing);
                Assert.AreEqual(TelegraphShape.Landing, entry.shape, landing);
                Assert.AreEqual(definition.FindAttack(attack).windows[window].size.x, entry.width, 0.01f, landing);
            }
            UnityEngine.Object.DestroyImmediate(definition);
            UnityEngine.Object.DestroyImmediate(made);
        }

        [Test]
        public void HisRingsAreAsWideAsTheyHit()
        {
            var definition = ScriptableObject.CreateInstance<BossDefinition>();
            EmoOwlContent.Fill(definition);
            List<BossHitWindow> hits = definition.FindAttack(EmoOwlBoss.MoonlitLament).windows;
            string[] rings = { Vfx.LamentRingSmall, Vfx.LamentRing, Vfx.LamentRingBig };
            Assert.AreEqual(rings.Length, hits.Count);
            for (int i = 0; i < rings.Length; i++) Assert.AreEqual(hits[i].size.x, Find(rings[i]).frameWidth / PixelMath.PixelsPerUnit, 0.75f, rings[i]);
            UnityEngine.Object.DestroyImmediate(definition);
        }

        [Test]
        public void NightLeavesACircleOfLight()
        {
            Assert.AreEqual(0f, NightFx.DarkAt(0f));
            Assert.AreEqual(0f, NightFx.DarkAt(NightFx.Radius));
            Assert.AreEqual(1f, NightFx.DarkAt(NightFx.Edge));
            Assert.Less(NightFx.DarkAt(NightFx.Radius + 0.2f), 1f);
        }

        [Test]
        public void HisMovesCarryHisMark()
        {
            foreach (string id in new[] { MoveIds.SilentWingRemix, MoveIds.FallingFeatherRemix, MoveIds.MoonlitLamentRemix, MoveIds.MidnightWaltzRemix, MoveIds.FinalGoodbyeRemix, MoveTechIds.ShadowGlide })
            {
                Assert.IsNotNull(MoveStyles.For(id), id);
                Assert.AreEqual(Vfx.MarkEmoOwl, MoveStyles.MarkOf(id), id);
                Assert.AreEqual(Vfx.HitOwl, MoveStyles.For(id).HitStar, id);
            }
            Assert.AreEqual(Vfx.QuillTurn, OffHandFx.Burst(OffHands.RavenQuill));
        }

        [Test]
        public void MenusHaveAllHisPictures()
        {
            var names = new HashSet<string>(File.ReadAllLines(AtlasMap).Select(line => line.Split(' ')[0]));
            foreach (string name in new[] { "tech_glide", "hand_raven_quill", "hand_raven_quill_16", "remix_owl", "remix_owl_16", "robe_nocturne", "icon_emo_15", "icon_emo_32", "icon_emo_48", "icon_emo_96" })
                Assert.IsTrue(names.Contains(name), name);
        }
    }
}
