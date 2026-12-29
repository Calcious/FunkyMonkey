using ForgeCore;
using static CharacterForge.OwlPose;
using static CharacterForge.OwlLook;
using static CharacterForge.OwlBase;
namespace CharacterForge;

/// <summary>His attacks. The game moves him; the clips only pose him. The last frame of every telegraph is held, so it is a picture of its own.</summary>
public static partial class OwlClips
{
    static IEnumerable<Clip> Attacks()
    {
        yield return Make("telegraph_silent_wing", 20, false, Warn(9, WingTell, 3)); yield return Make("attack_silent_wing", 24, false, SilentWing());
        yield return Make("telegraph_falling_feather", 20, false, Warn(10, FeatherTell, 4)); yield return Make("attack_falling_feather", 20, false, FallingFeather());
        yield return Make("telegraph_moonlit_lament", 20, false, Warn(12, LamentTell, 5)); yield return Make("attack_moonlit_lament", 20, false, Lament());
        yield return Make("telegraph_midnight_waltz", 20, false, Warn(12, WaltzTell, 5)); yield return Make("attack_midnight_waltz", 10, false, Waltz());
        yield return Make("telegraph_quill_rain", 20, false, Warn(12, QuillTell, 5)); yield return Make("attack_quill_rain", 13, false, QuillRain());
        yield return Make("telegraph_moths", 20, false, Warn(12, MothTell, 4)); yield return Make("attack_moths", 20, false, Moths());
        yield return Make("telegraph_silent_hunt", 20, false, HuntTell()); yield return new("attack_silent_hunt", 1, false, new() { new Fig(W, H) });
        yield return Make("telegraph_candles_out", 20, false, Warn(18, HushTell, 7)); yield return Make("attack_candles_out", 12, false, CandlesOut());
        yield return Make("telegraph_final_goodbye", 20, false, Warn(12, GoodbyeTell, 4)); yield return Make("attack_final_goodbye", 16, false, Goodbye());
        yield return Make("telegraph_bleeding_moon", 20, false, MoonTell()); yield return Make("attack_bleeding_moon", 16, false, BleedingMoon());
        yield return Make("telegraph_last_song", 20, false, SongTell()); yield return Make("attack_last_song", 7, false, LastSong());
        yield return Make("telegraph_night_terror", 20, false, TerrorTell()); yield return new("attack_night_terror", 1, false, new() { new Fig(W, H) }); // the game shows hidden, eyes and glide instead
    }

    /// <summary>A small move the other way, then into the pose, a little too far, and settle.</summary>
    static OwlPose[] Warn(int n, OwlPose end, int arrive, Action<int, Fig, OwlRig> fx = null)
    {
        var dip = Mix(Stand, end, -.12).With(p => { p.HipY += 2; p.BladeN = Stand.BladeN; p.BladeF = Stand.BladeF; }); var over = Mix(Stand, end, 1.07).With(p => { p.BladeN = end.BladeN; p.BladeF = end.BladeF; }); // the blades never overshoot, or they would turn the long way round
        return Act(n, new[] { (0, Stand), (1, dip), (arrive, over), (Math.Min(n - 1, arrive + 3), end), (n - 1, end) }, fx, (i, p) => { if (i > arrive) p.WindX -= .3; });
    }
    /// <summary>Both arms and blades cut through at once. Shared by the landing poses.</summary>
    static readonly OwlPose Lunge = Stand.With(p => { p.HipX = 7; p.HipY = -26; p.Lean = 26; p.HeadRot = -10; p.HX = 2; p.NX = -20; p.NR = 24; p.NY = -1; p.FX = 22; p.WindX = -2; });

