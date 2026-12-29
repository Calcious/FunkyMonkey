namespace FunkyMonkey
{
    /// <summary>Tracks which slot the next attack press uses.</summary>
    public class ComboSequencer
    {
        private float timeLeft;

        public ComboSlot Next { get; private set; }
        /// <summary>The combo is over or was dropped.</summary>
        public event System.Action WasReset;

        /// <summary>Returns the slot to perform now and moves on; the Closer wraps to the Opener.</summary>
        public ComboSlot Advance()
        {
            ComboSlot current = Next;
            Next = current == ComboSlot.Closer ? ComboSlot.Opener : current + 1;
            timeLeft = 0f;
            return current;
        }

        /// <summary>The move just performed did not count, so the next press repeats it.</summary>
        public void Repeat(ComboSlot slot) => Next = slot;

        /// <summary>Starts the time limit for continuing the combo.</summary>
        public void OpenWindow(float seconds)
        {
            timeLeft = seconds;
            if (seconds <= 0f) Reset();
        }

        public void Tick(float dt)
        {
            if (timeLeft <= 0f) return;
            timeLeft -= dt;
            if (timeLeft <= 0f) Reset();
        }

        public void Reset()
        {
            Next = ComboSlot.Opener;
            timeLeft = 0f;
            WasReset?.Invoke();
        }
    }
}
