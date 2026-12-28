using ForgeCore;
using static CharacterForge.GoatPose;
namespace CharacterForge;

/// <summary>
/// The attacks of acts 3 to 5. Each owns one silhouette nobody else uses:
/// stampede = on all fours, spike riff = neck in the floor, power chord = windmill and high kick, stage dive = back turned, then flat in the air,
/// skull riff = guitar behind the head, then aimed like a rifle, hellgate = axe held blade down, brimstone = empty hands, breathing fire at the sky.
/// </summary>
public static partial class GoatClips
{
    static IEnumerable<Clip> Show()
    {
        yield return Make("telegraph_stampede", 12, false, TeleStampede()); yield return Make("attack_stampede", 14, true, Stampede());
        yield return Make("telegraph_spike_riff", 12, false, TeleSpikes()); yield return Make("attack_spike_riff", 14, false, Spikes());
        yield return Make("telegraph_power_chord", 12, false, TeleChord()); yield return Make("attack_power_chord", 14, false, Chord());
        yield return Make("telegraph_stage_dive", 12, false, TeleDive()); yield return Make("attack_stage_dive", 12, false, Dive());
        yield return Make("telegraph_skull_riff", 12, false, TeleSkulls()); yield return Make("attack_skull_riff", 12, false, Skulls());
        yield return Make("telegraph_hellgate", 12, false, TeleGate()); yield return Make("attack_hellgate", 12, false, Gate());
        yield return Make("telegraph_brimstone", 12, false, TeleBrimstone()); yield return Make("attack_brimstone", 12, false, Brimstone());
    }

    const int Floor = GoatRig.Ground;
    static bool Safe(int x, int y) => x > 1 && x < 158 && y > 1 && y < Floor;
    static void Under(Fig g, int x, int y, Rgba c) { if (Safe(x, y) && g.C.Get(x, y).A == 0) g.C.Set(x, y, c); }

    /// <summary>The axe on its own: strapped to his back or planted in the floor. Drawn behind him.</summary>
    static void Loose(Fig g, Pt at, double deg, bool hot = false) { g.Stamp(hot ? GoatLook.AxeHot : GoatLook.Axe, at, deg, Mat.Metal, GoatLook.Ink); g.ClearBelow(Floor); }
    static void Slung(Fig g, GoatRig r, double lean, bool hot = true) => Loose(g, r.Hip + new Pt(-19, -32).Rotate(lean), 96 + lean, hot);

    /// <summary>Seen from behind, the strapped axe lies across his back.</summary>
    static void WornBack(Fig g, GoatRig r)
    {
        var (c, pv) = GoatLook.AxeHot.Turned(62); var o = new PixelCanvas(160, 160); Pt at = r.Hip + new Pt(-13, -29); o.Blit(c, (int)(at.X - pv.X), (int)(at.Y - pv.Y)); o.Outline(GoatLook.Ink);
        for (int y = 0; y < Floor; y++) for (int x = 0; x < 160; x++) if (o.Get(x, y).A > 0) g.C.Set(x, y, o.Get(x, y));
    }

    /// <summary>Jagged ring of sound, drawn behind him: ink, then a hot band.</summary>
    static void SoundRing(Fig g, Pt c, double r, double thick, int k, Rgba core, Rgba body)
    {
        for (int y = 2; y < Floor; y++) for (int x = 2; x < 158; x++)
        {
            Pt q = new Pt(x + .5, y + .5) - c; double a = Math.Atan2(q.Y, q.X) * 180 / Math.PI + 180, tooth = Math.Abs((a + k * 9) % 18 - 9) / 9 * 5, d = Math.Abs(q.Length - r - tooth);
            if (d < thick) Under(g, x, y, d < thick * .4 ? core : body);
        }
    }
    /// <summary>Little iron spikes breaking the floor.</summary>
    static void FloorSpike(Fig g, double x, double h, double w = 4)
    {
        for (int j = 0; j < h; j++) { double half = w * (1 - j / h); for (int i = (int)-w - 1; i <= w + 1; i++) if (Math.Abs(i) <= half + 1 && Safe((int)x + i, Floor - 1 - j)) g.C.Set((int)x + i, Floor - 1 - j, Math.Abs(i) > half ? GoatLook.Ink : i < -half * .2 ? GoatLook.Steel.Hi : i < half * .4 ? GoatLook.Steel.Light : GoatLook.Steel.Dark); }
    }
    /// <summary>Glowing crack along the floor.</summary>
    static void Crack(Fig g, double x0, double x1, int k) { for (int x = (int)x0; x <= x1; x++) { int seg = x / 7, y = Floor - 2 - (seg * 5 + 1) % 3 - ((x % 7) * ((seg * 3) % 3 - 1)) / 5; if (!Safe(x, y) || (x * 13 + seg * 7) % 11 == 0) continue; g.C.Set(x, y, (seg * 5 + k) % 4 < 2 ? White : Lava); if (Safe(x, y + 1)) g.C.Set(x, y + 1, Ember); } }
    static void Dust(Fig g, Pt c, double spread, double size, int k)
    {
        for (int i = 0; i < 8; i++) { double s = i % 2 == 0 ? 1 : -1, d = spread * (.45 + i / 2 * .18), r = size * (1 - i / 2 * .16); Pt p = c + new Pt(s * d, -r * .6 - (i * 5 + k * 3) % 4); for (int y = (int)-r; y <= r; y++) for (int x = (int)-r; x <= r; x++) if (x * x + y * y <= r * r) Under(g, (int)p.X + x, (int)p.Y + y, x * x + y * y > r * r * .55 ? Smoke : Rgba.Hex("7A6F80")); }
    }
    /// <summary>Widening jet of fire.</summary>
    static void Breath(Fig g, Pt from, double deg, double len, double w, int k)
    {
        for (int y = 2; y < Floor; y++) for (int x = 2; x < 158; x++)
        {
            Pt q = (new Pt(x + .5, y + .5) - from).Rotate(-deg); double t = q.X / len; if (t < 0 || t > 1) continue;
            double half = (2 + w * Math.Pow(t, .7)) * (t > .75 ? Math.Sqrt((1 - t) / .25) : 1) + Math.Sin(q.X * .45 - k * 2.1) * 2 * t, s = Math.Abs(q.Y + Math.Sin(q.X * .16 - k * 1.6) * 3 * t) / Math.Max(.5, half);
            if (s > 1) continue; double v = Math.Max(s, t * .9); g.C.Set(x, y, v < .38 ? White : v < .62 ? Lava : v < .85 ? Ember : Blood);
        }
    }

