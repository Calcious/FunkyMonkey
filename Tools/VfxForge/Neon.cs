using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// Synth Hawk and the moves Funky learns from him. Three rules keep the set apart: cyan leads and pink is only the ghost one step beside it,
/// every shape is straight (lines, chevrons, diamonds, facets), and nothing burns or thins out: it breaks into scanlines.
/// A dark violet edge keeps the light readable on bright stages. Offsets in the comments are pixels from the pivot, y up.
/// </summary>
public static class Neon
{
    static readonly Rgba White = Rgba.Hex("FFFFFF"), Ice = Rgba.Hex("D6FBFF"), Cyan = Rgba.Hex("35E6FF"), Blue = Rgba.Hex("1E8FE0"), Violet = Rgba.Hex("5B2BC4"),
        Indigo = Rgba.Hex("1C1650"), Pink = Rgba.Hex("FF3DA5"), Hawk = Rgba.Hex("9B6CFF");

    public static IEnumerable<Effect> All()
    {
        // The boss's stamp: the bird of icon_synth. Size, beat and place as mark_metal_goat; it leaves like a screen switched off.
        yield return Effect.Make("mark_synth_hawk", 88, 88, 6, 12, (c, i, _) =>
        {
            double size = new[] { 66, 57, 54, 54, 54, 54 }[i]; var art = new PixelCanvas(88, 88); Bird(art, 44, 44, size);
            if (i == 0) art = art.Silhouette(Ice);
            else { art.Rim(0, -1, Cyan); art.Rim(-1, 0, Cyan); }
            art.Outline(i == 0 ? White : Cyan, true); if (i is > 0 and < 4) art.Outline(i == 1 ? Ice : Hawk); art.Outline(Indigo);
            if (i >= 4) art = Glitch(art, i - 3, 3, 71);
            c.Blit(art, 0, 0);
            if (i == 1) foreach (int m in new[] { -1, 1 }) Lens(c, new(44 + m * 22, 30), new(44 + m * 38, 30), 4, .2, White, Cyan);
        }).With(reducedStart: 1);

        // Contact: a long flat streak through a diamond. Funky's star is an upright cross and the goat's a crooked X.
        yield return Effect.Make("hit_neon", 128, 96, 7, 24, (c, i, t) =>
        {
            const double x = 64, y = 48; double[] streak = [40, 62, 60, 52, 40, 26, 0], w = [16, 14, 10, 7, 4, 2.5, 0];
            if (i > 0) { double r = 12 + Out(t) * 30; Square(c, x, y, r + 1.6, Math.Max(4, 8 - i * .8), Violet, i > 3 ? .28 + i * .06 : 0); Square(c, x + 2, y + 1, r, 2, Pink, i > 3 ? .45 : 0); Square(c, x, y, r, Math.Max(1.4, 5 - i * .8), i < 3 ? Ice : Cyan, i > 3 ? .3 + i * .06 : 0); }
            for (int k = 0; k < 6; k++) // splinters of glass
            {
                double a = new[] { -58, -122, -32, -148, 48, 132 }[k], d = 12 + Out(t) * 34; if (i is 0 or > 5) continue;
                Tri(c, new Pt(x, y) + new Pt(d, 0).Rotate(a), a, 9 - i * 1.2, k % 3 == 2 ? Pink : Cyan, k % 3 == 2 ? Pink : Ice);
            }
            if (streak[i] > 0) { Beam2(c, new(x - streak[i], y), new(x + streak[i], y), w[i], i); if (i < 4) Beam2(c, new(x, y - streak[i] * .55), new(x, y + streak[i] * .55), w[i] * .7, i); }
            if (i < 2) { Square(c, x, y, 15 - i * 3, 99, Cyan); Square(c, x, y, 12 - i * 3, 99, White); }
        }).With(unscaled: true, reducedStart: 2);

        // Laser Draw, x -132..36: he already stands at the far end. One line, and the picture slips along it as if the air were cut.
        yield return Effect.Make("slash_laser_draw", 176, 64, 9, 26, (c, i, _) =>
        {
            const double y = 32; double[] w = [3, 17, 13, 9, 6, 4, 3, 2, 2]; double slip = i < 2 ? 0 : Math.Min(6, (i - 1) * 2.5), left = i == 0 ? 60 : 4;
            if (i is > 0 and < 7) for (int k = 0; k < 6; k++) // the grid he blinked through
            {
                double px = 18 + k * 25, h = (i < 3 ? 15 : 15 - (i - 2) * 3.5) * (k % 2 == 0 ? 1 : .6); if (h < 2) continue;
                c.Rect((int)px, (int)(y - h), 1, (int)(h * 2), Blue); c.Rect((int)px - 3, (int)(y - h), 7, 1, k % 2 == 0 ? Cyan : Pink); c.Rect((int)px - 3, (int)(y + h), 7, 1, k % 2 == 0 ? Cyan : Pink);
            }
            var a = new PixelCanvas(176, 64); Lens(a, new(left, y + 3), new(166, y + 3), w[i] * .7, .7, Pink, Pink); Beam2(a, new(left, y), new(172, y), w[i], 0, .72);
            if (i < 2) c.Blit(a, 0, 0);
            else for (int q = 0; q < 64; q++) for (int x = 0; x < 176; x++)
            {
                if (i > 4 && Hash(x / 7, 81 + q / 32) < (i - 4) * .22) continue;
                c.Set(x + (int)(q < 32 ? slip : -slip), q + (q < 32 ? -(int)(slip * .3) : (int)(slip * .3)), a.Get(x, q));
            }
            if (i is 1 or 2) { Star4(c, 160, y, 22 - i * 5); }
            Bits(c, i, 9, 88, y, 74, 14, 12, 83);
        }, pivotX: 136, pivotY: 32);

        // Neon Cross, middle of the X at (36, 0): three talons down, three talons up. Both stay lit until the X pops.
        yield return Talons("slash_neon_cross_1", 1, 14);
        yield return Talons("slash_neon_cross_2", -1, 12);

        // The X bursts. Pivot in the middle of the X.
        yield return Effect.Make("cross_pop", 128, 128, 9, 24, (c, i, t) =>
        {
            Pt m = new(64, 64); double[] arm = [34, 42, 0, 0, 0, 0, 0, 0, 0];
            if (i > 0) { double r = 16 + Out(t) * 44; Square(c, 64, 64, r + 1.6, Math.Max(4, 11 - i * 1.1), Violet, i > 4 ? .13 + (i - 4) * .12 : 0); Square(c, 66, 65, r, 2, Pink, i > 4 ? .3 + (i - 4) * .12 : 0); Square(c, 64, 64, r, Math.Max(1.4, 8 - i * 1.1), i < 3 ? White : i < 5 ? Ice : Cyan, i > 4 ? .15 + (i - 4) * .12 : 0); }
            for (int k = 0; k < 4; k++)
            {
                double a = k * 90 + 45; Pt d = new Pt(1, 0).Rotate(a);
                if (arm[i] > 0) Beam2(c, m - d * 4, m + d * arm[i], 13 - i * 2, 0, .3);
                else if (i < 8) { double at = 22 + Out(t) * 32; Lens(c, m + d * at + new Pt(-2, 2), m + d * Math.Min(84, at + 36 - i * 2) + new Pt(-2, 2), 10 - i, .3, Pink, Pink); Beam2(c, m + d * at, m + d * Math.Min(84, at + 36 - i * 2), 12 - i * 1.3, i, .3); }
            }
            if (i < 3) { Square(c, 64, 64, 20 - i * 5, 99, Cyan); Square(c, 64, 64, 16 - i * 5, 99, White); }
            Bits(c, i, 9, 64, 64, 46, 40, 18, 91); if (i > 6) Scan(c, i, 3);
        }).With(reducedStart: 2);

        // Afterimage Array, x 0..62: one stiff, cornered cut. The game plays it once per afterimage, each a step ahead of the last.
        yield return Effect.Make("slash_afterimage", 160, 120, 8, 24, (c, i, _) =>
        {
            double[] tail = [-150, -150, -128, -100, -66, -34, -6, 14], head = [-70, 44, 48, 50, 52, 53, 54, 55], th = [14, 30, 26, 20, 14, 9, 6, 4];
            for (int g = 2; g > 0; g--) if (i > 0 && i < 7) Facet(c, 68 - g * 8, 60, 62, 52, tail[i] - g * 4, head[i] - g * 10, 3, [g == 1 ? Pink : Violet], i + g);
            Facet(c, 68, 60, 66, 56, tail[i], head[i], th[i] + 3, [Violet], 0); Facet(c, 68, 60, 64, 54, tail[i], head[i], th[i], [White, White, Ice, Cyan, Cyan, Blue, Violet], i);
            if (i is 1 or 2) { Pt p = new Pt(68, 60) + new Pt(62 * Math.Cos(.77), 52 * Math.Sin(.77)); Star4(c, p.X - 2, p.Y - 2, 21 - i * 5); }
            if (i > 4) Scan(c, i, i == 7 ? 2 : 3); Bits(c, i, 8, 114, 62, 34, 40, 10, 101);
        }, pivotX: 68, pivotY: 60);

        // Prism Spiral, 50 px to each side and 70 up and down: a cornered ribbon climbing round him, light split into colors at the edge. Follows him.
        yield return Effect.Make("prism_spiral", 160, 176, 13, 22, (c, i, _) =>
        {
            double grow = i == 0 ? .6 : i == 1 ? .85 : 1, end = i < 9 ? 1 : 1 - (i - 8) * .2, spin = i * 45;
            const int n = 11; Rgba[] face = [Blue, Cyan, Ice, Cyan, Cyan, Blue]; // each facet catches the light at its own angle
            foreach (bool front in new[] { false, true }) for (int arm = 0; arm < 2; arm++) for (int k = 0; k < n; k++)
            {
                double v0 = (double)k / n, v1 = (k + 1.0) / n; if (v0 < 1 - end || v1 > .4 + i * .25) continue;
                double A(int q) => (q * 45 + spin + arm * 180) * Math.PI / 180;
                Pt P(int q) { double v = (double)q / n, r = (32 + 22 * v) * grow; return new(80 + Math.Cos(A(q)) * r, 88 + (58 - v * 116) * grow + Math.Sin(A(q)) * r * .26); }
                double mid = Mod((A(k) + A(k + 1)) / 2 * 180 / Math.PI, 360); if (mid < 180 != front) continue;
                double H(double v) => (front ? 4.8 : 3) * Math.Min(1, Math.Min(v * 5 + .15, (1 - v) * 5 + .15)) * (i > 8 ? 1 - (i - 8) * .12 : 1);
                Pt a = P(k), b = P(k + 1); double h0 = H(v0), h1 = H(v1); void Band(double dy, double k0, Rgba col) => c.Poly([new(a.X, a.Y + dy - h0 * k0), new(b.X, b.Y + dy - h1 * k0), new(b.X, b.Y + dy + h1 * k0), new(a.X, a.Y + dy + h0 * k0)], col);
                if (!front) { Band(0, 1, arm == 0 ? Blue : Violet); continue; }
                Band(4, 1, Pink); Band(0, 1.3, Violet); Band(0, 1, face[(int)(mid / 30) % 6]); Band(-h0 * .6, .25, White); // white on the leading edge
            }
            for (int k = 0; k < 10; k++) // prisms fanning outward
            {
                double life = Mod(i / 7.0 + Hash(k, 111), 1), a = -90 + (k - 4.5) * 27 + 9; if (i == 0 || i > 10 && k % 2 == 0) continue; Pt p = new Pt(80, 84) + new Pt((44 + life * 30) * Math.Cos(a * Math.PI / 180), (50 + life * 28) * Math.Sin(a * Math.PI / 180));
                Tri(c, p, a, 9.5 - life * 5, k % 3 == 0 ? Pink : k % 3 == 1 ? Cyan : Hawk, White);
            }
            if (i > 9) Scan(c, i, i == 12 ? 2 : 3);
        });

        // Final Transmission, x 0..292 and 26 to each side. The rim is an equalizer, the core carries the signal away from him.
        yield return Effect.Make("transmission_beam", 296, 80, 13, 22, (c, i, _) =>
        {
            double[] half = [2, 15, 25, 23, 25, 23, 25, 24, 21, 13, 6, 3, 1.5]; double h = half[i]; int reach = i == 0 ? 210 : 292; bool full = i is > 1 and < 9;
            for (int x = 0; x < reach; x++)
            {
                double open = Math.Min(1, .3 + x / 34.0), tip = Math.Min(1, (reach - x) / (i == 0 ? 60.0 : 26.0)); int bar = x / 9;
                double eq = full && x > 26 && x < 268 ? Math.Floor(Hash(bar, 121 + i) * 4) * 2.4 : 0, top = h * open * tip; if (top < .5) top = .5;
                for (int y = 0; y < 80; y++)
                {
                    double d = Math.Abs(y + .5 - 40); if (d > top + eq + 2) continue; double q = d / Math.Max(1, top);
                    if (i > 9 && Hash(x / 11, 131) < (i - 9) * .22) continue;
                    if (d > top) { if (d > top + eq || x % 9 > 6) { if (d <= top + 1.5) c.Set(x, y, full ? Violet : Indigo); } else if ((int)d % 3 != 0) c.Set(x, y, y < 40 ? Cyan : Pink); continue; }
                    double flow = Mod(x - i * 26 - d * 1.1, 52); // chevrons racing outward
                    Rgba k = q < .34 ? White : q < .46 ? Ice : q < .8 ? full && flow < 9 ? Ice : Cyan : q < .92 ? Blue : Violet;
                    if (full && q is > .46 and < .8 && y % 4 == 0 && flow >= 9) k = Blue;
                    if (full && q >= .8 && flow is > 20 and < 34) k = Pink;
                    c.Set(x, y, k);
                }
            }
            if (i > 0 && i < 9) Star4(c, 288, 40, 9 + i % 2 * 3);
        }, pivotX: 0, pivotY: 40).With(reducedStart: 2);

        // The mouth of the beam: diamonds snapping open round the strings. Pivot in the middle; lay it over the beam's left end.
        yield return Effect.Make("beam_muzzle", 112, 112, 12, 22, (c, i, _) =>
        {
            const double m = 56; double fade = i < 8 ? 1 : 1 - (i - 7) * .2, r = i == 0 ? 46 : i == 1 ? 22 : 34 + i % 2 * 4;
            Square(c, m, m, r + 7, 2, Pink, i > 1 ? .35 : 0, i / 2 % 2 * 45); Square(c, m, m, r, 4 * fade, i < 2 ? White : Cyan, i > 7 ? .3 : 0); if (i > 1) Square(c, m, m, r * .62, 3 * fade, Ice, 0, 45);
            if (i > 0) for (int k = 0; k < 8; k++) { double a = k * 45, l = (k % 2 == 0 ? 52 : 34) * (k % 4 == 2 ? .8 : 1) * (i < 8 ? .85 + (i + k) % 2 * .15 : fade); Lens(c, new Pt(m, m), new Pt(m, m) + new Pt(l, 0).Rotate(a), 9 * fade, .25, i < 9 ? White : Ice, k % 2 == 0 ? Cyan : Pink); }
            double core = i == 0 ? 6 : 15 * fade; Square(c, m, m, core + 3, 99, Cyan); Square(c, m, m, core, 99, White);
            if (i > 9) Scan(c, i, 12 - i + 1);
        }).With(reducedStart: 2);

        // Phase Shift. Pivot at the feet. Out: he is sliced into scanlines and folds into one upright line, which closes on a point.
        yield return Effect.Make("phase_out", 80, 128, 8, 28, (c, i, _) =>
        {
            double[] wide = [19, 14, 8], high = [66, 78, 94, 108, 112, 58, 20, 0]; const double mid = 82;
            if (i < 3) Slices(c, 40, 120 - high[i], 120, wide[i], i * 4, i);
            if (i < 4) foreach (int m in new[] { -1, 1 }) Chevron(c, new(40 + m * (34 - i * 6), mid), m > 0 ? 180 : 0, 13 - i * 2, 3, i % 2 == 0 ? Cyan : Pink, null);
            double top = i < 5 ? 120 - high[i] : mid - high[i] / 2, bottom = i < 5 ? 120 : mid + high[i] / 2;
            if (i is > 1 and < 7) Beam2(c, new(40, top), new(40, bottom), new[] { 0, 0, 7, 9, 6, 5, 4 }[i], 0);
            if (i is 5 or 6 or 7) Star4(c, 40, mid, new[] { 22, 14, 6 }[i - 5]);
            Bits(c, i, 9, 40, mid, 12, 44, 10, 141);
        }, pivotY: 8);

        // In: the line drops, opens like a shutter, and a diamond of light runs off him.
        yield return Effect.Make("phase_in", 96, 128, 9, 28, (c, i, t) =>
        {
            const double mid = 82; if (i < 4) Beam2(c, new(48, i == 0 ? 40 : 6), new(48, i == 0 ? 90 : 121), new[] { 5, 8, 12, 5 }[i], 0);
            if (i is > 1 and < 7) Slices(c, 48, 50 - i, 120, new[] { 0, 0, 13, 22, 28, 32, 35 }[i], (i - 2) * 5, i, i < 3 ? 0 : new[] { 0, 0, 0, 8, 18, 26, 31 }[i]);
            if (i > 1) { double r = 12 + (i - 1) * 4.4; Square(c, 48, mid, r + 1.6, Math.Max(4, 9 - i * .7), Violet, i > 5 ? .28 + (i - 5) * .12 : 0); Square(c, 48, mid, r + 3, 1.5, Pink, i > 5 ? .5 : 0); Square(c, 48, mid, r, Math.Max(1.4, 6 - i * .7), i < 4 ? White : Cyan, i > 5 ? .3 + (i - 5) * .12 : 0); }
            if (i is > 1 and < 8) Lens(c, new(48 - 14 - i * 4, 120), new(48 + 14 + i * 4, 120), 6 - i * .7, .5, Ice, Cyan);
            Bits(c, i, 9, 48, mid, 34, 40, 12, 151);
        }, pivotY: 8).With(reducedStart: 2);

        // Neon Divebomb, pivot on the floor, 120 to each side and 150 up: a lance of light, then the sun of every eighties poster rises out of the hole.
        // One still picture that rushes up or down past the camera. y 120..560 is solid, taller than the screen; both ends are splinters.
        yield return Effect.Make("wreck_glass", 704, 680, 1, 1, (c, _, _) =>
        {
            Rgba night = Rgba.Hex("0A0B24"), chrome = Rgba.Hex("8FA3C8"), slate = Rgba.Hex("2A2C5E");
            c.Rect(0, 116, 704, 448, night);
            void Shard(double x, double y, double r, double deg, int seed, Rgba body, Rgba edge)
            {
                int n = 3 + (int)(Hash(seed, 611) * 2); var o = new List<Pt>();
                for (int k = 0; k < n; k++) o.Add(new Pt(x, y) + new Pt(r * (.55 + Hash(seed + k, 612) * .6), 0).Rotate(deg + k * 360.0 / n));
                c.Poly(o, body); for (int k = 0; k < n; k++) c.Limb(o[k], o[(k + 1) % n], .8, .8, k == 0 ? White : edge);
                c.Limb(o[0] + (new Pt(x, y) - o[0]) * .35, new Pt(x, y), .6, .6, edge);
            }
            for (int end = 0; end < 2; end++) for (int k = 0; k < 40; k++)
            {
                double x = k * 18 + Hash(k, 601 + end) * 10, reach = 30 + Hash(k, 603 + end) * 70, y = end == 0 ? 124 : 556, tip = end == 0 ? y - reach : y + reach;
                c.Poly([new(x - 16, y + (end == 0 ? 8 : -8)), new(x + 16, y + (end == 0 ? 8 : -8)), new(x + Hash(k, 605) * 20 - 10, tip)], k % 3 == 0 ? Violet : k % 3 == 1 ? Indigo : slate);
                c.Limb(new(x - 16, y), new(x + Hash(k, 605) * 20 - 10, tip), .8, .8, k % 4 == 0 ? Ice : Cyan);
            }
            for (int k = 0; k < 90; k++) Shard(Hash(k, 621) * 704, 120 + Hash(k, 622) * 440, 26 + Hash(k, 623) * 40, Hash(k, 624) * 360, k * 7, k % 3 == 0 ? Violet : k % 3 == 1 ? Indigo : slate, k % 5 == 0 ? Pink : k % 2 == 0 ? Cyan : Blue);
            for (int k = 0; k < 12; k++)
            {
                Pt a = new(Hash(k, 631) * 704, 130 + Hash(k, 632) * 420), d = new Pt(50 + Hash(k, 633) * 50, 0).Rotate(Hash(k, 634) * 180);   // roof beams and neon tubes
                c.Limb(a - d, a + d, 7, 7, CorePalette.Ink); c.Limb(a - d, a + d, 5, 5, k % 3 == 0 ? (k % 2 == 0 ? Pink : Cyan) : chrome); c.Limb(a - d, a + d, 1.6, 1.6, k % 3 == 0 ? White : slate);
            }
            for (int k = 0; k < 120; k++) Diamond(c, Hash(k, 641) * 704, 20 + Hash(k, 642) * 640, k % 4 == 0 ? 2 : 1, k % 3 == 0 ? White : k % 3 == 1 ? Cyan : Pink);
        });

        yield return Effect.Make("neon_blast", 256, 184, 12, 22, (c, i, t) =>
        {
            const double x = 128, fy = 168; double[] sun = [0, 46, 70, 82, 88, 92, 95, 97, 98, 99, 100, 100, 100];
            if (i > 0) for (int k = 0; k < 11; k++) // splinters behind the sun
            {
                double a = -90 + (k - 5) * 16.5, l = (k % 2 == 0 ? 152 : 112) * (i == 1 ? .75 : 1) * (Math.Abs(k - 5) == 5 ? .8 : 1), from = Math.Max(0, i - 2) * 17 + 10; Pt d = new Pt(1, 0).Rotate(a);
                if (from < l) Lens(c, new Pt(x, fy) + d * from, new Pt(x, fy) + d * l, 17 - i * 1.7, .35, i < 5 ? White : Ice, k % 2 == 0 ? Cyan : i < 5 ? Pink : Violet, Indigo);
            }
            double R = sun[i], hollow = i < 4 ? 0 : Math.Min(R - 1.5, 26 + (i - 4) * 12);
            if (R > 0) for (int y = 0; y < fy; y++) for (int q = 0; q < 256; q++)
            {
                double dx = q + .5 - x, dy = fy - y - .5, r = Math.Sqrt(dx * dx + dy * dy); if (r > R || r < hollow) continue; double up = dy / R;
                double slat = Mod(dy + i * 1.5, 11), gap = i < 2 ? 0 : (1 - up) * 5 + (i - 2) * .75; if (slat < gap && up < .93) continue;
                if (i > 8 && Hash((int)(q / 9), (int)(dy / 11) + 161) < (i - 8) * .24) continue;
                c.Set(q, y, r > R - 1.5 ? i < 4 ? White : Cyan : i == 1 ? White : up > .74 ? Ice : up > .4 ? Cyan : up > .2 ? Blue : up > .1 ? Violet : Pink);
            }
            if (i < 4) Beam2(c, new(x, 0), new(x, fy + 4), new[] { 16, 30, 14, 5 }[i], 0, .8);
            double run = i == 0 ? 40 : Math.Min(126, 70 + i * 12); if (i < 11) { Lens(c, new(x - run, fy + 3), new(x + run, fy + 3), Math.Max(1.6, 13 - i * 1.4), .5, i < 5 ? White : Ice, Cyan, Violet); }
            if (i is > 0 and < 10) for (int k = 1; k < 3; k++) { int w = (int)(run * (1 - k * .16)); for (int q = -w; q < w; q++) if (Mod(q, 16) < 12 - i * .7) c.Set((int)x + q, (int)fy + 5 + k * 4, k == 1 ? Pink : Violet); }
            for (int k = 0; k < 18; k++) // glass
            {
                if (i < 2 || t > .55 + Hash(k, 163) * .45) continue; double a = -90 + (k - 8.5) * 9.4, d = 40 + Out(t) * (60 + Hash(k, 164) * 34); Pt p = new Pt(x, fy) + new Pt(d, 0).Rotate(a) + new Pt(0, t * t * 34);
                if (p.Y < fy - 2) Tri(c, p, a + t * 260 * (k % 2 == 0 ? 1 : -1), 8.5 - t * 5, k % 4 == 0 ? Pink : Cyan, k % 4 == 0 ? Pink : White);
            }
        }, pivotX: 128, pivotY: 16).With(reducedStart: 3);

        // Critical hit, in Funky's colors: a clean round shockwave, 5 units across at the end. Round on purpose; every hawk ring is a diamond.
        yield return Effect.Make("critical_wave", 176, 176, 12, 24, (c, i, t) =>
        {
            const double m = 88; double r = i == 0 ? 20 : 26 + Out(i / 11.0) * 56, w = Math.Max(1.6, 15 * Math.Pow(1 - i / 12.0, 1.3)), gap = i < 8 ? 0 : (i - 7) * .17;
            if (i == 0) { c.Ellipse(new(m, m), 24, 24, Magenta); c.Ellipse(new(m, m), 22, 22, Gold); c.Ellipse(new(m, m), 18, 18, White); return; }
            Ring(c, m, m, r + 3.2, r + 3.2, w + 5.5, Plum, gap, 14, .1); Ring(c, m, m, r + 2.2, r + 2.2, 2.4, Magenta, gap, 14, .1); Ring(c, m, m, r, r, w, Gold, gap, 14, .1); Ring(c, m, m, r - w * .12, r - w * .12, w * .56, White, gap, 14, .1);
            if (i < 7) Ring(c, m, m, r * .66, r * .66, Math.Max(1.4, 4 - i * .5), Gold, .5, 16, i * .2); // the second wave, in dashes
            if (i < 8) for (int k = 0; k < 12; k++) Spike(c, new(m, m), k * 30 + 15, r + 4, (k % 2 == 0 ? 15 : 8) * (1 - i * .11), 5 - i * .4, k % 2 == 0 ? White : Gold);
            if (i == 1) { c.Ellipse(new(m, m), 12, 12, Gold); c.Ellipse(new(m, m), 9, 9, White); }
        }).With(unscaled: true, reducedStart: 3);

        // Not an animation: six shapes to throw. diamond, note, star, dot, ribbon, banana.
        yield return Effect.Make("critical_confetti", 16, 16, 6, 12, (c, i, _) =>
        {
            Rgba peel = Rgba.Hex("C97F1E");
            switch (i)
            {
                case 0: c.Poly([new(8, 1.5), new(13, 8), new(8, 14.5), new(3, 8)], Magenta); c.Poly([new(8, 1.5), new(8, 8), new(3, 8)], Rgba.Hex("FF7DB2")); break;
                case 1: c.Ellipse(new(5.5, 12), 3, 2.3, Teal, -20); c.Rect(7, 2, 2, 10, Teal); c.Poly([new(8, 2), new(13, 4), new(13, 8), new(8, 5.5)], Teal); c.Set(4, 11, Cream); c.Set(5, 11, Cream); break;
                case 2: { var p = new List<Pt>(); for (int k = 0; k < 10; k++) p.Add(new Pt(8, 8.6) + new Pt(k % 2 == 0 ? 7 : 3.1, 0).Rotate(k * 36 - 90)); c.Poly(p, Gold); c.Rect(7, 6, 2, 3, Cream); break; }
                case 3: c.Ellipse(new(8, 8), 4.5, 4.5, Cream); c.Ellipse(new(8, 8), 2.2, 2.2, Magenta); break;
                case 4: for (int x = 0; x < 13; x++) { double s = Math.Sin(x * .85); c.Rect(2 + x, (int)Math.Round(6.5 + s * 3), 1, 4, s > .2 ? Rgba.Hex("7FE0CF") : Teal); } break;
                case 5: c.Poly([new(3, 2), new(5.4, 2), new(6, 6), new(9, 9.4), new(14, 10), new(14, 12), new(10, 13.8), new(5.6, 12), new(3, 7.6)], Gold); c.Line(new(5, 5), new(9, 10), Cream); c.Line(new(9, 10), new(12, 10.6), Cream); c.Rect(3, 1, 2, 2, peel); c.Rect(13, 10, 2, 2, peel); break;
            }
            c.Outline(CorePalette.Ink);
        });
    }

