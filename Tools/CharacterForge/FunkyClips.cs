using ForgeCore;
using static CharacterForge.FunkyPose;
namespace CharacterForge;

public static class FunkyClips
{
    static readonly Rgba White = Rgba.Hex("FFF8E6"), Mag = CorePalette.Magenta, Wine = Rgba.Hex("7A1553"), Plum = CorePalette.Plum, Gold = CorePalette.Gold, Rust = Rgba.Hex("B0621F");
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Cos(double t) => Math.Cos(t * Math.PI * 2);

    static readonly FunkyPose Stand = new();
    static readonly FunkyPose Ready = new() { Drawn = true, FarHandOnHilt = false, TwoHands = true, HipY = -20, Lean = 6, NX = -12, FX = 11, HNX = 11, HNY = 7, EN = 1, Sword = -28, HFX = -3, HFY = 12, EF = 1, Drag = 0 };

    static FunkyPose Fxd(FunkyPose p, Action<Fig, FunkyRig> after, Action<Fig, FunkyRig> before = null) { p.After = after; p.Before = before; return p; }

    public static IEnumerable<Clip> All()
    {
        yield return Make("idle", 10, true, Idle()); yield return Make("run", 14, true, Run());
        yield return Make("jump", 12, false, Jump()); yield return Make("fall", 10, true, Fall()); yield return Make("land", 14, false, Land());
        yield return Make("dodge", 16, false, Dodge()); yield return Make("hurt", 12, false, Hurt()); yield return Make("death", 10, false, Death());
        yield return Make("heal", 10, false, Heal());
        yield return Make("quick_draw", 18, false, QuickDraw()); yield return Make("rake", 16, false, Rake()); yield return Make("banana_boogie", 14, false, Boogie());
        yield return Make("cyclone", 16, false, Cyclone()); yield return Make("execution", 14, false, Execution()); yield return Make("victory", 10, true, Victory());
    }
    static Clip Make(string n, int fps, bool loop, IEnumerable<FunkyPose> p) => new(n, fps, loop, p.ToArray().AsParallel().AsOrdered().Select(FunkyRig.Draw).ToList());

    // Two bounces and one hip sway per loop; tail and hems arrive late.
    static IEnumerable<FunkyPose> Idle()
    {
        for (int i = 0; i < 8; i++)
        {
            double t = i / 8.0, bob = (1 - Cos(t * 2)) * .5, lag = (1 - Cos(t * 2 - .18)) * .5;
            yield return Stand.With(p =>
            {
                p.HipY += bob * 2; p.HipX += Sin(t) * 1.2; p.HeadY = lag * 1.2; p.HeadX = Sin(t - .1) * 1.2; p.Lean += Sin(t) * 2;
                p.HNX += Sin(t - .15) * 2; p.HNY -= lag; p.Drag = Sin(t - .2) * 1.6; p.Lift = -lag * 1.2 + .6;
                p.TailX = Sin(t - .25) * 3; p.TailY = lag * 2; p.TailCurl = Cos(t - .1) * 3; p.Saya += Sin(t - .1) * 2;
            });
        }
    }

    static IEnumerable<FunkyPose> Run()
    {
        (double x, double y, double r) Foot(double f)
        {
            f = (f % 1 + 1) % 1; if (f < .45) return (13 - 27 * f / .45, 0, f < .06 ? -12 : f > .36 ? 22 : 0);
            double s = (f - .45) / .55; return (-14 + 28 * s, -Math.Sin(s * Math.PI) * 9 - 2 * (1 - s), 55 * (1 - s) * (1 - s) - 16 * s);
        }
        for (int i = 0; i < 8; i++)
        {
            double t = i / 8.0; var n = Foot(t); var f = Foot(t + .5);
            yield return Stand.With(p =>
            {
                p.HipX = 1; p.HipY = -20 - Math.Abs(Sin(t + .1)) * 3; p.Lean = 17 + Sin(t * 2) * 1.5; p.HeadX = 1.5; p.HeadY = Cos(t * 2) * .8; p.HeadRot = -6;
                (p.NX, p.NY, p.NR) = n; (p.FX, p.FY, p.FR) = f;
                p.HNX = -Cos(t) * 11; p.HNY = 9 - Math.Abs(Cos(t)) * 3; p.EN = 1;
                p.Drag = 6 + Sin(t * 2) * 1.5; p.Lift = 3 + Cos(t * 2) * 1.5; p.Saya = 10 + Sin(t * 2) * 4; p.Tail = -28 + Sin(t * 2) * 5; p.TailY = Cos(t * 2) * 3; p.TailCurl = Sin(t) * 3;
            });
        }
    }

