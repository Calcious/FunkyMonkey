namespace FunkyMonkey
{
    /// <summary>
    /// Limits bright flashes to three in any second across all effects, for photosensitive players.
    /// One of the three is kept for Funky being hurt, which must never go unnoticed.
    /// </summary>
    public class FlashBudget
    {
        public const int PerSecond = 3;
        private const float SameFlash = 0.08f; // effects this close together are seen as one flash

        private readonly float[] times = { -10f, -10f, -10f };
        private int next;
        private float last = -10f;

        /// <param name="now">Unscaled seconds.</param>
        /// <param name="priority">True for Funky being hurt.</param>
        public bool Allow(float now, bool priority = false)
        {
            if (now - last < SameFlash) return true;
            int recent = 0;
            for (int i = 0; i < times.Length; i++) if (now - times[i] < 1f) recent++;
            if (recent >= (priority ? PerSecond : PerSecond - 1)) return false;
            times[next] = last = now;
            next = (next + 1) % times.Length;
            return true;
        }
    }
}
