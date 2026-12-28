using System;

namespace FunkyMonkey
{
    /// <summary>Five move ids indexed by ComboSlot. Plain data, safe to put in a save file.</summary>
    [Serializable]
    public class ComboLoadout
    {
        public const int SlotCount = 5;

        public string[] moveIds = (string[])MoveIds.Starting.Clone();

        public string this[ComboSlot slot]
        {
            get => moveIds[(int)slot];
            set => moveIds[(int)slot] = value;
        }

        /// <summary>A move may fill any slot it is eligible for. Whether repeats should be limited is an open design question.</summary>
        public bool Validate(MoveLibrary library, out string error)
        {
            error = null;
            if (library == null) error = "No move library";
            else if (moveIds == null || moveIds.Length != SlotCount) error = "A loadout needs exactly five moves";
            else
            {
                for (int i = 0; i < SlotCount && error == null; i++)
                {
                    MoveDefinition move = library.Find(moveIds[i]);
                    if (move == null) error = $"Unknown move '{moveIds[i]}' in {(ComboSlot)i}";
                    else if (!move.IsEligible((ComboSlot)i)) error = $"{move.displayName} cannot be used as {(ComboSlot)i}";
                }
            }
            return error == null;
        }

        public ComboLoadout Copy() => new ComboLoadout { moveIds = (string[])moveIds?.Clone() };
    }
}
