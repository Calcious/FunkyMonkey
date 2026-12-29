using ForgeCore;
using static CharacterForge.CrowLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>How the guitar-blade is carried. Play keeps it against the body, Loose lies where it was dropped.</summary>
public enum CrowHold { Hand, Two, Play, Loose, None }

/// <summary>
/// Everything on him hangs: the head from the neck, the wings from the shoulders, the hair from the head. Angles: 0 right, 90 down, 180 left, 270 up.
/// The head is placed relative to the end of the spine, and Bow bends the neck between the two.
/// </summary>
public sealed class CrowPose
{
    public double HipX = -5, HipY = -36, Lean = 10, Hunch = 30, HX = 23, HY = -3, Bow = 12, HeadRot = 16, Jaw = 0;
    public double NX = -13, NY = 0, NR = 0, FX = 9, FY = 0, FR = 0;
    public double HNX = -8, HNY = 26, HFX = 6, HFY = 25, EN = 1, EF = 1;
    public double Sw = 146, TipUp = 0, Slide = 0, FarSlide = 24, Strum = 0, PX = 8, PY = 12;
    /// <summary>Wing: direction of the arm bone, how far it is unfolded (0 to 1), direction of the outer and of the inner feathers.</summary>
    public double NW = 118, NO = 0, NP = 97, NS = 88, FW = 74, FO = 0, FP = 84, FS = 92;
    /// <summary>Hair: where it hangs to, how wild it stands, and a small sway.</summary>
    public double HA = 90, Wild = 0, Sway = 0, Drag = 0, OffX = 0, OffY = 0, KneeN = -1, KneeF = -1;
    public bool Flip = false, SwordFront = true, NearOpen = false, FarOpen = false, WingFront = true, FarWingFront = false, Sit = false, Back = false, FarHead = false, Scrape = true;
    public CrowHold Hold = CrowHold.Hand; public CrowEye Eye = CrowEye.Tired;
    public Action<Fig, CrowRig> Before, After;
    public CrowPose With(Action<CrowPose> f) { var p = (CrowPose)MemberwiseClone(); p.Before = p.After = null; f(p); return p; }
    static readonly System.Reflection.FieldInfo[] D = typeof(CrowPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    public static CrowPose Mix(CrowPose a, CrowPose b, double t)
    {
        var p = (t < .5 ? a : b).With(_ => { });
        foreach (var f in D) f.SetValue(p, (double)f.GetValue(a) + ((double)f.GetValue(b) - (double)f.GetValue(a)) * t);
        return p;
    }
}

public sealed class CrowRig
{
    public const int W = 192, H = 160, Ground = 152, CX = 96;
    readonly CrowPose p; readonly Fig g = new(W, H);
    public Pt Hip, Chest, Neck, Head, ShN, ShF, ElN, ElF, HaN, HaF, SwordAt, Tip, Butt, FootN, FootF, Beak, Eye;
    CrowRig(CrowPose q) => p = q.With(_ => { });
    Pt O => new(CX + p.OffX, Ground + p.OffY);
    Pt T(double x, double y) => Hip + new Pt(x, y).Rotate(p.Lean);
    Pt U(double x, double y) => Chest + new Pt(x, y).Rotate(p.Lean + p.Hunch);

    public static Fig Draw(CrowPose pose)
    {
        var r = new CrowRig(pose); r.Solve(); r.Paint(); r.g.ClearBelow(Ground);
        r.g.Rim(m => m switch { Mat.Cloth => Wool.Hi, Mat.Hair => Hair.Hi, Mat.Pants => Denim.Hi, Mat.Fur => Skin.Hi, Mat.Metal => Bone, Mat.Leather => Iron.Hi, Mat.Fx => Rgba.Hex("7C8A72"), _ => Rgba.Clear }, -1, 0);
        r.g.Finish(Ink); pose.Before?.Invoke(r.g, r); pose.After?.Invoke(r.g, r);
        return pose.Flip ? r.g.Flipped() : r.g;
    }
    public static CrowRig Measure(CrowPose pose) { var r = new CrowRig(pose); r.Solve(); return r; }

