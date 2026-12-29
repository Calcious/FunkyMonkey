using ForgeCore;
using static CharacterForge.PunkPose;
using static CharacterForge.PunkLook;
using static CharacterForge.PunkBase;
namespace CharacterForge;

/// <summary>
/// Twelve attacks, twelve telegraph silhouettes:
/// cheap shot = upright, leaning back, one arm hidden behind him; gnaw = on all fours, rump and tail in the air, nose on the floor; lid toss = wound up like a discus thrower, the lid far behind him;
/// cherry bomb = three crackers fanned high over his head; dumpster dive = squatting on his heels, blade straight up, tail wound into a spring; street riot = charging behind the lid, sword trailing;
/// hide and seek = a turtle under his own lid; pipe run = flat on the ground like a spilled drink, tail straight out; bottle storm = two fingers in his mouth, chest out; anarchy crash = the lid high overhead with a lit bundle on it;
/// billboard = on one leg, the other cocked for a kick; anarchy = both arms and the sword straight up, screaming.
/// </summary>
public static partial class PunkClips
{
    static IEnumerable<Clip> Attacks()
    {
        yield return Make("telegraph_cheap_shot", 20, false, TeleCheap()); yield return Make("attack_cheap_shot", 20, false, CheapShot());
        yield return Make("telegraph_gnaw", 20, false, TeleGnaw()); yield return Make("attack_gnaw", 20, false, Gnaw());
        yield return Make("telegraph_lid_toss", 20, false, TeleLid()); yield return Make("attack_lid_toss", 20, false, LidToss());
        yield return Make("telegraph_cherry_bomb", 20, false, TeleCherry()); yield return Make("attack_cherry_bomb", 20, false, CherryBomb());
        yield return Make("telegraph_dumpster_dive", 20, false, TeleDive()); yield return Make("attack_dumpster_dive", 20, false, Dive());
        yield return Make("telegraph_street_riot", 20, false, TeleRiot()); yield return Make("attack_street_riot", 20, false, StreetRiot());
        yield return Make("telegraph_hide_and_seek", 20, false, TeleHide()); yield return new("attack_hide_and_seek", 1, false, new() { new Fig(W, H) });
        yield return Make("telegraph_pipe_run", 20, false, TelePipe()); yield return Make("attack_pipe_run", 20, true, PipeRun());
        yield return Make("telegraph_bottle_storm", 20, false, TeleBottle()); yield return Make("attack_bottle_storm", 15, false, BottleStorm());
        yield return Make("telegraph_anarchy_crash", 20, false, TeleCrash()); yield return Make("attack_anarchy_crash", 20, false, AnarchyCrash());
        yield return Make("telegraph_billboard", 20, false, TeleBoard()); yield return Make("attack_billboard", 20, false, Billboard());
        yield return Make("telegraph_anarchy", 20, false, TeleAnarchy()); yield return Make("attack_anarchy", 12, false, Anarchy());
    }

    // ---- cheap shot ---------------------------------------------------------------------------------------------
    static readonly PunkPose Sly = Stand.With(p => { p.HasSword = false; p.HipX = -9; p.HipY = -28; p.Lean = -12; p.HX = 3; p.HeadRot = 8; p.NX = -16; p.FX = 7; p.FR = -18; p.NearBehind = true; p.HNX = -17; p.HNY = 9; p.EN = -1; p.HFX = 13; p.HFY = -3; p.Far = PunkPaw.Open; p.LidS = .4; p.Mouth = PunkMouth.Grin; p.Eye = PunkEye.Side; p.TailA = 175; p.Curl = 110; });
    static readonly PunkPose Stab = Stand.With(p => { p.HasSword = false; p.Knife = true; p.HipX = 8; p.HipY = -15; p.Lean = 50; p.HX = 3; p.HeadRot = -22; p.NX = -30; p.NR = 26; p.FX = 25; p.HNX = 30; p.HNY = 3; p.Reach = 1.35; p.EN = 1; p.Blade = 0; p.HFX = -10; p.HFY = 6; p.EF = 1; p.Mouth = PunkMouth.Teeth; p.TailA = 186; p.Curl = 8; p.Wave = 8; });
    static IEnumerable<PunkPose> TeleCheap() => Act(11, new[] { (0, Mix(Guard, Sly, .35)), (3, Sly), (10, Sly.With(p => { p.HipX = -12; p.Lean = -18; p.HeadRot = 14; p.HipY = -26; })) },
        (i, g, r) => { if (i >= 4) { Pt h = r.HaN + new Pt(-3, 1); Item(g, Switch, h, 236); if (i is 5 or 6 or 7) Gleam(g, h + Geo.Dir(236, 15), 9 - (i - 5) * 2); } }, (i, p) => { if (i > 4) { p.HY += i % 2; p.HeadRot += i % 4 < 2 ? 2 : -2; } });
    // 10 frames, 0.5 s. The stab lands on 2 (20%).
    static IEnumerable<PunkPose> CheapShot() => Act(10, new[] { (0, Sly.With(p => { p.HipX = -14; p.Lean = -8; p.HipY = -20; p.NearBehind = false; p.Knife = true; p.Blade = 160; p.Mouth = PunkMouth.Teeth; })), (1, Mix(Sly, Stab, .6).With(p => { p.Knife = true; p.NearBehind = false; p.HNX = 2; p.HNY = 12; p.Blade = 10; p.Mouth = PunkMouth.Teeth; p.Eye = PunkEye.Mad; })), (2, Stab), (4, Stab.With(p => { p.HipX = 11; p.HNX = 31; })), (6, Stab.With(p => { p.HipX = 6; p.HNX = 18; p.HNY = 0; p.Blade = -30; p.HipY = -18; p.Lean = 36; })), (9, Stand.With(p => { p.HasSword = false; p.Knife = true; p.HipY = -21; p.Blade = -40; p.Mouth = PunkMouth.Grin; })) },
        (i, g, r) =>
        {
            if (i is 2 or 3) { Pt t = r.HaN + new Pt(20, -1); int k = i - 2; Rush(g, t.X - 14, t.Y - 7, t.Y + 7, 7, i, 76 - k * 26); Line(g, t - new Pt(16, 0), t + new Pt(16 - k * 8, 0), White, false, 2); foreach (double a in new[] { -38.0, -16, 16, 38 }) { Line(g, t - new Pt(2, 0), t + Geo.Dir(180 + a, 26 - k * 10), RiotHi); Line(g, t + new Pt(-1, 1), t + Geo.Dir(180 + a * .8, 20 - k * 9), Riot); } if (k == 0) Rip(g, t + new Pt(6, 0), 7, 2, Riot); Puffs(g, CX - 26, 12, 4, k, 4); }
        });

