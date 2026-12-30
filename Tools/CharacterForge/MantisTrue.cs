using ForgeCore;
using static CharacterForge.ManPose;
using static CharacterForge.MantisLook;
using static CharacterForge.ManBase;
namespace CharacterForge;

/// <summary>Act 6, the seat on top of the chart, and act 7, the true form: the suit in rags, four wings, one eye out in the open, and no manners left.</summary>
public static partial class MantisClips
{
    // ---- act 6: number one ------------------------------------------------------------------------------------------------------
    /// <summary>His throne is a stack of gold records. It stands on the foot line, he sits 30 px above it.</summary>
    static void Stack(Fig g, double dx = 0, double deg = 0, int n = 6) { for (int i = 0; i < n; i++) { double y = Floor - 3 - i * 4.4, x = CX - 6 + Math.Sin(i * 2.1) * 2 + dx * i; g.Add(Mat.Gold, Gold.Line, t => { t.Ribbon(new[] { new Pt(x - 19, y - deg * i), new Pt(x, y), new Pt(x + 19, y + deg * i) }, 1.8, 2, 1.8).Form(i % 2 == 0 ? Gold : GoldFar, 1, 1); t.Stroke(Gold.Hi, new Pt(x - 14, y - 1), new Pt(x - 6, y - 1)); }); } }
    static readonly ManPose Sit = Stand.With(p => { p.HipX = -7; p.HipY = -34; p.Lean = -7; p.HeadRot = 4; p.FX = 19; p.FY = 0; p.NX = 32; p.NY = -17; p.NR = 14; p.HNX = 17; p.HNY = 6; p.HFX = 23; p.HFY = 21; p.Watch = true; });
    static IEnumerable<Clip> Throne() { yield return Make("throne", 10, true, OnTop()); yield return Make("throne_hit", 20, false, Shaken()); yield return Make("throne_fall", 16, false, Dethroned()); }
    // One foot swings with the beat. Now and then the time; it is always his.
    static IEnumerable<ManPose> OnTop()
    {
        for (int i = 0; i < 20; i++) { double t = i / 20.0, look = i is >= 9 and <= 17 ? Math.Sin(Math.Min(1, Math.Min((i - 8) / 3.0, (18 - i) / 3.0)) * Math.PI / 2) : 0; int k = i; var p = Sit.With(q => { q.NR += Sin(t * 4) * 12; q.NY += Sin(t * 4) * 1.2; q.Lean += Sin(t) * 1.4; q.HNX += look * 3; q.HNY -= look * 9; q.HeadRot += look * 14; q.HX += look * 1.5; }); p.Before = (g, r) => Stack(g); p.After = (g, r) => { if (k is 12 or 13) Glint(g, r.HaN + new Pt(-3, 4), 9 - (k - 12) * 4); }; yield return p; }
    }
    // 14 frames, 0.7 s: everything he has goes up in the air, the stack sways, and he is just in time.
    static IEnumerable<ManPose> Shaken()
    {
        var up = Sit.With(p => { p.HipY = -40; p.Lean = -27; p.HeadRot = -20; p.HX = -3; p.NX = 34; p.NY = -34; p.NR = -40; p.FX = 28; p.FY = -13; p.FR = -30; p.HNX = -16; p.HNY = -26; p.HFX = 25; p.HFY = -26; p.CN = .7; p.CF = .8; p.Glasses = ManGlass.Askew; p.Mouth = true; }); var row = up.With(p => { p.HipY = -35; p.Lean = 20; p.HeadRot = 10; p.HNX = -26; p.HNY = 8; p.HFX = 34; p.HFY = -6; p.NX = 27; p.NY = -14; p.NR = 10; p.FY = -4; p.FR = 0; });
        return Act(14, new[] { (0, up), (2, up.With(p => p.HipX = -12)), (5, row), (7, row.With(p => { p.Lean = -12; p.HNY = -10; p.HFY = 8; })), (10, Sit.With(p => { p.Glasses = ManGlass.Askew; p.HNX = 13; p.HNY = -16; p.HeadRot = 0; })), (13, Sit) }, (i, g, r) => { if (i < 3) Sparks(g, r.T(4, -20), 12, 20 + i * 12, 7); }, null, (i, g, r) => Stack(g, new[] { 0, -.6, -1.1, -1.2, -.6, .4, .9, .9, .4, -.2, -.3, 0, 0, 0 }[i], new[] { 0, .1, .3, .3, .1, -.1, -.25, -.2, 0, 0, 0, 0, 0, 0 }[i]));
    }
    // 14 frames, 0.9 s: the stack slides away under him; from 7 on he is in the air and the clip fits the tumble.
    static IEnumerable<ManPose> Dethroned()
    {
        var up = Sit.With(p => { p.HipY = -42; p.Lean = -30; p.HeadRot = -20; p.HX = -3; p.NX = 34; p.NY = -40; p.NR = -40; p.FX = 28; p.FY = -20; p.FR = -30; p.HNX = -16; p.HNY = -26; p.HFX = 25; p.HFY = -26; p.CN = .8; p.CF = .8; p.Glasses = ManGlass.Askew; p.Mouth = true; p.Through = true; }); var row = up.With(p => { p.HipX = -14; p.Lean = -44; p.HNX = -30; p.HNY = 0; p.HFX = 16; p.HFY = -32; }); var air = Stand.With(q => { q.OffY = -34; q.HipX = 0; q.HipY = -46; q.Spin = -70; q.Lean = -12; q.HeadRot = -20; q.NX = -14; q.NY = -10; q.NR = 30; q.FX = 14; q.FY = -16; q.FR = 20; q.HNX = 11; q.HNY = 8; q.HFX = 30; q.HFY = -8; q.CF = .4; q.Glasses = ManGlass.Askew; q.Mouth = true; q.Through = true; });
        return Act(14, new[] { (0, up), (3, row), (4, row.With(p => { p.HNX = -20; p.HNY = -26; p.HFX = 32; p.HFY = -10; })), (5, row.With(p => { p.HNX = -31; p.HNY = 4; p.HFX = 14; p.HFY = -33; })), (6, row.With(p => { p.OffY = -8; p.Lean = -54; })), (9, air), (13, air.With(p => p.Spin = -175)) },
            (i, g, r) => { if (i < 3) Sparks(g, r.T(4, -20), 14, 22 + i * 14, 7); if (i > 5) for (int k = 0; k < 6; k++) { double u = i - 5, x = CX - 6 + (k % 2 == 0 ? 1 : -1) * (14 + k * 5) * u * .55, y = Floor - 6 - k * 4 - u * (5 - k * .3) * 1.6 + u * u * 1.5; if (y < Floor - 4) Disc(g, new(x, y), 9, 1.5 + Math.Abs(Math.Cos(u * .9 + k)) * 7, true); } }, null, (i, g, r) => { if (i <= 5) Stack(g, -i * .7, i * .12); });
    }

