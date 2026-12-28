using ForgeCore;
using static CharacterForge.GoatPose;
namespace CharacterForge;

public static class GoatClips
{
    static readonly Rgba White = Rgba.Hex("FFF3E2"), Ember = CorePalette.Ember, Lava = CorePalette.Lava, Blood = CorePalette.Blood, Danger = CorePalette.Danger, Steel = CorePalette.Steel, Smoke = Rgba.Hex("4C4454");
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Cos(double t) => Math.Cos(t * Math.PI * 2);
    static readonly GoatPose Stand = new();

    static GoatPose Fxd(GoatPose p, Action<Fig, GoatRig> after, Action<Fig, GoatRig> before = null) { p.After = after; p.Before = before; return p; }
    static Clip Make(string n, int fps, bool loop, IEnumerable<GoatPose> p) => new(n, fps, loop, p.ToArray().AsParallel().AsOrdered().Select(GoatRig.Draw).ToList());

    public static IEnumerable<Clip> All()
    {
        yield return Make("idle", 10, true, Idle()); yield return Make("walk", 10, true, Walk()); yield return Make("turn", 12, false, Turn());
        yield return Make("telegraph_horn_rush", 12, false, TeleRush()); yield return Make("attack_horn_rush", 14, true, Rush());
        yield return Make("telegraph_iron_cleave", 12, false, TeleCleave()); yield return Make("attack_iron_cleave", 14, false, Cleave());
        yield return Make("telegraph_forge_hammer", 12, false, TeleHammer()); yield return Make("attack_forge_hammer", 14, false, Hammer());
        yield return Make("telegraph_steel_tempest", 12, false, TeleTempest()); yield return Make("attack_steel_tempest", 14, true, Tempest());
        yield return Make("telegraph_apocalypse", 12, false, TeleApocalypse()); yield return Make("attack_apocalypse", 14, false, Apocalypse());
        yield return Make("telegraph_infernal_solo", 12, false, TeleSolo()); yield return Make("attack_infernal_solo", 14, true, InfernalSolo());
        yield return Make("recover", 8, true, Recover()); yield return Make("stagger", 12, false, Stagger()); yield return Make("intro", 10, false, Intro());
        yield return Make("phase", 12, false, Phase()); yield return Make("defeat", 10, false, Defeat()); yield return Make("solo", 10, true, Solo());
    }

    // ---- effects -------------------------------------------------------
    /// <summary>One licking tongue of fire standing on a point.</summary>
    static void Flame(Fig g, double x, double y, double h, double w, int k, bool behind = true)
    {
        for (int j = 0; j < h; j++)
        {
            double t = j / h, sway = Math.Sin(t * 5 + k * 1.9 + x) * 2.4 * t, half = w * Math.Pow(1 - t, .8) * (.88 + .12 * Math.Sin(j * .6 + k * 2));
            for (int i = (int)-w; i <= w; i++)
            {
                double s = Math.Abs(i - sway) / Math.Max(.3, half); if (s > 1) continue; int px = (int)(x + i), py = (int)(y - j);
                if (py >= GoatRig.Ground || (behind && g.C.Get(px, py).A > 0)) continue;
                g.C.Set(px, py, s < .35 && t < .5 ? White : s < .65 && t < .75 ? Lava : s < .88 ? Ember : Blood);
            }
        }
    }
    static void Sparks(Fig g, Pt c, int n, double r, int seed, bool up = false)
    {
        for (int i = 0; i < n; i++)
        {
            double a = (i * 137.5 + seed * 41) % 360, d = r * (.45 + (i * 53 + seed * 17) % 55 / 100.0); if (up) a = -20 - a % 140;
            Pt p = c + Geo.Dir(a, d), q = p + Geo.Dir(a, 2 + i % 3); if (q.Y >= GoatRig.Ground || q.Y < 2 || q.X < 2 || q.X > 157 || p.Y < 2) continue;
            g.C.Line(p, q, i % 3 == 0 ? White : i % 3 == 1 ? Lava : Ember);
        }
    }
    static void Snort(Fig g, GoatRig r, int k)
    {
        Pt m = r.Mouth; for (int i = 0; i < 3; i++) { Pt c = m + new Pt(3 + i * 4 + k * 2, 2 + i * 2); g.C.Ellipse(c, 2.6 - i * .5, 2 - i * .4, i == 0 ? White : i == 1 ? Rgba.Hex("BDB2B6") : Rgba.Hex("7A6F80")); }
    }
    static void Warn(Fig g, Pt p, int r) => g.Glint(p, r, White, Danger);
    static void Smear(Fig g, Pt c, double rx, double ry, double tilt, double from, double to, double w, bool behind = false) => g.Smear(c, rx, ry, tilt, from, to, w, White, Ember, Blood, behind);

