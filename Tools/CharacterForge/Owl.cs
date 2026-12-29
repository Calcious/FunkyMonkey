using ForgeCore;
using static CharacterForge.OwlLook;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum OwlHand { Fist, Open, Pinch }

/// <summary>
/// Tall, narrow, slow. Angles: 0 right, 90 down, 180 left, 270 up. Feet and hips are measured from the floor point, hands from their shoulder,
/// or from the floor point where Touch lets them. Spin turns the whole owl around his hips.
/// </summary>
public sealed class OwlPose
{
    public double HipX = -1, HipY = -34, Lean = 3, HX = 0, HY = 0, HeadRot = 0, Spin = 0, OffX = 0, OffY = 0, Stretch = 1;
    public double NX = -8, NY = 0, NR = 0, FX = 7, FY = 0, FR = 0;
    public double HNX = -8, HNY = 20, HFX = 11, HFY = 18, TouchN = 0, TNX = 0, TNY = 0, TouchF = 0, TFX = 0, TFY = 0;
    public double BladeN = 128, BladeF = 42;
    /// <summary>Wings: how far they are open, then the direction of the arm of the wing, of its tip and of the feathers at the body.</summary>
    public double NO = 0, NA = 200, NB = 215, NC = 110, FO = 0, FA = 340, FB = 325, FC = 70, WL = 1;
    /// <summary>What the air does to his clothes. Fall is his weight in it: 1 on the ground, less while he floats, negative while he drops.</summary>
    public double WindX = 0, WindY = 0, Fall = 1, Flutter = .5;
    /// <summary>Ears: 0 up, 1 hanging. Fringe blows with Hair.</summary>
    public double Ears = 0, Hair = 0;
    public bool Flip = false, HeadFlip = false, HasN = true, HasF = true, Belt = false, FarFront = false, Wrap = false, BeakOpen = false, NearBehind = false, TurnN = false, TurnF = false, Through = false, HeadBehind = false, NoLegs = false;
    public OwlHand Near = OwlHand.Fist, Far = OwlHand.Fist; public OwlEye Eye = OwlEye.Sad; public OwlView View = OwlView.Side; public int Glow = 0;
    public Pt[][] Cloth; public Action<Fig, OwlRig> Before, After;
    public OwlPose With(Action<OwlPose> f) { var p = (OwlPose)MemberwiseClone(); p.Before = p.After = null; p.Cloth = null; f(p); return p; }
    static readonly System.Reflection.FieldInfo[] D = typeof(OwlPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    static readonly HashSet<string> Turns = new() { "BladeN", "BladeF", "NA", "NB", "NC", "FA", "FB", "FC" };
    public static OwlPose Mix(OwlPose a, OwlPose b, double t)
    { var p = (t < .5 ? a : b).With(_ => { }); foreach (var f in D) { double x = (double)f.GetValue(a), d = (double)f.GetValue(b) - x; if (Turns.Contains(f.Name)) d = Joints.Wrap(d, -180); f.SetValue(p, x + d * t); } return p; }
}

public sealed class OwlRig
{
    public const int W = 256, H = 176, Ground = 168, CX = 128, Quills = 8;
    readonly OwlPose p; readonly Fig g = new(W, H);
    public Pt Hip, Neck, ShN, ShF, ElN, ElF, HaN, HaF, FootN, FootF, TipN, TipF; public double EdgeN, EdgeF;
    OwlRig(OwlPose q) => p = q;
    Pt O => new(CX + p.OffX, Ground + p.OffY);
    double L => p.Lean + p.Spin;
    public Pt T(double x, double y) => Hip + new Pt(x, y * p.Stretch).Rotate(L);
    double Turn => Math.Round((p.HeadRot + p.Spin + p.Lean * .35) / 4) * 4;
    /// <summary>A point of the head drawing, wherever the head is now.</summary>
    public Pt HP(double x, double y) { Pt q = new Pt(x, y) - NeckAt; if (p.HeadFlip) q = q with { X = -q.X }; return Neck + new Pt(p.HX, p.HY).Rotate(p.Spin) + q.Rotate(Turn); }