    static readonly FunkyPose Rise = Stand.With(p => { p.HipY = -26; p.Lean = 6; p.NX = -9; p.NY = -4; p.NR = 40; p.FX = 8; p.FY = -13; p.FR = 8; p.HNX = -10; p.HNY = 6; p.Drag = 1; p.Lift = -4; p.Tail = 22; p.TailY = 7; p.HeadY = -1; p.Saya = 34; });
    static readonly FunkyPose Drop = Stand.With(p => { p.HipY = -25; p.Lean = 2; p.NX = -11; p.NY = -9; p.NR = 26; p.FX = 8; p.FY = -4; p.FR = 14; p.HNX = -10; p.HNY = -5; p.EN = 1; p.Drag = 1; p.Lift = 9; p.Tail = -4; p.TailY = -8; p.Saya = 4; p.HeadY = 1; });
    static readonly FunkyPose Squat = Stand.With(p => { p.HipY = -12; p.HipX = -2; p.Lean = 20; p.NX = -12; p.FX = 10; p.HNX = -9; p.HNY = 9; p.Drag = 0; p.Lift = -2; p.HeadY = 1; p.Tail = -8; p.TailY = 5; p.Saya = 8; });

    static IEnumerable<FunkyPose> Jump()
    {
        yield return Stand.With(p => { p.HipY = -27; p.Lean = 10; p.NX = -10; p.NR = 40; p.NY = -2; p.FX = 3; p.FY = -7; p.FR = 25; p.HNX = 6; p.HNY = -9; p.EN = -1; p.Lift = -6; p.Drag = 2; p.Tail = 30; p.TailY = 10; p.HeadY = -2; p.Saya = 42; p.Face = 1; });
        yield return Rise.With(p => { p.HNX = -4; p.HNY = 11; p.Face = 1; });
        yield return Rise;
        yield return Rise.With(p => { p.Lift = -2; p.TailY = 4; p.Drag = 2; p.HNX = -11; p.HNY = 4; });
    }
    static IEnumerable<FunkyPose> Fall()
    {
        for (int i = 0; i < 4; i++) { double t = i / 4.0; yield return Drop.With(p => { p.Lift += Sin(t) * 2; p.Drag += Cos(t) * 2; p.TailX = Sin(t) * 3; p.TailCurl = Cos(t) * 3; p.HNY += Sin(t) * 1.5; p.HeadX = Cos(t) * .6; }); }
    }
    static IEnumerable<FunkyPose> Land()
    {
        yield return Squat.With(p => { p.HipY = -11; p.Lift = 6; p.TailY = -5; });
        yield return Squat.With(p => p.Lift = -3);
        yield return Mix(Squat, Stand, .55).With(p => p.Lift = -1);
        yield return Stand.With(p => { p.HipY = -23; p.Lift = 1; });
    }

