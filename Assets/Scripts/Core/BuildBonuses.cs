using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    public enum BonusStat
    {
        CriticalChance, BossDamage, StageDamage, TechRecharge, AttackSpeed, Echo, Showtime, Stagger, Underdog, LastWords, Spotlight, Stillness,
        // Only katanas and outfits give these. StepSpeed is the same on every step; AttackSpeed builds up along the combo.
        StepSpeed, RemixGain, FlaskHeal, MoveSpeed, Poise, AirDamage, Lifesteal, Damage
    }

    /// <summary>What one owner's moves are worth. Boss is null for Funky's own. Percent is per equipped combo move.</summary>
    public sealed class BuildBonusRule
    {
        public readonly string Boss;
        public readonly (BonusStat stat, int percent)[] PerMove;
        public BuildBonusRule(string boss, params (BonusStat stat, int percent)[] perMove) { Boss = boss; PerMove = perMove; }
        public int Percent(BonusStat stat)
        {
            foreach (var (s, percent) in PerMove) if (s == stat) return percent;
            return 0;
        }
    }

    /// <summary>
    /// Rewards for the mix of moves in the combo. They are global: they apply whatever move is being used.
    /// One rule per boss; the Move Tech does not count. Engine-free, so the interface tools can read it.
    /// </summary>
    public static class BuildBonuses
    {
        public const float CriticalMultiplier = 2f;
        /// <summary>Showtime grows once a second without being hit, up to this many times.</summary>
        public const int ShowtimeSteps = 5;

        /// <summary>Numbers are provisional. A new boss needs one line here and its words in BonusText.</summary>
        public static readonly BuildBonusRule[] Rules =
        {
            new BuildBonusRule(null, (BonusStat.CriticalChance, 1)),
            new BuildBonusRule(BossIds.MetalGoat, (BonusStat.BossDamage, 5), (BonusStat.StageDamage, 10)),
            new BuildBonusRule(BossIds.SynthHawk, (BonusStat.AttackSpeed, 2)),
            new BuildBonusRule(BossIds.KurtCrowbain, (BonusStat.Echo, 2)),
            new BuildBonusRule(BossIds.BassPeacock, (BonusStat.Showtime, 1)),
            new BuildBonusRule(BossIds.McBamboo, (BonusStat.Stagger, 8)),
            new BuildBonusRule(BossIds.PunkRat, (BonusStat.Underdog, 5)),
            new BuildBonusRule(BossIds.EmoOwl, (BonusStat.LastWords, 12)),
            new BuildBonusRule(BossIds.ElectroPopFlamingo, (BonusStat.Spotlight, 4)),
            new BuildBonusRule(BossIds.MainstreamMantis, (BonusStat.Stillness, 5))
        };

        /// <summary>Underdog gives nothing at full health and everything at this share of it or less.</summary>
        public const float UnderdogFloor = 0.25f;
        /// <param name="percent">The total for Underdog.</param>
        /// <param name="health">Share of full health, 0 to 1.</param>
        public static float UnderdogAt(int percent, float health) => percent * Math.Min(1f, Math.Max(0f, (1f - health) / (1f - UnderdogFloor)));

        /// <summary>Attack speed builds up along the combo: each step adds the total once more, so the Closer is the fastest.</summary>
        /// <param name="percent">The total for AttackSpeed.</param>
        public static float SpeedAt(int percent, ComboSlot step) => 1f + percent * ((int)step + 1) * 0.01f;

        /// <summary>Spotlight: so many seconds after a Move Tech.</summary>
        public const float SpotlightSeconds = 4f;
        /// <summary>Stillness: so long without attacking, and the next combo is stronger until it ends.</summary>
        public const float StillnessSeconds = 1f;

        public static BuildBonusRule RuleFor(string bossId) => Array.Find(Rules, r => r.Boss == bossId);

        public static int Count(IEnumerable<string> moveIds, string bossId)
        {
            int n = 0;
            foreach (string id in moveIds) if (!string.IsNullOrEmpty(id) && MoveIds.BossOf(id) == bossId) n++;
            return n;
        }

        /// <summary>How many moves of an owner a bonus really counts.</summary>
        public static int Counted(int moves, int cap) => cap > 0 && moves > cap ? cap : moves;

        /// <summary>How many different bosses taught the moves of a combo. Funky's own count for nobody.</summary>
        public static int Teachers(IEnumerable<string> moveIds)
        {
            var bosses = new HashSet<string>();
            foreach (string id in moveIds) if (MoveIds.BossOf(id) is string boss) bosses.Add(boss);
            return bosses.Count;
        }

        /// <summary>Total percent for one stat: chance to double damage, how much less Funky takes, or attack speed gained per combo step. A Solo Act makes its own style stronger.</summary>
        /// <param name="cap">No owner counts more moves than this. 0 is no limit.</param>
        public static int Total(IEnumerable<string> moveIds, BonusStat stat, int cap = 0)
        {
            int total = 0;
            foreach (BuildBonusRule rule in Rules) total += rule.Percent(stat) * Counted(Count(moveIds, rule.Boss), cap);
            if (total > 0 && BuildConfigs.Of(new List<string>(moveIds)) == BuildConfig.SoloAct) total = (int)Math.Round(total * BuildConfigs.SoloActOwnBonus);
            return Math.Min(100, total);
        }
    }
}
