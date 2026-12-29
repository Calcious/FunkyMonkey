using ForgeCore;
using static CharacterForge.RapLook;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum RapPaw { Fist, Open, Point, Pocket, Hidden }

/// <summary>
/// A big soft pear on short legs. Angles: 0 right, 90 down, 180 left, 270 up. Feet and hips are measured from the floor point, paws from their shoulder, everything else hangs on the trunk.
/// Staff is the direction from his paw to the microphone, Grip how much of the shaft is below the paw.
/// </summary>
public sealed class RapPose
{
    public double HipX = 0, HipY = -31, Lean = 0, HX = 2, HY = 0, HeadRot = 0;
    public double NX = -15, NY = 0, NR = 0, FX = 14, FY = 0, FR = 0, KneeN = -1, KneeF = -1;
    public double HNX = -13, HNY = 17, EN = 1, HFX = 6, HFY = 26, EF = -1;
    public double Staff = 268, Grip = 41, FarGrip = 20, SX = 0, SY = 0;
    /// <summary>Where the staff belongs, 0 to 1 so it can travel: Plant = its foot stands at SX, SY and it leans through his paw; Loose = it stands or lies at SX, SY by itself; Sling = across his back.</summary>
    public double Plant = 0, Loose = 0, Sling = 0;
    /// <summary>Twist turns the near shoulder forward for anything thrown at the player; Reach stretches that arm.</summary>
    public double Twist = 0, Reach = 1;
    /// <summary>Belly bounce, shoulders up, cloth blown back, cord swing.</summary>
    public double Belly = 0, Shrug = 0, Drag = 0, Lift = 0, Cord = 0, OffX = 0, OffY = 0;
    public bool Flip = false, Back = false, TwoHands = false, HasStaff = true, StaffBehind = false, StaffOver = false, FarFront = false, NearBehind = false, FarBehind = false, HeadBehind = false, SlingDown = false, Upside = false;
    public RapPaw Near = RapPaw.Fist, Far = RapPaw.Pocket; public RapFace Face = RapFace.Cool;
    public Action<Fig, RapRig> Before, After;
    public RapPose With(Action<RapPose> f) { var p = (RapPose)MemberwiseClone(); p.Before = p.After = null; f(p); return p; }
    static readonly System.Reflection.FieldInfo[] D = typeof(RapPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    public static RapPose Mix(RapPose a, RapPose b, double t)
    {
        var p = (t < .5 ? a : b).With(_ => { }); foreach (var f in D) f.SetValue(p, (double)f.GetValue(a) + ((double)f.GetValue(b) - (double)f.GetValue(a)) * t); return p;
    }
}

public sealed class RapRig
{
    public const int W = 256, H = 192, Ground = 184, CX = 128; public const double Shaft = 84;
    readonly RapPose p; readonly Fig g = new(W, H);
    public Pt Hip, Neck, ShN, ShF, ElN, ElF, HaN, HaF, Butt, Tip, Mic, Mouth, FootN, FootF, Belly; public double Dirn;
    RapRig(RapPose q) => p = q;
    Pt O => new(CX + p.OffX, Ground + p.OffY);
    Pt T(double x, double y) => Hip + new Pt(x * 1.1, y).Rotate(p.Lean);
    double Turn => Math.Round((p.HeadRot + p.Lean * (p.Upside ? 1 : .35)) / 4) * 4;
    public Pt HP(double x, double y) => Neck + new Pt(p.HX, p.HY) + (new Pt(x, y) - NeckAt).Rotate(Turn);

    public static Fig Draw(RapPose pose)
    {
        var r = new RapRig(pose); r.Solve(); pose.Before?.Invoke(r.g, r); r.Paint(); r.g.ClearBelow(Ground);
        r.g.Rim(m => m switch { Mat.Cloth => Rgba.Hex("7E7A5E"), Mat.Hair => Coal.Hi, Mat.Pants => Rgba.Hex("86704A"), Mat.Leather => Cane.Hi, Mat.Fur => White, _ => Rgba.Clear }, -1, 0);
        r.g.Rim(m => m switch { Mat.Cloth or Mat.Hair or Mat.Pants => Rgba.Hex("3A6078"), _ => Rgba.Clear }, 1, 0); // cold street light from the front keeps the black off a black wall
        r.g.Finish(Ink); pose.After?.Invoke(r.g, r);
        return pose.Flip ? r.g.Flipped() : r.g;
    }
    public static RapRig Measure(RapPose pose) { var r = new RapRig(pose); r.Solve(); return r; }