    // ---- the poses that are held ----------------------------------------------------------------------------------------
    // Low, one blade forward at eye height, the other hidden behind the coat.
    static readonly OwlPose WingTell = Stand.With(p => { p.HipX = -7; p.HipY = -26; p.Lean = 16; p.HeadRot = 2; p.NX = -20; p.FX = 13; p.HFX = 17; p.HFY = -1; p.BladeF = 8; p.HNX = -19; p.HNY = 13; p.BladeN = 172; p.NO = .55; p.NA = 206; p.NB = 200; p.NC = 135; p.WindX = -.8; });
    // Wings straight up, blades crossed low: about to leave the ground.
    static readonly OwlPose FeatherTell = Stand.With(p => { p.HipY = -23; p.Lean = 6; p.HeadRot = -14; p.NX = -11; p.FX = 12; p.NO = p.FO = 1; p.NA = 236; p.NB = 262; p.NC = 160; p.FA = 304; p.FB = 278; p.FC = 20; p.HNX = 10; p.HNY = 15; p.HFX = -2; p.HFY = 17; p.BladeN = -28; p.BladeF = 206; p.Fall = .7; });
    // One blade lifted to the moon, the other let go behind him.
    static readonly OwlPose LamentTell = Stand.With(p => { p.HipX = -2; p.HipY = -33; p.Lean = -8; p.HeadRot = -18; p.NX = -11; p.FX = 9; p.HFX = 15; p.HFY = -17; p.BladeF = -72; p.HNX = -17; p.HNY = 15; p.BladeN = 156; p.Eye = OwlEye.Shut; p.WindX = -.9; });
    // A deep bow to a partner who is not there.
    static readonly OwlPose WaltzTell = Stand.With(p => { p.HipX = -8; p.HipY = -30; p.Lean = 44; p.HeadRot = 4; p.HX = 2; p.NX = -17; p.FX = 10; p.HFX = 15; p.HFY = 12; p.BladeF = 24; p.HNX = -21; p.HNY = -2; p.BladeN = 200; p.Eye = OwlEye.Shut; p.NO = .7; p.NA = 210; p.NB = 200; p.NC = 125; });
    // Wings over his head like a hood, all quills pointing forward.
    static readonly OwlPose QuillTell = Stand.With(p => { p.HipX = -5; p.HipY = -31; p.Lean = -10; p.HeadRot = 6; p.NX = -13; p.FX = 9; p.NO = p.FO = 1; p.NA = 250; p.NB = 318; p.NC = 220; p.FA = 296; p.FB = 338; p.FC = 270; p.WL = .95; p.HNX = -18; p.HNY = 7; p.HFX = 20; p.HFY = 3; p.BladeN = 150; p.BladeF = -8; p.Glow = 1; });
    // Upright, wrapped up to the beak. Something moves in there.
    static readonly OwlPose MothTell = Stand.With(p => { p.Wrap = true; p.HasN = p.HasF = false; p.Belt = true; p.HipY = -34; p.Lean = 2; p.HY = 4; p.HeadRot = 6; p.HNX = 6; p.HNY = 12; p.HFX = -4; p.HFY = 13; p.Eye = OwlEye.Down; p.WindX = -.3; });
    // One finger before the beak. Hush.
    static readonly OwlPose HushTell = Reach(Stand.With(p => { p.HasN = p.HasF = false; p.Belt = true; p.HipY = -34; p.Lean = -3; p.HeadRot = 4; p.HNX = -11; p.HNY = 19; p.Near = OwlHand.Open; p.Far = OwlHand.Pinch; p.FarFront = true; p.Eye = OwlEye.Sad; p.WindX = -.5; }), r => r.HP(34, 36), true);
    // Sword still asleep, hand on the grip, eyes shut.
    static readonly OwlPose GoodbyeTell = Stand.With(p => { p.HasN = p.HasF = false; p.Belt = true; p.HipX = -5; p.HipY = -23; p.Lean = 32; p.HeadRot = 6; p.HX = 2; p.HY = 1; p.NX = -24; p.NR = 22; p.NY = -1; p.FX = 16; p.HNX = 12; p.HNY = 15; p.HFX = -1; p.HFY = 17; p.Eye = OwlEye.Shut; p.WindX = -1.5; });
    // Blades crossed above his head, the wings round them like a moon.
    static readonly OwlPose MoonPose = Stand.With(p => { p.HipY = -35; p.Lean = -2; p.HeadRot = -16; p.HX = 0; p.NX = -7; p.FX = 8; p.NO = p.FO = 1; p.NA = 204; p.NB = 262; p.NC = 140; p.FA = 336; p.FB = 278; p.FC = 40; p.WL = 1.1; p.HNX = -17; p.HNY = -17; p.HFX = 17; p.HFY = -18; p.NearBehind = true; p.BladeN = -53; p.BladeF = 231; p.Glow = 2; p.Eye = OwlEye.Glow; p.Fall = .5; });
    // The whole owl is one scream.
    static readonly OwlPose SongPose = Spread.With(p => { p.HipY = -28; p.Lean = 18; p.HeadRot = -30; p.NX = -15; p.FX = 14; p.Eye = OwlEye.Glow; p.NA = 216; p.NB = 232; p.NC = 125; p.FA = 324; p.FB = 308; p.FC = 55; p.HNX = -21; p.HNY = 5; p.HFX = 22; p.HFY = 3; p.BladeN = 168; p.BladeF = 8; });
    // Taller than he should be, no arms, only eyes.
    static readonly OwlPose TerrorPose = MothTell.With(p => { p.HipY = -38; p.OffY = -5; p.NR = p.FR = 46; p.Lean = 10; p.HeadRot = 12; p.HX = 3; p.Eye = OwlEye.Glow; p.Ears = -.15; p.NO = p.FO = .9; p.NA = 214; p.NB = 236; p.NC = 120; p.FA = 326; p.FB = 304; p.FC = 60; p.Fall = .5; p.Flutter = 2; });

