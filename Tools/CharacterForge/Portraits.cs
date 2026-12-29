using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>96x96 busts for dialogue and boss select. All face right, lit from the upper left.</summary>
public static partial class Portraits
{
    static readonly Rgba Ink = CorePalette.Ink, White = Rgba.Hex("FFF8E6"), None = Rgba.Clear;
    static readonly Ramp Gold = FunkyLook.Gold;

    // ---- drawing shorthand: coordinates are x,y pairs in the 96x96 cell ----
    sealed class Bust
    {
        public readonly Fig F = new(96, 96);
        static Pt[] Pts(double[] v) { var p = new Pt[v.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = new(v[i * 2], v[i * 2 + 1]); return p; }
        public Bust Soft(Ramp r, int lit, int shade, int hi, params double[] v) { F.Add(Mat.Fur, r.Line, t => t.Shape(Pts(v), true).Form(r, lit, shade, hi)); return this; }
        public Bust Hard(Ramp r, int lit, int shade, int hi, params double[] v) { F.Add(Mat.Cloth, r.Line, t => t.Shape(Pts(v)).Form(r, lit, shade, hi)); return this; }
        public Bust Tube(Ramp r, double[] w, int lit, int shade, params double[] v) { F.Add(Mat.Fur, r.Line, t => t.Ribbon(Pts(v), w).Form(r, lit, shade, 0)); return this; }
        public Bust Disc(Ramp r, int lit, int shade, int hi, double x, double y, double rx, double ry, double deg = 0) { F.Add(Mat.Skin, r.Line, t => t.Disc(new(x, y), rx, ry, deg).Form(r, lit, shade, hi)); return this; }
        /// <summary>Flat color on top of what is already there, with no separating line.</summary>
        public Bust Flat(Rgba c, params double[] v) { var t = new PixelCanvas(96, 96); t.Poly(Pts(v), c); return Over(t); }
        public Bust Spot(Rgba c, double x, double y, double rx, double ry) { var t = new PixelCanvas(96, 96); t.Ellipse(new(x, y), rx, ry, c); return Over(t); }
        public Bust Line(Rgba c, params double[] v) { var t = new PixelCanvas(96, 96); var p = Pts(v); for (int i = 0; i + 1 < p.Length; i++) t.Line(p[i], p[i + 1], c); return Over(t); }
        public Bust Bend(Rgba c, params double[] v) { var t = new PixelCanvas(96, 96); var p = Curve(Pts(v), 8); for (int i = 0; i + 1 < p.Count; i++) t.Line(p[i], p[i + 1], c); return Over(t); }
        public Bust Dots(Rgba c, params int[] v) { for (int i = 0; i < v.Length; i += 2) F.C.Set(v[i], v[i + 1], c); return this; }
        Bust Over(PixelCanvas t) { for (int i = 0; i < t.Px.Length; i++) if (t.Px[i].A > 0) { F.C.Px[i] = t.Px[i]; if (F.M[i] == Mat.None) F.M[i] = Mat.Gold; } return this; }
        public Bust Chain(double thick, params double[] v)
        {
            F.Add(Mat.Gold, Ink, t => { var p = Curve(Pts(v), 10); double run = 0; for (int i = 1; i < p.Count; i++) { run += (p[i] - p[i - 1]).Length; if (run < thick * 1.7) continue; run = 0; t.C.Ellipse(p[i], thick, thick * .8, Gold.Mid); t.Dot(p[i] + new Pt(-.7, -.7), Gold.Hi); t.Dot(p[i] + new Pt(thick * .5, thick * .4), Gold.Dark); } }); return this;
        }
        public PixelCanvas Done(Rgba rim) { F.Rim(m => m is Mat.Fur or Mat.Cloth or Mat.Skin ? rim : None, -1, 0); F.Finish(Ink); return F.C; }
    }

    public static void Save(string art, string prev)
    {
        var all = new (string id, Func<PixelCanvas> draw)[] { ("funky", () => Funky(FunkyLook.Classic)), ("metal_goat", Goat), ("synth_hawk", Hawk), ("bass_peacock", Peacock), ("mc_bamboo", Bamboo), ("kurt_crowbain", Crowbain), ("emo_owl", Owl), ("punk_rat", Rat), ("electro_flamingo", Flamingo) };
        foreach (bool s in new[] { false, true }) { var h = HeadStudy(FunkyLook.Classic, s); h.SavePng(Path.Combine(prev, $"funky_head_{h.Width}.png")); }
        // the boss outfits, same three sizes
        foreach (var (id, l) in new[] { ("funky_tour", FunkyLook.TourShirt), ("funky_neon", FunkyLook.NeonRider), ("funky_flannel", FunkyLook.FlannelDrifter) }) { string at = Path.Combine(art, "Portraits"); Funky(l).SavePng(Path.Combine(at, id + ".png")); HeadStudy(l, false).SavePng(Path.Combine(at, id + "_48.png")); HeadStudy(l, true).SavePng(Path.Combine(at, id + "_32.png")); }
        var bosses = new PixelCanvas(176, 192); bosses.Fill(CorePalette.Midnight); foreach (var (l, y) in new[] { (FunkyLook.TourShirt, 0), (FunkyLook.NeonRider, 96) }) { bosses.Blit(Funky(l), 0, y); bosses.Blit(HeadStudy(l, false), 96, y + 24); bosses.Blit(HeadStudy(l, true), 144, y + 32); } bosses.Upscale(6).SavePng(Path.Combine(prev, "funky_boss_outfit_portraits_6x.png"));
        var drift = new PixelCanvas(176, 96); drift.Fill(CorePalette.Midnight); drift.Blit(Funky(FunkyLook.FlannelDrifter), 0, 0); drift.Blit(HeadStudy(FunkyLook.FlannelDrifter, false), 96, 24); drift.Blit(HeadStudy(FunkyLook.FlannelDrifter, true), 144, 32); drift.Upscale(6).SavePng(Path.Combine(prev, "funky_flannel_portraits_6x.png"));
        // the second outfit: the 96 px bust and the 48 and 32 px heads
        FunkyLook sat = FunkyLook.Saturday; string folder = Path.Combine(art, "Portraits"); Funky(sat).SavePng(Path.Combine(folder, "funky_saturday.png")); HeadStudy(sat, false).SavePng(Path.Combine(folder, "funky_saturday_48.png")); HeadStudy(sat, true).SavePng(Path.Combine(folder, "funky_saturday_32.png"));
        var both = new PixelCanvas(176, 192); both.Fill(CorePalette.Midnight); foreach (var (l, y) in new[] { (FunkyLook.Classic, 0), (sat, 96) }) { both.Blit(Funky(l), 0, y); both.Blit(HeadStudy(l, false), 96, y + 24); both.Blit(HeadStudy(l, true), 144, y + 32); } both.Upscale(6).SavePng(Path.Combine(prev, "funky_outfit_portraits_6x.png"));
        var look = new PixelCanvas(96 + 48 + 32, 96); look.Fill(CorePalette.Midnight); look.Blit(Funky(FunkyLook.Classic), 0, 0); look.Blit(HeadStudy(FunkyLook.Classic, false), 96, 24); look.Blit(HeadStudy(FunkyLook.Classic, true), 144, 32); look.Upscale(8).SavePng(Path.Combine(prev, "funky_look_8x.png"));
        var sheet = new PixelCanvas(96 * 5, 96 * 2); sheet.Fill(CorePalette.Midnight); int i = 0;
        foreach (var (id, draw) in all) { var c = draw(); c.SavePng(Path.Combine(art, "Portraits", id + ".png")); sheet.Blit(c, i % 5 * 96, i / 5 * 96); i++; }
        sheet.Upscale(4).SavePng(Path.Combine(prev, "portraits_4x.png")); var black = new PixelCanvas(480, 192); black.Fill(Rgba.Hex("7F9A98")); black.Blit(SheetOnly(all.Select(a => a.draw()).ToList()).Silhouette(Ink), 0, 0); black.Upscale(2).SavePng(Path.Combine(prev, "portraits_silhouette.png"));
    }
    static PixelCanvas SheetOnly(List<PixelCanvas> p) { var o = new PixelCanvas(480, 192); for (int i = 0; i < p.Count; i++) o.Blit(p[i], i % 5 * 96, i / 5 * 96); return o; }