    static Effect Talons(string name, int dir, int frames) => Effect.Make(name, 128, 112, frames, 24, (c, i, _) =>
    {
        Pt m = new(64, 56), d = new Pt(1, 0).Rotate(dir * 45), n = new Pt(0, 1).Rotate(dir * 45); double[] w = [12, 19, 14, 10, 7]; int left = frames - 1 - i;
        double glow = i < 5 ? w[i] : left < 3 ? 2 + left * .8 : 5 + i % 2; // stays lit, humming, until the pop
        for (int k = -1; k <= 1; k += 2) { if (i > 4) break; double l = 44 - i * 4; Lens(c, m + n * (k * 12) - d * (i == 0 ? l : l * .8), m + n * (k * 12) + d * (i == 0 ? 0 : l), 8 - i * 1.4, .6, i < 3 ? Ice : Cyan, k < 0 ? Cyan : Pink, Violet); }
        Lens(c, m - d * 52 + new Pt(-2, 3), m + d * (i == 0 ? 8 : 52) + new Pt(-2, 3), glow, .55, Pink, Pink); Beam2(c, m - d * 54, m + d * (i == 0 ? 10 : 54), glow, 0, .55);
        if (i is 1 or 2) { Pt p = m + d * 46; Star4(c, p.X, p.Y, 19 - i * 5); }
        Bits(c, i, 7, 64, 56, 40, 40, 10, 171 + dir); if (left < 2) Scan(c, 0, 2 + left);
    }, pivotX: 28, pivotY: 56);

