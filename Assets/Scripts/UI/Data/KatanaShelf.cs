using System;

namespace FunkyMonkey.UI
{
    /// <summary>What the rack and its screen need to know about the katanas. Previews and tests put their own in its place.</summary>
    public abstract class KatanaShelf
    {
        /// <summary>The saved game, unless something else was put here.</summary>
        public static KatanaShelf Current { get => current ?? (current = new SavedKatanas()); set => current = value; }
        private static KatanaShelf current;

        public abstract string Worn { get; }
        public abstract bool Owns(string id);
        public abstract void Wear(string id);
        /// <summary>He has it, and its arrival on the rack has not been played yet.</summary>
        public abstract bool IsNew(string id);
        public abstract void Remember(string id);

        /// <summary>What to do for a katana, or null when Funky has it.</summary>
        public string Missing(Katana katana) => Owns(katana.Id) || katana.Boss == null ? null : "Beat " + BossCatalog.Find(katana.Boss).Name + " to earn it.";
    }
}