    // Reference for Funky: hat low, dark round shades over both eyes, one corner of the mouth up.
    static PixelCanvas Funky(FunkyLook L)
    {
        var b = new Bust(); Ramp fur = FunkyLook.Fur, skin = FunkyLook.Skin, coat = L.Haori, straw = L.Straw, bead = L.Bead; bool disco = L.Disco;
        // narrow sloping shoulders, open haori
        if (L.Tour)
        {
            // bare shoulders, then the shirt with its print
            b.Soft(fur, 3, 3, 1, 8, 100, 11, 86, 22, 76, 38, 72, 40, 100).Soft(fur, 0, 4, 0, 66, 74, 78, 77, 86, 86, 88, 100, 66, 100);
            b.Hard(coat, 2, 3, 1, 20, 97, 23, 80, 30, 74, 38, 73, 46, 82, 55, 86, 64, 82, 70, 74, 73, 76, 78, 84, 79, 97).Line(L.Trim, 24, 80, 21, 96).Line(L.Trim, 77, 84, 78, 96);
        }
        else if (L.Neon)
        {
            b.Hard(coat, 3, 3, 1, 10, 97, 13, 85, 23, 76, 36, 70, 48, 70, 58, 97).Hard(L.HaoriFar, 0, 3, 0, 58, 97, 64, 70, 74, 74, 82, 82, 86, 97);
            b.Line(L.Glow, 14, 87, 26, 78, 38, 74).Line(L.AccentHi, 15, 86, 26, 77).Line(L.Glow, 24, 82, 29, 97).Line(L.TrimFar, 76, 78, 80, 97);
        }
        else if (L.Flannel) FlannelCoat(b, L);
        else b.Hard(coat, 3, 3, 1, 12, 97, 15, 85, 24, 77, 36, 71, 48, 70, 56, 97).Hard(L.HaoriFar, 0, 3, 0, 60, 70, 70, 74, 79, 82, 83, 97, 58, 97);
        if (L.Flannel) b.Hard(fur, 1, 4, 0, 40, 64, 68, 64, 70, 76, 62, 88, 46, 88, 38, 74); else
        if (L.Tour || L.Neon) b.Hard(fur, 1, 4, 0, 40, 64, 68, 64, 70, 76, 62, 88, 46, 88, 38, 74); else
        b.Hard(fur, 1, 4, 0, 40, 64, 64, 64, 67, 74, 63, 97, 48, 97).Line(coat.Dark, 23, 84, 28, 97).Line(coat.Dark, 32, 77, 38, 97).Line(coat.Light, 33, 77, 39, 97);
        if (L.Flannel) FlannelFront(b, L); else
        if (disco) b.Hard(L.Shirt, 2, 3, 0, 38, 70, 54, 88, 66, 70, 72, 76, 68, 97, 46, 97);
        else if (L.Neon) b.Hard(coat, 2, 2, 1, 33, 66, 41, 64, 57, 88, 57, 97, 45, 97, 34, 76).Line(L.Glow, 42, 65, 58, 88, 58, 97).Hard(L.HaoriFar, 1, 2, 0, 68, 66, 75, 68, 74, 78, 60, 97, 58, 88).Line(L.Glow, 69, 67, 59, 88);
        else if (!L.Tour) b.Hard(L.Obi, 1, 1, 0, 36, 71, 43, 68, 55, 97, 47, 97).Line(Gold.Mid, 41, 71, 51, 96).Hard(L.Obi, 1, 1, 0, 64, 69, 70, 73, 68, 97, 62, 97).Line(Gold.Mid, 67, 74, 65, 96);
        // lion-like mane behind the jaw
        b.Hard(fur, 3, 3, 0, 28, 34, 22, 44, 27, 45, 18, 55, 26, 55, 20, 66, 30, 64, 27, 76, 37, 70, 39, 81, 46, 73, 52, 82, 57, 74, 64, 79, 65, 71, 72, 70, 70, 34);
        foreach (var l in new[] { new[] { 30, 44, 22, 54 }, new[] { 31, 54, 25, 65 }, new[] { 35, 60, 31, 73 }, new[] { 41, 66, 40, 77 }, new[] { 50, 70, 51, 79 } }) { b.Line(fur.Line, l[0], l[1], l[2], l[3]); b.Line(fur.Light, l[0] + 1, l[1], l[2] + 1, l[3]); }
        if (disco)
        {
            // chain and medallion on bare fur, then collar points like wings
            b.Chain(1.9, 42, 72, 46, 82, 55, 89, 63, 82, 68, 72); Ball(b, 55.5, 90, 5.4, L.Master); b.Spot(L.Accent, 55.5, 90, 2, 2);
            b.Hard(L.HaoriFar, 2, 2, 1, 66, 66, 78, 70, 92, 82, 77, 83, 72, 97, 64, 97, 69, 80).Line(Gold.Mid, 79, 71, 91, 82, 77, 82, 71, 96);
            b.Hard(coat, 3, 2, 1, 38, 66, 26, 70, 7, 82, 27, 85, 25, 90, 46, 97, 51, 97, 43, 80).Line(Gold.Mid, 25, 71, 9, 82, 28, 84, 26, 89, 45, 96).Line(Gold.Dark, 26, 72, 12, 82, 30, 84);
        }
        else if (L.Tour)
        {
            foreach (var (x, y) in new[] { (36, 72), (40, 78), (46, 82), (64, 81), (69, 76), (72, 70) }) Ball(b, x, y, 3.7, bead); Ball(b, 55, 83, 4.6, L.Master);
            // the tips of the printed horns and the brow of the skull
            Rgba w = FunkyLook.Bone.Light, d = FunkyLook.Bone.Mid; b.Flat(w, 30, 81, 33, 87, 42, 90, 66, 90, 72, 87, 75, 81, 77, 88, 72, 93, 66, 95, 65, 97, 42, 97, 41, 95, 33, 93, 27, 88).Flat(d, 75, 81, 77, 88, 72, 93, 66, 95, 65, 97, 61, 97, 62, 91, 70, 89).Flat(Ink, 45, 93, 51, 95, 51, 97, 46, 97).Flat(Ink, 61, 93, 55, 95, 55, 97, 60, 97);
        }
        else {
        // prayer beads: large, wooden, one amber master bead with a tassel
        foreach (var (x, y) in new[] { (38, 74), (41, 81), (47, 87), (65, 86), (69, 80), (70, 73) }) Ball(b, x, y, 4.4, bead);
        b.Flat(L.Accent, 53, 92, 60, 92, 62, 97, 51, 97).Line(L.AccentDark, 55, 93, 54, 96).Line(L.AccentDark, 58, 93, 59, 96); Ball(b, 56.5, 88, 5.6, L.Master);
        }
        // long narrow face
        b.Soft(fur, 2, 3, 0, 33, 40, 36, 26, 50, 22, 66, 24, 72, 36, 71, 52, 62, 66, 50, 67, 38, 58);
        b.Disc(skin, 1, 2, 0, 31, 47, 5, 7).Spot(skin.Dark, 32, 48, 2.4, 4.4); b.F.Add(Mat.Gold, Ink, t => t.Disc(new(29, 55), 2.4, 2.4).Form(Gold, 1, 1));
        b.Soft(skin, 0, 2, 0, 42, 42, 46, 34, 56, 36, 62, 38, 68, 34, 74, 40, 74, 50, 62, 57, 47, 54);
        b.Soft(skin, 2, 3, 1, 46, 60, 50, 54, 60, 51, 72, 51, 79, 56, 80, 63, 73, 70, 61, 73, 50, 69);
        // brows: near one pressed flat, far one lifted
        b.Flat(fur.Dark, 40, 39, 58, 41, 60, 44, 40, 42).Flat(fur.Dark, 64, 36, 70, 31, 76, 33, 76, 35, 70, 35, 65, 39);
        // round sunglasses worn properly: both eyes stay hidden behind near-black lenses
        if (L.Neon) Visor(b, L); else { b.Line(Gold.Dark, 33, 48, 43, 47).Line(Gold.Mid, 33, 47, 43, 46); Lens(b, L, 51, disco ? 50 : 49, disco ? 11.2 : 9.6, disco ? 10 : 7.8); Lens(b, L, 71, disco ? 48 : 47, disco ? 8.6 : 7.2, disco ? 9.2 : 7.2); b.Line(Gold.Mid, 60, 46, 65, 45).Line(Gold.Light, 60, 45, 65, 44); }
        b.Dots(Ink, 63, 64, 64, 64, 71, 63, 72, 63);
        // closed smirk, pulled up into the far cheek
        b.Bend(Ink, 53, 67, 62, 69, 70, 68, 76, 65, 79, 60).Line(skin.Hi, 78, 59, 80, 62).Line(skin.Dark, 60, 71, 68, 70).Line(skin.Dark, 53, 65, 54, 68);
        // brim shadow, then the hat
        b.Line(fur.Line, 35, 34, 74, 38).Line(fur.Line, 35, 35, 66, 37);
        if (L.Tour) foreach (var h in new[] { new[] { 25.0, 20, 15, 14, 10, 8, 12, 1 }, new[] { 68.0, 24, 80, 19, 86, 11, 83, 3 } }) b.F.Add(Mat.Hair, Ink, t =>
        {
            var c = new[] { new Pt(h[0], h[1]), new Pt(h[2], h[3]), new Pt(h[4], h[5]), new Pt(h[6], h[7]) }; t.Ribbon(c, 6, 5, 3.4, .5).Form(FunkyLook.Bone, 2, 2, 1); var q = Curve(c, 6);
            for (int i = 6; i < q.Count - 4; i += 3) { Pt u = q[i + 1] - q[i - 1]; Pt n = new Pt(-u.Y, u.X) * (5 / Math.Max(.1, u.Length)); t.Stroke(FunkyLook.Bone.Dark, q[i] - n, q[i] + n); }
        });
        b.Hard(straw, 3, 3, 1, 1, 28, 18, 18, 33, 9, 44, 1, 50, 1, 62, 13, 78, 25, 95, 40, 84, 42, 66, 40, 46, 37, 26, 34, 12, 32);
        foreach (var l in new[] { new[] { 42, 7, 13, 30 }, new[] { 44, 7, 28, 33 }, new[] { 47, 7, 46, 36 }, new[] { 49, 7, 64, 38 }, new[] { 51, 7, 81, 40 } }) b.Line(straw.Dark, l[0], l[1], l[2], l[3]);
        b.Bend(straw.Dark, 12, 25, 28, 27, 48, 30, 66, 33, 84, 37).Bend(straw.Dark, 31, 13, 39, 13, 48, 14, 57, 13).Bend(straw.Light, 12, 26, 28, 28, 48, 31, 66, 34, 84, 38);
        if (disco) b.Flat(L.Accent, 27, 14, 38, 14, 50, 16, 64, 15, 73, 22, 60, 27, 44, 26, 30, 24, 19, 21);
        if (L.Flannel) FlannelHat(b, L);
        if (L.Neon) b.Flat(L.AccentDark, 26, 15, 37, 15, 50, 17, 64, 16, 72, 22, 60, 27, 44, 26, 30, 24, 20, 21);
        b.Flat(L.Accent, 25, 17, 36, 18, 50, 20, 64, 19, 69, 23, 58, 25, 44, 24, 30, 22, 21, 21).Line(L.AccentDark, 22, 21, 31, 22, 44, 24, 58, 25, 68, 23).Line(L.AccentHi, 27, 17, 36, 18, 49, 20).Spot(Gold.Mid, 46, 22, 3, 3).Spot(Gold.Hi, 45, 21, 1, 1);
        if (!L.Flannel) b.Bend(disco ? Gold.Mid : L.Accent, 3, 29, 12, 31, 26, 33, 46, 36, 66, 39, 84, 41, 93, 40);
        return b.Done(L.Rim);
    }
    static void Ball(Bust b, double x, double y, double r, Ramp k) { b.Disc(k, 1, 2, 0, x, y, r, r); b.Dots(k.Hi, (int)(x - r * .4), (int)(y - r * .5), (int)(x - r * .4) + 1, (int)(y - r * .5)); }
    static void Lens(Bust b, FunkyLook L, double x, double y, double rx, double ry)
    {
        b.F.Add(Mat.Gold, Ink, t =>
        {
            t.C.Ellipse(new Pt(x, y), rx, ry, (u, v) => u + v < -.7 ? Gold.Hi : u + v > .6 ? Gold.Dark : Gold.Mid);
            t.C.Ellipse(new Pt(x, y), rx - 1.6, ry - 1.6, (u, v) => { double d = u * .7 + v; return d > .75 ? L.LensLowest : d > .3 ? L.LensLow : L.Lens; });
        });
        b.Line(White, x - rx * .5, y + ry * .1, x - rx * .05, y - ry * .5).Line(White, x - rx * .5 + 1, y + ry * .1, x - rx * .05 + 1, y - ry * .5).Line(L.LensEdge, x - rx * .1, y + ry * .2, x + rx * .25, y - ry * .35);
    }

