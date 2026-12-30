using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    public class OffHandAudioTests
    {
        private static readonly string[] Kinds = { "throw", "hit", "burst", "bounce", "caught" };

        private static HashSet<string> RenderedIds() => new HashSet<string>(
            Directory.GetFiles(Path.Combine(Application.dataPath, "Audio/Sfx"), "*.wav").Select(f => Regex.Replace(Path.GetFileNameWithoutExtension(f), @"_\d+$", "")));

        [Test]
        public void EveryOffHandIsHeardWhenThrownAndWhenItHits()
        {
            HashSet<string> ids = RenderedIds();
            foreach (OffHand hand in OffHands.All)
                foreach (string what in new[] { "throw", "hit" })
                {
                    Assert.AreEqual("sfx.hand." + hand.Art + "." + what, AudioRoutes.Hand(hand.Id, what));
                    Assert.That(ids, Does.Contain(AudioRoutes.Hand(hand.Id, what)));
                }
        }

        [Test]
        public void EverySoundAnOffHandClaimsExistsAndNoneIsLeftOver()
        {
            string[] claimed = OffHands.All.Select(h => h.Id).Append(AudioRoutes.GoldRecord).Distinct().SelectMany(h => Kinds.Select(k => AudioRoutes.Hand(h, k))).Where(id => id != null)
                .Concat(new[] { AudioRoutes.HandDenied, AudioRoutes.HandCharge }).ToArray();
            Assert.That(RenderedIds().Where(id => id.StartsWith("sfx.hand.")), Is.EquivalentTo(claimed));
        }

        [TestCase(OffHands.GuitarPick, "burst", true)]
        [TestCase(OffHands.MirrorBall, "burst", true)]
        [TestCase(OffHands.CherryBomb, "burst", true)]
        [TestCase(OffHands.LaserDisc, "bounce", true)]
        [TestCase(OffHands.Dubplate, "caught", true)]
        [TestCase(OffHands.Kunai, "bounce", true)]      // the end of a flight is reported as a bounce, too
        [TestCase(OffHands.Cowbell, "bounce", true)]
        [TestCase(OffHands.RavenQuill, "burst", true)]    // it has made up its mind
        [TestCase(OffHands.RavenQuill, "bounce", true)]
        [TestCase(OffHands.GlowSticks, "bounce", true)]
        [TestCase(OffHands.GlowSticks, "burst", false)]
        [TestCase(OffHands.RavenQuill, "caught", false)]
        [TestCase(OffHands.CherryBomb, "bounce", false)]
        [TestCase("hand.unknown", "throw", false)]
        [TestCase(null, "hit", false)]
        public void OnlyTheRightOffHandsHaveMoreToSay(string hand, string what, bool heard) => Assert.AreEqual(heard, AudioRoutes.Hand(hand, what) != null);

        [Test]
        public void WallsAndGrownBossesHaveSounds()
        {
            HashSet<string> ids = RenderedIds();
            foreach (string id in new[] { AudioRoutes.WallGrab, AudioRoutes.WallSlide, AudioRoutes.WallJump, AudioRoutes.BossGrown, AudioRoutes.BossEchoed }) Assert.That(ids, Does.Contain(id));
        }

        [Test]
        public void EveryNewAbilityIsAnnouncedAndHeard()
        {
            HashSet<string> ids = RenderedIds();
            foreach (var (boss, attack) in new[]
            {
                (BossIds.MetalGoat, MetalGoatBoss.WallOfDeath), (BossIds.SynthHawk, SynthHawkBoss.Hologram), (BossIds.KurtCrowbain, KurtCrowbainBoss.Static),
                (BossIds.BassPeacock, BassPeacockBoss.PlumeHalo), (BossIds.McBamboo, McBambooBoss.DoubleTime), (BossIds.PunkRat, PunkRatBoss.SmokeOut), (BossIds.EmoOwl, EmoOwlBoss.NightTerror), (BossIds.ElectroPopFlamingo, ElectroPopFlamingoBoss.Paparazzi)
            })
                foreach (bool telegraph in new[] { true, false }) Assert.That(ids, Does.Contain(AudioRoutes.BossAttack(AudioRoutes.BossVoice(boss), attack, telegraph)));
            Assert.That(ids, Does.Contain(AudioRoutes.BossSound("goat", "absorb")));
        }

        [Test]
        public void SmokeDoesNotFizzAndOnlyTheAnswerThumpsAgain()
        {
            HashSet<string> ids = RenderedIds();
            string smoke = AudioRoutes.HazardWarning("punk", BossHazardKind.Cracker, "smoke_out_cracker"), answer = AudioRoutes.HazardExtra("goat", BossHazardKind.Shockwave, MetalGoatBoss.HammerAnswer);
            Assert.AreEqual("sfx.punk.smoke", smoke);
            Assert.AreEqual("sfx.punk.fuse", AudioRoutes.HazardWarning("punk", BossHazardKind.Cracker, "cherry_bomb_cracker"));
            Assert.That(ids, Does.Contain(smoke));
            Assert.That(ids, Does.Contain(answer));
            Assert.IsNull(AudioRoutes.HazardExtra("goat", BossHazardKind.Shockwave, "forge_hammer_wave"));
            Assert.IsNull(AudioRoutes.HazardExtra("goat", BossHazardKind.Wave, null));
        }

        [Test]
        public void TheLeapOutOfTheSmokeIsAnnounced()
        {
            string leap = AudioRoutes.Telegraph("punk", PunkRatBoss.DiveLanding, PunkRatBoss.SmokeOut);
            Assert.AreEqual("sfx.punk.smoke_leap", leap);
            Assert.That(RenderedIds(), Does.Contain(leap));
            Assert.AreNotEqual(leap, AudioRoutes.Telegraph("punk", PunkRatBoss.DiveLanding, PunkRatBoss.DumpsterDive));
        }

        [Test]
        public void AChargeIsHeardOnceWhenItComesBackInAFight()
        {
            var ears = new HandEars();
            ears.Fight(true);
            ears.Charges(3);
            Assert.IsFalse(ears.TakeReturned(), "full at the start");
            ears.Charges(2);
            Assert.IsFalse(ears.TakeReturned(), "thrown");
            ears.Charges(2);
            Assert.IsFalse(ears.TakeReturned(), "only closer to the next one");
            ears.Charges(3);
            Assert.IsTrue(ears.TakeReturned());
            Assert.IsFalse(ears.TakeReturned(), "once");
        }

        [Test]
        public void RefillsAroundAFightAreSilent()
        {
            var ears = new HandEars();
            ears.Charges(1);
            ears.Charges(3);
            Assert.IsFalse(ears.TakeReturned(), "no fight");
            ears.Charges(1);
            ears.Fight(true);
            ears.Charges(3);
            Assert.IsFalse(ears.TakeReturned(), "filled as the fight begins");
            ears.Charges(2);
            ears.Fight(true);   // back from a phase transition
            ears.Charges(3);
            Assert.IsTrue(ears.TakeReturned(), "a new act is the same fight");
        }

        [Test]
        public void ACaughtRecordDoesNotTickAsWell()
        {
            var ears = new HandEars();
            ears.Fight(true);
            ears.Charges(0);
            ears.Charges(1);
            ears.Caught();
            Assert.IsFalse(ears.TakeReturned());
        }

        [Test]
        public void OnlyTheLateBlowOfThePickSwallowsItsHit()
        {
            var ears = new HandEars();
            Assert.IsFalse(ears.HitIsBurst(OffHands.GuitarPick, 10), "the first blow");
            ears.Burst(OffHands.GuitarPick, 100);
            Assert.IsTrue(ears.HitIsBurst(OffHands.GuitarPick, 100));
            Assert.IsFalse(ears.HitIsBurst(OffHands.GuitarPick, 101), "another pick, a frame later");
            ears.Burst(OffHands.MirrorBall, 200);
            Assert.IsFalse(ears.HitIsBurst(OffHands.MirrorBall, 200), "a pulse that hits sounds different from one that misses");
        }
    }
}
