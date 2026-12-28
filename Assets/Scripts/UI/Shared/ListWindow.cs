using System;

namespace FunkyMonkey.UI
{
    /// <summary>Which part of a long list a fixed number of rows shows.</summary>
    public sealed class ListWindow
    {
        public readonly int Rows;
        public int Count { get; private set; }
        public int Offset { get; private set; }
        public int MaxOffset => Math.Max(0, Count - Rows);

        public ListWindow(int rows) => Rows = rows;

        public void Reset(int count) { Count = count; Offset = 0; }
        public void SetCount(int count) { Count = count; Offset = Math.Min(Offset, MaxOffset); }

        /// <summary>Moves by whole entries. False when already at that end.</summary>
        public bool Scroll(int by)
        {
            int next = Math.Max(0, Math.Min(MaxOffset, Offset + by));
            if (next == Offset) return false;
            Offset = next;
            return true;
        }

        /// <summary>Scrolls only as far as needed to show an entry, and returns the row it is in.</summary>
        public int Reveal(int index)
        {
            if (index < Offset) Offset = Math.Max(0, index);
            else if (index >= Offset + Rows) Offset = index - Rows + 1;
            return index - Offset;
        }

        /// <summary>Entry index in a row, or -1 when the row is empty.</summary>
        public int At(int row) => row >= 0 && row < Rows && Offset + row < Count ? Offset + row : -1;
    }
}
