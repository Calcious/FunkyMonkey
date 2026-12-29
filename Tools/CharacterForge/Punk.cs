using ForgeCore;
using static CharacterForge.PunkLook;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum PunkPaw { Fist, Open, Point, Hidden }

/// <summary>What a real arm can do, seen from the side and facing right.</summary>
public static class Joints
{
    /// <summary>Shoulder, elbow, hand. The elbow only folds forward, the upper arm never swings further behind the back than Back degrees. torso is the lean of the body.</summary>
    public static (Pt elbow, Pt hand) Arm(Pt shoulder, Pt target, double upper, double lower, double torso)
    {
        const double Back = 78, Over = -205, Fold = 150; Pt d = target - shoulder; double len = Math.Clamp(d.Length, Math.Abs(upper - lower) + 5, upper + lower - .05), k = Math.Acos(Math.Clamp((upper * upper + len * len - lower * lower) / (2 * upper * len), -1, 1)) * 57.29578;
        double rel = Wrap(Ang(new(0, 0), d) + k - 90 - torso, -240); if (rel > Back) rel = rel < 116 ? Back : Over; if (rel < Over) rel = Over;
        double a = rel + 90 + torso; Pt elbow = shoulder + Dir(a, upper); double fold = Math.Clamp(Wrap(a - Ang(elbow, target), -105), 0, Fold); return (elbow, elbow + Dir(a - fold, lower));
    }
    /// <summary>A fist holds a blade square to the forearm or in line with it, never pointing back along it.</summary>
    public static double Wrist(double forearm, double blade) { double r = Wrap(blade - forearm, -180); if (Math.Abs(r) > 125 && Loud) Console.WriteLine($"wrist {r:0}"); return forearm + Math.Clamp(r, -118, 118); }
    public static bool Loud;
    /// <summary>The same angle, moved into the turn that starts at from.</summary>
    public static double Wrap(double deg, double from) => ((deg - from) % 360 + 360) % 360 + from;
}

/// <summary>
/// Wiry, hunched, all elbows. Angles: 0 right, 90 down, 180 left, 270 up. Feet and hips are measured from the floor point, paws from their shoulder, or from the floor point where Ground lets them (all fours).
/// Spin turns the whole rat around his hips: leaps, tumbles, falls.
/// </summary>
public sealed class PunkPose
{
    public double HipX = -5, HipY = -24, Lean = 20, HX = 0, HY = 0, HeadRot = 0, Spin = 0, OffX = 0, OffY = 0, Hunch = 0, Stretch = 1;
    public double NX = -13, NY = 0, NR = 0, FX = 9, FY = 0, FR = 0, KneeN = -1, KneeF = -1;
    public double HNX = 5, HNY = 14, HFX = 13, HFY = 8, Reach = 1, ReachF = 1;
    /// <summary>How much a paw stands on the floor, and where.</summary>
    public double GroundN = 0, GNX = 20, GNY = -2, GroundF = 0, GFX = 26, GFY = -2;
    public double Blade = -28, LidS = .78, LidA = 0, LidT = 0;
    /// <summary>Tail: angle at the root, total bend, wave size and phase; Swish is added by the follow-through.</summary>
    public double TailA = 162, Curl = 84, Wave = 20, TailT = 0, Swish = 0, TailLen = 1;
    /// <summary>Mohawk blown back (negative) or forward, Flop lets it hang over his face. Drag and Lift move the vest.</summary>
    public double Hair = 0, Flop = 0, Drag = 0, Lift = 0, Chain = 0;
    public bool Flip = false, HasLid = true, HasSword = true, Sling = false, Knife = false, Teeth = false, NearBehind = false, FarFront = false, HeadBehind = false, SwordBehind = false, Back = false;
    public PunkPaw Near = PunkPaw.Fist, Far = PunkPaw.Fist; public PunkEye Eye = PunkEye.Mad; public PunkMouth Mouth = PunkMouth.Smirk;
    public Action<Fig, PunkRig> Before, After;
    public PunkPose With(Action<PunkPose> f) { var p = (PunkPose)MemberwiseClone(); p.Before = p.After = null; f(p); return p; }
    static readonly System.Reflection.FieldInfo[] D = typeof(PunkPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    public static PunkPose Mix(PunkPose a, PunkPose b, double t)
    { var p = (t < .5 ? a : b).With(_ => { }); foreach (var f in D) f.SetValue(p, (double)f.GetValue(a) + ((double)f.GetValue(b) - (double)f.GetValue(a)) * t); p.Blade = a.Blade + Joints.Wrap(b.Blade - a.Blade, -180) * t; return p; }
}

public sealed class PunkRig
{
    public const int W = 192, H = 144, Ground = 136, CX = 96;
    readonly PunkPose p; readonly Fig g = new(W, H);
    public Pt Hip, Neck, ShN, ShF, ElN, ElF, HaN, HaF, FootN, FootF, LidC, Tip; public List<Pt> Tail; public double Edge;
    PunkRig(PunkPose q) => p = q;
    Pt O => new(CX + p.OffX, Ground + p.OffY);
    double L => p.Lean + p.Spin;
    Pt R(Pt q) => p.Spin == 0 ? q : Hip + (q - Hip).Rotate(p.Spin);
    Pt T(double x, double y) => Hip + new Pt(x + p.Hunch * Math.Max(0, -y) / 20 * (y < -10 ? 1 : .5) * -.0, y * p.Stretch).Rotate(L);
    double Turn => Math.Round((p.HeadRot + p.Spin + p.Lean * .3) / 4) * 4;
    public Pt HP(double x, double y) => Neck + new Pt(p.HX, p.HY).Rotate(p.Spin) + (new Pt(x, y) - NeckAt).Rotate(Turn);