    // ---- shapes ----

    /// <summary>Straight blade of light: pointed at both ends, widest at bulge (0..1). core inside, col outside, edge as a dark border.</summary>
    static void Lens(PixelCanvas c, Pt a, Pt b, double w, double bulge, Rgba core, Rgba col, Rgba? edge = null)
    {
        if (w < .5) return; Pt d = b - a; double len = d.Length; if (len < 2) return; Pt n = new Pt(-d.Y, d.X) * (1 / len);
        void Pass(double k, double cut, Rgba q)
        {
            Pt s = a + d * (cut * bulge), e = b - d * (cut * (1 - bulge)), m = a + d * bulge; double r = Math.Max(.55, w * k / 2); if (w * k < 2.2) { c.Limb(s, e, .6, .6, q); return; }
            c.Poly([s, m + n * r, e, m - n * r], q);
        }
        if (edge is Rgba g) c.Poly([a - d * (3 / len), a + d * bulge + n * (w / 2 + 2), b + d * (3 / len), a + d * bulge - n * (w / 2 + 2)], g);
        Pass(1, 0, col); if (w > 2.4) Pass(.5, .12, core);
    }

    /// <summary>The house line: violet edge, cyan, white core.</summary>
    static void Beam2(PixelCanvas c, Pt a, Pt b, double w, int late, double bulge = .5) => Lens(c, a, b, w, bulge, late < 4 ? White : Ice, Cyan, Violet);

