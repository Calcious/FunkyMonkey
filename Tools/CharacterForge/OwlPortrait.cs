using ForgeCore;
using static CharacterForge.OwlLook;
namespace CharacterForge;

public static partial class Portraits
{
    /// <summary>Emo Owl after the owner's sheet: brows that sweep out into tufts, a white heart of a face with paint that ran, one long fringe over the far eye, the plum scarf up to the beak.</summary>
    internal static PixelCanvas OwlBust()
    {
        var b = new Bust(); Ramp coat = Coat, sc = OwlLook.Scarf, face = OwlLook.Face, hair = OwlLook.Hair, fe = OwlLook.Feather; Rgba paint = Rgba.Hex("171224"), run = Rgba.Hex("4A3A68");
        // shoulders of the feather coat
        b.Hard(coat, 3, 4, 1, 1, 97, 3, 82, 14, 74, 34, 70, 66, 70, 84, 75, 94, 84, 95, 97);
        foreach (var (x, y, l) in new[] { (4, 80, 15), (13, 76, 18), (22, 74, 20), (74, 74, 20), (83, 77, 17), (91, 83, 13) }) b.Soft(fe, 1, 2, 1, x - 3, y + 2, x + 1, y - 2, x + 5, y + 2, x + 5, y + l * .7, x + (x < 48 ? -2 : 2), y + l, x - 5, y + l * .6).Line(fe.Light, x, y + 3, x, y + l * .7);
        b.Flat(Rgba.Hex("151020"), 38, 84, 62, 84, 56, 97, 44, 97).Line(coat.Hi, 36, 84, 43, 97).Line(coat.Hi, 64, 84, 57, 97);
        // the scarf, two heavy folds
        b.Soft(sc, 3, 4, 2, 17, 78, 24, 68, 48, 70, 72, 67, 80, 76, 74, 86, 50, 92, 24, 87).Bend(sc.Dark, 22, 80, 46, 86, 74, 79).Bend(sc.Dark, 28, 85, 50, 89, 68, 84).Bend(sc.Light, 24, 77, 44, 82, 62, 80);
        // head
        b.Soft(coat, 4, 5, 2, 14, 46, 17, 30, 30, 18, 48, 14, 66, 17, 80, 30, 82, 48, 76, 63, 60, 73, 40, 74, 22, 65);
        foreach (var (x, y) in new[] { (18, 44), (20, 52), (22, 37), (24, 60), (30, 67), (18, 36) }) b.Line(coat.Hi, x, y, x + 2, y + 3).Line(coat.Dark, x + 3, y + 1, x + 2, y + 5);
        // white heart
        b.Soft(face, 2, 4, 1, 51, 36, 41, 27, 28, 30, 23, 42, 27, 55, 38, 66, 52, 74, 65, 66, 74, 54, 76, 41, 71, 30, 60, 27);
        foreach (var (x, y, u, v) in new[] { (25, 48, 29, 51), (28, 55, 32, 57), (33, 62, 37, 63), (73, 50, 69, 53), (69, 58, 65, 60), (62, 66, 59, 67) }) b.Line(face.Dark, x, y, u, v).Line(face.Dark, x, y + 1, u, v + 1);
        // paint, eyes, lids that hang to the outside
        b.Spot(paint, 38, 46, 11.6, 10.4).Spot(paint, 65.5, 46, 9.4, 10).Flat(paint, 28, 43, 22, 50, 32, 52); foreach (var (x, l) in new[] { (32, 9), (36, 15), (41, 7), (62, 13), (67, 8) }) b.Flat(paint, x - 1.6, 52, x + 1.6, 52, x + .8, 53 + l, x - .8, 53 + l).Dots(run, x, 54 + l, x, 55 + l);
        b.Spot(Deep, 38.6, 47, 8.4, 7.8).Spot(Violet, 38.6, 49.6, 6.8, 4.8).Spot(Moon, 38, 52.4, 3.4, 1.4).Spot(Ink, 40, 47.6, 3.2, 4.2).Spot(Deep, 66, 47, 6.4, 7.6).Spot(Violet, 66, 49.6, 5, 4.6).Spot(Ink, 67, 47.6, 2.4, 4);
        b.Flat(paint, 26, 34, 50, 34, 49, 42, 40, 44, 32, 48, 27, 53).Line(Plum, 48, 42, 40, 45, 32, 49, 28, 53).Line(OwlLook.Scarf.Light, 46, 43, 40, 46, 33, 50).Flat(paint, 56, 34, 78, 34, 78, 49, 66, 44, 57, 42).Line(Plum, 58, 43, 66, 45, 74, 49); b.Spot(White, 35, 47.4, 1.8, 1.8).Dots(White, 44, 50, 63, 48, 64, 48, 63, 49); b.Line(run, 29, 56, 38, 58, 46, 55).Line(run, 60, 57, 69, 56); b.Spot(Violet, 32, 65, 1.6, 2.4).Dots(White, 31, 64, 31, 65).Line(OwlLook.Violet, 32, 60, 32, 63);
        // dark wedge between the eyes, then the brows that become tufts
        b.Flat(coat.Mid, 36, 22, 62, 19, 56, 36, 52.5, 44, 48, 37).Line(coat.Light, 50, 22, 52, 34).Line(coat.Dark, 55, 22, 53, 36);
        b.Hard(fe, 2, 3, 1, 53, 37, 66, 27, 80, 20, 95, 4, 88, 24, 74, 34, 60, 38).Line(Plum, 62, 33, 76, 26, 88, 13).Hard(coat, 2, 2, 1, 55, 36, 68, 32, 84, 30, 91, 24, 82, 36, 66, 38);
        b.Hard(fe, 3, 4, 2, 51, 39, 40, 28, 22, 20, 3, 2, 11, 25, 27, 35, 40, 38).Line(fe.Hi, 42, 32, 24, 24, 10, 10).Line(Plum, 38, 34, 24, 29, 14, 20).Hard(coat, 2, 3, 1, 47, 39, 34, 34, 16, 33, 5, 27, 15, 38, 32, 40);
        // beak: small, hooked, tired
        b.Hard(OwlLook.Beak, 2, 3, 1, 52, 52, 57, 51, 60, 55, 59.5, 61, 56.5, 67, 55, 62, 52, 58).Line(White, 54, 54, 56, 53);
        // the fringe: three long feathers, over most of the far eye
        b.Hard(hair, 2, 3, 1, 40, 14, 56, 9, 70, 16, 80, 30, 83, 48, 80, 66, 77, 50, 71, 36, 58, 24).Hard(hair, 2, 3, 1, 44, 13, 60, 16, 72, 30, 76, 46, 72, 63, 69, 46, 60, 32, 48, 22).Hard(hair, 1, 2, 1, 40, 14, 52, 17, 62, 28, 65, 40, 62, 52, 58, 38, 50, 28);
        b.Bend(hair.Light, 50, 16, 64, 24, 73, 40, 73, 54).Bend(hair.Hi, 56, 13, 70, 22, 78, 36).Bend(hair.Light, 48, 18, 58, 28, 62, 42);
        // the heart on the scarf and its chain
        b.Hard(Silver, 1, 1, 1, 27, 84, 31, 82, 34, 85, 37, 82, 41, 84, 41, 89, 34, 96, 27, 89).Flat(Rgba.Hex("C048B0"), 29, 85, 31, 84, 34, 87, 37, 84, 39, 85, 39, 88, 34, 93, 29, 88).Dots(White, 31, 86, 30, 87); for (int i = 0; i < 9; i++) b.Dots(i % 2 == 0 ? Moon : Slate, 42 + i * 2, 88 + (int)(Math.Sin(i / 8.0 * Math.PI) * 5));
        return b.Done(Rgba.Hex("B0A0F0"));
    }
}