    public static Fig Draw(OwlPose pose)
    {
        var r = new OwlRig(pose); r.Solve(); pose.Before?.Invoke(r.g, r); r.Paint(); r.g.ClearBelow(Ground);
        // moonlight from behind, violet from the front: he is black and has to live in the dark
        r.g.Rim(m => m switch { Mat.Cloth or Mat.Pants => Rgba.Hex("9C8CE0"), Mat.Hair => Rgba.Hex("B8A8F4"), Mat.Leather => Rgba.Hex("8A92B8"), Mat.Fur => Scarf.Hi, _ => Rgba.Clear }, -1, 0);
        r.g.Rim(m => m switch { Mat.Cloth or Mat.Pants or Mat.Hair or Mat.Leather => Rgba.Hex("7656C8"), _ => Rgba.Clear }, 1, 0);
        r.g.Finish(Ink); pose.After?.Invoke(r.g, r); return pose.Flip ? r.g.Flipped() : r.g;
    }
    public static OwlRig Measure(OwlPose pose) { var r = new OwlRig(pose); r.Solve(); return r; }

    void Solve()
    {
        Hip = O + new Pt(p.HipX, p.HipY); Neck = T(1.5, -21); ShN = T(-5.5, -17.5); ShF = T(7, -17.5);
        Pt a = Mix(ShN + new Pt(p.HNX, p.HNY).Rotate(p.Spin), O + new Pt(p.TNX, p.TNY), p.TouchN), b = Mix(ShF + new Pt(p.HFX, p.HFY).Rotate(p.Spin), O + new Pt(p.TFX, p.TFY), p.TouchF);
        (ElN, HaN) = Joints.Arm(ShN, a, 12.5, 12.5, L); (ElF, HaF) = Joints.Arm(ShF, b, 12.5, 12.5, L);
        EdgeN = Joints.Wrist(Ang(ElN, HaN), p.BladeN + p.Spin); EdgeF = Joints.Wrist(Ang(ElF, HaF), p.BladeF + p.Spin); TipN = HaN + Dir(EdgeN, Reach); TipF = HaF + Dir(EdgeF, Reach);
    }

    // ---- everything that hangs --------------------------------------------------------------------------------------
    public const int NearW = 0, FarW = Quills, Skirts = Quills * 2, Tails = Skirts + 4;
    static readonly double[] Span = { 41, 44, 43, 40, 37, 33, 30, 27 };
    public Hang[] Hangs()
    {
        var o = new List<Hang>(); double s = p.Spin;
        for (int side = 0; side < 2; side++) for (int k = 0; k < Quills; k++)
        {
            bool far = side == 1; double u = k / (Quills - 1.0), open = far ? p.FO : p.NO; Pt shut = far ? T(6.5 - u * 5, -16 + u * 13) : T(-8.5 + u * 5.5, -17 + u * 15), root = Joint(far, 1 - u);
            double hang = far ? 58 + u * 26 : 132 - u * 30, spread = (far ? p.FB : p.NB) + Joints.Wrap((far ? p.FC : p.NC) - (far ? p.FB : p.NB), -180) * Math.Pow(u, .85) + s, fold = (far ? 40 - u * 11 : 48 - u * 18);
            o.Add(new(Mix(shut, root, Math.Min(1, open * 1.4)), hang + p.Lean * .3 + s * (1 - p.Fall * .5) + Joints.Wrap(spread - hang - p.Lean * .3 - s * (1 - p.Fall * .5), -180) * open, (fold + (Span[k] - fold) * open) * (open > .2 ? p.WL : 1), .05 + open * open * .4, 1 - open * .6));
        }
        foreach (var (x, y, d, l) in new[] { (-5.0, 1.0, 114.0, 21.0), (-2.4, 2, 104, 18), (7.4, 1, 62, 19), (6, 2, 72, 17) }) o.Add(new(T(x, y), d + s, l, .05, 1));
        o.Add(new(T(-4, -21), 158 + s, 41, .012, .55)); o.Add(new(T(-3, -19), 140 + s, 29, .012, .6)); return o.ToArray();
    }
    /// <summary>A point on the arm of a wing: 0 at the shoulder, 1 at its tip.</summary>
    Pt Joint(bool far, double t)
    {
        Pt root = far ? T(4, -18) : T(-5, -18); double a = (far ? p.FA : p.NA) + p.Spin, b = (far ? p.FB : p.NB) + p.Spin, l = 17 * p.WL; Pt elbow = root + Dir(a, l), end = elbow + Dir(b, l * .9); return t < .5 ? Mix(root, elbow, t * 2) : Mix(elbow, end, t * 2 - 1);
    }
    Pt[] Chain(int i) => (p.Cloth ??= Hangs().Select(h => Enumerable.Range(0, OwlCloth.Links).Select(j => h.Root + Dir(h.Dir, h.Length * j / (OwlCloth.Links - 1))).ToArray()).ToArray())[i];

