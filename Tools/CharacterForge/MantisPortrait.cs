using ForgeCore;
using static CharacterForge.MantisLook;
namespace CharacterForge;

/// <summary>Mainstream Mantis for dialogue, health bar and boss choice: the smile of a man who already owns it.</summary>
public static partial class Portraits
{
    internal static PixelCanvas MantisBust(bool torn)
    {
        var b = new Bust(); Rgba line = Skin.Line; void Record(double x, double y, double r, double sheen, bool broken = false) => b.F.Add(Mat.Gold, MantisLook.Gold.Line, t => { t.C.Ellipse(new(x, y), r, r, (u, v) => MantisLook.Disc(u, v, r, sheen, MantisLook.Gold, DarkGreen)); if (broken) t.Cut(new[] { new Pt(x + 1, y - 3), new Pt(x + 7, y - 7), new Pt(x + 5, y - 12), new Pt(x + 11, y - 24), new Pt(x + 28, y - 14), new Pt(x + 24, y + 2), new Pt(x + 10, y - 1) }); });
        if (torn)
        {
            // two wings stand up behind him
            b.Hard(Skin, 2, 3, 1, 22, 78, 3, 52, 0, 26, 6, 4, 14, 22, 24, 46, 32, 70).Line(Shell.Mid, 26, 72, 12, 40, 6, 12).Line(Skin.Dark, 16, 48, 4, 38).Line(Skin.Dark, 21, 58, 8, 54).Line(Skin.Dark, 12, 36, 14, 26); b.Hard(SkinFar, 2, 3, 1, 70, 74, 86, 50, 95, 24, 95, 54, 88, 70, 76, 80).Line(Shell.Mid, 74, 72, 90, 40).Line(SkinFar.Dark, 82, 58, 94, 50);
        }
        // antennae, combed back
        if (torn) b.Tube(Shell, new[] { 1.8, 1.4, 1, .5 }, 1, 0, 40, 24, 32, 12, 24, 5, 15, 1).Tube(Shell, new[] { 1.8, 1.4, 1, .5 }, 1, 0, 58, 24, 66, 12, 76, 6, 86, 8); else b.Tube(Shell, new[] { 1.8, 1.6, 1.2, .6 }, 1, 0, 40, 22, 28, 12, 14, 9, 2, 13).Tube(Shell, new[] { 1.8, 1.6, 1.2, .6 }, 1, 0, 58, 21, 44, 9, 30, 4, 14, 1);
        // neck and chest
        b.Hard(Skin, 2, 4, 0, 42, 62, 57, 62, 58, 80, 60, 97, 38, 97, 41, 80).Line(Skin.Dark, 43, 76, 56, 77);
        if (!torn)
        {
            b.Hard(Suit, 3, 4, 1, 2, 97, 6, 84, 24, 76, 40, 78, 50, 97).Hard(Suit, 2, 4, 1, 50, 97, 60, 78, 74, 76, 90, 84, 95, 97); b.Flat(Glass, 40, 78, 60, 78, 56, 97, 45, 97); b.Hard(MantisLook.Gold, 1, 2, 1, 47, 82, 53, 82, 55, 88, 52.6, 97, 47, 97, 45.6, 88).Line(MantisLook.Gold.Dark, 47, 86, 53, 86);
            // collar and lapels like plates of armor
            b.Hard(Suit, 2, 3, 1, 40, 74, 34, 68, 27, 78, 30, 84, 46, 97, 44, 84).Line(GoldC, 34, 69, 28, 78, 31, 84, 45, 96); b.Hard(Suit, 2, 3, 1, 60, 74, 66, 69, 72, 78, 69, 85, 54, 97, 56, 84).Line(GoldC, 66, 70, 71, 78, 68, 85, 55, 96); Record(15, 82, 14.5, -120); Record(83, 83, 12.5, -120); b.Line(GoldC, 22, 95, 38, 94).Line(GoldC, 62, 94, 76, 95);
        }
        else { b.Hard(Suit, 2, 4, 1, 14, 97, 20, 82, 34, 76, 42, 82, 36, 87, 42, 92, 34, 97).Line(GoldC, 41, 83, 37, 87, 41, 92); b.Hard(Suit, 1, 4, 1, 62, 80, 72, 80, 82, 90, 76, 97, 68, 92, 66, 97, 60, 92); Record(17, 82, 14.5, -120, true); }
        // jaws, then the triangle
        if (torn) b.Hard(SkinFar, 1, 2, 0, 43, 70, 57, 70, 55, 82, 46, 83).Flat(Rgba.Hex("7A2038"), 45, 71, 55, 71, 53.6, 78, 47, 78).Line(White, 45, 72, 46, 75).Line(White, 54, 72, 53.6, 75); else b.Hard(SkinFar, 1, 1, 0, 45, 70, 55, 70, 53, 78, 47, 78);
        b.Hard(Skin, 3, 5, 2, 9, 34, 10, 25, 17, 20, 30, 22, 42, 24, 56, 24, 70, 21, 83, 18, 90, 23, 91, 33, 84, 45, 70, 56, 60, 66, 55, 75, 45, 75, 40, 66, 30, 57, 15, 46);
        b.Line(Skin.Light, 49, 52, 49, 62).Line(Skin.Hi, 48, 53, 48, 58).Line(Skin.Dark, 38, 60, 44, 70).Line(Skin.Dark, 62, 58, 56, 69).Line(Skin.Light, 20, 23, 34, 25, 48, 26).Dots(line, 46, 66, 53, 66); foreach (var (x, y) in new[] { (44, 29), (52, 28), (48, 31) }) b.Dots(Skin.Light, x, y, x + 1, y);
        // the smile: one corner only
        if (torn) b.Flat(line, 37, 57, 48, 60, 62, 55, 57, 65, 53, 71, 46, 71, 42, 65).Flat(Rgba.Hex("7A2038"), 40, 60, 48, 62, 59, 58, 55, 65, 52, 69, 47, 69, 43, 65).Flat(White, 40, 59, 45, 61, 43, 65).Flat(White, 59, 58, 53, 61, 56, 65); else b.Line(line, 42, 60, 47, 63, 53, 63, 58, 60, 62, 54).Line(Skin.Dark, 48, 65, 53, 65).Dots(line, 63, 54);
        if (torn)
        {
            // one glass is gone: a big eye with the false pupil that follows you
            b.Spot(line, 24, 36, 14, 12.4).Spot(Rgba.Hex("D8E85A"), 24, 36, 12.6, 11).Spot(Rgba.Hex("F6FF9C"), 25, 37.6, 9.4, 7.8); foreach (var (x, y) in new[] { (15, 32), (18, 28), (23, 27), (28, 28), (14, 37), (16, 42), (33, 32), (21, 45), (28, 45) }) b.Dots(Rgba.Hex("A8C040"), x, y, x + 1, y, x, y + 1); b.Spot(Ink, 27, 37, 3, 4).Dots(White, 25, 34, 26, 34, 25, 35).Dots(Rgba.Hex("D8E85A"), 29, 40, 30, 40);
            b.Line(MantisLook.Gold.Dark, 9, 32, 12, 44, 17, 47).Flat(Glass, 9, 28, 16, 28, 11, 38).Flat(Glass, 33, 29, 41, 29, 40, 42, 36, 36); b.Line(Skin.Dark, 12, 22, 34, 26);
        }
        else Pane(b, 8, 28, 42, 29, 42, 40, 36, 49, 22, 48, 11, 41);
        Pane(b, 55, 29, 91, 26, 90, 38, 81, 47, 66, 48, 57, 41); if (torn) b.Line(Pearl, 62, 30, 70, 37, 67, 47).Line(Pearl, 70, 37, 80, 33, 88, 37).Line(White, 70, 37, 76, 45);
        b.Hard(MantisLook.Gold, 1, 1, 1, 7, 26, 42, 27, 48, 28.6, 55, 27, 92, 24, 92, 28, 56, 31, 48, 32, 42, 31, 7, 30); b.Line(MantisLook.Gold.Hi, 12, 27, 38, 28).Line(MantisLook.Gold.Hi, 60, 28, 84, 26);
        if (!torn) { foreach (var (x, y) in new[] { (17, 34), (70, 33) }) b.Line(White, x - 3, y, x + 3, y).Line(White, x, y - 3, x, y + 3); }
        // a folded claw in front: he has just straightened his tie
        if (!torn) b.Tube(Blade, new[] { 2.4, 3.4, 2.8, .6 }, 1, 2, 72, 97, 80, 84, 78, 70, 68, 60).Line(Skin.Hi, 79, 88, 82, 80, 79, 71).Flat(GoldC, 74, 65, 77, 68, 73, 66, 67, 59).Flat(MantisLook.Gold.Light, 72, 63, 75, 66, 70, 62); else b.Tube(Blade, new[] { 3, 4, 3.2, .6 }, 1, 2, 66, 97, 78, 86, 86, 70, 82, 52).Line(Skin.Hi, 74, 92, 84, 80, 87, 69).Flat(GoldC, 84, 60, 87, 64, 84, 60, 81, 51).Flat(MantisLook.Gold.Light, 83, 57, 86, 60, 82, 52);
        return b.Done(Rgba.Hex("D4FF98"));
    }
    static void Pane(Bust b, params double[] v)
    {
        b.Hard(Dark, 1, 1, 0, v); double x0 = v[0]; b.Line(Rgba.Hex("6E7898"), x0 + 9, 45, x0 + 20, 33).Line(Rgba.Hex("6E7898"), x0 + 10, 45, x0 + 21, 33).Line(Rgba.Hex("454C66"), x0 + 14, 46, x0 + 25, 34);
    }
    public static void SaveMantis(string art, string prev)
    {
        var o = new PixelCanvas(296, 100); int x = 0; foreach (var (name, c) in new[] { ("mainstream_mantis", MantisBust(false)), ("mainstream_mantis_true", MantisBust(true)), ("", OwlBust()) }) { if (name != "") c.SavePng(Path.Combine(art, "Portraits", name + ".png")); var t = new PixelCanvas(98, 100); t.Fill(x % 2 == 0 ? Stage : StageB); t.Blit(c, 1, 2); o.Blit(t, x++ * 98, 0); } o.Upscale(5).SavePng(Path.Combine(prev, "mantis_portraits_5x.png")); o.SavePng(Path.Combine(prev, "mantis_portraits_1x.png"));
    }
}
