using ForgeCore;
using static CharacterForge.OwlPose;
using static CharacterForge.OwlLook;
using static CharacterForge.OwlBase;
namespace CharacterForge;

/// <summary>Poses shared by all clips. A class of its own, so they exist before the clips do.</summary>
public static class OwlBase
{
    public static readonly OwlPose Stand = new();
    /// <summary>In the air: legs together and trailing, wings half open, the cloth lighter than it is.</summary>
    public static readonly OwlPose Air = Stand.With(p => { p.OffY = -14; p.HipY = -34; p.NX = -9; p.NY = 3; p.NR = 52; p.FX = -2; p.FY = -1; p.FR = 44; p.Fall = .5; p.NO = .75; p.NA = 214; p.NB = 196; p.NC = 112; p.FO = .75; p.FA = 326; p.FB = 344; p.FC = 68; p.WL = .85; p.Flutter = 1.4; });
    /// <summary>Wings wide open, head thrown back, blades out.</summary>
    public static readonly OwlPose Spread = Stand.With(p => { p.HipY = -36; p.Lean = -8; p.HeadRot = -26; p.HX = -1; p.NX = -7; p.FX = 8; p.NO = p.FO = 1; p.NA = 222; p.NB = 246; p.NC = 140; p.FA = 318; p.FB = 294; p.FC = 40; p.WL = 1.12; p.HNX = -20; p.HNY = 8; p.HFX = 21; p.HFY = 6; p.BladeN = 160; p.BladeF = 20; p.Eye = OwlEye.Shut; p.BeakOpen = true; p.Glow = 1; p.Fall = .4; p.WindY = -.6; p.Flutter = 2; });
}