    // ---- first act ------------------------------------------------------------------------------------------------------------
    // Contact on frame 3.
    static IEnumerable<OwlPose> SilentWing()
    {
        var cut = Lunge.With(p => { p.HFX = 18; p.HFY = 14; p.BladeF = 40; p.HNX = 24; p.HNY = 3; p.BladeN = -6; p.Glow = 1; }); var past = cut.With(p => { p.HFX = -4; p.HFY = 21; p.BladeF = 140; p.HNX = 22; p.HNY = -8; p.BladeN = -34; p.Lean = 30; });
        return Act(12, new[] { (0, WingTell), (2, WingTell.With(p => { p.HipX = -10; p.HFX = 8; p.HFY = -6; p.BladeF = -60; })), (3, cut), (4, past), (7, past), (11, Stand) },
            (i, g, r) => { if (i is >= 3 and <= 5) { Moonlight(g, new(CX + 24, Floor - 38), 66, 20, -6, 165, -45, i == 3 ? 12 : 7, 0, false, i == 5); if (i < 5) Trail(g, CX - 14, Floor - 52, Floor - 14, 5, i, 46); } if (i is >= 4 and <= 8) Burst(g, new(CX + 40, Floor - 40), 5, 14 + (i - 4) * 9, 6); });
    }
    // Up at 20%, hangs until 60%, the ground at 75% = frame 18.
    static IEnumerable<OwlPose> FallingFeather()
    {
        var up = Air.With(p => { p.OffY = -6; p.Lean = 4; p.NO = p.FO = 1; p.NA = 170; p.NB = 140; p.NC = 100; p.FA = 10; p.FB = 40; p.FC = 80; p.HNX = -9; p.HNY = 20; p.HFX = 10; p.HFY = 19; p.BladeN = 110; p.BladeF = 70; p.HeadRot = -16; p.WindY = 1.5; });
        var hang = Air.With(p => { p.OffY = -6; p.NO = p.FO = 1; p.NA = 214; p.NB = 196; p.NC = 115; p.FA = 326; p.FB = 344; p.FC = 65; p.HNX = -14; p.HNY = 14; p.HFX = 16; p.HFY = 13; p.BladeN = 140; p.BladeF = 40; p.HeadRot = 14; p.Eye = OwlEye.Shut; }); var aim = hang.With(p => { p.NA = 234; p.NB = 258; p.NC = 200; p.FA = 306; p.FB = 282; p.FC = 340; p.HNX = 3; p.HNY = 20; p.HFX = 4; p.HFY = 20; p.BladeN = 88; p.BladeF = 84; p.HeadRot = 20; p.Glow = 1; p.WindY = -3; p.Eye = OwlEye.Sad; });
        var hit = Stand.With(p => { p.HipX = -4; p.HipY = -19; p.Lean = 32; p.HeadRot = 4; p.NX = -19; p.FX = 16; p.HNX = 14; p.HNY = 17; p.HFX = 6; p.HFY = 19; p.BladeN = 70; p.BladeF = 62; p.Glow = 1; p.NO = p.FO = 1; p.NA = 226; p.NB = 238; p.NC = 160; p.FA = 314; p.FB = 302; p.FC = 20; p.WindY = -1; });
        return Act(24, new[] { (0, FeatherTell), (1, up), (4, up), (6, hang), (13, hang), (15, aim), (17, aim), (18, hit), (20, hit.With(p => { p.HipY = -21; p.NA = 200; p.NB = 200; p.FA = 340; p.FB = 340; p.Glow = 0; })), (23, Stand.With(p => { p.HipY = -29; p.Lean = 12; })) },
            (i, g, r) =>
            {
                if (i < 5) Burst(g, new(CX, Floor - 6), 9, 20 + i * 12, 4, 0, 180, 360, true); if (i is >= 5 and <= 14) Drift(g, new(CX, Floor - 60), 66, 54, 7, i / 14.0, 9); if (i is >= 15 and <= 17) for (int k = -4; k <= 4; k++) Line(g, new(CX + k * 11, 24 + Math.Abs(k) * 8), new(CX + k * 11, 24 + Math.Abs(k) * 8 + 34 - Math.Abs(k) * 5), k % 2 == 0 ? Violet : Deep, true);
                if (i is >= 18 and <= 21) { double k = i - 18; for (int s = -1; s <= 1; s += 2) Moonlight(g, new(CX + 6 + s * (16 + k * 16), Floor + 2), 30 + k * 8, 34 - k * 6, 0, s < 0 ? 180 : 0, s < 0 ? 270 : -90, 9 - k * 2, 0, true, i > 19); Burst(g, new(CX + 6, Floor - 8), 14, 26 + k * 20, 5, 0, 180, 360, i > 18); }
            }, (i, p) => { if (i is >= 6 and <= 13) { double b = Sin(i / 7.0); p.OffY += b * 2; p.NB += b * 8; p.FB -= b * 8; } });
    }
    // Three crescents: frames 3, 9, 14.
    static IEnumerable<OwlPose> Lament()
    {
        var one = Lunge.With(p => { p.HFX = 18; p.HFY = 16; p.BladeF = 56; p.HNX = -16; p.HNY = 17; p.BladeN = 150; p.Glow = 1; }); var load2 = Stand.With(p => { p.HipX = 2; p.HipY = -31; p.Lean = 4; p.HeadRot = -2; p.HFX = 2; p.HFY = 21; p.BladeF = 120; p.HNX = -21; p.HNY = 9; p.BladeN = 176; p.NX = -13; p.FX = 12; });
        var two = Lunge.With(p => { p.HNX = 22; p.HNY = -9; p.BladeN = -40; p.HFX = -6; p.HFY = 20; p.BladeF = 150; p.Glow = 1; p.Lean = 12; }); var load3 = LamentTell.With(p => { p.HNX = -5; p.HNY = -22; p.BladeN = -92; p.HFX = 14; p.HFY = -19; p.BladeF = -70; p.HipX = 2; p.OffY = -5; p.NR = p.FR = 34; p.NO = p.FO = .8; p.NA = 210; p.NB = 220; p.FA = 330; p.FB = 320; });
        var three = Lunge.With(p => { p.HipY = -22; p.Lean = 36; p.HNX = 17; p.HNY = 17; p.BladeN = 48; p.HFX = 15; p.HFY = 18; p.BladeF = 62; p.Glow = 1; });
        return Act(22, new[] { (0, LamentTell), (2, LamentTell.With(p => { p.Lean = -14; p.HFX = 10; p.BladeF = -100; })), (3, one), (5, one), (7, load2), (8, load2), (9, two), (11, two), (13, load3), (14, three), (17, three), (21, Stand) },
            (i, g, r) =>
            {
                if (i is >= 3 and <= 5) Moonlight(g, new(CX + 18, Floor - 38), 58, 44, 0, -110, 62, 14 - (i - 3) * 4, 0, false, i == 5); if (i is >= 9 and <= 11) Moonlight(g, new(CX + 16, Floor - 42), 60, 46, -14, 80, -80, 14 - (i - 9) * 4, 0, false, i == 11);
                if (i is >= 14 and <= 17) { Moonlight(g, new(CX + 18, Floor - 48), 74, 50, 0, -120, 68, 18 - (i - 14) * 4, 0, false, i > 15); if (i < 17) Burst(g, new(CX + 62, Floor - 18), 8, 12 + (i - 14) * 12, 8, 0, 180, 360); }
            });
    }