    void Solve()
    {
        Hip = O + new Pt(p.HipX, p.HipY); Neck = T(3, -34); ShN = T(-21 + p.Twist * 20, -29 - p.Shrug + p.Twist * 2); ShF = T(20, -29 - p.Shrug); Belly = T(3, -12);
        (ElN, HaN) = Ik(ShN, ShN + new Pt(p.HNX, p.HNY), 17 * p.Reach, 16 * p.Reach, p.EN);
        Dirn = p.Staff; Butt = HaN - Dir(Dirn, p.Grip);
        if (p.Plant > 0) { Butt = Mix(Butt, new Pt(CX + p.SX, Ground + p.SY), p.Plant); if ((HaN - Butt).Length > 6) Dirn = Ang(Butt, HaN); }
        if (p.Loose > 0) Butt = Mix(Butt, new Pt(CX + p.SX, Ground + p.SY), p.Loose);
        if (p.Sling > 0) { Butt = Mix(Butt, p.SlingDown ? T(24, -58) : T(16, 1), p.Sling); double to = p.Lean + (p.SlingDown ? 139 : 236); Dirn += (((to - Dirn) % 360 + 540) % 360 - 180) * p.Sling; }
        Tip = Butt + Dir(Dirn, Shaft); Mic = Butt + Dir(Dirn, Shaft + 6);
        Pt far = p.TwoHands ? Butt + Dir(Dirn, p.Grip + p.FarGrip) : p.Far == RapPaw.Pocket ? T(19, -3) : ShF + new Pt(p.HFX, p.HFY);
        (ElF, HaF) = Ik(ShF, far, 17, 16, p.Far == RapPaw.Pocket && !p.TwoHands ? -1 : p.EF);
        Mouth = HP(44, 38);
    }

    void Paint()
    {
        bool pocket = p.Far == RapPaw.Pocket && !p.TwoHands;
        bool behind = p.StaffBehind || p.Sling > .5 && !p.Back;
        if (p.HasStaff && behind) DrawStaff();
        if (p.HeadBehind) HeadPart();
        if (p.Back) { Arm(true); if (p.Upside) { Trunk(); Leg(true); Leg(false); } else { Leg(true); Leg(false); Hips(); Trunk(); } Hood(); HeadPart(); if (p.HasStaff && !behind) DrawStaff(); Arm(false); return; }
        if (p.NearBehind) Arm(false);
        if (!p.FarFront && !pocket) Arm(true);
        if (p.Upside) { Trunk(); Hips(); Leg(true); Leg(false); } else { Leg(true); Leg(false); Hips(); Trunk(); }
        if (pocket) Arm(true);
        if (!p.HeadBehind) { Hood(); HeadPart(); }
        if (p.HasStaff && !behind && !p.StaffOver) DrawStaff();
        if (p.FarFront && !pocket) Arm(true);
        if (!p.NearBehind) Arm(false);
        if (p.HasStaff && p.StaffOver) DrawStaff();
    }