    void Solve()
    {
        Hip = O + new Pt(p.HipX, p.HipY); Chest = T(-1, -19); Neck = U(3, -16); ShN = U(-7, -10); ShF = U(9, -10);
        Pt d = new(p.HX, p.HY); if (d.Length > 33) d *= 33 / d.Length; Head = Neck + d;
        Pt nHand = ShN + new Pt(p.HNX, p.HNY), fHand = ShF + new Pt(p.HFX, p.HFY);
        if (p.Hold == CrowHold.Play) { SwordAt = Chest + new Pt(p.PX, p.PY); nHand = SwordAt + Dir(p.Sw, -11) + Dir(p.Sw + 90, p.Strum); fHand = SwordAt + Dir(p.Sw, p.FarSlide); }
        (ElN, HaN) = Ik(ShN, nHand, 15.5, 15.5, p.EN);
        if (p.Scrape && p.Hold is CrowHold.Hand or CrowHold.Two && p.Scrape) p.Sw = 180 - Math.Asin(Math.Clamp((Ground - 2 - p.TipUp - HaN.Y) / 64, -1, 1)) * 180 / Math.PI;
        if (p.Hold is CrowHold.Hand or CrowHold.Two) SwordAt = HaN - Dir(p.Sw, p.Slide);
        if (p.Hold == CrowHold.Two) fHand = SwordAt + Dir(p.Sw, p.FarSlide);
        if (p.Hold == CrowHold.Loose) SwordAt = O + new Pt(p.PX, p.PY);
        (ElF, HaF) = Ik(ShF, fHand, 15.5, 15.5, p.EF);
        Tip = SwordAt + Dir(p.Sw, CrowLook.Tip) + Dir(p.Sw + 90, 1.6); Butt = SwordAt + Dir(p.Sw, CrowLook.Butt);
        FootN = O + new Pt(p.NX, p.NY - 1); FootF = O + new Pt(p.FX, p.FY - 1); Beak = HP(38, 26); Eye = HP(21, 17);
    }
    double Turn => Math.Round(p.HeadRot / 4) * 4;
    /// <summary>Point in head-stamp coordinates.</summary>
    Pt HP(double x, double y) { Pt q = (new Pt(x, y) - new Pt(12, 23)).Rotate(Turn); return Head + (p.FarHead ? new Pt(-q.X, q.Y) : q); }

    void Paint()
    {
        if (p.Back) { PaintBack(); return; }
        if (!p.FarWingFront) Wing(true); if (!p.WingFront) Wing(false);
        if (!p.SwordFront) Guitar();
        FlapBack();
        if (p.Hold != CrowHold.Play && !(p.Hold == CrowHold.Two && p.SwordFront)) Arm(true);
        if (p.Sit) Crossed(); else { Leg(true); Leg(false); }
        Torso(); Waist();
        if (p.FarWingFront) Wing(true);
        RuffPart(true); NeckHead(); RuffPart(false);
        if (p.WingFront) Wing(false);
        if (p.SwordFront) Guitar();
        if (p.Hold == CrowHold.Play || p.Hold == CrowHold.Two && p.SwordFront) { Arm(true); if (p.Hold == CrowHold.Play) RuffPart(false); }
        Arm(false); Plate();
    }
    // Seen from behind: hair and two wings, nothing else to look at.
    void PaintBack()
    {
        Guitar(); if (p.Sit) Crossed(); else { Leg(true); Leg(false); }
        Torso(); Waist(); RuffPart(true); BackHead(); RuffPart(false); Wing(true); Wing(false); Plate();
    }

    void Guitar() { if (p.Hold != CrowHold.None) g.Stamp(CrowLook.Sword, SwordAt, p.Sw, Mat.Metal, Ink); }