    /// <summary>One wraparound pane: dark glass, a horizon line, light along the lower edge.</summary>
    static void Visor(Bust b, FunkyLook L)
    {
        b.Line(L.AccentDark, 32, 48, 42, 47).Line(L.Glow, 32, 47, 42, 46);
        b.F.Add(Mat.Metal, Ink, t => { Pt[] v = { new(40, 42), new(52, 40), new(68, 39), new(79, 41), new(78, 49), new(71, 54), new(65, 51), new(60, 52), new(54, 57), new(44, 55), new(40, 49) }; t.C.Poly(v, (_, y) => y < 47 ? L.Lens : y < 50 ? L.LensLow : y % 2 == 0 ? L.LensLowest : L.LensLow); });
        b.Line(L.Glow, 41, 50, 45, 55, 54, 56, 60, 51, 65, 50, 71, 53, 77, 49).Line(L.LensEdge, 42, 42, 52, 40, 68, 39).Line(White, 47, 51, 53, 43).Line(White, 48, 51, 54, 43).Line(L.Glow, 51, 51, 57, 43).Line(White, 69, 48, 73, 42);
    }

    /// <summary>Hat, shades and smirk only, simplified by hand for icon sizes.</summary>
    static PixelCanvas HeadStudy(FunkyLook L, bool small)
    {
        int n = small ? 32 : 48; var g = new Fig(n, n);
        if (small)
        {
            var c = new[] { ".FffDDkkDDDkkDS.", "Ffggggggggggggg.", ".fkkLwwLLgLwwLL.", "FffDLwLLlSLwLLl.", ".ffDLLLllSLLlls.", "FfffDLllSSSLllS.", ".FffDsSSSSSzSzSk", "FffffDsSSSSSSSkS", ".FfffDzskkkkkkS.", "F.FffDDzzSSSs...", "..F.fDfDzzz.....", "...F..D........." };
            if (L.Neon) { c[2] = ".fkkvvvvvvvvvvv."; c[3] = "FffDLwLLLLLwLLl."; c[4] = ".ffDLLLLLLLLLls."; c[5] = "FfffDvvvvvvvvvS."; }
            var k = Key(L); var s = new Stamp(new Pt(0, 0), k, c); g.Stamp(s, new(8, 15), 0, Mat.Fur, Ink); L.Hat(g, new(16.5, 12), 5, .8);
        }
        else
        {

            var c = new[]
            {
                "..FfffffffDDDDDDDDDDDDDDD...", ".FfffffffDDDDDDDDDDDDDkkk...", "FffffffDDkkkkkkkkSSSkkkkzz..", ".SSffgggggggggggggggggggggg.", "SsssfkkLLLLwwwLLgggLLwwLLLL.", "SzzsffkLLLwwwLLLSSSLwwLLLLl.", "SzzsffDLLwwwLLLlSSSwwLLLLll.",
                ".szsffDLLwwLLLllSSSwLLLLll..", ".gffffDLLLLLLlllSSSLLLLlll..", ".gfffDDzLLLLlllzSSSzLLlllz..", "FffffDDzzLllllzSSSSSzlllzS..", ".FffffDzsSSSSSSSSSSSSSSSSS..", "FfffffDzsSSSSSSSSSSSSSSSSSS.", ".FffffDDsSSSSSSSSkkSSSkkSSk.", "FffffffDzsSSSSSSSSSSSSSSSkWS", ".FfffffDDzsSSSSSSSSSSSSkkSS.",
                "FfFffffffDzzkkkkkkkkkkkSSS..", ".F.FffffffDDzzsSSSSSSSSss...", "..F.FfDffDfDDDzzzsssszz.....", ".....Ff.DfDDfDDDzzzz........", "......F..fD.DD..D..........." };
            if (L.Neon)
            {
                c[3] = ".SSffvvvvvvvvvvvvvvvvvvvvvv."; c[4] = "SsssfkkLLLLwwwLLLLLLwwLLLLL."; c[5] = "SzzsffkLLLwwwLLLLLLwwLLLLLl."; c[6] = "SzzsffDLLwwwLLLLLLwwLLLLLll."; c[7] = ".szsffDLLwwLLLLLLLwLLLLLll.."; c[8] = ".gffffDllllllllllllllllllv.."; c[9] = ".gfffDDvvvvvvvvvvvvvvvvvv..."; c[10] = "FffffDDzzssssSSSSSSsssssS..";
            }
            g.Stamp(new Stamp(new Pt(0, 0), Key(L), c), new(10, 23), 0, Mat.Fur, Ink); L.Hat(g, new(24.5, 17), 6, 1.2);
        }
        g.Rim(m => m == Mat.Fur ? L.Rim : None, -1, 0); g.Finish(Ink); return g.C;
    }
    static Dictionary<char, Rgba> Key(FunkyLook L) => new()
    {
        ['k'] = Ink, ['D'] = FunkyLook.Fur.Dark, ['f'] = FunkyLook.Fur.Mid, ['F'] = FunkyLook.Fur.Light, ['z'] = FunkyLook.Skin.Dark, ['s'] = FunkyLook.Skin.Mid, ['S'] = FunkyLook.Skin.Light, ['W'] = FunkyLook.Skin.Hi,
        ['g'] = Gold.Mid, ['L'] = L.Lens, ['l'] = L.LensLow, ['w'] = White, ['v'] = L.Glow,
    };