    public static Fig Draw(PunkPose pose)
    {
        var r = new PunkRig(pose); r.Solve(); pose.Before?.Invoke(r.g, r); r.Paint(); r.g.ClearBelow(Ground);
        // moon from behind, purple street light from the front: black leather must live on black walls
        r.g.Rim(m => m switch { Mat.Cloth => Rgba.Hex("A2A2B4"), Mat.Pants => Rgba.Hex("8488A0"), Mat.Fur => Fur.Hi, Mat.Hair => PunkLook.Hair.Hi, _ => Rgba.Clear }, -1, 0);
        r.g.Rim(m => m switch { Mat.Cloth or Mat.Pants => Rgba.Hex("7A34C0"), Mat.Fur => Rgba.Hex("A98CD0"), _ => Rgba.Clear }, 1, 0, (x, y) => true);
        r.g.Finish(Ink); pose.After?.Invoke(r.g, r);
        return pose.Flip ? r.g.Flipped() : r.g;
    }
    public static PunkRig Measure(PunkPose pose) { var r = new PunkRig(pose); r.Solve(); return r; }

    void Solve()
    {
        Hip = O + new Pt(p.HipX, p.HipY); Neck = T(2, -20); ShN = T(-2, -16); ShF = T(6, -15.5);
        Pt a = Mix(ShN + new Pt(p.HNX, p.HNY).Rotate(p.Spin), O + new Pt(p.GNX, p.GNY), p.GroundN), b = Mix(ShF + new Pt(p.HFX, p.HFY).Rotate(p.Spin), O + new Pt(p.GFX, p.GFY), p.GroundF);
        (ElN, HaN) = Joints.Arm(ShN, a, 11 * p.Reach, 11 * p.Reach, L); (ElF, HaF) = Joints.Arm(ShF, b, 11 * p.ReachF, 11 * p.ReachF, L);
        LidC = Mix(ElF, HaF, .85); Edge = Joints.Wrist(Ang(ElN, HaN), p.Blade + p.Spin); Tip = HaN + Dir(Edge, p.Knife ? 18 : 35);
        // the tail has a mind of its own
        Tail = new() { T(-6, 1) }; const int n = 20;
        for (int i = 1; i <= n; i++)
        {
            double t = i / (double)n, d = p.TailA + p.Spin + p.Curl * Math.Pow(t, 1.25) + (p.Wave * Math.Sin((p.TailT - t * .95) * Math.PI * 2) + p.Swish) * (.15 + t * .95); Pt q = Tail[^1] + Dir(d, 2.75 * p.TailLen); if (q.Y > Ground - 2.4) q = new(Tail[^1].X + Math.Sign(Math.Cos(d / 57.3) == 0 ? -1 : Math.Cos(d / 57.3)) * 2.6 * p.TailLen, Ground - 2.4); Tail.Add(q);
        }
    }

