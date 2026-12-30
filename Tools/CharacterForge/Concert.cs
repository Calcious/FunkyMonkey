using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>play_loop: what four rivals do at the closing concert. Nobody attacks here, so no cut arcs and no danger red. All stay as wide as their idle.</summary>
static class Concert
{
    static readonly Rgba Ink = Rgba.Hex("0B0912");
    /// <summary>Key poses on a circle of n frames, eased from one to the next.</summary>
    internal static double Ease(double t) => t * t * (3 - 2 * t);
    internal static (int a, int b, double t) Key(int i, int n, params int[] at)
    {
        int k = 0; while (k + 1 < at.Length && at[k + 1] <= i) k++; int next = k + 1 < at.Length ? at[k + 1] : n + at[0]; return (k, (k + 1) % at.Length, Ease((i - at[k]) / (double)(next - at[k])));
    }
    /// <summary>An eighth note, 5 x 8, hanging in the air.</summary>
    internal static void Note(Action<double, double, Rgba> put, double x, double y, Rgba c) { foreach (var (i, j) in new[] { (0, 6), (1, 6), (0, 5), (1, 5), (2, 6), (2, 5), (2, 4), (2, 3), (2, 2), (2, 1), (2, 0), (3, 1), (4, 2), (4, 3) }) put(x + i, y + j, c); }
    /// <summary>Two record players in a road case on a stand. x0 is its left edge, top the height of the plates.</summary>
    internal static PixelCanvas Decks(int w, int h, double turn, double beat)
    {
        var c = new PixelCanvas(w + 4, h + 4); Rgba body = Rgba.Hex("241650"), hi = Rgba.Hex("4A2F96"), lo = Rgba.Hex("160C34"), gold = Rgba.Hex("E8A820"), aqua = Rgba.Hex("38E0D8"), green = Rgba.Hex("28C878"), pearl = Rgba.Hex("D8D0F4");
        // the stand: a crossed pair of legs
        for (int k = 0; k < 2; k++) { c.Line(new Pt(8 + k, 24), new Pt(w - 9 + k, h + 1), k == 0 ? hi : lo); c.Line(new Pt(w - 9 + k, 24), new Pt(8 + k, h + 1), k == 0 ? pearl : hi); }
        c.Rect(4, h, 10, 2, lo); c.Rect(w - 10, h, 10, 2, lo);
        c.Rect(2, 8, w, 5, hi); c.Rect(4, 7, w - 4, 1, hi);                       // the plate of the desk, seen a little from above
        c.Rect(2, 13, w, 12, body); c.Rect(2, 13, w, 1, gold); c.Rect(2, 24, w, 1, lo); c.Rect(2, 23, w, 1, gold);
        for (int s = 0; s < 2; s++)
        {
            Pt m = new(s == 0 ? 13.5 : w - 9.5, 9.5); c.Ellipse(m, 10, 3.6, lo); c.Ellipse(m, 9, 2.8, Rgba.Hex("0E0820"));
            for (int q = 0; q < 2; q++) { double a = (turn * (s == 0 ? 1 : 2) + q * .5) * Math.PI * 2; for (int r = 5; r < 9; r++) c.Set((int)(m.X + Math.Cos(a) * r), (int)(m.Y + Math.Sin(a) * r * .32), pearl); }
            c.Ellipse(m, 3.4, 1.4, s == 0 ? aqua : gold); c.Set((int)m.X, (int)m.Y, lo);
        }
        // meters on the front: they jump on the beat
        for (int i = 0; i < 9; i++) { int v = 1 + (int)Math.Round((.35 + .65 * Math.Abs(Math.Sin(i * 1.9 + 1))) * (1 + beat * 6)); for (int j = 0; j < 7; j++) if (j % 2 == 0 || true) c.Set(7 + i * (w - 10) / 9, 21 - j, j < v ? (j > 4 ? gold : j > 2 ? green : aqua) : lo); for (int j = 0; j < 7; j++) c.Set(8 + i * (w - 10) / 9, 21 - j, j < v ? (j > 4 ? gold : j > 2 ? green : aqua) : lo); }
        c.Outline(Ink); return c;
    }
    /// <summary>His club: a chair leg with nails in it. Points right, the grip is at (3, 6).</summary>
    internal static Stamp Club()
    {
        var c = new PixelCanvas(34, 14); Rgba w0 = Rgba.Hex("4A2A1C"), w1 = Rgba.Hex("7C4A2A"), w2 = Rgba.Hex("B07840"), tin = Rgba.Hex("D8D8E4"), tape = Rgba.Hex("8A2BE2");
        c.Poly(new[] { new Pt(2, 5), new(12, 5), new(22, 3), new(29, 3), new(31, 5), new(31, 9), new(29, 11), new(22, 11), new(12, 9), new(2, 9) }, w1);
        for (int x = 3; x < 30; x++) { int top = x < 12 ? 5 : x < 22 ? 5 - (x - 12) * 2 / 10 : 3; c.Set(x, top, w2); c.Set(x, x < 12 ? 8 : x < 22 ? 8 + (x - 12) * 2 / 10 : 10, w0); }
        for (int x = 8; x < 14; x += 2) { c.Line(new Pt(x, 5), new Pt(x, 8), tape); }
        foreach (var (x, y, d) in new[] { (20, 2, -1), (25, 1, -1), (22, 11, 1), (28, 11, 1) }) { c.Set(x, y, tin); c.Set(x, y + d, tin); c.Set(x + 1, y, Rgba.Hex("8888A0")); }
        c.Set(32, 7, tin); c.Set(24, 6, tin); c.Set(28, 8, tin);
        c.Outline(Ink); return new Stamp(new(4, 7), c);
    }
}

