using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum DubEye { Proud, Shut, Wide }

/// <summary>Colors and rigid parts of Bass Peacock: iridescent emerald, teal and violet on blue-black, gold trim, small round lights. Everything about him is round.</summary>
public static class DubLook
{
    public static readonly Rgba Night = Rgba.Hex("0D0B1E"), Ink = Rgba.Hex("0A0818"), Plum = Rgba.Hex("2A1846"), Violet = Rgba.Hex("6B35C9"), Ultra = Rgba.Hex("A45CFF"), Peacock = Rgba.Hex("0E7C86"), Emerald = Rgba.Hex("1FC98B"), Aqua = Rgba.Hex("4FE8E0"), GoldC = Rgba.Hex("F2B63C"), GoldD = Rgba.Hex("A8682A"), Pearl = Rgba.Hex("F3ECFF"), Lilac = Rgba.Hex("B9A8E8");
    public static readonly Ramp Body = Ramp.Of("071B30", "0B3F66", "0F6E96", "1FA6BE", "7CF0E6");
    public static readonly Ramp Breast = Ramp.Of("07222E", "0A5260", "12848E", "2FC0B4", "A6F6DC");
    public static readonly Ramp Robe = Ramp.Of("180B36", "41208A", "6B35C9", "8F55EE", "C79BFF");
    public static readonly Ramp RobeFar = Ramp.Of("120828", "2C1660", "45248A", "5E36B0", "8458D8");
    public static readonly Ramp Hakama = Ramp.Of("0A0719", "1E1440", "332362", "4E3A8C", "7A62C0");
    public static readonly Ramp HakamaFar = Ramp.Of("080614", "160F30", "251A4A", "38296A", "54429A");
    public static readonly Ramp Gold = Ramp.Of("2E1608", "A8682A", "F2B63C", "FFDC7A", "FFF6CC");
    public static readonly Ramp Claw = Ramp.Of("16102C", "5E5480", "9A8EC0", "CFC4EA", "F3ECFF");
    public static readonly Ramp ClawFar = Ramp.Of("100B22", "40385E", "6A608E", "9488B8", "B9A8E8");
    /// <summary>Mirror: hard steps between night violet and pearl.</summary>
    public static readonly Ramp Mirror = Ramp.Of("150E30", "5E54A8", "B4ACE2", "EEE8FF", "FFFFFF");
    public static readonly Ramp MirrorFar = Ramp.Of("110A26", "443A80", "8A80C4", "C0B8EA", "D8CEF6");
    public static readonly Ramp Beak = Ramp.Of("1C1636", "7A709E", "BDB4D8", "E9E2F8", "FFFFFF");
    public static readonly Ramp FeatherGreen = Ramp.Of("04201F", "0A5048", "138066", "1FC98B", "A8F58E");
    public static readonly Ramp FeatherTeal = Ramp.Of("051C2C", "0A4660", "0E7C86", "2CB4B4", "8CF4E4");
    public static readonly Ramp FeatherViolet = Ramp.Of("140A2E", "3A1E7C", "5E32B4", "8C54E6", "CFA4FF");

    public static readonly Pt NeckAt = new(13, 27);
    static readonly Stamp[] heads = Heads();
    /// <summary>jaw 0 shut, 1 speaking, 2 singing. The visor sits on the ridge above the beak, or has fallen over the eye.</summary>
    public static Stamp Head(DubEye e, double jaw, bool fallen) => heads[(int)e * 6 + Math.Clamp((int)Math.Round(jaw), 0, 2) * 2 + (fallen ? 1 : 0)];
    static Stamp[] Heads() { var o = new Stamp[18]; for (int e = 0; e < 3; e++) for (int j = 0; j < 3; j++) for (int v = 0; v < 2; v++) o[e * 6 + j * 2 + v] = MakeHead((DubEye)e, j, v == 1); return o; }

