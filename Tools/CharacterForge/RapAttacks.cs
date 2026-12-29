using ForgeCore;
using static CharacterForge.RapPose;
using static CharacterForge.RapLook;
using static CharacterForge.RapBase;
namespace CharacterForge;

/// <summary>
/// Twelve attacks, twelve telegraph silhouettes:
/// mic check = the staff drawn back like a billiard cue; spit bars = a huge breath, cheeks round, microphone at his lips; bar breaker = crouched behind a staff planted far out in front;
/// flow state = the staff across his shoulders like a yoke, eyes shut; flow answer = his back turned, the staff wound up behind it; scratch = low squat, a record in each hold of one paw, staff on his back;
/// mic drop = arm straight out, the microphone hanging down; headspin = bent double, a paw on the floor, one leg in the air; tag wall = a paint can shaken high above his head;
/// last train = two fingers in his mouth, leaning back, the staff standing alone behind him; mural fist = both paws out, one huge fist wound up; final verse = arms wide open, the staff to the sky.
/// </summary>
public static partial class RapClips
{
    static IEnumerable<Clip> Attacks()
    {
        yield return Make("telegraph_mic_check", 12, false, TeleCheck()); yield return Make("attack_mic_check", 22, false, MicCheck());
        yield return Make("telegraph_spit_bars", 12, false, TeleSpit()); yield return Make("attack_spit_bars", 16, false, SpitBars());
        yield return Make("telegraph_bar_breaker", 12, false, TeleBreaker()); yield return Make("attack_bar_breaker", 20, false, BarBreaker());
        yield return Make("telegraph_flow_state", 12, false, TeleFlow()); yield return Make("attack_flow_state", 12, false, FlowState());
        yield return Make("telegraph_flow_answer", 12, false, TeleAnswer()); yield return Make("attack_flow_answer", 20, false, FlowAnswer());
        yield return Make("telegraph_scratch", 12, false, TeleScratch()); yield return Make("attack_scratch", 12, false, Scratch());
        yield return Make("telegraph_mic_drop", 12, false, TeleDrop()); yield return Make("attack_mic_drop", 12, true, Cypher());
        yield return Make("telegraph_headspin", 12, false, TeleSpin()); yield return Make("attack_headspin", 16, false, Headspin());
        yield return Make("telegraph_tag_wall", 12, false, TeleTag()); yield return Make("attack_tag_wall", 12, false, TagWall());
        yield return Make("telegraph_last_train", 12, false, TeleTrain()); yield return Make("attack_last_train", 12, false, LastTrain());
        yield return Make("telegraph_mural_fist", 12, false, TeleFist()); yield return Make("attack_mural_fist", 15, false, MuralFist());
        yield return Make("telegraph_final_verse", 12, false, TeleVerse()); yield return Make("attack_final_verse", 9, false, Without(FinalVerse(), 1, 4, 6, 7, 10, 15, 17, 18, 21, 23, 27, 29, 31, 33, 36, 42, 44, 46, 47, 49));
    }

    // ---- mic check: jab, jab ... and the sweep ------------------------------------------------------------------
    static readonly RapPose Cue = Stand.With(p => { p.Plant = 0; p.HipX = -10; p.HipY = -27; p.Lean = -12; p.HX = 4; p.HeadRot = 6; p.NX = -24; p.FX = 16; p.HNX = -21; p.HNY = 8; p.EN = 1; p.Staff = -4; p.Grip = 40; p.StaffOver = false; p.Belly = -2; p.Drag = -2; });
    static readonly RapPose Jab = Stand.With(p => { p.Plant = 0; p.HipX = 6; p.HipY = -25; p.Lean = 15; p.HX = 3; p.HeadRot = 0; p.NX = -28; p.NR = 12; p.FX = 30; p.Twist = 1; p.Reach = 1.15; p.HNX = 38; p.HNY = 1; p.EN = 1; p.Staff = -3; p.Grip = 38; p.Drag = 8; p.Belly = 3; p.Face = RapFace.Puff; });
    static IEnumerable<RapPose> TeleCheck() => Act(9, new[] { (0, Mix(Stand, Cue, .3)), (2, Cue.With(p => { p.HipX = -5; p.Staff = -14; })), (4, Cue), (8, Cue.With(p => { p.HipX = -13; p.Lean = -15; p.HNX = -24; p.HNY = 6; })) },
        (i, g, r) => { if (i is 4 or 5 or 6) Gleam(g, r.Mic, (i - 3) * 3); }, (i, p) => { if (i > 4) p.HipX += i % 2; });
    // 25 frames, 1.15 s. Jab on 2 (8%), jab on 8 (35%), he hangs there and lets you think it is over, sweep on 18-19 (75%).
    static IEnumerable<RapPose> MicCheck()
    {
        var jab2 = Jab.With(p => { p.HipX = 11; p.HipY = -24; p.Staff = 3; p.HNY = -3; p.FX = 34; p.NX = -24; p.Lean = 18; });
        var hang = Jab.With(p => { p.HipX = 10; p.HipY = -29; p.Lean = -2; p.HeadRot = -10; p.HX = 2; p.HNX = 18; p.HNY = 16; p.Staff = 30; p.Grip = 30; p.Drag = 0; p.Belly = -1; p.Face = RapFace.Cool; p.FX = 28; p.NX = -14; });
        var wind = Stand.With(p => { p.Plant = 0; p.HipX = 4; p.HipY = -26; p.Lean = -14; p.HX = 3; p.HeadRot = 10; p.NX = -20; p.FX = 24; p.HNX = -26; p.HNY = -10; p.EN = 1; p.Staff = 200; p.Grip = 34; p.Belly = -4; p.Drag = -5; p.Face = RapFace.Puff; });
        var sweep = Stand.With(p => { p.Plant = 0; p.HipX = 6; p.HipY = -23; p.Lean = 17; p.HX = 6; p.HeadRot = 4; p.NX = -28; p.NR = 10; p.FX = 32; p.Twist = 1; p.Reach = 1.1; p.HNX = 36; p.HNY = 10; p.EN = 1; p.Staff = 8; p.Grip = 22; p.Drag = 11; p.Lift = 3; p.Belly = 6; p.Face = RapFace.Shout; });
        var through = sweep.With(p => { p.HNX = 28; p.HNY = -10; p.Staff = -44; p.Drag = 5; p.Belly = 1; p.Lean = 8; p.HeadRot = -6; p.Face = RapFace.Cool; });
        return Act(25, new[] { (0, Cue), (1, Mix(Cue, Jab, .55)), (2, Jab), (4, Jab), (6, Cue.With(p => { p.HipX = 0; p.HNX = -14; })), (7, Mix(Cue, jab2, .5)), (8, jab2), (10, jab2), (13, hang), (15, hang), (17, wind), (18, Mix(wind, sweep, .55).With(p => { p.HNX = 8; p.HNY = 26; p.Staff = 98; p.Face = RapFace.Shout; })), (19, sweep), (20, sweep), (22, through), (24, Mix(through, Stand, .75)) },
            (i, g, r) =>
            {
                if (i is 2 or 8) { Rush(g, r.Mic.X - 12, r.Mic.Y - 9, r.Mic.Y + 9, 7, i, 74); Splat(g, r.Mic + new Pt(9, 0), 8, i, GoldC); Puffs(g, CX - 14, 12, 4, 0, 3); } if (i is 3 or 9) { Rush(g, r.Mic.X - 30, r.Mic.Y - 6, r.Mic.Y + 6, 4, i, 40); Sound(g, r.Mic, r.Dirn, 1, 14, 0, Cream, GoldC); Puffs(g, CX - 14, 14, 4, 1, 3); }
                Pt c = new(CX + 10, 138); if (i == 18) Swing(g, c, 104, 40, 0, 196, 84, 20); if (i == 19) Swing(g, c, 110, 42, 0, 178, -6, 27); if (i == 20) Swing(g, c, 110, 42, 0, 90, -14, 16); if (i == 21) Swing(g, c, 110, 43, 0, 40, -20, 8, false, true); if (i is 19 or 20 or 21) Puffs(g, CX + 12, 46, 9, i - 19, 5);
            }, (i, p) => { if (i is 13 or 14 or 15) { p.HY += i == 14 ? 2 : 0; p.HeadRot += i == 14 ? 6 : 0; } });
    }

