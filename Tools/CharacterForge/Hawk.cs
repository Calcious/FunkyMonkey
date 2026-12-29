using ForgeCore;
using static CharacterForge.HawkLook;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum HawkFace { Shut, Cry, Off, CryOff }

/// <summary>
/// The head is placed in the world, not on the body: a hawk keeps its head locked while everything under it moves.
/// Angles: 0 right, 90 down, 180 left, 270 up.
/// </summary>
public sealed class HawkPose
{
    public double HipX = -3, HipY = -42, Lean = 5, HX = 9, HY = -77, HeadRot = 0;
    public double NX = -10, NY = 0, NR = 0, FX = 11, FY = 0, FR = 0;
    public double HNX = -7, HNY = 23, HFX = 12, HFY = 17, EN = 1, EF = 1;
    public double Sw = 128, Slide = 0, FarSlide = 12, Strum = 0;
    /// <summary>Wing: direction of the leading edge, how far the feathers fan out from it (signed), and length.</summary>
    public double NW = 112, NF = -20, NL = 1, FW = 100, FF = -22, FL = .92;
    public double Crest = 0, CrestOpen = 0, Lit = -9, Glow = .4, OffX = 0, OffY = 0, Drag = 0;
    public bool HasSword = true, SwordFront = false, TwoHands = false, Slung = false, Flip = false, HeadFlip = false, NearOpen = false, FarOpen = true, WingFront = false, FarWingFront = false, Wrapped = false;
    public HawkFace Face = HawkFace.Shut;
    public Action<Fig, HawkRig> Before, After;
    public HawkPose With(Action<HawkPose> f) { var p = (HawkPose)MemberwiseClone(); p.Before = p.After = null; f(p); return p; }
    static readonly System.Reflection.FieldInfo[] D = typeof(HawkPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    public static HawkPose Mix(HawkPose a, HawkPose b, double t)
    {
        var p = (t < .5 ? a : b).With(_ => { });
        foreach (var f in D) f.SetValue(p, (double)f.GetValue(a) + ((double)f.GetValue(b) - (double)f.GetValue(a)) * t);
        return p;
    }
}

public sealed class HawkRig
{
    public const int W = 192, H = 160, Ground = 152, CX = 96;
    readonly HawkPose p; readonly Fig g = new(W, H);
    public double StockDir => p.Sw + 180;
    public Pt Hip, Neck, Head, ShN, ShF, ElN, ElF, HaN, HaF, SwordAt, Tip, Stock, FootN, FootF, Beak, Eye;
    HawkRig(HawkPose q) => p = q;
    Pt T(double x, double y) => Hip + new Pt(x, y).Rotate(p.Lean);
    Pt O => new(CX + p.OffX, Ground + p.OffY);

    public static Fig Draw(HawkPose pose)
    {
        var r = new HawkRig(pose); r.Solve(); pose.Before?.Invoke(r.g, r); r.Paint(); r.g.ClearBelow(Ground);
        r.g.Rim(m => m switch { Mat.Cloth or Mat.Hair or Mat.Pants => Cyan, Mat.Fur => Blue.Hi, Mat.Leather => DeepCyan, Mat.Metal => White, _ => Rgba.Clear }, -1, 0);
        r.g.Finish(Ink); pose.After?.Invoke(r.g, r);
        return pose.Flip ? r.g.Flipped() : r.g;
    }
    /// <summary>The same solved points without drawing, for reports.</summary>
    public static HawkRig Measure(HawkPose pose) { var r = new HawkRig(pose); r.Solve(); return r; }

    void Solve()
    {
        Hip = O + new Pt(p.HipX, p.HipY); Neck = T(5, -28); ShN = T(-8, -23); ShF = T(11, -24);
        Head = O + new Pt(p.HX, p.HY); Pt d = Head - Neck; if (d.Length > 15) Head = Neck + d * (15 / d.Length);
        Pt anchor = ShN + new Pt(p.HNX, p.HNY); (ElN, HaN) = Ik(ShN, anchor + (p.TwoHands ? Dir(p.Sw, p.Strum) : default), 15, 15, p.EN);
        Pt hold = p.TwoHands ? HaN - Dir(p.Sw, p.Strum) : HaN; Pt grip = p.TwoHands ? hold + Dir(p.Sw, p.FarSlide) : ShF + new Pt(p.HFX, p.HFY);
        (ElF, HaF) = Ik(ShF, grip, 15, 15, p.EF); SwordAt = hold - Dir(p.Sw, p.Slide);
        Tip = SwordAt + Dir(p.Sw, HawkLook.Tip) + Dir(p.Sw + 90, 3); Stock = SwordAt + Dir(p.Sw, HawkLook.Stock);
        FootN = O + new Pt(p.NX, p.NY - 2); FootF = O + new Pt(p.FX, p.FY - 2); Beak = HP(29, 13); Eye = HP(18, 8);
    }
    double HeadTurn => Math.Abs(p.HeadRot) < 4 ? 0 : Math.Round(p.HeadRot / 4) * 4;
    /// <summary>Point in head-stamp coordinates.</summary>
    Pt HP(double x, double y) { Pt q = (new Pt(x, y) - new Pt(9, 18)).Rotate(HeadTurn); return Head + (p.HeadFlip ? new Pt(-q.X, q.Y) : q); }

