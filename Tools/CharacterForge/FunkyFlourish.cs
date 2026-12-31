using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// How he draws at the start of a fight, one little show for each katana. It begins with the sword in the sheath and ends in the first picture of idle_drawn.
/// A clip is called "flourish_" and the Art id of the katana. For a new one add a line to Flourishes, nothing else.
/// </summary>
public static partial class FunkyClips
{
    /// <summary>One picture and for how many hundredths of a second it stays. A clip has one speed, so a longer picture is there more than once.</summary>
    sealed record Shot(FunkyPose P, int Cs);
    static readonly Dictionary<string, (int Fps, Func<IEnumerable<FunkyPose>> Poses)> Flourishes = new() { ["funky"] = (17, () => Timed(17, Banana_())), ["owl"] = (17, () => Timed(17, Bow())), ["punk"] = (20, () => Timed(20, Stuck())),
        ["goat"] = (20, () => Timed(20, Riff())), ["hawk"] = (20, () => Timed(20, Kata())), ["crow"] = (20, () => Timed(20, Outburst())), ["dub"] = (20, () => Timed(20, Train())), ["rap"] = (20, () => Timed(20, Verse())), ["pop"] = (20, () => Timed(20, Diva())), ["mantis"] = (20, () => Timed(20, Signature())) };
    static IEnumerable<FunkyPose> Timed(int fps, List<Shot> shots) => shots.SelectMany(s => Enumerable.Repeat(s.P, Math.Max(1, (int)Math.Round(s.Cs * fps / 100.0)))).Append(Guard);
    static void Put(List<Shot> o, FunkyPose p, int cs, double grown = 0, Action<Fig, FunkyRig> fx = null, Action<Fig, FunkyRig> before = null) { p = p.With(q => q.Grown = grown); p.After = fx; p.Before = before; o.Add(new(p, cs)); }

    /// <summary>The back of the blade knocks on his shoulder.</summary>
    static void Knock(Fig g, FunkyRig r) { Pt s = r.ShN + new Pt(-9, -5); g.C.Line(s, s + new Pt(-4, -2), White); g.C.Line(s + new Pt(1, -4), s + new Pt(-2, -7), Gold); g.C.Line(s + new Pt(0, 4), s + new Pt(-4, 5), Gold); }

