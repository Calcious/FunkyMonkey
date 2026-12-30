using ForgeCore;
using static CharacterForge.ManPose;
using static CharacterForge.MantisLook;
using static CharacterForge.ManBase;
namespace CharacterForge;

/// <summary>His attacks. The game moves him; the clips only pose him. The last frame of every telegraph is held, so it is a picture of its own.</summary>
public static partial class MantisClips
{
    static IEnumerable<Clip> Attacks(ManSuit s)
    {
        yield return Make("telegraph_sign_here", 20, false, Warn(11, PenTell), s); yield return Make("attack_sign_here", 25, false, SignHere(), s);
        yield return Make("telegraph_fine_print", 20, false, Warn(12, PrintTell), s); yield return Make("attack_fine_print", 14, false, FinePrint(), s);
        foreach (var c in Sway(s)) yield return c;
        yield return Make("telegraph_pounce", 20, false, Warn(12, PounceTell), s); yield return Make("attack_pounce", 18, false, Pounce(), s);
        yield return Make("telegraph_exclusive_deal", 20, false, Warn(16, DealTell, (i, g, r) => { if (i > 5) Paper(g, r.HaF + new Pt(2, -8), 0); }), s); yield return Make("attack_exclusive_deal", 9, false, Deal(), s);
        yield return Make("telegraph_cover", 20, false, CoverTell(), s); yield return Make("attack_cover", 12, true, Conduct(), s); yield return Make("hook", 20, false, Hook(), s);
    }
    static IEnumerable<Clip> Sway(ManSuit s) { yield return Make("telegraph_leaf_sway", 20, false, Warn(10, SwayTell), s); yield return Make("attack_leaf_sway", 10, false, LeafSway(), s); yield return Make("leaf_strike", 20, false, LeafStrike(), s); }

    /// <summary>His language: he folds up in three frames and then nothing moves at all. The glint stands on the glasses 0.25 s before the end, always.</summary>
    static ManPose[] Warn(int n, ManPose end, Action<int, Fig, ManRig> fx = null) { int at = n - 5; return Act(n, new[] { (0, Mix(Home, end, .15)), (1, Mix(Home, end, .55)), (3, end), (n - 1, end) }, (i, g, r) => { fx?.Invoke(i, g, r); if (i >= at) Glint(g, Eyes(r) + new Pt((i - at) * 3, 0), new[] { 7, 15, 11, 6, 3 }[i - at]); }, (i, p) => { if (i >= at && i < at + 2 && p.Glasses == ManGlass.On) p.Glasses = ManGlass.Glint; if (i > 2) p.Flutter = 0; }); }

    // ---- the poses that are held -------------------------------------------------------------------------------------------------
    // Weight on the back leg, one claw drawn to the ear like a pen before the signature.
    static readonly ManPose PenTell = Stand.With(p => { p.HipX = -13; p.HipY = -45; p.Lean = -9; p.HeadRot = 6; p.HX = 2; p.NX = -17; p.FX = 13; p.HNX = -7; p.HNY = -12; p.HFX = 27; p.HFY = 3; });
    // Both claws crossed high before the face, like somebody who reads the last line twice.
    static readonly ManPose PrintTell = Stand.With(p => { p.HipY = -50; p.Lean = -2; p.HeadRot = 12; p.HY = 2; p.NX = -5; p.FX = 5; p.HNX = 23; p.HNY = -21; p.HFX = 13; p.HFY = -28; });
    // On one leg, tilted like a leaf on a twig.
    static readonly ManPose SwayTell = Stand.With(p => { p.HipX = 2; p.HipY = -51; p.Lean = 15; p.HeadRot = -14; p.HX = 1; p.NX = -1; p.FX = 13; p.FY = -20; p.FR = 40; p.HNX = 14; p.HNY = 6; p.HFX = 18; p.HFY = 2; });
    static readonly ManPose PounceTell = Crouch.With(p => { p.HipX = -13; p.HipY = -22; p.Lean = 46; p.HeadRot = -34; p.NX = -19; p.FX = 9; p.HNX = 10; p.HNY = -11; p.HFX = 17; p.HFY = -15; });
    // One hand out with the paper, one at the hip: sign now.
    static readonly ManPose DealTell = Stand.With(p => { p.Lean = -8; p.HeadRot = 4; p.NX = -11; p.FX = 11; p.HNX = -17; p.HNY = 17; p.HFX = 29; p.HFY = -13; });