    // ---- stampede: rears up like a beast, drops to all fours, and never stops -----------
    static readonly GoatPose Quad = Stand.With(p => { p.HasAxe = false; p.HipX = -26; p.HipY = -29; p.Lean = 92; p.HeadRot = 4; p.HeadX = 10; p.HeadY = -21; p.NX = -46; p.FX = -26; p.HNX = 8; p.HNY = 33; p.EN = 1; p.HFX = 22; p.HFY = 24; p.EF = 1; p.Glow = 1; p.Beard = -4; p.Drag = 3; });
    static GoatPose OnBack(GoatPose p, Action<Fig, GoatRig> fx = null) => Fxd(p, fx, (g, r) => Slung(g, r, p.Lean, p.Glow > .6));
    // 14 frames, 1.2 s.
    static IEnumerable<GoatPose> TeleStampede()
    {
        var rear = Stand.With(p => { p.HasAxe = false; p.HipX = -8; p.HipY = -38; p.Lean = -20; p.HeadRot = -22; p.HNX = -27; p.HNY = -12; p.EN = 1; p.HFX = 29; p.HFY = -14; p.EF = 1; p.NX = -14; p.FX = 18; p.FY = -20; p.FR = -20; p.Face = GoatFace.Roar; p.Glow = .8; p.Lift = 3; });
        yield return OnBack(Stand.With(p => { p.HasAxe = false; p.HipY = -28; p.Lean = 26; p.HeadRot = 14; p.HNX = -8; p.HNY = 26; p.Glow = .5; })); yield return OnBack(Mix(Stand, rear, .6).With(p => { p.HasAxe = false; p.Glow = .6; }));
        for (int i = 0; i < 4; i++) { int k = i; yield return OnBack(rear.With(p => { p.FY = k % 2 == 0 ? -24 : -15; p.HNY += k % 2 * 5; p.HFY -= k % 2 * 5; p.HeadRot += k % 2 * 8; p.Beard = k % 2 * 9 - 5; p.Ear = k % 2 * 24; p.Glow = k > 1 ? 1 : .8; }), (g, r) => { if (k > 0) Sparks(g, r.Mouth + new Pt(6, 0), 5, 12 + k * 3, k); }); }
        yield return OnBack(Mix(rear, Quad, .5).With(p => { p.HasAxe = false; p.Glow = 1; p.FY = 0; p.HeadRot = 0; p.HNX = 14; p.HNY = 20; p.HFX = 24; p.HFY = 8; }));
        yield return OnBack(Quad.With(p => { p.HipY = -22; p.Lift = 8; p.HeadY = -17; }), (g, r) => { Dust(g, new(104, 151), 34, 9, 0); Sparks(g, new(104, 149), 14, 30, 2, true); });
        for (int i = 0; i < 6; i++) { int k = i; yield return OnBack(Quad.With(p => { p.HipX -= k * .7; p.HipY += k % 2; p.HNX = new[] { 24, 16, -4 }[k % 3]; p.HNY = new[] { 16, 28, 33 }[k % 3]; p.HeadY += k % 3 == 2 ? 4 : 0; p.Ear = k % 2 * 26 - 6; p.Beard = k % 2 * 7 - 5; }), (g, r) => { if (k % 3 == 2) Sparks(g, new(r.HaN.X - 4, 149), 9, 16, k, true); if (k % 3 != 1) Snort(g, r, k % 3); if (k > 1) { Warn(g, r.HornF, k > 3 ? 7 : 5); Warn(g, r.HornN, 4); } }); }
    }
    // One gallop, looping: all four hooves gather under him, then he stretches out flat.
    static IEnumerable<GoatPose> Stampede()
    {
        for (int i = 0; i < 8; i++)
        {
            double t = i / 8.0, reach = Cos(t), air = Math.Max(0, Sin(t + .12)); int k = i;
            yield return OnBack(Quad.With(p =>
            {
                p.HipX = -26 + reach * 1.5; p.HipY = -28 - air * 7; p.Lean = 91 + Sin(t) * 8; p.HeadRot = 6 - Sin(t) * 8; p.HeadY = -21 + Sin(t) * 2; p.HeadX = 11 + reach * 2;
                p.HNX = 4 + reach * 24; p.HNY = 30 - Math.Max(0, Sin(t + .5)) * 14; p.HFX = 12 + Cos(t - .1) * 20; p.HFY = 22 - Math.Max(0, Sin(t + .4)) * 14; if (p.HNX < 0) p.EN = 1;
                p.NX = -40 - reach * 19; p.NY = -Math.Max(0, Sin(t)) * 13; p.NR = reach * 40; p.FX = -22 - Cos(t - .1) * 19; p.FY = -Math.Max(0, Sin(t - .1)) * 13; p.FR = Cos(t - .1) * 40;
                p.Face = GoatFace.Roar; p.Ear = 26 + Sin(t) * 12; p.Beard = -9; p.Drag = 10; p.Lift = 4 + reach * 3;
            }), (g, r) =>
            {
                for (int j = 0; j < 9; j++) { int x = 100 - (j * 31 + k * 22) % 88, y = 74 + j * 8 + k * 3 % 7; for (int n = 0; n < 14 + (j * 7 + k * 5) % 16; n++) Under(g, x - n, y, j % 3 == 0 ? Lava : j % 3 == 1 ? Ember : Blood); }
                if (k is 5 or 6 or 7) Dust(g, new(k == 5 ? 116 : k == 6 ? 88 : 62, 151), 13, 7 - (k - 5), k); Sparks(g, new(k < 4 ? 36 : 112, 149), 7, 18, k, true);
            });
        }
    }

