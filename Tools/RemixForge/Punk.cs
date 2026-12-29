using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Garbage Day. A burning dumpster, a steep street, a monkey standing in it like a surfer. He steps off. It does not stop.</summary>
public sealed class Punk : Scene
{
    static readonly Rgba Acid = Rgba.Hex("B8F23A"), Slime = Rgba.Hex("5E9A24"), Pink = Rgba.Hex("FF2E8A"), Purple = Rgba.Hex("7A2CC8"), Fire = Rgba.Hex("FF7A1A"), Flame = Rgba.Hex("FFC24A"), Hot = Rgba.Hex("FFF0B8"), Black = Rgba.Hex("0B0C0A"), Paper = Rgba.Hex("EEE6CC"), Red = Rgba.Hex("C8321A");
    static readonly Rgba[] Sky = Stage.Pal("080C08", "0E1610", "18261A", "2A4024", "46662C", "6E9434", "A4C848", "DCEE8A"), Brick = Stage.Pal("080908", "111411", "1E211C", "302E26", "46403A", "665648", "9A7A54", "E0A860"), Tar = Stage.Pal("060706", "0D0F0D", "171A17", "242822", "383C30", "5C5C40", "9A9050", "E8D070"), Iron = Stage.Pal("070807", "0F1210", "1C201C", "2C322C", "46504A", "6E7A6C", "A8B890", "E0F0A8"), Lit = Stage.Pal("3A1E0A", "8A4A18", "D08A2C", "FFC24A", "FFF0B8"), Tag = Stage.Pal("16081E", "34124E", "5A1E8A", "7A2CC8", "B45CFF", "E8B4FF");
    static double Slope(double x) => 176 + x * .155; // where the sidewalk meets the houses