    static PixelCanvas Goat()
    {
        var b = new Bust(); Ramp fur = GoatLook.Fur, steel = GoatLook.Steel, horn = GoatLook.Horn;
        b.Hard(GoatLook.Leather, 2, 3, 0, 14, 97, 24, 74, 70, 74, 84, 97);
        // spiked pauldrons
        foreach (var s in new[] { new[] { 12.0, 82, 1, 68, 18, 76 }, new[] { 6.0, 92, -2, 84, 10, 84 }, new[] { 84.0, 80, 95, 69, 88, 88 } }) b.Hard(Ramp.Of("14161E", "565A6C", "8389A0", "C9D0DC", "FFF3E2"), 1, 1, 0, s);
        b.Soft(steel, 3, 4, 1, 2, 98, 6, 82, 18, 74, 30, 78, 36, 92, 34, 104, 10, 106).Bend(CorePalette.Ember, 5, 93, 18, 87, 34, 93).Bend(steel.Line, 4, 90, 18, 84, 33, 90).Dots(steel.Hi, 12, 82, 20, 80, 27, 83);
        b.Soft(GoatLook.SteelFar, 1, 4, 0, 72, 92, 76, 80, 86, 78, 94, 88, 96, 104, 74, 104).Bend(CorePalette.Blood, 74, 92, 84, 87, 95, 93);
        b.Hard(fur, 2, 3, 0, 26, 60, 38, 50, 66, 52, 76, 66, 80, 82, 72, 78, 68, 92, 60, 82, 52, 97, 45, 82, 36, 94, 34, 80, 24, 86);
        // horns, the widest thing in frame
        HornBig(b, new[] { new Pt(62, 27), new Pt(76, 21), new Pt(87, 24), new Pt(92, 14), new Pt(90, 3) }, Ramp.Of("1C131A", "3A282E", "5E4644", "7E5F55", "B08F74"), 7.5); HornBig(b, new[] { new Pt(42, 27), new Pt(27, 17), new Pt(13, 21), new Pt(5, 12), new Pt(6, 2) }, horn, 9);
        // ear
        b.Hard(fur, 1, 2, 0, 36, 42, 18, 46, 12, 54, 24, 55, 37, 50).Line(fur.Dark, 18, 51, 34, 47);
        // long skull
        b.Soft(fur, 3, 4, 2, 34, 38, 38, 27, 50, 22, 63, 24, 71, 33, 74, 46, 81, 55, 84, 65, 78, 73, 63, 75, 52, 70, 45, 58, 37, 50);
        // painted eyes: black mask with a run under each
        var k = Rgba.Hex("14121A"); b.Flat(k, 36, 33, 48, 37, 60, 42, 59, 48, 53, 52, 52, 64, 49, 53, 42, 47, 37, 40).Flat(k, 65, 42, 76, 33, 75, 43, 73, 48, 72, 60, 69, 49, 65, 47);
        b.Flat(CorePalette.Ember, 45, 41, 57, 44, 55, 47, 48, 46).Flat(CorePalette.Lava, 48, 42, 55, 44, 53, 46, 49, 45).Line(k, 50, 44, 53, 44).Flat(CorePalette.Ember, 67, 44, 74, 40, 73, 45, 69, 47).Flat(CorePalette.Lava, 69, 44, 73, 42, 72, 45).Dots(k, 70, 44, 71, 44);
        b.Line(fur.Hi, 60, 28, 64, 40).Line(fur.Hi, 61, 28, 65, 40).Line(fur.Dark, 56, 25, 58, 34);
        // nose, mouth, ring
        b.Flat(k, 66, 57, 72, 58, 71, 62, 67, 61).Flat(k, 77, 58, 82, 57, 81, 61, 77, 61).Bend(k, 53, 66, 61, 70, 72, 70, 83, 66); b.Bend(Gold.Dark, 72, 61, 71, 66, 75, 68, 79, 66, 78, 61).Bend(Gold.Mid, 71, 61, 70, 66, 74, 69, 79, 67, 79, 61).Dots(Gold.Hi, 71, 64, 72, 67);
        b.Hard(fur, 1, 3, 1, 55, 72, 76, 72, 74, 82, 71, 80, 69, 95, 65, 84, 60, 92, 59, 80).Line(fur.Dark, 63, 75, 65, 84).Line(fur.Dark, 70, 75, 69, 86); b.F.Add(Mat.Gold, Ink, t => { t.Shape(new Pt[] { new(62, 82), new(74, 82), new(73, 87), new(63, 87) }).Form(Gold, 1, 1); });
        return b.Done(CorePalette.Ember);
    }
    static void HornBig(Bust b, Pt[] path, Ramp r, double w)
    {
        b.F.Add(Mat.Hair, r.Line, t =>
        {
            t.Ribbon(path, w, w * .95, w * .8, w * .5, 1).Form(r, 2, 3, 1); var c = Curve(path, 7);
            for (int i = 3; i < c.Count - 5; i += 3) { Pt d = c[i + 1] - c[i - 1]; Pt n = new Pt(-d.Y, d.X) * (w * 1.3 / Math.Max(.1, d.Length)); t.Stroke(r.Line, c[i] - n, c[i] + n); Pt u = d * (1 / Math.Max(.1, d.Length)); t.Stroke(r.Light, c[i] + u * 1.4 - n * .6, c[i] + u * 1.4 + n * .2); }
        });
    }

