using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum CrowEye { Tired, Shut, Wide }

/// <summary>Colors and rigid parts of Kurt Crowbain: wet concrete, moss, denim, torn flannel and rust. Nothing on him is new or bright.</summary>
public static class CrowLook
{
    public static readonly Rgba Ink = Rgba.Hex("0B0C0A"), Soot = Rgba.Hex("14130F"), Wet = Rgba.Hex("23282A"), Concrete = Rgba.Hex("4A5150"), Fog = Rgba.Hex("8C9690"), Moss = Rgba.Hex("5E6B3A"), Tube = Rgba.Hex("C9D69A"), Rust = Rgba.Hex("B4602D"), Straw = Rgba.Hex("C98A4B"), Bone = Rgba.Hex("E4DCC4");
    public static readonly Ramp Skin = Ramp.Of("2A1618", "74433F", "A8705F", "CC9A82", "E6C2A8");
    public static readonly Ramp SkinFar = Ramp.Of("1E1012", "4E2E2E", "744A42", "946456", "B08472");
    public static readonly Ramp Hair = Ramp.Of("2A190C", "74502A", "B07C42", "D6A863", "F2DCA0");
    public static readonly Ramp Beak = Ramp.Of("1E1A14", "6A5E48", "A89A7A", "D6CBAC", "F2ECD8");
    public static readonly Ramp Ruff = Ramp.Of("24221C", "7C7868", "B4AD96", "DAD2BA", "F2ECDA");
    public static readonly Ramp Wool = Ramp.Of("14180D", "333C20", "56643A", "7B8850", "A6B074");
    public static readonly Ramp WoolFar = Ramp.Of("0E110A", "20271A", "38422A", "4E5B38", "66744A");
    public static readonly Ramp Shirt = Ramp.Of("2A2A24", "80806F", "AEAC98", "CFCBB6", "E8E2CC");
    public static readonly Ramp Denim = Ramp.Of("0E161D", "24384A", "3E5568", "5F7E90", "94B0B8");
    public static readonly Ramp DenimFar = Ramp.Of("0A1016", "182632", "2A3C4C", "3E5568", "56707F");
    public static readonly Ramp Red = Ramp.Of("1C0A09", "4A1A18", "7E2F2A", "A44A3A", "C87458");
    public static readonly Ramp Iron = Ramp.Of("1A0E08", "5E2E18", "9A4E26", "C8743A", "E8A868");
    public static readonly Ramp Steel = Ramp.Of("14181A", "4A5150", "7E8883", "B4BCB0", "E4E2D0");
    public static readonly Ramp Claw = Ramp.Of("16130E", "554A3A", "857A62", "B0A486", "D8CEB0");
    public static readonly Ramp ClawFar = Ramp.Of("100E0A", "38322A", "5A5244", "787060", "948A74");
    /// <summary>Flight feathers: soot on top, silver under the arm. Open wings are much paler than closed ones.</summary>
    public static readonly Ramp Wing = Ramp.Of("0B0C0A", "1E211E", "343A37", "566059", "87928A");
    public static readonly Ramp WingFar = Ramp.Of("0A0B09", "171A18", "272C2A", "3C4441", "566059");
    public static readonly Ramp Plate = Ramp.Of("170C07", "4A2616", "7E4122", "AC5E2E", "D89458");
    public static readonly Ramp Silver = Ramp.Of("14181A", "555F5C", "87928A", "B2BAAC", "D8DAC8");

    static readonly Pt NeckAt = new(12, 23);
    static readonly Stamp[,] heads = Heads();
    public static Stamp Head(CrowEye e, double jaw) => heads[(int)e, Math.Clamp((int)Math.Round(jaw), 0, 3)];
    static Stamp[,] Heads() { var o = new Stamp[3, 4]; for (int e = 0; e < 3; e++) for (int j = 0; j < 4; j++) o[e, j] = MakeHead((CrowEye)e, j); return o; }

