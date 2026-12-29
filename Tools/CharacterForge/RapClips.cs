using ForgeCore;
using static CharacterForge.RapPose;
using static CharacterForge.RapLook;
using static CharacterForge.RapBase;
namespace CharacterForge;

/// <summary>MC Bamboo: heavy, soft, late on purpose. This file holds the tools of the animator, his effects and everything that is not an attack.</summary>
public static partial class RapClips
{
    const int Floor = RapRig.Ground, W = RapRig.W, CX = RapRig.CX;
    static readonly Rgba Dust = Rgba.Hex("565E6C"), DustHi = Rgba.Hex("8A94A2");
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Cos(double t) => Math.Cos(t * Math.PI * 2);
    static double Ease(double t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); }
    static Clip Make(string n, int fps, bool loop, IEnumerable<RapPose> p) => new(n, fps, loop, p.ToArray().AsParallel().AsOrdered().Select(q => q == null ? new Fig(W, RapRig.H) : RapRig.Draw(q)).ToList());

    /// <summary>Unity imports textures up to 8192 pixels wide: a strip may hold 32 of these cells at most. Long clips are drawn finer and thinned out here.</summary>
    static IEnumerable<RapPose> Without(IEnumerable<RapPose> p, params int[] drop) => p.Where((_, i) => !drop.Contains(i));

    /// <summary>Key poses on frames; what lies between is eased. Two keys on neighbouring frames are a snap. nudge adds the breathing, fx paints over the finished frame.</summary>
    static RapPose[] Act(int n, (int at, RapPose pose)[] keys, Action<int, Fig, RapRig> fx = null, Action<int, RapPose> nudge = null, Action<int, Fig, RapRig> before = null)
    {
        var o = new RapPose[n];
        for (int i = 0; i < n; i++)
        {
            int k = 0; while (k + 1 < keys.Length && keys[k + 1].at <= i) k++; var a = keys[k]; var b = keys[Math.Min(k + 1, keys.Length - 1)]; if (a.pose == null) { if (true) { o[i] = null; continue; } }
            var p = a.at == b.at || b.pose == null || i <= a.at ? a.pose.With(_ => { }) : Mix(a.pose, b.pose, Ease((i - a.at) / (double)(b.at - a.at))); int f = i; nudge?.Invoke(i, p); if (fx != null) p.After = (g, r) => fx(f, g, r); if (before != null) p.Before = (g, r) => before(f, g, r); o[i] = p;
        }
        return o;
    }
    /// <summary>Head on the beat: drops fast, comes back slowly. Two beats in one unit of t.</summary>
    static double Nod(double t) { double u = t * 2 - Math.Floor(t * 2); return u < .25 ? Math.Sin(u / .25 * Math.PI / 2) : Math.Pow(Math.Cos((u - .25) / .75 * Math.PI / 2), 1.3); }
    static void Groove(RapPose p, double t, double amp = 1)
    {
        double n = Nod(t) * amp, late = Nod(t - .06) * amp; p.HY += 3.4 * n; p.HX += 1.6 * n; p.HeadRot += 8 * n; p.HipY += 1.6 * late; p.Belly += (Nod(t - .1) - .4) * 2.4 * amp; p.Shrug -= 1.6 * late; p.Cord = t;
    }

    public static IEnumerable<Clip> All()
    {
        yield return Make("idle", 12, true, Idle()); yield return Make("walk", 12, true, Walk()); yield return Make("turn", 14, false, Turn()); yield return Make("intro", 9, false, Without(Intro(), 2, 5, 8, 12, 15, 18, 27, 30, 34, 41)); yield return Make("phase", 12, false, Phase());
        yield return Make("recover", 8, true, Recover()); yield return Make("stagger", 12, false, Stagger()); yield return Make("defeat", 8, false, Without(Defeat(), 2, 9, 12, 14, 17, 30, 35, 37)); yield return Make("cypher", 12, true, Cypher());
        foreach (var c in Attacks()) yield return c;
    }

    // ---- effects: paint strokes, splats, chunky sound ---------------------------------------------------
    static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }
    static void Put(Fig g, double x, double y, Rgba c, bool behind = false) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); if (i > 1 && i < W - 2 && j > 1 && j < Floor && (!behind || g.C.Get(i, j).A == 0)) g.C.Set(i, j, c); }
    static void Line(Fig g, Pt a, Pt b, Rgba c, bool behind = false, int thick = 1) { int n = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))) + 1; bool flat = Math.Abs(b.X - a.X) > Math.Abs(b.Y - a.Y); for (int i = 0; i <= n; i++) { Pt p = Geo.Mix(a, b, (double)i / n); for (int k = 0; k < thick; k++) Put(g, p.X + (flat ? 0 : k), p.Y + (flat ? k : 0), c, behind); } }
    static void Ball(Fig g, Pt c, double r, Rgba k, bool behind = false) { for (int y = (int)-r - 1; y <= r + 1; y++) for (int x = (int)-r - 1; x <= r + 1; x++) if (x * x + y * y <= r * r + .3) Put(g, c.X + x, c.Y + y, k, behind); }
    /// <summary>A brush stroke in the air: cream edge, gold body, spray drops flying off its end.</summary>
    static void Swing(Fig g, Pt c, double rx, double ry, double tilt, double from, double to, double w, bool behind = false, bool faint = false)
    {
        var t = new Fig(W, RapRig.H); t.Smear(c, rx, ry, tilt, from, to, w, faint ? GoldC : Cream, faint ? BrassC : GoldC, faint ? Brass.Dark : BrassC);
        for (int y = 0; y < RapRig.H; y++) for (int x = 0; x < W; x++) { var k = t.C.Get(x, y); if (k.A > 0) Put(g, x, y, k, behind); }
        for (int i = 0; i < (faint ? 7 : 16); i++) { double s = .35 + Noise(i, (int)from & 63) / 400.0, a = (from + (to - from) * Math.Min(1, s + .08)) * Math.PI / 180, o = 3 + Noise(i, 5) / 30.0; Pt p = c + new Pt(Math.Cos(a) * (rx + o), Math.Sin(a) * (ry + o * .7)).Rotate(tilt); Ball(g, p, i % 4 == 0 ? 1.4 : .6, i % 3 == 0 ? Lime : i % 3 == 1 ? GoldC : Cream, behind); }
    }
    static void Puffs(Fig g, double x, double half, int n, int k, double high)
    { for (int i = 0; i < n; i++) { double u = (i + .5) / n * 2 - 1, r = 5 - k * .9 + Noise(i, 3) / 130.0; if (r < 1) continue; Pt p = new(x + u * half * (.75 + k * .14), Floor - 2 - high * (Noise(i, 7) / 255.0) * (.4 + k * .3)); Ball(g, p, r, Dust, true); Ball(g, p - new Pt(1, 1.4), r * .55, DustHi, false); } }
    static void Chips(Fig g, Pt c, int n, double r, int k, int seed) { for (int i = 0; i < n; i++) { double a = -170 + 160.0 * i / Math.Max(1, n - 1) + Noise(i, seed) / 20.0, d = r * (.5 + Noise(i, seed + 1) / 400.0) * (.5 + k * .28); Pt p = c + new Pt(Math.Cos(a / 57.3) * d, Math.Sin(a / 57.3) * d * .8 + k * k * 1.3); if (p.Y > Floor - 2) p = p with { Y = Floor - 2 }; Ball(g, p, i % 3 == 0 ? 1.5 : .8, i % 4 == 0 ? Cream : i % 4 == 1 ? Fog : i % 4 == 2 ? Lime : Concrete); } }
    /// <summary>Paint burst: spiky, lopsided, cream core.</summary>
    static void Splat(Fig g, Pt c, double r, int seed, Rgba col, bool behind = false)
    {
        for (int y = (int)-r * 2; y <= r * 2; y++) for (int x = (int)-r * 2; x <= r * 2; x++)
        {
            double d = Math.Sqrt(x * x + y * y), a = Math.Atan2(y, x) / Math.PI * 180 + 180; int s = (int)(a / 30) % 12; double f = (a % 30) / 30, spike = r * (.62 + (Noise(s, seed) / 255.0 * .9) * Math.Pow(1 - Math.Abs(f * 2 - 1), 1.5)); if (d > spike) continue;
            Put(g, c.X + x, c.Y + y, d < spike * .42 ? White : d < spike * .72 ? Cream : col, behind);
        }
        for (int i = 0; i < 7; i++) { Pt p = c + Geo.Dir(Noise(i, seed + 9) * 1.41, r * (1.35 + Noise(i, seed + 4) / 400.0)); Ball(g, p, i % 2 == 0 ? 1.3 : .6, col, behind); }
    }
    /// <summary>Chunky brackets of sound, thicker the further they get.</summary>
    static void Sound(Fig g, Pt c, double dir, int n, double r0, int k, Rgba a, Rgba b)
    { for (int j = 0; j < n; j++) { double r = r0 + j * 7 + k * 2; for (double q = -34; q <= 34; q += 1.2) for (double t = 0; t < 1.6 + j * .7; t += .5) { Pt p = c + Geo.Dir(dir + q, r + t); Put(g, p.X, p.Y, j % 2 == 0 ? a : b); } } }
    static void Streaks(Fig g, double x, double half, double y0, double y1, int n, int k) { for (int i = 0; i < n; i++) { double px = x - half + 2 * half * i / (n - 1.0), l = 22 + Noise(i, k) / 4.0, y = y0 + (y1 - y0) * Noise(i, k + 9) / 255.0; Line(g, new(px, y), new(px, Math.Min(Floor - 2, y + l)), i % 4 == 0 ? Cream : i % 4 == 1 ? GoldC : i % 4 == 2 ? Fog : BrassC, true, i % 3 == 0 ? 2 : 1); } }
    static void Rush(Fig g, double x, double y0, double y1, int n, int k, double len) { for (int i = 0; i < n; i++) { double y = y0 + (y1 - y0) * i / Math.Max(1, n - 1), x1 = x - Noise(i, k) / 9.0, l = len * (.4 + Noise(i, k + 5) / 400.0); Line(g, new(Math.Max(3, x1 - l), y), new(x1, y), i % 3 == 0 ? Cream : i % 3 == 1 ? GoldC : BrassC, true); } }
    static void Gleam(Fig g, Pt c, int r) { for (int i = -r; i <= r; i++) { Rgba k = Math.Abs(i) <= r / 2 ? White : GoldC; Put(g, c.X + i, c.Y, k); Put(g, c.X, c.Y + i, k); if (Math.Abs(i) <= r / 3) { Put(g, c.X + i, c.Y + i, k); Put(g, c.X + i, c.Y - i, k); } } }
    /// <summary>A record in his paw, turned by a, seen flat or tilted.</summary>
    static void Disc(Fig g, Pt c, double r, double squash, double a, Rgba label)
    {
        for (int y = (int)-r - 1; y <= r + 1; y++) for (int x = (int)-r - 1; x <= r + 1; x++) { double v = y / squash, d = Math.Sqrt(x * x + v * v); if (d > r + 1) continue; double w = Math.Atan2(v, x) * 57.3 - a; bool shine = Math.Abs(((w % 180) + 270) % 180 - 90) < 14; Put(g, c.X + x, c.Y + y, d > r ? Ink : d > r - 1.2 ? (x + y < -r * .5 ? Cream : Fog) : d < 1 ? Ink : d < r * .36 ? label : shine ? Fog : (int)d % 3 == 0 ? Concrete : Rgba.Hex("1A1B22")); }
    }
    static void Can(Fig g, Pt h, double deg, Rgba col)
    {
        for (int y = -10; y <= 10; y++) for (int x = -10; x <= 10; x++) { Pt q = new Pt(x, y).Rotate(-deg); double u = q.X, v = q.Y; if (Math.Abs(u) > 4.2 || v < -8.5 || v > 8) continue; bool cap = v < -5; if (cap && Math.Abs(u) > 2.2) continue; Put(g, h.X + x, h.Y + y, Math.Abs(u) > 3.2 || v > 7 || v < -7.5 ? Ink : cap ? Cream : v < -3.5 ? Fog : u < -1.2 ? Cream : col); }
    }
    static void Chair(Fig g, double x)
    {
        Pt P(double a, double b) => new(CX + x + a, Floor + b); if (x < -84) return; Ramp m = Ramp.Of("0B0C10", "4A5262", "7D8796", "B4BCC6", "FFF3D6");
        foreach (var l in new[] { new[] { P(-38, -62), P(14, -1) }, new[] { P(-32, -1), P(19, -22) } }) g.Add(Mat.Metal, Ink, t => t.Ribbon(l, 1.5, 1.5).Form(m, 1, 0));
        g.Add(Mat.Metal, Ink, t => t.Shape(new[] { P(-48, -78), P(-42, -79), P(-33, -46), P(-39, -45) }).Form(Ramp.Of("0B0C10", "8A4A20", "FF8A3D", "FFB070", "FFF3D6"), 1, 1)); g.Add(Mat.Metal, Ink, t => t.Shape(new[] { P(-34, -23), P(24, -23), P(24, -18), P(-34, -18) }).Form(Ramp.Of("0B0C10", "8A4A20", "FF8A3D", "FFB070", "FFF3D6"), 1, 1));
    }

    // ---- standing and walking --------------------------------------------------------------------------------

    static IEnumerable<RapPose> Idle()
    {
        for (int i = 0; i < 16; i++) { double t = i / 16.0; yield return Stand.With(p => { Groove(p, t); double up = Math.Max(0, Sin(t * 2 - .55)); p.FR = -16 * up; p.FY = -1.5 * up; p.HipX = Sin(t) * 1.2; p.Lean += Sin(t) * 1.4; p.Face = i is >= 8 and < 14 ? RapFace.Shut : RapFace.Cool; }); }
    }
    static (double x, double y, double r) Step(double t) { t -= Math.Floor(t); if (t < .55) return (22 - 44 * t / .55, 0, t > .47 ? 14 : t < .06 ? -12 : 0); double s = (t - .55) / .45; return (-22 + 44 * Ease(s), -15 * Math.Sin(Math.PI * s), 24 * (1 - s) - 26 * Math.Sin(Math.PI * s * .9)); }
    // The strut: every step is a dip, shoulders roll against the hips, the staff rides on his shoulder.
    static IEnumerable<RapPose> Walk()
    {
        for (int i = 0; i < 16; i++) { double t = i / 16.0; var a = Step(t); var b = Step(t + .5); double s = Sin(t), dip = Nod(t + .02);
            yield return Stand.With(p => { p.Plant = 0; p.HipX = s * 3; p.HipY = -34 + dip * 4; p.Lean = 1 + Sin(t + .1) * 7; p.HX = 3 - Sin(t + .1) * 2 + dip; p.HY = dip * 3; p.HeadRot = dip * 8 - Sin(t + .1) * 5; p.Belly = (Nod(t - .1) - .4) * 4; p.Shrug = -dip * 1.5; p.NX = a.x - 5; p.NY = a.y; p.NR = a.r; p.FX = b.x + 5; p.FY = b.y; p.FR = b.r; p.HNX = 12 + s * 3; p.HNY = 17 - s * 2; p.EN = 1; p.Staff = 222 + s * 5; p.Grip = 16; p.Drag = 3 - dip * 3; p.Lift = dip * 2; p.Cord = t; p.Face = i is 3 or 4 or 5 ? RapFace.Shut : RapFace.Cool; }); }
    }
    // Pivots on one heel and lets the coat follow.
    static IEnumerable<RapPose> Turn()
    {
        var a = Stand.With(p => { p.Plant = 0; p.Staff = 262; p.HNX = -8; p.HNY = 14; });
        yield return a.With(p => { p.Flip = true; p.HipY = -28; p.Lean = 4; p.HeadRot = 8; p.HY = 3; });
        yield return a.With(p => { p.Flip = true; p.HipY = -33; p.NX = -8; p.FX = 7; p.FY = -4; p.Drag = -5; p.HeadRot = -8; p.Staff = 246; });
        yield return a.With(p => { p.Back = true; p.HipY = -34; p.NX = -8; p.FX = 8; p.NY = -5; p.Drag = 6; p.Lift = 3; p.Staff = 280; p.Far = RapPaw.Fist; p.HFX = 14; p.HFY = 20; });
        yield return a.With(p => { p.HipY = -33; p.NX = -9; p.FX = 8; p.FY = -5; p.Drag = 7; p.Lift = 2; p.Lean = -6; p.Staff = 250; });
        yield return Stand.With(p => { p.HipY = -27; p.HY = 4; p.HeadRot = 10; p.Belly = 4; p.Drag = 4; }); yield return Stand.With(p => { p.HipY = -30; p.Belly = -1; p.Drag = 1; });
    }

    // ---- intro -------------------------------------------------------------------------------------------------
    static readonly RapPose Sit = Stand.With(p => { p.HipX = -4; p.HipY = -30; p.Lean = -2; p.NX = 24; p.FX = 38; p.NR = -8; p.Plant = 1; p.SX = 40; p.HX = 0; p.Twist = .9; p.Reach = 1.15; p.HNX = 38; p.HNY = 6; p.Face = RapFace.Shut; p.HY = 2; p.HeadRot = 8; });
    static IEnumerable<RapPose> Intro()
    {
        var nod = Sit; var look = Sit.With(p => { p.Face = RapFace.Cool; p.HeadRot = -6; p.HY = -2; p.Lean = -2; });
        // lifts the staff to his mouth and taps the grille with the free paw
        var mic = Sit.With(p => { p.Plant = 0; p.Twist = .5; p.HNX = 27; p.HNY = 14; p.Staff = 308; p.Grip = 68; p.Face = RapFace.Cool; p.HeadRot = 0; p.HY = 0; p.Lean = -2; p.Far = RapPaw.Open; p.HFX = 22; p.HFY = 4; p.EF = 1; p.FarFront = true; });
        var tap = mic.With(p => { p.HFX = 13; p.HFY = -6; p.HeadRot = 4; });
        var rise = Sit.With(p => { p.HipX = 12; p.HipY = -29; p.Lean = 24; p.HeadRot = 0; p.HY = 2; p.NX = 6; p.FX = 30; p.NR = 0; p.Face = RapFace.Puff; p.SX = 62; p.HNX = 40; p.HNY = 12; p.Belly = 4; });
        var up = Stand.With(p => { p.HipY = -34; p.Lean = -8; p.HeadRot = -8; p.Belly = -4; p.Shrug = 3; });
        return Act(42, new[] { (0, nod), (10, nod), (13, look), (16, look), (19, mic), (20, tap), (21, mic), (23, mic), (24, tap), (25, mic), (28, mic), (31, rise), (33, rise), (36, up.With(p => { p.NX = -4; p.NY = -8; p.NR = 20; p.FX = 18; })), (37, up), (39, Stand), (41, Stand) },
            (i, g, r) => { if (i is 20 or 21 or 24 or 25) Sound(g, r.Mic, -40, i % 4 < 1 ? 2 : 3, 11, i % 4 == 1 ? 1 : 0, Cream, GoldC); if (i is >= 37 and <= 39) Puffs(g, CX - 22 - (i - 37) * 26, 18, 5, i - 37, 5); if (i is 40 or 41) Puffs(g, CX - 86, 22, 6, i - 39, 16); },
            (i, p) => { if (i < 12) Groove(p, i / 12.0, 1.1); if (i is 32) p.HipX -= 1; p.Cord = i / 14.0; },
            (i, g, r) => { Chair(g, i < 37 ? 0 : -(i - 36) * 26); });
    }

    // ---- a new act begins --------------------------------------------------------------------------------------
    static IEnumerable<RapPose> Phase()
    {
        var low = Stand.With(p => { p.HipY = -25; p.HY = 5; p.HeadRot = 14; p.Belly = 4; p.Plant = 0; p.HNX = -4; p.HNY = 18; p.Staff = 276; p.Face = RapFace.Shut; });
        var high = Stand.With(p => { p.Plant = 0; p.HNX = -12; p.HNY = -30; p.EN = 1; p.Staff = 272; p.Grip = 58; p.HipY = -34; p.Lean = -5; p.HeadRot = -10; p.HY = -1; p.Shrug = 3; p.NX = -20; p.FX = 19; p.Belly = -2; p.Face = RapFace.Laugh; });
        var point = Stand.With(p => { p.Plant = 0; p.Twist = 1; p.HNX = 32; p.HNY = 2; p.EN = 1; p.Staff = -7; p.Grip = 30; p.HipX = 4; p.HipY = -28; p.Lean = 9; p.HeadRot = 2; p.NX = -20; p.FX = 25; p.Drag = 6; p.Belly = 2; p.Face = RapFace.Shout; });
        return Act(26, new[] { (0, Stand), (3, low), (5, high), (15, high), (17, high.With(p => { p.HNX = -20; p.HNY = -22; p.Staff = 230; p.Lean = -12; p.HipX = -5; p.Face = RapFace.Cool; })), (18, point), (22, point), (25, Stand) },
            (i, g, r) => { if (i is 5 or 6 or 7) Gleam(g, r.Mic, 14 - (i - 5) * 4); if (i is 8 or 11 or 14) Sound(g, r.Mic, 270, 2, 12, 0, GoldC, Lime); if (i == 18) Swing(g, new(CX - 4, 120), 88, 72, 0, 250, 356, 20); if (i == 19) Swing(g, new(CX - 4, 120), 90, 72, 0, 300, 358, 10, false, true); if (i is 18 or 19 or 20) { Puffs(g, CX + 14, 40, 7, i - 18, 6); Sound(g, r.Mic, r.Dirn, 2, 12, i - 18, Cream, GoldC); } },
            // shoulders bounce on the beat, chin up
            (i, p) => { if (i is > 5 and < 16) { double b = Math.Abs(Sin((i - 5) / 6.0)); p.Shrug += b * 5 - 2; p.HipY += (1 - b) * 3; p.Belly += b * 4 - 2; p.HNY -= b * 3; p.HeadRot += b * 8; } p.Drag += i is 5 or 6 ? -3 : 0; });
    }

    // ---- open to be hit ----------------------------------------------------------------------------------------------
    static IEnumerable<RapPose> Recover()
    {
        var cane = Stand.With(p => { p.HipX = 1; p.HipY = -26; p.Lean = -13; p.HX = 5; p.HY = 6; p.HeadRot = 14; p.NX = -12; p.FX = 21; p.HNX = -19; p.HNY = -4; p.EN = 1; p.Plant = 1; p.SX = -58; p.Face = RapFace.Puff; p.Belly = 3; });
        for (int i = 0; i < 16; i++)
        {
            double t = i / 16.0, breath = Sin(t * 2), wipe = Ease(Math.Clamp((i - 6) / 2.0, 0, 1)) * Ease(Math.Clamp((14 - i) / 2.0, 0, 1)), rub = i is >= 8 and <= 12 ? (i % 2 == 0 ? 3 : -3) : 0; int k = i;
            var p = cane.With(q => { q.HipY += breath * 1.4; q.Shrug = breath * 2.6; q.Belly += breath * 3; q.HY -= breath * 1.4; q.HeadRot -= wipe * 12; q.Cord = t; q.Face = wipe > .5 ? RapFace.Shut : breath > .2 ? RapFace.Puff : RapFace.Talk; if (wipe > .05) { q.Far = RapPaw.Fist; q.FarFront = true; q.EF = 1; q.HFX = 16 - wipe * 6 + rub; q.HFY = 18 - wipe * 47; } });
            p.After = (g, r) => { if (k is >= 12 and <= 15) { Pt d = r.HP(6, 12) + new Pt(-(k - 11) * 3, (k - 12) * 6); Ball(g, d, 1.5, Sky); Put(g, d.X - 1, d.Y - 1, White); Put(g, d.X, d.Y - 2, Sky); } if (k is 2 or 3 or 4) { Pt m = r.HP(52, 39) + new Pt((k - 2) * 4, 0); Ball(g, m, 3.4 - (k - 2) * .8, DustHi); Ball(g, m + new Pt(5, -2), 2 - (k - 2) * .4, Dust); } }; yield return p;
        }
    }
    static IEnumerable<RapPose> Stagger()
    {
        var hit = Stand.With(p => { p.Plant = 0; p.HipX = -7; p.HipY = -31; p.Lean = -24; p.HX = -3; p.HeadRot = -20; p.NX = -14; p.FX = 20; p.FY = -12; p.FR = -26; p.HNX = -26; p.HNY = -8; p.EN = -1; p.Staff = 215; p.Grip = 34; p.Far = RapPaw.Open; p.HFX = 22; p.HFY = -20; p.EF = 1; p.Face = RapFace.Wide; p.Belly = -5; p.Drag = -5; p.Shrug = 3; });
        var fwd = hit.With(p => { p.HipX = 7; p.Lean = 17; p.HX = 7; p.HeadRot = 16; p.NX = -20; p.NY = -9; p.NR = 24; p.FX = 16; p.FY = 0; p.FR = 0; p.HNX = -4; p.HNY = 26; p.Staff = 296; p.HFX = 25; p.HFY = 4; p.Belly = 6; p.Drag = 5; p.Shrug = -2; });
        var back = hit.With(p => { p.HipX = -4; p.Lean = -13; p.HeadRot = -10; p.FY = -6; p.HNX = -22; p.HNY = 6; p.Staff = 236; p.Belly = -3; }); var wob = fwd.With(p => { p.HipX = 3; p.HipY = -28; p.Lean = 9; p.NY = 0; p.NR = 0; p.HNY = 24; p.Staff = 282; p.HFY = 14; p.Belly = 3; });
        return Act(16, new[] { (0, hit), (2, hit), (5, fwd), (6, fwd), (9, back), (12, wob), (15, Out.With(p => { p.Plant = 0; p.HNX = -10; p.HNY = 20; p.Staff = 272; p.HipY = -28; p.HY = 3; p.HeadRot = 6; p.Face = RapFace.Puff; })) },
            (i, g, r) => { if (i < 2) Splat(g, r.HP(38, 20) + new Pt(8, -2), 9 - i * 3, 3, GoldC); if (i is 5 or 6) Puffs(g, CX + 14, 14, 3, i - 5, 3); if (i is 9 or 10) Puffs(g, CX - 14, 14, 3, i - 9, 3); }, (i, p) => { p.Cord = i / 5.0; p.Belly += Sin(i / 4.0) * 2; });
    }
    // Sits down, thinks about it, laughs. Then the microphone, handle first.
    static IEnumerable<RapPose> Defeat()
    {
        var reel = Stand.With(p => { p.Plant = 0; p.HipX = -6; p.HipY = -31; p.Lean = -18; p.HeadRot = -16; p.HNX = -20; p.HNY = 10; p.Staff = 240; p.Far = RapPaw.Open; p.HFX = 20; p.HFY = -14; p.EF = 1; p.Face = RapFace.Wide; p.FY = -8; p.FR = -20; p.Belly = -4; });
        var seat = Stand.With(p => { p.HipX = -10; p.HipY = -13; p.Lean = -6; p.NX = 24; p.NR = -58; p.NY = -1; p.FX = 40; p.FR = -58; p.FY = -1; p.KneeN = -1; p.KneeF = -1; p.Plant = 0; p.HNX = -17; p.HNY = 26; p.EN = 1; p.Staff = 184; p.Grip = 50; p.Far = RapPaw.Fist; p.HFX = 14; p.HFY = 24; p.Face = RapFace.Shut; });
        var slam = seat.With(p => { p.HipY = -10; p.Belly = 6; p.HY = 6; p.HeadRot = 10; p.Shrug = -4; p.Face = RapFace.Wide; p.NY = p.FY = -7; p.HFX = 24; p.HFY = 4; p.HNX = -28; p.HNY = 10; });
        var laugh = seat.With(p => { p.Lean = -14; p.HeadRot = -14; p.HX = -1; p.Face = RapFace.Laugh; p.Far = RapPaw.Open; p.HFX = -4; p.HFY = 22; p.EF = -1; p.FarFront = true; });
        var give = seat.With(p => { p.Lean = 5; p.HeadRot = 0; p.Face = RapFace.Cool; p.Twist = .8; p.HNX = 33; p.HNY = 6; p.EN = 1; p.Staff = -12; p.Grip = 30; p.HFX = 14; p.HFY = 24; });
        return Act(40, new[] { (0, reel), (4, reel.With(p => { p.HipX = -10; p.HipY = -24; p.Lean = -24; p.NY = -5; p.FX = 32; p.FY = -16; })), (6, slam), (7, slam), (10, seat), (15, seat.With(p => { p.HY = 4; p.HeadRot = 14; })), (18, laugh), (28, laugh), (32, give), (39, give) },
            (i, g, r) => { if (i is >= 6 and <= 9) { Puffs(g, CX - 6, 46, 9, i - 6, 9); if (i < 9) Chips(g, new(CX - 8, Floor - 4), 9, 44, i - 5, 4); } if (i is >= 32 and <= 35) Gleam(g, r.Mic + new Pt(-2, -2), 10 - (i - 32) * 2); },
            (i, p) => { if (i is >= 18 and <= 28) { double h = i % 3 == 0 ? 1 : i % 3 == 1 ? 0 : .5; p.Shrug = h * 4; p.Belly = 3 - h * 5; p.HY = -h * 2; p.HeadRot -= h * 4; } if (i > 32) p.HNY += Sin(i / 8.0) * 1; p.Cord = i / 12.0; });
    }

    // ---- up on the sign ----------------------------------------------------------------------------------------------
    static IEnumerable<RapPose> Cypher()
    {
        for (int i = 0; i < 16; i++)
        {
            double t = i / 16.0, n = Nod(t), s = Sin(t); int k = i; bool shout = i is 0 or 1 or 8 or 9 or 10;
            // the free paw chops on every beat, high before it, flat on it
            var p = Rap.With(q => { Groove(q, t, .8); q.Lean = 1 + s * 5; q.HipX = s * 4; q.HipY = -31 + n * 2.6; q.NX = -18; q.FX = 18; q.FY = k is 6 or 7 ? -6 : 0; q.FR = k is 6 or 7 ? -18 : 0; q.NY = k is 14 or 15 ? -6 : 0; q.NR = k is 14 or 15 ? -14 : 0; q.Far = RapPaw.Open; q.FarFront = false; q.EF = 1; q.HFX = 23 + n * 6; q.HFY = -20 + n * 21; q.HNX -= s * 1.5; q.Face = shout ? RapFace.Shout : i is 4 or 5 or 13 ? RapFace.Cool : RapFace.Talk; q.Drag = s * 3; });
            p.After = (g, r) => { if (shout) Sound(g, r.Mic + new Pt(2, 0), -12, 2, 11, k % 8, Cream, GoldC); }; yield return p;
        }
    }
}