    static IEnumerable<FunkyPose> Dodge()
    {
        var low = Stand.With(p => { p.HipY = -11; p.HipX = 1; p.Lean = 38; p.NX = -17; p.NR = 24; p.FX = 16; p.FR = 0; p.HNX = -12; p.HNY = 2; p.Drag = 9; p.Lift = 5; p.HeadRot = -12; p.HeadY = 2; p.HeadX = 1; p.Tail = -42; p.TailY = 5; p.Saya = -12; });
        Action<Fig, FunkyRig> streak(int k, Fig ghost) => (g, r) => { if (ghost != null) { g.Ghost(ghost, -6 - k, 0, Rgba.Hex("1F5A57"), 2); g.Ghost(ghost, -10 - k, 0, Wine, 3); } };
        yield return Squat.With(p => { p.Lean = 8; p.HipX = -5; p.HipY = -14; p.Drag = -3; });
        var gh = FunkyRig.Draw(low);
        yield return Fxd(low.With(p => { p.HipX = 2; p.FY = -2; p.FR = -14; }), streak(2, gh));
        yield return Fxd(low.With(p => { p.FX = 17; p.HipX = 1; p.Drag = 11; }), streak(4, gh));
        yield return Fxd(low.With(p => { p.Drag = 10; p.Lift = 6; p.TailY = 2; }), streak(1, gh));
        yield return low.With(p => { p.Drag = 5; p.Lift = 1; p.Lean = 32; p.HipY = -12; });
        yield return Mix(low, Stand, .5).With(p => { p.Drag = -3; p.Lift = 0; });
        yield return Mix(low, Stand, .85).With(p => { p.Drag = -2; p.Lift = 0; });
    }

    static IEnumerable<FunkyPose> Hurt()
    {
        var hit = Stand.With(p => { p.Face = 3; p.FarHandOnHilt = false; p.HipX = -4; p.HipY = -19; p.Lean = -20; p.HeadRot = -14; p.HeadX = -2; p.NX = -14; p.FX = 8; p.FR = -14; p.FY = -1; p.HNX = 9; p.HNY = 5; p.EN = 1; p.HFX = 11; p.HFY = 2; p.Drag = -7; p.Lift = 3; p.Tail = 34; p.TailY = 6; });
        yield return hit; yield return hit.With(p => { p.HipX = -5; p.Lean = -23; p.Drag = -4; p.HNY = 8; });
        yield return Mix(hit, Stand, .4).With(p => p.Face = 3); yield return Mix(hit, Stand, .8);
    }

    static IEnumerable<FunkyPose> Death()
    {
        var hit = Stand.With(p => { p.Face = 3; p.FarHandOnHilt = false; p.HipX = -4; p.HipY = -20; p.Lean = -26; p.HeadRot = -20; p.HeadX = -2; p.NX = -13; p.FX = 6; p.FR = -20; p.FY = -3; p.HNX = 8; p.HNY = -6; p.EN = 1; p.HFX = 12; p.HFY = -2; p.Drag = -8; p.Lift = 4; p.Tail = 30; });
        var knees = Stand.With(p => { p.Face = 3; p.FarHandOnHilt = false; p.HipX = 0; p.HipY = -12; p.Lean = 12; p.HeadRot = 12; p.HeadY = 2; p.NX = -13; p.NR = 40; p.FX = -4; p.FR = 40; p.HNX = 1; p.HNY = 15; p.HFX = 4; p.HFY = 14; p.Tail = -34; p.TailY = 12; p.Lift = -3; p.Saya = -4; });
        var prone = Stand.With(p => { p.Face = 3; p.FarHandOnHilt = false; p.HipX = -14; p.HipY = -7; p.Lean = 84; p.HeadRot = 45; p.HeadX = 0; p.HeadY = -5; p.NX = -34; p.NR = 70; p.NY = -1; p.FX = -31; p.FR = 70; p.FY = -1; p.HNX = 3; p.HNY = 7; p.EN = -1; p.HFX = 15; p.HFY = 6; p.Tail = -62; p.TailY = 12; p.Drag = 3; p.Lift = -2; p.Saya = 38; });
        yield return hit; yield return hit.With(p => { p.HipX = -6; p.Lean = -30; p.HNY = -2; p.HFY = 3; });
        yield return Mix(hit, knees, .6).With(p => p.Lift = 6); yield return knees.With(p => { p.HipY = -11; p.Lift = 4; p.HeadY = 3; });
        yield return knees; yield return knees.With(p => { p.Lean = 16; p.HeadRot = 18; }); yield return knees.With(p => { p.Lean = 24; p.HeadRot = 20; });
        yield return Mix(knees, prone, .55).With(p => p.Lift = 5); yield return prone.With(p => { p.HipY = -8; p.Lift = 3; p.TailY = 4; }); yield return prone;
    }

