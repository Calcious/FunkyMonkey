using System.Collections.Generic;

namespace FunkyMonkey.UI
{
    /// <summary>The glossary terms a combo move uses: every word that lights up when the loadout describes it. Engine-free.</summary>
    public static class MoveKeywords
    {
        /// <param name="description">The move's own words, or null.</param>
        public static List<Term> Of(string moveId, string description = null)
        {
            var terms = new List<Term>();
            Add(terms, description);
            Add(terms, MoveTraits.Of(moveId)?.Text);
            Add(terms, BonusText.PerMove(MoveIds.BossOf(moveId)));
            return terms;
        }

        public static void Add(List<Term> to, string text)
        {
            foreach (TextPart part in Glossary.Parse(text)) if (part.Term != null && !to.Contains(part.Term)) to.Add(part.Term);
        }

        /// <summary>In glossary order, each term once.</summary>
        public static List<Term> Sorted(IEnumerable<Term> terms)
        {
            var used = new HashSet<Term>(terms);
            var all = new List<Term>();
            foreach (Term t in Glossary.All) if (used.Contains(t)) all.Add(t);
            return all;
        }
    }
}