    // ---- act 7: off the record ----------------------------------------------------------------------------------------------------
    /// <summary>Any pose of the polished man in the body that was under the suit.</summary>
    static void Tear(ManPose p) { p.Suit = ManSuit.Torn; p.Glasses = ManGlass.Broken; p.Watch = false; if (p.Wings == 0) p.Wings = 1; if (p.OffX < 500 && p.Spin == 0 && p.HeadRot > -30) p.Mouth = true; }
    static IEnumerable<Clip> Torn()
    {
        const ManSuit t = ManSuit.Torn; yield return Make("phase", 12, false, Rip()); Home = True; try
        {
            yield return Make("idle", 12, true, TrueIdle(), t); yield return Make("walk", 14, true, Stalk(), t); yield return Make("turn", 20, false, TrueTurn(), t); yield return Make("recover", 12, true, Spent(), t); yield return Make("stagger", 14, false, TrueStagger(), t); yield return Make("defeat", 8, false, TrueDefeat(), t);
            foreach (var c in Attacks(t)) yield return c; yield return Make("telegraph_swarm", 20, false, Warn(18, SwarmTell, (i, g, r) => Buzz(g, r, i)), t); yield return Make("attack_swarm", 20, true, Swarm(), t);
            yield return Make("telegraph_final_cut", 15, false, FinalCutTell(), t); yield return Make("attack_final_cut", 20, false, FinalStrike(), t); yield return Make("final_cut_leap", 20, false, FinalLeap(), t); yield return Make("final_cut_close", 20, false, FinalClose(), t);
        }
        finally { Home = Stand; }
    }
    static void Buzz(Fig g, ManRig r, int k) { for (int i = 0; i < 6; i++) { Pt c = r.T(-4, -24) + Geo.Dir(200 + i * 28 + k % 2 * 9, 84 + i % 3 * 3); if (c.Y < 4) continue; Pt n = Geo.Dir(290 + i * 28, 5); Line(g, c - n, c + n, i % 2 == 0 ? Champagne : GoldC, true); } }
    // 20 frames, 1.7 s: one twitch, a seam, a second one, and then there is no suit any more. Bursts on 9 (45 %).
    static IEnumerable<ManPose> Rip()
    {
        var bent = Stand.With(p => { p.HipY = -40; p.Lean = 40; p.HeadRot = 24; p.HY = 3; p.NX = -14; p.FX = 13; p.HNX = 8; p.HNY = 16; p.HFX = 12; p.HFY = 12; p.Glasses = ManGlass.Askew; }); var burst = True.With(p => { p.HipY = -51; p.Lean = -16; p.HeadRot = -16; p.HNX = -24; p.HNY = -20; p.HFX = 34; p.HFY = -22; p.CN = p.CF = 1; p.Flap = 14; });
        return Act(20, new[] { (0, Stand.With(p => p.Glasses = ManGlass.Askew)), (3, bent), (7, bent.With(p => { p.HipY = -36; p.Lean = 48; })), (8, bent.With(p => { p.HipY = -34; p.Lean = 52; })), (9, burst), (14, burst), (17, True), (19, True) }, (i, g, r) =>
        {
            if (i is 4 or 6) Sparks(g, r.T(-6, -18), 6, 12, i, 180, 300); if (i >= 9 && i < 17) for (int k = 0; k < 13; k++) { double u = i - 8, a = 190 + k * 13, sp = 9 + Noise(k, 4) / 40.0; Pt c = r.T(0, -18) + Geo.Dir(a, sp * u * (1 - u * .035)) + new Pt(0, u * u * 1.1); if (c.Y > Floor - 5 || c.X < 8 || c.X > W - 8) continue; if (k % 4 == 3) Disc(g, c, 4, 1 + Math.Abs(Math.Cos(u + k)) * 3, true); else for (double y = -4; y <= 4; y += .5) for (double x = -3; x <= 3; x += .5) if (Math.Abs(x) + Math.Abs(y) * .6 < 4) { Pt q = c + new Pt(x, y).Rotate(k * 40 + u * 24); Put(g, q.X, q.Y, x > 1.4 ? GoldC : y > 1.5 ? Pearl : Ivory, true); } }
            if (i is 9 or 10) Glint(g, r.T(0, -22), 26 - (i - 9) * 12);
        }, (i, p) => { if (i is > 2 and < 9) { p.HipX += i % 2 * 2 - 1; } if (i is > 9 and < 17) p.Flap = Sin(i * .5 + .25) * 9; });
    }
    // He cannot stand still any more: he breathes with the whole body, the wings tremble, one claw opens and shuts.
    static IEnumerable<ManPose> TrueIdle() { for (int i = 0; i < 16; i++) { double t = i / 16.0, b = Sin(t * 2); int k = i; yield return True.With(p => { p.HipY += b * 1.4; p.Lean += b * 1.8; p.HeadRot += Sin(t * 2 - .15) * 4 + (k is 9 ? -9 : k is 10 ? 7 : 0); p.HNY += Sin(t * 2 - .1) * 2; p.HFY += Sin(t * 2 - .2) * 2.5; p.CN = .55 + Sin(t * 2) * .12; p.CF = .7 + (k is 9 or 10 ? .3 : 0); p.Flap = (k % 2 == 0 ? 3 : -3) + b * 5; }); } }
    // Low, long and much too fast, the head always on you.
    static IEnumerable<ManPose> Stalk()
    {
        (double x, double y, double r) Foot(double t) { t -= Math.Floor(t); if (t < .55) { double u = t / .55; return (26 - u * 54, 0, Math.Max(0, u - .6) * 90); } double s = (t - .55) / .45; return (-28 + Ease(s) * 54, -Math.Sin(s * Math.PI) * 13, 36 * (1 - s) - 14 * s * s); }
        for (int i = 0; i < 12; i++) { double t = i / 12.0; var n = Foot(t); var f = Foot(t + .5); int k = i; yield return True.With(p => { p.HipX = -4; p.HipY = -39 - Math.Abs(Sin(t)) * 3; p.Lean = 32 + Sin(t * 2) * 2; p.HeadRot = -20; p.HX = 4; p.NX = n.x; p.NY = n.y; p.NR = n.r; p.FX = f.x; p.FY = f.y; p.FR = f.r; p.HNX = 25 + Sin(t) * 5; p.HNY = 12; p.HFX = 32 - Sin(t) * 5; p.HFY = 0; p.CN = .6; p.CF = .7; p.Flap = -14 + (k % 2 == 0 ? 5 : -5); }); }
    }
    static IEnumerable<ManPose> TrueTurn() { var old = True.With(p => p.Flip = true); yield return old; yield return old.With(p => { p.HeadFlip = true; p.HeadRot = 0; }); yield return old.With(p => { p.HeadFlip = true; p.HipY = -36; p.Lean = 20; p.HeadRot = 0; }); yield return True.With(p => { p.OffY = -9; p.HipY = -44; p.NY = -5; p.FY = -7; p.Lean = 0; p.Flap = 16; }); yield return True.With(p => { p.OffY = -5; p.NX = -10; p.FX = 10; p.Flap = -12; }); yield return True.With(p => { p.HipY = -37; p.Lean = 18; }); yield return True.With(p => { p.HipY = -40; p.Lean = 14; }); yield return True; }
    // Out of breath: hands on the knees, wings on the floor, nothing between you and him.
    static IEnumerable<ManPose> Spent()
    {
        for (int i = 0; i < 12; i++) { double t = i / 12.0, b = Sin(t * 2); int k = i; var p = Stand.With(q => { q.Wings = .22; q.HipX = -14; q.HipY = -41 + b; q.Lean = 57 + b * 5; q.HeadRot = 6 + Sin(t * 2 - .15) * 8; q.HX = 3; q.HY = 3 + b; q.NX = -13; q.FX = 14; q.HNX = 2; q.HNY = 30 - b; q.HFX = 12; q.HFY = 28 - b; q.Flap = b * 3; }); p.After = (g, r) => { for (int j = 0; j < 3; j++) { double u = (t + j / 3.0) % 1; Pt c = r.HP(33, 12 + j * 4) + new Pt(4 + u * 7, u * u * 40 - 3); if (c.Y < Floor - 3) { Put(g, c.X, c.Y - 1, White); Put(g, c.X, c.Y, Rgba.Hex("BFE8FF")); Put(g, c.X, c.Y + 1, Rgba.Hex("6EB4E8")); Put(g, c.X + 1, c.Y, Rgba.Hex("BFE8FF")); } } }; yield return p; }
    }
    static IEnumerable<ManPose> TrueStagger()
    {
        var hit = True.With(p => { p.HipX = -12; p.HipY = -46; p.Lean = -28; p.HeadRot = -24; p.HX = -3; p.NX = -14; p.FX = 17; p.FY = -9; p.FR = -28; p.HNX = 12; p.HNY = -24; p.HFX = 27; p.HFY = -18; p.CN = p.CF = 1; p.Flap = 22; }); var fwd = True.With(p => { p.HipX = 2; p.HipY = -42; p.Lean = 34; p.HeadRot = 20; p.HX = 3; p.HY = 4; p.NX = 15; p.NR = 6; p.FX = -13; p.FR = 22; p.HNX = 4; p.HNY = 33; p.HFX = 14; p.HFY = 30; p.CN = .5; p.CF = .6; p.Wings = .5; }); var back = fwd.With(p => { p.HipX = -5; p.Lean = -12; p.HeadRot = -14; p.HX = -3; p.HY = 1; p.HNX = -10; p.HNY = 29; p.HFX = 18; p.HFY = 26; p.Wings = .4; }); var rest = fwd.With(p => { p.HipX = -2; p.Lean = 18; p.HeadRot = 12; p.Wings = .4; });
        return Act(18, new[] { (0, hit), (1, hit.With(p => { p.HipX = -16; p.Lean = -34; })), (4, fwd), (5, fwd), (9, back), (10, back), (14, rest), (17, rest) }, (i, g, r) => { if (i < 3) Sparks(g, r.HP(22, 14), 10, 20 + i * 12, 5); else Dizzy(g, r.HP(18, 0) - new Pt(0, 6), i / 9.0); }, (i, p) => { if (i > 3) { p.HeadRot += Sin(i / 7.0) * 8; p.HipX += Sin(i / 7.0) * 2; p.Flap = Sin(i / 7.0) * 7; } });
    }
    // 20 frames, 2.5 s. The record on his shoulder comes off and breaks on 13 (65 %): that is where Funky's song comes out.
    static IEnumerable<ManPose> TrueDefeat()
    {
        var reel = True.With(p => { p.HipX = -10; p.HipY = -48; p.OffY = -5; p.Lean = -30; p.HeadRot = -26; p.HX = -3; p.NX = -12; p.NR = 20; p.FX = 15; p.FY = -12; p.FR = -24; p.HNX = 8; p.HNY = -26; p.HFX = 26; p.HFY = -20; p.CN = p.CF = 1; p.Flap = 24; }); var grab = True.With(p => { p.HipX = -4; p.HipY = -40; p.Lean = 22; p.HeadRot = 10; p.HY = 3; p.NX = -15; p.FX = 13; p.HNX = 3; p.HNY = -4; p.HFX = 29; p.HFY = 14; p.CN = .1; p.CF = .5; p.Wings = .6; });
        var reach = True.With(p => { p.HipX = -8; p.HipY = -25; p.Lean = 32; p.HeadRot = 4; p.HX = 3; p.NX = -32; p.NY = -1; p.NR = 74; p.FX = 13; p.HNX = 30; p.HNY = 12; p.HFX = 38; p.HFY = 4; p.CN = .5; p.CF = .6; p.Wings = .35; }); var sit = reach.With(p => { p.HipX = -10; p.HipY = -14; p.Lean = 26; p.HeadRot = 28; p.HY = 5; p.FX = 24; p.FR = -12; p.HNX = 9; p.HNY = 25; p.HFX = 18; p.HFY = 25; p.CN = p.CF = .3; p.Wings = .12; });
        return Act(20, new[] { (0, reel), (1, reel.With(p => { p.OffY = -9; p.Lean = -36; })), (3, grab), (6, grab), (9, reach), (12, reach.With(p => p.HeadRot = 10)), (13, reach.With(p => { p.HeadRot = 14; p.Lean = 36; })), (17, sit), (19, sit.With(p => p.HeadRot = 32)) }, (i, g, r) =>
        {
            Pt land = new(CX + 62, Floor - 10); if (i < 3) Sparks(g, r.T(0, -20), 16, 24 + i * 15, 5); if (i is >= 5 and < 13) { double u = (i - 5) / 8.0; Pt a = r.ShN; Pt c = new(a.X + (land.X - a.X) * u, a.Y + (land.Y - a.Y) * u - Math.Sin(u * Math.PI) * 78); Disc(g, c, 9, 2 + Math.Abs(Math.Cos(i * 1.1)) * 7); }
            if (i is 13 or 14) { Glint(g, land, 22 - (i - 13) * 9); Sparks(g, land, 14, 16 + (i - 13) * 14, 8, 190, 350); } if (i >= 13) for (int k = 0; k < 5; k++) { double w = Math.Min(1, (i - 12) / 3.0); Pt c = new(land.X + (k - 2) * 9 * w, Floor - 4 - (k % 2) * (1 - w) * 12); for (double y = 0; y < 4; y += .5) for (double x = -4 + y; x < 4 - y; x += .5) Put(g, c.X + x, c.Y + 2 - y, y > 2 ? Champagne : k % 2 == 0 ? GoldC : DeepGold); }
            if (i >= 14) for (int k = 0; k < 4; k++) { double u = i - 14 + k * .8; Pt c = land + new Pt(Math.Sin(u + k * 1.7) * 12 + (k - 1.5) * 9, -10 - u * 11 - k * 5); if (c.Y < 8) continue; Rgba m = k % 2 == 0 ? Rgba.Hex("FF4FB0") : GoldC; for (int y = 0; y < 8; y++) Put(g, c.X + 2, c.Y - y, m); Put(g, c.X + 3, c.Y - 7, m); Put(g, c.X + 4, c.Y - 6, m); foreach (var (x, y) in new[] { (0, 0), (1, 0), (-1, 0), (0, 1), (1, 1), (-1, 1), (0, -1), (1, -1), (2, 1) }) Put(g, c.X + x, c.Y + y, m); }
        });
    }