    static PixelCanvas Hawk()
    {
        var b = new Bust(); Ramp blue = Ramp.Of("0C1030", "1C2260", "2E3C96", "4C6AD0", "8FD8FF"), dark = Ramp.Of("0B0E22", "14183C", "1E2456", "2E3C96", "4C6AD0"), pink = Ramp.Of("3A0A3C", "8A1A78", "E0369C", "FF7AC8", "FFD0EC"), beak = Ramp.Of("4A2410", "B0621F", "F2B134", "FFD873", "FFF3C0"), pale = Ramp.Of("2A2A5A", "8A98CC", "C4D4F0", "EAF4FF", "FFFFFF"); Rgba cy = Rgba.Hex("3FF0F0");
        // sharp shoulder wedges and a high collar
        b.Hard(dark, 2, 3, 0, 2, 97, 0, 80, 26, 70, 60, 70, 95, 78, 92, 97).Line(cy, 2, 82, 26, 73).Line(Rgba.Hex("E0369C"), 2, 85, 26, 76).Line(cy, 72, 75, 94, 80);
        b.Hard(blue, 2, 3, 1, 14, 97, 10, 58, 34, 72, 46, 97).Line(cy, 13, 62, 33, 75).Hard(blue, 0, 3, 0, 58, 97, 66, 74, 84, 62, 82, 97).Line(cy, 67, 76, 83, 65);
        b.Hard(pale, 1, 3, 0, 32, 66, 62, 66, 66, 78, 56, 97, 42, 97, 34, 80).Line(pale.Dark, 40, 76, 48, 84).Line(pale.Dark, 58, 76, 50, 84);
        // crest: straight feather blades swept back
        b.Hard(blue, 2, 2, 1, 40, 24, 4, 4, 22, 24).Hard(pink, 1, 2, 1, 36, 27, 0, 18, 22, 33).Hard(blue, 2, 2, 1, 34, 34, 0, 33, 24, 44).Hard(pink, 1, 2, 0, 34, 44, 4, 48, 28, 53).Hard(blue, 2, 2, 1, 50, 22, 24, 0, 60, 16);
        b.Hard(blue, 3, 4, 2, 28, 42, 33, 26, 46, 15, 62, 15, 74, 24, 77, 36, 72, 50, 62, 62, 46, 70, 33, 62);
        b.Hard(pale, 2, 3, 1, 42, 48, 60, 46, 73, 46, 66, 60, 54, 69, 42, 67, 38, 57);
        // hooked beak
        b.Hard(beak, 2, 3, 2, 64, 36, 76, 34, 87, 41, 92, 52, 89, 63, 84, 54, 74, 53, 65, 52).Line(beak.Line, 66, 52, 76, 51, 85, 53).Hard(beak, 0, 1, 0, 66, 54, 76, 54, 83, 57, 76, 60, 67, 59).Dots(Ink, 77, 42, 78, 42);
        // one-piece visor with a scanline sunset
        b.F.Add(Mat.Metal, Ink, t => { Pt[] v = { new(30, 32), new(46, 29), new(80, 27), new(78, 38), new(68, 43), new(46, 44), new(32, 40) }; t.C.Poly(v, (x, y) => y < 32 ? cy : y < 35 ? Rgba.Hex("8A6CF0") : y % 3 == 0 ? Rgba.Hex("7A1553") : y < 39 ? Rgba.Hex("E0369C") : Rgba.Hex("FF9A4A")); });
        b.Line(White, 34, 33, 45, 31, 78, 28).Line(White, 52, 40, 58, 31).Line(White, 53, 40, 59, 31).Line(White, 62, 39, 66, 31);
        return b.Done(cy);
    }

    static PixelCanvas Peacock()
    {
        var b = new Bust(); Ramp body = Ramp.Of("08182E", "0F3A6A", "1766A8", "2FA0D8", "8FE8F0"), feather = Ramp.Of("0A2420", "0F4A40", "1A7A5A", "3FB46A", "B8F06A"), vio = Ramp.Of("1E0C3A", "3E1C74", "6A34B8", "9C64E8", "D8B0FF"), pale = Ramp.Of("2A2A4A", "9AA0C0", "D0D8E8", "F4F8FF", "FFFFFF"); Rgba lime = Rgba.Hex("C8FF3E");
        // tail fan of mirrored blades
        for (int i = 0; i < 9; i++)
        {
            double a = -178 + i * 22; Pt c = new(47, 62), u = Dir(a), n = Dir(a + 90), tip = c + u * (i % 2 == 0 ? 55 : 49), m = c + u * 38; if (tip.Y < 2) tip = tip with { Y = 2 };
            b.F.Add(Mat.Cloth, feather.Line, t => t.Shape(new[] { c, m + n * 9, tip + n * 4, tip + u * 2, tip - n * 4, m - n * 9 }).Form(i % 2 == 0 ? feather : vio, 2, 2, 1)); Pt e = c + u * (i % 2 == 0 ? 45 : 40);
            b.Spot(Gold.Mid, e.X, e.Y, 5, 5).Spot(Rgba.Hex("0F3A6A"), e.X, e.Y, 3.6, 3.6).Spot(Rgba.Hex("2FE0E8"), e.X, e.Y, 2.2, 2.2).Dots(White, (int)e.X - 1, (int)e.Y - 1);
        }
        // coat with speaker-cone shoulders
        b.Hard(vio, 2, 3, 1, 8, 97, 14, 80, 32, 73, 62, 73, 80, 80, 86, 97).Line(lime, 14, 82, 32, 75).Disc(Ramp.Of("0B1418", "14121A", "2B2A33", "4A4755", "6D7285"), 1, 2, 0, 20, 90, 9, 9).Spot(lime, 20, 90, 5, 5).Spot(Ink, 20, 90, 4, 4).Spot(Rgba.Hex("6D7285"), 20, 90, 1.8, 1.8);
        b.Hard(body, 2, 3, 1, 36, 97, 34, 76, 38, 56, 60, 54, 62, 74, 64, 97); for (int i = 0; i < 4; i++) b.Bend(body.Light, 37, 68 + i * 7, 46, 72 + i * 7, 58, 68 + i * 7);
        // crest pins
        foreach (var (x, y) in new[] { (32, 12), (41, 6), (51, 5), (61, 9) }) { b.Line(Gold.Mid, 48, 26, x, y); b.Disc(body, 1, 1, 0, x, y, 3, 3).Dots(lime, x, y); }
        b.Soft(body, 3, 4, 2, 30, 44, 34, 30, 46, 23, 60, 25, 68, 34, 68, 47, 60, 58, 44, 61, 33, 55);
        b.Soft(pale, 1, 2, 0, 42, 40, 52, 36, 66, 36, 69, 43, 60, 51, 48, 51).Flat(Ink, 44, 41, 56, 38, 68, 39, 66, 43, 58, 46, 48, 45).Flat(lime, 53, 40, 62, 39, 60, 44, 55, 44).Line(Ink, 58, 40, 58, 43).Line(White, 55, 40, 56, 40).Line(vio.Mid, 40, 37, 52, 33, 66, 34);
        b.Hard(Ramp.Of("2A2A33", "5A6074", "8C94AA", "C0C8D8", "FFFFFF"), 1, 2, 1, 65, 42, 76, 45, 86, 52, 76, 54, 64, 52).Line(Ink, 66, 49, 78, 50, 85, 52);
        // headphones
        b.F.Add(Mat.Metal, Ink, t => t.Ribbon(new Pt[] { new(35, 42), new(36, 26), new(48, 18), new(60, 22) }, 2.2, 2.2, 2).Form(Gold, 1, 1)); b.Disc(Gold, 2, 2, 1, 35, 45, 7, 9).Spot(Ink, 35, 45, 4.5, 6.5).Spot(lime, 35, 45, 3, 5).Spot(Ink, 35, 45, 1.6, 3.4);
        return b.Done(lime);
    }