    // ---- wings: an arm bone with long, frayed fingers. Closed they are a coat --------------
    void Wing(bool far)
    {
        double a = far ? p.FW : p.NW, o = Math.Clamp(far ? p.FO : p.NO, 0, 1), dp = far ? p.FP : p.NP, ds = far ? p.FS : p.NS; Ramp r = far ? WingFar : CrowLook.Wing, sil = far ? CrowLook.Wing : Silver;
        Pt root = far ? U(7, -9) : U(-9, -9), wrist = root + Dir(a, 8 + 27 * o), side = far ? new Pt(1, 0) : new Pt(-1, 0);
        void Feather(Pt b, double d, double l, double w, int k, bool pale)
        {
            Pt u = Dir(d), n = Dir(d + 90); double bend = (k % 3 - 1) * 1.4;
            g.Add(Mat.Fx, r.Line, t =>
            {
                Pt Q(double s, double c) => b + u * (l * s) + n * (c * w + bend * s * s * 2);
                t.Shape(new[] { Q(0, -.5), Q(.3, -.95), Q(.7, -1), Q(.86, -.62), Q(1, .1), Q(.9, .5), Q(.87, .1), Q(.8, .95), Q(.62, 1), Q(.58, .55), Q(.5, 1), Q(.25, .9), Q(0, .5) }).Form(r, 1, 1);
                if (pale) { t.Paint(new[] { Q(.1, -1), Q(.66, -1.1), Q(.72, .1), Q(.64, 1.1), Q(.1, 1) }, sil.Mid); t.Stroke(sil.Light, Q(.15, -.8), Q(.6, -.8)); t.Stroke(sil.Dark, Q(.2, .8), Q(.6, .8)); }
                t.Stroke(pale ? sil.Dark : r.Light, Q(.1, 0), Q(.92, 0));
            });
        }
        // inner feathers along the arm
        for (int i = 6; i >= 0; i--)
        {
            double u = i / 6.0; Pt b = Mix(wrist, root, .12 + u * .88) + side * ((1 - o) * (8 - i * 2.3)); double d = ds + (dp - ds) * (1 - u) * .3 * o + ((i * 5) % 7 - 3) * (1 + o * 1.4);
            Feather(b, d, (33 - i * .8 + (1 - o) * 12) - (i % 3) * 2, 3.5 + o * 1.4, i, o > .45);
        }
        // the fingers; one is missing on the near side
        for (int i = 5; i >= 0; i--)
        {
            if (!far && i == 3 && o > .5) continue;
            double u = i / 5.0, d = dp + (ds - dp) * u * (.35 + .5 * o); Pt b = wrist + side * ((1 - o) * (10 - i * 2.9)) + Dir(a, -2 * i * o);
            Feather(b, d, (42 + 5 * o - Math.Abs(i - 1.5) * 2.2) + (1 - o) * (4 - i), 3.1 + o * 1.3, i + 1, o > .45);
        }
        // small feathers over the arm, two rows of torn scallops
        for (int q = 0; q < 2; q++) for (int i = 5 - q; i >= 0; i--)
        {
            Pt b = Mix(wrist, root, (i + q * .5) / 5.0) + side * ((1 - o) * (4.5 - i * 1.6)); double d = ds + (dp - ds) * .25 * o + (i % 2 * 9 - 4); double l = (q == 0 ? 16 : 9) + i % 3;
            g.Add(Mat.Fx, r.Line, t => { Pt u = Dir(d), n = Dir(d + 90); t.Shape(new[] { b - n * 3 - u * 2, b + u * l * .7 - n * 3.2, b + u * l - n * .8, b + u * l * .82 + n * .4, b + u * l * .96 + n * 1.6, b + u * l * .6 + n * 3.2, b + n * 3 - u * 2 }).Form(r, 1, 1); t.Dot(b + u * (l - 2), r.Hi); });
        }
        if (o > .25) g.Add(Mat.Fx, r.Line, t => { t.Ribbon(new[] { root, Mix(root, wrist, .5) - Dir(ds, 2 * o), wrist, wrist + Dir(a + (dp - a) * .4, 8) }, 4.2, 3.6, 3.4, 1.4).Form(r, 1, 2); t.Stroke(r.Hi, root, wrist); });
    }