    // The body level, wings wide, claws ahead.
    static readonly ManPose Fly = True.With(p => { p.OffY = -26; p.HipX = -22; p.HipY = -48; p.Lean = 66; p.HeadRot = -42; p.HX = 2; p.NX = -62; p.NY = -36; p.NR = 84; p.FX = -54; p.FY = -46; p.FR = 84; p.HNX = 33; p.HNY = 10; p.HFX = 37; p.HFY = -5; p.CN = p.CF = .95; p.Through = true; p.Fall = .3; p.WindX = -6; });
    static readonly ManPose SwarmTell = True.With(p => { p.HipX = -8; p.HipY = -31; p.Lean = 38; p.HeadRot = -24; p.NX = -21; p.NR = 14; p.FX = 13; p.HNX = -18; p.HNY = 14; p.HFX = 14; p.HFY = -20; p.CN = .5; p.CF = .3; p.Flap = -16; });
    // One crossing, 12 frames, 0.6 s, made to loop: four of them are the 2.4 s of the attack.
    static IEnumerable<ManPose> Swarm() { for (int i = 0; i < 12; i++) { double t = i / 12.0; int k = i; var p = Fly.With(q => { q.OffY += Sin(t) * 2; q.Lean += Sin(t + .2) * 3; q.Flap = k % 3 == 0 ? 20 : k % 3 == 1 ? -4 : -24; q.HNY += Sin(t * 2) * 3; q.HFY += Sin(t * 2 + .3) * 3; }); p.After = (g, r) => { Streaks(g, CX - 66, 40, 130, 9, k, 64); if (k % 3 == 0) Glint(g, r.TipN, 5); if (k % 3 == 1) Glint(g, r.TipF, 5); }; yield return p; } }

