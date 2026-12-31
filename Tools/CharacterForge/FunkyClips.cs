using ForgeCore;
using static CharacterForge.FunkyPose;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Funky moves like a monkey who learned the sword by stealing it: darts, dead stops, and a tail that does half the work.
/// Frame counts of the attacks are chosen so the swing frame starts on the hit window in StartingMoves.cs.
/// </summary>
public static partial class FunkyClips
{
    static readonly Rgba White = Rgba.Hex("FFF8E6"), Mag = CorePalette.Magenta, Pink = Rgba.Hex("FF7DB0"), Wine = Rgba.Hex("7A1530"), Plum = Rgba.Hex("4A1420"), Gold = CorePalette.Gold, Rust = Rgba.Hex("B0621F");
    const int CX = FunkyRig.CX, G = FunkyRig.Ground;
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Cos(double t) => Math.Cos(t * Math.PI * 2);
    static Pt At(double x, double up) => new(CX + x, G - up);

    static readonly FunkyPose Stand = new();
    static readonly FunkyPose Ready = new() { Drawn = true, FarHandOnHilt = false, HipY = -24, HipX = -4, Lean = 20, NX = -15, FX = 12, HNX = 15, HNY = 12, Sword = -34, HFX = -11, HFY = 9, EF = 1, Tail = 178, Bend = 70, Curl = 170, HeadRot = -6 };

