using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>What Mainstream Mantis leaves behind (Docs/Production/22-mainstream-mantis.md, Rewards): his crest and the Gold Record that Funky throws.</summary>
public static class MantisGifts
{
    static readonly Rgba White = Rgba.Hex("FFFFFF"), Pale = Rgba.Hex("FFF6CC"), Lit = Rgba.Hex("FFD45E"), Brass = Rgba.Hex("D9981F"), Dull = Rgba.Hex("8A5212"), Ink = CorePalette.Ink,
        Leaf = Rgba.Hex("6CC24A"), LeafLit = Rgba.Hex("B4F07A"), LeafDark = Rgba.Hex("2F7A3A"), Cloth = Rgba.Hex("F4EBDA"), Glass = Rgba.Hex("15151E");

    public static IEnumerable<Effect> All()
    {
        // The crest: his face on a gold record. Size, beat and place as the other marks.
        yield return Effect.Make("mark_mantis", 88, 88, 6, 12, (c, i, _) =>
        {
            double k = new[] { 1.06, 1.02, 1, 1, 1, 1 }[i]; Pt m = new(44, 46); var a = new PixelCanvas(88, 88); Record(a, m, 37 * k, 37 * k, i == 0 ? 0 : 0, i == 0, .0); a.Outline(Ink);
            var b = new PixelCanvas(88, 88); Face(b, m + new Pt(0, 1), k); if (i == 0) b = b.Silhouette(White); b.Outline(Ink, true); a.Blit(b, 0, 0);
            if (i is 1 or 2) Slashes.Star(a, m.X - 11, m.Y - 6, 13 - i * 4, White, Lit);
            if (i == 5) for (int y = 0; y < 88; y++) for (int x = 0; x < 88; x++) if (Hash(x / 3 + 7, y / 3) < .45) a.Erase(x, y);
            c.Blit(a, 0, 0);
        }).With(reducedStart: 1);

        // The record in flight, seen from a little above, wobbling once per loop. 28 px wide. Pivot in its middle.
        yield return Effect.Make("hand_gold_record", 38, 30, 6, 20, (c, i, _) =>
        {
            Pt m = new(21, 15); double ry = 8.6 + 2.6 * Math.Sin(i * Math.PI / 3), tilt = -10 + 5 * Math.Cos(i * Math.PI / 3); var a = new PixelCanvas(38, 30);
            Record(a, m, 13, ry, i * 60, false, tilt); a.Outline(Ink);
            foreach (var (y, l) in new[] { (-5.0, 6.0), (0, 8), (5, 5) }) { double s = m.X - 14 - (i + y) % 2; c.Rect((int)(s - l), (int)(m.Y + y), (int)l, 1, y == 0 ? Pale : Magenta); }
            c.Blit(a, 0, 0);
        }, pivotX: 21, pivotY: 15).With(loop: true);

        // It leaves his hand: a flat arc of gold light to the front, 34 px. Pivot in his hand.
        yield return Effect.Make("record_throw", 56, 40, 5, 26, (c, i, _) =>
        {
            Smear(c, 14, 20, 36 + i, 14, -6, new[] { -100, -90, -62, -36, -16 }[i], new[] { 14, 58, 66, 70, 72 }[i], new[] { 13.0, 13, 10, 7, 4 }[i], [White, Lit, Magenta, Plum], new[] { 0, 0, .12, .32, .55 }[i], 5); if (i is 1 or 2) Slashes.Star(c, 45, 21, 12 - i * 4, White, Lit);
        }, pivotX: 10, pivotY: 20).With(reducedStart: 1);

        // It hits, or turns round in the air: a ringing gold ring and four notes of light. 28 px to each side.
        yield return Effect.Make("record_ring", 72, 72, 7, 26, (c, i, t) =>
        {
            Pt m = new(36, 36); if (i < 2) Slashes.Star(c, 36, 36, 26 - i * 8, White, Lit);
            Ring(c, 36, 36, 9 + Out(t) * 23, 9 + Out(t) * 23, Math.Max(1.2, 6 - i), i < 2 ? White : i < 5 ? Lit : Brass, i < 3 ? 0 : (i - 2) * .17, 14, .3); if (i is > 0 and < 5) Ring(c, 36, 36, 5 + Out(t) * 18, 5 + Out(t) * 18, 2, Magenta, .2 + i * .1, 9, .1);
            for (int k = 0; k < 8; k++) if (i > 0 && t < .6 + Hash(k, 9) * .4) { Pt p = m + new Pt(10 + Out(t) * (15 + Hash(k, 3) * 8), 0).Rotate(k * 45 + 14); Diamond(c, p.X, p.Y, i < 4 ? 2 : 1, k % 2 == 0 ? Pale : Magenta); }
        }).With(unscaled: true, reducedStart: 1);
    }