    /// <summary>Diamond outline (turn 45 for an upright square); gap 0..1 breaks each side open.</summary>
    static void Square(PixelCanvas c, double cx, double cy, double r, double thick, Rgba col, double gap = 0, double turn = 0) => c.Shade((int)(cx - r * 1.5), (int)(cy - r * 1.5), (int)(cx + r * 1.5), (int)(cy + r * 1.5), (x, y) =>
    {
        Pt p = new Pt(x + .5 - cx, y + .5 - cy).Rotate(turn); double d = Math.Abs(p.X) + Math.Abs(p.Y); if (d > r * (turn == 0 ? 1 : 1.2) || d < r * (turn == 0 ? 1 : 1.2) - thick * 1.41) return Rgba.Clear;
        return gap > 0 && Math.Abs(Math.Abs(p.X) - Math.Abs(p.Y)) / d < gap ? Rgba.Clear : col;
    });

    static void Chevron(PixelCanvas c, Pt tip, double deg, double r, double thick, Rgba col, Rgba? core)
    {
        if (r < 2) return; List<Pt> At(double k, double back) { var o = new List<Pt>(); foreach (var (x, y) in new[] { (0.0, 0.0), (-r, -r), (-r - thick * k, -r), (-thick * 1.5 * k, 0), (-r - thick * k, r), (-r, r) }) o.Add(tip + new Pt(x - back, y).Rotate(deg)); return o; }
        var a = new PixelCanvas(c.Width, c.Height); a.Poly(At(1, 0), col); if (core is Rgba k) a.Poly(At(.5, 0), k); a.Outline(Violet); c.Blit(a, 0, 0);
    }