    // ---- gnaw ------------------------------------------------------------------------------------------------------
    static readonly PunkPose Crouch4 = Four.With(p => { p.HipX = -20; p.HipY = -31; p.Lean = 124; p.HX = 6; p.HY = 3; p.HeadRot = -36; p.NX = -30; p.FX = -14; p.GNX = 2; p.GFX = 15; p.TailA = 246; p.Curl = 60; p.Wave = 12; p.LidS = .4; p.Eye = PunkEye.Mad; p.Mouth = PunkMouth.Teeth; });
    static IEnumerable<PunkPose> TeleGnaw() => Act(9, new[] { (0, Mix(Guard, Four, .6).With(p => p.Sling = true)), (2, Four), (4, Crouch4), (8, Crouch4.With(p => { p.HipX = -25; p.HipY = -32; p.TailA = 258; })) },
        (i, g, r) => { if (i >= 4) { for (int s = 0; s < 2; s++) Line(g, r.FootN + new Pt(-6 - s * 5 - i % 2 * 3, -1 - s * 3), r.FootN + new Pt(-12 - s * 5 - i % 2 * 3, -4 - s * 3), DustHi); Gleam(g, r.HP(38, 28), i is 5 or 6 ? 5 : 2); } }, (i, p) => { if (i > 3) { p.HipX += i % 2 == 0 ? 1.4 : -1.4; p.HipY += i % 2; } });
    // 18 frames, 0.9 s. Bites on 2, 4, 6 ... 14 (10% to 85%), a claw between each two.
    static IEnumerable<PunkPose> Gnaw()
    {
        for (int i = 0; i < 18; i++)
        {
            int k = i; double a = Sin(i / 4.0), b = Sin(i / 4.0 + .25); bool on = i is >= 2 and <= 15, bite = i % 2 == 0;
            var p = Four.With(q =>
            {
                q.HipX = -14 + (on ? b * 3 : 0); q.HipY = -19 - (on ? Math.Abs(a) * 4 : 0); q.Lean = 78 + a * 8; q.NX = -30 + a * 14; q.NY = -Math.Max(0, b) * 7; q.NR = 20 * a; q.FX = -16 - a * 14; q.FY = -Math.Max(0, -b) * 7; q.FR = -20 * a; q.GNX = 12 + b * 11; q.GNY = -2 - Math.Max(0, a) * 9; q.GFX = 22 - b * 11; q.GFY = -2 - Math.Max(0, -a) * 9; q.Hair = -30; q.Drag = 5; q.TailA = 190 + a * 16; q.Curl = 20 - b * 40; q.Wave = 30; q.TailT = k / 5.0;
                if (on) { q.HX = bite ? 9 : 1; q.HY = bite ? 1 : -4; q.HeadRot = bite ? -18 : -40; q.Mouth = bite ? PunkMouth.Teeth : PunkMouth.Bite; if (!bite) { q.GroundN = 0; q.HNX = 22; q.HNY = k % 4 == 1 ? -4 : 10; q.Reach = 1.2; } }
                if (i < 2) { q.HipX = i == 0 ? -28 : -6; q.Lean = i == 0 ? 96 : 66; q.Mouth = PunkMouth.Bite; } if (i > 15) { q.HipX = -10; q.HipY = -16; q.HeadRot = -8; q.Mouth = PunkMouth.Grin; q.Hair = 10; }
            });
            p.After = (g, r) =>
            {
                if (i0(k)) { Rush(g, CX - 28, Floor - 44, Floor - 6, 8, k, 50); Puffs(g, CX - 40, 16, 4, k % 3, 5); }
                if (on && bite) { Pt m = r.HP(46, 27); foreach (int s in new[] { -1, 1 }) for (int j = 0; j < 4; j++) { Pt e = m + new Pt(-4 + j * 5, s * (3 + (j is 1 or 2 ? 1 : 0))); Line(g, e, e + new Pt(1, s * 5), j % 2 == 0 ? White : RiotHi, false, 2); } Line(g, m + new Pt(-6, 0), m + new Pt(17, 0), White); }
                else if (on) { bool up = k % 4 == 1; for (int j = 0; j < 3; j++) Slash(g, new(CX + 26, Floor - 26), 44 - j * 8, 34 - j * 6, up ? -10 : 10, up ? 60 : -70, up ? -50 : 50, 6, false, j == 2); }
            }; yield return p;
        }
        static bool i0(int k) => k is >= 1 and <= 15;
    }

    // ---- lid toss ---------------------------------------------------------------------------------------------------
    static readonly PunkPose Discus = Stand.With(p => { p.HipX = -8; p.HipY = -17; p.Lean = 30; p.HX = 2; p.HeadRot = -6; p.NX = -24; p.FX = 13; p.FarFront = true; p.HFX = -26; p.HFY = 6; p.ReachF = 1.25; p.EF = 1; p.LidS = .9; p.LidA = 20; p.HNX = 18; p.HNY = 4; p.Blade = -34; p.Mouth = PunkMouth.Teeth; p.TailA = 150; p.Curl = 100; });
    static readonly PunkPose Flung = Stand.With(p => { p.HasLid = false; p.HipX = 8; p.HipY = -15; p.Lean = 56; p.HX = 3; p.HeadRot = -24; p.NX = -28; p.NR = 24; p.FX = 24; p.FarFront = true; p.HFX = 24; p.HFY = 13; p.ReachF = 1.2; p.EF = 1; p.Far = PunkPaw.Open; p.HNX = -20; p.HNY = -2; p.EN = -1; p.Blade = 190; p.Mouth = PunkMouth.Shout; p.TailA = 200; p.Curl = 20; });
    static IEnumerable<PunkPose> TeleLid() => Act(11, new[] { (0, Mix(Guard, Discus, .25)), (2, Stand.With(p => { p.HFX = 18; p.HFY = -4; p.HipY = -26; p.LidS = .95; p.FarFront = true; })), (5, Discus), (10, Discus.With(p => { p.HipX = -13; p.HipY = -15; p.HFX = -27; p.HFY = 2; p.LidA = 34; p.LidT = -60; })) },
        (i, g, r) => { if (i is 6 or 7 or 8) Gleam(g, r.LidC + new Pt(-9, -11), 9 - (i - 6) * 2); if (i > 5) for (int k = 0; k < 2; k++) Slash(g, r.LidC, 21 + k * 3, 21 + k * 3, 0, 150 + k * 170 + i * 30, 110 + k * 170 + i * 30, 2, true, true); }, (i, p) => { if (i > 5) p.HipX += i % 2; });
    // 14 frames, 0.7 s. The lid is gone on 2 (15%).
    static IEnumerable<PunkPose> LidToss()
    {
        var watch = Stand.With(p => { p.HasLid = false; p.Far = PunkPaw.Open; p.HipY = -20; p.Lean = 30; p.HeadRot = -6; p.Mouth = PunkMouth.Grin; p.Eye = PunkEye.Side; p.HFX = 14; p.HFY = -2; });
        return Act(14, new[] { (0, Discus.With(p => { p.HipX = -10; p.HFX = -24; p.HFY = 12; })), (1, Mix(Discus, Flung, .6).With(p => { p.HasLid = true; p.HFX = 4; p.HFY = 21; p.LidS = .5; p.LidA = 70; })), (2, Flung), (4, Flung.With(p => { p.HipX = 11; p.HFY = 4; })), (8, watch), (13, watch.With(p => { p.HipY = -22; p.HFX = 13; p.HFY = 4; })) },
            (i, g, r) => { if (i is 1 or 2) Slash(g, new(CX + 4, Floor - 30), 48, 24, 8, i == 1 ? 200 : 170, i == 1 ? 80 : 20, i == 1 ? 11 : 14); if (i == 3) Slash(g, new(CX + 4, Floor - 30), 50, 25, 8, 90, 14, 7, false, true); if (i is 2 or 3) { Sparks(g, r.HaF + new Pt(10, 8), 8, 20, i, 330, 90); Puffs(g, CX - 22, 14, 4, i - 2, 4); } });
    }