    void Paint()
    {
        DrawTail(); bool slungFront = p.Back;
        if (p.HasSword && p.Sling && !slungFront) Slung();
        if (p.NearBehind) { Arm(false); }
        if (!p.FarFront) Arm(true);
        if (p.HeadBehind) HeadPart();
        Leg(true); Leg(false); Trunk(); Wallet(); if (!p.HeadBehind) HeadPart();
        if (slungFront && p.Sling && p.HasSword) Slung();
        if (p.FarFront) Arm(true);
        if (!p.NearBehind) Arm(false);
        Pad(); if (p.Teeth && p.HasSword) g.Stamp(Katana, HP(33, 27), Turn - 4, Mat.Metal, Ink);
    }

    void DrawTail() => g.Add(Mat.Skin, Skin.Line, t =>
    {
        t.Ribbon(Tail, 3.1, 2.9, 2.5, 2.1, 1.6, 1).Form(Skin, 1, 1);
        for (int i = 1; i < Tail.Count - 1; i++) { Pt u = Tail[i + 1] - Tail[i - 1]; u *= 1 / Math.Max(.1, u.Length); Pt n = new(-u.Y, u.X); t.Stroke(Skin.Dark, Tail[i] - n * 3, Tail[i] + n * 3); }
    });
    void Slung() { Pt a = T(-9, -21); double d = L + 122; g.Stamp(Katana, a, d, Mat.Metal, Ink); }

    void Leg(bool far)
    {
        Ramp r = far ? JeansFar : Jeans; Pt hip = T(far ? 3 : -3, 1); double rot = (far ? p.FR : p.NR) + p.Spin; Pt foot = R(O + new Pt(far ? p.FX : p.NX, far ? p.FY : p.NY)), goal = foot + new Pt(-2, -5.5).Rotate(rot);
        double seg = Math.Clamp((goal - hip).Length * .56, 11, 15); var (knee, ank) = Ik(hip, goal, seg, seg, far ? p.KneeF : p.KneeN); foot = ank - new Pt(-2, -5.5).Rotate(rot); if (far) FootF = foot; else FootN = foot; Pt F(double x, double y) => foot + new Pt(x, y).Rotate(rot);
        // torn sneaker: toes out in front
        g.Add(Mat.Skin, Ink, t => t.Disc(F(8, -1.8), 2.2, 1.8, rot).Form(far ? SkinFar : Skin, 1, 1));
        g.Add(Mat.Leather, Ink, t =>
        {
            t.Shape(new[] { F(-5, -1), F(-5, -6.5), F(0, -7), F(5, -4.6), F(8, -3.4), F(8, 0), F(-5, 0) }).Form(far ? LeatherFar : Ramp.Of("07070B", "2A1240", "4A1E74", "6E34A8", "A060E0"), 1, 1);
            Rgba s = far ? FurC : Rgba.Hex("F0F0F6"); t.Paint(new[] { F(-6, -1.8), F(9, -1.8), F(9, 1), F(-6, 1) }, s); t.Paint(new[] { F(4.6, -5), F(9, -4), F(9, 0), F(4.6, 0) }, s); t.Stroke(far ? Slate : White, F(0, -6), F(3, -4)); t.Dot(F(1, -3.4), far ? Slate : White);
        });
        Pt u = ank - knee; u *= 1 / Math.Max(1, u.Length); Pt n = new(-u.Y, u.X);
        g.Add(Mat.Pants, r.Line, t =>
        {
            t.Ribbon(new[] { hip, Mix(hip, knee, .5), knee, Mix(knee, ank, .45), ank - u * 1 }, 5.6, 5, 4, 3.4, 2.7).Form(r, 1, 2, 1);
            // knee out of the hole, threads across it
            t.Paint(new[] { knee - n * 4 - u * 2.4, knee + n * 1.4 - u * 3, knee + n * 2.4 + u * 2, knee - n * 4 + u * 2.6 }, far ? FurFar.Mid : Fur.Light); t.Stroke(far ? Slate : White, knee - n * 4, knee + n * 2); if (!far) t.Stroke(Fur.Dark, knee - n * 4 + u * 2, knee + n * 2 + u * 2);
            t.Stroke(r.Dark, Mix(hip, knee, .3) + n * 1, Mix(hip, knee, .75) + n * 2);
            // kyahan: cloth strips wound round the shin
            Rgba a = far ? Slate : Ash, b = far ? Iron : FurC; foreach (double k in new[] { .42, .66, .9 }) { Pt m = Mix(knee, ank, k); t.Stroke(a, m - n * 5 - u * 1.2, m + n * 5 + u * 1.2); t.Stroke(b, m - n * 5, m + n * 5 + u * 2.4); } 
        });
    }

