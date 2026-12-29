using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// What Funky learned from MC Bamboo, played his way: Docs/Production/11-mc-bamboo.md. A cypher: he swings the sword like a microphone, limbos, vaults, breaks on the floor and drops the mic.
/// Frame k of n starts at k / n * length, and the counts put that on the hits. The game moves him, so everything happens around his feet.
/// Only spray paint and flying chips are painted here. Letters, crescents and rings come from VfxForge.
/// </summary>
public static partial class FunkyClips
{
    static readonly Rgba Lime = Rgba.Hex("B6E34A"), Bamboo = Rgba.Hex("7FB03A"), Cord = Rgba.Hex("F2B63C"), CordDark = Rgba.Hex("B07A24");

    static IEnumerable<(string Name, int Fps, IEnumerable<FunkyPose> Poses)> RapPoses()
    {
        yield return ("remix_mic_check", 35, MicCheck()); yield return ("remix_flow_state", 50, FlowState()); yield return ("remix_bar_breaker", 38, BarBreaker());
        yield return ("remix_freestyle", 43, Windmill()); yield return ("remix_freestyle_2", 43, Toprock()); yield return ("remix_freestyle_3", 50, Airflare().Take(42).ToList()); // 42 cells of 192 is the widest strip Unity takes
        yield return ("remix_final_verse", 26, FinalVerse()); yield return ("parry", 40, Parry()); yield return ("parry_hit", 40, ParryHit());
    }
    public static IEnumerable<Clip> Rap(FunkyLook look) => RapPoses().Select(c => Render(look, c.Name, c.Fps, false, c.Poses));