    // ---- movement ------------------------------------------------------
    static IEnumerable<GoatPose> Idle()
    {
        // Slow head-bang: hard drop on the beat, lazy return. Beard and tassets trail it.
        double[] bang = { 0, .5, 1, .8, .45, .15, 0, -.1 };
        for (int i = 0; i < 8; i++)
        {
            double b = bang[i], late = bang[(i + 7) % 8], t = i / 8.0;
            yield return Stand.With(p => { p.HipY += b * 2; p.HeadY = b * 4; p.HeadX = b * 2; p.HeadRot = b * 17 - 3; p.Lean += b * 3; p.HNY -= b; p.HNX += Sin(t); p.HFY += late * 2; p.HFX += b; p.Axe += late * 2; p.Beard = (late - b) * 6 - 1; p.Drag = Sin(t) * 1.5; p.Glow = .3 + .3 * b; });
        }
    }
    static (double x, double y, double r) Step(double f, double len, double lift)
    {
        f = (f % 1 + 1) % 1; if (f < .6) return (len - 2 * len * f / .6, 0, 0); double s = (f - .6) / .4; return (-len + 2 * len * s, -Math.Sin(s * Math.PI) * lift, 28 * (1 - s) - 12 * s);
    }
    static IEnumerable<GoatPose> Walk()
    {
        for (int i = 0; i < 8; i++)
        {
            double t = i / 8.0; var n = Step(t, 15, 7); var f = Step(t + .5, 15, 7);
            yield return Stand.With(p => { p.HipY = -35 - Math.Abs(Sin(t + .05)) * 2.5; p.Lean = 9; p.HeadY = Cos(t * 2 - .1) * 1.5; p.HeadRot = 3 + Cos(t * 2) * 3; (p.NX, p.NY, p.NR) = (n.x - 3, n.y, n.r); (p.FX, p.FY, p.FR) = (f.x + 2, f.y, f.r); p.HNX = -10 + Cos(t) * 2; p.HFX = 11 + Cos(t) * 5; p.Axe = 166 + Sin(t * 2) * 2; p.Beard = -2 + Sin(t * 2) * 3; p.Drag = 4 + Sin(t * 2) * 2; });
        }
    }
    static IEnumerable<GoatPose> Turn()
    {
        yield return Stand.With(p => { p.Flip = true; p.HeadRot = 8; p.Drag = -3; p.HipY = -34; });
        yield return Stand.With(p => { p.Back = true; p.Flip = true; p.Drag = -8; p.NX = -10; p.FX = 10; p.Beard = 4; p.HNX = -6; });
        yield return Stand.With(p => { p.Back = true; p.Drag = 8; p.NX = -10; p.FX = 10; p.HNX = -6; });
        yield return Stand.With(p => { p.Drag = -5; p.Beard = 6; p.HipY = -34; p.Lean = 7; });
    }

    // ---- horn rush: head down, horns forward, hoof scraping ------------
    static readonly GoatPose Bull = Stand.With(p => { p.HipX = -10; p.HipY = -33; p.Lean = 40; p.HeadRot = 42; p.HeadX = 4; p.HeadY = 6; p.NX = -25; p.FX = 10; p.HNX = -20; p.HNY = 16; p.Axe = 176; p.Slide = 22; p.HFX = 6; p.HFY = 26; p.Beard = -4; p.Glow = .7; });
    static IEnumerable<GoatPose> TeleRush()
    {
        yield return Mix(Stand, Bull, .45).With(p => { p.HeadRot = -14; p.HeadY = -2; });
        yield return Bull.With(p => { p.NX = -24; p.NY = -5; p.NR = 30; });
        yield return Fxd(Bull.With(p => { p.NX = -32; p.NY = 0; p.NR = 10; }), (g, r) => { Snort(g, r, 0); Sparks(g, new(44, 150), 5, 9, 1, true); });
        yield return Fxd(Bull.With(p => { p.NX = -22; p.NY = -6; p.NR = 30; p.Glow = .9; p.HipX = -12; }), (g, r) => { Snort(g, r, 1); Warn(g, r.HornF, 4); });
        yield return Fxd(Bull.With(p => { p.NX = -32; p.NR = 10; p.Glow = 1; p.HipX = -12; }), (g, r) => { Snort(g, r, 2); Warn(g, r.HornF, 6); Warn(g, r.HornN, 4); Sparks(g, new(44, 150), 7, 12, 2, true); });
    }
    static IEnumerable<GoatPose> Rush()
    {
        for (int i = 0; i < 6; i++)
        {
            double t = i / 6.0; int k = i; var n = Step(t, 20, 12); var f = Step(t + .42, 20, 12);
            yield return Fxd(Bull.With(p => { p.HipX = -6; p.HipY = -31 - Math.Abs(Sin(t)) * 4; p.Lean = 44 + Sin(t * 2) * 3; (p.NX, p.NY, p.NR) = (n.x - 8, n.y, n.r * 1.4); (p.FX, p.FY, p.FR) = (f.x + 2, f.y, f.r * 1.4); p.HNX = -22; p.HNY = 10 + Sin(t) * 3; p.HFX = -8; p.HFY = 24; p.EF = 1; p.Drag = 12 + Sin(t * 2) * 2; p.Lift = 6; p.Beard = -9; p.Glow = 1; }),
                (g, r) => { for (int j = 0; j < 9; j++) { int y = 66 + j * 10 + k * 3 % 7; g.Dash(new Pt(118 - (j * 29 + k * 23) % 60, y), 16 + (j * 7 + k * 5) % 18, j % 3 == 0 ? Lava : j % 3 == 1 ? Ember : Blood); } Sparks(g, new(46, 149), 8, 16, k, true); },
                (g, r) => { });
        }
    }

