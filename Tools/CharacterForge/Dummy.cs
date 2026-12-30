using ForgeCore;
namespace CharacterForge;

/// <summary>
/// The practice dummy of the Shrine: straw on a post, with an afro, star glasses and a medallion.
/// It only has to be hit, so all of it hangs on a few angles: post, chest, head, and which way it is turned.
/// </summary>
public static class Dummy
{
    public const int W = 128, H = 112;
    const double FootX = 64, FootY = 104;
    static Rgba C(string h) => Rgba.Hex(h);
    static readonly Rgba Ink = CorePalette.Ink, Gold = CorePalette.Gold, Mag = CorePalette.Magenta;
    internal static readonly Ramp Straw = Ramp.Of("4A2A1E", "8A5A2C", "BC8A3E", "E0B45A", "F6DC94");
    internal static readonly Ramp Sack = Ramp.Of("3E2620", "8E6A48", "BE966A", "DEBC8C", "F3E3C3");
    internal static readonly Ramp Wood = Ramp.Of("1C1016", "3A2228", "5E3A34", "8A5A44", "B47E58");
    internal static readonly Ramp Hair = Ramp.Of("120A14", "26121F", "3E1C30", "5E2C46", "8A4060");
    internal static readonly Ramp Teal = Ramp.Of("0E2422", "174642", "1F5A57", "35B5A2", "8AE0CC");

    /// <param name="Lean">The whole post, degrees. Positive tips to the side it looks at.</param>
    /// <param name="Turn">Which way the front points: 0 at the viewer, 90 to the right.</param>
    /// <param name="Sag">How far the hands hang below the shoulders.</param>
    /// <param name="Slip">How far the glasses have slid down.</param>
    readonly record struct Pose(double Lean, double Bend, double Head, double Turn = Front, double Sag = 0, double Slip = 0, double Squash = 0, int Bits = -1);
    const double Front = 32;

    public static IEnumerable<Clip> All()
    {
        yield return Make("idle", 8, true, Enumerable.Range(0, 8).Select(i => { double t = i / 8.0 * Math.Tau; return new Pose(1.6 * Math.Sin(t), 1.2 * Math.Sin(t - .7), 3 * Math.Sin(t - 1.4), Sag: Math.Sin(t - 1) * 1.2); }));
        yield return Make("hit", 16, false, new Pose[]
        {
            new(-15, -7, -12, Sag: -4, Bits: 0), new(-12, -6, 4, Sag: -2, Bits: 1), new(-3, 2, 12, Sag: 3, Bits: 2), new(8, 4, 5, Sag: 2, Bits: 3), new(4, 0, -5), new(-3, -2, -2), new(1, 0, 1)
        });
        yield return Make("spin", 18, false, Enumerable.Range(0, 12).Select(i =>
        {
            double t = i / 11.0, ease = 1 - (1 - t) * (1 - t); // one full turn and a half would look the wrong way: two turns, running out
            return new Pose(-12 * Math.Cos(t * 9) * (1 - t), -4 * (1 - t), 8 * Math.Sin(t * 9) * (1 - t), Front + 720 * ease, -7 * (1 - t), Bits: i < 5 ? i : -1);
        }));
        yield return Make("stagger", 8, true, Enumerable.Range(0, 8).Select(i => { double t = i / 8.0 * Math.Tau; return new Pose(9 + 3 * Math.Sin(t), 17 + 2 * Math.Sin(t - .6), 22 + 8 * Math.Sin(t - 1.2), Front, 13 + 2 * Math.Cos(t), 5, 3); }));
        yield return Make("recover", 14, false, new Pose[]
        {
            new(11, 19, 26, Front, 14, 5, 4), new(4, 8, 14, Front, 8, 4, 1), new(-11, -7, -10, Front, -6, -3), new(-7, -4, -8, Front, -4, -2), new(6, 3, 7, Front, 3, 1), new(-3, -1, -3), new(1, 0, 1)
        });
    }

    static Clip Make(string name, int fps, bool loop, IEnumerable<Pose> poses) => new(name, fps, loop, poses.Select(Draw).ToList());