    // ---- legs: wide torn denim, bare feet --------------------------------
    void Foot(Pt at, double rot, bool far)
    {
        Ramp r = far ? ClawFar : Claw; Pt Q(double x, double y) => at + new Pt(x, y).Rotate(rot);
        void Toe(Pt a, Pt b, Pt c, double w) => g.Add(Mat.Gold, Ink, t => { t.Ribbon(new[] { a, b, c }, w, w * .95, .5).Form(r, 1, 1); t.Stroke(Ink, Mix(b, c, .55), c); });
        Toe(Q(-1, -3), Q(-5, -2.6), Q(-9, 1), 1.9); Toe(Q(0, -3), Q(8, -4), Q(14, 1), 2.4); Toe(Q(0, -3), Q(4, -2.4), Q(9, 1), 2.4);
        g.Add(Mat.Gold, Ink, t => t.Ribbon(new[] { Q(-1, -12), Q(0, -7), Q(0, -2) }, 2.5, 2.4, 3).Form(r, 1, 1));
    }
    void Leg(bool far)
    {
        Ramp r = far ? DenimFar : Denim; Pt hip = T(far ? 5 : -4, -1), foot = far ? FootF : FootN; double rot = far ? p.FR : p.NR;
        Pt Q(double x, double y) => foot + new Pt(x, y).Rotate(rot); Foot(foot, rot, far);
        var (knee, ank) = Ik(hip, Q(-1, -8), 17, 17, far ? p.KneeF : p.KneeN); Pt u = (ank - knee) * (1 / Math.Max(1, (ank - knee).Length)), n = new(-u.Y, u.X), dr = new(-p.Drag * .7, 0);
        g.Add(Mat.Pants, r.Line, t =>
        {
            t.Ribbon(new[] { hip, knee, ank - u * 2 + dr * .6 }, 7.5, 8, 9.4);
            foreach (var (s, l) in new[] { (-7.6, 5.0), (-3.4, 2.5), (.6, 5.6), (4.4, 3), (7.8, 5) }) t.Shape(new[] { ank + n * (s - 2.4) - u * 3 + dr * .6, ank + n * s + u * l + dr, ank + n * (s + 2.4) - u * 3 + dr * .6 });
            t.Form(r, 2, 3, far ? 0 : 1);
            t.Stroke(r.Dark, Mix(hip, knee, .3) - n * 3, knee - n * 3, ank - n * 4 + dr); t.Stroke(r.Dark, knee + n * 2.6, ank + n * 3 + dr); t.Stroke(r.Light, knee - n * .6, ank + dr * .7);
            foreach (double s in new[] { -7.0, -1, 5 }) t.Dot(ank + n * s + u * 1.4 + dr, Fog);
            if (!far) { t.Paint(new[] { knee + n * -5 + new Pt(0, -2), knee + n * 1 + new Pt(0, -3), knee + n * 2 + new Pt(0, 2), knee - n * 4 + new Pt(0, 3) }, Skin.Dark); t.Stroke(Bone, knee - n * 5 + new Pt(0, -1), knee + n * 2 + new Pt(0, -1)); t.Stroke(Fog, knee - n * 4 + new Pt(0, 1), knee + n * 2 + new Pt(0, 1)); }
        });
    }
    void Crossed()
    {
        double x = Hip.X, y = Hip.Y; Pt kn = new(x - 21, y + 1), kf = new(x + 25, y + 1);
        g.Add(Mat.Pants, DenimFar.Line, t => { t.Ribbon(new[] { new Pt(x + 3, y - 1), new(x + 15, y - 3), kf }, 7, 7.5, 6).Form(DenimFar, 2, 2); });
        Foot(new(x - 7, Math.Min(Ground - 1, y + 9)), 0, true);
        g.Add(Mat.Pants, DenimFar.Line, t => { t.Ribbon(new[] { kf + new Pt(1, 1), new(x + 10, y + 5), new(x - 3, y + 6) }, 6, 6, 5.5).Form(DenimFar, 1, 2); t.Stroke(DenimFar.Dark, kf, new(x + 8, y + 5)); });
        Foot(new(x + 13, Math.Min(Ground - 1, y + 9)), 0, false);
        g.Add(Mat.Pants, Denim.Line, t => { t.Ribbon(new[] { new Pt(x - 3, y - 1), new(x - 13, y - 3), kn }, 7.5, 8, 6.5).Form(Denim, 2, 2, 1); });
        g.Add(Mat.Pants, Denim.Line, t =>
        {
            t.Ribbon(new[] { kn + new Pt(-1, 1), new(x - 6, y + 4), new(x + 9, y + 4.6) }, 6.5, 6.5, 6); foreach (int i in new[] { -4, 0, 4 }) t.Shape(new[] { new Pt(x + 7, y + 3 + i), new(x + 15 - Math.Abs(i) * .4, y + 4.6 + i), new(x + 7, y + 7 + i) }); t.Form(Denim, 1, 2);
            t.Stroke(Denim.Dark, kn + new Pt(4, 3), new(x - 4, y + 5), new(x + 9, y + 5)); t.Paint(new[] { kn + new Pt(1, -3), kn + new Pt(8, -3), kn + new Pt(7, 2), kn + new Pt(1, 1) }, Skin.Dark); t.Stroke(Bone, kn + new Pt(0, -1), kn + new Pt(9, -1));
        });
    }

