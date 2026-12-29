using ForgeCore;
using static CharacterForge.CrowPose;
using static CharacterForge.CrowLook;
using static CharacterForge.CrowBase;
namespace CharacterForge;

/// <summary>Poses shared by both halves of CrowClips. Quiet ones hang, loud ones are thrown.</summary>
public static class CrowBase
{
    public static readonly CrowPose Stand = new();
    /// <summary>Everything at once: neck to the sky, wings as wide as they go.</summary>
    public static readonly CrowPose Loud = Stand.With(p => { p.HipX = -4; p.HipY = -39; p.Lean = -6; p.Hunch = 2; p.HX = 9; p.HY = -27; p.Bow = 5; p.HeadRot = -44; p.Jaw = 3; p.Wild = .85; p.HA = 130; p.NX = -19; p.FX = 16; p.NW = 208; p.NO = 1; p.NP = 214; p.NS = 104; p.FW = -28; p.FO = 1; p.FP = -34; p.FS = 76; p.WingFront = false; p.HNX = -20; p.HNY = 14; p.HFX = 25; p.HFY = 0; p.FarOpen = true; p.Eye = CrowEye.Shut; });
    /// <summary>Nothing left: folded over his own knees.</summary>
    public static readonly CrowPose Empty = Stand.With(p => { p.HipX = -14; p.HipY = -30; p.Lean = 48; p.Hunch = 24; p.HX = 19; p.HY = 17; p.Bow = 11; p.HeadRot = 44; p.NX = -20; p.FX = 8; p.HNX = 6; p.HNY = 25; p.HFX = 3; p.HFY = 27; p.EN = -1; p.EF = -1; p.Hold = CrowHold.Loose; p.Sw = 180; p.PX = -4; p.PY = -6; p.SwordFront = false; p.NW = 140; p.NO = .3; p.NP = 118; p.NS = 104; p.FW = 60; p.FP = 74; p.FS = 86; p.FO = .1; p.Eye = CrowEye.Shut; });
    public static readonly CrowPose Seat = Stand.With(p => { p.Sit = true; p.HipX = -6; p.HipY = -10; p.Lean = 4; p.Hunch = 30; p.Hold = CrowHold.Play; p.Scrape = false; p.Sw = -7; p.PX = 8; p.PY = 10; p.HY = -9; p.HeadRot = 12; p.FarSlide = 21; p.WingFront = false; p.NW = 128; p.NP = 142; p.NS = 122; p.NO = .15; p.FW = 60; p.FP = 40; p.FS = 60; p.FO = .1; });
    /// <summary>The held breath before rust cut. The echo stands in exactly this pose.</summary>
    public static readonly CrowPose Drawn = Stand.With(p => { p.HipX = -4; p.HipY = -21; p.Lean = 46; p.Hunch = 18; p.HX = 29; p.HY = 3; p.Bow = 9; p.HeadRot = 0; p.NX = -36; p.NR = 8; p.FX = 18; p.HNX = -23; p.HNY = 19; p.HFX = 12; p.HFY = 24; p.NW = 186; p.NO = .6; p.NP = 184; p.NS = 158; p.WingFront = false; p.FW = 70; p.FP = 96; p.FS = 100; });
}

/// <summary>
/// Kurt Crowbain drags himself around until it all comes out. The neck starts every movement, wings and hair finish it late.
/// This file: his effects and everything that is not an attack.
/// </summary>
public static partial class CrowClips
{
    public const int Floor = CrowRig.Ground, W = CrowRig.W;
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Cos(double t) => Math.Cos(t * Math.PI * 2);
    static double Ease(double t) => t * t * (3 - 2 * t);
    static CrowPose Fxd(CrowPose p, Action<Fig, CrowRig> after, Action<Fig, CrowRig> before = null) { p.After = after; p.Before = before; return p; }
    static Clip Make(string n, int fps, bool loop, IEnumerable<CrowPose> p) => new(n, fps, loop, p.ToArray().AsParallel().AsOrdered().Select(CrowRig.Draw).ToList());