    static Fig Draw(Pose p)
    {
        var g = new Fig(W, H);
        double a = p.Turn * Math.PI / 180, side = Math.Sin(a), front = Math.Cos(a);
        Pt foot = new(FootX, FootY - 5);
        Pt waistAt = new Pt(0, -26 + p.Squash).Rotate(p.Lean), neckAt = waistAt + new Pt(0, -26).Rotate(p.Lean + p.Bend);
        Pt Low(double x, double y) => foot + new Pt(x, y).Rotate(p.Lean);
        Pt Up(double x, double y) => foot + waistAt + new Pt(x, y).Rotate(p.Lean + p.Bend);
        Pt Head(double x, double y) => foot + neckAt + new Pt(x, y).Rotate(p.Lean + p.Bend + p.Head);

        // Foot: a crossed wooden stand that never moves.
        g.Add(Mat.Leather, Wood.Line, q => q.Shape(new Pt[] { new(42, 104), new(44, 98), new(84, 98), new(86, 104) }).Form(Wood, 1, 1));
        g.Add(Mat.Leather, Wood.Line, q => q.Shape(new Pt[] { new(56, 104), new(57, 94), new(71, 94), new(72, 104) }).Form(Wood, 1, 2));
        g.Add(Mat.Leather, Wood.Line, q => q.Shape(new[] { Low(-3.5, 0), Low(-3.5, -30), Low(3.5, -30), Low(3.5, 0) }).Form(Wood, 1, 1));

        // The crossbar is a pole through the shoulders. The far arm goes behind the body.
        void Arm(int s)
        {
            double reach = 25 * front * s, away = s * side;
            Pt from = Up(reach * .2, -19), to = Up(reach, -19 + p.Sag + Math.Abs(away) * 1.5), end = to + (to - from) * (6 / Math.Max(8, (to - from).Length));
            if (Math.Abs(reach) < 7) { g.Add(Mat.Hair, Straw.Line, q => q.Disc(Up(reach, -18), 5, 5).Form(Straw, 1, 1).Disc(Up(reach, -18), 0, 0)); return; }
            g.Add(Mat.Leather, Wood.Line, q => q.Ribbon(new[] { from, end }, 1.6, 1.6).Form(Wood));
            g.Add(Mat.Hair, Straw.Line, q =>
            {
                Pt d = (to - from) * (1 / Math.Max(1, (to - from).Length)), n = new(-d.Y, d.X);
                var cuff = new List<Pt> { from + n * 4.5, to + n * 5.5 };
                for (int k = 0; k < 5; k++) cuff.Add(to + n * (5 - k * 2.5) + d * (k % 2 == 0 ? 4 : 0));
                cuff.Add(to + n * -5.5); cuff.Add(from + n * -4.5);
                q.Shape(cuff).Form(Straw, 1, 2);
                for (int k = -1; k <= 1; k++) q.Stroke(k == 0 ? Straw.Dark : Straw.Hi, from + n * (k * 2.4), to + n * (k * 2.8) + d * 2);
                Pt band = from + (to - from) * .74; q.Stroke(Mag, band + n * 6, band + n * -6); q.Stroke(C("9A1650"), band + d + n * 6, band + d + n * -6);
            });
        }
        int far = side * 1 >= 0 ? 1 : -1; // the arm on the side it looks to is the far one
        Arm(far);

        // Bundle of straw, tied at the waist, with a torn hem.
        g.Add(Mat.Hair, Straw.Line, q =>
        {
            var b = new List<Pt> { Up(-11, -25), Up(11, -25), Up(14, -14), Up(9, 0), Low(13, -15 + p.Squash) };
            for (int k = 0; k <= 8; k++) b.Add(Low(13 - k * 3.25, -9 + p.Squash - (k % 2 == 0 ? 0 : 5)));
            b.Add(Low(-13, -15 + p.Squash)); b.Add(Up(-9, 0)); b.Add(Up(-14, -14));
            q.Shape(b).Form(Straw, 2, 3);
            for (int k = -3; k <= 3; k++) { q.Stroke(k % 2 == 0 ? Straw.Dark : Straw.Hi, Up(k * 3.6, -23), Up(k * 2.4, -1)); q.Stroke(k % 2 == 0 ? Straw.Light : Straw.Dark, Up(k * 2.4, 2), Low(k * 3.6, -12)); }
        });
        // Waistcoat, open in front, so it shows which way it is turned.
        g.Add(Mat.Cloth, Rgba.Clear, q =>
        {
            q.Shape(new[] { Up(-12, -26), Up(12, -26), Up(15, -14), Up(11, -3), Up(-11, -3), Up(-15, -14) });
            double x = 13 * side; if (front > 0) q.Cut(new[] { Up(x - 7 * front - 1, -27), Up(x + 7 * front + 1, -27), Up(x + 3 * front, -2), Up(x - 3 * front, -2) });
            q.Form(Teal, 1, 2);
        });
        g.Add(Mat.Cloth, Ink, q => { q.Ribbon(new[] { Up(-10, 0), Up(0, 1), Up(10, 0) }, 2.2, 2.6, 2.2); q.Form(Ramp.Of("3A0A22", "7A1D48", "B8245F", "F0227A", "FF7AAE"), 1, 1); });
        if (front > .1)
        {
            double x = 13 * side; // medallion on a chain
            g.Add(Mat.Gold, Rgba.Clear, q => q.Free(C("B07A24"), Up(x - 5 * front, -24), Up(x, -13), Up(x + 5 * front, -24)));
            g.Add(Mat.Gold, Ink, q => q.Disc(Up(x, -11), 1 + 2.6 * front, 3.4).Form(Ramp.Of("5A3512", "9A6420", "F2B134", "FFDF80", "FFF4C8"), 1, 1));
        }
        Arm(-far);

        // Head: a sack, and an afro that does most of the talking.
        g.Add(Mat.Leather, Sack.Line, q => q.Shape(new[] { Up(-4, -29), Up(4, -29), Up(5, -22), Up(-5, -22) }).Form(Sack));
        g.Add(Mat.Hair, Hair.Line, q =>
        {
            for (int k = 0; k < 14; k++) { double t = k / 14.0 * Math.Tau; Pt c = Head(Math.Sin(t) * 14.5, -17 + Math.Cos(t) * 12.5); q.Disc(c, 4.6, 4.6); }
            q.Disc(Head(0, -17), 15.5, 13.5).Form(Hair, 1, 3);
            for (int k = 0; k < 40; k++) { double u = (k * 37 % 40) / 20.0 - 1, v = (k * 23 % 40) / 20.0 - 1; if (u * u + v * v > .9) continue; Pt c = Head(u * 16, -17 + v * 14); q.Dot(c, k % 3 == 0 ? Hair.Hi : Hair.Light).Dot(c + new Pt(1, 1), Hair.Dark); }
        });
        if (front > -.25)
        {
            double Fx(double deg) => 10 * Math.Sin(a + deg * Math.PI / 180); double Fc(double deg) => Math.Cos(a + deg * Math.PI / 180);
            g.Add(Mat.Skin, Sack.Line, q =>
            {
                q.Disc(Head(Fx(0) * .45, -10), 5 + 5 * Math.Max(0, front), 10).Form(Sack, 1, 2);
                if (Fc(0) > .2) { Pt m = Head(Fx(0) * .8, -4); q.Stroke(Sack.Line, Head(Fx(-22) * .8, -4), Head(Fx(4) * .8, -2.5), Head(Fx(24) * .8, -5)); q.Dot(m, Sack.Line); }
            });
            foreach (int s in new[] { -1, 1 })
            {
                double c = Fc(s * 32); if (c < .2) continue; Pt o = Head(Fx(s * 32) * 1.05, -12 + p.Slip);
                List<Pt> Star(double r) => Enumerable.Range(0, 10).Select(k => { double t = k * Math.PI / 5, d = k % 2 == 0 ? r : r * .52; return o + new Pt(Math.Sin(t) * d * (.35 + .65 * c), -Math.Cos(t) * d).Rotate(p.Lean + p.Bend + p.Head); }).ToList();
                g.Add(Mat.Metal, Ink, q => q.Shape(Star(7.4)).Form(Ramp.Of("5A3512", "C98C2C", "F2B134", "FFDF80", "FFF4C8")).Paint(Star(4.6), C("2A0E24")));
                g.C.Set((int)o.X - 1, (int)o.Y - 1, Mag);
            }
            if (Fc(0) > .2) g.Add(Mat.Metal, Rgba.Clear, q => q.Free(Gold, Head(Fx(-8), -12 + p.Slip), Head(Fx(8), -12 + p.Slip)));
        }
        // A pick, stuck in at the back of the hair.
        if (front > -.6)
        {
            double x = -11 * front; g.Add(Mat.Gold, Ink, q => q.Shape(new[] { Head(x - 5, -27), Head(x - 8, -35), Head(x - 3, -37), Head(x, -29) }).Form(Ramp.Of("5A2A12", "A84A1E", "E2622B", "FF9A55", "FFD0A0")));
        }
        // Straw flies.
        if (p.Bits >= 0)
            for (int k = 0; k < 7; k++)
            {
                double t = p.Bits + 1, v = -1.2 - k * .8, x = FootX - 10 + v * t * 3.4 * (k % 3 == 0 ? -.6 : 1), y = 50 + k * 4 - t * (6 - k * .6) + t * t * 1.9; Pt o = new(Math.Clamp(x, 4, W - 6), Math.Clamp(y, 4, 100)), d = new Pt(3, 0).Rotate(k * 50 + t * 40);
                g.C.Line(o - d * .5, o + d * .5, k % 2 == 0 ? Straw.Hi : Straw.Light);
            }
        g.Rim(m => m is Mat.Hair or Mat.Cloth or Mat.Skin ? C("F0227A") : m == Mat.Leather ? C("A83A68") : Rgba.Clear, -1, -1, (x, y) => y < 96);
        g.Finish(Ink);
        return g;
    }
}