    // ---- cherry bombs -----------------------------------------------------------------------------------------------------
    static readonly PunkPose Fan = Stand.With(p => { p.Sling = true; p.HipX = -7; p.HipY = -27; p.Lean = -10; p.HeadRot = -8; p.NX = -16; p.FX = 10; p.FY = 0; p.HNX = -27; p.HNY = -25; p.Reach = 1.7; p.EN = 1; p.HFX = 16; p.HFY = 5; p.Mouth = PunkMouth.Grin; p.TailA = 168; p.Curl = 60; });
    static void Crackers(Fig g, Pt h, int k, double dir = 270) { for (int j = -1; j <= 1; j++) { double a = dir + j * 34; Pt c = h + Geo.Dir(a, 3); Item(g, Cracker, c, a + 90); Sparks(g, h + Geo.Dir(a, 13), 5, 7, k * 7 + j + 1, a, 220); } }
    static IEnumerable<PunkPose> TeleCherry() => Act(10, new[] { (0, Mix(Guard, Fan, .2).With(p => p.Sling = true)), (2, Stand.With(p => { p.Sling = true; p.HNX = -6; p.HNY = 12; p.HipY = -20; p.Lean = 32; })), (4, Fan), (9, Fan.With(p => { p.HipX = -11; p.Lean = -18; p.HNX = -10; })) }, (i, g, r) => { if (i >= 3) Crackers(g, r.HaN, i, 236); }, (i, p) => { if (i > 4) p.HNY += i % 2; });
    // 14 frames, 0.7 s. They fly on 2 (15%).
    static IEnumerable<PunkPose> CherryBomb()
    {
        var toss = Stand.With(p => { p.Sling = true; p.HipX = 5; p.HipY = -18; p.Lean = 40; p.HeadRot = -18; p.NX = -24; p.NR = 20; p.FX = 18; p.Near = PunkPaw.Open; p.HNX = 22; p.HNY = -6; p.Reach = 1.15; p.HFX = -6; p.HFY = 12; p.Mouth = PunkMouth.Shout; }); var hop = Stand.With(p => { p.Sling = true; p.OffY = -8; p.HipY = -26; p.Lean = 4; p.HeadRot = -4; p.NX = -10; p.NY = -4; p.FX = 8; p.FY = -7; p.HNX = -14; p.HNY = -22; p.Reach = 1.3; p.EN = -1; p.Near = PunkPaw.Open; p.Mouth = PunkMouth.Shout; p.Eye = PunkEye.Laugh; });
        return Act(14, new[] { (0, Fan.With(p => { p.HipX = -13; p.Lean = -22; p.HipY = -22; })), (1, Mix(Fan, toss, .5)), (2, toss), (4, toss.With(p => { p.HNX = 18; p.HNY = 8; p.HipX = 7; })), (7, hop), (9, hop.With(p => { p.OffY = 0; p.HipY = -19; p.NY = p.FY = 0; })), (13, Stand.With(p => { p.Sling = true; p.Mouth = PunkMouth.Grin; })) },
            (i, g, r) => { if (i < 2) Crackers(g, r.HaN, i, i == 0 ? 240 : 290); if (i == 2) Slash(g, r.ShN, 34, 34, 0, 240, 350, 9); if (i is 2 or 3) for (int j = 0; j < 3; j++) { Pt c = r.HaN + Geo.Dir(-66 + j * 25, 15 + (i - 2) * 16); Item(g, Cracker, c, i * 80 + j * 60); Sparks(g, c, 4, 6, i + j); } });
    }

    // ---- dumpster dive -------------------------------------------------------------------------------------------------------
    static readonly PunkPose Squat = Stand.With(p => { p.HipX = -4; p.HipY = -11; p.Lean = 6; p.HeadRot = -34; p.HX = -1; p.HY = 1; p.NX = -12; p.FX = 10; p.NR = 0; p.HNX = -18; p.HNY = 4; p.EN = -1; p.Blade = 266; p.HFX = 18; p.HFY = 4; p.Mouth = PunkMouth.Teeth; p.TailA = 178; p.Curl = 230; p.TailLen = 1.15; p.Wave = 0; });
    static IEnumerable<PunkPose> TeleDive() => Act(14, new[] { (0, Mix(Guard, Squat, .2).With(p => p.Curl = 100)), (3, Squat.With(p => { p.HipY = -20; p.Curl = 300; })), (6, Squat), (13, Squat.With(p => { p.HipY = -7; p.HeadRot = -40; p.HNY = 7; })) },
        (i, g, r) => { if (i is 7 or 8 or 9) Gleam(g, r.Tip + new Pt(0, 3), 9 - (i - 7) * 2); if (i > 6) { Puffs(g, CX, 26, 4, i % 3, 3); for (int s = -1; s <= 1; s += 2) Line(g, new(CX + s * (28 + i % 2 * 3), Floor - 10), new(CX + s * (28 + i % 2 * 3), Floor - 22), i % 2 == 0 ? RiotHi : White); } }, (i, p) => { if (i > 6) { p.HipY += i % 2 * 1.4; } });
    // 22 frames, 1.1 s. Gone by 5 (25%), falls from 13 (62%), lands on 15 (72%).
    static IEnumerable<PunkPose> Dive()
    {
        PunkPose Whirl(int k, double y) => Stand.With(p => { p.OffY = y; p.HipX = 0; p.HipY = -20; p.Lean = 10; p.Spin = k * 85; p.NX = -12; p.NY = -4; p.NR = 40; p.FX = 14; p.FY = -8; p.FR = -20; p.HNX = -20; p.HNY = -8; p.Reach = 1.1; p.EN = -1; p.Blade = 200; p.HFX = 21; p.HFY = -5; p.LidS = .95; p.Mouth = PunkMouth.Shout; p.TailA = 190; p.Curl = 70; p.TailLen = .8; });
        var land = Stand.With(p => { p.HipX = -2; p.HipY = -11; p.Lean = 52; p.HeadRot = -14; p.HX = 3; p.NX = -22; p.NR = 0; p.FX = 20; p.HNX = 20; p.HNY = 16; p.Reach = 1.1; p.Blade = 30; p.HFX = -8; p.HFY = -14; p.EF = -1; p.Mouth = PunkMouth.Teeth; p.TailA = 250; p.Curl = 30; });
        return Act(22, new[] { (0, Squat.With(p => p.HipY = -7)), (1, Stand.With(p => { p.OffY = -14; p.HipY = -32; p.Lean = -4; p.HeadRot = -20; p.NX = -7; p.FX = 5; p.NY = 4; p.FY = 5; p.NR = p.FR = 55; p.Stretch = 1.15; p.HNX = 2; p.HNY = -22; p.Blade = 275; p.HFX = 10; p.HFY = -16; p.Mouth = PunkMouth.Shout; p.TailA = 95; p.Curl = 0; })), (2, Whirl(1, -40)), (3, Whirl(2, -58)), (4, Whirl(3, -66)), (5, (PunkPose)null), (13, Whirl(6, -66)), (14, Whirl(7, -34)), (15, land), (17, land), (20, Stand.With(p => { p.HipY = -18; p.Lean = 36; p.Mouth = PunkMouth.Grin; })), (21, Stand.With(p => { p.HipY = -21; p.Mouth = PunkMouth.Grin; })) },
            (i, g, r) =>
            {
                if (i is 1 or 2 or 3) { Puffs(g, CX, 26, 7, i - 1, 5); Streaks(g, CX, 24, 90, 112, 9, i); } if (i is 2 or 3 or 4 or 13 or 14) { double a = i * 85; Slash(g, r.Hip, 48, 44, 0, a - 150, a, 11, true); Slash(g, r.Hip, 48, 44, 0, a + 30, a + 180, 9, true, true); } if (i is 13 or 14) Streaks(g, CX, 34, 3, i == 13 ? 12 : 36, 10, i);
                if (i is >= 15 and <= 18) { int k = i - 15; Pt m = new(CX + 14, Floor - 4); Puffs(g, CX + 4, 62, 13, k, 9); if (k < 2) { Rip(g, m, 17 - k * 6, 7, Riot); Line(g, new(CX - 50, Floor - 2), new(CX + 66, Floor - 2), White, false, 2); } Scrap(g, m, 18, 74, k + 1, 9); }
            }, (i, p) => { if (i == 16) p.HipY += 2; });
    }

