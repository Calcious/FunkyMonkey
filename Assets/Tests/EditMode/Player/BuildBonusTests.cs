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
            Assert.AreEqual(5 - goat, BuildBonuses.Total(moves, BonusStat.CriticalChance));
            Assert.AreEqual(goat * 5, BuildBonuses.Total(moves, BonusStat.BossDamage));
            Assert.AreEqual(goat * 10, BuildBonuses.Total(moves, BonusStat.StageDamage));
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
            Assert.AreEqual(1.5f, last, 1e-4f);
            Assert.AreEqual(1f, BuildBonuses.SpeedAt(0, ComboSlot.Closer));
            Assert.AreEqual("Closer: 50% faster", BonusText.Lines(MoveIds.SynthHawk)[0].Second);
        }

        [Test]
        public void CrowAndPeacockMovesAddTheirShare()
        {
            Assert.AreEqual(10, BuildBonuses.Total(MoveIds.KurtCrowbain, BonusStat.Echo));
            Assert.AreEqual(5, BuildBonuses.Total(MoveIds.BassPeacock, BonusStat.Showtime));
            Assert.AreEqual("10% chance to echo", BonusText.Lines(MoveIds.KurtCrowbain)[0].First);
            BonusLine show = BonusText.Lines(MoveIds.BassPeacock)[0];
            Assert.AreEqual("5% damage a second", show.First);
            Assert.AreEqual("Without being hit, to 25%", show.Second);
            Assert.AreEqual(40, BuildBonuses.Total(MoveIds.McBamboo, BonusStat.Stagger));
            Assert.AreEqual("40% more stagger", BonusText.Lines(MoveIds.McBamboo)[0].First);
        }

        [Test]
        public void RulesNameEachOwnerOnce() => Assert.That(BuildBonuses.Rules.Select(r => r.Boss), Is.Unique);

        [Test]
        public void WordsShowTheTotals()
        {
            List<BonusLine> lines = BonusText.Lines(Mix(3));
            Assert.AreEqual(2, lines.Count);
            Assert.AreEqual("2% critical chance", lines[0].First);
            Assert.AreEqual("Bosses hurt 15% less", lines[1].First);
            Assert.AreEqual("Fire and traps 30% less", lines[1].Second);
            Assert.IsFalse(lines.Any(l => l.Changed));
        }

        [Test]
        public void PreviewMarksWhatChangesAndKeepsAnOwnerThatDropsOut()
        {
            List<BonusLine> lines = BonusText.Lines(Mix(1), Mix(0));
            Assert.AreEqual(2, lines.Count);
            Assert.AreEqual("5% critical chance", lines[0].First);
            Assert.AreEqual(0, lines[1].Moves);
            Assert.IsTrue(lines.All(l => l.Changed));
        }
    }
}
