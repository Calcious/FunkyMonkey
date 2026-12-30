using ForgeCore;
using RemixForge;
using static RemixForge.Geo;
namespace TitleForge;

/// <summary>Funky's face, large: hat, gold glasses and a smirk. The head of the dialogue portrait and of RemixForge's Doll, drawn again with the detail this size needs.</summary>
public sealed class Hero : RemixForge.Fig
{
    public const int Frames = 36, CellW = 340, CellH = 270; const double K = 2.3;
    static readonly Rgba Ink0 = Doll.Ink0, White = Doll.White, Warm = Rgba.Hex("FFC860"), Hot = Rgba.Hex("FFF0B8"), Pink = Rgba.Hex("F0227A"), Dusk = Rgba.Hex("140C22");
    static readonly Ramp Fur = Doll.Fur, Skin = Doll.Skin, Straw = Doll.Straw, Gold = Doll.Gold;

    double tilt = -3, hat, smirk, wind, turn, glint = -1; Pt at = new(168, 118);
    Hero() : base(CellW, CellH) => Light = Unit(P(-.5, -.8));

    /// <summary>Two slow breaths. Once on the way the smirk grows for a moment, the brim dips and a light crosses the glasses.</summary>
    public static ForgeCore.PixelCanvas Frame(int i)
    {
        double a = i * Math.PI * 4 / Frames, up = Math.Sin(a), late = Math.Sin(a - 1);
        var h = new Hero { tilt = -3 + late * .5, wind = late * 1.4, turn = i * 360.0 / Frames, at = P(168, 118 - up * 1.2) };
        h.smirk = Bump(i, 14, 6); h.hat = h.smirk * .9; h.glint = i is >= 18 and <= 23 ? (i - 18) / 5.0 : -1;
        h.Shoulders(); h.Head(); h.Finish(); return h.C.Real;
    }
    static double Bump(int i, int from, int half) { double d = Math.Abs(i - from - half) / (double)(half + 1); return Smooth(1, 0, d); }

    /// <summary>A place on the head in the coordinates of the 96x96 portrait.</summary>
    Pt Hd(double x, double y) => at + P((x - 50) * K, (y - 45) * K).Rotate(tilt);
    Pt[] Hs(params double[] v) => Pts(v).Select(p => Hd(p.X, p.Y)).ToArray();
    static Pt[] Still(params double[] v) => Pts(v).ToArray();

    void Shoulders()
    {
        var far = Doll.HaoriFar; var coat = Doll.Haori; var obi = Doll.Obi;
        Add(Mat.Cloth, Ink0, t => { t.Shape(Still(178, 186, 226, 190, 282, 212, 312, 250, 322, 290, 160, 290), true).Vol(far, 14); t.Bend(far.Line, Still(252, 214, 262, 240, 260, 275)).Bend(far.Line, Still(288, 232, 292, 252, 290, 275)); });
        Add(Mat.Cloth, Ink0, t => { t.Shape(Still(156, 182, 108, 188, 50, 212, 24, 246, 12, 292, 190, 292), true).Vol(coat, 16); t.Bend(coat.Dark, Still(82, 214, 74, 240, 80, 275)).Bend(coat.Dark, Still(46, 232, 40, 252, 44, 275)).Bend(coat.Light, Still(85, 214, 77, 240, 83, 275)); });
        Add(Mat.Fur, Ink0, t => t.Shape(Still(128, 180, 212, 180, 204, 226, 178, 292, 160, 292, 138, 226)).Vol(Fur, 14).Stroke(Fur.Dark, Still(160, 226, 166, 262)).Stroke(Fur.Dark, Still(182, 226, 178, 256)).Stroke(Fur.Light, Still(150, 222, 156, 246)));
        Add(Mat.Cloth, Ink0, t => { t.Ribbon(Still(216, 184, 214, 220, 196, 262, 182, 296), 9, 10, 10).Vol(obi.Down, 7, 9); t.Bend(Gold.Dark, Still(221, 184, 219, 222, 201, 264, 188, 294)); });
        Add(Mat.Cloth, Ink0, t => { t.Ribbon(Still(122, 184, 130, 220, 150, 262, 168, 296), 10, 11, 11).Vol(obi, 7, 9); t.Bend(Gold.Mid, Still(116, 186, 124, 222, 144, 264, 160, 294)).Bend(Gold.Light, Still(117, 186, 125, 222, 145, 264, 161, 294)); });
        foreach (var (x, y) in new[] { (134.0, 214.0), (148, 230), (206, 214), (194, 230) }) Ball(P(x, y), 9.5, Doll.Bead);
        Ball(P(171, 238), 12, Doll.Master);
    }
    void Ball(Pt c, double r, Ramp k) => Add(Mat.Prop, Ink0, t => t.Disc(c, r, r).Vol(k, r * 1.1, .8, .3, -.15).Dot(c + P(-r * .45, -r * .5), k.Hi, 2));

