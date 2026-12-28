using ForgeCore;
using static CharacterForge.FunkyLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>Everything that can be posed. Distances are pixels from the foot point, Y up is negative.</summary>
public sealed class FunkyPose
{
    // body
    public double HipX = -1, HipY = -22, Lean = -4, HeadX = 0, HeadY = 0, HeadRot = 0;
    // feet: ground contact position of the ankle, height above ground, and rotation of the foot
    public double NX = -9, NY = 0, NR = 0, FX = 8, FY = 0, FR = 0;
    // hands relative to their shoulder, and elbow side
    public double HNX = -4, HNY = 13, HFX = 6, HFY = 8, EN = 1, EF = 1;
    // cloth and tail: Drag pushes hems and hair backwards, Lift upwards
    public double Drag = 0, Lift = 0, Tail = 0, TailCurl = 0, TailX = 0, TailY = 0;
    // sword
    public double Sword = 0, Blade = 1; public double Saya = 20;
    public bool Drawn = false, SwordFront = true, TwoHands = false, FarHandOnHilt = true, Point = false;
    public int Face = 0; public bool Back = false, Flip = false;
    public double Roll = 0, OffX = 0, OffY = 0;
    public Action<Fig, FunkyRig> Before, After;
    public FunkyPose Clone() => (FunkyPose)MemberwiseClone();
    public FunkyPose With(Action<FunkyPose> f) { var p = Clone(); p.Before = p.After = null; f(p); return p; }

    static readonly System.Reflection.FieldInfo[] D = typeof(FunkyPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    /// <summary>In-between: numbers blend, switches come from the nearer key.</summary>
    public static FunkyPose Mix(FunkyPose a, FunkyPose b, double t)
    {
        var p = (t < .5 ? a : b).Clone(); p.Before = p.After = null;
        foreach (var f in D) f.SetValue(p, (double)f.GetValue(a) + ((double)f.GetValue(b) - (double)f.GetValue(a)) * t);
        return p;
    }
}

/// <summary>Turns a pose into joints, then paints Funky back to front.</summary>
public sealed class FunkyRig
{
    public const int Size = 96, Ground = 88;
    public Pt Hip, Neck, ShN, ShF, ElN, ElF, HaN, HaF, SwordTip; readonly FunkyPose p; readonly Fig g = new(Size, Size);

    FunkyRig(FunkyPose pose) => p = pose;
    Pt T(double x, double y) => Hip + new Pt(x, y).Rotate(p.Lean + p.Roll);
    Pt W(double x, double y) => new Pt(48 + p.OffX, Ground + p.OffY) + (p.Roll == 0 ? new Pt(x, y) : new Pt(p.HipX, p.HipY) + (new Pt(x, y) - new Pt(p.HipX, p.HipY)).Rotate(p.Roll));

    public static Fig Draw(FunkyPose pose)
    {
        var r = new FunkyRig(pose); r.Solve(); pose.Before?.Invoke(r.g, r); r.Paint(); r.g.ClearBelow(Ground);
        r.g.Rim(m => m switch { Mat.Fur => Rgba.Hex("B8286E"), Mat.Hair => Rgba.Hex("FF7DB0"), Mat.Cloth => Haori.Hi, Mat.Pants => Hakama.Hi, _ => Rgba.Clear }, -1, 0);
        r.g.Finish(Ink); pose.After?.Invoke(r.g, r);
        return pose.Flip ? r.g.Flipped() : r.g;
    }

    void Solve()
    {
        Hip = W(p.HipX, p.HipY); Neck = T(2.5, -16); ShN = T(-4.5, -11.5); ShF = T(7, -12);
        (ElN, HaN) = Ik(ShN, ShN + new Pt(p.HNX, p.HNY).Rotate(p.Roll), 8, 9, p.EN);
        if (p.TwoHands) { Pt grip = HaN - Dir(p.Sword + p.Roll, 4.5); (ElF, HaF) = Ik(ShF, grip, 8, 9, p.EF); }
        else if (p.FarHandOnHilt) (ElF, HaF) = Ik(ShF, HiltAt(4), 8, 9, p.EF);
        else (ElF, HaF) = Ik(ShF, ShF + new Pt(p.HFX, p.HFY).Rotate(p.Roll), 8, 9, p.EF);
        SwordTip = HaN + Dir(p.Sword + p.Roll, 30 * p.Blade);
    }