    void Trunk()
    {
        double d = p.Drag, l = p.Lift; Pt Hem(double x, double y) => T(x, y) + new Pt(-d, -l).Rotate(p.Spin);
        // tail of the vest behind him
        g.Add(Mat.Cloth, Lining.Line, t => t.Shape(new[] { T(-9, -8), T(-2, -4), Hem(-3, 9), Hem(-5, 6), Hem(-8, 11), Hem(-10, 6), Hem(-14, 8), T(-10, -2) }).Form(Lining, 1, 2));
        g.Add(Mat.Fur, Fur.Line, t =>
        {
            t.Shape(new[] { T(-3, -21), T(-9, -15), T(-9, -5), T(-6, 3), T(5, 4), T(8, -4), T(9, -12), T(6, -20) }, true).Form(Fur, 1, 2);
            t.Paint(new[] { T(4, -20), T(10, -19), T(11, -4), T(6, 3), T(2, 2), T(4, -8) }, Pale.Mid); foreach (var (x, y) in new[] { (6, -13), (6, -8), (5, -3) }) t.Stroke(Pale.Dark, T(x - 1, y), T(x + 2, y + 1.5));
        });
        g.Add(Mat.Pants, Jeans.Line, t => { t.Shape(new[] { T(-8, -1), T(7, 0), T(7, 6), T(0, 8), T(-7, 6) }).Form(Jeans, 1, 1); t.Stroke(Ink, T(-8, 0), T(7, 1)); t.Stroke(Straw, T(4, .4), T(6, .6)); t.Stroke(Ash, T(4, 1.6), T(6, 1.8)); foreach (int x in new[] { -6, -3, 0 }) t.Dot(T(x, 1), Ash); });
        // the vest: jinbaori cut, studs down the edge, the lining shows
        g.Add(Mat.Cloth, Leather.Line, t => { t.Shape(new[] { T(6, -20), T(10, -15), T(10.5, -5), Hem(11, 3), Hem(8.4, 5), T(8, -5), T(7, -14) }).Form(Leather, 1, 1); t.Stroke(Lining.Mid, T(6.4, -19), T(7.6, -13), T(8.2, -4), Hem(8.6, 4)); });
        g.Add(Mat.Cloth, Leather.Line, t =>
        {
            Pt[] lap = { T(3, -21), T(4, -14), T(3, -7), T(1.5, -1), Hem(1, 7) };
            t.Shape(new[] { T(3, -21.5), T(-4, -21.5), T(-10, -16), T(-11, -7), T(-10, 0), Hem(-13, 7), Hem(-9, 5.6), Hem(-7, 9.5), Hem(-4, 6), Hem(-2, 9), lap[4], lap[3], lap[2], lap[1] }).Form(Leather, 2, 1, 1);
            for (int k = 0; k < 2; k++) t.Stroke(k == 0 ? Lining.Light : Lining.Mid, lap.Select(q => q + new Pt(-k, 0).Rotate(L)).ToArray());
            foreach (double v in new[] { .1, .35, .6, .85 }) { Pt q = v < .5 ? Mix(lap[0], lap[2], v * 2) : Mix(lap[2], lap[4], v * 2 - 1); t.Dot(q + new Pt(-3, 0).Rotate(L), White); }
            t.Stroke(Leather.Dark, T(-6, -12), T(-7, -2)); foreach (var (x, y) in new[] { (-8, -4), (-5, -3), (-8, 1), (-5, 2) }) t.Dot(T(x, y), Ash); t.Stroke(Lining.Mid, T(-9, -9), T(-6, -7)); t.Stroke(Toxic, T(-5, -8), T(-4, -6));
        });
        // spiked collar
        g.Add(Mat.Metal, Ink, t => { foreach (var (x, y, dx, dy) in new[] { (-5.0, -20.0, -4.5, -3.0), (0, -18.5, -1, 5), (4, -18, 1.5, 5), (8, -19, 5, 3.5) }) t.Shape(new[] { T(x - 1.5, y), T(x + dx, y + dy), T(x + 1.5, y) }); t.Form(Tin, 1, 0, 1); });
        g.Add(Mat.Leather, Ink, t => { t.Ribbon(new[] { T(-6, -21), T(1, -19), T(8.5, -20.5) }, 1.7, 1.9, 1.6).Form(Leather, 1, 1); foreach (double x in new[] { -3.5, .5, 4.5 }) t.Dot(T(x, -19.8), White); });
    }