    public override PixelCanvas Back()
    {
        var s = new Stage { Z = 1 };
        s.Field(0, 0, 640, 272, Sky, (x, y) => .2 + .5 * Math.Max(0, 1 - Math.Sqrt(Math.Pow((x - 384) / 270, 2) + Math.Pow((y - 96) / 170, 2))) + (Fbm(x * .009 + y * .004, y * .035, 3) - .5) * .5);
        s.Z = .95; s.Disc(398, 62, 34, 34, Sky, (u, v) => .99 - (Fbm(u * 2 + 9, v * 2 + 4, 6) > .56 ? .16 : 0));
        // the town at the bottom of the hill, chimneys, a water tower
        s.Z = .85; for (int i = 0; i < 26; i++) { double x = 200 + i * 18, h = 40 + Rnd(i, 4) * 46 - Math.Abs(i - 9) * 1.2, y = 206 - h; s.Rect(x, y, 19, 120, Sky, .15 + Rnd(i, 5) * .06); if (i % 4 == 0) s.Rect(x + 6, y - 14, 5, 15, Sky, .16); for (int q = 0; q < 6; q++) if (Rnd(i, q) > .5) s.Rect(x + 3 + q % 3 * 5, y + 6 + q / 3 * 12, 2, 4, Lit, .55); }
        s.Rect(462, 96, 26, 22, Sky, .12); s.Poly(Sky, .15, 458, 97, 475, 84, 492, 97); foreach (double x in new[] { 463.0, 474, 485 }) s.Rect(x, 118, 2, 40, Sky, .12);
        // the row houses step down the hill, left side near and tall, right side after the gap
        void House(double x, double w, double top, int seed, double t)
        {
            double b = Slope(x + w) + 4; s.Z = .6; s.Field(x, top, w, b - top, Brick, (i, j) => { int row = (int)(j - top) / 6; double u = (i - x + row % 2 * 6) % 12; return j > Slope(i) + 1 ? double.NaN : (int)(j - top) % 6 == 0 || u < 1 ? t - .12 : t + (Rnd((int)((i - x + row % 2 * 6) / 12), row, seed) - .5) * .1 + (Fbm(i * .03, j * .03, seed) - .5) * .16; });
            s.Box(x - 3, top - 7, w + 6, 8, Brick, t + .14, .14); for (double q = x; q < x + w; q += 8) s.Rect(q, top + 1, 4, 4, Brick, t + .1);
            for (int c = 0; c < (int)(w / 36); c++) for (int r = 0; r < 4; r++)
            {
                double wx = x + 12 + c * 36, wy = top + 18 + r * 42; if (wy + 26 > Slope(wx) - 10) continue; bool lit = Rnd(seed, c, r) > .56; s.Box(wx - 2, wy - 2, 20, 28, Brick, t + .16, .1); s.Field(wx, wy, 16, 24, lit ? Lit : Iron, (i, j) => lit ? .62 - (j - wy) * .008 + (i < wx + 4 ? -.2 : 0) : .14 + ((i + j) % 11 < 2 ? .14 : 0)); s.Rect(wx, wy + 11, 16, 2, Brick, t); s.Rect(wx + 7, wy, 2, 24, Brick, t); s.Rect(wx - 4, wy + 26, 24, 3, Brick, t + .22); if (!lit && Rnd(seed, c, r + 9) > .6) { s.Line(Brick, .5, 1.6, wx - 1, wy + 4, wx + 17, wy + 17); s.Line(Brick, .44, 1.6, wx - 1, wy + 20, wx + 17, wy + 10); }
            }
        }
        House(-8, 104, -20, 1, .34); House(98, 92, 26, 2, .3); House(192, 58, 82, 3, .27); House(528, 60, 74, 4, .28); House(590, 70, 32, 5, .34);
        // fire escape with washing on it
        s.Z = .5; for (int r = 0; r < 3; r++) { double y = 42 + r * 42; s.Box(16, y, 66, 3, Iron, .36); for (int x = 16; x < 84; x += 6) s.Rect(x, y - 13, 1, 13, Iron, .3); s.Rect(16, y - 14, 67, 1, Iron, .5); s.Line(Iron, .34, .8, r % 2 == 0 ? 20 : 78, y, r % 2 == 0 ? 78 : 20, y + 42); }
        // paint on the walls: slashes, a rat-tooth zigzag, a crossed-out face
        s.Z = .48; s.Poly(Tag, .6, 146, 116, 122, 146, 140, 146, 126, 174, 164, 138, 146, 138, 160, 116); s.Line(Tag, .8, .5, 146, 118, 125, 145); s.Line(Tag, .5, 1, 134, 160, 134, 178); s.Line(Tag, .5, 1, 150, 150, 150, 166); s.Disc(606, 176, 17, 17, Tag, (u, v) => { double d = u * u + v * v; return d > .66 ? .6 : double.NaN; });
        for (int y = 158; y < 196; y++) for (int x = 588; x < 626; x++) { double u = (x - 606) / 17.0, v = (y - 176) / 17.0; if (u * u + v * v <= .66) s.Put(x, y, Brick, .3); } s.Line(Tag, .65, 1.4, 596, 168, 603, 176); s.Line(Tag, .65, 1.4, 603, 168, 596, 176); s.Line(Tag, .65, 1.4, 609, 168, 616, 176); s.Line(Tag, .65, 1.4, 616, 168, 609, 176); s.Line(Tag, .65, 1.4, 598, 186, 604, 182, 609, 186, 615, 182);
        // street: everything slides to the lower right
        s.Z = .4; s.Field(0, 160, 640, 112, Tar, (x, y) => { double d = y - Slope(x); if (d < 0) return double.NaN; if (d < 9) return .5 - (d < 1.5 ? -.18 : 0) - (Math.Abs((x + d) % 46) < 1.2 ? .2 : 0); if (d < 13) return .16; double dd = d - 13, along = x + dd * 1.4; if (dd is > 26 and < 31 && (along % 92 + 92) % 92 < 50) return .74; return .27 + (Rnd((int)x, (int)y) - .5) * .1 + (Fbm(along * .012, dd * .12, 8) > .57 ? .16 + (Noise(along * .03, dd * .8, 9) - .5) * .2 : 0) + (Math.Abs(Fbm(along * .03, dd * .05, 12) - .5) < .012 ? -.16 : 0); });
        // two burning lines where the wheels have been
        foreach (double off in new[] { 34.0, 60 }) { var v = new List<double>(); for (double x = -10; x < 270; x += 14) { v.Add(x); v.Add(Slope(x) + off + Math.Sin(x * .05) * 1.5); } s.Line(Lit, .3, 1.8, [.. v]); s.Line(Lit, .75, .5, [.. v]); for (int k = 0; k < 16; k++) { double x = k * 17 + Rnd(k, (int)off) * 9, y = Slope(x) + off, h = 5 + Rnd(k, (int)off, 2) * 11; s.Poly(Lit, .4, x - 4, y + 2, x - 6, y - h, x + 5, y + 2); s.Poly(Lit, .8, x - 2, y + 2, x - 4, y - h * .55, x + 3, y + 2); } }
        // things along the kerb
        s.Z = .3; void Can(double x) { double y = Slope(x) - 24; s.Field(x, y, 20, 28, Iron, (i, j) => .34 + ((int)(i - x) % 4 < 2 ? .12 : 0) - (i - x) * .008); s.Box(x - 2, y - 4, 24, 5, Iron, .46, .16); s.Rect(x + 7, y - 7, 6, 3, Iron, .4); } Can(178); Can(202); Can(546); void Bag(double x, double k) { double y = Slope(x); s.Disc(x, y - 7 * k, 14 * k, 11 * k, Iron, (u, v) => .14 + (u * u + v * v > .7 && v < 0 ? .3 : 0) + (Fbm(u * 3 + x, v * 3, 5) > .58 ? .16 : 0)); s.Poly(Iron, .28, x - 3 * k, y - 16 * k, x + 3 * k, y - 16 * k, x + 6 * k, y - 23 * k, x, y - 19 * k, x - 6 * k, y - 23 * k); } Bag(232, 1); Bag(252, .8); Bag(576, 1.1); Bag(150, .9);
        // a street lamp that leans, wires with a pair of shoes
        s.Z = .28; s.Rect(506, 58, 4, Slope(506) - 56, Iron, .3); s.Rect(506, 58, 1, Slope(506) - 56, Iron, .62); s.Line(Iron, .32, 1.4, 508, 60, 494, 50, 474, 52); s.Poly(Iron, .4, 464, 52, 482, 52, 486, 59, 460, 59); s.Rect(463, 59, 20, 3, Lit, .98);
        s.Bend(Iron, .06, .5, 96, 12, 300, 54, 474, 40, 640, 22); s.Bend(Iron, .06, .5, 96, 20, 300, 66, 508, 60, 640, 34);
        s.Edge(0, -1, .12, .28, .32);
        s.Light(150, 216, 220, 80, .28, .2, .65); s.Light(473, 90, 120, 160, .24, .25, .65, 1.2); s.Shift((x, y, z) => z < .7 ? -.12 * Math.Pow(Math.Abs(x - 330) / 330.0, 2) : 0);
        var o = s.Resolve(); o.Glow(398, 62, 110, 90, Acid, .4); o.Glow(472, 62, 46, 32, Flame, .8); o.Beam(P(472, 58), P(420, 250), P(530, 262), Flame, .3, .6); o.Glow(150, 220, 200, 50, Fire, .35); o.Glow(330, 240, 200, 40, Fire, .22);
        for (int i = 0; i < 80; i++) { double x = Rnd(i, 71) * 400, y = Rnd(i, 72) * 230; o.Rect((int)x, (int)y, Rnd(i, 73) > .8 ? 2 : 1, 1, i % 2 == 0 ? Flame : Fire); }
        return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(); var K = Stage.Pal("050605", "0B0D0B", "151815", "242A22", "3E4630", "7A8A34", "D8F060"); var Y = Stage.Pal("3A2A08", "8A6414", "D8A020", "FFD040", "FFF0A0");
        // a warning sign that nobody read: a wheel, a hill
        s.Z = .2; s.Rect(588, 120, 7, 160, K, .3); s.Rect(588, 120, 2, 160, K, .8); void Dia(double r, Rgba[] p, double t) => s.Poly(p, t, 591, 96 - r, 591 + r, 100, 591, 104 + r, 591 - r, 100); Dia(44, K, .08); Dia(41, Y, .72); Dia(37, K, .1); Dia(35, Y, .66); s.Poly(K, .08, 570, 96, 612, 116, 570, 116); s.Disc(594, 92, 7, 7, K, (u, v) => u * u + v * v < .16 ? .95 : .08); foreach (var (a, b) in new[] { (580.0, 84.0), (576, 78) }) s.Line(K, .1, .8, a, b, a + 8, b + 4);
        foreach (var (x, y) in new[] { (611.0, 88.0), (566, 104) }) s.Disc(x, y, 2.4, 2.4, K, (_, _) => .05);
        // bags, a bin and a lid, black and close
        s.Z = .1; void Bag(double x, double y, double r) { s.Disc(x, y, r, r * .8, K, (u, v) => .14 + (Fbm(u * 2.4 + x, v * 2.4, 5) > .57 ? .16 : 0)); s.Poly(K, .2, x - 5, y - r * .74, x + 5, y - r * .74, x + 11, y - r * 1.1, x, y - r * .94, x - 11, y - r * 1.1); }
        Bag(12, 250, 40); Bag(64, 264, 30); Bag(118, 276, 26); s.Field(612, 206, 40, 70, K, (x, y) => .2 + ((int)(x - 612) % 8 < 4 ? .1 : 0)); s.Box(606, 198, 40, 9, K, .34, .3); Bag(548, 276, 24); s.Line(K, .3, 1.4, 150, 268, 172, 258, 176, 262); 
        // half a fish, picked clean
        s.Line(K, .95, .8, 40, 224, 74, 214); for (int i = 0; i < 5; i++) s.Line(K, .95, .5, 48 + i * 5, 217 - i * 1.4, 51 + i * 5, 227 - i * 1.6); s.Poly(K, .95, 74, 208, 88, 209, 84, 219, 75, 220); s.Rect(80, 211, 2, 2, K, .05); s.Poly(K, .95, 40, 224, 31, 219, 33, 231);
        s.Edge(0, -1, .55, 0, .15); s.Edge(1, 0, .3, 0, .15); s.Edge(-1, 0, .3, 0, .15); return s.Resolve();
    }