    static PixelCanvas Bamboo()
    {
        var b = new Bust(); Ramp white = Ramp.Of("2A2E33", "9A9C9E", "D8D2C4", "F6EEDC", "FFFFFF"), black = Ramp.Of("07090D", "15161C", "24252E", "3C3E4C", "5E6276"), green = Ramp.Of("0C2414", "1C4A28", "2F7A3C", "56AA4C", "A6DC6A"), red = Ramp.Of("3A0C12", "7A1A1E", "B8302A", "E05A3A", "FF9A6A");
        // track jacket
        b.Hard(green, 3, 4, 1, 1, 97, 4, 80, 18, 70, 40, 67, 66, 67, 84, 72, 94, 82, 95, 97).Line(Gold.Mid, 8, 79, 14, 97).Line(Gold.Mid, 11, 77, 17, 97).Hard(white, 1, 3, 0, 36, 68, 68, 68, 62, 97, 44, 97);
        b.Hard(green, 2, 1, 0, 22, 70, 34, 63, 46, 97, 36, 97).Hard(green, 1, 2, 0, 74, 66, 82, 72, 72, 97, 62, 97);
        // ears
        b.Disc(black, 2, 3, 1, 22, 27, 10, 10).Disc(black, 1, 3, 0, 74, 24, 8, 9);
        b.Soft(white, 4, 5, 2, 14, 48, 18, 32, 32, 21, 54, 18, 72, 23, 82, 37, 84, 52, 76, 66, 58, 74, 36, 73, 20, 64);
        // eye patches, half-lidded and unbothered
        b.Flat(black.Dark, 34, 40, 46, 38, 52, 46, 48, 57, 37, 60, 30, 52).Flat(black.Dark, 66, 38, 76, 37, 80, 45, 77, 54, 70, 55, 64, 46).Flat(black.Mid, 35, 41, 45, 39, 48, 43, 34, 46);
        b.Flat(White, 38, 49, 49, 47, 47, 53, 40, 54).Spot(Rgba.Hex("6A3A14"), 45, 50, 2.6, 2.8).Dots(White, 44, 49).Line(Ink, 36, 49, 50, 46).Line(Ink, 36, 48, 50, 45).Flat(White, 67, 47, 77, 46, 75, 51, 69, 52).Spot(Rgba.Hex("6A3A14"), 73, 48.5, 2.2, 2.6).Dots(White, 72, 47).Line(Ink, 66, 46, 78, 45).Line(Ink, 66, 45, 78, 44);
        // muzzle, nose, bamboo sprig
        b.Soft(white, 2, 2, 1, 50, 60, 57, 53, 70, 52, 80, 57, 80, 66, 68, 71, 55, 69).Flat(Ink, 62, 53, 74, 53, 72, 58, 68, 60, 64, 58).Line(black.Hi, 65, 54, 69, 54).Line(Ink, 68, 60, 68, 63).Bend(Ink, 57, 63, 62, 66, 68, 64, 76, 65, 79, 62);
        b.F.Add(Mat.Cloth, Ink, t => { t.Ribbon(new Pt[] { new(73, 65), new(84, 61), new(93, 57) }, 1.2, 1.2).Form(green, 1, 0); t.Shape(new Pt[] { new(86, 60), new(88, 51), new(93, 47), new(91, 57) }); });
        b.Flat(green.Light, 86, 60, 88, 51, 93, 48, 91, 57);
        // flat cap pulled low
        b.Hard(red, 3, 4, 1, 16, 36, 19, 20, 32, 9, 54, 6, 72, 12, 80, 26, 80, 34, 60, 31, 36, 32).Bend(red.Dark, 46, 7, 44, 18, 46, 31).Bend(red.Dark, 62, 8, 65, 19, 64, 31).Hard(red, 1, 2, 1, 44, 31, 62, 28, 80, 29, 93, 35, 90, 39, 72, 36, 50, 37).Line(Gold.Mid, 17, 35, 36, 32, 50, 32).Spot(Gold.Mid, 55, 20, 5, 5).Spot(red.Dark, 55, 20, 3, 3).Line(Gold.Hi, 55, 17, 55, 23);
        b.Chain(3, 30, 74, 38, 86, 53, 92, 66, 86, 74, 73); b.F.Add(Mat.Gold, Ink, t => { t.Shape(new Pt[] { new(48, 88), new(58, 88), new(60, 96), new(46, 96) }).Form(Gold, 1, 1); }); b.Line(Gold.Dark, 50, 92, 56, 92);
        return b.Done(Gold.Mid);
    }

