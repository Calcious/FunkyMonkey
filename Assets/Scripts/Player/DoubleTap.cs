namespace FunkyMonkey
{
    /// <summary>
    /// Spots a quick double tap left or right. The first tap must be short, so stopping a run and
    /// setting off again does not count.
    /// </summary>
    public sealed class DoubleTap
    {
        /// <summary>Provisional feel values, in seconds.</summary>
        public const float MaxHold = 0.18f, MaxGap = 0.2f;
        private const float Pressed = 0.6f, Released = 0.3f;

        private int held, tapped;
        private float time;

        /// <summary>Returns true on the frame the second tap lands.</summary>
        public bool Tick(float x, float dt)
        {
            time += dt;
            int now = x > Pressed ? 1 : x < -Pressed ? -1 : 0;
            if (now == 0 && held != 0 && x * held > Released) now = held; // a stick still leaning that way

            if (now == held)
            {
                if (held == 0 && time > MaxGap) tapped = 0;
                return false;
            }

            if (now == 0) tapped = time <= MaxHold ? held : 0;
            bool second = now != 0 && held == 0 && now == tapped && time <= MaxGap;
            if (now != 0) tapped = 0;
            held = now;
            time = 0f;
            return second;
        }

        public void Reset() { held = tapped = 0; time = 0f; }
    }
}
