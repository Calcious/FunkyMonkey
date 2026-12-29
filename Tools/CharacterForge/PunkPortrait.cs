using ForgeCore;
using static CharacterForge.PunkLook;
namespace CharacterForge;

public static partial class Portraits
{
    /// <summary>Punk Rat after the owner's sheet: mohawk over the edge of the picture, a big torn ear with a pin and a stud, a scar through the brow, two teeth that never fit in.</summary>
    internal static PixelCanvas PunkBust()
    {
        var b = new Bust(); Ramp fur = PunkLook.Fur, far = PunkLook.FurFar, skin = PunkLook.Skin, hair = PunkLook.Hair, coat = PunkLook.Leather, tin = PunkLook.Tin, lin = PunkLook.Lining; Rgba bone = PunkLook.Bone, w = PunkLook.White;
        // back, chest, vest
        b.Hard(coat, 3, 4, 1, 1, 97, 3, 80, 14, 70, 32, 66, 60, 68, 80, 77, 92, 86, 95, 97).Hard(fur, 1, 4, 0, 40, 97, 40, 72, 64, 72, 70, 97).Flat(Pale.Mid, 47, 97, 46, 82, 58, 80, 62, 97); for (int i = 0; i < 4; i++) b.Line(Pale.Dark, 49 + i * 3, 84 + i * 3, 52 + i * 3, 88 + i * 3);
        b.Hard(coat, 3, 3, 1, 1, 97, 5, 78, 20, 68, 36, 70, 45, 80, 47, 97).Hard(coat, 1, 3, 0, 65, 97, 63, 78, 76, 74, 91, 84, 95, 97); foreach (int k in new[] { 0, 1, 2 }) b.Line(k == 0 ? lin.Light : k == 1 ? lin.Mid : lin.Dark, 38 - k, 72, 45 - k, 82, 47 - k, 97).Line(k == 0 ? lin.Dark : lin.Mid, 63 + k, 79, 66 + k, 97);
        for (int i = 0; i < 4; i++) b.Dots(w, 37 + i * 2, 78 + i * 5, 38 + i * 2, 78 + i * 5).Dots(PunkLook.Slate, 38 + i * 2, 79 + i * 5); b.Line(PunkLook.Toxic, 26, 86, 29, 90, 32, 86); b.Line(PunkLook.Riot, 25, 93, 34, 92);
        // spiked hubcap on the shoulder
        foreach (var s in new[] { new[] { 1.0, 80, 1, 66, 8, 74 }, new[] { 6.0, 76, 10, 59, 16, 72 }, new[] { 16.0, 72, 25, 59, 25, 76 }, new[] { 25.0, 78, 36, 70, 28, 86 } }) b.Hard(tin, 1, 1, 1, s); b.Disc(tin, 3, 4, 2, 14, 87, 14, 13).Spot(PunkLook.Iron, 14, 87, 9.5, 8.6).Spot(PunkLook.FurC, 13.4, 86.4, 8.4, 7.4).Spot(PunkLook.Riot, 14, 87, 3.4, 3.2).Spot(PunkLook.RiotHi, 13.4, 86.2, 1.6, 1.4); for (int i = 0; i < 6; i++) { Pt q = new Pt(14, 87) + Geo.Dir(i * 60 + 20, 6.6); b.Spot(PunkLook.Iron, q.X, q.Y, 1.1, 1.1); }
        // the collar
        foreach (var s in new[] { new[] { 34.0, 72, 31, 85, 39, 76 }, new[] { 43.0, 76, 43, 90, 49, 78 }, new[] { 53.0, 78, 56, 91, 60, 77 }, new[] { 64.0, 76, 71, 87, 70, 72 } }) b.Hard(tin, 1, 1, 1, s); b.F.Add(Mat.Leather, Ink, t => t.Ribbon(new Pt[] { new(29, 69), new(44, 76), new(60, 76), new(72, 69) }, 3.2, 3.6, 3.2).Form(coat, 1, 2)); foreach (var (x, y) in new[] { (36, 72), (46, 76), (57, 76), (67, 72) }) b.Dots(w, x, y, x + 1, y).Dots(PunkLook.FurC, x, y + 1, x + 1, y + 1);
        // far ear
        b.Disc(far, 1, 3, 0, 62, 21, 8, 11, 18).Spot(PunkLook.SkinFar.Dark, 63, 22, 4.6, 7.4);
        // mohawk: ragged spikes, the light catches their backs
        foreach (var s in new[] { new[] { 10.0, 42, 1, 24, 26, 30 }, new[] { 18.0, 34, 12, 8, 36, 26 }, new[] { 58.0, 30, 72, 9, 46, 22 }, new[] { 28.0, 28, 30, 2, 46, 24 }, new[] { 40.0, 27, 50, 1, 56, 27 } })
        { b.Hard(hair, 2, 3, 1, s); double mx = (s[0] + s[4]) / 2, my = (s[1] + s[5]) / 2; b.Line(hair.Dark, mx, my, mx + (s[2] - mx) * .62, my + (s[3] - my) * .62).Line(hair.Light, mx - 3, my, mx - 2 + (s[2] - mx) * .5, my + (s[3] - my) * .5); }
        // open jaw, then the skull with its long wedge of a snout
        b.Soft(fur, 0, 4, 0, 44, 60, 50, 71, 62, 75, 76, 72, 80, 66, 70, 58).Flat(Rgba.Hex("4A0E20"), 47, 61, 53, 68, 63, 71.5, 75, 69, 80, 60).Flat(Rgba.Hex("D8486A"), 56, 69, 63, 66, 72, 67, 70, 70, 63, 71); foreach (var (x, y) in new[] { (55, 69), (61, 71), (67, 71), (73, 69) }) b.Flat(bone, x - 1.5, y + 1, x, y - 3.5, x + 1.8, y + 1);
        b.Hard(fur, 2, 3, 0, 15, 46, 7, 58, 14, 58, 9, 67, 19, 66, 20, 74, 32, 70);
        b.Soft(fur, 4, 5, 2, 14, 50, 20, 36, 34, 27, 50, 26, 63, 34, 76, 43, 89, 47, 93, 53, 88, 60, 72, 62, 58, 64, 44, 69, 26, 69);
        b.Flat(fur.Light, 62, 50, 74, 46, 88, 50, 88, 56, 72, 58, 58, 60).Flat(fur.Mid, 60, 57, 88, 54, 88, 60, 70, 62, 57, 64); foreach (var (x, y) in new[] { (24, 58), (30, 63), (38, 62), (32, 54) }) b.Line(fur.Dark, x, y, x - 3, y + 5).Line(fur.Dark, x + 1, y, x - 2, y + 5); b.Line(fur.Dark, 70, 44, 74, 47).Line(fur.Dark, 74, 44, 78, 47).Line(fur.Dark, 78, 46, 81, 49).Line(fur.Hi, 38, 30, 46, 29).Line(fur.Hi, 34, 33, 40, 31);
        // near ear, torn twice, pinned once
        b.F.Add(Mat.Fur, fur.Line, t => t.Disc(new(21, 38), 14, 16.5, -20).Cut(new Pt[] { new(4, 22), new(15, 31), new(5, 34) }).Cut(new Pt[] { new(20, 18), new(23, 30), new(28, 19) }).Form(fur, 2, 3, 1)); b.F.Add(Mat.Skin, None, t => { t.Disc(new(22.6, 39.6), 9.4, 11.8, -20).Cut(new Pt[] { new(4, 22), new(17, 32), new(5, 36) }).Cut(new Pt[] { new(20, 18), new(23, 32), new(28, 19) }).Form(skin, 0, 4); t.C.Ellipse(new(25, 43), 5, 6.6, skin.Dark, -20); });
        b.Line(PunkLook.Straw, 7, 44, 13, 50).Line(PunkLook.Straw, 7, 46, 13, 52).Line(w, 8, 44, 11, 47).Line(PunkLook.Straw, 13, 50, 14, 52).Spot(PunkLook.Straw, 7, 45, 1.8, 2).Dots(Ink, 7, 45); b.Spot(tin.Hi, 10, 33, 1.8, 1.8).Dots(PunkLook.Slate, 10, 34);
        // the good eye, the brow like a slammed door, the scar
        b.Flat(Ink, 45, 37, 64, 45, 62, 52, 53, 53, 46, 47).Flat(bone, 47, 40, 62, 46, 60, 50.5, 53, 51, 48, 46).Spot(PunkLook.Pink, 56.4, 46.8, 3.4, 3.8).Spot(Ink, 57, 47, 1.4, 2.6).Dots(w, 55, 45, 55, 46).Flat(Ink, 42, 32, 65, 42, 65, 46, 44, 38).Line(fur.Light, 44, 32, 64, 41).Line(fur.Dark, 49, 55, 58, 55).Line(fur.Dark, 51, 57, 57, 57);
        b.Line(skin.Light, 52, 28, 50, 34).Line(skin.Dark, 53, 28, 51, 34).Line(skin.Light, 47, 50, 44, 60).Line(skin.Dark, 48, 51, 45, 61).Line(skin.Dark, 48, 55, 44, 53);
        // nose, lip, teeth, whiskers
        b.Disc(skin, 2, 2, 1, 91, 49, 4.4, 4).Spot(Ink, 92.4, 50.4, 1.4, 1.2).Dots(w, 89, 47, 90, 47); b.Line(Ink, 87, 59, 72, 62, 58, 64, 48, 62, 44, 57).Line(Ink, 87, 60, 72, 63, 58, 65, 48, 63).Line(fur.Dark, 43, 56, 42, 59); foreach (var (x, y) in new[] { (53, 65), (60, 65), (67, 64) }) b.Flat(bone, x - 2, y, x + 2, y, x, y + 4.5);
        b.F.Add(Mat.Metal, Ink, t => { t.Shape(new Pt[] { new(76, 60), new(87, 58), new(86.5, 71), new(77.5, 72) }); t.C.Poly(new Pt[] { new(76, 60), new(87, 58), new(86.5, 71), new(77.5, 72) }, bone); }); b.Line(PunkLook.Slate, 82, 60, 82, 71).Line(Pale.Dark, 86, 61, 85, 70).Line(Pale.Dark, 81, 62, 81, 70).Line(w, 78, 62, 78, 69); b.Dots(fur.Dark, 70, 55, 74, 56, 78, 54, 73, 53);
        b.Line(Pale.Light, 73, 57, 60, 60, 56, 59).Line(Pale.Light, 74, 54, 62, 55); b.Spot(PunkLook.Gum, 63, 69, 2.4, 1.8).Dots(w, 62, 68);
        // purple light from the alley
        var o = b.Done(PunkLook.Fur.Hi); return o;
    }
}
