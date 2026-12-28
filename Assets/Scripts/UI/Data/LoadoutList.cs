using System.Collections.Generic;

namespace FunkyMonkey.UI
{
    /// <summary>What the loadout list offers for one slot: what fits it, then what bosses will teach. Owned moves for other slots are left out.</summary>
    public sealed class LoadoutList
    {
        public const int TechSlot = 5; // follows the five combo slots

        public readonly struct Entry
        {
            public readonly MoveView Move;
            public readonly LockedView Locked;
            public Entry(MoveView move, LockedView locked) { Move = move; Locked = locked; }
        }

        private readonly ILoadoutView loadout;
        private readonly List<Entry> entries = new List<Entry>();
        private int slot;

        public LoadoutList(ILoadoutView loadout) => this.loadout = loadout;

        public int Count => entries.Count;
        public Entry this[int index] => entries[index];
        public string EquippedId(int forSlot) => forSlot == TechSlot ? loadout.EquippedTech : loadout.MoveIn((ComboSlot)forSlot);
        public int EquippedIndex => entries.FindIndex(e => e.Move != null && e.Move.Id == EquippedId(slot));

        public void Fill(int forSlot)
        {
            slot = forSlot;
            entries.Clear();
            foreach (MoveView m in slot == TechSlot ? loadout.OwnedTechs : loadout.OwnedMoves)
                if (slot == TechSlot || loadout.CanAssign((ComboSlot)slot, m.Id)) entries.Add(new Entry(m, null));
            foreach (LockedView l in slot == TechSlot ? loadout.LockedTechs : loadout.LockedMoves((ComboSlot)slot)) entries.Add(new Entry(null, l));
        }

        public bool CanEquip(int index)
        {
            if (index < 0 || index >= entries.Count || entries[index].Move == null) return false;
            return slot == TechSlot || loadout.CanAssign((ComboSlot)slot, entries[index].Move.Id);
        }

        public bool TryEquip(int index)
        {
            if (!CanEquip(index)) return false;
            if (slot == TechSlot) loadout.EquipTech(entries[index].Move.Id);
            else loadout.Assign((ComboSlot)slot, entries[index].Move.Id);
            return true;
        }
    }
}