    // ---- street riot -----------------------------------------------------------------------------------------------------------
    static readonly PunkPose Ram = Stand.With(p => { p.HipX = -14; p.HipY = -18; p.Lean = 58; p.HX = 0; p.HY = 3; p.HeadRot = 14; p.NX = -34; p.NR = 26; p.FX = 0; p.FarFront = true; p.HFX = 19; p.HFY = 7; p.LidS = .7; p.HNX = -17; p.HNY = -8; p.EN = -1; p.Blade = 196; p.SwordBehind = true; p.Mouth = PunkMouth.Teeth; p.TailA = 200; p.Curl = 60; });
    static IEnumerable<PunkPose> TeleRiot() => Act(13, new[] { (0, Mix(Guard, Ram, .3)), (3, Ram), (5, Ram.With(p => { p.NX = -26; p.NY = -9; p.NR = 40; })), (6, Ram.With(p => { p.NX = -40; p.NR = 30; })), (8, Ram.With(p => { p.NX = -26; p.NY = -9; p.NR = 40; })), (9, Ram.With(p => { p.NX = -40; p.NR = 30; })), (12, Ram.With(p => { p.HipX = -19; p.HipY = -16; p.Lean = 62; })) },
        (i, g, r) => { if (i is 6 or 7 or 9 or 10) { Puffs(g, CX - 48, 14, 5, i % 3, 7); Scrap(g, new(CX - 44, Floor - 3), 4, 22, 1 + i % 3, i); } if (i is 3 or 4 or 5) Gleam(g, r.LidC + new Pt(8, -9), 9 - (i - 3) * 2); if (i > 6) { Pt n = r.HP(46, 22); Ball(g, n + new Pt(2 + i % 3 * 2, 1), 2.4 - i % 3 * .6, DustHi); } });
    // 38 frames, 1.9 s. Dashes 4-7 (10 to 20%), 13-16 (33 to 43%), 21-24 (56 to 66%), headbutt on 31 (82%).
    static IEnumerable<PunkPose> StreetRiot()
    {
        PunkPose Dash(int v) => Stand.With(p => { p.HipX = -8; p.HipY = v == 1 ? -22 : -17; p.Lean = v == 1 ? 70 : 78; p.HX = 4; p.HY = 1; p.HeadRot = -20; p.NX = -40; p.NY = -5; p.NR = 40; p.FX = 12; p.FY = -4; p.FR = -10; p.HNX = v == 1 ? 26 : -22; p.HNY = v == 1 ? -4 : 0; p.EN = v == 1 ? 1 : -1; p.Reach = 1.15; p.Blade = v == 1 ? -4 : 184; p.HFX = v == 1 ? -8 : 23; p.HFY = v == 1 ? 8 : 4; p.FarFront = v != 1; p.LidS = .55; p.Mouth = PunkMouth.Shout; p.TailA = 186; p.Curl = -6; p.Wave = 10; p.TailLen = 1.1; p.Hair = -34; p.Drag = 7; });
        PunkPose Skid(bool hop) => Stand.With(p => { p.HipX = 0; p.HipY = -16; p.Lean = -2; p.HeadRot = -4; p.HX = 3; p.NX = -8; p.FX = 26; p.FR = -24; p.HNX = -14; p.HNY = 10; p.EN = -1; p.Blade = 150; p.HFX = 16; p.HFY = -2; p.Mouth = PunkMouth.Teeth; p.TailA = 150; p.Curl = 70; p.Eye = PunkEye.Side; });
        var coil = Ram.With(p => { p.HipX = -16; p.HipY = -14; }); var rear = Stand.With(p => { p.HipX = -10; p.HipY = -26; p.Lean = -30; p.HeadRot = -34; p.HX = -2; p.NX = -16; p.FX = 8; p.FY = -7; p.FR = -20; p.HNX = -16; p.HNY = 4; p.EN = -1; p.Blade = 170; p.HFX = -2; p.HFY = 12; p.Eye = PunkEye.Shut; p.Mouth = PunkMouth.Teeth; });
        var butt = Stand.With(p => { p.HipX = 8; p.HipY = -20; p.Lean = 64; p.HeadRot = 34; p.HX = 4; p.HY = 0; p.NX = -24; p.NR = 28; p.FX = 24; p.HNX = -18; p.HNY = -6; p.EN = -1; p.Blade = 200; p.HFX = -14; p.HFY = 2; p.EF = 1; p.Eye = PunkEye.Shut; p.Mouth = PunkMouth.Teeth; p.TailA = 210; p.Curl = 20; });
        return Act(38, new[] { (0, coil), (3, coil.With(p => p.HipX = -20)), (4, Dash(0)), (7, Dash(0).With(p => p.HipX = -4)), (8, Skid(false)), (10, Skid(false).With(p => p.HipX = 4)), (12, coil), (13, Dash(1)), (16, Dash(1).With(p => p.HipX = -4)), (17, Skid(false)), (19, Skid(false).With(p => p.HipX = 4)), (20, coil), (21, Dash(0)), (24, Dash(0).With(p => p.HipX = -4)), (25, Skid(false)), (28, rear), (30, rear.With(p => { p.HipX = -13; p.Lean = -38; })), (31, butt), (33, butt.With(p => p.HipX = 11)), (35, Stand.With(p => { p.HipY = -20; p.Lean = 28; p.HeadRot = 10; p.Eye = PunkEye.Dizzy; p.Mouth = PunkMouth.Tongue; })), (37, Stand.With(p => { p.HeadRot = -8; p.Mouth = PunkMouth.Grin; })) },
            (i, g, r) =>
            {
                int d = i is >= 4 and <= 7 ? i - 4 : i is >= 13 and <= 16 ? i - 13 : i is >= 21 and <= 24 ? i - 21 : -1; if (d >= 0) { Rush(g, CX - 24, Floor - 50, Floor - 5, 12, i, 74); Puffs(g, CX - 50, 26, 6, d, 6); if (i is >= 13 and <= 16) { Line(g, r.HaN + new Pt(-30, -2), r.Tip + new Pt(8, 0), White, false, 2); Line(g, r.HaN + new Pt(-34, -4), r.Tip, RiotHi); Line(g, r.HaN + new Pt(-30, 1), r.Tip, Riot, false, 2); } else Slash(g, new(CX - 8, Floor - 26), 68, 20, 0, 200, 60 - d * 14, 8, d % 2 == 1, d > 1); }
                if (i is 8 or 9 or 17 or 18 or 25 or 26) { int k = i is 8 or 17 or 25 ? 0 : 1; Puffs(g, CX + 28, 16, 6, k, 6); Sparks(g, new(CX + 28, Floor - 3), 6, 16, i, 320, 80); }
                if (i is 31 or 32 or 33) { int k = i - 31; Pt h = r.HP(30, 8) + new Pt(-2, -4); if (k < 2) Rip(g, h + new Pt(10, 6), 19 - k * 7, 3, Riot); for (int a = 0; a < 360; a += 7) if ((a / 14 + k) % 3 != 0) { Pt q = h + new Pt(10, 6) + Geo.Dir(a, 24 + k * 8); Ball(g, q, k == 0 ? 1 : .5, a % 3 == 0 ? White : RiotHi); } Puffs(g, CX - 18, 14, 4, k, 4); } if (i is 34 or 35 or 36) Stars(g, r.HP(20, 2) - new Pt(0, 6), i / 8.0);
            });
    }