    static readonly Ramp Rusty = Ramp.Of("0A0C0A", "1C3424", "2E5A34", "4C8A44", "9AD06A"), Rim = Ramp.Of("0A0C0A", "2A2C28", "4A5048", "7A8674", "C4D8A8"), Rubber = Ramp.Of("060706", "121412", "1E221E", "343A34", "5C665A");
    static Rgba[] Tongue => [ Red, Fire, Flame, Hot ];
    /// <summary>Fire along a line from a to b, size high, blown sideways by lean. It is a field of heat, so tongues join and tear by themselves.</summary>
    static void Flames(Doll d, Pt a, Pt b, double size, int seed, bool behind, double lean)
    {
        var o = new PixelCanvas(240, 240); Pt u = Unit(b - a); double len = (b - a).Length;
        for (int y = 0; y < 240; y++) for (int x = 0; x < 240; x++)
        {
            double h = a.Y + (x - a.X) * u.Y / u.X - y; if (h < -4 || h > size * 1.7) continue; double t = (x - a.X - lean * h * (1 + h / size * .5)) / len, side = Math.Min(t, 1 - t) * len / 14; if (side < 0) continue;
            double heat = 1.02 - h / size + (Fbm(x * .055 - lean * h * .05 + seed * 7.3, h * .022 + seed * 3.1, 51) - .5) * 1.9 - Math.Max(0, 1 - side) * .8; if (heat < .16) continue; o.Px[y * 240 + x] = heat > .92 ? Hot : heat > .64 ? Flame : heat > .38 ? Fire : Red;
        }
        if (behind) d.Behind(o); else d.Add(Mat.Glow, Rgba.Clear, t => t.C.Blit(o, 0, 0));
    }
    /// <summary>The dumpster, tilted down the hill. In() turns its own coordinates into the picture's.</summary>
    static Func<double, double, Pt> Tilt(Pt at, double deg) => (x, y) => at + new Pt(x, y).Rotate(deg);
    static void BinBack(Doll d, Func<double, double, Pt> I)
    {
        d.Add(Mat.Prop, Doll.Ink0, t => t.Shape([I(-92, -34), I(-104, -78), I(-98, -82), I(-84, -36)]).Vol(Rubber, 4)); d.Add(Mat.Prop, Doll.Ink0, t => t.Shape([I(-92, -36), I(88, -36), I(84, -24), I(-88, -24)]).Flat(Rgba.Hex("2A0E08")));
        foreach (var (x, y, r) in new[] { (-62.0, -36.0, 17.0), (58, -36, 15), (-30, -32, 13) }) d.Add(Mat.Prop, Doll.Ink0, t => { t.Disc(I(x, y), r, r * .82).Vol(Rubber, 7); t.Stroke(Rubber.Hi, I(x - 5, y - 5), I(x + 1, y - 8), I(x + 5, y - 4)); });
        d.Add(Mat.Prop, Doll.Ink0, t => t.Shape([I(66, -40), I(72, -64), I(77, -64), I(78, -70), I(84, -70), I(84, -63), I(88, -62), I(82, -36)]).Vol(Ramp.Of("0A1A10", "1F5A34", "2E9A4A", "7AD07A", "E0FFD0"), 4)); // one green bottle, along for the ride
    }
    static void BinFront(Doll d, Func<double, double, Pt> I, int f)
    {
        foreach (double x in new[] { -66.0, 62 }) { Pt c = I(x, 48); d.Add(Mat.Metal, Doll.Ink0, t => t.Shape([I(x - 9, 34), I(x + 9, 34), I(x + 4, 48), I(x - 4, 48)]).Vol(Rim, 4)); d.Add(Mat.Prop, Doll.Ink0, t => { t.Disc(c, 9, 9).Vol(Rubber, 5); t.Spot(c, 3.6, 3.6, Rim.Light); t.Stroke(Rim.Hi, c, c + Dir(f * 70, 8)); }); }
        d.Add(Mat.Prop, Doll.Ink0, t =>
        {
            t.Shape([I(-90, -30), I(88, -30), I(78, 38), I(-80, 38)]).Vol(Rusty, 10); for (int k = 0; k < 6; k++) { double x = -68 + k * 27; t.Paint([I(x, -24), I(x + 7, -24), I(x + 6, 34), I(x + 1, 34)], Rusty.Dark); t.Stroke(Rusty.Light, I(x + 8, -24), I(x + 7, 34)); }
            t.Tint((x, y, c) => { double n = Fbm(x * .06, y * .06, 14); return n > .62 ? c.To(Rgba.Hex("8A4418"), .75) : n > .57 ? c.To(Rgba.Hex("5A2A14"), .7) : c; });
            // someone was here with a can of pink: a grinning mouth with a tooth out
            t.Band(Pink, 1.7, I(-36, -4), I(-20, 14), I(8, 17), I(28, 0)); t.Band(Pink, 1.7, I(-36, -4), I(-6, 2), I(28, 0)); foreach (double q in new[] { -22.0, -10, 14 }) t.Band(Pink, 1.1, I(q, -1), I(q + 1, 13)); t.Band(Pink, 2, I(-22, -16), I(-14, -9)); t.Band(Pink, 2, I(-14, -16), I(-22, -9)); t.Band(Pink, 2, I(10, -16), I(18, -9)); t.Band(Pink, 2, I(18, -16), I(10, -9)); t.Band(Pink, .8, I(-20, 14), I(-20, 26)); t.Band(Pink, .8, I(8, 17), I(8, 31));
        });
        d.Add(Mat.Metal, Doll.Ink0, t => { t.Shape([I(-94, -37), I(92, -37), I(92, -28), I(-94, -28)]).Vol(Rim, 4); }); foreach (int s in new[] { -1, 1 }) d.Add(Mat.Metal, Doll.Ink0, t => t.Shape([I(s * 90, -16), I(s * 101, -16), I(s * 101, -4), I(s * 87, -4)]).Vol(Rim, 4));
    }
    /// <summary>A banana. peel 0 is closed, 1 half open, 2 with a bite gone.</summary>
    static void Banana(Doll d, Pt at, double deg, int peel, double k = 1)
    {
        Pt I(double x, double y) => at + new Pt(x * k, y * k).Rotate(deg); var Skin = Ramp.Of("5A3208", "C07C14", "F2B820", "FFE050", "FFF8B0"); var Flesh = Ramp.Of("8A6A3A", "D8C088", "F6E8B8", "FFF8DC", "FFFFFF");
        if (peel > 0) d.Add(Mat.Prop, Doll.Ink0, t => { t.Ribbon([I(0, 0), I(3, -14), I(8, peel == 2 ? -21 : -29)], 5.6 * k, 5.4 * k, (peel == 2 ? 5 : 2.4) * k).Vol(Flesh, 4); if (peel == 2) foreach (double q in new[] { 3.0, 8, 13 }) t.Cut(Enumerable.Range(0, 10).Select(a => I(q, -26) + Dir(a * 36, 4 * k)).ToList()); });
        d.Add(Mat.Prop, Doll.Ink0, t => t.Ribbon([I(1, -4), I(0, 8), I(-6, 20), I(-11, 24)], 6.6 * k, 6.6 * k, 4.4 * k, 1.8 * k).Vol(Skin, 5)); d.Add(Mat.Prop, Doll.Ink0, t => t.Dot(I(-12, 24), Doll.Ink0, 3));
        if (peel > 0) foreach (var (x, y, u, v) in new[] { (-9.0, -6.0, -16.0, 6.0), (10, -7, 17, 4), (1, -2, 2, 12) }) d.Add(Mat.Prop, Doll.Ink0, t => t.Ribbon([I(x * .3, -4), I(x, y), I(u, v)], 3.6 * k, 4 * k, 1 * k).Vol(Skin, 4));
    }

