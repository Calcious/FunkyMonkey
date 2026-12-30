using ForgeCore;
namespace CharacterForge;

public static partial class Portraits
{
    /// <summary>The dummy in his home-made armour: colander, two wooden spoons, a pick for a crest, and every confidence in the world.</summary>
    internal static PixelCanvas DummyBust()
    {
        var b = new Bust(); Ramp straw = Dummy.Straw, sack = Dummy.Sack, wood = Dummy.Wood, hair = Dummy.Hair, teal = Dummy.Teal;
        Ramp tin = Ramp.Of("18222C", "3C4A5A", "6D8090", "A9BDC4", "E8F4F0"), card = Ramp.Of("2E1C18", "7A5238", "A87A50", "CDA070", "E8C898"), spoon = Ramp.Of("4A2A1E", "A06A3A", "D09A5C", "EDC488", "FFE8BC"), comb = Ramp.Of("5A2A12", "A84A1E", "E2622B", "FF9A55", "FFD0A0"), gold = Ramp.Of("5A3512", "C98C2C", "F2B134", "FFDF80", "FFF4C8"); Rgba thread = CorePalette.Cream;
        double[] Star(double x, double y, double r, double wide, double turn = 0) { var v = new double[20]; for (int k = 0; k < 10; k++) { double t = k * Math.PI / 5 + turn, d = k % 2 == 0 ? r : r * .52; v[k * 2] = x + Math.Sin(t) * d * wide; v[k * 2 + 1] = y - Math.Cos(t) * d; } return v; }
        // flag, vest, straw
        b.Hard(wood, 1, 1, 0, 11, 96, 5, 45, 8, 45, 15, 96).Hard(teal, 1, 2, 0, 7, 46, 1, 48, 1, 67, 9, 64).Hard(teal, 2, 3, 0, 20, 97, 24, 80, 40, 74, 66, 74, 80, 80, 84, 97).Hard(straw, 1, 2, 0, 44, 97, 42, 74, 66, 74, 65, 97);
        for (int i = 0; i < 6; i++) b.Line(i % 2 == 0 ? straw.Dark : straw.Hi, 45 + i * 3.6, 76, 46 + i * 3.3, 97); b.Line(teal.Light, 43, 76, 45, 97).Line(teal.Light, 66, 76, 65, 97);
        b.Line(gold.Dark, 42, 76, 54, 89, 66, 76).Line(gold.Mid, 42, 77, 54, 90, 66, 77).Disc(gold, 1, 2, 1, 54.5, 91, 6, 5.5);
        // cardboard, tied with string
        foreach (var (x, w, y0) in new[] { (3, 32, 77), (74, 21, 79) }) { for (int k = 2; k >= 0; k--) b.Hard(card, 1, 2, 0, x - k * .8, y0 + k * 8, x + w + k * .8, y0 + k * 8 - 1, x + w + k * .8, y0 + 9 + k * 8, x - k * .8, y0 + 10 + k * 8); foreach (double u in new[] { .28, .72 }) for (int k = 0; k < 3; k++) { double cx = x + w * u, cy = y0 + 3 + k * 8; b.Line(thread, cx - 2, cy, cx + 2, cy + 5).Line(k % 2 == 0 ? card.Dark : thread, cx + 2, cy, cx - 2, cy + 5); } }
        b.Line(card.Dark, 12, 82, 17, 81).Line(card.Dark, 20, 91, 26, 90);
        b.Hard(sack, 1, 3, 0, 44, 70, 64, 70, 66, 80, 43, 80).Line(CorePalette.Magenta, 43, 79, 66, 79).Line(Rgba.Hex("9A1650"), 43, 80, 66, 80);
        // afro
        b.F.Add(Mat.Hair, hair.Line, t => { for (int k = 0; k < 18; k++) { double a = k / 18.0 * Math.Tau; t.Disc(new(46 + Math.Sin(a) * 28, 50 + Math.Cos(a) * 21), 7, 7); } t.Disc(new(46, 50), 30, 23).Form(hair, 2, 5); });
        for (int k = 0; k < 90; k++) { double u = (k * 37 % 90) / 45.0 - 1, v = (k * 53 % 90) / 45.0 - 1; if (u * u + v * v > .95) continue; int x = (int)(46 + u * 32), y = (int)(50 + v * 25); b.Dots(k % 3 == 0 ? hair.Hi : hair.Light, x, y, x + 1, y).Dots(hair.Dark, x + 1, y + 1, x + 2, y + 1); }
        // sackcloth face, stitched smirk, a patch
        b.Disc(sack, 2, 4, 0, 57, 57, 19, 19); for (int i = 0; i < 26; i++) { int x = 42 + i * 11 % 30, y = 62 + i * 7 % 12; b.Dots(sack.Dark, x, y); }
        b.Bend(sack.Line, 47, 69, 55, 71.5, 63, 70, 70, 65).Line(sack.Line, 69, 63, 72, 66); foreach (var (x, y) in new[] { (50, 70), (55, 71), (60, 71), (65, 69) }) b.Line(sack.Line, x, y - 2, x, y + 2);
        // glasses
        foreach (var (x, r, w) in new[] { (72.0, 13.5, .72), (48.0, 14.5, .95) }) { b.Hard(gold, 1, 2, 1, Star(x, 55, r, w)); b.Flat(CorePalette.Ink, Star(x, 55.4, r * .72, w)).Flat(Rgba.Hex("2A0E24"), Star(x, 55.6, r * .6, w)).Line(CorePalette.Magenta, x - 4 * w, 54, x - 1, 51).Line(Rgba.Hex("FF7AAE"), x - 4 * w, 55, x - 3 * w, 54); }
        b.Line(gold.Dark, 59, 54, 64, 54).Line(gold.Light, 59, 53, 64, 53);
        // brows that mean business
        b.Flat(hair.Line, 35, 38, 57, 45, 56, 49, 35, 42).Flat(hair.Mid, 36, 39, 55, 45.5, 55, 47, 36, 41).Flat(hair.Line, 82, 39, 65, 45, 66, 49, 82, 43).Flat(hair.Mid, 81, 40, 66.5, 45.5, 67, 47, 81, 42);
        // spoons, colander, crest
        b.Hard(spoon, 1, 1, 0, 27, 26, 17, 13, 20, 11, 31, 23).Disc(spoon, 1, 2, 1, 14.5, 9.5, 5.4, 7.8, -32).Disc(Ramp.Of("8A5630", "8A5630", "A06A3A", "8A5630", "A06A3A"), 1, 0, 0, 14.8, 9.6, 2.6, 4.8, -32);
        b.Hard(spoon, 1, 1, 0, 66, 23, 77, 11, 80, 13, 71, 27).Disc(spoon, 1, 2, 1, 82.5, 9.5, 5.4, 7.8, 32).Disc(Ramp.Of("8A5630", "8A5630", "A06A3A", "8A5630", "A06A3A"), 1, 0, 0, 82.2, 9.6, 2.6, 4.8, 32);
        b.F.Add(Mat.Metal, tin.Line, t => { var p = new List<Pt>(); for (int k = 0; k <= 20; k++) { double a = Math.PI * k / 20; p.Add(new(48 - Math.Cos(a) * 35, 37 - Math.Sin(a) * 25)); } t.Shape(p).Form(tin, 4, 7, 2); });
        for (int r = 0; r < 4; r++) for (int k = -5; k <= 5; k++) { double x = 48 + (k + r % 2 * .5) * (6.4 - r * .6), y = 31 - r * 5; if (Math.Pow((x - 48) / 32, 2) + Math.Pow((y - 37) / 23, 2) > .92) continue; b.Dots(tin.Line, (int)x, (int)y, (int)x + 1, (int)y).Dots(tin.Hi, (int)x, (int)y + 1); }
        b.Hard(tin, 1, 2, 0, 3, 32, 13, 32, 13, 39, 3, 39).Hard(tin, 1, 2, 0, 83, 32, 93, 32, 93, 39, 83, 39).Hard(tin, 1, 2, 0, 9, 34, 87, 34, 87, 40, 9, 40).Line(tin.Hi, 11, 35, 60, 35);
        b.Hard(comb, 1, 2, 1, 53, 38, 49, 20, 53.5, 22, 56, 16, 59, 21, 62, 14, 65, 21, 68, 16, 70.5, 22, 75, 20, 71, 38).Line(comb.Dark, 57, 24, 58, 32).Line(comb.Dark, 62, 23, 62, 32).Line(comb.Dark, 67, 24, 66, 32);
        return b.Done(CorePalette.Magenta);
    }
    internal static void SaveDummy(string art, string prev) { var c = DummyBust(); c.SavePng(Path.Combine(art, "Portraits", "dummy_samurai.png")); var o = new PixelCanvas(96 * 3, 96); o.Fill(CorePalette.Midnight); o.Blit(c, 0, 0); o.Blit(PunkBust(), 96, 0); o.Blit(c.Silhouette(Ink), 192, 0); o.Upscale(6).SavePng(Path.Combine(prev, "dummy_samurai_portrait_6x.png")); }
}
