using System;
using System.Collections.Generic;
using System.Linq;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>Says what a suggested build is about. Only repeats what SuggestedBuild measured; glossary words light up by themselves.</summary>
    public static class SuggestedWords
    {
        /// <summary>By glossary term: one line when a later move profits, one when parts simply add up.</summary>
        private static readonly Dictionary<string, (string pays, string adds)> Lines = new Dictionary<string, (string pays, string adds)>
        {
            ["Volume"] = ("Builds Volume, then spends it.", "Stacks Volume for more damage."),
            ["Tempo"] = ("Builds Tempo, then cashes it in.", "Stacks Tempo to get faster."),
            ["Discord"] = ("Puts Discord on the boss, then uses it.", "Keeps Discord on the boss."),
            ["Attack speed"] = ("Turns attack speed into damage.", "Stacks attack speed."),
            ["Critical"] = ("Goes for criticals.", "Goes for criticals."),
            ["Stagger"] = ("Piles up stagger for one big blow.", "Made to stagger bosses."),
            ["Staggered"] = ("Gets the boss staggered, then strikes.", "Gets the boss staggered sooner."),
            ["In the air"] = ("Goes up and strikes in the air.", "Strikes in the air."),
            ["Echo"] = ("Lets an echo repeat your moves.", "Lets an echo repeat your moves."),
            ["Poison"] = ("Every hit adds poison.", "Every hit adds poison."),
            ["Closer"] = ("Saves it all for the Closer.", "Saves it all for the Closer."),
            ["Move Tech"] = ("Strikes hardest after your Move Tech.", "Strikes hardest after your Move Tech."),
            ["Showtime"] = ("Showtime: do not get hit.", "Showtime: do not get hit."),
            ["Underdog"] = ("Underdog: strongest when health is low.", "Underdog: strongest when health is low."),
            ["Stillness"] = ("Stillness: wait a second, then strike.", "Stillness: wait a second, then strike.")
        };

        /// <summary>Terms a combo keeps count of, so a claim about them can be checked.</summary>
        public static readonly Dictionary<string, ComboMeter> Meters = new Dictionary<string, ComboMeter>
        {
            ["Volume"] = ComboMeter.Volume, ["Tempo"] = ComboMeter.Tempo, ["Attack speed"] = ComboMeter.Speed, ["Critical"] = ComboMeter.Critical, ["Discord"] = ComboMeter.Discord
        };

        /// <summary>Words a build can be about. What builds up always counts, so a new one joins in without a line of its own.</summary>
        public static bool IsIdea(Term term) => Lines.ContainsKey(term.Name) || term.Group == TermGroup.BuildUp;

        /// <summary>The glossary word for a bonus that moves give, or null for protection. What only katanas and outfits give needs none: a suggestion never swaps them, so it takes no credit for them.</summary>
        public static string WordOf(BonusStat stat)
        {
            switch (stat)
            {
                case BonusStat.CriticalChance: return "critical";
                case BonusStat.AttackSpeed: return "attack speed";
                case BonusStat.Echo: return "echo";
                case BonusStat.Showtime: return "Showtime";
                case BonusStat.Stagger: return "stagger";
                case BonusStat.Underdog: return "Underdog";
                case BonusStat.LastWords: return "Famous Last Words";
                case BonusStat.Spotlight: return "Spotlight";
                case BonusStat.Stillness: return "Stillness";
                case BonusStat.TechRecharge: return "recharge";
                default: return null;
            }
        }

        public static string Line(Suggestion build)
        {
            if (build.Idea != null) return !Lines.TryGetValue(build.Idea.Term.Name, out var line) ? "Built on " + build.Idea.Term.Name + "." : build.Idea.Payoff >= 0 ? line.pays : line.adds;
            BuildConfig set = BuildConfigs.Of(build.Moves);
            string needs = BuildConfigs.Needs(set);
            return set == BuildConfig.None ? "Good moves, each on its own." : BuildConfigs.Name(set) + ": " + char.ToLowerInvariant(needs[0]) + needs.Substring(1) + ".";
        }

        /// <summary>Who does it.</summary>
        /// <param name="name">Player words for a move id.</param>
        /// <param name="keyword">The keyword the player asked for, or null, and whether a move uses it.</param>
        public static string How(Suggestion build, Func<string, string> name, Term keyword = null, Func<string, bool> uses = null)
        {
            BuildIdea idea = build.Idea;
            string Short(string id) => MoveBrand.Headline(name(id));
            var said = new List<string>();
            if (keyword != null && idea?.Term != keyword)
            {
                List<string> users = build.Moves.Where(uses).Select(Short).ToList();   // a word that no two parts share makes no build of its own
                if (users.Count > 0) said.Add(keyword.Name + ": " + (users.Count == 5 ? "all five moves" : users.Count == 4 ? "four of the moves" : And(users)) + ".");
            }
            if (idea == null) return string.Join(" ", said);
            List<string> givers = idea.Givers.Select(i => Short(build.Moves[i])).ToList();
            if (idea.Stat != null) givers.Add("the " + MoveBrand.OfBoss(Array.Find(BuildBonuses.Rules, r => r.Percent(idea.Stat.Value) > 0).Boss).Name + " bonus");
            if (idea.Relic != null) givers.Add("your " + Relics.Find(idea.Relic).Name + " relic");
            if (idea.Payoff >= 0) said.Add(Capital(And(givers)) + (givers.Count == 1 ? " sets up " : " set up ") + Short(build.Moves[idea.Payoff]) + ".");
            else if (givers.Count > 0) said.Add("Thanks to " + And(givers) + ".");
            return string.Join(" ", said);
        }

        /// <summary>What came with it for the same reason, or "".</summary>
        /// <param name="gear">The Move Tech, Remix Attack and off-hand of the build.</param>
        public static string Fits(Suggestion build, IEnumerable<GearFacts> gear)
        {
            List<string> fitting = gear.Where(g => SuggestedBuild.Shares(build.Idea, g)).Select(g => g.Name).ToList();
            return fitting.Count == 0 ? "" : And(fitting) + (fitting.Count == 1 ? " fits in." : " fit in.");
        }

        private static string Capital(string s) => char.ToUpperInvariant(s[0]) + s.Substring(1);
        private static string And(List<string> names) => names.Count == 1 ? names[0] : string.Join(", ", names.Take(names.Count - 1)) + " and " + names[names.Count - 1];
    }
}