    public override PixelCanvas Frame(int i)
    {
        bool hit = i == 5, off = i >= 4; var d = new Doll { Light = Unit(P(-.3, -.9)), K = off ? 1.06 : .86 }; double[] tilt = [ 8, 11, 14, 9 ];
        if (!off)
        {
            var I = Tilt(P(116, 178 + (i == 2 ? 2 : i == 1 ? -1 : 0)), tilt[i]); BinBack(d, I); d.Wind = -9; d.Lift = 8;
            d.Neck = new[] { P(106, 84), P(98, 82), P(116, 96), P(116, 72) }[i]; d.Lean = new double[] { 8, -8, 24, -4 }[i]; d.HeadRot = new double[] { -2, -8, 6, -4 }[i]; if (i == 2) { d.Lips = Mouth.Grit; d.Brow = 3; } if (i == 1) d.Brow = -4; if (i == 3) { d.Brow = -2; d.Glint = .5; }
            d.Tail(d.Hip.X - 8, d.Hip.Y - 4, 60, 138 - i * 2, 34, 118, 22, 86, 34 - i * 3, 58 + i * 3);
            // arms out like it is water
            if (i == 0) d.Arm(true, P(196, 96), -.8, Hand.Open, -14, true, 1.1); if (i == 1) d.Arm(true, P(172, 40), 1, Hand.Open, -72, true, 1.1); if (i == 2) d.Arm(true, P(196, 136), -1, Hand.Open, 20, true, 1.1); if (i == 3) d.Arm(true, P(172, 118), -1, Hand.Drape, 40);
            d.Leg(true, I(34, 20), -1); d.Skirt(24); d.Torso(); if (i != 3) d.Leg(false, I(-34, 22), -.8); d.Beads(-4); d.Head();
            Flames(d, I(-88, -28), I(86, -28), 62, i * 3 + 1, true, -.42); BinFront(d, I, i);
            if (i == 3) { d.Leg(false, I(64, -46), -1, tilt[i]); }
            if (i == 0) d.Arm(false, P(22, 92), 1, Hand.Open, 196, false, 1.1); if (i == 1) d.Arm(false, P(48, 134), -1, Hand.Fist, 110); if (i == 2) d.Arm(false, d.Hd(14, 38), -.9, Hand.Pinch, -34); if (i == 3) d.Arm(false, d.Hd(24, 44), -.9, Hand.Peace, -58);
            Flames(d, I(-92, -33), I(-44, -33), 24, i + 40, false, -.3); if (i != 3) Flames(d, I(48, -33), I(90, -33), 17, i + 50, false, -.4);
        }
        else
        {
            d.Neck = P(hit ? 104 : 106, hit ? 108 : 110); d.Lean = hit ? 5 : -3; d.HeadRot = hit ? 5 : 8; d.Wind = hit ? 8 : -2; d.Lift = hit ? 14 : 0; if (hit) { d.Lips = Mouth.Chew; d.Glint = .7; d.Brow = -3; d.HatRot = 5; } else { d.Brow = -2; d.Glint = .4; }
            if (hit) d.Tail(84, 196, 52, 200, 40, 170, 60, 140, 46, 116); else d.Tail(80, 194, 44, 204, 20, 182, 22, 142, 42, 126);
            d.Leg(true, P(164, 300), -.8); d.Leg(false, P(84, 304), -.5); d.Skirt(30, 58); d.Torso(); d.Beads(hit ? 6 : 0); d.Head();
            if (!hit) { d.Arm(true, P(148, 158), 1, Hand.Fist, -60, false); Banana(d, P(152, 138), 8, 0, 1.15); d.Palm(P(146, 160), -58, Hand.Fist, true, false); d.Arm(false, P(140, 126), 1, Hand.Pinch, -20); }
            else { d.Arm(true, P(156, 138), 1, Hand.Fist, -64, false); Banana(d, P(163, 117), 2, 2, 1.15); d.Palm(P(155, 140), -60, Hand.Fist, true, false); d.Arm(false, P(66, 186), .9, Hand.Fist, 60); }
        }
        d.Grade((x, y, c, m) => hit ? c.Mul(.84, .7, .66).To(Rgba.Hex("2A0E14"), .2) : i == 4 ? c.Mul(.66, .72, .56) : c.Mul(1.02, .92, .76).To(Rgba.Hex("18261A"), .1));
        if (hit) { d.Rim(-1, 0, Flame, 4, .7); d.Rim(0, -1, Fire, 2); d.Rim(1, 0, Pink, 2); } else if (i == 4) { d.Rim(1, 0, Fire, 3); d.Rim(0, -1, Acid, 1); d.Rim(-1, 0, Acid, 2); } else { d.Rim(0, 1, Flame, 1); d.Rim(-1, 0, Fire, 2); d.Rim(1, 0, Acid, 2); d.Rim(0, -1, Acid, 1); } d.Ink(Doll.Ink0);
        if (!off) for (int k = 0; k < 14; k++) { Pt p = P(Rnd(k, i, 6) * 110, 60 + Rnd(k, i, 7) * 130); if (d.C.Get((int)p.X, (int)p.Y).A == 0) d.C.Rect((int)p.X, (int)p.Y, 2 + k % 3, 1 + k % 2, k % 2 == 0 ? Flame : Fire); }

        if (i == 4) // there it goes, small already
        {
            var o = new PixelCanvas(240, 240); var J = Tilt(P(204, 196), 11); o.Poly([J(-20, -9), J(20, -9), J(17, 11), J(-17, 11)], Black); o.Poly([J(-18, -7), J(18, -7), J(15.4, 9), J(-15.4, 9)], Rusty.Mid); o.Poly([J(-20, -9), J(20, -9), J(20, -6), J(-20, -6)], Rim.Light); foreach (double x in new[] { -13.0, 13 }) o.Ellipse(J(x, 13), 3, 3, Black);
            foreach (double x in new[] { -8.0, 7 }) { o.Line(J(x - 2, -3), J(x + 2, 1), Pink); o.Line(J(x + 2, -3), J(x - 2, 1), Pink); } o.Line(J(-7, 4), J(0, 6), Pink); o.Line(J(0, 6), J(7, 4), Pink); d.Behind(o); Flames(d, J(-19, -8), J(19, -8), 26, 77, true, -.6);
        }
        return d.C;
    }

