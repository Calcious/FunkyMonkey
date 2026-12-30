using ForgeCore;
using static CharacterForge.ManPose;
using static CharacterForge.MantisLook;
using static CharacterForge.ManBase;
namespace CharacterForge;

/// <summary>Poses shared by all clips. A class of its own, so they exist before the clips do.</summary>
public static class ManBase
{
    public static readonly ManPose Stand = new();
    /// <summary>One claw fully out, the whole body a line behind it: the tip is 192 px from his middle.</summary>
    public static readonly ManPose Strike = Stand.With(p => { p.HipX = 8; p.HipY = -36; p.Lean = 38; p.HeadRot = -22; p.HX = 3; p.NX = -32; p.NR = 26; p.FX = 31; p.HNX = 115; p.HNY = 25; p.CN = 1; p.SN = 1.4; p.HFX = -9; p.HFY = 16; });
    /// <summary>Folded double before the applause, chest and neck wide open.</summary>
    public static readonly ManPose Bow = Stand.With(p => { p.HipX = -14; p.HipY = -50; p.Lean = 80; p.HeadRot = 26; p.HX = 2; p.HY = 5; p.NX = -9; p.FX = 9; p.HNX = -33; p.HNY = -17; p.HFX = 6; p.HFY = 24; });
    public static readonly ManPose Crouch = Stand.With(p => { p.HipX = -9; p.HipY = -27; p.Lean = 34; p.HeadRot = -16; p.HX = 2; p.NX = -15; p.NR = 12; p.FX = 11; p.HNX = 15; p.HNY = -3; p.HFX = 21; p.HFY = -8; });
    /// <summary>In the air, both claws high, knees drawn up.</summary>
    public static readonly ManPose Leap = Stand.With(p => { p.OffY = -20; p.HipX = -4; p.HipY = -42; p.Lean = 16; p.HeadRot = -8; p.NX = -20; p.NY = -8; p.NR = 58; p.FX = 8; p.FY = -20; p.FR = 24; p.HNX = 12; p.HNY = -27; p.HFX = 24; p.HFY = -25; p.CN = .45; p.CF = .45; p.Through = true; });
    public static readonly ManPose True = Stand.With(p => { p.Suit = ManSuit.Torn; p.Glasses = ManGlass.Broken; p.Wings = 1; p.HipX = -4; p.HipY = -44; p.Lean = 10; p.HeadRot = -8; p.HX = 2; p.NX = -17; p.FX = 15; p.HNX = 24; p.HNY = 14; p.HFX = 32; p.HFY = -8; p.CN = .55; p.CF = .7; p.Mouth = true; });

    public static List<ManPose> LookPoses() => new()
    {
        Stand, Stand.With(p => { p.HNX = 6; p.HNY = 10; p.HFX = 10; p.HFY = 6; p.Lean = 2; p.HeadRot = 4; }), Strike, Bow,
        Stand.With(p => { p.View = p.Face = ManView.Front; p.HipX = 0; p.Lean = 0; p.NX = -7; p.FX = 7; p.HNX = 2; p.HNY = 8; p.HFX = -2; p.HFY = 8; }), Stand.With(p => { p.View = p.Face = ManView.Back; p.HipX = 0; p.Lean = 0; p.NX = -7; p.FX = 7; p.HNX = -4; p.HNY = 24; p.HFX = 4; p.HFY = 24; }), True, Stand.With(p => p.Suit = ManSuit.Vest)
    };
}