    // ---- his own moves ---------------------------------------------------------------------------------------------------------------
    // 10 frames: out on 1, the tip at 192 px on 2 (20 %), it stands there to 5, folds back.
    static IEnumerable<ManPose> SignHere()
    {
        var tell = PenTell; var s = Strike; return Act(10, new[] { (0, tell.With(p => { p.HipX -= 3; p.HNX -= 3; })), (1, s.With(p => { p.HipX = -6; p.SN = .5; p.HNX = 70; p.HNY = 10; p.CN = .8; })), (2, s), (5, s.With(p => p.HipX -= 1)), (7, s.With(p => { p.SN = .2; p.CN = .5; p.HNX = 40; p.HNY = 8; p.HipX = -2; p.Lean = 20; })), (9, tell.With(p => { p.HipX = -6; p.HNX = 18; p.HNY = 2; p.Lean = 4; })) },
            (i, g, r) => { if (i is >= 1 and <= 4) { Pt a = r.ShN, b = r.TipN; double k = new[] { 1.0, 1, .5, .25 }[i - 1]; for (int j = -2; j <= 2; j++) { double y = j * 6; if (Math.Abs(j) / 2.0 <= k) Line(g, Geo.Mix(a, b, .15 + (1 - k) * .4) + new Pt(0, y), Geo.Mix(a, b, .9 - Math.Abs(j) * .13) + new Pt(0, y * .35), j == 0 ? White : Math.Abs(j) == 1 ? Champagne : DeepGold, true); } if (i < 4) Glint(g, b - new Pt(3, 0), new[] { 5, 13, 7 }[i - 1] > 6 ? 6 : 5); Streaks(g, CX - 26, Floor - 70, Floor - 8, 6, i, 50 * k); } if (i is 2 or 3) Dust(g, CX - 30, i - 2, 8); });
    }
    // 18 frames: three flicks on 1, 4 and 7, each leaves its line to the game; still; the snap that closes them all on 11 (61 %).
    static IEnumerable<ManPose> FinePrint()
    {
        var tell = PrintTell; ManPose B(Action<ManPose> f) => tell.With(p => { p.HX = 0; p.HY = 0; f(p); }); var a = B(p => { p.HipX = 2; p.HipY = -45; p.Lean = 18; p.HeadRot = -8; p.NX = -16; p.FX = 15; p.HNX = 33; p.HNY = 20; p.CN = 1; p.HFX = 10; p.HFY = -20; }); var b = B(p => { p.HipX = 0; p.HipY = -46; p.Lean = 6; p.HeadRot = 0; p.NX = -15; p.FX = 14; p.HFX = 34; p.HFY = -20; p.CF = 1; p.HNX = 8; p.HNY = 18; }); var c = B(p => { p.HipX = -4; p.HipY = -46; p.Lean = -8; p.HeadRot = 8; p.NX = -15; p.FX = 14; p.HNX = 26; p.HNY = -28; p.CN = 1; p.HFX = 18; p.HFY = 8; });
        var hold = B(p => { p.HipX = -5; p.HipY = -51; p.Lean = -6; p.HeadRot = 8; p.HNX = -20; p.HNY = 7; p.HFX = 30; p.HFY = 2; p.CN = p.CF = 1; p.NX = -9; p.FX = 9; }); var snap = B(p => { p.HipX = -5; p.HipY = -46; p.Lean = 7; p.HeadRot = 14; p.NX = -9; p.FX = 9; p.HNX = 18; p.HNY = 2; p.HFX = 24; p.HFY = -3; p.CN = p.CF = 0; });
        return Act(18, new[] { (0, tell), (1, a), (3, a), (4, b), (6, b), (7, c), (8, c), (9, hold), (10, hold), (11, snap), (14, snap), (17, Home) }, (i, g, r) =>
        {
            if (i is 1 or 2) Arc(g, r.ShN + new Pt(8, 6), 70, 66, 0, -95, 32, 13 - (i - 1) * 8, i > 1, (i - 1) * .5); if (i is 4 or 5) Arc(g, r.ShF, 70, 66, 0, 70, -40, 13 - (i - 4) * 8, i > 4, (i - 4) * .5); if (i is 7 or 8) Arc(g, r.ShN + new Pt(4, 0), 70, 70, 0, 40, -72, 13 - (i - 7) * 8, i > 7, (i - 7) * .5); if (i is 1 or 4 or 7) Glint(g, i == 4 ? r.TipF : r.TipN, 5);
            if (i is 11 or 12) { Glint(g, r.HaN + new Pt(4, -2), i == 11 ? 14 : 7); Sparks(g, r.HaN + new Pt(4, -2), 10, 16 + (i - 11) * 14, 4); }
        });
    }
    // 16 frames: two slow swings, then a hand at the tie. From frame 12 (75 %) he is open.
    static IEnumerable<ManPose> LeafSway()
    {
        for (int i = 0; i < 16; i++)
        {
            double t = i / 12.0, s = Sin(t * 2 + .12), e = i < 12 ? 0 : Ease((i - 11) / 2.0); int k = i; var sway = SwayTell.With(p => { p.HipX += s * 3; p.Lean = 2 + s * 15; p.HeadRot = -2 - s * 13; p.HX = s; p.FX = 11 + s * 3; p.FY = -20 + s * 2; p.HNX += s * 2; p.HFX += s * 2; p.HNY += Sin(t * 2 - .05) * 2; p.HFY += Sin(t * 2 - .1) * 2; p.WindX = s * 1.4; }); var tie = Stand.With(p => { p.Lean = -13; p.HeadRot = -16; p.HX = -2; p.HNX = 13; p.HNY = 4 - (k == 14 ? 3 : 0); p.HFX = -6; p.HFY = 31; p.HipX = 0; });
            var q = Mix(sway, tie, e); if (i < 12) q.After = (g, r) => { for (int j = 0; j < 4; j++) { double u = (t * 2 + j / 4.0) % 1; Pt c = new(CX - 46 + j * 30 + Math.Sin(u * 6 + j) * 8, 40 + u * 110); foreach (var (x, y) in new[] { (0, 0), (1, 0), (2, -1), (-1, 1), (0, 1), (1, -1) }) Put(g, c.X + x, c.Y + y, x > 0 ? Green : DarkGreen, true); } }; yield return q;
        }
    }
    // 10 frames, 0.5 s: he is behind you already. Contact on 4 (40 %): both claws shut like a pair of scissors.
    static IEnumerable<ManPose> LeafStrike()
    {
        var wide = Stand.With(p => { p.HipX = -6; p.HipY = -44; p.Lean = -4; p.HeadRot = 4; p.NX = -15; p.FX = 14; p.HNX = -8; p.HNY = -20; p.HFX = 30; p.HFY = -26; p.CN = 1; p.CF = 1; }); var shut = Stand.With(p => { p.HipX = 4; p.HipY = -38; p.Lean = 28; p.HeadRot = -12; p.NX = -24; p.NR = 14; p.FX = 20; p.HNX = 38; p.HNY = 14; p.HFX = 40; p.HFY = -2; p.CN = .85; p.CF = .95; });
        return Act(10, new[] { (0, wide), (1, wide), (3, wide.With(p => { p.HipX = -9; p.Lean = -10; })), (4, shut), (7, shut), (9, Home) }, (i, g, r) => { if (i < 3) { Leaves(g, r.T(0, -24), i); } if (i is 1 or 2) Glint(g, Eyes(r), 12 - i * 3); if (i is 4 or 5) { Arc(g, r.ShN + new Pt(6, 6), 72, 58, 0, -110, 26, 14 - (i - 4) * 8, i > 4, (i - 4) * .5); Arc(g, r.ShN + new Pt(6, 4), 72, 38, 0, 120, 6, 8 - (i - 4) * 4, true, (i - 4) * .5); Glint(g, r.TipN, 7 - (i - 4) * 3); } });
    }
    static void Leaves(Fig g, Pt c, int k) { for (int i = 0; i < 14; i++) { double a = i * 26 + Noise(i, 2) / 9.0, d = 12 + k * 13 + Noise(i, 6) / 14.0; Pt p = c + new Pt(Math.Cos(a) * d * .7, Math.Sin(a) * d * 1.3), u = Geo.Dir(a * 40 + i * 50); for (double t = -4; t <= 4; t += .5) { double w = Math.Sqrt(16 - t * t) * .5; for (double s = -w; s <= w; s += .5) Put(g, p.X + u.X * t - u.Y * s, p.Y + u.Y * t + u.X * s, Math.Abs(s) < .5 ? Skin.Light : s < 0 ? Green : DarkGreen); } } }

