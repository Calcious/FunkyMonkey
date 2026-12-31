using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>
    /// Everything a build is worth, in one place: the bonuses of the moves in the combo, the katana and the outfit, by stat.
    /// The fight and ComboForecast both read it. See Docs/Production/26. Engine-free.
    /// </summary>
    public sealed class BuildTotals
    {
        public static readonly int Stats = Enum.GetValues(typeof(BonusStat)).Length;
        private readonly int[] sums = new int[Stats];

        /// <param name="moveIds">The combo.</param>
        /// <param name="katanaId">Null or unknown gives nothing. The same for the outfit.</param>
        /// <param name="cap">A relic's limit on the bonuses of moves. It never touches katana and outfit. 0 is no limit.</param>
        public BuildTotals(IReadOnlyList<string> moveIds, string katanaId, string outfitId, int cap = 0)
        {
            int[] gear = Gear(katanaId, outfitId);
            for (int i = 0; i < Stats; i++) sums[i] = Sum((BonusStat)i, BuildBonuses.Total(moveIds, (BonusStat)i, cap), gear[i]);
        }

        /// <summary>In percent. Critical chance does not know of relics that switch criticals off.</summary>
        public int this[BonusStat stat] => sums[(int)stat];
        /// <summary>The same as a share of one: 0.05 is 5%.</summary>
        public float Share(BonusStat stat) => sums[(int)stat] * 0.01f;

        /// <summary>What katana and outfit give together, by stat.</summary>
        public static int[] Gear(string katanaId, string outfitId)
        {
            var gear = new int[Stats];
            Add(gear, Katanas.Find(katanaId)?.Stats);
            Add(gear, OutfitBonuses.Find(outfitId)?.Stats);
            return gear;
        }

        private static void Add(int[] gear, (BonusStat stat, int percent)[] stats)
        {
            if (stats != null) foreach (var (stat, percent) in stats) gear[(int)stat] += percent;
        }

        /// <summary>Moves and gear add up. A chance and a protection end at 100%, extra damage and stagger do not.</summary>
        public static int Sum(BonusStat stat, int moves, int gear) => IsShare(stat) ? Math.Min(100, moves + gear) : moves + gear;

        private static bool IsShare(BonusStat stat) =>
            stat == BonusStat.CriticalChance || stat == BonusStat.Echo || stat == BonusStat.BossDamage || stat == BonusStat.StageDamage || stat == BonusStat.Poise;
    }
}