    void Head()
    {
        double w = wind;
        Add(Mat.Fur, Ink0, t => // the mane behind the jaw
        {
            t.Shape(Hs(30, 34, 22 + w * .6, 40, 26, 44, 15 + w, 50, 23, 53, 13 + w * 1.3, 61, 23, 62, 15 + w * 1.4, 72, 27, 70, 23 + w * 1.2, 81, 34, 75, 34 + w, 87, 42, 79, 46 + w * .7, 89, 53, 79, 60 + w * .5, 86, 64, 77, 71 + w * .3, 80, 72, 70, 72, 34)).Vol(Fur, 13);
            foreach (var l in Strands) { Pt a = Hd(l[0], l[1]), b = Hd(l[2] + w, l[3]), m = Mix(a, b, .5) + P(2, 3); t.Bend(Fur.Line, a, m, b).Bend(Fur.Light, a + P(2, 0), m + P(2, 0), b + P(2, -1)); }
        });
        Add(Mat.Fur, Fur.Line, t =>
        {
            t.Shape(Hs(33, 40, 36, 26, 50, 22, 66, 24, 73, 36, 72, 52, 64, 66, 50, 68, 38, 59), true).Vol(Fur, 13);
            for (int i = 0; i < 16; i++) { double q = i / 15.0; Pt a = Hd(35 + q * 9, 40 + q * 24), b = a + P(-5 - Rnd(i, 2) * 5, 6 + Rnd(i, 3) * 5); t.Stroke(i % 3 == 0 ? Fur.Hi : i % 2 == 0 ? Fur.Light : Fur.Dark, a, b); }
        });
        Add(Mat.Skin, Skin.Line, t => { t.Disc(Hd(30.5, 48), 6 * K, 8.2 * K, tilt - 6).Vol(Skin, 9, 9); t.Spot(Hd(31.6, 49), 3.4 * K, 5.6 * K, Skin.Dark, tilt - 6).Spot(Hd(32.6, 50.4), 2 * K, 3.6 * K, Skin.Line, tilt - 6).Bend(Skin.Hi, Hs(26.4, 50, 26, 45, 28.6, 41.8)); });
        // earring: a real ring at this size
        Add(Mat.Gold, Ink0, t => { t.C.Ellipse(Hd(28.6, 60), 7, 8, (u, v) => u * u + v * v < .34 ? Rgba.Clear : u + v < -.5 ? Gold.Hi : u + v > .5 ? Gold.Dark : Gold.Mid, tilt); });
        // the bare part of the face
        Add(Mat.Skin, Skin.Line, t => { t.Shape(Hs(39, 44, 41, 36, 48, 31, 57, 33, 63, 37, 69, 33, 76, 38, 77, 50, 62, 58, 44, 57), true).Vol(Skin, 8, 9, 9); t.Tint((x, y, c) => { double q = ((P(x, y) - at).Rotate(-tilt).Y / K + 45 - 32) / 5; return q < Real(x, y) ? Skin.Dark : c; }); });
        Muzzle(); Brows();
        Lens(50.6, 50.4, 10.6, 8.8, true); Lens(72.4, 48.8, 7.6, 8.2, false);
        Add(Mat.Gold, Ink0, t => { Tube(t, 2.2, Gold.Mid, Hs(32, 48.4, 40, 48.6)); Tube(t, 1, Gold.Hi, Hs(33, 48, 39.4, 48.2)); });
        Add(Mat.Gold, Ink0, t => { Tube(t, 2.4, Gold.Mid, Hs(61, 47, 63.4, 45.4, 65.6, 46.2)); Tube(t, 1, Gold.Hi, Hs(61.4, 46.4, 63.4, 44.9, 65.2, 45.7)); });
        Hat(Hd(47.4, 21.4 + hat * .9), tilt - 1.5 + hat * 1.2);
    }
    static double Real(int x, int y) => ForgeCore.PixelCanvas.Bayer(x, y);
    static void Tube(RemixForge.Part t, double r, Rgba c, Pt[] p) { var q = Curve(p); for (int i = 0; i + 1 < q.Count; i++) t.C.Limb(q[i], q[i + 1], r, r, c); }
    static readonly double[][] Strands = [[30, 42, 19, 50], [31, 50, 18, 60], [32, 57, 19, 71], [36, 64, 27, 79], [41, 68, 37, 84], [47, 71, 47, 86], [54, 72, 59, 83], [62, 71, 69, 78], [34, 60, 24, 74], [44, 70, 41, 82]];

