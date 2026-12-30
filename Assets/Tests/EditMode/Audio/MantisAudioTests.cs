using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Everything Mainstream Mantis and the tutorial ask for is in the library, and what has to be always the same is.</summary>
    public class MantisAudioTests
    {
        private AudioLibrary library;

        [OneTimeSetUp]
        public void Load() => library = Resources.Load<AudioLibrary>(AudioLibrary.ResourcePath);

        private AudioEntry Has(string id)
        {
            Assert.IsTrue(library.TryGet(id, out AudioEntry e), id);
            Assert.IsTrue(e.clips.Length > 0 && e.clips.All(c => c != null), id);
            return e;
        }

        [Test]
        public void EveryAttackOfHisHasASound()
        {
            var d = ScriptableObject.CreateInstance<BossDefinition>();
            try
            {
                MainstreamMantisContent.Fill(d);
                string voice = AudioRoutes.BossVoice(d.id);
                Assert.AreEqual("mantis", voice);
                foreach (BossAttackDefinition a in d.attacks)
                {
                    Has(AudioRoutes.Telegraph(voice, a.id, null));
                    for (int i = 0; i < a.windows.Count; i++) Has(AudioRoutes.BossSwing(voice, a.id, i));
                }
                foreach (string landing in new[] { MainstreamMantisBoss.PounceLanding, MainstreamMantisBoss.FinalLanding, MainstreamMantisBoss.CoverHawk + "_land" }) Has(AudioRoutes.Telegraph(voice, landing, null));
            }
            finally { Object.DestroyImmediate(d); }
        }

        [Test]
        public void EveryBeatOfACoverIsTheBlowOfThatCover()
        {
            foreach (string cover in MainstreamMantisBoss.SideA.Concat(MainstreamMantisBoss.SideB))
            {
                string id = AudioRoutes.MantisHazard(BossHazardKind.WaveLow, cover + "_wavelow");
                Assert.AreEqual("sfx.mantis." + cover + ".impact", id);
                AudioEntry e = Has(id);
                Assert.AreEqual(0f, e.pitchVariation, id);
                Assert.Greater(e.minInterval, 0.1f, id + ": a volley is one blow");
                float[] beats = MainstreamMantisBoss.Beats(cover);
                for (int i = 1; i < beats.Length; i++) Assert.Less(e.minInterval, beats[i] - beats[i - 1], id + ": every beat is heard");
            }
            Has(AudioRoutes.MantisHazard(BossHazardKind.Print, "fine_print_print"));
            Has(AudioRoutes.MantisHazard(BossHazardKind.Claw, "exclusive_deal_claw"));
            Assert.AreEqual("sfx.mantis.claw", AudioRoutes.MantisHazard(BossHazardKind.Claw, "final_cut_claw"));
            Assert.AreEqual("sfx.mantis.claw", AudioRoutes.BossSwing("mantis", MainstreamMantisBoss.FinalCut, 2));
            Assert.AreEqual("sfx.mantis.final_cut.impact", AudioRoutes.BossSwing("mantis", MainstreamMantisBoss.FinalCut, 3));
            Assert.IsNull(AudioRoutes.MantisHazard(BossHazardKind.Contract, "exclusive_deal_contract"));
            Has(AudioRoutes.MantisWarning(BossHazardKind.Print));
            Has(AudioRoutes.MantisWarning(BossHazardKind.Contract));
        }

        [TestCase("sfx.mantis.glint")]
        [TestCase("sfx.mantis.applause")]
        public void TheGlintAndTheApplauseNeverChange(string id)
        {
            AudioEntry e = Has(id);
            Assert.AreEqual(1, e.clips.Length);
            Assert.AreEqual(0f, e.pitchVariation);
        }

        [Test]
        public void TheGlintIsOverBeforeTheBlow() => Assert.LessOrEqual(Has("sfx.mantis.glint").clips[0].length, MainstreamMantisBoss.Glint);

        [Test]
        public void TheRestOfTheShowIsThere()
        {
            foreach (string name in new[] { "record_flip", "bow", "applause", "act_change", "suit_tear", "wings", "contract", "contract_tear", "press_warn", "press_slam", "belt", "chart_up", "chart_down", "throne_hit", "defeat", "record_break", "crash", "mark" }) Has("sfx.mantis." + name);
            Assert.IsTrue(Has("sfx.mantis.belt").loop);
            Has(AudioRoutes.Dialogue("mantis"));
            Has(AudioRoutes.Showcase(BossIds.MainstreamMantis));
            foreach (string name in new[] { "tape_play", "tape_stop", "tape_rewind", "track_done", "tick", "mallet_warn", "mallet_hit", "chain", "settle", "cheer" }) Has(AudioRoutes.Tutorial(name));
        }

        [Test]
        public void HisRemixesAndHisGoldRecordHaveSounds()
        {
            foreach (string move in new[] { "sign_here", "fine_print", "leaf_sway", "swarm", "final_cut" }) Assert.IsNotNull(Has(AudioRoutes.Remix(AudioRoutes.MantisRemixPrefix + move)));
            Assert.AreEqual("sfx.remix.mantis.tech_stand_still", Has(AudioRoutes.Remix(AudioRoutes.StandStill)).id);
            Has("sfx.remix.mantis.special");
            Has("sfx.remix.mantis.special_hit");
            foreach (string what in new[] { "throw", "hit", "bounce", "burst", "caught" }) Has(AudioRoutes.Hand(AudioRoutes.GoldRecord, what));
        }

        [Test]
        public void HisRemixesSoundFromTheStartOfTheMove()
        {
            foreach (string move in MoveIds.Mantis) Assert.IsTrue(AudioRoutes.StartsWithTheMove(move), move);
            foreach (string move in MoveIds.True) Assert.IsFalse(AudioRoutes.StartsWithTheMove(move), move);
            Assert.AreEqual("sfx.remix.mantis.tech_stand_still_strike", Has(AudioRoutes.Remix(MoveTechIds.StandStill) + "_strike").id);
        }

        [Test]
        public void OnlyTheAddedBeatOfTheTrueStyleAnswers()
        {
            var heard = new HashSet<string>();
            foreach (string id in MoveIds.True)
            {
                var move = UnityEngine.ScriptableObject.CreateInstance<MoveDefinition>();
                Assert.IsTrue(RemixMoves.Fill(move, id), id);
                int last = move.hits.Count - 1;
                for (int blow = 0; blow < last; blow++) Assert.IsNull(AudioRoutes.TrueBeat(id, blow), id + " " + blow);
                Assert.IsTrue(heard.Add(Has(AudioRoutes.TrueBeat(id, last)).id), id);
                UnityEngine.Object.DestroyImmediate(move);
            }
            foreach (string id in MoveIds.Starting) for (int blow = 0; blow < 5; blow++) Assert.IsNull(AudioRoutes.TrueBeat(id, blow), id);
        }

        [Test]
        public void AFarPressIsQuieterButStillThere()
        {
            Assert.AreEqual(1f, AudioRoutes.PressLoudness(0f), 0.001f);
            Assert.Greater(AudioRoutes.PressLoudness(6f), AudioRoutes.PressLoudness(12f));
            Assert.AreEqual(0.25f, AudioRoutes.PressLoudness(16f), 0.001f);
            Assert.AreEqual(0.25f, AudioRoutes.PressLoudness(100f), 0.001f);
            Assert.AreEqual(3, Has("sfx.mantis.press_slam").maxSimultaneous);
        }

        [Test]
        public void EveryActHasASongOfItsOwn()
        {
            var heard = new HashSet<string>();
            for (int act = 1; act <= MainstreamMantisBoss.FinaleAct; act++)
            {
                AudioEntry e = Has(AudioRoutes.ActMusic(BossIds.MainstreamMantis, act));
                Assert.IsTrue(e.loop, e.id);
                Assert.IsTrue(heard.Add(e.id), e.id + " is heard in two acts");
            }
            Assert.AreEqual("music.main.lounge", Has(AudioRoutes.SceneMusic("Main")).id);
            Assert.AreEqual(AudioRoutes.TutorialMusic, Has(AudioRoutes.SceneMusic("Tutorial")).id);
        }

        [Test]
        public void TheCreditsPlayOnce() => Assert.IsFalse(Has(AudioRoutes.CreditsMusic).loop);
    }
}
