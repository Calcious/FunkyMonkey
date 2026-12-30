using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>
/// The diva as she hangs on her own walls: posters, neon signs, statues, holograms, screens. One drawing for each pose, kept as parts instead of colors, so that every place can dress it in its own light.
/// </summary>
public static class Diva
{
    public enum Part { None, Skin, Plume, Jacket, Gold, Black, Crest, Shade, Boot, Blade, Suit }
    public enum Pose { Kick, Bird, Bust, Bow, Spin }
    const int N = 512; const double K = N / 100.0;
    static readonly Dictionary<Pose, PixelCanvas> made = new();
    /// <summary>Part in R, light 0 to 255 in G. The box is 100 x 100, feet at 97, facing right.</summary>
    static PixelCanvas Map(Pose p) { lock (made) { if (!made.TryGetValue(p, out var c)) made[p] = c = Draw(p); return c; } }

    /// <summary>What lies at u, v of the box (0 to 1), and how much light it gets.</summary>
    public static (Part part, double lit) At(Pose p, double u, double v) { if (u < 0 || v < 0 || u >= 1 || v >= 1) return default; var q = Map(p).Px[(int)(v * N) * N + (int)(u * N)]; return q.A == 0 ? default : ((Part)(q.R / 10), q.G / 255.0); }

    /// <summary>Stands with the middle of the box at cx and its foot line at foot. size is the height of the box in pixels.</summary>
    public static void Put(PixelCanvas c, Pose p, double cx, double foot, double size, Func<Part, double, int, int, Rgba> look, bool flip = false)
    {
        double x0 = cx - size / 2, y0 = foot - size * .97; Map(p); c.Shade((int)x0, (int)y0, (int)(x0 + size), (int)(y0 + size), (x, y) => { double u = (x + .5 - x0) / size; var (q, l) = At(p, flip ? 1 - u : u, (y + .5 - y0) / size); return q == Part.None ? Rgba.Clear : look(q, l, x, y); });
    }
    /// <summary>Her own colors.</summary>
    public static Rgba Real(Part p, double l, int x, int y) => Pick(p switch { Part.Skin => Skin, Part.Plume => Plumes, Part.Jacket => White, Part.Gold => Gilt, Part.Black => Coal, Part.Crest => Hair, Part.Shade => Lid, Part.Boot => White, Part.Blade => Edge, _ => Coal }, l, x, y, .3);
    static readonly Rgba[] Skin = Ramp("6A1050 A81A70 E04094 FF69BA FFA8D8"), Plumes = Ramp("4A0C48 8A1470 C81890 FF1493 FF69BA FFB6E8"), White = Ramp("5C5488 9A92C0 D8D0EC FFFFFF"), Gilt = Ramp("7A4A10 C8901C FFD700 FFF4B0"), Coal = Ramp("0C0A18 1A1A2A 2B2B40 56567C"), Hair = Ramp("70105C C01480 FF1493 FF69BA"), Lid = Ramp("0A5AB0 00BFFF 80F0FF"), Edge = Ramp("FF69BA 00FFFF E8FFFF");
    /// <summary>One ramp for everything: statues, shadows, screens. Parts stay apart by a step of light.</summary>
    public static Func<Part, double, int, int, Rgba> Mono(Rgba[] m, double tone = 0, double gain = 1) => (p, l, x, y) => Pick(m, tone + gain * (l * .62 + p switch { Part.Jacket or Part.Boot => .3, Part.Gold or Part.Blade => .38, Part.Skin => .16, Part.Crest => .1, Part.Shade => .3, Part.Black or Part.Suit => -.12, _ => .02 }), x, y, .4);
    /// <summary>Only the edge of the figure as a line of light, th pixels thick.</summary>
    public static void Line(PixelCanvas c, Pose p, double cx, double foot, double size, Rgba core, Rgba glow, double th = 1.3, int reach = 5, int alpha = 110, bool flip = false, bool parts = true)
    {
        int n = (int)size + 2 * reach + 6; var s = new PixelCanvas(n, n); double m = n / 2.0; var id = new int[n, n]; Map(p); for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { double u = (x + .5 - m) / size + .5; var q = At(p, flip ? 1 - u : u, (y + .5 - m) / size + .5).part; id[x, y] = !parts && q != Part.None ? 1 : q switch { Part.None => 0, Part.Skin or Part.Shade => 1, Part.Plume or Part.Crest => 2, Part.Jacket or Part.Gold => 3, Part.Black => 4, Part.Suit => 5, _ => 6 }; }
        var on = new bool[n, n]; int r = (int)Math.Ceiling(th); for (int y = r; y < n - r; y++) for (int x = r; x < n - r; x++) { bool e = false; for (int j = -r; j <= r && !e; j++) for (int i = -r; i <= r && !e; i++) if (i * i + j * j <= th * th && (id[x + i, y + j] == 0 != (id[x, y] == 0) || parts && id[x, y] > id[x + i, y + j] && i * i + j * j <= 1 && id[x + i, y + j] > 0)) e = id[x, y] > 0; on[x, y] = e; }
        double ox = cx - m, oy = foot - size * .97 + size / 2 - m; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { if (on[x, y]) { c.Set((int)(ox + x), (int)(oy + y), core); continue; } if (reach < 1) continue; double best = 99; for (int j = -reach; j <= reach; j++) for (int i = -reach; i <= reach; i++) if (x + i >= 0 && y + j >= 0 && x + i < n && y + j < n && on[x + i, y + j]) best = Math.Min(best, Math.Sqrt(i * i + j * j)); if (best <= reach) { double k = Rust.Step(Math.Pow(1 - best / (reach + 1), 1.6), x, y, 4); if (k > 0) c.Set((int)(ox + x), (int)(oy + y), glow.WithAlpha((byte)(alpha * k))); } }
    }