    // ---- legs: balloon hakama, split bamboo shin, geta ----------------------------------------------
    void Leg(bool far)
    {
        Ramp r = far ? PantsFar : Pants, b = far ? CaneFar : Cane, f = far ? CoalFar : Coal; Pt hip = T(far ? 11 : -11, 0); double rot = far ? p.FR : p.NR;
        Pt foot = O + new Pt(far ? p.FX : p.NX, far ? p.FY : p.NY), goal = foot + new Pt(-1, -9).Rotate(rot); double seg = Math.Clamp((goal - hip).Length * .54, 9.5, 17); var (knee, ank) = Ik(hip, goal, seg, seg, far ? p.KneeF : p.KneeN);
        foot = ank - new Pt(-1, -9).Rotate(rot); if (far) FootF = foot; else FootN = foot; Pt F(double x, double y) => foot + new Pt(x, y).Rotate(rot);
        g.Add(Mat.Metal, Ink, t => { t.Shape(new[] { F(-8, -4.5), F(11, -4.5), F(11, -2.5), F(-8, -2.5) }).Shape(new[] { F(-6, -3), F(-3, -3), F(-3, 0), F(-6, 0) }).Shape(new[] { F(4, -3), F(7, -3), F(7, 0), F(4, 0) }).Form(far ? Ramp.Of("1E1210", "2E1E18", "4E3020", "6E4830", "8A5A34") : Wood, 1, 1); });
        g.Add(Mat.Hair, f.Line, t => { t.Shape(new[] { F(-8, -4), F(-7, -10), F(0, -12), F(8, -9), F(11, -6), F(11, -4) }).Form(f, 1, 2); t.Stroke(far ? BrassC : Tang, F(1, -11), F(5, -8), F(6, -5)); });
        // shin plate: two split canes with a knot
        Pt u = ank - knee; u *= 1 / Math.Max(1, u.Length); Pt n = new(-u.Y, u.X);
        g.Add(Mat.Leather, Ink, t =>
        {
            Pt a = ank - u * 6, z = ank + u * 3.5; t.Shape(new[] { a - n * 6.5, a + n * 6.5, z + n * 6, z - n * 6 }).Form(b, 1, 2);
            t.Stroke(b.Line, Mix(a, z, 0) + n * 1.5, z + n * 1.5); t.Stroke(b.Dark, Mix(a, z, .55) - n * 7, Mix(a, z, .55) + n * 7); if (!far) t.Stroke(Sky, Mix(a, z, .3) - n * 5, Mix(a, z, .8) - n * 1);
        });
        g.Add(Mat.Pants, r.Line, t =>
        {
            Pt cuff = ank - u * 4.5, side = new(p.Drag * -.5, 0);
            t.Ribbon(new[] { hip + new Pt(0, -3), Mix(hip, knee, .55) + side, knee + side, cuff }, 13, 14.5, 13, 8.5).Form(r, 3, 5, 1);
            foreach (double k in new[] { -.45, .1, .55 }) t.Stroke(r.Dark, Mix(hip, knee, .5) + n * (k * 13), Mix(knee, cuff, .4) + side + n * (k * 12), cuff + n * (k * 9));
            t.Stroke(r.Light, Mix(hip, knee, .6) + n * 9, Mix(knee, cuff, .5) + side + n * 8);
            Rgba q = far ? BrassC : GoldC; Pt s = Mix(hip, knee, .1), e = cuff; // gold side stripe and a gold cuff
            t.Stroke(q, s + n * 2, knee + side + n * 2, e + n * 1); t.Stroke(q, s + n * 3.2, knee + side + n * 3.2, e + n * 2);
            t.Stroke(q, cuff - n * 10, cuff + n * 10); t.Stroke(far ? Brass.Dark : BrassC, cuff + u - n * 10, cuff + u + n * 10);
        });
    }
    void Hips() => g.Add(Mat.Pants, Rgba.Clear, t => t.Shape(new[] { T(-22, -6), T(23, -6), T(20, 7), T(4, 11), T(-4, 11), T(-20, 7) }).Form(Pants, 1, 3));