/// <summary>Mainstream Mantis: still, then over before you saw it. This file holds the tools of the animator, his effects and everything that is not an attack. No clip may be longer than 20 frames: the strip would be wider than the importer allows.</summary>
public static partial class MantisClips
{
    const int Floor = ManRig.Ground, W = ManRig.W, H = ManRig.H, CX = ManRig.CX;
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Ease(double t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); }
    /// <summary>Where every attack starts and ends; the true form stands differently.</summary>
    static ManPose Home = Stand;
    internal static Clip Make(string n, int fps, bool loop, IEnumerable<ManPose> list, ManSuit suit = ManSuit.Jacket)
    {
        var p = list.Select(q => { if (q == null) return q; q = q.Copy(); if (suit == ManSuit.Vest) q.Suit = suit; else if (suit == ManSuit.Torn) Tear(q); return q; }).ToArray(); if (p.Length > 20) throw new Exception(n + " is too long for a texture"); ManCloth.Run(p, fps, loop); return new(n, fps, loop, p.AsParallel().AsOrdered().Select(q => q == null ? new Fig(W, H) : ManRig.Draw(q)).ToList());
    }
    /// <summary>Key poses on frames, eased between; neighbours are a snap. nudge adds life, fx paints over the finished frame, before under it. A null key is an empty stage.</summary>
    static ManPose[] Act(int n, (int at, ManPose pose)[] keys, Action<int, Fig, ManRig> fx = null, Action<int, ManPose> nudge = null, Action<int, Fig, ManRig> before = null)
    {
        // the true form keeps its wings through every mix of two poses
        if (Home.Suit == ManSuit.Torn) keys = keys.Select(k => (k.at, k.pose == null || k.pose.Suit == ManSuit.Torn ? k.pose : k.pose.With(Tear))).ToArray();
        var o = new ManPose[n];
        for (int i = 0; i < n; i++)
        {
            int k = 0; while (k + 1 < keys.Length && keys[k + 1].at <= i) k++; var a = keys[k]; var b = keys[Math.Min(k + 1, keys.Length - 1)]; int f = i; if (a.pose == null) { if (fx != null) o[i] = Nobody((g, r) => fx(f, g, r)); continue; }
            var p = a.at == b.at || b.pose == null || i <= a.at ? a.pose.With(_ => { }) : Mix(a.pose, b.pose, Ease((i - a.at) / (double)(b.at - a.at))); nudge?.Invoke(i, p); if (fx != null) p.After = (g, r) => fx(f, g, r); if (before != null) p.Before = (g, r) => before(f, g, r); o[i] = p;
        }
        return o;
    }
    static ManPose Nobody(Action<Fig, ManRig> fx) { var p = Stand.With(q => { q.OffX = 9000; q.Through = true; }); p.After = fx; return p; }

    public static IEnumerable<Clip> All()
    {
        foreach (var c in Common(ManSuit.Jacket)) yield return c; yield return Make("intro", 7, false, Intro()); yield return Make("phase", 16, false, Phase()); yield return Make("defeat", 8, false, Defeat()); yield return Make("tumble", 16, true, Tumble()); yield return Make("rise", 20, false, Rise());
        foreach (var c in Attacks(ManSuit.Jacket)) yield return c;
    }
    /// <summary>Everything, with the names the game uses. A clip that exists in several forms has the prefix of its form, one that exists in one form only has none.</summary>
    public static IEnumerable<Clip> Everything() => All().Concat(Vest().Select(c => c.Name.Contains("stolen") ? c : c with { Name = "vest_" + c.Name })).Concat(Throne()).Concat(Torn().Select(c => c.Name.Contains("swarm") || c.Name.Contains("final_cut") ? c : c with { Name = "true_" + c.Name }));
    /// <summary>Act 5: the jacket is off. Same names, so the game only changes the set.</summary>
    public static IEnumerable<Clip> Vest() { foreach (var c in Common(ManSuit.Vest)) yield return c; yield return Make("phase", 14, false, JacketOff()); foreach (var c in Sway(ManSuit.Vest)) yield return c; foreach (var c in Stolen()) yield return c; }
    static IEnumerable<Clip> Common(ManSuit s) { yield return Make("idle", 9, true, Idle(), s); yield return Make("walk", 12, true, Walk(), s); yield return Make("turn", 20, false, Turn(), s); yield return Make("recover", 10, true, Recover(), s); yield return Make("stagger", 14, false, Stagger(), s); }

    // ---- effects: gold, glints, thin diagonals ------------------------------------------------------------------------------
    internal static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }
    static void Put(Fig g, double x, double y, Rgba c, bool behind = false) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); if (i > 1 && i < W - 2 && j > 1 && j < Floor && (!behind || g.C.Get(i, j).A == 0)) g.C.Set(i, j, c); }
    static void Line(Fig g, Pt a, Pt b, Rgba c, bool behind = false) { int n = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))) + 1; for (int i = 0; i <= n; i++) { Pt p = Geo.Mix(a, b, (double)i / n); Put(g, p.X, p.Y, c, behind); } }
    /// <summary>The signal: a long thin star.</summary>
    static void Glint(Fig g, Pt c, int r) { for (int i = -r; i <= r; i++) { Rgba k = Math.Abs(i) <= r * .5 ? White : GoldC; Put(g, c.X + i, c.Y, k); if (Math.Abs(i) <= r * .8) Put(g, c.X, c.Y + i, k); if (Math.Abs(i) <= r / 4) { Put(g, c.X + i, c.Y + i, White); Put(g, c.X + i, c.Y - i, White); Put(g, c.X + i, c.Y + 1, White); Put(g, c.X + 1, c.Y + i, White); } } }
    static Pt Eyes(ManRig r) => r.HP(13, 11);
    /// <summary>The cut of a claw: hard white edge, gold body, thin and even. fade eats it from the tail.</summary>
    static void Arc(Fig g, Pt c, double rx, double ry, double tilt, double from, double to, double w, bool behind = false, double fade = 0)
    {
        double span = Math.Abs(to - from); int dir = Math.Sign(to - from);
        for (int y = 2; y < Floor; y++) for (int x = 2; x < W - 2; x++)
        {
            Pt q = (new Pt(x + .5, y + .5) - c).Rotate(-tilt); double u = q.X / rx, v = q.Y / ry, rad = Math.Sqrt(u * u + v * v); if (rad > 1 || rad < .15) continue; double t = ((Math.Atan2(v, u) * 57.29578 - from) * dir % 360 + 360) % 360 / span; if (t > 1 || t < fade) continue; t = (t - fade) / (1 - fade);
            double s = Math.Sqrt(q.X * q.X + q.Y * q.Y), inward = (1 - rad) * s / Math.Max(.01, rad), fat = w * Math.Pow(Math.Sin(Math.PI * Math.Pow(t, 1.5)), .8); if (inward > fat) continue; double k = inward / Math.Max(.6, fat); Put(g, x, y, k < .4 ? White : k < .62 ? Champagne : k < .85 ? GoldC : DeepGold, behind);
        }
    }
    static void Streaks(Fig g, double x, double y0, double y1, int n, int k, double len) { for (int i = 0; i < n; i++) { double y = y0 + (y1 - y0) * i / Math.Max(1, n - 1), l = len * (.4 + Noise(i, k) / 420.0), s = x - Noise(i, k + 3) / 9.0; for (double u = 0; u < l; u++) Put(g, s - u, y, u < l * .4 ? White : u < l * .7 ? Champagne : DeepGold, true); } }
    static void Sparks(Fig g, Pt c, int n, double r, int seed, double from = 0, double to = 360, bool behind = false) { for (int i = 0; i < n; i++) { double a = from + (to - from) * (i + Noise(i, seed) / 400.0) / n, d = r * (.55 + Noise(i, seed + 4) / 560.0); Pt p = c + Geo.Dir(a, d); if (p.Y > Floor - 2) p = p with { Y = Floor - 2 }; Line(g, p, p + Geo.Dir(a, 3 + i % 3 * 2), i % 3 == 0 ? White : i % 3 == 1 ? GoldC : Champagne, behind); } }
    static void Dust(Fig g, double x, int k, double w = 20) { for (int i = 0; i < 12; i++) { double s = i % 2 == 0 ? 1 : -1, d = w * .4 + k * 5 + Noise(i, 3) / 16.0, r = Math.Max(0, 3.4 - k * .7 - i % 3 * .6); for (double y = -r; y <= r; y++) for (double z = -r; z <= r; z++) if (y * y + z * z <= r * r) Put(g, x + s * d + z, Floor - 3 - k * (i % 3) + y, y < 0 ? Pearl : Rgba.Hex("B7BBAA"), true); } }
    /// <summary>A sheet of small print, turning in the air.</summary>
    static void Paper(Fig g, Pt c, double t, bool behind = false) { double a = Math.Sin(t * 6.283) * 28, w = 3 + Math.Abs(Math.Cos(t * 6.283)) * 4; for (double y = -7; y <= 7; y += .5) for (double x = -w; x <= w; x += .5) { Pt q = c + new Pt(x, y).Rotate(a); bool edge = Math.Abs(x) > w - 1 || Math.Abs(y) > 6; Put(g, q.X, q.Y, edge ? DeepGold : ((int)(y + 20) % 3 == 0 && Math.Abs(x) < w - 1.6 && y < 3) ? Rgba.Hex("8A8878") : y > 4 && x > 0 ? GoldC : Ivory, behind); } }
    /// <summary>Roses and gold flakes from the last row.</summary>
    static void Applause(Fig g, double t) { for (int i = 0; i < 9; i++) { double u = (t + Noise(i, 5) / 255.0) % 1, x = CX - 70 + i * 17.5 + Math.Sin(u * 7 + i) * 4, y = 34 + u * 130; if (u > .97) continue; if (i % 3 == 0) { foreach (var (a, b) in new[] { (0, 0), (1, 0), (0, 1), (1, 1), (-1, 0), (0, -1), (-1, 1), (1, -1), (0, 2) }) Put(g, x + a, y + b, a + b <= 0 ? Rgba.Hex("FF9CC0") : Rgba.Hex("D83C78"), true); for (int q = 2; q < 7; q++) Put(g, x + (q > 4 ? 1 : 0), y + q, Green, true); Put(g, x + 2, y + 4, Green, true); } else { Put(g, x, y, i % 2 == 0 ? GoldC : White, true); Put(g, x + 1, y, GoldC, true); if ((int)(u * 16 + i) % 2 == 0) { Put(g, x, y + 1, Champagne, true); Put(g, x + 1, y + 1, GoldC, true); } } } }
    static void Dizzy(Fig g, Pt c, double t) { for (int i = 0; i < 4; i++) { double a = (t + i / 4.0) * Math.PI * 2; Pt p = c + new Pt(Math.Cos(a) * 21, Math.Sin(a) * 5); bool b = Math.Sin(a) < 0; if (i % 2 == 0) { foreach (var (x, y) in new[] { (0, -2), (0, -1), (-2, 0), (-1, 0), (0, 0), (1, 0), (2, 0), (0, 1), (0, 2) }) Put(g, p.X + x, p.Y + y, x == 0 && y == 0 ? White : GoldC, b); } else Disc(g, p, 3.4, 1 + Math.Abs(Math.Cos(t * 9 + i)) * 2.4, b); } }
    /// <summary>A small gold record.</summary>
    static void Disc(Fig g, Pt c, double r, double ry, bool behind = false) { for (double y = -ry; y <= ry; y += .5) for (double x = -r; x <= r; x += .5) { var k = MantisLook.Disc(x / r, y / ry, r, -60, Gold, DarkGreen); if (k.A > 0) Put(g, c.X + x, c.Y + y, k, behind); } }

    // ---- standing, walking, turning -------------------------------------------------------------------------------------------
    // Almost nothing: the sway of a leaf. Once he tugs at a cuff.
    static IEnumerable<ManPose> Idle()
    {
        for (int i = 0; i < 20; i++)
        {
            double t = i / 20.0, s = Sin(t), c = i is >= 11 and <= 16 ? Math.Sin((i - 10) / 7.0 * Math.PI) : 0; int k = i;
            yield return Stand.With(p => { p.Lean += s * 1.6; p.HX = Sin(t - .1) * .8; p.HeadRot = Sin(t - .15) * 2.4 + c * 9; p.HNY += Sin(t - .1) * .8; p.HFY += Sin(t - .2) * .8 + c * 6; p.HFX -= c * 5; p.HNX += c * 1.5 + (k is 13 or 15 ? 1.4 : 0); p.HNY += c * 3; p.Glasses = k == 5 ? ManGlass.Glint : ManGlass.On; });
        }
    }
    // Long, slow steps, the head on one level: he has all the time in the world.
    static IEnumerable<ManPose> Walk()
    {
        (double x, double y, double r) Foot(double t) { t -= Math.Floor(t); if (t < .6) { double u = t / .6; return (20 - u * 40, 0, Math.Max(0, u - .7) * 90 - Math.Max(0, .14 - u) * 130); } double s = (t - .6) / .4; return (-20 + Ease(s) * 40, -Math.Sin(s * Math.PI) * 9, 30 * (1 - s) - 18 * s * s); }
        for (int i = 0; i < 16; i++)
        {
            double t = i / 16.0; var n = Foot(t); var f = Foot(t + .5); yield return Stand.With(p => { p.HipX = -1; p.HipY = -48.5 - Math.Abs(Sin(t)) * 1.6; p.Lean = 2 + Sin(t * 2) * .8; p.NX = n.x; p.NY = n.y; p.NR = n.r; p.FX = f.x; p.FY = f.y; p.FR = f.r; p.HNX = -9 + Sin(t + .1) * 3; p.HNY = 26; p.HFX = 21; p.HFY = 2 + Sin(t * 2) * .7; p.NearBehind = false; p.HeadRot = 2; p.WindX = -.5; });
        }
    }
    static readonly ManPose Ahead = Stand.With(p => { p.View = p.Face = ManView.Front; p.HipX = 0; p.Lean = 0; p.NX = -7; p.FX = 7; p.HNX = 2; p.HNY = 8; p.HFX = -2; p.HFY = 8; }), Behind = Stand.With(p => { p.View = p.Face = ManView.Back; p.HipX = 0; p.Lean = 0; p.NX = -7; p.FX = 7; p.HNX = -3; p.HNY = 27; p.HFX = 3; p.HFY = 27; });
    // The head swivels alone, as only a mantis can. The body follows on its heel.
    static IEnumerable<ManPose> Turn()
    {
        var old = Stand.With(p => p.Flip = true); yield return old; yield return old.With(p => { p.HeadFlip = true; p.HeadRot = -4; }); yield return old.With(p => { p.HeadFlip = true; p.HeadRot = -4; p.HipY = -50; }); yield return Ahead.With(p => { p.HipY = -50; p.Face = ManView.Side; });
        yield return Ahead.With(p => { p.HipY = -50; p.Face = ManView.Side; p.NX = -4; p.FX = 4; }); yield return Stand.With(p => { p.HipY = -50; p.Lean = 0; p.NX = -5; p.FX = 5; p.WindX = -1; }); yield return Stand.With(p => p.HNY += 2); yield return Stand;
    }

    // ---- the entrance ------------------------------------------------------------------------------------------------------------
    static IEnumerable<ManPose> Intro()
    {
        // from behind: one arm bent, he reads the time over his shoulder; a slow turn; the light runs over the glasses; both claws fall open, and fold again
        var time = Behind.With(p => { p.HNX = -16; p.HNY = 2; p.HeadRot = -10; p.HX = -2; p.Watch = true; }); var prof = Stand.With(p => { p.Flip = true; p.HNX = 16; p.HNY = 4; p.HFX = 22; p.HFY = 24; p.Watch = true; p.HeadRot = 20; p.HX = 2; });
        var low = Stand.With(p => { p.HNX = -5; p.HNY = 28; p.HFX = 12; p.HFY = 27; p.Lean = -6; p.HeadRot = 4; }); var open = Stand.With(p => { p.HipY = -47; p.Lean = -8; p.HeadRot = 4; p.NX = -14; p.FX = 13; p.HNX = -20; p.HNY = 4; p.HFX = 29; p.HFY = -8; p.CN = p.CF = 1; });
        return Act(20, new[] { (0, Behind), (2, Behind), (3, time), (5, time.With(p => p.HeadRot = -16)), (6, prof), (8, prof.With(p => p.HeadRot = 24)), (9, Ahead.With(p => { p.HNX = -4; p.HNY = 27; p.HFX = 4; p.HFY = 27; })), (10, low), (13, low.With(p => p.HeadRot = 0)), (14, open.With(p => { p.CN = p.CF = 1; p.HipY = -45; })), (17, open), (19, Stand) },
            (i, g, r) => { if (i is >= 11 and <= 13) Glint(g, Eyes(r) + new Pt((i - 11) * 9, 0), new[] { 6, 12, 5 }[i - 11]); if (i is 4 or 7) Glint(g, r.HaN + new Pt(i == 4 ? 0 : -4, 3), 4); if (i is 14 or 15) { Glint(g, r.TipN, 8 - (i - 14) * 3); Glint(g, r.TipF, 8 - (i - 14) * 3); } if (i == 14) { Arc(g, r.HaN, 37, 37, 0, 20, 200, 7, true); Arc(g, r.HaF, 37, 37, 0, 120, -30, 7, true); } },
            (i, p) => { if (i is 11 or 12) p.Glasses = ManGlass.Glint; });
    }
    // A new act: a speck of dust on the sleeve. Gone. Where were we?
    static IEnumerable<ManPose> Phase()
    {
        var look = Stand.With(p => { p.HFX = 23; p.HFY = 9; p.HNX = 13; p.HNY = 3; p.HeadRot = 20; p.HX = 2; p.HY = 1; p.Lean = 0; }); var a = look.With(p => { p.HNX = 25; p.HNY = 7; }); var b = look.With(p => { p.HNX = 13; p.HNY = 12; });
        var tie = Stand.With(p => { p.Lean = -7; p.HeadRot = -8; p.HNX = 12; p.HNY = 6; p.HFX = -4; p.HFY = 29; });
        return Act(20, new[] { (0, Stand.With(p => { p.HipX = -7; p.Lean = -10; })), (3, look), (5, b), (6, a), (8, b), (9, a), (11, a), (14, tie), (17, tie.With(p => { p.HNY = 3; p.HeadRot = -10; })), (19, Stand) }, (i, g, r) => { if (i is >= 6 and <= 10) Sparks(g, r.HaF + new Pt(-2, 2), 6, 5 + (i - 6) % 3 * 6, 3, 180, 330); if (i is 15 or 16) Glint(g, Eyes(r), i == 15 ? 10 : 5); }, (i, p) => { if (i == 15) p.Glasses = ManGlass.Glint; });
    }

    // ---- open to be hit --------------------------------------------------------------------------------------------------------------
    static IEnumerable<ManPose> Recover()
    {
        for (int i = 0; i < 16; i++) { double t = i / 16.0, b = Sin(t * 2); var p = Bow.With(q => { q.Lean += b * 2.6; q.HeadRot += Sin(t * 2 - .15) * 4; q.HFY += Sin(t * 2 - .1) * 2; q.HFX += b * 1.2; q.HY += b * .8; }); p.Before = (g, r) => { }; p.After = (g, r) => Applause(g, t); yield return p; }
    }
    static IEnumerable<ManPose> Stagger()
    {
        var hit = Stand.With(p => { p.HipX = -10; p.HipY = -48; p.Lean = -24; p.HeadRot = -22; p.HX = -3; p.NX = -13; p.FX = 16; p.FY = -8; p.FR = -28; p.HNX = 14; p.HNY = -20; p.HFX = 28; p.HFY = -14; p.CN = .5; p.CF = .6; p.Glasses = ManGlass.Askew; p.Mouth = true; });
        // legs crossed like a pair of scissors, arms that forgot what they were for
        var fwd = Stand.With(p => { p.HipX = 2; p.HipY = -45; p.Lean = 26; p.HeadRot = 22; p.HX = 3; p.HY = 4; p.NX = 15; p.NR = 6; p.FX = -13; p.FR = 22; p.HNX = 4; p.HNY = 33; p.HFX = 14; p.HFY = 30; p.CN = .3; p.CF = .4; p.Glasses = ManGlass.Askew; p.Mouth = true; }); var back = fwd.With(p => { p.HipX = -5; p.Lean = -15; p.HeadRot = -14; p.HX = -3; p.HY = 1; p.HNX = -8; p.HNY = 30; p.HFX = 16; p.HFY = 27; }); var rest = fwd.With(p => { p.HipX = -2; p.Lean = 14; p.HeadRot = 12; });
        return Act(18, new[] { (0, hit), (1, hit.With(p => { p.HipX = -14; p.Lean = -30; })), (4, fwd), (5, fwd), (9, back), (10, back), (14, rest), (17, rest) }, (i, g, r) => { if (i < 3) Sparks(g, r.HP(22, 14), 9, 20 + i * 11, 5); else Dizzy(g, r.HP(18, 0) - new Pt(0, 6), i / 9.0); }, (i, p) => { if (i > 3) { p.HeadRot += Sin(i / 7.0) * 8; p.HipX += Sin(i / 7.0) * 2; } });
    }
    // The end of the polished man: he reels, tries to straighten his tie, and folds up like a deck chair.
    static IEnumerable<ManPose> Defeat()
    {
        var reel = Stand.With(p => { p.HipX = -9; p.HipY = -50; p.OffY = -4; p.Lean = -26; p.HeadRot = -24; p.HX = -3; p.NX = -12; p.NR = 20; p.FX = 15; p.FY = -12; p.FR = -24; p.HNX = 10; p.HNY = -24; p.HFX = 27; p.HFY = -18; p.CN = .8; p.CF = .8; p.Glasses = ManGlass.Askew; p.Mouth = true; });
        var tie = Stand.With(p => { p.HipX = -4; p.HipY = -44; p.Lean = 10; p.HeadRot = 12; p.HY = 2; p.NX = -13; p.FX = 12; p.HNX = 12; p.HNY = 7; p.HFX = 14; p.HFY = 28; p.Glasses = ManGlass.Askew; }); var knee = Stand.With(p => { p.HipX = -6; p.HipY = -24; p.Lean = 16; p.HeadRot = 16; p.HX = 2; p.HY = 3; p.NX = -31; p.NY = -1; p.NR = 74; p.FX = 13; p.HNX = 9; p.HNY = 17; p.HFX = 19; p.HFY = 24; p.Glasses = ManGlass.Askew; });
        var down = knee.With(p => { p.HipX = -10; p.HipY = -11; p.Lean = 66; p.HeadRot = 40; p.HY = 6; p.FX = 20; p.FY = -1; p.FR = 0; p.HNX = 22; p.HNY = 24; p.HFX = 32; p.HFY = 20; p.CN = .5; p.CF = .6; p.Glasses = ManGlass.Broken; });
        return Act(20, new[] { (0, reel), (1, reel.With(p => { p.OffY = -8; p.Lean = -32; })), (3, tie), (6, tie.With(p => p.HNY = 4)), (9, knee), (12, knee.With(p => { p.HeadRot = 6; p.HNX = 14; p.HNY = 10; })), (15, down), (19, down.With(p => { p.HeadRot = 44; p.HipY = -10; })) },
            (i, g, r) => { if (i < 3) Sparks(g, r.T(0, -20), 14, 22 + i * 14, 5); if (i >= 3) for (int k = 0; k < 3; k++) { double u = i - 3 - k * 2.4; if (u < 0) continue; Pt at = r.T(0, -28) + new Pt((k - 1) * 20 + u * (k - 1) * 3, -8 + u * u * 1.4 - u * 5); if (at.Y < Floor - 3) Disc(g, at, 4.5, 1 + Math.Abs(Math.Cos(u * 1.3)) * 3.4); else Disc(g, new(CX + (k - 1) * 44 + 8, Floor - 3), 4.5, 1.4); } if (i is 15 or 16) Dust(g, CX + 8, i - 15, 34); }, (i, p) => { if (i is 4 or 5) p.HNX += i % 2 * 1.5; });
    }
    // Head over heels, and still one hand on the tie.
    static IEnumerable<ManPose> Tumble()
    {
        for (int i = 0; i < 12; i++)
        {
            double t = i / 12.0, a = Sin(t * 2), b = Sin(t * 2 + .25); var p = Stand.With(q => { q.OffY = -34; q.HipX = 0; q.HipY = -46; q.Spin = i * 30; q.Lean = a * 9; q.HeadRot = -20 + b * 10; q.NX = -14 - a * 6; q.NY = -10; q.NR = 30; q.FX = 14 + b * 6; q.FY = -16; q.FR = 20; q.HNX = 11; q.HNY = 8; q.HFX = 30; q.HFY = -8 + b * 12; q.CF = .4 + a * .3; q.WindY = -3; q.Fall = -.2; q.Flutter = 2; q.Glasses = ManGlass.Askew; q.Mouth = true; q.Through = true; });
            p.After = (g, r) => { for (int j = 0; j < 9; j++) { double u = ((1 - t) * 2 + j / 9.0) % 1; Pt c = new(CX - 84 + j * 21, 8 + u * 150); if (j % 3 == 0) Paper(g, c, t * 2 + j * .3, true); else if (j % 3 == 1) Disc(g, c, 4, 1 + Math.Abs(Math.Cos(t * 12.566 + j)) * 3, true); else Line(g, c, c + new Pt(0, 9), Champagne, true); } }; yield return p;
        }
    }
    // Down, and gone through the ceiling: he does not take the stairs.
    static IEnumerable<ManPose> Rise()
    {
        var shoot = Leap.With(p => { p.Lean = 2; p.HeadRot = -20; p.HNX = 2; p.HNY = -35; p.HFX = 8; p.HFY = -36; p.CN = p.CF = 0; p.NX = -6; p.FX = 3; p.NY = 3; p.FY = 0; p.NR = p.FR = 60; p.HipY = -52; p.WindY = 5; p.Fall = 2; }); return Act(8, new[] { (0, Crouch.With(p => p.HipY = -30)), (1, Crouch), (2, Crouch.With(p => p.HipY = -23)), (3, shoot.With(p => p.OffY = -14)), (4, shoot.With(p => p.OffY = -22)), (5, null), (7, null) }, (i, g, r) => { if (i >= 3) { Column(g, CX, i - 3); Dust(g, CX, i - 3, 18); } });
    }
    static void Column(Fig g, double x, int k) { double w = new[] { 3.0, 6, 5, 2.4, 1 }[Math.Min(4, k)]; for (int y = 3; y < Floor - 2; y++) for (double i = -w; i <= w; i++) { double e = Math.Abs(i) / w; if (k == 0 && y < 60 || k > 1 && Noise(y / 6, (int)i) < (k - 1) * 80) continue; Put(g, x + i, y, e < .4 ? White : e < .75 ? Champagne : GoldC, true); } }
}