    void Paint()
    {
        if (!p.FarWingFront) Wing(true);
        
        if (!p.WingFront) Wing(false);
        if (p.HasSword && p.Slung) DrawSword();
        if (p.HasSword && !p.SwordFront && !p.Slung) DrawSword();
        Arm(true); Plate(true);
        Leg(true); Leg(false); Skirt(); Torso(); HeadParts();
        if (p.Wrapped) { Arm(false); Wing(true); Wing(false); Plate(false); return; }
        if (p.FarWingFront) Wing(true);
        if (p.HasSword && p.SwordFront) { DrawSword(); if (p.TwoHands) Hand(true); }
        if (p.WingFront) Wing(false);
        Arm(false); Plate(false);
    }

    void DrawSword()
    {
        var s = p.Face is HawkFace.Off or HawkFace.CryOff ? SwordDead : p.Glow > .7 ? SwordHot : Sword;
        if (p.Slung) g.Stamp(s, T(-7, -34), 116 + p.Lean, Mat.Metal, Ink); else g.Stamp(s, SwordAt, p.Sw, Mat.Metal, Ink);
    }

    // ---- wings: straight blades, folded they hang like coat tails -------
    void Wing(bool far)
    {
        double a = far ? p.FW : p.NW, fan = far ? p.FF : p.NF, len = far ? p.FL : p.NL, open = Math.Min(1, Math.Abs(fan) / 80);
        Pt root = far ? T(3, -23) : T(-9, -22); double sg = Math.Sign(fan); Pt wrist = root + Dir(a - sg * open * 14, (8 + 20 * open) * len);
        Ramp main = far ? Dark : Blue, cov = far ? Dark : Vio;
        const int n = 8;
        for (int i = n - 1; i >= 0; i--)
        {
            double u = i / (n - 1.0), d = a + fan * Math.Pow(u, .9), l = (54 - i * 3.4 - (i == 0 ? 3 : 0)) * len * (1 - open * .06); Pt b = Mix(wrist, root, u * .85), dir = Dir(d), nn = Dir(d + 90);
            double w = 3.1 + open * 1.5; bool pink = i % 3 == 2; int k = i; double lit = 1 - Math.Min(1, Math.Abs(p.Lit - i) / 1.3);
            g.Add(Mat.Hair, main.Line, t =>
            {
                t.Shape(new[] { b - nn * w * .5, b + dir * l * .55 - nn * w, b + dir * (l * .86) - nn * w * .9, b + dir * l, b + dir * (l * .74) + nn * w, b + dir * l * .4 + nn * w * .9, b + nn * w * .5 }).Form(pink ? (far ? Vio : Rose) : main, 1, 1);
                // light runs down the shaft
                Rgba shaft = lit > .6 ? Ice : lit > .1 ? Cyan : pink ? (far ? Vio.Light : Rose.Light) : far ? DeepCyan : p.Glow > .7 ? Cyan : DeepCyan;
                t.Stroke(shaft, b + dir * l * (lit > .1 ? .3 : .55), b + dir * (l * .93)); if (lit > .6) t.Stroke(Cyan, b + dir * l * .5 + nn, b + dir * l * .9 + nn);
                t.Stroke(pink ? (far ? Rose.Dark : Rose.Hi) : far ? Dark.Hi : Cyan, b + dir * l * .9 - nn * w * .5, b + dir * (l - 1));
            });
        }
        for (int i = 5; i >= 0; i--)
        {
            double u = i / 5.0, d = a + fan * (.08 + u * .8), l = (25 - i * 1.6) * len; Pt b = Mix(wrist, root, u * .9), dir = Dir(d), nn = Dir(d + 90); double w = 2.8 + open * 1.6;
            g.Add(Mat.Hair, cov.Line, t => { t.Shape(new[] { b - nn * w * .7, b + dir * l * .7 - nn * w, b + dir * l, b + dir * l * .7 + nn * w, b + nn * w * .7 }).Form(cov, 1, 1); t.Dot(b + dir * (l - 2), far ? Vio.Light : Pink); });
        }
        // chrome spar on the leading edge with a neon tube
        g.Add(Mat.Metal, Ink, t => { Pt e = wrist + Dir(a, 13 * len); t.Ribbon(new[] { root, Mix(root, wrist, .6) + Dir(a - sg * 90, 1.5 * open), wrist, e }, 3.2, 3, 2.8, .8).Form(far ? ChromeFar : Chrome, 1, 1); t.Stroke(far ? DeepCyan : Laser(p.Glow), Mix(root, wrist, .3), wrist); });
    }