    public static IEnumerable<Clip> All()
    {
        yield return Make("idle", 8, true, Idle()); yield return Make("walk", 10, true, Walk()); yield return Make("turn", 12, false, Turn()); yield return Make("intro", 10, false, Intro()); yield return Make("phase", 12, false, Phase());
        yield return Make("recover", 8, true, Recover()); yield return Make("stagger", 12, false, Stagger()); yield return Make("defeat", 10, false, Defeat()); yield return Make("sit", 8, true, SitLoop());
        foreach (var c in Attacks()) yield return c;
    }

    // ---- effects: scratched, torn, never a clean line ---------------------
    static bool Safe(int x, int y) => x > 1 && x < W - 2 && y > 1 && y < Floor;
    static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }
    static void Put(Fig g, double x, double y, Rgba c, bool behind = false) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); if (Safe(i, j) && (!behind || g.C.Get(i, j).A == 0)) g.C.Set(i, j, c); }
    static void Line(Fig g, Pt a, Pt b, Rgba c, bool behind = false, int gaps = 0, int seed = 0) { int n = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))) + 1; for (int i = 0; i <= n; i++) { if (gaps > 0 && Noise(i / 2, seed) < gaps) continue; Pt p = Geo.Mix(a, b, (double)i / n); Put(g, p.X, p.Y, c, behind); } }
    /// <summary>Crescent cut with scratches torn out of it.</summary>
    static void Slash(Fig g, Pt c, double rx, double ry, double tilt, double from, double to, double w, int seed, bool behind = false, bool faint = false)
    {
        var t = new Fig(W, CrowRig.H); t.Smear(c, rx, ry, tilt, from, to, w, faint ? Straw : Bone, faint ? Iron.Mid : Rust, faint ? Iron.Dark : Iron.Dark);
        for (int y = 0; y < CrowRig.H; y++) for (int x = 0; x < W; x++)
        {
            Rgba k = t.C.Get(x, y); if (k.A == 0) continue; Pt q = (new Pt(x + .5, y + .5) - c).Rotate(-tilt); double rad = Math.Sqrt(q.X * q.X / rx / rx + q.Y * q.Y / ry / ry) * Math.Min(rx, ry), a = Math.Atan2(q.Y / ry, q.X / rx) * 57.3;
            if (Noise((int)rad, seed) < (faint ? 120 : 56) && Noise((int)(a / 9) + 500, (int)rad + seed) < 170) continue; Put(g, x, y, k, behind);
        }
    }
    static void Sparks(Fig g, Pt c, int n, double r, int seed, double from = 180, double to = 360)
    {
        for (int i = 0; i < n; i++) { double a = from + (to - from) * Noise(i, seed) / 255.0, d = r * (.25 + .75 * Noise(i + 40, seed) / 255.0); Pt u = Geo.Dir(a), p = c + u * d + new Pt(0, d * d / r * .25); Rgba k = i % 3 == 0 ? Bone : i % 3 == 1 ? Straw : Rust; Put(g, p.X, p.Y, k); Put(g, p.X - u.X * 1.4, p.Y - u.Y * 1.4, i % 2 == 0 ? Rust : k); if (i % 4 == 0) Put(g, p.X - u.X * 2.8, p.Y - u.Y * 2.8, Iron.Mid); }
    }
    /// <summary>A ring of sound that cannot hold its shape.</summary>
    static void Ring(Fig g, Pt c, double r, double jag, int seed, Rgba a, Rgba b, bool behind = true, double squash = 1, int gaps = 40)
    {
        Pt? last = null; int n = Math.Max(24, (int)(r * 1.1)); for (int i = 0; i <= n; i++) { int j = i % n; double q = r + (Noise(j, seed) / 127.0 - 1) * jag; Pt p = Geo.Dir(j * 360.0 / n, q); p = c + new Pt(p.X, p.Y * squash); if (last is Pt l && Noise(j + 90, seed) >= gaps) { Line(g, l, p, b, behind); Line(g, l + new Pt(1, 0), p + new Pt(1, 0), a, behind); } last = p; }
    }
    /// <summary>A stretch of waveform, tallest in the middle.</summary>
    static void Wave(Fig g, double x0, double x1, double y, double amp, int seed, Rgba c, bool behind = true)
    {
        Pt last = new(x0, y); int n = Math.Max(2, (int)(Math.Abs(x1 - x0) / 4)); for (int i = 1; i <= n; i++) { double t = (double)i / n; Pt p = new(x0 + (x1 - x0) * t, y + (i % 2 == 0 ? 1 : -1) * amp * Math.Sin(Math.PI * t) * (.4 + Noise(i, seed) / 425.0)); Line(g, last, p, c, behind); last = p; }
    }
    static void Dust(Fig g, double x, double half, int n, int k, double high)
    {
        for (int i = 0; i < n; i++) { double u = (i + .5) / n * 2 - 1, px = x + u * half * (.7 + k * .12), py = Floor - 2 - high * (Noise(i, 7) / 255.0) * (.4 + k * .2), r = 3.6 - k * .7 + Noise(i, 3) / 200.0; if (r < .8) continue; for (int yy = -4; yy <= 4; yy++) for (int xx = -5; xx <= 5; xx++) if (xx * xx / 1.7 + yy * yy <= r * r) Put(g, px + xx, py + yy, yy < -r * .3 ? Fog : Concrete, true); }
    }
    static void Feathers(Fig g, Pt c, int n, double r, int k, int seed)
    {
        for (int i = 0; i < n; i++) { double a = 190 + 160.0 * Noise(i, seed) / 255; Pt p = c + Geo.Dir(a, r * (.5 + Noise(i, seed + 1) / 400.0)) + new Pt(0, k * 3); double d = i * 67 + k * 40; Pt u = Geo.Dir(d, 1); for (int j = -3; j <= 3; j++) { Put(g, p.X + u.X * j, p.Y + u.Y * j * .7, j > 1 ? Fog : Rgba.Hex("2E3431")); if (Math.Abs(j) < 2) Put(g, p.X + u.X * j, p.Y + u.Y * j * .7 + 1, Ink); } }
    }
    static void Drag(Fig g, double x0, double x1, int seed, bool behind = true) { for (int y = 0; y < 3; y++) Line(g, new(x0, Floor - 1 - y), new(x1, Floor - 1 - y), y == 0 ? Fog : y == 1 ? Concrete : Straw, behind, 90 + y * 45, seed + y * 9); }
    static void Rush(Fig g, double x, double y0, double y1, int n, int k, double len) { for (int i = 0; i < n; i++) { double y = y0 + (y1 - y0) * i / Math.Max(1, n - 1), x1 = x - Noise(i, k) / 12.0, l = len * (.4 + Noise(i, k + 5) / 420.0); Line(g, new(Math.Max(3, x1 - l), y), new(x1, y), i % 3 == 0 ? Bone : i % 3 == 1 ? Fog : Concrete, true, 50, i + k); } }
    /// <summary>Bad signal: bands of rows slip sideways.</summary>
    static void Slip(Fig g, int seed, int amount)
    {
        for (int y = 2; y < Floor;) { int h = 2 + Noise(y, seed) % 7, q = Noise(y + 300, seed), s = q < 50 ? amount : q > 205 ? -amount : 0; for (int j = y; j < Math.Min(Floor, y + h) && s != 0; j++) { var row = new Rgba[W]; for (int x = 0; x < W; x++) row[x] = g.C.Get(x, j); for (int x = 0; x < W; x++) { Rgba c = x - s >= 0 && x - s < W ? row[x - s] : Rgba.Clear; g.C.Erase(x, j); if (Safe(x, j)) g.C.Set(x, j, c); } } y += h; }
    }
    /// <summary>A soft grey breath leaving the beak.</summary>
    static void Breath(Fig g, Pt b, int k) { for (int i = 0; i < 3; i++) { double r = 1.4 + k * .6 - i * .5; if (r < .8 || k > 4) continue; Pt c = b + new Pt(4 + k * 3 + i * 4, 1 - k * .8 + i % 2 * 2); for (int y = -3; y <= 3; y++) for (int x = -4; x <= 4; x++) if (x * x / 1.6 + y * y <= r * r && (k < 3 || (x + y) % 2 == 0)) Put(g, c.X + x, c.Y + y, Fog, true); } }

    // ---- quiet ----------------------------------------------------------------
    static CrowPose Hang(double t, CrowPose from) => from.With(p => { double b = Sin(t), l = Sin(t - .14), l2 = Sin(t - .28); p.HipY += -b * .9; p.Hunch -= b * 1.6; p.HY += l * 1.8; p.HX += l * .5; p.HeadRot += l2 * 4; p.Sway += l2 * 7; p.HNY += l * .8; p.HFY += l; p.NP += l2 * 2.5; p.NS += l2 * 1.5; p.FP += l2 * 2; });
    // Twelve frames of not caring. Once he blows the hair out of his eyes. It falls straight back.
    static IEnumerable<CrowPose> Idle()
    {
        for (int i = 0; i < 12; i++) { int k = i; yield return Fxd(Hang(i / 12.0, Stand).With(p => { if (k is 7 or 8) { p.Jaw = 1; p.HeadRot -= 5; p.Sway -= k == 7 ? 26 : 34; } if (k == 9) p.Sway += 10; if (k is 3 or 4) p.Eye = CrowEye.Shut; }), (g, r) => { if (k is 8 or 9) Breath(g, r.Beak + new Pt(0, -8), k - 7); }); }
    }
    static (double x, double y, double r) Shuffle(double t) { t -= Math.Floor(t); if (t < .62) return (17 - 40 * t / .62, 0, t > .5 ? 14 : 0); double s = (t - .62) / .38; return (-23 + 40 * Ease(s), -3.5 * Math.Sin(Math.PI * s), 12 * (1 - s) - 8 * Math.Sin(Math.PI * s)); }
    // The neck goes first, the rest is pulled along. The blade writes a line in the concrete.
    static IEnumerable<CrowPose> Walk()
    {
        for (int i = 0; i < 12; i++)
        {
            double t = i / 12.0; int k = i; var a = Shuffle(t); var b = Shuffle(t + .5); double s = Sin(t * 2), l = Sin(t * 2 - .2);
            yield return Fxd(Stand.With(p => { p.HipX = -5; p.HipY = -34.5 + s * 1.3; p.Lean = 17 + l * 1.5; p.HX = 26 + s * 2.4; p.HY = 1 - l * 2.4; p.HeadRot = 14 + l * 7; p.Sway = 8 + l * 10; p.NX = a.x - 4; p.NY = a.y; p.NR = a.r; p.FX = b.x - 1; p.FY = b.y; p.FR = b.r; p.HNX = -17; p.HNY = 23 + l; p.HFX = 9 + Sin(t) * 5; p.HFY = 25; p.NP = 106 + l * 4; p.NS = 97 + l * 2; p.FP = 96 + l * 4; p.FS = 98; p.Drag = 2.4 + l; }),
                (g, r) => { Drag(g, 6, r.Tip.X - 2, k / 3); if (k % 3 != 1) Sparks(g, r.Tip, 5, 9, k, 170, 280); });
        }
    }
    // First the head flops round, then he notices, then the blade comes.
    static IEnumerable<CrowPose> Turn()
    {
        yield return Stand.With(p => { p.Flip = true; p.HipY = -34; p.HY = 2; p.HeadRot = 26; p.Sway = 10; });
        yield return Stand.With(p => { p.Flip = true; p.FarHead = true; p.HX = -8; p.HY = -17; p.Bow = 6; p.HeadRot = 10; p.HipY = -36; p.Lean = 4; p.Hunch = 18; p.Sway = -24; p.NX = -8; p.FX = 5; p.NP = 84; });
        yield return Stand.With(p => { p.HX = 14; p.HY = -14; p.Bow = 9; p.HipX = -2; p.HipY = -37; p.Lean = 2; p.Hunch = 14; p.HeadRot = 10; p.Scrape = false; p.Sw = 98; p.HNX = 4; p.HNY = 20; p.NX = -5; p.FX = 5; p.NY = -2; p.NP = 74; p.NS = 80; p.FP = 104; p.Sway = -16; p.Drag = -5; });
        yield return Fxd(Stand.With(p => { p.HX = 22; p.HY = 0; p.HeadRot = 22; p.Scrape = false; p.Sw = 124; p.HNX = -4; p.HNY = 22; p.NX = -11; p.NP = 84; p.NS = 84; p.Sway = -8; p.Drag = -3; }), (g, r) => Sparks(g, new(r.Tip.X, Floor - 2), 5, 9, 2));
        yield return Fxd(Stand.With(p => { p.HY = 1; p.HeadRot = 20; p.Sway = 12; p.NP = 104; p.Drag = 1; }), (g, r) => { Sparks(g, r.Tip, 6, 10, 5, 170, 300); Drag(g, r.Tip.X, r.Tip.X + 24, 3); });
        yield return Stand.With(p => { p.HY = -2; p.Sway = 5; });
    }
    static readonly CrowPose BackSeat = Seat.With(p => { p.Back = true; p.Flip = true; p.HipX = -2; p.Lean = 0; p.Hunch = 22; p.HX = 11; p.HY = -12; p.Hold = CrowHold.Loose; p.Sw = 180; p.PX = -24; p.PY = -7; p.NW = 122; p.NP = 112; p.NS = 98; p.NO = 0; p.FW = 62; p.FP = 72; p.FS = 86; p.FO = 0; });
    // You are interrupting. He sits with his back to you, sighs, and gets up because apparently he has to.
    static IEnumerable<CrowPose> Intro()
    {
        for (int i = 0; i < 6; i++) { double l = Sin(i / 6.0); yield return BackSeat.With(p => { p.HY += l; p.Sway = l * 5; p.HipY -= l * .5; p.NP += l; }); }
        yield return BackSeat.With(p => { p.HY -= 4; p.HX -= 3; p.HipY -= 2; p.Hunch = 12; p.NW += 8; }); yield return BackSeat.With(p => { p.HY -= 6; p.HX -= 5; p.HipY -= 3; p.Hunch = 6; p.NW += 14; p.FW -= 8; });
        for (int i = 0; i < 3; i++) { int k = i; yield return Fxd(BackSeat.With(p => { p.HY += 3 + Math.Min(2, k); p.HX += 2 + k; p.Hunch = 32; p.HipY += 1; p.Sway = 6 - k * 5; }), (g, r) => { for (int j = 0; j < 2; j++) Breath(g, r.Head + new Pt(12, 2 + j * 3), k + 1); }); }
        var up = BackSeat.With(p => { p.Sit = false; p.HipX = 4; p.HipY = -20; p.Lean = 30; p.Hunch = 26; p.HX = 18; p.HY = 6; p.NX = -10; p.FX = 14; p.NP = 120; p.NS = 106; });
        yield return up; yield return up.With(p => { p.HipY = -28; p.Lean = 22; p.HipX = 0; p.HY = 2; p.HX = 20; });
        yield return up.With(p => { p.HipY = -34; p.Lean = 12; p.HipX = -3; p.HX = 14; p.HY = -8; p.Sway = 8; p.NP = 104; p.NS = 92; p.NX = -11; p.FX = 9; });
        // turns round the slow way
        yield return Stand.With(p => { p.Hold = CrowHold.Loose; p.Sw = 0; p.PX = 24; p.PY = -7; p.HX = 16; p.HY = -8; p.HipY = -35; p.NX = -6; p.FX = 6; p.NP = 80; p.NS = 82; p.Sway = -14; p.HNX = 0; });
        yield return Stand.With(p => { p.Hold = CrowHold.Loose; p.Sw = 0; p.PX = 24; p.PY = -7; p.HipX = -2; p.HipY = -28; p.Lean = 40; p.HX = 22; p.HY = 8; p.HeadRot = 30; p.HNX = 12; p.HNY = 26; p.HFX = 8; p.HFY = 26; p.FX = 16; p.Sway = 6; });
        yield return Fxd(Stand.With(p => { p.Scrape = false; p.Sw = 24; p.HipX = -6; p.HipY = -30; p.Lean = 28; p.HX = 23; p.HY = 3; p.HNX = 8; p.HNY = 26; p.FX = 13; p.Sway = -8; }), (g, r) => Sparks(g, new(r.Tip.X, Floor - 2), 5, 8, 3));
        yield return Fxd(Stand.With(p => { p.Scrape = false; p.Sw = 78; p.HipY = -34; p.HNX = 2; p.HNY = 20; p.HX = 21; p.HY = -4; p.Sway = -14; p.NP = 88; }), (g, r) => Sparks(g, new(r.Tip.X, Floor - 2), 7, 11, 6, 180, 300));
        yield return Fxd(Stand.With(p => { p.HY = 1; p.HeadRot = 24; p.Sway = 14; p.NP = 104; p.Drag = 2; }), (g, r) => { Drag(g, r.Tip.X, 96, 4); Sparks(g, r.Tip, 6, 10, 9, 170, 300); });
        yield return Stand.With(p => { p.HY = -1; p.HeadRot = 20; p.Sway = 4; p.Eye = CrowEye.Shut; }); yield return Stand.With(p => p.Sway = -4); yield return Stand.With(_ => { });
    }
    // Swallows it, swallows it, cannot swallow it.
    static IEnumerable<CrowPose> Phase()
    {
        var low = Stand.With(p => { p.HipY = -29; p.Lean = 26; p.Hunch = 38; p.HX = 15; p.HY = 13; p.Bow = 12; p.HeadRot = 40; p.Eye = CrowEye.Shut; p.HFX = 2; p.HFY = 14; p.EF = 1; p.NP = 90; p.NS = 82; p.NW = 104; });
        yield return Mix(Stand, low, .5); yield return low; for (int i = 0; i < 3; i++) { int k = i; yield return Fxd(low.With(p => { p.OffX = k % 2 == 0 ? -1 : 1; p.HipY += k * .7; p.Hunch += k * 2; p.HY += k; p.Wild = k * .1; }), (g, r) => { if (k > 0) Slip(g, k, 1); }); }
        yield return Fxd(Mix(low, Loud, .55).With(p => { p.NW = 178; p.NP = 150; p.FW = 0; p.FP = 40; p.HA = 60; p.HX = 18; p.HY = -20; p.Bow = 14; p.WingFront = false; }), (g, r) => Dust(g, 96, 40, 10, 0, 10));
        for (int i = 0; i < 9; i++)
        {
            int k = i; double q = k == 0 ? 1.0 : 0; yield return Fxd(Loud.With(p => { p.HipY -= q * 2; p.NW += q * 6 + Sin(k / 3.0) * 2.5; p.NP += q * 12 + Sin(k / 3.0 - .2) * 5; p.FW -= q * 5 + Sin(k / 3.0) * 2; p.FP -= q * 10 + Sin(k / 3.0 - .2) * 4; p.HeadRot += k % 2 * 4; p.Sway = k % 2 == 0 ? 8 : -8; p.OffX = k < 7 ? (k % 2 == 0 ? 1 : 0) : 0; p.Drag = Sin(k / 3.0) * 2; }),
                (g, r) => { Pt m = r.Beak; if (k < 7) { Ring(g, m, 12 + k * 13 % 44, 3 + k, k, Bone, Rust); Ring(g, m, 34 + k * 13 % 44, 5, k + 20, Fog, Concrete, true, 1, 110); } if (k == 0) Slip(g, 3, 3); if (k < 5) Feathers(g, new(96, 90), 7, 50 + k * 8, k, 11); if (k < 4) Dust(g, 96, 56, 14, k, 14); });
        }
        yield return Mix(Loud, Stand, .45).With(p => { p.Jaw = 1; p.WingFront = false; p.HeadRot = 0; p.NP = 150; p.NW = 160; p.Wild = .3; p.Sway = 20; p.Scrape = true; }); yield return Mix(Loud, Stand, .8).With(p => { p.HY = 1; p.HeadRot = 26; p.Jaw = 0; p.Sway = 14; });
    }
    static IEnumerable<CrowPose> Recover()
    {
        for (int i = 0; i < 10; i++) { double t = i / 10.0, b = Sin(t), l = Sin(t - .15); int k = i; yield return Fxd(Empty.With(p => { p.HipY -= b * 1.6; p.Lean -= b * 3.5; p.HY += -b * 2 + l; p.HeadRot += l * 5; p.Jaw = b > 0 ? 1 : 0; p.Sway = l * 9; p.NP += l * 4; p.NO = .3 + b * .06; }), (g, r) => { if (k is 5 or 6 or 7) Breath(g, r.Beak + new Pt(-2, 0), k - 4); }); }
    }
    static IEnumerable<CrowPose> Stagger()
    {
        var hit = Stand.With(p => { p.HipX = 0; p.HipY = -34; p.Lean = -20; p.Hunch = 6; p.HX = -2; p.HY = -25; p.Bow = -9; p.HeadRot = -50; p.Jaw = 2; p.Eye = CrowEye.Wide; p.Wild = .6; p.HA = 20; p.NX = -20; p.FX = 13; p.FY = -7; p.FR = -24; p.Scrape = false; p.Sw = 196; p.HNX = -14; p.HNY = 12; p.HFX = 24; p.HFY = -6; p.FarOpen = true; p.NW = 170; p.NO = .7; p.NP = 150; p.NS = 104; p.FW = 0; p.FO = .7; p.FP = 20; p.FS = 70; p.WingFront = false; });
        yield return Fxd(hit, (g, r) => { Feathers(g, r.Neck, 6, 34, 0, 5); Slip(g, 5, 2); }); yield return Fxd(hit.With(p => { p.HipX = 4; p.HX = -8; p.HY = -22; p.Sw = 184; p.HeadRot = -36; }), (g, r) => Feathers(g, r.Neck, 6, 42, 1, 5));
        yield return Fxd(Mix(hit, Stand, .4).With(p => { p.HX = 12; p.HY = -20; p.Bow = 12; p.HeadRot = 10; p.HA = 120; p.Sw = 160; p.FY = 0; p.FR = 0; p.Eye = CrowEye.Shut; }), (g, r) => { Feathers(g, r.Neck, 5, 48, 3, 5); Sparks(g, new(r.Tip.X, Floor - 3), 5, 8, 3); });
        yield return Stand.With(p => { p.HipX = -8; p.HipY = -30; p.Lean = 26; p.HX = 26; p.HY = 9; p.HeadRot = 36; p.Sway = -16; p.NX = -22; p.FX = 14; p.Eye = CrowEye.Shut; p.NP = 112; }); yield return Stand.With(p => { p.HipY = -32; p.Lean = 18; p.HX = 24; p.HY = 5; p.HeadRot = 28; p.Sway = 14; p.NX = -18; }); yield return Stand.With(p => { p.HY = 0; p.Sway = 4; p.HipY = -35; });
    }
    static readonly CrowPose Gazing = Seat.With(p => { p.Hold = CrowHold.Loose; p.Sw = 176; p.PX = -14; p.PY = -6; p.SwordFront = false; p.Lean = -6; p.Hunch = 4; p.HX = 8; p.HY = -26; p.Bow = 6; p.HeadRot = -36; p.HNX = -14; p.HNY = 25; p.HFX = 16; p.HFY = 21; p.HA = 112; p.NW = 136; });
    // The blade goes first. Then he sits, because standing was never the point, and looks up.
    static IEnumerable<CrowPose> Defeat()
    {
        yield return Fxd(Stand.With(p => { p.HipX = -5; p.Lean = -10; p.Hunch = 10; p.HX = 4; p.HY = -25; p.Bow = -6; p.HeadRot = -30; p.Jaw = 2; p.Eye = CrowEye.Wide; p.NX = -20; p.NW = 170; p.NO = .8; p.NP = 160; p.NS = 104; p.FW = 0; p.FO = .8; p.FP = 24; p.FS = 74; p.WingFront = false; p.Wild = .5; p.HNX = -20; p.HNY = 12; p.HFX = 25; p.HFY = 2; p.FarOpen = p.NearOpen = true; p.Hold = CrowHold.Loose; p.Sw = 150; p.PX = -20; p.PY = -36; p.SwordFront = false; }), (g, r) => Feathers(g, r.Neck, 8, 40, 0, 9));
        yield return Fxd(Stand.With(p => { p.HipX = -4; p.HipY = -33; p.Lean = 20; p.HX = 25; p.HY = 6; p.HeadRot = 34; p.Hold = CrowHold.Loose; p.Sw = 172; p.PX = -14; p.PY = -12; p.SwordFront = false; p.HNX = 2; p.HFX = 4; p.NP = 116; p.Sway = -14; p.Eye = CrowEye.Shut; }), (g, r) => { Feathers(g, r.Neck, 8, 50, 2, 9); Sparks(g, new(40, Floor - 3), 8, 12, 4); });
        yield return Fxd(Empty.With(p => { p.Sw = 176; p.PX = -14; p.HipX = -8; p.Sway = 10; }), (g, r) => Feathers(g, r.Neck, 6, 60, 5, 9)); yield return Empty.With(p => { p.Sw = 176; p.PX = -14; p.HipX = -8; p.HipY = -28; p.HY = 19; }); yield return Empty.With(p => { p.Sw = 176; p.PX = -14; p.HipX = -8; p.HipY = -20; p.Lean = 34; p.HY = 12; p.HNX = 0; p.HNY = 28; p.NP = 134; });
        yield return Fxd(Gazing.With(p => { p.HipY = -8; p.Lean = 20; p.Hunch = 36; p.HX = 24; p.HY = 10; p.HeadRot = 30; p.HA = 90; p.Eye = CrowEye.Shut; p.Sway = 14; }), (g, r) => Dust(g, 90, 34, 9, 1, 6)); yield return Gazing.With(p => { p.HipY = -9; p.Lean = 14; p.Hunch = 34; p.HX = 24; p.HY = 5; p.HeadRot = 28; p.HA = 90; p.Eye = CrowEye.Shut; p.Sway = -6; });
        var sag = Gazing.With(p => { p.Lean = 8; p.Hunch = 32; p.HX = 23; p.HY = 0; p.HeadRot = 22; p.HA = 90; }); yield return sag; yield return sag.With(p => p.Sway = 4);
        foreach (double t in new[] { .2, .5, .8, 1.0 }) yield return Mix(sag, Gazing, t);
        // one feather comes down
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Gazing.With(p => { p.HY += Sin(k / 6.0) * .8; p.Sway = Sin(k / 6.0) * 4; p.Eye = k == 5 ? CrowEye.Shut : CrowEye.Tired; }), (g, r) => { if (k == 5) return; Pt c = new(140 + Sin(k / 4.0) * 7, 40 + k * 19); for (int j = -4; j <= 4; j++) { Put(g, c.X + j, c.Y + j * (k % 2 == 0 ? .4 : -.4), j > 2 ? Bone : Fog); Put(g, c.X + j, c.Y + j * (k % 2 == 0 ? .4 : -.4) + 1, Concrete); } }); }
    }
    static CrowPose Strumming(double t, double hard) => Seat.With(p => { double s = Cos(t * 2), l = Sin(t - .1), n = Sin(t * 2 - .15); p.Strum = s * (5 + hard * 8); p.HipX += Sin(t) * hard * 1.5; p.Lean += l * (2 + hard * 5); p.HY += n * (1.4 + hard * 3); p.HX += l * hard * 2; p.HeadRot += n * (4 + hard * 8); p.Sway = Sin(t * 2 - .3) * (6 + hard * 16); p.Sw += l * (1.5 + hard * 4); p.FarSlide = 21 + (t % 1 > .5 ? 5 : 0); p.NP += l * 3; });
    static IEnumerable<CrowPose> SitLoop() { for (int i = 0; i < 12; i++) { int k = i; yield return Fxd(Strumming(i / 12.0, 0).With(p => { if (k is > 6 and < 11) p.Eye = CrowEye.Shut; }), (g, r) => { if (k % 6 < 2) Wave(g, r.SwordAt.X + 6, r.SwordAt.X + 40, r.SwordAt.Y + 8, 2 + k % 6, k, Concrete); }); } }
}