    // ---- iron cleave: axe wound far back at the waist ------------------
    static readonly GoatPose CleaveBack = Stand.With(p => { p.HipX = 0; p.HipY = -32; p.Lean = -14; p.HeadRot = 10; p.HeadX = 2; p.NX = -24; p.FX = 14; p.HNX = -12; p.HNY = 6; p.EN = 1; p.Axe = 197; p.Slide = 22; p.HFX = -14; p.HFY = 14; p.EF = 1; p.Glow = .6; p.Beard = 3; });
    static readonly GoatPose CleaveOut = Stand.With(p => { p.HipX = 2; p.HipY = -31; p.Lean = 22; p.HeadRot = -8; p.NX = -28; p.NR = 14; p.FX = 20; p.HNX = 30; p.HNY = 14; p.EN = 1; p.Axe = -4; p.Slide = 14; p.AxeFront = true; p.HFX = -6; p.HFY = 22; p.Drag = 8; p.Lift = 3; p.Beard = -8; p.Face = GoatFace.Roar; p.Glow = .8; });
    static IEnumerable<GoatPose> TeleCleave()
    {
        yield return Mix(Stand, CleaveBack, .5); yield return CleaveBack.With(p => p.Drag = -4);
        yield return Fxd(CleaveBack.With(p => { p.HipX = -1; p.Glow = .8; }), (g, r) => Warn(g, r.AxeHead + new Pt(-2, -18), 4));
        yield return Fxd(CleaveBack.With(p => { p.HipX = -2; p.Lean = -17; p.Glow = 1; }), (g, r) => Warn(g, r.AxeHead + new Pt(-2, -18), 7));
    }
    static IEnumerable<GoatPose> Cleave()
    {
        yield return Fxd(Mix(CleaveBack, CleaveOut, .45).With(p => { p.Axe = 120; p.HNX = 0; p.HNY = 27; p.AxeFront = true; p.Drag = -6; }), (g, r) => Smear(g, new(80, 106), 74, 24, -4, 200, 118, 12));
        yield return Fxd(CleaveOut.With(p => p.Drag = 12), (g, r) => Smear(g, new(82, 104), 74, 25, -4, 188, -14, 18));
        yield return Fxd(CleaveOut.With(p => { p.Drag = 9; p.Axe = -8; }), (g, r) => g.Smear(new(82, 104), 74, 25, -4, 100, -14, 7, Lava, Ember, Blood));
        yield return CleaveOut.With(p => { p.Drag = 2; p.Axe = -10; p.Beard = 3; p.Lift = 0; });
        yield return CleaveOut.With(p => { p.Drag = -2; p.Axe = -4; p.HNY = 18; p.Face = GoatFace.Shut; p.Glow = .5; });
        yield return Mix(CleaveOut, Stand, .5).With(p => { p.Axe = 58; p.HNX = 14; p.HNY = 10; p.Slide = 8; p.AxeFront = true; });
        yield return Stand.With(p => p.HipY = -35);
    }