    // ---------- the drawing ----------
    static Rgba E(Part p, double l) => new((byte)((int)p * 10), (byte)(Math.Clamp(l, 0, 1) * 255), 0);
    static PixelCanvas Draw(Pose pose)
    {
        var c = new PixelCanvas(N, N); Pt P(double x, double y) => new(x * K, y * K);
        void Limb(Part p, double x0, double y0, double x1, double y1, double r0, double r1, double add = 0) => c.Limb(P(x0, y0), P(x1, y1), r0 * K, r1 * K, (t, s) => { double dx = x1 - x0, dy = y1 - y0, l = Math.Max(.01, Math.Sqrt(dx * dx + dy * dy)); return E(p, .55 + add - s * (dy * .5 - dx * .85) / l * .4); });
        void Curve(Part p, (double x, double y)[] raw, double r0, double r1) { var ring = PixelCanvas.Smooth(raw.Prepend((raw[0].x * 2 - raw[1].x, raw[0].y * 2 - raw[1].y)).Append((raw[^1].x * 2 - raw[^2].x, raw[^1].y * 2 - raw[^2].y)).Select(z => new Pt(z.Item1, z.Item2)).ToArray(), 7); var q = ring.Skip(7).Take((raw.Length - 1) * 7 + 1).Select(z => (x: z.X, y: z.Y)).ToArray(); for (int i = 0; i + 1 < q.Length; i++) { double a = i / (q.Length - 1.0), b = (i + 1) / (q.Length - 1.0); Limb(p, q[i].x, q[i].y, q[i + 1].x, q[i + 1].y, r0 + (r1 - r0) * a, r0 + (r1 - r0) * b); } }
        // one long feather with a light spine
        void Quill(Part p, double x, double y, double deg, double len, double w, double l) { Pt o = P(x, y); c.Poly(PixelCanvas.Smooth(new[] { new Pt(0, 0), new Pt(len * .35, -w), new Pt(len * .8, -w * .8), new Pt(len, 0), new Pt(len * .75, w * .7), new Pt(len * .3, w * .8) }, 4).Select(q => o + (q * K).Rotate(deg)).ToArray(), (a, b) => { Pt q = (new Pt(a, b) - o).Rotate(-deg) * (1 / K); double u = q.X / len; return E(p, l + (Math.Abs(q.Y) < .35 ? .3 : q.Y < 0 ? .12 : -.14) - (Frac(u * 5 + Math.Abs(q.Y) / w * .8) < .16 ? .16 : 0) + u * .12); }); }
        void Fan(Part p, double x, double y, double a0, double a1, int n, double len, double w, double l = .45) { for (int i = 0; i < n; i++) { double t = n < 2 ? .5 : i / (n - 1.0); Quill(p, x, y, a0 + (a1 - a0) * t, len * (.78 + .26 * Hash(i, (int)(x * 3), 5)), w, l + (i % 2) * .1); } }
        void Wing(double x0, double y0, double x1, double y1, double x2, double y2, double hang, double len) { for (int i = 9; i >= 0; i--) { double t = i / 9.0; double px = t < .5 ? x0 + (x1 - x0) * t * 2 : x1 + (x2 - x1) * (t * 2 - 1), py = t < .5 ? y0 + (y1 - y0) * t * 2 : y1 + (y2 - y1) * (t * 2 - 1); Quill(Part.Plume, px, py, hang + (t - .5) * 34, len * (1.05 - Math.Abs(t - .45) * .7), 2.5, .4 + i % 2 * .12); } Limb(Part.Plume, x0, y0, x1, y1, 3.2, 2.6, .1); Limb(Part.Plume, x1, y1, x2, y2, 2.6, 1.6, .1); Limb(Part.Skin, x2, y2, x2 + (x2 - x1) * .16, y2 + (y2 - y1) * .16, 1.6, 1.3, .1); }
        void Star(double x, double y, double r, Part p) => c.Poly(Enumerable.Range(0, 10).Select(i => P(x, y) + new Pt(0, -(i % 2 == 0 ? r : r * .45) * K).Rotate(i * 36)).ToArray(), (a, b) => E(p, a < x * K ? .9 : .6));
        void Head(double x, double y, double s, double deg)
        {
            Pt H(double a, double b) => P(x, y) + (new Pt(a, b) * (s * K)).Rotate(deg); Rgba F(Part p, double l) => E(p, l); foreach (var (a, len) in new[] { (-206.0, 9.0), (-188, 12), (-170, 13.5), (-150, 15), (-130, 15), (-110, 13.5), (-92, 11), (-74, 7.5) }) { Pt o = H(-1.6, -1.6), d = new Pt(1, 0).Rotate(a + deg), n = new(-d.Y, d.X); double L = len * s * K, w = 2.0 * s * K; c.Poly(new[] { o + n * w, o + d * (L * .55) + n * (w * .75), o + d * L, o + d * (L * .5) - n * (w * .9), o - n * w }, (px, py) => { Pt q = new Pt(px, py) - o; double side = q.X * n.X + q.Y * n.Y; return F(Part.Crest, .5 + (side < 0 ? .26 : -.2) + (q.Length / L) * .2); }); }
            c.Ellipse(H(0, 0), 5.2 * s * K, 4.7 * s * K, (u, v) => F(Part.Skin, .62 - v * .3 + u * .08), deg); c.Poly(new[] { H(2.6, -3.4), H(7.4, -2.6), H(11.6, .6), H(13.4, 4.6), H(12.6, 9.4), H(10.4, 6.8), H(7.6, 4.4), H(3, 3.6) }, (a, b) => F(Part.Jacket, .6)); c.Poly(new[] { H(9.6, -1.2), H(12.2, 1.0), H(13.6, 4.8), H(12.6, 10), H(10.2, 7), H(8.6, 4.8) }, F(Part.Black, .35)); c.Limb(H(4, 1.4), H(9.6, 2.6), .35 * s * K, .35 * s * K, F(Part.Black, .3));
            c.Ellipse(H(1.9, -1.1), 2.5 * s * K, 1.7 * s * K, (u, v) => F(Part.Shade, .6 - v * .4), deg - 12); c.Ellipse(H(2.3, -.8), 1.0 * s * K, .8 * s * K, F(Part.Black, .1)); c.Limb(H(-4.6, -1.8), H(2.4, -4.6), .8 * s * K, .8 * s * K, F(Part.Gold, .85)); Pt e = H(-2.6, 2.6) * (1 / K); Star(e.X, e.Y, 2.2 * s, Part.Gold); Pt g = H(1.4, -4.9) * (1 / K); Star(g.X, g.Y, 2.1 * s, Part.Gold);
        }
        void Boot(double x0, double y0, double x1, double y1, double tx, double ty) { double dx = x1 - x0, dy = y1 - y0, l = Math.Sqrt(dx * dx + dy * dy); Limb(Part.Boot, x0, y0, x1, y1, 2.7, 1.9, .16); Limb(Part.Gold, x0 - dy / l * 2.6, y0 + dx / l * 2.6, x0 + dy / l * 2.6, y0 - dx / l * 2.6, .9, .9, .3); Limb(Part.Boot, x1, y1, tx, ty, 1.9, 1.1, .1); Limb(Part.Gold, x0 + dx * .45 - dy / l * 1.6, y0 + dy * .45 + dx / l * 1.6, x0 + dx * .45 + dy / l * 1.6, y0 + dy * .45 - dx / l * 1.6, .55, .55, .3); Limb(Part.Blade, x0 + dy / l * -3.1 + dx * .1, y0 - dx / l * -3.1 + dy * .1, x1 + dy / l * -2.6 + dx * .2, y1 - dx / l * -2.6 + dy * .2, .8, .3, .3); }
        void Heel(double x, double y, double fx, double fy) => Limb(Part.Boot, x, y, fx, fy, 1.0, .45, .1);
        void Body(double hx, double hy, double cx, double cy, double lean) { Fan(Part.Plume, hx - 1, hy - 1, 100 + lean, 196 + lean, 7, 19, 2.7); Limb(Part.Suit, hx, hy, cx, cy, 4.3, 5.2); Limb(Part.Suit, hx, hy, hx + .5, hy + 3, 4.4, 3.4); Limb(Part.Gold, hx - 4.3, hy - 2.6, hx + 4.3, hy - 2.2, .8, .8, .3); for (int i = 0; i < 26; i++) c.Rect((int)((cx - 3 + Hash(i, 1, 4) * 6) * K), (int)((cy - 2 + Hash(i, 2, 4) * (hy - cy)) * K), (int)(.7 * K), (int)(.7 * K), E(Part.Suit, .95)); }
        void Coat(double cx, double cy) { Limb(Part.Jacket, cx - 4.2, cy - 2, cx - 4.8, cy + 9, 2.7, 1.9, .12); Limb(Part.Jacket, cx + 4.4, cy - 2, cx + 5, cy + 9, 2.4, 1.7, .05); Limb(Part.Gold, cx - 2, cy - 3, cx - 3.1, cy + 10, .55, .55, .3); Limb(Part.Gold, cx + 2.4, cy - 3, cx + 3.5, cy + 10, .55, .55, .3); foreach (int g in new[] { -1, 1 }) Fan(Part.Jacket, cx + g * 3, cy - 4, g < 0 ? 140 : 40, g < 0 ? 216 : -36, 4, 9, 2.1, .62); }
        if (pose == Pose.Bird)
        {   // the plain bird of the crest, on one leg
            Limb(Part.Skin, 47, 58, 49, 78, 1.5, 1.2); Limb(Part.Skin, 49, 78, 47, 96, 1.2, 1.2); Limb(Part.Skin, 47, 96, 53, 96.4, 1.1, .8); Limb(Part.Skin, 44, 58, 36, 70, 1.6, 1.2); Limb(Part.Skin, 36, 70, 47, 74, 1.2, 1); c.Ellipse(P(42, 50), 17 * K, 10.5 * K, (u, v) => E(Part.Plume, .55 - v * .36), -14); Fan(Part.Plume, 40, 48, 150, 196, 6, 25, 3.2); Curve(Part.Skin, new[] { (55.0, 47.0), (61, 41), (62, 34), (57, 27), (52, 21), (52, 14), (57, 9) }, 4.2, 2.5); Head(59, 10, .84, 14); return c;
        }
        if (pose == Pose.Bust)
        {   // the portrait of the posters
            Fan(Part.Jacket, 30, 74, 140, 262, 9, 30, 5, .62); Fan(Part.Jacket, 62, 78, -72, 40, 8, 27, 4.6, .56); c.Poly(new[] { P(22, 100), P(27, 74), P(44, 66), P(62, 72), P(72, 100) }, (a, b) => E(Part.Suit, Hash(a / 9, b / 9, 4) > .8 ? .95 : .4)); Limb(Part.Jacket, 30, 72, 34, 99, 5, 6, .1); Limb(Part.Gold, 37, 72, 42, 99, 1.2, 1.2, .3); Limb(Part.Jacket, 62, 74, 62, 99, 4.4, 6, .06); Curve(Part.Skin, new[] { (48.0, 82.0), (55, 72), (55, 62), (49, 53), (44, 45), (45, 36), (51, 30) }, 9.5, 6.2); Head(54, 28, 2.15, 2); return c;
        }
        if (pose == Pose.Kick)
        {   // one leg over her head's height, arms wide: the picture on every poster
            Wing(37, 37, 24, 43, 14, 36, 108, 21); Limb(Part.Skin, 42, 57, 40, 76, 3.3, 2.2); Boot(40, 76, 40.5, 92, 46, 96.4); Heel(39.6, 92, 38.4, 97); Body(42, 54, 41, 38, 6); Limb(Part.Skin, 45, 54, 62, 43, 3.4, 2.4); Boot(62, 43, 80, 30, 88, 21); Heel(80.4, 30.6, 84, 32.4); Coat(41, 38); Curve(Part.Skin, new[] { (42.0, 34.0), (46, 30), (47, 25), (43, 20), (41, 15), (44, 10.5) }, 3.1, 2.2); Head(46.5, 10, .82, 4); Wing(46, 37, 57, 32, 67, 22, 74, 15); return c;
        }
        if (pose == Pose.Bow)
        {   // the applause: one arm up, one hip out
            Wing(41, 38, 29, 45, 36, 55, 118, 17); Limb(Part.Skin, 45, 57, 38, 76, 3.2, 2.2); Boot(38, 76, 35, 92, 39.4, 96.4); Heel(34.4, 92, 32.6, 97); Limb(Part.Skin, 50, 57, 57, 75, 3.2, 2.2); Boot(57, 75, 59, 92, 65, 96.4); Heel(58.4, 92, 57, 97); Body(47.5, 55, 46, 38, 0); Coat(46, 38); Curve(Part.Skin, new[] { (46.5, 34.0), (43, 30), (43, 25), (47, 21), (48, 16), (45, 11.5) }, 3.1, 2.2); Head(47, 10.6, .82, -14); Wing(52, 37, 62, 25, 66, 9, 58, 17); return c;
        }
        // Spin: up on one toe, arms closed in a ring over her head
        Wing(44, 38, 32, 26, 42, 8, 160, 17); Limb(Part.Skin, 50, 57, 50, 76, 3.2, 2.1); Boot(50, 76, 50, 92, 51.5, 97.4); Limb(Part.Skin, 50, 56, 65, 62, 3.2, 2.3); Boot(65, 62, 53, 71, 49, 75); Body(50, 55, 49.5, 38, -10); Fan(Part.Plume, 51, 54, -10, 70, 6, 18, 2.6); Coat(49.5, 38); Curve(Part.Skin, new[] { (49.5, 34.0), (53, 30), (53.5, 26), (50.5, 22), (50, 19) }, 3, 2.2); Head(51.5, 17, .74, -4); Wing(55, 38, 67, 26, 57, 8, 20, 17); return c;
    }
    static double Frac(double v) => v - Math.Floor(v);
}
