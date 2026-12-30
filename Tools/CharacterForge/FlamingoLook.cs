using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum PopEye { Cool, Shut, Wide, Dizzy, Wink, Up }
public enum PopView { Side, Front, Back }

/// <summary>Electro Pop Flamingo's colors and the drawings that must be exact: her head, her tiara, her star.</summary>
public static class FlamingoLook
{
    public static readonly Rgba Hot = Rgba.Hex("FF1493"), Pink = Rgba.Hex("FF69BA"), Blush = Rgba.Hex("FFB6E8"), Purple = Rgba.Hex("A020F0"), Blue = Rgba.Hex("00BFFF"), Aqua = Rgba.Hex("00FFFF"), GoldC = Rgba.Hex("FFD700"), White = Rgba.Hex("FFFFFF"),
        Black = Rgba.Hex("1A1A1A"), Coal = Rgba.Hex("2B2B2B"), Ink = Rgba.Hex("1C0A24"), Wine = Rgba.Hex("7A0E50"), Night = Rgba.Hex("120C30"), Deep = Rgba.Hex("1E1650");
    public static readonly Ramp Skin = Ramp.Of("5A0A40", "C23486", "F25CAC", "FF92CE", "FFD0EE");
    public static readonly Ramp SkinFar = Ramp.Of("4A0838", "94246E", "C8408E", "E86CB0", "FF9CD4");
    public static readonly Ramp Plume = Ramp.Of("5C0844", "C01078", "FF2C9C", "FF74C0", "FFC4EC");
    public static readonly Ramp PlumeB = Ramp.Of("5C0844", "A41488", "E038B8", "FF7CDC", "FFC8F4");
    public static readonly Ramp PlumeFar = Ramp.Of("42083E", "86106C", "BC2090", "E044AC", "FF80CC");
    public static readonly Ramp Tip = Ramp.Of("3A0850", "6C16A8", "A030E8", "C868FF", "ECB8FF");
    public static readonly Ramp Crest = Ramp.Of("5A0638", "C40A70", "FF1E94", "FF6CB8", "FFC0E8");
    public static readonly Ramp Jacket = Ramp.Of("3A2038", "B49CC8", "EEE2F4", "FFFFFF", "FFFFFF");
    public static readonly Ramp JacketFar = Ramp.Of("2E1830", "8E78A8", "C4B2D4", "E8DCF0", "FFFFFF");
    public static readonly Ramp Gold = Ramp.Of("4A2408", "B87414", "FFC81E", "FFE874", "FFFBD8");
    public static readonly Ramp Sequin = Ramp.Of("0C0812", "17121F", "2A2333", "463C54", "8E80A4");
    public static readonly Ramp Beak = Ramp.Of("3A1838", "D49AB8", "FFE0EC", "FFFFFF", "FFFFFF");
    public static readonly Ramp BeakTip = Ramp.Of("0C0812", "14101A", "241E2C", "5A5068", "B8B0C8");
    public static readonly Ramp Boot = Ramp.Of("3A2038", "B8A0CC", "F2E8F8", "FFFFFF", "FFFFFF");
    public static readonly Ramp BootFar = Ramp.Of("2E1830", "8A78A4", "BCACD0", "E4D8EE", "FFFFFF");

    /// <summary>Where the neck meets the head drawing, and the middle of the skull.</summary>
    public static readonly Pt NeckAt = new(14, 26), Skull = new(16.5, 18.5);
    static readonly Dictionary<(PopView, PopEye, bool, bool), Stamp> heads = (from v in Enum.GetValues<PopView>() from e in Enum.GetValues<PopEye>() from o in new[] { false, true } from s in new[] { false, true } select (v, e, o, s)).ToDictionary(k => k, k => new Stamp(NeckAt, MakeHead(k.v, k.e, k.o, k.s)));
    public static Stamp Head(PopView v, PopEye e, bool open, bool slipped) => heads[(v, e, open, slipped)];

