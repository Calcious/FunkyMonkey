using System;
using System.Collections.Generic;
using System.Linq;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>Everything a suggested shuffle chooses from.</summary>
    public sealed class ShufflePool
    {
        public IReadOnlyList<MoveView> Moves, Techs, Remixes, OffHands;
        public IReadOnlyList<string> Relics, Equipped;
        /// <summary>Worn while the build is chosen: they count, but are never swapped. Null counts for nothing.</summary>
        public string Katana, Outfit;
    }

    /// <summary>Turns what the menus know into a suggested build with its words. Remembers its comparisons until he learns something or changes relics.</summary>
    public sealed class BuildShuffle
    {
        private readonly Dictionary<string, MoveFacts> facts = new Dictionary<string, MoveFacts>();
        private SuggestedBuild build;
        private string known;

        public BuildShuffle(MoveLibrary library)
        {
            var tuning = new PlayerTuning();
            foreach (string id in MoveIds.All)
            {
                MoveDefinition move = library.Find(id);
                if (move != null) facts[id] = MoveFacts.Of(move, tuning);
            }
        }

        public SuggestedBuild For(ShufflePool pool)
        {
            string key = string.Join(" ", pool.Moves.Select(m => m.Id)) + "|" + string.Join(" ", pool.Relics) + "|" + pool.Katana + "|" + pool.Outfit;
            if (build != null && known == key) return build;
            known = key;
            return build = new SuggestedBuild(pool.Moves.Where(m => facts.ContainsKey(m.Id)).Select(m => facts[m.Id]), pool.Relics, pool.Katana, pool.Outfit);
        }

        /// <param name="keyword">What the build should be about, or null.</param>
        /// <param name="dice">0 up to 1.</param>
        /// <returns>Null when a step has no move.</returns>
        public Suggestion Roll(ShufflePool pool, Term keyword, Func<float> dice)
        {
            SuggestedBuild maker = For(pool);
            bool Uses(string id) => MoveKeywords.Of(id, pool.Moves.First(m => m.Id == id).Description).Contains(keyword);
            Suggestion found = maker.Pick(dice, pool.Equipped, keyword, Uses);
            if (found == null) return null;
            List<GearFacts> techs = Gear(pool.Techs), remixes = Gear(pool.Remixes), hands = Gear(pool.OffHands);
            found.Tech = maker.Company(found, techs, dice);
            found.Remix = maker.Company(found, remixes, dice);
            found.OffHand = maker.Company(found, hands, dice);
            found.Line = SuggestedWords.Line(found);
            found.How = SuggestedWords.How(found, id => pool.Moves.First(m => m.Id == id).Name, keyword, Uses);
            found.Fits = SuggestedWords.Fits(found, techs.Concat(remixes).Concat(hands).Where(g => g.Id == found.Tech || g.Id == found.Remix || g.Id == found.OffHand));
            return found;
        }

        private static List<GearFacts> Gear(IReadOnlyList<MoveView> owned) =>
            owned.Select(v => new GearFacts(v.Id, v.Name, RemixAttacks.Find(v.Id)?.Boss ?? MoveIds.BossOf(v.Id), v.Description + " " + RemixAttacks.Find(v.Id)?.Extra)).ToList();
    }
}