    // ---- hide and seek: under the lid ------------------------------------------------------------------------------------------------
    static IEnumerable<PunkPose> TeleHide()
    {
        var shh = Touch(Stand.With(p => { p.Sling = true; p.HipY = -27; p.Lean = 6; p.HeadRot = 4; p.Eye = PunkEye.Side; p.Mouth = PunkMouth.Smirk; p.Near = PunkPaw.Point; p.HNX = 16; p.HNY = -8; p.FY = 0; p.HFX = 8; p.HFY = 12; p.NR = 10; }), r => r.HP(40, 34));
        var hat = Stand.With(p => { p.Sling = false; p.HasSword = false; p.HasLid = false; p.HipX = -6; p.HipY = -9; p.Lean = 34; p.HX = 1; p.HY = 6; p.HeadRot = -6; p.NX = -13; p.FX = 8; p.Flop = 1; p.Eye = PunkEye.Side; p.Mouth = PunkMouth.Grin; p.HNX = -3; p.HNY = -14; p.EN = -1; p.HFX = 13; p.HFY = -11; p.EF = 1; p.TailA = 175; p.Curl = 150; p.Wave = 10; });
        var up = shh.With(p => { p.HasLid = true; p.Near = PunkPaw.Fist; p.GroundN = 0; p.HFX = 8; p.HFY = -37; p.ReachF = 1.75; p.LidA = 90; p.LidS = .5; p.HNX = 4; p.HNY = 12; });
        return Act(16, new[] { (0, Mix(Guard, shh, .5)), (2, shh), (6, shh), (8, up), (9, up.With(p => p.HipY = -20)), (10, hat), (15, hat.With(p => p.HipY = -8)) },
            (i, g, r) => { if (i is 3 or 4 or 5) { Pt m = r.HP(48, 24); for (int k = 0; k < 3; k++) Line(g, m + new Pt(4, -5 + k * 5), m + new Pt(8 + i % 2 * 2, -7 + k * 7), Ash); } if (i >= 10) { Pt h = r.HP(18, 9) + new Pt(0, i == 10 ? -7 : i % 4 == 3 ? -2 : 0); var l = PunkLook.Lid(19, .5, 90, 30); for (int y = 0; y < l.Height; y++) for (int x = 0; x < l.Width; x++) { var q = l.Get(x, y); if (q.A > 0) Put(g, h.X - l.Width / 2.0 + x, h.Y - l.Height / 2.0 + y, q); } if (i == 11) Sparks(g, h, 8, 26, 3, 270, 200); } }, (i, p) => { if (i > 10) { p.HipX += i % 4 < 2 ? 1 : 0; p.FY = i % 4 == 1 ? -3 : 0; p.NY = i % 4 == 3 ? -3 : 0; } });
    }

    // ---- pipe run -----------------------------------------------------------------------------------------------------------------------
    static IEnumerable<PunkPose> TelePipe()
    {
        var sniff = Stand.With(p => { p.Sling = true; p.HipX = -3; p.HipY = -29; p.Lean = -8; p.HeadRot = -26; p.NX = -9; p.FX = 5; p.HNX = 9; p.HNY = 1; p.EN = 1; p.HFX = 8; p.HFY = 3; p.LidS = .35; p.TailA = 110; p.Curl = 60; p.Eye = PunkEye.Side; });
        var flat = Four.With(p => { p.HipX = -26; p.HipY = -9; p.Lean = 88; p.HX = 5; p.HY = 0; p.HeadRot = -26; p.NX = -40; p.FX = -14; p.GNX = -2; p.GFX = 26; p.GNY = p.GFY = -2; p.TailA = 182; p.Curl = 0; p.Wave = 8; p.LidS = .3; p.LidA = 80; p.Mouth = PunkMouth.Grin; p.Hair = -36; });
        return Act(14, new[] { (0, Mix(Guard, sniff, .4).With(p => p.Sling = true)), (2, sniff), (6, sniff), (8, flat), (13, flat.With(p => { p.HipX = -31; p.HipY = -10; p.Lean = 90; })) }, (i, g, r) => { if (i is 3 or 4 or 5 or 6) { Pt n = r.HP(50, 18); Line(g, n + new Pt(1, -2 - i % 2), n + new Pt(5, -5 - i % 2), Ash); Line(g, n + new Pt(1, 2), n + new Pt(6, 2), Ash); } if (i is 8 or 9 or 10) Puffs(g, CX, 34, 7, i - 8, 3); if (i > 9) Gleam(g, r.HP(27, 18), i % 2 == 0 ? 4 : 2); }, (i, p) => { if (i is > 2 and < 7) p.HeadRot += i % 2 * 6; if (i > 8) p.HipX += i % 2 * 1.6; });
    }
    // Loop of 8, 0.4 s: a bullet with legs. Middle of the body 28 px above the foot line.
    static IEnumerable<PunkPose> PipeRun()
    {
        for (int i = 0; i < 8; i++)
        {
            double t = i / 8.0, a = Sin(t), b = Sin(t + .25); int k = i;
            var p = Four.With(q => { q.OffY = -18; q.GroundN = q.GroundF = 0; q.HipX = -14; q.HipY = -11 + a; q.Lean = 84 + b * 7; q.HX = 5; q.HY = 1; q.HeadRot = -22 - b * 4; q.NX = -28 - 10 * a; q.NY = -1 + 5 * b; q.NR = 80 + 20 * a; q.FX = -26 + 10 * a; q.FY = 3 - 5 * b; q.FR = 74; q.HNX = 14 + 12 * a; q.HNY = 8 - 6 * b; q.HFX = 14 - 12 * a; q.HFY = 6 + 6 * b; q.TailA = 184; q.Curl = -4; q.Wave = 16; q.TailT = t; q.Hair = -36 + 6 * b; q.Drag = 7; q.LidS = .35; q.LidA = 85; q.Mouth = PunkMouth.Shout; });
            p.After = (g, r) => { Rush(g, CX - 26, Floor - 52, Floor - 14, 11, 3 + k % 4, 62); foreach (int s in new[] { -1, 1 }) for (int j = 0; j < 46; j++) { double y = Floor - 30 + s * (4 + 20 * Math.Sqrt(j / 46.0)); int x = CX + 58 - j; if ((j * 3 + k * 5) % 16 < 11) { Put(g, x, y, j < 14 ? White : j < 30 ? RiotHi : Riot, true); Put(g, x, y - s, RiotHi, true); } } }; yield return p;
        }
    }

