using System.Collections.Generic;
using System.Linq;
using FunkyMonkey.UI;
using NUnit.Framework;

namespace FunkyMonkey.Tests
{
    public class BuildBonusTests
    {
        private static string[] Mix(int goat) => Enumerable.Range(0, 5).Select(i => i < goat ? MoveIds.MetalGoat[i] : MoveIds.Starting[i]).ToArray();

        [Test]
        public void EveryMixGivesItsShare([Range(0, 5)] int goat)
        {
            string[] moves = Mix(goat);
            float solo = goat % 5 == 0 ? BuildConfigs.SoloActOwnBonus : 1f;   // five from one character
            Assert.AreEqual((5 - goat) * solo, BuildBonuses.Total(moves, BonusStat.CriticalChance), 1e-3f);
            Assert.AreEqual(goat * 5 * solo, BuildBonuses.Total(moves, BonusStat.BossDamage), 1e-3f);
            Assert.AreEqual(goat * 10 * solo, BuildBonuses.Total(moves, BonusStat.StageDamage), 1e-3f);
        }

        [Test]
        public void HawkMovesMakeEachStepOfTheComboFaster()
        {
            int full = BuildBonuses.Total(MoveIds.SynthHawk, BonusStat.AttackSpeed);
            Assert.AreEqual(0, BuildBonuses.Total(MoveIds.SynthHawk, BonusStat.TechRecharge), "set aside for now");
            float last = 1f;
            for (ComboSlot step = ComboSlot.Opener; step <= ComboSlot.Closer; step++)
            {
                float speed = BuildBonuses.SpeedAt(full, step);
                Assert.Greater(speed, last);
                last = speed;
            }
            Assert.AreEqual(1.6f, last, 1e-4f);
            Assert.AreEqual(1f, BuildBonuses.SpeedAt(0, ComboSlot.Closer));
            Assert.AreEqual("Closer: 60% faster", BonusText.Lines(MoveIds.SynthHawk)[0].Second);
        }

        [Test]
        public void CrowAndPeacockMovesAddTheirShare()
        {
            Assert.AreEqual(12, BuildBonuses.Total(MoveIds.KurtCrowbain, BonusStat.Echo));
            Assert.AreEqual(6, BuildBonuses.Total(MoveIds.BassPeacock, BonusStat.Showtime));
            Assert.AreEqual("12% chance to echo", BonusText.Lines(MoveIds.KurtCrowbain)[0].First);
            BonusLine show = BonusText.Lines(MoveIds.BassPeacock)[0];
            Assert.AreEqual("6% more damage a second", show.First);
            Assert.AreEqual("Without being hit, up to 30%", show.Second);
            Assert.AreEqual(48, BuildBonuses.Total(MoveIds.McBamboo, BonusStat.Stagger));
            Assert.AreEqual("48% more stagger", BonusText.Lines(MoveIds.McBamboo)[0].First);
            Assert.AreEqual("Up to 30% more damage", BonusText.Lines(MoveIds.PunkRat)[0].First);
            Assert.AreEqual(72, BuildBonuses.Total(MoveIds.EmoOwl, BonusStat.LastWords));
            StringAssert.Contains("72%", BonusText.Lines(MoveIds.EmoOwl)[0].First);
            Assert.AreEqual(12, BuildBonuses.Total(new[] { MoveIds.SilentWingRemix, MoveIds.Rake, MoveIds.BananaBoogie, MoveIds.FunkyCyclone, MoveIds.Execution }, BonusStat.LastWords));
            Assert.AreEqual(24, BuildBonuses.Total(MoveIds.Flamingo, BonusStat.Spotlight));
            StringAssert.Contains("24%", BonusText.Lines(MoveIds.Flamingo)[0].First);
        }

        [Test]
        public void TheUnderdogHitsHarderTheLessHealthIsLeft()
        {
            int all = BuildBonuses.Total(MoveIds.PunkRat, BonusStat.Underdog);
            Assert.AreEqual(30, all);
            Assert.AreEqual(0f, BuildBonuses.UnderdogAt(all, 1f));
            Assert.AreEqual(15f, BuildBonuses.UnderdogAt(all, 0.625f), 0.01f);
            Assert.AreEqual(30f, BuildBonuses.UnderdogAt(all, 0.25f), 0.01f);
            Assert.AreEqual(30f, BuildBonuses.UnderdogAt(all, 0.01f), 0.01f);
        }

        [Test]
        public void RulesNameEachOwnerOnce() => Assert.That(BuildBonuses.Rules.Select(r => r.Boss), Is.Unique);

        [Test]
        public void WordsShowTheTotals()
        {
            List<BonusLine> lines = BonusText.Lines(Mix(3));
            Assert.AreEqual(2, lines.Count);
            Assert.AreEqual("2% critical chance", lines[0].First);
            Assert.AreEqual("Take 15% less from bosses", lines[1].First);
            Assert.AreEqual("Fire and traps: 30% less", lines[1].Second);
            Assert.IsFalse(lines.Any(l => l.Changed));
        }

        [Test]
        public void PreviewMarksWhatChangesAndKeepsAnOwnerThatDropsOut()
        {
            List<BonusLine> lines = BonusText.Lines(Mix(1), Mix(0));
            Assert.AreEqual(2, lines.Count);
            Assert.AreEqual("6% critical chance", lines[0].First);
            Assert.AreEqual(0, lines[1].Moves);
            Assert.IsTrue(lines.All(l => l.Changed));
        }
    }
}