    // ---- spit bars ----------------------------------------------------------------------------------------------
    static readonly RapPose Breath = Rap.With(p => { p.HipX = -7; p.HipY = -34; p.Lean = -15; p.HX = 0; p.HeadRot = -12; p.HY = -2; p.Shrug = 5; p.Belly = -6; p.NX = -16; p.FX = 16; p.FY = 0; p.Face = RapFace.Puff; p.HNX = 30; p.HNY = 7; p.Staff = 296; });
    static IEnumerable<RapPose> TeleSpit() => Act(8, new[] { (0, Mix(Stand, Rap, .5)), (2, Rap.With(p => { p.Face = RapFace.Cool; p.HipY = -28; p.HY = 3; })), (6, Breath), (7, Breath.With(p => { p.Shrug = 6; p.HeadRot = -15; })) },
        (i, g, r) => { if (i is >= 2 and <= 6) for (int j = 0; j < 5; j++) { double a = -50 + j * 25, d = 44 - i * 5; Pt c = r.HP(52, 38); Line(g, c + Geo.Dir(a, d), c + Geo.Dir(a, d - 7), j % 2 == 0 ? Cream : Fog); } });
    // 24 frames, 1.5 s. Words on 1-2 (7%), 9 (37%), 13 (53%).
    static IEnumerable<RapPose> SpitBars()
    {
        RapPose Say(double lean, double rot) => Rap.With(p => { p.HipX = 9; p.HipY = -27; p.Lean = lean; p.HX = 7; p.HeadRot = rot; p.NX = -20; p.NR = 8; p.FX = 25; p.Drag = 7; p.Belly = 6; p.Shrug = -2; p.Face = RapFace.Shout; p.HNX = 27; p.HNY = 14; p.Staff = 322; });
        var ready = Rap.With(p => { p.HipX = -2; p.Lean = -8; p.HeadRot = -8; p.Belly = -4; p.Face = RapFace.Puff; p.Shrug = 2; }); var a = Say(16, 4); var b = Say(11, -8).With(p => { p.FY = 0; p.HipX = 12; }); var c = Say(20, 10).With(p => p.HipX = 13);
        return Act(24, new[] { (0, Breath.With(p => p.HipX = -2)), (1, a), (3, a), (6, ready), (8, ready), (9, b), (11, b), (12, ready.With(p => { p.HipX = 5; p.Lean = -2; })), (13, c), (16, c), (19, Rap.With(p => { p.Face = RapFace.Cool; p.HipY = -29; p.HeadRot = 6; p.HY = 3; })), (21, Rap.With(p => { p.Face = RapFace.Cool; p.HeadRot = -4; })), (23, Mix(Rap, Stand, .8)) },
            (i, g, r) => { int k = i is 1 or 2 or 3 ? i - 1 : i is 9 or 10 or 11 ? i - 9 : i is 13 or 14 or 15 ? i - 13 : -1; if (k < 0) return; Pt m = r.Mic + new Pt(7, -1); Sound(g, m, -4, 3 - k, 9, k * 2, Cream, k == 0 ? Lime : GoldC); if (k == 0) { Splat(g, m + new Pt(8, 0), 7, i, i == 9 ? Sky : i == 13 ? Tang : Lime); Puffs(g, CX - 10, 12, 3, 0, 2); } });
    }