    // ---- trunk ---------------------------------------------------------------------------------------
    void Trunk()
    {
        double b = p.Belly, d = p.Drag, l = p.Lift; Pt Hem(double x, double y) => p.Upside ? T(x * 1.16, -8 - Math.Abs(x) * .34 - y * .3) + new Pt(-d, -l) : T(x, y) + new Pt(-d, -l);
        if (!p.Back)
        {
            // coat tail behind him
            g.Add(Mat.Cloth, CoatFar.Line, t => t.Shape(new[] { T(-26, -10), T(-12, -8), Hem(-13, 9), Hem(-22, 12), Hem(-34, 7) }).Form(CoatFar, 1, 2));
        }
        Belt();
        if (p.Back)
        {
            g.Add(Mat.Cloth, Coat.Line, t =>
            {
                t.Shape(new[] { T(-10, -37), T(-23, -31), T(-29, -16), T(-31, -3), Hem(-33, 8), Hem(-14, 11), Hem(2, 9), Hem(17, 11), Hem(33, 8), T(31, -3), T(29, -16), T(23, -31), T(10, -37) }, false).Form(Coat, 3, 6, 1);
                t.Stroke(Coat.Dark, T(-16, -10), Hem(-18, 8)); t.Stroke(Coat.Dark, T(14, -8), Hem(17, 8));
                t.Stroke(GoldC, Hem(-33, 7), Hem(-14, 10), Hem(2, 8), Hem(17, 10), Hem(33, 7)); t.Stroke(BrassC, Hem(-33, 5), Hem(-14, 8), Hem(2, 6), Hem(17, 8), Hem(33, 5));
                // his own tag on the back: a crown, an arrow under it
                Pt[] crown = { T(-13, -6), T(-15, -21), T(-7, -14), T(0, -25), T(7, -14), T(15, -21), T(13, -6) }; t.Paint(crown, Lime); for (int i = 0; i + 1 < 7; i++) t.Stroke(Jade, crown[i], crown[i + 1]); t.Stroke(Jade, crown[0], crown[6]); t.Stroke(Cream, T(-11, -9), T(-12, -17));
                foreach (var (x, y) in new[] { (-9, 1), (3, 4), (8, -2) }) { t.Stroke(Lime, T(x, -5), T(x, y)); t.Dot(T(x, y + 1), Jade); }
            });
            return;
        }
        g.Add(Mat.Fur, Fur.Line, t =>
        {
            t.Shape(new[] { T(-18, -34), T(-25, -22), T(-27, -8), T(-20, 2 + b), T(-4, 6 + b * 1.4), T(13, 5 + b * 1.4), T(26, -2 + b), T(30, -12 + b * .4), T(26, -24), T(18, -34), T(0, -37) }, true).Form(Fur, 3, 7, 0);
            // the black band across a panda's chest, then soft tufts and a navel
            t.Paint(new[] { T(-26, -40), T(28, -40), T(28, -25), T(20, -23.5), T(16, -21), T(11, -23), T(6, -20.5), T(1, -22.5), T(-4, -20), T(-10, -22), T(-26, -20) }, Coal.Mid); t.Paint(new[] { T(-26, -40), T(28, -40), T(28, -29), T(8, -27), T(-26, -27) }, Coal.Dark);
            foreach (var (x, y) in new[] { (2, -13), (17, -14), (20, -4), (3, -1) }) { t.Stroke(Fur.Dark, T(x, y + b), T(x + 1, y + 2 + b), T(x + 3, y + 3 + b)); }
            t.Stroke(Fur.Line, T(10, -4 + b), T(11, -3 + b)); t.Stroke(Fur.Dark, T(9, -5 + b), T(12, -5 + b));
        });
        // open front: near panel wide, far panel a strip, gold brocade lining turned out
        g.Add(Mat.Cloth, Coat.Line, t =>
        {
            t.Shape(new[] { T(12, -37), T(23, -31), T(31, -16), T(32, -3), Hem(33, 5), Hem(24, 7), T(24, -2), T(23, -16), T(15, -28) }).Form(CoatFar, 1, 3);
            for (int i = 0; i < 2; i++) t.Stroke(i == 0 ? BrassC : GoldC, T(12.5 + i, -35), T(16 + i, -27), T(23.5 + i, -15), T(24.5 + i, -2), Hem(25 + i, 6)); t.Stroke(BrassC, Hem(24, 5), Hem(33, 3));
        });
        g.Add(Mat.Cloth, Coat.Line, t =>
        {
            Pt[] lap = { T(-4, -37), T(-7, -27), T(-9, -14), T(-13, -1), Hem(-15, 9) };
            t.Shape(new[] { T(-4, -38), T(-22, -34), T(-29, -20), T(-32, -5), Hem(-36, 8), Hem(-26, 11), lap[4], lap[3], lap[2], lap[1] }).Form(Coat, 3, 2, 1);
            t.Stroke(Coat.Dark, T(-22, -16), T(-24, -2), Hem(-27, 9)); t.Stroke(Coat.Light, T(-23, -16), T(-25, -2), Hem(-28, 9));
            for (int k = 0; k < 4; k++) t.Stroke(k is 0 ? Gold.Light : k == 3 ? BrassC : GoldC, lap.Select(q => q + new Pt(-k, 0)).ToArray());
            for (int i = 0; i + 1 < 5; i++) for (double v = .15; v < 1; v += .33) t.Dot(Mix(lap[i], lap[i + 1], v) + new Pt(-1.5, 0), Brass.Dark); // brocade
            t.Stroke(GoldC, Hem(-36, 7), Hem(-26, 10), Hem(-15, 8)); t.Stroke(BrassC, Hem(-36, 5.5), Hem(-26, 8.5), Hem(-15, 6.5));
            // a little spray arrow on the hip
            t.Stroke(Lime, T(-28, 0), T(-24, -4), T(-20, -1), T(-17, -5)); t.Stroke(Lime, T(-20, -6), T(-17, -5), T(-17, -2));
        });
    }
    void Belt()
    {
        // rope chain woven through the cord: fat twisted links under the belly
        g.Add(Mat.Gold, Ink, t =>
        {
            Pt[] path = { T(-24, 1), T(-12, 6 + p.Belly), T(2, 8 + p.Belly * 1.3), T(15, 7 + p.Belly * 1.2), T(27, 0) }; t.Ribbon(path, 3.2, 3.6, 3.8, 3.6, 3).Form(Gold, 1, 2);
            var c = Curve(path, 6); for (int i = 1; i + 1 < c.Count; i += 2) { Pt u = c[i + 1] - c[i - 1]; u *= 1 / Math.Max(.1, u.Length); Pt n = new(-u.Y, u.X); t.Stroke(i % 4 == 1 ? Gold.Line : Brass.Dark, c[i] - n * 4 - u * 1.5, c[i] + n * 4 + u * 1.5); }
        });
        if (p.Back) return;
        // the loose end with a little gold record
        Pt a = T(8, 8 + p.Belly * 1.3), e = a + new Pt(-p.Drag * .8, p.Upside ? -9 : 9 - p.Lift * .6);
        g.Add(Mat.Gold, Ink, t => { t.Ribbon(new[] { a, Mix(a, e, .5), e }, 1.6, 1.6).Form(Gold, 1, 1); }); g.Add(Mat.Gold, Ink, t => { t.Disc(e, 4.4, 4.4).Form(Gold, 1, 1, 1); t.C.Ellipse(e, 2.4, 2.4, BrassC); t.Dot(e, Ink); });
    }
    void Hood()
    {
        if (p.Back) { g.Add(Mat.Cloth, Coat.Line, t => { t.Shape(new[] { T(-19, -36), T(-12, -41), T(12, -41), T(19, -36), T(14, -25), T(0, -19), T(-14, -25) }, true).Form(Coat, 2, 4, 1); t.Stroke(GoldC, T(-16, -35), T(0, -30), T(16, -35)); t.Stroke(Coat.Dark, T(-8, -27), T(0, -23), T(8, -27)); }); return; }
        g.Add(Mat.Cloth, Coat.Line, t =>
        {
            t.Shape(new[] { T(-25, -32), T(-27, -41), T(-18, -47), T(2, -44), T(18, -40), T(21, -34), T(12, -31), T(2, -30), T(-8, -29), T(-17, -28) }, true).Form(Coat, 2, 4, 1);
            for (int k = 0; k < 3; k++) t.Stroke(k == 1 ? GoldC : k == 0 ? Gold.Light : BrassC, T(-22, -40 + k), T(-14, -36 + k), T(-2, -32 + k), T(8, -32 + k), T(17, -36 + k));
            t.Stroke(Coat.Dark, T(-24, -36), T(-15, -32), T(-7, -31));
        });
    }
    void HeadPart() => g.Stamp(RapLook.Head(p.Back ? RapFace.Back : p.Face), Neck + new Pt(p.HX, p.HY), Turn, Mat.Fur, Ink);

