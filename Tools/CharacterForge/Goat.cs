using ForgeCore;
using static CharacterForge.GoatLook;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum GoatFace { Shut, Roar, Down }

public sealed class GoatPose
{
    public double HipX = 0, HipY = -36, Lean = 4, HeadX = 0, HeadY = 0, HeadRot = 0;
    public double NX = -17, NY = 0, NR = 0, FX = 15, FY = 0, FR = 0;
    public double HNX = -9, HNY = 27, HFX = 13, HFY = 21, EN = 1, EF = 1;
    public double Axe = 166, Slide = 12, FarSlide = 22;
    public double Drag = 0, Lift = 0, Beard = 0, Ear = 0, Glow = .3, OffX = 0, OffY = 0;
    public bool AxeFront = false, TwoHands = false, HasAxe = true, Back = false, Flip = false, FarOpen = false, NearOpen = false, NearFree = false;
    public GoatFace Face = GoatFace.Shut;
    public Action<Fig, GoatRig> Before, After;
    public GoatPose With(Action<GoatPose> f) { var p = (GoatPose)MemberwiseClone(); p.Before = p.After = null; f(p); return p; }
    static readonly System.Reflection.FieldInfo[] D = typeof(GoatPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    public static GoatPose Mix(GoatPose a, GoatPose b, double t)
    {
        var p = (t < .5 ? a : b).With(_ => { });
        foreach (var f in D) f.SetValue(p, (double)f.GetValue(a) + ((double)f.GetValue(b) - (double)f.GetValue(a)) * t);
        return p;
    }
}

public sealed class GoatRig
{
    public const int Size = 160, Ground = 152, CX = 80;
    readonly GoatPose p; readonly Fig g = new(Size, Size);
    public Pt Hip, Neck, ShN, ShF, ElN, ElF, HaN, HaF, AxeAt, AxeHead, HornN, HornF, Mouth; public double AxeHeadDir => p.Axe;
    GoatRig(GoatPose q) => p = q;
    Pt T(double x, double y) => Hip + new Pt(x, y).Rotate(p.Lean);

    public static Fig Draw(GoatPose pose)
    {
        var r = new GoatRig(pose); r.Solve(); pose.Before?.Invoke(r.g, r); r.Paint(); r.g.ClearBelow(Ground);
        Rgba rim = pose.Glow > .85 ? CorePalette.Lava : CorePalette.Ember;
        r.g.Rim(m => m switch { Mat.Fur => Rgba.Hex("FF9A4A"), Mat.Hair => rim, Mat.Leather => Rgba.Hex("B8401C"), Mat.Cloth => Rgba.Hex("D9481C"), Mat.Metal => Steel.Hi, _ => Rgba.Clear }, -1, 0);
        r.g.Finish(Ink); pose.After?.Invoke(r.g, r);
        return pose.Flip ? r.g.Flipped() : r.g;
    }

    void Solve()
    {
        Hip = new(CX + p.OffX + p.HipX, Ground + p.OffY + p.HipY); Neck = T(9, -27); ShN = T(-13, -22); ShF = T(15, -24);
        (ElN, HaN) = Ik(ShN, ShN + new Pt(p.HNX, p.HNY), 16, 17, p.EN);
        Pt grip = p.TwoHands ? HaN + Dir(p.Axe, p.FarSlide) : ShF + new Pt(p.HFX, p.HFY);
        (ElF, HaF) = Ik(ShF, grip, 16, 17, p.EF);
        // With the strumming hand in the air the guitar stays where that hand normally rests.
        AxeAt = HaN; if (p.NearFree) { AxeAt = ShN + new Pt(16, 24); (ElF, HaF) = Ik(ShF, AxeAt + Dir(p.Axe, p.FarSlide), 16, 17, p.EF); }
        AxeHead = AxeAt + Dir(p.Axe, 45 - p.Slide); HornN = H(-24, -21); HornF = H(41, -22); Mouth = H(20, 17);
    }
    Pt HeadAt() => Neck + new Pt(p.HeadX, p.HeadY);
    double HeadTurn { get { double r = p.HeadRot + p.Lean * .3; return Math.Abs(r) < 5 ? 0 : Math.Round(r / 5) * 5; } }
    /// <summary>Point in head-stamp coordinates.</summary>
    Pt H(double x, double y) => HeadAt() + (new Pt(x, y) - new Pt(8, 15)).Rotate(HeadTurn);