    // ---- the waltz -----------------------------------------------------------------------------------------------------------------
    // Four turns with an empty arm. Cuts on 3, 10, 17 and 25.
    static IEnumerable<OwlPose> Waltz()
    {
        var hold = Air.With(p => { p.OffY = -6; p.Lean = 4; p.HeadRot = -8; p.Eye = OwlEye.Shut; p.HFX = 21; p.HFY = -6; p.BladeF = -34; p.HNX = 12; p.HNY = 13; p.BladeN = 30; p.NO = p.FO = .5; p.NA = 190; p.NB = 176; p.NC = 120; p.FA = 350; p.FB = 4; p.FC = 70; });
        var cut = hold.With(p => { p.Lean = 14; p.HFX = 21; p.HFY = 9; p.BladeF = 14; p.HNX = -21; p.HNY = 6; p.BladeN = 186; p.Glow = 1; p.NO = p.FO = .9; p.NA = 196; p.NB = 184; p.NC = 120; p.FA = 344; p.FB = 356; p.FC = 60; p.WindX = -1.4; }); var turn = hold.With(p => { p.View = OwlView.Front; p.Lean = 0; p.HNX = -6; p.HNY = 20; p.HFX = 8; p.HFY = 19; p.BladeN = 110; p.BladeF = 70; p.WindX = 1; });
        int[] cuts = { 3, 10, 17, 25 }; var keys = new List<(int, OwlPose)> { (0, WaltzTell) }; for (int k = 0; k < 4; k++) { bool back = k % 2 == 1; int c = cuts[k]; void Key(int at, OwlPose p) => keys.Add((at, p.With(q => q.Flip = back))); Key(c - 2, turn); Key(c - 1, hold); Key(c, cut); Key(c + 1, cut.With(p => { p.BladeF = 40; p.HFY = 14; })); if (k < 3) Key(c + 3, hold); } keys.Add((29, Air.With(p => { p.OffY = -4; p.Flip = true; p.NO = p.FO = .3; })));
        return Act(30, keys.ToArray(), (i, g, r) => { foreach (int c in cuts) if (i >= c && i <= c + 2) Moonlight(g, new(CX, Floor - 44), 82, 24, -6, 170, -20 - 30, 13 - (i - c) * 4, 0, i > c, i == c + 2); Drift(g, new(CX, Floor - 56), 74, 50, 5, i / 15.0, 14); }, (i, p) => p.OffY += Sin(i / 7.5) * 2);
    }