    static IEnumerable<FunkyPose> Heal()
    {
        void Flask(Fig g, FunkyRig r, double deg)
        {
            var s = new Stamp(new Pt(4, 1), new() { ['k'] = FunkyLook.Ink, ['g'] = Gold, ['G'] = Rgba.Hex("FFD873"), ['o'] = Rust, ['r'] = Mag, ['w'] = White, ['t'] = CorePalette.BrightTeal },
                "..kkkk...", "..krrk...", "...kgk...", "..kGgok..", "..kggok..", "...krk...", "..kGgok..", ".kGwggok.", ".kGgtgok.", ".kggggok.", "..kooork.", "...kkkk..");
            var (c, pv) = s.Turned(deg); g.C.Blit(c, (int)(r.HaN.X - pv.X), (int)(r.HaN.Y - pv.Y));
        }
        var hold = Stand.With(p => { p.HNX = 13; p.HNY = 4; p.EN = 1; p.Lean = 0; p.Face = 1; });
        var drink = Stand.With(p => { p.HNX = 15; p.HNY = -8; p.EN = 1; p.Lean = -14; p.HeadRot = -24; p.HeadY = 0; p.HeadX = -1; p.Drag = 2; p.TailX = -3; p.TailCurl = 5; });
        void Spark(Fig g, int k) { var rnd = new[] { (-15, -20), (17, -34), (-19, -44), (20, -12), (-9, -62), (12, -60) }; for (int i = 0; i < 6; i++) if ((i + k) % 3 != 0) g.Glint(new(48 + rnd[i].Item1, 88 + rnd[i].Item2 - k * 2), (i + k) % 3 == 1 ? 1 : 2, White, i % 2 == 0 ? Gold : CorePalette.BrightTeal); }
        yield return Stand.With(p => { p.HNX = -5; p.HNY = 11; p.Lean = 2; });
        yield return Fxd(hold.Clone(), (g, r) => Flask(g, r, 0));
        yield return Fxd(Mix(hold, drink, .6), (g, r) => Flask(g, r, -60));
        for (int i = 0; i < 3; i++) { int k = i; yield return Fxd(drink.With(p => { p.HipY += k % 2; p.TailX += k * 2; }), (g, r) => { Flask(g, r, -125 - k * 6); Spark(g, k); }); }
        yield return Fxd(hold.With(p => { p.HNX = 12; p.HNY = 6; }), (g, r) => { Flask(g, r, 20); Spark(g, 3); });
        yield return Stand.With(p => { p.Face = 1; p.HipY = -23; });
    }

    static IEnumerable<FunkyPose> QuickDraw()
    {
        var coil = Stand.With(p => { p.HipY = -17; p.HipX = -4; p.Lean = 16; p.NX = -13; p.FX = 9; p.HNX = 13; p.HNY = 7; p.EN = 1; p.Saya = 6; p.Drag = -2; p.HeadX = 1; p.TailCurl = 4; });
        var cut = Ready.With(p => { p.HipX = 1; p.HipY = -18; p.Lean = 14; p.TwoHands = false; p.NX = -16; p.NR = 18; p.FX = 13; p.HNX = 14; p.HNY = 0; p.EN = 1; p.Sword = -16; p.HFX = -9; p.HFY = 8; p.Drag = 6; p.Lift = 3; p.Tail = -18; p.Saya = 2; p.Face = 1; });
        yield return coil; yield return coil.With(p => { p.HipX = -5; p.HipY = -16; p.Lean = 20; });
        yield return Fxd(cut.With(p => { p.HipX = 3; p.Drag = 9; }), (g, r) => g.Smear(new(49, 55), 45, 13, -14, 165, -12, 9, White, Mag, Wine));
        yield return Fxd(cut.Clone(), (g, r) => g.Smear(new(49, 55), 45, 13, -14, 70, -10, 4, Rgba.Hex("FF7DB0"), Mag, Wine));
        yield return cut.With(p => { p.HNX = 13; p.HNY = -1; p.Sword = -22; p.Drag = 2; p.Lift = 1; });
        yield return Mix(cut, Ready, .5); yield return Ready;
    }