public static partial class OwlClips
{
    /// <summary>One katana under his chin, the other is the bow. One long stroke down, one up; the body leans into it.</summary>
    static IEnumerable<OwlPose> Play()
    {
        for (int i = 0; i < 12; i++)
        {
            double t = i / 12.0, s = Sin(t), l = Sin(t - .1); int k = i;
            var p = OwlBase.Stand.With(p =>
            {
                p.Lean = 1 + l * 4; p.HipX = -2 + l * 1.4; p.HipY += Math.Abs(s) * .9 - .4; p.HX = 1; p.HY = 1; p.HeadRot = 9 + Sin(t - .18) * 5; p.Eye = k is 2 or 3 ? OwlEye.Sad : OwlEye.Shut;
                p.FarFront = true; p.HFX = 15 + l * .6; p.HFY = -3 - l * 1.2; p.BladeF = 188 + l * 3;
                p.HNX = 19 - s * 2; p.HNY = 11 + s * 7; p.BladeN = 286 + l * 5;
                p.WindX = -.7 + Sin(t) * .3; p.Flutter = 1; p.Ears += Sin(t - .2) * .04;
            });
            p.After = (g, r) =>
            {
                double u = (t + .1) % 1; Concert.Note((x, y, c) => Put(g, x, y, c, true), r.HaF.X + 14 + Sin(u) * 2, r.HaF.Y - 14 - u * 26, u < .55 ? Rgba.Hex("C4B0FF") : Rgba.Hex("7656C8"));
            };
            yield return p;
        }
    }
}

