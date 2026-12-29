using ForgeCore;
using static CharacterForge.HawkPose;
using static CharacterForge.HawkLook;
using static CharacterForge.HawkBase;
namespace CharacterForge;

/// <summary>
/// Synth Hawk moves like a bird of prey: the head stays locked while the body floats, then he is suddenly somewhere else.
/// This file: effects and everything that is not an attack.
/// </summary>
public static partial class HawkClips
{
    const int Floor = HawkRig.Ground, W = HawkRig.W;
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Cos(double t) => Math.Cos(t * Math.PI * 2);
    static double Ease(double t) => t * t * (3 - 2 * t);
    static HawkPose Fxd(HawkPose p, Action<Fig, HawkRig> after, Action<Fig, HawkRig> before = null) { p.After = after; p.Before = before; return p; }
    static Clip Make(string n, int fps, bool loop, IEnumerable<HawkPose> p) => new(n, fps, loop, p.ToArray().AsParallel().AsOrdered().Select(HawkRig.Draw).ToList());


    public static IEnumerable<Clip> All()
    {
        yield return Make("idle", 10, true, Idle()); yield return Make("walk", 12, true, Walk()); yield return Make("turn", 14, false, Turn()); yield return Make("hover", 10, true, Hover());
        yield return Make("intro", 10, false, Intro()); yield return Make("phase", 12, false, Phase()); yield return Make("recover", 8, true, Recover()); yield return Make("stagger", 12, false, Stagger()); yield return Make("defeat", 10, false, Defeat());
        foreach (var c in Attacks()) yield return c;
    }

