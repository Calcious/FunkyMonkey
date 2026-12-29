using ForgeCore;
using static CharacterForge.RapLook;
using static CharacterForge.Geo;
namespace CharacterForge;

public static partial class Portraits
{
    /// <summary>MC Bamboo, the same panda as the fight sprite: sleepy lids, one corner of the mouth up, hood down, split bamboo on his shoulders, the microphone never far.</summary>
    internal static PixelCanvas Bamboo()
    {
        var b = new Bust(); Ramp fur = RapLook.Fur, coal = RapLook.Coal, gold = RapLook.Gold; Rgba white = RapLook.White;
        // hood lying on his back, then the coat
        b.Soft(Coat, 3, 5, 1, 2, 74, 8, 56, 24, 52, 74, 54, 90, 60, 94, 76, 70, 84, 24, 84);
        b.Hard(fur, 0, 3, 0, 30, 97, 32, 76, 68, 76, 72, 97).Flat(coal.Mid, 30, 74, 70, 74, 71, 86, 60, 84, 52, 88, 44, 84, 31, 87).Flat(coal.Dark, 30, 72, 70, 72, 70, 79, 48, 81, 31, 79);
        b.Hard(Coat, 3, 3, 1, 1, 97, 4, 78, 20, 70, 36, 74, 42, 97).Hard(CoatFar, 1, 3, 0, 64, 97, 66, 76, 80, 70, 95, 80, 96, 97);
        foreach (int k in new[] { 0, 1, 2, 3 }) b.Line(k == 0 ? gold.Light : k == 3 ? BrassC : GoldC, 38 - k, 74, 43 - k, 97).Line(k == 0 ? gold.Light : k == 3 ? BrassC : GoldC, 64 + k, 76, 61 + k, 97); for (int i = 0; i < 6; i++) b.Dots(Brass.Dark, 38 + i * 3 / 4, 77 + i * 4, 64 - i / 2, 79 + i * 4);
        b.Line(GoldC, 6, 73, 22, 68, 38, 75).Line(gold.Light, 6, 72, 22, 67, 38, 74).Line(GoldC, 66, 77, 80, 70, 92, 75);
        // shoulder plates of split cane, tied and tagged
        void Plate(Ramp r, double x, double y, double s, bool near)
        {
            b.Hard(r, 3, 3, 1, x - 17 * s, y + 5, x - 13 * s, y - 7, x, y - 12, x + 11 * s, y - 9, x + 15 * s, y + 2, x + 14 * s, y + 14, x + 8 * s, y + 11, x + 1 * s, y + 16, x - 6 * s, y + 12, x - 12 * s, y + 17, x - 17 * s, y + 14);
            foreach (double q in new[] { -9.0, -1, 7 }) b.Line(r.Line, x + q * s, y - 10, x + (q - .5) * s, y + 13).Line(r.Hi, x + (q + 2) * s, y - 7, x + (q + 1.5) * s, y - 2).Line(r.Light, x + (q + 2) * s, y + 3, x + (q + 1.5) * s, y + 10);
            b.Line(r.Dark, x - 16 * s, y + 2, x, y - 2, x + 14 * s, y + 1).Line(r.Hi, x - 16 * s, y + 3, x, y - 1, x + 14 * s, y + 2).Line(near ? GoldC : BrassC, x - 14 * s, y - 5, x, y - 9, x + 12 * s, y - 6);
            b.Line(near ? Sky : Tang, x - 13 * s, y + 11, x - 8 * s, y + 5, x - 4 * s, y + 11, x + 1 * s, y + 5, x + 6 * s, y + 10).Line(near ? Sky : Tang, x - 13 * s, y + 12, x - 8 * s, y + 6, x - 4 * s, y + 12, x + 1 * s, y + 6, x + 6 * s, y + 11);
        }
        Plate(CaneFar, 84, 80, .8, false); Plate(Cane, 17, 81, 1, true);
        // ears, then the big soft head
        b.Disc(CoalFar, 2, 4, 1, 77, 16, 11, 11).Spot(CoalFar.Dark, 78, 18, 5.6, 6).Disc(coal, 3, 4, 2, 20, 16, 12.5, 12.5).Spot(coal.Dark, 21.5, 18.5, 6.4, 6.8);
        b.Hard(fur, 3, 4, 0, 12, 46, 3, 57, 10, 57, 6, 66, 16, 65, 17, 72, 30, 70);
        b.Soft(fur, 5, 8, 2, 9, 42, 13, 25, 26, 13, 47, 9, 67, 13, 81, 25, 87, 42, 82, 58, 66, 70, 34, 71, 15, 61);
        b.Line(fur.Mid, 10, 50, 12, 56, 16, 62, 21, 66, 27, 68).Line(fur.Mid, 9, 50, 11, 56, 15, 62, 20, 66, 26, 69).Line(fur.Mid, 10, 52, 13, 58, 18, 64, 24, 67);
        b.Dots(fur.Mid, 16, 63, 23, 68, 16, 64, 24, 68);
        foreach (var (x, y) in new[] { (16, 52), (20, 60), (28, 66) }) b.Line(fur.Dark, x, y, x - 3, y + 5).Line(fur.Dark, x + 1, y, x - 2, y + 5);
        // patches slope down and out; heavy lids; he has heard better
        var t = new PixelCanvas(96, 96); t.Ellipse(new(37, 41), 10, 14, coal.Dark, 34); t.Ellipse(new(38, 39.5), 7.8, 11.5, coal.Mid, 34); t.Ellipse(new(72, 39), 7, 12, coal.Dark, -24); t.Ellipse(new(71.6, 37.8), 5, 9.4, coal.Mid, -24); for (int i = 0; i < t.Px.Length; i++) if (t.Px[i].A > 0) b.F.C.Px[i] = t.Px[i];
        b.Flat(coal.Light, 31, 37, 36, 33, 43, 34, 47, 39, 46, 41, 31, 41).Flat(white, 31, 42, 46, 42, 44, 47, 34, 47).Spot(BrassC, 41, 43.4, 3, 3.2).Spot(Ink, 41, 43.4, 1.7, 2.2).Dots(white, 40, 43).Line(Ink, 29, 41, 47, 41).Line(Ink, 30, 42, 47, 42).Line(coal.Light, 32, 40, 45, 40).Line(coal.Light, 33, 49, 43, 49);
        b.Flat(coal.Light, 67, 34, 73, 32, 77, 36, 76, 39, 67, 39).Flat(white, 67, 40, 77, 40, 75, 44.5, 68, 45).Spot(BrassC, 73, 41.4, 2.6, 3).Spot(Ink, 73, 41.4, 1.5, 2).Dots(white, 72, 41).Line(Ink, 66, 39, 78, 39).Line(Ink, 66, 40, 78, 40).Line(coal.Light, 68, 38, 75, 38); b.Line(fur.Dark, 34, 24, 43, 22).Line(fur.Dark, 66, 19, 72, 20);
        // muzzle and the crooked smile
        b.Spot(fur.Dark, 62, 56.5, 17.5, 10).Spot(fur.Light, 61.4, 55, 17, 9.4).Spot(white, 58, 52, 9, 4).Flat(Ink, 56, 46, 70, 46, 72, 49, 67, 54, 60, 54, 55, 49).Line(coal.Hi, 59, 47, 65, 47).Line(coal.Light, 59, 48, 62, 48).Line(Ink, 64, 54, 64, 58);
        b.Bend(Ink, 48, 58, 54, 61, 60, 60, 64, 58, 69, 61, 75, 60).Bend(Ink, 65, 59, 70, 62, 75, 61).Line(fur.Dark, 56, 66, 68, 66);
        // a sprig of bamboo in the corner of it
        b.F.Add(Mat.Leather, Ink, q => { q.Ribbon(new Pt[] { new(74, 61), new(83, 64), new(91, 64) }, 1.3, 1.3).Form(Cane, 1, 0); q.Shape(new Pt[] { new(84, 64), new(86, 56), new(93, 51), new(91, 60) }).Form(Cane, 1, 1); });
        // the microphone, bottom right
        b.F.Add(Mat.Gold, Ink, q => q.Shape(new Pt[] { new(52, 97), new(56, 88), new(66, 92), new(63, 97) }).Form(gold, 1, 2)); b.F.Add(Mat.Metal, Ink, q => { q.Disc(new(64, 83), 9.4, 9.4).Form(Mesh, 3, 5, 2); for (int y = 70; y < 96; y++) for (int x = 50; x < 80; x++) if (q.In(x, y) && ((x + y) % 4 == 0 || (x - y + 400) % 4 == 0)) { var p = q.C.Get(x, y); q.C.Px[y * 96 + x] = p == Mesh.Hi ? Mesh.Light : p == Mesh.Light ? Mesh.Mid : p == Mesh.Mid ? Mesh.Dark : Mesh.Line; } foreach (int j in new[] { 0, 1, 2 }) q.Stroke(j == 0 ? gold.Light : j == 1 ? GoldC : BrassC, new(54 - j * .4, 80 + j), new(73 - j * .4, 87 + j)); });
        return b.Done(coal.Hi);
    }
}