    void Plaid(Part t)
    {
        int ox = (int)Hip.X, oy = (int)Hip.Y;
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { if (!t.In(x, y)) continue; int i = (((x - ox) % 6) + 6) % 6, j = (((y - oy) % 6) + 6) % 6; bool v = i < 2, h = j < 2; if (v && h) t.C.Set(x, y, Red.Line); else if (v || h) t.C.Set(x, y, Red.Dark); else if (i == 4 || j == 4) t.C.Set(x, y, Red.Light); }
    }
    // the shirt tied around his hips: a flap behind, two sleeves in front
    void FlapBack()
    {
        double s = -p.Drag; double len = p.Sit ? 9 : 21;
        g.Add(Mat.Leather, Red.Line, t => { t.Shape(new[] { T(-9, -5), T(8, -5), T(6, 3) + new Pt(s * .6, len * .6), T(1, 3) + new Pt(s, len), T(-3, 3) + new Pt(s, len * .78), T(-8, 3) + new Pt(s * 1.2, len * 1.05), T(-13, 3) + new Pt(s * 1.2, len * .7) }).Form(Red, 1, 2); Plaid(t); });
    }
    void Waist()
    {
        double s = -p.Drag * .8;
        g.Add(Mat.Leather, Red.Line, t => { t.Shape(new[] { T(-10, -6), T(0, -4.5), T(10, -6), T(10.5, 0), T(0, 1.8), T(-10.5, 0) }).Form(Red, 1, 1); Plaid(t); });
        double l = p.Sit ? .55 : 1; Pt k = T(6, -2);
        foreach (var (dx, len) in new[] { (5.0, 15.0), (-2.0, 19.0) }) g.Add(Mat.Leather, Red.Line, t => { t.Ribbon(new[] { k, k + new Pt(dx * .6 + s * .4, len * .5 * l), k + new Pt(dx + s, len * l) }, 2, 2.8, 3.6).Form(Red, 1, 1); Plaid(t); });
        g.Add(Mat.Leather, Red.Line, t => t.Disc(k, 3.2, 2.8).Form(Red, 1, 1));
    }