    void Paint()
    {
        Tail();
        if (p.Drawn && !p.SwordFront) Katana();
        if (p.Back) { Sheath(); }
        if (!p.TwoHands || !p.Drawn) Arm(ShF, ElF, HaF, HaoriFar, true); else SleeveOnly(ShF, ElF, HaF, HaoriFar, true);
        Skirt(true);
        Leg(true); if (!p.Back) Sheath(); if (p.FarHandOnHilt && !p.Drawn && !p.Back) Fist(HaF, true);
        Leg(false);
        Skirt(false); Torso();
        if (p.TwoHands && p.Drawn) Fist(HaF, true);
        Mohawk(); Head();
        if (p.Drawn && p.SwordFront) Katana();
        if (p.Point) { Pt u = (HaN - ElN) * (1 / Math.Max(1, (HaN - ElN).Length)); g.Add(Mat.Skin, Ink, t => t.Ribbon(new[] { HaN, HaN + u * 5.5 }, 1, .8).Form(Skin, 1, 0)); }
        Arm(ShN, ElN, HaN, Haori, false);
    }

    void Tail()
    {
        Pt b = T(-4, 1); double d = p.Drag, l = p.Lift, c = p.TailCurl;
        var path = new[] { b, b + new Pt(-7 - d * .3, 4 - l * .4 + p.TailY * .3).Rotate(p.Tail * .3), b + new Pt(-15 - d * .6 + p.TailX * .5, -1 - l * .6 + p.TailY * .6).Rotate(p.Tail * .6),
            b + new Pt(-18 - d * .8 + p.TailX, -11 - l * .3 + p.TailY).Rotate(p.Tail), b + new Pt(-14 - d + p.TailX - c * .4, -19 + p.TailY).Rotate(p.Tail), b + new Pt(-9 - d + p.TailX, -18 + p.TailY + c).Rotate(p.Tail) };
        for (int i = 0; i < path.Length; i++) path[i] = path[i] with { Y = Math.Min(path[i].Y, Ground - 2.2) };
        g.Add(Mat.Fur, Fur.Line, t => { t.Ribbon(path, 2.2, 2.1, 1.9, 1.8, 1.9, 1.2).Form(Fur, 1, 1); });
        var tip = Curve(path); int n = tip.Count;
        g.Add(Mat.Gold, Rgba.Clear, t => { Pt a = tip[n - 14], q = tip[n - 13]; Pt nn = new Pt(-(q - a).Y, (q - a).X); nn *= 1.6 / Math.Max(.01, nn.Length); t.Free(Gold.Mid, a - nn, a + nn); });
    }

