using System;
using System.Collections.Generic;

namespace FunkyMonkey.UI
{
    /// <summary>The Glossary as one long list: a heading, its terms, the next heading. Engine-free, so UiForge draws the same.</summary>
    public static class GlossaryPages
    {
        public readonly struct Entry
        {
            public readonly TermGroup Group;
            /// <summary>Null for the heading of its group.</summary>
            public readonly Term Term;
            public Entry(TermGroup group, Term term) { Group = group; Term = term; }
        }

        public static readonly Entry[] All = Build();

        private static Entry[] Build()
        {
            var list = new List<Entry>();
            foreach (TermGroup group in (TermGroup[])Enum.GetValues(typeof(TermGroup)))
            {
                list.Add(new Entry(group, null));
                foreach (Term t in Glossary.All) if (t.Group == group) list.Add(new Entry(group, t));
            }
            return list.ToArray();
        }

        public static int IndexOf(Term term) => Array.FindIndex(All, e => e.Term != null && e.Term == term);

        /// <summary>The next term up or down. Skips headings and starts over at the ends.</summary>
        public static int Next(int index, int by)
        {
            do index = (index + by + All.Length) % All.Length; while (All[index].Term == null);
            return index;
        }

        /// <summary>The first term of the next group, or of this one and then the one before it.</summary>
        public static int NextGroup(int index, int by)
        {
            int heading = index;
            while (All[heading].Term != null) heading--;
            if (by < 0 && index == heading + 1) do heading = (heading - 1 + All.Length) % All.Length; while (All[heading].Term != null);
            if (by > 0) do heading = (heading + 1) % All.Length; while (All[heading].Term != null);
            return heading + 1;
        }

        /// <summary>The step of the combo a term names, or -1.</summary>
        public static int StepOf(Term term) => term.Group == TermGroup.Combo ? Array.IndexOf(Enum.GetNames(typeof(ComboSlot)), term.Name) : -1;

        /// <summary>A sprite the player knows from the fight, or null.</summary>
        public static string Picture(Term term)
        {
            switch (term.Name)
            {
                case "Volume": return "flow_volume";
                case "Tempo": return "flow_tempo";
                case "Discord": return "discord";
                case "Move Tech": return "tech_dodge";
                case "Spotlight": return "tech_spotlight";
                case "Stillness": return "tech_still";
                case "Off-hand": case "Charge": return OffHands.All[0].Icon;
                case "Remix Attack": case "Remix Meter": return RemixAttacks.All[0].Icon;
                case "Relic": return Relics.All[0].Icon + "_48";
                case "Poison": return "relic_poison_48";
                case "Flask": case "Refill": return "relic_refill_48";
                default: return null;
            }
        }
    }
}