    static FunkyPose Fx(FunkyPose p, Action<Fig, FunkyRig> after, Action<Fig, FunkyRig> before = null) { p.After = after; p.Before = before; return p; }
    /// <summary>Feet placed from the hip, for poses that leave the ground.</summary>
    static void Legs(FunkyPose p, double nx, double ny, double fx, double fy, double nr = 30, double fr = 30) { p.NX = p.HipX + nx; p.NY = p.HipY + ny + 3.5; p.FX = p.HipX + fx; p.FY = p.HipY + fy + 3.5; p.NR = nr; p.FR = fr; }
    /// <summary>Turns the figure around the middle of the body instead of the hip.</summary>
    static FunkyPose Spin(FunkyPose a, double roll, double x = 0, double up = 0) => a.With(p => { Pt c = new(3, -9), o = c - c.Rotate(roll); p.Roll = roll; p.OffX += o.X + x; p.OffY += o.Y - up; });
    static readonly FunkyPose Tuck = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = 0; p.HipY = -16; p.Lean = 38; p.HeadRot = 14; p.FootTop = true; Legs(p, 9, 11, 14, 10, 25, 25); p.HNX = 14; p.HNY = 13; p.HFX = 14; p.HFY = 12; p.Tail = 190; p.Bend = 120; p.Curl = 60; });

    public static IEnumerable<Clip> All(FunkyLook look)
    {
        Clip Make(string n, int fps, bool loop, IEnumerable<FunkyPose> p) => Render(look, n, fps, loop, p);
        yield return Make("idle", 10, true, Idle()); yield return Make("idle_fidget", 12, false, Fidget()); yield return Make("run", 16, true, Run()); yield return Make("look_up", 8, true, LookUp());
        yield return Make("jump", 20, false, Jump()); yield return Make("air_jump", 17, false, AirJump()); yield return Make("fall", 12, true, Fall()); yield return Make("land", 16, false, Land());
        yield return Make("dodge", 20, false, Dodge()); yield return Make("hurt", 12, false, Hurt()); yield return Make("death", 11, false, Death());
        yield return Make("heal", 12, false, Heal());
        yield return Make("quick_draw", 28, false, QuickDraw()); yield return Make("rake", 21, false, Rake()); yield return Make("banana_boogie", 20, false, Boogie());
        yield return Make("cyclone", 25, false, Cyclone()); yield return Make("execution", 17, false, Execution()); yield return Make("victory", 11, false, Victory());
        foreach (var c in Metal(look)) yield return c; foreach (var c in Synth(look)) yield return c; foreach (var c in Grunge(look)) yield return c; foreach (var c in Bass(look)) yield return c; foreach (var c in Rap(look)) yield return c; foreach (var c in Riot(look)) yield return c; foreach (var c in Walls(look)) yield return c; foreach (var c in Emo(look)) yield return c; foreach (var c in Pop(look)) yield return c; foreach (var c in Mantis(look)) yield return c; foreach (var c in Drawn(look)) yield return c;
    }
    /// <summary>To look at a few clips quickly: the others get no pictures.</summary>
    public static Func<string, bool> Only;
    static Clip Render(FunkyLook look, string n, int fps, bool loop, IEnumerable<FunkyPose> p) => Only != null && !Only(n) ? new(n, fps, loop, new()) : new(n, fps, loop, p.ToArray().AsParallel().AsOrdered().Select(q => { var f = FunkyRig.Draw(q, look); if (f.Swords.Count > 0) { var bare = FunkyRig.Draw(q, look, true); FunkyKatanas.Mark(f, bare); if (f.Swords[^1].Grown > 0) FunkyKatanas.Wipe(f, bare); } return f; }).ToList());

    // Uneven on purpose: sink, hold, sudden look, hold, sway back. Feet never move.
    /// <summary>In front of the big wheel in the Shrine: head back, one hand keeps the hat on, the tail thinks about it. Once a round he shifts his weight and pushes the brim up.</summary>
    static IEnumerable<FunkyPose> LookUp()
    {
        for (int i = 0; i < 16; i++)
        {
            double t = i / 16.0; int k = i; double push = k is 10 or 11 or 12 ? 1 : k is 9 or 13 ? .5 : 0;
            yield return Stand.With(p =>
            {
                p.FarHandOnHilt = false; p.HipX += Sin(t) * 1.5; p.HipY += .8 - Math.Cos(t * Math.PI * 4) * .8; p.Lean = -7; p.HeadX = -2; p.HeadRot = -20 - push * 5; p.Hat = -4 - push * 7; p.HatY = push * 1.5;
                p.HFX = 7.5 - push * 3; p.HFY = -19 - push * 5; p.EF = 1; p.HNX = -4 + Sin(t) * 1; p.HNY = 20; p.Face = k is > 8 and < 14 ? FunkyFace.Smirk : FunkyFace.Sly;
                p.Tail = 170 + Sin(t) * 9; p.Bend = 70 + Sin(t - .15) * 26; p.Curl = 130 + Sin(t - .3) * 55;
            });
        }
    }

    static IEnumerable<FunkyPose> Idle()
    {
        double[] sway = { 0, 1, 2, 2, 2, -1, -2, -2, -1, -1, 0, 0 }, dip = { 0, 1, 3, 3, 2, 0, 1, 2, 2, 1, 0, 0 }, head = { 0, 0, 0, 12, 12, -10, -10, -10, 0, 0, 10, 0 };
        for (int i = 0; i < 12; i++)
        {
            double t = i / 12.0; int k = i;
            yield return Stand.With(p =>
            {
                p.HipX += sway[k]; p.HipY += dip[k]; p.Lean += dip[k] * 1.5; p.HeadX = sway[k] * .5; p.HeadRot = head[k]; p.Hat = -(head[k] - head[(k + 11) % 12]) * .5;
                p.HNX += Sin(t - .1) * 2.5; p.HNY -= dip[(k + 11) % 12] * .8; p.Drag = -sway[(k + 11) % 12] * .7; p.Lift = -dip[(k + 11) % 12] * .5;
                p.Tail += Sin(t) * 7; p.Bend += Sin(t - .15) * 22; p.Curl += Sin(t * 2 - .3) * 45; p.Saya += dip[k];
            });
        }
    }

    // The tail steals the sword, dangles it while he scratches, tosses it, and a hand catches it without looking.
    static IEnumerable<FunkyPose> Fidget()
    {
        var hang = Stand.With(p => { p.Drawn = true; p.Held = Grip.Tail; p.FarHandOnHilt = false; p.Tail = 200; p.Bend = 55; p.Curl = 20; p.Sword = 95; p.HNX = 1; p.HNY = 9; p.EN = 1; p.HFX = 6; p.HFY = 18; p.HeadRot = 8; });
        void Loose(Fig g, FunkyRig r, Pt at, double a) => r.Katana(g, at, a);
        yield return Stand.With(p => { p.HeadRot = -10; p.HipY += 1; });
        yield return Stand.With(p => { p.Tail = 215; p.Bend = 95; p.Curl = 70; p.HipY += 2; p.HeadRot = -10; });
        yield return hang.With(p => { p.Sword = 20; p.Tail = 215; p.Bend = 70; p.HNX = -4; p.HNY = 16; });
        for (int i = 0; i < 5; i++) { int k = i; yield return hang.With(p => { p.Sword = 95 + new[] { 38, 10, -22, -8, 14 }[k]; p.Bend += new[] { -8, 0, 8, 4, -4 }[k]; p.HNX += k % 2 * 3; p.HNY += k % 2 * -3; p.HipY += 1 + k % 2; p.HeadRot = k < 3 ? 12 : -10; p.Lean += 3; p.FY = 0; }); }
        var toss = Stand.With(p => { p.Drawn = true; p.Held = Grip.Tail; p.Blade = 0; p.FarHandOnHilt = false; p.HeadRot = -14; p.HNX = 8; p.HNY = 12; p.HFX = 6; p.HFY = 18; p.Tail = 225; p.Bend = 40; p.Curl = 0; });
        yield return hang.With(p => { p.Sword = 170; p.Tail = 190; p.Bend = 40; p.HipY += 4; p.HeadRot = -10; });
        yield return Free(toss, (g, r) => Loose(g, r, At(-14, 94), 250)); yield return Free(toss.With(p => { p.HNX = 14; p.HNY = 0; }), (g, r) => Loose(g, r, At(10, 108), 40));
        yield return Stand.With(p => { p.Drawn = true; p.FarHandOnHilt = false; p.HNX = 17; p.HNY = -16; p.EN = 1; p.Sword = -70; p.HFX = 6; p.HFY = 18; p.HipY += 3; p.Face = FunkyFace.Smirk; p.Lift = -3; p.Hat = 5; });
        yield return Stand.With(p => { p.Drawn = true; p.FarHandOnHilt = false; p.HNX = 20; p.HNY = 4; p.Sword = 80; p.HFX = -4; p.HFY = 18; p.Face = FunkyFace.Smirk; });
        yield return Stand.With(p => { p.HNX = 11; p.HNY = 12; p.Face = FunkyFace.Smirk; p.HeadRot = 10; p.HipY += 2; }); yield return Stand.With(p => { p.HNX = 2; p.HNY = 18; p.Face = FunkyFace.Smirk; p.HeadRot = 10; });
        yield return Stand;
    }
    // Sword is in nobody's hands: hide the rig's own copy and draw one in the air.
    static FunkyPose Free(FunkyPose p, Action<Fig, FunkyRig> air) { p = p.With(q => { q.Drawn = false; q.HideHilt = true; }); p.Before = air; return p; }

    // A low lope: two long strides, one knuckle on the ground, hips pumping.
    static IEnumerable<FunkyPose> Run()
    {
        (double x, double y, double r) Foot(double f)
        {
            f = (f % 1 + 1) % 1; if (f < .4) return (17 - 38 * f / .4, 0, f < .06 ? -14 : f > .3 ? 26 : 0);
            double s = (f - .4) / .6; return (-21 + 38 * s, -Math.Sin(s * Math.PI) * 13 - 2 * (1 - s), 65 * (1 - s) * (1 - s) - 18 * s);
        }
        for (int i = 0; i < 8; i++)
        {
            double t = i / 8.0; var n = Foot(t); var f = Foot(t + .38); double h = (t + .55) % 1; // hand reaches as the legs gather
            yield return Stand.With(p =>
            {
                p.HipX = -7; p.HipY = -22 - 5 * Cos(t - .15); p.Lean = 57 + 15 * Sin(t - .4); p.HeadRot = -24; p.HeadX = 1; p.HeadY = Cos(t) * 1;
                (p.NX, p.NY, p.NR) = n; (p.FX, p.FY, p.FR) = f; p.NX -= 4; p.FX -= 4; if (p.NY < 0) { p.NY *= .4; p.NX += 5; }
                p.NPlant = true; p.HNX = h < .4 ? 30 - 28 * h / .4 : 2 + 28 * (h - .4) / .6; p.HNY = h < .4 ? 0 : -Math.Sin((h - .4) / .6 * Math.PI) * 15 - 1; p.EN = 1;
                p.Drag = 7 + Sin(t * 2) * 1.5; p.Lift = 4 + Cos(t) * 3; p.Saya = 14 + Sin(t) * 6; p.Hat = -2 + Cos(t) * 5; p.HatY = Math.Max(0, Sin(t + .1)) * 2;
                p.Tail = 200 - Sin(t) * 16; p.Bend = 20 + Cos(t) * 40; p.Curl = 60 + Sin(t - .2) * 60;
            });
        }
    }

    static readonly FunkyPose Spread = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = -2; p.HipY = -36; p.Lean = 14; Legs(p, -20, 17, 19, 14, 40, -20); p.HNX = -21; p.HNY = -8; p.EN = -1; p.HFX = 14; p.HFY = -14; p.EF = -1; p.Lift = 9; p.HatY = 4; p.Hat = -10; p.Tail = 235; p.Bend = -30; p.Curl = -70; p.HeadRot = 8; });
    static readonly FunkyPose Crouch = Stand.With(p => { p.HipX = -4; p.HipY = -14; p.Lean = 44; p.NX = -22; p.NR = 10; p.FX = 10; p.NPlant = true; p.HNX = 19; p.HNY = 0; p.EN = 1; p.HeadRot = -22; p.Tail = 215; p.Bend = 40; p.Curl = 150; p.Saya = 40; });

    // Rise lasts about a third of a second: spring, one full somersault, open out.
    static IEnumerable<FunkyPose> Jump()
    {
        yield return Stand.With(p => { p.HipY = -36; p.HipX = -2; p.Lean = 16; Legs(p, -9, 29, 7, 21, 55, 20); p.HNX = 9; p.HNY = -21; p.FarHandOnHilt = false; p.HFX = 13; p.HFY = -18; p.EF = -1; p.Lift = -8; p.Hat = 6; p.Tail = 130; p.Bend = 20; p.Curl = 0; });
        for (int i = 1; i <= 5; i++) { int k = i; yield return Spin(Tuck.With(p => { p.Drag = 3; p.Hat = -12; p.HatY = 1.5; }), k * 68 - 10, 0, 20); }
        yield return Spread.With(p => { p.Lift = -2; p.HatY = 1; p.Hat = 4; p.HNX = -20; p.HNY = 5; p.Tail = 170; p.Bend = 60; });
    }
    // 6 frames, 0.35 s. He stamps on thin air (a record-shaped ripple marks the spot), then whips over backwards with one leg kicked out.
    static IEnumerable<FunkyPose> AirJump()
    {
        void Ripple(Fig g, double k, Rgba a, Rgba b)
        {
            for (int y = 0; y < g.H; y++) for (int x = 0; x < g.W; x++)
            {
                Pt q = new Pt(x + .5, y + .5) - At(0, 7); double r = Math.Sqrt(q.X * q.X / (k * k) + q.Y * q.Y / (k * k * .07));
                if (y < G && g.C.Get(x, y).A == 0 && (r > .82 && r < 1.02 || r > .45 && r < .56 && (x / 3) % 2 == 0)) g.C.Set(x, y, r > .8 ? a : b);
            }
        }
        var kick = Tuck.With(p => { p.HipY = -18; p.Lean = 30; p.HNX = -20; p.HNY = -6; p.HFX = 18; p.HFY = -10; p.EN = -1; p.EF = -1; p.Hat = -10; p.HatY = 1.5; p.Drag = 4; Legs(p, 17, 16, 8, 9, 20, 25); p.Tail = 200; p.Bend = 40; p.Curl = 30; });
        yield return Fx(Stand.With(p => { p.FarHandOnHilt = false; p.HipX = 0; p.HipY = -22; p.OffY = -8; p.Lean = 26; Legs(p, -10, 15, 12, 13, 10, -5); p.HNX = -17; p.HNY = 10; p.HFX = 17; p.HFY = 9; p.EF = -1; p.Lift = 7; p.HatY = 4; p.Hat = -8; p.Tail = 240; p.Bend = 10; p.Curl = 40; }), (g, r) => Ripple(g, 20, White, Gold));
        for (int i = 1; i <= 4; i++) { int k = i; yield return Fx(Spin(kick, -k * 72, 0, 20), (g, r) => { if (k < 4) Ripple(g, 20 + k * 6, k < 2 ? Gold : CorePalette.BrightTeal, Rust); g.Smear(At(3, 46), 41, 39, 0, 130 - k * 72 + 170, 130 - k * 72, 4, White, CorePalette.BrightTeal, CorePalette.DeepTeal, true); }); }
        yield return Spread.With(p => { p.Lift = 0; p.HatY = 2; p.Hat = 6; p.HNX = -20; p.HNY = -2; p.HFX = 19; p.HFY = -3; p.Tail = 180; p.Bend = 50; p.Curl = 60; });
    }
    // Everything spread wide, one hand on the hat as if it were a parachute.
    static IEnumerable<FunkyPose> Fall()
    {
        for (int i = 0; i < 4; i++) { double t = i / 4.0; yield return Spread.With(p => { p.HFX = 13; p.HFY = -20; p.Lift += Sin(t) * 3; p.Drag = Cos(t) * 3; p.HNY += Sin(t) * 5; p.NX += Cos(t) * 2; p.FY += Sin(t) * 3; p.HatY += Sin(t + .2) * 1.2; p.Tail += Sin(t) * 9; p.Bend += Cos(t) * 25; p.Curl += Sin(t) * 40; }); }
    }
    static IEnumerable<FunkyPose> Land()
    {
        yield return Crouch.With(p => { p.HipY = -12; p.Lift = 8; p.HatY = 5; p.Hat = -8; p.Tail = 250; }); yield return Crouch.With(p => { p.Lift = -3; p.Hat = 6; p.HipY = -13; });
        yield return Crouch.With(p => { p.HeadRot = -28; p.HipY = -15; }); yield return Mix(Crouch, Stand, .6).With(p => { p.NPlant = false; p.HNX = 6; p.HNY = 20; p.Hat = -5; });
    }

    // A forward tumble. The tail carries the hat above the roll and claps it back on.
    static IEnumerable<FunkyPose> Dodge()
    {
        Action<Fig, FunkyRig> hat(double deg) => (g, r) => r.Look.Hat(g, r.TailTip + new Pt(0, -2), deg);
        var ball = Tuck.With(p => { p.HatOff = true; p.HipY = -15; p.HeadRot = 40; p.Lean = 50; });
        yield return Crouch.With(p => { p.HipY = -20; p.Lean = 62; p.HipX = -2; p.HNX = 26; p.NR = 40; p.Hat = -10; p.Drag = 5; p.Tail = 210; });
        for (int i = 0; i < 5; i++)
        {
            double roll = new[] { 55, 125, 190, 255, 320 }[i]; int k = i; var b = Spin(ball, roll, 0, new[] { 1, 0, -14, -11, -2 }[i]);
            b.Tail = 205 + k * 4 - roll; b.Bend = 55; b.Curl = 25; b.Drag = 4; b.Saya = roll + 38;
            yield return Fx(b, (g, r) => { for (int s = 0; s < 4; s++) g.Dash(At(-26 - (s * 7 + k * 5) % 13, 6 + s * 9), 9 + (s * 5 + k * 3) % 12, s % 2 == 0 ? CorePalette.BrightTeal : Mag); }, hat(-14 + k * 4));
        }
        yield return Crouch.With(p => { p.HipY = -14; p.HatY = 7; p.Hat = -14; p.Lift = 3; p.Drag = -3; p.Tail = 235; });
        yield return Crouch.With(p => { p.HipY = -17; p.Hat = 7; p.Face = FunkyFace.Smirk; }); yield return Mix(Crouch, Stand, .65).With(p => { p.NPlant = false; p.HNX = 4; p.HNY = 20; });
    }

    static IEnumerable<FunkyPose> Hurt()
    {
        var hit = Stand.With(p => { p.Face = FunkyFace.Hurt; p.FarHandOnHilt = false; p.HipX = -7; p.HipY = -27; p.Lean = -26; p.HeadRot = -14; p.NX = -14; p.FX = 13; p.FY = -7; p.FR = -30; p.HNX = 17; p.HNY = 3; p.EN = 1; p.HFX = 21; p.HFY = -6; p.Drag = -7; p.Lift = 4; p.HatY = 5; p.Hat = -16; p.Tail = 120; p.Bend = -60; p.Curl = -40; });
        yield return hit; yield return hit.With(p => { p.HipX = -9; p.Lean = -32; p.HatY = 7; p.Hat = -24; p.FY = -10; });
        yield return Mix(hit, Stand, .45).With(p => { p.Face = FunkyFace.Hurt; p.HatY = 2; p.Hat = 8; }); yield return Mix(hit, Stand, .85).With(p => p.HatY = 0);
    }

    static IEnumerable<FunkyPose> Death()
    {
        var hit = Stand.With(p => { p.Face = FunkyFace.Hurt; p.HatOff = true; p.FarHandOnHilt = false; p.HipX = -6; p.HipY = -30; p.Lean = -34; p.HeadRot = -16; p.NX = -12; p.FX = 12; p.FY = -12; p.FR = -30; p.HNX = 14; p.HNY = -14; p.HFX = 20; p.HFY = -12; p.Drag = -8; p.Lift = 4; p.Tail = 110; p.Bend = -60; p.Curl = 0; });
        var knees = Stand.With(p => { p.Face = FunkyFace.Hurt; p.HatOff = true; p.FarHandOnHilt = false; p.HipX = -2; p.HipY = -15; p.Lean = 16; p.HeadRot = 14; p.NX = -17; p.NR = 45; p.FX = -10; p.FR = 45; p.HNX = 2; p.HNY = 23; p.HFX = 5; p.HFY = 22; p.Tail = 170; p.Bend = 40; p.Curl = 30; p.Lift = -3; });
        var prone = Stand.With(p => { p.Face = FunkyFace.Hurt; p.HatOff = true; p.FarHandOnHilt = false; p.HipX = -12; p.HipY = -6; p.Lean = 82; p.HeadRot = 0; p.HeadX = 0; p.HeadY = -3; p.NX = -40; p.NR = 70; p.NY = -1; p.FX = -36; p.FR = 70; p.FY = -1; p.HNX = 2; p.HNY = 10; p.EN = -1; p.HFX = 22; p.HFY = 6; p.Tail = 262; p.Bend = 10; p.Curl = 20; p.Lift = -2; p.Saya = 30; });
        FunkyPose H(FunkyPose a, double x, double up, double deg) => Fx(a.With(_ => { }), null, (g, r) => r.Look.Hat(g, At(x, up), deg));
        yield return H(hit, 0, 82, -30); yield return H(hit.With(p => { p.HipX = -8; p.Lean = -40; }), 10, 98, -75); yield return H(Mix(hit, knees, .55), 20, 106, -150);
        yield return H(knees.With(p => { p.HipY = -14; p.Lift = 5; }), 28, 100, -215); yield return H(knees, 34, 80, -290); yield return H(knees.With(p => { p.Lean = 26; p.HeadRot = 22; }), 38, 52, -340);
        yield return H(Mix(knees, prone, .5).With(p => { p.Tail = 230; p.Lift = 5; }), 41, 18, -385); yield return H(prone.With(p => { p.HipY = -8; p.Lift = 4; }), 42, 7, -347);
        yield return H(prone, 42, 7, -370); yield return H(prone.With(p => { p.Tail = 262; p.Curl = 50; }), 42, 7, -355);
        yield return H(prone.With(p => { p.Tail = 235; p.Bend = -20; p.Curl = -20; }), 42, 7, -360); yield return H(prone.With(p => { p.Tail = 188; p.Bend = -6; p.Curl = 0; }), 42, 7, -360);
    }

    static readonly Stamp Gourd = new(new Pt(4, 1), new() { ['k'] = FunkyLook.Ink, ['g'] = Gold, ['G'] = Rgba.Hex("FFD873"), ['o'] = Rust, ['r'] = Mag, ['w'] = White, ['t'] = CorePalette.BrightTeal },
        "..kkkk...", "..krrk...", "...kgk...", "..kGgok..", "..kggok..", "...krk...", "..kGgok..", ".kGwggok.", ".kGgtgok.", ".kggggok.", "..kooork.", "...kkkk..");
    // One leg, arms folded behind him, gourd in the other foot.
    static IEnumerable<FunkyPose> Heal()
    {
        void Flask(Fig g, Pt at, double deg) { var (c, pv) = Gourd.Turned(deg); g.C.Blit(c, (int)(at.X - pv.X), (int)(at.Y - pv.Y)); }
        var one = Stand.With(p => { p.FarHandOnHilt = false; p.FootTop = true; p.HipX = 1; p.HipY = -28; p.FX = 3; p.Lean = -6; p.HNX = -18; p.HNY = 8; p.EN = 1; p.HFX = 16; p.HFY = 6; p.Tail = 185; p.Bend = 40; p.Curl = 60; });
        var drink = one.With(p => { p.Lean = -22; p.HeadRot = -20; Legs(p, 15, -25, 3, 0, -75, 0); p.FX = 3; p.FY = 0; p.HatY = 1; p.Hat = -6; p.HNX = -21; p.HNY = 3; p.HFX = 19; p.HFY = -3; p.Tail = 170; p.Bend = 80; });
        void Spark(Fig g, int k) { var o = new[] { (-22, 26), (26, 40), (-28, 56), (30, 14), (-16, 82), (22, 84) }; for (int i = 0; i < 6; i++) if ((i + k) % 3 != 0) g.Glint(At(o[i].Item1, o[i].Item2 + k * 2), (i + k) % 3 == 1 ? 1 : 2, White, i % 2 == 0 ? Gold : CorePalette.BrightTeal); }
        yield return one.With(p => { p.NX = -8; p.NY = -6; p.NR = 30; p.HipY = -26; });
        yield return Fx(one.With(p => { p.NX = 14; p.NY = -18; p.NR = -20; }), (g, r) => Flask(g, r.AnN + new Pt(7, 1), -10));
        for (int i = 0; i < 4; i++) { int k = i; yield return Fx(drink.With(p => { p.HipY += k % 2 * 2; p.Lean -= k; p.Bend += k * 12; p.HNY += k % 2 * 3; }), (g, r) => { Flask(g, r.AnN + new Pt(-3, 0), -125 - k * 5); Spark(g, k); }); }
        yield return Fx(one.With(p => { p.NX = 18; p.NY = -26; p.NR = -40; p.Face = FunkyFace.Smirk; }), (g, r) => { Flask(g, r.AnN + new Pt(5, -3), 30); Spark(g, 4); });
        yield return Stand.With(p => { p.Face = FunkyFace.Smirk; p.HipY = -31; p.Hat = 6; p.Lift = -3; }); yield return Stand;
    }

    // 9 frames over 0.32 s; hit window 0.07 to 0.15 s = frames 2 and 3.
    static IEnumerable<FunkyPose> QuickDraw()
    {
        var coil = Stand.With(p => { p.HipY = -15; p.HipX = -8; p.Lean = 42; p.NX = -24; p.NR = 18; p.FX = 9; p.HNX = 11; p.HNY = 13; p.HeadRot = -14; p.Saya = -6; p.Tail = 225; p.Bend = 60; p.Curl = 150; p.Hat = 6; });
        var cut = Ready.With(p => { p.HipX = 0; p.HipY = -20; p.Lean = 26; p.NX = -24; p.NR = 24; p.FX = 18; p.HNX = 24; p.HNY = 2; p.Sword = -12; p.HFX = -20; p.HFY = -5; p.EF = 1; p.Drag = 9; p.Lift = 4; p.Hat = -6; p.HatY = 1; p.Tail = 172; p.Bend = 8; p.Curl = -20; p.Face = FunkyFace.Fierce; });
        yield return coil; yield return coil.With(p => { p.HipX = -10; p.HipY = -13; p.Lean = 48; });
        yield return Fx(cut.With(p => p.Drag = 12), (g, r) => g.Smear(At(7, 27), 52, 15, -12, 170, -12, 10, White, Mag, Wine));
        yield return Fx(cut.With(_ => { }), (g, r) => g.Smear(At(7, 27), 52, 15, -12, 80, -10, 5, Pink, Mag, Wine));
        yield return cut.With(p => { p.Sword = -20; p.HNY = 0; p.Drag = 3; p.Lift = 1; p.HatY = 0; p.Hat = 4; }); yield return cut.With(p => { p.Sword = -22; p.HNY = 0; p.Drag = 0; p.Lift = 0; p.Tail = 190; p.Bend = 50; });
        yield return Ready.With(p => { p.HNX = 19; p.HNY = 4; p.Sword = -120; p.SwordFront = false; p.HipY = -22; }); yield return Ready.With(p => { p.Sword = 40; p.Face = FunkyFace.Smirk; p.HNY = 9; }); yield return Ready;
    }

    // 10 frames over 0.47 s; hits at frame 2 and frame 5.
    static IEnumerable<FunkyPose> Rake()
    {
        var up = Ready.With(p => { p.HipX = -7; p.HipY = -29; p.Lean = -18; p.FY = -13; p.FX = 13; p.FR = -20; p.NX = -9; p.HNX = -8; p.HNY = -22; p.EN = -1; p.Sword = -150; p.SwordFront = false; p.HFX = 21; p.HFY = 2; p.HeadRot = 10; p.Hat = -6; p.Tail = 150; p.Bend = 10; p.Curl = 60; });
        var down = Ready.With(p => { p.HipX = 5; p.HipY = -17; p.Lean = 46; p.NX = -22; p.NY = -5; p.NR = 40; p.FX = 18; p.HNX = 18; p.HNY = 14; p.Sword = 38; p.HFX = -17; p.HFY = -12; p.Drag = 7; p.Lift = 6; p.HeadRot = -16; p.Hat = -8; p.HatY = 2; p.Tail = 235; p.Bend = -20; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        var turn = Ready.With(p => { p.Back = true; p.HipX = 4; p.HipY = -21; p.Lean = 10; p.NX = -8; p.FX = 14; p.HNX = -14; p.HNY = 17; p.EN = 1; p.Sword = 165; p.SwordFront = false; p.HFX = 14; p.HFY = 14; p.Drag = -8; p.Lift = 5; p.Tail = 10; p.Bend = -60; p.Curl = -60; });
        var behind = Ready.With(p => { p.HipX = 7; p.HipY = -27; p.Lean = -30; p.NX = -4; p.NR = 0; p.FX = 25; p.FY = -17; p.FR = -30; p.SwordFront = false; p.HNX = 18; p.HNY = -10; p.EN = 1; p.Sword = -40; p.HFX = 8; p.HFY = -19; p.EF = -1; p.Drag = 5; p.Lift = -5; p.HeadRot = 14; p.Hat = 8; p.Tail = 160; p.Bend = 30; p.Curl = 100; p.Face = FunkyFace.Smirk; });
        Pt a0 = At(6, 58), a1 = At(59, 12), b0 = At(6, 6), b1 = At(62, 50);
        yield return up; yield return up.With(p => { p.HipX = -9; p.Lean = -26; p.Sword = -160; p.FY = -17; });
        yield return Fx(down.With(_ => { }), (g, r) => g.Smear(At(10, 38), 49, 45, 0, -125, 42, 11, White, Mag, Wine));
        yield return Fx(down.With(p => { p.Drag = 3; p.Lift = 2; p.NY = -9; }), (g, r) => g.Cut(a0, a1, 2, Mag, Wine, Plum)); yield return Fx(turn.With(_ => { }), (g, r) => g.Cut(a0, a1, 1, Wine, Plum, Plum));
        yield return Fx(behind.With(_ => { }), (g, r) => { g.Cut(a0, a1, 3, White, Mag, Wine); g.Cut(b0, b1, 5.5, White, Mag, Wine); });
        yield return Fx(behind.With(p => { p.Drag = 1; p.Lift = -2; }), (g, r) => { g.Cut(a0, a1, 1.4, Mag, Wine, Plum); g.Cut(b0, b1, 2.6, Pink, Mag, Wine); });
        yield return behind.With(p => { p.Lean = -34; p.FY = -20; p.Tail = 140; p.HNY = -13; }); yield return Mix(behind, Ready, .5).With(p => { p.FY = -5; p.Hat = -6; }); yield return Ready;
    }

    // 12 frames over 0.6 s; the chop covers 0.2 to 0.34 s = frames 4 to 6.
    static IEnumerable<FunkyPose> Boogie()
    {
        var fold = Tuck.With(p => { p.Drawn = true; p.TwoHands = true; p.HNX = 13; p.HNY = 9; p.Sword = -60; p.Face = FunkyFace.Fierce; p.Hat = -10; p.HatY = 1; });
        var slam = Ready.With(p => { p.HipX = 3; p.HipY = -14; p.Lean = 50; p.NX = -24; p.NR = 24; p.FX = 17; p.TwoHands = true; p.HNX = 20; p.HNY = 13; p.Sword = 24; p.Drag = 2; p.Lift = 11; p.HatY = 6; p.Hat = -12; p.HeadRot = -18; p.Tail = 255; p.Bend = 10; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Ready.With(p => { p.HipY = -13; p.HipX = -6; p.Lean = 40; p.HNX = 3; p.HNY = 17; p.Sword = 160; p.Tail = 200; p.Bend = 100; p.HeadRot = -14; p.Hat = 5; });
        yield return Ready.With(p => { p.HipY = -38; p.OffY = -6; p.Lean = 20; Legs(p, -12, 27, 2, 24, 60, 40); p.TwoHands = true; p.HNX = 6; p.HNY = -22; p.Sword = -110; p.SwordFront = false; p.Lift = -8; p.Tail = 120; p.Bend = 10; p.Curl = 0; });
        yield return Spin(fold, 105, 0, 32); yield return Spin(fold, 205, 0, 34);
        yield return Fx(Spin(fold.With(p => { p.HNX = 17; p.HNY = -12; p.Sword = -50; Legs(p, -8, 14, 6, 10, 50, 40); }), 325, 0, 24), (g, r) => g.Smear(At(8, 42), 50, 47, 0, -200, -32, 14, White, Gold, Rust));
        yield return Fx(slam.With(p => { p.OffY = -2; p.HipY = -17; }), (g, r) => g.Smear(At(8, 42), 50, 44, 0, -150, 48, 15, White, Gold, Rust));
        yield return Fx(slam.With(_ => { }), (g, r) => { g.Smear(At(8, 42), 50, 42, 0, -50, 47, 7, Rgba.Hex("FFD873"), CorePalette.Orange, Wine); g.Glint(At(51, 5), 5, White, Gold); });
        yield return slam.With(p => { p.Lift = 3; p.HatY = 2; p.Hat = 4; p.HipY = -12; p.Tail = 235; }); yield return slam.With(p => { p.Lift = -2; p.HatY = 0; p.Hat = 6; p.HipY = -12; p.Tail = 215; p.Curl = 150; });
        // pops up with a hip swing instead of simply standing
        yield return Ready.With(p => { p.HipX = 4; p.HipY = -27; p.Lean = -10; p.FY = -8; p.FR = -10; p.HNX = 16; p.HNY = 14; p.Sword = 60; p.Tail = 150; p.Hat = -8; p.Face = FunkyFace.Smirk; }); yield return Ready.With(p => { p.HipX = -7; p.Sword = -60; p.Face = FunkyFace.Smirk; }); yield return Ready;
    }

    // 18 frames over 0.72 s; hits at 0.12, 0.26 and 0.40 s. Spins on the point of his hat like a top, sword held in a foot. Frames 3 to 11 all cut both sides.
    static IEnumerable<FunkyPose> Cyclone()
    {
        var top = Ready.With(p => { p.Held = Grip.Foot; p.FootTop = false; p.Roll = 180; p.HipX = 0; p.HipY = -45; p.Lean = 0; p.HeadRot = 0; p.Hat = -5; p.HNX = -20; p.HNY = -8; p.HFX = 20; p.HFY = -8; p.EN = 1; p.EF = -1; p.Drag = 0; p.Lift = 10; p.Face = FunkyFace.Smirk; });
        yield return Ready.With(p => { p.HipY = -18; p.Lean = 40; p.HNX = -14; p.HNY = 8; p.Sword = 170; p.SwordFront = false; p.HFX = 16; p.HFY = 14; p.HeadRot = -10; });
        yield return Ready.With(p => { p.Held = Grip.Foot; p.Sword = 200; p.HipY = -28; p.HipX = -2; p.Lean = 78; p.NX = -28; p.NY = -26; p.NR = 60; p.FX = -4; p.FR = 30; p.NPlant = p.FPlant = true; p.HNX = 19; p.HFX = 28; p.HNY = p.HFY = 0; p.HeadRot = 0; p.Tail = 230; p.Bend = 10; });
        yield return Ready.With(p => { p.Held = Grip.Foot; p.Sword = 250; p.HipY = -40; p.HipX = 0; p.Roll = 140; p.Lean = 0; Legs(p, -14, 26, 16, 18); p.HNX = -10; p.HNY = -20; p.HFX = 12; p.HFY = -20; p.Hat = -5; p.Tail = 200; });
        for (int i = 0; i < 9; i++)
        {
            double a = i * 103 + 20; int q = (i * 103 + 20) / 90 % 4, k = i; bool fl = q is 1 or 2; double s = fl ? 180 - a : a; int d = fl ? 1 : -1; double c = Math.Cos(s * Math.PI / 180), n = Math.Sin(s * Math.PI / 180);
            yield return Fx(top.With(p =>
            {
                p.Flip = fl; p.Back = q is 2 or 3; p.Lean = k % 2 == 0 ? 4 : -4; Legs(p, -c * 27, -10 - n * 5, c * 23, -6 + n * 5, c > 0 ? 180 : 0, c > 0 ? 0 : 180); p.KneeN = c > 0 ? 1 : -1; p.KneeF = -p.KneeN;
                p.Sword = c > 0 ? 0 : 180; p.Blade = Math.Max(.45, Math.Abs(c)); p.HNY = -8 - k % 3 * 5; p.HFY = -18 + k % 3 * 5; p.Tail = 90 + n * 30; p.Bend = c * 90; p.Curl = c * 60;
            }), (g, r) =>
            {
                Pt m = At(0, 38 + k % 2); g.Smear(m, 57, 15, 0, s + d * 230, s, 9, White, Mag, Wine, true); Front(g, m, s, d);
                g.Smear(At(0, 58), 34, 7, 0, s + 100, s + 100 - d * 170, 3, Pink, Gold, Rust, true); g.Smear(At(0, 14), 30, 6, 0, s + 230, s + 230 - d * 170, 3, Pink, Gold, Rust, true);
            });
        }
        var off = Ready.With(p => { p.Held = Grip.Foot; p.Sword = 235; p.HipY = -42; p.HipX = 0; p.Roll = 205; p.Lean = 0; Legs(p, -16, 26, 14, 24); p.HNX = -8; p.HNY = -20; p.HFX = 14; p.HFY = -18; p.Hat = -5; p.Lift = 4; p.Tail = 180; });
        yield return off; yield return Spin(Tuck.With(p => { p.Drawn = true; p.Held = Grip.Foot; p.Sword = 300; }), 285, 0, 20);
        yield return Crouch.With(p => { p.Drawn = true; p.FarHandOnHilt = false; p.NPlant = false; p.HNX = 20; p.HNY = 2; p.Sword = -50; p.HFX = 4; p.HFY = 18; p.HatY = 5; p.Hat = -10; p.Lift = 7; p.Tail = 240; });
        yield return Crouch.With(p => { p.Drawn = true; p.FarHandOnHilt = false; p.NPlant = false; p.HNX = 18; p.HNY = 9; p.Sword = -30; p.HFX = -14; p.HFY = 8; p.Hat = 7; }); yield return Ready.With(p => { p.HipX = -7; p.Lean = 6; p.HeadRot = 14; p.Face = FunkyFace.Smirk; }); yield return Ready;
    }
    // The near half of the ring passes in front of the body, the far half behind it.
    static void Front(Fig g, Pt c, double s, int d)
    {
        var o = new Fig(g.W, g.H); o.Smear(c, 57, 15, 0, s + d * 230, s, 6, White, Mag, Wine);
        for (int y = (int)c.Y + 4; y < g.H; y++) for (int x = 0; x < g.W; x++) if (o.C.Get(x, y).A > 0) g.C.Set(x, y, o.C.Get(x, y));
    }

    // 16 frames over 0.95 s; the cut lands at 0.42 s = frame 7. All that chaos stops dead, then the tail puts the sword away.
    static IEnumerable<FunkyPose> Execution()
    {
        var still = Stand.With(p => { p.HipY = -14; p.HipX = -9; p.Lean = 38; p.NX = -26; p.NR = 16; p.FX = 9; p.HNX = 12; p.HNY = 14; p.Saya = -2; p.HeadRot = 14; p.Hat = -9; p.Tail = 172; p.Bend = 6; p.Curl = 0; });
        var cut = Ready.With(p => { p.HipX = 4; p.HipY = -15; p.Lean = 40; p.NX = -28; p.NR = 26; p.FX = 21; p.HNX = 24; p.HNY = 6; p.Sword = -4; p.HFX = -21; p.HFY = -6; p.Drag = 13; p.Lift = 7; p.HeadRot = 6; p.Hat = 4; p.Tail = 176; p.Bend = 4; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        var calm = Ready.With(p => { p.HipX = 0; p.HipY = -29; p.Lean = 4; p.NX = -9; p.FX = 9; p.Held = Grip.Tail; p.HNX = -7; p.HNY = 17; p.HFX = 11; p.HFY = 11; p.HeadRot = 12; p.Tail = 200; p.Bend = 60; p.Curl = 0; });
        yield return Stand.With(p => { p.HipX = -12; p.Lean = 30; p.NY = -8; p.NR = 40; p.HNX = 15; p.HNY = -8; p.Hat = -8; p.Tail = 230; p.HeadRot = -12; }); yield return Mix(Crouch, still, .6).With(p => { p.NPlant = false; p.HNX = 12; p.HNY = 13; p.HatY = 3; p.Hat = -6; });
        yield return still; yield return still.With(p => p.HeadRot = 18); yield return still.With(p => p.HeadRot = 18);
        yield return Fx(still.With(p => p.HeadRot = 18), (g, r) => g.Glint(r.HaN + new Pt(3, -3), 2, White, Gold)); yield return Fx(still.With(p => { p.HeadRot = 18; p.HipX = -11; }), (g, r) => g.Glint(r.HaN + new Pt(3, -3), 6, White, Gold));
        yield return Fx(cut.With(_ => { }), (g, r) => { var s = g.C.Silhouette(FunkyLook.Ink); Array.Copy(s.Px, g.C.Px, s.Px.Length); g.Rim(_ => Mag, -1, -1); g.Rim(_ => White, 1, 0); g.Cut(At(-52, 24), At(94, 32), 6, White, Pink, Mag); });
        yield return Fx(cut.With(p => { p.Drag = 9; p.Lift = 3; }), (g, r) => { g.Cut(At(-52, 24), At(94, 32), 2.2, White, Mag, Wine); g.Glint(At(80, 31), 6, White, Pink); });
        yield return Fx(cut.With(p => { p.Drag = 3; p.Lift = 0; }), (g, r) => g.Cut(At(-20, 26), At(94, 32), .7, Mag, Wine, Wine)); yield return cut.With(p => { p.Drag = 0; p.Lift = -1; p.HeadRot = 14; p.Face = FunkyFace.Sly; });
        yield return Mix(cut, calm, .5).With(p => { p.Held = Grip.Hand; p.HNX = -4; p.HNY = 14; p.Sword = 200; p.SwordFront = false; p.Tail = 195; p.Face = FunkyFace.Sly; });
        yield return calm.With(p => { p.Sword = 130; p.Face = FunkyFace.Smirk; }); yield return Fx(calm.With(p => { p.Tail = 80; p.Bend = -160; p.Curl = -40; p.Sword = 163; p.Blade = .5; p.Face = FunkyFace.Smirk; }), null);
        yield return Fx(Stand.With(p => { p.Tail = 80; p.Bend = -160; p.Curl = -40; p.HeadRot = 14; p.Face = FunkyFace.Smirk; p.HNX = -7; p.HNY = 17; p.Hat = 3; }), (g, r) => g.Glint(r.Hip + new Pt(9, -5), 5, White, Gold)); yield return Stand.With(p => p.Face = FunkyFace.Smirk);
    }

    // Cartwheels into a one-hand stand, tail twirling the sword, then drops into a slouch and tips the hat.
    static IEnumerable<FunkyPose> Victory()
    {
        var hand = Stand.With(p => { p.Roll = 180; p.HipX = 0; p.HipY = -43; p.Lean = 6; p.FarHandOnHilt = false; p.Drawn = true; p.Held = Grip.Tail; p.NPlant = true; p.HNX = 17; p.HNY = 0; p.EN = 1; p.HFX = 20; p.HFY = 3; p.EF = -1; p.Hat = -5; p.HatY = -1; Legs(p, -20, 20, 18, 14, 30, -10); p.Face = FunkyFace.Smirk; p.Tail = 62; p.Bend = 40; p.Curl = 30; });
        yield return Stand.With(p => { p.HipY = -22; p.Lean = 30; p.HNX = 16; p.HNY = 12; }); yield return Stand.With(p => { p.HipY = -28; p.Lean = 78; p.NPlant = true; p.HNX = 22; p.NX = -28; p.NY = -22; p.NR = 60; p.FX = -4; p.FR = 30; p.Tail = 230; });
        for (int i = 0; i < 7; i++) { int k = i; yield return hand.With(p => { p.Lean += Sin(k / 3.5) * 5; p.Sword = 90 + k * 103; Legs(p, -20 + Sin(k / 3.5) * 6, 20, 18 - Sin(k / 3.5) * 6, 14 - Cos(k / 3.5) * 5, 30, -10); p.Bend += Sin(k / 3.5) * 20; }); }
        yield return Spin(Tuck.With(p => p.Hat = -10), 290, 0, 22); yield return Crouch.With(p => { p.HatY = 5; p.Hat = -8; p.Lift = 6; p.Tail = 245; }); yield return Mix(Crouch, Stand, .7).With(p => { p.NPlant = false; p.HNX = 8; p.HNY = 16; });
        var tip = Stand.With(p => { p.Lean = -8; p.HipX = 2; p.FarHandOnHilt = false; p.HFX = 13; p.HFY = -20; p.EF = 1; p.HNX = -9; p.HNY = 15; p.EN = 1; p.HeadRot = 0; p.Tail = 190; p.Bend = 80; p.Curl = 190; });
        yield return tip.With(p => p.HeadRot = 14); yield return tip.With(p => { p.HeadRot = 18; p.Hat = 6; }); yield return tip.With(p => { p.HeadRot = 18; p.Hat = 6; });
        yield return tip.With(p => { p.Face = FunkyFace.Smirk; p.Hat = -6; }); yield return tip.With(p => { p.Face = FunkyFace.Smirk; p.Hat = -12; p.Hat = -8; p.Curl = 230; }); yield return tip.With(p => { p.Face = FunkyFace.Smirk; p.Hat = -8; p.Curl = 210; });
    }
}