    /// <summary>One corner of the mouth goes up into the cheek and shows a little tooth.</summary>
    void Muzzle()
    {
        double s = 1 + smirk * .55, up = s * 3.2;
        Add(Mat.Skin, Skin.Line, t =>
        {
            t.Shape(Hs(45, 61, 49, 54.6, 60, 52, 72, 51.6, 80, 55.4 - s * .5, 82, 62 - s * .5, 76, 70.4, 62, 74.4, 49, 70.4), true).Vol(Skin, 13, .9, .16);
            t.Spot(Hd(62, 71.8), 7 * K, 1.4 * K, Skin.Dark, tilt - 5); // under the lip
            // the lifted cheek
            t.Bend(Skin.Dark, Hs(77.6, 54.4 - s, 80.6, 57.6 - s, 80.8, 61 - s)); t.Bend(Skin.Dark, Hs(50.6, 63.4, 49.2, 66, 50.4, 68.4));
        });
        Add(Mat.Skin, Rgba.Clear, t =>
        {
            foreach (var (x, y) in new[] { (63.0, 57.4), (72.0, 56.2) }) { Tube(t, 1.9, Ink0, Hs(x, y, x + 1.7, y - .3)); }
            t.Free(Skin.Hi, Hs(64, 54.6, 72, 53.8)); t.Free(Skin.Hi, Hs(64, 55, 72, 54.2));
            // teeth first, then the line of the lips over them
            Pt[] top = Hs(69, 66, 74, 64.2 - up * .3, 79.6, 59.8 - up * .5), low = Hs(69, 66.2, 74.4, 65.8 - up * .25, 79.6, 60 - up * .5);
            var teeth = Curve(top); var back = Curve(low); back.Reverse(); teeth.AddRange(back); t.C.Poly(teeth, White); foreach (double x in new[] { 73.4, 76.4 }) t.Free(Skin.Light, Hs(x, 64.4 - (x - 73) * .6, x + .2, 65.8 - (x - 73) * .6));
            Tube(t, 1.5, Ink0, Hs(52, 65.4, 57, 67.2, 64, 67.2, 69, 66, 74, 64 - up * .3, 78, 61 - up * .5, 80, 58.4 - up * .5)); Tube(t, 1.2, Ink0, Hs(69, 66.4, 74.6, 66 - up * .25, 78.4, 62.6 - up * .5, 79.8, 59.6 - up * .5));
            Tube(t, .8, Skin.Hi, Hs(57, 69.6, 64, 69.6, 70, 69.2));
        });
    }
    void Brows()
    {
        double b = smirk * 1.3;
        // the one that knows something stands high above the rim, the far one stays down
        Add(Mat.Fur, Ink0, t => t.Shape(Hs(39, 41.6 - b * .4, 43, 37 - b, 50, 35 - b, 57, 36.6 - b, 62, 41 - b * .3, 60.4, 42, 55, 39.4 - b, 49.6, 38.4 - b, 44, 39.8 - b, 40.4, 43 - b * .4)).Flat(Fur.Dark).Stroke(Fur.Light, Hs(43, 38.2 - b, 50, 36.2 - b, 56, 37.6 - b)));
        Add(Mat.Fur, Fur.Line, t => t.Shape(Hs(64, 41.4, 70, 38.2, 77, 38.4, 80, 40.6, 77, 41, 71, 41, 65, 43.4)).Flat(Fur.Dark).Stroke(Fur.Light, Hs(67, 40.2, 71, 38.9, 76, 39.2)));
    }