    // ---- forge hammer: two hands, straight overhead --------------------
    static readonly GoatPose HammerUp = Stand.With(p => { p.HipX = -4; p.HipY = -37; p.Lean = -12; p.HeadRot = -4; p.NX = -20; p.FX = 13; p.TwoHands = true; p.FarSlide = -9; p.HNX = 8; p.HNY = -29; p.EN = -1; p.EF = 1; p.Axe = -122; p.Slide = 8; p.Glow = .7; p.Beard = 2; });
    static readonly GoatPose HammerDown = Stand.With(p => { p.HipX = -4; p.HipY = -27; p.Lean = 38; p.HeadRot = -8; p.NX = -32; p.NR = 10; p.FX = 12; p.TwoHands = true; p.AxeFront = true; p.FarSlide = -10; p.HNX = 27; p.HNY = 14; p.EN = 1; p.EF = 1; p.Axe = 36; p.Slide = 13; p.Drag = 4; p.Lift = 10; p.Beard = -7; p.Face = GoatFace.Roar; p.Glow = 1; });
    static IEnumerable<GoatPose> TeleHammer()
    {
        yield return Mix(Stand, HammerUp, .4).With(p => { p.HNX = 12; p.HNY = 16; p.TwoHands = true; p.Axe = -60; p.Slide = 10; p.AxeFront = true; p.HipY = -33; });
        yield return HammerUp.With(p => { p.Axe = -100; p.HipY = -35; });
        yield return HammerUp;
        yield return Fxd(HammerUp.With(p => { p.HipY = -38; p.Glow = .9; p.Axe = -126; }), (g, r) => Warn(g, r.AxeHead + new Pt(-3, -12), 4));
        yield return Fxd(HammerUp.With(p => { p.HipY = -38; p.Glow = 1; p.Axe = -130; p.Lean = -15; }), (g, r) => Warn(g, r.AxeHead + new Pt(-3, -12), 7));
    }
    static IEnumerable<GoatPose> Hammer()
    {
        yield return Fxd(Mix(HammerUp, HammerDown, .4).With(p => { p.TwoHands = true; p.HNX = 24; p.HNY = -20; p.Axe = -62; p.AxeFront = true; p.HipY = -38; }), (g, r) => Smear(g, new(78, 84), 66, 66, 0, -160, -52, 12));
        yield return Fxd(HammerDown.Clone2(), (g, r) => { Smear(g, new(78, 86), 68, 62, 0, -140, 48, 20); Sparks(g, new(132, 146), 14, 22, 3, true); });
        yield return Fxd(HammerDown.With(p => { p.HipY = -25; p.Lift = 6; }), (g, r) => { g.Smear(new(78, 86), 68, 62, 0, -40, 48, 7, Lava, Ember, Blood); for (int i = 0; i < 5; i++) Flame(g, 106 + i * 11, 151, 12 + i * 7 % 13, 4, i, false); Sparks(g, new(132, 144), 12, 30, 5, true); });
        yield return Fxd(HammerDown.With(p => { p.HipY = -25; p.Lift = 0; p.Drag = 1; }), (g, r) => { for (int i = 0; i < 4; i++) Flame(g, 110 + i * 12, 151, 7 + i * 5 % 9, 3, i + 2, false); });
        yield return HammerDown.With(p => { p.HipY = -26; p.Lift = 0; p.Drag = 0; p.Face = GoatFace.Shut; p.Glow = .6; });
        yield return HammerDown.With(p => { p.HipY = -28; p.Lift = 0; p.Lean = 32; p.Drag = 0; p.Face = GoatFace.Shut; p.Glow = .4; });
        yield return Mix(HammerDown, Stand, .5).With(p => { p.Axe = 66; p.TwoHands = false; p.HNX = 16; p.HNY = 8; p.Slide = 8; p.AxeFront = true; p.Face = GoatFace.Shut; p.Lift = 0; });
        yield return Stand.With(p => p.HipY = -34);
    }

    // ---- steel tempest: hammer-thrower crouch, axe held out in front ----
    static readonly GoatPose Thrower = Stand.With(p => { p.HipX = -14; p.HipY = -25; p.Lean = -8; p.HeadRot = 6; p.NX = -28; p.FX = 10; p.TwoHands = true; p.AxeFront = true; p.FarSlide = 9; p.HNX = 29; p.HNY = 14; p.EN = 1; p.EF = 1; p.Axe = 2; p.Slide = -2; p.Glow = .6; p.Drag = -3; });
    static IEnumerable<GoatPose> TeleTempest()
    {
        yield return Mix(Stand, Thrower, .5).With(p => { p.TwoHands = true; p.AxeFront = true; p.HNX = 18; p.HNY = 20; p.Axe = 24; p.Slide = 6; });
        yield return Thrower; yield return Fxd(Thrower.With(p => { p.HipX = -15; p.Axe = -2; p.Glow = .8; }), (g, r) => { Warn(g, r.AxeHead + new Pt(12, -12), 4); g.Smear(new(76, 142), 60, 8, 0, 200, 20, 3, Lava, Ember, Blood, true); });
        yield return Fxd(Thrower.With(p => { p.HipX = -16; p.Axe = 3; p.Glow = 1; p.Drag = -6; }), (g, r) => { Warn(g, r.AxeHead + new Pt(12, -12), 7); g.Smear(new(76, 142), 70, 9, 0, 260, 0, 4, Lava, Ember, Blood, true); });
    }
    static IEnumerable<GoatPose> Tempest()
    {
        var spin = Stand.With(p => { p.HipX = 0; p.HipY = -33; p.Lean = 2; p.NX = -13; p.FX = 13; p.TwoHands = true; p.AxeFront = true; p.FarSlide = 8; p.HNX = 30; p.HNY = 10; p.Axe = 0; p.Slide = 12; p.Drag = 12; p.Lift = 7; p.Beard = -9; p.Face = GoatFace.Roar; p.Glow = 1; });
        for (int i = 0; i < 6; i++)
        {
            int q = i % 3, k = i; double a = i * 120 + 30;
            yield return Fxd(spin.With(p => { p.Back = q == 1; p.Flip = q == 2; p.HipY -= i % 2 * 2; if (q == 1) { p.TwoHands = false; p.HNX = -26; p.HNY = 12; p.Axe = 180; p.Slide = 20; p.AxeFront = false; p.HFX = 14; p.HFY = 14; p.Drag = -9; } }), (g, r) =>
            {
                double s = q == 2 ? 180 - a : a; int d = q == 2 ? -1 : 1;
                Smear(g, new(80, 100), 77, 20, 0, s - d * 230, s, 13, true); var o = new Fig(160, 160); Smear(o, new(80, 100), 77, 20, 0, s - d * 230, s, 8);
                for (int y = 106; y < 125; y++) for (int x = 0; x < 160; x++) if (o.C.Get(x, y).A > 0) g.C.Set(x, y, o.C.Get(x, y));
                g.Smear(new(80, 72), 48, 10, 0, s + d * 60, s + d * 230, 5, Lava, Ember, Blood, true); g.Smear(new(80, 140), 60, 10, 0, s - d * 20, s + d * 170, 5, Lava, Ember, Blood, true); Sparks(g, new(80, 100), 9, 70, k);
            });
        }
    }