    // 20 frames, 1.11 s: gone on 3 (15 %), down on 10, both claws in the floor on 11 (55 %), they close to both sides on 16 (80 %).
    static IEnumerable<ManPose> Pounce()
    {
        var tell = PounceTell; var fall = Leap.With(p => { p.OffY = -26; p.Lean = 30; p.HeadRot = -4; p.WindY = -5; p.Fall = 0; });
        var land = Crouch.With(p => { p.HipX = -6; p.HipY = -25; p.Lean = 50; p.HeadRot = -30; p.NX = -24; p.NR = 24; p.FX = 16; p.HNX = 17; p.HNY = 22; p.HFX = 32; p.HFY = 14; p.CN = p.CF = .74; }); var open = Crouch.With(p => { p.HipX = -2; p.HipY = -32; p.Lean = 4; p.HeadRot = 0; p.NX = -18; p.FX = 18; p.HNX = -19; p.HNY = -14; p.HFX = 30; p.HFY = -17; p.CN = p.CF = .8; }); var shut = open.With(p => { p.HipY = -27; p.Lean = 10; p.HNX = -31; p.HNY = 18; p.HFX = 35; p.HFY = 18; p.CN = p.CF = 1; });
        return Act(20, new[] { (0, tell.With(p => p.HipY += 3)), (1, Leap.With(p => { p.OffY = -8; p.HipY = -50; })), (2, Leap.With(p => p.OffY = -26)), (3, null), (10, fall), (11, land), (13, land), (15, open), (16, shut), (18, shut), (19, Mix(shut, Home, .5)) }, (i, g, r) =>
        {
            if (i is >= 2 and <= 5) Column(g, CX, i - 2); if (i is 1 or 2) Dust(g, CX, i - 1, 14); if (i == 10) Column(g, CX + 4, 0); if (i is 11 or 12) { Dust(g, CX + 14, i - 11, 40); Sparks(g, new(CX + 26, Floor - 3), 12, 18 + (i - 11) * 18, 5, 190, 350); Column(g, CX + 4, i - 9); Glint(g, r.TipF, 8 - (i - 11) * 3); }
            if (i is 16 or 17) foreach (int s in new[] { -1, 1 }) { Arc(g, r.T(0, -18) + new Pt(s * 6, 0), 82, 54, 0, s > 0 ? -80 : 260, s > 0 ? 45 : 135, 13 - (i - 16) * 8, i > 16, (i - 16) * .5); } if (i == 14) Glint(g, Eyes(r), 9);
        });
    }
    // 20 frames, 2.2 s: the papers fly on 2 (10 %), the claw comes down on 9 (45 %) and on 16 (80 %).
    static IEnumerable<ManPose> Deal()
    {
        var fling = Stand.With(p => { p.HipX = 0; p.HipY = -50; p.Lean = 8; p.HeadRot = -14; p.NX = -12; p.FX = 13; p.HNX = -6; p.HNY = -34; p.HFX = 25; p.HFY = -30; p.CN = p.CF = 0; }); var wait = Stand.With(p => { p.Lean = -5; p.HeadRot = 8; p.HNX = 16; p.HNY = 3; p.HFX = 28; p.HFY = -6; }); var up = Stand.With(p => { p.HipX = -8; p.HipY = -50; p.Lean = -12; p.HeadRot = 6; p.NX = -13; p.FX = 12; p.HNX = -5; p.HNY = -33; p.CN = .5; p.HFX = 25; p.HFY = 4; }); var stab = Stand.With(p => { p.HipX = 5; p.HipY = -34; p.Lean = 42; p.HeadRot = -22; p.NX = -27; p.NR = 20; p.FX = 22; p.HNX = 38; p.HNY = 17; p.CN = .86; p.HFX = -6; p.HFY = 20; p.SN = .15; });
        return Act(20, new[] { (0, DealTell), (1, DealTell.With(p => { p.HFX = 14; p.HFY = 8; p.Lean = 6; p.HipY = -46; })), (2, fling), (4, fling), (6, wait), (7, up), (8, up), (9, stab), (11, stab), (13, wait), (14, up), (15, up), (16, stab), (18, stab), (19, Mix(stab, Home, .6)) }, (i, g, r) =>
        {
            if (i is >= 2 and <= 7) for (int k = 0; k < 7; k++) { double u = i - 2, x = (k - 3) * (10 + u * 7), y = -40 - Math.Sin(Math.Min(1, u / 4) * 1.6) * 46 + Math.Abs(k - 3) * 4 + (u > 3 ? (u - 3) * 16 : 0); Paper(g, new(CX + 10 + x, Floor - 56 + y + 20), u * .22 + k * .17, true); }
            foreach (int h in new[] { 9, 16 }) { if (i == h - 2) Glint(g, Eyes(r), 12); if (i == h || i == h + 1) { Arc(g, r.ShN + new Pt(0, 4), 74, 74, 0, -120, 46, 14 - (i - h) * 8, i > h, (i - h) * .5); Sparks(g, new(r.TipN.X, Floor - 3), 9, 10 + (i - h) * 14, 6, 190, 350); if (i == h) Glint(g, r.TipN, 7); } }
        }, (i, p) => { if (i is 7 or 14) p.Glasses = ManGlass.Glint; });
    }