    // ---- bottle storm ----------------------------------------------------------------------------------------------------------------------
    static readonly PunkPose Whistle = Touch(Stand.With(p => { p.Sling = true; p.HipX = -3; p.HipY = -28; p.Lean = -14; p.HX = 0; p.HeadRot = -14; p.NX = -14; p.FX = 9; p.Near = PunkPaw.Point; p.EN = 1; p.HFX = -2; p.HFY = 17; p.LidS = .8; p.Eye = PunkEye.Shut; p.Mouth = PunkMouth.Oh; p.TailA = 160; p.Curl = 100; }), r => r.HP(38, 30));
    static void Shrill(Fig g, Pt m, int k) { for (int j = 0; j < 1 + k % 3; j++) for (int s = -2; s <= 2; s++) { double a = -14 + s * 17; Pt p = m + Geo.Dir(a, 9 + j * 7 + k % 2 * 2); Line(g, p, p + Geo.Dir(a + 90 + (s % 2 == 0 ? 18 : -18), 3.4 + j), j % 2 == 0 ? White : Straw, false, 1); } }
    static IEnumerable<PunkPose> TeleBottle() => Act(14, new[] { (0, Mix(Guard, Whistle, .2).With(p => p.Sling = true)), (2, Stand.With(p => { p.Sling = true; p.HipY = -20; p.Lean = 28; p.HNX = 14; p.HNY = 0; p.Near = PunkPaw.Point; })), (5, Whistle), (13, Whistle.With(p => { p.Lean = -18; p.HeadRot = -18; })) }, (i, g, r) => { if (i >= 5) Shrill(g, r.HP(46, 26), i); }, (i, p) => { if (i >= 5) { p.FR = i % 4 < 2 ? -16 : 0; p.HY += i % 2 * .8; } });
    // 36 frames, 2.4 s. Whistles until 6, then conducts the crowd with the sword.
    static IEnumerable<PunkPose> BottleStorm()
    {
        var baton = Stand.With(p => { p.HipX = -2; p.HipY = -25; p.Lean = 4; p.HeadRot = -14; p.HNX = 13; p.HNY = -14; p.Blade = 292; p.HFX = 17; p.HFY = -6; p.NX = -15; p.FX = 13; p.LidS = .85; p.Mouth = PunkMouth.Grin; });
        return Act(36, new[] { (0, Whistle), (6, Whistle), (8, baton), (32, baton), (35, Guard) }, (i, g, r) => { if (i < 7) Shrill(g, r.HP(46, 26), i); if (i is 11 or 19 or 27) Slash(g, r.ShN, 50, 46, 0, 230, 340, 8, true, true); if (i is 15 or 23 or 31) Slash(g, r.ShN, 50, 46, 0, 330, 225, 8, true, true); if (i is > 9 and < 32 && i % 8 is 3 or 4) Yell(g, r.HP(44, 28), -10, i % 2); },
            (i, p) => { if (i is >= 8 and <= 32) { double t = (i - 8) / 8.0, s = Sin(t), w = Math.Min(1, Math.Min((i - 7) / 2.0, (33 - i) / 2.0)); p.HipX += s * 5 * w; p.Lean += s * 14 * w; p.HeadRot += s * 6 * w; p.HNX += s * 9 * w; p.HNY += Math.Abs(s) * 5 * w; p.Blade += s * 52 * w; p.HFX -= Math.Abs(s) * 3 * w; p.HFY += -s * 12 * w; p.LidT = s * 20; p.HipY += (1 - Math.Abs(s)) * 4 * w; p.NY = -Math.Max(0, s) * 5 * w; p.FY = -Math.Max(0, -s) * 5 * w; p.Mouth = i % 8 is 3 or 4 ? PunkMouth.Shout : PunkMouth.Grin; } });
    }

    // ---- anarchy crash ----------------------------------------------------------------------------------------------------------------------------
    static void Bundle(Fig g, Pt c, int k, double deg = 0, bool lit = true) { foreach (int j in new[] { -1, 1, 0 }) Item(g, Cracker, c + new Pt(j * 5, j == 0 ? 2 : 0).Rotate(deg), deg + j * 12); Line(g, c + new Pt(-7, 1).Rotate(deg), c + new Pt(7, 1).Rotate(deg), Ash); if (lit) { Sparks(g, c + new Pt(-2, -9).Rotate(deg), 8, 11, k * 3); Ball(g, c + new Pt(-2, -9).Rotate(deg), 1.4, White); } }
    static readonly PunkPose Hoist = Stand.With(p => { p.Sling = true; p.HipX = -7; p.HipY = -27; p.Lean = -14; p.HeadRot = -12; p.HX = 1; p.NX = -19; p.FX = 13; p.FY = 0; p.HFX = 4; p.HFY = -45; p.ReachF = 2.1; p.EF = -1; p.LidS = .95; p.LidA = 0; p.HNX = 13; p.HNY = 3; p.Mouth = PunkMouth.Shout; p.TailA = 170; p.Curl = 60; });
    static IEnumerable<PunkPose> TeleCrash()
    {
        var tie = Stand.With(p => { p.Sling = true; p.FarFront = true; p.HipY = -20; p.Lean = 32; p.HeadRot = 10; p.HFX = 17; p.HFY = 9; p.LidS = .95; p.HNX = 17; p.HNY = 8; p.Mouth = PunkMouth.Smirk; p.Eye = PunkEye.Mad; }); var strike = tie.With(p => { p.HNX = 12; p.HNY = 17; });
        return Act(20, new[] { (0, Mix(Guard, tie, .4).With(p => p.Sling = true)), (2, tie), (5, tie), (6, strike), (7, tie), (10, tie.With(p => p.Mouth = PunkMouth.Grin)), (13, Hoist), (19, Hoist.With(p => { p.HipX = -12; p.Lean = -22; })) },
            (i, g, r) => { if (i is >= 2 and < 12) Bundle(g, r.LidC + new Pt(1, 0), i, 0, i >= 7); if (i >= 12) Bundle(g, r.LidC, i, -8); if (i == 6 || i == 7) Sparks(g, r.LidC, 10, 20, i); if (i == 7) Gleam(g, r.LidC + new Pt(-1, -9), 10); }, (i, p) => { if (i > 13) { p.HFY += i % 2 * 1.2; p.HipX += i % 2; } });
    }
    // 32 frames, 1.6 s. The lid leaves on 3 (12%); from 9 on he sits with his fingers in his ears.
    static IEnumerable<PunkPose> AnarchyCrash()
    {
        var fling = Stand.With(p => { p.Sling = true; p.HasLid = false; p.HipX = 8; p.HipY = -17; p.Lean = 48; p.HeadRot = -18; p.HX = 2; p.NX = -26; p.NR = 26; p.FX = 23; p.FarFront = true; p.Far = PunkPaw.Open; p.HFX = 23; p.HFY = -3; p.ReachF = 1.2; p.HNX = -16; p.HNY = 4; p.EN = -1; p.Mouth = PunkMouth.Shout; });
        PunkPose Duck(double hip, double lean) { var p = Stand.With(q => { q.Sling = true; q.HasLid = false; q.HipX = -8; q.HipY = hip; q.Lean = lean; q.HX = 0; q.HY = 5; q.HeadRot = 16; q.NX = -14; q.FX = 6; q.Eye = PunkEye.Shut; q.Mouth = PunkMouth.Teeth; q.Near = PunkPaw.Point; q.Far = PunkPaw.Point; q.EN = -1; q.EF = 1; q.TailA = 178; q.Curl = -10; q.Wave = 5; q.Flop = .15; }); Touch(p, r => r.HP(6, 14)); Touch(p, r => r.HP(31, 6), true); return p; }
        var d = Duck(-10, 26); var peek = d.With(p => { p.Eye = PunkEye.Side; p.Mouth = PunkMouth.Grin; });
        return Act(32, new[] { (0, Hoist.With(p => { p.HipX = -15; p.Lean = -26; p.HipY = -22; })), (2, Mix(Hoist, fling, .55).With(p => { p.HasLid = true; p.HFX = 14; p.HFY = -32; p.ReachF = 1.7; })), (3, fling), (5, fling.With(p => { p.HipX = 11; p.HFY = 8; })), (8, d), (22, d), (24, peek), (28, peek), (31, Stand.With(p => { p.Sling = true; p.HipY = -20; Bare(p); p.Mouth = PunkMouth.Grin; })) },
            (i, g, r) => { if (i < 3) Bundle(g, r.LidC, i, i * 12); if (i is 2 or 3) Slash(g, r.ShF, 44, 40, 0, i == 2 ? 210 : 230, i == 2 ? 290 : 356, 11); if (i is 3 or 4) Puffs(g, CX - 20, 14, 4, i - 3, 4); if (i is >= 10 and < 22 && i % 4 < 2) foreach (int s in new[] { -1, 1 }) Line(g, r.HP(18 + s * 26, 4), r.HP(18 + s * 30, 1), White); },
            (i, p) => { if (i is >= 9 and < 24) { p.HipX += i % 2 == 0 ? .8 : -.8; p.HipY += i % 4 == 0 ? 1 : 0; } });
    }