    static void Tri(PixelCanvas c, Pt p, double deg, double r, Rgba col, Rgba light)
    {
        if (r < 1.4) { Diamond(c, p.X, p.Y, 0, col); return; }
        Pt a = p + new Pt(r, 0).Rotate(deg), b = p + new Pt(r * .7, 0).Rotate(deg + 130), d = p + new Pt(r * .7, 0).Rotate(deg - 130); c.Poly([a, b, d], col); c.Line(a, b, light);
    }

    static void Star4(PixelCanvas c, double x, double y, double r) { foreach (var (k, l) in new[] { (0, 1.25), (90, .8) }) { Pt d = new Pt(1, 0).Rotate(k) * (r * l); Lens(c, new Pt(x, y) - d, new Pt(x, y) + d, r * .42, .5, White, Cyan); } Square(c, x, y, r * .3, 99, White); }

    /// <summary>Sweep along a hexagon: the corners stay sharp. Angles as in Draw.Smear.</summary>
    static void Facet(PixelCanvas c, double cx, double cy, double rx, double ry, double a0, double a1, double thick, Rgba[] ramp, int late)
    {
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            double u = (x + .5 - cx) / rx, v = (y + .5 - cy) / ry, r = Math.Sqrt(u * u + v * v), ang = Math.Atan2(v, u) * 180 / Math.PI, back = Mod(a1 - ang, 360), span = a1 - a0; if (back > span || r < .05) continue;
            const double f = 60; r /= Math.Cos(Math.PI / 6) / Math.Cos((Mod(ang + 30, f) - f / 2) * Math.PI / 180); if (r > 1) continue;
            double t = 1 - back / span, depth = (1 - r) * Math.Min(rx, ry), body = thick * Math.Min(1, t * 1.5) * Math.Min(1, (1 - t) * 6 + .3); if (depth > body) continue;
            if (ramp.Length > 1 && depth > body * .45 && (y + late) % 4 == 0) continue; // scanlines on the inner half
            c.Set(x, y, ramp[Math.Min(ramp.Length - 1, (int)(depth / Math.Max(2, body) * ramp.Length) + (t < .3 && ramp.Length > 1 ? 2 : 0))]);
        }
    }

    /// <summary>A body cut into horizontal bars that slip sideways. hollow leaves the middle free.</summary>
    static void Slices(PixelCanvas c, double cx, double top, double bottom, double half, double slip, int seed, double hollow = 0)
    {
        for (int y = (int)top; y < bottom; y++)
        {
            int bar = y / 5; if (y % 5 == 4) continue; double v = (y - top) / (bottom - top), shape = half * (v < .18 ? .55 + v * 2.5 : 1 - (v - .18) * .25), off = (Hash(bar, seed + 181) - .5) * 2 * slip;
            for (int x = (int)(cx + off - shape); x <= cx + off + shape; x++)
            {
                double q = Math.Abs(x - cx - off) / shape; if (Math.Abs(x - cx - off) < hollow) continue;
                c.Set(x, y, q > .86 ? x < cx ? Pink : Blue : q > .4 ? Cyan : y % 5 == 0 ? Ice : White);
            }
        }
    }

    static void Scan(PixelCanvas c, int phase, int period) { for (int y = 0; y < c.Height; y++) if ((y + phase) % period == 0) for (int x = 0; x < c.Width; x++) c.Erase(x, y); }

    /// <summary>Rows slide apart in bands and drop out: a picture losing its signal. step 1, 2.</summary>
    static PixelCanvas Glitch(PixelCanvas a, int step, int band, int seed)
    {
        var o = new PixelCanvas(a.Width, a.Height);
        for (int y = 0; y < a.Height; y++)
        {
            int b = y / band; if (y % band >= band - step || Hash(b, seed + step) < step * .16) continue; int off = (int)Math.Round((Hash(b, seed) - .5) * 14 * step);
            for (int x = 0; x < a.Width; x++) { Rgba p = a.Get(x, y); if (p.A > 0) { if (step == 2) p = Rgba.Lerp(p, Cyan, .5); o.Set(x + off, y, p); } }
        }
        return o;
    }

    /// <summary>Square sparks that leave in straight lines.</summary>
    static void Bits(PixelCanvas c, int i, int n, double x, double y, double rx, double ry, int count, int seed)
    {
        double t = (double)i / n; if (i == 0) return;
        for (int k = 0; k < count; k++)
        {
            if (t > .4 + Hash(k, seed) * .6) continue; double a = (k + Hash(k, seed + 1)) * 6.283 / count, d = .45 + Hash(k, seed + 2) * .3 + Out(t) * .5; int s = t < .35 ? 3 : t < .65 ? 2 : 1;
            c.Rect((int)(x + Math.Cos(a) * rx * d), (int)(y + Math.Sin(a) * ry * d), s, s, k % 4 == 0 ? Pink : k % 4 == 1 ? White : Cyan);
        }
    }

    /// <summary>The emblem from Tools/UiForge/Icons.cs without the record behind it. size is the icon's full width.</summary>
    static void Bird(PixelCanvas c, double cx, double cy, double size)
    {
        Rgba light = Rgba.Lerp(Hawk, Cream, .5), shade = Rgba.Lerp(Hawk, Plum, .5), deep = Rgba.Lerp(Hawk, CorePalette.Ink, .7);
        Pt P(double x, double y) => new(cx + (x - .5) * size, cy + (y - .53) * size);
        void Shape(Rgba k, params double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(P(v[i], v[i + 1])); c.Poly(o, k); }
        c.Ellipse(P(.5, .42), .24 * size, .24 * size, Magenta); for (int i = 0; i < 3; i++) Shape(deep, .22, .44 + i * .075, .78, .44 + i * .075, .78, .47 + i * .075, .22, .47 + i * .075);
        Shape(Hawk, .5, .5, .9, .26, .8, .5, .62, .68, .5, .88, .38, .68, .2, .5, .1, .26); Shape(light, .5, .5, .9, .26, .66, .5, .5, .66, .34, .5, .1, .26);
        Shape(shade, .5, .56, .57, .68, .5, .88, .43, .68); Shape(Gold, .46, .56, .54, .56, .5, .67);
    }
}