    // ---- bird legs: feathered thigh, backward ankle, chrome shin, neon claws ---
    void Leg(bool far)
    {
        Ramp th = far ? Dark : Blue, ch = far ? ChromeFar : Chrome; Pt hip = T(far ? 6 : -4, 0), foot = far ? FootF : FootN; double rot = far ? p.FR : p.NR;
        Pt Q(double x, double y) => foot + new Pt(x, y).Rotate(rot);
        var (knee, ank) = Ik(hip, Q(-5, -14), 18, 18, -1); Pt claw = Q(0, 0); Rgba glow = far ? DeepCyan : Laser(p.Glow);
        // talons: three long toes, one spur
        void Toe(Pt a, Pt b, Pt c, double w) => g.Add(Mat.Metal, Ink, t => { t.Ribbon(new[] { a, b, c }, w, w * .9, .5).Form(ch, 1, 1); t.Stroke(glow, Mix(b, c, .15), c); });
        Toe(Q(-1, -2), Q(-5, -3), Q(-9, 1.4), 1.8); Toe(Q(0, -2), Q(8, -4), Q(13, 1.4), 2.2); Toe(Q(0, -2), Q(4, -3), Q(8, 1.4), 2.2);
        g.Add(Mat.Metal, Ink, t => { t.Ribbon(new[] { ank, Mix(ank, claw, .5), claw + new Pt(0, -1) }, 3.2, 2.4, 2.6).Form(ch, 1, 1); t.Stroke(glow, Mix(ank, claw, .25), Mix(ank, claw, .75)); });
        // shin: slim armored trouser
        g.Add(Mat.Pants, Ink, t => { t.Ribbon(new[] { knee, Mix(knee, ank, .5), ank }, 5, 4.2, 3).Form(Dark, 1, 2); t.Stroke(far ? Vio.Dark : Pink, Mix(knee, ank, .15) + new Pt(1, 0), Mix(knee, ank, .85) + new Pt(1, 0)); });
        g.Add(Mat.Metal, Ink, t => t.Disc(ank, 3.4, 3.2).Form(ch, 1, 1));
        // thigh: layered feathers ending in points over the knee
        g.Add(Mat.Fur, th.Line, t =>
        {
            Pt u = (knee - hip) * (1 / Math.Max(1, (knee - hip).Length)), n = new(-u.Y, u.X); if (n.X > 0) n *= -1; Pt E(double s, double k) => knee + u * k + n * s;
            t.Shape(new[] { hip + n * 8, Mix(hip, knee, .5) + n * 8.5, E(8.5, 0), E(7, 5), E(4, 2), E(1.5, 6), E(-1.5, 2), E(-4.5, 5), E(-6.5, -2), Mix(hip, knee, .4) - n * 8, hip - n * 7 }).Form(th, 2, 2, 1);
            Pt m = Mix(hip, knee, .55); t.Stroke(th.Dark, m + n * 4, E(4, 1)); t.Stroke(th.Dark, m - n * 1, E(-1.5, 1)); t.Stroke(th.Light, m + n * 1, E(1.5, 2));
        });
    }

    void Skirt()
    {
        // short pointed coat front, split in the middle
        for (int i = 2; i >= 0; i--)
        {
            double x = -11 + i * 7.4, sw = -p.Drag * (.6 + (2 - i) * .2) + (i - 1) * 1.6, len = i == 0 ? 20 : i == 1 ? 14 : 15; int k = i;
            g.Add(Mat.Cloth, Dark.Line, t => { Pt a = T(x, -3), b = T(x + 8.6, -3); t.Shape(new[] { a, b, b + new Pt(sw + .5, len * .7), Mix(a, b, .35) + new Pt(sw * 1.2, len), a + new Pt(sw - 1, len * .72) }).Form(k == 2 ? Dark : Blue, 1, 2); t.Stroke(k == 1 ? Pink : Cyan, a + new Pt(sw - 1, len * .72), Mix(a, b, .35) + new Pt(sw * 1.2, len - 1), b + new Pt(sw + .5, len * .7)); });
        }
    }