    // ---- quills, moths, candles --------------------------------------------------------------------------------------------------------
    // The throw is frame 3; after that he conducts what falls.
    static IEnumerable<OwlPose> QuillRain()
    {
        var fling = Lunge.With(p => { p.Lean = 20; p.NO = p.FO = 1; p.NA = 196; p.NB = 158; p.NC = 120; p.FA = 344; p.FB = 22; p.FC = 60; p.HNX = -19; p.HNY = 13; p.BladeN = 168; p.HFX = 21; p.HFY = -9; p.BladeF = -30; p.Glow = 1; });
        OwlPose Beat(double y, double blade, double head) => Stand.With(p => { p.HipY = -34; p.Lean = -3; p.HeadRot = head; p.Eye = OwlEye.Shut; p.HFX = 18; p.HFY = y; p.BladeF = blade; p.HNX = -13; p.HNY = 18; p.BladeN = 140; p.NO = p.FO = .35; p.NA = 200; p.NB = 200; p.FA = 340; p.FB = 340; p.WindX = -.8; }); var hi = Beat(-15, -66, -14); var lo = Beat(6, -4, 4);
        return Act(32, new[] { (0, QuillTell), (2, QuillTell.With(p => { p.Lean = -18; p.HipX = -8; })), (3, fling), (6, fling), (9, hi), (12, lo), (15, hi), (18, lo), (21, hi), (24, lo), (27, hi), (29, lo), (31, Stand) },
            (i, g, r) => { if (i is >= 3 and <= 7) for (int k = 0; k < 9; k++) { double a = -78 + k * 9, d = 30 + (i - 3) * 22 + Noise(k, 3) / 12.0; Pt q = new Pt(CX + 4, Floor - 60) + Geo.Dir(a, d); if (q.Y > 6) Quill(g, q, a, 14, 1); } if (i > 8 && i < 30) { Pt a = r.TipF; Star(g, a, i % 3 == 0 ? 4 : 2); Drift(g, new(CX, Floor - 70), 90, 60, 4, i / 10.0, 21, 1); } });
    }
    // The coat opens on frame 3.
    static IEnumerable<OwlPose> Moths()
    {
        var open = Stand.With(p => { p.HasN = p.HasF = false; p.Belt = true; p.HipY = -34; p.Lean = -10; p.HeadRot = -16; p.NX = -10; p.FX = 11; p.HNX = -20; p.HNY = 13; p.HFX = 21; p.HFY = 6; p.Near = p.Far = OwlHand.Open; p.NO = p.FO = 1; p.NA = 194; p.NB = 178; p.NC = 108; p.FA = 346; p.FB = 2; p.FC = 72; p.Eye = OwlEye.Shut; p.WindX = -.6; });
        return Act(20, new[] { (0, MothTell), (2, MothTell.With(p => { p.Lean = 10; p.HipY = -31; })), (3, open), (12, open), (16, Stand.With(p => { p.HasN = p.HasF = false; p.Belt = true; p.Near = p.Far = OwlHand.Open; })), (19, Stand) },
            (i, g, r) => { if (i is < 3 or > 14) return; for (int k = 0; k < 10; k++) { double u = (i - 3) / 11.0, a = -160 + k * 32 + Noise(k, 2) / 8.0, d = 10 + u * (50 + Noise(k, 7) / 6.0); Pt c = r.T(2, -10) + new Pt(Math.Cos(a / 57.3) * d * 1.3, Math.Sin(a / 57.3) * d * .8 - u * 14 + Math.Sin(i + k) * 3); int w = (i + k) % 3 == 0 ? 1 : 3; Rgba q = Rgba.Hex("E8DFC8"), m = Rgba.Hex("B8A98C"); for (int s = -1; s <= 1; s += 2) { Line(g, c, c + new Pt(s * w, -2), q); Line(g, c + new Pt(0, 1), c + new Pt(s * w, 0), m); } Put(g, c.X, c.Y, Raven); Put(g, c.X, c.Y + 1, Raven); } }, (i, p) => { if (i is > 3 and < 13) { p.NB += Sin(i / 5.0) * 7; p.FB -= Sin(i / 5.0) * 7; } });
    }
    // He kneels, and there is less of him with every frame.
    static OwlPose[] HuntTell()
    {
        var kneel = Stand.With(p => { p.HipX = -4; p.HipY = -20; p.Lean = 26; p.HeadRot = 2; p.NX = -20; p.NY = -1; p.NR = 40; p.FX = 11; p.HNX = -12; p.HNY = 19; p.BladeN = 158; p.HFX = 6; p.HFY = 20; p.BladeF = 32; p.Eye = OwlEye.Glow; p.NO = p.FO = .5; p.NA = 206; p.NB = 220; p.NC = 120; p.FA = 334; p.FB = 320; p.FC = 60; });
        return Act(16, new[] { (0, Stand), (5, kneel), (15, kneel) }, (i, g, r) => { Dissolve(g, (i - 5) / 9.0, 3); if (i > 5) { Drift(g, new(CX, Floor - 34), 40 + i, 34, 9, i / 12.0, 17, 3); foreach (var e in new[] { r.HP(17, 21), r.HP(31, 21) }) { for (int s = -2; s <= 2; s++) { Put(g, e.X + s, e.Y, Moon); Put(g, e.X + s, e.Y + 1, Violet); } Put(g, e.X, e.Y, White); } } });
    }
    // Snuffs the flame between two fingers on frames 2 and 18, then bows.
    static IEnumerable<OwlPose> CandlesOut()
    {
        var reach = HushTell.With(p => { p.TouchF = 0; p.HFX = 23; p.HFY = -8; p.Lean = 6; p.HeadRot = -4; }); var snuff = reach.With(p => { p.HFX = 22; p.HFY = -4; p.Eye = OwlEye.Shut; }); var rest = HushTell.With(p => { p.TouchF = 0; p.HFX = 11; p.HFY = 17; p.Far = OwlHand.Open; p.Eye = OwlEye.Sad; });
        var bow = WaltzTell.With(p => { p.HasN = p.HasF = false; p.Belt = true; p.Near = p.Far = OwlHand.Open; p.FarFront = true; p.NO = p.FO = 0; });
        return Act(31, new[] { (0, HushTell), (1, reach), (2, snuff), (6, snuff), (10, rest), (13, rest), (17, reach), (18, snuff), (21, snuff), (25, bow), (28, bow), (30, rest) },
            (i, g, r) => { int k = i < 14 ? i - 2 : i - 18; if (k is >= -2 and < 0) { Pt f = r.HaF + new Pt(9, -3); foreach (var (x, y, c) in new[] { (0, -3, "F2D889"), (0, -2, "F2D889"), (-1, -1, "E8A04C"), (0, -1, "FFF3C8"), (1, -1, "E8A04C"), (0, 0, "FFF3C8") }) Put(g, f.X + x, f.Y + y, Rgba.Hex(c)); } if (k is >= 0 and < 6) { Pt f = r.HaF + new Pt(9, -4); for (int s = 0; s < 6 + k * 4; s++) if (s > k * 3 - 4) Put(g, f.X + Math.Sin(s * .4 + k) * (1 + s * .12), f.Y - s, s % 2 == 0 ? Mist : Slate); } });
    }