    // Skull, long hooked beak, sunken eye. Jaw 0 shut, 1 mumble, 2 shout, 3 scream.
    static Stamp MakeHead(CrowEye eye, int jaw)
    {
        var f = new Fig(48, 48); Pt hinge = new(20, 23); double open = new[] { 0, 11.0, 27, 44 }[jaw], up = new[] { 0, -2.0, -7, -13 }[jaw];
        Pt L(double x, double y) => hinge + (new Pt(x, y) - hinge).Rotate(open); Pt B(double x, double y) => hinge + (new Pt(x, y) - hinge).Rotate(up);
        if (jaw > 0) f.Add(Mat.Skin, Ink, t => { t.Shape(new[] { new Pt(19, 21), B(33, 22.5), L(29, 24), new Pt(19, 26) }); t.Paint(new[] { new Pt(0, 0), new(48, 0), new(48, 48), new(0, 48) }, Rgba.Hex("3A1214")); if (jaw > 1) t.Stroke(Rgba.Hex("9A4440"), new Pt(20, 24), L(27, 23.5)); });
        f.Add(Mat.Gold, Ink, t => t.Shape(new[] { L(19, 23), L(31, 23.6), L(32.5, 25), L(29, 27), L(19, 27.5) }).Form(Beak, 0, 1));
        f.Add(Mat.Fur, Skin.Line, t =>
        {
            t.Shape(new[] { new Pt(8, 25), new(6.5, 19), new(8.5, 12.5), new(14, 9.5), new(20, 10), new(24, 13.5), new(25, 19), new(23, 24.5), new(18, 28), new(11, 28) }, true).Form(Skin, 2, 2, 1);
            t.Stroke(Skin.Dark, new Pt(12, 25), new Pt(16, 26), new Pt(20, 24.5)); t.Stroke(Skin.Dark, new Pt(9, 21), new Pt(11, 24)); t.Stroke(Skin.Light, new Pt(13, 23.5), new Pt(17, 24));
        });
        // beak: heavy, hooked, pale at the hook
        f.Add(Mat.Gold, Ink, t =>
        {
            t.Shape(new[] { B(21.5, 14.5), B(26, 12.5), B(32, 13), B(37, 16), B(39.8, 21), B(39.5, 28), B(37.6, 29.4), B(36, 24.6), B(33, 22.6), B(27, 23), B(21.5, 22.5) }).Form(Beak, 1, 2, 1);
            t.Stroke(Beak.Dark, B(24, 21), B(33, 20.8), B(36, 22)); t.C.Rect((int)B(28, 16.4).X, (int)B(28, 16.4).Y, 3, 1, Ink); t.Dot(B(27, 17.4), Beak.Dark);
        });
        // eye
        int ex = 18, ey = 16;
        f.C.Rect(ex - 1, ey - 1, 6, 5, Skin.Dark); f.C.Rect(ex, ey - 2, 4, 1, Skin.Dark); f.C.Rect(ex, ey + 4, 4, 1, Rgba.Hex("8C5850"));
        if (eye == CrowEye.Tired) { f.C.Rect(ex - 1, ey, 6, 1, Skin.Line); f.C.Rect(ex, ey + 1, 5, 2, Bone); f.C.Rect(ex + 2, ey + 1, 2, 2, Rgba.Hex("4E7A5E")); f.C.Set(ex + 3, ey + 1, Ink); f.C.Set(ex, ey + 2, Fog); }
        else if (eye == CrowEye.Shut) { f.C.Rect(ex, ey + 2, 4, 1, Ink); f.C.Set(ex - 1, ey + 1, Ink); f.C.Set(ex + 4, ey + 1, Ink); }
        else { f.C.Rect(ex - 1, ey - 1, 6, 5, Bone); f.C.Rect(ex - 1, ey - 2, 6, 1, Ink); f.C.Rect(ex + 2, ey + 1, 2, 2, Ink); f.C.Set(ex - 1, ey - 1, Skin.Dark); f.C.Set(ex - 1, ey + 3, Skin.Dark); f.C.Set(ex + 4, ey + 3, Skin.Dark); }
        return new Stamp(NeckAt, f.C);
    }