    /// <summary>Gold rim and dark glass. The turning record is mirrored in the near one, the evening and somebody's shape in the far one.</summary>
    void Lens(double x, double y, double rx, double ry, bool near)
    {
        Pt c = Hd(x, y); Rgba deep = Rgba.Hex("0D0F1A"), blue = Rgba.Hex("16283A"), sea = Rgba.Hex("245560"), foam = Rgba.Hex("4FA0A0");
        Add(Mat.Gold, Ink0, t =>
        {
            t.C.Ellipse(c, rx * K, ry * K, (u, v) => u + v < -.75 ? Gold.Hi : u + v > .75 ? Gold.Dark : u + v > .3 ? Gold.Mid : Gold.Light, tilt); t.C.Ellipse(c, rx * K - 3, ry * K - 3, Gold.Line, tilt);
            t.C.Ellipse(c, rx * K - 4, ry * K - 4, (u, v) =>
            {
                double dith = (ForgeCore.PixelCanvas.Bayer((int)(u * 40 + 400), (int)(v * 40 + 400)) - .5) * .22; double d = u * .35 + v + dith; Rgba g = d > .72 ? foam : d > .38 ? sea : d > -.1 ? blue : deep;
                double mx = near ? -.42 : -.5, my = .62, du = (u - mx) * rx / ry, dv = v - my, r = Math.Sqrt(du * du + dv * dv), an = Math.Atan2(dv, du) * 180 / Math.PI;
                double size = near ? .98 : .9;
                if (r < size) { double spin = ((an - turn) % 360 + 720) % 360, beam = Math.Abs(Math.Cos((an - 45) * Math.PI / 180)); g = r < size * .05 ? deep : r < size * .24 ? (spin < 180 ? Rgba.Hex("D8407E") : Rgba.Hex("A82E66")) : r > size - .08 ? Rgba.Hex("FFDC8C") : beam > .93 ? Rgba.Hex("FFDC8C") : beam > .75 ? Rgba.Hex("F0AC44") : (int)(r * 22) % 3 == 0 ? Rgba.Hex("9A4A26") : Rgba.Hex("DE8A30"); }
                if (glint >= 0 && Math.Abs(u - v * .5 - 1.7 + (1 - glint) * 3.4) < .26) return White;
                return g;
            }, tilt);
            Tube(t, 1.6, White, [Hd(x - rx * .62, y - ry * .1), Hd(x - rx * .5, y - ry * .4), Hd(x - rx * .22, y - ry * .62)]);
            t.C.Ellipse(Hd(x - rx * .64, y + ry * .16), 1.6, 1.8, White);
        });
    }