    void Torso()
    {
        // deep keel chest on a narrow waist
        g.Add(Mat.Cloth, Blue.Line, t =>
        {
            t.Shape(new[] { T(-8, 1), T(-9, -8), T(-13, -20), T(-9, -28), T(2, -31), T(13, -28), T(16.5, -19), T(13, -9), T(9.5, 1) }).Form(Blue, 2, 3);
            t.Stroke(Blue.Dark, T(-7, -4), T(-5, -14), T(-9, -20)); t.Stroke(Blue.Light, T(-4, -4), T(-2, -13));
        });
        // white breast in the open coat, with neon lapels
        g.Add(Mat.Skin, Blue.Line, t =>
        {
            t.Shape(new[] { T(1, -31), T(12, -29), T(16, -20), T(12.5, -10), T(8, -4), T(3.5, -14) }).Form(Pale, 1, 3);
            foreach (var (x, y) in new[] { (8, -24), (11, -19), (8, -15) }) { t.Stroke(Pale.Dark, T(x - 2, y - 1), T(x, y + 1), T(x + 2, y - 1)); }
        });
        g.Add(Mat.Fx, Rgba.Clear, t => { t.Free(Cyan, T(1, -30), T(3.5, -14), T(8, -4)); t.Free(Laser(p.Glow), T(1, -29), T(3, -18)); });
        // belt: chrome, with a tiny equalizer
        g.Add(Mat.Metal, Ink, t =>
        {
            t.Shape(new[] { T(-9, -5), T(11, -5), T(10.5, 0), T(-9, 0) }).Form(Dark, 1, 1); Pt b = T(6, -2.5); t.C.Rect((int)b.X - 4, (int)b.Y - 3, 9, 6, Chrome.Mid); t.C.Rect((int)b.X - 3, (int)b.Y - 2, 7, 4, Night);
            for (int i = 0; i < 4; i++) { int h = 1 + ((int)Math.Abs(p.Lit * 3 + p.HipY * 2) + i * 5) % 3; t.C.Rect((int)b.X - 3 + i * 2, (int)b.Y + 2 - h, 1, h, i == 3 ? Pink : Cyan); }
        });
    }

    void Arm(bool far)
    {
        Pt s = far ? ShF : ShN, e = far ? ElF : ElN, h = far ? HaF : HaN; Ramp sl = far ? Dark : Blue, ch = far ? ChromeFar : Chrome;
        g.Add(Mat.Cloth, sl.Line, t => { t.Ribbon(new[] { s, Mix(s, e, .5), e }, 5.4, 5, 4.2).Form(sl, 2, 2); });
        g.Add(Mat.Metal, Ink, t =>
        {
            Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X); double sd = far ? -1 : 1;
            t.Shape(new[] { e - u * 1 + n * sd * 3, e - u * 7 + n * sd * 6.5, Mix(e, h, .5) + n * sd * 4 }); // elbow fin
            t.Ribbon(new[] { e - u, Mix(e, h, .4), h - u * 2 }, 4.4, 4.8, 3.4); t.Form(ch, 1, 2); t.Stroke(far ? DeepCyan : Laser(p.Glow), Mix(e, h, .15), Mix(e, h, .75)); t.Stroke(ch.Line, Mix(e, h, .85) - n * 5, Mix(e, h, .85) + n * 5);
        });
        if (!(far && p.TwoHands && p.SwordFront)) Hand(far);
    }
    void Hand(bool far)
    {
        Pt h = far ? HaF : HaN, e = far ? ElF : ElN; double a = Ang(e, h); bool open = far ? p.FarOpen && !p.TwoHands : p.NearOpen; Ramp r = far ? Dark : Glove; Rgba glow = far ? Cyan : Laser(p.Glow + .3);
        if (open)
        {
            foreach (var (d, l) in new[] { (-42.0, 8.0), (-10.0, 11.0), (20.0, 9.5) }) g.Add(Mat.Fx, Ink, t => { Pt b = h + Dir(a + d, 2), m = h + Dir(a + d, l * .6), c = h + Dir(a + d + 16, l); t.Ribbon(new[] { b, m, c }, 1.7, 1.4, .4).Form(Ramp.Of("0C1030", "1A8FC8", "35E6FF", "D6FBFF", "FFFFFF"), 1, 0); });
            g.Add(Mat.Leather, Ink, t => t.Disc(h, 3.8, 3.6).Form(r, 1, 1));
        }
        else g.Add(Mat.Leather, Ink, t => { t.Disc(h, 4.4, 4).Form(r, 1, 2); for (int i = 0; i < 3; i++) t.Dot(h + new Pt(-1 + i * 2, 1), glow); });
    }

