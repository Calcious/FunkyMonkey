using System;

namespace FunkyMonkey.UI
{
    /// <summary>One lamp: where it hangs, where its light falls and how wide.</summary>
    public struct FinishBeam { public float FromX, FromY, ToX, ToY, Half; }

    /// <summary>What the light behind a finishing screen looks like at one moment.</summary>
    public struct FinishLight
    {
        /// <summary>Strength of the rays, 0 to 3, and how far they have turned, in turns.</summary>
        public int Rays;
        public float Turn;
        /// <summary>1 is full light, 0 is dark.</summary>
        public float Power;
        public FinishBeam[] Beams;
        /// <summary>Spots of a mirror ball, and how far they have wandered, in turns.</summary>
        public int Spots;
        public float SpotTurn;
        public FinishRecord Record;
        public float RecordX, RecordY, RecordTurn;
    }

    public enum FinishRecord { None, Brush, Vinyl, Gold }

    /// <summary>
    /// Paints sun rays, lamps, mirror ball spots and the turning record straight into pixels. No picture files, no soft edges: fades are dithered.
    /// Colors are packed as RGBA bytes, the first row is the top one.
    /// </summary>
    public sealed class FinishLights
    {
        public const int RecordRadius = 84;
        private const int Directions = 4096, Wedge = Directions / 32;
        private static readonly byte[] bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

        public readonly int Width, Height;
        public readonly uint[] Pixels;
        private readonly int left, top;
        private readonly ushort[] direction;
        private readonly byte[] strength;
        private readonly byte[] row;
        private readonly uint[] colors = new uint[16];
        private readonly uint tint, second;
        // Distance and direction from the middle of the record: worked out once, looked up in every picture.
        private static readonly float[] far = new float[(RecordRadius * 2 + 1) * (RecordRadius * 2 + 1)], around = new float[far.Length];

        static FinishLights()
        {
            for (int y = -RecordRadius, i = 0; y <= RecordRadius; y++)
                for (int x = -RecordRadius; x <= RecordRadius; x++, i++)
                {
                    far[i] = (float)Math.Sqrt(x * x + y * y);
                    around[i] = (float)(Math.Atan2(y, x) / (2 * Math.PI)) + 1f;
                }
        }

        /// <param name="centerX">Where the rays come from, in the 640x360 frame.</param>
        /// <param name="color">0xRRGGBB of the boss; the other one colors the lamps.</param>
        public FinishLights(int width, int height, int centerX, int centerY, int color, int lamps)
        {
            Width = width; Height = height; tint = (uint)color; second = (uint)lamps;
            left = (width - UiLayout.Width) / 2; top = (height - UiLayout.Height) / 2;
            Pixels = new uint[width * height]; direction = new ushort[width * height]; strength = new byte[width * height]; row = new byte[width];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    double dx = x - left - centerX + .5, dy = y - top - centerY + .5, r = Math.Sqrt(dx * dx + dy * dy);
                    direction[y * width + x] = (ushort)((int)((Math.Atan2(dy, dx) / (2 * Math.PI) + 1) * Directions) % Directions);
                    strength[y * width + x] = (byte)Math.Max(0, Math.Min(3, (int)(3.6 - r / 190 + Bayer(x, y) - .5)));
                }
        }

        private static double Bayer(int x, int y) => (bayer[(y & 3) * 4 + (x & 3)] + .5) / 16;

        public static uint Pack(uint rgb, byte alpha = 255) => (uint)alpha << 24 | (rgb & 255) << 16 | (rgb & 0xFF00) | rgb >> 16 & 255;

        public static uint Mix(uint a, uint b, double t)
        {
            uint Part(int shift) { double x = a >> shift & 255, y = b >> shift & 255; return (uint)(x + (y - x) * t) << shift; }
            return Part(16) | Part(8) | Part(0);
        }

        public void Paint(in FinishLight light)
        {
            const uint ink = 0x080B12;
            double[] rays = { 0, .1, .2, .32 }, lamp = { 0, .16, .34, .5 };
            for (int b = 0; b < 4; b++)
                for (int r = 0; r < 4; r++)
                    colors[b * 4 + r] = Pack(Mix(Mix(ink, tint, rays[r] * light.Power), second, lamp[b] * (.4 + .6 * light.Power)), (byte)(b + r == 0 ? 246 : 252));
            int turn = (int)(light.Turn * Directions) & Directions - 1, most = Math.Max(0, Math.Min(3, light.Rays));
            for (int y = 0; y < Height; y++)
            {
                int at = y * Width;
                for (int x = 0; x < Width; x++)
                {
                    int s = Math.Min(most, strength[at + x]);
                    row[x] = (byte)((direction[at + x] + turn) / Wedge % 2 == 0 ? s : Math.Max(0, s - 2));
                }
                if (light.Beams != null) foreach (FinishBeam beam in light.Beams) PaintBeam(beam, y);
                for (int x = 0; x < Width; x++) Pixels[at + x] = colors[row[x]];
            }
            for (int i = 0; i < light.Spots; i++) PaintSpot(i, light.SpotTurn);
            if (light.Record != FinishRecord.None) PaintRecord(light);
        }