    void Hat(Pt mid, double deg)
    {
        Pt Q(double x, double y) => mid + P((x - 48) * K, (y - 26) * K).Rotate(deg); Pt[] Qs(params double[] v) => Pts(v).Select(p => Q(p.X, p.Y)).ToArray();
        Add(Mat.Straw, Ink0, t =>
        {
            t.Shape(Qs(0, 28.6, 9, 23, 20, 17, 33, 8.4, 43, 1.2, 47, -.6, 51, .4, 62, 11.4, 78, 24, 88, 32, 97, 40.4, 90, 42.4, 80, 42.6, 66, 40.8, 46, 37.6, 26, 34.4, 10, 32.4)).Vol(Straw, 15, .62, .2, -.18);
            // the weave: ribs from the tip, rings across them
            for (int i = 0; i <= 15; i++) { double q = i / 15.0, bx = 4 + q * 88, by = 30 + q * 11.4 - Math.Sin(q * Math.PI) * -1.2; t.Bend(i % 3 == 0 ? Straw.Line : Straw.Dark, Q(47 + (q - .5) * 3, 3), Q(47 + (bx - 47) * .5 + (q - .5) * 2, 3 + (by - 3) * .47), Q(bx, by)); }
            foreach (double r in new[] { .2, .3, .56, .66, .76, .86 }) { var a = new List<Pt>(); for (int i = 0; i <= 8; i++) { double q = i / 8.0; a.Add(Q(47 + (2 + q * 92 - 47) * r, 2 + (29 + q * 12 + Math.Sin(q * Math.PI) * 2 - 2) * r)); } t.Bend(Straw.Dark, [.. a]).Bend(Straw.Light, [.. a.Select(p => p + P(0, 1))]); }
            for (int i = 0; i < 90; i++) { double u = Rnd(i, 7), r = .3 + Rnd(i, 8) * .66; Pt a = Q(47 + (2 + u * 92 - 47) * r, 2 + (29 + u * 12) * r), b = a + P(4 + Rnd(i, 9) * 4, 1).Rotate(deg); t.Stroke(i % 3 == 0 ? Straw.Hi : i % 3 == 1 ? Straw.Light : Straw.Dark, a, b); }
            // the ribbon and its stud
            t.Paint(Qs(24.6, 14.8, 36, 17, 50, 19, 64, 18.2, 68.6, 17, 74, 21.8, 60, 25, 46, 25, 30, 22.6, 18, 19.4), Doll.Accent).Bend(Doll.AccentDark, Qs(18, 19, 31, 22, 45, 24.4, 60, 24.4, 73, 21.4)).Bend(Doll.AccentHi, Qs(26, 15.6, 36, 17.8, 50, 19.8, 64, 19)).Bend(Doll.AccentDark, Qs(22, 18.2, 34, 20.8, 48, 22.6, 60, 22.4, 71, 20.4));
            t.Spot(Q(45, 21.6), 4.4 * K, 4.4 * K, Ink0).Spot(Q(45, 21.6), 3.7 * K, 3.7 * K, Gold.Dark).Spot(Q(44.7, 21.2), 3.1 * K, 3.1 * K, Gold.Mid).Spot(Q(44, 20.4), 1.7 * K, 1.7 * K, Gold.Light).Spot(Q(43.6, 20), .7 * K, .7 * K, Gold.Hi);
            t.Band(Doll.AccentDark, 3.4, Qs(2, 29.6, 12, 31.8, 26, 33.8, 46, 37, 66, 40.2, 80, 42, 95, 41)).Band(Doll.Accent, 1.8, Qs(2, 28.8, 12, 31, 26, 33, 46, 36.2, 66, 39.4, 80, 41.2, 95, 40.2));
        });
    }

    void Finish()
    {
        // the coat sinks into the dark of the stage, dithered like the sky
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int i = y * W + x; if (C.Px[i].A == 0) continue; double q = Math.Max(0, (y - 196) / 62.0) + Math.Max(0, Math.Abs(x - 168) - 96) / 90.0; int step = (int)(q * 5 + ForgeCore.PixelCanvas.Bayer(x, y)); if (step > 0) C.Px[i] = Rgba.Lerp(C.Px[i], Dusk, Math.Min(1, step / 5.0)) with { A = 255 }; }
        Rim(0, -1, Hot, 2, .5, (x, y) => y < 215); Rim(-1, 0, Warm, 3, .5, (x, y) => y < 226); Rim(1, 0, Warm, 3, .5, (x, y) => y < 226); Rim(0, 1, Pink, 1, .5, (x, y) => y < 190); Ink(Ink0, 2);
    }
}
