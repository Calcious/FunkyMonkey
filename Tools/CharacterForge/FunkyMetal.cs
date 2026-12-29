using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// What Funky learned from Metal Goat, played his way: Docs/Production/07-metal-goat-remixes.md, timings in RemixMoves.cs.
/// A clip is stretched to its move's length, so frame k of n starts at k / n * length. Counts are picked so that lands on the hits.
/// Effects here are small and only steel, ember, lava and cream. The big slashes come from VfxForge.
/// </summary>
public static partial class FunkyClips
{
    static readonly Rgba Ember = CorePalette.Ember, Lava = CorePalette.Lava, Steel = CorePalette.Steel, Pale = Rgba.Hex("B9C0CE"), Blaze = Rgba.Hex("B5400F");

    /// <summary>Frames that start a hit, for the preview sheet.</summary>
    public static readonly Dictionary<string, int[]> Contacts = new()
    {
        ["remix_horn_rush"] = new[] { 3 }, ["remix_iron_cleave"] = new[] { 5, 11 }, ["remix_forge_hammer"] = new[] { 7, 10 },
        ["remix_steel_tempest"] = new[] { 4, 9, 14, 19 }, ["remix_apocalypse"] = new[] { 8, 12 }, ["iron_guard"] = new[] { 2 },
        ["remix_laser_draw"] = new[] { 3 }, ["remix_neon_cross"] = new[] { 6, 9 }, ["remix_afterimage_array"] = new[] { 4, 9, 14 }, ["remix_prism_spiral"] = new[] { 3, 7, 11 }, ["remix_final_transmission"] = new[] { 12 }, ["phase_shift"] = new[] { 3 },
        ["remix_rust_cut"] = new[] { 7 }, ["remix_feedback"] = new[] { 5, 12 }, ["remix_broken_chord"] = new[] { 5, 10, 19 }, ["remix_meltdown"] = new[] { 3, 6, 10, 13, 17, 21 }, ["remix_last_encore"] = new[] { 13 }, ["shoulder_rush"] = new[] { 1 },
        ["remix_bass_drop"] = new[] { 4, 10, 15, 19, 23, 26, 29, 31 }, ["remix_subwoofer_swing"] = new[] { 7, 23 }, ["remix_wub_wub_waltz"] = new[] { 8, 18, 29 }, ["remix_resonance_spin"] = new[] { 3, 8, 13, 19, 24 }, ["remix_earthshaker"] = new[] { 2 }, ["bass_leap"] = new[] { 14 },
        ["remix_mic_check"] = new[] { 5, 11 }, ["remix_flow_state"] = new[] { 14, 21 }, ["remix_bar_breaker"] = new[] { 18 }, ["remix_freestyle"] = new[] { 4, 10, 16, 22, 29 }, ["remix_freestyle_2"] = new[] { 6, 17, 28 }, ["remix_freestyle_3"] = new[] { 6, 16, 25, 35 }, ["remix_final_verse"] = new[] { 11, 15, 20 }, ["parry"] = new[] { 1 }, ["parry_hit"] = new[] { 0 },
    };

    public static IEnumerable<Clip> Metal(FunkyLook look)
    {
        Clip Make(string n, int fps, bool loop, IEnumerable<FunkyPose> p) => Render(look, n, fps, loop, p);
        yield return Make("remix_horn_rush", 31, false, HornRush()); yield return Make("remix_iron_cleave", 32, false, IronCleave()); yield return Make("remix_forge_hammer", 25, false, ForgeHammer());
        yield return Make("remix_steel_tempest", 31, false, SteelTempest()); yield return Make("remix_apocalypse", 16, false, Apocalypse()); yield return Make("iron_guard", 20, false, IronGuard());
    }

    /// <summary>Hot chips flying from a point: streaks of one to four pixels, never round.</summary>
    static void Sparks(Fig g, Pt at, double dir, double fan, double reach, int n, int seed)
    {
        var r = new Random(seed * 7919 + 13);
        for (int i = 0; i < n; i++)
        {
            double a = dir + (r.NextDouble() - .5) * fan, d = reach * (.3 + .7 * r.NextDouble()); int len = 1 + r.Next(4); Rgba c = i % 4 == 0 ? White : i % 4 == 3 ? Ember : Lava;
            for (int k = 0; k < len; k++) { Pt q = at + Dir(a, d + k); if (q.Y < G - 1) g.C.Set((int)q.X, (int)q.Y, k == 0 && len > 2 ? Blaze : c); }
        }
    }
    /// <summary>One jagged tooth, pointing along dir.</summary>
    static void Spike(Fig g, Pt at, double dir, double len, double half, Rgba edge, Rgba body)
    {
        var p = new Part(g.W, g.H); Pt n = Dir(dir + 90, half), tip = at + Dir(dir, len);
        p.C.Poly(new[] { at - n, tip, at + n }, body); p.C.Poly(new[] { at - n * .3, at + Dir(dir, len * .75), at + n * .5 }, edge);
        for (int y = 0; y < G; y++) for (int x = 0; x < g.W; x++) if (p.C.Get(x, y).A > 0) { g.C.Set(x, y, p.C.Get(x, y)); g.M[y * g.W + x] = Mat.Fx; }
    }
    static readonly Ramp HornIron = new(FunkyLook.Ink, Ember, Lava, White, White);
    static void Slash(Fig g, Pt c, double rx, double ry, double from, double to, double w) => g.Smear(c, rx, ry, 0, from, to, w, White, Ember, Steel);
    static void Fade(Fig g, Pt c, double rx, double ry, double from, double to, double w) => g.Smear(c, rx, ry, 0, from, to, w, Lava, Blaze, Steel);

