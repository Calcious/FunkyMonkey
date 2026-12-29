using System.Collections.Generic;

namespace FunkyMonkey.UI
{
    /// <summary>One owner's share of the build bonuses, in words.</summary>
    public sealed class BonusLine
    {
        public MoveBrand Brand;
        /// <summary>Equipped moves now, and before the change being looked at.</summary>
        public int Moves, MovesBefore;
        /// <summary>Two plain lines for the roomy layout, one for the crowded one.</summary>
        public string First, Second, Short;
        public bool Changed => Moves != MovesBefore;
    }

    /// <summary>Plain words for BuildBonuses. Engine-free, so UiForge can check that they fit.</summary>
    public static class BonusText
    {
        /// <summary>Every owner with a rule and at least one move, Funky first. With a preview, also those about to drop out.</summary>
        /// <param name="preview">The combo being looked at, or null to describe the equipped one.</param>
        public static List<BonusLine> Lines(IReadOnlyList<string> equipped, IReadOnlyList<string> preview = null)
        {
            var lines = new List<BonusLine>();
            foreach (BuildBonusRule rule in BuildBonuses.Rules)
            {
                int before = BuildBonuses.Count(equipped, rule.Boss), now = preview != null ? BuildBonuses.Count(preview, rule.Boss) : before;
                if (now == 0 && before == 0) continue;
                var line = new BonusLine { Brand = rule.Boss == null ? MoveBrand.Funky : MoveBrand.OfBoss(rule.Boss), Moves = now, MovesBefore = before };
                Describe(rule, now, out line.First, out line.Second, out line.Short);
                lines.Add(line);
            }
            return lines;
        }

        private static void Describe(BuildBonusRule rule, int moves, out string first, out string second, out string brief)
        {
            first = second = brief = "";
            foreach (var (stat, percent) in rule.PerMove)
            {
                string words = Words(stat, percent * moves), small = Brief(stat, percent * moves);
                if (first == "") { first = words; brief = small; }
                else { second = words; brief += ", " + small; }
            }
            if (second == "" && rule.Percent(BonusStat.CriticalChance) > 0) second = "A critical deals double damage";
        }

        private static string Words(BonusStat stat, int percent)
        {
            switch (stat)
            {
                case BonusStat.CriticalChance: return percent + "% critical chance";
                case BonusStat.BossDamage: return percent + "% less damage from bosses";
                default: return percent + "% less from fire and traps";
            }
        }

        private static string Brief(BonusStat stat, int percent)
        {
            switch (stat)
            {
                case BonusStat.CriticalChance: return percent + "% critical";
                case BonusStat.BossDamage: return "-" + percent + "% boss";
                default: return "-" + percent + "% traps";
            }
        }

        /// <summary>What one move of this owner adds, or "" while its boss has no rule yet.</summary>
        public static string PerMove(string bossId)
        {
            BuildBonusRule rule = BuildBonuses.RuleFor(bossId);
            if (rule == null) return "";
            Describe(rule, 1, out _, out _, out string brief);
            return "Each move: " + (brief[0] == '-' ? "" : "+") + brief;
        }
    }
}
