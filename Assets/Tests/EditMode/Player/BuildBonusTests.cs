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
        public void RulesNameEachOwnerOnce() => Assert.That(BuildBonuses.Rules.Select(r => r.Boss), Is.Unique);

        [Test]
        public void WordsShowTheTotals()
        {
            List<BonusLine> lines = BonusText.Lines(Mix(3));
            Assert.AreEqual(2, lines.Count);
            Assert.AreEqual("2% critical chance", lines[0].First);
            Assert.AreEqual("15% less damage from bosses", lines[1].First);
            Assert.AreEqual("30% less from fire and traps", lines[1].Second);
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