    // ---- apocalypse: axe to the sky, body on fire, then the leap -------
    static readonly GoatPose Sky = Stand.With(p => { p.HipX = -2; p.HipY = -38; p.Lean = -10; p.HeadRot = -26; p.HeadX = -2; p.NX = -19; p.FX = 16; p.HNX = -12; p.HNY = -28; p.EN = 1; p.Axe = -82; p.Slide = 20; p.HFX = 20; p.HFY = -20; p.EF = 1; p.FarOpen = true; p.Face = GoatFace.Roar; p.Glow = .8; p.Lift = 4; p.Beard = -3; });
    static void Pyre(Fig g, int k, double h) { for (int i = 0; i < 9; i++) Flame(g, 34 + i * 11.5, 151, h * (.6 + (i * 37 + k * 23) % 40 / 60.0), 6, i + k); }
    static IEnumerable<GoatPose> TeleApocalypse()
    {
        yield return Stand.With(p => { p.HipY = -29; p.Lean = 20; p.HeadRot = 16; p.Glow = .5; });
        yield return Mix(Stand, Sky, .7).With(p => { p.Axe = -100; p.Slide = 20; });
        yield return Fxd(Sky.Clone2(), (g, r) => Pyre(g, 0, 16)); yield return Fxd(Sky.With(p => p.Glow = 1), (g, r) => { Pyre(g, 1, 30); Warn(g, r.AxeHead, 4); });
        yield return Fxd(Sky.With(p => { p.Glow = 1; p.HipY = -39; p.Beard = 2; }), (g, r) => { Pyre(g, 2, 42); Warn(g, r.AxeHead, 7); }); yield return Fxd(Sky.With(p => { p.Glow = 1; p.HipY = -39; p.Beard = -4; }), (g, r) => { Pyre(g, 3, 46); Warn(g, r.AxeHead, 7); });
    }
    static IEnumerable<GoatPose> Apocalypse()
    {
        var air = HammerUp.With(p => { p.OffY = -13; p.NX = -16; p.NY = -8; p.NR = 40; p.FX = 10; p.FY = -13; p.FR = 25; p.HNX = 6; p.HNY = -24; p.Axe = -142; p.Slide = 14; p.Lift = -6; p.Glow = 1; p.Face = GoatFace.Roar; });
        var pit = HammerDown.With(p => { p.HipX = 0; p.HipY = -21; p.Lean = 44; p.NX = -28; p.NR = 24; p.FX = 16; p.HNX = 22; p.HNY = 20; p.Axe = 34; p.Slide = 9; p.FarSlide = -8; p.HeadRot = -20; });
        yield return Fxd(Stand.With(p => { p.HipY = -25; p.Lean = 26; p.Glow = 1; p.HeadRot = 10; p.NX = -20; }), (g, r) => Pyre(g, 0, 18));
        yield return Fxd(air.Clone2(), (g, r) => Sparks(g, new(76, 150), 12, 30, 2, true)); yield return air.With(p => { p.OffY = -15; p.Lift = 0; p.Axe = -148; });
        yield return Fxd(pit.With(p => p.Lift = 12), (g, r) => { Smear(g, new(80, 84), 66, 64, 0, -160, 62, 22); Sparks(g, new(104, 146), 16, 34, 1, true); });
        void Wall(Fig g, int k, double h) { for (int i = 0; i < 13; i++) { double x = 8 + i * 12, e = 1 - Math.Abs(x - 98) / 150; Flame(g, x, 151, h * e * (.7 + (i * 31 + k * 17) % 40 / 80.0), 6, i * 2 + k); } }
        yield return Fxd(pit.With(p => p.Lift = 6), (g, r) => { Wall(g, 0, 78); Sparks(g, new(100, 120), 16, 56, 4, true); }); yield return Fxd(pit.Clone2(), (g, r) => { Wall(g, 1, 92); Sparks(g, new(100, 110), 14, 62, 6, true); });
        yield return Fxd(pit.With(p => { p.Lift = 2; p.Beard = 2; }), (g, r) => Wall(g, 2, 52)); yield return Fxd(pit.With(p => { p.Lift = 0; p.Face = GoatFace.Shut; p.Glow = .6; p.Drag = 0; }), (g, r) => Wall(g, 3, 20));
        yield return pit.With(p => { p.Lift = 0; p.Face = GoatFace.Shut; p.Glow = .4; p.HipY = -23; p.Drag = 0; p.HeadRot = -8; });
        yield return Mix(pit, Stand, .55).With(p => { p.TwoHands = false; p.Axe = 66; p.HNX = 16; p.HNY = 8; p.Slide = 8; p.AxeFront = true; p.Face = GoatFace.Shut; p.Lift = 0; });
    }