    // 13 frames over 0.42 s (32 ms each); the charge connects at 0.10 s = frame 3 (0.097) and lasts to frame 7.
    // Head down behind the hat, blade level beside it: two horns. Stomp, go, and a toss of the head at the end like the goat.
    static IEnumerable<FunkyPose> HornRush()
    {
        var paw = Ready.With(p => { p.HipX = -10; p.HipY = -20; p.Lean = 48; p.NX = -22; p.NR = 10; p.FX = 8; p.HNX = -6; p.HNY = 10; p.Sword = -8; p.HFX = 17; p.HFY = -6; p.EF = 1; p.HeadRot = 14; p.Hat = 10; p.Tail = 205; p.Bend = 60; p.Curl = 120; p.Face = FunkyFace.Smirk; });
        var rush = Ready.With(p => { p.HipX = -8; p.HipY = -20; p.Lean = 72; p.HeadRot = 34; p.HeadY = 2; p.Hat = 22; p.HNX = 13; p.HNY = 9; p.Sword = -3; p.HFX = -17; p.HFY = -10; p.EF = 1; p.Drag = 11; p.Lift = 5; p.Tail = 188; p.Bend = 4; p.Curl = -24; p.Saya = 8; p.Face = FunkyFace.Fierce; });
        void Horns(Fig g, FunkyRig r, double k)
        {
            Pt c = r.HeadAt + new Pt(0, -15).Rotate(r.HeadTurn);
            foreach (int s in new[] { -1, 1 })
            {
                Pt H(double x, double y) => c + new Pt(s * x, y * k).Rotate(r.HeadTurn + 14);
                var p = new Part(g.W, g.H); p.Ribbon(new[] { H(5, -3), H(13, -7), H(15, -15), H(11, -24) }, 3.2, 3, 2, .4).Form(HornIron, 1, 1); p.C.Outline(FunkyLook.Ink);
                for (int y = 0; y < G; y++) for (int x = 0; x < g.W; x++) if (p.C.Get(x, y).A > 0) g.C.Set(x, y, p.C.Get(x, y));
            }
        }
        yield return paw; yield return paw.With(p => { p.HipX = -12; p.HipY = -18; p.NY = -9; p.NX = -18; p.NR = 30; p.Lean = 56; p.HeadRot = 24; p.Hat = 16; p.HNX = -9; p.HNY = 7; p.Tail = 225; });
        yield return Fx(paw.With(p => { p.HipX = -13; p.HipY = -16; p.NX = -27; p.NR = 20; p.Lean = 64; p.HeadRot = 30; p.Hat = 20; p.HNX = -8; p.HNY = 5; p.HFX = 14; p.HFY = 4; p.Tail = 235; p.Lift = -3; p.Face = FunkyFace.Fierce; }), (g, r) => Sparks(g, At(-30, 2), 205, 60, 14, 7, 1));
        double[,] leg = { { -28, 0, 30, 17, 0, 0 }, { -14, -9, 40, 8, 0, 10 }, { 6, -10, 0, -16, 0, 25 }, { 18, 0, -8, -26, -5, 45 } };
        for (int i = 0; i < 4; i++)
        {
            int k = i; yield return Fx(rush.With(p => { p.NX = leg[k, 0]; p.NY = leg[k, 1]; p.NR = leg[k, 2]; p.FX = leg[k, 3]; p.FY = leg[k, 4]; p.FR = leg[k, 5]; p.HipY += new[] { 1, -1, -2, 2 }[k]; p.Curl += k * 14; p.Drag -= k; p.HNY += k % 2; }), (g, r) =>
            {
                if (k < 3) Horns(g, r, new[] { 1, .8, .45 }[k]);
                if (k is 0 or 3) Sparks(g, At(k == 0 ? 14 : 12, 1), 200, 50, 16, 8, k + 3);
                for (int s = 0; s < 3; s++) g.Dash(At(-34 - (s * 9 + k * 7) % 11, 14 + s * 11), 9 + (s * 5 + k * 3) % 9, s % 2 == 0 ? Ember : Steel);
            });
        }
        var toss = Ready.With(p => { p.HipX = 0; p.HipY = -21; p.Lean = 4; p.NX = -16; p.FX = 18; p.HeadRot = -34; p.HatY = 2; p.Hat = -10; p.HNX = 18; p.HNY = -8; p.Sword = -58; p.HFX = -16; p.HFY = 4; p.Drag = -6; p.Lift = 4; p.Tail = 205; p.Bend = 40; p.Curl = 60; p.Face = FunkyFace.Smirk; });
        yield return Mix2(rush, toss, .5).With(p => { p.FX = 20; p.NX = -14; p.HeadRot = 0; }); yield return toss; yield return toss.With(p => { p.HeadRot = -26; p.Hat = 8; p.HatY = 0; p.Lift = -2; p.Drag = -2; p.HipY = -22; p.Curl = 120; });
        yield return Mix2(toss, Ready, .5); yield return Ready.With(p => { p.HipY = -22; p.HeadRot = 8; p.Face = FunkyFace.Smirk; }); yield return Ready;
    }
    static FunkyPose Mix2(FunkyPose a, FunkyPose b, double t) => FunkyPose.Mix(a, b, t);

