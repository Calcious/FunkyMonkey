using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum ManView { Side, Front, Back }
public enum ManSuit { Jacket, Vest, Torn }
public enum ManGlass { On, Glint, Askew, Broken }

/// <summary>Mainstream Mantis' colors and the drawings that must be exact: his triangle of a head and the gold record.</summary>
public static class MantisLook
{
    public static readonly Rgba Ivory = Rgba.Hex("FFF8E7"), Pearl = Rgba.Hex("E8E2D0"), GoldC = Rgba.Hex("FFC83D"), DeepGold = Rgba.Hex("B8862B"), Green = Rgba.Hex("7BC950"), DarkGreen = Rgba.Hex("2F5D33"), Glass = Rgba.Hex("15151C"), Champagne = Rgba.Hex("F5D9A0"),
        White = Rgba.Hex("FFFFFF"), Ink = Rgba.Hex("14120E"), Stage = Rgba.Hex("1C2233"), StageB = Rgba.Hex("262E42");
    public static readonly Ramp Suit = Ramp.Of("4A4436", "B7BBAA", "E8E2D0", "FFF8E7", "FFFFFF");
    public static readonly Ramp SuitFar = Ramp.Of("3A382E", "858C80", "B4B3A3", "D6D0BC", "F0E8D2");
    public static readonly Ramp Gold = Ramp.Of("4C300C", "B8862B", "FFC83D", "FFE488", "FFFBE0");
    public static readonly Ramp GoldFar = Ramp.Of("3A240A", "87601E", "C4942E", "E8BC50", "FFE488");
    public static readonly Ramp Skin = Ramp.Of("173A20", "3F8A3E", "7BC950", "AEE874", "E2FFAE");
    public static readonly Ramp SkinFar = Ramp.Of("12301C", "2F5D33", "4F9440", "78BC54", "AEE874");
    public static readonly Ramp Shell = Ramp.Of("10291A", "24492B", "2F5D33", "4F9440", "7BC950");
    public static readonly Ramp Dark = Ramp.Of("08080C", "0F0F15", "1E1E28", "3C3C4C", "8A8AA0");
    public static readonly Ramp Blade = Ramp.Of("173A20", "2F7A38", "7BC950", "D8F8A0", "FFFFFF");
    public static readonly Ramp Veil = Ramp.Of("6A4A1C", "C08E48", "EFCB88", "FFEEC4", "FFFFFF");
    public static readonly Ramp VeilFar = Ramp.Of("4C340F", "8E6830", "C09A5C", "DCBC80", "F5D9A0");

    /// <summary>The neck in the head drawing.</summary>
    public static readonly Pt NeckAt = new(16, 25);
    static readonly Dictionary<(ManView, ManGlass, bool), Stamp> heads = (from v in Enum.GetValues<ManView>() from e in Enum.GetValues<ManGlass>() from o in new[] { false, true } select (v, e, o)).ToDictionary(k => k, k => new Stamp(NeckAt, MakeHead(k.v, k.e, k.o)));
    public static Stamp Head(ManView v, ManGlass e, bool open) => heads[(v, e, open)];