    static PixelCanvas MakeHead(PopView v, PopEye e, bool open, bool slipped)
    {
        var g = new Fig(46, 40); var c = g.C; double s = v == PopView.Side ? 0 : -2.5; void Dot(double x, double y, Rgba k) => c.Set((int)Math.Floor(x), (int)Math.Floor(y), k);
        if (v == PopView.Side)
        {
            // lower beak first, then the skull, then the big hooked upper beak
            double d = open ? 3.4 : 0; g.Add(Mat.Metal, Beak.Line, t => t.Shape(new Pt[] { new(22, 21.4), new(29, 22 + d * .6), new(32.6, 25.4 + d), new(31, 27.6 + d), new(27, 26 + d), new(22, 24.6) }).Form(Beak, 0, 1)); if (open) c.Poly(new Pt[] { new(23, 21.6), new(31, 22), new(31, 24.6), new(24, 23) }, Wine);
            for (int y = 0; y < 40; y++) for (int x = 29; x < 46; x++) if (c.Get(x, y) == Beak.Mid || c.Get(x, y) == Beak.Dark) c.Set(x, y, BeakTip.Mid);
        }
        g.Add(Mat.Skin, Skin.Line, t => t.Shape(new Pt[] { new(9, 18), new(10.4, 13.4), new(15, 11), new(20.6, 11.6), new(24, 15), new(24.4, 20), new(21.4, 24.4), new(17, 26.4), new(12, 26.4), new(9.4, 23) }.Select(p => p + new Pt(s, 0)).ToArray(), true).Form(Skin, 2, 2, 1));
        if (v == PopView.Back) { Band(g, v, false); return c; }
        if (v == PopView.Side)
        {
            g.Add(Mat.Metal, Beak.Line, t => t.Shape(new Pt[] { new(21.6, 16.4), new(25, 14.8), new(30, 16), new(34.4, 19.4), new(36.6, 24), new(36, 29.4), new(34.2, 31.6), new(33, 27.6), new(30.6, 23.4), new(26, 22.2), new(22, 22.4) }).Form(Beak, 1, 1));
            for (int y = 0; y < 40; y++) for (int x = 0; x < 46; x++) { var k = c.Get(x, y); if ((k == Beak.Mid || k == Beak.Dark || k == Beak.Light) && x + y * .55 > 43.4) c.Set(x, y, x + y * .55 < 45 ? BeakTip.Light : k == Beak.Dark ? BeakTip.Dark : BeakTip.Mid); }
            Dot(34, 21, BeakTip.Hi); Dot(35, 23, BeakTip.Hi); Dot(27, 18, Wine); Dot(28, 18, Wine); if (!open) c.Line(new(22, 21), new(30, 22), Wine);
            Eye(c, 19.4, 18, e, 1); foreach (var (x, y) in new[] { (20, 23), (21, 23) }) Dot(x, y, Skin.Hi);
        }
        else
        {
            g.Add(Mat.Metal, Beak.Line, t => t.Shape(new Pt[] { new(10, 18.6), new(17.4, 18.6), new(18, 23), new(16, 30), new(13.8, 33), new(11.4, 30), new(9.4, 23) }).Form(Beak, 1, 1));
            for (int y = 25; y < 40; y++) for (int x = 0; x < 46; x++) { var k = c.Get(x, y); if (k == Beak.Mid || k == Beak.Dark || k == Beak.Light) c.Set(x, y, y == 25 ? BeakTip.Light : k == Beak.Light ? BeakTip.Light : BeakTip.Mid); } Dot(12, 21, Wine); Dot(15, 21, Wine);
            Eye(c, 9.4, 17, e, -1); Eye(c, 18.4, 17, e == PopEye.Wink ? PopEye.Cool : e, 1);
        }
        Band(g, v, slipped);
        if (v == PopView.Side) Ear(c, 11, 20); else { Ear(c, 6, 20); Ear(c, 21, 20); }
        return c;
    }
    // Gold star with a blue heart and a drop on a chain.
    static void Ear(PixelCanvas c, int x, int y) { foreach (var (a, b) in new[] { (0, -3), (0, -2), (0, 2), (-2, 0), (2, 0), (-3, 0), (3, 0), (-1, -1), (1, -1), (-1, 1), (1, 1), (0, -1), (0, 1), (-1, 0), (1, 0) }) c.Set(x + a, y + b, Math.Abs(a) + Math.Abs(b) > 2 ? Gold.Dark : Gold.Light); c.Set(x, y, Blue); c.Set(x, y + 1, Aqua); c.Set(x, y + 3, Gold.Dark); c.Set(x, y + 4, Gold.Mid); c.Set(x, y + 5, Gold.Mid); c.Set(x, y + 6, Gold.Light); }
    static void Band(Fig g, PopView v, bool slipped)
    {
        if (v == PopView.Back) { g.C.Line(new(6.5, 17), new(13, 14.6), Gold.Mid); g.C.Line(new(13, 14.6), new(21.5, 17), Gold.Mid); g.C.Line(new(6.5, 18), new(13, 15.6), Gold.Dark); g.C.Line(new(13, 15.6), new(21.5, 18), Gold.Dark); return; }
        double s = v == PopView.Side ? 0 : -2.5; var a = slipped ? new Pt[] { new(8.4, 12.4), new(13, 12), new(18.4, 14), new(23, 18.6) } : v == PopView.Side ? new Pt[] { new(9, 16.4), new(13, 13), new(18, 12), new(23.4, 13.8) } : new Pt[] { new(9 + s, 14.6), new(13 + s, 12.6), new(20 + s, 12.6), new(24.4 + s, 14.6) };
        var q = Curve(a, 8); for (int i = 0; i + 1 < q.Count; i++) { g.C.Line(q[i] + new Pt(0, 1), q[i + 1] + new Pt(0, 1), Gold.Dark); g.C.Line(q[i], q[i + 1], i % 5 == 2 ? Gold.Hi : Gold.Mid); }
        Pt m = slipped ? new(20.4, 15) : v == PopView.Side ? new(22, 12) : new(14, 11.4); var st = Star5(m, slipped ? 5 : 4.4, slipped ? 30 : 4); g.Add(Mat.Gold, Gold.Line, t => t.Shape(st).Form(Gold, 1, 1)); g.C.Set((int)m.X, (int)m.Y, Aqua); g.C.Set((int)m.X, (int)m.Y - 1, White);
    }
    static void Eye(PixelCanvas c, double x, double y, PopEye e, int side)
    {
        void D(double a, double b, Rgba k) => c.Set((int)Math.Floor(x + a * side), (int)Math.Floor(y + b), k); Rgba shade = Rgba.Hex("2E7CFF");
        // blue shadow from the lid out to the temple
        foreach (var (a, b) in new[] { (-4, -2), (-3, -2), (-3, -3), (-2, -3), (-1, -3), (0, -3), (1, -3), (2, -2) }) D(a, b, b == -3 ? Blue : shade); D(-1, -4, Blush); D(0, -4, Blush);
        if (e == PopEye.Shut) { foreach (var (a, b) in new[] { (-4, -1), (-3, 0), (-2, 1), (-1, 1), (0, 1), (1, 1), (2, 0) }) { D(a, b, Ink); if (a is > -4 and < 2) D(a, b - 1, shade); } D(-2, 2, Ink); D(0, 2, Ink); return; }
        for (int a = -3; a <= 2; a++) { D(a, -1, Ink); D(a, 0, White); D(a, 1, a is -3 or 2 ? Ink : White); } D(-4, -1, Ink); D(-5, -2, Ink); D(3, 0, Ink); D(-4, 0, Ink); for (int a = -2; a <= 1; a++) D(a, 2, Ink);
        if (e == PopEye.Dizzy) { foreach (var (a, b) in new[] { (-2, -1), (-1, 0), (0, 1), (1, 2), (1, -1), (0, 0), (-1, 1), (-2, 2) }) D(a, b, Ink); return; }
        if (e == PopEye.Wide) { for (int a = -2; a <= 1; a++) D(a, -1, White); for (int a = -2; a <= 1; a++) D(a, -2, Ink); D(0, 0, Blue); D(0, 1, Ink); return; }
        int up = e == PopEye.Up ? -1 : 0; D(-1, 0, Blue); D(0, 0, Ink); D(1, 0, Blue); D(-1, 1 + up, Aqua); D(0, 1 + up, up < 0 ? Ink : Blue); D(-2, 0, White);
    }

    public static Pt[] Star5(Pt c, double r, double rot = 0, double inner = .45) => Enumerable.Range(0, 10).Select(i => c + Dir(-90 + rot + i * 36, i % 2 == 0 ? r : r * inner)).ToArray();
}