    void Paint()
    {
        if (p.HasAxe && !p.AxeFront) DrawAxe();
        Arm(true); Pauldron(true);
        Leg(true); Leg(false);
        Tassets(); Torso();
        if (p.Back) { HeadParts(); }
        if (p.HasAxe && p.AxeFront && p.TwoHands) { DrawAxe(); Fist(HaF, true); }
        if (!p.Back) HeadParts();
        if (p.HasAxe && p.AxeFront && !p.TwoHands) DrawAxe();
        Arm(false); Pauldron(false);
    }

    void DrawAxe()
    {
        var s = p.Glow > .6 ? AxeHot : Axe; g.Stamp(s, AxeAt - Dir(p.Axe, p.Slide), p.Axe, Mat.Metal, Ink);
    }

    void Leg(bool far)
    {
        Ramp lr = far ? LeatherFar : Leather, fr = far ? FurFar : Fur; Pt hip = T(far ? 8 : -6, 0);
        double fx = far ? p.FX : p.NX, fy = far ? p.FY : p.NY, rot = far ? p.FR : p.NR;
        Pt foot = new(CX + p.OffX + fx, Ground + p.OffY + fy - 6); var (knee, ank) = Ik(hip, foot, 17.5, 17.5, -1); ank = ank with { Y = Math.Min(ank.Y, Ground - 6) };
        // cloven hoof
        g.Add(Mat.Metal, Ink, t =>
        {
            Pt Q(double x, double y) => ank + new Pt(x, y).Rotate(rot);
            t.Shape(new[] { Q(-6, -1), Q(5, -1), Q(10, 3), Q(11, 6), Q(-7, 6) }).Form(far ? LeatherFar : Hoof, 1, 1); t.Stroke(Ink, Q(3, 0), Q(6, 6)); t.Stroke(far ? SteelFar.Mid : Steel.Mid, Q(-6, 5), Q(10, 5));
        });
        g.Add(Mat.Leather, lr.Line, t =>
        {
            t.Ribbon(new[] { hip + new Pt(0, -2), Mix(hip, knee, .5) + new Pt(-1, 0), knee, Mix(knee, ank, .5) }, 10.5, 10, 8, 6).Form(lr, 2, 3);
            t.Stroke(far ? CorePalette.Blood : Heat(p.Glow), Mix(hip, knee, .1) + new Pt(3, 0), Mix(hip, knee, .7) + new Pt(4, 0), knee + new Pt(3, 3)); // ember seam
            t.Stroke(lr.Dark, knee + new Pt(-6, 0), knee + new Pt(1, 2));
        });
        // shaggy fetlock: flared, ragged hem
        g.Add(Mat.Fur, fr.Line, t =>
        {
            Pt a = Mix(knee, ank, .35), u = (ank - knee) * (1 / Math.Max(1, (ank - knee).Length)), n = new(-u.Y, u.X); if (n.X > 0) n *= -1; double d = p.Drag * .3;
            Pt E(double s, double k) => ank + u * k + n * s + new Pt(-d, 0);
            t.Shape(new[] { a + n * 7, E(9, -1), E(10.5, 4), E(7, 2), E(5, 5.5), E(2, 2), E(-1, 5), E(-3, 1.5), E(-7, 4), E(-8, -1), a - n * 6.5 }).Form(fr, 2, 2, 1);
            t.Stroke(fr.Dark, a + n * 3, E(4, 1)); t.Stroke(fr.Dark, a - n * 1, E(-1, 1)); t.Stroke(fr.Light, a + n * 1, E(1.5, 0));
        });
        // spiked knee cop
        g.Add(Mat.Metal, Ink, t => { Pt k = knee + new Pt(3, 0); t.Shape(new[] { k + new Pt(-5, -5), k + new Pt(2, -6), k + new Pt(9, -1), k + new Pt(3, 5), k + new Pt(-4, 5) }).Form(far ? SteelFar : Steel, 1, 2); });
    }