    static PixelCanvas MakeHead(ManView v, ManGlass e, bool open)
    {
        var g = new Fig(46, 40); var c = g.C; Pt[] P(params double[] a) => Enumerable.Range(0, a.Length / 2).Select(i => new Pt(a[i * 2], a[i * 2 + 1])).ToArray();
        void L(double x, double y, double a, double b, Rgba k) => c.Line(new(x, y), new(a, b), k);
        if (v == ManView.Side)
        {
            // jaws, then the wedge of the face: wide at the eyes, a point at the chin
            if (open) g.Add(Mat.Skin, Skin.Line, t => t.Shape(P(21, 26, 27, 27, 26.4, 33, 23, 34)).Form(SkinFar, 1, 1)); else g.Add(Mat.Skin, Skin.Line, t => t.Shape(P(21, 27, 25.6, 27, 24.4, 32, 22.6, 32)).Form(SkinFar, 1, 0));
            g.Add(Mat.Skin, Skin.Line, t => { t.Shape(P(3, 11, 3.6, 6.6, 7, 4.8, 13, 5.2, 20, 5.8, 26, 5, 32, 3.8, 36, 4.8, 37, 9.6, 34, 15, 29.6, 21, 26, 29.6, 22.4, 29.6, 17, 23, 9, 18)).Form(Skin, 2, 2, 1); t.Stroke(Skin.Dark, new(18, 22), new(22, 26)); t.Stroke(Skin.Light, new(23, 20), new(25, 25)); });
            L(21, 25, 25, 25, Skin.Line); L(26, 24, 27, 23, Skin.Line); c.Set(28, 22, Skin.Line);
            if (open) { L(22, 26, 26, 26, Skin.Line); L(22, 27, 25, 27, Rgba.Hex("7A2038")); }
            Lens(c, e, P(3.6, 9.4, 19.4, 10.4, 19.6, 15, 16, 19.4, 9.6, 19, 4.4, 14.6), P(23, 10.2, 36, 8.4, 35.6, 13.6, 31.6, 18, 26.4, 17.8, 23, 14.4), new(11.4, 13), new(29.4, 12));
        }
        else if (v == ManView.Front)
        {
            g.Add(Mat.Skin, Skin.Line, t => t.Shape(P(13.6, 26, 18.6, 26, 17.6, 32, 14.6, 32)).Form(SkinFar, 1, 0));
            g.Add(Mat.Skin, Skin.Line, t => { t.Shape(P(0, 11, 1.6, 5.4, 6, 4.4, 12, 6.4, 20, 6.4, 26, 4.4, 30.4, 5.4, 32, 11, 30, 16, 22, 22, 18.6, 28, 13.6, 28, 10, 22, 2, 16)).Form(Skin, 2, 2, 1); t.Stroke(Skin.Light, new(16, 19), new(16, 23)); }); L(14, 25, 18, 25, Skin.Line);
            Lens(c, e, P(0, 9, 14, 9.6, 14, 14, 10, 18.6, 4, 17.4, 0, 13), P(18, 9.6, 32, 9, 32, 13, 28, 17.4, 22, 18.6, 18, 14), new(7, 13.4), new(25, 13.4));
        }
        else
        {
            g.Add(Mat.Skin, Skin.Line, t => { t.Shape(P(0, 11, 1.6, 5.4, 6, 4.4, 12, 6.4, 20, 6.4, 26, 4.4, 30.4, 5.4, 32, 11, 30, 16, 22, 23, 18.6, 27, 13.6, 27, 10, 23, 2, 16)).Form(Skin, 2, 2, 1); t.Stroke(Skin.Dark, new(16, 10), new(16, 24)); t.Stroke(Skin.Dark, new(8, 12), new(12, 21)); t.Stroke(Skin.Dark, new(24, 12), new(20, 21)); });
            L(0, 10, 3, 10, GoldC); L(29, 10, 32, 10, GoldC); L(0, 11, 1, 13, Glass); L(31, 11, 32, 13, Glass); L(1, 11, 1, 14, Glass); L(30, 11, 30, 13, Glass);
        }
        return c;
    }
    // Two big dark lenses that cover the eyes at the corners of the triangle, a gold bar across.
    static void Lens(PixelCanvas c, ManGlass e, Pt[] a, Pt[] b, Pt ma, Pt mb)
    {
        if (e == ManGlass.Broken) { Eye(c, ma, 5.6, 5); Shard(c, a); Pane(c, b, false); c.Line(mb + new Pt(-3, -4), mb + new Pt(1, 0), Pearl); c.Line(mb + new Pt(1, 0), mb + new Pt(-1, 4), Pearl); c.Line(mb + new Pt(1, 0), mb + new Pt(4, 1), Pearl); Bar(c, b); return; }
        if (e == ManGlass.Askew)
        {
            // slid down on one side: one eye looks over the rim
            Eye(c, ma + new Pt(0, -1), 4.8, 4.2); Eye(c, mb + new Pt(0, -1.4), 4, 3.6); Pt R(Pt p) => (p - ma).Rotate(16) + ma + new Pt(1, 4); a = a.Select(R).ToArray(); b = b.Select(R).ToArray();
        }
        Pane(c, a, e == ManGlass.Glint); Pane(c, b, e == ManGlass.Glint); Bar(c, a); Bar(c, b); c.Line(a[1] + new Pt(0, 1), b[0] + new Pt(0, 1), Gold.Mid); c.Line(a[1], b[0], Gold.Light);
    }
    static void Bar(PixelCanvas c, Pt[] p) { c.Line(p[0], p[1], Gold.Light); c.Line(p[0] + new Pt(0, 1), p[1] + new Pt(0, 1), Gold.Dark); }
    static void Pane(PixelCanvas c, Pt[] p, bool lit)
    {
        var o = new PixelCanvas(c.Width, c.Height); o.Poly(p, Glass); double x0 = p.Min(q => q.X), y0 = p.Min(q => q.Y);
        for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) if (o.Get(x, y).A > 0) { double d = x - x0 + (y - y0) * .9; bool edge = o.Get(x, y + 1).A == 0 || o.Get(x + 1, y).A == 0; c.Set(x, y, lit ? d is > 3 and < 11 ? White : Champagne : edge ? Rgba.Hex("3A3A4C") : d is > 4 and < 6 ? Rgba.Hex("6E7898") : d is > 7 and < 8 ? Rgba.Hex("454C66") : Glass); }
    }
    static void Shard(PixelCanvas c, Pt[] p) { Bar(c, p); c.Line(p[0], p[5], Gold.Dark); c.Poly(new[] { p[0] + new Pt(0, 1), p[0] + new Pt(5, 1), p[5] + new Pt(1, 0) }, Glass); c.Poly(new[] { p[1] + new Pt(-3, 1), p[1] + new Pt(0, 1), p[2] }, Glass); }
    /// <summary>A big compound eye with the false pupil that always looks at you.</summary>
    static void Eye(PixelCanvas c, Pt m, double rx, double ry) { c.Ellipse(m, rx + 1, ry + 1, Skin.Line); c.Ellipse(m, rx, ry, Rgba.Hex("D8E85A")); c.Ellipse(m + new Pt(.6, .8), rx * .75, ry * .7, Rgba.Hex("F6FF9C")); for (int i = (int)-ry; i < ry; i += 2) for (int j = (int)-rx; j < rx; j += 3) if (c.Get((int)m.X + j, (int)m.Y + i) == Rgba.Hex("D8E85A")) c.Set((int)m.X + j, (int)m.Y + i, Rgba.Hex("A8C040")); c.Ellipse(m + new Pt(1, .6), 1.5, 1.9, Ink); c.Set((int)m.X - 1, (int)m.Y - 1, White); }

    /// <summary>A gold record seen at an angle: grooves, a sheen that turns with it, a dark label.</summary>
    public static Rgba Disc(double u, double v, double rad, double sheen, Ramp r, Rgba label)
    {
        double d = Math.Sqrt(u * u + v * v); if (d > 1) return Rgba.Clear; if (d * rad < 1) return Ink; if (d < .36) return d > .3 ? r.Dark : label;
        double a = Joints.Wrap(Math.Atan2(v, u) * 57.29578 - sheen, -90) ; if (a > 90) a -= 180; a = Math.Abs(a); if (d > 1 - 1.2 / rad) return a < 34 ? r.Hi : r.Dark; bool groove = (int)(d * rad) % 2 == 0; return a < 11 ? r.Hi : a < 26 ? r.Light : groove ? r.Dark : r.Mid;
    }
}
