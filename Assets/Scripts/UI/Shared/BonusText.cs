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

    /// <summary>One slice of the build pie.</summary>
    public readonly struct BuildSlice
    {
        public readonly string MoveId;
        public readonly MoveBrand Brand;
        public BuildSlice(string moveId) { MoveId = moveId; Brand = MoveBrand.Of(moveId); }
    }

    /// <summary>Plain words for BuildBonuses. Engine-free, so UiForge can check that they fit.</summary>
    public static class BonusText
    {
        /// <summary>Every owner with a rule and at least one move, Funky first. With a preview, also those about to drop out.</summary>
        /// <param name="preview">The combo being looked at, or null to describe the equipped one.</param>
        /// <param name="criticalsOff">A relic takes the critical chance away.</param>
        public static List<BonusLine> Lines(IReadOnlyList<string> equipped, IReadOnlyList<string> preview = null, bool criticalsOff = false)
        {
            var lines = new List<BonusLine>();
            foreach (BuildBonusRule rule in BuildBonuses.Rules)
            {
                int before = BuildBonuses.Count(equipped, rule.Boss), now = preview != null ? BuildBonuses.Count(preview, rule.Boss) : before;
                if (now == 0 && before == 0) continue;
                var line = new BonusLine { Brand = rule.Boss == null ? MoveBrand.Funky : MoveBrand.OfBoss(rule.Boss), Moves = now, MovesBefore = before };
                Describe(rule, now, out line.First, out line.Second, out line.Short);
                if (criticalsOff && rule.Percent(BonusStat.CriticalChance) > 0)
                {
                    line.First = "No criticals";
                    line.Second = "Turned off by a relic";
                    line.Short = "No criticals";
                }
                lines.Add(line);
            }
            return lines;
        }

        /// <summary>One slice per filled step, neighbours grouped by owner. "lit" is the slice of the move being looked at, or -1.</summary>
        public static List<BuildSlice> Slices(IReadOnlyList<string> moves, string looked, out int lit)
        {
            var slices = new List<BuildSlice>();
            foreach (string id in moves) if (!string.IsNullOrEmpty(id)) slices.Add(new BuildSlice(id));
            slices.Sort((a, b) => a.Brand.Order != b.Brand.Order ? a.Brand.Order.CompareTo(b.Brand.Order) : string.CompareOrdinal(a.MoveId, b.MoveId));
            lit = looked == null ? -1 : slices.FindIndex(s => s.MoveId == looked);
            return slices;
        }

        private static void Describe(BuildBonusRule rule, int moves, out string first, out string second, out string brief)
        {
            first = second = brief = "";
            foreach (var (stat, percent) in rule.PerMove)
            {
                string words = Words(stat, Total(percent, moves)), small = Brief(stat, Total(percent, moves));
                if (first == "") { first = words; brief = small; }
                else { second = words; brief += ", " + small; }
            }
            if (second == "" && rule.Percent(BonusStat.TechRecharge) > 0) second = "Dodge and other techs";
            if (second == "" && rule.Percent(BonusStat.AttackSpeed) > 0)
                second = "Closer: " + (BuildBonuses.SpeedAt(Total(rule.Percent(BonusStat.AttackSpeed), moves), ComboSlot.Closer) - 1f).ToString("0%", System.Globalization.CultureInfo.InvariantCulture) + " faster";
            if (second == "" && rule.Percent(BonusStat.Echo) > 0) second = "The echo hits just as hard";
            if (second == "" && rule.Percent(BonusStat.Showtime) > 0)
                second = "Without being hit, to " + Total(rule.Percent(BonusStat.Showtime), moves) * BuildBonuses.ShowtimeSteps + "%";
            if (second == "" && rule.Percent(BonusStat.Stagger) > 0) second = "Bosses lose balance sooner";
            if (second == "" && rule.Percent(BonusStat.Underdog) > 0) second = "Grows as you lose health";
            if (second == "" && rule.Percent(BonusStat.LongPause) > 0) second = "After a second of waiting";
            if (second == "" && rule.Percent(BonusStat.CriticalChance) > 0) second = "Criticals hit twice as hard";
        }

        /// <summary>Five of one style are a Solo Act, which makes that style stronger.</summary>
        private static int Total(int percent, int moves) => System.Math.Min(100, moves < 5 ? percent * moves : (int)System.Math.Round(percent * moves * BuildConfigs.SoloActOwnBonus));

        private static string Words(BonusStat stat, int percent)
        {
            switch (stat)
            {
                case BonusStat.CriticalChance: return percent + "% critical chance";
                case BonusStat.BossDamage: return "Bosses hurt " + percent + "% less";
                case BonusStat.TechRecharge: return percent + "% faster tech recharge";
                case BonusStat.Echo: return percent + "% chance to echo";
                case BonusStat.Showtime: return percent + "% damage a second";
                case BonusStat.Stagger: return percent + "% more stagger";
                case BonusStat.Underdog: return "Up to " + percent + "% damage";
                case BonusStat.LongPause: return "First hit " + percent + "% harder";
                case BonusStat.AttackSpeed: return "Each step " + percent + "% faster";
                default: return "Fire and traps " + percent + "% less";
            }
        }

        private static string Brief(BonusStat stat, int percent)
        {
            switch (stat)
            {
                case BonusStat.CriticalChance: return percent + "% critical";
                case BonusStat.BossDamage: return "-" + percent + "% bosses";
                case BonusStat.TechRecharge: return percent + "% recharge";
                case BonusStat.Echo: return percent + "% echo";
                case BonusStat.Showtime: return percent + "% a second unhit";
                case BonusStat.Stagger: return percent + "% stagger";
                case BonusStat.Underdog: return percent + "% when hurt";
                case BonusStat.LongPause: return percent + "% first hit";
                case BonusStat.AttackSpeed: return percent + "% speed a step";
                default: return "-" + percent + "% traps";
            }
        }

        /// <summary>The build configuration in one line: its reward, or how to get one.</summary>
        public static string Config(BuildConfig config) => config == BuildConfig.None ? "Three of one style, or five different ones" : BuildConfigs.Reward(config);

        /// <summary>How often an off-hand can be thrown and what brings a throw back.</summary>
        public static string Throws(OffHand hand) =>
            hand.Charges + (hand.Charges == 1 ? " throw. " : " throws. ") + (hand.MovesPerCharge == 1 ? "Every move that lands" : "Every " + hand.MovesPerCharge + " moves that land") +
            (hand.MovesPerCharge == 1 ? " brings " : " bring ") + (hand.Charges == 1 ? "it back." : "one back.");

        /// <summary>As many whole sentences as fit, so a long description never runs into the next line of a panel.</summary>
        public static string Fit(string text, PixelFont font, int width, int lines)
        {
            if (string.IsNullOrEmpty(text) || font.LineCount(text, width) <= lines) return text ?? "";
            for (int end = text.Length - 1; (end = text.LastIndexOf(". ", end - 1 < 0 ? 0 : end - 1, System.StringComparison.Ordinal)) > 0;)
                if (font.LineCount(text.Substring(0, end + 1), width) <= lines) return text.Substring(0, end + 1);
            string cut = text;
            for (int space; font.LineCount(cut + "...", width) > lines && (space = cut.LastIndexOf(' ')) > 0;) cut = cut.Substring(0, space);
            return cut + "...";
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