    // ---- guitar poses --------------------------------------------------
    static readonly GoatPose Guitar = Stand.With(p => { p.HipX = -4; p.HipY = -34; p.Lean = -4; p.NX = -22; p.FX = 17; p.TwoHands = true; p.AxeFront = true; p.HNX = 14; p.HNY = 24; p.EN = 1; p.Axe = 152; p.Slide = 38; p.FarSlide = -31; p.EF = 1; p.Glow = .4; });
    static IEnumerable<GoatPose> Solo()
    {
        double[] nod = { 0, .6, 1, .5, 0, .6, 1, .5 };
        for (int i = 0; i < 8; i++) { double n = nod[i], t = i / 8.0; yield return Guitar.With(p => { p.HipY += n * 2; p.HeadY = n * 3; p.HeadRot = n * 14 - 4; p.HNY += n * 4 - 2; p.HNX += n * 1.5; p.Slide += (n * 4 - 2) * .5; p.Beard = Sin(t * 2) * 3; p.Drag = Sin(t) * 2; p.FarSlide += i < 4 ? 0 : 5; p.Glow = .3 + n * .3; }); }
    }
    static IEnumerable<GoatPose> TeleSolo()
    {
        yield return Mix(Stand, Guitar, .5).With(p => { p.TwoHands = true; p.AxeFront = true; p.HNX = 10; p.HNY = 24; p.Axe = 160; p.Slide = 30; p.FarSlide = -26; });
        // strumming hand thrown to the sky while the guitar hangs from the fretting hand
        GoatPose up(double y, double glow) => Guitar.With(p => { p.HipY = -33; p.Lean = -12; p.HeadRot = -14; p.NearFree = true; p.HNX = -19; p.HNY = y; p.EN = 1; p.Glow = glow; p.NX = -25; p.FX = 20; });
        yield return up(-8, .5); yield return up(-25, .6);
        yield return Fxd(up(-27, .8), (g, r) => Warn(g, r.HaN + new Pt(0, -8), 4)); yield return Fxd(up(-28, 1), (g, r) => { Warn(g, r.HaN + new Pt(0, -8), 7); for (int i = 0; i < 4; i++) Flame(g, 40 + i * 24, 151, 10, 4, i); });
    }
    static IEnumerable<GoatPose> InfernalSolo()
    {
        for (int i = 0; i < 8; i++)
        {
            double t = i / 8.0, s = Sin(t * 2); int k = i;
            yield return Fxd(Guitar.With(p => { p.HipY = -28 + s; p.HipX = -6; p.Lean = -18 + s * 5; p.HeadRot = -16 + s * 20; p.HeadY = s * 3; p.NX = -28; p.FX = 22; p.HNY = 25 + s * 5; p.Slide = 38 + s * 2; p.Axe = 146 + s * 5; p.FarSlide = -34 + i % 4 * 5; p.Face = GoatFace.Roar; p.Glow = 1; p.Beard = -s * 8; p.Drag = s * 5; p.Lift = 3; }),
                (g, r) => { for (int j = 0; j < 8; j++) Flame(g, 22 + j * 16, 151, 16 + (j * 29 + k * 19) % 26, 5, j + k); Sparks(g, r.HaN, 6, 18, k); for (int j = 0; j < 3; j++) { double a = -20 - j * 24; Pt c = r.AxeHead + Geo.Dir(a, 34 + (k * 5 + j * 11) % 20); if (g.C.Get((int)c.X, (int)c.Y).A == 0) Note(g, c, j % 2 == 0 ? Lava : Ember); } });
        }
    }
    static void Note(Fig g, Pt c, Rgba k) { int x = (int)c.X, y = (int)c.Y; g.C.Rect(x, y, 3, 2, k); g.C.Rect(x + 2, y - 6, 1, 7, k); g.C.Rect(x + 3, y - 6, 2, 2, k); }