    // ---- billboard -----------------------------------------------------------------------------------------------------------------------------------
    static readonly PunkPose Cock = Stand.With(p => { p.HipX = -8; p.HipY = -29; p.Lean = -16; p.HeadRot = 0; p.HX = 2; p.NX = -10; p.FX = 8; p.FY = -27; p.FR = -36; p.HNX = -18; p.HNY = -8; p.EN = -1; p.Blade = 216; p.HFX = 27; p.HFY = -6; p.ReachF = 1.35; p.LidS = .8; p.Mouth = PunkMouth.Teeth; p.TailA = 140; p.Curl = 90; });
    static IEnumerable<PunkPose> TeleBoard()
    {
        var look = Stand.With(p => { p.HipY = -26; p.Lean = -2; p.HeadRot = -40; p.Eye = PunkEye.Side; p.Mouth = PunkMouth.Grin; p.HNX = 12; p.HNY = -18; p.Blade = 285; });
        return Act(20, new[] { (0, Mix(Guard, look, .3)), (3, look), (7, look), (10, Cock), (19, Cock.With(p => { p.HipX = -12; p.Lean = -24; p.FY = -31; p.FX = 4; })) }, (i, g, r) => { if (i is 4 or 5 or 6) Gleam(g, r.Tip, 7 - (i - 4)); if (i > 11) { Line(g, r.FootF + new Pt(10, -4 + i % 2 * 2), r.FootF + new Pt(15, -6), White); Line(g, r.FootF + new Pt(10, 3), r.FootF + new Pt(15, 4 + i % 2), White); } }, (i, p) => { if (i > 10) { p.HipX += Sin(i / 5.0) * 1.2; p.Lean += Sin(i / 5.0) * 3; p.HNY += Sin(i / 5.0) * 3; } });
    }
    // 32 frames, 1.6 s. The kick lands on 3 (10%). Then he looks up and gets very small.
    static IEnumerable<PunkPose> Billboard()
    {
        var kick = Stand.With(p => { p.HipX = 2; p.HipY = -27; p.Lean = -34; p.HeadRot = 10; p.HX = 3; p.NX = -10; p.FX = 34; p.FY = -24; p.FR = -80; p.HNX = -18; p.HNY = 2; p.EN = -1; p.Blade = 186; p.HFX = 4; p.HFY = -20; p.Mouth = PunkMouth.Shout; p.TailA = 160; p.Curl = 30; });
        var up = Stand.With(p => { p.HipX = -6; p.HipY = -25; p.Lean = -10; p.HeadRot = -38; p.Eye = PunkEye.Wide; p.Mouth = PunkMouth.Oh; p.HNX = 4; p.HNY = 16; }); var cover = Stand.With(p => { p.HipX = -14; p.HipY = -10; p.Lean = 30; p.HY = 4; p.HeadRot = 10; p.NX = -20; p.FX = 0; p.FarFront = true; p.HFX = 4; p.HFY = -31; p.ReachF = 1.5; p.EF = 1; p.LidS = .55; p.LidA = 84; p.Eye = PunkEye.Shut; p.Mouth = PunkMouth.Teeth; p.HNX = 8; p.HNY = 12; p.Blade = 10; }); var laugh = Stand.With(p => { p.HipY = -24; p.Lean = -4; p.HeadRot = -16; p.Eye = PunkEye.Laugh; p.Mouth = PunkMouth.Shout; p.HNX = 6; p.HNY = 14; p.HFX = 14; p.HFY = 6; });
        return Act(32, new[] { (0, Cock.With(p => { p.HipX = -13; p.Lean = -10; p.FX = 0; })), (2, Mix(Cock, kick, .4)), (3, kick), (5, kick), (8, up), (13, up), (16, cover), (22, cover), (25, laugh), (29, laugh), (31, Guard) },
            (i, g, r) => { if (i is 3 or 4) { int k = i - 3; Pt f = r.FootF + new Pt(12, -7); Rip(g, f, 15 - k * 6, 5, Riot); Sparks(g, f, 10, 26, i, 0, 200); } if (i is >= 14 and < 24) for (int j = 0; j < 5; j++) { int y = (Noise(j, 1) + i * 17) % 120; Put(g, CX - 40 + j * 18, y, DustHi, true); Put(g, CX - 40 + j * 18, y + 1, Dust, true); } if (i is >= 25 and <= 29) Yell(g, r.HP(44, 28), -20, i % 3); }, (i, p) => { if (i is >= 16 and < 23) p.HipX += i % 2; if (i is >= 25 and <= 29) { p.HipY += i % 2 * 2; p.HY -= i % 2; } });
    }

