using System;

namespace FunkyMonkey
{
    /// <summary>How a turn of the katana wheel sounds under a quick hand: a little higher and a little softer with every press in a row. Engine-free, SoundForge measures with it.</summary>
    public static class WheelTouch
    {
        /// <summary>Presses that come this soon after the last belong together.</summary>
        public const float RowSeconds = 0.45f;

        /// <param name="row">How many turns came quickly before this one.</param>
        /// <param name="places">How far it goes; the sign does not matter.</param>
        public static float Pitch(int row, int places) => Math.Min(1.3f, 1f + 0.03f * Math.Min(row, 5) + 0.05f * Math.Max(0, Math.Abs(places) - 1));

        public static float Gain(int row) => Math.Max(0.55f, 1f - 0.09f * row);
    }
}