    void Leg(bool far)
    {
        Ramp r = far ? HakamaFar : Hakama; Pt hip = T(far ? 2.5 : -2, 0);
        double fx = far ? p.FX : p.NX, fy = far ? p.FY : p.NY, fr = far ? p.FR : p.NR;
        Pt foot = W(fx, fy - 3.5); foot = foot with { Y = Math.Min(foot.Y, Ground - (far ? FootFar : Foot).Below(fr + p.Roll)) }; var (knee, ankle) = Ik(hip, foot, 10.5, 11, -1);
        Pt cuff = Mix(knee, ankle, .62), down = new(0, 1);
        // wrapped shin
        g.Add(Mat.Leather, Ink, t =>
        {
            t.Ribbon(new[] { knee, Mix(knee, ankle, .5), ankle }, 2.6, 2.4, 2).Form(far ? HaoriFar : Haori, 1, 1);
            Pt ax = ankle - knee; Pt n = new Pt(-ax.Y, ax.X) * (4 / Math.Max(1, ax.Length));
            for (double k = .7; k < 1.1; k += .24) { Pt q = Mix(knee, ankle, k); t.Stroke(far ? Obi.Dark : Obi.Mid, q - n, q + n); }
        });
        var fs = far ? FootFar : Foot; g.Stamp(fs, ankle, fr + p.Roll, Mat.Skin, Ink);
        // baggy trouser: full at the knee, gathered at the cuff, sagging behind the calf
        g.Add(far ? Mat.Leather : Mat.Pants, r.Line, t =>
        {
            Pt sag = new Pt(-1.5 - p.Drag * .25, 1.5 - p.Lift * .3);
            t.Ribbon(new[] { hip + new Pt(0, -1), Mix(hip, knee, .55) + sag * .5, knee + sag, cuff }, 5, 6.2, 6.4, 3.4);
            t.Form(r, 2, 1, 1);
            Pt k1 = knee + sag;
            t.Stroke(r.Dark, Mix(hip, knee, .25) + new Pt(1, 0), Mix(hip, knee, .8) + new Pt(2, 1), Mix(k1, cuff, .7) + new Pt(1, 0));
            t.Stroke(r.Dark, Mix(hip, k1, .6) + new Pt(-2, 0), Mix(k1, cuff, .6) + new Pt(-2, 0));
            t.Stroke(r.Dark, cuff + new Pt(-4, -1), cuff + new Pt(4, -1));
        });
        g.Add(Mat.Gold, Rgba.Clear, t => { Pt ax = ankle - knee; Pt n = new Pt(-ax.Y, ax.X) * (3 / Math.Max(1, ax.Length)); t.Free(far ? Gold.Dark : Gold.Mid, cuff - n, cuff + n); });
    }

    double SayaAng => 180 - p.Saya + p.Lean * .5 + p.Roll;
    Pt HiltAt(double d) => T(7, -2.5) + Dir(SayaAng + 180, d);
    void Sheath()
    {
        double a = SayaAng; Pt m = T(7, -2.5), tip = m + Dir(a, 33) + new Pt(0, 2), mid = Mix(m, tip, .5) + Dir(a + 90, 1);
        if (p.Back) { a = 180 + 40 + p.Roll; m = T(-6, -2); tip = m + Dir(180 - p.Saya, -20); mid = Mix(m, tip, .5); }
        tip = tip with { Y = Math.Min(tip.Y, Ground - 2) };
        g.Add(Mat.Metal, Ink, t => { t.Ribbon(new[] { m, mid, tip }, 1.6, 1.6, 1.4).Form(Saya, 1, 1); t.Free(Gold.Mid, tip, tip + Dir(a, 1)); Pt b = Mix(m, tip, .3); t.Free(Obi.Mid, b + new Pt(0, -1), b + new Pt(0, 1)); });
        if (p.Drawn || p.Back) return;
        Pt h = m + Dir(a + 180, 12);
        g.Add(Mat.Metal, Ink, t => { Pt n = Dir(a + 90, 1); t.Dash(CorePalette.Magenta, CorePalette.Cream, 2, m, h); t.Dash(Rgba.Hex("9A1258"), CorePalette.Magenta, 2, m - n, h - n); n = Dir(a + 90, 2.6); t.Free(Gold.Mid, m - n, m + n); t.Dot(h, Gold.Mid); });
    }