public static partial class PunkClips
{
    /// <summary>The lid is a cymbal, the club is the stick: two beats, the head goes down with every one.</summary>
    static IEnumerable<PunkPose> Play()
    {
        var club = Concert.Club(); double[] up = { 0, .85, 1.06, 1 };
        for (int i = 0; i < 8; i++)
        {
            int k = i, b = i % 4; double q = up[b], left = i < 4 ? 1 : -1, bang = b == 0 ? 1 : b == 1 ? .55 : b == 2 ? -.35 : .1;
            var p = PunkBase.Guard.With(p =>
            {
                p.HasSword = false; p.HipX = -7 + left * 1.4; p.HipY = -20 + bang * 2.2; p.Lean = 18 + bang * 8; p.HeadRot = 2 + bang * 22; p.HY = bang * 1.5; p.HX = bang;
                p.FY = b is 2 or 3 && left > 0 ? -4 : 0; p.FR = p.FY < 0 ? 16 : 0; p.NY = b is 2 or 3 && left < 0 ? -4 : 0; p.NR = p.NY < 0 ? 16 : 0;
                p.HFX = 18; p.HFY = 13 + (b == 0 ? 2.5 : b == 1 ? 1 : 0); p.LidS = .5; p.LidA = 82 + (b == 1 ? 9 : b == 2 ? -6 : b == 3 ? 3 : 0); p.LidT = i * 45;
                p.HNX = 11 - q * 12; p.HNY = 0 - q * 15; p.FarFront = false; p.TailT = i / 8.0; p.Wave = 18; p.Curl += Sin(i / 4.0) * 12; p.Mouth = b == 0 ? PunkMouth.Teeth : b == 1 ? PunkMouth.Shout : PunkMouth.Grin; p.Eye = b == 0 ? PunkEye.Shut : PunkEye.Mad;
            });
            p.After = (g, r) =>
            {
                double a = 28 - q * 125; var one = new Fig(W, H); one.Stamp(club, r.HaN + Geo.Dir(a, -1), a, Mat.Metal, PunkLook.Ink); g.C.Blit(one.C, 0, 0);
                foreach (var (x, y) in Fist) if (Math.Abs(x) + Math.Abs(y) < 5) Put(g, r.HaN.X + x, r.HaN.Y + y, Math.Abs(x) + Math.Abs(y) == 4 ? PunkLook.Ink : x + y < -1 ? Rgba.Hex("F0B0AC") : x + y > 1 ? Rgba.Hex("9A5A60") : Rgba.Hex("CC8484"));
                if (b < 2) for (int j = 0; j < 5; j++) { double d = 262 + j * 24, r0 = b == 0 ? 11 : 16; Pt c = r.LidC + new Pt(3, -2); Line(g, c + Geo.Dir(d, r0), c + Geo.Dir(d, r0 + (b == 0 ? 6 : 3)), b == 0 ? Flash : Rgba.Hex("E2B0FF"), true); }
            };
            yield return p;
        }
    }
    static readonly (int, int)[] Fist = Enumerable.Range(0, 49).Select(i => (i % 7 - 3, i / 7 - 3)).ToArray();
}