/// <summary>Iron Guard, the part the player waits for: the charge around him and the blow that spends it.</summary>
public static partial class Metal
{
    public static IEnumerable<Effect> Charged()
    {
        yield return Aura("iron_guard_aura", false);
        yield return Aura("iron_guard_aura_calm", true); // Reduced Flashing: same plates and place, low fire, no white

        // The blow that spends the charge: the plates burst off him in a ring of slag. Pivot in the middle.
        yield return Effect.Make("iron_guard_release", 192, 176, 10, 24, (c, i, t) =>
        {
            Pt m = new(96, 88); double r = 22 + Out(t) * 58, hollow = Math.Max(0, i - 1) * 9;
            for (int k = 0; k < 12; k++)
            {
                double a = k * 30 + (Hash(k, 501) - .5) * 14, l = (k % 2 == 0 ? 90 : 60) * (i == 0 ? .6 : 1) - hollow * .25, w = (k % 2 == 0 ? 20 : 14) * (1 - t * .85); if (i > 7) continue;
                Shard(c, m, a, hollow, l, w + 3, Rust); Shard(c, m, a, hollow, l * .94, w, Ember); Shard(c, m, a, hollow, l * .78, w * .62, i < 4 ? Lava : Ember); if (i < 4) Shard(c, m, a, hollow, l * .6, w * .4, Cream);
            }
            if (i > 0) { var ring = new PixelCanvas(192, 176); double w = Math.Max(2, 12 - i * 1.2); WaveRing(ring, 96, 88, r + 3, 7, 16, w + 4, Rust, 0, .3); WaveRing(ring, 96, 88, r, 7, 16, w, i < 3 ? Cream : i < 5 ? Lava : Ember, 0, .3); WaveRing(ring, 96, 88, r - w * .5, 6, 16, w * .5, i < 3 ? Lava : i < 5 ? Ember : Rust, 0, .3); Burn(ring, Math.Max(0, i - 4) * .15, 61); c.Blit(ring, 0, 0); }
            if (i < 3) { Octagon(c, 96, 88, 28 - i * 7, 99, Lava); Octagon(c, 96, 88, 22 - i * 7, 99, Cream); }
            if (i > 0) for (int k = 0; k < 8; k++)
            {
                double a = k * 45 + 22.5, d = 26 + Out(t) * 58; Pt p = m + new Pt(d, 0).Rotate(a) + new Pt(0, t * t * 12); double s = 1.35 - t * .75;
                if (i < 10) { var chip = new PixelCanvas(192, 176); Slab(chip, p, a + 90 + t * 200 * (k % 2 == 0 ? 1 : -1), s, i < 4 ? 1 : i < 7 ? .5 : 0); chip.Outline(Iron); c.Blit(chip, 0, 0); }
            }
            Embers(c, i, 11, 96, 92, 150, 60, 30, 511);
        }).With(unscaled: true, reducedStart: 3);
    }

