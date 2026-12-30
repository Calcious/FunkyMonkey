using ForgeCore;
using static CharacterForge.PopPose;
using static CharacterForge.FlamingoLook;
using static CharacterForge.PopBase;
namespace CharacterForge;

/// <summary>Poses shared by all clips. A class of its own, so they exist before the clips do.</summary>
public static class PopBase
{
    /// <summary>Weight on one hip, a hand on it, the other leg shown off.</summary>
    public static readonly PopPose Stand = new();
    /// <summary>In the air: one leg long, one knee up, plumes spread.</summary>
    public static readonly PopPose Air = Stand.With(p => { p.OffY = -14; p.HipX = 0; p.HipY = -43; p.UpN = 1; p.AN = 104; p.EN = .98; p.UpF = 1; p.AF = 62; p.EF = .62; p.HNX = -16; p.HNY = -8; p.HFX = 17; p.HFY = -8; p.ON = p.OF = .9; p.Fall = .5; p.Flutter = 1.2; });
    /// <summary>On one toe, the other foot at the knee: the pirouette.</summary>
    public static readonly PopPose Toe = Stand.With(p => { p.HipX = 0; p.HipY = -44; p.Lean = 0; p.NX = 1; p.NR = 34; p.UpF = 1; p.AF = 66; p.EF = .56; p.PointF = 50; p.HNX = 9; p.HNY = 7; p.HFX = 9; p.HFY = 5; p.ON = p.OF = .5; });
    /// <summary>The kick of the sheet: one long line from the standing foot to the pointed toe, the neck pulled back against it.</summary>
    public static readonly PopPose Kick = Stand.With(p => { p.HipX = -3; p.HipY = -40.5; p.Lean = -17; p.HeadRot = 6; p.HX = -1; p.NX = -4; p.UpF = 1; p.AF = -6; p.EF = 1; p.PointF = 40; p.HNX = -17; p.HNY = 9; p.HFX = 14; p.HFY = -10; p.ON = .75; p.OF = .7; p.Glow = 1; });
    public static readonly PopPose High = Kick.With(p => { p.Lean = -24; p.HipX = -2; p.AF = -46; p.HX = -4; p.HeadRot = 2; p.HNX = -19; p.HNY = 4; p.HFX = 18; p.HFY = 3; p.ON = .95; });
    /// <summary>On the star: one leg over the other. The seat is 28 px above the foot line.</summary>
    public static readonly PopPose Sit = Stand.With(p => { p.HipX = -6; p.HipY = -36; p.Lean = -7; p.HeadRot = -2; p.UpF = 1; p.AF = 46; p.EF = .72; p.PointF = 14; p.UpN = 1; p.AN = 27; p.EN = .77; p.PointN = 30; p.HNX = -11; p.HNY = 12; p.HFX = 17; p.HFY = -3; p.Fan = PopFan.Far; p.FarFront = true; p.FanA = -40; p.ON = .35; p.OF = .35; p.Through = true; });
}