    // ---- bar breaker: a pole vault ---------------------------------------------------------------------------------
    static readonly RapPose Plant = Stand.With(p => { p.HipX = -26; p.HipY = -22; p.Lean = 16; p.HX = 2; p.HY = 3; p.HeadRot = -10; p.NX = -44; p.NR = 10; p.FX = -8; p.Twist = 1; p.Reach = 1.15; p.HNX = 37; p.HNY = -10; p.EN = 1; p.Plant = 1; p.SX = 36; p.SY = 0; p.Belly = 4; });
    static IEnumerable<RapPose> TeleBreaker() => Act(11, new[] { (0, Mix(Stand, Plant, .25).With(p => p.SX = -10)), (2, Stand.With(p => { p.Plant = 0; p.Twist = .5; p.HNX = 22; p.HNY = -16; p.Staff = 300; p.Grip = 50; p.HipY = -34; p.Lean = -6; p.FX = 18; p.FY = -8; })), (4, Plant), (10, Plant.With(p => { p.HipX = -29; p.HipY = -19; p.Lean = 18; p.Belly = 7; p.NX = -47; })) },
        (i, g, r) => { if (i is 4 or 5 or 6) Puffs(g, CX + 36, 10, 4, i - 4, 4); if (i is 7 or 8) Gleam(g, r.Mic, (i - 6) * 4); }, (i, p) => { if (i > 6) p.HipX += i % 2 == 0 ? .8 : -.8; });
    // 24 frames, 1.2 s. Gone by 6 (25%), falling from 14 (58%), lands on 16 (66%).
    static IEnumerable<RapPose> BarBreaker()
    {
        var swing = Plant.With(p => { p.Lift = 6; p.OffY = -14; p.HipX = -14; p.HipY = -28; p.Lean = 2; p.HeadRot = -10; p.NX = -36; p.NY = 8; p.NR = 40; p.FX = -16; p.FY = 2; p.FR = 40; p.HNX = 36; p.HNY = -2; p.Drag = 8; p.Face = RapFace.Puff; });
        var over = swing.With(p => { p.OffY = -40; p.HipX = 14; p.HipY = -30; p.Lean = -34; p.HeadRot = -4; p.NX = 26; p.NY = -26; p.NR = -50; p.FX = 44; p.FY = -30; p.FR = -50; p.HNX = 14; p.HNY = 30; p.EN = -1; p.Drag = 4; });
        var top = over.With(p => { p.OffY = -58; p.HipX = 26; p.HipY = -40; p.Lean = -14; p.NX = 26; p.NY = -22; p.FX = 46; p.FY = -20; p.NR = p.FR = -20; p.HNX = -4; p.HNY = 32; p.Face = RapFace.Laugh; p.Plant = 0; p.Staff = 262; p.Grip = 66; p.HX = 0; });
        var fall = Stand.With(p => { p.Plant = 0; p.OffY = -56; p.HipX = 0; p.HipY = -34; p.Lean = 16; p.HeadRot = 10; p.NX = -20; p.NY = -14; p.NR = 40; p.FX = 10; p.FY = -18; p.FR = 20; p.Twist = 1; p.Reach = 1.1; p.HNX = 34; p.HNY = 6; p.EN = 1; p.Staff = 98; p.Grip = 50; p.Drag = -5; p.Lift = 10; p.Belly = -5; p.Shrug = 3; p.Face = RapFace.Shout; });
        var land = Stand.With(p => { p.Plant = 0; p.HipX = -10; p.HipY = -19; p.Lean = 22; p.HX = 3; p.HY = 3; p.HeadRot = 2; p.NX = -30; p.FX = 22; p.Twist = 1; p.Reach = 1.1; p.HNX = 34; p.HNY = 9; p.EN = 1; p.Staff = 100; p.Grip = 50; p.StaffOver = false; p.Belly = 9; p.Drag = -5; p.Lift = -2; p.Face = RapFace.Shout; });
        return Act(24, new[] { (0, Plant.With(p => { p.HipX = -24; p.HipY = -17; p.Belly = 7; })), (1, swing), (2, swing.With(p => { p.OffY = -26; p.HipX = -4; p.Lean = -16; p.NX = -4; p.NY = -4; p.FX = 14; p.FY = -10; p.HNX = 32; p.HNY = 12; })), (3, over), (4, top), (5, top), (6, (RapPose)null), (14, fall), (15, fall.With(p => { p.OffY = -22; p.Lift = 14; })), (16, land), (19, land), (22, land.With(p => { p.HipY = -27; p.Lean = 6; p.Belly = 0; p.HeadRot = -4; p.HNX = 30; p.HNY = 16; p.Staff = 96; p.Face = RapFace.Cool; })), (23, Stand.With(p => { p.HipY = -29; p.Plant = 0; p.Staff = 276; p.HNX = 0; })) },
            (i, g, r) =>
            {
                if (i is 1 or 2 or 3) Puffs(g, CX - 14, 24, 6, i - 1, 5); if (i is 3 or 4) Streaks(g, CX + 14, 34, 96, 140, 11, i); if (i == 5) Smeared(g);
                if (i is 14 or 15) Streaks(g, CX, 40, 4, i == 14 ? 26 : 50, 13, i);
                if (i is >= 16 and <= 19) { Pt m = new(CX + 28, Floor - 5); Puffs(g, m.X, 66, 13, i - 16, 9); if (i < 18) { Splat(g, m, i == 16 ? 17 : 11, 5, GoldC); Line(g, m + new Pt(-52, 2), m + new Pt(44, 3), Cream, false, 2); } Chips(g, m, 14, 56, i - 15, 7); }
            }, (i, p) => { if (i is 17) p.HipY += 1; if (i is 18) p.Belly -= 5; });
    }

    /// <summary>Too fast to see: his own colors pulled into long upright strokes.</summary>
    static void Smeared(Fig g)
    {
        var o = (Rgba[])g.C.Px.Clone(); Array.Clear(g.C.Px); for (int x = 60; x < 230; x += 3) { int y = 30 + Noise(x, 1) % 60; var c = o[y * W + x]; if (c.A == 0 || c == Ink) c = o[(y + 14) * W + x]; if (c.A == 0) continue; int a = 6 + Noise(x, 2) / 7, l = 46 + Noise(x, 3) / 4; for (int j = 0; j < l; j++) for (int k = 0; k < (j < 5 || j > l - 14 ? 1 : 3); k++) Put(g, x + k, a + j, c); }
    }

    // ---- flow state: he is listening ------------------------------------------------------------------------------------
    static readonly RapPose Yoke = Stand.With(p => { p.Plant = 0; p.Loose = 0; p.StaffBehind = false; p.HNX = -20; p.HNY = -13; p.EN = 1; p.Staff = -4; p.Grip = 3; p.Lean = 0; p.HipY = -30; p.Face = RapFace.Shut; p.NX = -17; p.FX = 17; p.StaffBehind = true; });
    static IEnumerable<RapPose> TeleFlow() => Act(6, new[] { (0, Mix(Stand, Yoke, .2)), (1, Stand.With(p => { p.Plant = 0; p.Staff = 320; p.HNX = -10; p.HNY = -24; p.Grip = 30; p.HipY = -33; })), (3, Yoke.With(p => { p.HipY = -27; p.Belly = 4; p.Shrug = -2; })), (5, Yoke) }, (i, g, r) => { if (i is 3 or 4) Gleam(g, r.Mic, 8 - (i - 3) * 3); });
    // 20 frames, 1.7 s. Nods; from 17 (85%) his head sinks and he is asleep on his feet.
    static IEnumerable<RapPose> FlowState()
    {
        for (int i = 0; i < 20; i++)
        {
            double t = i / 16.0, z = Ease((i - 15) / 3.0); int k = i;
            var p = Yoke.With(q => { if (k < 16) Groove(q, t, .9); else { q.HY = 9 * z; q.HX = 4 + 4 * z; q.HeadRot = 20 * z; q.Lean = 5 * z; q.Belly = 3 * z; q.HipY = -30 + 2 * z; q.Shrug = -3 * z; } q.Lean += Sin(t) * 3; q.HipX = Sin(t) * 2; if (k == 19) { q.HY += 1; q.Belly += 1; } });
            p.After = (g, r) =>
            {
                if (k < 16) { double u = (t * 2) % 1; for (int s = -1; s <= 1; s += 2) for (double a = -30; a <= 30; a += 5) { Pt c = new Pt(CX, 126) + Geo.Dir(90 - s * 90 + a, 56 + u * 9); if (u < .8) Put(g, c.X, c.Y, u < .4 ? Lime : Jade); } }
                // the bubble of a panda who has nodded off
                if (k >= 17) { double b = 2.5 + (k - 17) * 2; Pt n = r.HP(47, 33) + new Pt(b, b * .3); Ball(g, n, b + 1, Rgba.Hex("BFE6FF")); Ball(g, n, b, Rgba.Hex("6FA8C8")); Ball(g, n - new Pt(b * .35, b * .35), b * .35, White); }
            }; yield return p;
        }
    }
    static IEnumerable<RapPose> TeleAnswer()
    {
        var coil = Stand.With(p => { p.Back = true; p.Plant = 0; p.HipX = -6; p.HipY = -25; p.Lean = -10; p.HX = -4; p.HeadRot = -6; p.NX = -20; p.FX = 18; p.HNX = -25; p.HNY = -6; p.EN = -1; p.Staff = 192; p.Grip = 34; p.Far = RapPaw.Fist; p.HFX = 8; p.HFY = 24; p.Drag = 5; });
        return Act(6, new[] { (0, Yoke.With(p => { p.Face = RapFace.Cool; p.HeadRot = -6; })), (1, Yoke.With(p => { p.Face = RapFace.Cool; p.HipY = -26; p.Lean = -8; p.Staff = -20; })), (2, coil.With(p => { p.HipX = -2; p.Staff = 214; p.Drag = -6; })), (3, coil), (5, coil.With(p => { p.HipX = -8; p.HipY = -23; p.Lean = -14; p.Staff = 188; p.Grip = 40; })) }, (i, g, r) => { if (i is 3 or 4) Gleam(g, r.Mic, 5 + (i - 3) * 5); });
    }
    // 9 frames, 0.45 s. The whole circle lands on 1 (15%).
    static IEnumerable<RapPose> FlowAnswer()
    {
        var hit = Stand.With(p => { p.Plant = 0; p.HipX = 3; p.HipY = -24; p.Lean = 12; p.HX = 4; p.NX = -28; p.NR = 10; p.FX = 28; p.Twist = 1; p.Reach = 1.1; p.HNX = 36; p.HNY = 0; p.EN = 1; p.Staff = -8; p.Grip = 22; p.Drag = 12; p.Lift = 4; p.Belly = 7; p.Face = RapFace.Shout; });
        return Act(9, new[] { (0, hit.With(p => { p.HipX = 0; p.HNX = 4; p.HNY = 27; p.Staff = 110; p.Drag = 6; })), (1, hit), (3, hit.With(p => { p.HNY = -10; p.Staff = -22; p.Belly = 2; })), (6, hit.With(p => { p.HNX = 20; p.HNY = -20; p.Staff = -64; p.Drag = 3; p.Lift = 0; p.Belly = -1; p.Lean = 2; p.Face = RapFace.Cool; })), (8, Stand.With(p => { p.Plant = 0; p.Staff = -96; p.HipY = -29; })) },
            (i, g, r) => { Pt c = new(CX + 2, 118); if (i == 0) { Swing(g, c, 104, 60, -6, 190, 70, 20); } if (i == 1) { Swing(g, c, 112, 62, -6, 330, 182, 12, true); Swing(g, c, 116, 62, -6, 200, -12, 30); Splat(g, r.Mic + new Pt(-4, 0), 11, 6, GoldC); } if (i == 2) { Swing(g, c, 116, 62, -6, 120, -20, 20); Swing(g, c, 112, 62, -6, 300, 190, 7, true, true); } if (i == 3) Swing(g, c, 116, 62, -6, 60, -26, 11, false, true); if (i is >= 1 and <= 4) Puffs(g, CX + 4, 60, 10, i - 1, 6); });
    }