    // ---- covers ------------------------------------------------------------------------------------------------------------------------
    /// <summary>Where the record floats: this far from his foot point, in px, up is negative.</summary>
    public static readonly Pt RecordAt = new(46, -112);
    static readonly ManPose Present = Stand.With(p => { p.Lean = -6; p.HeadRot = -10; p.NX = -10; p.FX = 10; p.HNX = -16; p.HNY = 19; p.HFX = 28; p.HFY = -25; });
    // 12 frames, 0.6 s: the thumb snaps on 4 (33 %), the record goes up; he does not even look long.
    static IEnumerable<ManPose> CoverTell()
    {
        var from = Home; var end = Present; var dip = from.With(p => { p.HFX = 22; p.HFY = 14; p.HeadRot += 10; p.HipY += 2; p.HNX = -16; p.HNY = 19; }); return Act(12, new[] { (0, from), (3, dip), (4, end.With(p => { p.HFY = -30; p.HFX = 24; })), (6, end), (11, end) }, (i, g, r) => { if (i is >= 4 and <= 7) { Glint(g, r.HaF + new Pt(3, -6), 11 - (i - 4) * 3); Pt a = r.HaF + new Pt(3, -8), b = new Pt(CX, Floor) + RecordAt; for (int k = 0; k < 6 - (i - 4); k++) Line(g, Geo.Mix(a, b, k * .16), Geo.Mix(a, b, k * .16 + .07), k % 2 == 0 ? GoldC : Champagne, true); } });
    }
    // One bar of four even beats, without a stick: two fingers are enough. Beats on 0, 4, 8 and 12.
    static IEnumerable<ManPose> Conduct()
    {
        var from = Home; for (int i = 0; i < 16; i++)
        {
            double t = i / 16.0, b = (i % 4) / 4.0, drop = Math.Cos(b * Math.PI * 2) * .5 + .5; (double x, double y)[] at = { (27, 6), (17, 2), (34, -4), (24, -24) }; int k = i / 4; var a = at[k]; var z = at[(k + 1) % 4]; double e = Ease(b), x = a.x + (z.x - a.x) * e, y = a.y + (z.y - a.y) * e - Math.Sin(b * Math.PI) * 9; bool hit = i % 4 == 0;
            var p = from.With(q => { q.Lean = from.Lean + Sin(t) * 2.5; q.HipY += drop * 1.4; q.HeadRot = from.HeadRot + 2 + drop * 4; q.HFX = x; q.HFY = y; q.HNX = 38 - x; q.HNY = y * .8 + 2; q.HX = Sin(t); }); p.After = (g, r) => { if (hit) { Glint(g, r.HaF + new Pt(4, -4), 6); } for (int j = 1; j < 5; j++) { double u = Math.Max(0, b - j * .07), f = Ease(u); Pt was = r.ShF + new Pt(a.x + (z.x - a.x) * f + 4, a.y + (z.y - a.y) * f - Math.Sin(u * Math.PI) * 9 - 4); Put(g, was.X, was.Y, j < 3 ? White : GoldC, true); } }; yield return p;
        }
    }
    // 18 frames, 0.9 s: still, the glint on 5 and 6 (0.33 s before the blow, like everywhere in the game), and exactly 0.6 s after the start (frame 12, 67 %) one claw from below to above.
    static IEnumerable<ManPose> Hook()
    {
        var from = Home;
        var low = Stand.With(p => { p.HipX = -11; p.HipY = -38; p.Lean = 22; p.HeadRot = -10; p.NX = -17; p.FX = 13; p.HNX = -17; p.HNY = 24; p.HFX = 25; p.HFY = -2; p.CN = 0; }); var up = Stand.With(p => { p.HipX = 8; p.HipY = -48; p.Lean = 14; p.HeadRot = -10; p.NX = -24; p.NR = 30; p.FX = 18; p.HNX = 38; p.HNY = -10; p.CN = .95; p.SN = .35; p.HFX = -8; p.HFY = 18; });
        return Act(18, new[] { (0, from), (3, low), (11, low), (12, up), (15, up.With(p => p.HNY = -14)), (17, from) }, (i, g, r) => { if (i is 5 or 6) Glint(g, Eyes(r) + new Pt((i - 5) * 3, 0), i == 5 ? 15 : 9); if (i is 12 or 13 or 14) { Arc(g, r.ShN + new Pt(2, 2), 88, 80, 0, 95, -34, 17 - (i - 12) * 6, i > 12, (i - 12) * .33); if (i == 12) Glint(g, r.TipN, 8); } }, (i, p) => { if (i is 5 or 6 && p.Glasses == ManGlass.On) p.Glasses = ManGlass.Glint; });
    }