    // 19 frames over 0.60 s (32 ms each); the swing lands at 0.16 s = frame 5 (0.158), its echo at 0.34 s = frame 11 (0.347).
    // The katana weighs as much as he pretends it does. It drags on the floor, comes round, and takes him with it for a full turn.
    static IEnumerable<FunkyPose> IronCleave()
    {
        var haul = Ready.With(p => { p.TwoHands = true; p.HipX = -2; p.HipY = -20; p.Lean = 34; p.NX = -18; p.FX = 16; p.HNX = -12; p.HNY = 15; p.EN = 1; p.Sword = 148; p.SwordFront = false; p.HeadRot = -6; p.Hat = 4; p.Tail = 215; p.Bend = 60; p.Curl = 120; p.Saya = -14; p.Face = FunkyFace.Fierce; });
        var swing = Ready.With(p => { p.TwoHands = true; p.HipX = -8; p.HipY = -18; p.Lean = -24; p.NX = -24; p.NR = 14; p.FX = 20; p.HNX = 24; p.HNY = 8; p.Sword = 2; p.HeadRot = 12; p.Hat = -10; p.HatY = 2; p.Drag = 10; p.Lift = 7; p.Tail = 172; p.Bend = -10; p.Curl = -40; p.Saya = 8; p.Face = FunkyFace.Fierce; });
        var back = Ready.With(p => { p.Back = true; p.TwoHands = true; p.HipX = 4; p.HipY = -23; p.Lean = -10; p.NX = -12; p.FX = 14; p.HNX = -20; p.HNY = 4; p.EN = 1; p.Sword = 178; p.SwordFront = false; p.Drag = -9; p.Lift = 6; p.Hat = 8; p.HatY = 1; p.Tail = 8; p.Bend = -50; p.Curl = -60; });
        void Scrape(Fig g, FunkyRig r, double a, int k) => Sparks(g, (r.HaN + Dir(a, 33)) with { Y = G - 2 }, 200, 70, 13, 8, k);
        yield return haul.With(p => { p.HipX = -6; p.HipY = -24; p.Lean = 16; p.HNX = -8; p.HNY = 19; p.Sword = 140; });
        yield return Fx(haul.With(_ => { }), (g, r) => Scrape(g, r, 148, 1)); yield return Fx(haul.With(p => { p.HipX = 2; p.HipY = -17; p.Lean = 46; p.HNX = -17; p.HNY = 11; p.Sword = 150; p.Tail = 230; }), (g, r) => Scrape(g, r, 150, 2));
        yield return Fx(haul.With(p => { p.HipX = 5; p.HipY = -16; p.Lean = 50; p.FX = 20; p.HNX = -20; p.HNY = 9; p.Sword = 150; p.Tail = 240; p.Hat = 8; }), (g, r) => Scrape(g, r, 150, 3));
        yield return Fx(haul.With(p => { p.HipX = 2; p.HipY = -18; p.Lean = 26; p.FX = 20; p.HNX = -4; p.HNY = 22; p.SwordFront = true; p.Sword = 120; p.Drag = 5; p.Hat = -4; }), (g, r) => { Slash(g, At(2, 28), 50, 20, 190, 110, 6); });
        yield return Fx(swing.With(_ => { }), (g, r) => { Slash(g, At(4, 31), 56, 17, 165, 2, 11); Spike(g, At(57, 25), 8, 16, 3.5, White, Ember); Spike(g, At(48, 20), 24, 13, 3, Lava, Ember); Spike(g, At(36, 17), 38, 10, 2.6, Lava, Ember); });
        yield return Fx(swing.With(p => { p.HipX = -5; p.Sword = -10; p.HNX = 24; p.HNY = 3; p.Lean = -32; p.HipY = -20; p.NY = -5; p.NR = 34; p.Drag = 6; }), (g, r) => Fade(g, At(4, 31), 56, 17, 100, -12, 5));
        yield return swing.With(p => { p.HipX = 6; p.HipY = -25; p.Sword = -24; p.Blade = .6; p.HNX = 20; p.HNY = -4; p.Lean = 14; p.NX = -4; p.NY = -9; p.NR = 40; p.Drag = 6; p.SwordFront = false; p.Tail = 150; });
        yield return back; yield return back.With(p => { p.HNX = -21; p.HNY = 9; p.Sword = 160; p.Lean = -16; p.FX = 18; p.FY = -6; p.HipY = -20; });
        yield return haul.With(p => { p.HipX = -4; p.HipY = -17; p.Lean = 30; p.HNX = -8; p.HNY = 20; p.Sword = 140; p.SwordFront = true; p.Drag = 7; p.Lift = 4; p.Tail = 160; });
        // the echo: he comes all the way round and the blade passes again, lower and lighter
        var again = swing.With(p => { p.HeadRot = 6; p.HipX = 2; p.HipY = -14; p.Lean = 22; p.FX = 25; p.HNX = 22; p.HNY = 11; p.Sword = 9; p.Hat = 6; p.Face = FunkyFace.Smirk; });
        yield return Fx(again.With(_ => { }), (g, r) => { Fade(g, At(4, 22), 56, 14, 165, 10, 6); Sparks(g, At(54, 17), -20, 80, 15, 8, 9); });
        yield return Fx(again.With(p => { p.Drag = 5; p.Lift = 2; p.HipX = 4; }), (g, r) => g.Smear(At(4, 22), 56, 14, 0, 80, 4, 2, Pale, Steel, Steel));
        yield return again.With(p => { p.Drag = 0; p.Lift = -2; p.HatY = 0; p.Hat = 10; p.HipX = 5; p.Sword = 16; p.Tail = 195; p.Bend = 40; }); yield return again.With(p => { p.Drag = -2; p.Lift = -1; p.HatY = 0; p.Sword = 18; p.Tail = 200; p.Bend = 60; p.Curl = 80; });
        // hoists it on the shoulder like a lumberjack
        yield return Ready.With(p => { p.TwoHands = true; p.HipX = -2; p.HipY = -22; p.Lean = 6; p.HNX = 15; p.HNY = -2; p.Sword = -75; p.Hat = -6; p.Face = FunkyFace.Smirk; });
        var rest = Ready.With(p => { p.HipX = -6; p.HipY = -27; p.Lean = -4; p.HNX = 9; p.HNY = 5; p.Sword = -140; p.SwordFront = false; p.HeadRot = -8; p.Face = FunkyFace.Smirk; });
        yield return rest; yield return rest.With(p => { p.HipY = -25; p.Hat = 5; }); yield return Ready;
    }

