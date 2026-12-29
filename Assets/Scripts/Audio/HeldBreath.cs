namespace FunkyMonkey
{
    /// <summary>
    /// The owl's Pause as the ear has it: the music leans back while he holds a blow, and comes back with the glint. Engine-free.
    /// The sound of the held breath waits a moment, because a Pause may last no time at all, and then only the glint may be heard.
    /// </summary>
    public sealed class HeldBreath
    {
        /// <summary>Music while he waits, as a share of its volume, and how fast it goes there and back.</summary>
        public const float Depth = 0.7f, Hold = 0.1f, Release = 0.35f;
        public const float Patience = 0.06f, Longest = 6f;

        private bool sounded;
        private float since;

        public bool IsHeld { get; private set; }

        public void Begin()
        {
            IsHeld = true;
            sounded = false;
            since = 0f;
        }

        /// <summary>The glint, a blow that broke the silence, a stagger, another scene.</summary>
        public void End() => IsHeld = false;

        /// <summary>Call once a frame.</summary>
        /// <returns>True once per Pause: now the breath is heard.</returns>
        public bool Tick(float dt)
        {
            if (!IsHeld) return false;
            since += dt;
            if (since > Longest) { End(); return false; }   // nobody told us that he gave up
            if (sounded || since < Patience) return false;
            sounded = true;
            return true;
        }
    }
}