    void Torso()
    {
        // torn undershirt with one faded stripe
        g.Add(Mat.Skin, Shirt.Line, t =>
        {
            t.Shape(new[] { T(-6, 0), T(-6, -14), U(-6, -14), U(6, -17), U(12, -10), U(12, -1), T(11, -9), T(9.5, 0) }).Form(Shirt, 1, 3);
            t.Stroke(Red.Light, U(-4, -4), U(12, -5)); t.Stroke(Red.Light, U(-4, -3), U(12, -4)); t.Paint(new[] { T(4, -10), T(9, -13), T(7, -8), T(9, -6) }, Skin.Dark); t.Stroke(Shirt.Dark, T(3, -3), T(9, -4));
        });
        // cardigan: open, stretched, hanging lower in front
        double s = -p.Drag * .6;
        g.Add(Mat.Cloth, WoolFar.Line, t => { t.Shape(new[] { U(9, -14), U(13, -9), U(14, 0), T(13, -8), T(12.5, 3) + new Pt(s, 2), T(9, 4) + new Pt(s, 2), T(9, -8), U(9, -2) }).Form(WoolFar, 0, 1); });
        g.Add(Mat.Cloth, Wool.Line, t =>
        {
            double d = p.Sit ? 2 : 8; t.Shape(new[] { U(-9, -14), U(-2, -17.5), U(4, -16.5), U(3.5, -6), T(2, -14), T(1, -4), T(2, 1) + new Pt(s, d), T(-2, 2) + new Pt(s, d - 2.5), T(-6, 2) + new Pt(s * 1.2, d), T(-11.5, 2) + new Pt(s * 1.2, d - 1), T(-11, -8), U(-14, -4), U(-13, -10) }).Form(Wool, 2, 3);
            for (int i = 0; i < 4; i++) t.Stroke(Wool.Dark, U(-10 + i * 3.4, -11 + i % 2 * 2), T(-9 + i * 3, -9), T(-9 + i * 3, 1) + new Pt(s, d - 3)); // knit
            t.Stroke(Wool.Light, U(2.6, -15), U(2.4, -6), T(.6, -13), T(0, -4), T(.6, 1) + new Pt(s, d - 1)); foreach (Pt b in new[] { U(2, -8), T(0, -9), T(0, -3) }) { t.Dot(b, Iron.Light); }
            t.Paint(new[] { T(-7, -5), T(-4, -6), T(-4.5, -3) }, Shirt.Dark); t.Dot(T(-8, 0) + new Pt(s, d - 4), Soot);
        });
        // strap of torn flannel
        g.Add(Mat.Leather, Red.Line, t => { t.Ribbon(new[] { U(-7, -16), U(4, -7), T(9, -7) }, 2, 2.2, 1.8).Form(Red, 0, 1); Plaid(t); });
    }

    void Arm(bool far)
    {
        Pt s = far ? ShF : ShN, e = far ? ElF : ElN, h = far ? HaF : HaN; Ramp r = far ? WoolFar : Wool; Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X); double droop = far ? 5 : 6;
        Hand(far, u);
        g.Add(Mat.Cloth, r.Line, t =>
        {
            t.Ribbon(new[] { s, Mix(s, e, .5), e }, 5.4, 5.2, 4.8); Pt c = h - u * 3.4;
            t.Ribbon(new[] { e, Mix(e, h, .4), c }, 4.8, 4.8, 4.6); t.Shape(new[] { Mix(e, h, .35) + new Pt(0, 1), c + u * .8, c + new Pt(-1.5 - p.Drag * .4, droop + 2), c + new Pt(-4 - p.Drag * .4, droop - 1.5), c + new Pt(-6 - p.Drag * .4, droop + 1), Mix(e, h, .3) + new Pt(-2, 4) }); t.Form(r, 2, 2);
            t.Stroke(r.Dark, c - n * 5 - u, c + n * 5 - u); t.Stroke(r.Light, c - n * 4, c + n * 2); t.Stroke(r.Dark, Mix(s, e, .5), Mix(s, e, .85)); if (!far) { t.Paint(new[] { e + new Pt(-2, -2), e + new Pt(2, -2), e + new Pt(2, 2), e + new Pt(-1, 2) }, Shirt.Mid); t.Dot(e, Shirt.Dark); }
        });
    }
    void Hand(bool far, Pt u)
    {
        Pt h = far ? HaF : HaN; bool open = far ? p.FarOpen : p.NearOpen; Ramp r = far ? ClawFar : Claw; double a = Ang(default, u);
        if (open) foreach (var (d, l) in new[] { (-46.0, 7.0), (-14.0, 9.5), (14.0, 9.5), (52.0, 6.5) }) g.Add(Mat.Gold, Ink, t => { Pt b = h + Dir(a + d, 1.5), m = h + Dir(a + d, l * .6), c = h + Dir(a + d + 10, l); t.Ribbon(new[] { b, m, c }, 1.5, 1.4, .5).Form(r, 1, 0); t.Dot(c, Ink); });
        g.Add(Mat.Gold, Ink, t => { t.Disc(h, 3.7, 3.4).Form(r, 1, 1); if (!open) { t.Dot(h + new Pt(-1, 1), r.Line); t.Dot(h + new Pt(1, 1), r.Line); } });
    }