    /// <summary>A gold record: grooves, two lights opposite each other that do not turn, a label with one mark that does.</summary>
    static void Record(PixelCanvas c, Pt m, double rx, double ry, double turn, bool flash, double tilt) => c.Ellipse(m, rx, ry, (u, v) =>
    {
        if (flash) return White; double d = Math.Sqrt(u * u + v * v); if (d < .07) return Ink;
        if (d < .36) return Mod(Math.Atan2(v, u) * 180 / Math.PI - turn, 360) < 100 ? Pale : Magenta;
        bool shine = Math.Abs(u + v) < .34 * d; return shine ? d > .92 ? Lit : (int)(d * rx / 2) % 4 == 0 ? Lit : Pale : d > .92 ? Brass : (int)(d * rx / 2) % 2 == 0 ? Brass : u + v < 0 ? Lit : Dull;
    }, tilt);

    static void Face(PixelCanvas c, Pt m, double k)
    {
        Pt P(double x, double y) => m + new Pt(x * k, y * k); List<Pt> L(params double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(P(v[i], v[i + 1])); return o; }
        void Line(Rgba col, double w, params double[] v) { var q = PixelCanvasCurve(L(v)); for (int i = 0; i + 1 < q.Count; i++) c.Limb(q[i], q[i + 1], w, w, col); }
        Line(Leaf, 1.1, -5, -15, -12, -28, -25, -33, -36, -30); Line(LeafLit, 1.1, 4, -15, 0, -30, -12, -38, -25, -38);
        c.Poly(L(-8, 15, 8, 15, 27, 24, 22, 33, -22, 33, -27, 24), Cloth); c.Poly(L(8, 15, 27, 24, 22, 33, 5, 33), Rgba.Hex("BFB4A0")); c.Poly(L(-4, 17, 4, 17, 6, 30, 0, 35, -6, 30), Lit); c.Poly(L(4, 17, 6, 30, 0, 35, 1, 19), Brass);
        c.Poly(L(-31, -14, -22, -19, 0, -16, 22, -19, 31, -14, 28, -3, 9, 17, 0, 21, -9, 17, -28, -3), Leaf); c.Poly(L(31, -14, 28, -3, 9, 17, 0, 21, 2, 14, 16, 0), LeafDark); c.Poly(L(-31, -14, -22, -19, 0, -16, 22, -19, 26, -17, 0, -13, -22, -15), LeafLit);
        c.Poly(L(-27, -10, -3, -10, -6, 2, -14, 6, -24, 0), Glass); c.Poly(L(3, -10, 27, -10, 24, 0, 14, 6, 6, 2), Glass); c.Poly(L(-21, 2, -12, -8, -9, -8, -18, 4), Rgba.Hex("6E7E9E")); c.Poly(L(9, 2, 18, -8, 21, -8, 12, 4), Rgba.Hex("6E7E9E"));
        c.Poly(L(-31, -14, 31, -14, 30, -8, 0, -7, -30, -8), Lit); c.Poly(L(-30, -10, 30, -10, 30, -8, 0, -7, -30, -8), Brass); Line(Pale, .6, -27, -13, 27, -13); Line(Ink, .6, -5, 12, 1, 14, 8, 10);
    }
    static List<Pt> PixelCanvasCurve(List<Pt> p) { var o = new List<Pt>(); int n = p.Count; for (int i = 0; i + 1 < n; i++) { Pt a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(n - 1, i + 2)]; for (int s = 0; s <= 6; s++) { double t = s / 6.0; o.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * (t * t) + (b * 3 - a - c * 3 + d) * (t * t * t)) * .5); } } return o; }

    /// <summary>Every frame in rows, three times as big, half on the dark arena and half on the teal Shrine.</summary>
    public static void Look(string file, IEnumerable<Effect> set = null)
    {
        var all = (set ?? All()).ToList(); var o = new PixelCanvas(all.Max(e => e.Frames.Count * (e.Frames[0].Width + 4)) + 4, all.Sum(e => e.Frames[0].Height + 4) + 4); o.Fill(Rgba.Hex("14131A")); int y = 4;
        foreach (var e in all) { for (int i = 0; i < e.Frames.Count; i++) { int x = 4 + i * (e.Frames[0].Width + 4); o.Rect(x, y, e.Frames[0].Width, e.Frames[0].Height, Rgba.Hex(i % 2 == 0 ? "1C2438" : "1F5A57")); o.Blit(e.Frames[i], x, y); } y += e.Frames[0].Height + 4; }
        o.Upscale(3).SavePng(file);
    }
}