    internal static PixelCanvas Crowbain()
    {
        var b = new Bust(); Ramp skin = Ramp.Of("2E1A22", "7A4A4E", "A9756C", "CDA08C", "E8C8B0"), red = Ramp.Of("240C10", "4E1A1C", "7E2C2A", "A4483A", "C87458"), hair = CrowLook.Hair, wool = CrowLook.Wool, beak = Ramp.Of("1E1A18", "4A4238", "7E725C", "B0A284", "D8CCA8"), ruff = Ramp.Of("2E2C2E", "7C7870", "ACA694", "D4CDB6", "F0EAD4");
        // hunched shoulders in a worn moss cardigan, ribbed knit, torn shirt under it
        b.Soft(wool, 3, 4, 0, -4, 100, 0, 62, 14, 46, 34, 48, 60, 64, 84, 74, 97, 90, 97, 104);
        foreach (int x in new[] { 34, 41, 78, 85, 92 }) for (int y = 50; y < 97; y++) Paint(b, x + (y - 50) / 9, y, wool, wool.Dark);
        b.Hard(CrowLook.Shirt, 1, 3, 0, 46, 74, 72, 76, 75, 97, 48, 97).Line(red.Light, 48, 90, 75, 91).Line(red.Light, 48, 91, 75, 92).Line(wool.Light, 46, 80, 48, 96);
        // strap of torn flannel and the one rusted shoulder plate
        b.Hard(red, 1, 2, 0, 30, 66, 38, 64, 62, 97, 50, 97); for (int y = 64; y < 97; y++) for (int x = 28; x < 64; x++) if ((x + y) % 9 < 2 || ((x - y) % 9 + 9) % 9 < 2) Paint(b, x, y, red, red.Dark);
        foreach (int i in new[] { 2, 1, 0 }) { double y = 52 + i * 11, w = i * 2; b.Hard(CrowLook.Plate, 2, 3, i == 0 ? 1 : 0, -2, y + 2, 6 - w, y - 5, 22, y - 6, 32 + w, y + 3, 35 + w, y + 11, 20, y + 9, 16, y + 12, -2, y + 9).Line(CrowLook.Steel.Mid, 9 + i * 5, y, 15 + i * 5, y + 1).Line(hair.Mid, 27, y + 3, 28, y + 8).Line(hair.Mid, 6, y + 3, 6, y + 8); }
        // bare looping neck and pale ruff
        b.Tube(skin, new double[] { 9, 8, 8 }, 2, 3, 36, 66, 48, 66, 52, 50).Line(skin.Dark, 40, 60, 46, 73).Line(skin.Dark, 47, 58, 54, 67);
        b.Hard(ruff, 2, 3, 1, 20, 62, 14, 74, 24, 73, 24, 84, 34, 78, 38, 90, 46, 80, 53, 92, 58, 80, 68, 86, 66, 74, 74, 72, 62, 66, 52, 71, 42, 70, 32, 64);
        // lank hair behind, skull, hair in front
        b.Hard(hair, 2, 3, 0, 36, 22, 28, 34, 25, 58, 32, 52, 33, 66, 42, 56, 46, 40);
        b.Soft(skin, 3, 4, 1, 36, 40, 39, 26, 50, 18, 63, 19, 72, 28, 73, 40, 66, 52, 52, 56, 40, 51).Bend(skin.Dark, 46, 48, 52, 51, 60, 50).Line(skin.Dark, 44, 44, 48, 47);
        // heavy hooked beak
        b.Soft(beak, 2, 3, 1, 62, 36, 74, 32, 87, 38, 92, 50, 89, 64, 84, 55, 74, 50, 64, 50).Bend(beak.Line, 64, 49, 74, 48, 84, 53).Flat(Ink, 76, 40, 80, 41, 79, 43, 76, 42);
        // tired eyes
        b.Spot(skin.Dark, 57, 37, 6.5, 6).Flat(White, 52, 37, 62, 36, 60, 41, 54, 41).Spot(Rgba.Hex("5C8A7A"), 58, 38.5, 2.2, 2.4).Dots(Ink, 58, 38, 58, 39).Flat(skin.Mid, 50, 33, 63, 33, 63, 37, 50, 38).Line(Ink, 51, 38, 63, 36).Bend(skin.Line, 53, 44, 57, 45, 62, 43).Flat(White, 69, 33, 73, 33, 72, 36, 69, 36).Line(Ink, 68, 33, 74, 32);
        b.Hard(hair, 2, 2, 1, 38, 24, 46, 12, 60, 10, 72, 18, 74, 30, 68, 24, 66, 36, 61, 24, 54, 42, 50, 26, 44, 50, 42, 34, 36, 44).Line(hair.Dark, 54, 14, 51, 27).Line(hair.Dark, 62, 14, 64, 27).Line(hair.Dark, 47, 16, 41, 32);
        return b.Done(Rgba.Hex("B89654"));
    }
    static void Paint(Bust b, int x, int y, Ramp only, Rgba c) { Rgba p = b.F.C.Get(x, y); if (p == only.Mid || p == only.Light || p == only.Dark) b.F.C.Set(x, y, p == only.Dark ? Rgba.Lerp(c, only.Line, .4) : c); }

    static PixelCanvas Owl()
    {
        var b = new Bust(); Ramp night = Ramp.Of("0A0812", "1A1428", "2E2444", "4A3C68", "7A68A0"), pale = Ramp.Of("2E2438", "8E7E9C", "C4B6CC", "EADFEA", "FFFFFF"), crim = Ramp.Of("2A0612", "5E0E22", "9E1A34", "D83A50", "FF8090"), hair = Ramp.Of("060509", "0E0C14", "1A1722", "3A3450", "6A5C90"), gold = Ramp.Of("3A2A1A", "8C6E3C", "C8A860", "ECD494", "FFF4D0");
        // cloak with a high crimson-lined collar
        b.Hard(night, 3, 4, 0, 2, 97, 8, 78, 26, 70, 70, 70, 88, 78, 95, 97).Hard(crim, 1, 3, 0, 14, 80, 10, 52, 34, 70, 46, 97, 30, 97).Hard(crim, 0, 3, 0, 60, 97, 68, 70, 88, 54, 84, 82, 74, 97).Line(night.Hi, 11, 54, 33, 72, 45, 96).Line(night.Hi, 69, 72, 87, 56);
        b.Hard(pale, 1, 3, 0, 36, 68, 66, 68, 62, 82, 52, 97, 42, 82).Line(pale.Dark, 44, 78, 48, 82, 52, 78, 56, 82, 60, 78).Line(pale.Dark, 48, 86, 52, 90, 56, 86);
        // ear tufts
        b.Hard(night, 2, 2, 1, 22, 38, 12, 6, 38, 20).Hard(night, 1, 3, 0, 66, 19, 90, 8, 79, 36);
        b.Soft(night, 3, 4, 1, 17, 46, 22, 27, 38, 16, 58, 15, 76, 25, 83, 43, 77, 62, 60, 73, 38, 73, 23, 63);
        // heart-shaped face
        b.Soft(pale, 2, 3, 1, 26, 44, 34, 32, 46, 33, 53, 41, 62, 32, 75, 33, 79, 45, 74, 58, 56, 71, 36, 61);
        foreach (var (x, rx) in new[] { (42.0, 9.5), (68.0, 7.5) }) { b.Spot(night.Dark, x, 47, rx, 10).Spot(crim.Mid, x, 47.5, rx - 2, 7.6).Spot(crim.Light, x, 49.5, rx - 3.6, 5).Spot(Ink, x + .5, 47, rx - 5, 5).Spot(White, x - 2.4, 43.5, 1.6, 1.8); }
        b.Line(Ink, 32, 40, 42, 36, 51, 41).Line(Ink, 32, 39, 42, 35, 51, 40).Line(Ink, 61, 40, 68, 37, 75, 40); b.Bend(night.Dark, 72, 56, 73, 61, 71, 66).Spot(Rgba.Hex("8FC8E8"), 73, 60, 1.4, 2.2).Dots(White, 73, 59);
        b.Hard(gold, 1, 2, 1, 53, 50, 60, 50, 62, 56, 57, 65, 53, 57).Bend(pale.Dark, 49, 66, 55, 68, 62, 65);
        // side-swept fringe over the near eye
        b.Hard(hair, 3, 2, 1, 72, 20, 60, 10, 42, 10, 26, 18, 16, 34, 14, 58, 22, 50, 24, 66, 31, 52, 35, 63, 41, 46, 50, 48, 58, 34, 72, 28).Line(hair.Light, 60, 16, 42, 28, 32, 48).Line(hair.Hi, 52, 14, 36, 24, 26, 42).Line(crim.Mid, 66, 20, 50, 32, 41, 44).Line(crim.Light, 65, 20, 49, 32, 40, 44);
        b.F.Add(Mat.Metal, Ink, t => t.Shape(new Pt[] { new(52, 80), new(55, 85), new(52, 92), new(49, 85) }).Form(crim, 1, 1, 1));
        return b.Done(Rgba.Hex("D83A50"));
    }