    static Stamp MakeHead(DubEye eye, int jaw, bool fallen)
    {
        var f = new Fig(44, 40); Pt hinge = new(21, 21); double open = new[] { 0, 14.0, 32 }[jaw], up = new[] { 0, -3.0, -9 }[jaw];
        Pt L(double x, double y) => hinge + (new Pt(x, y) - hinge).Rotate(open); Pt B(double x, double y) => hinge + (new Pt(x, y) - hinge).Rotate(up);
        if (jaw > 0) f.Add(Mat.Skin, Ink, t => { t.Shape(new[] { new Pt(20, 19), B(31, 20.5), L(28, 22), new Pt(20, 24) }); t.Paint(new[] { new Pt(0, 0), new(44, 0), new(44, 40), new(0, 40) }, Rgba.Hex("4A1550")); });
        f.Add(Mat.Metal, Ink, t => t.Shape(new[] { L(20, 21), L(30, 21.6), L(31, 22.6), L(27, 24.4), L(20, 24.6) }).Form(Beak, 0, 1));
        // skull: small, round, very upright
        f.Add(Mat.Fur, Body.Line, t =>
        {
            t.Shape(new[] { new Pt(7, 26), new(6.5, 18), new(8.5, 12), new(14, 9), new(20, 10), new(24, 14.5), new(24, 20), new(21, 25), new(17.5, 28.5), new(9, 29.5) }, true).Form(Body, 2, 2, 1);
        });
        // pearl mask with a painted tail, like stage make-up
        f.Add(Mat.Skin, Rgba.Clear, t => { t.Shape(new[] { new Pt(24, 14), new(24, 21.5), new(20, 24), new(15.5, 23), new(10, 19.5), new(14.5, 19.5), new(15, 15), new(19, 13.4) }); t.Form(Ramp.Of("2A2A4A", "B9A8E8", "E4DCFA", "FFFFFF", "FFFFFF"), 0, 1); });
        // beak
        f.Add(Mat.Metal, Ink, t =>
        {
            t.Shape(new[] { B(22.5, 14.5), B(26, 14.6), B(31, 17), B(35, 20.8), B(35.4, 23.4), B(33, 22.2), B(28, 21.4), B(22.5, 21.4) }).Form(Beak, 1, 1, 1); t.Stroke(Beak.Dark, B(23, 20.4), B(31, 20.4)); t.Dot(B(26.5, 17.6), Ink); t.Dot(B(27.5, 17.6), Ink);
        });
        // eye: heavy lid, long lash, he looks down at you
        int ex = 17, ey = 16;
        if (eye == DubEye.Proud) { f.C.Rect(ex - 1, ey, 6, 1, Ink); f.C.Rect(ex - 1, ey - 1, 5, 1, Robe.Mid); f.C.Rect(ex, ey + 1, 5, 2, Rgba.Hex("FFFFFF")); f.C.Rect(ex + 2, ey + 1, 2, 2, GoldC); f.C.Set(ex + 3, ey + 1, Ink); f.C.Set(ex - 2, ey - 1, Ink); f.C.Set(ex - 3, ey - 2, Ink); f.C.Rect(ex, ey + 3, 4, 1, Lilac); }
        else if (eye == DubEye.Shut) { f.C.Rect(ex - 1, ey, 6, 2, Robe.Mid); f.C.Rect(ex - 1, ey + 2, 6, 1, Ink); f.C.Set(ex - 2, ey + 1, Ink); f.C.Set(ex - 3, ey, Ink); f.C.Set(ex + 1, ey + 3, Ink); f.C.Set(ex + 3, ey + 3, Ink); }
        else { f.C.Rect(ex - 1, ey - 2, 6, 6, Ink); f.C.Rect(ex, ey - 1, 4, 4, Rgba.Hex("FFFFFF")); f.C.Rect(ex + 2, ey, 1, 2, Ink); f.C.Set(ex - 2, ey - 2, Ink); }
        // small round-cornered mirror visor
        Pt V(double x, double y) => fallen ? new Pt(20, 17.6) + new Pt(x, y).Rotate(24) : new Pt(21.4, 10.6) + new Pt(x, y).Rotate(32);
        f.Add(Mat.Metal, Ink, t =>
        {
            t.Shape(new[] { V(-6.6, -2.2), V(5.4, -2.6), V(6.6, -1), V(6, 2), V(1, 2.6), V(-6, 2) }).Form(Mirror, 0, 1); t.Stroke(GoldC, V(-6, -2), V(6, -2)); t.Stroke(Aqua, V(-5, 1), V(1, 1)); t.Stroke(Ultra, V(1, 1), V(5, 1)); t.Stroke(Rgba.Hex("FFFFFF"), V(-2, -1), V(-3, 1));
        });
        f.Add(Mat.Metal, Rgba.Clear, t => t.Free(GoldC, V(-6.4, 0), new(8, fallen ? 14 : 13)));
        return new Stamp(NeckAt, f.C);
    }
}