    // ---- anarchy ------------------------------------------------------------------------------------------------------------------------------------------
    static readonly PunkPose Scream = Stand.With(p => { p.HipX = -3; p.HipY = -29; p.Lean = -6; p.HeadRot = -28; p.HX = -2; p.NX = -17; p.FX = 16; p.HNX = -3; p.HNY = -23; p.Reach = 1.15; p.EN = -1; p.Blade = 268; p.HFX = 20; p.HFY = -33; p.ReachF = 1.8; p.LidS = .9; p.Mouth = PunkMouth.Shout; p.TailA = 215; p.Curl = 80; });
    static void Surge(Fig g, Pt c, int k, double r) { for (int j = 0; j < 9; j++) { double u = ((k * .17 + j * .37) % 1 + 1) % 1, a = j * 40 + 12; Pt p = c + Geo.Dir(a, r * (1 - u) + 14); Line(g, p, p + Geo.Dir(a, 4 + 5 * (1 - u)), j % 3 == 0 ? White : j % 3 == 1 ? Toxic : RiotHi, true); } }
    static IEnumerable<PunkPose> TeleAnarchy()
    {
        var gather = Stand.With(p => { p.HipX = -6; p.HipY = -13; p.Lean = 50; p.HeadRot = 16; p.HY = 4; p.NX = -17; p.FX = 13; p.HNX = 4; p.HNY = 15; p.Blade = 40; p.HFX = 6; p.HFY = 13; p.Eye = PunkEye.Shut; p.Mouth = PunkMouth.Teeth; });
        return Act(24, new[] { (0, Mix(Guard, gather, .3)), (4, gather), (9, gather.With(p => p.HipY = -11)), (11, Scream), (23, Scream.With(p => { p.HipY = -30; p.Lean = -12; p.HeadRot = -34; })) }, (i, g, r) => { Surge(g, r.Hip - new Pt(0, 14), i, 46 + i); if (i is 11 or 12 or 13) Gleam(g, r.Tip, 12 - (i - 11) * 3); if (i > 11) { Yell(g, r.HP(44, 24), -40, i % 3, 4); for (int j = 0; j < 5; j++) { int l = 6 + Noise(j, i) / 20; Line(g, new(CX - 26 + j * 13, Floor - 2), new(CX - 28 + j * 13 + i % 2 * 3, Floor - 2 - l), j % 2 == 0 ? Toxic : ToxicLo, true, 2); } } }, (i, p) => { if (i > 11) { p.HipX += i % 2 == 0 ? 1 : -1; p.Blade += i % 2 * 4; } });
    }
    // 41 frames, 3.4 s. Slashes on 2, 6, 10, 14; leaves the ground on 19 (48%), slams on 26 (65%); then nothing left in him.
    static IEnumerable<PunkPose> Anarchy()
    {
        var c1 = Stand.With(p => { p.HipX = 5; p.HipY = -18; p.Lean = 42; p.HeadRot = -14; p.HX = 2; p.NX = -24; p.NR = 20; p.FX = 22; p.HNX = 24; p.HNY = 6; p.Reach = 1.15; p.Blade = 24; p.HFX = -8; p.HFY = 6; p.Mouth = PunkMouth.Shout; p.TailA = 200; p.Curl = 40; });
        var c2 = c1.With(p => { p.HipX = 8; p.HipY = -26; p.Lean = 4; p.HNX = 14; p.HNY = -19; p.Blade = 300; p.HFX = 14; p.HFY = 10; p.HeadRot = -20; p.FX = 18; p.NX = -14; }); var c3 = c1.With(p => { p.HipX = 9; p.HipY = -14; p.Lean = 54; p.HNX = 26; p.HNY = 12; p.Blade = 6; p.FX = 28; }); var c4 = c1.With(p => { p.HipX = 6; p.HipY = -20; p.Lean = 30; p.FarFront = true; p.HFX = 24; p.HFY = 0; p.ReachF = 1.2; p.LidS = .9; p.HNX = 22; p.HNY = -4; p.Blade = -14; });
        PunkPose Wind(double b) => Stand.With(p => { p.HipX = -4; p.HipY = -20; p.Lean = 14; p.NX = -17; p.FX = 13; p.HNX = -17; p.HNY = b < 180 ? 12 : -10; p.EN = -1; p.Blade = b; p.Mouth = PunkMouth.Teeth; p.HFX = 14; p.HFY = 2; });
        var low = Stand.With(p => { p.HipY = -10; p.Lean = 40; p.HeadRot = -20; p.HNX = -14; p.HNY = 12; p.EN = -1; p.Blade = 130; p.HFX = 2; p.HFY = 14; p.Mouth = PunkMouth.Teeth; }); var air = Scream.With(p => { p.OffY = -30; p.Reach = 1; p.Lean = -20; p.HipY = -26; p.NX = -14; p.NY = -8; p.NR = 40; p.FX = 10; p.FY = -14; p.HNX = -14; p.HNY = -16; p.Blade = 214; p.HFX = 20; p.HFY = -12; p.ReachF = 1.2; p.HeadRot = -4; p.Lift = 4; });
        var slam = Stand.With(p => { p.HipX = 0; p.HipY = -11; p.Lean = 60; p.HeadRot = -16; p.HX = 3; p.NX = -24; p.FX = 18; p.HNX = 17; p.HNY = 14; p.Blade = 62; p.HFX = 16; p.HFY = 13; p.Mouth = PunkMouth.Shout; p.TailA = 235; p.Curl = 40; p.Hair = 0; }); var spent = slam.With(p => { p.HipY = -10; p.Lean = 56; p.HeadRot = 16; p.HY = 4; p.Eye = PunkEye.Tired; p.Mouth = PunkMouth.Tongue; p.TailA = 140; p.Curl = 30; p.Wave = 3; p.Flop = .3; });
        return Act(41, new[] { (0, Scream), (1, Wind(230)), (2, c1), (3, c1), (5, Wind(120)), (6, c2), (7, c2), (9, Wind(200)), (10, c3), (11, c3), (13, Wind(220)), (14, c4), (15, c4), (17, low), (18, low.With(p => p.HipY = -8)), (19, air.With(p => { p.OffY = -20; p.Stretch = 1.12; })), (21, air), (24, air.With(p => { p.OffY = -31; p.Lean = -4; p.Blade = 226; })), (25, air.With(p => { p.OffY = -24; p.Lean = 30; p.HNX = 16; p.HNY = -8; p.Blade = 330; })), (26, slam), (29, slam), (33, spent), (40, spent) },
            (i, g, r) =>
            {
                Pt c = new(CX + 4, Floor - 34); if (i == 2) Slash(g, c, 70, 56, 0, 230, 400, 20); if (i == 3) Slash(g, c, 72, 57, 0, 330, 405, 9, false, true); if (i == 6) Slash(g, c, 70, 60, 0, 120, -80, 20); if (i == 7) Slash(g, c, 72, 60, 0, 10, -85, 9, false, true); if (i == 10) Slash(g, c, 78, 30, 0, 200, 366, 18); if (i == 11) Slash(g, c, 80, 30, 0, 300, 372, 8, false, true); if (i == 14) { Slash(g, c, 74, 46, -20, 190, 378, 18); Slash(g, c, 74, 46, 20, 170, -18, 14); } if (i == 15) { Slash(g, c, 76, 46, -20, 300, 380, 8, false, true); Slash(g, c, 76, 46, 20, 60, -20, 8, false, true); }
                if (i is 2 or 6 or 10 or 14) Puffs(g, CX - 18, 16, 4, 0, 4); if (i is 19 or 20) { Puffs(g, CX, 28, 8, i - 19, 6); Streaks(g, CX, 24, 90, 108, 9, i); } if (i is >= 20 and <= 24) Surge(g, r.Tip, i, 30); if (i == 25) Streaks(g, CX, 30, 4, 40, 10, i);
                if (i is >= 26 and <= 30)
                {
                    int k = i - 26; Pt m = new(CX + 22, Floor - 3); for (int j = 0; j < 15; j++) { double a = -172 + j * 11.7, l = (new[] { 58, 74, 64, 40, 18 }[k]) * (.55 + Noise(j, 6) / 380.0), w = 5 - k; if (w <= 0) w = 1; for (double t = k * .16; t < 1; t += .012) { Pt q = m + Geo.Dir(a, l * t + 6); Ball(g, q, w * (1 - t) * .8, t < .35 ? White : t < .65 ? (j % 3 == 0 ? RiotHi : Toxic) : j % 3 == 0 ? Riot : ToxicLo, true); } }
                    if (k < 2) { Rip(g, m, 20 - k * 6, 9, Toxic); Line(g, new(CX - 70, Floor - 2), new(CX + 88, Floor - 2), White, false, 2); } Scrap(g, m, 20, 88, k * .9 + .8, 12); Puffs(g, CX + 8, 76, 14, k, 10);
                }
                if (i > 32 && i % 4 is 1 or 2) { Pt b = r.HP(46, 32); Ball(g, b + new Pt(i % 4 * 2, 0), 2.4, DustHi); }
            }, (i, p) => { if (i > 31) { double b = Sin(i / 4.0); p.HY += b * 1.6; p.Lean += b * 3; } });
    }
}