    public override PixelCanvas Burst(int i)
    {
        // everything that was in the bin, at once: torn paper stars, slime, fire, and the garbage itself
        var o = new PixelCanvas(640, 272); Pt c = P(330, 150); double[] hole = [ 0, 0, 78, 148, 226, 318 ];
        // radius of a straight-edged star at an angle
        double Edge(double a, int n, double turn, int seed, double low, double high) { double t = ((a + turn + 720) / 360 * n * 2) % (n * 2); int k = (int)t; double f = t - k, D = Math.PI / n; double R(int q) { q %= n * 2; return q % 2 == 0 ? low * (.9 + Rnd(q, seed, 3) * .2) : high * (.72 + Rnd(q, seed) * .5); } double r0 = R(k), r1 = R(k + 1); return r0 * r1 * Math.Sin(D) / (r0 * Math.Sin(f * D) + r1 * Math.Sin((1 - f) * D)); }
        (Rgba col, double r, int n, double turn, double high, bool dots)[] layers = [ (Hot, 34, 9, 0, 92, false), (Flame, 62, 11, 12, 146, false), (Fire, 98, 10, 25, 204, true), (Pink, 142, 12, 7, 262, false), (Black, 176, 13, 31, 296, false), (Acid, 214, 11, 18, 356, true), (Purple, 270, 14, 3, 420, false), (Slime, 330, 12, 22, 500, true), (Black, 9000, 10, 0, 9900, false) ];
        for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++)
        {
            double dx = (x - c.X) * .9, dy = (y - c.Y) * 1.12, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) * 57.2958, torn = (Fbm(x * .09, y * .09, 81) - .5) * 16; double grow = i * 46;
            if (i > 1) { double h = Edge(a, 11, 9, 90, hole[i], hole[i] * 1.75) + torn; if (r < h) continue; if (r < h + 5) { o.Px[y * 640 + x] = r < h + 3 ? Paper : Rgba.Hex("8A8268"); continue; } }
            Rgba q = Black; for (int k = 0; k < layers.Length; k++) { var l = layers[k]; double e = Edge(a, l.n, l.turn + i * 4, k + 60, l.r + grow * (k < 1 ? .3 : .8), l.high + grow) + torn; if (r > e) continue; q = l.col; if (e - r < 4 && k < 8) q = k % 2 == 0 ? Black : Paper; else if (l.dots) { double gx = (x + y) / 7.0, gy = (x - y + 700) / 7.0; if (Math.Pow(gx - Math.Floor(gx) - .5, 2) + Math.Pow(gy - Math.Floor(gy) - .5, 2) < .075 + (r / e - .6) * .2) q = q.To(Black, .55); } else if (((x * 2 + y * 3) / 5 + 900) % 9 == 0 && q != Black && q != Hot) q = q.To(Black, .22); else if (q == Black && Rnd(x, y) > .985) q = Paper; break; }
            o.Px[y * 640 + x] = q;
        }
        // strips of tape and torn poster
        for (int n = 0; n < 9 - i && i < 4; n++) { double a = n * 41 + 14; Pt p = c + P(Math.Cos(a / 57.3) * (150 + i * 70 + Rnd(n, 5) * 80) * 1.2, Math.Sin(a / 57.3) * (84 + i * 40 + Rnd(n, 6) * 30)), u = Dir(a + 60 + i * 12), m = Norm(u); double w = 30 + Rnd(n, 7) * 20, h = 9 + Rnd(n, 8) * 8; var v = new List<Pt>(); for (int k = 0; k <= 6; k++) v.Add(p + u * (w * (k / 3.0 - 1)) - m * (h + Rnd(n, k, 9) * 5)); for (int k = 6; k >= 0; k--) v.Add(p + u * (w * (k / 3.0 - 1)) + m * (h + Rnd(n, k, 10) * 5)); o.Poly(v.Select(z => z + P(3, 4)).ToList(), Black); o.Poly(v, n % 3 == 0 ? Pink : n % 3 == 1 ? Paper : Acid); for (int k = -1; k < 2; k++) o.Limb(p - u * (w * .7) + m * (k * h * .5), p + u * (w * .7) + m * (k * h * .5), 1.1, 1.1, Black); }
        // the garbage: banana peels, bones, cans, a boot
        for (int n = 0; n < 15; n++)
        {
            double a = n * 24.6 + 6, r = 96 + Rnd(n, 21) * 90 + i * 58; Pt p = c + P(Math.Cos(a / 57.3) * r * 1.3, Math.Sin(a / 57.3) * r * .78 + i * i * 2); double t = a + i * 47, k = 1.5 - i * .1; if (i == 5 && n % 3 != 0) continue; if (i > 1 && Math.Abs(p.X - 316) < 124) continue; Trash(o, n % 4, p, t, k);
        }
        return o;
    }
    static void Trash(PixelCanvas o, int kind, Pt at, double deg, double k)
    {
        Pt I(double x, double y) => at + new Pt(x * k, y * k).Rotate(deg); void Draw(Action<Rgba?, double> f) { f(Black, 2.2); f(null, 0); }
        switch (kind)
        {
            case 0: Draw((q, g) => { foreach (var (u, v) in new[] { (-15.0, 9.0), (-4, 16), (11, 13), (16, 1) }) { var c = Curve([I(0, -6), I(u * .7, v * .2 - 3), I(u, v)], 8); for (int i = 0; i + 1 < c.Count; i++) { double w = (4.4 - i * .16) * k * .8 + g; o.Limb(c[i], c[i + 1], w, w, q ?? (i % 5 == 4 ? Rgba.Hex("C07C14") : Rgba.Hex("FFD83A"))); } } o.Limb(I(0, -6), I(-2, -13), 2.6 * k + g, 1.8 * k + g, q ?? Rgba.Hex("C07C14")); }); break;
            case 1: Draw((q, g) => { o.Limb(I(-14, 0), I(12, 0), 1.3 * k + g, 1.3 * k + g, q ?? Paper); for (int i = 0; i < 4; i++) o.Limb(I(-8 + i * 5, -6 + Math.Abs(i - 2)), I(-10 + i * 5, 6 - Math.Abs(i - 2)), 1 * k + g, 1 * k + g, q ?? Paper); o.Ellipse(I(16, 0), 6.5 * k + g, 5.4 * k + g, q ?? Paper, deg); o.Limb(I(-14, 0), I(-20, -6), 1.6 * k + g, 1.4 * k + g, q ?? Paper); o.Limb(I(-14, 0), I(-20, 6), 1.6 * k + g, 1.4 * k + g, q ?? Paper); }); o.Ellipse(I(17, -1), 1.6 * k, 1.6 * k, Black); break;
            case 2: Draw((q, g) => { double e = g / k; o.Poly([I(-8 - e, -11 - e), I(8 + e, -11 - e), I(7 + e, 11 + e), I(-7 - e, 11 + e)], q ?? Rgba.Hex("9AA8A0")); if (q == null) { o.Poly([I(-8, -5), I(8, -5), I(7, 6), I(-7, 6)], Pink); o.Poly([I(-8, -11), I(-4, -11), I(-3, 11), I(-7, 11)], Rgba.Hex("E8F4E0")); o.Poly([I(3, -5), I(8, -5), I(7, 6), I(3, 6)], Rgba.Hex("8E1E4A")); } }); break;
            default: Draw((q, g) => { double e = g / k; o.Poly([I(-8 - e, -14 - e), I(3 + e, -14 - e), I(4 + e, -1), I(13 + e, 3 - e), I(15 + e, 10 + e), I(-9 - e, 10 + e)], q ?? Rgba.Hex("2A2A30")); if (q == null) { o.Poly([I(-9, 7), I(15, 7), I(15, 10), I(-9, 10)], Paper); for (int i = 0; i < 3; i++) o.Limb(I(-1, -11 + i * 4), I(3.4, -10 + i * 4), .9, .9, Acid); o.Poly([I(-8, -14), I(-5, -14), I(-5, 6), I(-8, 6)], Rgba.Hex("5C5C68")); } }); break;
        }
    }
}
