namespace ForgeCore;

/// <summary>
/// One dented, tagged trash bin, 64x80 with its foot on the bottom row. Punk Rat hides in these, so the places and the hazards share this drawing.
/// Body and lid are separate calls: draw Body, then whatever peeks out, then Front, then Lid. Closed does all of it at rest.
/// </summary>
public static class PunkBin
{
    public const int Width = 64, Height = 80;
    /// <summary>Row of the front edge of the opening, counted from the top of the 64x80 cell. Things climbing out are hidden from here down.</summary>
    public const int MouthY = 23;
    /// <summary>Where the lid rests: middle of its lower edge, inside the cell.</summary>
    public const double LidX = 32, LidY = 22;

    static readonly Rgba[] Tin = "121217 1A1A20 2B2B34 3D3D46 5C5C6A 7E7E8F A3A3B0 C7C7D1".Split(' ').Select(Rgba.Hex).ToArray();
    static readonly Rgba[] Rust = "1C1210 33201A 5A3020 86422A B5532A D07A45".Split(' ').Select(Rgba.Hex).ToArray();
    static readonly Rgba Ink = Rgba.Hex("0C0C10"), Straw = Rgba.Hex("F0E68C"), Toxic = Rgba.Hex("00FF7A");

    static double Hash(int x, int y, int seed) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177); h = (h ^ (h >> 13)) * 1274126177; h ^= h >> 16; return (h & 0xFFFFFF) / (double)0x1000000; } }
    static double Noise(double x, double y, int seed)
    {
        int i = (int)Math.Floor(x), j = (int)Math.Floor(y); double u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
        double a = Hash(i, j, seed), b = Hash(i + 1, j, seed), c = Hash(i, j + 1, seed), d = Hash(i + 1, j + 1, seed); return a + (b - a) * u + (c - a) * v + (a - b - c + d) * u * v;
    }
    static Rgba Pick(Rgba[] m, double t, int x, int y, double dither) { double f = Math.Clamp(t, 0, 1) * (m.Length - 1); int i = (int)f; if (f - i > .5 + (PixelCanvas.Bayer(x, y) - .5) * dither) i++; return m[Math.Min(i, m.Length - 1)]; }
    static Rgba Dim(Rgba q, double tone) => Rgba.Lerp(Ink.WithAlpha(q.A), q, tone);

    /// <summary>Left and right edge of the tin at a row of the cell: tapered, with a kick in the left flank and a bulge on the right.</summary>
    static (double l, double r) Edge(double y)
    {
        double v = (y - MouthY) / (Height - 3 - MouthY), taper = 5 * v, kick = 3.4 * Math.Exp(-Math.Pow((y - 52) / 6.5, 2)), bulge = 1.6 * Math.Exp(-Math.Pow((y - 40) / 8.0, 2)) - 2 * Math.Exp(-Math.Pow((y - 63) / 5.0, 2));
        return (8 + taper + kick, 56 - taper + bulge);
    }

    /// <summary>The whole bin at rest, lid closed. x and y are the top left corner of the 64x80 cell.</summary>
    public static void Closed(PixelCanvas c, int x, int y, double tone = 1) { Body(c, x, y, tone); Lid(c, x + LidX, y + LidY, 4, tone); }
    public static PixelCanvas Closed(double tone = 1) { var c = new PixelCanvas(Width, Height); Closed(c, 0, 0, tone); return c; }

    /// <summary>The open bin: far rim, black inside, then the front.</summary>
    public static void Body(PixelCanvas c, int x, int y, double tone = 1)
    {
        c.Ellipse(new(x + 32, y + MouthY), 26, 6.6, Dim(Ink, tone));
        c.Ellipse(new(x + 32, y + MouthY), 25, 5.6, (u, v) => Dim(u * u + v * v > .8 ? (v < 0 ? Tin[5] : Tin[3]) : v < -.35 ? Tin[2] : Ink, tone));
        Front(c, x, y, tone);
    }

    /// <summary>Only the front of the tin, from the near edge of the opening down. Draw it over anything that leans out.</summary>
    public static void Front(PixelCanvas c, int x, int y, double tone = 1)
    {
        var o = new PixelCanvas(Width, Height);
        o.Shade(0, MouthY, Width - 1, Height - 3, (a, b) =>
        {
            var (l, r) = Edge(b); double u = (a + .5 - l) / (r - l); if (u < 0 || u > 1) return Rgba.Clear;
            double lip = MouthY + 5.4 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((a + .5 - 32) / 25.5, 2))); if (b < lip) return Rgba.Clear;
            double foot = Height - 3 - 2.4 * Math.Pow(u * 2 - 1, 2); if (b > foot) return Rgba.Clear;
            // round tin lit from the upper left, with pressed ribs
            double round = .60 - Math.Pow(Math.Abs(u - .3), 1.5) * .72, k = u * 9 - Math.Floor(u * 9); double t = round + (k < .2 ? -.17 : k < .42 ? .13 : 0) - (b - 40) / 260.0;
            // two dents: a shadow on the upper side, a glint below
            foreach (var (dx, dy, s) in new[] { (17.0, 52.0, 8.5), (45, 62, 6.5) }) { double p = (a - dx) / s, q = (b - dy) / s, d = p * p + q * q; if (d < 1) t += (1 - d) * (q * .75 + p * .3 - .1); }
            bool band = b - lip < 4 || b is >= 44 and <= 46; if (band) t = round + (b - lip < 1 || b == 44 ? .26 : b - lip >= 3 || b == 46 ? -.22 : .06);
            double wear = Noise(a / 5.0, b / 6.0, 3) * .6 + Noise(a / 2.0, b / 9.0, 7) * .4 + Math.Max(0, b - 58) / 34.0; return wear > .74 ? Pick(Rust, t + .12, a, b, .4) : Pick(Tin, t, a, b, .3);
        });
        // sprayed mark in worn straw, and a scrawl nobody can read
        void Spray(Pt p, Pt q, double w, Rgba ink, double strong) { var s = new PixelCanvas(Width, Height); s.Limb(p, q, w, w * .8, ink); for (int j = 0; j < Height; j++) for (int i = 0; i < Width; i++) if (s.Get(i, j).A > 0 && o.Get(i, j).A > 0 && Hash(i, j, 5) > .07) { var g = o.Get(i, j); o.Px[j * Width + i] = Rgba.Lerp(g, ink, strong * (.45 + .55 * Math.Min(1, (g.R + g.G + g.B) / 330.0))); } }
        for (int k = 0; k < 13; k++) { double a0 = k / 13.0 * Math.PI * 2 - 1.2, a1 = (k + 1) / 13.0 * Math.PI * 2 - 1.2; Spray(new(34.5 + Math.Cos(a0) * 9.6, 56 + Math.Sin(a0) * 9.2), new(34.5 + Math.Cos(a1) * 9.6, 56 + Math.Sin(a1) * 9.2), 1.05, Straw, .85); }
        Spray(new(28, 65), new(35, 45), 1.1, Straw, .9); Spray(new(35, 45), new(41, 66), 1.1, Straw, .9); Spray(new(25, 59), new(45, 57), .95, Straw, .9); Spray(new(29, 66), new(29, 71), .6, Straw, .7); Spray(new(41, 66), new(41, 73), .6, Straw, .7);
        Pt last = new(16, 36); for (int k = 1; k < 8; k++) { Pt n = new(16 + k * 2.4, k % 2 == 0 ? 37.5 : 33 + k % 3); Spray(last, n, .6, Toxic, .5); last = n; }
        // carrying handles and a skid ring
        foreach (int s in new[] { 0, 1 }) { double hx = s == 0 ? 6.5 : 58.5; o.Limb(new(hx, 34), new(hx, 40), 1.4, 1.4, Tin[s == 0 ? 6 : 3]); o.Rect(s == 0 ? 7 : 54, 32, 4, 2, Tin[4]); o.Rect(s == 0 ? 7 : 54, 41, 4, 2, Tin[3]); }
        o.Shade(12, Height - 4, 51, Height - 2, (a, b) => { double u = (a - 11.5) / 40; return b - (Height - 2) > -2.2 * Math.Pow(u * 2 - 1, 2) + .2 ? Rgba.Clear : Pick(Tin, .5 - Math.Abs(u - .3) * .5, a, b, .2); });
        o.Outline(Ink); for (int j = 0; j < Height; j++) for (int i = 0; i < Width; i++) { var q = o.Get(i, j); if (q.A > 0) c.Set(x + i, y + j, Dim(q, tone)); }
    }

    /// <summary>The loose lid. cx and cy are the middle of its lower edge; degrees tilts it (positive: right side down).</summary>
    public static void Lid(PixelCanvas c, double cx, double cy, double degrees = 0, double tone = 1)
    {
        var o = new PixelCanvas(Width + 16, Width + 16); double mx = o.Width / 2.0, my = o.Height / 2.0; Pt At(double u, double v) => new Pt(mx, my) + new Pt(u, v).Rotate(degrees);
        // handle, dome, turned-down rim
        Pt h = At(-6, -11); for (int k = 1; k <= 8; k++) { double a = k / 8.0 * Math.PI; Pt n = At(-Math.Cos(a) * 6, -11 - Math.Sin(a) * 5.4); o.Limb(h, n, 1.4, 1.4, k < 5 ? Tin[7] : Tin[4]); h = n; }
        o.Shade(0, 0, o.Width - 1, o.Height - 1, (a, b) =>
        {
            Pt p = (new Pt(a + .5, b + .5) - new Pt(mx, my)).Rotate(-degrees); double u = p.X / 28; if (Math.Abs(u) > 1) return Rgba.Clear; double top = -3.4 - 9 * Math.Sqrt(Math.Max(0, 1 - u * u * 1.02)), low = 2.6 * Math.Sqrt(1 - u * u);
            if (p.X > 12 && p.X < 21) top += 2.4 * Math.Sin((p.X - 12) / 9 * Math.PI);                      // someone stood on it
            if (p.Y < top || p.Y > low + 1) return Rgba.Clear; double round = .7 - Math.Pow(Math.Abs(u + .34), 1.5) * .5;
            if (p.Y > low - 3.4) return Pick(Tin, round + (p.Y < low - 2.4 ? .28 : p.Y > low ? -.26 : .02), a, b, .3);
            double t = round + (p.Y - top < 1.2 ? .26 : -.02) - (p.Y + 8) * .035; double ring = Math.Sqrt(u * u * 1.2 + Math.Pow((p.Y + 5) / 9, 2)); if (ring is > .62 and < .72) t -= .16;
            return Noise(p.X / 5.0 + 20, p.Y / 3.0 + 20, 11) > .73 ? Pick(Rust, t + .08, a, b, .4) : Pick(Tin, t, a, b, .3);
        });
        o.Outline(Ink); int ox = (int)Math.Round(cx - mx), oy = (int)Math.Round(cy - my); for (int j = 0; j < o.Height; j++) for (int i = 0; i < o.Width; i++) { var q = o.Get(i, j); if (q.A > 0) c.Set(ox + i, oy + j, Dim(q, tone)); }
    }
}