    // ---- spike riff: guitar neck driven at the floor, wide squat ------------------------
    static readonly GoatPose Shred = Guitar.With(p => { p.HipX = -14; p.HipY = -23; p.Lean = 16; p.HeadRot = 8; p.NX = -36; p.FX = 18; p.HNX = 10; p.HNY = 16; p.Axe = 204; p.Slide = 36; p.FarSlide = -30; p.Glow = .7; });
    static IEnumerable<GoatPose> TeleSpikes()
    {
        // swings the neck up high first, so the stab downwards has somewhere to come from
        var up = Guitar.With(p => { p.HipX = -8; p.HipY = -37; p.Lean = -14; p.HeadRot = -10; p.HNX = 14; p.HNY = 22; p.Axe = 133; p.Slide = 36; p.FarSlide = -28; p.FX = 18; p.FY = -12; p.FR = -14; p.Glow = .5; });
        yield return Mix(Stand, up, .4).With(p => { p.TwoHands = true; p.AxeFront = true; p.HNX = 10; p.HNY = 24; p.Axe = 140; p.Slide = 34; p.FarSlide = -27; p.HeadRot = 14; });
        yield return up; yield return up.With(p => { p.HipX = -10; p.Lean = -19; p.Axe = 129; p.FY = -17; p.Ear = 24; }); yield return Fxd(up.With(p => { p.HipX = -11; p.Lean = -21; p.Axe = 127; p.FY = -18; p.Glow = .7; }), (g, r) => Warn(g, r.HaN + Geo.Dir(p0(127), 60), 4));
        static double p0(double axe) => axe + 180;
        yield return Fxd(Mix(up, Shred, .6).With(p => { p.Axe = 170; p.FY = 0; p.FR = 0; }), (g, r) => g.Smear(new(76, 104), 64, 60, 0, -60, -8, 8, Lava, Ember, Blood, true));
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(Shred.With(p => { p.HipY += k == 0 ? 3 : k % 2; p.Lift = k == 0 ? 7 : 0; p.HeadRot += k % 2 * 9; p.HNY += k % 2 * 3; p.Glow = 1; p.Beard = k % 2 * 8 - 4; p.Ear = k % 2 * 20; }), (g, r) => { Pt tip = r.HaN + Geo.Dir(24, 61); Crack(g, 118 - k * 5, 128 + k * 6, k); if (k == 0) Sparks(g, tip, 10, 18, 1, true); Warn(g, tip with { Y = Math.Min(tip.Y, Floor - 9) }, k > 1 ? 7 : 5); }); }
    }
    static IEnumerable<GoatPose> Spikes()
    {
        for (int i = 0; i < 12; i++)
        {
            int k = i; double b = i % 2 == 0 ? 1 : -1, end = i < 10 ? 1 : (12 - i) / 3.0;
            yield return Fxd(Shred.With(p => { p.HeadRot = 6 + b * 17 * end; p.HeadY = b * 3 * end + 1; p.HeadX = b * 2; p.HNY += b * 4 * end; p.HNX += b * 2; p.HipY += b * end; p.Slide += b * 2; p.FarSlide += i % 4 * 3 - 4; p.Beard = -b * 9 * end; p.Ear = b * 22; p.Drag = b * 3; p.Face = GoatFace.Roar; p.Glow = 1; }),
                (g, r) => { Crack(g, 96, 156, k); for (int j = 0; j < 3; j++) { double age = i - j * 1.2; if (age > 0) FloorSpike(g, 130 + j * 9, Math.Min(8 + j * 4, age * 9) * end, 3.5); } if (k < 10) Sparks(g, r.HaN, 7, 17, k); });
        }
    }

    // ---- power chord: a windmill, a high kick, one enormous strum -----------------------
    static readonly GoatPose Kick = Guitar.With(p => { p.HipX = -12; p.HipY = -37; p.Lean = -22; p.HeadRot = -10; p.NX = -14; p.FX = 34; p.FY = -34; p.FR = -50; p.Axe = 150; p.NearFree = true; p.Glow = .8; });
    static readonly GoatPose Strum = Guitar.With(p => { p.HipX = -4; p.HipY = -26; p.Lean = -10; p.HeadRot = -24; p.NX = -36; p.FX = 32; p.HNX = 17; p.HNY = 27; p.Axe = 156; p.Slide = 36; p.FarSlide = -33; p.Face = GoatFace.Roar; p.Glow = 1; p.Lift = 6; });
    static GoatPose ArmAt(GoatPose a, double deg) => a.With(p => { Pt h = Geo.Dir(deg, 32); p.HNX = h.X; p.HNY = h.Y; p.EN = 1; });
    static IEnumerable<GoatPose> TeleChord()
    {
        yield return Mix(Stand, Guitar, .6).With(p => { p.TwoHands = true; p.AxeFront = true; p.HNX = 12; p.HNY = 24; p.Axe = 156; p.Slide = 34; p.FarSlide = -28; p.HeadRot = 16; p.HipY = -30; });
        double[] arm = { 60, 130, 200, 262, 340, 430, 520, 590, 620 };
        for (int i = 0; i < 9; i++)
        {
            int k = i; double lift = Math.Min(1, i / 5.0); var q = Mix(Guitar, Kick, lift).With(p => { p.NearFree = true; p.TwoHands = true; p.AxeFront = true; p.FY = -34 * lift * lift; p.FX = 17 + 17 * lift; p.Beard = k % 2 * 8 - 4; p.Glow = .5 + lift * .5; });
            yield return Fxd(ArmAt(q, arm[k]), (g, r) => { if (k is > 0 and < 8) g.Smear(r.ShN, 38, 38, 0, arm[k] - 100, arm[k] - 6, 7, White, Ember, Blood, true); if (k > 5) Warn(g, r.HaN + new Pt(-2, -9), k > 6 ? 7 : 5); });
        }
    }
    static IEnumerable<GoatPose> Chord()
    {
        for (int i = 0; i < 16; i++)
        {
            int k = i, s = i % 8; bool second = i >= 8;
            GoatPose p0 = s == 0 ? Strum.With(p => { p.HNX = 22; p.HNY = 2; p.NearFree = true; p.HipY = -31; p.Lift = 0; p.FY = second ? 0 : -8; }) : s == 7 && !second ? ArmAt(Strum.With(p => { p.NearFree = true; p.HipY = -32; p.Lean = -18; }), 255)
                : Strum.With(p => { double shake = (s % 2 == 0 ? 1 : -1) * Math.Max(0, 5 - s) * .5; p.HNX = s == 1 ? 17 : 12; p.HNY = s == 1 ? 29 : 32; p.HeadRot = (second ? -30 : -18) + s * 3; p.HipX += shake; p.Lift = 8 - s * 1.6; p.Beard = shake * 4; p.Drag = shake * 2; p.Ear = 24 - s * 5; if (second && s > 5) { p.Face = GoatFace.Shut; p.Glow = .7; } });
            yield return Fxd(p0, (g, r) =>
            {
                if (s == 0) g.Smear(r.ShN, 42, 42, 0, -110, 20, 11, White, Ember, Blood);
                if (s is > 0 and < 7) { Pt c = new(80, second ? 84 : 108); double rr = 18 + s * 8.5; SoundRing(g, c, rr, 4.6 - s * .5, k, s < 4 ? White : Lava, s < 4 ? Lava : Ember); if (s > 1) SoundRing(g, c, rr - 13, 3 - s * .3, k + 1, Ember, Blood); if (s < 4) Sparks(g, r.HaN, 10, 14 + s * 9, k); }
                if (s == 1) g.Glint(r.HaN, 9, White, Lava);
            });
        }
    }

    // ---- stage dive: turns to his crowd, leaps out of sight, comes down belly first -----
    static readonly GoatPose Belly = Stand.With(p => { p.HasAxe = false; p.HipX = -16; p.HipY = -44; p.Lean = 86; p.HeadRot = -14; p.HeadX = 5; p.HeadY = -13; p.HNX = 10; p.HNY = -30; p.EN = -1; p.HFX = 32; p.HFY = 2; p.EF = -1; p.NX = -48; p.NY = -52; p.NR = 80; p.FX = -46; p.FY = -34; p.FR = 70; p.FarOpen = p.NearOpen = true; p.Face = GoatFace.Roar; p.Glow = 1; p.Lift = 9; p.Beard = 0; p.Ear = 40; });
    static IEnumerable<GoatPose> TeleDive()
    {
        var crowd = Stand.With(p => { p.HasAxe = false; p.Back = true; p.NX = -20; p.FX = 18; p.HipY = -36; p.Lean = 0; p.HNX = -22; p.HNY = -22; p.EN = 1; p.HFX = 23; p.HFY = -22; p.EF = -1; p.FarOpen = p.NearOpen = true; p.Glow = .8; });
        var coil = Stand.With(p => { p.HasAxe = false; p.HipX = -8; p.HipY = -17; p.Lean = 34; p.HeadRot = -20; p.NX = -28; p.FX = 14; p.HNX = -30; p.HNY = 4; p.EN = 1; p.HFX = -20; p.HFY = 14; p.EF = 1; p.Glow = 1; p.Beard = -5; });
        yield return Fxd(Stand.With(p => { p.HasAxe = false; p.Back = true; p.Drag = 7; p.HNX = -20; p.HNY = 14; p.HFX = 20; p.HFY = 12; p.EF = -1; }), (g, r) => WornBack(g, r));
        for (int i = 0; i < 4; i++) { int k = i; yield return Fxd(crowd.With(p => { p.HipY += k % 2 * 4; p.HNY += k % 2 * 7; p.HFY += k % 2 * 7; p.Lift = k % 2 * 4; p.Glow = .7 + k * .1; }), (g, r) => { WornBack(g, r); if (k > 0) { Warn(g, r.HaN + new Pt(0, -11), 4); Warn(g, r.HaF + new Pt(0, -11), 4); } }); }
        yield return OnBack(coil.With(p => { p.HipY = -21; p.Drag = -6; }));
        foreach (int k in new[] { 0, 1 }) yield return OnBack(coil.With(p => { p.HipY += k; p.HipX -= k; p.Ear = 26; }), (g, r) => { Snort(g, r, k + 1); Warn(g, r.HornF, 7); Dust(g, new(76, 151), 30, 5, k); });
    }
    // 26 frames over 2.2 s; the slam is frame 19 = 73 %. Frames 7 to 10 are only streaks and embers: he is above the lights.
    static IEnumerable<GoatPose> Dive() => Air().Select((p, i) => i is > 6 and < 11 or 25 ? p : OnBack(p, p.After));
    static IEnumerable<GoatPose> Air()
    {
        var leap = Stand.With(p => { p.HasAxe = false; p.HipX = -6; p.HipY = -44; p.Lean = 14; p.HeadRot = -34; p.NX = -20; p.NY = -8; p.NR = 60; p.FX = 2; p.FY = -14; p.FR = 55; p.HNX = -4; p.HNY = -32; p.EN = -1; p.HFX = 14; p.HFY = -30; p.EF = -1; p.FarOpen = p.NearOpen = true; p.Face = GoatFace.Roar; p.Glow = 1; p.Lift = -8; p.Beard = 3; });
        void Trail(Fig g, int k, int from, int to, bool up) { for (int j = 0; j < 11; j++) { int x = 40 + (j * 37 + k * 13) % 76, y0 = from + (j * 29 + k * 17) % 34, len = 16 + (j * 11 + k * 7) % 26; for (int n = 0; n < len && y0 + n < to; n++) Under(g, x, up ? y0 + n : to - (y0 + n - from), n < 3 ? White : j % 3 == 0 ? Lava : j % 3 == 1 ? Ember : Blood); } }
        yield return Fxd(Stand.With(p => { p.HasAxe = false; p.HipX = -8; p.HipY = -15; p.Lean = 38; p.HeadRot = -24; p.NX = -28; p.FX = 14; p.HNX = -31; p.HNY = 0; p.EN = 1; p.HFX = -20; p.HFY = 12; p.Glow = 1; }), (g, r) => Dust(g, new(76, 151), 36, 7, 1));
        yield return Fxd(leap.With(p => { p.NY = 0; p.FY = -3; p.HipY = -39; }), (g, r) => { Dust(g, new(74, 151), 40, 9, 2); Sparks(g, new(74, 149), 14, 28, 1, true); });
        yield return Fxd(leap.With(p => p.OffY = -6), (g, r) => { Trail(g, 1, 104, 151, true); Dust(g, new(74, 151), 46, 6, 3); }); yield return Fxd(leap.With(p => { p.OffY = -13; p.HNY = -30; }), (g, r) => Trail(g, 2, 96, 150, true)); yield return Fxd(leap.With(p => { p.OffY = -14; p.Beard = -3; p.NX = -14; }), (g, r) => Trail(g, 3, 92, 150, true));
        // he is gone: the figure breaks up into rising streaks
        for (int i = 0; i < 2; i++) { int k = i; yield return Fxd(leap.With(p => p.OffY = -14), (g, r) => { for (int y = 0; y < 160; y++) for (int x = 0; x < 160; x++) if (g.C.Get(x, y).A > 0) { if ((x * 7 + x / 3 * 5) % 10 < 5 + k * 3 || y > 118 - k * 34 + x * 5 % 17) g.C.Erase(x, y); else if (k == 1) g.C.Set(x, y, x % 3 == 0 ? White : x % 3 == 1 ? Lava : Ember); } Trail(g, 4 + k, 50 - k * 34, 140 - k * 40, true); }); }
        for (int i = 0; i < 4; i++) { int k = i; yield return Fxd(Stand.Clone2(), (g, r) => { Array.Clear(g.C.Px); for (int j = 0; j < 9 - k; j++) { int x = 44 + (j * 31 + k * 3) % 72, y = 12 + (j * 47 + k * 11) % 120; g.C.Rect(x, y, 2, 2, j % 2 == 0 ? Lava : Ember); g.C.Set(x, y - 1, White); } if (k > 1) Warn(g, new(80, 14), k == 2 ? 5 : 9); }); }
        // belly first, arms wide, for eight frames
        for (int i = 0; i < 8; i++) { int k = i; yield return Fxd(Belly.With(p => { p.OffY = -34 + k * 2.5; p.HNY += k % 2 * 4; p.HFY += k % 2 * 4; p.NY -= k % 2 * 5; p.FY += k % 2 * 5; p.Lift = 11 - k % 2 * 3; p.Ear = 40 - k % 2 * 26; }), (g, r) => { for (int j = 0; j < 10; j++) { int x = 26 + (j * 41 + k * 19) % 112, len = 14 + (j * 13 + k * 5) % 22, y0 = 6 + (j * 17 + k * 23) % 36; for (int n = 0; n < len; n++) Under(g, x, y0 + n, n > len - 4 ? White : j % 2 == 0 ? Lava : Ember); } }); }
        // slam
        var flat = Belly.With(p => { p.HipY = -17; p.NX = -50; p.NY = -8; p.FX = -46; p.FY = -2; p.NR = 80; p.FR = 80; p.HeadY = -15; p.HNX = -23; p.HNY = 22; p.EN = -1; p.HFX = 30; p.HFY = 0; p.Lift = 0; p.Ear = 0; });
        void Ruin(Fig g, int k, double h) { for (int i = 0; i < 12; i++) { double x = 12 + i * 12.3; Flame(g, x, 151, h * (.55 + Math.Abs(x - 80) / 130 + (i * 31 + k * 17) % 30 / 90.0), 6, i + k); } }
        yield return Fxd(flat.With(p => { p.HipY = -15; p.Lift = 9; p.NY = -20; p.FY = -12; }), (g, r) => { Ruin(g, 0, 44); Dust(g, new(80, 151), 60, 11, 0); g.Glint(new(124, 139), 12, White, Lava); g.Glint(new(34, 141), 9, White, Lava); Sparks(g, new(80, 126), 18, 60, 2, true); });
        yield return Fxd(flat.With(p => p.Lift = 5), (g, r) => { Ruin(g, 1, 58); Dust(g, new(80, 151), 60, 9, 1); Sparks(g, new(80, 112), 14, 66, 5, true); });
        yield return Fxd(flat.With(p => { p.Face = GoatFace.Down; p.Glow = .7; }), (g, r) => { Ruin(g, 2, 36); Dust(g, new(80, 151), 66, 7, 2); }); yield return Fxd(flat.With(p => { p.Face = GoatFace.Down; p.HeadRot = -4; p.Glow = .4; }), (g, r) => Ruin(g, 3, 16));
        // pushes himself up, shakes it off
        var up = Stand.With(p => { p.HasAxe = false; p.HipX = -12; p.HipY = -24; p.Lean = 56; p.HeadRot = 4; p.HeadY = -4; p.NX = -30; p.FX = 4; p.HNX = 12; p.HNY = 31; p.HFX = 14; p.HFY = 26; p.Glow = .3; });
        yield return Fxd(up, (g, r) => Dust(g, new(80, 151), 60, 4, 3)); yield return up.With(p => { p.HipX = -6; p.HipY = -30; p.Lean = 28; p.HNX = 2; p.HNY = 30; p.HFX = 12; p.HFY = 24; p.HeadRot = 18; p.Beard = 7; p.HeadY = 2; }); yield return Stand.With(p => { p.HipY = -34; p.HeadRot = -12; p.Beard = -7; p.Ear = 26; });
    }

    // ---- skull riff: plays behind his head, then aims the neck like a rifle -------------
    static readonly GoatPose Behind = Stand.With(p => { p.HipX = -4; p.HipY = -31; p.NX = -26; p.FX = 22; p.Lean = 4; p.HeadRot = 10; p.HeadY = 5; p.TwoHands = true; p.HNX = -14; p.HNY = -23; p.EN = 1; p.EF = -1; p.Axe = 174; p.Slide = 33; p.FarSlide = -44; p.Glow = .7; });
    static readonly GoatPose Rifle = Stand.With(p => { p.HipX = -14; p.HipY = -26; p.Lean = 8; p.HeadRot = 2; p.HeadX = -2; p.NX = -38; p.NR = 10; p.FX = 20; p.TwoHands = true; p.AxeFront = true; p.HNX = 4; p.HNY = 17; p.EN = 1; p.EF = 1; p.Axe = 176; p.Slide = 30; p.FarSlide = -31; p.Face = GoatFace.Roar; p.Glow = 1; });
    static IEnumerable<GoatPose> TeleSkulls()
    {
        yield return Guitar.With(p => { p.HipY = -29; p.Lean = 10; p.HeadRot = 16; }); yield return Mix(Guitar, Behind, .6).With(p => { p.AxeFront = false; p.TwoHands = true; p.HNX = -16; p.HNY = -8; p.Axe = 164; p.Slide = 34; });
        for (int i = 0; i < 6; i++) { int k = i; double b = k % 2 == 0 ? 1 : -1; yield return Fxd(Behind.With(p => { p.HipY += b * 1.5; p.HipX += b * 2; p.HNX += b * 2; p.FarSlide += k % 3 * 3; p.HeadRot += b * 8; p.Beard = -b * 6; p.Glow = k > 1 ? 1 : .7; p.Ear = b * 16; }), (g, r) => { if (k > 0) Sparks(g, r.HaN, 5, 14, k); if (k > 1) Warn(g, r.HaN + Geo.Dir(-6, 62), k > 3 ? 7 : 5); }); }
    }
    static IEnumerable<GoatPose> Skulls()
    {
        for (int i = 0; i < 12; i++)
        {
            int k = i, s = i % 3; double kick = i > 9 ? 0 : s == 0 ? 1 : s == 1 ? .5 : 0;
            yield return Fxd(Rifle.With(p => { p.HipX -= kick * 5; p.Lean -= kick * 9; p.Axe += kick * -5; p.HNY += s; p.HeadRot -= kick * 12; p.Lift = kick * 6; p.Beard = 4 - kick * 9; p.Drag = kick * 5; p.Ear = kick * 30; if (k > 9) { p.Face = GoatFace.Shut; p.Glow = .6; p.Lean -= (k - 9) * 3; } }), (g, r) =>
            {
                Pt m = r.HaN + Geo.Dir(r.AxeHeadDir + 180, 58); if (k > 9) { for (int j = 0; j < 4; j++) Under(g, (int)m.X + 4 + j % 2, (int)m.Y - 6 - j * 3 - k, Rgba.Hex("7A6F80")); return; }
                if (s == 0) { Breath(g, m, -2, Math.Min(38, 154 - m.X), 13, k); g.Glint(m + new Pt(8, 0), 10, White, Lava); Sparks(g, m, 8, 22, k); } else if (s == 1) { Breath(g, m, -4, Math.Min(26, 154 - m.X), 6, k); Sparks(g, m + new Pt(8, 0), 6, 20, k); }
                Sparks(g, r.HaN, 4, 13, k + 3);
            });
        }
    }

    // ---- hellgate: axe held high, blade down, then driven into the stage ----------------
    static readonly GoatPose Stake = Stand.With(p => { p.HipX = -10; p.HipY = -38; p.Lean = -8; p.HeadRot = -6; p.HeadX = -10; p.NX = -24; p.FX = 8; p.TwoHands = true; p.AxeFront = true; p.FarSlide = 11; p.HNX = 32; p.HNY = -4; p.EN = 1; p.EF = 1; p.Axe = 90; p.Slide = 36; p.Glow = .8; });
    static readonly GoatPose Driven = Stand.With(p => { p.HipX = -12; p.HipY = -25; p.Lean = 10; p.HeadRot = -10; p.HeadX = -11; p.HeadY = -2; p.NX = -36; p.NR = 8; p.FX = 8; p.TwoHands = true; p.AxeFront = true; p.FarSlide = 10; p.HNX = 32; p.HNY = 12; p.EN = 1; p.EF = 1; p.Axe = 90; p.Slide = 23; p.Face = GoatFace.Roar; p.Glow = 1; });
    static IEnumerable<GoatPose> TeleGate()
    {
        yield return Mix(Stand, Stake, .4).With(p => { p.TwoHands = true; p.AxeFront = true; p.HNX = 28; p.HNY = 16; p.Axe = 30; p.Slide = 16; p.FarSlide = 9; p.HipY = -28; p.HeadRot = 14; }); yield return Mix(Stand, Stake, .7).With(p => { p.TwoHands = true; p.AxeFront = true; p.HNX = 31; p.HNY = 6; p.Axe = 62; p.Slide = 24; p.FarSlide = 9; });
        for (int i = 0; i < 10; i++) { int k = i; double u = Math.Min(1, i / 3.0); yield return Fxd(Stake.With(p => { p.HNY = 2 - 11 * u; p.OffY = -u * 2; p.NY = p.FY = u * 2; p.HipY -= k % 2; p.Lean -= u * 5; p.HeadRot += k % 2 * 5; p.Beard = k % 2 * 7 - 3; p.Ear = k % 2 * 22; p.Glow = k > 2 ? 1 : .8; p.Face = k > 5 ? GoatFace.Roar : GoatFace.Shut; p.Lift = k % 2; }), (g, r) => { if (k > 2) { Crack(g, 96 - k * 7, 98 + k * 6, k); for (int j = 0; j < 5; j++) if (k > 4) Flame(g, 18 + j * 31, 151, 4 + k * 1.6, 4, j + k); Warn(g, r.AxeHead + new Pt(0, 18), k > 5 ? 7 : 5); } }); }
    }
    static IEnumerable<GoatPose> Gate()
    {
        void Lanes(Fig g, int k, double h) { foreach (double x in new[] { 12.0, 146.0 }) Flame(g, x, 151, h * (1 + (k * 7 + x) % 5 / 20), 11, k); foreach (double x in new[] { 34.0, 126.0 }) Flame(g, x, 151, h * .55, 7, k + 2); }
        yield return Fxd(Mix(Stake, Driven, .5).With(p => { p.HNX = 32; p.HNY = 2; p.Slide = 30; p.Lift = -6; }), (g, r) => { for (int j = -2; j <= 2; j++) for (int n = 0; n < 44 - Math.Abs(j) * 9; n++) Under(g, (int)r.AxeAt.X + j * 9, 52 - n + 6, n < 8 ? White : j % 2 == 0 ? Lava : Ember); });
        double[] h = { 30, 46, 40, 48, 42, 46, 38, 42, 34, 24, 14, 0, 0 };
        for (int i = 0; i < 13; i++) { int k = i; double sh = i < 9 ? k % 2 == 0 ? 1 : -1 : 0; yield return Fxd(Driven.With(p => { p.HipX += sh * .8; p.HNX += sh; p.HeadRot += sh * 5 + (k > 9 ? 16 : 0); p.Lift = k == 0 ? 9 : 2; p.Beard = sh * 5; p.Ear = sh * 16; if (k > 9) { p.Face = GoatFace.Shut; p.Glow = .5; p.Lean += 5; } }), (g, r) => { if (h[k] > 0) Lanes(g, k, h[k]); if (k < 11) Crack(g, 14, 146, k); if (k == 0) { Dust(g, new(92, 151), 44, 10, 0); g.Glint(new(r.AxeAt.X, 139), 12, White, Lava); Sparks(g, new(98, 140), 16, 44, 1, true); } else if (k < 9) Sparks(g, new(98, 140), 7, 26, k, true); }); }
    }

    // ---- brimstone: axe left standing, empty hands, a roar of fire at the sky -----------
    static GoatPose Planted(GoatPose p, Action<Fig, GoatRig> fx = null) => Fxd(p, fx, (g, r) => Loose(g, new(27, 101), 90, p.Glow > .6));
    static readonly GoatPose Preacher = Stand.With(p => { p.HasAxe = false; p.HipX = 0; p.HipY = -36; p.Lean = -16; p.HeadRot = -52; p.HeadX = -5; p.HeadY = -2; p.NX = -20; p.FX = 20; p.HNX = -31; p.HNY = -8; p.EN = 1; p.HFX = 31; p.HFY = -4; p.EF = -1; p.FarOpen = p.NearOpen = true; p.Face = GoatFace.Roar; p.Glow = 1; p.Beard = -4; });
    static IEnumerable<GoatPose> TeleBrimstone()
    {
        yield return Stand.With(p => { p.HNX = -19; p.HNY = 4; p.Axe = 130; p.Slide = 22; p.HeadRot = 8; p.HipX = 0; }); yield return Planted(Stand.With(p => { p.HasAxe = false; p.HNX = -27; p.HNY = 10; p.HipY = -32; p.Lean = -4; }), (g, r) => Sparks(g, new(27, 149), 10, 18, 1, true));
        var gather = Stand.With(p => { p.HasAxe = false; p.HipX = -2; p.HipY = -22; p.Lean = 38; p.HeadRot = 24; p.HeadY = 4; p.NX = -20; p.FX = 22; p.HNX = 20; p.HNY = 16; p.EN = 1; p.HFX = -6; p.HFY = 20; p.EF = 1; p.Glow = .5; });
        for (int i = 0; i < 4; i++) { int k = i; yield return Planted(gather.With(p => { p.HipY += k * .8; p.HipX += k % 2; p.HeadRot += k % 2 * 5; p.Glow = .4 + k * .2; p.Beard = k % 2 * 6 - 3; }), (g, r) => { for (int j = 0; j < 7; j++) { Pt q = r.Mouth + Geo.Dir(j * 51 + k * 20, 30 - k * 6); if (Safe((int)q.X, (int)q.Y)) g.C.Rect((int)q.X, (int)q.Y, 2, 2, j % 2 == 0 ? Lava : Ember); } }); }
        for (int i = 0; i < 6; i++) { int k = i; double u = Math.Min(1, .5 + k * .25); yield return Planted(Mix(gather, Preacher, u).With(p => { p.HasAxe = false; p.FarOpen = p.NearOpen = true; p.Face = k > 2 ? GoatFace.Roar : GoatFace.Shut; p.Glow = 1; p.HNY += k % 2 * 3; p.HFY += k % 2 * 3; p.Beard = k % 2 * 8 - 4; }), (g, r) => { if (k > 1) { Warn(g, r.Mouth + Geo.Dir(-62, 9), k > 3 ? 8 : 5); Sparks(g, r.Mouth, 6, 18, k, true); } for (int j = 0; j < 4; j++) Flame(g, 50 + j * 24, 151, 6 + k * 2, 4, j + k); }); }
    }
    static IEnumerable<GoatPose> Brimstone()
    {
        for (int i = 0; i < 17; i++)
        {
            int k = i; double b = i % 2 == 0 ? 1 : -1, on = i == 0 ? .55 : i < 12 ? 1 : Math.Max(0, (14 - i) / 3.0);
            yield return Planted(Preacher.With(p => { p.HNY += b * 3 - 4; p.HFY += b * 3 - 4; p.HipX += b * .8; p.HipY += i == 0 ? 4 : b * .6; p.HeadRot += b * 2; p.Lift = 3 + b * 2; p.Beard = b * 6; p.Ear = b * 18; if (k > 13) { p.Face = GoatFace.Shut; p.FarOpen = p.NearOpen = false; p.HeadRot += (k - 13) * 16; p.Lean += (k - 13) * 5; p.HNY += (k - 13) * 9; p.HFY += (k - 13) * 8; p.Glow = .5; } }), (g, r) =>
            {
                if (on > 0) Breath(g, r.Mouth + Geo.Dir(-62, 2), -66, 74 * on, 15 * on, k);
                if (k is > 1 and < 14) for (int j = 0; j < 6; j++) { int x = 8 + (j * 53 + 11) % 144, y = 4 + (j * 37 + k * 15) % 138; for (int n = 0; n < 7; n++) Under(g, x + n / 3, y - n, n < 2 ? White : n < 4 ? Lava : Ember); }
                for (int j = 0; j < 5; j++) if (k < 14) Flame(g, 46 + j * 20, 151, 10 + (j * 7 + k * 5) % 9, 4, j + k);
            });
        }
    }
}
