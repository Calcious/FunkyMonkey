using ForgeCore;
using static CharacterForge.DubPose;
using static CharacterForge.DubLook;
using static CharacterForge.DubBase;
namespace CharacterForge;

/// <summary>Poses shared by the clips. Quiet ones are statues, loud ones are posters.</summary>
public static class DubBase
{
    public static readonly DubPose Stand = new();
    public static void Wheel(DubPose p, double q = 1) { p.TDir = 270; p.TSpread = 196 * q; p.TCurl = 0; p.TLen = 1; p.TW = 1; p.TX = 4; }
    /// <summary>Tail open, arms wide, chin up: look at me.</summary>
    public static readonly DubPose Show = Stand.With(p => { Wheel(p); p.HipY = -36; p.Lean = -8; p.HY = -17; p.HeadRot = -12; p.HNX = -22; p.HNY = -8; p.EN = 1; p.NF = 222; p.NO = .9; p.HFX = 24; p.HFY = -8; p.EF = -1; p.FF = -42; p.FO = .9; p.NX = -7; p.FX = 9; p.Amp = 1; });
    /// <summary>A bow for the best seats: one arm swept back, one across the sash, beak nearly on his knee.</summary>
    public static readonly DubPose Bow = Stand.With(p => { p.HipX = -14; p.HipY = -31; p.Lean = 68; p.HX = 15; p.HY = 9; p.Bow = -4; p.HeadRot = 44; p.Crest = 10; p.NX = -24; p.NR = 0; p.FX = 12; p.KneeN = -1; p.HNX = -25; p.HNY = -12; p.EN = -1; p.NF = 214; p.NO = .55; p.HFX = -8; p.HFY = 13; p.EF = 1; p.FF = 200; p.FO = 0; p.Eye = DubEye.Shut; p.TDir = 176; p.TCurl = 22; p.TX = -2; });
    /// <summary>One leg, one fan, not a breath.</summary>
    public static readonly DubPose Statue = Stand.With(p => { p.HipX = 0; p.HipY = -36; p.Lean = -4; p.HX = 4; p.HY = -17; p.HeadRot = 0; p.NX = 0; p.FX = 13; p.FY = -23; p.FR = 26; p.KneeF = -1; p.FarFront = true; p.HFX = 15; p.HFY = -4; p.EF = 1; p.FF = 284; p.FO = .95; p.HNX = -24; p.HNY = -10; p.EN = -1; p.NF = 218; p.NO = 0; p.TDir = 164; p.TCurl = 26; p.TLen = .84; });
    /// <summary>Both arms out, two standing fans: he is his own mirror.</summary>
    public static readonly DubPose Frame = Stand.With(p => { p.HipX = 0; p.HipY = -36; p.Lean = 0; p.HX = 3; p.HY = -17; p.HeadRot = -20; p.NX = -3; p.FX = 4; p.HNX = -27; p.HNY = -3; p.EN = -1; p.NF = 262; p.NO = .8; p.HFX = 27; p.HFY = -3; p.EF = 1; p.FF = 278; p.FO = .8; p.TDir = 104; p.TCurl = 40; p.TLen = .55; });
    /// <summary>The cut that goes with it: a long lunge, the near fan thrown forward.</summary>
    public static readonly DubPose Lunge = Stand.With(p => { p.HipX = 8; p.HipY = -25; p.Lean = 22; p.HX = 11; p.HY = -12; p.HeadRot = 4; p.NX = -24; p.NR = 8; p.FX = 27; p.KneeF = -1; p.HNX = 26; p.HNY = 4; p.EN = -1; p.NF = 8; p.NO = 1; p.HFX = -14; p.HFY = -14; p.EF = 1; p.FF = 214; p.FO = .6; p.TDir = 172; p.TCurl = 8; p.TLen = .85; p.Drag = 6; p.Jaw = 1; p.Crest = -26; });
}