    static IEnumerable<FunkyPose> Rake()
    {
        var up = Ready.With(p => { p.TwoHands = false; p.HipX = -4; p.HipY = -21; p.Lean = -8; p.HNX = -2; p.HNY = -14; p.EN = -1; p.Sword = -140; p.SwordFront = false; p.HFX = 8; p.HFY = 6; p.TailX = 3; p.Drag = -2; });
        var down = Ready.With(p => { p.TwoHands = false; p.HipX = 4; p.HipY = -17; p.Lean = 22; p.NX = -14; p.FX = 13; p.HNX = 14; p.HNY = 11; p.Sword = 42; p.HFX = -10; p.HFY = 5; p.Drag = 6; p.Lift = 3; p.Tail = -14; });
        var low = Ready.With(p => { p.TwoHands = false; p.HipX = 1; p.HipY = -16; p.Lean = 20; p.HNX = 1; p.HNY = 15; p.Sword = 128; p.HFX = 9; p.HFY = 4; p.Drag = -3; });
        var rise = Ready.With(p => { p.TwoHands = false; p.HipX = 5; p.HipY = -22; p.Lean = -4; p.NX = -13; p.NR = 14; p.FX = 13; p.HNX = 12; p.HNY = -10; p.EN = 1; p.Sword = -52; p.HFX = -8; p.HFY = 9; p.Drag = 4; p.Lift = -5; p.Tail = 14; p.Face = 1; });
        Pt a0 = new(56, 21), a1 = new(91, 73), b0 = new(55, 80), b1 = new(92, 23);
        yield return up; yield return up.With(p => { p.HipX = -5; p.Lean = -11; p.Sword = -150; });
        yield return Fxd(down.Clone(), (g, r) => { g.Smear(new(53, 52), 41, 38, 0, -115, 44, 9, White, Mag, Wine); });
        yield return Fxd(down.With(p => { p.Drag = 3; p.Lift = 1; }), (g, r) => g.Cut(a0, a1, 1.6, Mag, Wine, Plum));
        yield return Fxd(low.Clone(), (g, r) => g.Cut(a0, a1, .9, Wine, Plum, Plum));
        yield return Fxd(rise.Clone(), (g, r) => { g.Cut(a0, a1, 2.6, White, Mag, Wine); g.Cut(b0, b1, 4, White, Mag, Wine); });
        yield return Fxd(rise.With(p => { p.Drag = 1; p.Lift = -1; }), (g, r) => { g.Cut(a0, a1, 1.4, Mag, Wine, Plum); g.Cut(b0, b1, 2.2, Rgba.Hex("FF7DB0"), Mag, Wine); });
        yield return Mix(rise, Ready, .55); yield return Ready;
    }