    void Skirt(bool far)
    {
        double d = p.Drag, l = p.Lift; Pt G(double x, double y, double k) => T(x, Math.Min(0, y)) + new Pt(-d * k, Math.Max(0, y) - l * k);
        if (far)
            g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { G(4, -3, 0), G(8.5, -3, 0), G(10.5, 2, .5), G(11, 7, 1), G(7, 5, 1) }).Form(HaoriFar, 0, 2); t.Free(Obi.Dark, G(10.5, 6.5, 1), G(7, 4.5, 1)); });
        else
            g.Add(Mat.Cloth, Haori.Line, t =>
            {
                var q = new[] { G(-7, -4, 0), G(1.5, -3, 0), G(-1, 3, .5), G(-5, 9, 1), G(-9, 11, 1.1), G(-14, 9.5, 1.25), G(-10.5, 3, .6) };
                t.Shape(q).Form(Haori, 2, 1);
                t.Stroke(Haori.Dark, G(-3, -2, 0), G(-5, 4, .5), G(-8, 10, 1.1)); t.Stroke(Haori.Dark, G(-6, 0, 0), G(-10, 7, .8));
                t.Free(Obi.Mid, q[3], q[4], q[5]); t.Free(Gold.Mid, q[3] + new Pt(0, -2), q[4] + new Pt(0, -2), q[5] + new Pt(1, -2));
            });
    }

    void Torso()
    {
        if (p.Back)
        {
            g.Add(Mat.Cloth, Haori.Line, t =>
            {
                t.Shape(new[] { T(-6, -13.5), T(0, -15), T(6, -13.5), T(7, -5), T(6, 1), T(-6, 1), T(-7, -5) }).Form(Haori, 1, 2);
                t.C.Ellipse(T(0, -8), 3, 3, Gold.Mid); t.C.Ellipse(T(0, -8), 1.7, 1.7, CorePalette.Magenta); // record crest
                t.Dot(T(0, -8), Gold.Hi);
            });
            g.Add(Mat.Cloth, Obi.Line, t => t.Shape(new[] { T(-6, -3), T(6, -3), T(6, 0), T(-6, 0) }).Form(Obi, 1, 1)); return;
        }
        g.Add(Mat.Fur, Fur.Line, t => { t.Shape(new[] { T(-3, -15), T(5, -17), T(9, -13.5), T(10, -8), T(8, 0), T(-4, 0) }).Form(Fur, 1, 2); });
        g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { T(6, -16.5), T(10, -13), T(11, -7), T(9, -1), T(7, -1), T(8.7, -8) }).Form(HaoriFar, 0, 1); });
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            t.Shape(new[] { T(-7, -13), T(-4, -16), T(0, -16.5), T(1, -12), T(2.5, -6), T(2.5, 0), T(-7, 0), T(-8, -6) }).Form(Haori, 2, 1);
            t.Free(Obi.Mid, T(0, -16), T(1.2, -11), T(2.7, -5)); t.Free(Gold.Mid, T(-1, -16), T(.2, -11), T(1.7, -5));
        });
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-6.5, -3.8), T(8.3, -3.8), T(8, 0), T(-7, 0) }).Form(Obi, 1, 1); t.Stroke(Gold.Mid, T(1, -4), T(1, 0)); t.Stroke(Gold.Mid, T(3, -4), T(3, 0)); });
        // chain and record pendant
        g.Add(Mat.Gold, Rgba.Clear, t => { t.Dash(Gold.Light, Gold.Dark, 1, T(1, -14), T(3, -10), T(5.5, -9), T(8, -12)); Pt m = T(5, -7.8); t.C.Ellipse(m, 1.6, 1.6, Gold.Mid); t.Dot(m + new Pt(-.6, -.6), Gold.Hi); });
    }

    void SleeveShape(Part t, Pt s, Pt e, Pt h, Ramp r, bool far)
    {
        Pt ax = h - e; double len = Math.Max(1, ax.Length); Pt u = ax * (1 / len), n = new Pt(-u.Y, u.X); if (n.Y < 0) n *= -1;
        Pt cuff = Mix(e, h, .55); double dr = p.Drag * .5, up = p.Lift * .5;
        Pt top = cuff - n * 3, low = cuff + n * 3.2 + new Pt(-dr, 4.5 - up), inner = e + n * 3 + new Pt(-dr * .6, 3 - up * .6);
        t.Ribbon(new[] { s, e, cuff }, 4, 4, 3.4).Shape(new[] { e - n * 3, top, low, inner }).Form(r, far ? 1 : 2, 1);
        t.Stroke(r.Dark, Mix(s, e, .5) + new Pt(1, 1), e, Mix(e, low, .6));
        t.Free(far ? Obi.Dark : Obi.Mid, top, low); if (!far) t.Free(Gold.Mid, top - u * 1.2, low - u * 1.2);
    }
    void SleeveOnly(Pt s, Pt e, Pt h, Ramp r, bool far)
    {
        Forearm(e, h, far); g.Add(Mat.Cloth, r.Line, t => SleeveShape(t, s, e, h, r, far));
    }
    void Forearm(Pt e, Pt h, bool far)
    {
        g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { e, h }, 2.2, 1.9).Form(Fur, 1, 1));
        g.Add(Mat.Gold, Rgba.Clear, t => { Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new Pt(-u.Y, u.X) * 2; Pt q = h - u * 2.2; t.Free(far ? Gold.Dark : Gold.Light, q - n, q + n); });
    }
    void Arm(Pt s, Pt e, Pt h, Ramp r, bool far) { SleeveOnly(s, e, h, r, far); Fist(h, far); }
    void Fist(Pt h, bool far) => g.Add(Mat.Skin, Ink, t => { t.Disc(h, 2.7, 2.5).Form(far ? Ramp.Of("2A2036", "4A2348", "7A4A70", "A9718F", "D49FB0") : Skin, 1, 1); t.Dot(h + new Pt(0, 1), Skin.Dark); t.Dot(h + new Pt(1, 0), Skin.Dark); });

    void Katana()
    {
        double a = p.Sword + p.Roll; Pt n = Dir(a - 90, 1), b0 = HaN + Dir(a, 3.5), b1 = HaN + Dir(a, 29 * p.Blade), mid = Mix(b0, b1, .55) - n * 1.2; Pt pommel = HaN - Dir(a, 7);
        g.Add(Mat.Metal, Ink, t =>
        {
            var c = new[] { b0, mid, b1 }; Pt dn = Dir(a); Pt side = Math.Abs(dn.X) >= Math.Abs(dn.Y) ? new Pt(0, -Math.Sign(n.Y) * -1.0) : new Pt(Math.Sign(n.X), 0); var c2 = c.Select(q => q - side).ToArray();
            t.Free(Rgba.Hex("8FA0AE"), c2[0], c2[1], Mix(c2[1], c2[2], .8)); t.Free(Rgba.Hex("FFF8E6"), c);
            t.Dash(CorePalette.Magenta, Ink, 2, HaN + Dir(a, 2), pommel); t.Dash(CorePalette.Magenta, CorePalette.Plum, 2, HaN + Dir(a, 2) + n, pommel + n);
            Pt q0 = HaN + Dir(a, 3); t.Free(Gold.Mid, q0 - n * 2.4, q0 + n * 2.4);
        });
    }

    void Mohawk()
    {
        double rot = HeadTurn, d = p.Drag * .45, l = p.Lift * .4; Pt H(double x, double y, double k = 0) => HeadAt() + new Pt(x, y).Rotate(rot) + new Pt(-d * k, -l * k);
        g.Add(Mat.Hair, Hair.Line, t =>
        {
            Pt[] q = p.Back ? new[] { H(-3, -14), H(-3, -21), H(-1, -20), H(0, -25, 1), H(2, -20), H(4, -21), H(3, -14), H(2, -6), H(-2, -6) }
              : new[] { H(6, -14), H(8, -20, .3), H(4.5, -18.5), H(4, -25, .7), H(0, -20), H(-2.5, -25.5, 1), H(-4.5, -19), H(-9, -22, 1.2), H(-8, -16), H(-12.5, -16, 1.3), H(-8.5, -11), H(-11, -8, 1), H(-6, -7), H(-3, -12), H(2, -15) };
            t.Shape(q).Form(Hair, 2, 1);
            if (!p.Back) { t.Stroke(Hair.Dark, H(5, -15), H(4, -20, .4)); t.Stroke(Hair.Dark, H(0, -15), H(-2, -21, .6)); t.Stroke(Hair.Dark, H(-4, -13), H(-8, -18, .8)); t.Stroke(Hair.Dark, H(-6, -10), H(-10, -14, .8)); }
        });
    }
    /// <summary>Small angles would only smear the hand-placed face, so they snap to upright.</summary>
    double HeadTurn { get { double r = p.HeadRot + p.Lean * .35 + p.Roll; return Math.Abs(r) < 6 ? 0 : Math.Round(r / 5) * 5; } }
    Pt HeadAt() => Neck + new Pt(p.HeadX, p.HeadY + 1).Rotate(p.Roll);
    void Head()
    {
        var s = p.Back ? HeadBack : p.Face switch { 1 => HeadGrin, 2 => HeadShout, 3 => HeadHurt, _ => FunkyLook.Head };
        g.Stamp(s, HeadAt(), HeadTurn, Mat.Fur, Ink);
    }
}