    void Paint()
    {
        ScarfTail(Tails, false); ScarfTail(Tails + 1, true); Wing(true); if (!p.FarFront) Arm(true); Wing(false); if (p.Belt) Sheathed(); if (p.NearBehind) Arm(false); if (p.HeadBehind) HeadPart();
        if (!p.NoLegs) { Leg(true); Leg(false); } Skirt(2); Skirt(3); Trunk(); Skirt(0); Skirt(1); Waist(); if (p.View == OwlView.Back) { Wing(true); Wing(false); if (p.Belt) Sheathed(); } if (!p.HeadBehind) HeadPart(); Collar();
        if (p.FarFront) Arm(true); if (!p.NearBehind) Arm(false); if (p.Wrap) Wrapped();
    }

    /// <summary>One long feather along a chain. Dark, with the light on its quill.</summary>
    void Plume(Pt[] c, double w, Ramp r, Rgba quill, Mat m = Mat.Cloth)
    {
        g.Add(m, r.Line, t => { t.Ribbon(c, w * .5, w * .9, w, w, w * .92, w * .7, .35).Form(r, 1, 1); t.Stroke(quill, c[2], c[3], c[4], c[5]); Pt u = c[5] - c[4]; u *= 1 / Math.Max(.1, u.Length); Pt n = new(-u.Y, u.X); t.Stroke(r.Line, c[5] + n * w * .3, c[5] + n * w - u * 2); t.Stroke(r.Line, c[4] - n * w * .3, c[4] - n * w - u * 2); });
    }
    void Wing(bool far)
    {
        double open = far ? p.FO : p.NO; int at = far ? FarW : NearW; Ramp r = far ? FeatherFar : Feather, c = far ? CoatFar : Coat; double w = 3.3 + open * 1.5;
        for (int k = 0; k < Quills; k++) Plume(Chain(at + k), w, k % 3 == 1 && !far ? Ramp.Of("0B0912", "382A5C", "5C4690", "8A6CD0", "C4B0FF") : r, far ? r.Light : k % 2 == 0 ? r.Hi : r.Light);
        // short feathers over the roots of the long ones
        for (int k = 0; k < Quills - 1; k++) { var q = Chain(at + k); var z = Chain(at + k + 1); Pt root = Mix(q[0], z[0], .5), dir = Mix(q[2], z[2], .5) - root; dir *= 1 / Math.Max(.1, dir.Length); double l = open > .3 ? 17 - k * .8 : 15 - k * .4; Pt n = new(-dir.Y, dir.X); double v = w * .95;
            g.Add(Mat.Cloth, c.Line, t => { t.Shape(new[] { root - n * v * .7, root + dir * l * .6 - n * v, root + dir * l, root + dir * l * .6 + n * v, root + n * v * .7 }).Form(c, 1, 1); t.Stroke(c.Light, root + dir * l * .35, root + dir * l * .85); }); }
        if (open > .25) g.Add(Mat.Cloth, c.Line, t => { t.Ribbon(new[] { Joint(far, 0), Joint(far, .25), Joint(far, .5), Joint(far, .75), Joint(far, 1) }, 4.2, 3.8, 3.4, 2.6, 1.2).Form(c, 1, 1, 1); for (int i = 1; i < 8; i++) t.Dot(Joint(far, i / 8.0), c.Hi); });
    }
    // Two long torn ends. They never lie still.
    void ScarfTail(int i, bool shorter)
    {
        var c = Chain(i); Ramp r = shorter ? Scarf : ScarfFar;
        g.Add(Mat.Fur, r.Line, t =>
        {
            t.Ribbon(c, 3, 3.6, 4, 4.2, 4.4, 4, 3.4); Pt u = c[^1] - c[^2]; u *= 1 / Math.Max(.1, u.Length); Pt n = new(-u.Y, u.X), e = c[^1]; foreach (var (a, b, l) in new[] { (-3.6, -1.4, 6.0), (-1, 1, 3.6), (1.2, 3.4, 7.4) }) t.Shape(new[] { e + n * a - u * 2, e + n * ((a + b) / 2) + u * l, e + n * b - u * 2 });
            t.Form(r, 1, 1, 1); for (int k = 1; k < c.Length - 1; k++) t.Stroke(r.Dark, c[k] + new Pt(0, 1), c[k + 1] + new Pt(0, 1)); foreach (int k in new[] { 4, 5 }) { Pt v = c[k + 1] - c[k]; v *= 1 / Math.Max(.1, v.Length); Pt m = new(-v.Y, v.X); t.Stroke(r.Light, c[k] - m * 4, c[k] + m * 4); }
        });
    }
    void Skirt(int i)
    {
        var c = Chain(Skirts + i); bool far = i > 1; Ramp r = far ? CoatFar : Coat;
        g.Add(Mat.Cloth, r.Line, t => { t.Ribbon(c, 4.2, 4.6, 5, 5, 4.6, 3.2, .5).Form(r, 1, 1, 1); if (!far) { t.Stroke(r.Dark, c[1], c[3], c[5]); t.Stroke(Plum, c[2] + new Pt(2, 0), c[4] + new Pt(2, 0)); } });
    }
    void Leg(bool far)
    {
        Ramp r = far ? CoatFar : Boot, b = far ? BootFar : Boot; Pt hip = T(far ? 3.5 : -2, 1); double rot = (far ? p.FR : p.NR) + p.Spin; Pt foot = O + new Pt(far ? p.FX : p.NX, far ? p.FY : p.NY); if (p.Spin != 0) foot = Hip + (foot - Hip).Rotate(p.Spin);
        Pt goal = foot + new Pt(-2, -5).Rotate(rot); var (knee, ank) = Ik(hip, goal, 15, 15, -1); foot = ank - new Pt(-2, -5).Rotate(rot); if (far) FootF = foot; else FootN = foot; Pt F(double x, double y) => foot + new Pt(x, y).Rotate(rot);
        foreach (var (x, l) in new[] { (3.0, 6.0), (1, 4.4) }) g.Add(Mat.Metal, Ink, t => t.Ribbon(new[] { F(x, -2.4), F(x + l * .6, -2.6), F(x + l, .2) }, 1.6, 1.4, .4).Form(far ? Ramp.Of("08070D", "3A3F4F", "5A6078", "8A92A6", "C4C6D6") : Claw, 1, 0));
        g.Add(Mat.Pants, r.Line, t => { t.Ribbon(new[] { hip, Mix(hip, knee, .5), knee, Mix(knee, ank, .3) }, 4.6, 4.2, 3.4, 3).Form(far ? CoatFar : Coat, 1, 2); });
        // tall boot, three straps, open at the toes
        Pt d = ank - knee; d *= 1 / Math.Max(1, d.Length); Pt n = new(-d.Y, d.X), top = Mix(knee, ank, .22);
        g.Add(Mat.Leather, Ink, t =>
        {
            t.Ribbon(new[] { top, Mix(top, ank, .5), ank }, 4, 3.3, 3).Shape(new[] { F(-5, 0), F(-5, -4), ank - n * -3, ank - n * 3, F(1, -5.4), F(4.6, -2.8), F(4.6, 0) }).Form(b, 1, 1, 1);
            foreach (double k in new[] { .3, .58, .86 }) { Pt m = Mix(top, ank, k); t.Stroke(b.Light, m - n * 5, m + n * 5); t.Dot(m - n * 1.5, far ? Slate : Moon); } t.Stroke(b.Light, F(-5, -1), F(5, -1));
        });
    }
    void Trunk()
    {
        g.Add(Mat.Cloth, Coat.Line, t =>
        {
            t.Shape(new[] { T(-3, -22), T(-8, -18.5), T(-8.4, -11), T(-6.4, -4), T(-6.6, 3), T(7.4, 3), T(6.8, -4), T(9, -11), T(8.6, -18), T(5, -22) }, true).Form(Coat, 2, 2, 1);
            if (p.View == OwlView.Back) { t.Stroke(Coat.Line, T(1, -20), T(.4, -8), T(.6, 3)); foreach (double y in new[] { -15.0, -10, -5 }) { t.Stroke(Coat.Light, T(-5, y), T(-3, y + 2)); t.Stroke(Coat.Light, T(4, y + 1), T(6, y + 3)); } return; }
            // open coat, plum shirt, lapels of short feathers
            t.Paint(new[] { T(2, -22), T(7.4, -19), T(7, -10), T(5, -4), T(2.6, -10) }, Plum); t.Paint(new[] { T(4, -19), T(6.4, -18), T(6, -10), T(4.8, -7), T(3.8, -11) }, Scarf.Dark); t.Stroke(Coat.Hi, T(1.4, -20), T(2, -10), T(4.6, -3)); t.Stroke(Coat.Line, T(2.4, -20), T(3, -10), T(5.2, -4)); foreach (double y in new[] { -16.0, -12, -8 }) t.Stroke(Coat.Light, T(-1.6, y), T(1, y + 2)); foreach (double y in new[] { -14.0, -10, -6 }) t.Stroke(Coat.Line, T(-5, y), T(-3, y + 2));
        });
    }
    void Waist()
    {
        g.Add(Mat.Leather, Ink, t => { t.Ribbon(new[] { T(-7, -1), T(0, .4), T(7.6, -.6) }, 1.9, 2, 1.8).Form(Boot, 1, 1); foreach (double x in new[] { -4.5, -1.5 }) t.Dot(T(x, 0), Moon); }); if (p.View == OwlView.Back) return; g.Add(Mat.Metal, Ink, t => { t.Shape(new[] { T(2, -2), T(5.4, -2), T(5.4, 2.4), T(2, 2.4) }).Form(Silver, 1, 1); t.Dot(T(3.6, 0), Ink); });
        // chain from the heart to the belt
        Pt a = T(-3, -11), b = T(-5, 1), m = Mix(a, b, .5) + new Pt(-2 + Math.Clamp(p.WindX, -3, 3), 3); var c = Curve(new[] { a, m, b }, 6); for (int i = 0; i < c.Count; i++) g.C.Set((int)Math.Floor(c[i].X), (int)Math.Floor(c[i].Y), i % 2 == 0 ? Moon : Slate); g.Stamp(Brooch, T(-2.4, -12), Math.Round(L / 6) * 6, Mat.Metal, Rgba.Clear);
    }
    void HeadPart()
    {
        double e = p.Ears; void Tuft(bool far)
        {
            // three feathers that start as a brow between the eyes and sweep out over the skull
            double m = p.View == OwlView.Side ? 24.6 : 22, s = far ? 1 : -1, wide = far && p.View == OwlView.Side ? .86 : 1; Ramp r = far ? FeatherFar : Feather;
            foreach (var (len, up, w) in new[] { (12.0, -1.0, 2.8), (18, -7, 3.4), (24.5, -13.6, 3.6) })
            { double lim = e * (len / 24); Pt a = HP(m + s * 1.6, 17.6), b = HP(m + s * 9 * wide, 12.4 + lim * 1), c = HP(m + s * (len * .74) * wide, 12 + up * .5 + lim * 9), d = HP(m + s * (len - lim * 3) * wide, 12 + up + lim * 25); g.Add(Mat.Hair, r.Line, t => { t.Ribbon(new[] { a, b, c, d }, .8, w, w * .8, .3).Form(r, 1, 1, 1); t.Stroke(far ? Plum : r.Hi, b, c); }); }
        }
        g.Stamp(Head(p.View, p.Eye, p.BeakOpen), Neck + new Pt(p.HX, p.HY).Rotate(p.Spin), Turn, Mat.Skin, Ink, p.HeadFlip);
        Tuft(true); Tuft(false); if (p.View == OwlView.Back) return; double sx = p.View == OwlView.Side ? 0 : -3;
        // the long fringe over one eye; it hangs, whatever the head does
        double sway = p.Hair + Math.Clamp(-p.WindX * 9, -60, 60); foreach (var (x, y, a, l, w, o) in new[] { (24.0, 7.0, 32.0, 25.0, 2.8, 0.0), (28, 7.6, 42, 24, 2.6, 3), (32, 9.4, 56, 21, 2.2, 6) })
        { Pt b = HP(x + sx, y); double s = p.HeadFlip ? -1 : 1, d = p.HeadFlip ? 180 - a : a; d += Turn; Pt m = b + Dir(d + sway * .2, l * .48), q = m + Dir(d + s * 30 - sway * .7, l * .38), z = q + Dir(d + s * 52 - sway, l * .34); g.Add(Mat.Hair, OwlLook.Hair.Line, t => { t.Ribbon(new[] { b, m, q, z }, w * .8, w, w * .8, .3).Form(OwlLook.Hair, 1, 1, 1); t.Stroke(OwlLook.Hair.Light, Mix(b, m, .3), m, Mix(m, q, .7)); }); }
    }
    void Collar()
    {
        Pt d = new Pt(p.HX, p.HY) * .4; Pt C(double x, double y) => T(x, y) + d;
        g.Add(Mat.Fur, Scarf.Line, t => { t.Ribbon(new[] { C(-9, -19), C(-1, -15.6), C(9.6, -19.4) }, 3.6, 4.4, 3.2).Form(Scarf, 1, 2, 1); t.Stroke(Scarf.Dark, C(-7, -18), C(0, -14.6), C(7, -17.6)); });
        g.Add(Mat.Fur, Scarf.Line, t => { t.Ribbon(new[] { C(-8.6, -22.4), C(1, -19.6), C(10.4, -23) }, 2.8, 3.6, 2.6).Form(Scarf, 1, 1, 1); t.Stroke(Scarf.Dark, C(-5, -21), C(2, -19), C(8, -21.4)); });
    }