    // Shoulder plate: three rusted slats on straw cords.
    void Plate()
    {
        double tilt = Math.Clamp(Ang(ShN, ElN) - 90, -80, 80) * .55 + (p.Lean + p.Hunch) * .15; Pt Q(double x, double y) => ShN + new Pt(x, y).Rotate(tilt);
        for (int i = 2; i >= 0; i--) { int k = i; g.Add(Mat.Leather, Ink, t => { double y = -4 + k * 4.4, w = 7.6 + k * .9; t.Shape(new[] { Q(-w, y - (k == 0 ? 1 : 0)), Q(-w * .5, y - (k == 0 ? 4.6 : 1)), Q(w * .5, y - (k == 0 ? 4.6 : 1)), Q(w, y - (k == 0 ? 1 : 0)), Q(w + .6, y + 4.6), Q(k == 1 ? 3 : 1, y + 5.6), Q(k == 1 ? 1 : -1, y + 4.6), Q(-w - .6, y + 4.8) }).Form(CrowLook.Plate, 1, 1, k == 0 ? 1 : 0); if (k < 2) { t.Stroke(Steel.Mid, Q(-5 + k * 6, y + 1), Q(-1 + k * 6, y + 1)); } t.Dot(Q(3 - k * 5, y + 2), Iron.Line); t.Dot(Q(-3, y + 3.4), Hair.Mid); t.Dot(Q(4, y + 3.4), Hair.Mid); }); }
    }

    // Pale collar of broken feathers.
    void RuffPart(bool back)
    {
        double tilt = (p.Lean + p.Hunch) * .55; Pt c = Neck + new Pt(-1, 2); Pt Q(double x, double y) => c + new Pt(x, y).Rotate(tilt);
        if (back) { g.Add(Mat.Skin, Ruff.Line, t => { t.Shape(new[] { Q(-13, 2), Q(-15, -4), Q(-9.5, -3), Q(-8, -8), Q(-3, -5), Q(1, -9), Q(4, -4.6), Q(9, -6), Q(10, 0), Q(6, 5), Q(-8, 5) }).Form(Ruff, 2, 2); }); return; }
        for (int q = 0; q < 2; q++) for (int i = 0; i < 6 - q; i++)
        {
            double x = -11.5 + i * 4.4 + q * 2, l = (q == 0 ? 11 : 7.5) - Math.Abs(x) * .22 + i % 2 * 2; g.Add(Mat.Skin, Ruff.Line, t => { t.Shape(new[] { Q(x - 3, -1.5), Q(x + 3, -1.5), Q(x + 2.6 + x * .16, l * .55), Q(x + x * .28, l), Q(x - 2.6 + x * .16, l * .6) }).Form(Ruff, 1, 1); t.Stroke(Ruff.Dark, Q(x, 1), Q(x + x * .22, l * .8)); });
        }
    }

