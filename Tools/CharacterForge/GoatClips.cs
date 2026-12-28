using ForgeCore;
using static CharacterForge.GoatPose;
namespace CharacterForge;

public static partial class GoatClips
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
        foreach (var c in Show()) yield return c;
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
        // Head-bang on the beat, then goat business: an ear flick, a snort, a shake that sets the beard swinging.
        double[] bang = { 0, .5, 1, .8, .45, .15, 0, 0, .1, .1, 0, 0, 0, 0, 0, -.1 }, shake = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, -1, 1, -1, .7, 0 }, ear = { 0, 0, 0, 0, 0, 0, 30, -18, 34, 0, 0, 22, -22, 26, -14, 0 };
        for (int i = 0; i < 16; i++)
        {
            double b = bang[i], late = bang[(i + 15) % 16], t = i / 16.0, s = shake[i], ls = shake[(i + 15) % 16]; int k = i;
            var o = Stand.With(p => { p.HipY += b * 2 + Math.Abs(s); p.HeadY = b * 4 + Math.Abs(s) * 2; p.HeadX = b * 2 + s * 2.5; p.HeadRot = b * 17 - 3 + s * 11; p.Lean += b * 3; p.HNY -= b; p.HNX += Sin(t); p.HFY += late * 2; p.HFX += b; p.Axe += late * 2; p.Ear = ear[k]; p.Beard = (late - b) * 6 - 1 - ls * 9; p.Drag = Sin(t * 2) * 1.5; p.Glow = .3 + .3 * b; });
            yield return k is 8 or 9 ? Fxd(o, (g, r) => Snort(g, r, k - 8)) : o;
        }
    }
    static (double x, double y, double r) Step(double f, double len, double lift)
    {
        f = (f % 1 + 1) % 1; if (f < .6) return (len - 2 * len * f / .6, 0, 0); double s = (f - .6) / .4; return (-len + 2 * len * s, -Math.Sin(s * Math.PI) * lift, 28 * (1 - s) - 12 * s);
    }
    // Stiff legs, two hard stamps: he pops off each hoof and drops his weight on the next.
    static IEnumerable<GoatPose> Walk()
    {
        double[] hop = { 0, 1, 4.5, 3 }, nod = { 9, 5, -5, 0 };
        for (int i = 0; i < 8; i++)
        {
            double t = i / 8.0; int k = i % 4; var n = Step(t, 13, 9); var f = Step(t + .5, 13, 9); int q = i;
            yield return Fxd(Stand.With(p => { p.HipY = -36 - hop[k]; p.Lean = 8 + (k == 0 ? 4 : 0); p.HeadY = k == 0 ? 3 : 0; p.HeadRot = nod[k]; p.HeadX = k == 0 ? 2 : 0; (p.NX, p.NY, p.NR) = (n.x - 3, n.y, n.r * .5); (p.FX, p.FY, p.FR) = (f.x + 2, f.y, f.r * .5); p.HNX = -10 + Cos(t) * 2; p.HFX = 11 + Cos(t) * 6; p.HFY = 21 - hop[k]; p.Axe = 166 - hop[k] * 1.5; p.Ear = hop[k] * 6 - 8; p.Beard = k == 0 ? -7 : 2; p.Drag = 3; p.Lift = hop[(k + 3) % 4] - 1; }),
                (g, r) => { if (k == 0) Sparks(g, new(q == 0 ? 92 : 94, 151), 4, 9, q, true); });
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
    // 10 frames: tosses his head, scrapes the hoof twice, then locks with the horns level.
    static IEnumerable<GoatPose> TeleRush()
    {
        yield return Mix(Stand, Bull, .3).With(p => { p.HeadRot = -20; p.HeadY = -3; p.Ear = 24; });
        yield return Mix(Stand, Bull, .7).With(p => p.Beard = -8);
        for (int i = 0; i < 6; i++)
        {
            int k = i % 3, q = i; yield return Fxd(Bull.With(p => { p.NX = new[] { -12, -24, -38 }[k]; p.NY = new[] { -11, -2, 0 }[k]; p.NR = new[] { -10, 24, 12 }[k]; p.HeadY += k == 2 ? 3 : 0; p.HipX -= q / 3; p.Glow = .5 + q * .08; p.Beard = k == 2 ? -7 : 0; p.Ear = k * 14 - 10; }),
                (g, r) => { if (k == 2) { Sparks(g, new(40, 150), 8, 14, q, true); Snort(g, r, q / 3); } if (q >= 4) Warn(g, r.HornF, 4); });
        }
        yield return Fxd(Bull.With(p => { p.NX = -34; p.NR = 14; p.HipX = -14; p.HipY = -30; p.Glow = 1; p.Ear = 26; }), (g, r) => { Snort(g, r, 1); Warn(g, r.HornF, 6); Warn(g, r.HornN, 4); });
        yield return Fxd(Bull.With(p => { p.NX = -34; p.NR = 14; p.HipX = -15; p.HipY = -29; p.Glow = 1; p.Ear = 26; }), (g, r) => { Snort(g, r, 2); Warn(g, r.HornF, 7); Warn(g, r.HornN, 5); });
    }
    static IEnumerable<GoatPose> Rush()
    {
        // The game stretches this clip over the whole charge (1.8 s), so it holds four gallops.
        for (int i = 0; i < 24; i++)
        {
            double t = i % 6 / 6.0; int k = i % 6; var n = Step(t, 20, 12); var f = Step(t + .2, 20, 12);
            yield return Fxd(Bull.With(p => { p.HipX = -6; p.HipY = -29 - Math.Max(0, Sin(t + .1)) * 8; p.Lean = 44 + Cos(t + .1) * 7; p.HeadRot -= Cos(t + .1) * 7; p.Ear = 30 + Sin(t) * 10; (p.NX, p.NY, p.NR) = (n.x - 8, n.y, n.r * 1.4); (p.FX, p.FY, p.FR) = (f.x + 2, f.y, f.r * 1.4); p.HNX = -22; p.HNY = 10 + Sin(t) * 3; p.HFX = -8; p.HFY = 24; p.EF = 1; p.Drag = 12 + Sin(t * 2) * 2; p.Lift = 6; p.Beard = -9; p.Glow = 1; }),
                (g, r) => { for (int j = 0; j < 9; j++) { int y = 66 + j * 10 + k * 3 % 7; g.Dash(new Pt(118 - (j * 29 + k * 23) % 60, y), 16 + (j * 7 + k * 5) % 18, j % 3 == 0 ? Lava : j % 3 == 1 ? Ember : Blood); } Sparks(g, new(46, 149), 8, 16, k, true); },
                (g, r) => { });
        }
    }

    // ---- iron cleave: axe wound far back at the waist ------------------
    static readonly GoatPose CleaveBack = Stand.With(p => { p.HipX = 0; p.HipY = -32; p.Lean = -14; p.HeadRot = 10; p.HeadX = 2; p.NX = -24; p.FX = 14; p.HNX = -12; p.HNY = 6; p.EN = 1; p.Axe = 197; p.Slide = 22; p.HFX = -14; p.HFY = 14; p.EF = 1; p.Glow = .6; p.Beard = 3; });
    static readonly GoatPose CleaveOut = Stand.With(p => { p.HipX = 2; p.HipY = -31; p.Lean = 22; p.HeadRot = -8; p.NX = -28; p.NR = 14; p.FX = 20; p.HNX = 30; p.HNY = 14; p.EN = 1; p.Axe = -4; p.Slide = 14; p.AxeFront = true; p.HFX = -6; p.HFY = 22; p.Drag = 8; p.Lift = 3; p.Beard = -8; p.Face = GoatFace.Roar; p.Glow = .8; });
    static IEnumerable<GoatPose> TeleCleave()
    {
        yield return Mix(Stand, CleaveBack, .4).With(p => { p.HeadRot = 16; p.HeadY = 3; }); yield return Mix(Stand, CleaveBack, .8).With(p => p.HeadRot = -8); yield return CleaveBack.With(p => { p.Drag = -4; p.Ear = 24; });
        yield return Fxd(CleaveBack.With(p => { p.HipX = -1; p.Glow = .8; }), (g, r) => Warn(g, r.AxeHead + new Pt(-2, -18), 4));
        foreach (int k in new[] { 0, 1 }) yield return Fxd(CleaveBack.With(p => { p.HipX = -2 - k; p.Lean = -17; p.Glow = 1; p.Ear = 20; }), (g, r) => Warn(g, r.AxeHead + new Pt(-2, -18), 7));
    }
    // 0.25 s in play; it hits from the first frame and hands over to "recover".
    static IEnumerable<GoatPose> Cleave()
    {
        yield return Fxd(Mix(CleaveBack, CleaveOut, .5).With(p => { p.Axe = 108; p.HNX = 6; p.HNY = 27; p.Slide = 24; p.AxeFront = true; p.Drag = -6; }), (g, r) => Smear(g, new(82, 104), 74, 25, -4, 200, 40, 16));
        yield return Fxd(CleaveOut.With(p => p.Drag = 12), (g, r) => Smear(g, new(82, 104), 74, 25, -4, 188, -14, 18));
        yield return Fxd(CleaveOut.With(p => { p.Drag = 9; p.Axe = -8; }), (g, r) => g.Smear(new(82, 104), 74, 25, -4, 130, -14, 11, Lava, Ember, Blood));
        yield return Fxd(CleaveOut.With(p => { p.Drag = 4; p.Axe = -9; }), (g, r) => g.Smear(new(82, 104), 74, 25, -4, 70, -14, 6, Lava, Ember, Blood));
        yield return CleaveOut.With(p => { p.Drag = 0; p.Axe = -8; p.Beard = 3; p.Lift = 0; p.HeadRot = 4; }); yield return Mix(CleaveOut, Bent, .45).With(p => { p.Lift = 0; p.Drag = -2; }); yield return Mix(CleaveOut, Bent, .8).With(p => p.Lift = 0);
    }

    // ---- forge hammer: two hands, straight overhead --------------------
    static readonly GoatPose HammerUp = Stand.With(p => { p.HipX = -4; p.HipY = -37; p.Lean = -12; p.HeadRot = -4; p.NX = -20; p.FX = 13; p.TwoHands = true; p.FarSlide = -9; p.HNX = 8; p.HNY = -29; p.EN = -1; p.EF = 1; p.Axe = -122; p.Slide = 8; p.Glow = .7; p.Beard = 2; });
    static readonly GoatPose HammerDown = Stand.With(p => { p.HipX = -4; p.HipY = -27; p.Lean = 38; p.HeadRot = -8; p.NX = -32; p.NR = 10; p.FX = 12; p.TwoHands = true; p.AxeFront = true; p.FarSlide = -10; p.HNX = 27; p.HNY = 14; p.EN = 1; p.EF = 1; p.Axe = 36; p.Slide = 13; p.Drag = 4; p.Lift = 10; p.Beard = -7; p.Face = GoatFace.Roar; p.Glow = 1; });
    // Rears up on one hoof like a billy about to butt, axe hauled over his back.
    static IEnumerable<GoatPose> TeleHammer()
    {
        GoatPose rear(double k, double axe) => HammerUp.With(p => { p.HipX = -8; p.HipY = -37 - k * .06; p.Lean = -12 - k * .5; p.HeadRot = -4 + k * .6; p.NX = -14; p.FX = 16 + k * .3; p.FY = -k; p.FR = -k; p.Axe = axe; p.Lift = -2; p.Ear = k; });
        yield return Mix(Stand, HammerUp, .3).With(p => { p.HNX = 14; p.HNY = 18; p.HipY = -28; p.Lean = 20; p.HeadRot = 16; p.TwoHands = true; p.Axe = 20; p.Slide = 18; p.AxeFront = true; });
        yield return Mix(Stand, HammerUp, .6).With(p => { p.HNX = 18; p.HNY = -10; p.TwoHands = true; p.Axe = -60; p.Slide = 14; p.AxeFront = true; p.FY = -6; });
        yield return rear(14, -105); yield return rear(20, -120); yield return Fxd(rear(17, -124), (g, r) => Warn(g, r.AxeHead + new Pt(-3, -12), 4)); yield return Fxd(rear(21, -128), (g, r) => { Warn(g, r.AxeHead + new Pt(-3, -12), 5); Snort(g, r, 0); });
        yield return Fxd(rear(18, -128).With(p => p.Glow = 1), (g, r) => { Warn(g, r.AxeHead + new Pt(-3, -12), 7); Snort(g, r, 1); }); yield return Fxd(rear(22, -132).With(p => p.Glow = 1), (g, r) => Warn(g, r.AxeHead + new Pt(-3, -12), 7));
    }
    // 0.4 s in play; frames 0 to 2 cover the hit, then the fires die and he sinks into "recover".
    static IEnumerable<GoatPose> Hammer()
    {
        yield return Fxd(Mix(HammerUp, HammerDown, .55).With(p => { p.TwoHands = true; p.HNX = 28; p.HNY = -12; p.Axe = -40; p.Slide = 18; p.AxeFront = true; p.HipY = -36; p.FX = 16; p.FY = -4; }), (g, r) => Smear(g, new(82, 86), 70, 62, 0, -170, -16, 16));
        yield return Fxd(HammerDown.Clone2(), (g, r) => { Smear(g, new(84, 86), 71, 62, 0, -140, 50, 17); Sparks(g, new(132, 146), 14, 22, 3, true); });
        yield return Fxd(HammerDown.With(p => { p.HipY = -25; p.Lift = 6; }), (g, r) => { g.Smear(new(84, 86), 71, 62, 0, -80, 50, 9, Lava, Ember, Blood); for (int i = 0; i < 5; i++) Flame(g, 106 + i * 11, 151, 16 + i * 7 % 13, 5, i, false); Sparks(g, new(132, 140), 12, 34, 5, true); });
        yield return Fxd(HammerDown.With(p => { p.HipY = -25; p.Lift = 0; p.Drag = 1; }), (g, r) => { for (int i = 0; i < 5; i++) Flame(g, 104 + i * 12, 151, 11 + i * 5 % 9, 4, i + 2, false); Sparks(g, new(132, 130), 8, 40, 7, true); });
        yield return Fxd(HammerDown.With(p => { p.HipY = -25; p.Lift = 0; p.Drag = 0; p.HeadRot = 4; p.HeadY = 2; }), (g, r) => { for (int i = 0; i < 4; i++) Flame(g, 110 + i * 12, 151, 6 + i * 5 % 7, 3, i + 4, false); });
        yield return HammerDown.With(p => { p.HipY = -26; p.Lift = 0; p.Drag = 0; p.Face = GoatFace.Shut; p.Glow = .5; p.HeadRot = 8; }); yield return Mix(HammerDown, Bent, .5).With(p => { p.Lift = 0; p.Face = GoatFace.Shut; }); yield return Mix(HammerDown, Bent, .85).With(p => { p.Lift = 0; p.Face = GoatFace.Shut; });
    }

    // ---- steel tempest: hammer-thrower crouch, axe held out in front ----
    static readonly GoatPose Thrower = Stand.With(p => { p.HipX = -14; p.HipY = -25; p.Lean = -8; p.HeadRot = 6; p.NX = -28; p.FX = 10; p.TwoHands = true; p.AxeFront = true; p.FarSlide = 9; p.HNX = 29; p.HNY = 14; p.EN = 1; p.EF = 1; p.Axe = 2; p.Slide = -2; p.Glow = .6; p.Drag = -3; });
    static IEnumerable<GoatPose> TeleTempest()
    {
        yield return Mix(Stand, Thrower, .4).With(p => { p.TwoHands = true; p.AxeFront = true; p.HNX = 18; p.HNY = 20; p.Axe = 24; p.Slide = 6; p.HeadRot = 18; }); yield return Mix(Stand, Thrower, .8).With(p => { p.HNX = 26; p.HNY = 16; p.Axe = 8; });
        yield return Thrower.With(p => { p.Ear = 22; p.FY = -7; p.FR = -14; }); yield return Fxd(Thrower.With(p => { p.HipX = -15; p.Axe = -2; p.Glow = .8; }), (g, r) => { Warn(g, r.AxeHead + new Pt(12, -12), 4); Sparks(g, new(94, 151), 6, 12, 2, true); g.Smear(new(76, 142), 60, 8, 0, 200, 20, 3, Lava, Ember, Blood, true); });
        yield return Fxd(Thrower.With(p => { p.HipX = -16; p.Axe = 3; p.Glow = 1; p.Drag = -6; }), (g, r) => { Warn(g, r.AxeHead + new Pt(12, -12), 7); g.Smear(new(76, 142), 70, 9, 0, 260, 0, 4, Lava, Ember, Blood, true); });
        yield return Fxd(Thrower.With(p => { p.HipX = -17; p.Axe = -3; p.Glow = 1; p.Drag = -8; p.HeadRot = 0; }), (g, r) => { Warn(g, r.AxeHead + new Pt(12, -12), 7); g.Smear(new(76, 142), 72, 9, 0, 380, 120, 4, Lava, Ember, Blood, true); });
    }
    static IEnumerable<GoatPose> Tempest()
    {
        var spin = Stand.With(p => { p.HipX = 0; p.HipY = -33; p.Lean = 2; p.NX = -13; p.FX = 13; p.TwoHands = true; p.AxeFront = true; p.FarSlide = 8; p.HNX = 30; p.HNY = 10; p.Axe = 0; p.Slide = 12; p.Drag = 12; p.Lift = 7; p.Beard = -9; p.Face = GoatFace.Roar; p.Glow = 1; });
        // Stretched over 1.6 s with a hit every 0.4 s: four turns of six frames.
        for (int i = 0; i < 24; i++)
        {
            int q = i % 3, k = i % 6; double a = i * 120 + 30;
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
        yield return Stand.With(p => { p.HipY = -29; p.Lean = 20; p.HeadRot = 16; p.Glow = .5; p.Ear = -10; }); yield return Stand.With(p => { p.HipY = -27; p.Lean = 24; p.HeadRot = 24; p.HeadY = 3; p.Glow = .6; p.Beard = -5; });
        yield return Mix(Stand, Sky, .7).With(p => { p.Axe = -100; p.Slide = 20; });
        for (int i = 0; i < 7; i++) { int k = i; yield return Fxd(Sky.With(p => { p.Glow = k < 1 ? .8 : 1; p.HipY = -38 - k % 2; p.Beard = k % 2 == 0 ? 3 : -5; p.HeadRot += k % 2 * 6; p.Ear = k % 2 * 24; }), (g, r) => { Pyre(g, k, Math.Min(46, 14 + k * 8)); if (k > 1) Warn(g, r.AxeHead, k > 2 ? 7 : 4); }); }
    }
    // 13 frames over 1.1 s. The game carries him along the leap; he lands at 0.85 s = frame 10.
    static IEnumerable<GoatPose> Apocalypse()
    {
        var bound = Stand.With(p => { p.HipY = -36; p.Lean = 34; p.HeadRot = 16; p.NX = -26; p.NY = -3; p.NR = 50; p.FX = 18; p.FY = -20; p.FR = 10; p.HNX = -20; p.HNY = 10; p.Axe = 172; p.Slide = 24; p.HFX = 16; p.HFY = 10; p.Drag = 6; p.Lift = -6; p.Glow = 1; p.Beard = -6; p.Ear = 26; });
        var tuck = bound.With(p => { p.Lean = 20; p.HeadRot = 4; p.NX = -10; p.NY = -16; p.NR = 20; p.FX = 16; p.FY = -20; p.Lift = 0; p.Drag = 3; });
        var air = HammerUp.With(p => { p.NX = -18; p.NY = -9; p.NR = 40; p.FX = 12; p.FY = -16; p.FR = 25; p.HNX = 6; p.HNY = -24; p.Axe = -142; p.Slide = 14; p.Lift = 4; p.Glow = 1; p.Face = GoatFace.Roar; p.Ear = 20; });
        var pit = HammerDown.With(p => { p.HipX = 0; p.HipY = -21; p.Lean = 44; p.NX = -28; p.NR = 24; p.FX = 16; p.HNX = 22; p.HNY = 20; p.Axe = 34; p.Slide = 9; p.FarSlide = -8; p.HeadRot = -20; });
        yield return Fxd(bound.With(p => { p.Lean = 44; p.FY = -12; p.NY = 0; p.NX = -30; }), (g, r) => { Pyre(g, 0, 14); Sparks(g, new(56, 150), 12, 24, 2, true); });
        yield return bound; yield return bound.With(p => { p.Lean = 28; p.FY = -23; p.Beard = -3; }); yield return tuck; yield return tuck.With(p => { p.Lean = 12; p.HeadRot = 12; p.Beard = 3; });
        yield return Mix(tuck, air, .6).With(p => p.Axe = -100); yield return air; yield return air.With(p => { p.Lift = 6; p.Axe = -148; }); yield return air.With(p => { p.Lift = 9; p.Lean = -18; p.Axe = -150; });
        yield return Fxd(Mix(air, pit, .45).With(p => { p.TwoHands = true; p.HNX = 26; p.HNY = -14; p.Axe = -52; p.Slide = 18; p.AxeFront = true; p.Lift = 12; p.FY = -6; }), (g, r) => Smear(g, new(84, 84), 66, 64, 0, -170, -22, 16));
        void Wall(Fig g, int k, double h) { for (int i = 0; i < 13; i++) { double x = 8 + i * 12, e = 1 - Math.Abs(x - 88) / 160; Flame(g, x, 151, h * e * (.7 + (i * 31 + k * 17) % 40 / 80.0), 6, i * 2 + k); } }
        yield return Fxd(pit.With(p => p.Lift = 12), (g, r) => { Wall(g, 3, 40); Smear(g, new(88, 84), 66, 64, 0, -110, 52, 13); Sparks(g, new(104, 146), 16, 34, 1, true); });
        yield return Fxd(pit.With(p => p.Lift = 6), (g, r) => { Wall(g, 0, 86); Sparks(g, new(100, 120), 16, 56, 4, true); }); yield return Fxd(pit.Clone2(), (g, r) => { Wall(g, 1, 70); Sparks(g, new(100, 110), 14, 62, 6, true); });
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
        yield return Mix(Stand, Guitar, .5).With(p => { p.TwoHands = true; p.AxeFront = true; p.HNX = 10; p.HNY = 24; p.Axe = 160; p.Slide = 30; p.FarSlide = -26; p.HeadRot = 14; });
        // strumming hand thrown to the sky while the guitar hangs from the fretting hand
        GoatPose up(double y, double glow, double nod) => Guitar.With(p => { p.HipY = -33; p.Lean = -12; p.HeadRot = -14 + nod; p.NearFree = true; p.HNX = -19; p.HNY = y; p.EN = 1; p.Glow = glow; p.NX = -25; p.FX = 20; p.Ear = nod * 2; p.Beard = -nod * .5; });
        yield return up(-8, .5, 8); yield return up(-25, .6, 0); yield return Fxd(up(-27, .8, 10), (g, r) => Warn(g, r.HaN + new Pt(0, -8), 4));
        for (int i = 0; i < 3; i++) { int k = i; yield return Fxd(up(-28, 1, k % 2 * 12), (g, r) => { Warn(g, r.HaN + new Pt(0, -8), 7); for (int j = 0; j < 4; j++) Flame(g, 40 + j * 24, 151, 10 + k * 5, 4, j + k); }); }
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
    // Spent: two heavy breaths, then a grumpy butt at nothing and a shake.
    static IEnumerable<GoatPose> Recover()
    {
        double[] b = { 0, .7, 1, .3, -.6, -1, 1.6, 1.2, .2, 0 }, sh = { 0, 0, 0, 0, 0, 0, 0, 0, -1, 1 };
        for (int i = 0; i < 10; i++) { int k = i; double v = b[k], s = sh[k]; yield return Fxd(Bent.With(p => { p.HipY += v * 1.5; p.Lean += v * 4; p.HeadY += v * 2.5; p.HeadX = k is 6 or 7 ? 6 : s * 2.5; p.HeadRot += v * 7 + s * 10; p.Beard = k is 6 ? -9 : k is 7 ? 5 : -s * 8; p.Ear = k is 6 or 7 ? 28 : s * 24; p.Drag = v; }), (g, r) => { if (k is 1 or 2 or 3) Snort(g, r, k - 1); }); }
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
    // Curls in, shakes his head, then rears up bleating with the front hoof pawing the air, and stamps the fire out of the floor.
    static IEnumerable<GoatPose> Phase()
    {
        var curl = Stand.With(p => { p.HipY = -27; p.Lean = 32; p.HeadRot = 28; p.HeadY = 5; p.HFX = -2; p.HFY = 22; p.EF = 1; p.HNX = -12; p.HNY = 24; p.Slide = 20; p.NX = -22; p.FX = 16; p.Glow = .1; });
        var rear = Sky.With(p => { p.HNX = -20; p.HNY = 2; p.Axe = 206; p.Slide = 27; p.HFX = 26; p.HFY = -10; p.HipX = 1; p.Slide = 30; p.HipY = -38; p.Lean = -22; p.HeadRot = -14; p.NX = -12; p.FX = 24; p.FY = -20; p.FR = -20; p.Glow = 1; });
        var stamp = Sky.With(p => { p.HNX = -20; p.HNY = 2; p.Axe = 206; p.Slide = 27; p.HFX = 28; p.HFY = -6; p.Lean = 14; p.HeadRot = 4; p.HipY = -29; p.NX = -25; p.FX = 22; p.Glow = 1; });
        yield return curl; yield return Fxd(curl.With(p => { p.Glow = .4; p.HeadRot = 14; p.HeadX = -3; p.Ear = 26; p.Beard = 7; }), (g, r) => Pyre(g, 0, 8)); yield return Fxd(curl.With(p => { p.Glow = .7; p.HeadRot = 36; p.HeadX = 3; p.Ear = -20; p.Beard = -7; }), (g, r) => Pyre(g, 1, 14)); yield return Fxd(curl.With(p => { p.Glow = 1; p.HipY = -23; }), (g, r) => Pyre(g, 2, 20));
        yield return Fxd(Mix(curl, rear, .6).With(p => p.Glow = 1), (g, r) => Pyre(g, 3, 24));
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(rear.With(p => { p.FY = k % 2 == 0 ? -22 : -14; p.FX += k % 2 * 5; p.Beard = k % 2 == 0 ? -7 : 6; p.HeadRot += k % 2 * 9; p.Ear = k % 2 * 34; p.Lift = 4; }), (g, r) => { Pyre(g, k, 30 + k * 4); Sparks(g, r.Mouth + new Pt(6, 0), 5, 14 + k * 3, k); }); }
        for (int i = 0; i < 3; i++) { int k = i; yield return Fxd(stamp.With(p => { p.Lift = 9 - k * 4; p.Beard = k * 4 - 6; p.HipX = k % 2; }), (g, r) => { Pyre(g, k + 5, 78 - k * 20); Sparks(g, new(98, 130), 14, 44 + k * 8, k, true); }); }
        yield return Fxd(Mix(stamp, Stand, .6).With(p => { p.Face = GoatFace.Shut; p.Glow = 1; p.FarOpen = false; }), (g, r) => Pyre(g, 5, 14));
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