    // ---- scratch --------------------------------------------------------------------------------------------------------------
    static readonly RapPose Deal = Slung.With(p => { p.HipX = -10; p.HipY = -21; p.Lean = 12; p.HX = 5; p.HeadRot = -8; p.NX = -28; p.FX = 18; p.HNX = -29; p.HNY = 4; p.EN = 1; p.Near = RapPaw.Open; p.Belly = 4; });
    static void Held(Fig g, RapRig r, int k, double fan = 9) { Pt u = Geo.Dir(Geo.Ang(r.ElN, r.HaN)); Pt n = new(-u.Y, u.X); Disc(g, r.HaN + u * 13 - n * fan, 10.5, 1, k * 40, Tang); Disc(g, r.HaN + u * 14 + n * fan * .6, 10.5, 1, k * 40 + 60, Lime); }
    static IEnumerable<RapPose> TeleScratch() => Act(9, new[] { (0, Mix(Stand, Slung, .7)), (2, Slung.With(p => { p.HNX = -20; p.HNY = -20; p.EN = 1; p.Near = RapPaw.Open; p.HipY = -34; })), (4, Deal), (8, Deal.With(p => { p.HipX = -14; p.HipY = -19; p.HNX = -31; p.HNY = 0; p.Belly = 7; })) }, (i, g, r) => { if (i >= 2) Held(g, r, i); if (i is 5 or 6) Gleam(g, r.HaN + new Pt(-14, -8), (i - 4) * 4); });
    // 24 frames, 2 s. Records leave on 2 and 5; on 11 to 18 he scratches the air and they obey.
    static IEnumerable<RapPose> Scratch()
    {
        var bowl = Deal.With(p => { p.HipX = 8; p.HipY = -19; p.Lean = 28; p.HX = 8; p.HeadRot = -12; p.NX = -28; p.NR = 14; p.FX = 27; p.Twist = 1; p.Reach = 1.1; p.HNX = 34; p.HNY = 17; p.EN = 1; p.Drag = 7; p.Belly = 6; p.Face = RapFace.Puff; }); var bowl2 = bowl.With(p => { p.HNX = 36; p.HNY = 10; p.HipX = 12; });
        var desk = Slung.With(p => { p.HipX = 4; p.HipY = -28; p.Lean = 5; p.HeadRot = 6; p.HX = 5; p.NX = -19; p.FX = 20; p.Twist = 1; p.Reach = 1.15; p.HNX = 37; p.HNY = 12; p.EN = 1; p.Near = RapPaw.Open; p.Face = RapFace.Shut; });
        double Hand(int i) => i switch { 11 => 0, 12 => -13, 13 => -13, 14 => 1, 15 => -8, 16 => 1, 17 => -13, 18 => -2, _ => 0 };
        return Act(24, new[] { (0, Deal), (1, Mix(Deal, bowl, .6).With(p => { p.HNX = 4; p.HNY = 30; })), (2, bowl), (3, bowl), (4, bowl.With(p => { p.HNX = -4; p.HNY = 28; p.HipX = 4; p.Lean = 16; })), (5, bowl2), (7, bowl2), (10, desk), (18, desk), (20, desk.With(p => { p.HNX = 24; p.HNY = -12; p.HeadRot = -8; p.Face = RapFace.Cool; })), (23, Mix(Slung, Stand, .8)) },
            (i, g, r) =>
            {
                if (i == 0) Held(g, r, 1); if (i == 1) Held(g, r, 2, 6); if (i is 2 or 5) { Disc(g, r.HaN + new Pt(16, 6), 11, 1, i * 50, i == 2 ? Tang : Lime); Rush(g, r.HaN.X + 6, r.HaN.Y - 4, r.HaN.Y + 14, 6, i, 56); Puffs(g, CX - 14, 14, 4, 0, 3); } if (i == 4) Disc(g, r.HaN + new Pt(6, 9), 11, 1, 90, Lime);
                if (i is >= 11 and <= 18) { Pt c = new(CX + 50, 130); Disc(g, c + new Pt(4, 14), 22, .34, Hand(i) * 9, Tang); if (i is 12 or 14 or 15 or 16 or 17) { double s = Hand(i) < Hand(i - 1) ? 1 : -1; for (int j = 0; j < 4; j++) Line(g, r.HaN + new Pt(s * 10, -6 + j * 4), r.HaN + new Pt(s * (18 + j % 2 * 6), -6 + j * 4), j % 2 == 0 ? Cream : GoldC); } }
            }, (i, p) => { if (i is >= 11 and <= 18) { p.HNX += Hand(i); p.HeadRot += Math.Abs(Hand(i)) * .7; p.HY += Math.Abs(Hand(i)) * .25; p.Shrug -= Math.Abs(Hand(i)) * .2; } });
    }