    /// <summary>Knife-edged chrome shoulder, the widest the eighties allowed.</summary>
    void Plate(bool far)
    {
        Pt s = far ? ShF : ShN; Ramp r = far ? ChromeFar : Chrome; double k = far ? .8 : 1, tilt = p.Lean * .7 + Math.Clamp(((far ? ElF : ElN) - s).X * (far ? -.5 : .8), -22, 22); Pt Q(double x, double y) => s + (new Pt(far ? -x : x, y) * k).Rotate(far ? -tilt * .4 + p.Lean : tilt);
        g.Add(Mat.Metal, Ink, t => { t.Shape(new[] { Q(-9, 1), Q(-13, 6), Q(-3, 9), Q(6, 7), Q(8, 1) }).Form(far ? Dark : Vio, 1, 1); t.Stroke(far ? Vio.Mid : Pink, Q(-11, 5), Q(-3, 7), Q(6, 5)); });
        g.Add(Mat.Metal, Ink, t => { t.Shape(new[] { Q(-9, 3), Q(-18, -8), Q(-6, -8), Q(3, -7), Q(9, -1), Q(8, 3), Q(-1, 5) }).Form(r, 2, 2, 1); t.Stroke(r.Dark, Q(-13, -5), Q(-3, -1), Q(8, 1)); t.Stroke(far ? DeepCyan : Laser(p.Glow), Q(-12, -5), Q(-2, -2), Q(7, 0)); });
    }

    void HeadParts()
    {
        // neck, drawn first so the locked head may drift over it
        g.Add(Mat.Fur, Blue.Line, t => t.Ribbon(new[] { Neck + new Pt(-1, 3), Mix(Neck, Head, .6), Head + new Pt(p.HeadFlip ? -2 : 2, -4) }, 8, 7, 7).Form(Blue, 2, 2));
        // crest: straight blades swept back, they rise when he is excited
        var bl = new (double x, double y, double d, double l, bool pink)[] { (5, 14, 166, 16, true), (3.5, 10, 182, 21, false), (4, 6, 195, 24, true), (7, 3, 207, 28, false), (13, 2, 213, 26, false) };
        for (int i = 0; i < bl.Length; i++)
        {
            var (x, y, d, l, pink) = bl[i]; double dd = d + p.Crest * (.5 + i * .15) + p.CrestOpen * (6 + i * 11); Pt b0 = HP(x, y), tip = HP(x + Dir(dd, l).X, y + Dir(dd, l).Y); Pt u = (tip - b0) * (1 / (tip - b0).Length), n = new(-u.Y, u.X);
            g.Add(Mat.Hair, pink ? Rose.Line : Blue.Line, t => { t.Shape(new[] { b0 - n * 4 - u * 4, Mix(b0, tip, .35) - n * 3.4, tip, Mix(b0, tip, .35) + n * 3.4, b0 + n * 4 - u * 4 }).Form(pink ? Rose : Blue, 1, 1); if (p.CrestOpen > .6) t.Stroke(pink ? Rose.Hi : Cyan, Mix(b0, tip, .4), tip); });
        }
        bool hot = p.Glow > .7; var s = p.Face switch { HawkFace.Cry => hot ? CryHot : Cry, HawkFace.Off => HeadOff, HawkFace.CryOff => CryOff, _ => hot ? HeadHot : HawkLook.Head };
        g.Stamp(s, Head, p.HeadFlip ? -HeadTurn : HeadTurn, Mat.Fur, Ink, p.HeadFlip);
        // collar points standing in front of the neck
        g.Add(Mat.Cloth, Blue.Line, t => { t.Shape(new[] { T(-8, -24), T(-8, -40), T(1, -33), T(4, -24), T(3, -19) }).Form(Blue, 2, 2); t.Stroke(Cyan, T(-7, -39), T(1, -32), T(4, -23)); });
        g.Add(Mat.Cloth, Dark.Line, t => { t.Shape(new[] { T(12, -25), T(14, -32), T(20, -35), T(18, -23), T(14, -18) }).Form(Dark, 0, 1); t.Stroke(DeepCyan, T(13, -25), T(14, -31), T(19, -34)); });
    }
}
