using System;

namespace FunkyMonkey
{
    /// <summary>
    /// The last thing before the loudspeaker: nothing leaves louder than the ceiling. What stays below it passes bit for bit, only 1.3 ms later.
    /// It looks that far ahead, so the level is already down when the peak arrives and no corner is cut off. Engine-free; allocates nothing after construction.
    /// </summary>
    public sealed class SafetyCeiling
    {
        public const float Ceiling = 0.8913f;   // -1 dBFS
        /// <summary>Samples per channel by which everything is late.</summary>
        public const int Delay = Window - 1;
        private const int Window = 64, MostChannels = 8;
        private const double ReleaseSeconds = 0.05;

        private readonly float[] late = new float[Window * MostChannels];
        private readonly float[] need = new float[Window];
        private readonly double[] held = new double[Window];
        private readonly double back;
        private double level = 1, sum = Window;
        private int at, channels, needing, reduced;

        /// <summary>The lowest gain since the last look, 1 when nothing had to be done.</summary>
        public float Lowest { get; private set; } = 1f;

        public SafetyCeiling(int sampleRate)
        {
            back = 1 - Math.Exp(-1 / (ReleaseSeconds * Math.Max(8000, sampleRate)));
            Clear();
        }

        private void Clear()
        {
            Array.Clear(late, 0, late.Length);
            for (int i = 0; i < Window; i++) { need[i] = 1f; held[i] = 1; }
            level = 1;
            sum = Window;
            at = needing = reduced = 0;
        }

        public float TakeLowest()
        {
            float l = Lowest;
            Lowest = 1f;
            return l;
        }

        /// <param name="data">Interleaved, changed in place.</param>
        public void Process(float[] data, int channelCount)
        {
            if (channelCount < 1 || channelCount > MostChannels) return;
            if (channelCount != channels) { Clear(); channels = channelCount; }
            for (int i = 0; i + channelCount <= data.Length; i += channelCount)
            {
                float peak = 0f;
                for (int c = 0; c < channelCount; c++) peak = Math.Max(peak, Math.Abs(data[i + c]));
                // How far down this moment has to be, and the lowest of the window that ends here.
                if (need[at] < 1f) needing--;
                need[at] = peak > Ceiling ? Ceiling / peak : 1f;
                if (need[at] < 1f) needing++;
                double lowest = 1;
                if (needing > 0) for (int k = 0; k < Window; k++) if (need[k] < lowest) lowest = need[k];
                // Down at once, up again slowly, and exactly 1 in the end.
                level += (1 - level) * back;
                if (level > 0.99999) level = 1;
                if (lowest < level) level = lowest;
                // The mean of the window turns the step into a ramp that is all the way down when the peak comes out.
                if (held[at] < 1) reduced--;
                sum += level - held[at];
                held[at] = level;
                if (level < 1) reduced++;
                if (reduced == 0) sum = Window;

                int next = at + 1 == Window ? 0 : at + 1, row = at * MostChannels, old = next * MostChannels;
                for (int c = 0; c < channelCount; c++) late[row + c] = data[i + c];
                if (reduced == 0) for (int c = 0; c < channelCount; c++) data[i + c] = late[old + c];
                else
                {
                    float gain = (float)Math.Min(1, sum / Window);
                    if (gain < Lowest) Lowest = gain;
                    for (int c = 0; c < channelCount; c++) data[i + c] = late[old + c] * gain;
                }
                at = next;
            }
        }
    }
}