    // Wallet on the hip, chain swinging under it.
    void Wallet()
    {
        double s = p.Chain + Math.Clamp(p.Drag * .5, -4, 5); Pt a = T(-7, 2), b = T(3, 2), m = Mix(a, b, .5) + new Pt(-s, 7.5 - Math.Abs(s) * .3).Rotate(p.Spin);
        g.Add(Mat.Leather, Ink, t => { t.Shape(new[] { T(-9.5, 0), T(-4, 0), T(-4, 5.5), T(-9.5, 5) }).Form(Leather, 1, 1); t.Stroke(Riot, T(-8, 2), T(-5.6, 4)); });
        var c = Curve(new[] { a, m, b }, 6); for (int i = 0; i < c.Count; i++) g.C.Set((int)Math.Floor(c[i].X), (int)Math.Floor(c[i].Y), i % 2 == 0 ? Bone : Rgba.Hex("B89A4C"));
    }

    void HeadPart()
    {
        // torn mohawk: every spike on its own, the tips arrive late
        g.Add(Mat.Hair, PunkLook.Hair.Line, t =>
        {
            var sp = new (double x, double y, double a, double len, double w)[] { (27, 15, -58, 13, 3.2), (24, 13, -74, 19, 3.7), (20, 12, -89, 23, 4.1), (15.5, 12, -105, 24, 4.2), (11, 14, -123, 21, 4), (7, 18, -146, 17, 3.7), (5, 23, -170, 12, 3.2) };
            foreach (var q in sp) { double sway = p.Hair * .6, to = 12 + (27 - q.x) * 1.2, a = q.a + sway + (to - q.a) * p.Flop * .92, len = q.len * (1 + p.Flop * .1); Pt b = HP(q.x, q.y + 2), mid = b + Dir(Turn + a - p.Flop * 30, len * .55), e = mid + Dir(Turn + a + sway * .7 + p.Flop * 34, len * .62); t.Ribbon(new[] { b, mid, e }, q.w, q.w * .8, .5); }
            t.Form(PunkLook.Hair, 1, 1, 1);
            foreach (var q in sp) { Pt b = HP(q.x, q.y + 1); double a = Turn + q.a + p.Hair * .6 + (12 + (27 - q.x) * 1.2 - q.a) * p.Flop * .92 - p.Flop * 30; t.Stroke(PunkLook.Hair.Dark, b, b + Dir(a + 9, q.len * .5)); }
        });
        g.Stamp(PunkLook.Head(p.Eye, p.Mouth), Neck + new Pt(p.HX, p.HY).Rotate(p.Spin), Turn, Mat.Fur, Ink);
    }