/// <summary>Electro Pop Flamingo: she dances. This file holds the tools of the animator, her effects and everything that is not an attack.</summary>
public static partial class FlamingoClips
{
    const int Floor = PopRig.Ground, W = PopRig.W, H = PopRig.H, CX = PopRig.CX;
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Ease(double t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); }
    internal static Clip Make(string n, int fps, bool loop, IEnumerable<PopPose> list) { var p = list.ToArray(); PopCloth.Run(p, fps, loop); return new(n, fps, loop, p.AsParallel().AsOrdered().Select(q => q == null ? new Fig(W, H) : PopRig.Draw(q)).ToList()); }
    /// <summary>Key poses on frames, eased between; neighbours are a snap. nudge adds life, fx paints over the finished frame, before under it. A null key is an empty stage.</summary>
    static PopPose[] Act(int n, (int at, PopPose pose)[] keys, Action<int, Fig, PopRig> fx = null, Action<int, PopPose> nudge = null, Action<int, Fig, PopRig> before = null)
    {
        var o = new PopPose[n];
        for (int i = 0; i < n; i++)
        {
            int k = 0; while (k + 1 < keys.Length && keys[k + 1].at <= i) k++; var a = keys[k]; var b = keys[Math.Min(k + 1, keys.Length - 1)]; if (a.pose == null) continue;
            var p = a.at == b.at || b.pose == null || i <= a.at ? a.pose.With(_ => { }) : Mix(a.pose, b.pose, Ease((i - a.at) / (double)(b.at - a.at))); int f = i; nudge?.Invoke(i, p); if (fx != null) p.After = (g, r) => fx(f, g, r); if (before != null) p.Before = (g, r) => before(f, g, r); o[i] = p;
        }
        return o;
    }

    public static IEnumerable<Clip> All()
    {
        yield return Make("idle", 12, true, Idle()); yield return Make("walk", 16, true, Walk()); yield return Make("turn", 20, false, Turn()); yield return Make("intro", 9, false, Intro()); yield return Make("phase", 16, false, Phase());
        yield return Make("recover", 10, true, Recover()); yield return Make("stagger", 14, false, Stagger()); yield return Make("defeat", 8, false, Defeat());
        yield return Make("conduct", 12, true, Conduct()); yield return Make("annoyed", 20, false, Annoyed()); yield return Make("tumble", 16, true, Tumble()); yield return Make("rise", 20, false, Rise()); yield return Make("step", 20, false, Step());
        foreach (var c in Attacks()) yield return c;
        yield return Make("play_loop", 12, true, Play());
    }
    /// <summary>What her copies can do.</summary>
    public static IEnumerable<Clip> ForCopies() { yield return Make("idle", 12, true, Idle()); yield return Make("step", 20, false, Step()); yield return Make("telegraph_spotlight_step", 20, false, Warn(9, StepTell, 4)); yield return Make("attack_spotlight_step", 25, false, SpotlightStep()); }

    // ---- effects: stars, ribbons, glitter ---------------------------------------------------------------------------------
    internal static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }
    static void Put(Fig g, double x, double y, Rgba c, bool behind = false) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); if (i > 1 && i < W - 2 && j > 1 && j < Floor && (!behind || g.C.Get(i, j).A == 0)) g.C.Set(i, j, c); }
    static void Line(Fig g, Pt a, Pt b, Rgba c, bool behind = false) { int n = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))) + 1; for (int i = 0; i <= n; i++) { Pt p = Geo.Mix(a, b, (double)i / n); Put(g, p.X, p.Y, c, behind); } }
    static readonly Rgba[] Party = { Aqua, Pink, GoldC, Hot, White, Blue };
    /// <summary>A five-pointed star with a white heart.</summary>
    static void Star(Fig g, Pt c, double r, double rot, Rgba col, bool behind = false)
    {
        if (r < 2.4) { Put(g, c.X, c.Y, White, behind); Put(g, c.X - 1, c.Y, col, behind); Put(g, c.X + 1, c.Y, col, behind); Put(g, c.X, c.Y - 1, col, behind); Put(g, c.X, c.Y + 1, col, behind); return; }
        var t = new PixelCanvas(W, H); t.Poly(Star5(c, r, rot), col); if (r > 4) t.Poly(Star5(c, r * .55, rot), White); for (int y = Math.Max(0, (int)(c.Y - r - 1)); y < Math.Min(H, c.Y + r + 2); y++) for (int x = Math.Max(0, (int)(c.X - r - 1)); x < Math.Min(W, c.X + r + 2); x++) if (t.Get(x, y).A > 0) Put(g, x, y, t.Get(x, y), behind);
    }
    /// <summary>A flash with four long rays.</summary>
    static void Flash(Fig g, Pt c, int r, Rgba col) { for (int i = -r; i <= r; i++) { Rgba k = Math.Abs(i) <= r / 2 ? White : col; Put(g, c.X + i, c.Y, k); Put(g, c.X, c.Y + i, k); if (Math.Abs(i) <= r / 2) { Put(g, c.X + i, c.Y + i, Math.Abs(i) <= r / 4 ? White : col); Put(g, c.X + i, c.Y - i, Math.Abs(i) <= r / 4 ? White : col); } if (Math.Abs(i) <= r / 4) { Put(g, c.X + i, c.Y + 1, White); Put(g, c.X + 1, c.Y + i, White); } } }
    /// <summary>A ribbon of light, aqua where it began and pink where the foot is now.</summary>
    static void Ribbon(Fig g, Pt c, double rx, double ry, double tilt, double from, double to, double w, bool behind = false, double fade = 0)
    {
        double span = Math.Abs(to - from); int dir = Math.Sign(to - from);
        for (int y = 2; y < Floor; y++) for (int x = 2; x < W - 2; x++)
        {
            Pt q = (new Pt(x + .5, y + .5) - c).Rotate(-tilt); double u = q.X / rx, v = q.Y / ry, rad = Math.Sqrt(u * u + v * v); if (rad > 1 || rad < .15) continue; double t = ((Math.Atan2(v, u) * 57.29578 - from) * dir % 360 + 360) % 360 / span; if (t > 1 || t < fade) continue; t = (t - fade) / (1 - fade);
            double s = Math.Sqrt(q.X * q.X + q.Y * q.Y), inward = (1 - rad) * s / Math.Max(.01, rad), fat = w * Math.Pow(Math.Sin(Math.PI * Math.Pow(t, .75)), .8); if (inward > fat) continue; double k = inward / Math.Max(.6, fat); if (fade > 0 && k > .55 && (x + y) % 2 == 0) continue;
            Put(g, x, y, k is > .2 and < .5 && fade < .5 ? White : k > .82 ? Purple : t < .4 ? (k < .2 ? Blue : Aqua) : t < .6 ? (k < .2 ? Purple : Rgba.Hex("C8A0FF")) : k < .2 ? Hot : Pink, behind);
        }
    }
    /// <summary>Glitter around a point. t runs on; each piece sinks, turns and starts again.</summary>
    static void Glitter(Fig g, Pt c, double rx, double ry, int n, double t, int seed, bool behind = true) { for (int i = 0; i < n; i++) { double u = (t + Noise(i, seed) / 255.0) % 1; if (u is < .05 or > .95) continue; Pt p = new(c.X + (Noise(i, seed + 1) / 127.5 - 1) * rx + Math.Sin(u * 8 + i) * 3, c.Y - ry + u * ry * 2); Rgba k = Party[i % 4]; if ((int)(u * 14 + i) % 3 == 0) Star(g, p, i % 4 == 0 ? 3.4 : 2, i * 40, k, behind); else { Put(g, p.X, p.Y, k, behind); if (i % 2 == 0) Put(g, p.X + 1, p.Y, k, behind); } } }
    /// <summary>Stars leaving a point in all directions.</summary>
    static void Burst(Fig g, Pt c, int n, double r, int seed, double from = 0, double to = 360, bool behind = false) { for (int i = 0; i < n; i++) { double a = from + (to - from) * (i + Noise(i, seed) / 400.0) / n, d = r * (.55 + Noise(i, seed + 4) / 560.0); Pt p = c + Geo.Dir(a, d); if (p.Y > Floor - 3) p = p with { Y = Floor - 3 }; if (i % 3 == 0) Star(g, p, 3.6, a, Party[i % 6], behind); else Line(g, p, p + Geo.Dir(a, 3 + i % 3 * 2), Party[i % 6], behind); } }
    static void Streaks(Fig g, double x, double y0, double y1, int n, int k, double len) { for (int i = 0; i < n; i++) { double y = y0 + (y1 - y0) * i / Math.Max(1, n - 1), l = len * (.4 + Noise(i, k) / 420.0), s = x - Noise(i, k + 3) / 9.0; for (double u = 0; u < l; u++) if (u < l * .7 || (int)u % 3 != 0) Put(g, s - u, y, u < l * .3 ? White : i % 2 == 0 ? Aqua : Pink, true); } }
    /// <summary>A pool of light on the floor. Gold belongs to the safe places of the game, so hers is pink and aqua.</summary>
    static void Pool(Fig g, double x, double rx, Rgba edge, Rgba fill) { for (int i = (int)-rx; i <= rx; i++) for (int j = -4; j < 0; j++) { double d = i * i / (rx * rx) + (j + .5) * (j + .5) / 16.0; if (d > 1) continue; Put(g, x + i, Floor + j, d > .72 ? edge : fill, true); } }
    static void Dizzy(Fig g, Pt c, double t) { for (int i = 0; i < 4; i++) { double a = (t + i / 4.0) * Math.PI * 2; Star(g, c + new Pt(Math.Cos(a) * 17, Math.Sin(a) * 5), 4.2, a * 57, i % 2 == 0 ? GoldC : Pink, Math.Sin(a) < 0); } }
    static void Sweat(Fig g, Pt p) { Put(g, p.X, p.Y - 1, White); Put(g, p.X, p.Y, Aqua); Put(g, p.X, p.Y + 1, Aqua); Put(g, p.X + 1, p.Y + 1, Blue); }
    static void Drop(Fig g, Pt p) { for (int y = -3; y < 4; y++) for (int x = -1; x < 3; x++) if (y > -1 && !(y == 3 && x is -1 or 2 && y == 3) || y < 0 && x is 0 or 1 && y < 0 && (y > -3 || x == 0)) Put(g, p.X + x, p.Y + y, x == 0 && y < 2 ? White : x == 2 || y == 3 ? Blue : Aqua); }
    static void Loose(Fig g, Pt at, double deg, double len, bool behind = false) { Pt u = Geo.Dir(deg), n = new(-u.Y, u.X); for (double t = -.5; t <= .5; t += .4 / len) { double h = len * .2 * Math.Sqrt(Math.Max(0, 1 - 4 * t * t)); for (double s = -h; s <= h; s += .5) Put(g, at.X + u.X * t * len + n.X * s, at.Y + u.Y * t * len + n.Y * s, t > .2 ? Purple : s < 0 ? Pink : Hot, behind); } Line(g, at - u * (len * .6), at + u * (len * .3), Blush, behind); }

    // ---- standing, walking, turning -------------------------------------------------------------------------------------------
    // Four beats: the hip rolls, the free heel taps, once she ruffles the wing.
    static IEnumerable<PopPose> Idle()
    {
        for (int i = 0; i < 24; i++)
        {
            double t = i / 24.0, b = Sin(t * 2), beat = Math.Max(0, Sin(t * 4 + .25)), fluff = i is >= 16 and <= 20 ? 1 : 0; int k = i;
            yield return Stand.With(p => { p.HipX += Sin(t * 2 - .1) * .8; p.HipY += b * .5; p.Lean += Sin(t * 2) * 1.4; p.HX = Sin(t * 2 - .2) * 1.1; p.HY = b * .5; p.HeadRot = Sin(t * 2 - .25) * 3; p.FR = beat * 16; p.HFX += Sin(t * 2 - .15) * 1.4; p.HFY += Sin(t * 2 - .3) * 1.4 - fluff * 3; p.OF = .2 + fluff * .4; p.ON = .2 + fluff * .15; p.Eye = k is 10 or 11 ? PopEye.Shut : PopEye.Cool; p.WindX = -.12; });
        }
    }
    // The catwalk: one foot exactly before the other, hips swing, the head stays level.
    static IEnumerable<PopPose> Walk()
    {
        (double x, double y, double r) Foot(double t) { t -= Math.Floor(t); if (t < .56) { double u = t / .56; return (18 - u * 35, 0, Math.Max(0, u - .6) * 105 - Math.Max(0, .12 - u) * 120); } double s = (t - .56) / .44; return (-17 + Ease(Ease(s)) * 35, -Math.Sin(s * Math.PI) * 10, 58 * (1 - s) * (1 - s) - 14 * s * s); }
        for (int i = 0; i < 16; i++)
        {
            double t = i / 16.0, sw = Math.Cos(t * Math.PI * 2); var n = Foot(t); var f = Foot(t + .5);
            yield return Stand.With(p => { p.HipX = -.5 + Sin(t) * .8; p.HipY = -38 - Math.Abs(Sin(t)) * 2.6; p.Lean = -5 + Sin(t * 2) * 1; p.NX = n.x; p.NY = n.y; p.NR = n.r; p.FX = f.x; p.FY = f.y; p.FR = f.r; p.HNX = -5 - sw * 8; p.HNY = 18 - Math.Abs(sw) * 1.5; p.HFX = 5 + sw * 8; p.HFY = 18 - Math.Abs(sw) * 1.5; p.ON = .3; p.OF = .3; p.HX = Sin(t * 2 + .3) * .8; p.HeadRot = 4; p.WindX = -.7; });
        }
    }
    // A pivot on one toe. The body goes round and the head stays with the audience until it cannot any longer.
    static IEnumerable<PopPose> Turn()
    {
        var old = Stand.With(p => p.Flip = true); yield return old.With(p => { p.HipY = -37; p.HNX = 8; p.HNY = 9; }); yield return Toe.With(p => { p.Flip = true; p.HipY = -42; });
        yield return Toe.With(p => { p.Flip = true; p.View = PopView.Front; p.Wide = .85; }); yield return Toe.With(p => { p.View = PopView.Front; p.HeadFlip = true; }); yield return Toe.With(p => { p.HeadFlip = true; p.Wide = .8; }); yield return Toe.With(p => { p.Face = PopView.Front; p.HX = 2; });
        yield return Toe.With(p => { p.HeadRot = 8; p.HNX = -12; p.HNY = 4; p.HFX = 14; p.HFY = 4; p.ON = p.OF = .8; }); yield return Stand.With(p => { p.HipY = -38; p.HeadRot = 4; p.HNX = -10; p.HNY = 9; p.ON = p.OF = .5; }); yield return Stand.With(p => { p.HNX = -4; p.HNY = 12; p.ON = .3; }); yield return Stand;
    }

    // ---- the entrance -------------------------------------------------------------------------------------------------------------
    static readonly PopPose Behind = Stand.With(p => { p.View = p.Face = PopView.Back; p.HipX = -2; p.HipY = -40.4; p.Lean = 2; p.NX = -8; p.FX = 9; p.NR = 0; p.HNX = -7; p.HNY = 13; p.HFX = 7; p.HFY = -20; p.Far = PopHand.Snap; p.OF = .7; p.ON = .2; p.Fan = PopFan.None; });
    static IEnumerable<PopPose> Intro()
    {
        var hip = Behind.With(p => { p.HipX = 1; p.Lean = -3; p.HeadRot = 5; }); var snap = Behind.With(p => { p.HFY = -21; p.HFX = 9; p.Lean = 0; }); var prep = Behind.With(p => { p.HipY = -37; p.HFX = 14; p.HFY = -6; p.HNX = -14; p.HNY = 4; p.ON = p.OF = .7; });
        var wind = Stand.With(p => { p.HipX = -6; p.HipY = -35; p.Lean = 8; p.UpF = 1; p.AF = 74; p.EF = .6; p.HNX = -15; p.HNY = 10; p.HFX = 12; p.HFY = 8; p.HeadRot = 10; p.ON = .6; });
        return Act(32, new[] { (0, Behind), (3, hip), (6, Behind), (8, snap), (9, snap), (12, hip.With(p => { p.HFY = -20; })), (14, prep), (15, Toe.With(p => { p.Flip = true; p.HeadFlip = false; p.Face = PopView.Side; })), (16, Toe.With(p => p.View = PopView.Front)), (17, Toe.With(p => { p.View = PopView.Back; p.Face = PopView.Side; p.HeadFlip = true; })), (18, Toe.With(p => { p.View = PopView.Front; p.Face = PopView.Front; })), (19, wind), (20, High.With(p => { p.AF = -54; p.Lean = -28; })), (21, High), (26, High.With(p => p.AF = -44)), (28, Toe.With(p => { p.HNX = -14; p.HNY = 2; p.HFX = 15; p.HFY = 2; p.ON = p.OF = .8; })), (31, Stand) },
            (i, g, r) =>
            {
                if (i is 8 or 9) Flash(g, r.HaF + new Pt(1, -6), i == 8 ? 11 : 6, Aqua); if (i >= 9) Glitter(g, new(CX, Floor - 60), 78, 56, Math.Min(12, (i - 8) * 2), i / 16.0, 3); if (i is >= 15 and <= 18) Ribbon(g, new(CX, Floor - 20), 44, 9, 0, i * 90, i * 90 + 250, 5); if (i is >= 20 and <= 23) Ribbon(g, r.T(2, 0), 53, 53, 0, 75, -48, 11 - (i - 20) * 2, true, (i - 20) * .2); if (i is 20 or 21) Flash(g, r.ToeF + new Pt(4, -6), 14 - (i - 20) * 5, Pink); if (i is >= 21 and <= 26) Burst(g, r.ToeF, 8, 10 + (i - 21) * 5, 4, 0, 360, true);
            },
            (i, p) => { if (i < 8) { p.HeadRot += Sin(i / 4.0) * 3; p.Dark = .78; } else if (i == 8) p.Dark = .25; if (i is > 21 and < 27) { p.Lean += Sin(i / 3.0) * .7; } });
    }
    // A new act: arms wide, eyes shut, she drinks it in. Then she looks at him again.
    static IEnumerable<PopPose> Phase()
    {
        var low = Stand.With(p => { p.HipY = -34; p.Lean = 16; p.HeadRot = 18; p.HY = 2; p.NX = -7; p.FX = 8; p.HNX = 8; p.HNY = 12; p.HFX = 3; p.HFY = 14; p.Eye = PopEye.Shut; }); var wide = Stand.With(p => { p.HipX = -1; p.HipY = -42; p.Lean = -12; p.HeadRot = -24; p.HX = -1; p.NX = -5; p.FX = 7; p.FR = 24; p.NR = 10; p.HNX = -19; p.HNY = -9; p.HFX = 20; p.HFY = -10; p.ON = p.OF = 1; p.Eye = PopEye.Shut; p.Glow = .6; p.Fall = .6; p.Flutter = 1.4; });
        return Act(24, new[] { (0, Stand), (4, low), (5, low), (7, Mix(Stand, wide, 1.08)), (9, wide), (17, wide), (20, Stand.With(p => { p.HipY = -38; p.HNX = -8; p.HNY = 6; p.HFX = 16; p.HFY = -4; p.Eye = PopEye.Wink; p.OF = .5; })), (23, Stand) },
            (i, g, r) => { if (i is >= 7 and <= 18) { double k = i - 6; Burst(g, r.T(0, -10), 16, 20 + k * 8, 3, 0, 360, true); Glitter(g, new(CX, Floor - 64), 92, 60, 16, i / 14.0, 6); } if (i is 20 or 21) Flash(g, r.HP(26, 16), 8 - (i - 20) * 3, Aqua); }, (i, p) => { if (i is > 8 and < 18) { double b = Sin(i / 5.0); p.HNY += b * 2; p.HFY += b * 2; p.HeadRot += b * 2; } });
    }

    // ---- open to be hit --------------------------------------------------------------------------------------------------------------
    // The pose for a camera that is not there. Chest open, wings limp, out of breath: hit her now.
    static readonly PopPose Posing = Stand.With(p => { p.HipX = -5; p.HipY = -33; p.Lean = -32; p.HeadRot = -26; p.HX = -3; p.HY = 1; p.NX = -14; p.FX = 28; p.FR = -30; p.HNX = 5; p.HNY = 12; p.HFX = 20; p.HFY = 10; p.OF = .12; p.ON = .1; p.Eye = PopEye.Shut; p.BeakOpen = true; p.Fall = 1.2; });
    static IEnumerable<PopPose> Recover()
    {
        for (int i = 0; i < 16; i++)
        {
            double t = i / 16.0, b = Sin(t * 2); int k = i; var p = Posing.With(q => { q.HipY += b * 2.2; q.Lean += b * 4.5; q.Wide = 1.1 + b * .14; q.HeadRot += Sin(t * 2 - .12) * 4; q.HY += b * .8; q.HNY += b * .8; q.HFY += b * 1.6; q.BeakOpen = k % 8 < 5; });
            p.After = (g, r) => { for (int s = 0; s < 3; s++) { double u = (t * 2 + s / 3.0) % 1; Drop(g, r.HP(4 - s * 3 - u * 9, 8 + s * 4 + u * u * 24)); } if (k % 8 < 4) { Pt m = r.HP(42, 24 - k % 8 * 2); for (int s = 0; s < 3; s++) { double x = m.X + s * 4 + k % 8, y = m.Y - s % 2 * 3; for (int c = 0; c < 9; c++) if (c is not (0 or 2 or 6 or 8) || s == 1) Put(g, x + c % 3, y + c / 3, c == 8 || c == 7 ? Blush : White); } } if (k is 3 or 4) Flash(g, new(CX + 58, Floor - 74), k == 3 ? 9 : 5, White); if (k is 11 or 12) Flash(g, new(CX + 44, Floor - 26), k == 11 ? 7 : 4, White); }; yield return p;
        }
    }
    static IEnumerable<PopPose> Stagger()
    {
        var hit = Stand.With(p => { p.HipX = -7; p.HipY = -39; p.Lean = -26; p.HeadRot = -20; p.HX = -3; p.NX = -10; p.UpF = 1; p.AF = 38; p.EF = .9; p.HNX = -17; p.HNY = -6; p.HFX = 17; p.HFY = -8; p.ON = p.OF = .8; p.Eye = PopEye.Wide; p.BeakOpen = true; });
        // knees together, feet crossed, the tiara over one eye
        var fwd = Stand.With(p => { p.HipX = 0; p.HipY = -35; p.Lean = 20; p.HeadRot = 16; p.HX = 3; p.HY = 3; p.NX = 9; p.NR = 8; p.FX = -4; p.FR = 14; p.HNX = -3; p.HNY = 20; p.HFX = 8; p.HFY = 19; p.ON = p.OF = .05; p.Eye = PopEye.Dizzy; p.Slipped = true; }); var back = fwd.With(p => { p.HipX = -4; p.HipY = -37; p.Lean = -12; p.HeadRot = -10; p.HX = -3; p.HNX = -12; p.HNY = 16; p.HFX = 14; p.HFY = 14; }); var rest = fwd.With(p => { p.HipX = -2; p.Lean = 12; p.HeadRot = 8; });
        return Act(18, new[] { (0, hit), (1, hit.With(p => { p.HipX = -10; p.Lean = -30; })), (4, fwd), (5, fwd), (9, back), (10, back), (14, rest), (17, rest.With(p => { p.Lean = 9; p.HipY = -36; })) }, (i, g, r) => { if (i < 3) Burst(g, r.HP(26, 20), 9, 18 + i * 10, 5); else Dizzy(g, r.HP(17, 6) - new Pt(0, 9), i / 9.0); }, (i, p) => { if (i > 3) { p.HeadRot += Sin(i / 7.0) * 9; p.HipX += Sin(i / 7.0) * 2.5; } });
    }
    // Down with grace, a kiss for the last row, and the lights go out on her one by one.
    static IEnumerable<PopPose> Defeat()
    {
        var reel = Stand.With(p => { p.HipX = -5; p.HipY = -43; p.Lean = -22; p.HeadRot = -24; p.HX = -2; p.OffY = -4; p.UpN = 1; p.AN = 96; p.UpF = 1; p.AF = 46; p.EF = .9; p.HNX = -18; p.HNY = -8; p.HFX = 17; p.HFY = -10; p.ON = p.OF = .9; p.Eye = PopEye.Wide; p.BeakOpen = true; }); var toe = Toe.With(p => { p.Eye = PopEye.Shut; p.HNX = -8; p.HNY = -18; p.HFX = 12; p.HFY = -16; p.ON = p.OF = .8; p.Lean = -6; p.HeadRot = -10; });
        // the swan: one leg folded under her, one long in front, the body over it
        var swan = Stand.With(p => { p.HipX = -10; p.HipY = -13; p.Lean = 6; p.HeadRot = 10; p.UpN = 1; p.AN = 34; p.EN = .52; p.PointN = 30; p.UpF = 1; p.AF = 11; p.EF = .98; p.PointF = 50; p.HNX = -13; p.HNY = 15; p.HFX = 15; p.HFY = 9; p.ON = p.OF = .5; p.Eye = PopEye.Shut; }); var bow = swan.With(p => { p.Lean = 34; p.HeadRot = 26; p.HX = 3; p.HY = 3; p.HFX = 19; p.HFY = 9; p.HNX = -14; p.HNY = 9; });
        var kiss = swan.With(p => { p.Lean = -4; p.HeadRot = -4; p.HFX = 15; p.HFY = -12; p.FarFront = true; p.Eye = PopEye.Shut; }); var blow = kiss.With(p => { p.HFX = 21; p.HFY = -5; p.HeadRot = 2; p.Eye = PopEye.Wink; p.BeakOpen = true; }); var end = swan.With(p => { p.Lean = 2; p.HeadRot = -12; p.HFX = 14; p.HFY = 10; p.Eye = PopEye.Shut; });
        return Act(32, new[] { (0, reel), (1, reel.With(p => { p.OffY = -7; p.Lean = -28; })), (3, Stand.With(p => { p.HipY = -34; p.Lean = 10; p.Eye = PopEye.Shut; })), (6, toe), (8, toe), (12, swan), (14, bow), (16, bow), (19, kiss), (20, kiss), (22, blow), (24, blow), (27, end), (31, end) },
            (i, g, r) => { if (i < 4) { Burst(g, r.T(0, -8), 12, 20 + i * 13, 5, 0, 360, true); for (int k = 0; k < 4; k++) Loose(g, new(CX - 40 + k * 26, 60 + i * 14 + k * 6), i * 40 + k * 70, 9, true); } if (i is >= 22 and <= 27) { double u = i - 22; for (int k = 0; k < 3; k++) if (u >= k * .6) Heart(g, r.HP(40, 20) + new Pt(4 + (u - k * .6) * 9, -(u - k * .6) * 4 + Math.Sin(u + k) * 3), k % 2 == 0 ? Hot : Pink); } if (i is > 5 and < 27) Glitter(g, new(CX, Floor - 56), 70, 52, 9 - i / 4, i / 22.0, 8); },
            (i, p) => { p.Dark = i < 27 ? 0 : i < 28 ? .28 : i < 30 ? .52 : i < 31 ? .7 : .82; });
    }
    static void Heart(Fig g, Pt c, Rgba k) { string[] s = { ".x.x.", "xwxxx", "xxxxx", ".xxx.", "..x.." }; for (int y = 0; y < 5; y++) for (int x = 0; x < 5; x++) if (s[y][x] != '.') Put(g, c.X + x - 2, c.Y + y - 2, s[y][x] == 'w' ? White : k); }

    // ---- high above, and between two places --------------------------------------------------------------------------------------------
    static IEnumerable<PopPose> Conduct()
    {
        for (int i = 0; i < 16; i++)
        {
            // a figure of eight with the fan; the free foot keeps time
            double t = i / 16.0; int k = i; var p = Sit.With(q => { q.HFX = 15 + Sin(t) * 5; q.HFY = -6 + Sin(t * 2) * 7; q.FanA = -42 + Sin(t - .1) * 34; q.HeadRot = Sin(t - .12) * 6; q.HX = Sin(t - .1) * 1.6; q.Lean += Sin(t) * 2; q.AN += Sin(t * 2) * 5; q.PointN = 26 + Sin(t * 2 - .15) * 16; q.Eye = k is 9 or 10 or 11 ? PopEye.Shut : PopEye.Cool; }); p.After = (g, r) => { Pt e = r.HaF + Geo.Dir(p.FanA, 21); Flash(g, e, k % 8 < 2 ? 5 : 2, Aqua); for (int j = 1; j < 4; j++) { double u = t - j * .045; Pt q = r.HaF + new Pt((Sin(u) - Sin(t)) * 5, (Sin(u * 2) - Sin(t * 2)) * 7) + Geo.Dir(-42 + Sin(u - .1) * 34, 21); Put(g, q.X, q.Y, j < 2 ? White : Pink, true); Put(g, q.X + 1, q.Y, Pink, true); } }; yield return p;
        }
    }
    static IEnumerable<PopPose> Annoyed()
    {
        var up = Stand.With(p => { p.HipY = -41; p.Lean = -6; p.HeadRot = -10; p.UpF = 1; p.AF = 60; p.EF = .55; p.HNX = -5; p.HNY = 19; p.HFX = 7; p.HFY = 19; p.Near = p.Far = PopHand.Fist; p.Eye = PopEye.Shut; }); var stamp = Stand.With(p => { p.HipX = -1; p.HipY = -36; p.Lean = 12; p.HeadRot = 10; p.HX = 3; p.HY = 2; p.FX = 9; p.NX = -7; p.HNX = -9; p.HNY = 18; p.HFX = 13; p.HFY = 16; p.Near = p.Far = PopHand.Fist; p.ON = p.OF = .5; p.BeakOpen = true; });
        return Act(10, new[] { (0, Stand), (2, up), (3, up), (4, stamp), (6, stamp), (9, Stand) }, (i, g, r) => { if (i is >= 4 and <= 6) { Burst(g, r.ToeF, 7, 10 + (i - 4) * 9, 3, 180, 360); } if (i >= 4) Loose(g, new(CX - 22 - (i - 4) * 5, Floor - 66 - Math.Sin((i - 4) * .5) * 12 + (i - 4) * 2), 30 + i * 44, 10); });
    }
    static IEnumerable<PopPose> Tumble()
    {
        for (int i = 0; i < 12; i++)
        {
            double t = i / 12.0, a = Sin(t * 2), b = Sin(t * 2 + .25); var p = Stand.With(q => { q.OffY = -40; q.HipX = 0; q.HipY = -39; q.Spin = i * 30; q.Lean = a * 9; q.HeadRot = b * 14; q.UpN = q.UpF = 1; q.AN = 118 + a * 22; q.EN = .82 + b * .15; q.AF = 48 - b * 24; q.EF = .8 - a * .15; q.HNX = -17; q.HNY = -4 + a * 11; q.HFX = 18; q.HFY = -5 + b * 11; q.ON = q.OF = .8; q.WindY = -3; q.Fall = -.2; q.Flutter = 2.4; q.Eye = PopEye.Wide; q.BeakOpen = true; q.Through = true; q.Fan = PopFan.None; });
            p.After = (g, r) => { for (int j = 0; j < 11; j++) { double u = ((1 - t) * 2 + j / 11.0) % 1; Pt c = new(CX - 80 + j * 16, 8 + u * 150); if (j % 4 == 0) Loose(g, c, 80 + j * 50 + t * 360, 9, true); else Star(g, c, j % 2 == 0 ? 4 : 2, t * 360 + j * 50, Party[j % 6], true); } }; yield return p;
        }
    }
    // Down, a coiled spring, and gone through the ceiling in a line of light.
    static readonly PopPose Coil = Stand.With(p => { p.HipX = -5; p.HipY = -22; p.Lean = 26; p.HeadRot = -8; p.NX = -7; p.NR = 20; p.FX = 5; p.FR = 20; p.HNX = -16; p.HNY = 9; p.HFX = 2; p.HFY = 19; p.ON = .8; p.OF = .5; p.Glow = .6; }), Shoot = Stand.With(p => { p.HipX = 0; p.HipY = -45; p.Lean = 0; p.HeadRot = -20; p.HY = -2; p.UpN = p.UpF = 1; p.AN = 94; p.AF = 88; p.PointN = p.PointF = 62; p.HNX = -3; p.HNY = -21; p.HFX = 3; p.HFY = -21; p.ON = p.OF = .4; p.Glow = 1; p.WindY = 5; p.Fall = 2; p.Flutter = 0; });
    static IEnumerable<PopPose> Rise() => Act(7, new[] { (0, Coil), (1, Coil.With(p => p.HipY = -19)), (2, Shoot.With(p => p.OffY = -8)), (3, Shoot.With(p => p.OffY = -30)), (4, Shoot.With(p => p.OffY = -44)), (5, null), (6, null) }.Select(k => ((int, PopPose))k).ToArray(), (i, g, r) => Launch(g, i - 2)).Select((p, i) => p ?? Empty((g, r) => Launch(g, i - 2)));
    /// <summary>No dancer, only what she leaves in the air.</summary>
    static PopPose Empty(Action<Fig, PopRig> fx) => Stand.With(p => { p.OffX = 9000; p.Fan = PopFan.None; p.Through = true; }).Also(p => p.After = fx);
    static PopPose Also(this PopPose p, Action<PopPose> f) { f(p); return p; }
    static void Launch(Fig g, int k)
    {
        if (k < 0) return; double w = new[] { 5.0, 9, 11, 7, 3 }[Math.Min(4, k)]; for (int y = 3; y < Floor - 2; y++) for (double x = -w; x <= w; x++) { double e = Math.Abs(x) / w, top = k == 0 ? 90 : k == 1 ? 40 : 0; if (y < top || k > 2 && Noise(y / 5, (int)x) < (k - 2) * 90) continue; Put(g, CX + x, y, e < .3 ? White : e < .6 ? Aqua : e < .85 ? Pink : Purple, true); } Burst(g, new(CX, Floor - 6), 10, 16 + k * 14, 4, 180, 360, true); if (k > 1) Glitter(g, new(CX, Floor - 80), 24, 76, 10, k / 9.0, 5);
    }
    // One long crossing step that dissolves into light and comes out of it again.
    static IEnumerable<PopPose> Step()
    {
        var cross = Stand.With(p => { p.HipX = 3; p.HipY = -34; p.Lean = 22; p.HeadRot = -4; p.HX = 2; p.NX = 17; p.FX = -15; p.FR = 40; p.HNX = -17; p.HNY = 5; p.HFX = 14; p.HFY = 9; p.ON = .8; p.OF = .5; p.WindX = -4; p.Glow = 1; }); var turn = cross.With(p => { p.View = PopView.Back; p.Wide = .7; p.Lean = 10; p.HipY = -38; p.NX = 4; p.FX = -4; p.FR = 30; }); var outp = Stand.With(p => { p.HipX = -4; p.HipY = -36; p.Lean = -8; p.NX = -8; p.FX = 14; p.HNX = -14; p.HNY = 7; p.HFX = 15; p.HFY = 4; p.ON = .6; p.OF = .5; p.WindX = -2; });
        return Act(5, new[] { (0, cross.With(p => p.Lean = 14)), (1, cross), (2, turn), (3, outp), (4, Stand) }, (i, g, r) => { Light(g, new[] { .2, .55, .8, .4, 0 }[i], i); if (i is 1 or 2 or 3) Streaks(g, CX - 14, Floor - 78, Floor - 8, 9, i, 60); if (i < 4) Glitter(g, new(CX, Floor - 44), 40, 42, 8, i / 7.0, 5, false); });
    }
    /// <summary>Turns the figure into lines of light: k from 0, solid, to 1.</summary>
    static void Light(Fig g, double k, int seed) { for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { var c = g.C.Get(x, y); if (c.A == 0) continue; double l = (c.R + c.G * 1.4 + c.B) / 867.0; if (Noise(y / 2, seed) < k * 255) g.C.Px[y * W + x] = l < .28 ? Purple : l < .55 ? Blue : l < .8 ? Aqua : White; else if (k > .5 && Noise(x / 2 + 3, y + seed) < (k - .5) * 200) g.C.Erase(x, y); } }
}