    static readonly Rgba Ban = Rgba.Hex("FFD94A"), BanLit = Rgba.Hex("FFF3A0"), BanDark = Rgba.Hex("C98A1E"), Pulp = Rgba.Hex("FFF6DC"), Stem = Rgba.Hex("6B4420");
    static readonly Dictionary<char, Rgba> BanKey = new() { ['k'] = FunkyLook.Ink, ['y'] = Ban, ['Y'] = BanLit, ['d'] = BanDark, ['p'] = Pulp, ['s'] = Stem };
    static readonly Stamp Banana = new(new Pt(9.5, 5.5), BanKey, ".kk.............kk.", "kssk...........kddk", "kyykk.........kkydk", ".kYyykk.....kkyyydk", ".kYYyyykkkkkyyyydk.", "..kYYYyyyyyyyyyddk.", "...kkYYYyyyyydddk..", ".....kkkddddkkk....", "........kkkk.......");
    static readonly Stamp HalfL = new(new Pt(5.5, 4.5), BanKey, ".kk........", "kssk....kk.", "kyykk..kppk", ".kYyykkypk.", ".kYYyyyypk.", "..kYYYyyppk", "...kkYYykk.", ".....kkk...");
    static readonly Stamp HalfR = new(new Pt(5.5, 4.5), BanKey, "........kk.", ".kk....kddk", "kppk..kkydk", ".kpykkyyydk", ".kpyyyyydk.", "kppyyyyddk.", ".kkyydddk..", "...kkkkk...");
    static readonly Stamp QuillBit = new(new Pt(3.5, 2), new() { ['v'] = Rgba.Hex("9A6CFF"), ['d'] = Rgba.Hex("4A3C86"), ['w'] = Rgba.Hex("C9C6E4") }, ".vvv...", "wwwvvv.", ".dddvvw");
    static void QuillFall(Fig g, int k) { for (int i = 0; i < 4; i++) { double t = k * .9 + i * 5.3, y = 96 - (t * 5.2 + i * 19) % 92; Lay(g, QuillBit, At(new[] { 40, -34, 26, -14 }[i] + Math.Sin(t * .8) * 6, y), Math.Sin(t * .8) * 35 + i * 40); } }
    /// <summary>The trace of the blade: its outer edge ends exactly at the point the game shows.</summary>
    static void BladeTrace(Fig g, FunkyRig r, double grown, double sweep, double thick, Rgba a, Rgba b, Rgba c)
    {
        Pt p = FunkyKatanas.PointOf(new Held(r.Handle, Ang(r.Handle, r.Tip), 1, false, 0) { Grown = grown }, grown), o = Mix(r.ShN, r.ShF, .5); double d = (p - o).Length, to = Ang(o, p); var was = (Rgba[])g.C.Px.Clone();
        g.Smear(o, d, d, 0, to - sweep, to, thick, a, b, c); for (int i = 0; i < was.Length; i++) if (was[i].A > 0) g.C.Px[i] = was[i];   // behind him
    }
    static void Lay(Fig g, Stamp s, Pt at, double deg) { var (c, pv) = s.Turned(deg); int x0 = (int)Math.Round(at.X - pv.X), y0 = (int)Math.Round(at.Y - pv.Y); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) if (c.Get(x, y).A > 0) g.C.Set(x0 + x, y0 + y, c.Get(x, y)); }

    /// <summary>Soul Cutter: a banana goes up, one cut, both halves come down where he wants them.</summary>
    static List<Shot> Banana_()
    {
        var o = new List<Shot>(); void Add(FunkyPose p, Action<Fig, FunkyRig> fx = null, double grown = 0, int cs = 6) => Put(o, p, cs, grown, fx);
        var hold = Stand.With(p => { p.FarHandOnHilt = false; p.HFX = 14; p.HFY = 9; p.EF = 1; p.HNX = 4; p.HNY = 17; p.HeadRot = 6; });
        Add(hold, (g, r) => Lay(g, Banana, r.HaF + new Pt(3, -4), -20)); Add(hold.With(p => { p.HipY = -25; p.HFY = 15; p.HFX = 12; p.Lift = 2; p.Face = FunkyFace.Smirk; }), (g, r) => Lay(g, Banana, r.HaF + new Pt(3, -4), -30));
        var up = hold.With(p => { p.HipY = -31; p.HFX = 13; p.HFY = -21; p.EF = 1; p.HeadRot = -14; p.HNX = 13; p.HNY = 11; p.Lift = -3; p.Face = FunkyFace.Smirk; }); Add(up, (g, r) => Lay(g, Banana, r.HaF + new Pt(3, -9), 10));
        var wait = Stand.With(p => { p.HipY = -20; p.HipX = -7; p.Lean = 22; p.NX = -20; p.NR = 12; p.FX = 11; p.HNX = 14; p.HNY = 11; p.HeadRot = -20; p.Tail = 215; p.Bend = 60; p.Saya = 4; });
        Add(FunkyPose.Mix(up, wait, .55), (g, r) => Lay(g, Banana, At(29, 98), 80)); Add(wait, (g, r) => Lay(g, Banana, At(31, 109), 150)); Add(wait.With(p => { p.HipY = -18; p.Lean = 25; }), (g, r) => { Lay(g, Banana, At(32, 108), 215); g.Glint(r.HaN + new Pt(3, -3), 2, White, Gold); }); Add(wait.With(p => { p.HipY = -17; p.Lean = 27; }), (g, r) => Lay(g, Banana, At(33, 95), 290));
        var cut = Ready.With(p => { p.HipX = 1; p.HipY = -29; p.Lean = 6; p.NX = -18; p.NR = 22; p.FX = 14; p.HNX = 17; p.HNY = -15; p.EN = 1; p.Sword = -68; p.HFX = -18; p.HFY = 4; p.EF = 1; p.Drag = 6; p.Lift = -5; p.Hat = -6; p.HatY = 1; p.HeadRot = -10; p.Tail = 170; p.Bend = 10; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        Add(cut, (g, r) => { BladeTrace(g, r, 1, -98, 13, White, Gold, Rust); Lay(g, Banana, At(34, 78), 330); g.Glint(At(34, 78), 6, White, Gold); }, 1, 6);
        var over = cut.With(p => { p.HNX = 9; p.HNY = -21; p.Sword = -118; p.SwordFront = false; p.Drag = 2; p.Lift = -2; p.Hat = 3; p.HatY = 0; });
        Add(over, (g, r) => { BladeTrace(g, r, 1, -80, 6, Rgba.Hex("FFD873"), CorePalette.Orange, Wine); g.Cut(At(16, 64), At(54, 92), 1.6, White, Gold, Rust); Lay(g, HalfL, At(29, 82), -10); Lay(g, HalfR, At(41, 76), 25); }, 1, 6);
        Add(over.With(p => { p.Sword = -128; p.HeadRot = -20; }), (g, r) => { Lay(g, HalfL, At(25, 82), -50); Lay(g, HalfR, At(45, 78), 80); }, 1, 8);
        // the left half drops into his mouth, the right one into his hand, while the blade swings down
        var catchM = Ready.With(p => { p.HipX = -2; p.HipY = -28; p.Lean = 0; p.NX = -13; p.FX = 12; p.HeadRot = -20; p.HNX = -14; p.HNY = 10; p.EN = 1; p.Sword = 165; p.SwordFront = true; p.HFX = 18; p.HFY = -3; p.EF = 1; p.PalmF = false; p.Face = FunkyFace.Cackle; p.Tail = 200; });
        Add(FunkyPose.Mix(over, catchM, .5).With(p => { p.Sword = -160; p.HNX = -6; p.HNY = -14; p.SwordFront = false; p.Face = FunkyFace.Cackle; }), (g, r) => { Lay(g, HalfL, r.HeadAt + new Pt(12, -16), -90); Lay(g, HalfR, At(43, 66), 150); }, .6);
        Add(catchM, (g, r) => { Lay(g, HalfL, r.HeadAt + new Pt(10, -8), -120); Lay(g, HalfR, At(35, 54), 200); }, .3);
        var chew = catchM.With(p => { p.HeadRot = 6; p.Face = FunkyFace.Smirk; p.HFX = 16; p.HFY = 5; p.Sword = 32; p.HNX = 8; p.HNY = 13; p.HipY = -26; });
        Add(chew.With(p => { p.HFX = 18; p.HFY = 1; p.Sword = 48; p.HNX = 2; p.HNY = 8; }), (g, r) => Lay(g, HalfR, r.HaF + new Pt(2, -4), 260)); Add(chew.With(p => p.HipY = -27), (g, r) => Lay(g, HalfR, r.HaF + new Pt(2, -4), 270), 0, 7);
        Add(chew.With(p => { p.HFX = 12; p.HFY = -8; p.HeadRot = -6; p.Face = FunkyFace.Cackle; p.Sword = 30; }), (g, r) => Lay(g, HalfR, r.HeadAt + new Pt(12, -5), 250), 0, 6);
        Add(Hoist(19, -3, 300), null, .5, 7); Add(Hoist(16, 2, 256), null, Carried, 6); Add(Landed, Knock, Carried, 6); Add(GuardSmirk, null, Carried, 6); return o;
    }

    /// <summary>Last Quill: salute, a slow sweep, a deep bow with the hat on his heart. The longest rest is at the lowest point.</summary>
    static List<Shot> Bow()
    {
        var o = new List<Shot>();
        void Add(FunkyPose p, Action<Fig, FunkyRig> fx = null, double grown = 0, int cs = 7) { int n = o.Count; Put(o, p, cs, grown, (g, r) => { fx?.Invoke(g, r); if (n is > 3 and < 15) QuillFall(g, n); }); }
        var grab = Stand.With(p => { p.HNX = 14; p.HNY = 10; p.HeadRot = 8; p.HipY = -28; }); Add(grab);
        var half = Stand.With(p => { p.Drawn = true; p.HNX = 21; p.HNY = 0; p.EN = 1; p.Sword = 158; p.Blade = .75; p.HeadRot = 4; p.HipX = -2; p.HipY = -30; p.Lean = 4; }); Add(half);
        var salute = Stand.With(p => { p.Drawn = true; p.HipX = -4; p.HipY = -31; p.Lean = 0; p.NX = -7; p.FX = 6; p.HNX = 22; p.HNY = 1; p.EN = 1; p.Sword = -88; p.HeadRot = 0; p.FarHandOnHilt = false; p.HFX = 3; p.HFY = 18; p.Tail = 172; p.Bend = 40; p.Curl = 60; });
        Add(salute.With(p => { p.HNX = 23; p.HNY = -2; p.Sword = -60; }), null, .5, 6); Add(salute, null, 1, 8); Add(salute.With(p => p.HeadRot = 9), (g, r) => g.Glint(r.HaN + new Pt(1, -56), 2, White, Rgba.Hex("9A6CFF")), 1, 9);
        Add(salute.With(p => { p.HeadRot = 12; p.HipY = -30; p.HFX = 11; p.HFY = -16; p.EF = 1; }), (g, r) => g.Glint(r.HaN + new Pt(1, -56), 5, White, Rgba.Hex("9A6CFF")), 1, 9);
        // the sweep: forward, down, out to the side
        FunkyPose Down(double k) => salute.With(p => { p.HipX = -4 - 3 * k; p.HipY = -31 + 8 * k; p.Lean = 52 * k; p.NX = -7 - 13 * k; p.NR = 12 * k; p.FX = 6 + 8 * k; p.HatOff = true; p.HeadRot = 12 + 8 * k; p.HFX = 14 + 5 * k; p.HFY = -6 + 14 * k; p.EF = 1; p.Drag = 2; p.Lift = 2 * k; p.Tail = 172 + 40 * k; p.Bend = 40 - 20 * k; p.Curl = 60 + 60 * k; });
        void Hat(Fig g, FunkyRig r, double deg) => r.Look.Hat(g, r.HaF + new Pt(5, 0), deg);
        Add(Down(.25).With(p => { p.HNX = 24; p.HNY = 4; p.Sword = -20; }), (g, r) => { BladeTrace(g, r, 1, 75, 6, Rgba.Hex("C9C6E4"), Rgba.Hex("9A6CFF"), Rgba.Hex("5A34C8")); Hat(g, r, 30); }, 1, 5);
        Add(Down(.55).With(p => { p.HNX = 20; p.HNY = 9; p.Sword = 32; }), (g, r) => { BladeTrace(g, r, 1, 70, 7, Rgba.Hex("C9C6E4"), Rgba.Hex("9A6CFF"), Rgba.Hex("5A34C8")); Hat(g, r, 48); }, 1, 5);
        Add(Down(.85).With(p => { p.HNX = -14; p.HNY = 9; p.Sword = 158; }), (g, r) => { Hat(g, r, 58); }, 1, 5);
        var low = Down(1).With(p => { p.HNX = -20; p.HNY = 4; p.EN = 1; p.Sword = 202; }); Add(low, (g, r) => Hat(g, r, 62), 1, 8); Add(low.With(p => { p.Lean += 3; p.HipY += 1; p.Sword = 204; }), (g, r) => Hat(g, r, 64), 1, 14); Add(low.With(p => { p.Lean += 3; p.HipY += 1; p.Sword = 204; p.Tail += 5; p.Curl += 30; }), (g, r) => Hat(g, r, 64), 1, 12);
        Add(FunkyPose.Mix(low, GuardSmirk, .4).With(p => { p.HatOff = true; p.Sword = 158; p.HNX = -10; p.HNY = 10; p.FarHandOnHilt = false; p.HFX = 12; p.HFY = -4; p.SwordFront = true; p.Face = FunkyFace.Sly; }), (g, r) => Hat(g, r, 30), .6, 6);
        Add(FunkyPose.Mix(low, GuardSmirk, .8).With(p => { p.Held = Grip.Hand; p.SwordFront = true; p.Sword = 20; p.HNX = 17; p.HNY = 7; p.HatOff = false; p.HFX = 12; p.HFY = -19; p.EF = 1; p.HatY = 3; p.Hat = -8; p.Face = FunkyFace.Sly; }), null, .5, 6); Add(Hoist(18, -2, 286, p => { p.HFX = 12; p.HFY = -19; p.EF = 1; p.Face = FunkyFace.Sly; }), null, .7, 6); Add(Landed.With(p => p.Face = FunkyFace.Sly), Knock, Carried, 6); Add(GuardSmirk.With(p => { p.HeadRot = 4; p.Face = FunkyFace.Sly; }), null, Carried, 6); return o;
    }


    /// <summary>Safety Pin: it is stuck. Pull, pull with a foot up, shake, then the tail kicks the sheath and the sword pops out like a cork.</summary>
    static List<Shot> Stuck()
    {
        var o = new List<Shot>(); Rgba lime = Rgba.Hex("8CFF28"), vio = Rgba.Hex("C858FF");
        void Jolt(Fig g, FunkyRig r, int k) { Pt c = r.HaN; for (int i = 0; i < 3; i++) { Pt d = Dir(-70 + i * 34 + k * 8); g.C.Line(c + d * 9, c + d * (15 + (i + k) % 2 * 3), i == 1 ? White : lime); } Pt s = r.Hip + Dir(150, 34); g.C.Line(s + new Pt(-5, -5), s + new Pt(-9, -8), lime); g.C.Line(s + new Pt(-7, 0), s + new Pt(-12, 0), lime); }
        var grab = Stand.With(p => { p.Pull = 9; p.HeadRot = 4; p.Face = FunkyFace.Smirk; });
        Put(o, grab, 6); Put(o, grab.With(p => { p.HipX = -9; p.Lean = -12; p.Saya = 44; p.HipY = -27; p.HeadRot = 0; p.HatY = 3; p.Hat = 8; }), 5, 0, (g, r) => Jolt(g, r, 0)); Put(o, grab.With(p => { p.HipX = 0; p.Lean = 26; p.Saya = 6; p.HeadRot = 18; p.HipY = -27; p.Face = FunkyFace.Sly; }), 9);
        var haul = grab.With(p => { p.HipX = -17; p.HipY = -20; p.Lean = -34; p.NX = -20; p.FX = 15; p.FY = -13; p.FR = -24; p.Saya = 52; p.HeadRot = 10; p.Hat = 14; p.HatY = 3; p.Face = FunkyFace.Fierce; p.Tail = 138; p.Bend = 24; p.Curl = 20; p.FarHandOnHilt = true; });
        Put(o, haul, 6, 0, (g, r) => Jolt(g, r, 1)); Put(o, haul.With(p => { p.HipX = -7; p.Lean = 4; p.FY = 0; p.FR = 0; p.Saya = 10; p.Hat = -10; p.HipY = -25; p.Tail = 160; }), 4); Put(o, haul.With(p => { p.HipX = -19; p.Lean = -40; p.FY = -17; p.HipY = -19; }), 6, 0, (g, r) => Jolt(g, r, 2));
        // stuck in place: the whole monkey rattles, nothing comes out
        for (int i = 0; i < 4; i++) { int k = i, s = i % 2 * 2 - 1; Put(o, haul.With(p => { p.HipX = -14 + s * 2; p.Lean = -26 + s * 4; p.FY = -5; p.FR = -10; p.Saya = 34 + s * 11; p.Hat = s * 10; p.HatY = 3 + k % 2 * 2; p.HeadRot = 6 - s * 6; p.Tail = 160 + s * 10; }), 3, 0, (g, r) => Jolt(g, r, k)); }
        Put(o, grab.With(p => { p.HeadRot = -4; p.Face = FunkyFace.Sly; p.HipY = -27; p.Tail = 235; p.Bend = 60; p.Curl = 40; }), 8);
        var kick = grab.With(p => { p.Pull = 0; p.HipY = -26; p.HipX = 0; p.Lean = 14; p.Tail = 128; p.Bend = 62; p.Curl = 60; p.HNX = 13; p.HNY = 9; p.HFX = 16; p.HFY = 8; p.HatY = 7; p.Hat = -14; p.Lift = 6; p.Face = FunkyFace.Hurt; });
        FunkyPose Air(FunkyPose p) => p.With(q => { q.Drawn = false; q.HideHilt = true; q.FarHandOnHilt = false; });
        Put(o, Air(kick), 5, 0, (g, r) => { g.Glint(At(-34, 15), 6, White, lime); g.Glint(At(16, 30), 4, White, vio); }, (g, r) => r.Katana(g, At(47, 48), 152));
        // it tumbles in front of him; at the height of his face the blade always points away
        var gape = Air(Stand.With(p => { p.HeadRot = -18; p.HNX = 12; p.HNY = 4; p.HFX = 17; p.HFY = 0; p.HipY = -26; p.Face = FunkyFace.Hurt; p.HatY = 4; p.Hat = -10; p.Tail = 190; }));
        Put(o, gape, 5, 0, null, (g, r) => r.Katana(g, At(44, 84), 4)); Put(o, gape.With(p => { p.HatY = 1; p.Hat = 4; p.HipX = 1; }), 5, 0, null, (g, r) => r.Katana(g, At(40, 90), -82)); Put(o, gape.With(p => { p.HatY = 0; p.HNX = 20; p.HNY = -8; p.Face = FunkyFace.Cackle; }), 5, 0, null, (g, r) => r.Katana(g, At(40, 86), 28));
        Put(o, Out(p => { p.HNX = 21; p.HNY = -12; p.Sword = -52; p.HipY = -23; p.HFX = 14; p.HFY = 10; p.HeadRot = -8; p.Face = FunkyFace.Cackle; p.Lift = -4; p.Hat = 6; }), 6, .5, (g, r) => g.Glint(r.HaN, 4, White, lime));
        var show = Out(p => { p.HipY = -25; p.HipX = -5; p.Lean = -8; p.NX = -17; p.FX = 13; p.HNX = 19; p.HNY = 0; p.Sword = -32; p.HFX = 13; p.HFY = -20; p.EF = -1; p.HornF = true; p.Horned = 10; p.HeadRot = -10; p.Face = FunkyFace.Tongue; p.Hat = -5; p.Tail = 160; p.Bend = 80; p.Curl = 160; });
        Put(o, show.With(p => { p.Sword = -24; p.HNY = 3; }), 5, 1, (g, r) => BladeTrace(g, r, 1, 46, 7, White, lime, vio)); Put(o, show.With(p => { p.HeadRot = -4; p.Horned = 0; p.HipY = -24; p.Sword = -29; }), 8, 1); Put(o, show.With(p => { p.Horned = 12; }), 8, .7);
        Put(o, Hoist(17, 0, 270), 5, Carried); Put(o, Landed, 6, Carried, Knock); return o;
    }
}