    // ---- states --------------------------------------------------------
    static readonly GoatPose Bent = Stand.With(p => { p.HipX = -2; p.HipY = -29; p.Lean = 34; p.HeadRot = 14; p.HeadY = 3; p.NX = -21; p.FX = 13; p.TwoHands = true; p.AxeFront = true; p.HNX = 24; p.HNY = 21; p.Axe = 30; p.Slide = 9; p.FarSlide = -9; p.Glow = .1; });
    static IEnumerable<GoatPose> Recover()
    {
        for (int i = 0; i < 6; i++) { double t = i / 6.0, b = Sin(t); int k = i; yield return Fxd(Bent.With(p => { p.HipY += b * 1.5; p.Lean += b * 3; p.HeadY += b * 2.5; p.HeadRot += b * 4; p.Beard = Cos(t) * 2; p.Drag = Cos(t); }), (g, r) => { if (k is 1 or 2 or 3) Snort(g, r, k - 1); }); }
    }
    static IEnumerable<GoatPose> Stagger()
    {
        var reel = Stand.With(p => { p.HipX = 4; p.HipY = -32; p.Lean = -24; p.HeadRot = -26; p.HeadX = -3; p.Face = GoatFace.Down; p.NX = -16; p.FX = 18; p.FY = -4; p.FR = -18; p.HNX = -18; p.HNY = 20; p.Axe = 158; p.Slide = 22; p.HFX = 26; p.HFY = -6; p.Beard = 9; p.Drag = -7; p.Lift = 5; p.Glow = .1; });
        yield return reel; yield return reel.With(p => { p.HipX = 2; p.Lean = -28; p.Beard = 5; p.HFY = 2; });
        yield return Mix(reel, Bent, .35).With(p => { p.TwoHands = false; p.FY = 0; p.FR = 0; p.Lean = -8; p.HeadRot = 0; p.HFX = 18; p.HFY = 12; p.HNX = -14; p.HNY = 22; p.Axe = 162; p.AxeFront = false; p.Slide = 20; });
        var daze = Stand.With(p => { p.Face = GoatFace.Down; p.HipY = -30; p.Lean = 22; p.HeadRot = 16; p.HeadY = 4; p.HFX = 8; p.HFY = 28; p.Glow = .1; p.Slide = 16; p.HNY = 24; });
        yield return daze; yield return daze.With(p => { p.HeadRot = 4; p.HeadX = 3; p.Beard = 4; }); yield return daze.With(p => { p.HeadRot = 18; p.HeadX = -1; p.Beard = -4; });
    }
    static IEnumerable<GoatPose> Intro()
    {
        var plant = Stand.With(p => { p.TwoHands = false; p.AxeFront = true; p.HNX = 20; p.HNY = 21; p.Axe = 64; p.Slide = 20; p.HeadRot = 18; p.HeadY = 3; p.HFX = 6; p.HFY = 27; p.Glow = 0; });
        yield return plant; yield return plant.With(p => { p.HeadY = 4; p.Beard = 1; }); yield return plant.With(p => { p.HeadRot = 10; p.Glow = .3; });
        yield return Fxd(plant.With(p => { p.HeadRot = 0; p.HeadY = 0; p.Glow = .7; }), (g, r) => Snort(g, r, 1));
        yield return plant.With(p => { p.HipY = -33; p.Lean = 12; p.Glow = .7; p.HNX = 26; p.HNY = 17; p.Axe = 36; p.Slide = 14; });
        yield return Fxd(Mix(plant, Sky, .6).With(p => { p.Axe = -20; p.HNX = 24; p.HNY = -8; p.AxeFront = true; p.Slide = 16; }), (g, r) => g.Smear(new(76, 84), 62, 60, 0, 60, -26, 8, Lava, Ember, Blood, true));
        yield return Sky.With(p => { p.Face = GoatFace.Shut; p.Glow = .7; }); yield return Fxd(Sky.With(p => { p.Glow = 1; p.HipY = -39; }), (g, r) => { Pyre(g, 0, 26); Sparks(g, r.AxeHead, 10, 18, 1); });
        yield return Fxd(Sky.With(p => { p.Glow = 1; p.Beard = 4; }), (g, r) => { Pyre(g, 1, 34); Sparks(g, r.AxeHead, 10, 24, 3); }); yield return Fxd(Sky.With(p => { p.Glow = 1; p.HipY = -39; p.Beard = -5; }), (g, r) => { Pyre(g, 2, 28); Sparks(g, r.AxeHead, 8, 28, 5); });
        yield return Fxd(Mix(Sky, Stand, .5).With(p => { p.Axe = -150 - 0; p.Slide = 22; p.HNX = -14; p.HNY = 4; p.Face = GoatFace.Shut; }), (g, r) => Pyre(g, 3, 12)); yield return Stand.With(p => { p.HipY = -34; p.HeadY = 2; });
    }
    static IEnumerable<GoatPose> Phase()
    {
        var curl = Stand.With(p => { p.HipY = -27; p.Lean = 32; p.HeadRot = 28; p.HeadY = 5; p.HFX = -2; p.HFY = 22; p.EF = 1; p.HNX = -12; p.HNY = 24; p.Slide = 20; p.NX = -22; p.FX = 16; p.Glow = .1; });
        var burst = Sky.With(p => { p.HNX = -20; p.HNY = 2; p.Axe = 206; p.Slide = 27; p.HFX = 28; p.HFY = -6; p.Lean = -14; p.HipY = -34; p.NX = -25; p.FX = 20; p.Glow = 1; });
        yield return curl; yield return curl.With(p => { p.Glow = .4; p.HipY = -26; }); yield return Fxd(curl.With(p => { p.Glow = .7; p.HipY = -25; }), (g, r) => Pyre(g, 0, 10)); yield return Fxd(curl.With(p => { p.Glow = 1; p.HipY = -24; p.HipX = 1; }), (g, r) => Pyre(g, 1, 18));
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(burst.With(p => { p.HipX = -2 + k % 2; p.Beard = k % 2 == 0 ? -5 : 4; p.HeadRot = -26 + k % 2 * 5; p.Lift = 6; }), (g, r) => { Pyre(g, k, k == 0 ? 74 : 62 - k * 7); Sparks(g, new(80, 88), 14, 44 + k * 7, k); }); }
        yield return Fxd(Mix(burst, Stand, .6).With(p => { p.Face = GoatFace.Shut; p.Glow = 1; p.FarOpen = false; }), (g, r) => Pyre(g, 5, 14));
    }
    static IEnumerable<GoatPose> Defeat()
    {
        var reel = Stand.With(p => { p.HipX = 4; p.HipY = -32; p.Lean = -22; p.HeadRot = -26; p.HeadX = -3; p.Face = GoatFace.Roar; p.NX = -16; p.FX = 18; p.HNX = -18; p.HNY = 18; p.Axe = 158; p.Slide = 22; p.HFX = 24; p.HFY = -8; p.Beard = 8; p.Drag = -6; p.Lift = 4; p.Glow = 1; });
        var knee = Stand.With(p => { p.HipX = -6; p.HipY = -19; p.Lean = 16; p.HeadRot = 12; p.HeadY = 3; p.Face = GoatFace.Down; p.NX = -26; p.NR = 60; p.FX = -8; p.FR = 60; p.HasAxe = false; p.HNX = 0; p.HNY = 32; p.HFX = 6; p.HFY = 30; p.Glow = .3; });
        var slump = knee.With(p => { p.HipY = -17; p.Lean = 52; p.HeadRot = 22; p.HeadY = 8; p.HeadX = 2; p.HNX = 12; p.HNY = 26; p.HFX = 12; p.HFY = 26; p.Glow = 0; });
        void Lying(Fig g, GoatRig r, Pt at, double deg) { var (c, pv) = GoatLook.Axe.Turned(deg); var o = new PixelCanvas(160, 160); o.Blit(c, (int)(at.X - pv.X), (int)(at.Y - pv.Y)); for (int i = 152 * 160; i < o.Px.Length; i++) o.Px[i] = Rgba.Clear; o.Outline(GoatLook.Ink); for (int y = 0; y < 160; y++) for (int x = 0; x < 160; x++) if (g.C.Get(x, y).A == 0 && o.Get(x, y).A > 0) g.C.Set(x, y, o.Get(x, y)); }
        yield return Fxd(reel.Clone2(), (g, r) => Sparks(g, new(84, 92), 14, 36, 1)); yield return Fxd(reel.With(p => { p.HipX = 2; p.Lean = -26; p.Glow = .7; }), (g, r) => Sparks(g, new(84, 92), 12, 52, 2));
        yield return Fxd(reel.With(p => { p.HasAxe = false; p.Lean = -10; p.HipY = -28; p.Glow = .4; p.HFY = 8; p.Face = GoatFace.Down; }), (g, r) => Lying(g, r, new(60, 108), 140));
        yield return Fxd(Mix(reel, knee, .7).With(p => { p.HasAxe = false; p.Lift = 6; }), (g, r) => Lying(g, r, new(66, 132), 168));
        yield return Fxd(knee.With(p => { p.HipY = -18; p.Lift = 5; p.Beard = -4; }), (g, r) => { Lying(g, r, new(68, 146), 180); Sparks(g, new(74, 150), 8, 26, 2, true); });
        yield return Fxd(knee.Clone2(), (g, r) => Lying(g, r, new(68, 146), 180)); yield return Fxd(knee.With(p => { p.HeadRot = 18; p.HeadY = 5; p.Glow = .1; }), (g, r) => Lying(g, r, new(68, 146), 180));
        yield return Fxd(Mix(knee, slump, .4), (g, r) => Lying(g, r, new(68, 146), 180)); yield return Fxd(slump.With(p => p.Beard = -3), (g, r) => { Lying(g, r, new(68, 146), 180); Snort(g, r, 0); }); yield return Fxd(slump.Clone2(), (g, r) => Lying(g, r, new(68, 146), 180));
    }
    static GoatPose Clone2(this GoatPose p) => p.With(_ => { });
}