    // ---- arms ------------------------------------------------------------------------------------------
    void Arm(bool far)
    {
        Pt s = far ? ShF : ShN, e = far ? ElF : ElN, h = far ? HaF : HaN; Ramp r = far ? CoalFar : Coal; var paw = far ? p.Far : p.Near; bool pocket = far && paw == RapPaw.Pocket && !p.TwoHands; if (far && p.TwoHands) paw = RapPaw.Fist;
        g.Add(Mat.Hair, r.Line, t => { t.Ribbon(new[] { Mix(s, e, -.05), Mix(s, e, .5), e }, 9, 10, 8.6).Form(r, 2, 4, 1); });
        g.Add(Mat.Hair, r.Line, t =>
        {
            t.Disc(e, 8.4, 8.4); t.Ribbon(new[] { e, Mix(e, h, .5), h }, 8.6, 8.8, 7).Form(r, 2, 4, 1); Pt m = Mix(e, h, .3), u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X);
            t.Stroke(r.Light, m + n * 2, m + n * 3 + u * 3); t.Stroke(r.Dark, m - n * 1, m + u * 3); 
        });
        if (pocket)
        {
            // the paw is in there somewhere
            g.Add(Mat.Cloth, Coat.Line, t => { t.Shape(new[] { T(11, -6), T(28, -7), T(30, 6), T(14, 8) }).Form(Coat, 1, 2); t.Stroke(GoldC, T(11, -5), T(28, -6)); t.Stroke(BrassC, T(11, -4), T(28, -5)); t.Stroke(Lime, T(17, 0), T(20, 3), T(25, -1)); });
        }
        else
        {
            Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X), w = h - u * 4;
            Paw(h, u, paw, r, far);
            g.Add(Mat.Gold, Ink, t => { t.Ribbon(new[] { w - n * 7.6, w + u * .8, w + n * 7.6 }, 1.5, 1.5).Form(far ? Brass : Gold, 1, 1); });
        }
        Plate(s, e, far);
    }
    void Paw(Pt h, Pt u, RapPaw paw, Ramp r, bool far)
    {
        double a = Math.Atan2(u.Y, u.X) * 180 / Math.PI; Pt Q(double x, double y) => h + new Pt(x, y).Rotate(a); if (paw == RapPaw.Hidden) return;
        g.Add(Mat.Hair, Ink, t =>
        {
            if (paw == RapPaw.Fist) { t.Disc(Q(2, 0), 7.6, 7.2).Form(r, 1, 3, 1); for (int i = -1; i <= 1; i++) t.Stroke(r.Line, Q(5, i * 3.4), Q(9, i * 3.4)); }
            else if (paw == RapPaw.Point) { t.Disc(Q(2, 0), 7.2, 6.8).Shape(new[] { Q(4, -5), Q(16, -4.4), Q(17.5, -2), Q(16, .4), Q(4, 0) }).Form(r, 1, 2, 1); t.Stroke(r.Line, Q(5, 3), Q(9, 3)); }
            else
            {
                t.Disc(Q(4, 0), 8, 8); foreach (double k in new[] { -62.0, -24, 14, 52 }) t.Disc(Q(4, 0) + Dir(a + k, 8.4), 3.4, 3.4); t.Form(r, 1, 2, 1);
                Pt c = Q(4.5, 0); t.C.Ellipse(c, 4, 3.6, PadD); t.C.Ellipse(c + new Pt(-.4, -.5), 3, 2.6, Pad); foreach (double k in new[] { -62.0, -24, 14, 52 }) t.C.Ellipse(Q(4, 0) + Dir(a + k, 8.6), 1.4, 1.4, Pad);
            }
        });
    }
    /// <summary>Shoulder plate: four split canes side by side, tied with gold, sprayed over.</summary>
    void Plate(Pt s, Pt e, bool far)
    {
        double a = Ang(s, e) - 90; a = p.Lean + (((a - p.Lean) % 360 + 540) % 360 - 180) * .45; Ramp b = far ? CaneFar : Cane; double k = far ? .82 : 1; Pt Q(double x, double y) => s + (new Pt(far ? -x : x, y) * k).Rotate(a);
        g.Add(Mat.Leather, Ink, t =>
        {
            t.Shape(new[] { Q(-13, -3), Q(-10, -9), Q(-2, -12), Q(7, -11), Q(12, -5), Q(12, 7), Q(8, 9), Q(4, 7.5), Q(0, 10), Q(-4, 8.5), Q(-8, 11), Q(-13, 9) }).Form(b, 2, 2, 1);
            foreach (double x in new[] { -7.0, -.5, 6 }) { t.Stroke(b.Line, Q(x, -12), Q(x - .3, 10)); t.Stroke(b.Light, Q(x + 1.2, -9), Q(x + 1, 8)); }
            t.Stroke(b.Dark, Q(-13, 1), Q(-7, -1), Q(0, -1.5), Q(6, -1), Q(12, 1)); t.Stroke(b.Hi, Q(-13, 2), Q(-7, 0), Q(0, -.5), Q(6, 0), Q(12, 2));
            t.Stroke(far ? BrassC : GoldC, Q(-11, -7), Q(-2, -9), Q(11, -6));
            if (!far) { t.Stroke(Sky, Q(-9, 7), Q(-6, 3), Q(-3, 7), Q(0, 3), Q(4, 6)); t.Stroke(Sky, Q(-9, 8), Q(-6, 4), Q(-3, 8), Q(0, 4), Q(4, 7)); t.Stroke(Tang, Q(7, 2), Q(10, 5)); } else t.Stroke(Tang, Q(-6, 6), Q(0, 3), Q(5, 6));
        });
    }

    // ---- the microphone staff ----------------------------------------------------------------------------
    void DrawStaff()
    {
        Pt u = Dir(Dirn), n = new(-u.Y, u.X); if (n.X + n.Y > 0) n *= -1; Pt P(double along, double side) => Butt + u * along + n * side;
        // cord: hangs from the foot of the staff, lies on the floor when it gets there
        var c = new List<Pt> { Butt }; Pt v = u * -1; double sway = Math.Sin(p.Cord * Math.PI * 2);
        for (int i = 0; i < 9; i++) { v = v * .62 + new Pt(-p.Drag * .05 - .1 + sway * .18, .42); v *= 1 / Math.Max(.1, v.Length); Pt q = c[^1] + v * 3.8; if (q.Y > Ground - 2) { q = new(c[^1].X + (v.X > .05 ? 3.6 : -3.6), Ground - 2 - (i % 4 == 2 ? 1.5 + sway : 0)); v = new(v.X > .05 ? 1 : -1, 0); } c.Add(q); }
        g.Add(Mat.Gold, Ink, t => { t.Ribbon(c, 1.1, 1.1).Form(Ramp.Of("2A120C", "9A4A20", "FF8A3D", "FFB070", "FFF3D6"), 0, 1); t.C.Ellipse(c[^1], 1.8, 1.8, GoldC); });
        g.Add(Mat.Gold, Ink, t =>
        {
            t.Shape(new[] { P(0, -2.1), P(Shaft, -2.1), P(Shaft, 2.1), P(0, 2.1) }); foreach (double k in new[] { 2.0, 17, 32, 47, 62, 75 }) t.Shape(new[] { P(k - 2, -3.1), P(k + 2, -3.1), P(k + 2, 3.1), P(k - 2, 3.1) }); t.Shape(new[] { P(Shaft - 7, -2.5), P(Shaft, -5), P(Shaft + 2, -5), P(Shaft + 2, 5), P(Shaft, 5), P(Shaft - 7, 2.5) });
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (t.In(x, y)) { Pt q = new Pt(x + .5, y + .5) - Butt; double s = q.X * n.X + q.Y * n.Y; t.C.Px[y * W + x] = s > 1.2 ? Gold.Light : s > -1.1 ? GoldC : BrassC; }
            foreach (double k in new[] { 17.0, 32, 47, 62 }) t.Stroke(Brass.Dark, P(k, -4), P(k, 4)); t.Stroke(Brass.Dark, P(Shaft - 5, -4), P(Shaft - 5, 4));
        });
        // the head: a round grille with a gold belt
        g.Add(Mat.Metal, Ink, t =>
        {
            t.Disc(Mic, 7.6, 7.6).Form(Mesh, 3, 4, 2);
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (t.In(x, y) && ((x + y) % 4 == 0 || (x - y + 400) % 4 == 0)) { var q = t.C.Px[y * W + x]; t.C.Px[y * W + x] = q == Mesh.Hi ? Mesh.Light : q == Mesh.Light ? Mesh.Mid : q == Mesh.Mid ? Mesh.Dark : Mesh.Line; }
            t.Stroke(BrassC, Mic - n * 9 - u, Mic + n * 9 - u); t.Stroke(GoldC, Mic - n * 9, Mic + n * 9); t.Stroke(Gold.Light, Mic - n * 9 + u, Mic + n * 9 + u);
        });
    }
}

/// <summary>Poses shared by all clips. A class of its own, so they exist before the clips do.</summary>
public static class RapBase
{
    /// <summary>One paw in the pocket, the staff on the floor beside him.</summary>
    public static readonly RapPose Stand = new() { Plant = 1, SX = -39, SY = 0, Lean = -3 };
    public static readonly RapPose Out = Stand.With(p => { p.Far = RapPaw.Fist; p.HFX = 14; p.HFY = 24; p.EF = -1; });
    /// <summary>Microphone at his mouth.</summary>
    public static readonly RapPose Rap = Stand.With(p => { p.Plant = 0; p.Twist = .35; p.HNX = 28; p.HNY = 12; p.EN = 1; p.Staff = 308; p.Grip = 68; p.Lean = 2; p.Face = RapFace.Talk; });
    public static readonly RapPose Slung = Stand.With(p => { p.Plant = 0; p.Sling = 1; p.HNX = -8; p.HNY = 26; });
}