    static readonly (double x, double y, double out_, double len, double w)[] BackHair = { (8.5, 23, 172, 15, 2.6), (7, 19, 186, 19, 3), (8, 14, 205, 23, 3.2), (11, 11, 228, 24, 3) }, FrontHair = { (12, 10.5, 240, 21, 2.7), (15, 9.5, 255, 24, 2.5), (18, 9.5, 288, 12, 2.4), (22, 11, 318, 16, 2.1), (15.5, 10, 300, 9, 2.2), (10, 11, 222, 26, 2.4) };
    void Strand((double x, double y, double out_, double len, double w) s, int i, bool face)
    {
        Pt root = HP(s.x, s.y); double o = s.out_ + Turn; if (p.FarHead) o = 180 - o; Pt outw = Dir(o);
        double hang = p.HA + p.Sway * (.6 + i % 3 * .35) + (face ? (i - 2) * -4 : (i - 1) * -3) * (p.FarHead ? -1 : 1); double w = p.Wild; Pt dir = Dir(hang), wd = Dir(o + p.Sway * 2 + (i % 2 == 0 ? 12 : -14));
        Pt d = new(dir.X * (1 - w) + wd.X * w, dir.Y * (1 - w) + wd.Y * w); d *= 1 / Math.Max(.2, d.Length); double len = s.len * (1 + w * (.05 + (i * 3 % 4) * .16)), wd2 = s.w * (1 - w * .3); Pt side = new Pt(-d.Y, d.X) * ((i % 2 == 0 ? 1 : -1) * len * (.05 + w * .12));
        Pt a = root + outw * (2.2 + 3 * w), m = a + (outw * .35 + d * .75) * (len * .45) + side, e = m + d * (len * .6) - side * .6 + new Pt(0, w * 3);
        g.Add(Mat.Hair, Hair.Line, t => { t.Ribbon(new[] { root - outw, a, m, e }, wd2 * .8, wd2 * 1.1, wd2 * .9, .5).Form(Hair, 1, 1); t.Stroke(i % 2 == 0 ? Hair.Light : Hair.Dark, a, m, Mix(m, e, .7)); });
    }
    void NeckHead()
    {
        // long bare neck with loose rings of skin
        Pt d = Head - Neck, n = new Pt(d.Y, -d.X) * (1 / Math.Max(1, d.Length)); double b = p.Bow; Pt m1 = Neck + d * .3 + n * b, m2 = Neck + d * .74 + n * (b * .72);
        g.Add(Mat.Fur, Skin.Line, t =>
        {
            var path = new[] { Neck - d * .08, m1, m2, HP(13, 22) }; t.Ribbon(path, 6, 5, 4.6, 5).Form(Skin, 2, 2);
            var c = Curve(path, 7); for (int i = 3; i < c.Count - 3; i += 3) { Pt q = c[i + 1] - c[i - 1]; q *= 1 / Math.Max(.1, q.Length); Pt k = new(-q.Y, q.X); t.Stroke(Skin.Dark, c[i] - k * 1, c[i] + k * 6); }
        });
        for (int i = 0; i < BackHair.Length; i++) Strand(BackHair[i], i, false);
        g.Stamp(CrowLook.Head(p.Eye, p.Jaw), Head, p.FarHead ? -Turn : Turn, Mat.Fur, Ink, p.FarHead);
        for (int i = 0; i < FrontHair.Length; i++) Strand(FrontHair[i], i, true);
    }
    void BackHead()
    {
        g.Add(Mat.Fur, Skin.Line, t => t.Ribbon(new[] { Neck, Mix(Neck, Head, .5), Head }, 6, 5, 5).Form(Skin, 2, 2));
        g.Add(Mat.Fur, Skin.Line, t => t.Disc(Head + new Pt(0, -5), 8.5, 8).Form(Skin, 2, 2, 1));
        for (int i = 0; i < 8; i++) { int k = i * 5 % 8; double x = -8.5 + k * 2.4; g.Add(Mat.Hair, Hair.Line, t => { Pt a = Head + new Pt(x * .5, -11), m = Head + new Pt(x * 1.05, -4), e = Head + new Pt(x * 1.25 + (k % 3 - 1) * 1.6 + p.Sway * .3, 3 + k * 7 % 5 * 3.2); t.Ribbon(new[] { a, m, e }, 1.8, 2.5, .5).Form(Hair, 1, 1); t.Stroke(k % 2 == 0 ? Hair.Light : Hair.Dark, a, m, e); }); }
    }
}