    void Tassets()
    {
        double d = p.Drag, l = p.Lift;
        for (int i = 3; i >= 0; i--)
        {
            double x = -14 + i * 8.2, sw = -d * (.5 + (3 - i) * .15) + (i - 1.3) * 1.2, len = 15 - (i == 3 ? 2 : 0) - l * .5; bool far = i == 3;
            g.Add(Mat.Cloth, Ink, t =>
            {
                Pt a = T(x, -2), b = T(x + 9, -2), c = new(b.X + sw + 1, b.Y + len), e = new(a.X + sw - 1.5, a.Y + len); Ramp r = far ? SteelFar : Steel;
                t.Shape(new[] { a, b, c, e }).Form(r, 1, 1);
                for (int k = 1; k <= 3; k++) t.Stroke(k == 3 ? CorePalette.Blood : Ink, Mix(a, e, k * .3), Mix(b, c, k * .3));
                t.Stroke(Blood.Light, Mix(a, b, .5), Mix(e, c, .5)); t.Free(CorePalette.Gold, e, c);
            });
        }
    }

    void Torso()
    {
        // wedge body: huge chest over a narrow belt
        g.Add(Mat.Leather, Leather.Line, t =>
        {
            t.Shape(new[] { T(-13, 2), T(-16, -8), T(-20, -20), T(-14, -29), T(0, -33), T(14, -31), T(20, -22), T(19, -10), T(16, 2) }).Form(Leather, 2, 4);
            if (p.Back) { t.Stroke(Heat(p.Glow), T(0, -30), T(1, -2)); t.Stroke(Heat(p.Glow), T(-12, -24), T(0, -16), T(13, -24)); t.Stroke(Heat(p.Glow), T(-12, -10), T(0, -5), T(13, -10)); return; }
            t.Stroke(Leather.Light, T(-10, -14), T(2, -12), T(5, -20)); t.Stroke(Leather.Dark, T(-10, -13), T(2, -11), T(17, -14));
            foreach (var (x, y) in new[] { (-9, -20), (-6, -18), (-3, -16), (0, -14.5) }) { t.Dot(T(x, y), Steel.Hi); }
            t.Stroke(Heat(p.Glow), T(7, -26), T(8, -12), T(5, -2)); t.Stroke(Heat(p.Glow), T(-10, -9), T(-3, -7), T(5, -8)); t.Stroke(Heat(p.Glow * .8), T(8, -10), T(15, -8));
        });
        // mane collar
        if (!p.Back) g.Add(Mat.Fur, Fur.Line, t => { t.Shape(new[] { T(-6, -34), T(12, -35), T(19, -28), T(17, -22), T(14, -24), T(11, -15), T(8, -22), T(4, -17), T(1, -24), T(-4, -21), T(-5, -26), T(-10, -25) }).Form(Fur, 1, 2); t.Stroke(Fur.Dark, T(2, -30), T(4, -21)); t.Stroke(Fur.Dark, T(9, -30), T(10, -19)); });
        g.Add(Mat.Leather, Ink, t => { t.Shape(new[] { T(-14, -4), T(17, -4), T(16, 1.5), T(-14, 1.5) }).Form(Blood, 1, 2); if (!p.Back) for (int i = 0; i < 4; i++) t.Dot(T(-11 + i * 4, -1.5), Steel.Hi); });
        if (p.Back) return;
        g.Add(Mat.Gold, Ink, t => { Pt b = T(9, -1); t.Shape(new[] { b + new Pt(-6, -6), b + new Pt(-3, -3), b + new Pt(3, -3), b + new Pt(6, -6), b + new Pt(5, 1), b + new Pt(1.5, 6), b + new Pt(-1.5, 6), b + new Pt(-5, 1) }).Form(FunkyLook.Gold, 1, 2); t.Dot(b + new Pt(-2, 0), Ink); t.Dot(b + new Pt(2, 0), Ink); });
    }