    static PixelCanvas Rat()
    {
        var b = new Bust(); Ramp fur = Ramp.Of("1E1820", "4E4248", "7C6C6C", "A89688", "D0C0A8"), skin = Ramp.Of("3A1826", "8E4A5A", "C87C82", "ECAAA0", "FFD8C8"), hair = Ramp.Of("0E2A10", "2A6A1E", "5CB82A", "9CE83A", "E4FF8A"), jac = Ramp.Of("0B0C10", "17181F", "282A34", "444858", "6D7285"), red = Ramp.Of("360A10", "7E1620", "C82A2A", "F0563A", "FF9A6A"); Rgba st = Rgba.Hex("C9D0DC");
        b.Hard(jac, 3, 4, 1, 2, 97, 6, 80, 22, 70, 44, 66, 66, 68, 84, 78, 92, 97); foreach (var (x, y) in new[] { (8, 80), (15, 75), (22, 71), (81, 77), (87, 84) }) b.Hard(Ramp.Of("14161E", "565A6C", "8389A0", "C9D0DC", "FFFFFF"), 1, 1, 0, x - 3, y + 2, x - 2, y - 8, x + 4, y - 1);
        b.Hard(jac, 2, 2, 0, 24, 70, 36, 64, 50, 97, 34, 97).Line(st, 27, 73, 40, 96).Hard(red, 2, 2, 0, 34, 66, 66, 66, 72, 74, 58, 80, 54, 92, 48, 80, 34, 76).Dots(White, 42, 72, 49, 74, 56, 72, 62, 71, 53, 80, 46, 70);
        // liberty spikes
        foreach (var s in new[] { new[] { 30.0, 34, 5, 24, 26, 44 }, new[] { 34.0, 26, 11, 6, 27, 36 }, new[] { 42.0, 20, 30, 0, 32, 28 }, new[] { 53.0, 19, 52, 1, 40, 22 }, new[] { 62.0, 23, 74, 5, 50, 20 } }) { b.Hard(hair, 2, 2, 1, s); b.Line(hair.Dark, (s[0] + s[4]) / 2, (s[1] + s[5]) / 2, (s[0] + s[4]) / 4 + s[2] / 2, (s[1] + s[5]) / 4 + s[3] / 2); }
        // far ear, then head with a long pointed snout
        b.Disc(skin, 1, 3, 0, 72, 26, 7, 9, 20);
        b.Soft(fur, 3, 4, 2, 26, 46, 30, 30, 44, 21, 60, 23, 70, 32, 82, 43, 92, 52, 90, 59, 78, 62, 62, 68, 42, 70, 30, 60);
        // big torn near ear with a safety pin
        b.F.Add(Mat.Skin, fur.Line, t => t.Disc(new(27, 42), 12, 14, -15).Cut(new Pt[] { new(12, 36), new(22, 41), new(11, 43) }).Form(fur, 2, 2)); b.F.Add(Mat.Skin, None, t => t.Disc(new(28, 43), 7.5, 9.5, -15).Cut(new Pt[] { new(12, 36), new(22, 41), new(11, 43) }).Form(skin, 0, 3)); b.Line(st, 21, 51, 30, 54).Line(st, 21, 53, 30, 56).Line(st, 30, 54, 31, 55).Spot(st, 21, 52, 1.6, 1.8).Dots(Ink, 21, 52);
        // eyes: one wild, one squinting
        b.Spot(fur.Dark, 53, 41, 8, 7.5).Spot(White, 54, 41, 6, 6).Spot(red.Mid, 56, 41.5, 2.8, 3).Dots(Ink, 56, 41, 57, 41, 56, 42, 57, 42).Line(Ink, 45, 34, 54, 35, 61, 39).Line(Ink, 45, 33, 54, 34, 61, 38).Flat(White, 67, 41, 74, 39, 73, 43, 69, 44).Dots(Ink, 71, 41, 72, 41).Line(Ink, 66, 41, 75, 38);
        b.Disc(skin, 1, 1, 1, 90, 53, 4, 3.6).Dots(Ink, 91, 54); b.Line(fur.Light, 72, 46, 82, 49);
        // jagged grin
        b.Flat(Ink, 52, 58, 66, 60, 78, 58, 88, 56, 82, 63, 70, 67, 58, 66); for (int i = 0; i < 6; i++) b.Flat(i == 3 ? Gold.Mid : White, 55 + i * 5, 59 + (i > 3 ? -1 : 0), 59 + i * 5, 59 + (i > 3 ? -1 : 0), 57 + i * 5, 63); b.Flat(White, 79, 57, 84, 57, 83, 67, 80, 66).Line(fur.Mid, 81, 58, 81, 66);
        b.Line(fur.Hi, 78, 55, 94, 62).Line(fur.Hi, 76, 56, 90, 69).Flat(st, 38, 55, 46, 52, 47, 55, 39, 58).Line(Ink, 41, 55, 42, 56).Line(Ink, 44, 54, 45, 55);
        return b.Done(Rgba.Hex("9CE83A"));
    }

    static PixelCanvas Flamingo()
    {
        var b = new Bust(); Ramp pink = Ramp.Of("4A0E3A", "B02A72", "F0569A", "FF92BE", "FFD6E8"), boa = Ramp.Of("2A1450", "6A3AB0", "A878F0", "D4B4FF", "FFF0FF"), cyan = Ramp.Of("0C2A4A", "1C7AA8", "3CD0E8", "A0F4FF", "FFFFFF"), beakB = Ramp.Of("0B0A14", "1A1626", "2E2840", "4A4260", "8A80A8"), beakP = Ramp.Of("4A2A3A", "C89AA0", "F4DCCC", "FFF4E8", "FFFFFF");
        b.Hard(cyan, 2, 3, 1, 10, 97, 18, 82, 40, 76, 64, 78, 84, 86, 90, 97).Line(White, 20, 84, 30, 97).Line(Rgba.Hex("FF92BE"), 24, 82, 36, 97);
        // S-curved neck
        b.Tube(pink, new double[] { 10, 8.5, 7, 7, 8 }, 3, 3, 44, 98, 36, 82, 30, 64, 32, 46, 46, 34); for (int i = 0; i < 4; i++) b.Bend(pink.Dark, 26 + i, 56 + i * 8, 32 + i, 59 + i * 8, 36 + i * 1.5, 56 + i * 8);
        // feather boa
        foreach (var (x, y, r) in new[] { (12, 88, 10), (25, 82, 9), (62, 88, 9), (76, 86, 10), (50, 92, 9), (38, 90, 9), (88, 92, 8) }) { b.F.Add(Mat.Fur, boa.Line, t => { var p = new List<Pt>(); for (int i = 0; i < 18; i++) p.Add(new Pt(x, y) + Dir(i * 20 + x, i % 2 == 0 ? r + 2 : r - 2)); t.Shape(p).Form(boa, 2, 3, 1); }); }
        // plume crest
        b.Hard(pink, 2, 2, 1, 42, 26, 20, 20, 10, 6, 30, 12, 26, 0, 44, 12, 48, 1, 58, 20).Line(pink.Dark, 40, 22, 20, 12).Line(pink.Dark, 46, 20, 33, 6);
        b.Soft(pink, 3, 4, 2, 32, 36, 36, 24, 48, 17, 62, 19, 70, 28, 70, 40, 60, 48, 44, 49, 35, 45);
        // drooping two-tone beak
        b.Soft(beakP, 2, 2, 1, 62, 28, 74, 28, 84, 34, 86, 44, 78, 46, 72, 42, 62, 43).Soft(beakB, 2, 2, 1, 80, 36, 88, 42, 90, 54, 84, 64, 78, 60, 78, 48).Bend(Ink, 64, 40, 74, 39, 80, 46, 81, 58);
        // star shades
        foreach (var (x, y, r) in new[] { (52.0, 32.0, 12.5), (71.0, 30.0, 9.0) })
        {
            List<Pt> Star(double q) { var p = new List<Pt>(); for (int i = 0; i < 10; i++) p.Add(new Pt(x, y) + Dir(-90 + i * 36, i % 2 == 0 ? q : q * .55)); return p; }
            b.F.Add(Mat.Gold, Ink, t => { t.C.Poly(Star(r), Gold.Mid); t.C.Poly(Star(r - 3), (px, py) => { int d = (px + py) % 9; return d < 2 ? White : d < 5 ? Rgba.Hex("3CD0E8") : Rgba.Hex("7A5AE8"); }); });
        }
        b.Line(Gold.Mid, 34, 33, 42, 31);
        b.Line(Gold.Mid, 36, 44, 36, 50); b.F.Add(Mat.Metal, Ink, t => t.Shape(new Pt[] { new(36, 49), new(40, 55), new(36, 62), new(32, 55) }).Form(cyan, 1, 1, 1)); b.Spot(Rgba.Hex("FF92BE"), 46, 43, 3, 1.6);
        return b.Done(Rgba.Hex("3CD0E8"));
    }
}