    /// <summary>A stroke from a spray can, from an angle to the point of the sword: solid paint at the blade, loose dots where the can was a moment ago.</summary>
    static void Spray(Fig g, FunkyRig r, Pt c, double flat, double from, int dir, double w = 3.5)
    {
        Pt d = r.Tip - c; d = d with { Y = d.Y / flat }; double to = Math.Atan2(d.Y, d.X) * 180 / Math.PI, R = d.Length; while ((to - from) * dir < 0) to += 360 * dir; while ((to - from) * dir > 360) to -= 360 * dir;
        var rnd = new Random((int)from * 31 + 7); int n = Math.Max(4, (int)(Math.Abs(to - from) / 360 * 2 * Math.PI * R * (1 + flat) / 2 * 1.6));
        Pt On(double a, double rr) { Pt o = Dir(a, rr); return c + o with { Y = o.Y * flat }; }
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / n, a = from + (to - from) * t;
            if (t > .5) // wet paint: pale rim, gold, a lime underside
            {
                double wide = w * Math.Pow((t - .5) * 2, .5); for (double q = 0; q < wide; q += .5) Dab(g, On(a, R - q), q < 1 ? White : q < Math.Max(1.6, wide * .72) ? Cord : Lime);
                if (flat > .6 && rnd.Next(16) == 0) { Pt e = On(a, R - wide); int m = 2 + rnd.Next(4); for (int k = 0; k < m; k++) Dab(g, e + new Pt(0, k), k > m - 2 ? Lime : Cord); }
            }
            else if (rnd.NextDouble() < .06 + t * .5) { Pt e = On(a, R - rnd.NextDouble() * w); Rgba k = t > .3 ? Lime : Mag; Dab(g, e, k); if (t > .16) { Dab(g, e + new Pt(1, 0), k); Dab(g, e + new Pt(0, 1), k); Dab(g, e + new Pt(1, 1), k); } }
        }
    }
    static void Dab(Fig g, Pt q, Rgba k) { int x = (int)Math.Floor(q.X), y = (int)Math.Floor(q.Y); if (x > 1 && y > 1 && x < g.W - 2 && y < G - 1 && g.C.Get(x, y).A == 0) { g.C.Set(x, y, k); g.M[y * g.W + x] = Mat.Fx; } }
    /// <summary>Drops of paint thrown from a point, some of them two pixels wide.</summary>
    static void Splat(Fig g, Pt at, double dir, double fan, double reach, int n, int seed)
    {
        var r = new Random(seed * 7919 + 47);
        for (int i = 0; i < n; i++) { Pt q = at + Dir(dir + (r.NextDouble() - .5) * fan, reach * (.25 + .75 * r.NextDouble())); if (q.Y > G - 3) q = q with { Y = G - 3 }; Rgba k = i % 4 == 0 ? White : i % 4 == 1 ? Mag : i % 4 == 2 ? Cord : Lime; Dab(g, q, k); if (i % 2 == 0) { Dab(g, q + new Pt(1, 0), k); Dab(g, q + new Pt(0, 1), k); Dab(g, q + new Pt(1, 1), k); } }
    }
    /// <summary>The cord of the sword: twisted gold, with a little slack.</summary>
    static void Rope(Fig g, Pt a, Pt b, double sag) => g.Add(Mat.Gold, Rgba.Clear, t => { var c = Curve(new[] { a, Mix(a, b, .5) + new Pt(0, sag), b }, 8); t.Dash(Cord, CordDark, 2, c.ToArray()); });
    /// <summary>Sword hand to a place in the picture, whatever the body is doing.</summary>
    static void Grab(FunkyPose p, double x, double up, double sword) { Pt s = Shoulder(p, -2.5, -15), h = (new Pt(x, -up) - s).Rotate(-p.Roll); p.HNX = h.X; p.HNY = h.Y; p.Sword = sword - p.Roll; }
    static void GrabFar(FunkyPose p, double x, double up) { Pt s = Shoulder(p, 5.5, -15.5), h = (new Pt(x, -up) - s).Rotate(-p.Roll); p.HFX = h.X; p.HFY = h.Y; }
    static Pt Shoulder(FunkyPose p, double x, double y) => new Pt(p.OffX + p.HipX, p.OffY + p.HipY) + new Pt(x, y).Rotate(p.Lean + p.Roll);
    /// <summary>Both feet by hand: where, how high, which way the toes point.</summary>
    static void Feet(FunkyPose p, double nx, double nup, double nr, double fx, double fup, double fr) { p.NX = nx; p.NY = -nup; p.NR = nr; p.FX = fx; p.FY = -fup; p.FR = fr; }

    // 21 frames over 0.60 s (29 ms each); the sword is out at 0.143 s = frame 5 and torn back at 0.314 s = frame 11. While it flies the game draws it, so his hand holds only the cord until frame 14.
    // Swings it like an old microphone, lets it go, cups a hand to his ear: can't hear you. Then he pulls, and the sword pulls harder.
    static IEnumerable<FunkyPose> MicCheck()
    {
        void OnCord(Fig g, FunkyRig r, double cord, double a) { Pt e = r.HaN + Dir(a, cord); Rope(g, r.HaN, e, 0); r.Katana(g, e + Dir(a, 7), a); }
        FunkyPose Swing(double a, double cord, Action<FunkyPose> f) => Free(Rdy(p => { p.EN = 1; p.Face = FunkyFace.Sly; f(p); }), (g, r) => OnCord(g, r, cord, a));
        yield return Swing(84, 3, p => { p.HipX = -3; p.HipY = -27; p.Lean = 2; p.HNX = 17; p.HNY = -4; p.HFX = -11; p.HFY = 12; p.HeadRot = 8; p.FY = -4; p.FR = -18; });
        yield return Swing(196, 15, p => { p.HipX = -8; p.HipY = -24; p.Lean = -10; p.FY = -6; p.FR = -16; p.HNX = 10; p.HNY = -13; p.HFX = 16; p.HFY = 7; p.HeadRot = -6; p.Hat = 4; p.Tail = 190; });
        yield return Swing(304, 17, p => { p.HipX = 1; p.HipY = -29; p.Lean = 10; p.NY = -8; p.NR = 26; p.HNX = 13; p.HNY = -18; p.HFX = 18; p.HFY = -2; p.HeadRot = 8; p.Hat = -4; p.Tail = 165; });
        yield return Swing(62, 14, p => { p.HipX = 4; p.HipY = -23; p.Lean = 20; p.HNX = 18; p.HNY = -12; p.HFX = -12; p.HFY = 12; p.HeadRot = 4; p.Tail = 200; });
        yield return Swing(176, 15, p => { p.HipX = -9; p.HipY = -25; p.Lean = -26; p.NX = -14; p.FX = 15; p.FY = -17; p.FR = -28; p.HNX = -9; p.HNY = -17; p.EN = -1; p.HFX = 22; p.HFY = -6; p.HeadRot = 10; p.Hat = 6; p.Tail = 215; p.Bend = 30; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        // out it goes: everything he has points at them
        var cast = Rdy(p => { p.HipX = 5; p.HipY = -20; p.Lean = 38; p.NX = -26; p.NY = -8; p.NR = 58; p.FX = 20; p.HNX = 25; p.HNY = -1; p.HFX = -21; p.HFY = -9; p.EF = 1; p.HeadRot = -12; p.Hat = -8; p.HatY = 3; p.Drag = 10; p.Lift = 5; p.Tail = 180; p.Bend = 6; p.Curl = -10; p.Face = FunkyFace.Fierce; });
        yield return Fx(Free(cast, (g, r) => OnCord(g, r, 7, 0)), (g, r) => { for (int i = 0; i < 4; i++) g.Dash(At(20 - i % 2 * 9, 43 - i * 5), 10 + i * 3, i % 2 == 0 ? Cord : Lime); }, (g, r) => OnCord(g, r, 7, 0));
        void Line(Fig g, FunkyRig r, double len, double sag, double rise = 0) => Rope(g, r.HaN, r.HaN + new Pt(len, rise), sag);
        yield return Free(cast.With(p => { p.HipX = 7; p.Lean = 42; p.NY = -11; p.Drag = 5; p.Lift = 1; p.HatY = 1; p.Hat = 2; }), (g, r) => Line(g, r, 34, 0));
        // can't hear you
        var ear = Rdy(p => { p.HipX = 5; p.HipY = -22; p.Lean = 26; p.NX = -20; p.NR = 16; p.FX = 18; p.HNX = 24; p.HNY = 3; p.HFX = -8; p.HFY = -10; p.EF = -1; p.PalmF = true; p.Palmed = 40; p.HeadRot = 18; p.Hat = 10; p.Tail = 195; p.Bend = 50; p.Curl = 120; p.Face = FunkyFace.Smirk; });
        for (int i = 0; i < 4; i++) { int k = i; yield return Free(ear.With(p => { p.Lean = new[] { 32, 20, 18, 22 }[k]; p.HeadRot = new[] { 4, 16, 22, 18 }[k]; p.HipX = 5 + k; p.HNY = new[] { 1, 3, 4, 2 }[k]; p.Bend += k * 8; p.Curl += k * 20; p.HNX = 24 - k; }), (g, r) => Line(g, r, 34, k == 3 ? 0 : 2)); }
        // the pull: heels in, whole back
        var haul = Rdy(p => { p.HipX = -12; p.HipY = -17; p.Lean = -42; p.NX = -4; p.NR = -14; p.FX = 18; p.FR = -30; p.FY = -3; p.HNX = 13; p.HNY = -1; p.EN = 1; p.HFX = 14; p.HFY = 6; p.EF = 1; p.HeadRot = 14; p.Hat = 12; p.HatY = 2; p.Drag = -8; p.Lift = 2; p.Tail = 200; p.Bend = 10; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Fx(Free(haul, (g, r) => Line(g, r, 44, 0, -1)), (g, r) => Splat(g, At(20, 3), -20, 60, 14, 9, 2), (g, r) => Line(g, r, 44, 0, -1));
        // and the sword wins: he flies after it, reeling
        yield return Fx(Free(Rdy(p => { p.HipX = -4; p.HipY = -21; p.Lean = 34; p.NX = -20; p.NY = -7; p.NR = 40; p.FX = 10; p.FR = -20; p.HNX = 25; p.HNY = 0; p.HFX = 17; p.HFY = 6; p.HeadRot = -16; p.Hat = -14; p.HatY = 5; p.Drag = 13; p.Lift = 6; p.Tail = 182; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Hurt; }), null), (g, r) => { for (int i = 0; i < 3; i++) g.Dash(At(-28 - i * 6, 10 + i * 14), 14, i == 1 ? Lime : Cord); }, (g, r) => Line(g, r, 30, 0));
        yield return Fx(Free(Rdy(p => { p.HipX = 0; p.HipY = -27; p.OffY = -4; p.Lean = 48; Legs(p, -26, 11, -16, 21, 80, 60); p.HNX = 24; p.HNY = -7; p.HFX = 22; p.HFY = 4; p.HeadRot = -20; p.Hat = -10; p.HatY = 4; p.Drag = 11; p.Lift = 6; p.Tail = 190; p.Bend = 0; p.Curl = -20; p.Face = FunkyFace.Fierce; }), null), null, (g, r) => Line(g, r, 18, 2));
        // the hilt slaps into his palm
        yield return Fx(Rdy(p => { p.HipX = 5; p.HipY = -19; p.Lean = 10; p.NX = -14; p.NR = 24; p.FX = 22; p.FR = -10; p.HNX = 23; p.HNY = -8; p.Sword = -14; p.HFX = -15; p.HFY = -12; p.EF = -1; p.HeadRot = -4; p.Drag = 4; p.Lift = 5; p.HatY = 3; p.Hat = 8; p.Tail = 225; p.Bend = 10; p.Curl = 40; p.Face = FunkyFace.Fierce; }), (g, r) => g.Glint(r.HaN + new Pt(-1, -6), 3, White, Cord));
        yield return Rdy(p => { p.HipX = 1; p.HipY = -22; p.Lean = -4; p.HNX = 12; p.HNY = -16; p.Sword = -112; p.SwordFront = false; p.HFX = -14; p.HFY = 6; p.HeadRot = 4; p.Tail = 205; p.Face = FunkyFace.Smirk; });
        // one, two: he talks into the pommel
        var mic = Rdy(p => { p.HipX = 1; p.HipY = -26; p.Lean = -10; p.NX = -10; p.FX = 13; p.FY = -4; p.FR = -20; Grab(p, 17, 42, 34); p.EN = 1; p.HFX = -16; p.HFY = 5; p.HeadRot = -6; p.Hat = 4; p.Tail = 175; p.Bend = 60; p.Curl = 170; p.Face = FunkyFace.Smirk; });
        yield return mic; yield return mic.With(p => { p.FY = 0; p.FR = 0; p.HipY = -25; p.HeadRot = 4; p.Hat = 0; });
        yield return mic.With(p => { p.FY = -4; p.FR = -18; p.HeadRot = -4; }); yield return Rdy(p => { p.HipY = -25; p.Lean = 10; p.HNX = 17; p.HNY = 4; p.Sword = 10; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 28 frames over 0.56 s (20 ms each); the palm is at 0.28 s = frame 14, the cut at 0.42 s = frame 21.
    // Under the bar: chest to the ceiling, knees first, the tail is the third leg. He walks like that. Then two hands, and the blade a turn later.
    static IEnumerable<FunkyPose> FlowState()
    {
        var limbo = Rdy(p => { p.HipX = -2; p.HipY = -17; p.Lean = -80; Feet(p, 2, 0, 0, 13, 0, 0); p.HNX = -20; p.HNY = 8; p.EN = -1; p.Sword = 176; p.HFX = 6; p.HFY = -22; p.EF = 1; p.PalmF = true; p.Palmed = 10; p.HeadRot = -34; p.Hat = 4; p.Drag = 0; p.Lift = -2; p.Saya = -30; p.Tail = 116; p.Bend = -20; p.Curl = 70; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.HipX = -1; p.HipY = -25; p.Lean = -12; p.NX = -8; p.FX = 13; p.HNX = 4; p.HNY = 18; p.Sword = 120; p.HFX = 17; p.HFY = -6; p.HeadRot = 0; p.Hat = 8; p.Face = FunkyFace.Smirk; });
        yield return limbo.With(p => { p.HipY = -22; p.Lean = -40; p.HeadRot = -8; p.HNX = -14; p.HNY = 16; p.Sword = 150; p.HatY = 4; p.Hat = -12; p.HFX = 16; p.HFY = -16; p.Tail = 140; });
        yield return limbo.With(p => { p.Lean = -66; p.HipY = -18; p.HatY = 3; p.Hat = -8; p.HeadRot = -20; p.HFX = 14; p.HFY = -20; });
        for (int i = 0; i < 9; i++)
        {
            int k = i; yield return limbo.With(p =>
            {
                // shuffle, shuffle: one foot slides while the knees swing
                double s = Sin(k / 8.0); p.Lean += new[] { -2, -6, -8, -5, -2, -6, -9, -6, -2 }[k]; p.HipX += s * 3; p.HipY += Math.Abs(s) * 2; if (k / 2 % 2 == 0) { p.NX -= 4; p.NY = -3; p.NR = -14; } else { p.FX += 4; p.FY = -3; p.FR = -18; }
                p.HFX = 6 + s * 9; p.HeadRot += s * 7; p.Hat += s * 5; p.Bend += s * 22; p.Curl += k * 9; p.HNY += s * 2; p.Sword += s * 3;
            });
        }
        yield return limbo.With(p => { p.HipX = 1; p.HipY = -15; p.Lean = -62; p.HeadRot = -6; p.HNX = -14; p.HNY = 12; p.Sword = 184; p.HFX = -4; p.HFY = -6; p.Hat = 10; p.Tail = 200; p.Bend = 0; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.HipX = 4; p.HipY = -18; p.Lean = -18; Feet(p, -8, 0, 20, 18, 6, -10); p.HNX = -4; p.HNY = 8; p.Sword = 180; p.HFX = 6; p.HFY = 4; p.EF = -1; p.PalmF = true; p.HeadRot = 0; p.Hat = 12; p.Lift = -5; p.Tail = 200; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        // one: palm and hilt together, heel to hand in one line
        var palm = Rdy(p => { p.HipX = 8; p.HipY = -19; p.Lean = 26; Feet(p, -25, 0, 26, 22, 0, 0); p.HNX = 22; p.HNY = 7; p.EN = 1; p.Sword = 184; p.HFX = 24; p.HFY = -5; p.EF = 1; p.PalmF = true; p.Palmed = 0; p.HeadRot = -4; p.Drag = 11; p.Lift = 4; p.Hat = -10; p.HatY = 3; p.Tail = 176; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        yield return Fx(palm, (g, r) => { for (int i = 0; i < 9; i++) { Pt o = Dir(-64 + i * 16, 13); Dab(g, r.HaF + o, i % 2 == 0 ? White : Cord); Dab(g, r.HaF + o * 1.3, i % 2 == 0 ? Lime : Mag); } });
        yield return palm.With(p => { p.HipX = 10; p.Drag = 7; p.Lift = 1; p.HatY = 1; p.Hat = 0; }); yield return palm.With(p => { p.HipX = 9; p.Drag = 1; p.Lift = 0; p.HatY = 0; p.Hat = 5; p.Lean = 20; });
        // the turn: weight on the front foot, the other one sweeps behind it
        yield return Rdy(p => { p.HipX = 9; p.HipY = -23; p.Lean = 8; Feet(p, -8, 5, 30, 18, 0, 0); p.HNX = 4; p.HNY = 16; p.Sword = 186; p.SwordFront = false; p.HFX = 14; p.HFY = 10; p.Drag = 6; p.Lift = 4; p.Hat = -5; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.Back = true; p.HipX = 8; p.HipY = -25; p.Lean = -4; Feet(p, 16, 0, 0, 2, 8, 30); p.HNX = -20; p.HNY = 4; p.Sword = 178; p.SwordFront = false; p.HFX = 12; p.HFY = 10; p.Drag = -9; p.Lift = 6; p.Hat = 6; p.HatY = 1; p.Tail = 20; p.Bend = -40; p.Curl = -60; });
        yield return Rdy(p => { p.Flip = true; p.Back = true; p.HipX = -7; p.HipY = -24; p.Lean = 8; Feet(p, -14, 0, 0, 6, 6, 20); p.HNX = 10; p.HNY = 12; p.Sword = 30; p.HFX = -16; p.HFY = 4; p.Drag = 10; p.Lift = 6; p.HatY = 2; p.Tail = 170; p.Bend = 20; p.Curl = 40; });
        yield return Rdy(p => { p.HipX = 0; p.HipY = -22; p.Lean = 24; Feet(p, -20, 0, 20, 16, 5, -10); p.HNX = -14; p.HNY = 4; p.EN = -1; p.Sword = 200; p.SwordFront = false; p.HFX = 20; p.HFY = -2; p.Drag = 11; p.Lift = 5; p.HatY = 2; p.Tail = 200; p.Bend = 0; p.Curl = 30; p.Face = FunkyFace.Fierce; });
        // two
        var cut = Rdy(p => { p.HipX = 7; p.HipY = -24; p.Lean = -16; Feet(p, -2, 0, 0, 24, 14, -30); p.HNX = 25; p.HNY = -3; p.Sword = -8; p.HFX = -20; p.HFY = -11; p.EF = 1; p.HeadRot = 6; p.Drag = 11; p.Lift = 7; p.HatY = 3; p.Hat = -10; p.Tail = 190; p.Bend = 20; p.Curl = -30; p.Face = FunkyFace.Fierce; });
        yield return Fx(cut, (g, r) => Spray(g, r, At(4, 42), .34, 186, -1)); yield return cut.With(p => { p.HNY = -9; p.Sword = -28; p.Drag = 6; p.Lift = 3; p.HatY = 1; p.FY = -16; }); yield return cut.With(p => { p.HNX = 20; p.HNY = -15; p.Sword = -56; p.Drag = 0; p.Lift = -2; p.HatY = 0; p.Hat = 6; p.Lean = -20; p.FY = -13; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.HipX = 2; p.HipY = -25; p.Lean = -8; Feet(p, -8, 0, 0, 18, 5, -14); p.HNX = 8; p.HNY = -18; p.Sword = -120; p.SwordFront = false; p.HFX = -16; p.HFY = 6; p.HeadRot = 8; p.Hat = 6; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.HipX = -2; p.HipY = -24; p.Lean = 4; p.HNX = 16; p.HNY = 0; p.Sword = -20; p.HeadRot = 8; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HipY = -22; p.Hat = 4; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 30 frames over 0.79 s (26 ms each). The sword is planted from frame 2 to 10. The game turns him round at 0.42 s = frame 16, the crack is at 0.474 s = frame 18.
    // Up the sword like a pole, a handstand on the pommel for as long as it takes to be admired, then over, twist, and down with both hands.
    static IEnumerable<FunkyPose> BarBreaker()
    {
        yield return Rdy(p => { p.HipX = -6; p.HipY = -22; p.Lean = 30; Feet(p, -20, 0, 20, 10, 12, -6); p.TwoHands = true; p.HNX = 10; p.HNY = -16; p.Sword = -20; p.HeadRot = -8; p.Drag = 5; p.Tail = 200; p.Bend = 20; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.HipX = -4; p.HipY = -25; p.Lean = 26; Feet(p, -22, 9, 60, 14, 0, -10); p.TwoHands = true; Grab(p, 20, 42, 46); p.HeadRot = -8; p.Drag = 8; p.Lift = 3; p.HatY = 2; p.Tail = 195; p.Bend = 10; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        FunkyPose Pole(double hx, double hup, double roll, double px, double pup, double sw, Action<FunkyPose> f) => Rdy(p => { p.TwoHands = true; p.HipX = hx; p.HipY = -hup; p.Lean = 0; p.Roll = roll; p.EN = 1; p.EF = 1; p.HeadRot = 0; p.Saya = 40; p.Face = FunkyFace.Fierce; f(p); Grab(p, px, pup, sw); });
        // planted: everything runs into the hilt
        yield return Fx(Pole(-3, 23, 0, 19, 34, 80, p => { p.Lean = 28; Feet(p, -14, 3, 30, 4, 6, 10); p.Lift = 4; p.Drag = 7; p.HatY = 3; p.Hat = -8; p.Tail = 205; p.Bend = 10; p.Curl = 30; }), (g, r) => Splat(g, At(26, 3), -90, 150, 14, 10, 4));
        yield return Pole(-4, 25, -16, 19, 33, 82, p => { Legs(p, -10, 26, 12, 15, 40, 0); p.Lift = -2; p.Tail = 170; p.Bend = 0; p.Curl = 0; });
        yield return Pole(-4, 34, -56, 17, 36, 84, p => { Legs(p, -4, 29, 14, 14, 40, -20); p.Drag = 4; p.Tail = 190; p.Bend = 20; p.Curl = 0; });
        yield return Pole(-3, 49, -96, 15, 38, 87, p => { Legs(p, 2, 29, 16, 16, 50, 0); p.Drag = 5; p.Tail = 200; p.Bend = 30; p.Curl = 20; });
        yield return Pole(2, 67, -138, 13, 39, 89, p => { Legs(p, 0, 30, 9, 27, 60, 40); p.Drag = 4; p.Hat = -5; p.Tail = 190; p.Bend = 40; p.Curl = 30; });
        // the needle
        var top = Pole(10, 79, -176, 12, 40, 90, p => { Legs(p, -3, 30, 3, 30, 80, 70); p.Hat = -5; p.HatY = -1; p.Lift = 6; p.Tail = 120; p.Bend = 40; p.Curl = 60; p.Face = FunkyFace.Smirk; });
        yield return top; yield return Fx(top.With(p => { Legs(p, -20, 21, 20, 20, 40, -20); p.Lift = 9; p.Curl = 110; }), (g, r) => { for (int i = 0; i < 6; i++) Dab(g, At(11 + (i % 2 == 0 ? -1 : 1) * (18 + i * 3), 14 + i * 9), i % 2 == 0 ? Lime : Cord); });
        // one hand is enough
        var one = Rdy(p => { p.TwoHands = false; p.HipX = 11; p.HipY = -79; p.Roll = -182; p.Lean = 0; Legs(p, -26, 13, 24, 11, 30, -20); p.EN = 1; p.HFX = 22; p.HFY = -2; p.EF = -1; p.HeadRot = 0; p.Hat = -5; p.HatY = -1; p.Lift = 7; p.Saya = 40; p.Tail = 130; p.Bend = 20; p.Curl = 60; p.Face = FunkyFace.Smirk; Grab(p, 13, 40, 90); });
        yield return one; yield return one.With(p => { p.HipX = 14; p.Roll = -192; Legs(p, -28, 8, 25, 6, 20, -10); Grab(p, 13, 40, 91); p.Curl = 90; });
        // lets the floor go and takes the sword with him
        FunkyPose Air(double roll, double up, double hx, double hy, double sw, Action<FunkyPose> f = null) { var q = Spin(Rdy(p => { p.HipX = 0; p.HipY = -18; p.Lean = 20; p.TwoHands = true; p.HeadRot = 6; p.Saya = 40; p.HatY = 1; p.Hat = -6; p.Tail = 190; p.Bend = 60; p.Curl = 60; p.Face = FunkyFace.Fierce; Legs(p, -4, 20, 12, 16, 40, 20); f?.Invoke(p); }), roll, 0, up); Reach(q, hx, hy, sw); return q; }
        yield return Air(-222, 50, 14, 18, 62, p => Legs(p, -16, 22, 4, 25, 50, 40)); yield return Air(-262, 46, 20, 10, 30, p => Legs(p, 0, 20, 14, 14, 40, 20)); yield return Air(-300, 40, 21, -4, -8, p => Legs(p, 8, 13, 15, 11, 30, 10));
        yield return Air(-336, 34, 12, -18, -62, p => Legs(p, 9, 12, 15, 12, 30, 10)); yield return Air(-360, 28, 0, -23, -110, p => { p.Back = true; Legs(p, 4, 18, 12, 14, 30, 10); });
        // from here on the game shows him the other way round
        yield return Rdy(p => { p.HipX = -3; p.HipY = -36; p.OffY = -14; p.Lean = -34; Legs(p, -24, 8, 12, 14, 100, 0); p.TwoHands = true; p.HNX = -14; p.HNY = -19; p.EN = -1; p.Sword = -168; p.SwordFront = false; p.HeadRot = 4; p.Lift = 5; p.HatY = 3; p.Hat = 6; p.Tail = 200; p.Bend = 40; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Fx(Rdy(p => { p.HipX = 0; p.HipY = -33; p.OffY = -7; p.Lean = 4; Legs(p, -22, 14, 18, 15, 80, -10); p.TwoHands = true; p.HNX = 6; p.HNY = -24; p.Sword = -84; p.SwordFront = false; p.HatY = 7; p.Hat = -6; p.Lift = 9; p.Tail = 225; p.Bend = 10; p.Curl = 40; p.Face = FunkyFace.Fierce; }), (g, r) => Spray(g, r, At(0, 50), 1, -190, 1, 3));
        var crack = Rdy(p => { p.HipX = 5; p.HipY = -11; p.Lean = 46; Feet(p, -29, 0, 52, 19, 0, 0); p.TwoHands = true; p.HNX = 23; p.HNY = 10; p.Sword = 12; p.HeadRot = -14; p.Drag = 4; p.Lift = 14; p.HatY = 12; p.Hat = -14; p.Tail = 266; p.Bend = -8; p.Curl = 20; p.Face = FunkyFace.Fierce; });
        yield return Fx(crack, (g, r) => { Spray(g, r, At(6, 32), 1, -128, 1, 5); Splat(g, r.Tip with { Y = G - 5 }, -90, 150, 22, 16, 5); });
        yield return Fx(crack.With(p => { p.HipY = -9; p.HatY = 14; p.Hat = 2; p.Lift = 7; p.Sword = 16; }), (g, r) => Splat(g, r.Tip with { Y = G - 9 }, -90, 170, 28, 10, 6)); yield return crack.With(p => { p.HipY = -10; p.HatY = 8; p.Hat = 10; p.Lift = 1; p.Sword = 10; p.Tail = 250; p.Bend = 20; }); yield return crack.With(p => { p.HipY = -11; p.HatY = -1; p.Hat = 4; p.Lift = -2; p.Tail = 236; p.Bend = 40; p.Curl = 90; p.Face = FunkyFace.Smirk; });
        // gets up on the sword as if it were a cane, one ankle over the other
        yield return Rdy(p => { p.HipX = 4; p.HipY = -20; p.Lean = 18; Feet(p, -14, 3, 30, 14, 0, 0); p.HNX = 20; p.HNY = 2; p.Sword = 46; p.Lift = -3; p.Tail = 215; p.Face = FunkyFace.Smirk; });
        var cane = Rdy(p => { p.HipX = 1; p.HipY = -29; p.Lean = 4; p.FootTop = false; Feet(p, 11, 0, 30, 2, 0, 0); p.KneeN = -1; Grab(p, 21, 34, 86); p.EN = 1; p.HFX = -13; p.HFY = 9; p.EF = 1; p.HeadRot = 8; p.Hat = 6; p.Tail = 180; p.Bend = 60; p.Curl = 170; p.Face = FunkyFace.Smirk; });
        yield return cane.With(p => { p.HipY = -26; Feet(p, 4, 6, 20, 4, 0, 0); p.HeadRot = 0; }); yield return cane; yield return cane.With(p => { p.HipX = 2; p.HeadRot = 12; p.Hat = 0; p.Curl = 190; }); yield return cane.With(p => { p.HeadRot = 12; p.Curl = 200; });
        yield return Rdy(p => { p.HipX = -1; p.HipY = -27; p.Lean = 8; Feet(p, -6, 5, 20, 9, 0, 0); p.HNX = 19; p.HNY = 4; p.Sword = 30; p.HeadRot = 8; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HipY = -25; p.Sword = -10; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 37 frames over 0.86 s (23 ms each); the blade sweeps the front at 0.093, 0.233, 0.372, 0.512 and 0.674 s = frames 4, 10, 16, 22 and 29.
    // Shoulders on the floor, sword clamped between his feet, legs going round like the arms of a mill. He finds something new to do with his hands on every turn.
    static IEnumerable<FunkyPose> Windmill()
    {
        // both feet on the hilt: one place, one angle
        void Clamp(FunkyPose p, double x, double up, double sword) { Pt u = Dir(sword), n = Dir(sword - 90); p.NX = x; p.NY = -up; p.NR = sword - 62; p.FX = x - u.X * 3 + n.X * 6; p.FY = -(up - (-u.Y * -3) + -n.Y * 6); p.FR = sword + 40; p.Sword = sword; }
        FunkyPose Floor(double hx, double hup, double lean, double head, double fx, double fup, double sword, Action<FunkyPose> f = null) => Rdy(p => { p.Held = Grip.Foot; p.FootTop = true; p.HipX = hx; p.HipY = -hup; p.Lean = lean; p.HeadRot = head - lean * .25; p.Hat = 0; p.HatY = 0; p.Saya = -20; p.Lift = 4; p.HNX = 10; p.HNY = -8; p.HFX = 12; p.HFY = -8; p.Face = FunkyFace.Smirk; Clamp(p, fx, fup, sword); f?.Invoke(p); });
        FunkyPose Turned(FunkyPose q) { q.Flip = !q.Flip; return q; }
        // the six pictures of one turn: front, up, over, behind, on the hands, under
        FunkyPose Turn(int k, int turn) => k switch
        {
            0 => Fx(Floor(-10, 17, -112, -68, 18, 10, 4, p => { Hands(p, turn); p.Drag = -4; p.Tail = 130; p.Bend = -70; p.Curl = -30; }), (g, r) => { Spray(g, r, At(-4, 15), .22, 190, -1, 4); Splat(g, r.Tip, -10, 80, 13, 6, 20 + turn); }),
            1 => Floor(-7, 23, -132, -100, 14, 45, -52, p => { Hands(p, turn); p.Lift = 8; p.Tail = 170; p.Bend = -40; p.Curl = -40; }),
            2 => Floor(0, 27, -160, -140, -6, 57, -112, p => { Prop(p, -16, 16); p.Lift = 10; p.Tail = 30; p.Bend = 40; p.Curl = 40; }),
            4 => Turned(Fx(Floor(-9, 20, -120, -78, 18, 20, -8, p => { Prop(p, -12, 14); p.Back = true; p.Drag = 4; p.Tail = 130; p.Bend = -50; p.Curl = -30; }), (g, r) => Spray(g, r, At(-4, 20), .22, 190, -1, 3))),
            3 => Turned(Floor(-1, 21, -98, -30, 20, 34, -26, p => { p.Back = true; Prop(p, -22, -6); p.Drag = 6; p.Tail = 200; p.Bend = 30; p.Curl = 30; })),
            _ => Floor(-6, 13, -84, -44, 12, 22, 34, p => { Prop(p, -24, -10); p.Lift = 0; p.Drag = -5; p.Tail = 150; p.Bend = 30; p.Curl = 30; }),
        };
        // a hand on the floor each side of the shoulders
        void Prop(FunkyPose p, double nx, double fx) { p.NPlant = p.FPlant = true; p.HNX = nx; p.HNY = 0; p.HFX = fx; p.HFY = 0; p.EN = -1; p.EF = 1; }
        void Hands(FunkyPose p, int turn)
        {
            switch (turn)
            {
                case 0: Prop(p, -22, -12); break;
                case 1: p.HNX = 6; p.HNY = -9; p.HFX = 2; p.HFY = -10; p.EN = 1; p.EF = -1; break; // arms folded
                case 2: p.HNX = -10; p.HNY = -20; p.EN = 1; p.HFX = -12; p.HFY = -20; p.PalmN = p.PalmF = true; break; // look: none
                case 3: p.HNX = -14; p.HNY = -6; p.HFX = -10; p.HFY = -12; p.EN = 1; break; // behind the head, asleep
                default: Prop(p, -26, -6); break;
            }
        }
        // drops into it: one step, a hand down, the feet snatch the sword
        yield return Rdy(p => { p.HipX = -4; p.HipY = -17; p.Lean = 30; Feet(p, -18, 0, 20, 12, 6, 10); p.HNX = 15; p.HNY = 18; p.Sword = 20; p.HFX = -16; p.HFY = 4; p.HeadRot = -8; p.Hat = 6; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.Held = Grip.Foot; p.HipX = -6; p.HipY = -14; p.Lean = -34; Feet(p, 12, 6, -30, 6, 0, 0); p.NPlant = true; p.HNX = -28; p.HNY = 0; p.EN = -1; p.Sword = 30; p.HFX = 14; p.HFY = -14; p.HeadRot = 4; p.HatY = 2; p.Tail = 200; p.Bend = 30; p.Curl = 60; p.Face = FunkyFace.Smirk; });
        yield return Turn(4, 0); yield return Turn(5, 0);
        for (int t = 0; t < 4; t++) for (int k = 0; k < 6; k++) yield return Turn(k, t);
        // the last one has a breath more in it, and lands low and long
        yield return Floor(-5, 16, -96, -60, 6, 30, 50, p => { Prop(p, -24, -12); p.Tail = 150; p.Bend = 10; p.Curl = 30; });
        var last = Floor(-12, 14, -100, -58, 19, 7, 2, p => { p.NPlant = true; p.HNX = -34; p.HNY = 0; p.EN = -1; p.HFX = -8; p.HFY = -22; p.PalmF = true; p.HatY = 3; p.Hat = 8; p.Lift = 8; p.Tail = 215; p.Bend = 40; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Fx(last, (g, r) => { Spray(g, r, At(-4, 13), .24, 200, -1, 6); Splat(g, r.Tip, -30, 110, 18, 12, 30); }); yield return last.With(p => { p.HatY = 0; p.Hat = 0; p.Lift = 2; p.HFY = -20; });
        // kips up off his shoulders, flicks the sword up with him
        yield return Floor(-6, 26, -140, -110, -4, 52, -100, p => { Prop(p, -18, -8); p.Tail = 60; p.Bend = 20; p.Curl = 20; });
        yield return Fx(Rdy(p => { p.HipX = 0; p.HipY = -32; p.OffY = -4; p.Lean = -30; Legs(p, 2, 26, 16, 20, 40, 10); p.HNX = 16; p.HNY = -17; p.Sword = -40; p.HFX = -16; p.HFY = -10; p.EF = -1; p.HeadRot = 6; p.Lift = 8; p.HatY = 5; p.Hat = -8; p.Tail = 160; p.Bend = 30; p.Curl = 60; p.Face = FunkyFace.Fierce; }), null);
        yield return Rdy(p => { p.HipX = 1; p.HipY = -16; p.Lean = 28; Feet(p, -17, 0, 10, 15, 0, 0); p.HNX = 21; p.HNY = 2; p.Sword = -20; p.HFX = -18; p.HFY = -2; p.Lift = 6; p.HatY = 4; p.Hat = -6; p.Tail = 230; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HipY = -21; p.HatY = 0; p.Hat = 6; p.HeadRot = 6; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => p.Face = FunkyFace.Smirk); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 37 frames over 0.86 s (23 ms each); the swings land at 0.140, 0.395 and 0.651 s = frames 6, 17 and 28.
    // Upright, loose, bouncing. The feet cross and uncross, the arms open and shut like a gate, and the sword is always just coming round.
    static IEnumerable<FunkyPose> Toprock()
    {
        IEnumerable<FunkyPose> Go(FunkyPose a, FunkyPose b, int n) { for (int i = 1; i < n; i++) { double t = (double)i / n; t = t * t * (3 - 2 * t); yield return FunkyPose.Mix(a, b, t).With(p => { p.HipY -= Math.Sin(t * Math.PI) * 3; p.HatY += Math.Sin(t * Math.PI) * 1.5; }); } }
        // arms shut, front foot crossed over the back one
        var shut = Rdy(p => { p.HipX = 0; p.HipY = -25; p.Lean = 14; Feet(p, 18, 0, 6, -8, 4, 40); p.HNX = 9; p.HNY = 9; p.Sword = 158; p.HFX = -4; p.HFY = 12; p.EF = 1; p.HeadRot = 10; p.Hat = 6; p.Tail = 180; p.Bend = 60; p.Curl = 150; p.Face = FunkyFace.Smirk; });
        // arms open, heel out
        var open = Rdy(p => { p.HipX = -4; p.HipY = -28; p.Lean = -20; Feet(p, -9, 0, 0, 21, 8, -34); p.HNX = 24; p.HNY = -6; p.Sword = -16; p.HFX = -21; p.HFY = -9; p.EF = 1; p.PalmF = true; p.Palmed = -80; p.HeadRot = 10; p.Hat = -8; p.Drag = 5; p.Lift = 5; p.HatY = 2; p.Tail = 170; p.Bend = 30; p.Curl = 60; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.HipX = -3; p.HipY = -26; p.Lean = 10; p.HNX = 12; p.HNY = 12; p.Sword = 60; p.HeadRot = 10; Feet(p, -8, 0, 0, 10, 4, 0); p.Face = FunkyFace.Smirk; });
        yield return shut.With(p => { p.HipY = -27; Feet(p, 6, 8, 10, -2, 0, 0); }); yield return shut; yield return shut.With(p => { p.HipY = -23; p.Lean = 18; p.Sword = 168; p.HeadRot = 14; });
        foreach (var q in Go(shut, open, 3)) yield return q.With(p => { p.SwordFront = true; p.Sword = 92; p.HNY = 16; p.HNX = 16; });
        // one: from the hip, wide open
        yield return Fx(open, (g, r) => Spray(g, r, At(0, 44), .9, 110, -1, 4.5)); yield return open.With(p => { p.HNY = -12; p.Sword = -36; p.HatY = 1; p.Hat = 0; p.Drag = 1; p.Lift = 0; p.FY = -11; }); yield return open.With(p => { p.HNX = 19; p.HNY = -17; p.Sword = -60; p.HatY = 0; p.Hat = 6; p.Drag = 0; p.Lift = -2; p.HipY = -27; });
        // in, cross behind, swagger: shoulders one way, hips the other
        yield return Rdy(p => { p.HipX = -2; p.HipY = -24; p.Lean = 6; Feet(p, -8, 0, 0, 12, 4, 0); p.HNX = 10; p.HNY = -17; p.Sword = -110; p.SwordFront = false; p.HFX = 12; p.HFY = 6; p.HeadRot = -8; p.Face = FunkyFace.Smirk; });
        var hug = Rdy(p => { p.HipX = 3; p.HipY = -23; p.Lean = -10; Feet(p, 18, 2, 30, -5, 0, 0); p.HNX = 13; p.HNY = -3; p.Sword = -96; p.HFX = -9; p.HFY = 3; p.EF = 1; p.HeadRot = 12; p.Hat = 8; p.Tail = 165; p.Bend = 70; p.Curl = 180; p.Face = FunkyFace.Sly; });
        yield return hug.With(p => { p.NY = -9; p.HipY = -26; }); yield return hug; yield return hug.With(p => { p.HipX = 5; p.HeadRot = 16; p.Lean = -14; });
        // the pivot on crossed feet
        yield return Rdy(p => { p.Back = true; p.HipX = 2; p.HipY = -26; p.Lean = 6; Feet(p, 6, 0, 0, -6, 5, 30); p.HNX = 8; p.HNY = -20; p.EN = -1; p.Sword = -80; p.HFX = -14; p.HFY = 8; p.Drag = -5; p.Lift = 3; p.Tail = 20; p.Bend = -50; p.Curl = -80; });
        yield return Rdy(p => { p.Back = true; p.HipX = 0; p.HipY = -28; p.Lean = 14; Feet(p, 12, 0, 0, -14, 8, 30); p.HNX = 12; p.HNY = -22; p.EN = -1; p.Sword = -40; p.HFX = 16; p.HFY = -6; p.Drag = -7; p.Lift = 5; p.HatY = 1; p.Tail = 10; p.Bend = -50; p.Curl = -80; });
        yield return Rdy(p => { p.Back = true; p.HipX = -2; p.HipY = -28; p.Lean = 0; Feet(p, 12, 0, 0, -14, 10, 20); p.HNX = -4; p.HNY = -24; p.EN = 1; p.Sword = -116; p.HFX = 19; p.HFY = -10; p.Drag = -8; p.Lift = 6; p.HatY = 2; p.Tail = 10; p.Bend = -40; p.Curl = -70; });
        // two: the other side gets one too, seen from the back, the fist goes the other way
        var other = Rdy(p => { p.Back = true; p.HipX = 2; p.HipY = -24; p.Lean = -26; Feet(p, 15, 0, 0, -20, 6, 0); p.KneeF = 1; p.HNX = -24; p.HNY = 4; p.EN = 1; p.Sword = 170; p.SwordFront = false; p.HFX = 22; p.HFY = -8; p.EF = 1; p.Drag = -11; p.Lift = 7; p.Hat = 8; p.HatY = 3; p.Tail = 15; p.Bend = -30; p.Curl = -50; });
        yield return Fx(other, (g, r) => Spray(g, r, At(0, 42), .9, -50, -1, 4.5)); yield return other.With(p => { p.Sword = 158; p.HNY = 9; p.Drag = -5; p.Lift = 2; p.HatY = 1; p.Hat = 0; p.FY = -3; }); yield return other.With(p => { p.Sword = 146; p.HNY = 13; p.HNX = -20; p.Drag = 0; p.Lift = -2; p.HatY = 0; p.Hat = -6; p.FY = 0; p.Lean = -18; });
        // comes round low, both knees knocking: in, out, in
        var knees = Rdy(p => { p.HipX = -3; p.HipY = -19; p.Lean = 20; Feet(p, -14, 0, 0, 12, 0, 0); p.KneeN = -1; p.KneeF = 1; p.HNX = -10; p.HNY = 17; p.Sword = 160; p.SwordFront = false; p.HFX = 10; p.HFY = -6; p.EF = 1; p.HeadRot = -6; p.Hat = 6; p.Tail = 200; p.Bend = 60; p.Curl = 120; p.Face = FunkyFace.Sly; });
        yield return knees.With(p => { p.HipY = -24; p.Drag = -4; }); yield return knees; yield return knees.With(p => { p.KneeN = 1; p.KneeF = -1; p.HipY = -16; p.HeadRot = 10; p.Hat = -4; p.HFX = 18; p.HFY = 2; });
        yield return knees.With(p => { p.HipX = 0; p.HipY = -18; p.HeadRot = -8; p.HNX = -16; p.HNY = 12; p.Sword = 176; });
        // hop, and the biggest one
        yield return Rdy(p => { p.HipX = -2; p.HipY = -32; p.OffY = -5; p.Lean = -14; Legs(p, -14, 20, 12, 12, 70, 20); p.HNX = -20; p.HNY = -4; p.EN = -1; p.Sword = 200; p.SwordFront = false; p.HFX = 18; p.HFY = -12; p.Lift = -5; p.HeadRot = 0; p.Tail = 200; p.Bend = 20; p.Curl = 50; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.HipX = 0; p.HipY = -35; p.OffY = -9; p.Lean = -22; Legs(p, -24, 10, 18, 4, 90, -20); p.HNX = -14; p.HNY = -20; p.EN = -1; p.Sword = 232; p.SwordFront = false; p.HFX = 21; p.HFY = -10; p.HatY = 2; p.HeadRot = 0; p.Tail = 215; p.Bend = 20; p.Curl = 50; p.Face = FunkyFace.Fierce; });
        yield return Fx(Rdy(p => { p.HipX = 2; p.HipY = -32; p.OffY = -5; p.Lean = 8; Legs(p, -26, 8, 22, 14, 90, -20); p.HNX = 6; p.HNY = -24; p.Sword = -66; p.HFX = -14; p.HFY = -16; p.EF = -1; p.HatY = 5; p.Lift = 7; p.HeadRot = -6; p.Tail = 220; p.Bend = 10; p.Curl = 30; p.Face = FunkyFace.Fierce; }), (g, r) => Spray(g, r, At(0, 54), 1, -160, 1, 3));
        // three: both sides at once, legs crossed under him, arms as wide as they go
        var big = Rdy(p => { p.HipX = 2; p.HipY = -18; p.Lean = 14; Feet(p, 19, 0, 0, -9, 4, 50); p.KneeF = -1; p.HNX = 25; p.HNY = 2; p.Sword = 4; p.HFX = -23; p.HFY = -9; p.EF = 1; p.PalmF = true; p.Palmed = -90; p.HeadRot = -4; p.Drag = 8; p.Lift = 11; p.HatY = 8; p.Hat = -10; p.Tail = 212; p.Bend = 20; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        yield return Fx(big, (g, r) => Spray(g, r, At(2, 38), .95, -175, 1, 6)); yield return big.With(p => { p.HipY = -16; p.HatY = 5; p.Hat = 0; p.Drag = 4; p.Lift = 4; p.Sword = 8; }); yield return big.With(p => { p.HipY = -17; p.HatY = 1; p.Hat = 8; p.Drag = 0; p.Lift = -1; p.Sword = 4; p.HNY = 0; p.Face = FunkyFace.Smirk; }); yield return big.With(p => { p.HipY = -19; p.HatY = 0; p.Hat = 5; p.Drag = 0; p.Lift = -2; p.Sword = -6; p.HNY = -2; p.HeadRot = 8; p.Face = FunkyFace.Smirk; });
        // the b-boy stance: arms folded, blade under his chin, leaning back
        var bboy = Rdy(p => { p.HipX = 1; p.HipY = -27; p.Lean = -16; Feet(p, -10, 0, 0, 14, 0, 0); p.HNX = 13; p.HNY = 5; p.EN = 1; p.Sword = -62; p.HFX = -5; p.HFY = 8; p.EF = 1; p.HeadRot = -4; p.Hat = 5; p.Tail = 170; p.Bend = 70; p.Curl = 180; p.Face = FunkyFace.Smirk; });
        yield return bboy.With(p => { p.HipY = -24; p.Lean = -4; Feet(p, 2, 4, 10, 10, 0, 0); }); yield return bboy; yield return bboy.With(p => { p.HeadRot = -10; p.Hat = 0; }); yield return bboy.With(p => p.HeadRot = -8); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 43 frames over 0.86 s (20 ms each); the hits are at 0.12, 0.32, 0.50 and 0.70 s = frames 6, 16, 25 and 35.
    // One hand on the floor and the rest of him goes round it. Twice more without the floor. Then he stops, upside down, as if somebody took a photograph.
    static IEnumerable<FunkyPose> Airflare()
    {
        yield return Rdy(p => { p.HipX = -6; p.HipY = -20; p.Lean = 34; Feet(p, -20, 0, 20, 10, 0, 0); p.HNX = -14; p.HNY = 12; p.Sword = 170; p.SwordFront = false; p.HFX = 14; p.HFY = 14; p.HeadRot = -8; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.HipX = -4; p.HipY = -20; p.Lean = 62; Feet(p, -24, 5, 40, 2, 0, 0); p.HNX = -18; p.HNY = -8; p.EN = -1; p.Sword = 190; p.SwordFront = false; p.FPlant = true; p.HFX = 27; p.HFY = 0; p.EF = -1; p.HeadRot = -4; p.Tail = 215; p.Face = FunkyFace.Fierce; });
        // on the far hand, legs as wide as a compass
        FunkyPose Hand(double roll, double hx, double hup, Action<FunkyPose> f) => Rdy(p => { p.Roll = roll; p.HipX = hx; p.HipY = -hup; p.Lean = 0; p.FPlant = true; p.HFX = 8; p.HFY = 0; p.EF = -1; p.HeadRot = 0; p.Hat = -5; p.HatY = 0; p.Lift = 6; p.Saya = 40; p.Tail = 120; p.Bend = 40; p.Curl = 60; p.Face = FunkyFace.Fierce; f(p); });
        yield return Hand(95, -8, 34, p => { Legs(p, -6, 27, 20, 14, 30, 0); p.EN = -1; Reach(p, -18, -14, 215); });
        yield return Hand(128, -4, 42, p => { Legs(p, -20, 20, 24, 8, 30, -10); p.EN = -1; Reach(p, -8, -20, 250); });
        yield return Hand(154, -1, 45, p => { Legs(p, -27, 8, 26, 2, 20, -20); p.EN = -1; Reach(p, 10, -14, 300); });
        yield return Hand(168, 1, 47, p => { Legs(p, -29, 0, 28, -4, 10, -20); p.EN = 1; Reach(p, 20, -4, -24); });
        yield return Fx(Hand(176, 2, 47, p => { Legs(p, -29, -6, 28, -6, 10, -20); p.EN = 1; Reach(p, 23, 2, 2); }), (g, r) => { Spray(g, r, At(2, 34), .5, -170, 1, 4); Splat(g, At(8, 3), -90, 160, 14, 8, 9); });
        // springs off
        FunkyPose Star(double roll, double up, double hand, double sword, double wide, bool back = false, Action<FunkyPose> f = null)
        {
            var q = Spin(Rdy(p => { p.Back = back; p.HipX = 0; p.HipY = -24; p.Lean = 0; double w = wide * Math.PI / 180; Legs(p, -Math.Sin(w) * 30, Math.Cos(w) * 30, Math.Sin(w) * 30, Math.Cos(w) * 30, 90 - wide * .4 + 40, -wide * .5); p.KneeN = 1; p.KneeF = -1; p.HFX = 16; p.HFY = -16; p.EF = 1; p.HeadRot = 0; p.Hat = -5; p.HatY = 2; p.Lift = 5; p.Saya = 50; p.Tail = 200; p.Bend = 50; p.Curl = 60; p.Face = FunkyFace.Fierce; f?.Invoke(p); }), roll, 0, up);
            Pt h = Dir(hand, 24); q.EN = 1; Reach(q, h.X, h.Y, sword); if (back) q.SwordFront = false; return q;
        }
        // first turn: a wheel with five spokes, the sword is one of them. It is drawn at the angle it has, so it comes past the front exactly on the hit.
        for (int i = 0; i < 10; i++)
        {
            double u = (i + 1) / 10.0, a = -36 * (9 - i); int k = i; bool hit = i == 9; // the wheel turns clockwise, the blade is at the front on the last one
            yield return Fx(Star(180 + 27 * (i + 1), 20 + 12 * Math.Sin(u * Math.PI), a, a, 74 - 6 * Math.Sin(u * Math.PI)), (g, r) => { if (k > 0) Spray(g, r, At(1, 47 + 12 * Math.Sin(u * Math.PI)), 1, a - (hit ? 150 : 70), 1, hit ? 5 : 3); });
        }
        // second turn: flat like a coin, seen from the front and from the back in turn, one knee pulled in
        for (int i = 0; i < 9; i++)
        {
            double u = (i + 1) / 9.0, a = -40 * (8 - i); int k = i; bool hit = i == 8, back = i % 4 is 1 or 2;
            yield return Fx(Star(90 + 30 * (i + 1), 32 - 8 * u + 8 * Math.Sin(u * Math.PI), a, a, 74, back, p => { Legs(p, -8, 14, 30, 4, 40, -30); p.KneeN = -1; p.HFX = -14; p.HFY = -18; p.HatY = 3; }), (g, r) => { if (k > 0) Spray(g, r, At(1, 59 - 8 * u + 8 * Math.Sin(u * Math.PI)), 1, a - (hit ? 170 : 80), 1, hit ? 5 : 3); });
        }
        // comes down head first and reaches for the floor
        for (int i = 0; i < 7; i++) { double u = (i + 1) / 7.0; int k = i; yield return Star(172 * u, 24 - u * 10, -40 + 60 * u, -64 + 66 * u, 60, false, p => { if (k < 5) { p.Lean = 30; Legs(p, 7, 13, 14, 11, 30, 20); p.KneeN = p.KneeF = -1; p.Drag = 4; } p.HFX = 8; p.HFY = k < 3 ? 4 : -22; p.EF = -1; p.HatY = 3; }); }
        // the freeze
        yield return Hand(186, 2, 46, p => { Legs(p, -16, 24, 18, 12, 60, 10); Reach(p, 20, 8, 12); p.HatY = 1; });
        yield return Hand(206, 4, 42, p => { p.HFX = -2; Legs(p, -8, 28, 18, 9, 50, 40); Reach(p, 22, 6, 8); });
        var freeze = Hand(224, 5, 33, p => { p.HFX = -7; p.EF = 1; Legs(p, -3, 30, 19, 5, 70, 100); p.KneeN = 1; p.KneeF = -1; p.EN = 1; p.HeadRot = 26; Reach(p, 24, 5, 4); p.HatY = 3; p.Lift = 10; p.Tail = 60; p.Bend = 60; p.Curl = 110; p.Saya = 70; p.Face = FunkyFace.Smirk; });
        yield return Fx(freeze, (g, r) => { Spray(g, r, At(2, 26), .8, -150, 1, 5); Splat(g, At(4, 3), -90, 170, 20, 14, 11); });
        yield return freeze.With(p => { p.HatY = 1; p.Lift = 4; }); yield return freeze.With(p => { p.HatY = 0; p.Lift = 6; p.Curl = 130; }); yield return freeze.With(p => { p.HatY = 0; p.Lift = 6; p.Curl = 140; });
        // and down, one foot after the other
        yield return Hand(288, 4, 27, p => { p.HFX = -16; p.EF = 1; Legs(p, -6, 28, 14, 20, 40, 10); p.HeadRot = 20; Reach(p, 14, -14, -50); p.Tail = 120; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HipX = -4; p.HipY = -20; p.Lean = 46; Feet(p, -20, 0, 20, 8, 0, 0); p.HNX = 20; p.HNY = 2; p.Sword = -30; p.HFX = 6; p.HFY = 18; p.HatY = 3; p.Lift = 4; p.Tail = 225; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.HipY = -21; p.Hat = 5; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 26 frames over 1.00 s (38 ms each); it hits the floor at 0.423 s = frame 11, and again without him doing anything at 0.577 s = frame 15 and 0.769 s = frame 20.
    // Arm out, a finger on his lips. He opens his hand. From then on he is not even looking.
    static IEnumerable<FunkyPose> FinalVerse()
    {
        const double X = 31; // where the blade stands
        FunkyPose Loose(FunkyPose p, double x, double up, double deg, Action<Fig, FunkyRig> after = null, double blade = 1) { var q = Free(p, (g, r) => r.Katana(g, At(x, up), deg, blade)); q.After = after; return q; }
        yield return Rdy(p => { p.HipX = -4; p.HipY = -26; p.Lean = 0; p.HNX = 18; p.HNY = -6; p.Sword = -60; p.HFX = -10; p.HFY = 12; p.HeadRot = 6; p.Face = FunkyFace.Sly; });
        yield return Rdy(p => { p.HipX = -4; p.HipY = -30; p.Lean = -8; Feet(p, -6, 0, 0, 5, 0, 0); p.HNX = 17; p.HNY = -17; p.Sword = -150; p.HFX = 4; p.HFY = 4; p.HeadRot = 6; p.Hat = 4; p.Tail = 175; p.Face = FunkyFace.Sly; });
        // silence. He pinches it by the very end of the hilt.
        var hush = Rdy(p => { p.HipX = 6; p.HipY = -30; p.Lean = -18; Feet(p, -7, 0, 0, 13, 0, 0); p.HNX = 23; p.HNY = -10; p.EN = 1; p.HFX = -13; p.HFY = 12; p.EF = 1; p.HeadRot = 4; p.Hat = 5; p.Tail = 172; p.Bend = 40; p.Curl = 120; p.Face = FunkyFace.Smirk; });
        for (int i = 0; i < 6; i++) { int k = i; var q = hush.With(p => { p.HNY = k == 0 ? -5 : -10; p.HeadRot = k > 2 ? 10 : 4; p.Curl = 120 + (k < 2 ? k * 20 : 40); }); double sway = new[] { 12, -5, 2, 0, 0, 0 }[i]; yield return Fx(q.With(p => { p.Drawn = false; p.HideHilt = true; }), k == 4 ? (g, r) => g.Glint(r.HaN + new Pt(0, 38), 3, White, Cord) : null, (g, r) => r.Katana(g, r.HaN + Dir(90 + sway, 6), 90 + sway)); }
        // lets go
        var let = hush.With(p => { p.PalmN = true; p.Palmed = 60; p.HNY = -12; p.HeadRot = 12; });
        yield return Loose(let, X - 5, 50, 91); yield return Loose(let.With(p => p.HeadRot = 14), X - 2, 46, 90); yield return Loose(let.With(p => { p.HNX = 20; p.HNY = -4; p.HeadRot = 16; }), X, 38, 90);
        // BOOM one, two, three: he folds his arms, the hat comes down
        var fold = Rdy(p => { p.HipX = -3; p.HipY = -29; p.Lean = -8; Feet(p, -12, 0, 0, 9, 0, 0); p.HNX = 14; p.HNY = 5; p.EN = 1; p.HFX = -3; p.HFY = 9; p.EF = 1; p.HeadRot = 16; p.HeadY = 1; p.Hat = 9; p.HatY = -2; p.Tail = 178; p.Bend = 60; p.Curl = 160; p.Face = FunkyFace.Smirk; });
        void Boom(Fig g, int n) { foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 2 + n; i++) { double x = X + s * (5 + i * 7 * (1 + n * .15)); if (x > 91) continue; Pt q = At(x, 3 + (i * 5 + n * 3) % (4 + n * 4)); Rgba k = i % 4 == 0 ? White : i % 4 == 1 ? Cord : i % 4 == 2 ? Mag : Lime; Dab(g, q, k); Dab(g, q + new Pt(1, 0), k); if (i % 2 == 0) { Dab(g, q + new Pt(0, 1), k); Dab(g, q + new Pt(1, 1), k); } } }
        FunkyPose Stuck(FunkyPose p, double tilt, Action<Fig, FunkyRig> after = null, double lift = 0) => Loose(p, X + Dir(270 + tilt).X * 30, 31 + lift, 90 + tilt, after, .92);
        yield return Stuck(let.With(p => { p.HNX = 17; p.HNY = 0; p.HFX = 12; p.HFY = 5; p.HeadRot = 12; p.HatY = 4; p.Hat = -4; p.Lift = 5; p.HipY = -29; }), 0, (g, r) => { Boom(g, 1); g.Glint(At(X, 6), 4, White, Cord); });
        yield return Stuck(fold.With(p => { p.HNX = 16; p.HNY = 2; p.HFX = 6; p.HFY = 8; p.HeadRot = 10; p.HatY = 1; }), 5, (g, r) => Boom(g, 2)); yield return Stuck(fold, -4); yield return Stuck(fold.With(p => p.HeadRot = 20), 2);
        yield return Stuck(fold.With(p => { p.HipY = -27; p.HatY = 5; p.Hat = 0; p.Lift = 8; p.Tail = 200; }), 0, (g, r) => { Boom(g, 3); g.Glint(At(X, 7), 5, White, Cord); });
        yield return Stuck(fold.With(p => { p.HatY = 2; p.Hat = 6; p.Lift = 3; p.Tail = 190; }), -6, (g, r) => Boom(g, 4)); yield return Stuck(fold.With(p => { p.HeadRot = 20; p.Curl = 190; }), 4); yield return Stuck(fold.With(p => { p.HeadRot = 22; p.Curl = 200; }), -2); yield return Stuck(fold.With(p => { p.HeadRot = 22; p.Hat = 11; p.Curl = 200; }), 0);
        yield return Stuck(fold.With(p => { p.HipY = -25; p.HatY = 12; p.Hat = -6; p.Lift = 15; p.Drag = 5; p.Tail = 236; p.Bend = 20; p.Curl = 60; }), 0, (g, r) => { Boom(g, 6); g.Glint(At(X, 9), 7, White, Cord); });
        yield return Stuck(fold.With(p => { p.HipY = -28; p.HatY = 6; p.Hat = 4; p.Lift = 7; p.Drag = 2; p.Tail = 215; }), -7, (g, r) => Boom(g, 8));
        // a toe under the guard
        yield return Loose(fold.With(p => { p.HipX = -4; p.HipY = -27; p.Lean = -18; Feet(p, 21, 18, -40, -4, 0, 0); p.HatY = 1; p.HeadRot = 20; }), X + 3, 46, 62);
        yield return Loose(fold.With(p => { p.HipX = -3; p.Lean = -16; Feet(p, 20, 26, -50, -4, 0, 0); p.HNX = 18; p.HNY = -8; p.HFX = -12; p.HFY = 10; p.HeadRot = 16; }), X + 2, 84, -60);
        yield return Rdy(p => { p.HipX = -3; p.HipY = -28; p.Lean = -4; Feet(p, 2, 6, 10, -2, 0, 0); p.HNX = 18; p.HNY = -17; p.Sword = -70; p.HFX = -12; p.HFY = 10; p.HeadRot = 16; p.Hat = 8; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HeadRot = 8; p.Face = FunkyFace.Smirk; });
    }

    // 18 frames over 0.45 s (25 ms each). The guard stands from frame 1 to 7 (0.2 s). From frame 8 he is open.
    // A flick of the wrist and the blade is simply there. Nothing comes, and he looks a fool.
    static IEnumerable<FunkyPose> Parry()
    {
        var guard = Rdy(p => { p.HipX = -5; p.HipY = -24; p.Lean = -8; Feet(p, -16, 0, 0, 11, 0, 0); p.HNX = 21; p.HNY = 1; p.EN = 1; p.Sword = -98; p.HFX = -14; p.HFY = 7; p.EF = 1; p.HeadRot = -4; p.Hat = 3; p.Tail = 200; p.Bend = 30; p.Curl = 90; p.Face = FunkyFace.Fierce; });
        void Edge(Fig g, FunkyRig r, Rgba c, int from, int to) { for (int i = from; i < to; i++) { Pt q = r.Handle + Dir(Ang(r.Handle, r.Tip), i) + new Pt(3, 0); Dab(g, q, c); } }
        yield return Fx(guard.With(p => { p.HipY = -22; p.HNX = 17; p.HNY = 9; p.Sword = -20; p.Lean = 0; p.Drag = 3; }), (g, r) => Spray(g, r, At(14, 36), 1, 60, -1, 3));
        yield return Fx(guard.With(p => { p.HNX = 23; p.HNY = -1; p.Sword = -104; p.Hat = -5; p.HatY = 1; p.Drag = 3; }), (g, r) => { Spray(g, r, At(18, 40), 1, -20, -1, 3); Edge(g, r, White, 5, 33); });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fx(guard.With(p => { p.Sword += new[] { 3, -1, 0, 0, 0, 1 }[k]; p.HNX += k == 0 ? 1 : 0; p.Curl += k * 8; if (k > 3) p.HNY += k - 3; }), (g, r) => { Edge(g, r, k < 2 ? White : Cord, 5 + k * 2, 33 - k); if (k < 5) g.Glint(r.Handle + Dir(Ang(r.Handle, r.Tip), 8 + k * 6), k == 2 ? 4 : 2, White, Lime); }); }
        // nothing there: the swing goes through, the weight goes after it
        var open = Rdy(p => { p.HipX = 5; p.HipY = -23; p.Lean = 34; Feet(p, -9, 7, 40, 14, 0, 0); p.HNX = 14; p.HNY = 20; p.EN = 1; p.Sword = 66; p.HFX = -20; p.HFY = -12; p.EF = 1; p.HeadRot = -8; p.Hat = -8; p.HatY = 2; p.Lift = 4; p.Tail = 230; p.Bend = 20; p.Curl = 40; p.Face = FunkyFace.Hurt; });
        yield return Rdy(p => { p.HipX = 0; p.HipY = -24; p.Lean = 14; Feet(p, -13, 0, 10, 12, 0, 0); p.HNX = 24; p.HNY = 5; p.Sword = -30; p.HFX = -16; p.HFY = -2; p.Face = FunkyFace.Fierce; });
        yield return open.With(p => { p.HNX = 21; p.HNY = 12; p.Sword = 30; p.Lean = 26; }); yield return open; yield return open.With(p => { p.Lean = 38; p.NY = -11; p.HFY = -16; p.HatY = 0; p.Hat = 6; p.Lift = 0; }); yield return open.With(p => { p.Lean = 36; p.NY = -9; p.HFY = -10; p.HFX = -22; p.Hat = 4; p.HatY = 0; p.Lift = -1; });
        // arms out, chest wide open, catching himself
        var teeter = Rdy(p => { p.HipX = 1; p.HipY = -24; p.Lean = -12; Feet(p, -14, 0, 0, 13, 6, -20); p.HNX = 9; p.HNY = 20; p.Sword = 86; p.HFX = 21; p.HFY = 0; p.PalmF = true; p.HeadRot = 6; p.Hat = 8; p.Tail = 180; p.Bend = 20; p.Curl = 60; p.Face = FunkyFace.Hurt; });
        yield return teeter; yield return teeter.With(p => { p.HipX = -2; p.Lean = -16; p.HFY = -5; p.FY = -8; }); yield return teeter.With(p => { p.Lean = -4; p.FY = -2; p.HFY = 6; p.HNX = 14; p.HNY = 16; p.Sword = 50; });
        yield return Rdy(p => { p.HipY = -22; p.Lean = 14; p.HNX = 16; p.HNY = 14; p.Sword = 6; p.Hat = -4; p.Face = FunkyFace.Sly; }); yield return Ready;
    }

    // 14 frames over 0.35 s (25 ms each). The blow is on the blade in frame 0. Cancels into his next attack at any time.
    // The sword sings, his heels slide a hand's breadth, and his chin goes up: is that all?
    static IEnumerable<FunkyPose> ParryHit()
    {
        var stop = Rdy(p => { p.HipX = -6; p.HipY = -20; p.Lean = -4; Feet(p, -22, 0, 0, 9, 0, 0); p.HNX = 22; p.HNY = -3; p.EN = 1; p.Sword = -80; p.HFX = -19; p.HFY = -8; p.EF = 1; p.HeadRot = -6; p.Drag = -9; p.Lift = 6; p.Hat = 12; p.HatY = 4; p.Tail = 172; p.Bend = 0; p.Curl = 10; p.Face = FunkyFace.Fierce; });
        // the ringing: two ghosts of the blade, closer every frame
        void Ring(Fig g, FunkyRig r, double deg) { double a = Ang(r.Handle, r.Tip); foreach (int s in new[] { -1, 1 }) for (int i = 6; i < 34; i++) if (i % 5 != 0) { Dab(g, r.Handle + Dir(a + s * deg, i), i > 24 ? Lime : i % 2 == 0 ? White : Cord); if (deg > 12) Dab(g, r.Handle + Dir(a + s * deg * .55, i), i % 2 == 0 ? Mag : Cord); } }
        void Skid(Fig g, int k) { Splat(g, At(12, 3), -20, 60, 13 - k * 2, 7 - k, 40 + k); Splat(g, At(-19, 3), -20, 60, 11 - k * 2, 5 - k, 50 + k); }
        yield return Fx(stop, (g, r) => { Ring(g, r, 24); g.Glint(r.Handle + Dir(Ang(r.Handle, r.Tip), 20), 9, White, Cord); Skid(g, 0); });
        yield return Fx(stop.With(p => { p.HipX = -9; p.Lean = -12; p.Sword = -92; p.HNX = 19; p.Drag = -6; p.HatY = 5; p.Hat = 8; }), (g, r) => { Ring(g, r, 18); g.Glint(r.Handle + Dir(Ang(r.Handle, r.Tip), 20), 6, White, Lime); Skid(g, 1); });
        yield return Fx(stop.With(p => { p.HipX = -9; p.HipY = -21; p.Lean = -12; p.Sword = -82; p.HNX = 20; p.Drag = -2; p.Lift = 2; p.HatY = 2; p.Hat = 0; }), (g, r) => { Ring(g, r, 13); Skid(g, 2); });
        // chin up, blade upright beside his face, still humming, the other hand: come on then
        var proud = Rdy(p => { p.HipX = -4; p.HipY = -28; p.Lean = -20; Feet(p, -12, 0, 0, 12, 0, -8); p.HNX = 17; p.HNY = -4; p.EN = 1; p.Sword = -90; p.HFX = -13; p.HFY = 9; p.EF = 1; p.HeadRot = -10; p.Hat = -4; p.Tail = 180; p.Bend = 60; p.Curl = 150; p.Face = FunkyFace.Smirk; });
        for (int i = 0; i < 9; i++) { int k = i; yield return Fx(proud.With(p => { p.HipY += k < 2 ? 3 - k : 0; p.Lean += k < 1 ? 6 : 0; p.Sword += (k % 2 == 0 ? 1 : -1) * Math.Max(0, 4 - k); p.HeadRot = k < 2 ? -4 : -14; if (k > 2) { p.HFX = 21; p.HFY = k is 5 or 8 ? -9 : -3; p.PalmF = true; p.Palmed = k is 5 or 8 ? -60 : 10; } p.Curl += k * 8; }), (g, r) => { if (k < 6) Ring(g, r, 10 - k * 1.4); }); }
        yield return Rdy(p => { p.HipY = -25; p.Lean = 4; p.HNX = 17; p.HNY = 4; p.Sword = -56; p.HeadRot = 0; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }
}