    /// <summary>Feet on the pivot. The middle 28 px stay free so he can be read; plates pass in front of his shins only.</summary>
    static Effect Aura(string name, bool calm) => Effect.Make(name, 104, 120, 8, 12, (c, i, _) =>
    {
        const double cx = 52, fy = 110; double turn = i / 8.0;
        // Pool of slag under him.
        c.Ellipse(new(cx, fy), 36, 6, Rust); c.Ellipse(new(cx, fy), 33, 4.6, calm ? Rust : Ember); if (!calm) c.Ellipse(new(cx, fy), 24, 2.6, i % 2 == 0 ? Lava : Ember);
        for (int k = 0; k < 8; k++) { double a = (k + turn) * Math.PI / 4; Diamond(c, cx + Math.Cos(a) * 35, fy + Math.Sin(a) * 5.4, 1, calm ? Ember : Lava); }
        // Fire on both sides: tongues that are born at the floor, climb, curl in and go out. Each lives one loop, so it repeats without a jump.
        var fire = new List<(Pt a, Pt b, double ra, double rb)>();
        for (int k = 0; k < 18; k++)
        {
            double m = k % 2 == 0 ? 1 : -1, life = Mod(turn + k / 18.0 * 7, 1), size = Math.Sin(Math.PI * Math.Min(1, life * 1.15 + .12)) * (calm ? .6 : 1); if (life > .84) continue;
            Pt last = new(cx + m * (29 + Hash(k, 541) * 6), fy - 2 - life * (42 + Hash(k, 542) * 34)); double tall = (34 + Hash(k, 543) * 18) * size, wide = 6.6 * size;
            for (int q = 1; q <= 7; q++) { double v = q / 7.0; Pt p = new(last.X + m * (v < .5 ? 1.8 : -2.2) * size, last.Y - tall / 7); fire.Add((last, p, wide * Math.Pow(1 - (q - 1) / 7.0, .8), wide * Math.Pow(1 - v, .8))); last = p; }
        }
        foreach (var (k, grow, col) in calm ? new[] { (1.0, 1.0, Rust), (.75, 0.0, Ember) } : [(1.0, 1.3, Rust), (1.0, 0.0, Ember), (.68, 0.0, Lava), (.36, 0.0, Cream)])
            foreach (var (a, b, ra, rb) in fire) if (ra * k + grow > .5) c.Limb(a, b, ra * k + grow, Math.Max(.3, rb * k + grow * .6), col);
        for (int y = 0; y < fy - 6; y++) for (int x = 38; x < 66; x++) c.Erase(x, y);
        // Six plates on a low ring, six chips on a high one turning the other way.
        for (int pass = 0; pass < 2; pass++)
        {
            for (int k = 0; k < 6; k++)
            {
                double a = (k * 60 + turn * 120) * Math.PI / 180, z = Math.Sin(a); if (z > 0 != (pass == 1)) continue; Pt p = new(cx + Math.Cos(a) * 41, fy - 21 + z * 11); if (z <= 0 && Math.Abs(p.X - cx) < 20) continue;
                var plate = new PixelCanvas(104, 120); Slab(plate, p, Math.Cos(a) * 16, z > 0 ? 1.05 : .78, calm ? 0 : z > .5 ? 1 : .5); plate.Outline(Iron); c.Blit(plate, 0, 0);
            }
            for (int k = 0; k < 6; k++)
            {
                double a = (k * 60 + 30 - turn * 120) * Math.PI / 180, z = Math.Sin(a); if (z > 0 != (pass == 1)) continue; Pt p = new(cx + Math.Cos(a) * 36, 50 + z * 7); if (Math.Abs(p.X - cx) < 21) continue;
                var plate = new PixelCanvas(104, 120); Slab(plate, p, 90 + Math.Cos(a) * 30, .62, calm ? 0 : .5); plate.Outline(Iron); c.Blit(plate, 0, 0);
            }
        }
        for (int k = 0; k < (calm ? 8 : 22); k++) // sparks climbing past him
        {
            double life = Mod(turn + Hash(k, 521), 1), m = k % 2 == 0 ? 1 : -1, x = cx + m * (20 + Hash(k, 522) * 26) + Math.Sin(life * 6.28 + k) * 2, y = fy - 6 - life * (60 + Hash(k, 523) * 44); if (life > .9) continue;
            Rgba col = calm ? Ember : life < .35 ? Cream : life < .65 ? Lava : Ember; Diamond(c, x, y, life < .5 ? 1 : 0, col); if (life < .5 && !calm) { c.Set((int)x, (int)y + 2, Lava); c.Set((int)x, (int)y + 3, Ember); }
        }
    }, pivotX: 52, pivotY: 10).With(loop: true);

    /// <summary>Curved armor plate with a glowing lower edge. heat 0 cold, .5 ember, 1 molten.</summary>
    static void Slab(PixelCanvas c, Pt p, double deg, double s, double heat)
    {
        List<Pt> At(params double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(p + new Pt(v[i] * s, v[i + 1] * s).Rotate(deg)); return o; }
        c.Poly(At(-10, -9, -4, -7, 0, -10, 4, -7, 10, -9, 9, 3, 0, 12, -9, 3), heat > .75 ? Cream : heat > .25 ? Lava : Rust); // the hot rim
        c.Poly(At(-10, -9, -4, -7, 0, -10, 4, -7, 10, -9, 8, 1, 0, 9, -8, 1), heat > .75 ? Lava : heat > .25 ? Ember : Iron);
        c.Poly(At(-10, -9, -4, -7, 0, -10, 4, -7, 10, -9, 7, 0, 0, 6.5, -7, 0), Steel); c.Poly(At(-10, -9, -4, -7, 0, -10, 0, 6.5, -7, 0), Light);
        if (s > .7) { var crack = At(4, -7, 1, -3, 4, 0, 0, 5); for (int k = 0; k < 3; k++) c.Line(crack[k], crack[k + 1], heat > .75 ? Lava : heat > .25 ? Ember : Iron); }
    }
}