    static IEnumerable<FunkyPose> Boogie()
    {
        var crouch = Ready.With(p => { p.HipY = -13; p.HipX = -3; p.Lean = 18; p.HNX = 2; p.HNY = 13; p.Sword = 150; p.HFX = -6; p.HFY = 10; p.Drag = 0; p.TailY = 5; });
        var air = Ready.With(p => { p.OffY = -13; p.HipY = -23; p.HipX = -2; p.Lean = -14; p.NX = -10; p.NY = -9; p.NR = 40; p.FX = 8; p.FY = -13; p.FR = 0; p.HNX = 2; p.HNY = -13; p.EN = -1; p.Sword = -165; p.SwordFront = false; p.TwoHands = true; p.EF = -1; p.Lift = -4; p.Tail = 26; p.TailY = 8; p.Face = 2; });
        var slam = Ready.With(p => { p.HipY = -13; p.HipX = 3; p.Lean = 32; p.NX = -16; p.NR = 20; p.FX = 15; p.HNX = 14; p.HNY = 10; p.Sword = 30; p.TwoHands = true; p.Drag = 3; p.Lift = 10; p.Tail = -30; p.TailY = -6; p.HeadY = 2; p.Face = 2; });
        yield return crouch;
        yield return Mix(crouch, air, .6).With(p => { p.OffY = -9; p.Drag = 2; p.Sword = -100; });
        yield return air; yield return air.With(p => { p.OffY = -15; p.Lean = -19; p.Lift = 0; p.Sword = -178; });
        yield return Fxd(slam.With(p => { p.OffY = -3; p.HipY = -17; }), (g, r) => g.Smear(new(49, 48), 44, 39, 0, -165, 50, 14, White, Gold, Rust));
        yield return Fxd(slam.Clone(), (g, r) => { g.Smear(new(49, 48), 44, 38, 0, -60, 48, 6, Rgba.Hex("FFD873"), CorePalette.Orange, Wine); g.Glint(new(86, 80), 4, White, Gold); });
        yield return slam.With(p => { p.Lift = 2; p.HipY = -12; }); yield return slam.With(p => { p.Lift = 0; p.Face = 0; });
        yield return Mix(slam, Ready, .6); yield return Ready;
    }

    static IEnumerable<FunkyPose> Cyclone()
    {
        var wind = Ready.With(p => { p.TwoHands = false; p.OffX = 3; p.HipY = -17; p.HipX = -2; p.Lean = 4; p.HNX = -13; p.HNY = 3; p.EN = 1; p.Sword = 172; p.HFX = 10; p.HFY = 6; p.Drag = -4; p.HeadX = 1; });
        var spin = Ready.With(p => { p.TwoHands = false; p.HipX = 0; p.HipY = -20; p.Lean = 0; p.NX = -7; p.NR = 20; p.FX = 7; p.HNX = 15; p.HNY = 4; p.Sword = 4; p.HFX = 14; p.HFY = 0; p.Drag = 8; p.Lift = 8; p.Tail = -34; p.TailY = 4; p.Face = 1; });
        yield return wind;
        for (int i = 0; i < 6; i++)
        {
            int q = i % 3; double a = i * 120 + 40; int k = i;
            yield return Fxd(spin.With(p => { p.Back = q == 1; p.Flip = q != 0; p.OffY = i is 2 or 3 ? -3 : 0; p.Drag = q == 1 ? -5 : 8; p.Lift = 7 + i % 2 * 2; if (q == 1) { p.HNX = -12; p.HNY = 5; p.Sword = 178; p.EN = 1; } }),
                (g, r) => { double y = 57 + r.Hip.Y - 68; bool fl = q != 0; double s = fl ? 180 - a : a; int d = fl ? 1 : -1;
                    g.Smear(new(48, y), 46, 12, -5 * -d, s + d * 200, s, 8, White, Mag, Wine, true); Front(g, new(48, y), s, d);
                    g.Smear(new(48, y - 15), 27, 6, 0, s + 100, s + 100 - d * 150, 3, Rgba.Hex("FF7DB0"), Gold, Rust, true); g.Smear(new(48, y + 17), 33, 7, 0, s + 230, s + 230 - d * 150, 3, Rgba.Hex("FF7DB0"), Gold, Rust, true); });
        }
        yield return Ready.With(p => { p.HipY = -16; p.Lean = 12; p.HNX = 14; p.HNY = 6; p.Sword = 12; p.Drag = -5; p.Lift = 2; p.TailX = 6; }); yield return Ready;
    }
    // The near half of the ring passes in front of the body, the far half behind it.
    static void Front(Fig g, Pt c, double s, int d)
    {
        var o = new Fig(g.W, g.H); o.Smear(c, 46, 12, -5 * -d, s + d * 200, s, 5, White, Mag, Wine);
        for (int y = (int)c.Y + 3; y < g.H; y++) for (int x = 0; x < g.W; x++) if (o.C.Get(x, y).A > 0) g.C.Set(x, y, o.C.Get(x, y));
    }