/// <summary>Emo Owl: slow, late, beautiful. This file holds the tools of the animator, his effects and everything that is not an attack.</summary>
public static partial class OwlClips
{
    const int Floor = OwlRig.Ground, W = OwlRig.W, H = OwlRig.H, CX = OwlRig.CX;
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Ease(double t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); }
    static Clip Make(string n, int fps, bool loop, IEnumerable<OwlPose> list) { var p = list.ToArray(); OwlCloth.Run(p, fps, loop); return new(n, fps, loop, p.AsParallel().AsOrdered().Select(q => q == null ? new Fig(W, H) : OwlRig.Draw(q)).ToList()); }

    /// <summary>Key poses on frames; what lies between is eased. Two keys on neighbouring frames are a snap. nudge adds breath, fx paints over the finished frame, before under it.</summary>
    static OwlPose[] Act(int n, (int at, OwlPose pose)[] keys, Action<int, Fig, OwlRig> fx = null, Action<int, OwlPose> nudge = null, Action<int, Fig, OwlRig> before = null)
    {
        var o = new OwlPose[n];
        for (int i = 0; i < n; i++)
        {
            int k = 0; while (k + 1 < keys.Length && keys[k + 1].at <= i) k++; var a = keys[k]; var b = keys[Math.Min(k + 1, keys.Length - 1)]; if (a.pose == null) continue;
            var p = a.at == b.at || b.pose == null || i <= a.at ? a.pose.With(_ => { }) : Mix(a.pose, b.pose, Ease((i - a.at) / (double)(b.at - a.at))); int f = i; nudge?.Invoke(i, p); if (fx != null) p.After = (g, r) => fx(f, g, r); if (before != null) p.Before = (g, r) => before(f, g, r); o[i] = p;
        }
        return o;
    }

    public static IEnumerable<Clip> All()
    {
        yield return Make("idle", 12, true, Idle()); yield return Make("walk", 14, true, Walk()); yield return Make("turn", 20, false, Turn()); yield return Make("intro", 9, false, Intro()); yield return Make("phase", 16, false, Phase());
        yield return Make("recover", 10, true, Recover()); yield return Make("stagger", 14, false, Stagger()); yield return Make("defeat", 8, false, Defeat()); yield return new("hidden", 1, false, new() { new Fig(W, H) });
        yield return Make("glide", 14, true, Glide()); yield return new("eyes", 12, true, Enumerable.Range(0, 24).Select(Eyes).ToList()); yield return Make("deaf", 20, false, Deaf()); yield return Make("cover", 12, true, Cover()); yield return Make("tumble", 16, true, Tumble());
        foreach (var c in Attacks()) yield return c;
        yield return Make("play_loop", 8, true, Play());
    }

    // ---- effects: feathers, crescents, ink ---------------------------------------------------------------------------
    static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }
    static void Put(Fig g, double x, double y, Rgba c, bool behind = false) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); if (i > 1 && i < W - 2 && j > 1 && j < Floor && (!behind || g.C.Get(i, j).A == 0)) g.C.Set(i, j, c); }
    static void Line(Fig g, Pt a, Pt b, Rgba c, bool behind = false) { int n = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))) + 1; for (int i = 0; i <= n; i++) { Pt p = Geo.Mix(a, b, (double)i / n); Put(g, p.X, p.Y, c, behind); } }
    /// <summary>A loose feather: a bright quill, a soft body that tapers at both ends.</summary>
    static void Quill(Fig g, Pt at, double deg, double len, int tone = 0, bool behind = false)
    {
        Rgba body = tone switch { 1 => Violet, 2 => Blood, 3 => Haze, _ => Dusk }, edge = tone switch { 1 => Moon, 2 => BloodHi, 3 => Violet, _ => Rgba.Hex("8A74C0") }; Pt u = Geo.Dir(deg), n = new(-u.Y, u.X); double w = Math.Max(1, len * .2);
        for (double t = -.5; t <= .5; t += .5 / len) { double h = w * Math.Sqrt(Math.Max(0, 1 - 4 * t * t)) * (t < -.25 ? .35 : 1); for (double s = -h; s <= h; s += .5) Put(g, at.X + u.X * t * len + n.X * s, at.Y + u.Y * t * len + n.Y * s, s < -h + 1 ? edge : body, behind); }
        Line(g, at - u * (len * .62), at + u * (len * .3), edge, behind);
    }
    /// <summary>Feathers drifting down around a point. t runs on, each one falls, sways and starts again.</summary>
    static void Drift(Fig g, Pt c, double rx, double ry, int n, double t, int seed, int tone = 0, bool behind = true)
    { for (int i = 0; i < n; i++) { double u = (t + Noise(i, seed) / 255.0) % 1, x = c.X + (Noise(i, seed + 1) / 127.5 - 1) * rx + Math.Sin(u * 9 + i) * 5; Pt p = new(x, c.Y - ry + u * ry * 2); if (u is < .04 or > .96) continue; Quill(g, p, 40 + Math.Sin(u * 9 + i) * 55 + i * 60, 5 + Noise(i, seed + 2) % 4, i % 3 == 0 ? 1 : tone, behind); } }
    /// <summary>Feathers leaving a point in all directions.</summary>
    static void Burst(Fig g, Pt c, int n, double r, int seed, int tone = 0, double from = 0, double to = 360, bool behind = false) { for (int i = 0; i < n; i++) { double a = from + (to - from) * (i + Noise(i, seed) / 400.0) / n, d = r * (.5 + Noise(i, seed + 4) / 510.0); Pt p = c + Geo.Dir(a, d); if (p.Y > Floor - 2) p = p with { Y = Floor - 2 }; Quill(g, p, a + Noise(i, seed + 5) / 6.0 - 20, 6 + i % 4 * 1.5, i % 3 == 0 ? 1 : tone, behind); } }
    /// <summary>A crescent, thin at both ends: moon white edge, violet body, and small barbs of light along the outside.</summary>
    static void Moonlight(Fig g, Pt c, double rx, double ry, double tilt, double from, double to, double w, int tone = 0, bool behind = false, bool faint = false)
    {
        Rgba edge = faint ? (tone == 2 ? BloodHi : Violet) : tone == 2 ? White : Moon, body = faint ? (tone == 2 ? Blood : Deep) : tone == 2 ? BloodHi : Violet, tail = tone == 2 ? (faint ? Rgba.Hex("6A1030") : Blood) : faint ? Rgba.Hex("3A2A78") : Deep; double span = Math.Abs(to - from); int dir = Math.Sign(to - from);
        for (int y = 2; y < Floor; y++) for (int x = 2; x < W - 2; x++)
        {
            Pt q = (new Pt(x + .5, y + .5) - c).Rotate(-tilt); double u = q.X / rx, v = q.Y / ry, rad = Math.Sqrt(u * u + v * v); if (rad > 1 || rad < .2) continue; double a = Math.Atan2(v, u) * 57.29578, t = ((a - from) * dir % 360 + 360) % 360 / span; if (t > 1) continue;
            double inward = (1 - rad) * Math.Min(rx, ry) * (Math.Abs(q.X) / rx > .8 ? 1.4 : 1), fat = w * Math.Pow(Math.Sin(Math.PI * Math.Pow(t, .7)), 1.1); if (inward > fat) continue; double k = inward / Math.Max(.6, fat); if (faint && (x + y) % 2 == 0 && k > .4) continue; Put(g, x, y, k < .3 ? edge : k < .66 ? body : tail, behind);
        }
        for (int i = 0; i < (faint ? 5 : 10); i++) { double t = .18 + i * .075, a = (from + (to - from) * t) / 57.29578; Pt p = c + new Pt(Math.Cos(a) * (rx + 2), Math.Sin(a) * (ry + 2)).Rotate(tilt), d = new Pt(-Math.Sin(a) * rx, Math.Cos(a) * ry).Rotate(tilt), o = new Pt(Math.Cos(a) * rx, Math.Sin(a) * ry).Rotate(tilt); d *= -dir / Math.Max(1, d.Length); o *= 1 / Math.Max(1, o.Length); Line(g, p, p + d * (4 + i % 3 * 3) + o * (2 + i % 2 * 2), i % 3 == 0 ? edge : body, behind); }
    }
    static void Star(Fig g, Pt c, int r, int tone = 0) { Rgba a = White, b = tone == 2 ? BloodHi : Violet; for (int i = -r; i <= r; i++) { Rgba k = Math.Abs(i) <= r / 2 ? a : b; Put(g, c.X + i, c.Y, k); Put(g, c.X, c.Y + i, k); if (Math.Abs(i) <= r / 3) { Put(g, c.X + i, c.Y + i, k); Put(g, c.X + i, c.Y - i, k); } } }
    /// <summary>Thin trembling pen strokes in the air behind a movement.</summary>
    static void Trail(Fig g, double x, double y0, double y1, int n, int k, double len, int tone = 0) { for (int i = 0; i < n; i++) { double y = y0 + (y1 - y0) * i / Math.Max(1, n - 1), l = len * (.4 + Noise(i, k) / 420.0), s = x - Noise(i, k + 3) / 9.0; for (double u = 0; u < l; u++) if (u < l * .75 || (int)u % 3 != 0) Put(g, s - u, y + Math.Sin(u * .09 + i * 2) * 1.6, u < l * .25 ? (i % 3 == 0 ? Moon : Violet) : u < l * .6 ? tone == 2 ? Blood : Deep : Haze, true); } }
    static void Dizzy(Fig g, Pt c, double t) { for (int i = 0; i < 4; i++) { double a = (t + i / 4.0) * Math.PI * 2; Pt p = c + new Pt(Math.Cos(a) * 18, Math.Sin(a) * 5); bool back = Math.Sin(a) < 0; if (i % 2 == 0) { Rgba q = Rgba.Hex("F2D889"); foreach (var (x, y) in new[] { (0, -2), (0, -1), (-1, 0), (0, 0), (1, 0), (-2, 0), (2, 0), (0, 1), (0, 2) }) Put(g, p.X + x, p.Y + y, q, back); } else Quill(g, p, 30 + i * 70, 6, 1, back); } }
    static void Item(Fig g, Stamp s, Pt at, double deg, bool flip = false, bool behind = false) { var (c, pv) = s.Turned(deg, flip); int ox = (int)Math.Round(at.X - pv.X), oy = (int)Math.Round(at.Y - pv.Y); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { var q = c.Get(x, y); if (q.A > 0) Put(g, ox + x, oy + y, q, behind); } }
    /// <summary>He comes apart into feathers and dark: k from 0, all there, to 1, gone.</summary>
    static void Dissolve(Fig g, double k, int seed) { if (k <= 0) return; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (g.C.Get(x, y).A > 0 && Noise(x / 3 + y / 5, y / 4 + seed) < k * 262) g.C.Erase(x, y); }
    static OwlPose Reach(OwlPose p, Func<OwlRig, Pt> where, bool far = false) { var r = OwlRig.Measure(p); Pt t = where(r) - new Pt(CX + p.OffX, Floor + p.OffY); if (far) { p.TouchF = 1; p.TFX = t.X; p.TFY = t.Y; } else { p.TouchN = 1; p.TNX = t.X; p.TNY = t.Y; } return p; }

    // ---- standing and gliding ---------------------------------------------------------------------------------------------
    static IEnumerable<OwlPose> Idle()
    {
        for (int i = 0; i < 20; i++) { double t = i / 20.0, b = Sin(t); int k = i; yield return Stand.With(p => { p.HipY += b * .6; p.HNY += b * 1; p.HFY += Sin(t - .1) * 1; p.HY = Sin(t - .12) * 1.1; p.HeadRot = 2 + Sin(t - .2) * 2; p.BladeN += Sin(t - .15) * 3; p.BladeF += Sin(t - .15) * 3; p.WindX = -.75 + Sin(t) * .25; p.Flutter = 1; p.Eye = k is 6 or 7 ? OwlEye.WinkFar : k is 14 or 15 ? OwlEye.WinkNear : OwlEye.Sad; }); }
    }
    // No steps: he is carried, a hand above the floor.
    static IEnumerable<OwlPose> Walk()
    {
        for (int i = 0; i < 14; i++) { double t = i / 14.0, b = Sin(t); yield return Stand.With(p => { p.OffY = -9 + b * 2; p.Lean = 15 + Sin(t - .1) * 2; p.HX = 2; p.HeadRot = -6 + Sin(t - .2) * 2; p.NX = -16; p.NY = 1 - Sin(t - .2) * 1.5; p.NR = 48; p.FX = -6; p.FY = 2 - Sin(t - .1) * 1.5; p.FR = 40; p.HNX = -12; p.HNY = 18 + b; p.HFX = 1; p.HFY = 21 + b; p.BladeN = 158 + Sin(t - .2) * 4; p.BladeF = 150 + Sin(t - .3) * 4; p.WindX = -1.7 + b * .35; p.Fall = .8; p.Flutter = 1.6; p.NO = .16; p.NA = 190; p.NB = 180; p.NC = 130; }); }
    }
    // The head first, all the way round. Then the body remembers.
    static IEnumerable<OwlPose> Turn()
    {
        var old = Stand.With(p => { p.Flip = true; p.HNX = -4; p.HNY = 21; p.HFX = 6; p.HFY = 21; }); yield return old; yield return old.With(p => p.View = OwlView.Front); yield return old.With(p => { p.HeadFlip = true; p.HeadRot = -4; }); yield return old.With(p => { p.HeadFlip = true; p.Lean = -2; p.HeadRot = 2; });
        yield return Stand.With(p => { p.Flip = true; p.HeadFlip = true; p.OffY = -3; p.Lean = -5; p.HNX = 4; p.HNY = 20; p.HFX = 1; p.HFY = 20; p.BladeN = 70; p.BladeF = 110; p.NX = -3; p.FX = 3; p.NR = p.FR = 20; p.WindX = .9; });
        yield return Stand.With(p => { p.OffY = -4; p.Lean = 6; p.HNX = 2; p.HNY = 21; p.HFX = 6; p.HFY = 20; p.BladeN = 96; p.BladeF = 74; p.NX = -4; p.FX = 4; p.NR = p.FR = 20; p.WindX = -.9; p.Fall = 1.6; }); yield return Stand.With(p => { p.OffY = -1; p.HNX = -4; p.HNY = 21; p.BladeN = 112; p.BladeF = 58; p.Lean = 6; p.WindX = -.6; p.Fall = 1.8; }); yield return Stand.With(p => p.Lean = 5); yield return Stand; yield return Stand;
    }

    // ---- the place where he writes ----------------------------------------------------------------------------------------------
    static PixelCanvas beast; static readonly object gate = new();
    /// <summary>A stone gargoyle, looking right, its back a bench. 78 by 48.</summary>
    static PixelCanvas Gargoyle()
    {
        lock (gate)
        {
            if (beast != null) return beast; var g = new Fig(84, 52); Ramp st = Ramp.Of("0B0B12", "2A2E3C", "454B5E", "68708A", "A0A8C0"), lo = Ramp.Of("0B0B12", "1E2230", "343A4C", "50586E", "7A829A"); Pt[] P(params double[] v) => Enumerable.Range(0, v.Length / 2).Select(i => new Pt(v[i * 2], v[i * 2 + 1])).ToArray();
            g.Add(Mat.Metal, Ink, t => { t.Shape(P(2, 51, 4, 40, 30, 38, 52, 40, 54, 51)).Form(lo, 1, 3, 1); t.Stroke(lo.Line, new(16, 39), new(15, 51)); t.Stroke(lo.Line, new(36, 39), new(38, 51)); }); // the ledge
            g.Add(Mat.Metal, Ink, t => t.Shape(P(10, 28, 3, 6, 18, 14, 30, 24), false).Form(lo, 1, 2, 1)); // folded stone wing
            g.Add(Mat.Metal, Ink, t => { t.Shape(P(8, 41, 7, 27, 16, 18, 32, 15, 46, 16, 56, 22, 58, 31, 48, 38, 40, 41), true).Form(st, 2, 3, 1); t.Stroke(st.Dark, new(18, 24), new(22, 34)); t.Stroke(st.Dark, new(28, 22), new(30, 34)); t.Stroke(st.Line, new(40, 20), new(37, 27), new(41, 33)); });
            g.Add(Mat.Metal, Ink, t => { t.Ribbon(P(44, 30, 50, 38, 58, 41, 63, 40), 5, 4, 3.6, 2.4).Form(st, 1, 2, 1); foreach (int x in new[] { 58, 61, 64 }) t.Free(st.Hi, new(x, 41), new(x + 1, 43)); });
            g.Add(Mat.Metal, Ink, t => { t.Shape(P(50, 17, 48, 6, 55, 12)).Shape(P(52, 30, 50, 18, 58, 11, 67, 12, 74, 18, 79, 21, 78, 25, 70, 25, 78, 30, 70, 34, 60, 34), false).Form(st, 2, 2, 1); t.Stroke(Ink, new(70, 26), new(62, 27)); t.Stroke(Ink, new(61, 17), new(67, 19)); t.Dot(new(66, 20), Violet); t.Dot(new(65, 20), Violet); t.Dot(new(73, 26), Moon); t.Dot(new(69, 26), Moon); t.Stroke(st.Dark, new(56, 22), new(58, 30)); });
            for (int i = 0; i < 40; i++) { int x = 4 + Noise(i, 1) * 74 / 255, y = 10 + Noise(i, 2) * 40 / 255; var k = g.C.Get(x, y); if (k == st.Mid || k == lo.Mid) g.C.Set(x, y, i % 3 == 0 ? st.Dark : Rgba.Hex("3E5A52")); } g.C.Rim(0, -1, Rgba.Hex("9A92C8")); return beast = g.C;
        }
    }
    static void DrawBeast(Fig g, double gone) { var c = Gargoyle(); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { var q = c.Get(x, y); if (q.A > 0 && PixelCanvas.Bayer(x, y) >= gone) Put(g, CX - 58 + x, Floor - 52 + y, q); } }
    static void Writing(Fig g, OwlRig r, int i) { Item(g, Book, r.HaF + new Pt(3, -3), -8); Item(g, Pen, r.HaN + new Pt(3, 1), 0); if (i % 4 == 1) Put(g, r.HaF.X + 6 + i % 3, r.HaF.Y - 4, Violet); }
    static IEnumerable<OwlPose> Intro()
    {
        var sit = Stand.With(p => { p.HasN = p.HasF = false; p.Belt = true; p.HipX = -20; p.HipY = -42; p.Lean = 26; p.HX = 1; p.HY = 3; p.HeadRot = 14; p.NX = 3; p.NY = -18; p.NR = 24; p.FX = -4; p.FY = -14; p.FR = 20; p.HNX = 15; p.HNY = 11; p.HFX = 9; p.HFY = 14; p.Near = OwlHand.Pinch; p.Far = OwlHand.Open; p.FarFront = true; p.Eye = OwlEye.Down; p.WindX = -.6; p.Flutter = 1; p.Through = true; });
        var read = sit.With(p => { p.HeadRot = 8; p.HFX = 13; p.HFY = 8; p.HNX = 6; p.HNY = 17; }); var tear = read.With(p => { p.HNX = 21; p.HNY = 4; p.HeadRot = -2; p.Eye = OwlEye.Sad; }); var hold = tear.With(p => { p.HNX = 24; p.HNY = 3; p.HeadRot = -10; p.Near = OwlHand.Pinch; p.WindX = 1.6; }); var gone = hold.With(p => { p.Near = OwlHand.Open; p.HeadRot = -16; });
        var rise = Stand.With(p => { p.HasN = p.HasF = true; p.HipX = -16; p.HipY = -72; p.Lean = 2; p.HeadRot = 2; p.NX = -20; p.NY = -38; p.FX = -8; p.FY = -38; p.NO = p.FO = 1; p.NA = 226; p.NB = 238; p.NC = 150; p.FA = 314; p.FB = 302; p.FC = 30; p.HNX = -14; p.HNY = 14; p.HFX = 16; p.HFY = 13; p.BladeN = 150; p.BladeF = 30; p.Eye = OwlEye.Shut; p.Fall = .4; p.Through = true; });
        var leap = Air.With(p => { p.OffX = -5; p.OffY = -34; p.NO = p.FO = 1; p.NA = 214; p.NB = 200; p.NC = 120; p.FA = 326; p.FB = 340; p.FC = 60; p.HNX = -15; p.HNY = 12; p.HFX = 17; p.HFY = 10; p.BladeN = 150; p.BladeF = 30; p.WindY = -1.6; p.Through = true; }); var land = Stand.With(p => { p.HipY = -25; p.Lean = 14; p.HeadRot = 8; p.NX = -14; p.FX = 13; p.NO = p.FO = .5; p.NA = 200; p.NB = 205; p.NC = 120; p.FA = 340; p.FB = 335; p.FC = 60; p.Eye = OwlEye.Shut; p.HNX = -11; p.HFX = 14; });
        return Act(32, new[] { (0, sit), (11, sit), (13, read), (15, read), (16, tear), (17, tear), (18, hold), (20, hold), (21, gone), (23, gone), (25, rise.With(p => { p.HasN = p.HasF = false; p.Belt = true; p.NO = p.FO = .6; })), (26, rise), (28, leap), (29, leap.With(p => { p.OffX = 0; p.OffY = -12; })), (30, land), (31, Stand) },
            (i, g, r) =>
            {
                if (i < 16) Writing(g, r, i); else if (i < 25) Item(g, Book, r.HaF + new Pt(3, -3), -8); if (i is 16 or 17) Line(g, r.HaF + new Pt(4, -6), r.HaN, Moon); if (i is >= 16 and <= 20) Item(g, Page, r.HaN + new Pt(5, -5), -10 + Sin(i / 4.0) * 12); if (i is >= 21 and <= 27) { double u = i - 20; Item(g, Page, new Pt(CX + 22 + u * 14, Floor - 84 - u * 3 + Math.Sin(u * 1.4) * 9), u * 55); }
                if (i >= 25) Drift(g, new(CX, Floor - 55), 70, 50, 7, (i - 25) / 12.0, 4); if (i == 30) Burst(g, new(CX, Floor - 8), 9, 34, 3, 0, 180, 360);
            },
            (i, p) => { if (i < 12) { p.HNX += Sin(i / 3.0) * 1.6; p.HNY += Sin(i / 1.5) * .8; p.HeadRot += Sin(i / 6.0) * 2; } }, (i, g, r) => { if (i < 32) DrawBeast(g, i < 26 ? 0 : (i - 25) / 5.0); });
    }

    // ---- a new act begins -----------------------------------------------------------------------------------------------------------
    static IEnumerable<OwlPose> Phase()
    {
        var low = Stand.With(p => { p.HipY = -24; p.Lean = 30; p.HeadRot = 22; p.HY = 3; p.NX = -12; p.FX = 10; p.HNX = 8; p.HNY = 16; p.HFX = 2; p.HFY = 17; p.BladeN = 60; p.BladeF = 100; p.Eye = OwlEye.Shut; });
        return Act(24, new[] { (0, Stand), (4, low), (5, low.With(p => p.HipY = -22)), (6, Spread.With(p => { p.OffY = -8; p.NR = p.FR = 40; })), (8, Spread.With(p => { p.OffY = -10; p.NR = p.FR = 46; })), (17, Spread.With(p => { p.OffY = -9; p.NR = p.FR = 46; })), (20, Stand.With(p => { p.HipY = -28; p.Lean = 14; p.HeadRot = 10; p.Eye = OwlEye.Shut; })), (23, Stand) },
            (i, g, r) => { if (i is >= 6 and <= 16) { Pt c = r.T(0, -12); double k = i - 5; Burst(g, c, 16, 26 + k * 9, 3, 0, 0, 360, true); if (i > 8) Burst(g, c, 12, 8 + (k - 3) * 9, 9, 0, 0, 360, true); } if (i is 6 or 7) Star(g, r.TipF, 9 - (i - 6) * 3); if (i > 16) Drift(g, new(CX, Floor - 60), 80, 58, 8, i / 14.0, 6); },
            (i, p) => { if (i is >= 7 and <= 17) { double b = Sin((i - 7) / 5.0); p.NB += b * 7; p.FB -= b * 7; p.NA += b * 4; p.FA -= b * 4; p.OffY += b * 1.5; p.HeadRot += b * 3; } });
    }

    // ---- open to be hit -------------------------------------------------------------------------------------------------------------------
    // Wrapped in his own wings, his blades standing in the ground like two crosses.
    static IEnumerable<OwlPose> Recover()
    {
        for (int i = 0; i < 16; i++)
        {
            double t = i / 16.0, b = Sin(t), sob = i is 9 or 11 ? -1.4 : 0; int k = i;
            var p = Stand.With(q => { q.Wrap = true; q.HasN = q.HasF = false; q.HipX = -4; q.HipY = -27 + b * .7 + sob; q.Lean = 14 + b * 1.2; q.HeadRot = 24 + Sin(t - .1) * 2; q.HX = 3; q.HY = 5 + Sin(t - .1) * .8; q.Eye = OwlEye.Shut; q.Ears = .8; q.NX = -9; q.FX = 5; q.HNX = 6; q.HNY = 12; q.HFX = -4; q.HFY = 13; q.WindX = -.35; q.Flutter = .7; q.Hair = 8; });
            p.Before = (g, r) => { g.Stamp(Quiet, new(CX - 37, Floor - 38), 96, Mat.Metal, Ink, false); g.Stamp(Quiet, new(CX + 39, Floor - 37), 83, Mat.Metal, Ink, true); };
            p.Before = (g, r) => { Item(g, Quiet, new(CX - 38, Floor - 37), 97); Item(g, Quiet, new(CX + 40, Floor - 36), 83); };
            p.After = (g, r) => { Drift(g, new(CX, Floor - 44), 44, 42, 4, t, 12); if (k is >= 2 and <= 7) { Pt q = r.HP(27, 32) + new Pt(1, (k - 2) * 7); if (q.Y < Floor - 1) { Put(g, q.X, q.Y, White); Put(g, q.X, q.Y + 1, Violet); Put(g, q.X, q.Y + 2, Violet); } } if (k is 8) for (int s = -2; s <= 2; s++) Put(g, r.HP(27, 32).X + s * 2, Floor - 2 - (s * s == 1 ? 1 : 0), Violet); }; yield return p;
        }
    }
    static IEnumerable<OwlPose> Stagger()
    {
        var hit = Stand.With(p => { p.HipX = -6; p.Lean = -22; p.HeadRot = -20; p.NX = -14; p.FX = 10; p.FY = -7; p.FR = -24; p.HNX = -20; p.HNY = 2; p.HFX = 18; p.HFY = -8; p.BladeN = 188; p.BladeF = -30; p.Eye = OwlEye.Wide; p.BeakOpen = true; p.Ears = .4; p.NO = p.FO = .5; p.NA = 200; p.NB = 210; p.NC = 120; p.FA = 340; p.FB = 330; p.FC = 60; });
        var fwd = Stand.With(p => { p.HipX = 0; p.HipY = -29; p.Lean = 24; p.HeadRot = 16; p.HX = 2; p.HY = 2; p.NX = -14; p.FX = 9; p.HNX = 2; p.HNY = 22; p.HFX = 6; p.HFY = 21; p.BladeN = 74; p.BladeF = 60; p.Eye = OwlEye.Dizzy; p.Ears = 1; p.Hair = 14; }); var back = fwd.With(p => { p.HipX = -5; p.HipY = -32; p.Lean = -8; p.HeadRot = -12; p.HX = -1; p.NX = -9; p.FX = 6; p.FY = -4; p.FR = -14; p.HNX = -9; p.HNY = 20; p.HFX = 11; p.HFY = 19; p.BladeN = 118; p.BladeF = 40; }); var side = fwd.With(p => { p.HipX = -2; p.HipY = -29; p.Lean = 15; p.HeadRot = 10; });
        return Act(18, new[] { (0, hit), (1, hit.With(p => { p.HipX = -9; p.Lean = -27; })), (4, fwd), (5, fwd), (9, back), (10, back), (14, side), (17, side.With(p => { p.Lean = 11; p.HipY = -30; })) }, (i, g, r) => { if (i < 3) Burst(g, r.HP(26, 20), 9, 18 + i * 10, 5); if (i >= 3) Dizzy(g, r.HP(22, 2) - new Pt(0, 4), i / 9.0); }, (i, p) => { if (i > 3) p.HeadRot += Sin(i / 7.0) * 6; });
    }
    // To his knees, one last line, and he holds out the page.
    static IEnumerable<OwlPose> Defeat()
    {
        var reel = Stand.With(p => { p.HipX = -5; p.Lean = -20; p.HeadRot = -22; p.OffY = -5; p.NX = -10; p.NR = 24; p.FX = 8; p.FY = -6; p.HNX = -21; p.HNY = 9; p.HFX = 18; p.HFY = -10; p.HasN = p.HasF = false; p.Near = p.Far = OwlHand.Open; p.Eye = OwlEye.Wide; p.BeakOpen = true; p.NO = p.FO = .8; p.NA = 210; p.NB = 220; p.NC = 130; p.FA = 330; p.FB = 320; p.FC = 50; });
        var knee = Stand.With(p => { p.HasN = p.HasF = false; p.HipX = -4; p.HipY = -17; p.Lean = 12; p.HeadRot = 20; p.HY = 3; p.NX = -20; p.NY = -2; p.NR = 78; p.FX = -14; p.FY = -2; p.FR = 78; p.HNX = 0; p.HNY = 22; p.HFX = 6; p.HFY = 21; p.Eye = OwlEye.Shut; p.Ears = .8; p.Near = p.Far = OwlHand.Open; }); var write = knee.With(p => { p.Lean = 20; p.HeadRot = 16; p.HNX = 16; p.HNY = 10; p.HFX = 10; p.HFY = 12; p.FarFront = true; p.Near = OwlHand.Pinch; p.Eye = OwlEye.Down; p.Ears = .6; });
        var tear = write.With(p => { p.HNX = 22; p.HNY = 7; p.HeadRot = 6; }); var give = knee.With(p => { p.Lean = 14; p.HeadRot = 2; p.HNX = 24; p.HNY = 6; p.HFX = 7; p.HFY = 19; p.Near = OwlHand.Pinch; p.Eye = OwlEye.Sad; p.Ears = .5; p.WindX = -.4; });
        return Act(32, new[] { (0, reel), (1, reel.With(p => { p.OffY = -7; p.Lean = -26; })), (3, knee.With(p => { p.HipY = -20; p.Lean = 22; })), (4, knee.With(p => p.HipY = -15)), (5, knee), (8, knee), (10, write), (19, write), (20, tear), (21, tear), (24, give), (27, give), (29, give.With(p => { p.Eye = OwlEye.Shut; p.HeadRot = 16; })), (31, give.With(p => { p.Eye = OwlEye.Shut; p.HeadRot = 18; })) },
            (i, g, r) =>
            {
                if (i < 4) { double y = Math.Min(Floor - 5, 70 + i * i * 12); Item(g, Quiet, new(CX - 44 - i * 5, y), i * 100 + 20); Item(g, Quiet, new(CX + 34 + i * 6, y - 6), -i * 90); Burst(g, r.T(0, -10), 12, 22 + i * 14, 5, 0, 0, 360, true); } else { Item(g, Quiet, new(CX - 66, Floor - 6), 0); Item(g, Quiet, new(CX + 102, Floor - 6), 0, true); }
                if (i is >= 10 and < 20) Writing(g, r, i); else if (i is >= 20 and < 23) Item(g, Book, r.HaF + new Pt(3, -3), -8); if (i >= 20) Item(g, Page, r.HaN + new Pt(6, -4), i < 23 ? 14 : -6 + Sin(i / 4.0) * 6); if (i > 4) Drift(g, new(CX, Floor - 60), 80, 58, 6, i / 26.0, 8);
            }, (i, p) => { if (i is >= 10 and < 20) { p.HNX += Sin(i / 3.0) * 1.8; p.HeadRot += Sin(i / 6.0) * 2; } if (i is > 4) p.HipY += Sin(i / 8.0) * .5; });
    }

    // ---- in the dark ----------------------------------------------------------------------------------------------------------------------------
    /// <summary>Flat out in the air, blades laid back, not a sound. The middle of the body is 28 px above the foot line.</summary>
    static readonly OwlPose Flat = Stand.With(p => { p.HipX = -14; p.HipY = -29; p.Lean = 80; p.HeadRot = -30; p.HX = 2; p.HY = 1; p.NX = -42; p.NY = -27; p.NR = 88; p.FX = -39; p.FY = -23; p.FR = 84; p.HNX = -21; p.HNY = 7; p.HFX = -18; p.HFY = 11; p.BladeN = 176; p.BladeF = 170; p.NO = 1; p.NA = 236; p.NB = 208; p.NC = 172; p.FO = 1; p.FA = 262; p.FB = 226; p.FC = 178; p.WL = .95; p.WindX = -2.4; p.Fall = .35; p.Flutter = 1.6; p.Through = true; });
    static IEnumerable<OwlPose> Glide()
    { for (int i = 0; i < 10; i++) { double t = i / 10.0, b = Sin(t); var p = Flat.With(q => { q.OffY = b * 1.6; q.Lean += b * 1.5; q.NA += b * 6; q.NB += Sin(t - .15) * 9; q.FA += b * 6; q.FB += Sin(t - .15) * 9; q.HeadRot -= b * 2; q.NY += Sin(t - .2) * 1.5; q.FY += Sin(t - .3) * 1.5; }); p.After = (g, r) => { Trail(g, CX - 46, Floor - 46, Floor - 12, 6, 5, 40); for (int j = 0; j < 3; j++) { double u = (t + j / 3.0) % 1; Quill(g, new(CX - 30 - u * 70, Floor - 44 + j * 14 + Math.Sin(u * 6) * 3), 175 + Math.Sin(u * 7 + j) * 30, 7, 3, true); } }; yield return p; } }
    /// <summary>Two violet eyes and a hint of ears. Nothing else.</summary>
    static Fig Eyes(int i)
    {
        var g = new Fig(W, H); bool shut = i is 11 or 12, half = i is 10 or 13; double sway = Sin(i / 24.0) * 1.5; Pt m = new(CX + 4 + Math.Round(sway), Floor - 52 + Math.Round(Sin(i / 24.0 + .25)));
        foreach (int s in new[] { -1, 1 })
        {
            Pt e = m + new Pt(s * 9, 0); double hgt = shut ? 0 : half ? 1.6 : 4.2; for (int y = -7; y <= 7; y++) for (int x = -9; x <= 9; x++) { double u = (x + .5) / 6.4, lid = -hgt + s * (x + .5) * .3, v = y + .5, low = hgt * Math.Sqrt(Math.Max(0, 1 - u * u)); if (Math.Abs(u) > 1 || v < lid || v < -low || v > low) continue; double d = Math.Sqrt(u * u + v * v / 20); g.C.Set((int)e.X + x, (int)e.Y + y, d < .34 ? White : d < .62 ? Moon : d < .84 ? Violet : Deep); } if (shut) Line(g, e - new Pt(6, 0), e + new Pt(6, 0), Deep);
            // the glow on the feathers around them, and one edge of an ear
            for (int y = -12; y <= 12; y++) for (int x = -13; x <= 13; x++) { double d = Math.Sqrt(x * x * .75 + y * y); int a = (int)e.X + x, b = (int)e.Y + y; if (!shut && d is > 7 and < 13 && g.C.Get(a, b).A == 0 && PixelCanvas.Bayer(a, b) < (13 - d) / 16) g.C.Set(a, b, Rgba.Hex("3A2A78")); }
            Pt p0 = m + new Pt(s * 8, -12), p1 = m + new Pt(s * 16, -17), p2 = m + new Pt(s * 21, -26); Line(g, p0, p1, Rgba.Hex("3A2A78")); Line(g, p1, p2, Haze); Line(g, p2, m + new Pt(s * 17, -14), Rgba.Hex("2B2240"));
        }
        return g;
    }
    static readonly OwlPose Ache = Stand.With(p => { p.HasN = p.HasF = false; p.Belt = true; p.HipY = -27; p.Lean = 20; p.HeadRot = 10; p.HY = 3; p.Eye = OwlEye.Shut; p.Ears = 1; p.Near = p.Far = OwlHand.Open; p.FarFront = true; });
    static OwlPose Ears(OwlPose p) { Reach(p, r => r.HP(8, 20)); return Reach(p, r => r.HP(37, 19), true); }
    // The bell: hands to the ears, the wings fold like paper, down like a stone. He hits the floor at 70%.
    static IEnumerable<OwlPose> Deaf()
    {
        var shock = Flat.With(p => { p.Lean = 50; p.HeadRot = -34; p.HipY = -34; p.HasN = p.HasF = false; p.Belt = true; p.Eye = OwlEye.Wide; p.BeakOpen = true; p.HNX = -8; p.HNY = -16; p.HFX = 14; p.HFY = -14; p.Near = p.Far = OwlHand.Open; p.NA = 250; p.NB = 280; p.FA = 290; p.FB = 262; p.WindX = 0; p.Ears = .4; });
        OwlPose Drop(double spin, double wing) => Ears(Ache.With(p => { p.OffY = -8; p.HipY = -32; p.Lean = 26; p.Spin = spin; p.NX = 4; p.NY = -8; p.NR = 20; p.FX = 12; p.FY = -12; p.FR = 10; p.NO = p.FO = wing; p.NA = 236; p.NB = 296; p.NC = 200; p.FA = 304; p.FB = 246; p.FC = 340; p.WL = .8; p.WindY = -3; p.Fall = -.4; p.BeakOpen = true; p.Through = true; }));
        var heap = Ears(Ache.With(p => { p.HipX = -5; p.HipY = -15; p.Lean = 40; p.HeadRot = 16; p.HY = 4; p.NX = -20; p.NY = -2; p.NR = 78; p.FX = 8; p.FY = 0; p.NO = p.FO = .45; p.NA = 180; p.NB = 160; p.NC = 120; p.FA = 0; p.FB = 20; p.FC = 60; }));
        return Act(14, new[] { (0, shock), (1, shock.With(p => { p.HNY = -18; p.HeadRot = -44; })), (2, Drop(-20, .9)), (5, Drop(-70, .8)), (9, Drop(-8, .7)), (10, heap), (13, Ears(heap.With(p => { p.TouchN = p.TouchF = 0; p.HipY = -17; p.Lean = 34; }))) },
            (i, g, r) => { if (i < 10) Burst(g, r.T(0, -8), 9, 26 + i * 5, 7 + i / 3, 0, 180, 360, true); if (i is >= 0 and < 7) foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { Pt c = r.HP(s < 0 ? 4 : 40, 18), d = Geo.Dir((s < 0 ? 180 : 0) + r.EdgeN * 0 + (k - 1) * 34, 1); Line(g, c + d * (9 + i % 2 * 3), c + d * (13 + i % 2 * 3), k == 1 ? White : Rgba.Hex("F2D889")); } if (i is 10 or 11 or 12) Burst(g, new(CX, Floor - 6), 14, 30 + (i - 10) * 16, 3, 0, 180, 360, true); });
    }
    // On a beam, hands on his ears, deeply annoyed.
    static IEnumerable<OwlPose> Cover()
    { for (int i = 0; i < 16; i++) { double t = i / 16.0, s = Sin(t * 4); int k = i; yield return Ears(Ache.With(p => { p.HipX = -4; p.HipY = -19 + s * .8; p.Lean = 26 + Sin(t) * 2; p.HeadRot = 8 + s * 3; p.NX = -7; p.FX = 6; p.Eye = k is 5 or 6 or 7 or 8 ? OwlEye.Sad : OwlEye.Shut; p.BeakOpen = k is 2 or 3; p.Ears = .9 + s * .1; p.Flutter = .8; p.WindX = -.4; })); } }
    static IEnumerable<OwlPose> Tumble()
    {
        for (int i = 0; i < 12; i++)
        {
            double t = i / 12.0, a = Sin(t * 2), b = Sin(t * 2 + .25); int k = i; var p = Stand.With(q => { q.OffY = -46; q.HipX = 0; q.HipY = -30; q.Spin = i * 30; q.Lean = 8 + a * 8; q.HeadRot = b * 14; q.NX = -10 - a * 7; q.NY = -4 + b * 6; q.NR = 40 + a * 30; q.FX = 10 + b * 7; q.FY = -8 - a * 6; q.FR = 20 - b * 30; q.HNX = -18; q.HNY = -4 + a * 12; q.HFX = 19; q.HFY = -6 + b * 12; q.BladeN = 200 + a * 30; q.BladeF = -20 + b * 30; q.NO = q.FO = .85; q.NA = 215 + a * 22; q.NB = 225 + b * 34; q.NC = 130; q.FA = 325 - b * 22; q.FB = 315 - a * 34; q.FC = 50; q.WL = .72; q.WindY = -3.4; q.Fall = -.3; q.Flutter = 3; q.Eye = OwlEye.Wide; q.BeakOpen = true; q.Through = true; });
            p.After = (g, r) => { for (int j = 0; j < 9; j++) { double u = ((1 - t) * 2 + j / 9.0) % 1; Quill(g, new(CX - 74 + j * 18.5, 8 + u * 150), 80 + j * 50 + t * 360, 8, j % 3 == 0 ? 1 : 0, true); } }; yield return p;
        }
    }
}