/// <summary>Small signs that a relic is working.</summary>
public static class Relics
{
    public static IEnumerable<Effect> All()
    {
        Rgba toxic = Rgba.Hex("7DE03A"), pale = Rgba.Hex("D8FF8A"), moss = Rgba.Hex("2F7D2B"), violet = Rgba.Hex("8A3FD1"), dark = Rgba.Hex("2A1240"), leaf = Rgba.Hex("4FC46A"), mint = Rgba.Hex("C8F7C0"), stem = Rgba.Hex("1F6B4A");

        // Poison: two drips and three bubbles, looping. Pivot in the middle.
        yield return Effect.Make("relic_poison", 32, 32, 6, 10, (c, i, _) =>
        {
            foreach (var (x, off, v) in new[] { (9.0, .0, false), (21.0, .5, true) })
            {
                double t = Mod(i / 6.0 + off, 1), y = 5 + t * t * 22, r = t < .84 ? 2.4 + t * .8 : 0; Rgba a = v ? violet : toxic, hi = v ? Rgba.Hex("D3A2FF") : pale;
                c.Ellipse(new(x, 4), 3.6 - t, 2, a);
                if (r > 0) { c.Ellipse(new(x, y + 1), r, r, a); c.Poly([new(x - r * .8, y), new(x, y - 5 - t * 3), new(x + r * .8, y)], a); c.Set((int)x - 1, (int)y, hi); c.Set((int)x - 1, (int)y + 1, hi); }
                else { c.Rect((int)x - 5, 27, 3, 1, a); c.Rect((int)x + 3, 27, 3, 1, a); c.Rect((int)x - 2, 28, 5, 1, hi); }
            }
            foreach (var (x, off, r) in new[] { (15.0, .2, 3.6), (27.0, .7, 2.6), (4.0, .45, 2.4) })
            {
                double t = Mod(i / 6.0 + off, 1), y = 27 - t * 19, s = r * (.55 + t * .5); if (t > .85) { for (int k = 0; k < 4; k++) { Pt p = new Pt(x, y) + new Pt(s + 1.5, 0).Rotate(k * 90 + 45); c.Set((int)p.X, (int)p.Y, pale); } continue; }
                c.Ellipse(new(x, y), s, s, toxic); if (s > 1.8) { c.Ellipse(new(x, y), s - 1.2, s - 1.2, moss); c.Set((int)(x - s * .4), (int)(y - s * .5), pale); }
            }
            c.Outline(dark);
        }).With(loop: true);

        // Regeneration: a plus and two leaves lift off once. Pivot at the bottom center.
        yield return Effect.Make("relic_regen", 32, 48, 8, 12, (c, i, t) =>
        {
            double up = Out(t) * 26; var a = new PixelCanvas(32, 48); int py = (int)(35 - up), s = i == 0 ? 2 : i < 6 ? 4 : i == 6 ? 3 : 2;
            a.Rect(16 - s, py - 1, s * 2 + 1, 3, leaf); a.Rect(15, py - s, 3, s * 2 + 1, leaf); if (s > 2) { a.Rect(16 - s + 1, py, s * 2 - 1, 1, mint); a.Rect(16, py - s + 1, 1, s * 2 - 1, mint); }
            foreach (int m in new[] { -1, 1 })
            {
                double q = t - (m > 0 ? .14 : 0); if (q < 0 || q > .86) continue; Pt p = new(16 + m * (8 + Math.Sin(q * 5) * 3), 43 - Out(q) * 25); double deg = -90 + m * (30 + Math.Sin(q * 6) * 30), l = q > .7 ? 3 : 5;
                Pt d = new Pt(1, 0).Rotate(deg), n = new Pt(0, 1).Rotate(deg); a.Poly([p - d * l, p + n * (l * .55), p + d * l, p - n * (l * .55)], leaf); a.Line(p - d * (l * .6), p + d * (l * .6), mint);
            }
            a.Outline(stem); c.Blit(a, 0, 0);
            for (int k = 0; k < 7; k++) { double q = Mod(Hash(k, 531) * .5 + t * .7, 1.2); if (i == 0 || q > .75) continue; c.Set((int)(4 + Hash(k, 532) * 25), (int)(45 - q * 46), k % 2 == 0 ? mint : Gold); }
        }, pivotY: 2);
    }
}

public static partial class Mock
{
    /// <summary>The newest effects over a dark arena shot and over plain bright paper, at game scale with Funky for size.</summary>
    public static void Neon(string root, string outDir, List<Effect> all)
    {
        PixelCanvas big = Load(Path.Combine(root, "Logs", "shots", "arena_mid.png")); var fx = all.ToDictionary(e => e.Name); const int floor = 296;
        PixelCanvas Dark() { var o = new PixelCanvas(640, 360); for (int y = 0; y < 360; y++) for (int x = 0; x < 640; x++) o.Px[y * 640 + x] = big.Get(x * 2, y * 2); return o; }
        PixelCanvas Bright() { var o = new PixelCanvas(640, 360); for (int y = 0; y < 360; y++) for (int x = 0; x < 640; x++) o.Px[y * 640 + x] = y > floor ? Rgba.Hex("B9A78F") : (x / 80 + y / 60) % 2 == 0 ? Rgba.Hex("F4EAD6") : Rgba.Hex("BFE3EE"); return o; }
        void Put(PixelCanvas c, string name, int frame, double x, double y) { Effect e = fx[name]; PixelCanvas f = e.Frames[Math.Min(frame, e.Frames.Count - 1)]; c.Blit(f, (int)x - e.PivotX, (int)y - (f.Height - e.PivotY)); }
        void Funky(PixelCanvas c, string clip, int frame, int x)
        {
            PixelCanvas s = Load(Path.Combine(root, "Assets", "Art", "Characters", "funky", $"funky_{clip}.png")); int h = s.Height, w = h * 4 / 3; var o = new PixelCanvas(w, h);
            for (int y = 0; y < h; y++) for (int q = 0; q < w; q++) o.Px[y * w + q] = s.Get(Math.Min(frame, s.Width / w - 1) * w + q, y); c.Blit(o, x - w / 2, floor - h + 8);
        }
        Action<PixelCanvas>[] scenes =
        [
            c => { Put(c, "mark_synth_hawk", 2, 116, floor - 78); Funky(c, "quick_draw", 5, 150); Put(c, "slash_laser_draw", 2, 150, floor - 27); Funky(c, "rake", 4, 250); Put(c, "slash_neon_cross_1", 6, 250, floor - 30); Put(c, "slash_neon_cross_2", 1, 250, floor - 30); Put(c, "cross_pop", 3, 390, floor - 34); Funky(c, "rake", 3, 480); Put(c, "slash_afterimage", 1, 480, floor - 32); Put(c, "hit_neon", 2, 590, floor - 34); },
            c => { Funky(c, "cyclone", 3, 80); Put(c, "prism_spiral", 5, 80, floor - 40); Put(c, "phase_out", 1, 180, floor); Put(c, "phase_in", 4, 250, floor); Funky(c, "execution", 4, 330); Put(c, "transmission_beam", 4, 346, floor - 30); Put(c, "beam_muzzle", 4, 346, floor - 30); },
            c => { Put(c, "neon_blast", 3, 150, floor); Funky(c, "idle", 0, 340); Put(c, "iron_guard_aura", 3, 340, floor); Funky(c, "idle", 0, 450); Put(c, "iron_guard_aura_calm", 3, 450, floor); Put(c, "iron_guard_release", 3, 560, floor - 34); Put(c, "relic_regen", 4, 260, floor - 50); },
            c => { Put(c, "critical_wave", 3, 100, 200); Put(c, "critical_wave", 8, 290, 200); for (int k = 0; k < 12; k++) Put(c, "critical_confetti", k % 6, 210 + Math.Cos(k * .52) * 60, 90 + Math.Sin(k * .52) * 45); Put(c, "relic_poison", 2, 420, 200); Put(c, "mark_funky", 2, 60, floor - 20); Put(c, "mark_metal_goat", 2, 180, floor - 20); Put(c, "neon_blast", 7, 520, floor); }
        ];
        for (int i = 0; i < scenes.Length; i++) { var sheet = new PixelCanvas(640, 720); var a = Dark(); scenes[i](a); var b = Bright(); scenes[i](b); sheet.Blit(a, 0, 0); sheet.Blit(b, 0, 360); sheet.Upscale(2).SavePng(Path.Combine(outDir, $"neon{i}.png")); }
    }
}
