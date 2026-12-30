using ForgeCore;
using static CharacterForge.FlamingoLook;
namespace CharacterForge;

public static partial class Portraits
{
    /// <summary>Electro Pop Flamingo after the owner's sheet: a fan of a crest behind the tiara, one blue lid half down, the long S of the neck, the big dipped beak, white and gold on the shoulders.</summary>
    internal static PixelCanvas FlamingoBust()
    {
        var b = new Bust(); Rgba shade = Rgba.Hex("2A1C5E"), lid = Rgba.Hex("8A8CF0"), lidHi = Rgba.Hex("CFC8FF");
        // one feather: from root to tip, bent to one side, its quill drawn in
        void Quill(Ramp r, double x, double y, double u, double v, double w, double bend, Ramp tip = null)
        {
            Pt a = new(x, y), z = new(u, v), d = z - a, n = new Pt(-d.Y, d.X) * (1 / d.Length), m = a + d * .5 + n * bend, q = a + d * .8 + n * (bend * .75);
            Pt[] o = { a - n * (w * .5), m - n * w, q - n * (w * .7), z, q + n * (w * .55), m + n * w, a + n * (w * .5) }; b.Soft(r, 1, 2, 1, o.SelectMany(p => new[] { p.X, p.Y }).ToArray());
            if (tip != null) b.Flat(tip.Mid, q.X - n.X * w * .5, q.Y - n.Y * w * .5, z.X, z.Y, q.X + n.X * w * .4, q.Y + n.Y * w * .4); b.Line(r.Light, a.X + d.X * .2 + n.X * bend * .5, a.Y + d.Y * .2 + n.Y * bend * .5, m.X, m.Y, q.X, q.Y);
        }
        // far shoulder, then the near one, feathers under the white
        foreach (var (u, v, w, k) in new[] { (95.0, 92.0, 4.0, 1), (94, 82, 4, 0), (90, 97, 4, 1), (87, 73, 3, 0) }) Quill(k == 1 ? FlamingoLook.PlumeFar : FlamingoLook.JacketFar, 70, 84, u, v, w, -2, k == 1 ? FlamingoLook.Tip : null);
        foreach (var (x, y, u, v) in new[] { (28.0, 74.0, 9.0, 58.0), (24, 74, 2, 69) }) Quill(FlamingoLook.PlumeB, x, y, u, v, 4, 2, FlamingoLook.Tip);
        foreach (var (x, y, u, v) in new[] { (18.0, 82.0, 1.0, 84.0), (20, 86, 3, 95), (26, 86, 14, 97), (32, 86, 25, 97) }) Quill(FlamingoLook.Plume, x, y, u, v, 5, 1.5, FlamingoLook.Tip);
        b.Hard(FlamingoLook.Jacket, 2, 4, 1, 34, 70, 22, 69, 12, 75, 9, 83, 17, 84, 24, 79, 21, 88, 29, 88, 36, 80, 36, 97, 46, 97, 45, 76);
        b.Bend(FlamingoLook.Gold.Mid, 9, 83, 17, 84.5, 25, 78).Bend(FlamingoLook.Gold.Mid, 21, 88.5, 29, 88.5, 36, 80).Line(FlamingoLook.Jacket.Dark, 14, 77, 24, 74).Line(FlamingoLook.Jacket.Dark, 26, 82, 33, 77).Spot(Hot, 17, 79, 1.4, 1.2).Spot(Aqua, 27, 84, 1.4, 1.2).Spot(GoldC, 29, 73, 1.5, 1.3);
        // bodice with its sequins, skin above it
        b.Soft(FlamingoLook.Skin, 2, 3, 1, 46, 73, 66, 73, 68, 84, 60, 93, 48, 84).Soft(FlamingoLook.Sequin, 2, 3, 1, 45, 81, 53, 82, 60.5, 90, 67, 82, 74, 84, 75, 97, 44, 97).Line(FlamingoLook.Gold.Light, 46, 81, 53, 82, 60, 90, 67, 82, 73, 84);
        foreach (var (x, y, c) in new[] { (49, 86, Aqua), (53, 90, Hot), (50, 94, Pink), (57, 94, Aqua), (66, 88, Hot), (70, 92, Aqua), (64, 94, White), (47, 90, White), (71, 87, Pink) }) b.Dots(c, x, y);
        b.Hard(FlamingoLook.JacketFar, 1, 3, 1, 67, 74, 74, 78, 80, 88, 80, 97, 74, 97, 72, 86).Line(FlamingoLook.Gold.Mid, 67, 75, 72, 86, 74, 97).Spot(Aqua, 76, 89, 1.2, 1.4).Line(FlamingoLook.Gold.Mid, 45, 76, 46, 97).Line(FlamingoLook.Gold.Light, 44, 76, 45, 97).Spot(Hot, 41, 86, 1.5, 1.7).Spot(Aqua, 41, 92, 1.5, 1.7);
        // crest, from the nape round to the brow
        foreach (var (x, y, u, v, w, k) in new[] { (37.0, 44.0, 38.0, 58.0, 2.6, 2.0), (35, 40, 30, 54, 3, 2.5), (34, 36, 23, 47, 3.4, 3), (35, 32, 19, 36, 3.8, 3.4), (38, 28, 19, 21, 4.6, 4), (45, 24, 28, 9, 5, 4), (70, 27, 80, 25, 2.4, -2), (67, 26, 78, 14, 3, -2.6), (52, 23, 43, 2, 5, 3), (62, 24, 62, 1, 4.6, -4) }) Quill(FlamingoLook.Crest, x, y, u, v, w, k);
        // neck
        b.Tube(FlamingoLook.Skin, new double[] { 6.6, 6.4, 6.6, 7.4, 9 }, 3, 4, 43, 42, 44, 52, 50, 61, 56, 70, 57, 81); for (int i = 0; i < 4; i++) b.Line(FlamingoLook.Skin.Hi, 45 + i * 4, 53 + i * 5.6, 46 + i * 4, 55 + i * 5.6); b.Bend(FlamingoLook.Skin.Dark, 41, 50, 45, 60, 51, 69, 51, 80);
        b.Flat(FlamingoLook.Skin.Mid, 49, 75, 62, 75, 65, 82, 60, 88, 53, 81).Line(FlamingoLook.Skin.Light, 50, 79, 58, 86).Line(FlamingoLook.Skin.Dark, 65, 80, 61, 87);
        // black collar, gold edge, a gem on each side
        b.Hard(FlamingoLook.Sequin, 2, 2, 1, 33, 62, 42, 60, 49, 66, 49, 73, 45, 77, 37, 71).Bend(FlamingoLook.Gold.Mid, 33, 62, 37, 71, 45, 77).Bend(FlamingoLook.Gold.Light, 33, 62, 38, 60.4, 42, 60).Spot(FlamingoLook.Gold.Mid, 38, 66, 3.2, 3.6).Spot(Blue, 38, 66, 2, 2.4).Dots(White, 37, 65);
        b.Hard(FlamingoLook.Sequin, 1, 2, 1, 65, 63, 71, 68, 73, 74, 69, 78, 66, 73).Line(FlamingoLook.Gold.Mid, 71, 68, 73, 74, 69, 78).Spot(FlamingoLook.Gold.Mid, 70, 73, 2.2, 2.4).Spot(Blue, 70, 73, 1.2, 1.4);
        // lower beak, skull, upper beak
        b.Soft(FlamingoLook.Beak, 1, 2, 1, 60, 41, 68, 43, 73, 48, 74, 54, 68, 51, 61, 47).Soft(FlamingoLook.Skin, 3, 4, 2, 38, 35, 41, 27, 49, 23, 60, 23, 68, 29, 69, 37, 64, 45, 55, 49, 45, 47, 39, 42);
        b.Soft(FlamingoLook.Beak, 2, 3, 1, 61, 38, 65, 34, 72, 35, 78, 41, 81, 48, 80, 57, 76, 63, 74, 56, 71, 48, 66, 44, 60, 42).Flat(FlamingoLook.BeakTip.Mid, 75, 40, 78, 41, 81, 48, 80, 57, 76, 63, 74, 56, 70.6, 48).Line(FlamingoLook.BeakTip.Hi, 77, 43, 79, 48).Line(FlamingoLook.BeakTip.Light, 79, 49, 79, 54).Line(FlamingoLook.BeakTip.Dark, 73, 51, 76, 60).Line(Wine, 69, 38, 70, 39).Bend(Ink, 57, 41, 63, 43, 69, 47, 73, 53).Line(Ink, 57, 41, 59, 43);
        // eye: heavy blue lid, long lashes, a cool look down at you
        b.Spot(FlamingoLook.Skin.Light, 50, 42, 3, 1.6).Dots(FlamingoLook.Skin.Hi, 49, 41, 50, 41).Flat(shade, 48, 32, 53, 28, 59, 29, 64, 35, 62, 39, 53, 39).Flat(lid, 50, 32, 54, 29, 59, 30, 62, 34, 55, 34).Line(lidHi, 53, 30, 58, 31).Flat(White, 52, 35.5, 62, 35.5, 61, 38.6, 54, 38.6).Spot(Blue, 57.5, 36.6, 2.6, 2.4).Spot(Ink, 57.8, 36.4, 1.2, 1.6).Dots(White, 56, 35).Line(Ink, 50, 34, 63, 35).Line(Ink, 50, 35, 60, 35).Line(Ink, 50, 34, 46, 31).Line(Ink, 50, 35, 46, 34).Line(Aqua, 53, 40, 58, 40).Line(Wine, 52, 26, 58, 26, 63, 30);
        // tiara and earring
        b.Bend(FlamingoLook.Gold.Dark, 41, 31, 46, 26, 54, 23.6, 64, 26).Bend(FlamingoLook.Gold.Mid, 41, 30, 46, 25, 54, 22.6, 64, 25).Bend(FlamingoLook.Gold.Light, 41, 29, 46, 24, 54, 21.6, 64, 24); b.Hard(FlamingoLook.Gold, 1, 1, 1, 65, 20, 69, 23, 69, 28, 65, 31, 61, 28, 61, 23).Spot(Blue, 65, 25.4, 2.3, 3).Dots(White, 64, 24, 64, 23);
        List<double> Star(double x, double y, double r, double q) => Enumerable.Range(0, 16).SelectMany(i => { double a = (-90 + i * 22.5) * Math.PI / 180, l = i % 4 == 0 ? r : i % 2 == 0 ? r * .72 : q; return new[] { x + Math.Cos(a) * l, y + Math.Sin(a) * l * (i == 0 ? 1.25 : 1) }; }).ToList();
        b.Hard(FlamingoLook.Gold, 1, 1, 1, Star(38, 36, 7, 3.6).ToArray()).Spot(Blue, 38, 36, 2.4, 2.8).Dots(White, 37, 35, 37, 34);
        return b.Done(Aqua);
    }
}