public static partial class FlamingoClips
{
    /// <summary>Four counts: point up, roll in, point across, pose. The shut fan is her glow stick.</summary>
    static IEnumerable<PopPose> Play()
    {
        PopPose b = PopBase.Stand.With(p => { p.Fan = PopFan.Far; p.FarFront = true; p.FanOpen = 0; p.Glow = 1; p.Through = true; p.HipX = -2; });
        var keys = new[]
        {
            b.With(p => { p.HipX = -6; p.Lean = 5; p.HeadRot = -8; p.FX = 13; p.FR = 0; p.HNX = -4; p.HNY = 12; p.HFX = 14; p.HFY = -16; p.FanA = -66; p.ON = .2; p.OF = .2; }),
            b.With(p => { p.HipX = -2; p.HipY = -38.5; p.Lean = -4; p.HeadRot = 5; p.FX = 8; p.FR = 22; p.HNX = 9; p.HNY = 7; p.HFX = 10; p.HFY = 9; p.FanA = 48; p.ON = .25; p.OF = .25; }),
            b.With(p => { p.HipX = 1; p.HipY = -41.5; p.Lean = -8; p.HeadRot = 6; p.UpF = 1; p.AF = 58; p.EF = .6; p.PointF = 48; p.HNX = -9; p.HNY = -15; p.HFX = 14; p.HFY = 2; p.FanA = -48; p.ON = .35; p.OF = .2; }),
            b.With(p => { p.HipX = -3; p.HipY = -38.5; p.Lean = 3; p.HeadRot = -4; p.FX = 10; p.FR = 14; p.HNX = 3; p.HNY = 12; p.HFX = 12; p.HFY = 10; p.FanA = 72; p.ON = .25; p.OF = .3; }),
        };
        PopPose At(int i) { i = (i % 12 + 12) % 12; var (x, y, t) = Concert.Key(i, 12, 0, 3, 6, 9); return PopPose.Mix(keys[x], keys[y], t); }
        for (int i = 0; i < 12; i++)
        {
            int k = i; var p = At(i); p.Eye = k is 6 or 7 ? PopEye.Wink : PopEye.Cool; p.WindX = -.1; p.BeakOpen = k is 0 or 1 or 6 or 7;
            p.After = (g, r) =>
            {
                Pt e = r.HaF + Geo.Dir(p.FanA, 21); // the tip draws a short ribbon of light that fades into dots
                Pt last = e; for (int j = 1; j < 3; j++) { var q = PopRig.Measure(At(k - j)); Pt z = q.HaF + Geo.Dir(At(k - j).FanA, 21); for (int d = 0; d < 8; d++) if (d % (j + 1) == 0) { Pt m = Geo.Mix(last, z, d / 8.0); Put(g, m.X, m.Y, j == 1 ? FlamingoLook.Aqua : FlamingoLook.Pink, true); } last = z; }
                Flash(g, e, k % 3 == 0 ? 5 : 2, FlamingoLook.Aqua);
            };
            yield return p;
        }
    }
}

public static partial class DubClips
{
    /// <summary>One hand scratches with a feather, the other keeps the crowd up with the fan; head, crest and train bob on the bass.</summary>
    static IEnumerable<DubPose> Play()
    {
        for (int i = 0; i < 12; i++)
        {
            double t = i / 12.0, two = t * 2 % 1, beat = Math.Pow(1 - two, 2), dip = Sin(two + .15), scratch = i % 6 is 3 or 4 ? 1 : i % 6 is 5 ? -.6 : Sin(t * 2) * .4; int k = i;
            var p = DubBase.Stand.With(p =>
            {
                p.HipX = -14; p.HipY = -34 + dip * 1.3; p.Lean = 3 + dip * 2; p.HX = 6 + dip * 1.6; p.HY = -14 + dip * 1.6; p.HeadRot = 4 + dip * 9; p.NX = -20; p.FX = -4; p.FR = 0;
                p.Near = DubItem.Feather; p.HNX = 19 + scratch * 3.4; p.HNY = 5 + dip * -.8; p.EN = 1; p.NF = 30 + scratch * 5; p.NO = 0;
                p.HFX = 15 + Sin(t) * 2; p.HFY = -13 - dip * 3; p.EF = -1; p.FF = -62 + Sin(t) * 16; p.FO = .42 + beat * .2; p.FarFront = false;
                p.TDir = 140 + dip * 7; p.TCurl = 46 - dip * 6; p.TLen = .62; p.Pulse = t * 2; p.Amp = .5 + beat * .5; p.Crest = dip * 12; p.CrestW = 1 + beat * .3; p.Jaw = k is 0 or 1 ? .6 : 0;
            });
            p.After = (g, r) =>
            {
                var bare = DubRig.Draw(p.With(q => { q.Near = DubItem.None; q.After = null; })); var with = new PixelCanvas(W, DubRig.H); with.Blit(g.C, 0, 0);
                var d = Concert.Decks(46, 36, t * 2, beat); g.C.Blit(d, CX + 8, Floor - 38);
                for (int y = 0; y < Floor - 28; y++) for (int x = 0; x < W; x++) { var c = with.Get(x, y); bool hand = (new Pt(x + .5, y + .5) - r.HaN).Length < 4.6; if (c.A > 0 && (hand || !c.Equals(bare.C.Get(x, y)))) g.C.Set(x, y, c); }
            };
            yield return p;
        }
    }
}
