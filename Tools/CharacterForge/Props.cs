using ForgeCore;
namespace CharacterForge;

public static class Props
{
    static readonly Rgba W = Rgba.Hex("FFF3E2"), L = CorePalette.Lava, E = CorePalette.Ember, B = CorePalette.Blood;
    static readonly Dictionary<char, Rgba> K = new() { ['k'] = Rgba.Hex("14121A"), ['d'] = GoatLook.Fur.Dark, ['b'] = GoatLook.Fur.Mid, ['B'] = GoatLook.Fur.Light, ['w'] = W, ['e'] = L, ['h'] = GoatLook.Horn.Mid, ['H'] = GoatLook.Horn.Hi };
    // Horned skull flying right, jaw shut and jaw open.
    static readonly string[] Shut = { ".H..........", ".hH.....Hh..", "..hh...hh...", "..hBBBBBh...", ".bBwwwwwwB..", ".bBwkkwwkkB.", ".dBwkekwkek.", ".dbBwkkwwkB.", "..dbBwwwkwB.", "...dbBwwwwb.", "...dbkbkbkb.", "....dbbbbb.." };
    static readonly string[] Open = { ".H..........", ".hH.....Hh..", "..hh...hh...", "..hBBBBBh...", ".bBwwwwwwB..", ".bBwkkwwkkB.", ".dBwkekwkek.", ".dbBwkkwwkB.", "..dbBwwwkwB.", "...dkwkwkwk.", "...kkkkkkk..", "...dbwbwbwb.", "....ddbbbb.." };

    public static void Save(string art, string prev)
    {
        var skull = Enumerable.Range(0, 4).Select(Skull).ToList(); var wave = Enumerable.Range(0, 4).Select(Wave).ToList();
        string dir = Path.Combine(art, "Characters", "goat", "fx"); PixelCanvas a = PixelCanvas.Strip(skull), b = PixelCanvas.Strip(wave); a.SavePng(Path.Combine(dir, "goat_skull.png")); b.SavePng(Path.Combine(dir, "goat_shockwave.png"));
        File.WriteAllText(Path.Combine(dir, "goat_skull.anims.json"), Json("goat_skull", 24, 24, 0, 12)); File.WriteAllText(Path.Combine(dir, "goat_shockwave.anims.json"), Json("goat_shockwave", 32, 24, 0, 14));
        var o = new PixelCanvas(128, 48); o.Fill(CorePalette.Midnight); o.Blit(a, 0, 0); o.Blit(b, 0, 24); o.Upscale(8).SavePng(Path.Combine(prev, "props_8x.png")); Hazards.Save(dir, prev);
    }
    public static string Json(string id, int w, int h, int foot, int fps, int n = 4) => $"{{\n  \"id\":\"{id}\",\"frameWidth\":{w},\"frameHeight\":{h},\"footY\":{foot},\n  \"clips\":[\n    {{\"name\":\"loop\",\"file\":\"{id}.png\",\"frames\":{n},\"fps\":{fps},\"loop\":true}}\n  ]\n}}\n";

    static PixelCanvas Skull(int k)
    {
        var c = new PixelCanvas(24, 24);
        // fire streams back to the left in tongues
        c.Shade(1, 1, 22, 22, (x, y) =>
        {
            double t = (16 - x) / 15.0, v = y - 12.5; if (t < -.35 || t > 1) return Rgba.Clear;
            double half = 8.5 * (1 - Math.Max(0, t) * .55) + Math.Sin(x * .9 + k * Math.PI / 2) * 1.2, tongue = Math.Abs(Math.Sin(y * .85 + 1.1 + k * .5 * (y % 2 == 0 ? 1 : 1))) * .75 + .3;
            if (x > 14) half = 9.5 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((x - 14) / 8.6, 2))) + Math.Sin(y * 1.3 + k * 1.6) * .6;
            if (Math.Abs(v) > half || t > tongue) return Rgba.Clear; double q = Math.Max(Math.Abs(v) / half, t / tongue); return q > .86 ? B : q > .62 ? E : q > .38 ? L : W;
        });
        var s = new Stamp(new Pt(0, 0), K, k % 2 == 0 ? Shut : Open); var t2 = new PixelCanvas(24, 24); t2.Blit(s.C, 9, 5 + (k == 1 ? -1 : k == 3 ? 1 : 0)); t2.Outline(CorePalette.Ink); c.Blit(t2, 0, 0); return c;
    }
    static PixelCanvas Wave(int k)
    {
        // A crest of fire over broken ground, travelling right: it gathers, towers, breaks forward and splits.
        var c = new PixelCanvas(32, 24);
        double[][] crest =
        {
            new[] { 1, 25, 5, 20, 9, 15.0, 13, 14, 15, 8, 21, 7, 20, 12, 25, 11, 29, 15, 28, 19, 31, 25 }, new[] { 1, 25, 4, 18, 8, 16.0, 12, 8, 13, 1.5, 19, 5, 21, 11, 24, 8, 27, 12, 28, 19, 31, 25 },
            new[] { 1, 25, 6, 19, 11, 13.0, 15, 5, 23, 1.5, 30, 6, 24, 7, 23, 12, 27, 13, 28, 19, 31, 25 }, new[] { 1, 25, 3, 16, 7, 11.0, 9, 17, 14, 14, 19, 6, 28, 8, 24, 13, 29, 16, 28, 20, 31, 25 }
        };
        var pts = Enumerable.Range(0, 11).Select(n => new Pt(crest[k][n * 2], crest[k][n * 2 + 1])).ToArray();
        var outer = PixelCanvas.Smooth(pts); c.Poly(outer, B); Pt m = new(17, 24); c.Poly(outer.Select(p => m + (p - m) * .86).ToList(), E); c.Poly(outer.Select(p => m + (p - m) * .66).ToList(), L); c.Poly(outer.Select(p => m + (p - m) * .4).ToList(), W);
        for (int r = 0; r < 5; r++) { int x = 3 + r * 6 + (k * 2 + r) % 3, h = 2 + (r * 3 + k) % 3; c.Poly(new[] { new Pt(x - 1, 24), new Pt(x + 1, 24 - h - 1), new Pt(x + 4, 24) }, CorePalette.Iron); c.Set(x + 1, 24 - h, CorePalette.Steel); }
        for (int r = 0; r < 4; r++) c.Set(4 + (r * 11 + k * 7) % 24, 3 + (r * 7 + (4 - k) * 3) % 14, r % 2 == 0 ? L : E);
        return c;
    }
}
