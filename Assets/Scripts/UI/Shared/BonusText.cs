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

    /// <summary>What the worn katana or outfit gives, in one line.</summary>
    public sealed class GearLine
    {
        /// <summary>The katana's name, or what kind of thing it is where the name has no room.</summary>
        public string Label;
        public string Words;
        /// <summary>What the fight uses, when moves or other gear give the same thing too. Otherwise "".</summary>
        public string Total = "";
        public MoveBrand Brand;
        public bool Changed;
    }

    /// <summary>Plain words for BuildBonuses. Engine-free, so UiForge can check that they fit.</summary>
    public static class BonusText
    {
        /// <summary>Every owner with a rule and at least one move, Funky first. With a preview, also those about to drop out.</summary>
        /// <param name="preview">The combo being looked at, or null to describe the equipped one.</param>
        /// <param name="criticalsOff">A relic takes the critical chance away.</param>
        /// <param name="cap">A relic lets no bonus count more moves than this. 0 is no limit.</param>
        public static List<BonusLine> Lines(IReadOnlyList<string> equipped, IReadOnlyList<string> preview = null, bool criticalsOff = false, int cap = 0)
        {
            var lines = new List<BonusLine>();
            foreach (BuildBonusRule rule in BuildBonuses.Rules)
            {
                int before = BuildBonuses.Count(equipped, rule.Boss), now = preview != null ? BuildBonuses.Count(preview, rule.Boss) : before;
                if (now == 0 && before == 0) continue;
                var line = new BonusLine { Brand = rule.Boss == null ? MoveBrand.Funky : MoveBrand.OfBoss(rule.Boss), Moves = now, MovesBefore = before };
                Describe(rule, now, cap, out line.First, out line.Second, out line.Short);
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

        private static void Describe(BuildBonusRule rule, int moves, int cap, out string first, out string second, out string brief)
        {
            first = second = brief = "";
            foreach (var (stat, percent) in rule.PerMove)
            {
                string words = Words(stat, Total(percent, moves, cap)), small = Brief(stat, Total(percent, moves, cap));
                if (first == "") { first = words; brief = small; }
                else { second = words; brief += ", " + small; }
            }
            if (second == "" && rule.Percent(BonusStat.TechRecharge) > 0) second = "Dodge and other techs";
            if (second == "" && rule.Percent(BonusStat.AttackSpeed) > 0)
                second = "Closer: " + (BuildBonuses.SpeedAt(Total(rule.Percent(BonusStat.AttackSpeed), moves, cap), ComboSlot.Closer) - 1f).ToString("0%", System.Globalization.CultureInfo.InvariantCulture) + " faster";
            if (second == "" && rule.Percent(BonusStat.Echo) > 0) second = "The echo is just as strong";
            if (second == "" && rule.Percent(BonusStat.Showtime) > 0)
                second = "Without being hit, up to " + Total(rule.Percent(BonusStat.Showtime), moves, cap) * BuildBonuses.ShowtimeSteps + "%";
            if (second == "" && rule.Percent(BonusStat.Stagger) > 0) second = "Staggers bosses sooner";
            if (second == "" && rule.Percent(BonusStat.Underdog) > 0) second = "The lower your health is";
            if (second == "" && rule.Percent(BonusStat.LastWords) > 0) second = "Your combo's last move";
            if (second == "" && rule.Percent(BonusStat.Spotlight) > 0) second = "After every Move Tech";
            if (second == "" && rule.Percent(BonusStat.Stillness) > 0) second = "After " + (int)BuildBonuses.StillnessSeconds + " second of calm";
            if (second == "" && rule.Percent(BonusStat.CriticalChance) > 0) second = "Criticals do double damage";
        }

        /// <summary>Five of one style are a Solo Act, which makes that style stronger.</summary>
        private static int Total(int percent, int moves, int cap) => System.Math.Min(100, moves < 5 ? percent * BuildBonuses.Counted(moves, cap) : (int)System.Math.Round(percent * BuildBonuses.Counted(moves, cap) * BuildConfigs.SoloActOwnBonus));

        private static string Words(BonusStat stat, int percent)
        {
            switch (stat)
            {
                case BonusStat.CriticalChance: return percent + "% critical chance";
                case BonusStat.BossDamage: return "Take " + percent + "% less from bosses";
                case BonusStat.TechRecharge: return percent + "% faster tech recharge";
                case BonusStat.Echo: return percent + "% chance to echo";
                case BonusStat.Showtime: return percent + "% more damage a second";
                case BonusStat.Stagger: return percent + "% more stagger";
                case BonusStat.Underdog: return "Up to " + percent + "% more damage";
                case BonusStat.LastWords: return "Closer: " + percent + "% more damage";
                case BonusStat.Spotlight: return "+" + percent + "% damage for " + (int)BuildBonuses.SpotlightSeconds + " seconds";
                case BonusStat.Stillness: return "+" + percent + "% damage, whole combo";
                case BonusStat.AttackSpeed: return "+" + percent + "% attack speed a step";
                default: return "Fire and traps: " + percent + "% less";
            }
        }

        private static string Brief(BonusStat stat, int percent)
        {
            switch (stat)
            {
                case BonusStat.CriticalChance: return percent + "% critical";
                case BonusStat.BossDamage: return "-" + percent + "% from bosses";
                case BonusStat.TechRecharge: return percent + "% recharge";
                case BonusStat.Echo: return percent + "% echo";
                case BonusStat.Showtime: return percent + "% Showtime a second";
                case BonusStat.Stagger: return percent + "% stagger";
                case BonusStat.Underdog: return percent + "% Underdog";
                case BonusStat.LastWords: return percent + "% Famous Last Words";
                case BonusStat.Spotlight: return percent + "% Spotlight damage";
                case BonusStat.Stillness: return percent + "% Stillness damage";
                case BonusStat.AttackSpeed: return percent + "% attack speed a step";
                case BonusStat.StepSpeed: return percent + "% attack speed";
                case BonusStat.RemixGain: return percent + "% faster Remix Meter";
                case BonusStat.Lifesteal: return percent + "% of your damage heals";
                default: return "-" + percent + "% traps";
            }
        }

        /// <summary>The katana, then the outfit. Their own sentence where it fits, a shorter form with the same number where it does not.</summary>
        /// <param name="now">What the fight uses for the combo being shown, and for the equipped one.</param>
        public static List<GearLine> Gear(string katanaId, string outfitId, BuildTotals now, BuildTotals before, bool criticalsOff, PixelFont font, int width)
        {
            var lines = new List<GearLine>();
            Katana katana = Katanas.Find(katanaId);
            if (katana != null) lines.Add(Worn(new[] { katana.Name, "Katana" }, katana.Bonus, katana.Stats, katana.Boss, now, before, criticalsOff, font, width));
            OutfitBonus outfit = OutfitBonuses.Find(outfitId);
            if (outfit != null) lines.Add(Worn(new[] { "Outfit" }, outfit.Bonus, outfit.Stats, OutfitIds.BossOf(outfitId), now, before, criticalsOff, font, width));
            return lines;
        }

        /// <summary>Between the parts of a gear line.</summary>
        public const int GearGap = 5;

        private static GearLine Worn(string[] labels, string bonus, (BonusStat stat, int percent)[] stats, string boss, BuildTotals now, BuildTotals before, bool criticalsOff, PixelFont font, int width)
        {
            var (stat, percent) = stats[0];
            var line = new GearLine { Brand = boss == null ? MoveBrand.Funky : MoveBrand.OfBoss(boss) };
            bool off = criticalsOff && stat == BonusStat.CriticalChance;
            if (!off && now[stat] != percent) line.Total = "Total " + now[stat] + "%";
            line.Changed = !off && now[stat] != before[stat];
            string small = Brief(stat, percent), whole = bonus.TrimEnd('.');
            string[] texts = off ? new[] { "No criticals, turned off by a relic", "No criticals" } : new[] { whole, (small[0] == '-' ? "" : "+") + small };
            foreach (string label in labels)
                foreach (string text in texts)
                {
                    line.Label = label;
                    line.Words = text;
                    if (font.Measure(label) + GearGap + font.Measure(text) + (line.Total == "" ? 0 : GearGap + font.Measure(line.Total)) <= width) return line;
                }
            return line;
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
            Describe(rule, 1, 0, out _, out _, out string brief);
            return "Each move: " + (brief[0] == '-' ? "" : "+") + brief;
        }
    }
}