    void Arm(bool far)
    {
        Pt s = far ? ShF : ShN, e = far ? ElF : ElN, h = far ? HaF : HaN; Ramp fr = far ? FurFar : Fur, st = far ? SteelFar : Steel;
        g.Add(Mat.Fur, fr.Line, t => { t.Ribbon(new[] { s, Mix(s, e, .5), e }, 8, 8.5, 6.5).Form(fr, 2, 3, 1); Pt m = Mix(s, e, .55); t.Stroke(fr.Dark, m + new Pt(-2, 2), m + new Pt(2, 4)); });
        // bracer: flared iron with an ember slit and spikes on the outer side
        g.Add(Mat.Metal, Ink, t =>
        {
            Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X); double sd = far ? -1 : 1;
            foreach (double k in new[] { .25, .6 }) { Pt b = Mix(e, h, k) + n * sd * 5; t.Shape(new[] { b - u * 2.5, b + n * sd * 6 - u * 1, b + u * 2.5 }); }
            t.Ribbon(new[] { e - u * 2, Mix(e, h, .5), h - u * 2 }, 7, 7.5, 5.5).Form(st, 2, 3);
            t.Stroke(Ink, Mix(e, h, .2) - n * 7, Mix(e, h, .2) + n * 7); t.Stroke(Ink, Mix(e, h, .75) - n * 7, Mix(e, h, .75) + n * 7); t.Stroke(far ? CorePalette.Blood : Heat(p.Glow), Mix(e, h, .3), Mix(e, h, .66));
        });
        if (far ? p.FarOpen : p.NearOpen) HornsHand(h, e); else if (!(far && p.TwoHands)) Fist(h, far);
    }
    void Fist(Pt h, bool far) => g.Add(Mat.Leather, Ink, t =>
    {
        Ramp r = far ? Ramp.Of("0B1418", "1F1E27", "3F3340", "5C4C58", "7A6F80") : Ramp.Of("0B1418", "3A2F3C", "5C4C58", "8A7884", "B3A8AE");
        t.Disc(h, 5.6, 5).Form(r, 1, 2); for (int i = -1; i <= 2; i++) t.Stroke(r.Line, h + new Pt(i * 2.4, 0), h + new Pt(i * 2.4, 3));
        t.Stroke(CorePalette.Gold, h + new Pt(0, -1), h + new Pt(1, -1));
    });
    void HornsHand(Pt h, Pt e)
    {
        double a = Ang(e, h) + 90; Ramp r = Ramp.Of("0B1418", "3A2F3C", "5C4C58", "8A7884", "B3A8AE");
        g.Add(Mat.Leather, Ink, t => { Pt Q(double x, double y) => h + new Pt(x, y).Rotate(a); t.Shape(new[] { Q(-4.5, 4), Q(-5.5, -9), Q(-3, -9), Q(-2, -3), Q(2, -3), Q(3, -9), Q(5.5, -9), Q(4.5, 4) }).Form(r, 1, 1); });
    }

    void Pauldron(bool far)
    {
        Pt s = far ? ShF : ShN; Ramp r = far ? SteelFar : Steel; double k = far ? .72 : .84, tilt = p.Lean + ((far ? ElF : ElN) - s).X * (far ? -.3 : .3); Pt Q(double x, double y) => s + (new Pt(far ? -x : x, y) * k).Rotate(tilt);
        g.Add(Mat.Metal, Ink, t => { foreach (var (x, y, dx, dy) in new[] { (-10.0, -5.0, -11.0, -6.0), (-3.0, -10.0, -5.0, -13.0), (-13.0, 2.0, -11.0, 1.0) }) { Pt b = Q(x, y), tip = Q(x + dx, y + dy), n = new Pt(-(tip - b).Y, (tip - b).X) * (3.6 / (tip - b).Length); t.Shape(new[] { b + n, tip, b - n }); } t.Form(far ? SteelFar : Ramp.Of("14161E", "565A6C", "8389A0", "C9D0DC", "FFF3E2"), 1, 1); });
        g.Add(Mat.Metal, Ink, t => { t.Shape(new[] { Q(-15, 5), Q(-15, 11), Q(-6, 14), Q(5, 13), Q(11, 8), Q(11, 0) }).Form(r, 1, 2); t.Stroke(far ? CorePalette.Blood : Heat(p.Glow), Q(-14, 7), Q(-6, 10), Q(4, 9), Q(10, 4)); });
        g.Add(Mat.Metal, Ink, t => { t.Shape(PixelCanvas.Smooth(new[] { Q(-15, 6), Q(-14, -5), Q(-6, -11), Q(4, -11), Q(12, -5), Q(13, 1), Q(5, 4), Q(-6, 6) })).Form(r, 3, 3, 1); t.Stroke(r.Dark, Q(-14, 1), Q(-6, 1), Q(4, 0), Q(12, -4)); t.Stroke(r.Light, Q(-13, 2), Q(-6, 2), Q(4, 1), Q(11, -2)); foreach (var (x, y) in new[] { (-9, -3), (-1, -4), (7, -5) }) t.Dot(Q(x, y), r.Hi); });
    }

