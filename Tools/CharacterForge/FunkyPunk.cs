using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>Things the rig needs to know for the dirty tricks: where the hat sits and how a sword is held between the teeth.</summary>
public sealed partial class FunkyRig
{
    /// <summary>Where the hat is when it is on his head, and its angle.</summary>
    public (Pt At, double Deg) HatSeat => (HeadAt + new Pt(p.Back ? 0 : .6, -16.5 - p.HatY).Rotate(HeadTurn), p.HeadRot + p.Lean * .25 + p.Roll + (p.Back ? 0 : 5) + p.Hat - p.Drag * .6);
    /// <summary>The corner of the mouth.</summary>
    public Pt Mouthed => HeadAt + new Pt(p.LookBack ? -5 : 5, -1.5).Rotate(HeadTurn);
    /// <summary>A place on the head, measured from the neck, turned with it.</summary>
    public Pt OnHead(double x, double y) => HeadAt + new Pt(x, y).Rotate(HeadTurn);
    void Bitten()
    {
        Katana(Mouthed, p.Sword + p.Roll); Pt m = Mouthed, u = Dir(HeadTurn), n = Dir(HeadTurn - 90);
        g.Add(Mat.Skin, Rgba.Clear, t => { t.Free(FunkyLook.Ink, m - u * 3 - n * 2, m + u * 2.5 - n * 2); t.Dash(FunkyLook.Bone.Hi, FunkyLook.Bone.Mid, 1, m - u * 3 + n * 1.2, m + u * 2.5 + n * 1.2); });
    }
    public static (Pt Tip, Pt Crown, Pt Hat, Pt Foot) Spots(FunkyPose pose)
    {
        var r = new FunkyRig(pose, FunkyLook.Classic); r.Solve(); Pt F(Pt q) => pose.Flip ? q with { X = Width - q.X } : q; return (F(r.Tip), F(r.OnHead(0, -16)), F(r.HatSeat.At), F(r.AnN));
    }
}

/// <summary>
/// What Funky learned from Punk Rat, and why he cannot stop laughing: Docs/Production/12-punk-rat.md. Dirt in the eyes, teeth, headbutts and a hat full of gunpowder.
/// Frame k of n starts at k / n * length, and the counts put that on the hits. The game moves him, so everything happens around his feet.
/// Only torn strokes, grit and small scrap are painted here. The big shapes come from VfxForge, and so does the hat while it flies in Anarchy.
/// </summary>
public static partial class FunkyClips
{
    static readonly Rgba RiotP = Rgba.Hex("A020F0"), Toxic = Rgba.Hex("00FF7A"), AshW = Rgba.Hex("E6E6EE"), Slate = Rgba.Hex("7E7E8F"), Asphalt = Rgba.Hex("3D3D46"), Dirt = Rgba.Hex("B5532A"), Dust = Rgba.Hex("D9B08A");

    static IEnumerable<(string Name, int Fps, IEnumerable<FunkyPose> Poses)> RiotPoses()
    {
        yield return ("remix_cheap_shot", 50, CheapShot()); yield return ("remix_gnaw", 36, Gnaw()); yield return ("remix_dumpster_dive", 50, DumpsterDive());
        yield return ("remix_street_riot", 40, StreetRiot()); yield return ("remix_anarchy", 33, Anarchy()); yield return ("scurry", 50, Scurry()); yield return ("dizzy", 14, Dizzy());
    }
    public static IEnumerable<Clip> Riot(FunkyLook look) => RiotPoses().Select(c => Render(look, c.Name, c.Fps, false, c.Poses));
    static readonly Dictionary<string, int[]> Tricks = new() { ["remix_cheap_shot"] = new[] { 3, 9 }, ["remix_gnaw"] = new[] { 3, 5, 7, 9, 11, 13 }, ["remix_dumpster_dive"] = new[] { 6, 12, 18, 27 }, ["remix_street_riot"] = new[] { 4, 12, 20, 29 }, ["remix_anarchy"] = new[] { 6, 20, 28 }, ["scurry"] = new[] { 1 }, ["dizzy"] = new[] { 9 } };
    public static void MarkTricks() { foreach (var t in Tricks) Contacts[t.Key] = t.Value; }
    /// <summary>Sword point, crown, hat and near foot on every marked frame, in units from the feet.</summary>
    public static IEnumerable<string> TrickSpots()
    {
        string U(Pt q) => $"({(q.X - CX) / 32:0.00}, {(G - q.Y) / 32:0.00})";
        foreach (var c in RiotPoses()) { var p = c.Poses.ToArray(); foreach (int k in Tricks[c.Name]) { var s = FunkyRig.Spots(p[k]); yield return $"{c.Name} frame {k}/{p.Length} at {(double)k / c.Fps:0.000} s: tip {U(s.Tip)} crown {U(s.Crown)} hat {U(s.Hat)} near foot {U(s.Foot)}"; } }
    }

