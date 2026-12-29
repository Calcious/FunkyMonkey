using System.Collections.Generic;
using System.Linq;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// What the loadout list offers for one slot: Funky's own moves that fit it, those each boss taught him, then what bosses will teach.
    /// Owned moves for other slots are left out.
    /// </summary>
    public sealed class LoadoutList
    {
        public const int TechSlot = 5, RemixSlot = 6, OffHandSlot = 7; // these follow the five combo slots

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
        public string EquippedId(int forSlot) => forSlot == TechSlot ? loadout.EquippedTech : forSlot == RemixSlot ? loadout.EquippedRemix : forSlot == OffHandSlot ? loadout.EquippedOffHand : loadout.MoveIn((ComboSlot)forSlot);

        public static string SlotName(int slot) => slot == TechSlot ? "Move Tech" : slot == RemixSlot ? "Remix" : slot == OffHandSlot ? "Off-hand" : ((ComboSlot)slot).ToString();
        /// <summary>Everything Funky knows of the kind a slot takes, fitting or not.</summary>
        public static IReadOnlyList<MoveView> Owned(ILoadoutView loadout, int slot) => slot == TechSlot ? loadout.OwnedTechs : slot == RemixSlot ? loadout.OwnedRemixes : slot == OffHandSlot ? loadout.OwnedOffHands : loadout.OwnedMoves;
        private bool Fits(string id) => slot >= TechSlot || loadout.CanAssign((ComboSlot)slot, id);
        public int EquippedIndex => entries.FindIndex(e => e.Move != null && e.Move.Id == EquippedId(slot));

        public void Fill(int forSlot)
        {
            slot = forSlot;
            entries.Clear();
            foreach (MoveView m in Owned(loadout, slot).OrderBy(m => MoveBrand.Of(m.Id).Order))
                if (Fits(m.Id)) entries.Add(new Entry(m, null));
            foreach (LockedView l in slot == TechSlot ? loadout.LockedTechs : slot == RemixSlot ? loadout.LockedRemixes : slot == OffHandSlot ? loadout.LockedOffHands : loadout.LockedMoves((ComboSlot)slot)) entries.Add(new Entry(null, l));
        }

        public bool CanEquip(int index) => index >= 0 && index < entries.Count && entries[index].Move != null && Fits(entries[index].Move.Id);

        public bool TryEquip(int index)
        {
            if (!CanEquip(index)) return false;
            string before = EquippedId(slot);
            if (slot == TechSlot) loadout.EquipTech(entries[index].Move.Id);
            else if (slot == RemixSlot) loadout.EquipRemix(entries[index].Move.Id);
            else if (slot == OffHandSlot) loadout.EquipOffHand(entries[index].Move.Id);
            else loadout.Assign((ComboSlot)slot, entries[index].Move.Id);
            if (EquippedId(slot) != before) UiSignals.LoadoutChanged?.Invoke();
            return true;
        }
    }
}