    void Horn(bool far)
    {
        var path = p.Back ? (far ? new[] { H(12, 3), H(22, -2), H(31, -5), H(36, -13), H(34, -23) } : new[] { H(3, 3), H(-7, -2), H(-16, -5), H(-21, -13), H(-19, -23) })
            : far ? new[] { H(15, 3), H(23, -4), H(33, -5), H(40, -12), H(41, -22) } : new[] { H(5, 4), H(-4, -5), H(-15, -6), H(-23, -11), H(-24, -21) };
        Ramp r = far && !p.Back ? Ramp.Of("1C131A", "3A282E", "5E4644", "7E5F55", "B08F74") : GoatLook.Horn;
        g.Add(Mat.Hair, r.Line, t =>
        {
            double k = far && !p.Back ? .85 : 1; t.Ribbon(path, 6.4 * k, 6.2 * k, 5.2 * k, 3.6 * k, 1).Form(r, 2, 2, 1);
            var c = Curve(path); // ridges, wider apart toward the base
            for (int i = 2; i < c.Count - 5; i += 2) { Pt d = c[i + 1] - c[i - 1]; Pt n = new Pt(-d.Y, d.X) * (7 / Math.Max(.1, d.Length)); t.Stroke(r.Line, c[i] - n, c[i] + n); }
            for (int i = c.Count - 4; i < c.Count; i++) t.Stroke(p.Glow > .6 ? CorePalette.Lava : r.Hi, c[i], c[Math.Min(c.Count - 1, i + 1)]);
        });
    }

    void HeadParts()
    {
        Horn(true); if (!p.Back) Beard();
        bool hot = p.Glow > .6; var s = p.Back ? GoatLook.Back : p.Face switch { GoatFace.Roar => hot ? RoarHot : Roar, GoatFace.Down => Down, _ => hot ? HeadHot : Head };
        g.Stamp(s, HeadAt() + (p.Back ? new Pt(2, 0) : default), HeadTurn, Mat.Fur, Ink);
        // near ear: hangs back from the horn root and flicks on its own
        if (!p.Back) g.Add(Mat.Fur, Fur.Line, t => { Pt a = H(3, 5), u = Dir(152 + p.Ear + HeadTurn), n = new Pt(-u.Y, u.X); t.Shape(new[] { a - n * 2, a + u * 6 - n * 3.2, a + u * 13, a + u * 7 + n * 2.6, a + n * 2 }).Form(Fur, 1, 1); t.Stroke(Fur.Dark, a + u * 2, a + u * 9); });
        Horn(false);
        // gold ring at the horn root
        g.Add(Mat.Gold, Ink, t => { Pt a = H(1, -2), b = H(-3, 4); if (p.Back) { a = H(0, -3); b = H(-1, 4); } t.Ribbon(new[] { a, b }, 1.2, 1.2).Form(FunkyLook.Gold, 1, 0); });
    }

    void Beard()
    {
        double open = p.Face == GoatFace.Roar ? 2 : 0, b = p.Beard; Pt r0 = H(9, 17 + open), r1 = H(20, 18 + open), d = new(0, 1);
        Pt mid = Mix(r0, r1, .5); Pt V(double x, double y, double k) => mid + new Pt(x + b * k - p.Drag * .4 * k, y - Math.Abs(b) * .2 * k - p.Lift * .5 * k);
        g.Add(Mat.Fur, Fur.Line, t =>
        {
            t.Shape(new[] { r0, V(-6, 7, .4), V(-4.5, 8, .5), V(-4, 15, .8), V(-1.5, 13, .8), V(1, 22, 1.1), V(2, 14, .8), V(5, 16, .8), V(4.5, 8, .5), V(6.5, 6, .4), r1 }).Form(Fur, 1, 2);
            t.Stroke(Fur.Dark, V(-3, 2, 0), V(-2, 11, .7)); t.Stroke(Fur.Dark, V(2, 2, 0), V(1, 16, .9));
        });
        g.Add(Mat.Gold, Ink, t => { t.C.Rect((int)V(-1.5, 12, .75).X, (int)V(0, 12, .75).Y, 4, 3, CorePalette.Gold); t.Dot(V(-1.5, 12, .75), FunkyLook.Gold.Hi); });
    }
}