    void Arm(bool far)
    {
        Pt s = far ? ShF : ShN, e = far ? ElF : ElN, h = far ? HaF : HaN; bool dim = far && !p.FarFront; Ramp r = dim ? CoatFar : Sleeve; bool blade = far ? p.HasF : p.HasN; var hand = far ? p.Far : p.Near; Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X);
        if (blade) Blade(far);
        g.Add(Mat.Cloth, r.Line, t =>
        {
            t.Ribbon(new[] { s, Mix(s, e, .5), e, Mix(e, h, .5), h - u * 2 }, 4.4, 4, 3.3, 3.4, 3.8).Form(r, 1, 1, 1); foreach (double k in new[] { .35, .62 }) { Pt m = Mix(e, h, k); t.Stroke(r.Line, m - n * 4, m + n * 4); t.Dot(m - n * 1.2 + u, far ? Slate : Moon); }
        });
        // cuff feathers and a dark glove with claws
        g.Add(Mat.Cloth, r.Line, t => { Pt c = h - u * 3; foreach (double k in new[] { -3.2, 0, 3.2 }) t.Shape(new[] { c + n * (k - 1.8), c - u * 5 + n * k * 1.5, c + n * (k + 1.8) }); t.Form(dim ? FeatherFar : Feather, 1, 0); });
        Pt Q(double x, double y) => h + u * x + n * y; Ramp gl = dim ? BootFar : Ramp.Of("08070D", "2B2240", "4A3C68", "7A68A0", "B8A8E0");
        g.Add(Mat.Leather, Ink, t =>
        {
            t.Disc(Q(.8, 0), 3.2, 3); if (hand == OwlHand.Open) foreach (var (y, a) in new[] { (-2.6, -34.0), (-1, -10), (1, 10), (2.6, 34) }) t.Ribbon(new[] { Q(2, y * .6), Q(5, y * 1.5), Q(8, y * 2.1) }, 1.2, 1.1, .4); if (hand == OwlHand.Pinch) t.Ribbon(new[] { Q(2, -1.4), Q(5, -2), Q(7, -.4) }, 1.2, 1.1, .5).Ribbon(new[] { Q(1, 1.8), Q(4.6, 1.8), Q(6.8, .4) }, 1.2, 1.1, .5);
            t.Form(gl, 1, 1, 1); if (hand == OwlHand.Fist) { t.Stroke(gl.Line, Q(2, -1.4), Q(4, -1.4)); t.Stroke(gl.Line, Q(2, 1), Q(4, 1)); }
        });
    }
    void Blade(bool far)
    {
        double a = far ? EdgeF : EdgeN; bool left = Math.Cos(a * Math.PI / 180) < 0 != (far ? p.TurnF : p.TurnN); g.Stamp(p.Glow == 1 ? Lit : p.Glow == 2 ? Red : Quiet, (far ? HaF : HaN) + Dir(a, .5), left ? a - 180 : a, Mat.Metal, Ink, left);
    }
    // Both blades put away behind the hip.
    void Sheathed()
    {
        foreach (var (x, y, d) in new[] { (1.0, -3.0, 148.0), (-2, -1, 138) }) { Pt a = T(x, y), u = Dir(d + L), b = a + u * 40, m = Mix(a, b, .5) + new Pt(-u.Y, u.X) * 2; g.Add(Mat.Leather, Ink, t => { t.Ribbon(new[] { a, m, b }, 2, 2, 1.2).Form(Boot, 1, 0, 1); t.Stroke(Violet, Mix(a, b, .06), Mix(a, b, .1)); }); g.Add(Mat.Leather, Ink, t => t.Dash(Moon, Raven, 2, a - u * 9, a).Dash(Raven, Slate, 2, a - u * 9 + new Pt(0, 1), a + new Pt(0, 1))); }
    }