    // ---- mic drop ----------------------------------------------------------------------------------------------------------------
    static IEnumerable<RapPose> TeleDrop()
    {
        var lift = Stand.With(p => { p.Plant = 0; p.HNX = 14; p.HNY = -28; p.EN = 1; p.Staff = 280; p.Grip = 46; p.HipY = -34; p.Lean = -4; p.HeadRot = -8; });
        var hold = Stand.With(p => { p.Plant = 0; p.Twist = 1; p.Reach = 1.25; p.HNX = 41; p.HNY = -4; p.EN = 1; p.Staff = 90; p.Grip = 40; p.Lean = -9; p.HX = -2; p.HeadRot = -10; p.HipX = -5; p.HipY = -33; p.NX = -17; p.FX = 13; });
        var drop = hold.With(p => { p.Near = RapPaw.Open; p.Loose = 1; p.SX = 5; p.SY = -92; p.Lean = -10; });
        return Act(15, new[] { (0, Mix(Stand, lift, .4)), (2, lift), (4, hold), (10, hold), (11, drop.With(p => p.SY = -96)), (12, drop), (14, drop.With(p => { p.HipY = -29; p.HY = 3; p.HeadRot = 6; p.Belly = 3; })) },
            (i, g, r) => { if (i is 5 or 6 or 7) Gleam(g, r.Mic, 11 - (i - 5) * 3); if (i >= 12) { Pt m = r.Mic with { Y = Floor - 6 }; Splat(g, m, 15 - (i - 12) * 5, 4, GoldC); Puffs(g, m.X, 44, 9, i - 12, 7); Chips(g, m, 10, 44, i - 11, 9); Sound(g, m, 0, 1, 24 + (i - 12) * 10, 0, Cream, GoldC); Sound(g, m, 180, 1, 24 + (i - 12) * 10, 0, Cream, GoldC); } },
            (i, p) => { if (i is > 4 and < 11) { p.HY += Nod(i / 8.0) * 2; p.Cord = i / 8.0; } if (i >= 11) { p.SX = 36; } });
    }