    static readonly ManPose CutTell = True.With(p => { p.HipX = -9; p.HipY = -44; p.Lean = -8; p.HeadRot = 2; p.NX = -19; p.FX = 16; p.HNX = -20; p.HNY = -20; p.HFX = 25; p.HFY = -28; p.CN = p.CF = .9; });
    // 20 frames, 1.33 s: claws go up one after the other, the whole body flashes once. The three glints in the three places are the game's (mantis_glint).
    static IEnumerable<ManPose> FinalCutTell() => Act(20, new[] { (0, True), (3, True.With(p => { p.HipY = -36; p.Lean = 28; p.HeadRot = 6; p.HNX = 10; p.HNY = 22; p.HFX = 18; p.HFY = 18; p.CN = p.CF = 0; p.Wings = .5; })), (6, CutTell), (19, CutTell) }, (i, g, r) => { if (i is 7 or 8) Glint(g, r.TipN, 12 - (i - 7) * 5); if (i is 11 or 12) Glint(g, r.TipF, 12 - (i - 11) * 5); if (i >= 15) Glint(g, Eyes(r) + new Pt((i - 15) * 3, 0), new[] { 9, 20, 13, 7, 3 }[i - 15]); if (i is >= 6 and < 15) Buzz(g, r, i); }, (i, p) => { if (i is > 6 and < 15) p.Flap = i % 2 == 0 ? 6 : -6; });
    // 10 frames, 0.5 s, played at each of the three places: he is suddenly there; contact on 3 (30 %).
    static IEnumerable<ManPose> FinalStrike()
    {
        var come = Fly.With(p => { p.OffY = -12; p.Lean = 46; p.HNX = -22; p.HNY = -22; p.HFX = 12; p.HFY = -32; p.CN = p.CF = .8; p.NX = -36; p.NY = -20; p.FX = -10; p.FY = -24; p.FR = 30; }); var cut = True.With(p => { p.HipX = 4; p.HipY = -32; p.Lean = 44; p.HeadRot = -26; p.NX = -33; p.NR = 26; p.FX = 25; p.HNX = 60; p.HNY = 16; p.SN = .7; p.HFX = 36; p.HFY = 12; p.CN = p.CF = 1; p.Flap = -18; });
        return Act(10, new[] { (0, come), (2, come.With(p => { p.OffY = -6; p.HNY = -30; })), (3, cut), (6, cut), (9, Home) }, (i, g, r) => { if (i < 3) Streaks(g, CX - 30, 50, 140, 8, i, 70); if (i is 3 or 4) { Arc(g, r.ShN, 128, 82, 0, -125, 22, 18 - (i - 3) * 10, i > 3, (i - 3) * .5); Glint(g, r.TipN, 9 - (i - 3) * 4); Dust(g, CX - 20, i - 3, 20); } });
    }
    static IEnumerable<ManPose> FinalLeap() { var shoot = Leap.With(p => { p.Wings = 1; p.Lean = 4; p.HeadRot = -20; p.HNX = 2; p.HNY = -35; p.HFX = 8; p.HFY = -36; p.CN = p.CF = .3; p.NX = -6; p.FX = 3; p.NY = 3; p.FY = 0; p.NR = p.FR = 60; p.HipY = -52; }); return Act(8, new[] { (0, True.With(p => { p.HipY = -28; p.Lean = 38; p.HeadRot = -30; p.Flap = -20; })), (2, True.With(p => { p.HipY = -23; p.Lean = 44; p.HeadRot = -34; p.Flap = -26; })), (3, shoot.With(p => { p.OffY = -8; p.Flap = 24; })), (4, shoot.With(p => { p.OffY = -13; p.Flap = -20; })), (5, null), (7, null) }, (i, g, r) => { if (i >= 3) { Column(g, CX, i - 3); Dust(g, CX, i - 3, 26); } }); }
    // 20 frames, 1 s: down on 2, both claws open wide, the last glint on 5, they close over the whole middle on 9 (45 %). Then he stands there and has nothing left.
    static IEnumerable<ManPose> FinalClose()
    {
        var down = True.With(p => { p.HipX = -4; p.HipY = -27; p.Lean = 30; p.HeadRot = -20; p.NX = -24; p.NR = 14; p.FX = 21; p.HNX = -16; p.HNY = 24; p.HFX = 32; p.HFY = 18; p.CN = p.CF = .6; p.Flap = 22; }); var wide = True.With(p => { p.HipX = 0; p.HipY = -40; p.Lean = -4; p.HeadRot = -4; p.NX = -24; p.FX = 24; p.HNX = -60; p.HNY = -18; p.HFX = 62; p.HFY = -20; p.SN = p.SF = .6; p.CN = p.CF = 1; p.Flap = 14; }); var shut = wide.With(p => { p.HipY = -30; p.Lean = 14; p.HeadRot = 0; p.HNX = 34; p.HNY = 24; p.HFX = 40; p.HFY = 10; p.SN = p.SF = .1; p.Flap = -22; }); var spent = True.With(p => { p.HipX = -10; p.HipY = -36; p.Lean = 44; p.HeadRot = 10; p.HY = 3; p.NX = -18; p.FX = 17; p.HNX = 8; p.HNY = 31; p.HFX = 18; p.HFY = 29; p.CN = p.CF = .4; p.Wings = .4; });
        return Act(20, new[] { (0, Leap.With(p => { p.OffY = -14; p.Wings = 1; p.Lean = 20; p.Flap = 24; })), (1, down), (2, down), (4, wide), (8, wide.With(p => { p.HipY = -42; p.Lean = -8; })), (9, shut), (13, shut), (17, spent), (19, spent) }, (i, g, r) =>
        {
            if (i is 1 or 2) { Column(g, CX, i); Dust(g, CX, i - 1, 44); } if (i is >= 5 and <= 8) { int k = new[] { 9, 17, 10, 4 }[i - 5]; Glint(g, r.TipN, k); Glint(g, r.TipF, k); } if (i is 9 or 10 or 11) { int k = i - 9; foreach (int s in new[] { -1, 1 }) Arc(g, new(CX, Floor - 58), 176, 56, 0, s > 0 ? -92 : 272, s > 0 ? 78 : 102, 22 - k * 8, k > 0, k * .3); if (k < 2) { Glint(g, new(CX, Floor - 40), 30 - k * 14); Dust(g, CX, k, 90); } }
        });
    }
}