    /// <summary>A stroke torn out of paper, from an angle to the point of the sword: saw teeth along the inside, holes where it is old.</summary>
    static void Tear(Fig g, FunkyRig r, Pt c, double flat, double from, int dir, double w = 6)
    {
        Pt d = r.Tip - c; d = d with { Y = d.Y / flat }; double to = Math.Atan2(d.Y, d.X) * 180 / Math.PI, R = d.Length; while ((to - from) * dir < 0) to += 360 * dir; while ((to - from) * dir > 360) to -= 360 * dir;
        double arc = Math.Abs(to - from) / 180 * Math.PI * R * (1 + flat) / 2; int n = Math.Max(6, (int)(arc * 2.2));
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / n, left = (1 - t) * arc, saw = left % 9 / 9, a = from + (to - from) * t; if (t < .55 && (int)(left / 5) % 3 == 1) continue;
            double wide = w * Math.Pow(t, .8) * (.35 + .65 * saw) * (left < 5 ? .3 + left / 7 : 1);
            for (double q = 0; q < Math.Max(1, wide); q += .5) { Pt o = Dir(a, R - q); Dab(g, c + o with { Y = o.Y * flat }, q < 1.2 && t > .35 ? AshW : q < wide * .62 || t < .35 ? RiotP : Mag); }
        }
    }
    /// <summary>Grit: dirt, never blood. Clods of up to three pixels near the source, dust further out.</summary>
    static void Clods(Fig g, Pt at, double dir, double fan, double reach, int n, int seed)
    {
        var r = new Random(seed * 7919 + 61);
        for (int i = 0; i < n; i++) { double far = .2 + .8 * r.NextDouble(); Pt q = at + Dir(dir + (r.NextDouble() - .5) * fan, reach * far); if (q.Y > G - 3) q = q with { Y = G - 3 }; Rgba k = i % 5 == 0 ? AshW : i % 5 is 1 or 3 ? Dust : i % 5 == 2 ? Dirt : RiotP; Dab(g, q, k); if (far < .75) { Dab(g, q + new Pt(1, 0), k); Dab(g, q + new Pt(0, 1), i % 5 == 0 ? Slate : Dirt); } if (far < .6) { Dab(g, q + new Pt(1, 1), Dirt); if (i % 3 == 0) { Dab(g, q + new Pt(2, 0), k); Dab(g, q + new Pt(2, 1), Dirt); Dab(g, q + new Pt(1, -1), k); } } }
    }
    static Stamp Bit(double x, double y, params string[] rows) => new(new Pt(x, y), new() { ['k'] = FunkyLook.Ink, ['w'] = AshW, ['s'] = Rgba.Hex("B4B4C2"), ['d'] = Slate, ['D'] = Asphalt, ['p'] = RiotP, ['t'] = Toxic, ['r'] = Dirt, ['m'] = Mag, ['y'] = Rgba.Hex("F0E68C"), ['Y'] = White }, rows);
    static readonly Stamp Can = Bit(3.5, 4.5, ".wwwww.", "wsdddsd", "pwppppD", "pwpyppD", "pwppppD", "psppppD", "sdddddD", ".sdddD."), Bone = Bit(5.5, 3.5, "...w.w.w...", "w..s.s.s.ww", "ww.s.s.swkw", ".wwwwwwwwww", "ww.s.s.swww", "w..s.s.s.ww", "...w.w.w..."), Nut = Bit(2.5, 2.5, ".ww.", "wkks", "skkd", ".sd."), Tin = Bit(3, 2, "ww....", ".sswr.", "..ddsr", "....rr"), Spring = Bit(2, 4, "www.", "...w", "sss.", "d...", "sss.", "...w", "dss.");
    static void Piece(Fig g, Stamp s, double x, double up, double deg) => g.Stamp(s, At(x, up), Math.Round(deg / 15) * 15, Mat.Fx, FunkyLook.Ink);
    /// <summary>His hair without the hat: one shaggy mass, long at the back, falling over the brow, every tuft another length.</summary>
    static void Shag(Fig g, FunkyRig r, double come, double len, int n) => g.Add(Mat.Fur, FunkyLook.Fur.Line, t =>
    {
        double[] cut = { .75, 1, .7, 1.15, .8, 1.05, .6, .85 }; var tips = new List<(Pt, Pt)>();
        for (int i = 0; i < 8; i++)
        {
            double k = i / 7.0, a = come + (k - .5) * 88, l = 4 + len * cut[(i + n / 2) % 8], wave = ((n + i) % 3 - 1) * 16; Pt s = r.OnHead(-7 + k * 11, -8 - Math.Sin(k * Math.PI) * 4), m = s + Dir(a, l * .55), e = m + Dir(a + wave + (k - .5) * 30, l * .55);
            t.Ribbon(new[] { s, m, e }, 3.4, 2.4, .4); tips.Add((s, m));
        }
        t.Form(FunkyLook.Fur, 1, 1); foreach (var (s, m) in tips) t.Stroke(FunkyLook.Fur.Dark, s, m);
    });
    /// <summary>Red paper roll on the hat, fuse burning.</summary>
    static readonly Stamp Cracker = Bit(2, 8, "mmm.", "mYm.", "mmm.", "yyy.", "mmm.", "mYm.", "mmm.", "kkk.");
    static void Lit(Fig g, Pt hat, double deg, int k)
    {
        Pt root = hat + new Pt(4, -5).Rotate(deg); double a = Math.Round((deg + 14) / 5) * 5; g.Stamp(Cracker, root, a, Mat.Fx, FunkyLook.Ink); Pt f = root + new Pt(-.5, -10).Rotate(a);
        if (k < 0) return; g.C.Set((int)f.X, (int)f.Y + 1, Slate); g.Glint(f + new Pt(k % 2, -1), k % 2 == 0 ? 3 : 2, White, k % 2 == 0 ? Toxic : Gold);
    }
    /// <summary>Smoke in flat rings with a gap, one step at a time.</summary>
    static void Puff(Fig g, Pt c, double r, Rgba k, Rgba shade) { for (int y = (int)(c.Y - r); y <= c.Y + r; y++) for (int x = (int)(c.X - r); x <= c.X + r; x++) { double u = x + .5 - c.X, v = y + .5 - c.Y; if (u * u + v * v < r * r) Dab(g, new Pt(x, y), u + v > r * .35 ? shade : k); } }

    // 17 frames over 0.34 s (20 ms each); the kick is at 0.06 s = frame 3, the stab at 0.18 s = frame 9.
    // Looks at the sky, whistles, kicks dirt in their face, turns his head away as if it had been somebody else, and stabs from behind his own back.
    static IEnumerable<FunkyPose> CheapShot()
    {
        void Sweet(FunkyPose p) { p.HNX = -13; p.HNY = 12; p.EN = 1; p.Sword = 208; p.SwordFront = false; } // the sword is behind his back, nobody has seen it
        yield return Rdy(p => { Sweet(p); p.HipX = -2; p.HipY = -28; p.Lean = -8; Feet(p, -13, 3, 30, 7, 0, 0); p.HFX = 8; p.HFY = 14; p.LookBack = true; p.HeadRot = -8; p.Hat = 6; p.Tail = 170; p.Bend = 60; p.Curl = 190; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { Sweet(p); p.HipX = -3; p.HipY = -25; p.Lean = 12; Feet(p, -21, 5, 62, 4, 0, 0); p.HFX = 17; p.HFY = 4; p.LookBack = true; p.HeadRot = 0; p.Tail = 190; p.Bend = 40; p.Curl = 120; p.Face = FunkyFace.Smirk; });
        yield return Fx(Rdy(p => { Sweet(p); p.HipX = -4; p.HipY = -25; p.Lean = -6; Feet(p, 6, 2, 10, -1, 0, 0); p.HFX = 14; p.HFY = -8; p.HeadRot = 4; p.Drag = 4; p.Tail = 200; p.Bend = 20; p.Curl = 60; p.Face = FunkyFace.Cackle; }), (g, r) => Clods(g, At(10, 3), -14, 40, 16, 10, 1));
        var kick = Rdy(p => { Sweet(p); p.HipX = -7; p.HipY = -24; p.Lean = -40; Feet(p, 21, 21, -44, -6, 0, 0); p.KneeN = -1; p.HFX = -3; p.HFY = -20; p.EF = 1; p.PalmF = true; p.Palmed = -20; p.HeadRot = 18; p.Hat = 8; p.HatY = 3; p.Drag = -5; p.Lift = 6; p.Tail = 214; p.Bend = -20; p.Curl = 60; p.FootTop = true; p.Face = FunkyFace.Cackle; });
        yield return Fx(kick, (g, r) => Clods(g, r.AnN + new Pt(6, 2), -4, 50, 48, 46, 2)); yield return Fx(kick.With(p => { p.NY = -26; p.NX = 19; p.HipY = -25; p.HatY = 4; }), (g, r) => Clods(g, r.AnN + new Pt(20, 6), 8, 70, 42, 20, 3));
        yield return Fx(kick.With(p => { p.NY = -15; p.NX = 17; p.NR = -20; p.HatY = 1; p.Hat = 0; p.Lift = 0; p.Lean = -26; p.Drag = 0; }), (g, r) => Clods(g, At(46, 14), 20, 80, 24, 9, 4));
        // who, me?
        yield return Rdy(p => { Sweet(p); p.HipX = -5; p.HipY = -23; p.Lean = -8; Feet(p, 9, 3, -10, -9, 0, 0); p.HFX = -8; p.HFY = 10; p.LookBack = true; p.HeadRot = 2; p.Hat = -6; p.Tail = 195; p.Bend = 40; p.Curl = 120; p.Face = FunkyFace.Sly; });
        yield return Rdy(p => { Sweet(p); p.HipX = -6; p.HipY = -17; p.Lean = 6; Feet(p, 8, 0, 0, -16, 0, 0); p.HNX = -16; p.HNY = 9; p.Sword = 190; p.HFX = -16; p.HFY = 6; p.EF = 1; p.LookBack = true; p.HeadRot = 2; p.Hat = 4; p.Tail = 215; p.Bend = 20; p.Curl = 90; p.Face = FunkyFace.Sly; });
        yield return Rdy(p => { Sweet(p); p.HipX = -4; p.HipY = -14; p.Lean = 0; Feet(p, 12, 0, 0, -18, 0, 10); p.HNX = -10; p.HNY = 16; p.Sword = 178; p.HFX = -18; p.HFY = -2; p.EF = 1; p.LookBack = true; p.HeadRot = 0; p.Tail = 225; p.Bend = 10; p.Curl = 60; p.Face = FunkyFace.Smirk; });
        // the blade comes out under his arm, his nose points the other way
        var stab = Rdy(p => { p.HipX = 4; p.HipY = -13; p.Lean = -22; Feet(p, 22, 0, 0, -20, 0, 34); p.SwordFront = false; p.HNX = 24; p.HNY = 6; p.EN = 1; p.Sword = 3; p.HFX = -20; p.HFY = -9; p.EF = 1; p.PalmF = true; p.Palmed = -70; p.LookBack = true; p.HeadRot = -6; p.Drag = 7; p.Lift = 7; p.Hat = -6; p.HatY = 3; p.Tail = 232; p.Bend = -20; p.Curl = -20; p.Face = FunkyFace.Tongue; });
        yield return Fx(stab, (g, r) => { Pt t = r.Tip; for (int i = 0; i < 7; i++) { double a = -96 + i * 32, len = i == 3 ? 15 : i % 2 == 0 ? 11 : 7; for (double k = 3; k < len; k += .5) for (double s = -(len - k) * .16; s <= (len - k) * .16; s += .5) Dab(g, t + Dir(a, k) + Dir(a + 90, s), k < len * .5 ? AshW : i % 2 == 0 ? Mag : RiotP); } foreach (int s in new[] { -5, 5 }) for (int k = 0; k < 20; k++) if (k % 7 != 3) Dab(g, t + new Pt(-10 - k, s), k < 7 ? AshW : RiotP); });
        yield return stab.With(p => { p.HipX = 6; p.HNX = 25; p.HatY = 1; p.Hat = 0; p.Drag = 3; p.Lift = 2; }); yield return stab.With(p => { p.HipX = 5; p.Sword = -4; p.HeadRot = 4; p.HatY = 0; p.Drag = 0; p.Lift = 0; }); yield return stab.With(p => { p.HipX = 4; p.Sword = 7; p.HeadRot = -4; p.HatY = 0; p.Drag = -1; p.Lift = -2; p.HNX = 22; });
        // cannot believe that worked
        yield return Rdy(p => { p.HipX = 1; p.HipY = -19; p.Lean = -6; Feet(p, 13, 0, 0, -14, 0, 10); p.HNX = 17; p.HNY = 10; p.Sword = 24; p.HFX = -2; p.HFY = 6; p.HeadRot = -4; p.Hat = 6; p.Tail = 205; p.Face = FunkyFace.Cackle; });
        yield return Rdy(p => { p.HipX = -2; p.HipY = -23; p.Lean = 14; Feet(p, 4, 4, 0, -10, 0, 0); p.HNX = 15; p.HNY = 13; p.Sword = 30; p.HFX = 11; p.HFY = -5; p.EF = -1; p.HeadRot = 8; p.Hat = 6; p.Face = FunkyFace.Cackle; }); yield return Rdy(p => { p.HipY = -22; p.HFX = 12; p.HFY = -6; p.EF = -1; p.HeadRot = 0; p.Face = FunkyFace.Cackle; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 18 frames over 0.50 s (28 ms each); the cuts are at 0.083, 0.139, 0.194, 0.250, 0.306 and 0.361 s = frames 3, 5, 7, 9, 11 and 13.
    // Sword between the teeth, down on all fours, and the head does the work. Every cut is another silhouette: long, arched, on the shoulder, on the hands, in the air, upright.
    static IEnumerable<FunkyPose> Gnaw()
    {
        FunkyPose All4(double hx, double hup, double lean, double hn, double hf, double sword, Action<FunkyPose> f) => Rdy(p => { p.Held = Grip.Teeth; p.HipX = hx; p.HipY = -hup; p.Lean = lean; p.NPlant = p.FPlant = true; p.HNX = hn; p.HNY = 0; p.HFX = hf; p.HFY = 0; p.EN = 1; p.EF = 1; p.Sword = sword; p.HeadRot = -lean * .25; p.Saya = 30; p.Face = FunkyFace.Fierce; f(p); });
        void Bite(Fig g, FunkyRig r, double from, int dir, int seed) { Tear(g, r, r.Mouthed, 1, from, dir, 7); Clods(g, At(-20, 3), 195, 50, 13, 5, seed); }
        yield return Rdy(p => { p.Held = Grip.Teeth; p.HipX = -6; p.HipY = -21; p.Lean = 30; Feet(p, -18, 0, 10, 8, 0, 0); p.HNX = 17; p.HNY = -7; p.EN = 1; p.Sword = -52; p.HFX = 14; p.HFY = 6; p.HeadRot = -6; p.Hat = 6; p.Tail = 205; p.Bend = 50; p.Curl = 160; p.Face = FunkyFace.Fierce; });
        yield return All4(-14, 23, 64, 12, 22, 56, p => { Feet(p, -26, 6, 50, -8, 0, 10); p.Drag = 4; p.HatY = 3; p.Tail = 220; p.Bend = 20; p.Curl = 60; });
        yield return All4(-13, 15, 66, 6, 15, 74, p => { Feet(p, -26, 0, 20, -14, 0, 0); p.HeadRot = 10; p.Tail = 240; p.Bend = 20; p.Curl = 40; p.Lift = 3; });
        // 1: long
        yield return Fx(All4(-14, 19, 78, 6, 28, -26, p => { Feet(p, -42, 3, 70, -24, 0, 40); p.HeadRot = -44; p.HatY = 4; p.Hat = -8; p.Drag = 8; p.Lift = 4; p.Tail = 200; p.Bend = 0; p.Curl = -30; }), (g, r) => Bite(g, r, 88, -1, 1));
        yield return All4(-13, 25, 74, 2, 18, 150, p => { Feet(p, -20, 9, 40, 0, 6, 20); p.Blade = .55; p.LookBack = true; p.HeadRot = -10; p.HatY = 3; p.Lift = 4; p.Tail = 245; p.Bend = -20; p.Curl = 60; });
        // 2: arched like a cat
        yield return Fx(All4(-9, 33, 96, 12, 20, 36, p => { Feet(p, -14, 0, 10, -4, 0, 20); p.HeadRot = 0; p.HatY = 2; p.Hat = -6; p.Lift = 6; p.Tail = 285; p.Bend = 10; p.Curl = 30; }), (g, r) => Bite(g, r, -86, 1, 2));
        yield return All4(-14, 24, 84, 6, 20, 78, p => { Feet(p, -30, 4, 60, -12, 0, 20); p.Blade = .6; p.HeadRot = 16; p.Tail = 250; p.Bend = 40; p.Curl = 120; });
        // 3: one shoulder on the floor, backside in the air
        yield return Fx(All4(-13, 24, 112, 16, 2, -14, p => { Feet(p, -28, 0, 30, -8, 0, 10); p.HeadRot = -58; p.Hat = 6; p.Lift = 8; p.Drag = 3; p.Tail = 262; p.Bend = 60; p.Curl = -80; }), (g, r) => { Tear(g, r, At(8, 16), .42, 172, -1, 6); Clods(g, r.Tip, -30, 80, 14, 8, 3); });
        yield return All4(-10, 28, 88, 8, 16, -100, p => { Feet(p, -30, 14, 70, -20, 6, 60); p.Blade = .6; p.HeadRot = -20; p.HatY = 3; p.Drag = 3; p.Tail = 230; p.Bend = 20; p.Curl = 60; });
        // 4: kicks out behind like a donkey
        yield return Fx(All4(-6, 34, 116, 10, 18, 22, p => { Feet(p, -34, 44, 118, -30, 33, 96); p.KneeN = -1; p.HeadRot = -36; p.HatY = 5; p.Hat = -10; p.Lift = -4; p.Drag = 5; p.Tail = 225; p.Bend = -50; p.Curl = -60; }), (g, r) => Bite(g, r, -110, 1, 4));
        yield return All4(-12, 21, 70, 10, 24, 166, p => { Feet(p, -22, 10, 40, -8, 0, 0); p.Blade = .55; p.LookBack = true; p.HeadRot = 0; p.HatY = 4; p.Hat = 8; p.Lift = 8; p.Tail = 215; p.Bend = 60; p.Curl = 160; });
        // 5: a pounce, nothing on the floor any more
        yield return Fx(Rdy(p => { p.Held = Grip.Teeth; p.HipX = -14; p.HipY = -36; p.OffY = -5; p.Lean = 78; Legs(p, -27, -2, -22, 13, 110, 90); p.HNX = 20; p.HNY = 9; p.HFX = 21; p.HFY = -8; p.EN = -1; p.EF = -1; p.PalmN = p.PalmF = true; p.Palmed = 70; p.HeadRot = -30; p.Hat = -14; p.HatY = 7; p.Sword = 12; p.Drag = 9; p.Lift = 5; p.Saya = 14; p.Tail = 150; p.Bend = 40; p.Curl = 120; p.Face = FunkyFace.Fierce; }), (g, r) => { Tear(g, r, r.Mouthed, .85, -140, 1, 7); Clods(g, At(-24, 3), 200, 60, 16, 7, 5); });
        yield return Rdy(p => { p.Held = Grip.Teeth; p.Back = true; p.Blade = .5; p.HipX = -6; p.HipY = -18; p.Lean = 26; Feet(p, -18, 0, 20, 8, 0, 0); p.HNX = 10; p.HNY = 20; p.HFX = 16; p.HFY = 14; p.Sword = 60; p.Drag = -5; p.Lift = 5; p.HatY = 3; p.Tail = 60; p.Bend = 40; p.Curl = 60; });
        // 6: up on the hind legs, claws out, and the whole neck behind it
        yield return Fx(Rdy(p => { p.Held = Grip.Teeth; p.HipX = 2; p.HipY = -27; p.Lean = 14; Feet(p, -14, 4, 50, 15, 0, 0); p.HNX = 18; p.HNY = -13; p.EN = 1; p.HFX = 20; p.HFY = 3; p.EF = -1; p.PalmN = p.PalmF = true; p.Palmed = 60; p.Sword = -34; p.HeadRot = -22; p.HatY = 6; p.Hat = -14; p.Drag = 6; p.Lift = 8; p.Tail = 215; p.Bend = 0; p.Curl = 30; p.Face = FunkyFace.Fierce; }), (g, r) => { Bite(g, r, 104, -1, 6); });
        yield return Rdy(p => { p.Held = Grip.Teeth; p.HipX = 1; p.HipY = -25; p.Lean = 8; Feet(p, -12, 0, 10, 13, 0, 0); p.HNX = 14; p.HNY = -4; p.HFX = 15; p.HFY = 8; p.PalmN = p.PalmF = true; p.Palmed = 60; p.Sword = -46; p.HeadRot = -10; p.HatY = 2; p.Hat = 6; p.Tail = 205; p.Bend = 40; p.Curl = 90; p.Face = FunkyFace.Fierce; });
        // takes it out, spits, wipes his mouth
        yield return Fx(Rdy(p => { p.HipX = -2; p.HipY = -25; p.Lean = 14; p.HNX = 18; p.HNY = -2; p.Sword = -44; p.HFX = 9; p.HFY = -6; p.EF = -1; p.HeadRot = 6; p.Hat = 4; p.Face = FunkyFace.Tongue; }), (g, r) => { for (int i = 0; i < 3; i++) Dab(g, r.Mouthed + new Pt(8 + i * 3, i * i * .7), i == 1 ? Slate : AshW); });
        yield return Rdy(p => { p.HipY = -23; p.HFX = 11; p.HFY = -7; p.EF = -1; p.HeadRot = 0; p.Hat = -4; p.Face = FunkyFace.Cackle; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    /// <summary>Lays the finished picture flat, as if it were turning on a plate seen from slightly above. The outline is taken off first and drawn again afterwards, so it stays one pixel wide.</summary>
    static void Plate(Fig g, double k, double upC, double lean)
    {
        Rgba ink = FunkyLook.Ink; var s = new PixelCanvas(g.W, g.H); Array.Copy(g.C.Px, s.Px, s.Px.Length); var m = (Mat[])g.M.Clone(); var order = new int[g.Order.Length];
        for (int y = 0; y < g.H; y++) for (int x = 0; x < g.W; x++) if (g.C.Get(x, y) == ink && (g.C.Get(x - 1, y).A == 0 || g.C.Get(x + 1, y).A == 0 || g.C.Get(x, y - 1).A == 0 || g.C.Get(x, y + 1).A == 0)) s.Px[y * g.W + x] = Rgba.Clear;
        Array.Clear(g.C.Px); Array.Clear(g.M); double cy = G - upC;
        for (int y = 0; y < G - 1; y++) for (int x = 1; x < g.W - 1; x++)
        {
            double v = (y + .5 - cy - (x + .5 - CX) * lean) / k; int sy = (int)Math.Floor(cy + v); if (sy < 0 || sy >= g.H) continue; Rgba c = s.Get(x, sy); int at = sy;
            // of the rows that fall together the brightest wins: blades and hat brims must not blink
            Rgba other = s.Get(x, sy + 1); if (other.A > 0 && (c.A == 0 || other.R + other.G + other.B > c.R + c.G + c.B + 160)) { c = other; at++; }
            if (c.A > 0) { g.C.Px[y * g.W + x] = c; g.M[y * g.W + x] = m[at * g.W + x]; order[y * g.W + x] = g.Order[at * g.W + x]; }
        }
        g.C.Outline(ink); g.ClearBelow(G); g.Bent(order, q => new(q.X, cy + (q.Y - cy) * k + (q.X - CX) * lean));
    }

    // 36 frames over 0.72 s (20 ms each); the sword comes past the front at 0.12, 0.24 and 0.36 s = frames 6, 12 and 18, the crash is at 0.54 s = frame 27. The game carries him.
    // Thrown like a pan lid: flat on the air, arms, legs, tail and sword sticking out everywhere. Then the turning runs out and he finds the bins with his face.
    static IEnumerable<FunkyPose> DumpsterDive()
    {
        FunkyPose Disc(int step, double up, double tilt, double open, FunkyFace face)
        {
            double a = step * 60 - 24; bool back = step / 3 % 2 == 1 && step % 3 != 0; // head goes round, sword 24 degrees ahead of it: at step 0, 6 and 12 it points at the enemy
            var q = Spin(Rdy(p =>
            {
                p.HipX = 0; p.HipY = -26; p.Lean = 0; p.FootTop = false; double w = open * Math.PI / 180, z = Sin(step / 4.0) * 5; Legs(p, -Math.Sin(w) * 29 - z, Math.Cos(w) * 29, Math.Sin(w) * 29, Math.Cos(w) * 27 + z, 70, -30); p.KneeN = 1; p.KneeF = -1;
                p.HFX = -22; p.HFY = -8 + z; p.EF = -1; p.PalmF = true; p.Palmed = -80; p.HeadRot = 0; p.Hat = -5; p.HatY = 1.5; p.Lift = 3; p.Saya = 74; p.Tail = 172; p.Bend = 30 + z * 4; p.Curl = 40; p.Face = face; p.Back = back;
            }), a + 90, 0, up); Pt h = Dir(a + 24, 24); q.EN = 1; Reach(q, h.X, h.Y, a + 24); q.SwordFront = !back;
            return Fx(q, (g, r) => { Plate(g, .6, 38 + up, tilt); Whirl(g, up, step, tilt); });
        }
        void Whirl(Fig g, double up, int step, double tilt) { for (int i = 5; i < 420; i++) { double t = i / 420.0; Pt o = Dir(step * 60 - t * 190); if (t > .3 && i / 22 % 3 == 1) continue; double w = Math.Max(1, (1 - t) * 6 * (.3 + .7 * (i % 26 / 26.0))) * (i < 14 ? .5 : 1); for (double k = 0; k < w; k += .5) { Pt e = o * (57 - k); Dab(g, At(0, 38 + up) + new Pt(e.X, e.Y * .55 + e.X * tilt), k < 1 && t < .6 ? AshW : k < w * .6 || t > .6 ? RiotP : Mag); } } }
        yield return Rdy(p => { p.HipX = -6; p.HipY = -14; p.Lean = 46; Feet(p, -18, 0, 14, 8, 0, 0); p.HNX = -18; p.HNY = 6; p.EN = 1; p.Sword = 186; p.SwordFront = false; p.HFX = -10; p.HFY = -4; p.HeadRot = -14; p.Tail = 230; p.Bend = 40; p.Curl = 140; p.Hat = 6; p.Face = FunkyFace.Cackle; });
        yield return Rdy(p => { p.HipX = -4; p.HipY = -31; p.OffY = -2; p.Lean = 28; Legs(p, -14, 25, 8, 16, 70, 30); p.HNX = -10; p.HNY = -20; p.EN = -1; p.Sword = 220; p.SwordFront = false; p.HFX = 19; p.HFY = -13; p.PalmF = true; p.HeadRot = -4; p.Lift = -4; p.Tail = 200; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Cackle; });
        for (int i = -4; i < 14; i++) { int k = i; yield return Disc(((k % 18) + 18) % 18, 6 + 6 * Sin((k + 4) / 40.0), -.1 + .18 * Sin((k + 4) / 13.0), 34 + 8 * Sin(k / 5.0), k < 4 ? FunkyFace.Cackle : FunkyFace.Fierce); }
        // the plate tips over: that was not part of the plan
        FunkyPose Lost(double roll, double up, double hand, Action<FunkyPose> f) { var q = Spin(Rdy(p => { p.HipX = 0; p.HipY = -22; p.Lean = 14; Legs(p, -20, 18, 16, 14, 60, 0); p.HFX = 19; p.HFY = -12; p.PalmF = true; p.HeadRot = 0; p.HatY = 5; p.Hat = -10; p.Lift = 6; p.Saya = 60; p.Tail = 200; p.Bend = 80; p.Curl = 120; p.Face = FunkyFace.Hurt; f(p); }), roll, 0, up); Pt h = Dir(hand, 23); Reach(q, h.X, h.Y, hand + 10); return q; }
        yield return Lost(30, 20, -40, p => { }); yield return Lost(70, 22, 30, p => { Legs(p, -8, 24, 20, 6, 40, -20); p.Bend = 20; }); yield return Lost(104, 21, 70, p => { Legs(p, -22, 10, 4, 24, 80, 30); p.HFY = 4; });
        yield return Lost(128, 18, 20, p => { Legs(p, -4, 26, 21, 10, 40, -10); p.Bend = -30; p.HFX = 21; }); yield return Lost(146, 13, 60, p => { Legs(p, -20, 16, 12, 22, 70, 10); p.HFY = -20; }); yield return Lost(158, 8, 36, p => { Legs(p, -12, 24, 20, 14, 60, 0); p.Bend = 0; p.HFY = -18; });
        yield return Lost(166, 3, 44, p => { Legs(p, -16, 22, 14, 22, 60, 10); p.HFX = 12; p.HFY = -20; p.HatY = 2; });
        // face first. The hat takes most of it.
        FunkyPose Heap(double lean, double hx, double hup, Action<FunkyPose> f) => Rdy(p => { p.HipX = hx; p.HipY = -hup; p.Roll = 0; p.Lean = lean; p.HeadRot = 0; p.HNX = 19; p.HNY = 8; p.Sword = 32; p.HFX = 12; p.HFY = 14; p.PalmF = true; p.Palmed = 80; p.Hat = -14; p.HatY = -3; p.Saya = 66; p.Tail = 250; p.Bend = 20; p.Curl = 40; p.Lift = 4; p.Face = FunkyFace.Hurt; f(p); });
        void Junk(Fig g, int k) { double t = .35 + k * .3; (Stamp s, double vx, double vy, double w)[] o = { (Can, -34, 74, 100), (Nut, 40, 62, 70), (Bone, 22, 92, -120), (Tin, -52, 46, 90), (Spring, 54, 40, 140), (Nut, -14, 58, 50), (Tin, 8, 50, -90), (Can, 62, 66, 120), (Bone, -58, 78, 100), (Can, 16, 104, -80) }; for (int i = 0; i < 9 && k < 4; i++) { double s = i % 2 == 0 ? 1 : -1, x = 12 + s * (14 + i * 3 + k * 7), r = 8 - k * 1.7 - i * .45; if (r > 1) Puff(g, At(x, 3 + i % 3 * 3 + k * 2), r, Rgba.Hex("B9A58C"), Rgba.Hex("7D6A5C")); } foreach (var b in o) { double up = 8 + b.vy * t - 46 * t * t; if (up > 3 && Math.Abs(6 + b.vx * t * 1.35) < 86) Piece(g, b.s, 6 + b.vx * t * 1.35, up, b.w * t); } }
        yield return Fx(Heap(142, 0, 36, p => { Feet(p, -20, 62, 130, 16, 58, 40); p.KneeN = 1; p.KneeF = -1; p.Lift = 14; p.Tail = 280; }), (g, r) => { Clods(g, At(8, 4), -90, 170, 42, 30, 20); }, (g, r) => Junk(g, 0));
        yield return Fx(Heap(146, 0, 34, p => { Feet(p, -24, 58, 120, 22, 54, 30); p.KneeN = 1; p.KneeF = -1; p.Lift = 10; p.Tail = 300; p.Bend = -20; }), (g, r) => Clods(g, At(8, 7), -90, 180, 48, 16, 21), (g, r) => Junk(g, 1));
        yield return Fx(Heap(150, 0, 34, p => { Feet(p, -14, 63, 150, 12, 62, 100); p.KneeN = 1; p.KneeF = -1; p.Lift = 4; p.Tail = 290; p.Bend = 30; }), null, (g, r) => Junk(g, 2)); yield return Fx(Heap(146, -2, 33, p => { Feet(p, -26, 54, 120, 4, 64, 90); p.KneeN = 1; p.KneeF = -1; p.Tail = 270; p.Bend = 60; p.Curl = 90; }), null, (g, r) => Junk(g, 3));
        // rolls out over his back and sits there with a fish on his head
        void Fish(Fig g, FunkyRig r, double lift, double deg) { var (h, a) = r.HatSeat; g.Stamp(Bone, h + new Pt(0, -12 - lift).Rotate(a), Math.Round((a + deg) / 15) * 15, Mat.Fx, FunkyLook.Ink); }
        yield return Spin(Tuck.With(p => { p.Drawn = true; p.HNX = 18; p.HNY = 2; p.Sword = -20; p.Hat = -5; p.HatY = 0; p.Face = FunkyFace.Hurt; }), 262, 0, 2);
        var sit = Rdy(p => { p.HipX = -7; p.HipY = -7; p.Lean = -8; Feet(p, 15, 0, -40, 21, 3, -52); p.KneeN = p.KneeF = -1; p.NPlant = false; p.HNX = 19; p.HNY = 8; p.Sword = -58; p.FPlant = true; p.HFX = -24; p.HFY = 0; p.EF = 1; p.HeadRot = 6; p.HatY = 0; p.Hat = 4; p.Saya = -4; p.Tail = 190; p.Bend = 30; p.Curl = 120; p.Face = FunkyFace.Hurt; });
        yield return Fx(sit.With(p => { p.Lift = 7; p.HatY = 4; }), null, (g, r) => Fish(g, r, 12, 40)); yield return Fx(sit, null, (g, r) => Fish(g, r, 1, 0)); yield return Fx(sit.With(p => { p.Face = FunkyFace.Cackle; p.HeadRot = -4; p.HipY = -10; Feet(p, 9, 0, 0, 16, 0, 0); }), null, (g, r) => Fish(g, r, 0, 10));
        yield return Fx(Rdy(p => { p.HipY = -22; p.Hat = -8; p.HeadRot = -4; p.Face = FunkyFace.Cackle; }), null, (g, r) => Fish(g, r, 7, -50));
    }

    // 37 frames over 0.925 s (25 ms each); he goes through at 0.10 s = frame 4, back at 0.30 s = frame 12, spins at 0.50 s = frame 20, headbutts at 0.725 s = frame 29.
    // The clip turns him round by itself for the way back (frames 9 to 17) and faces forward again from frame 18, so the game keeps one facing from start to end.
    static IEnumerable<FunkyPose> StreetRiot()
    {
        FunkyPose Left(FunkyPose q) { q.Flip = !q.Flip; return q; }
        void Streaks(Fig g, double x, double low, int k, int dir) { for (int i = 0; i < 5; i++) { double len = 12 + (i * 7 + k * 5) % 13, y = low + i * 9; for (int j = 0; j < len; j++) if ((j + i) % 9 != 4) { Dab(g, At(x - dir * (j + (i * 5 + k * 9) % 12), y), i % 2 == 0 ? RiotP : i == 1 ? Mag : AshW); if (i == 2) Dab(g, At(x - dir * (j + (i * 5 + k * 9) % 12), y + 1), RiotP); } } }
        // paws the ground like a very small bull
        yield return Rdy(p => { p.HipX = -7; p.HipY = -19; p.Lean = 40; Feet(p, -14, 4, 30, 6, 0, 0); p.HNX = -14; p.HNY = 8; p.Sword = 196; p.SwordFront = false; p.HFX = 15; p.HFY = 6; p.HeadRot = 6; p.Hat = 6; p.Tail = 220; p.Bend = 40; p.Curl = 120; p.Face = FunkyFace.Cackle; });
        yield return Fx(Rdy(p => { p.HipX = -9; p.HipY = -16; p.Lean = 50; Feet(p, -29, 3, 50, 4, 0, 0); p.HNX = -17; p.HNY = 4; p.Sword = 200; p.SwordFront = false; p.HFX = 17; p.HFY = 12; p.HeadRot = 10; p.Hat = 8; p.Tail = 235; p.Bend = 20; p.Curl = 60; p.Face = FunkyFace.Fierce; }), (g, r) => Clods(g, At(-30, 3), 200, 40, 16, 8, 30));
        yield return Rdy(p => { p.HipX = -9; p.HipY = -14; p.Lean = 56; Feet(p, -18, 0, 20, 6, 0, 0); p.HNX = -18; p.HNY = 2; p.Sword = 192; p.SwordFront = false; p.HFX = 14; p.HFY = 15; p.HeadRot = 0; p.Hat = 4; p.Tail = 240; p.Bend = 0; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        yield return Fx(Rdy(p => { p.HipX = -4; p.HipY = -18; p.Lean = 62; Feet(p, -30, 6, 60, 12, 6, -10); p.HNX = -10; p.HNY = 18; p.Sword = 170; p.HFX = -16; p.HFY = -8; p.EF = 1; p.HeadRot = -14; p.Drag = 8; p.Tail = 195; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; }), (g, r) => Clods(g, At(-28, 3), 195, 50, 20, 12, 31));
        // one: under everything, legs like a wheel, blade at shin height
        FunkyPose Low(int k) => Fx(Rdy(p => { double c = k * 100; p.HipX = -8; p.HipY = -15 - k % 2 * 2; p.Lean = 74; Feet(p, -8 + 21 * Math.Cos((c + 180) * Math.PI / 180), Math.Max(0, 9 * Math.Sin(c * Math.PI / 180) + 3), 40, -4 + 21 * Math.Cos(c * Math.PI / 180), Math.Max(0, -9 * Math.Sin(c * Math.PI / 180) + 3), 10); p.HNX = 22; p.HNY = 11; p.Sword = k == 0 ? 6 : -2; p.HFX = -22; p.HFY = -4 - k * 2; p.EF = 1; p.HeadRot = -34; p.HatY = 2; p.Hat = -6; p.Drag = 13 - k; p.Lift = 3; p.Saya = 8; p.Tail = 186; p.Bend = 0; p.Curl = k * 20 - 20; p.Face = FunkyFace.Cackle; }), (g, r) => { Streaks(g, -34, 6, k, 1); if (k == 0) Tear(g, r, At(6, 22), .3, 190, -1, 6); });
        for (int i = 0; i < 4; i++) yield return Low(i);
        // brakes on both heels, head already looking back
        yield return Fx(Rdy(p => { p.HipX = -8; p.HipY = -17; p.Lean = -30; Feet(p, 12, 0, -10, 20, 3, -30); p.HNX = 10; p.HNY = 17; p.Sword = 30; p.HFX = -20; p.HFY = -6; p.LookBack = true; p.HeadRot = 0; p.HatY = 2; p.Hat = 12; p.Drag = -8; p.Lift = 4; p.Tail = 190; p.Bend = -40; p.Curl = -40; p.Face = FunkyFace.Tongue; }), (g, r) => Clods(g, At(22, 3), -20, 50, 20, 12, 32));
        // and leaves the ground, feet first
        yield return Left(Rdy(p => { p.HipX = -4; p.HipY = -14; p.Lean = 34; Feet(p, -16, 0, 14, 8, 0, 0); p.HNX = -14; p.HNY = 12; p.Sword = 170; p.HFX = -14; p.HFY = 2; p.HeadRot = -8; p.Tail = 235; p.Bend = 20; p.Curl = 60; p.Face = FunkyFace.Cackle; }));
        yield return Left(Rdy(p => { p.HipX = -2; p.HipY = -34; p.OffY = -5; p.Lean = -10; Legs(p, -6, 24, 13, 9, 60, 10); p.HNX = -18; p.HNY = -8; p.EN = -1; p.Sword = 200; p.SwordFront = false; p.HFX = 14; p.HFY = -16; p.HeadRot = 0; p.Lift = -3; p.Tail = 210; p.Bend = 0; p.Curl = 30; p.Face = FunkyFace.Cackle; }));
        yield return Left(Rdy(p => { p.HipX = 0; p.HipY = -40; p.OffY = -6; p.Lean = -44; Legs(p, 12, 7, 17, 3, -30, -40); p.HNX = -20; p.HNY = 2; p.EN = -1; p.Sword = 172; p.SwordFront = false; p.HFX = -8; p.HFY = -20; p.HeadRot = 10; p.HatY = 3; p.Drag = 6; p.Tail = 215; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Tongue; }));
        // two: both soles
        FunkyPose Boots(int k) => Left(Fx(Rdy(p => { p.HipX = 0; p.HipY = -40 + k * 2; p.OffY = -8 + k * 2; p.Lean = -72; Legs(p, 30, -1 + k % 2 * 3, 29, 7 - k % 2 * 3, -80, -76); p.FootTop = true; p.HNX = -19; p.HNY = 8; p.EN = -1; p.Sword = 176 + k * 5; p.SwordFront = false; p.HFX = -14; p.HFY = -18; p.EF = 1; p.PalmF = true; p.Palmed = -40; p.HeadRot = 36; p.HatY = 5; p.Hat = -4; p.Drag = 12; p.Lift = 2; p.Saya = -30; p.Tail = 150; p.Bend = -20 + k * 10; p.Curl = 60; p.Face = FunkyFace.Cackle; }), (g, r) => { Streaks(g, -40, 28, k, 1); if (k < 2) for (int i = 0; i < 7; i++) for (int j = 0; j < 8 - i % 2 * 3; j++) Dab(g, r.AnN + new Pt(8, 4) + Dir(-72 + i * 24, 6 + j + k * 4), j < 3 ? AshW : i % 2 == 0 ? RiotP : Mag); }));
        for (int i = 0; i < 4; i++) yield return Boots(i);
        // comes down, one foot too many
        yield return Left(Rdy(p => { p.HipX = 4; p.HipY = -20; p.Lean = -14; Feet(p, 14, 0, -10, -4, 5, 20); p.HNX = -16; p.HNY = 10; p.Sword = 170; p.SwordFront = false; p.HFX = 20; p.HFY = -6; p.HeadRot = 6; p.HatY = 3; p.Hat = 8; p.Lift = 7; p.Tail = 200; p.Face = FunkyFace.Hurt; }));
        yield return Left(Rdy(p => { p.Back = true; p.HipX = 2; p.HipY = -23; p.Lean = -10; Feet(p, 8, 0, 0, -8, 6, 30); p.HNX = 16; p.HNY = 6; p.Sword = 20; p.HFX = -18; p.HFY = -4; p.Drag = -6; p.Lift = 4; p.HatY = 2; p.Tail = 20; p.Bend = -40; p.Curl = -60; }));
        // tries to walk it off, facing them again
        yield return Rdy(p => { p.HipX = -2; p.HipY = -26; p.Lean = 16; Feet(p, 10, 0, 0, -7, 7, 40); p.HNX = -12; p.HNY = 14; p.EN = -1; p.Sword = 150; p.SwordFront = false; p.HFX = 19; p.HFY = -8; p.PalmF = true; p.HeadRot = -10; p.Hat = 8; p.HatY = 1; p.Drag = 5; p.Lift = 3; p.Tail = 190; p.Bend = 40; p.Curl = 60; p.Face = FunkyFace.Hurt; });
        yield return Rdy(p => { p.HipX = -5; p.HipY = -21; p.Lean = -16; Feet(p, -14, 5, 30, 8, 0, 0); p.HNX = -20; p.HNY = 4; p.EN = -1; p.Sword = 176; p.SwordFront = false; p.HFX = -10; p.HFY = 8; p.HeadRot = 14; p.Hat = -8; p.HatY = 1; p.Drag = -4; p.Lift = 2; p.Tail = 215; p.Bend = 10; p.Curl = 60; p.Face = FunkyFace.Cackle; });
        // three: a top that is about to fall over. The feet stay tangled, the body draws circles above them.
        FunkyPose Dizzy(int k, bool hit)
        {
            double a = k * 72, lean = 34 * Math.Cos((a + 40) * Math.PI / 180); bool back = k % 5 is 1 or 2, left = k % 5 is 2 or 3; double sw = back ? 172 : 2 + k % 2 * 8;
            var q = Rdy(p => { p.Back = back; p.HipX = lean * .25; p.HipY = -24 - (k % 2) * 2; p.Lean = left ? -lean : lean; Feet(p, k % 2 == 0 ? 7 : -5, k % 2 == 0 ? 0 : 7, 30, k % 2 == 0 ? -5 : 6, k % 2 == 0 ? 5 : 0, 0); p.HNX = back ? -23 : 24; p.HNY = -2 + k % 3 * 3; p.EN = 1; p.Sword = sw; p.SwordFront = !back; p.HFX = back ? 21 : -21; p.HFY = -10 + k % 3 * 4; p.EF = 1; p.PalmF = true; p.Palmed = back ? 80 : -80; p.HeadRot = -lean * 1.3; p.HatY = 3; p.Hat = lean * .6; p.Drag = back ? -9 : 9; p.Lift = 8; p.Tail = back ? 10 : 172; p.Bend = back ? -30 : 20; p.Curl = back ? -40 : 30; p.Flip = left; p.Face = hit ? FunkyFace.Cackle : FunkyFace.Tongue; });
            return Fx(q, (g, r) => { // the scribble: one line that cannot stay on its circle
                for (int i = 8; i < 900; i++) { double u = i / 900.0, z = (left != back ? 180 : 0) + (u * 760 + k * 8) * (left != back ? 1 : -1), rr = 54 - u * 22 + Math.Sin(u * 71 + k) * 3; if (u > .5 && i / 40 % 4 == 3) continue; Pt o = Dir(z, rr), c = At(Math.Sin(k * 2) * 3, 46 - u * 26 + Math.Sin(u * 23 + k * 2) * 3) + new Pt(o.X, o.Y * .26); Dab(g, c, u < .16 ? AshW : i / 90 % 3 == 2 ? Mag : RiotP); if (u < .45) Dab(g, c + new Pt(0, 1), RiotP); if (u < .2) Dab(g, c + new Pt(0, 2), Mag); } });
        }
        for (int i = 0; i < 6; i++) yield return Dizzy(i, i == 0);
        // stops. Everything goes on turning.
        var woozy = Rdy(p => { p.HipX = -3; p.HipY = -23; p.Lean = -14; Feet(p, -14, 0, 0, 11, 0, 0); p.KneeF = 1; p.HNX = 9; p.HNY = 20; p.Sword = 80; p.HFX = 10; p.HFY = -5; p.EF = -1; p.HeadRot = 18; p.Hat = 10; p.HatY = 1; p.Drag = -4; p.Tail = 170; p.Bend = 60; p.Curl = 260; p.Face = FunkyFace.Hurt; });
        yield return woozy;
        // neck like a slingshot
        yield return Rdy(p => { p.HipX = -7; p.HipY = -20; p.Lean = -34; Feet(p, -14, 0, 0, 16, 7, -26); p.HNX = -14; p.HNY = 11; p.Sword = 150; p.SwordFront = false; p.HFX = -15; p.HFY = 6; p.EF = 1; p.HeadRot = -24; p.HeadX = -3; p.Hat = -4; p.Tail = 215; p.Bend = 20; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.HipX = -8; p.HipY = -18; p.Lean = -46; Feet(p, -14, 0, 0, 19, 11, -36); p.HNX = -17; p.HNY = 9; p.Sword = 160; p.SwordFront = false; p.HFX = -18; p.HFY = 3; p.EF = 1; p.HeadRot = -34; p.HeadX = -4; p.Hat = -6; p.HatY = 1; p.Tail = 225; p.Bend = 0; p.Curl = 20; p.Face = FunkyFace.Fierce; });
        // four: the crown of his head, the hat stays where it was and goes up
        var butt = Rdy(p => { p.HatOff = true; p.HipX = 8; p.HipY = -20; p.Lean = 66; Feet(p, -26, 0, 46, 19, 0, 0); p.HNX = -21; p.HNY = -7; p.EN = 1; p.Sword = 196; p.SwordFront = false; p.HFX = -20; p.HFY = -14; p.EF = 1; p.HeadRot = 44; p.HeadX = 3; p.Drag = 11; p.Lift = 7; p.Saya = 16; p.Tail = 200; p.Bend = 0; p.Curl = -30; p.Face = FunkyFace.Fierce; });
        yield return Fx(butt, (g, r) => { Pt c = r.OnHead(0, -20); for (int i = 0; i < 9; i++) { double a = -96 + i * 24; double l = i % 2 == 0 ? 15 : 8; for (double k = 0; k < l; k += .5) for (double s = -(l - k) * .15; s <= (l - k) * .15; s += .5) Dab(g, c + Dir(a, 3 + k) + Dir(a + 90, s), k < l * .5 ? AshW : i % 4 == 0 ? RiotP : Mag); } }, (g, r) => { r.Look.Hat(g, At(8, 82), -28); Shag(g, r, 170, 13, 0); });
        yield return Fx(butt.With(p => { p.HipX = 9; p.Drag = 5; p.Lift = 2; p.Tail = 210; }), null, (g, r) => { r.Look.Hat(g, At(6, 99), -84); Shag(g, r, 178, 14, 1); });
        // up it goes; he looks after it
        var where = Rdy(p => { p.HatOff = true; p.HipX = 2; p.HipY = -25; p.Lean = -6; Feet(p, -12, 0, 0, 13, 0, 0); p.HNX = 13; p.HNY = 14; p.Sword = 40; p.HFX = 16; p.HFY = -10; p.EF = -1; p.PalmF = true; p.HeadRot = -16; p.Tail = 195; p.Bend = 40; p.Curl = 120; p.Face = FunkyFace.Cackle; });
        yield return Fx(where.With(p => { p.HipX = 5; p.HipY = -22; p.Lean = 22; p.HeadRot = 0; }), null, (g, r) => { r.Look.Hat(g, At(4, 106), -176); Shag(g, r, 235, 12, 2); });
        yield return Fx(where, null, (g, r) => { r.Look.Hat(g, At(3, 105), -262); Shag(g, r, 225, 11, 3); }); yield return Fx(where.With(p => { p.HeadRot = -20; p.HipX = 1; }), null, (g, r) => { r.Look.Hat(g, At(2, 97), -338); Shag(g, r, 230, 10, 4); });
        yield return where.With(p => { p.HatOff = false; p.HipX = 0; p.HipY = -19; p.HeadRot = 0; p.HatY = 1; p.Hat = 20; p.Lift = 4; p.Lean = 4; });
        yield return Rdy(p => { p.HipY = -20; p.HatY = -2; p.Hat = 12; p.HeadRot = 4; p.HFX = 13; p.HFY = -14; p.EF = -1; p.Lift = -2; p.Face = FunkyFace.Cackle; }); yield return Rdy(p => { p.HipY = -23; p.Hat = 0; p.Face = FunkyFace.Smirk; });
    }

    // 33 frames over 1.00 s (30 ms each); the hat leaves his hand at 0.182 s = frame 6, blows up at 0.606 s = frame 20 and is back in the picture at 0.848 s = frame 28.
    // Between those two the game draws it. The sword stays home: he needs both hands, first for the hat and then for his ears.
    static IEnumerable<FunkyPose> Anarchy()
    {
        FunkyPose Emp(Action<FunkyPose> f) => Stand.With(p => { p.FarHandOnHilt = false; p.HFX = 8; p.HFY = 14; p.EF = 1; f(p); });
        Action<Fig, FunkyRig> Held(double dx, double dy, double deg, int k, double hair, double len) => (g, r) => { Pt h = r.HaN + new Pt(dx, dy); Lit(g, h, deg, -1); r.Look.Hat(g, h, deg); Lit(g, h, deg, k); if (len > 0) Shag(g, r, hair, len, k); };
        // on the hat with it
        yield return Fx(Emp(p => { p.HipX = -2; p.HipY = -25; p.Lean = 6; p.HFX = 13; p.HFY = -19; p.EF = -1; p.HNX = -8; p.HNY = 14; p.HeadRot = 8; p.Hat = 0; p.Tail = 190; p.Bend = 60; p.Curl = 190; p.Face = FunkyFace.Smirk; }), (g, r) => { var (a, d) = r.HatSeat; Lit(g, a, d, -1); });
        yield return Fx(Emp(p => { p.HipX = -3; p.HipY = -22; p.Lean = 0; p.HNX = -8; p.HNY = -17; p.EN = -1; p.HFX = 15; p.HFY = -6; p.EF = -1; p.HeadRot = -4; p.Hat = -4; p.HatY = 1; p.Tail = 200; p.Bend = 60; p.Curl = 160; p.Face = FunkyFace.Cackle; }), (g, r) => { var (a, d) = r.HatSeat; Lit(g, a, d, 0); });
        // off with it, all the way round behind him
        yield return Fx(Emp(p => { p.HatOff = true; p.HipX = -5; p.HipY = -21; p.Lean = -10; Feet(p, -13, 0, 0, 12, 0, 0); p.HNX = -16; p.HNY = -14; p.EN = -1; p.HFX = 17; p.HFY = -2; p.HeadRot = 0; p.Drag = -3; p.Tail = 170; p.Bend = 40; p.Curl = 60; p.Face = FunkyFace.Cackle; }), null, Held(-8, -4, -46, 1, 250, 10));
        yield return Fx(Emp(p => { p.HatOff = true; p.HipX = -8; p.HipY = -20; p.Lean = -22; Feet(p, -12, 0, 0, 14, 12, -20); p.HNX = -24; p.HNY = 2; p.EN = -1; p.HFX = 21; p.HFY = -8; p.HeadRot = 6; p.Drag = -7; p.Lift = 2; p.Tail = 140; p.Bend = 0; p.Curl = 30; p.Face = FunkyFace.Fierce; }), null, Held(-10, 3, -78, 2, 285, 12));
        yield return Fx(Emp(p => { p.HatOff = true; p.HipX = -5; p.HipY = -20; p.Lean = -8; Feet(p, -14, 0, 10, 20, 6, -20); p.HNX = -20; p.HNY = 14; p.EN = -1; p.HFX = 20; p.HFY = 4; p.HeadRot = 4; p.Drag = -4; p.Lift = 4; p.Tail = 160; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; }), null, Held(-10, 6, -30, 3, 200, 13));
        yield return Fx(Emp(p => { p.HatOff = true; p.HipX = 3; p.HipY = -19; p.Lean = 26; Feet(p, -22, 3, 40, 18, 0, 0); p.HNX = 16; p.HNY = 18; p.EN = 1; p.HFX = -14; p.HFY = 10; p.HeadRot = -8; p.Drag = 7; p.Lift = 4; p.Tail = 200; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; }), (g, r) => { }, Held(16, 0, -8, 4, 185, 15));
        // gone: spun off the fingers like the rat's lid
        var flung = Emp(p => { p.HatOff = true; p.HipX = 7; p.HipY = -20; p.Lean = 40; Feet(p, -20, 9, 70, 18, 0, 0); p.HNX = 25; p.HNY = 4; p.HeadY = -3; p.EN = 1; p.PalmN = true; p.Palmed = 60; p.HFX = -21; p.HFY = -8; p.EF = 1; p.HeadRot = -18; p.Drag = 12; p.Lift = 6; p.Tail = 186; p.Bend = 0; p.Curl = -20; p.Face = FunkyFace.Cackle; });
        yield return Fx(flung, (g, r) => { for (int i = 0; i < 26; i++) { if (i % 9 == 5) continue; Dab(g, r.HaN + new Pt(6 + i, -5 + i * .06), i < 14 ? AshW : RiotP); Dab(g, r.HaN + new Pt(4 + i, 1), i % 2 == 0 ? RiotP : Mag); if (i > 6) Dab(g, r.HaN + new Pt(2 + i, 6 - i * .06), Mag); } }, (g, r) => Shag(g, r, 180, 16, 5));
        yield return Fx(flung.With(p => { p.HipX = 9; p.NY = -14; p.Lean = 46; p.Drag = 6; p.Lift = 1; }), null, (g, r) => Shag(g, r, 190, 14, 6)); yield return Fx(flung.With(p => { p.HipX = 7; p.HipY = -23; p.NY = -8; p.Lean = 26; p.HNY = 1; p.Drag = 0; p.Lift = -1; p.HeadRot = -8; }), null, (g, r) => Shag(g, r, 215, 11, 7));
        // it dawns on him how short that fuse was
        yield return Fx(Emp(p => { p.HatOff = true; p.HipX = 1; p.HipY = -28; p.Lean = -10; Feet(p, -10, 0, 0, 11, 0, 0); p.HNX = 14; p.HNY = -9; p.EN = 1; p.PalmN = p.PalmF = true; p.Palmed = 0; p.HFX = 17; p.HFY = -14; p.EF = -1; p.HeadRot = 4; p.Tail = 262; p.Bend = 10; p.Curl = 0; p.Face = FunkyFace.Hurt; }), null, (g, r) => Shag(g, r, 270, 14, 8));
        yield return Fx(Emp(p => { p.HatOff = true; p.HipX = -4; p.HipY = -20; p.Lean = 4; Feet(p, -14, 3, 10, 4, 0, 0); Ears(p); p.HeadRot = 10; p.Tail = 220; p.Bend = 40; p.Curl = 100; p.Face = FunkyFace.Hurt; }), null, (g, r) => Shag(g, r, 260, 12, 9));
        // a finger in each ear, knees together, tail round the ankles, and still laughing
        FunkyPose Duck(int k) => Emp(p => { p.HatOff = true; p.HipX = -7 + k % 2; p.HipY = -14 - k % 2; p.Lean = 26; Feet(p, -13, 0, 0, 3, 0, 0); p.KneeN = -1; p.KneeF = 1; p.HeadY = 2; p.HeadRot = 4; Ears(p); p.Saya = 34; p.Tail = 176 + k % 2 * 3; p.Bend = -100; p.Curl = -110 + k % 3 * 9; p.Lift = -1; p.Face = k is 3 or 4 or 5 or 6 ? FunkyFace.Cackle : FunkyFace.Hurt; });
        for (int i = 0; i < 9; i++) { int k = i; yield return Fx(Duck(k), k is 2 or 5 or 7 ? (g, r) => { Dab(g, r.OnHead(12, -12), AshW); Dab(g, r.OnHead(13, -15), AshW); Dab(g, r.OnHead(-13, -14), AshW); } : null, (g, r) => Shag(g, r, 255 + k % 2 * 6, 10, k)); }
        // bang. It takes his hair, his coat and his heels with it.
        FunkyPose Blown(int k) => Emp(p => { p.HatOff = true; p.HipX = -10 - k * 2; p.HipY = -19 - (k == 0 ? 3 : 0); p.Lean = -34 + k * 5; Feet(p, -8 - k * 2, k == 0 ? 3 : 0, -20, 12 - k * 2, k == 0 ? 9 : 4 - k, -34); Ears(p); p.HeadRot = 8; p.Drag = 14 - k * 3; p.Lift = 9 - k * 3; p.Tail = 184 + k * 5; p.Bend = 0; p.Curl = k * 14; p.Saya = 6; p.Face = FunkyFace.Hurt; });
        for (int i = 0; i < 4; i++) { int k = i; yield return Fx(Blown(k), (g, r) => { for (int j = 0; j < 5 - k; j++) { double y = 12 + j * 14; int len = 12 + (j * 5 + k * 7) % 11; for (int x = 0; x < len; x++) if (x % 8 != 5) Dab(g, At(34 - x - (j * 7 + k * 9) % 14, y), x < 5 ? AshW : j % 2 == 0 ? Toxic : RiotP); } Clods(g, At(10 - k * 2, 3), 190, 40, 18, 7 - k, 50 + k); }, (g, r) => Shag(g, r, 184 + k * 6, 20 - k * 2, k)); }
        // one finger out. Quiet? Quiet. Where is my hat
        yield return Fx(Emp(p => { p.HatOff = true; p.HipX = -8; p.HipY = -20; p.Lean = 2; Feet(p, -14, 0, 0, 6, 0, 0); Ears(p); p.HFX = 17; p.HFY = -4; p.HeadRot = 0; p.Tail = 200; p.Bend = 30; p.Curl = 90; p.Face = FunkyFace.Sly; }), null, (g, r) => Shag(g, r, 225, 13, 4));
        var seek = Emp(p => { p.HatOff = true; p.HipX = -4; p.HipY = -27; p.Lean = 4; Feet(p, -11, 0, 0, 9, 0, 0); p.HNX = -7; p.HNY = 17; p.EN = 1; p.HFX = 11; p.HFY = -9; p.EF = 1; p.PalmF = true; p.Palmed = 80; p.HeadRot = -10; p.Tail = 185; p.Bend = 60; p.Curl = 150; p.Face = FunkyFace.Sly; });
        yield return Fx(seek, null, (g, r) => Shag(g, r, 235, 11, 5)); yield return Fx(seek.With(p => { p.HeadRot = 0; p.LookBack = true; p.HFX = 15; p.HFY = 8; p.PalmF = false; p.HNX = -14; p.HNY = 8; p.Curl = 180; }), null, (g, r) => Shag(g, r, 305, 11, 6)); yield return Fx(seek.With(p => { p.HeadRot = -22; p.HeadX = -1; p.Curl = 200; }), null, (g, r) => Shag(g, r, 235, 11, 7));
        // there it is
        void Smoke(Fig g, Pt hat, int k) { for (int i = 0; i < 4; i++) { double s = (i * 1.7 + k * .9) % 4; Puff(g, hat + new Pt(Math.Sin(i * 2.1 + k * .8) * (3 + s * 1.6) - s, -9 - s * 6), 3.6 - s * .75, i % 2 == 0 ? Slate : Rgba.Hex("B9B9C6"), i % 2 == 0 ? Asphalt : Slate); } }
        void Singe(Fig g, Pt hat, FunkyLook l) { for (int y = (int)hat.Y - 18; y < hat.Y + 12; y++) for (int x = (int)hat.X - 24; x < hat.X + 24; x++) { Rgba c = g.C.Get(x, y); double d = Math.Abs(x - hat.X - 3) * .75 + Math.Abs(y - hat.Y + 7) + (x * 7 + y * 5) % 4; if (d > 11 || c.A == 0) continue; if (c == l.Straw.Mid || c == l.Straw.Light || c == l.Straw.Hi) g.C.Set(x, y, d < 6 ? Rgba.Hex("2A2024") : l.Straw.Dark); else if (c == l.Straw.Dark) g.C.Set(x, y, Rgba.Hex("2A2024")); } }
        yield return Fx(seek.With(p => { p.HeadRot = -22; p.HipY = -28; p.HFY = -18; p.HFX = 14; p.Curl = 220; p.Face = FunkyFace.Cackle; }), (g, r) => { Singe(g, At(-3, 101), r.Look); Smoke(g, At(-6, 112), 0); }, (g, r) => { r.Look.Hat(g, At(-3, 101), 26); Shag(g, r, 235, 10, 8); });
        void Worn(Fig g, FunkyRig r, int k) { Pt h = r.HatSeat.At; Singe(g, h, r.Look); Smoke(g, h, k); }
        yield return Fx(Emp(p => { p.HipX = -4; p.HipY = -20; p.Lean = 6; Feet(p, -12, 0, 0, 10, 0, 0); p.HNX = -13; p.HNY = 11; p.HFX = 17; p.HFY = 3; p.PalmF = true; p.HeadRot = 6; p.HatY = -3; p.Hat = 10; p.Lift = 6; p.Tail = 200; p.Bend = 40; p.Curl = 90; p.Face = FunkyFace.Hurt; }), (g, r) => Worn(g, r, 1));
        // pushes it up with one finger, sticks out his tongue
        var done = Emp(p => { p.HipX = -2; p.HipY = -28; p.Lean = -4; p.HNX = -8; p.HNY = 15; p.HFX = 15; p.HFY = -15; p.EF = -1; p.HeadRot = 6; p.Hat = -6; p.HatY = 0; p.Tail = 180; p.Bend = 70; p.Curl = 190; p.Face = FunkyFace.Tongue; });
        yield return Fx(done.With(p => { p.HipY = -25; p.Hat = 2; p.HatY = -1; }), (g, r) => Worn(g, r, 2)); yield return Fx(done, (g, r) => Worn(g, r, 3)); yield return Fx(done.With(p => { p.HipY = -29; p.HFX = 12; p.HFY = 2; p.Face = FunkyFace.Cackle; }), (g, r) => Worn(g, r, 4));
    }
    /// <summary>One hand to each side of the head, elbows out.</summary>
    static void Ears(FunkyPose p) { Pt s = Shoulder(p, 3, -18.5) + new Pt(p.HeadX, p.HeadY + 2); Grab(p, s.X - 8, -(s.Y - 9), 0); GrabFar(p, s.X + 9, -(s.Y - 11)); p.EN = -1; p.EF = -1; }

    // 7 frames over 0.14 s (20 ms each). He moves from frame 0 to frame 5 and can go again from the last one.
    // Flat as a plank, elbows and knees out, hat down to his nose. The legs are a blur, and there is always one more of him than there should be.
    static IEnumerable<FunkyPose> Scurry()
    {
        FunkyPose Bolt(int k) => Rdy(p => { p.Drawn = false; double a = k * 137, c = Math.Cos(a * Math.PI / 180), s = Math.Sin(a * Math.PI / 180); p.HipX = -13; p.HipY = -11 - k % 2; p.Lean = 88; p.NPlant = p.FPlant = true; p.HNX = 12 + c * 10; p.HNY = Math.Min(0, s * 7); p.HFX = 14 - c * 12; p.HFY = Math.Min(0, -s * 7); p.EN = 1; p.EF = 1; Feet(p, -24 - c * 11, Math.Max(0, s * 7), 40, -20 + c * 12, Math.Max(0, -s * 7), 40); p.HeadRot = -22; p.HeadY = 1; p.Hat = 10; p.HatY = -1; p.Drag = 12; p.Lift = 2; p.Saya = 2; p.Tail = 184 + k * 4; p.Bend = 0; p.Curl = c * 30; p.Face = FunkyFace.Cackle; });
        void Rush(Fig g, int k) { foreach (int i in new[] { 0, 1, 2, 3 }) { double y = 5 + i * 8; int len = 20 + (i * 9 + k * 7) % 16; for (int x = 0; x < len; x++) if ((x + i * 3) % 11 != 6) { Dab(g, At(-34 - x - (i * 7 + k * 11) % 16, y), x < 6 ? AshW : i % 2 == 0 ? RiotP : Mag); if (i == 1) Dab(g, At(-36 - x - (i * 7 + k * 11) % 16, y - 1), RiotP); } } Clods(g, At(-30, 3), 192, 30, 20, 7, 60 + k); }
        yield return Fx(Bolt(0).With(p => { p.HipX = -9; p.HipY = -13; p.Lean = 70; p.Drag = 5; p.HatY = 3; p.Tail = 215; p.Bend = 30; }), (g, r) => Clods(g, At(-22, 3), 200, 50, 14, 8, 60));
        for (int i = 1; i < 5; i++) { int k = i; yield return Fx(Bolt(k), (g, r) => { var trail = FunkyRig.Draw(Bolt(k + 1), r.Look); g.Ghost(trail, -13, 0, k % 2 == 0 ? RiotP : Mag, 3); g.Ghost(trail, -26, 0, Rgba.Hex("4A1480"), 2); Rush(g, k); }); }
        yield return Fx(Rdy(p => { p.Drawn = false; p.HipX = -10; p.HipY = -14; p.Lean = 50; Feet(p, -20, 0, 10, 12, 0, -14); p.NPlant = true; p.HNX = 20; p.HNY = 0; p.HFX = 12; p.HFY = 16; p.HeadRot = -12; p.Hat = -10; p.HatY = 3; p.Drag = -7; p.Lift = 4; p.Tail = 230; p.Bend = -30; p.Curl = -30; p.Face = FunkyFace.Cackle; }), (g, r) => Clods(g, At(18, 3), -20, 50, 14, 8, 67));
        yield return Rdy(p => { p.Drawn = false; p.HipX = -5; p.HipY = -20; p.Lean = 30; p.HNX = 12; p.HNY = 16; p.HFX = -6; p.HFY = 14; p.HeadRot = -8; p.Hat = 6; p.Tail = 200; p.Bend = 50; p.Curl = 120; p.Face = FunkyFace.Smirk; });
    }
}