    // ---- final act ------------------------------------------------------------------------------------------------------------------------
    // Off on 2, both cuts on 3, his back from 9, the sword goes home on 21.
    static IEnumerable<OwlPose> Goodbye()
    {
        var dash = Lunge.With(p => { p.HipX = 4; p.Lean = 40; p.HeadRot = -22; p.HNX = -18; p.HNY = 15; p.BladeN = 164; p.HFX = -8; p.HFY = 20; p.BladeF = 156; p.Glow = 1; }); var cut = Lunge.With(p => { p.HNX = 23; p.HNY = -8; p.BladeN = -28; p.HFX = 19; p.HFY = 14; p.BladeF = 34; p.Glow = 1; p.Eye = OwlEye.Shut; });
        var back = Stand.With(p => { p.View = OwlView.Back; p.HeadRot = 4; p.HNX = -10; p.HNY = 20; p.HFX = 11; p.HFY = 19; p.BladeN = 122; p.BladeF = 56; p.WindX = -.9; }); var put = back.With(p => { p.HNX = 5; p.HNY = 19; p.HFX = -2; p.HFY = 19; p.BladeN = 130; p.BladeF = 142; }); var home = back.With(p => { p.HasN = p.HasF = false; p.Belt = true; p.HNX = 5; p.HNY = 19; p.HFX = -2; p.HFY = 19; p.HeadRot = 12; }); var done = home.With(p => { p.HNX = -8; p.HNY = 21; p.HFX = 9; p.HFY = 20; p.HeadRot = 6; });
        return Act(30, new[] { (0, GoodbyeTell), (1, GoodbyeTell.With(p => { p.HipX = -9; p.HipY = -21; })), (2, dash), (3, cut), (6, cut.With(p => p.Lean = 30)), (9, back), (14, back), (20, put), (21, home), (24, home), (29, done) },
            (i, g, r) => { if (i is 2 or 3 or 4) Trail(g, CX - 8, Floor - 62, Floor - 10, 8, i, 74); if (i is >= 3 and <= 5) { /* the two cuts together draw a heart */ Moonlight(g, new(CX + 20, Floor - 40), 72, 34, -22, -140, 50, 13 - (i - 3) * 4, 0, false, i == 5); Moonlight(g, new(CX + 20, Floor - 40), 66, 34, 24, 140, -50, 11 - (i - 3) * 3, 0, false, i == 5); } if (i is 21 or 22) Star(g, r.T(1, -3), 9 - (i - 21) * 4); if (i > 8) Drift(g, new(CX, Floor - 50), 60, 46, 5, i / 20.0, 19); });
    }
    static bool Crater(int x, int y) { foreach (var (a, b, r) in new[] { (-14, -16, 6), (8, -22, 4), (20, -6, 5), (-24, 2, 4), (2, -8, 3), (16, 14, 4) }) if ((x - a) * (x - a) + (y - b) * (y - b) <= r * r) return true; return false; }
    static OwlPose[] MoonTell() => Warn(20, MoonPose, 8, (i, g, r) =>
    {
        // the moon he borrows fills with blood behind him
        double k = Math.Clamp((i - 5) / 9.0, 0, 1), rad = 34 * k; if (rad < 4) return; Pt c = new(CX + 2, Floor - 106); for (int y = -36; y <= 36; y++) for (int x = -36; x <= 36; x++) { double d = Math.Sqrt(x * x + y * y); if (d > rad) continue; Put(g, c.X + x, c.Y + y, d > rad - 1.5 ? BloodHi : d > rad - 5 && PixelCanvas.Bayer(x + 64, y + 64) > .4 ? Blood : Crater(x, y) ? Rgba.Hex("6A1030") : Rgba.Hex("8E1430"), true); }
    });
    // Big arcs on 6 and 19.
    static IEnumerable<OwlPose> BleedingMoon()
    {
        var load = MoonPose.With(p => { p.Lean = -16; p.HNX = -6; p.HNY = -23; p.BladeN = -110; p.HFX = 8; p.HFY = -22; p.BladeF = -96; }); var down = Lunge.With(p => { p.HipY = -20; p.Lean = 38; p.HNX = 17; p.HNY = 18; p.BladeN = 40; p.HFX = 14; p.HFY = 19; p.BladeF = 54; p.Glow = 2; p.NO = p.FO = 1; p.NA = 226; p.NB = 244; p.NC = 160; p.FA = 314; p.FB = 296; p.FC = 20; p.Eye = OwlEye.Glow; });
        var side = Stand.With(p => { p.HipX = -6; p.HipY = -27; p.Lean = 2; p.NX = -18; p.FX = 13; p.HNX = -21; p.HNY = 10; p.BladeN = 180; p.HFX = -9; p.HFY = 19; p.BladeF = 168; p.Glow = 2; p.Eye = OwlEye.Glow; p.NO = p.FO = .6; p.NA = 206; p.NB = 210; p.FA = 334; p.FB = 330; }); var sweep = Lunge.With(p => { p.Lean = 14; p.HNX = 23; p.HNY = 4; p.BladeN = -4; p.HFX = 21; p.HFY = 9; p.BladeF = 10; p.Glow = 2; p.Eye = OwlEye.Glow; p.NO = p.FO = .9; p.NA = 200; p.NB = 186; p.NC = 120; p.FA = 340; p.FB = 354; p.FC = 60; });
        return Act(32, new[] { (0, MoonPose), (4, load), (5, load), (6, down), (10, down), (15, side), (18, side), (19, sweep), (23, sweep), (31, Stand) },
            (i, g, r) =>
            {
                if (i is >= 6 and <= 9) { Moonlight(g, new(CX + 10, Floor - 60), 88, 62, 0, -130, 70, 22 - (i - 6) * 5, 2, false, i > 7); Burst(g, new(CX + 60, Floor - 12), 10, 14 + (i - 6) * 14, 4, 2, 180, 360); } if (i is >= 19 and <= 22) { Moonlight(g, new(CX + 14, Floor - 44), 92, 26, -4, 170, -20, 20 - (i - 19) * 5, 2, false, i > 20); Burst(g, new(CX + 50, Floor - 40), 10, 20 + (i - 19) * 14, 6, 2, -70, 70); }
                if (i > 6) for (int k = 0; k < 7; k++) { double u = (i / 9.0 + k * .31) % 1; Pt q = new(CX - 40 + k * 21, Floor - 70 + u * 66); Put(g, q.X, q.Y, BloodHi); Put(g, q.X, q.Y + 1, Blood); Put(g, q.X, q.Y + 2, Blood); }
            });
    }
    static OwlPose[] SongTell()
    {
        var curl = Stand.With(p => { p.HipY = -22; p.Lean = 40; p.HeadRot = 20; p.HY = 3; p.NX = -13; p.FX = 11; p.HNX = 8; p.HNY = 17; p.HFX = 2; p.HFY = 18; p.BladeN = 70; p.BladeF = 100; p.Eye = OwlEye.Shut; }); return Act(24, new[] { (0, Stand), (7, curl), (10, curl.With(p => p.HipY = -20)), (12, Mix(curl, SongPose, 1.08)), (15, SongPose), (23, SongPose) },
            (i, g, r) => { if (i < 12) return; Pt c = r.HP(27, 30); for (int k = 0; k < 3; k++) { double d = 26 + (i * 5 + k * 24) % 72; for (double a = -70; a < 30; a += 60 / d) if ((int)(a * d / 90) % 5 != 0) Put(g, c.X + Math.Cos(a / 57.3) * d, c.Y + Math.Sin(a / 57.3) * d, d < 50 ? Moon : d < 75 ? Violet : Deep, true); } Drift(g, new(CX, Floor - 56), 84, 52, 6, i / 9.0, 23, 1); }, (i, p) => { if (i > 13) { p.NB += (i % 2) * 3; p.FB -= (i % 2) * 3; } });
    }
    // Swoops on 2, 6, 10; the cross on 13; hangs 18 to 25; the ground on 27.
    static IEnumerable<OwlPose> LastSong()
    {
        var swoop = Flat.With(p => { p.Glow = 1; p.HFX = 19; p.HFY = 9; p.BladeF = 10; p.HNX = -20; p.HNY = 7; p.BladeN = 178; }); var load = Air.With(p => { p.OffY = -6; p.HNX = -4; p.HNY = -22; p.BladeN = -100; p.HFX = 10; p.HFY = -21; p.BladeF = -80; p.Glow = 1; p.NO = p.FO = 1; p.NA = 220; p.NB = 240; p.FA = 320; p.FB = 300; });
        var cross = Lunge.With(p => { p.HNX = 21; p.HNY = 12; p.BladeN = 34; p.HFX = 21; p.HFY = -6; p.BladeF = -28; p.Glow = 1; p.BeakOpen = true; }); var hang = Spread.With(p => { p.OffY = -8; p.NR = p.FR = 46; p.HeadRot = -20; }); var aim = hang.With(p => { p.NA = 238; p.NB = 262; p.NC = 200; p.FA = 302; p.FB = 278; p.FC = 340; p.HNX = 3; p.HNY = 21; p.HFX = 4; p.HFY = 20; p.BladeN = 90; p.BladeF = 84; p.HeadRot = 16; p.Eye = OwlEye.Glow; p.WindY = -2; });
        var hit = Lunge.With(p => { p.HipX = -2; p.HipY = -17; p.Lean = 34; p.HeadRot = 6; p.NX = -20; p.FX = 18; p.HNX = 14; p.HNY = 18; p.HFX = 6; p.HFY = 20; p.BladeN = 66; p.BladeF = 60; p.Glow = 1; p.NO = p.FO = 1; p.NA = 222; p.NB = 236; p.NC = 160; p.FA = 318; p.FB = 304; p.FC = 20; p.WindX = 0; });
        return Act(32, new[] { (0, SongPose), (1, swoop), (3, swoop), (4, swoop.With(p => { p.Lean = 66; p.OffY = -5; })), (6, swoop), (7, swoop), (8, swoop.With(p => { p.Lean = 66; p.OffY = -5; })), (10, swoop), (11, load), (12, load), (13, cross), (15, cross), (18, hang), (25, hang), (26, aim), (27, hit), (29, hit.With(p => { p.HipY = -18; p.Glow = 0; p.Eye = OwlEye.Shut; })), (31, hit.With(p => { p.HipY = -17; p.Glow = 0; p.Eye = OwlEye.Shut; p.NO = p.FO = .6; p.Lean = 38; })) },
            (i, g, r) =>
            {
                if (i is >= 1 and <= 10) Trail(g, CX - 26, Floor - 62, Floor - 10, 7, i, 70); if (i is 2 or 6 or 10) Moonlight(g, new(CX + 22, Floor - 32), 68, 20, -6, 165, -40, 11); if (i is 13 or 14) { Moonlight(g, new(CX + 24, Floor - 44), 70, 48, 20, -120, 60, 16 - (i - 13) * 7); Moonlight(g, new(CX + 24, Floor - 44), 70, 48, -20, 120, -60, 14 - (i - 13) * 6); }
                if (i is >= 17 and <= 26) { Drift(g, new(CX, Floor - 60), 90, 58, 10, i / 8.0, 27, 1); Burst(g, r.T(0, -14), 10, 60 + (i % 4) * 9, i, 0, 0, 360, true); } if (i is >= 27 and <= 29) { double k = i - 27; for (int s = -1; s <= 1; s += 2) Moonlight(g, new(CX + 4 + s * (26 + k * 13), Floor + 2), 38 + k * 10, 54 - k * 10, 0, s < 0 ? 180 : 0, s < 0 ? 270 : -90, 13 - k * 3, 0, true, i > 28); Burst(g, new(CX + 4, Floor - 8), 18, 34 + k * 22, 7, 0, 180, 360, i > 27); }
            }, (i, p) => { if (i is >= 18 and <= 25) { double b = Sin(i / 4.0); p.NB += b * 8; p.FB -= b * 8; p.OffY += b * 2; } });
    }
    static OwlPose[] TerrorTell() => Act(14, new[] { (0, Stand), (2, MothTell.With(p => { p.HipY = -28; p.Lean = 16; })), (6, TerrorPose), (13, TerrorPose) }, (i, g, r) => { if (i > 4) Drift(g, new(CX, Floor - 50), 62, 46, 8, i / 10.0, 31, 3); }, (i, p) => { if (i > 6) { p.NB += Sin(i / 3.0) * 4; p.FB -= Sin(i / 3.0) * 4; } });
}