    // ---- act 5: the sound he stole. Funky's five moves, frame for frame, without a hair out of place -----------------------------------------
    static IEnumerable<Clip> Stolen()
    {
        yield return Make("telegraph_stolen_quick_draw", 20, false, Warn(8, DrawTell), ManSuit.Vest); yield return Make("attack_stolen_quick_draw", 28, false, QuickDraw(), ManSuit.Vest); yield return Make("telegraph_stolen_rake", 20, false, Warn(8, RakeTell), ManSuit.Vest); yield return Make("attack_stolen_rake", 21, false, Rake(), ManSuit.Vest);
        yield return Make("telegraph_stolen_banana_boogie", 20, false, Warn(8, BoogieTell), ManSuit.Vest); yield return Make("attack_stolen_banana_boogie", 20, false, Boogie(), ManSuit.Vest); yield return Make("telegraph_stolen_cyclone", 20, false, Warn(8, CycloneTell), ManSuit.Vest); yield return Make("attack_stolen_cyclone", 25, false, Cyclone(), ManSuit.Vest);
        yield return Make("telegraph_stolen_execution", 20, false, Warn(10, FinalTell), ManSuit.Vest); yield return Make("attack_stolen_execution", 17, false, Execution(), ManSuit.Vest);
    }
    // Hand at the hip as if a sword were there.
    static readonly ManPose DrawTell = Stand.With(p => { p.HipX = -10; p.HipY = -28; p.Lean = 42; p.HeadRot = -20; p.NX = -31; p.NR = 18; p.FX = 12; p.HNX = -8; p.HNY = 24; p.HFX = 6; p.HFY = 26; });
    static readonly ManPose RakeTell = Stand.With(p => { p.HipX = -7; p.HipY = -47; p.Lean = -17; p.HeadRot = 10; p.NX = -10; p.FX = 15; p.FY = -17; p.FR = -14; p.HNX = -10; p.HNY = -28; p.CN = .5; p.HFX = 29; p.HFY = 3; });
    static readonly ManPose BoogieTell = Stand.With(p => { p.HipX = -7; p.HipY = -25; p.Lean = 38; p.HeadRot = -16; p.NX = -17; p.NR = 10; p.FX = 12; p.HNX = -18; p.HNY = 21; p.CN = .5; p.HFX = -3; p.HFY = 29; });
    static readonly ManPose CycloneTell = Stand.With(p => { p.HipX = -4; p.HipY = -34; p.Lean = 30; p.HeadRot = -14; p.NX = -15; p.FX = 15; p.HNX = -27; p.HNY = 10; p.CN = 1; p.HFX = 25; p.HFY = 16; });
    static readonly ManPose FinalTell = Stand.With(p => { p.HipX = -13; p.HipY = -27; p.Lean = 37; p.HeadRot = 4; p.HY = 2; p.NX = -34; p.NR = 16; p.FX = 12; p.HNX = 2; p.HNY = 24; p.HFX = 11; p.HFY = 24; });
    // 9 frames like the original; hits on 2 and 3 (22 to 47 %).
    static IEnumerable<ManPose> QuickDraw()
    {
        var cut = Stand.With(p => { p.HipX = -8; p.HipY = -36; p.Lean = 26; p.HeadRot = -14; p.NX = -36; p.NR = 24; p.FX = 18; p.HNX = 24; p.HNY = 25; p.CN = 1; p.HFX = -27; p.HFY = 8; }); return Act(9, new[] { (0, DrawTell), (1, DrawTell.With(p => { p.HipX = -13; p.HipY = -25; })), (2, cut), (5, cut), (7, Stand.With(p => { p.HNX = 27; p.HNY = 8; p.CN = .4; p.HipY = -46; })), (8, Stand) }, (i, g, r) => { if (i is 2 or 3) Arc(g, new(CX - 3, Floor - 34), 62, 17, -6, i == 2 ? 170 : 70, -6, i == 2 ? 11 : 5, false, i == 2 ? 0 : .3); });
    }
    // 10 frames; cuts on 2 (20 %) and 5 (50 %).
    static IEnumerable<ManPose> Rake()
    {
        var down = Stand.With(p => { p.HipX = -10; p.HipY = -33; p.Lean = 38; p.HeadRot = -20; p.NX = -38; p.NY = -3; p.NR = 34; p.FX = 15; p.HNX = 20; p.HNY = 24; p.CN = 1; p.HFX = -18; p.HFY = 4; }); var turn = Stand.With(p => { p.View = p.Face = ManView.Back; p.HipX = 3; p.HipY = -42; p.Lean = 4; p.NX = -10; p.FX = 14; p.HNX = -24; p.HNY = 20; p.CN = 1; p.HFX = 12; p.HFY = 24; }); var behind = Stand.With(p => { p.HipX = -3; p.HipY = -47; p.Lean = -24; p.HeadRot = 14; p.NX = -10; p.FX = 20; p.FY = -20; p.FR = -24; p.HNX = 27; p.HNY = -17; p.CN = 1; p.HFX = -5; p.HFY = -28; p.CF = 0; });
        return Act(10, new[] { (0, RakeTell), (1, RakeTell.With(p => p.Lean = -22)), (2, down), (3, down), (4, turn), (5, behind), (7, behind), (9, Stand) }, (i, g, r) => { Pt m = new(CX + 36, Floor - 32); if (i is 2 or 3) Arc(g, new(CX - 2, Floor - 44), 65, 42, 0, -125, 40, 14 - (i - 2) * 9, i > 2, (i - 2) * .5); if (i is >= 3 and <= 6) Slash(g, m + new Pt(-28, -24), m + new Pt(28, 24), new[] { 1.4, .8, 3, 1.2 }[i - 3]); if (i is 5 or 6) Slash(g, m + new Pt(-28, 24), m + new Pt(28, -24), i == 5 ? 5.5 : 2); });
    }
    static void Slash(Fig g, Pt a, Pt b, double w) { var t = new Fig(W, H); t.Cut(a, b, w, White, Champagne, GoldC); for (int y = 0; y < Floor; y++) for (int x = 2; x < W - 2; x++) if (t.C.Get(x, y).A > 0) g.C.Set(x, y, t.C.Get(x, y)); }
    // 12 frames; the chop from 4 to 6 (33 to 57 %). Where Funky rolls twice, he turns over once, exactly.
    static IEnumerable<ManPose> Boogie()
    {
        var tuck = Leap.With(p => { p.OffY = -34; p.HipX = 0; p.HipY = -32; p.Lean = 20; p.NX = -8; p.NY = -8; p.NR = 40; p.FX = 8; p.FY = -12; p.FR = 30; p.HNX = 14; p.HNY = 10; p.HFX = 20; p.HFY = 8; p.CN = p.CF = 0; }); var slam = Stand.With(p => { p.HipX = -14; p.HipY = -28; p.Lean = 42; p.HeadRot = -26; p.NX = -44; p.NR = 24; p.FX = 10; p.HNX = 18; p.HNY = 24; p.CN = .92; p.HFX = 13; p.HFY = 13; p.CF = .88; });
        return Act(12, new[] { (0, BoogieTell), (1, Leap.With(p => { p.OffY = -8; p.HNX = 4; p.HNY = -30; p.HFX = 12; p.HFY = -31; })), (2, tuck.With(p => p.Spin = 110)), (3, tuck.With(p => p.Spin = 220)), (4, Leap.With(p => { p.OffY = -12; p.Lean = 24; p.HNX = 10; p.HNY = -28; p.HFX = 16; p.HFY = -25; p.CN = p.CF = .9; })), (5, slam.With(p => { p.HipY = -32; })), (6, slam), (8, slam), (10, Stand.With(p => p.HipY = -48)), (11, Stand) }, (i, g, r) => { if (i is >= 4 and <= 6) Arc(g, new(CX - 4, Floor - 46), 61, 46, 0, i == 4 ? -200 : i == 5 ? -150 : -50, i == 4 ? -30 : 48, 17 - (i - 4) * 5, i == 6); if (i is 6 or 7) { Glint(g, new(CX + 48, Floor - 8), 9 - (i - 6) * 4); Dust(g, CX + 42, i - 6, 16); } });
    }
    // 18 frames; hits on 3, 6 and 10 (17, 36 and 56 %). Funky does this on his hat. He does it on one toe, and nothing wobbles.
    static IEnumerable<ManPose> Cyclone()
    {
        var o = new List<(int, ManPose)> { (0, CycloneTell), (1, CycloneTell.With(p => p.HipX = -6)), (2, CycloneTell.With(p => { p.HipY = -44; p.Lean = 10; })) }; var top = Stand.With(p => { p.HipX = 0; p.HipY = -53; p.Lean = 0; p.HeadRot = 0; p.NX = 0; p.NR = 26; p.FX = 7; p.FY = -24; p.FR = 40; p.CN = 1; p.CF = 1; p.WindX = -1; });
        for (int i = 0; i < 10; i++) { int k = i % 4; o.Add((3 + i, top.With(p => { p.View = p.Face = k is 1 ? ManView.Front : k is 3 ? ManView.Back : ManView.Side; p.Flip = k == 2; if (k is 1 or 3) { p.HNX = -24; p.HNY = 22; p.HFX = 24; p.HFY = 22; p.NX = -2; p.FX = 5; } else { p.HNX = -20; p.HNY = 22; p.HFX = 16; p.HFY = 22; } }))); }
        o.Add((13, Stand.With(p => { p.HipY = -40; p.Lean = 12; p.NX = -15; p.FX = 15; p.HNX = -22; p.HNY = 12; p.HFX = 34; p.HFY = 6; p.CN = p.CF = 1; }))); o.Add((15, Stand.With(p => { p.HipY = -45; p.CN = p.CF = .4; }))); o.Add((17, Stand));
        return Act(18, o.ToArray(), (i, g, r) => { if (i is >= 3 and <= 12) { double a = i * 120; Pt m = new(CX, Floor - 40); Arc(g, m, 55, 14, 0, a, a + 250, 10, true); var f = new Fig(W, H); Arc(f, m, 55, 14, 0, a, a + 250, 8); for (int y = (int)m.Y + 5; y < Floor; y++) for (int x = 2; x < W - 2; x++) if (f.C.Get(x, y).A > 0) g.C.Set(x, y, f.C.Get(x, y)); if (i is 3 or 6 or 10) { Glint(g, m + new Pt(51, 0), 5); Glint(g, m + new Pt(-51, 0), 5); } } });
    }
    // 16 frames; the cut lands on 7 (44 %).
    static IEnumerable<ManPose> Execution()
    {
        var cut = Stand.With(p => { p.HipX = 6; p.HipY = -30; p.Lean = 38; p.HeadRot = -10; p.NX = -36; p.NR = 26; p.FX = 28; p.HNX = 40; p.HNY = 20; p.CN = 1; p.HFX = -27; p.HFY = 6; }); var calm = Stand.With(p => { p.HNX = 15; p.HNY = 4; p.HFX = -4; p.HFY = 29; p.HeadRot = 10; });
        return Act(16, new[] { (0, FinalTell.With(p => { p.HipX = -10; p.HipY = -32; })), (2, FinalTell), (6, FinalTell), (7, cut), (10, cut), (13, calm), (15, Stand) }, (i, g, r) =>
        {
            if (i is 5 or 6) Glint(g, r.HaN + new Pt(3, -3), i == 5 ? 4 : 9); Pt a = new(CX - 30, Floor - 42), b = new(CX + 98, Floor - 34);
            if (i == 7) { var s = g.C.Silhouette(Ink); Array.Copy(s.Px, g.C.Px, s.Px.Length); g.Rim(_ => GoldC, -1, -1); g.Rim(_ => White, 1, 0); Slash(g, a, b, 6); } if (i == 8) { Slash(g, a, b, 2.4); Glint(g, b - new Pt(12, 0), 8); } if (i == 9) Slash(g, a + new Pt(50, 0), b, .7); if (i == 13) Glint(g, r.HaN, 5);
        });
    }
    // He takes it off without hurry, one shoulder, the other, and lets it fall. 14 frames, 1 s; on the floor at 65 %.
    static IEnumerable<ManPose> JacketOff()
    {
        var a = Stand.With(p => { p.HNX = 13; p.HNY = 8; p.HFX = 15; p.HFY = 6; p.HeadRot = 10; p.Suit = ManSuit.Jacket; }); var b = Stand.With(p => { p.Suit = ManSuit.Vest; p.HNX = -20; p.HNY = 19; p.HFX = -6; p.HFY = 28; p.Lean = 4; p.HeadRot = 6; }); var c = Stand.With(p => { p.Suit = ManSuit.Vest; p.HNX = -31; p.HNY = 2; p.HFX = 21; p.HFY = 4; p.Lean = -4; p.HeadRot = -4; }); var d = Stand.With(p => { p.Suit = ManSuit.Vest; });
        var list = Act(14, new[] { (0, a), (3, a.With(p => { p.HNX = 9; p.HFX = 19; p.Lean = -9; })), (4, b), (5, c), (7, c.With(p => p.HNX = -34)), (9, d.With(p => { p.HNX = 13; p.HNY = 9; p.HFX = 23; p.HFY = 9; })), (13, d) }, (i, g, r) => { if (i is >= 4 and <= 8) Coat(g, i < 6 ? r.HaN + new Pt(-2, 4) : new Pt(CX - 42, Floor - 74 + (i - 5) * (i - 5) * 7), i < 6 ? i * 6 : i * 14, 1); if (i >= 9) Coat(g, new(CX - 46, Floor - 9), 0, .24); if (i is 9 or 10) Dust(g, CX - 44, i - 9, 14); if (i == 11) Glint(g, Eyes(r), 9); }); for (int i = 0; i < 14; i++) list[i].Suit = i < 4 ? ManSuit.Jacket : ManSuit.Vest; return list;
    }
    static void Coat(Fig g, Pt at, double deg, double tall)
    {
        var f = new Fig(W, H); Pt Q(double x, double y) => tall < .5 ? at + new Pt(x * 1.7, y * tall) : at + new Pt(x, y).Rotate(deg); f.Add(Mat.Cloth, Suit.Line, t => { t.Shape(new[] { Q(-9, -3), Q(0, -6), Q(9, -3), Q(8, 14), Q(12, 32), Q(5, 28), Q(0, 38), Q(-5, 28), Q(-13, 33), Q(-8, 14) }).Form(Suit, 1, 2); t.Stroke(Gold.Mid, Q(-12, 32), Q(-5, 28), Q(0, 37), Q(5, 28), Q(12, 31)); t.Stroke(Gold.Mid, Q(-3, -4), Q(1, 12), Q(3, -4)); });
        foreach (int s in new[] { -1, 1 }) f.Add(Mat.Gold, Gold.Line, t => t.C.Ellipse(tall < .5 ? at + new Pt(s * 5 - 3, s * 2 - 2) : Q(s * 10, 0), 7, tall < .5 ? 2.8 : 7, (u, v) => MantisLook.Disc(u, v, 7, -125, Gold, DarkGreen))); f.Finish(Ink); for (int y = 2; y < Floor; y++) for (int x = 2; x < W - 2; x++) if (f.C.Get(x, y).A > 0) Put(g, x, y, f.C.Get(x, y), true);
    }
}