    // ---- headspin -------------------------------------------------------------------------------------------------------------------
    static IEnumerable<RapPose> TeleSpin()
    {
        var bend = Slung.With(p => { p.SlingDown = true; p.HipX = -12; p.HipY = -29; p.Lean = 74; p.HX = 10; p.HY = 8; p.HeadRot = 40; p.NX = -26; p.FX = -2; p.HNX = 12; p.HNY = 26; p.EN = 1; p.Belly = 0; p.Far = RapPaw.Fist; p.Far = RapPaw.Pocket; });
        var kick = bend.With(p => { p.HipX = -10; p.HipY = -42; p.Lean = 112; p.HX = 7; p.HY = 1; p.HeadRot = 50; p.NX = -48; p.NY = -66; p.NR = 100; p.FX = -10; p.FY = 0; p.FR = 30; p.HNX = 9; p.HNY = 26; p.Face = RapFace.Puff; p.Lift = -2; });
        return Act(9, new[] { (0, Stand.With(p => p.HipY = -27)), (3, bend), (5, kick), (8, kick.With(p => { p.NX = -50; p.NY = -73; p.HipX = -13; p.HipY = -43; })) }, (i, g, r) => { if (i is 5 or 6) { Puffs(g, r.HaN.X, 16, 4, i - 5, 3); } if (i is 6 or 7) Gleam(g, r.FootN, (i - 5) * 4); }, (i, p) => { if (i > 5) p.NX += i % 2 * 1.5; });
    }
    /// <summary>One view of the spin. Eight make a turn: he is seen from the front, the side, the back; the legs are the propeller.</summary>
    static RapPose Whirl(int k, double wide = 1)
    {
        k = (k % 8 + 8) % 8; double a = k * 45 * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a); bool back = k is 3 or 4 or 5 or 6, flip = k is 2 or 3 or 4 or 1; double side = flip ? -1 : 1;
        return Stand.With(p =>
        {
            p.Plant = 0; p.HasStaff = false; p.Upside = true; p.Lean = 180; p.HipY = -60; p.HX = 0; p.HY = -9; p.Back = back; p.Flip = flip; p.Face = k % 2 == 0 ? RapFace.Shut : RapFace.Cool;
            p.NX = 9 + side * c * 40 * wide; p.NY = -76 - (1 - Math.Abs(c) * wide) * 20 - s * 5; p.NR = 180 + side * c * 78 * wide; p.FX = -9 - side * c * 38 * wide; p.FY = -78 - (1 - Math.Abs(c) * wide) * 20 + s * 5; p.FR = 180 - side * c * 74 * wide; p.KneeN = side * c > 0 ? 1 : -1; p.KneeF = side * c > 0 ? -1 : 1;
            p.HNX = 13; p.HNY = 20; p.EN = -1; p.Drag = side * 5; p.Lift = 0; p.Belly = 0; if (back) { p.Far = RapPaw.Fist; p.HFX = -10; p.HFY = 22; p.EF = 1; }
        });
    }
    // 29 frames, 1.8 s. Even whirl from 2 (5%) to 26 (92%): three turns.
    static IEnumerable<RapPose> Headspin()
    {
        var l = Whirl(0, .5).With(p => { p.HNX = 14; p.HNY = 33; });
        yield return Slung.With(p => { p.HipX = -10; p.HipY = -42; p.Lean = 112; p.HX = 7; p.HeadRot = 50; p.NX = -40; p.NY = -72; p.NR = 100; p.FX = -10; p.FY = -4; p.FR = 40; p.HNX = 9; p.HNY = 26; p.Face = RapFace.Puff; }); yield return l;
        for (int i = 2; i < 27; i++)
        {
            int k = i - 2; var q = Whirl(k); bool flip = q.Flip;
            q.After = (g, r) => // drawn before the flip, so it is mirrored back
            {
                var t = new Fig(W, RapRig.H); double a0 = k * 45; void Ring(double y, double rx, double ry, double from, double to, double w, bool faint, bool behind) { if (flip) { from = 180 - from; to = 180 - to; } Swing(g, new(CX, y), rx, ry, 0, from, to, w, behind, faint); }
                double b = 190 - a0 % 360; Ring(96, 62, 10, b, b - 170, 6, false, true); Ring(Floor - 10, 62, 9, b + 120, b - 60, 5, k % 2 == 0, true); Ring(Floor - 9, 60, 8, 150 - k * 30 % 90, 60 - k * 30 % 90, 5, false, false); for (int j = 0; j < 7; j++) { double u = Noise(j, k) / 255.0 * 2 - 1; Ball(g, new(CX + u * 58, Floor - 4 - Noise(j, k + 3) / 24.0), 1.2 + j % 2, j % 3 == 0 ? DustHi : Dust, true); }
            }; yield return q;
        }
        yield return Stand.With(p => { p.HipX = -4; p.HipY = -21; p.Lean = 20; p.HX = 6; p.HeadRot = 8; p.NX = -26; p.FX = 22; p.HNX = 10; p.HNY = 28; p.Plant = 0; p.Sling = 1; p.Drag = 6; p.Belly = 7; p.Face = RapFace.Puff; }); yield return Slung.With(p => { p.HipY = -27; p.HeadRot = -6; p.HNX = -4; });
    }

    // ---- tag wall ---------------------------------------------------------------------------------------------------------------------------
    static readonly RapPose Shake = Slung.With(p => { p.SlingDown = true; p.HipY = -34; p.Lean = -9; p.HX = 1; p.HeadRot = -14; p.HNX = -4; p.HNY = -32; p.EN = -1; p.NX = -15; p.FX = 18; p.FR = 0; });
    static IEnumerable<RapPose> TeleTag() => Act(9, new[] { (0, Stand.With(p => p.HipY = -29)), (2, Slung.With(p => { p.SlingDown = true; p.HNX = -18; p.HNY = 20; p.HipY = -28; })), (4, Shake), (8, Shake) },
        (i, g, r) => { if (i >= 2) Can(g, r.HaN + new Pt(1, -7), i >= 4 ? (i % 2 == 0 ? -24 : 20) : -10, Lime); if (i >= 5) for (int s = -1; s <= 1; s += 2) Line(g, r.HaN + new Pt(s * 13, -14 + i % 2 * 3), r.HaN + new Pt(s * 13, -3), Cream); }, (i, p) => { if (i >= 4) { p.HNY += i % 2 == 0 ? -1 : 4; p.HNX += i % 2 == 0 ? -2 : 2; p.Belly = i % 2 == 0 ? -1 : 2; } });
    // 20 frames, 1.7 s. A tag on 2, 6 and 10, one over the other shoulder, then a look at the work.
    static IEnumerable<RapPose> TagWall()
    {
        var a = Slung.With(p => { p.SlingDown = true; p.Twist = 1; p.Reach = 1.15; p.HipX = 3; p.HipY = -29; p.Lean = 8; p.HX = 5; p.HeadRot = -8; p.NX = -20; p.FX = 24; p.HNX = 37; p.HNY = -6; p.EN = 1; p.Drag = 5; }); var b = a.With(p => { p.HNX = 30; p.HNY = -24; p.HipY = -34; p.Lean = -3; p.HeadRot = -16; }); var c = a.With(p => { p.HNX = 36; p.HNY = 12; p.HipY = -24; p.Lean = 14; p.HeadRot = 4; });
        var proud = Slung.With(p => { p.SlingDown = true; p.HipX = -4; p.Lean = -9; p.HeadRot = -10; p.HNX = -16; p.HNY = 22; });
        return Act(20, new[] { (0, Shake), (2, a), (4, a), (6, b), (8, b), (10, c), (12, c), (15, proud), (18, proud), (19, Mix(Slung, Stand, .85)) },
            (i, g, r) =>
            {
                bool on = i is 2 or 3 or 4 or 6 or 7 or 8 or 10 or 11 or 12; double d = i < 6 ? -16 : i < 10 ? -58 : 14; Rgba col = i < 6 ? Lime : i < 10 ? Sky : Tang; if (i < 14) Can(g, r.HaN + Geo.Dir(d - 90, 5) + Geo.Dir(d, 4), d + 12, col); if (!on) return; int k = (i - 2) % 4;
                Pt n = r.HaN + Geo.Dir(d - 90, 12) + Geo.Dir(d, 8); for (int j = 0; j < 190; j++) { double q = 4 + Noise(j, i) / 255.0 * (18 + k * 8), w = (Noise(j, i + 40) / 255.0 - .5) * q * .9; Pt z = n + Geo.Dir(d, q) + Geo.Dir(d + 90, w); Put(g, z.X, z.Y, j % 5 == 0 ? Cream : col, true); if (j % 4 == 0) Put(g, z.X + 1, z.Y, col, true); } Ball(g, n + Geo.Dir(d, 3), 2, Cream);
            }, (i, p) => { if (i is 3 or 7 or 11) { p.HNX += 1; p.HNY += 4; } if (i is 4 or 8 or 12) p.HNY += 1; if (i is 16) { p.HY += 3; p.HeadRot += 8; } });
    }

    // ---- last train ---------------------------------------------------------------------------------------------------------------------------
    static readonly RapPose Whistle = Stand.With(p => { p.Plant = 0; p.Loose = 1; p.SX = -53; p.SY = 0; p.Staff = 270; p.StaffBehind = true; p.Lean = -12; p.HX = 2; p.HeadRot = -16; p.HipX = 4; p.HipY = -33; p.Twist = .55; p.HNX = 27; p.HNY = -6; p.EN = 1; p.Face = RapFace.Puff; p.NX = -12; p.FX = 20; });
    static IEnumerable<RapPose> TeleTrain() => Act(13, new[] { (0, Stand), (2, Stand.With(p => { p.HipY = -27; p.SX = -50; p.HNX = -24; p.HNY = 14; })), (4, Whistle.With(p => { p.HNX = 26; p.HNY = 4; p.HeadRot = 2; p.Face = RapFace.Cool; })), (6, Whistle), (12, Whistle.With(p => { p.Lean = -16; p.HeadRot = -20; p.Shrug = 3; })) },
        (i, g, r) => { if (i >= 6) { Pt m = r.HP(54, 36); Sound(g, m, -22, 1 + i % 3, 7, i % 2, Cream, Sky); } }, (i, p) => { if (i >= 6) { p.FR = i % 4 < 2 ? -14 : 0; p.Belly = -2 - i % 2; } });
    // 20 frames, 1.7 s. The wind of the train goes through him and he does not care.
    static IEnumerable<RapPose> LastTrain()
    {
        var watch = Stand.With(p => { p.HipX = 0; p.HipY = -30; p.Lean = -8; p.HX = 0; p.HeadRot = -4; p.NX = -20; p.FX = 18; p.SX = -46; p.Drag = 8; p.Lift = 4; p.Cord = 0; });
        return Act(20, new[] { (0, Whistle.With(p => { p.Lean = -18; p.HeadRot = -22; p.Shrug = 4; })), (2, Whistle.With(p => { p.Lean = -14; })), (5, watch), (15, watch), (18, Stand.With(p => { p.HY = 3; p.HeadRot = 8; p.HipY = -29; })), (19, Stand) },
            (i, g, r) => { if (i < 3) Sound(g, r.HP(54, 36), -22, 3, 7 + i * 3, 0, Cream, Sky); if (i is >= 4 and <= 16) for (int j = 0; j < 9; j++) { double y = 56 + j * 13 + Noise(j, 1) / 32.0, l = 18 + Noise(j, 3) / 8.0, x = 4 + ((Noise(j, 2) * 1.1 - (i - 4) * (17 + j % 3 * 4)) % 230 + 230) % 230; Line(g, new(x, y), new(Math.Min(250, x + l), y), j % 3 == 0 ? Sky : j % 3 == 1 ? Fog : Lime, true); } },
            (i, p) => { if (i is >= 5 and <= 16) { p.Drag += Sin(i * .31) * 3; p.Lift += Cos(i * .37) * 2.5; p.HeadRot += Nod(i / 8.0) * 7; p.HY += Nod(i / 8.0) * 3; p.Cord = i / 5.0; } });
    }

    // ---- mural fist: both paws, at last ------------------------------------------------------------------------------------------------------------
    static readonly RapPose Load = Stand.With(p => { p.Plant = 0; p.Loose = 1; p.SX = -57; p.SY = 0; p.Staff = 270; p.StaffBehind = true; p.HipX = -6; p.HipY = -23; p.Lean = -12; p.HX = 4; p.HeadRot = 6; p.NX = -28; p.FX = 22; p.HNX = -23; p.HNY = -14; p.EN = 1; p.Far = RapPaw.Open; p.HFX = 30; p.HFY = -8; p.EF = 1; p.Belly = 3; });
    static void BigFist(Fig g, RapRig r, bool open = false) { for (int i = 0; i < 9; i++) { double a = i * 40 + 10; Pt p = r.HaN + Geo.Dir(a, 13); Line(g, p, r.HaN + Geo.Dir(a, open ? 20 : 17), i % 3 == 0 ? Lime : i % 3 == 1 ? Sky : Tang, true, 2); } }
    static IEnumerable<RapPose> TeleFist() => Act(11, new[] { (0, Mix(Stand, Load, .3)), (3, Stand.With(p => { p.Plant = 0; p.Loose = 1; p.SX = -57; p.Staff = 270; p.StaffBehind = true; p.HipY = -34; p.Far = RapPaw.Fist; p.HFX = -2; p.HFY = 14; p.EF = -1; p.FarFront = true; p.HNX = 22; p.HNY = 12; p.EN = 1; p.Face = RapFace.Cool; })), (6, Load), (10, Load.With(p => { p.HipX = -12; p.HipY = -21; p.Lean = -17; p.HNX = -26; p.HNY = -10; })) }, (i, g, r) => { if (i is 3) Splat(g, Geo.Mix(r.HaN, r.HaF, .5) + new Pt(0, -4), 6, 2, GoldC); if (i >= 6) BigFist(g, r, i % 2 == 0); });
    // 27 frames, 1.8 s. Punches on 4 (15%), 12 (45%), 20 (75%); every one bigger.
    static IEnumerable<RapPose> MuralFist()
    {
        var one = Load.With(p => { p.HipX = 10; p.HipY = -26; p.Lean = 15; p.HX = 6; p.HeadRot = 2; p.NX = -24; p.NR = 12; p.FX = 28; p.Twist = 1; p.Reach = 1.2; p.HNX = 39; p.HNY = 0; p.Far = RapPaw.Fist; p.HFX = 8; p.HFY = 22; p.EF = -1; p.Drag = 8; p.Belly = 5; p.Face = RapFace.Shout; });
        var loadB = Load.With(p => { p.Far = RapPaw.Fist; p.HipX = 0; p.HNX = 22; p.HNY = 10; p.EN = 1; p.HFX = -12; p.HFY = 6; p.EF = -1; p.FarFront = true; p.Lean = -4; }); var two = one.With(p => { p.Twist = 0; p.Reach = 1; p.HNX = -14; p.HNY = 22; p.HFX = 33; p.HFY = -3; p.EF = 1; p.HipX = 6; });
        var loadC = Load.With(p => { p.HipY = -19; p.HNX = -10; p.HNY = 31; p.Far = RapPaw.Fist; p.HFX = 18; p.HFY = 26; p.EF = 1; p.Belly = 8; p.Lean = 6; p.HY = 4; p.HeadRot = 12; p.Face = RapFace.Shut; }); var three = Load.With(p => { p.HipX = 6; p.HipY = -35; p.Lean = -4; p.HX = 2; p.HY = -1; p.HeadRot = -14; p.HNX = 12; p.HNY = -32; p.EN = 1; p.Far = RapPaw.Fist; p.HFX = 14; p.HFY = -31; p.EF = 1; p.NX = -20; p.FX = 20; p.Belly = -6; p.Drag = 0; p.Lift = -4; p.Shrug = 4; p.Face = RapFace.Shout; });
        return Act(27, new[] { (0, Load), (2, Load.With(p => { p.HipX = -14; p.Lean = -18; })), (3, Mix(Load, one, .6)), (4, one), (7, one), (10, loadB), (11, Mix(loadB, two, .6)), (12, two), (15, two), (18, loadC), (19, Mix(loadC, three, .5)), (20, three), (23, three), (26, Mix(three, Stand, .85).With(p => { p.Face = RapFace.Cool; p.Loose = 0; p.Plant = 1; p.SX = -45; p.HNX = -13; p.HNY = 12; })) },
            (i, g, r) =>
            {
                if (i < 3) BigFist(g, r, i % 2 == 0); if (i is 4 or 12) { Pt h = i == 4 ? r.HaN : r.HaF; Rush(g, h.X - 12, h.Y - 10, h.Y + 10, 7, i, 70); Splat(g, h + new Pt(14, 0), 12, i, i == 4 ? Lime : Sky); Puffs(g, CX - 16, 16, 5, 0, 4); } if (i is 5 or 13) Sound(g, i == 5 ? r.HaN : r.HaF, 0, 2, 16, 0, Cream, i == 5 ? Lime : Sky);
                if (i is 20) { Splat(g, r.HaN + new Pt(2, -8), 10, 3, Tang); Splat(g, r.HaF + new Pt(2, -8), 10, 5, Lime); Streaks(g, CX + 8, 36, 60, 110, 9, 3); } if (i is 21 or 22) { Sound(g, r.HaN, 270, 1, 14, i - 21, Cream, Tang); Sound(g, r.HaF, 270, 1, 14, i - 21, Cream, Lime); } if (i is >= 20 and <= 23) Puffs(g, CX, 44, 8, i - 20, 6);
            });
    }

    // ---- final verse ------------------------------------------------------------------------------------------------------------------------------------
    static readonly RapPose Open = Stand.With(p => { p.Plant = 0; p.HipY = -35; p.Lean = -7; p.HX = 0; p.HeadRot = -16; p.HY = -2; p.NX = -23; p.FX = 23; p.HNX = -20; p.HNY = -26; p.EN = 1; p.Staff = 250; p.Grip = 38; p.Far = RapPaw.Open; p.HFX = 25; p.HFY = -21; p.EF = 1; p.Belly = -4; p.Shrug = 2; p.Face = RapFace.Shut; });
    static IEnumerable<RapPose> TeleVerse()
    {
        var bow = Stand.With(p => { p.HipY = -26; p.HY = 7; p.HeadRot = 20; p.Belly = 4; p.Face = RapFace.Shut; p.Far = RapPaw.Fist; p.HFX = 10; p.HFY = 25; });
        return Act(16, new[] { (0, Stand), (3, bow), (5, bow), (8, Open), (15, Open.With(p => { p.HeadRot = -20; p.Shrug = 4; p.HipY = -36; })) },
            (i, g, r) => { if (i is >= 8) { int k = i - 8; for (int j = 0; j < 12; j++) { double a = j * 30 + k * 7, d = 74 + (k * 5 + j * 9) % 22; Pt p = new Pt(CX, 112) + Geo.Dir(a, d); if (p.Y < Floor - 4) Ball(g, p, j % 3 == 0 ? 2 : 1, j % 4 == 0 ? Lime : j % 4 == 1 ? Sky : j % 4 == 2 ? Tang : GoldC, true); } if (k < 4) Gleam(g, r.Mic, 15 - k * 3); } }, (i, p) => { if (i > 8) { p.Belly += i % 2; p.Drag = Sin(i / 6.0) * 3; p.Lift = 2 + Cos(i / 5.0) * 2; } if (i == 15) p.Face = RapFace.Cool; });
    }
    // Drawn as 51 frames, 31 are kept (3.44 s at 9 fps; stomps on 2, 9, 12, words on 5, 15, slam on 24). In the drawn count:
    // 51 frames, 3.4 s. Stomps on 3 (6%), 14 (29%), 20 (40%); words on 9 (18%) and 25 (50%); the slam on 39 (77%).
    static IEnumerable<RapPose> FinalVerse()
    {
        var far = Rap.With(p => { p.Far = RapPaw.Open; p.EF = 1; p.HFX = 24; p.HFY = -10; p.Face = RapFace.Cool; });
        RapPose Up(bool near) => far.With(p => { p.HipX = near ? 5 : -6; p.HipY = -35; p.Lean = near ? 9 : -11; if (near) { p.NX = -26; p.NY = -23; p.NR = -8; } else { p.FX = 27; p.FY = -24; p.FR = -18; } p.HFY = -24; p.Belly = -4; p.HeadRot = -8; });
        RapPose Stomp(bool near) => far.With(p => { p.HipX = near ? -6 : 7; p.HipY = -23; p.Lean = near ? -5 : 9; p.NX = -25; p.FX = 25; p.HFX = 30; p.HFY = 10; p.Belly = 8; p.HY = 5; p.HeadRot = 9; p.Shrug = -4; p.Face = RapFace.Puff; p.Lift = 5; });
        RapPose Word(double lean) => far.With(p => { p.HipX = 11; p.HipY = -28; p.Lean = lean; p.HX = 7; p.HeadRot = -4; p.NX = -20; p.FX = 27; p.HFX = -16; p.HFY = -20; p.EF = 1; p.HFX = 18; p.HFY = -26; p.Drag = 8; p.Belly = 5; p.Face = RapFace.Shout; p.HNX = 27; p.HNY = 14; p.Staff = 322; });
        var raise = Stand.With(p => { p.Plant = 0; p.TwoHands = true; p.FarFront = false; p.HipX = -4; p.HipY = -36; p.Lean = -14; p.HX = 0; p.HeadRot = -16; p.NX = -20; p.FX = 18; p.HNX = 8; p.HNY = -30; p.EN = 1; p.EF = 1; p.Staff = 246; p.Grip = 14; p.FarGrip = 20; p.Belly = -6; p.Shrug = 3; p.Face = RapFace.Puff; });
        var slam = Stand.With(p => { p.Plant = 0; p.TwoHands = true; p.FarFront = true; p.HipX = 4; p.HipY = -18; p.Lean = 30; p.HX = 8; p.HY = 2; p.HeadRot = -4; p.NX = -32; p.NR = 12; p.FX = 26; p.HNX = 33; p.HNY = 12; p.EN = 1; p.EF = 1; p.Staff = 31; p.Grip = 14; p.FarGrip = 18; p.Belly = 10; p.Drag = 6; p.Lift = 6; p.Face = RapFace.Shout; });
        var spent = slam.With(p => { p.TwoHands = false; p.Far = RapPaw.Fist; p.HFX = 14; p.HFY = 25; p.EF = -1; p.FarFront = false; p.HipY = -24; p.HipX = 0; p.Lean = 14; p.HY = 7; p.HeadRot = 16; p.HNX = 28; p.HNY = 17; p.Staff = 38; p.Drag = 0; p.Lift = 0; p.Belly = 4; p.Face = RapFace.Puff; });
        return Act(51, new[] { (0, Open), (2, Up(false)), (3, Stomp(false)), (5, Stomp(false)), (8, far.With(p => { p.HipX = -5; p.Lean = -12; p.HeadRot = -10; p.Belly = -4; p.Face = RapFace.Puff; })), (9, Word(16)), (11, Word(14)), (13, Up(true)), (14, Stomp(true)), (16, Stomp(true)), (19, Up(false)), (20, Stomp(false)), (22, Stomp(false)), (24, far.With(p => { p.HipX = -5; p.Lean = -12; p.Belly = -4; p.Face = RapFace.Puff; })), (25, Word(19)), (28, Word(16)), (32, raise.With(p => { p.HipY = -28; p.Staff = 262; p.HNY = -22; })), (35, raise), (37, raise.With(p => { p.OffY = -9; p.Lean = -18; p.Staff = 238; p.Lift = -5; })), (38, Mix(raise, slam, .5).With(p => { p.OffY = -6; p.HNX = 30; p.HNY = -18; p.Staff = 318; p.TwoHands = true; p.Face = RapFace.Shout; })), (39, slam), (43, slam), (46, spent), (50, spent) },
            (i, g, r) =>
            {
                int s = i is >= 3 and <= 6 ? i - 3 : i is >= 14 and <= 17 ? i - 14 : i is >= 20 and <= 23 ? i - 20 : -1; if (s >= 0) { Pt f = i is >= 14 and <= 17 ? r.FootN : r.FootF; f = f with { Y = Floor - 3 }; if (s < 2) Splat(g, f, 12 - s * 5, i - s, i < 10 ? Lime : i < 18 ? Sky : Tang, true); Puffs(g, f.X, 40, 8, s, 7); Chips(g, f, 9, 40, s + 1, i - s); }
                int w = i is >= 9 and <= 11 ? i - 9 : i is >= 25 and <= 27 ? i - 25 : -1; if (w >= 0) { Pt m = r.Mic + new Pt(7, -1); Sound(g, m, -4, 3 - w, 9, w * 2, Cream, GoldC); if (w == 0) Splat(g, m + new Pt(8, 0), 8, i, i == 9 ? Lime : Sky); }
                if (i is 34 or 35 or 36) Gleam(g, r.Mic, (i - 33) * 5); Pt c = new(CX + 4, 122); if (i == 38) Swing(g, c, 92, 92, 0, 236, 330, 24); if (i == 39) Swing(g, c, 98, 90, 0, 244, 392, 28); if (i == 40) Swing(g, c, 98, 90, 0, 320, 394, 13);
                if (i is >= 39 and <= 43) { Pt m = r.Mic with { Y = Floor - 6 }; int k = i - 39; if (k < 3) { Splat(g, m, 24 - k * 7, 11, GoldC); Line(g, m + new Pt(-90, 3), m + new Pt(26, 4), Cream, false, 2); } Puffs(g, m.X - 34, 82, 15, k, 11); Chips(g, m, 18, 66, k + 1, 13); }
                if (i >= 46) { int k = (i - 46); Pt m = r.HP(52, 39) + new Pt(k * 2, 0); Ball(g, m, 3.4 - k * .5, DustHi); }
            }, (i, p) => { if (i is > 40 and < 44) p.Belly -= (i - 40) * 3; if (i > 46) { p.Shrug = Sin(i / 5.0) * 2; p.Belly += Sin(i / 5.0) * 2; } if (i is 26 or 27 or 10) p.HeadRot += 2; });
    }
}