    /// <summary>The guitar-blade along +X: rusted body left as guard and pommel, chipped blade right where the neck was, strings still on. Origin is the grip.</summary>
    public const double Tip = 66, Butt = -25;
    public static readonly Stamp Sword = MakeSword();
    static Stamp MakeSword()
    {
        const double X = 30, M = 18; Pt P(double x, double y) => new(X + x, M + y);
        var f = new Fig(100, 36);
        // tuning pegs, one is missing
        f.Add(Mat.Gold, Ink, t => { foreach (var (x, s) in new[] { (46, -1), (52, -1), (43, 1), (55, 1) }) { t.C.Rect((int)(X + x), (int)M + (s < 0 ? -7 : 5), 3, 3, Beak.Mid); t.C.Set((int)(X + x), (int)M + (s < 0 ? -7 : 5), Beak.Hi); } });
        // blade
        f.Add(Mat.Metal, Ink, t =>
        {
            t.Shape(new[] { P(0, -4), P(12, -4.4), P(13.5, -3), P(15, -4.4), P(33, -4.6), P(34.5, -3.2), P(36, -4.6), P(56, -4.2), P(66, 1.6), P(58, 4), P(45, 4.4), P(43.5, 2.4), P(41, 4.4), P(27, 4.4), P(25.6, 3), P(24, 4.4), P(0, 4) }).Form(Steel, 1, 1);
            t.Stroke(Steel.Hi, P(2, 3), P(24, 3.4), P(41, 3.4), P(58, 3), P(65, 1.6));
            foreach (var (x, y, w) in new[] { (6, -4, 4), (18, 1, 3), (22, -4, 5), (31, 2, 4), (38, -4, 3), (49, 1, 5), (12, 2, 2), (55, -3, 2) }) { t.Stroke(Iron.Mid, P(x, y), P(x + w, y)); t.Stroke(Iron.Dark, P(x + 1, y + 1), P(x + w - 1, y + 1)); }
            for (int x = 5; x < 48; x += 6) t.Stroke(Steel.Dark, P(x, -3), P(x, 2.6)); // frets
            t.Stroke(Bone, P(-2, -1.4), P(54, -1.4)); t.Stroke(Shirt.Dark, P(-2, 1), P(51, 1));
        });
        f.Add(Mat.Fx, Rgba.Clear, t => { t.Free(Bone, P(51, 1), P(54, 5), P(58, 6), P(60, 9)); }); // broken string
        // body: offset waist, one long horn, bare rust where the paint is gone
        f.Add(Mat.Leather, Ink, t =>
        {
            t.Shape(new[] { P(-25, 0), P(-24, -8), P(-17, -11), P(-11, -8.6), P(-7, -8), P(1, -12.5), P(5, -10.5), P(1, -5), P(3, 0), P(1, 5), P(7, 9.5), P(4, 12.5), P(-4, 10.5), P(-9, 9), P(-15, 12.5), P(-22, 9.5) }, true).Form(Iron, 2, 2, 1);
            t.Paint(new[] { P(-23, -3), P(-19, -9), P(-15, -8), P(-20, 0) }, Iron.Light); t.Paint(new[] { P(-13, 8), P(-17, 11), P(-21, 6), P(-17, 5) }, Iron.Dark); t.Paint(new[] { P(-2, -10), P(3, -11), P(0, -7) }, Steel.Mid);
            t.Paint(new[] { P(-14, 2), P(2, 2), P(3, 8), P(-4, 8), P(-12, 7) }, Shirt.Mid); t.Stroke(Shirt.Dark, P(-8, 3), P(-5, 8)); // cracked guard plate
            foreach (int x in new[] { -13, -6 }) { t.C.Rect((int)(X + x), (int)M - 4, 3, 8, Ink); t.Stroke(Steel.Light, P(x + 1, -3), P(x + 1, 3)); }
            t.C.Rect((int)X - 20, (int)M - 3, 3, 6, Steel.Dark); t.C.Rect((int)X - 19, (int)M - 3, 1, 6, Steel.Light); t.Stroke(Bone, P(-19, -1.4), P(0, -1.4)); t.Stroke(Shirt.Dark, P(-19, 1), P(0, 1)); t.Dot(P(-15, 8), Bone); t.Dot(P(-11, 8.6), Bone);
        });
        return new Stamp(new(X, M), f.C);
    }
}