    // 19 frames over 0.76 s (40 ms each); blade contact at 0.28 s = frame 7 exactly. He lands at 0.36 s = frame 9 and the floor bursts at 0.39 s = frame 10 (0.40).
    // The game lifts him, so airborne frames stay over the foot line with the legs folded up.
    static IEnumerable<FunkyPose> ForgeHammer()
    {
        var hang = Ready.With(p => { p.TwoHands = true; p.HipX = -2; p.HipY = -28; p.Lean = -20; Legs(p, -13, 14, 9, 15, 70, 25); p.HNX = 1; p.HNY = -24; p.EN = -1; p.Sword = -112; p.SwordFront = false; p.HeadRot = -4; p.Hat = -6; p.HatY = 1; p.Drag = -4; p.Lift = 3; p.Tail = 150; p.Bend = 40; p.Curl = 90; p.Saya = 40; p.Face = FunkyFace.Fierce; });
        var drop = Ready.With(p => { p.TwoHands = true; p.HipX = 0; p.HipY = -27; p.Lean = 38; Legs(p, -20, 6, -8, 16, 70, 50); p.HNX = 21; p.HNY = 8; p.Sword = 26; p.HeadRot = 4; p.Hat = -12; p.HatY = 5; p.Drag = 2; p.Lift = 12; p.Tail = 262; p.Bend = 0; p.Curl = 20; p.Face = FunkyFace.Fierce; });
        var slam = Ready.With(p => { p.TwoHands = true; p.HipX = -3; p.HipY = -11; p.Lean = 58; p.NX = -21; p.NR = 14; p.FX = 15; p.HNX = 17; p.HNY = 17; p.Sword = 12; p.HeadRot = 0; p.Hat = 4; p.Tail = 240; p.Bend = 20; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Ready.With(p => { p.TwoHands = true; p.HipX = -4; p.HipY = -31; p.Lean = 14; p.NX = -12; p.NR = 45; p.FX = 4; p.FR = 30; p.HNX = 16; p.HNY = 3; p.Sword = -70; p.Lift = -7; p.Hat = 6; p.Tail = 130; p.Bend = 10; p.Curl = 10; });
        yield return Ready.With(p => { p.TwoHands = true; p.HipX = -2; p.HipY = -30; p.Lean = 0; Legs(p, -9, 24, 6, 19, 60, 35); p.HNX = 8; p.HNY = -21; p.EN = -1; p.Sword = -85; p.SwordFront = false; p.Lift = -8; p.Hat = 4; p.Tail = 115; p.Bend = 10; p.Curl = 0; });
        yield return Mix2(hang, hang, 0).With(p => { p.Lean = -12; p.Sword = -98; p.Lift = -3; p.Tail = 130; p.Bend = 20; }); yield return hang;
        yield return Fx(hang.With(p => { p.Lean = -26; p.Sword = -124; p.Tail = 165; p.Curl = 130; p.HatY = 2; }), (g, r) => g.Glint(r.HaN + Dir(-124, 32), 3, White, Lava));
        yield return Fx(hang.With(p => { p.Lean = -28; p.Sword = -128; p.Tail = 170; p.Curl = 150; p.HatY = 3; p.Lift = 5; }), (g, r) => { Pt t = r.HaN + Dir(-128, 32); g.Glint(t, 6, White, Ember); Sparks(g, t, -90, 360, 11, 7, 2); });
        yield return Fx(hang.With(p => { p.Lean = 2; p.HNX = 8; p.HNY = -23; p.Sword = -92; p.HatY = 4; p.Lift = 8; p.Tail = 215; p.Bend = 20; }), (g, r) => Slash(g, At(2, 42), 46, 44, -140, -88, 5));
        yield return Fx(drop.With(_ => { }), (g, r) => { Slash(g, At(4, 38), 52, 48, -118, 30, 13); Spike(g, At(48, 62), -34, 13, 3.5, White, Ember); Spike(g, At(54, 45), -8, 11, 3, Lava, Ember); });
        yield return Fx(drop.With(p => { p.HipY = -23; p.Lean = 48; p.HNX = 19; p.HNY = 13; p.Sword = 34; p.HatY = 7; Legs(p, -19, 12, 6, 17, 50, 10); }), (g, r) => Fade(g, At(4, 38), 52, 46, -30, 40, 5));
        yield return Fx(slam.With(p => { p.HipY = -13; p.Lift = 9; p.HatY = 8; p.Hat = -10; p.Tail = 262; }), (g, r) => Sparks(g, At(44, 2), -90, 130, 12, 8, 4));
        yield return Fx(slam.With(p => { p.HipY = -9; p.Lean = 64; p.Lift = 4; p.HatY = 5; }), (g, r) =>
        {
            foreach (var (x, a, l) in new[] { (36, -120, 13), (43, -92, 22), (50, -66, 17), (56, -40, 11), (-30, -112, 12), (-37, -140, 9) }) Spike(g, At(x, 1), a, l, 3.4, White, x < 0 ? Steel : Ember);
            Sparks(g, At(45, 6), -90, 150, 30, 14, 5); Sparks(g, At(-34, 4), -110, 90, 18, 7, 6);
        });
        yield return Fx(slam.With(p => { p.HipY = -10; p.HatY = -1; p.Hat = 8; p.Lift = -2; p.Tail = 225; }), (g, r) => { foreach (var (x, a, l) in new[] { (43, -92, 12), (52, -60, 9), (-36, -125, 7) }) Spike(g, At(x, 1), a, l, 2.6, Lava, Blaze); Sparks(g, At(45, 14), -90, 150, 32, 11, 7); });
        yield return Fx(slam.With(p => { p.HipY = -11; p.Lift = -1; p.Tail = 205; p.Curl = 110; }), (g, r) => Sparks(g, At(45, 18), -90, 170, 34, 6, 8));
        yield return slam.With(p => { p.HipY = -12; p.Tail = 195; p.Curl = 150; p.Face = FunkyFace.Smirk; p.HeadRot = -6; }); yield return slam.With(p => { p.HipY = -12; p.Tail = 192; p.Curl = 165; p.Face = FunkyFace.Smirk; p.HeadRot = -10; });
        // the blade is stuck, of course: one good tug
        yield return slam.With(p => { p.HipX = -8; p.HipY = -17; p.Lean = 26; p.HNX = 19; p.HNY = 15; p.Sword = 20; p.Hat = -6; p.HeadRot = 4; p.Tail = 170; });
        yield return Fx(Ready.With(p => { p.HipX = -10; p.HipY = -22; p.Lean = -14; p.FY = -7; p.FR = -18; p.TwoHands = true; p.HNX = 17; p.HNY = -4; p.Sword = -52; p.Hat = -10; p.HatY = 2; p.Lift = -3; p.Tail = 150; p.Face = FunkyFace.Smirk; }), (g, r) => Sparks(g, At(44, 3), -100, 70, 12, 5, 9));
        yield return Ready.With(p => { p.HipX = -7; p.HNX = 10; p.HNY = 4; p.Sword = -120; p.SwordFront = false; p.Hat = 5; p.Lean = 6; p.Face = FunkyFace.Smirk; }); yield return Ready;
    }

    // 29 frames over 0.94 s (32 ms each), five to a bang; the head comes down at 0.14, 0.30, 0.46 and 0.62 s = frames 4, 9, 14 and 19 (0.130, 0.292, 0.454, 0.616).
    // Feet stay planted wide while the upper body makes a full circle: down in front, under, up behind, over the top. The tail keeps the hat spinning overhead so the hair is free.
    static IEnumerable<FunkyPose> SteelTempest()
    {
        FunkyPose Bang(int f, int beat)
        {
            bool big = beat == 3; double st = beat % 2 == 0 ? 0 : 6; var b = Ready.With(p => { p.HatOff = true; p.NX = -19 + st; p.FX = 19 + st; p.HipX = 0; p.HipY = -22; p.Face = FunkyFace.Fierce; p.HFX = -14; p.HFY = 10; });
            return (f switch
            {
                // slam: folded over the front knee, hair and blade flung ahead
                0 => b.With(p => { p.HipX = 3; p.HipY = big ? -16 : -19; p.Lean = 84; p.HeadRot = 52; p.HNX = 22; p.HNY = 3; p.Sword = 14; p.HFX = -20; p.HFY = -9; p.Drag = 6; p.Lift = 8; }),
                // under: back to us, head between the knees, blade scything low
                1 => b.With(p => { p.Back = true; p.HipX = 1; p.HipY = -21; p.Lean = 122; p.HeadRot = 30; p.HNX = 4; p.HNY = 20; p.Sword = 150; p.HFX = 16; p.HFY = 8; p.Lift = 7; }),
                // up the other side
                2 => b.With(p => { p.Flip = true; p.Back = true; p.NX = -19 - st; p.FX = 19 - st; p.HipX = 0; p.HipY = -23; p.Lean = 66; p.HeadRot = 10; p.HNX = 20; p.HNY = -4; p.Sword = -12; p.Drag = 6; p.Lift = 5; }),
                3 => b.With(p => { p.HipX = -2; p.HipY = -26; p.Lean = -34; p.HeadRot = -24; p.HNX = -14; p.HNY = -18; p.EN = -1; p.Sword = -150; p.SwordFront = false; p.HFX = 18; p.HFY = 2; p.EF = -1; p.Drag = -5; }),
                // over the top
                _ => b.With(p => { p.HipX = 1; p.HipY = -29; p.Lean = 12; p.HeadRot = -20; p.HNX = 6; p.HNY = -24; p.EN = -1; p.Sword = -72; p.SwordFront = false; p.HFX = 18; p.HFY = 8; p.EF = -1; p.Lift = -4; p.NY = beat % 2 == 0 ? -4 : 0; p.FY = beat % 2 == 0 ? 0 : -4; }),
            }).With(p => { p.Tail = p.Flip ? 285 : 255; p.Bend = p.Flip ? -10 : 12; p.Curl = p.Flip ? -20 : 25; });
        }
        // Strands trail the way the head came from; "come" is that direction on screen.
        FunkyPose Dress(FunkyPose q, int f, int n, Action<Fig, FunkyRig> after)
        {
            double come = new[] { -52, 20, 168, 118, 200 }[f]; if (q.Flip) come = 180 - come;
            return Fx(q, after, (g, r) => { HatSpin(g, r, n); Mane(g, r, come, f is 0 ? 25 : 20, n); });
        }
        yield return Dress(Ready.With(p => { p.HatOff = true; p.HipX = -4; p.HipY = -20; p.Lean = 20; p.HeadRot = 10; p.NX = -17; p.FX = 17; p.HNX = 13; p.HNY = 14; p.Tail = 245; p.Bend = 10; p.Curl = 30; p.Face = FunkyFace.Smirk; }), 3, 0, null);
        yield return Dress(Bang(3, 1).With(p => { p.Lean = -16; p.HipY = -22; p.HeadRot = -14; }), 3, 1, null); yield return Dress(Bang(3, 1), 3, 2, null); yield return Dress(Bang(4, 1), 4, 3, null);
        for (int beat = 0; beat < 4; beat++) for (int f = 0; f < (beat == 3 ? 1 : 5); f++)
        {
            int b = beat, k = f, n = 4 + beat * 5 + f; bool big = b == 3;
            yield return Dress(Bang(f, beat), f, n, (g, r) =>
            {
                if (k == 0) { Slash(g, At(2, 34), big ? 60 : 53, big ? 44 : 38, -78, 20, big ? 12 : 8); if (big) { Spike(g, At(56, 48), -20, 14, 3.5, White, Ember); Spike(g, At(48, 63), -45, 13, 3.5, Lava, Ember); Sparks(g, At(52, 14), -40, 120, 22, 12, 3); } }
                if (k == 1) Fade(g, At(0, 26), 50, 20, 10, 140, 5);
                if (k == 2) g.Smear(At(0, 32), 50, 32, 0, 95, 0, 4, Pale, Steel, Steel);
            });
        }
        // holds the last bang, then flips the hair back and lets the hat drop into place
        var low = Bang(0, 3).With(p => { p.HipY = -15; p.Lean = 78; p.HeadRot = 40; p.HNY = 9; p.Sword = 24; p.Drag = 2; p.Lift = 0; });
        yield return Dress(low, 1, 20, (g, r) => Fade(g, At(2, 34), 60, 44, -30, 26, 5)); yield return Dress(low.With(p => { p.HipY = -14; p.Lean = 74; }), 1, 21, null); yield return Dress(low.With(p => { p.HipY = -14; p.Lean = 74; p.HeadRot = 34; }), 1, 22, null);
        var flick = Ready.With(p => { p.HatOff = true; p.HipX = -2; p.HipY = -27; p.Lean = -18; p.HeadRot = -22; p.NX = -17; p.FX = 16; p.HNX = 18; p.HNY = 6; p.Sword = -20; p.HFX = -16; p.HFY = 6; p.Tail = 262; p.Bend = 14; p.Curl = 40; p.Lift = -3; p.Face = FunkyFace.Smirk; });
        yield return Dress(flick, 4, 23, null); yield return Fx(flick.With(p => { p.Lean = -10; p.HeadRot = -14; p.Tail = 240; p.Bend = 40; p.Curl = 60; }), (g, r) => r.Look.Hat(g, r.HeadAt + new Pt(-2, -33), -18), (g, r) => Mane(g, r, 150, 15, 1));
        yield return flick.With(p => { p.HatOff = false; p.HatY = 7; p.Hat = 10; p.Lean = 0; p.HeadRot = -8; p.Tail = 215; p.Bend = 60; p.Curl = 90; });
        yield return Ready.With(p => { p.HipY = -21; p.HatY = -1; p.Hat = 4; p.HeadRot = 8; p.Lift = 3; p.Face = FunkyFace.Smirk; }); yield return Ready.With(p => { p.HeadRot = 10; p.Hat = -5; p.Face = FunkyFace.Smirk; }); yield return Ready;
    }
    static void HatSpin(Fig g, FunkyRig r, int n) => r.Look.Hat(g, r.TailTip + new Pt(0, -4), new[] { -20, -6, 14, 22, 6, -12 }[n % 6], new[] { 1, .96, .92, .96 }[n % 4]);
    /// <summary>His shaggy mane let loose: four strands from the skull that trail toward an angle and curl at the ends.</summary>
    static void Mane(Fig g, FunkyRig r, double come, double len, int n)
    {
        for (int i = 0; i < 4; i++)
        {
            double a = come + (i - 1.5) * 17, wave = (n + i) % 2 == 0 ? 26 : -18; Pt s = r.HeadAt + new Pt(-3 + i * 2, -9).Rotate(r.HeadTurn), m = s + Dir(a, 6 + len * .4), e = m + Dir(a + wave, len * (i is 1 or 2 ? .62 : .45));
            g.Add(Mat.Fur, FunkyLook.Fur.Line, t => t.Ribbon(new[] { s, m, e }, 3, 2.4, .5).Form(FunkyLook.Fur, 1, 1));
        }
    }

    // 22 frames over 1.36 s (62 ms each); the strum is at 0.50 s = frame 8 (0.495), the eruption at 0.74 s = frame 12 (0.742).
    // A knee slide to the edge of the stage, sword strapped across him like a guitar.
    static IEnumerable<FunkyPose> Apocalypse()
    {
        var knees = Ready.With(p => { p.Held = Grip.Body; p.GX = -3; p.GY = -3; p.Sword = -26; p.HipX = -4; p.HipY = -14; p.Lean = -40; p.NX = -11; p.NR = 55; p.FX = -4; p.FR = 55; p.HNX = 15; p.HNY = 9; p.EN = 1; p.HFX = 18; p.EF = 1; p.HeadRot = -8; p.Hat = -4; p.Drag = 5; p.Tail = 172; p.Bend = 30; p.Curl = 60; p.Saya = 4; p.Face = FunkyFace.Smirk; });
        void Skid(Fig g, int k) { Sparks(g, At(2, 1), 192, 34, 30, 11, k + 20); for (int s = 0; s < 3; s++) g.Dash(At(-28 - (s * 8 + k * 5) % 13, 3 + s * 9), 12 + (s * 5 + k * 3) % 9, s % 2 == 0 ? Ember : Steel); }
        yield return Ready.With(p => { p.HipX = -8; p.HipY = -25; p.Lean = 32; p.NX = -24; p.NR = 35; p.NY = -4; p.FX = 13; p.HNX = 8; p.HNY = 13; p.Sword = -30; p.Drag = 5; p.Tail = 215; });
        yield return knees.With(p => { p.HipY = -24; p.HipX = -6; p.Lean = 4; p.NX = -24; p.NY = -5; p.FX = -10; p.FY = -7; p.Lift = 5; p.HatY = 3; p.Tail = 235; });
        for (int i = 0; i < 4; i++) { int k = i; yield return Fx(knees.With(p => { p.Lean = -40 - k * 2 + k % 2 * 6; p.Drag = 8 - k; p.HNX += k % 2 * 4 - 1; p.HNY += k % 2 * 5 - 2; p.HFX -= k % 2 * 6; p.HeadRot = k % 2 * 18 - 10; p.Hat = k % 2 * -8 + 3; p.Curl += k * 24; p.HatY = k == 0 ? 2 : 0; }), (g, r) => Skid(g, k)); }
        // arm all the way up, the whole hall waiting for it
        var wind = knees.With(p => { p.HNY = -22; p.EN = -1; p.Lean = -42; p.HeadRot = -8; p.Drag = 2; p.Tail = 165; p.Bend = 60; p.Curl = 120; p.HNX = -14; });
        yield return Fx(wind.With(_ => { }), (g, r) => Skid(g, 5)); yield return Fx(wind.With(p => { p.HNX = -17; p.HNY = -19; p.Lean = -48; p.HipY = -15; }), (g, r) => g.Glint(r.HaN + new Pt(0, -5), 4, White, Lava));
        var strum = knees.With(p => { p.Lean = 14; p.HNX = 13; p.HNY = 20; p.EN = 1; p.HeadRot = 26; p.Hat = -14; p.HatY = 3; p.Lift = 6; p.Drag = 0; p.Tail = 235; p.Bend = 0; p.Curl = 20; p.Sword = -20; p.Face = FunkyFace.Fierce; });
        yield return Fx(strum.With(_ => { }), (g, r) => { Slash(g, r.HaN + new Pt(-14, -19), 26, 28, -45, 60, 8); foreach (var (a, l) in new[] { (-70, 15), (-38, 21), (-4, 24), (24, 15) }) Spike(g, r.HaN + new Pt(8, -9) + Dir(a, 8), a, l, 3.2, White, Ember); });
        yield return Fx(strum.With(p => { p.HNY = 22; p.HNX = 10; p.HatY = 1; p.Lift = 1; }), (g, r) => { foreach (var (a, l) in new[] { (-55, 10), (-20, 13), (12, 10) }) Spike(g, r.HaN + new Pt(12, -10) + Dir(a, 14), a, l, 2.2, Lava, Blaze); });
        yield return strum.With(p => { p.Lean = 20; p.HipY = -13; p.HeadRot = 34; p.Hat = 0; p.HatY = 0; p.Lift = -2; p.HNX = 6; p.HNY = 21; p.Tail = 200; p.Curl = 90; }); yield return strum.With(p => { p.Lean = 28; p.HipY = -12; p.HeadRot = 38; p.Hat = 4; p.HatY = 0; p.Lift = -3; p.HNX = 2; p.HNY = 21; p.Tail = 190; p.Curl = 150; });
        // eruption: head back, horns to the sky
        var hail = knees.With(p => { p.HornN = true; p.HipX = -2; p.HipY = -16; p.Lean = -38; p.HeadRot = -30; p.HNX = 17; p.HNY = -20; p.EN = -1; p.Sword = -12; p.HFX = 19; p.Drag = 3; p.Lift = 9; p.HatY = 2; p.Hat = -8; p.Tail = 250; p.Bend = -10; p.Curl = -50; p.Face = FunkyFace.Fierce; });
        void Embers(Fig g, int k) { for (int i = 0; i < 9; i++) { int x = new[] { -38, -24, -44, 30, 42, 20, 50, -30, 36 }[i], y = (i * 23 + k * 7) % 78 + 4; if (g.C.Get(CX + x, G - y).A == 0) { g.C.Set(CX + x, G - y, i % 3 == 0 ? White : i % 3 == 1 ? Lava : Ember); g.C.Set(CX + x, G - y + 1, Blaze); } } }
        yield return Fx(hail.With(p => { p.HatY = 6; p.Hat = -16; p.Lift = 12; p.HipY = -17; }), (g, r) => { g.Rim(_ => Lava, 1, 0); g.Rim(_ => White, 1, -1); foreach (var (a, l) in new[] { (-120, 9), (-90, 12), (-60, 9) }) Spike(g, r.HaN + new Pt(0, -2) + Dir(a, 11), a, l, 2, White, Ember); Embers(g, 0); });
        for (int i = 0; i < 5; i++) { int k = i; yield return Fx(hail.With(p => { p.HipY += k % 2; p.Lift = 9 - k * 2; p.HatY = Math.Max(0, 3 - k); p.Hat += k * 2; p.HeadRot += k; p.Curl += Sin(k / 5.0) * 40; p.Bend += Cos(k / 5.0) * 14; p.Horned = k % 2 * 10; if (k > 1) p.Face = FunkyFace.Smirk; }), (g, r) => { if (k < 2) g.Rim(_ => k == 0 ? Lava : Ember, 1, 0); if (k < 4) Embers(g, k + 1); }); }
        yield return hail.With(p => { p.HornN = false; p.Lean = -8; p.HeadRot = -4; p.HNX = 21; p.HNY = 6; p.Lift = 0; p.HatY = 0; p.Hat = 6; p.Tail = 205; p.Bend = 40; p.Curl = 80; p.Face = FunkyFace.Smirk; });
        yield return Ready.With(p => { p.HipX = -4; p.HipY = -15; p.Lean = 26; p.NX = -20; p.NR = 40; p.FX = 13; p.Sword = -60; p.HNX = 15; p.HNY = 6; p.HeadRot = 0; p.Face = FunkyFace.Smirk; }); yield return Ready.With(p => { p.HipY = -20; p.Sword = -120; p.SwordFront = false; p.HNX = 17; p.HNY = 4; p.Hat = -5; p.Face = FunkyFace.Smirk; }); yield return Ready;
    }

    // 12 frames over 0.6 s (50 ms each). Guarding starts at once, so the blade is in the floor by frame 2 (0.10 s); the last frame is the hold.
    static IEnumerable<FunkyPose> IronGuard()
    {
        var iron = Ready.With(p => { p.HipX = -3; p.HipY = -21; p.Lean = 0; p.NX = -25; p.FX = 21; p.HNX = 16; p.HNY = 5; p.EN = 1; p.Sword = 90; p.HFX = 23; p.HFY = -7; p.EF = 1; p.HornF = true; p.Horned = 8; p.HeadRot = 0; p.Hat = 6; p.Tail = 176; p.Bend = 40; p.Curl = 130; p.Saya = 28; p.Face = FunkyFace.Sly; });
        yield return iron.With(p => { p.HornF = false; p.HipY = -29; p.HNX = 14; p.HNY = -14; p.Sword = 82; p.HFX = 8; p.HFY = 12; p.NX = -12; p.FX = 10; p.FY = -6; p.Lift = -4; p.Hat = -4; p.Tail = 150; });
        yield return iron.With(p => { p.HornF = false; p.HipY = -25; p.HNY = -2; p.HFX = 13; p.HFY = 8; p.Lift = 6; p.HatY = 3; p.Tail = 195; });
        yield return Fx(iron.With(p => { p.HipY = -18; p.HNY = 4; p.HFX = 19; p.HFY = 3; p.Lift = 4; p.HatY = 2; p.Tail = 215; p.Curl = 80; }), (g, r) => { double x = r.HaN.X - CX; Spike(g, At(x - 6, 1), -130, 9, 2.6, White, Steel); Spike(g, At(x + 6, 1), -50, 9, 2.6, White, Steel); Sparks(g, At(x, 3), -90, 160, 16, 9, 1); });
        yield return Fx(iron.With(p => { p.HipY = -19; p.HNY = 5; p.HFY = -11; p.Horned = -4; p.Lift = -2; p.Hat = 10; p.Tail = 200; }), (g, r) => { g.Glint(r.HaF + new Pt(1, -12), 3, White, Lava); Sparks(g, At(r.HaN.X - CX, 8), -90, 170, 19, 5, 2); });
        // a slow gleam runs up the steel, the rest of him does not move
        for (int i = 0; i < 8; i++) { int k = i; yield return Fx(iron.With(p => { p.HipY = -20 - Math.Min(k, 2) * .5; p.HNY = 4; p.Curl += Math.Min(k, 5) * 8; p.Hat = k == 0 ? 8 : 6; }), (g, r) => { if (k is > 0 and < 5) g.Glint(r.HaN + new Pt(0, 32 - k * 7), k == 4 ? 3 : 2, White, Pale); }); }
    }
}