    // ---- effects: straight, thin, geometric ------------------------------
    static bool Safe(int x, int y) => x > 1 && x < W - 2 && y > 1 && y < Floor;
    static void Put(Fig g, int x, int y, Rgba c, bool behind = false) { if (Safe(x, y) && (!behind || g.C.Get(x, y).A == 0)) g.C.Set(x, y, c); }
    static void Neon(Fig g, Pt a, Pt b, Rgba core, Rgba glow, bool behind = false, int w = 1)
    {
        int n = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))) + 1; bool flat = Math.Abs(b.X - a.X) > Math.Abs(b.Y - a.Y);
        for (int q = 0; q < 2; q++) for (int i = 0; i <= n; i++) { int pass = behind ? 1 - q : q; Pt p = Geo.Mix(a, b, (double)i / n); for (int k = -w; k <= w; k++) if (pass == 0 || Math.Abs(k) < w) Put(g, (int)p.X + (flat ? 0 : k), (int)p.Y + (flat ? k : 0), pass == 0 ? glow : core, behind); }
    }
    static void Line(Fig g, Pt a, Pt b, Rgba c, bool behind = false) { int n = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))) + 1; for (int i = 0; i <= n; i++) { Pt p = Geo.Mix(a, b, (double)i / n); Put(g, (int)p.X, (int)p.Y, c, behind); } }
    /// <summary>Square pixels of light flying out from a point.</summary>
    static void Bits(Fig g, Pt c, int n, double r, int seed, bool up = false)
    {
        for (int i = 0; i < n; i++) { double a = (i * 137.5 + seed * 47) % 360, d = r * (.45 + (i * 53 + seed * 17) % 55 / 100.0); if (up) a = -15 - a % 150; Pt p = c + Geo.Dir(a, d); Rgba k = i % 4 == 0 ? White : i % 4 == 3 ? Pink : Cyan; int s = i % 3 == 0 ? 2 : 1; for (int y = 0; y < s; y++) for (int x = 0; x < s; x++) Put(g, (int)p.X + x, (int)p.Y + y, k); }
    }
    /// <summary>Outline of a regular polygon: his shock waves have corners.</summary>
    static void Poly(Fig g, Pt c, double r, int sides, double deg, Rgba core, Rgba glow, bool behind = true, double squash = 1)
    {
        for (int i = 0; i < sides; i++) { Pt a = Geo.Dir(deg + i * 360.0 / sides, r), b = Geo.Dir(deg + (i + 1) * 360.0 / sides, r); Neon(g, c + new Pt(a.X, a.Y * squash), c + new Pt(b.X, b.Y * squash), core, glow, behind); }
    }
    static void Smear(Fig g, Pt c, double rx, double ry, double tilt, double from, double to, double w, bool behind = false) => g.Smear(c, rx, ry, tilt, from, to, w, White, Cyan, Violet, behind);
    static void SmearOut(Fig g, Pt c, double rx, double ry, double tilt, double from, double to, double w, bool behind = false) => g.Smear(c, rx, ry, tilt, from, to, w, Cyan, Violet, Indigo, behind);
    static void Warn(Fig g, Pt p, int r) => g.Glint(p, r, White, Danger);
    static void Speed(Fig g, double x, double y0, double y1, int n, int k, double len) { for (int i = 0; i < n; i++) { double y = y0 + (y1 - y0) * i / Math.Max(1, n - 1) + (k * 3 + i) % 3; double x1 = x - (i * 29 + k * 17) % 26, l = len * (.55 + (i * 7 + k * 5) % 9 / 20.0); Line(g, new(Math.Max(3, x1 - l), y), new(x1, y), i % 3 == 0 ? Ice : i % 3 == 1 ? Cyan : Pink, true); } }
    static void Fall(Fig g, double x, double y, double half, int n, int k, double len) { for (int i = 0; i < n; i++) { double px = x - half + half * 2 * i / Math.Max(1, n - 1), y1 = y - (i * 23 + k * 13) % 22; Line(g, new(px, Math.Max(3, y1 - len * (.5 + (i * 7 + k) % 6 / 10.0))), new(px, y1), i % 3 == 0 ? Ice : i % 3 == 1 ? Cyan : Pink, true); } }
    /// <summary>A copy of a pose made of light, scan lines cut out, standing behind him.</summary>
    static void Echo(Fig g, HawkPose p, int dx, Rgba c, Rgba edge, int skip = 3)
    {
        var o = HawkRig.Draw(p.With(_ => { }));
        for (int y = 2; y < Floor; y++) for (int x = 2; x < W - 2; x++) { if (g.C.Get(x, y).A > 0 || o.C.Get(x - dx, y).A == 0) continue; bool e = o.C.Get(x - dx - 1, y).A == 0 || o.C.Get(x - dx + 1, y).A == 0 || o.C.Get(x - dx, y - 1).A == 0; if (e) g.C.Set(x, y, edge); else if (y % skip != 0) g.C.Set(x, y, c); }
    }
    /// <summary>Broken signal: bands of rows slip sideways.</summary>
    static void Glitch(Fig g, int seed, int amount)
    {
        for (int y = 2; y < Floor;) { int h = 2 + (y * 7 + seed * 13) % 7, s = (y * 11 + seed * 29) % 5 == 0 ? ((y + seed) % 2 == 0 ? amount : -amount) : (y * 5 + seed * 3) % 7 == 0 ? amount / 2 : 0; for (int j = y; j < Math.Min(Floor, y + h); j++) Shift(g, j, s); y += h; }
    }
    static void Shift(Fig g, int y, int s)
    {
        if (s == 0) return; var row = new Rgba[W]; for (int x = 0; x < W; x++) row[x] = g.C.Get(x, y);
        for (int x = 0; x < W; x++) { Rgba c = x - s >= 0 && x - s < W ? row[x - s] : Rgba.Clear; g.C.Erase(x, y); if (c.A > 0 && Safe(x, y)) g.C.Set(x, y, c); else if (row[x].A > 0 && Safe(x, y) && y % 2 == 0) g.C.Set(x, y, s > 0 ? Cyan : Pink); }
    }
    /// <summary>Half light: only every other row is left, in one color ramp. For frames where he is too fast to see.</summary>
    static void Phased(Fig g, Rgba dark, Rgba light, int keep = 2) { for (int y = 0; y < HawkRig.H; y++) for (int x = 0; x < W; x++) { Rgba c = g.C.Get(x, y); if (c.A == 0) continue; g.C.Erase(x, y); if (y % 3 < keep) g.C.Set(x, y, c.R + c.G + c.B > 420 ? White : c.R + c.G + c.B > 230 ? light : dark); } }

    // ---- movement ---------------------------------------------------------
    // Body bobs like something hung from the head. Light walks down the feathers. Twice he snaps his head like a bird.
    static IEnumerable<HawkPose> Idle()
    {
        double[] tilt = { 0, 0, 0, 0, 0, 14, 14, 14, 0, 0, -8, -8 };
        for (int i = 0; i < 12; i++)
        {
            double t = i / 12.0, b = Sin(t), lag = Sin(t - .16); int k = i;
            yield return Stand.With(p => { p.HipY = -42.5 - b * 2.2; p.HipX = -3 + Cos(t) * .8; p.Lean = 5 + lag; p.HeadRot = tilt[k]; p.HNY += lag * 1.6; p.HFY += lag * 1.4; p.Sw = 42 - lag * 2.5; p.NW = 122 + lag * 4; p.NF = -24 - (1 + b) * 5; p.FW = 112 + lag * 3; p.Crest = lag * 3 + (k is 5 or 8 or 10 ? 7 : 0); p.Lit = k - 1.5; p.Drag = lag * 1.2; p.Glow = .4; });
        }
    }
    // He does not walk, he drifts; now and then a claw tips the floor.
    static IEnumerable<HawkPose> Walk()
    {
        for (int i = 0; i < 8; i++)
        {
            double t = i / 8.0; int k = i; yield return Fxd(Glide.With(p => { p.HipY += Sin(t) * 2; p.NX = -21 + Cos(t) * 8; p.NY = -5 + Math.Min(0, Sin(t)) * 5 + 4 * Math.Max(0, Sin(t)); p.NR = 30 - Sin(t) * 14; p.FX = -4 - Cos(t) * 8; p.FY = -5 - Math.Max(0, Sin(t)) * 5 + 4 * Math.Max(0, -Sin(t)); p.FR = 30 + Sin(t) * 14; p.NW += Sin(t - .2) * 7; p.NF += Cos(t) * 6; p.FW += Sin(t - .2) * 6; p.Lit = k; p.Drag = 4 + Sin(t * 2); }),
                (g, r) => { if (k is 2 or 6) { Pt f = k == 2 ? r.FootN : r.FootF; Neon(g, new(f.X - 9, 151), new(f.X + 13, 151), Ice, Cyan, true, 0); } Speed(g, r.Hip.X - 34, 128, 146, 3, k, 14); });
        }
    }
    // The head is already looking the other way before the body has started.
    static IEnumerable<HawkPose> Turn()
    {
        yield return Stand.With(p => { p.Flip = true; p.HeadFlip = true; p.HX = 3; p.HipY = -41; p.Crest = 10; });
        yield return Stand.With(p => { p.Flip = true; p.HeadFlip = true; p.HX = 1; p.HipY = -45; p.NW = 175; p.NF = -60; p.NL = .8; p.FW = 40; p.FF = 50; p.FL = .7; p.NY = -3; p.NR = 16; p.NX = -5; p.FX = 6; p.Drag = -4; });
        yield return Stand.With(p => { p.HX = 2; p.Lean = 0; p.HipY = -47; p.NW = 80; p.NF = 34; p.NL = .85; p.WingFront = true; p.FW = 60; p.FF = 40; p.FL = .8; p.NX = -4; p.FX = 5; p.NY = -4; p.FY = -5; p.NR = p.FR = 24; p.HNX = 4; p.Sw = 80; p.Lit = 3; });
        yield return Stand.With(p => { p.HX = 6; p.HipY = -44; p.NW = 172; p.NF = -56; p.NL = .95; p.Drag = 6; p.Sw = 30; p.FY = -2; p.FR = 10; });
        yield return Stand.With(p => { p.HipY = -40; p.NW = 134; p.NF = -32; p.Drag = 3; });
    }
    /// <summary>Slow wing beat: down fast, up soft, tips late.</summary>
    static HawkPose Beat(HawkPose q, double t, double amp = 1) => q.With(p => { double b = Sin(t), late = Sin(t - .14); p.NW += b * 17 * amp; p.FW -= b * 17 * amp; p.NF += late * 14 * amp; p.FF -= late * 14 * amp; p.HipY -= Sin(t + .2) * 2.4 * amp; p.NY -= late * 1.6; p.FY -= late * 1.6; p.NR += late * 5; p.FR += late * 5; p.Drag += late * 1.5; });
    static IEnumerable<HawkPose> Hover() { for (int i = 0; i < 8; i++) { int k = i; yield return Beat(Air, i / 8.0).With(p => { p.Lit = k; p.Crest = Sin(k / 8.0) * 4; }); } }

    /// <summary>Wrapped in his own wings, closed like a bud.</summary>
    // 18 frames: a dark bud, the visor boots, the bud bursts, he folds up again and points the blade at you.
    static IEnumerable<HawkPose> Intro()
    {
        for (int i = 0; i < 4; i++) { int k = i; yield return Cocoon.With(p => { p.Face = HawkFace.Off; p.HipY += Sin(k / 4.0); p.Lit = k * 2; p.Glow = .1; }); }
        yield return Fxd(Cocoon.With(p => { p.HeadRot = 0; p.HY = -72; }), (g, r) => Line(g, r.Eye + new Pt(-14, 0), r.Eye + new Pt(8, 0), White));
        yield return Fxd(Cocoon.With(p => { p.HeadRot = 0; p.HY = -74; p.HipY = -40; p.Glow = 1; p.Lit = 0; }), (g, r) => g.Glint(r.Eye, 7, White, Cyan));
        yield return Fxd(Cocoon.With(p => { p.HipY = -32; p.HY = -66; p.HeadRot = 16; p.Glow = 1; p.NF = 26; p.FF = -26; p.Lit = 3; }), (g, r) => Bits(g, r.Hip + new Pt(0, -10), 10, 46, 2));
        yield return Fxd(Wide.With(p => { p.NW = 236; p.FW = -56; p.HipY = -48; }), (g, r) => { Poly(g, r.Hip + new Pt(0, -14), 34, 6, 0, White, Cyan); Bits(g, r.Hip + new Pt(0, -14), 16, 60, 1); });
        yield return Fxd(Wide.With(p => p.Lit = 1), (g, r) => { Poly(g, r.Hip + new Pt(0, -14), 58, 6, 12, Ice, Cyan); Bits(g, r.Hip + new Pt(0, -14), 14, 74, 2); });
        yield return Fxd(Wide.With(p => { p.NW = 202; p.FW = -22; p.Lit = 4; }), (g, r) => { Poly(g, r.Hip + new Pt(0, -10), 76, 6, 24, Pink, Violet); }); yield return Wide.With(p => { p.NW = 200; p.FW = -20; p.Lit = 7; });
        yield return Mix(Wide, Point, .4).With(p => { p.Face = HawkFace.Shut; p.CrestOpen = .5; p.HNX = 2; p.HNY = 26; p.Sw = 74; p.SwordFront = true; p.FF = 60; p.FW = 10; }); yield return Fxd(Point.With(p => { p.Sw = -28; p.HNY = -4; p.NW = 150; p.NF = -50; }), (g, r) => Smear(g, r.ShN + new Pt(6, 0), 72, 60, 0, 78, -24, 9));
        yield return Fxd(Point.With(p => { p.HNX = 28; p.Drag = -3; }), (g, r) => g.Glint(r.Tip, 6, White, Cyan)); yield return Fxd(Point.With(p => p.Glow = .8), (g, r) => g.Glint(r.Tip, 4, White, Cyan));
        yield return Point.With(p => p.HeadRot = 12); yield return Point.With(p => p.HeadRot = 12); yield return Mix(Point, Stand, .6);
    }
    // Signal breaks up, he folds shut, then everything he has lights at once.
    static IEnumerable<HawkPose> Phase()
    {
        for (int i = 0; i < 3; i++) { int k = i; yield return Fxd(Stand.With(p => { p.HipY = -36; p.Lean = 20 + k * 4; p.HY = -68; p.HeadRot = 20; p.Face = k == 1 ? HawkFace.Off : HawkFace.Shut; p.Crest = -14; }), (g, r) => Glitch(g, k, 9)); }
        for (int i = 0; i < 3; i++) { int k = i; yield return Fxd(Cocoon.With(p => { p.HipY = -34 + k; p.HY = -66 + k; p.Lit = 7 - k * 3; p.Glow = .5 + k * .25; }), (g, r) => { for (int j = 0; j < 8; j++) { Pt u = Geo.Dir(j * 45 + 22, 1), c = r.Hip + new Pt(1, -12); Line(g, c + u * (64 - k * 8), c + u * (50 - k * 9), j % 2 == 0 ? Cyan : Pink, true); } }); }
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Beat(Wide, k / 4.0, .35).With(p => { p.OffY = -Math.Min(8, k * 4); p.NR = p.FR = 40; p.NY = p.FY = -4; p.HY = -82; p.Lit = k * 1.6; p.Glow = 1; }), (g, r) => { Pt c = r.Hip + new Pt(2, -12); if (k < 4) Poly(g, c, 26 + k * 16, 6, k * 15, k < 2 ? White : Ice, k % 2 == 0 ? Cyan : Pink); if (k is > 1 and < 5) Poly(g, c, 4 + (k - 1) * 18, 3, -90, Pink, Violet); Bits(g, c, 16, 44 + k * 8, k); }); }
        yield return Mix(Wide, Stand, .5).With(p => { p.Face = HawkFace.Shut; p.CrestOpen = .4; p.NW = 170; p.NF = -60; p.FW = 30; p.FF = 60; p.SwordFront = false; p.HNX = 0; p.HNY = 26; p.Sw = 90; }); yield return Stand.With(p => { p.HipY = -38; p.Glow = .8; p.NF = -34; p.Drag = 2; });
    }

    // The pose. He stops fighting to comb his crest: this is when to hit him.
    static readonly HawkPose Posing = Stand.With(p => { p.Slung = true; p.SwordFront = false; p.HipX = -5; p.HipY = -41; p.Lean = -13; p.HX = -4; p.HY = -79; p.HeadRot = -12; p.NX = -10; p.FX = 18; p.FR = -12; p.FY = 0; p.HNX = 0; p.HNY = -26; p.EN = -1; p.HFX = 12; p.HFY = 12; p.EF = 1; p.NW = 118; p.NF = -30; p.FW = 96; p.FF = -20; p.Glow = .5; });
    static IEnumerable<HawkPose> Recover()
    {
        double[] comb = { 0, .35, .7, 1, 1, .8, .3, 0, 0, 0 };
        for (int i = 0; i < 10; i++)
        {
            double t = i / 10.0, c = comb[i]; int k = i;
            yield return Fxd(Posing.With(p => { p.HipY += Sin(t); p.HNX = 2 - c * 10; p.HNY = -28 + c * 4; p.HeadRot = -12 - (c > .6 ? 8 : 0); p.CrestOpen = k is 5 or 6 ? .5 : k == 7 ? .25 : 0; p.Crest = -c * 10; p.Lit = k - 1; p.NW += Sin(t) * 3; p.HFY += Sin(t); }), (g, r) => { if (k is 6 or 7) g.Glint(r.Eye + new Pt(2, -1), k == 6 ? 5 : 3, White, Ice); });
        }
    }
    static IEnumerable<HawkPose> Stagger()
    {
        var hit = Stand.With(p => { p.HipX = -10; p.HipY = -38; p.Lean = -26; p.HX = -14; p.HY = -72; p.HeadRot = -26; p.NX = -20; p.FX = 16; p.FY = -10; p.FR = -24; p.HNX = -20; p.HNY = 10; p.Sw = 70; p.SwordFront = false; p.HFX = 22; p.HFY = -6; p.FarOpen = true; p.NW = 175; p.NF = -80; p.NL = .9; p.FW = -30; p.FF = 80; p.FL = .85; p.CrestOpen = .8; p.Face = HawkFace.CryOff; p.Glow = .1; });
        yield return Fxd(hit.With(p => { }), (g, r) => { Glitch(g, 3, 10); Bits(g, r.Neck, 14, 40, 3); }); yield return Fxd(hit.With(p => { p.HipX = -11; p.Lean = -30; p.NL = .78; p.NW = 160; p.FW = -10; }), (g, r) => { Glitch(g, 5, 7); Bits(g, r.Neck, 12, 56, 4); });
        var slump = Stand.With(p => { p.HipX = -8; p.HipY = -31; p.Lean = 26; p.HX = 14; p.HY = -58; p.HeadRot = 26; p.Face = HawkFace.Off; p.NW = 150; p.NF = -50; p.FW = 60; p.FF = 40; p.FL = .8; p.Glow = .1; p.HNX = 6; p.HNY = 24; p.Sw = 34; p.Crest = -16; p.NX = -20; p.FX = 14; });
        yield return Mix(hit, slump, .6); yield return Fxd(slump.With(p => { }), (g, r) => Glitch(g, 8, 4)); yield return slump.With(p => { p.HeadRot = -8; p.Crest = 8; }); yield return Fxd(slump.With(p => { p.HipY = -34; p.HeadRot = 10; p.Face = HawkFace.Shut; }), (g, r) => Glitch(g, 11, 3));
    }
    // Power cut: he reaches for the sky once more, the light runs out feather by feather, and he bows over his keytar.
    static IEnumerable<HawkPose> Defeat()
    {
        var last = Wide.With(p => { p.Face = HawkFace.CryOff; p.HeadRot = -24; p.HX = 0; p.Lean = -14; p.Glow = .5; p.HFX = 14; p.HFY = -24; p.HNX = -16; p.HNY = 16; p.Sw = 110; });
        var kneel = Stand.With(p => { p.HipX = -8; p.HipY = -21; p.Lean = 30; p.HX = 13; p.HY = -48; p.HeadRot = 30; p.NX = -30; p.NR = 34; p.NY = -2; p.FX = 14; p.HNX = 13; p.HNY = 26; p.Sw = 7; p.SwordFront = true; p.HFX = 8; p.HFY = 17; p.Face = HawkFace.Off; p.Glow = .05; p.NW = 152; p.NF = -32; p.NL = 1; p.FW = 140; p.FF = -20; p.Crest = -22; });
        yield return Fxd(last.With(p => p.HipX = -6), (g, r) => { Glitch(g, 2, 11); Bits(g, r.Neck, 16, 50, 1); }); yield return Fxd(last.With(p => { p.HipX = -8; p.Lit = 2; }), (g, r) => { Glitch(g, 4, 8); Bits(g, r.Neck, 14, 66, 2); });
        yield return Fxd(last.With(p => { p.Lit = 5; p.Face = HawkFace.Cry; p.NW = 214; p.FW = -34; }), (g, r) => Glitch(g, 6, 5)); yield return Fxd(last.With(p => { p.Lit = 8; p.Glow = .1; }), (g, r) => Glitch(g, 7, 9));
        foreach (double t in new[] { .3, .65, .9 }) yield return Mix(last, kneel, t).With(p => { p.CrestOpen *= .5; p.Face = HawkFace.Off; p.Glow = .05; p.SwordFront = true; p.Sw = t < .5 ? 100 : t < .8 ? 62 : 24; });
        yield return Fxd(kneel.With(p => { p.HipY = -19; p.HY = -45; }), (g, r) => Bits(g, new(r.Tip.X - 20, 148), 10, 24, 5, true)); yield return kneel.With(p => { }); yield return Fxd(kneel.With(p => p.Face = HawkFace.Shut), (g, r) => Glitch(g, 9, 4)); yield return kneel.With(p => p.HeadRot = 34);
        yield return Fxd(kneel.With(p => { p.HeadRot = 38; p.HY = -45; }), (g, r) => { Line(g, r.Eye + new Pt(-9, 0), r.Eye + new Pt(3, 3), Cyan); }); yield return kneel.With(p => { p.HeadRot = 40; p.HY = -44; p.HX = 14; }); yield return kneel.With(p => { p.HeadRot = 40; p.HY = -44; p.HX = 14; });
    }
}