/// <summary>Bass Peacock holds still until it hurts, then does everything at once. This file: his effects and everything that is not an attack.</summary>
public static partial class DubClips
{
    public const int Floor = DubRig.Ground, W = DubRig.W, CX = DubRig.CX;
    static readonly Rgba White = Rgba.Hex("FFFFFF"), Deep = Rgba.Hex("3A1E7C");
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Cos(double t) => Math.Cos(t * Math.PI * 2);
    static double Ease(double t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); }
    static DubPose Fxd(DubPose p, Action<Fig, DubRig> after, Action<Fig, DubRig> before = null) { p.After = after; p.Before = before; return p; }
    static Clip Make(string n, int fps, bool loop, IEnumerable<DubPose> p) => new(n, fps, loop, p.ToArray().AsParallel().AsOrdered().Select(q => q == null ? new Fig(W, DubRig.H) : DubRig.Draw(q)).ToList());

    public static IEnumerable<Clip> All()
    {
        yield return Make("idle", 8, true, Idle()); yield return Make("walk", 12, true, Walk()); yield return Make("turn", 14, false, Turn()); yield return Make("intro", 10, false, Intro()); yield return Make("phase", 12, false, Phase());
        yield return Make("recover", 8, true, Recover()); yield return Make("stagger", 12, false, Stagger()); yield return Make("defeat", 10, false, Defeat()); yield return Make("display", 14, true, Display());
        foreach (var c in Attacks()) yield return c;
        yield return Make("play_loop", 10, true, Play());
    }

    // ---- effects: round, dotted, clean ------------------------------------------------------
    static bool Safe(int x, int y) => x > 1 && x < W - 2 && y > 1 && y < Floor;
    static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }
    static void Put(Fig g, double x, double y, Rgba c, bool behind = false) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); if (Safe(i, j) && (!behind || g.C.Get(i, j).A == 0)) g.C.Set(i, j, c); }
    static void Line(Fig g, Pt a, Pt b, Rgba c, bool behind = false, int dots = 0) { int n = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))) + 1; for (int i = 0; i <= n; i++) { if (dots > 0 && i / dots % 2 == 1) continue; Pt p = Geo.Mix(a, b, (double)i / n); Put(g, p.X, p.Y, c, behind); } }
    static void Ball(Fig g, Pt c, double r, Rgba k, bool behind = false) { for (int y = (int)-r - 1; y <= r + 1; y++) for (int x = (int)-r - 1; x <= r + 1; x++) if (x * x + y * y <= r * r + .3) Put(g, c.X + x, c.Y + y, k, behind); }
    /// <summary>Fan cut: a crescent combed by seven blades, with a string of lights on its outer edge.</summary>
    internal static void Slash(Fig g, Pt c, double rx, double ry, double tilt, double from, double to, double w, bool behind = false, bool faint = false)
    {
        var t = new Fig(W, DubRig.H); t.Smear(c, rx, ry, tilt, from, to, w, faint ? Aqua : White, faint ? Violet : Aqua, faint ? Deep : Violet);
        double span = to - from; int dir = Math.Sign(span);
        for (int y = 0; y < DubRig.H; y++) for (int x = 0; x < W; x++)
        {
            Rgba k = t.C.Get(x, y); if (k.A == 0) continue; Pt q = (new Pt(x + .5, y + .5) - c).Rotate(-tilt); double u = q.X / rx, v = q.Y / ry, rad = Math.Sqrt(u * u + v * v), depth = (1 - rad) * Math.Min(rx, ry), a = Math.Atan2(v, u) * 57.29578, s = ((a - from) * dir % 360 + 360) % 360 / Math.Abs(span);
            int comb = (int)(depth * 1.05) % 4; if (comb == 3 && s < .82 && depth > 2) continue; if (s < .45 && faint && comb != 0) continue;
            Put(g, x, y, k, behind);
        }
        for (int i = 0; i < 26; i++) { double s = .3 + i * .028, a = (from + span * s) * Math.PI / 180; Pt p = c + new Pt(Math.Cos(a) * (rx + 3), Math.Sin(a) * (ry + 3)).Rotate(tilt); if (!faint || i % 2 == 0) { Put(g, p.X, p.Y, i % 3 == 0 ? Gold.Hi : GoldC, behind); if (s > .7 && !faint) Put(g, p.X + 1, p.Y, GoldC, behind); } }
    }
    /// <summary>Ring of light dots.</summary>
    static void Dots(Fig g, Pt c, double r, double step, Rgba a, Rgba b, double squash = 1, bool behind = true, double turn = 0, int size = 1)
    { int n = Math.Max(8, (int)(r * 6.283 / step)); for (int i = 0; i < n; i++) { Pt p = c + Pull(Geo.Dir(i * 360.0 / n + turn, r), squash); Rgba k = i % 2 == 0 ? a : b; for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) Put(g, p.X + x, p.Y + y, k, behind); } }
    static Pt Pull(Pt p, double squash) => new(p.X, p.Y * squash);
    /// <summary>A round bass ripple: pearl core, gold rim, violet body.</summary>
    static void Ripple(Fig g, Pt c, double r, double w, double squash = 1, bool behind = true, double gone = 0)
    {
        if (r < 1) return; for (int y = 2; y < Floor; y++) for (int x = 2; x < W - 2; x++) { double dx = x + .5 - c.X, dy = (y + .5 - c.Y) / squash, d = r - Math.Sqrt(dx * dx + dy * dy); if (d < 0 || d > w) continue; double a = Math.Atan2(dy, dx) * 57.3 + 360, z = d / w; if (gone > 0 && ((int)(a / 6) % 2 == 0 ? .2 : .75) < gone) continue; Put(g, x, y, z < .22 ? GoldC : z < .5 ? White : z < .72 ? Aqua : (x + y) % 2 == 0 ? Violet : Ultra, behind); }
    }
    static void Puffs(Fig g, double x, double half, int n, int k, double high)
    { for (int i = 0; i < n; i++) { double u = (i + .5) / n * 2 - 1, r = 4 - k * .8 + Noise(i, 3) / 160.0; if (r < 1) continue; Pt p = new(x + u * half * (.7 + k * .13), Floor - 2 - high * (Noise(i, 7) / 255.0) * (.4 + k * .25)); Ball(g, p, r, Plum, true); Lit(g, p - new Pt(.8, 1), r * .62); } }
    static void Lit(Fig g, Pt c, double r) { for (int y = (int)-r - 1; y <= r + 1; y++) for (int x = (int)-r - 1; x <= r + 1; x++) if (x * x + y * y <= r * r && g.C.Get((int)c.X + x, (int)c.Y + y) == Plum) Put(g, (int)c.X + x, (int)c.Y + y, Violet); }
    /// <summary>Loose feathers with a little eye, drifting down.</summary>
    static void Feathers(Fig g, Pt c, int n, double r, int k, int seed)
    {
        for (int i = 0; i < n; i++) { double a = 195 + 150.0 * Noise(i, seed) / 255; Pt p = c + Geo.Dir(a, r * (.5 + Noise(i, seed + 1) / 380.0)) + new Pt(Sin(k * .13 + i * .3) * 4, k * 3.4); Floater(g, p, i * 67 + k * 24, i % 3); }
    }
    static void Floater(Fig g, Pt p, double d, int kind)
    {
        if (p.Y > Floor - 4) { p = p with { Y = Floor - 4 }; d = 4; } Pt u = Geo.Dir(d); u = new(u.X, u.Y * .8); Pt n = new(-u.Y, u.X); Rgba m = kind == 2 ? Ultra : Emerald, q = kind == 2 ? Deep : Rgba.Hex("0A5048");
        for (double j = -10; j <= 7; j += .5) { double w = j < -4 ? 0 : 1.2 + (j + 4) * .2; Pt z = p + u * j; if (w == 0) { Put(g, z.X, z.Y, GoldD); continue; } for (double s = -w; s <= w; s += .5) { Pt a = z + n * s; Put(g, a.X, a.Y, Math.Abs(s) < .4 ? GoldC : s > w - 1 ? q : m); } }
        Pt e = p + u * 5; Ball(g, e, 2.4, GoldC); Ball(g, e, 1.3, Aqua); Put(g, e.X, e.Y, Rgba.Hex("2A1478"));
    }
    /// <summary>Column of light segments standing on the floor.</summary>
    static void Bar(Fig g, double x, int n, bool behind = true) { for (int i = 0; i < n; i++) for (int y = 0; y < 2; y++) for (int q = 0; q < 6; q++) Put(g, x + q, Floor - 3 - i * 4 + y, i >= n - 1 ? Pearl : i > 7 ? GoldC : i > 4 ? Emerald : Aqua, behind); }
    static void Rush(Fig g, double x, double y0, double y1, int n, int k, double len) { for (int i = 0; i < n; i++) { double y = y0 + (y1 - y0) * i / Math.Max(1, n - 1), x1 = x - Noise(i, k) / 9.0, l = len * (.4 + Noise(i, k + 5) / 400.0); Line(g, new(Math.Max(3, x1 - l), y), new(x1, y), i % 4 == 0 ? White : i % 4 == 1 ? Aqua : i % 4 == 2 ? Ultra : Violet, true, i % 3 == 2 ? 2 : 0); } }
    static void Rain(Fig g, double x, double half, double y0, double y1, int n, int k) { for (int i = 0; i < n; i++) { double px = x - half + 2 * half * i / (n - 1.0), l = 14 + Noise(i, k) / 6.0, y = y0 + (y1 - y0) * Noise(i, k + 9) / 255.0; Line(g, new(px, y), new(px, Math.Min(Floor - 2, y + l)), i % 4 == 0 ? White : i % 4 == 1 ? Aqua : i % 4 == 2 ? Ultra : Violet, true, i % 3 == 2 ? 2 : 0); } }
    static void Gleam(Fig g, Pt c, int r) { Glint2(g, c, r, White, Aqua); Glint2(g, c, r / 2, White, White); }
    static void Glint2(Fig g, Pt c, int r, Rgba core, Rgba ray) { for (int i = -r; i <= r; i++) { Rgba k = Math.Abs(i) <= r / 2 ? core : ray; Put(g, c.X + i, c.Y, k); Put(g, c.X, c.Y + i, k); if (Math.Abs(i) <= r / 3) { Put(g, c.X + i, c.Y + i, k); Put(g, c.X + i, c.Y - i, k); } } }

    // ---- quiet --------------------------------------------------------------------------------
    // A statue. Only the plumes on his head and the lights move.
    static IEnumerable<DubPose> Idle() { for (int i = 0; i < 12; i++) { double t = i / 12.0; yield return Stand.With(p => { p.Crest = Sin(t) * 7; p.CrestW = 1 + Sin(t * 2) * .06; p.Pulse = t; }); } }
    static (double x, double y, double r) Stride(double t) { t -= Math.Floor(t); if (t < .56) return (13 - 27 * t / .56, 0, t > .48 ? 16 : 0); double s = (t - .56) / .44; return (-14 + 27 * Ease(s), -11 * Math.Sin(Math.PI * s), 26 * (1 - s) - 16 * Math.Sin(Math.PI * s)); }
    // Runway: long steps on one line, hips first, the fan keeps the time.
    static IEnumerable<DubPose> Walk()
    {
        for (int i = 0; i < 12; i++) { double t = i / 12.0; var a = Stride(t); var b = Stride(t + .5); double s = Sin(t * 2), l = Sin(t * 2 - .18), o = Sin(t);
            yield return Stand.With(p => { p.HipX = -1 + o * 1.2; p.HipY = -34.5 + s * 1.2; p.Lean = -9 + l * 2; p.HX = 6 + s * 2.6; p.HY = -15.5 - l; p.HeadRot = -8 + l * 4; p.NX = a.x - 1; p.NY = a.y; p.NR = a.r; p.FX = b.x + 1; p.FY = b.y; p.FR = b.r; p.HNX = -12 - o * 7; p.HNY = 19 - Math.Abs(o) * 2; p.NF = 128 + o * 22; p.HFX = 15 + o * 5; p.HFY = 7 - o * 3; p.FF = -30 - o * 12; p.FO = .5 + s * .12; p.Drag = 2 + l * 1.5; p.TDir = 138 + l * 5; p.TCurl = 50 - l * 5; p.TLen = .86; p.Crest = -8 + l * 7; p.Pulse = t; }); }
    }
    // Not a turn, a flourish.
    static IEnumerable<DubPose> Turn()
    {
        yield return Stand.With(p => { p.Flip = true; p.HFX = 22; p.HFY = -10; p.FF = -60; p.FO = .8; p.HeadRot = -14; p.TDir = 150; p.TCurl = 30; });
        yield return Stand.With(p => { p.Flip = true; p.HipX = 0; p.NX = -2; p.FX = 3; p.HNX = -20; p.HNY = -8; p.NF = 230; p.NO = .8; p.HFX = 14; p.HFY = -20; p.FF = -80; p.FO = 1; p.TDir = 185; p.TCurl = -10; p.Drag = 5; });
        yield return Stand.With(p => { p.Back = true; p.Flip = true; p.HipX = 0; p.NX = -4; p.FX = 4; p.TX = 6; p.TDir = 150; p.TCurl = 20; p.TLen = .7; p.HNX = -18; p.HNY = -17; p.NF = 246; p.NO = 1; p.HFX = 18; p.HFY = -17; p.FF = -66; p.FO = 1; p.Drag = 4; });
        yield return Stand.With(p => { p.Back = true; p.HipX = 0; p.NX = -4; p.FX = 4; p.TX = 6; p.TDir = 40; p.TCurl = -20; p.TLen = .8; p.TSpread = 24; p.HNX = -20; p.HNY = -10; p.NF = 232; p.NO = 1; p.HFX = 20; p.HFY = -10; p.FF = -52; p.FO = 1; p.Drag = -4; });
        yield return Fxd(Stand.With(p => { p.HipX = 0; p.NX = -5; p.FX = 5; p.HNX = -20; p.HNY = 0; p.NF = 196; p.NO = .8; p.HFX = 22; p.HFY = -2; p.FF = -22; p.FO = .9; p.TDir = 168; p.TCurl = 4; p.TSpread = 34; p.TLen = .95; p.TW = .3; p.Drag = 6; p.Crest = -20; }), (g, r) => Dots(g, new(CX, Floor - 4), 46, 6, Aqua, Ultra, .12));
        yield return Stand.With(p => { p.HFY = 3; p.FF = -36; p.FO = .8; p.TDir = 146; p.TCurl = 44; p.TSpread = 18; p.Drag = 2; p.Crest = 12; }); yield return Stand.With(p => { p.HFY = 7; p.FO = .6; p.Crest = 5; });
    }
    static readonly DubPose Admire = Stand.With(p => { p.Back = true; p.HipX = 0; p.Lean = 4; p.NX = -7; p.FX = 7; p.TX = 6; p.TDir = 98; p.TCurl = 22; p.TLen = .56; p.TSpread = 20; p.Near = DubItem.Mirror; p.HNX = 26; p.HNY = -8; p.EN = -1; p.NF = 312; p.HFX = 9; p.HFY = 14; p.EF = 1; p.FF = 96; p.FO = 0; p.HX = 3; p.HeadRot = -4; });
    // The mirror first. Then, if there is time, the opponent.
    static IEnumerable<DubPose> Intro()
    {
        for (int i = 0; i < 8; i++) { int k = i; yield return Fxd(Admire.With(p => { p.HeadRot = new[] { -4, -4, 8, 12, 12, 0, -14, -16 }[k]; p.HX = 3 + Sin(k / 8.0) * 1.5; p.Crest = Sin(k / 4.0) * 9; p.Pulse = k / 8.0; p.HNY -= k > 4 ? 2 : 0; p.NF += Sin(k / 8.0) * 6; if (k == 4) p.Eye = DubEye.Shut; }), (g, r) => { if (k is 6 or 7) Glint2(g, r.HaN + new Pt(15, -14), k == 6 ? 4 : 7, White, Aqua); }); }
        // over the shoulder: oh. you.
        for (int i = 0; i < 3; i++) { int k = i; yield return Admire.With(p => { p.HNY = -4 + k * 5; p.HNX = 22; p.NF = 290 + k * 10; p.HX = -2; p.HeadRot = 8; p.Eye = DubEye.Proud; p.Crest = -14 + k * 5; }); }
        yield return Stand.With(p => { p.Near = DubItem.None; p.HNX = 8; p.HNY = 8; p.NX = -4; p.FX = 4; p.TDir = 40; p.TCurl = -20; p.TX = 6; p.Drag = -5; p.FO = 0; p.FF = 60; p.HeadRot = -10; p.Back = true; });
        var fold = Stand.With(p => { p.HipY = -31; p.Lean = 6; p.HX = 7; p.HY = -12; p.HeadRot = 26; p.Eye = DubEye.Shut; p.HNX = 13; p.HNY = 8; p.EN = -1; p.NF = 300; p.HFX = -3; p.HFY = 8; p.EF = 1; p.FF = 236; p.FO = 0; p.FarFront = true; p.NX = -10; p.FX = 10; });
        yield return Stand.With(p => { p.TDir = 160; p.TCurl = 14; p.TSpread = 26; p.Drag = 6; p.HNX = 2; p.HNY = 14; p.FO = .2; p.HFX = 14; }); yield return Mix(Stand, fold, .6); yield return fold; yield return fold.With(p => { p.HipY += 1; p.TDir = 150; p.Crest = 8; });
        yield return Mix(fold, Show, .28).With(p => { p.TDir = 225; p.TSpread = 24; p.TW = .3; p.TLen = .9; p.Amp = 0; }); yield return Fxd(Mix(fold, Show, .7).With(p => { p.TDir = 262; p.TSpread = 96; p.TW = .8; p.TLen = .96; }), null);
        for (int i = 0; i < 7; i++) { int k = i; yield return Fxd(Show.With(p => { p.TSpread = k == 0 ? 204 : 196; p.TLen = k == 0 ? 1.02 : 1; p.Pulse = k / 7.0 * 1.0 - .1; p.HNY += k == 0 ? -4 : 0; p.HFY += k == 0 ? -4 : 0; p.Crest = k == 0 ? -20 : Sin(k / 7.0) * 6; }), (g, r) => { if (k < 3) Dots(g, r.Root, 116 + k * 5, 9, White, GoldC, 1, true, k * 3, 2); }); }
        yield return Mix(Show, Stand, .35).With(p => { p.TDir = 245; p.TSpread = 110; p.TW = .8; p.Amp = 0; }); yield return Mix(Show, Stand, .7).With(p => { p.TDir = 192; p.TSpread = 40; p.TW = .35; p.TCurl = 20; }); yield return Stand.With(p => { p.TDir = 146; p.TSpread = 18; p.FO = .6; p.HFY = 5; p.Crest = 8; }); yield return Stand.With(_ => { });
    }
    // The tail cannot be held back any longer.
    static IEnumerable<DubPose> Phase()
    {
        var hold = Stand.With(p => { p.HipY = -27; p.Lean = 20; p.HX = 9; p.HY = -9; p.HeadRot = 36; p.Eye = DubEye.Shut; p.HNX = 12; p.HNY = 9; p.EN = -1; p.NF = 296; p.HFX = -4; p.HFY = 9; p.EF = 1; p.FF = 236; p.FO = 0; p.FarFront = true; p.NX = -13; p.FX = 12; p.TDir = 214; p.TCurl = 0; p.TSpread = 20; p.TW = .25; p.TLen = .9; });
        yield return Mix(Stand, hold, .5); yield return hold; for (int i = 0; i < 4; i++) { int k = i; yield return Fxd(hold.With(p => { p.OffX = k % 2 == 0 ? -1 : 1; p.HipY += k * .6; p.TDir = 224 + k * 8; p.TSpread = 24 + k % 2 * 7; p.Pulse = k * .3; p.Amp = .6; }), (g, r) => Dots(g, r.Root, 70 - k * 15, 7, Aqua, Ultra, 1, true, k * 4)); }
        yield return Fxd(Mix(hold, Show, .7).With(p => { p.TDir = 268; p.TSpread = 130; p.TW = .9; p.TLen = 1; p.Eye = DubEye.Wide; p.Jaw = 2; }), (g, r) => Puffs(g, CX, 50, 10, 0, 10));
        for (int i = 0; i < 9; i++) { int k = i; double q = k == 0 ? 1 : 0; yield return Fxd(Show.With(p => { p.TSpread = 196 + q * 12; p.TLen = 1 + q * .04; p.HipY -= q * 2; p.Lean = -12; p.HeadRot = -28; p.Jaw = k < 5 ? 2 : 0; p.HNX = -25; p.HNY = -10; p.HFX = 26; p.HFY = -10; p.NO = p.FO = 1; p.Pulse = k * .16; p.Crest = k % 2 == 0 ? -12 : -4; }), (g, r) => { if (k < 6) { Dots(g, r.Root, 60 + k * 22, 9, White, GoldC, 1, true, k * 5, 2); Dots(g, r.Root, 118, 9, Aqua, Ultra, 1, true, k * 5, 2); } if (k < 5) { Feathers(g, new(CX, 86), 9, 84, k, 11); Puffs(g, CX, 70, 12, k, 14); } }); }
        yield return Mix(Show, Stand, .4).With(p => { p.TDir = 240; p.TSpread = 100; p.TW = .75; p.Amp = 0; }); yield return Mix(Show, Stand, .75).With(p => { p.TDir = 185; p.TSpread = 34; p.TW = .3; p.TCurl = 22; p.HeadRot = 0; }); yield return Stand.With(p => { p.TDir = 144; p.TSpread = 18; p.Crest = 8; p.FO = .6; });
    }
    static IEnumerable<DubPose> Recover()
    {
        for (int i = 0; i < 12; i++) { double t = i / 12.0, b = Sin(t), l = Sin(t - .15); int k = i; yield return Bow.With(p => { p.HipY -= b * 1.3; p.Lean -= b * 4.5; p.HY -= b * 1.6; p.HeadRot += l * 4; p.HNY -= b * 2.2; p.NF += l * 4; p.HFY -= b; p.Jaw = b > .1 ? 1 : 0; p.Crest += l * 9; p.TDir += l * 2; p.Pulse = t; }); }
    }
    static IEnumerable<DubPose> Stagger()
    {
        var hit = Stand.With(p => { p.HipX = -6; p.HipY = -33; p.Lean = -26; p.HX = -3; p.HY = -15; p.Bow = -4; p.HeadRot = -36; p.Jaw = 2; p.Eye = DubEye.Wide; p.Crest = 30; p.CrestW = 1.5; p.NX = -16; p.FX = 13; p.FY = -9; p.FR = -24; p.HNX = -20; p.HNY = -8; p.NF = 250; p.NO = .7; p.HFX = 24; p.HFY = -10; p.FF = -76; p.FO = .7; p.TDir = 190; p.TCurl = -20; p.TSpread = 46; p.TW = .4; p.Drag = -5; });
        yield return Fxd(hit, (g, r) => { Feathers(g, r.Chest, 7, 46, 0, 5); Dots(g, r.Chest, 30, 7, White, GoldC, 1, false, 0, 2); }); yield return Fxd(hit.With(p => { p.HipX = -10; p.Lean = -30; p.HeadRot = -28; p.HNY = 4; p.HFY = 2; p.NF = 200; p.FF = 0; p.TDir = 176; }), (g, r) => { Feathers(g, r.Chest, 7, 52, 1, 5); Dots(g, r.Chest, 44, 9, GoldC, Aqua, 1, true, 4, 2); });
        // the visor slips over one eye, the fans over his fingers
        var limp = Stand.With(p => { p.HipX = -7; p.HipY = -27; p.Lean = 20; p.HX = 11; p.HY = -8; p.Bow = -3; p.HeadRot = 26; p.Fallen = true; p.Eye = DubEye.Shut; p.Crest = 26; p.CrestW = 1.35; p.NX = -20; p.FX = 13; p.HNX = -3; p.HNY = 26; p.NF = 104; p.NO = .42; p.HFX = 9; p.HFY = 25; p.FF = 62; p.FO = .35; p.TDir = 136; p.TSpread = 26; });
        yield return Fxd(Mix(hit, limp, .55).With(p => { p.Fallen = true; p.Eye = DubEye.Shut; p.FY = 0; p.FR = 0; p.Jaw = 1; }), (g, r) => Feathers(g, r.Chest, 6, 56, 3, 5)); yield return Fxd(limp.With(p => p.Drag = 3), (g, r) => Feathers(g, r.Chest, 5, 58, 6, 5)); yield return limp.With(p => { p.HipX = -4; p.HipY = -26; p.HY = -6; p.HeadRot = 34; p.Crest = 12; p.OffX = 1; }); yield return limp.With(p => { p.HipX = -9; p.HX = 8; p.HeadRot = 18; p.Crest = 32; }); yield return limp.With(p => { p.HipX = -6; p.HX = 11; p.HeadRot = 28; p.Crest = 18; }); yield return limp.With(p => { p.HipY = -28; p.Lean = 14; p.HeadRot = 22; p.Crest = 20; });
    }
    // The wheel opens one last time, and comes apart. He sits down among it and picks up the best one.
    static IEnumerable<DubPose> Defeat()
    {
        var gasp = Show.With(p => { p.HipX = -4; p.Lean = -18; p.HX = 0; p.HeadRot = -40; p.Jaw = 2; p.Eye = DubEye.Wide; p.Crest = 20; p.CrestW = 1.4; p.TSpread = 150; p.TLen = .95; p.NX = -15; p.FX = 12; p.HNY = 0; p.HFY = -2; });
        yield return Fxd(gasp, (g, r) => { Dots(g, r.Chest, 36, 7, White, GoldC, 1, false, 0, 2); }); yield return Fxd(gasp.With(p => { p.Lean = -14; p.HeadRot = -30; p.Lost = .08; p.TSpread = 170; }), (g, r) => Feathers(g, new(CX, 80), 4, 90, 0, 9));
        var weak = Stand.With(p => { p.HipX = -4; p.HipY = -31; p.Lean = 10; p.HX = 9; p.HY = -11; p.HeadRot = 18; p.Fallen = true; p.Eye = DubEye.Shut; p.Crest = 24; p.HNX = -8; p.HNY = 24; p.NF = 106; p.NO = .3; p.HFX = 11; p.HFY = 23; p.FF = 66; p.FO = .3; Wheel(p, .9); p.NX = -13; p.FX = 11; });
        for (int i = 0; i < 9; i++) { int k = i; yield return Fxd(Mix(gasp, weak, Math.Min(1, .4 + k * .2)).With(p => { p.Lost = .16 + k * .06; p.TSpread = 180 - k * 7; p.TDir = 270 - k * 3; p.TLen = 1 - k * .02; p.Amp = k % 3 == 0 ? .7 : 0; p.Pulse = k * .3; p.OffX = k is 3 or 5 ? 1 : 0; p.HipY += k > 5 ? (k - 5) * 2 : 0; }), (g, r) => { for (int j = 0; j <= Math.Min(k, 6); j++) Feathers(g, new(CX, 78), 3, 92, k - j + (k - j) * (k - j) / 2, 20 + j); }); }
        var sit = Stand.With(p => { p.Fold = true; p.HipX = -4; p.HipY = -14; p.Lean = 12; p.HX = 9; p.HY = -10; p.HeadRot = 30; p.Fallen = true; p.Eye = DubEye.Shut; p.Crest = 26; p.Near = p.Far = DubItem.None; p.HNX = 6; p.HNY = 22; p.EN = 1; p.HFX = 8; p.HFY = 21; p.EF = -1; p.TDir = 165; p.TCurl = 14; p.TSpread = 26; p.TLen = .72; p.Lost = .72; });
        void Litter(Fig g, int n, int skip) { for (int i = 0; i < n; i++) if (i != skip) Floater(g, new(CX + new[] { -92, 44, -60, 72, -34, 58, 96, -106 }[i], Floor), 0, i % 3); }
        yield return Fxd(Mix(weak, sit, .5).With(p => { p.Fold = false; p.HipY = -21; p.Lost = .7; p.TDir = 205; p.TSpread = 80; p.TW = .5; p.TLen = .85; p.NX = -14; p.FX = 14; p.Fallen = true; p.Eye = DubEye.Shut; }), (g, r) => { Litter(g, 4, -1); Feathers(g, new(CX, 78), 4, 80, 9, 23); });
        yield return Fxd(sit.With(p => { p.HipY = -12; p.Lean = 20; p.HeadRot = 40; p.TSpread = 40; p.TDir = 176; }), (g, r) => { Puffs(g, CX, 34, 8, 1, 5); Litter(g, 5, -1); Feathers(g, new(CX, 78), 3, 80, 14, 24); });
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(sit.With(p => { double b = Sin(k / 5.0); p.HipY -= b * .7; p.HeadRot += b * 3; p.Crest += b * 5; }), (g, r) => { Litter(g, 6 + k / 2, -1); if (k < 4) Floater(g, new(150 + Sin(k / 4.0) * 8, 60 + k * 26), k * 40, 0); }); }
        // one of them is still perfect
        var reach = sit.With(p => { p.Lean = 32; p.HX = 13; p.HY = -6; p.HFX = 24; p.HFY = 17; p.EF = -1; p.HeadRot = 26; p.Eye = DubEye.Proud; p.Fallen = false; });
        yield return Fxd(Mix(sit, reach, .5).With(p => { p.Fallen = true; }), (g, r) => Litter(g, 8, -1)); yield return Fxd(reach, (g, r) => Litter(g, 8, -1)); yield return Fxd(reach.With(p => { p.Far = DubItem.Feather; p.FF = -50; p.HFY = 14; }), (g, r) => Litter(g, 8, 1));
        var gaze = sit.With(p => { p.Fallen = false; p.Eye = DubEye.Proud; p.Lean = 0; p.HX = 6; p.HY = -14; p.HeadRot = 14; p.Far = DubItem.Feather; p.HFX = 22; p.HFY = 2; p.EF = -1; p.FF = -82; p.HNX = 8; p.HNY = 20; p.Crest = 12; });
        yield return Fxd(Mix(reach, gaze, .5).With(p => { p.Far = DubItem.Feather; p.FF = -66; }), (g, r) => Litter(g, 8, 1));
        for (int i = 0; i < 7; i++) { int k = i; yield return Fxd(gaze.With(p => { p.FF += Sin(k / 6.0) * 9; p.HeadRot += Sin(k / 6.0 - .2) * 4; p.Crest += Sin(k / 6.0) * 6; if (k >= 5) { p.Eye = DubEye.Shut; p.HeadRot = 22; } }), (g, r) => { Litter(g, 8, 1); if (k is 2 or 3) Glint2(g, r.HaF + new Pt(4, -22), k == 2 ? 3 : 5, White, Aqua); }); }
    }
    // Two beats of light through the wheel while he conducts the floor with his fans.
    static IEnumerable<DubPose> Display()
    {
        for (int i = 0; i < 24; i++) { double t = i / 24.0, a = Sin(t), b = Sin(t + .25), bob = Cos(t * 4); int k = i;
            yield return Fxd(Show.With(p => { p.Pulse = t * 4; p.HipY += bob * 1.2; p.HipX = -2 + a * 2.4; p.Lean = -6 - a * 5; p.HX = 5 + a * 1.5; p.HeadRot = -10 + a * 9; p.HNX = -20 - 5 * b; p.HNY = -10 + 15 * a; p.NF = 214 - 26 * a + b * 10; p.HFX = 22 - 4 * b; p.HFY = -10 - 15 * a; p.FF = -34 - 26 * a + b * 10; p.NO = .75 + .2 * bob; p.FO = .75 - .2 * bob; p.Crest = -Sin(t - .08) * 14; p.TDir = 270 + a * 1.5; p.TLen = .985 + bob * .012; p.Drag = Sin(t - .1) * 2; if (k is 9 or 10) p.Eye = DubEye.Shut; }), null); }
    }
}