        private void PaintBeam(in FinishBeam b, int y)
        {
            double u = (y - top - b.FromY) / (b.ToY - b.FromY);
            if (u < 0) return;
            double middle, half;
            if (u <= 1) { middle = b.FromX + (b.ToX - b.FromX) * u; half = 4 + (b.Half - 4) * u; }
            else
            {
                double down = (y - top - b.ToY) / 9;   // the pool of light on the floor
                if (down > 1) return;
                middle = b.ToX; half = b.Half * Math.Sqrt(1 - down * down);
            }
            int from = Math.Max(0, (int)Math.Ceiling(middle + left - half)), to = Math.Min(Width - 1, (int)Math.Floor(middle + left + half));
            for (int x = from; x <= to; x++)
            {
                double edge = (half - Math.Abs(x - left - middle)) / Math.Max(1, half * .35);
                if (edge < 1 && edge < Bayer(x, y)) continue;
                row[x] = (byte)Math.Min(12 + (row[x] & 3), row[x] + 4);
            }
        }

        private void PaintSpot(int i, float turn)
        {
            double a = i * 2.399 + turn * 2 * Math.PI, far = 60 + i * 53 % 260;
            int cx = left + 100 + (int)(Math.Cos(a) * far * 1.7), cy = top + 30 + (int)(Math.Abs(Math.Sin(a)) * far), rx = 4 + i % 3, ry = 2 + i % 2;
            uint color = Pack(Mix(0x080B12, i % 3 == 0 ? tint : second, .55), 240);
            for (int y = -ry; y <= ry; y++)
                for (int x = -rx; x <= rx; x++)
                    if (x * x * ry * ry + y * y * rx * rx <= rx * rx * ry * ry && cx + x >= 0 && cy + y >= 0 && cx + x < Width && cy + y < Height) Pixels[(cy + y) * Width + cx + x] = color;
        }

        private void PaintRecord(in FinishLight light)
        {
            const int R = RecordRadius;
            bool gold = light.Record == FinishRecord.Gold;
            int cx = left + (int)light.RecordX, cy = top + (int)light.RecordY;
            uint body = gold ? 0x9A6418u : 0x14161Du, groove = gold ? 0xC98A24u : 0x232732u, shine = gold ? 0xFFE08Au : 0x4A5162u, rim = gold ? 0xFFF0B0u : Mix(0x14161D, tint, .75);
            for (int y = -R; y <= R; y++)
            {
                if (cy + y < 0 || cy + y >= Height) continue;
                for (int x = -R; x <= R; x++)
                {
                    if (cx + x < 0 || cx + x >= Width) continue;
                    int at = (y + R) * (R * 2 + 1) + x + R;
                    double r = far[at];
                    if (r > R) continue;
                    double a = around[at], own = (a + 1 - light.RecordTurn % 1f) % 1;
                    uint c;
                    if (light.Record == FinishRecord.Brush)
                    {
                        // One brush stroke all around: heavy where it starts, dry where it ends.
                        double way = (a + .1) % 1, thick = 9 - way * 6;
                        if (Math.Abs(r - R + 9) > thick / 2 || way > .94 || way > .6 && (int)(r * 2) * 7 % 5 < (way - .6) * 9) continue;
                        c = Mix(0x080B12, tint, .55);
                    }
                    else if (r > R - 2) c = rim;
                    else if (r < 3) c = 0x0B1418;
                    else if (r < 29)
                    {
                        c = r > 27 ? gold ? 0x7A1048u : 0xF2B134u : gold ? 0xF0227Au : tint;
                        if (r > 11 && r < 22 && own < .5 && (int)r % 4 < 2) c = 0xF3E3C3;      // the print on the label
                        else if (own >= .5 && r <= 27) c = Mix(c, 0x0B1418, .35);
                    }
                    else
                    {
                        int ring = (int)r;
                        c = ring == 48 || ring == 66 ? 0x0B0C10 : ring % 3 == 0 ? groove : body;
                        double light1 = Math.Abs((a * 2 + .25) % 1 - .5), glint = Math.Abs((own * 2) % 1 - .5);
                        if (light1 < .055 || light1 < .1 && Bayer(x + R, y + R) < .45) c = Mix(c, shine, ring % 3 == 0 ? .8 : .45);
                        else if (glint < .02) c = Mix(c, gold ? 0xFFF0B0u : tint, .5);
                    }
                    Pixels[(cy + y) * Width + cx + x] = Pack(c);
                }
            }
        }
    }
}