    void Arm(bool far)
    {
        Pt s = far ? ShF : ShN, e = far ? ElF : ElN, h = far ? HaF : HaN; Ramp r = far ? FurFar : Fur; var paw = far ? p.Far : p.Near; bool lid = far && p.HasLid;
        if (!far && !p.Sling && !p.Teeth && p.HasSword && !p.Knife && p.SwordBehind) Weapon();
        g.Add(Mat.Fur, r.Line, t => { t.Ribbon(new[] { s, Mix(s, e, .5), e, Mix(e, h, .5), h }, 3.9, 3.7, 3, 3.1, 2.5).Form(r, 1, 1, 1); });
        Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X); Pt w = h - u * 3.2;
        if (!far && !p.Sling && !p.Teeth && p.HasSword && !p.Knife && !p.SwordBehind) Weapon(); if (!far && p.Knife) g.Stamp(Switch, h + u * 1.5, Edge, Mat.Metal, Ink);
        Paw(h, u, paw, r, far);
        g.Add(Mat.Leather, Ink, t => { t.Shape(new[] { w - n * 3.4 - u * 1.6, w + n * 3.4 - u * 1.6, w + n * 3.4 + u * 1.4, w - n * 3.4 + u * 1.4 }).Form(Leather, 1, 1); t.Dot(w - n * 2, White); t.Dot(w + n * 1.5, White); });
        if (lid) { var c = PunkLook.Lid(12.5, p.LidS, p.LidA + p.Spin, p.LidT); g.Stamp(new Stamp(new(c.Width / 2.0, c.Height / 2.0), c), LidC, 0, Mat.Metal, Ink); }
    }
    void Weapon() { Pt u = Dir(Edge); g.Stamp(Katana, HaN + u * .5, Edge, Mat.Metal, Ink); }
    void Paw(Pt h, Pt u, PunkPaw paw, Ramp r, bool far)
    {
        if (paw == PunkPaw.Hidden) return; double a = Math.Atan2(u.Y, u.X) * 57.29578; Pt Q(double x, double y) => h + new Pt(x, y).Rotate(a); Ramp k = far ? SkinFar : Skin;
        g.Add(Mat.Skin, Ink, t =>
        {
            if (paw == PunkPaw.Fist) t.Disc(Q(1.4, 0), 3.5, 3.4).Form(k, 1, 1, 1);
            else if (paw == PunkPaw.Point) t.Disc(Q(1, 0), 3.2, 3.2).Shape(new[] { Q(2, -2.8), Q(9, -2.4), Q(9, -.6), Q(2, 0) }).Form(k, 1, 1);
            else { t.Disc(Q(1.4, 0), 3.2, 3.2); foreach (double q in new[] { -50.0, -17, 17, 50 }) t.Ribbon(new[] { Q(2, 0), Q(2, 0) + Dir(a + q, 4), Q(2, 0) + Dir(a + q * .8, 7) }, 1.2, 1.2, .6); t.Form(k, 1, 0); }
        });
    }
    /// <summary>Shoulder plate: half a hubcap with nails through it.</summary>
    void Pad()
    {
        double a = L + (Ang(ShN, ElN) - 90 - L) * .25; if (Math.Abs(Ang(ShN, ElN) - 90 - L) > 180) a = L; Pt Q(double x, double y) => ShN + new Pt(x, y).Rotate(a);
        g.Add(Mat.Metal, Ink, t => { foreach (double k in new[] { 196.0, 232, 268, 304 }) t.Shape(new[] { Q(0, 0) + Dir(a + k - 16, 5), Q(0, 0) + Dir(a + k, 10.5), Q(0, 0) + Dir(a + k + 16, 5) }); t.Form(Tin, 1, 0, 1); });
        g.Add(Mat.Metal, Ink, t => { t.Disc(Q(0, 0), 6, 5.6, a).Form(Tin, 2, 2, 1); for (int i = 0; i < 6; i++) t.Dot(Q(0, 0) + Dir(a + i * 60, 3.4), Iron); t.C.Ellipse(Q(0, 0), 1.6, 1.6, Riot); });
    }
}

/// <summary>Poses shared by all clips. A class of its own, so they exist before the clips do.</summary>
public static class PunkBase
{
    public static readonly PunkPose Stand = new();
    /// <summary>How he waits: sword arm in front, elbow tucked back, the point nosing forward; the lid on his other arm.</summary>
    public static readonly PunkPose Guard = Stand.With(p => { p.HipX = -6; p.HipY = -20; p.Lean = 30; p.HeadRot = -4; p.NX = -17; p.FX = 11; p.HNX = 9; p.HNY = 16; p.Blade = -14; p.HFX = 17; p.HFY = 3; p.LidS = .84; });
    /// <summary>On all fours, sword on his back, lid on his arm.</summary>
    public static readonly PunkPose Four = Stand.With(p => { p.Sling = true; p.HipX = -18; p.HipY = -21; p.Lean = 74; p.HX = 3; p.HY = -1; p.HeadRot = -16; p.NX = -32; p.FX = -18; p.NR = 8; p.FR = 0; p.GroundN = 1; p.GNX = 9; p.GNY = -2.5; p.GroundF = 1; p.GFX = 21; p.GFY = -2.5; p.Near = PunkPaw.Open; p.Far = PunkPaw.Open; p.TailA = 215; p.Curl = 70; p.LidS = .5; p.LidA = 40; p.Mouth = PunkMouth.Teeth; });
}