    /// <summary>The wings closed in front of him like two hands before a face. The open chest behind them is gone: he sees nothing.</summary>
    void Wrapped()
    {
        for (int k = 0; k < 6; k++) { double u = k / 5.0; Pt a = T(8 - u * 3, -19 + u * 4), b = T(9.5 - u * 9 , -6 + u * 5), c = T(6 - u * 12, 12 + u * 3 - (k == 5 ? 3 : 0)), m = Mix(b, c, .5) + new Pt(2.4 - u * 2, 0); Plume(new[] { a, Mix(a, b, .5) + new Pt(1.5, 0), b, Mix(b, m, .5), m, Mix(m, c, .55), c }, 4.4, k % 2 == 0 ? Feather : Ramp.Of("0B0912", "382A5C", "5C4690", "8A6CD0", "C4B0FF"), Feather.Hi); }
        for (int k = 0; k < 7; k++) { double u = k / 6.0; Pt a = T(-9 + u * 4, -19 + u * 3), b = T(-10 + u * 12, -7 + u * 3), c = T(-9 + u * 17, 16 - u * 3), m = Mix(b, c, .5) + new Pt(-2 + u, 0); Plume(new[] { a, Mix(a, b, .5) + new Pt(-1, 0), b, Mix(b, m, .5), m, Mix(m, c, .55), c }, 4.6, k % 2 == 1 ? Feather : Coat, k % 2 == 1 ? Feather.Hi : Coat.Hi); }
        g.Add(Mat.Cloth, Coat.Line, t => t.Ribbon(new[] { T(-8, -20), T(-2, -13), T(7, -13), T(11, -19) }, 3.4, 4, 3.8, 3).Form(Coat, 1, 2, 1));
    }
}
