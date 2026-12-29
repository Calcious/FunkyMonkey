using System;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The build as a record cut into equal slices, one per combo step, in the colors of the moves' owners.
    /// Decides the color of every pixel. Engine-free, so UiForge draws the same picture in its mocks.
    /// </summary>
    public static class BonusPie
    {
        private const int Ink = 0x0B1418, Gold = 0xF2B233, Cream = 0xF3E3C3;
        private const double Rim = 1.5, Cut = .8, Hub = .3, Hole = .1, Shine = .87;

        /// <param name="colors">One 0xRRGGBB per slice, clockwise from the top.</param>
        /// <param name="lit">The slice being looked at, or -1.</param>
        /// <returns>0xRRGGBB, or -1 outside the record.</returns>
        public static int ColorAt(int x, int y, int size, int[] colors, int lit)
        {
            double r = size / 2.0, dx = x + .5 - r, dy = y + .5 - r, d = Math.Sqrt(dx * dx + dy * dy);
            if (d > r) return -1;
            if (d > r - Rim || colors.Length == 0) return Ink;
            double share = d / r;
            if (share < Hole) return Ink;
            if (share < Hub - .05) return Gold;
            if (share < Hub) return Ink;

            double turn = Math.Atan2(dx, -dy) / (2 * Math.PI);
            if (turn < 0) turn += 1;
            double at = turn * colors.Length;
            int slice = Math.Min(colors.Length - 1, (int)at);
            double toCut = Math.Min(at - slice, slice + 1 - at) / colors.Length * 2 * Math.PI * d;
            if (colors.Length > 1 && toCut < Cut) return Ink;

            int color = colors[slice];
            if (slice == lit) color = MoveBrand.Mix(color, Cream, .5);
            if (share > Shine) return MoveBrand.Mix(color, Cream, .4);
            bool groove = (int)(share * 14) % 3 == 0;
            return groove ? MoveBrand.Mix(color, Ink, .28) : color;
        }
    }
}