    static IEnumerable<FunkyPose> Execution()
    {
        var iai = Stand.With(p => { p.HipY = -13; p.HipX = -3; p.Lean = 30; p.NX = -17; p.NR = 20; p.FX = 12; p.HNX = 14; p.HNY = 11; p.EN = 1; p.Saya = -4; p.HeadRot = 14; p.HeadY = 2; p.Drag = 0; p.Tail = -26; p.TailY = 6; p.TailCurl = -4; });
        var cut = Ready.With(p => { p.TwoHands = false; p.HipX = -1; p.HipY = -13; p.Lean = 26; p.NX = -22; p.NR = 24; p.FX = 13; p.HNX = 14; p.HNY = 3; p.Sword = -4; p.HFX = -11; p.HFY = 3; p.Drag = 12; p.Lift = 7; p.Tail = -44; p.HeadRot = 0; });
        var sheathe = Stand.With(p => { p.HipY = -17; p.HipX = 0; p.Lean = 4; p.NX = -13; p.FX = 12; p.HNX = 14; p.HNY = 6; p.Saya = 14; p.HeadRot = 10; p.HeadY = 1; });
        yield return iai.With(p => { p.HipY = -15; p.Lean = 24; }); yield return iai;
        yield return Fxd(iai.With(p => p.Drag = 1), (g, r) => g.Glint(r.HaN + new Pt(3, -3), 2, White, Gold)); yield return Fxd(iai.With(p => p.Drag = 2), (g, r) => g.Glint(r.HaN + new Pt(3, -3), 5, White, Gold));
        yield return Fxd(cut.Clone(), (g, r) => { var s = g.C.Silhouette(FunkyLook.Ink); Array.Copy(s.Px, g.C.Px, s.Px.Length); g.Rim(_ => Mag, -1, -1); g.Rim(_ => White, 1, 0); g.Cut(new(2, 69), new(93, 63), 4.5, White, Rgba.Hex("FF7DB0"), Mag); });
        yield return Fxd(cut.With(p => { p.Drag = 8; p.Lift = 3; }), (g, r) => g.Cut(new(2, 69), new(93, 63), 1.6, White, Mag, Wine));
        yield return Fxd(cut.With(p => { p.Drag = 3; p.Lift = 0; }), (g, r) => g.Cut(new(14, 68), new(93, 63), .7, Mag, Wine, Wine));
        yield return cut.With(p => { p.Drag = 0; p.Lift = 0; p.HNY = 5; p.Sword = 10; });
        yield return Mix(cut, sheathe, .6).With(p => { p.Drawn = true; p.TwoHands = false; p.HNX = 16; p.HNY = 5; p.Sword = 172; p.Blade = .5; });
        yield return Fxd(sheathe.Clone(), (g, r) => { g.Glint(r.HaN + new Pt(2, -2), 5, White, Gold); });
        yield return sheathe.With(p => { p.HipY = -18; p.Face = 1; }); yield return Mix(sheathe, Stand, .6);
    }

    // Disco point: one arm to the sky, one hip out, on the beat.
    static IEnumerable<FunkyPose> Victory()
    {
        var up = Stand.With(p => { p.Point = true; p.Face = 1; p.HipX = 4; p.HipY = -21; p.Lean = -12; p.NX = -11; p.FX = 10; p.HNX = -11; p.HNY = -13; p.EN = -1; p.HeadX = 2; p.Drag = -3; p.Tail = -22; p.TailY = 4; p.TailCurl = 4; });
        var down = Stand.With(p => { p.Point = true; p.Face = 1; p.HipX = -4; p.HipY = -18; p.Lean = 12; p.NX = -11; p.FX = 10; p.HNX = 12; p.HNY = 11; p.EN = 1; p.HeadX = 1; p.Drag = 3; p.Tail = -4; p.TailCurl = -3; });
        foreach (double t in new[] { 0, 0, .15, .6, 1, 1, .85, .4 }) yield return Mix(up, down, t).With(p => { if (t is 0 or 1) p.HipY += 0; p.HeadY = t is 0 or 1 ? 0 : 1; });
    }
}
