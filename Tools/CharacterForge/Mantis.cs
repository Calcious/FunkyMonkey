using ForgeCore;
using static CharacterForge.MantisLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Tall, thin, still. Angles: 0 right, 90 down, 180 left, 270 up. Feet and hips are measured from the floor point, wrists from their shoulder.
/// A claw is a scythe hinged at the wrist: C 0 lies folded back along the forearm, C 1 is one straight line with it. S stretches the whole arm for a strike.
/// </summary>
public sealed class ManPose
{
    public double HipX = -4, HipY = -52, Lean = -4, HX = 0, HY = 0, HeadRot = 0, Spin = 0, OffX = 0, OffY = 0, Wide = 1;
    public double NX = -8, NY = 0, NR = 0, FX = 8, FY = 0, FR = 0, KneeN = -1, KneeF = -1;
    public double HNX = 23, HNY = 1, HFX = 30, HFY = -6, CN = 0, CF = 0, SN = 0, SF = 0;
    /// <summary>Four wings of the true form: 0 folded down the back, 1 wide open. Flap turns them.</summary>
    public double Wings = 0, Flap = 0;
    public double WindX = 0, WindY = 0, Fall = 1, Flutter = .3;
    public bool Flip = false, HeadFlip = false, NearBehind = false, FarFront = false, Mouth = false, Through = false, Watch = false, Bare = false;
    /// <summary>He carries the jacket over an arm that is not drawn as a sleeve; used while it comes off.</summary>
    public ManSuit Suit = ManSuit.Jacket; public ManGlass Glasses = ManGlass.On; public ManView View = ManView.Side, Face = ManView.Side;
    public Pt[][] Cloth; public Action<Fig, ManRig> Before, After;
    public ManPose With(Action<ManPose> f) { var p = (ManPose)MemberwiseClone(); p.Before = p.After = null; p.Cloth = null; f(p); return p; }
    public ManPose Copy() => (ManPose)MemberwiseClone();
    static readonly System.Reflection.FieldInfo[] D = typeof(ManPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    public static ManPose Mix(ManPose a, ManPose b, double t) { var p = (t < .5 ? a : b).With(_ => { }); foreach (var f in D) { double x = (double)f.GetValue(a), y = (double)f.GetValue(b); f.SetValue(p, x + (y - x) * t); } return p; }
}

/// <summary>Coat tails, antennae and tie are chains with weight: they arrive after him.</summary>
public static class ManCloth
{
    public const int Links = 7; const double Gravity = .066, Air = .94;
    public static void Run(ManPose[] poses, int fps, bool loop)
    {
        int n = poses.Length, sub = Math.Clamp((int)Math.Round(100.0 / fps), 4, 9); var hang = poses.Select(p => p == null ? null : ManRig.Measure(p).Hangs()).ToArray(); int first = Array.FindIndex(hang, h => h != null); if (first < 0) return; Pt[][] now = null, old = null;
        void Reset(int i) { now = hang[i].Select(h => Enumerable.Range(0, Links).Select(j => h.Root + Dir(h.Dir, h.Length * j / (Links - 1))).ToArray()).ToArray(); old = now.Select(c => (Pt[])c.Clone()).ToArray(); for (int k = 0; k < 90; k++) Step(hang[i], hang[i], 1, poses[i], k * .01); }
        void Step(Hang[] a, Hang[] b, double t, ManPose p, double clock)
        {
            for (int s = 0; s < now.Length; s++)
            {
                var c = now[s]; var o = old[s]; Hang x = a[s], y = b[s]; double dir = x.Dir + Joints.Wrap(y.Dir - x.Dir, -180) * t, len = (x.Length + (y.Length - x.Length) * t) / (Links - 1), stiff = x.Stiff + (y.Stiff - x.Stiff) * t; Pt shift = Mix(x.Root, y.Root, t) - c[0]; c[0] = o[0] = c[0] + shift; Pt want = Dir(dir, len);
                for (int j = 1; j < Links; j++)
                {
                    c[j] += shift * .5; o[j] += shift * .5; Pt v = (c[j] - o[j]) * (s is 4 or 5 ? .86 : Air); o[j] = c[j]; Pt q = c[j] + v + new Pt(p.WindX * .05, Gravity * y.Weight * p.Fall + p.WindY * .05 + Math.Sin(clock * 9 - j * .8 + s * 1.7) * p.Flutter * .02 * j); q += (c[j - 1] + want - q) * (stiff * (1.25 - j * .1));
                    Pt d = q - c[j - 1]; double l = Math.Max(.001, d.Length); q = c[j - 1] + d * (len / l); if (q.Y > ManRig.Ground - 2 && !p.Through) q = q with { Y = ManRig.Ground - 2 }; c[j] = q;
                }
            }
        }
        Reset(first); double time = 0;
        for (int pass = 0; pass < (loop ? 4 : 1); pass++) for (int i = 0; i < n; i++)
        {
            if (hang[i] == null) continue; int b = loop ? (i + n - 1) % n : Math.Max(0, i - 1);
            if (hang[b] == null || Math.Abs(poses[b].OffX - poses[i].OffX) > 500 || poses[b].Flip != poses[i].Flip || poses[b].View != poses[i].View || poses[b].HeadFlip != poses[i].HeadFlip) { Reset(i); poses[i].Cloth = now.Select(c => (Pt[])c.Clone()).ToArray(); continue; }
            if (i != b || loop) for (int k = 1; k <= sub; k++) { double clock = loop ? (i * sub + k) * Math.PI * 2 * Math.Max(1, Math.Round(n * sub * .09 / (Math.PI * 2))) / (n * sub * 9) : time += .01; Step(hang[b], hang[i], k / (double)sub, poses[i], clock); }
            poses[i].Cloth = now.Select(c => (Pt[])c.Clone()).ToArray();
        }
    }
}

public sealed class ManRig
{
    /// <summary>Wide enough for a claw that reaches 192 px. 20 frames of it are 8000 px, the importer's limit is 8192.</summary>
    public const int W = 400, H = 176, Ground = 168, CX = 200;
    const double Thigh = 26, Shin = 25, Upper = 19, Lower = 23, Claw = 33, Long = 1.19;
    readonly ManPose p; readonly Fig g = new(W, H);
    public Pt Hip, Nape, ShN, ShF, ElN, ElF, HaN, HaF, TipN, TipF, FootN, FootF; double edgeN, edgeF;
    ManRig(ManPose q) => p = q;
    Pt O => new(CX + p.OffX, Ground + p.OffY);
    double L => p.Lean + p.Spin;
    bool Side => p.View == ManView.Side; bool Torn => p.Suit == ManSuit.Torn;
    public Pt T(double x, double y) => Hip + new Pt(x * p.Wide, y < 0 ? y * Long : y).Rotate(L);
    double Turn => Math.Round((p.HeadRot + p.Spin + p.Lean * .3) / 4) * 4;
    public Pt HP(double x, double y) { Pt q = new Pt(x, y) - NeckAt; if (p.HeadFlip) q = q with { X = -q.X }; return Nape + q.Rotate(Turn); }

    public static Fig Draw(ManPose pose)
    {
        var r = new ManRig(pose); r.Solve(); pose.Before?.Invoke(r.g, r); r.Paint(); r.g.ClearBelow(Ground);
        r.g.Rim(m => m switch { Mat.Cloth or Mat.Pants => White, Mat.Skin => Rgba.Hex("D4FF98"), Mat.Leather => Champagne, _ => Rgba.Clear }, -1, 0); r.g.Rim(m => m switch { Mat.Cloth or Mat.Pants => Rgba.Hex("CDB07A"), Mat.Leather => Rgba.Hex("8A6A2C"), _ => Rgba.Clear }, 1, 0);
        r.g.Finish(Ink); pose.After?.Invoke(r.g, r); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (x == 0 || y == 0 || x == W - 1 || y == H - 1) r.g.C.Px[y * W + x] = Rgba.Clear; return pose.Flip ? r.g.Flipped() : r.g;
    }
    public static ManRig Measure(ManPose pose) { var r = new ManRig(pose); r.Solve(); return r; }

    void Solve()
    {
        Hip = O + new Pt(p.HipX, p.HipY); Nape = T(Side ? 2.4 : 0, -34) + new Pt(p.HX, p.HY - 7).Rotate(p.Spin + p.Lean * .4); double w = Side ? 5.4 : 8; ShN = T(-w, -28); ShF = T(w + (Side ? .6 : 0), -28);
        (ElN, HaN) = Joints.Arm(ShN, ShN + new Pt(p.HNX, p.HNY).Rotate(p.Spin), Upper * (1 + p.SN * .3), Lower * (1 + p.SN), L);
        if (Side) (ElF, HaF) = Joints.Arm(ShF, ShF + new Pt(p.HFX, p.HFY).Rotate(p.Spin), Upper * (1 + p.SF * .3), Lower * (1 + p.SF), L);
        else { Pt F(Pt q) => new(2 * ShF.X - q.X, q.Y); var (e, h) = Joints.Arm(ShF, F(ShF + new Pt(p.HFX, p.HFY).Rotate(p.Spin)), Upper, Lower, -L); ElF = F(e); HaF = F(h); }
        // from the front the near arm is the one on the left, so its claw folds to the left
        edgeN = Ang(ElN, HaN) + (1 - p.CN) * 164 * (Side ? 1 : 1); edgeF = Ang(ElF, HaF) + (1 - p.CF) * 164 * (Side ? 1 : -1); TipN = HaN + Dir(edgeN, Claw * (1 + p.SN * 1.1)); TipF = HaF + Dir(edgeF, Claw * (1 + p.SF * 1.1));
    }

    // ---- everything that hangs ------------------------------------------------------------------------------------------
    public Hang[] Hangs()
    {
        double s = p.Spin, k = Side ? 1 : 0; var o = new List<Hang>();
        // four coat tails like the wing cases of an insect, two antennae, the tie
        foreach (var (x, y, d, l) in Side ? new[] { (-4.6, -4.0, 122.0, 54.0), (-4, -2, 113, 47), (-2, -4, 117, 50), (0, -2, 108, 42) } : new[] { (-5.0, -4.0, 104.0, 40.0), (-2, -3, 95, 41), (2, -3, 85, 41), (5, -4, 76, 40) }) o.Add(new(T(x, y), d + s + p.Lean * .5, l, .06, 1));
        double h = Turn; if (p.Face == ManView.Side) foreach (var (x, y, d, l) in new[] { (14.0, 5.4, 190.0, 38.0), (23, 5, 203, 48) }) { double e = Torn ? d + 8 : d + Math.Max(0, h - 24) * 1.9; o.Add(new(HP(x, y), p.HeadFlip ? 180 - e + h : e + h, l, Torn ? .1 : .085, Torn ? .2 : .9)); }
        else foreach (var (x, y, d, l) in new[] { (12.0, 8.0, 232.0, 24.0), (20, 8, 308, 24) }) o.Add(new(HP(x, y), d + h, l, .22, .5));
        o.Add(new(T(k * 2.6, -27), 88 + s + p.Lean * .6, 18, .1, 1)); return o.ToArray();
    }
    Pt[] Chain(int i) => (p.Cloth ??= Hangs().Select(h => Enumerable.Range(0, ManCloth.Links).Select(j => h.Root + Dir(h.Dir, h.Length * j / (ManCloth.Links - 1))).ToArray()).ToArray())[i];

    void Paint()
    {
        bool back = p.View == ManView.Back; if (Torn && !back) { Wing(true, true); Wing(true, false); Wing(false, true); Wing(false, false); }
        if (p.Suit == ManSuit.Jacket && !back) { Tail(2); Tail(3); Tail(0); Tail(1); } if (Torn) Abdomen(); if (!p.FarFront && !back) Arm(true); if (p.NearBehind || back) { Arm(false); if (back) Arm(true); }
        Leg(true); Leg(false); if (!back) { Plate(2); Trunk(); Plate(1); Plate(0); } else { Trunk(); Plate(0); Plate(1); Plate(2); }
        Belt(); if (back && p.Suit == ManSuit.Jacket) { Tail(0); Tail(3); Tail(1); Tail(2); } if (!back) Tie(); if (back) { Record(true); Record(false); } else if (Side) Record(true); Neck(); Collar(); HeadPart();
        if (p.FarFront && !back) Arm(true); if (!Side && !back) Record(true); if (!p.NearBehind && !back) Arm(false); if (!back) Record(false);
    }

    void Tail(int i)
    {
        var c = Chain(i); bool far = i > 1 && p.View != ManView.Back; Ramp r = far ? SuitFar : Suit;
        g.Add(Mat.Cloth, r.Line, t => { t.Ribbon(c, 2.4, 3.6, 4.2, 4.2, 3.6, 2.4, .3).Form(r, 1, 2); for (int k = 1; k + 1 < c.Length; k++) { Pt d = c[k + 1] - c[k]; d *= 1 / Math.Max(.1, d.Length); Pt n = new(-d.Y, d.X); double w = new[] { 2.8, 3.4, 3.4, 2.8, 1.6, .2 }[k - 1], z = new[] { 3.4, 3.4, 2.8, 1.6, 0, 0 }[k - 1]; t.Stroke(far ? GoldFar.Mid : Gold.Mid, c[k] + n * w, c[k + 1] + n * z); } t.Stroke(r.Dark, c[1], c[2], c[3], c[4]); });
    }
    void Abdomen()
    {
        double s = L; Pt a = T(-3, -1), b = T(-13, 7), c = T(-24, 12), d = T(-34, 9 + Math.Sin(p.Flap * .1) * 2); g.Add(Mat.Skin, Skin.Line, t => { t.Ribbon(new[] { a, b, c, d }, 5.4, 6, 4.6, .8).Form(Skin, 1, 2, 1); foreach (double u in new[] { .2, .38, .55, .72, .86 }) { var q = Curve(new[] { a, b, c, d }, 8); int k = (int)(u * (q.Count - 2)); Pt e = q[k + 1] - q[k]; e *= 1 / Math.Max(.1, e.Length); Pt n = new(-e.Y, e.X); t.Stroke(Shell.Mid, q[k] - n * 6, q[k] + e * 1.4, q[k] + n * 6); } });
    }
    /// <summary>A front wing is a narrow leaf, a hind wing a wide torn fan. Folded, all four lie down his back.</summary>
    void Wing(bool far, bool hind)
    {
        double o = p.Wings, open = far ? (hind ? 338 : 306) : (hind ? 204 : 236), shut = hind ? 128 : 118, a = shut + (open - shut) * o + p.Flap * (far ? -1 : 1) * (hind ? .7 : 1) + p.Spin + p.Lean * .5; if (far && o < .35) return; Pt root = T(far ? 1 : -3, hind ? -20 : -25); double len = (hind ? 62 : 80) * (.72 + .28 * o), wid = (hind ? 27 : 12) * (.35 + .65 * o), side = far ? 1 : -1;
        Pt u = Dir(a), n = new Pt(-u.Y, u.X) * side; Pt Q(double x, double y) => root + u * (x * len) + n * (y * wid); Ramp r = hind ? far ? VeilFar : Veil : far ? SkinFar : Skin;
        g.Add(hind ? Mat.Hair : Mat.Skin, hind ? r.Line : Shell.Line, t =>
        {
            if (hind)
            {
                t.Shape(new[] { Q(0, 0), Q(.3, -.12), Q(.7, -.14), Q(1, .02), Q(.97, .3), Q(.88, .34), Q(.86, .62), Q(.74, .58), Q(.7, .86), Q(.56, .74), Q(.5, 1), Q(.36, .82), Q(.24, .9), Q(.1, .5) }).Form(r, 1, 1); foreach (double k in new[] { .1, .3, .5, .7, .9 }) t.Stroke(r.Dark, Q(0, 0), Q(.98 - k * .56, k * .92)); foreach (double k in new[] { .35, .58, .8 }) t.Stroke(r.Light, Q(k, 0), Q(k * .82, .35), Q(k * .6, .6));
                t.Cut(new[] { Q(.62, .3), Q(.72, .34), Q(.66, .46) }); t.Cut(new[] { Q(.36, .5), Q(.44, .56), Q(.36, .66) }); t.Stroke(far ? GoldFar.Mid : Gold.Mid, Q(0, 0), Q(.3, -.1), Q(.7, -.12), Q(1, .02));
            }
            else { t.Shape(new[] { Q(0, -.15), Q(.35, -.5), Q(.75, -.4), Q(1, .1), Q(.9, .5), Q(.78, .48), Q(.72, .7), Q(.4, .66), Q(.1, .3) }).Form(r, 1, 2, 1); t.Stroke(Shell.Mid, Q(.04, 0), Q(.94, .1)); foreach (double k in new[] { .25, .42, .58, .74 }) { t.Stroke(r.Dark, Q(k, .05), Q(k + .1, .5)); t.Stroke(r.Dark, Q(k, 0), Q(k + .1, -.36)); } t.Stroke(far ? GoldFar.Light : Gold.Light, Q(0, -.12), Q(.35, -.46), Q(.75, -.36), Q(1, .1)); }
        });
    }

    void Leg(bool far)
    {
        bool dim = far && Side; Ramp r = dim ? SuitFar : Suit, s = dim ? SkinFar : Skin, gd = dim ? GoldFar : Gold; double hx = Side ? 2.6 : 4; Pt hip = T(far ? hx : -hx, 0); double rot = (far ? p.FR : p.NR) + p.Spin; Pt foot = O + new Pt(far ? p.FX : p.NX, far ? p.FY : p.NY); if (p.Spin != 0) foot = Hip + (foot - Hip).Rotate(p.Spin);
        double m = Side ? 1 : far ? 1 : -1; Pt heel = new Pt(-3 * (Side ? 1 : 0), -5).Rotate(rot), goal = foot + heel; var (knee, ank) = Ik(hip, goal, Thigh, Shin, Side ? far ? p.KneeF : p.KneeN : far ? -1 : 1); foot = ank - heel; if (far) FootF = foot; else FootN = foot; Pt F(double x, double y) => foot + new Pt(x * (Side ? 1 : m * .6), y).Rotate(rot);
        Pt d = ank - knee; d *= 1 / Math.Max(1, d.Length); Pt n = new(-d.Y, d.X);
        g.Add(Mat.Skin, s.Line, t => t.Ribbon(new[] { Mix(knee, ank, .3), Mix(knee, ank, .7), ank + d }, 2, 1.7, 1.6).Form(s, 1, 1));
        // pointed shoe: gold cap, dark sole
        g.Add(Mat.Leather, Ink, t => { t.Shape(new[] { F(-5.4, 0), F(-5.6, -3), F(-5, -5.4), F(-1.4, -6), F(2, -3.6), F(7, -2.4), F(12.4, -1.4), F(12, 0) }).Form(r, 1, 1); t.Paint(new[] { F(6, -5), F(14, -3), F(14, 1), F(5.6, 1) }, gd.Mid); t.Stroke(gd.Hi, F(7, -2.2), F(9, -1.6)); t.Stroke(Glass, F(-6, -.6), F(-2.4, -.6)); t.Stroke(r.Dark, F(-2, -.6), F(5, -.6)); });
        // trouser with a knife-sharp crease, wide at the hem, gold band
        bool rag = Torn; Pt hem = Mix(knee, ank, rag ? .22 : .6);
        g.Add(Mat.Pants, r.Line, t =>
        {
            t.Ribbon(new[] { hip, Mix(hip, knee, .5), knee, Mix(knee, hem, .5), hem }, 4.4, 4, 3, 3.1, rag ? 3 : 3.8).Form(r, 1, 2); Pt k = knee - n * .4; t.Stroke(r.Dark, Mix(hip, knee, .25), k, hem); if (rag) for (int i = -1; i < 2; i++) t.Shape(new[] { hem + n * (i * 3 - 1.4) - d, hem + n * (i * 3) + d * 4, hem + n * (i * 3 + 1.4) - d }).Form(r, 1, 0);
            else { t.Stroke(gd.Mid, hem - n * 6 - d * 1, hem + n * 6 - d * 1); t.Stroke(gd.Dark, hem - n * 6, hem + n * 6); }
        });
    }
    /// <summary>Plates of armor cut like the skirt of a jacket, laced in gold. 0 near, 1 middle, 2 far.</summary>
    void Plate(int i)
    {
        if (p.Suit == ManSuit.Vest || Torn && i != 1) return; bool far = i == 2 && Side; Ramp r = far ? SuitFar : Suit, gd = far ? GoldFar : Gold; bool back = p.View == ManView.Back; double x = Side ? new[] { -4.6, 1.8, 7.0 }[i] : new[] { -6.0, 0, 6 }[i], w = 2.9, h = Torn ? 9 : 11 - (i == 1 ? 1 : 0), lift = Math.Clamp(-p.Lean * .35 + (x * 2.6), -30, 30); Pt a = T(x, -1); Pt u = Dir(90 + L - lift + (Side ? 0 : 0)), n = new(-u.Y, u.X); Pt Q(double q, double y) => a + n * -q + u * y;
        g.Add(Mat.Cloth, r.Line, t => { if (Torn) t.Shape(new[] { Q(-w, 0), Q(w, 0), Q(w + .6, h * .6), Q(1, h * .5), Q(-1, h), Q(-w - .4, h * .7) }).Form(r, 1, 1); else t.Shape(new[] { Q(-w, -1), Q(w, -1), Q(w + 1.4, h - 2), Q(0, h + 1.4), Q(-w - 1.4, h - 2) }).Form(r, 1, 1); foreach (double y in new[] { 2.6, 5.6 }) { t.Stroke(r.Dark, Q(-6, y + 1), Q(6, y + 1)); if (!Torn) { t.Dot(Q(-2, y), gd.Mid); t.Dot(Q(0, y), gd.Mid); t.Dot(Q(2, y), gd.Mid); } } if (!Torn) { t.Stroke(gd.Mid, Q(-6, h - 2.4), Q(0, h + .8), Q(6, h - 2.4)); } });
    }
    void Trunk()
    {
        bool back = p.View == ManView.Back; double f = Side ? 1 : 0;
        if (Torn)
        {
            // the long thorax itself, rags of the shirt on it
            g.Add(Mat.Skin, Skin.Line, t => { t.Shape(new[] { T(-3, -34), T(-7, -29), T(-6, -20), T(-3.6, -9), T(-5.4, 1), T(5.6, 1), T(4, -9), T(6.6, -20), T(7, -29), T(4, -34) }).Form(Skin, 1, 3, 1); foreach (double y in new[] { -24.0, -19, -14, -9, -4 }) t.Stroke(Shell.Mid, T(-7, y - 1), T(1, y + 1), T(7, y - 1)); t.Stroke(Skin.Hi, T(-1, -30), T(-.6, -10)); });
            g.Add(Mat.Cloth, Suit.Line, t => { t.Shape(new[] { T(-3, -34), T(-7.6, -29), T(-7, -20), T(-4, -14), T(-4.6, -19), T(-1.4, -16), T(-2.6, -23), T(0, -26), T(-1, -34) }).Form(Suit, 1, 2); t.Stroke(Gold.Mid, T(-1, -34), T(0, -26), T(-2.6, -23)); }); g.Add(Mat.Cloth, SuitFar.Line, t => t.Shape(new[] { T(4, -34), T(7.4, -29), T(7, -22), T(4.6, -25), T(3.4, -30) }).Form(SuitFar, 1, 1)); return;
        }
        if (p.Suit == ManSuit.Vest)
        {
            g.Add(Mat.Cloth, Suit.Line, t => t.Shape(new[] { T(-3, -34), T(-7, -30), T(-6.4, -20), T(-4.6, -9), T(-5.6, 2), T(5.8, 2), T(5, -9), T(7, -20), T(7, -30), T(4, -34) }).Form(Suit, 1, 2));
            g.Add(Mat.Leather, Dark.Line, t =>
            {
                if (back) { t.Shape(new[] { T(-5, -31), T(-6.6, -20), T(-5, -9), T(-6, 2), T(6, 2), T(5, -9), T(6.6, -20), T(5, -31) }).Form(Dark, 1, 1); t.Stroke(Gold.Mid, T(-3, -10), T(3, -10)); return; }
                t.Shape(new[] { T(f * 1 - 5, -31), T(-6.8, -20), T(-5, -9), T(-6, 1), T(1.4, 4), T(6.2, 1), T(5.2, -9), T(7, -20), T(5.4, -30), T(f * 2.6, -19) }).Form(Dark, 1, 1); t.Stroke(Gold.Mid, T(f * 1 - 4, -31), T(f * 2.6, -19), T(5.4, -30)); t.Stroke(Gold.Dark, T(f * 2.6, -19), T(f * 2, 3)); foreach (double y in new[] { -15.0, -10, -5 }) t.Dot(T(f * 3 - 1.6, y), Gold.Light); t.Stroke(Dark.Hi, T(-4.6, -26), T(-5, -18)); t.Stroke(Gold.Mid, T(-5, -7), T(-1, -6));
            }); return;
        }
        g.Add(Mat.Cloth, Suit.Line, t =>
        {
            t.Shape(new[] { T(-3, -34), T(-7.6, -30), T(-7.4, -20), T(-5, -9), T(-6.4, 1), T(6.6, 1), T(5.2, -9), T(7.8, -20), T(7.8, -30), T(4, -34) }).Form(Suit, 1, 2);
            if (back) { t.Stroke(Suit.Dark, T(0, -33), T(0, 0)); t.Stroke(Gold.Mid, T(-6, -9), T(0, -7), T(6, -9)); t.Stroke(Gold.Mid, T(-8, -27), T(0, -24), T(8, -27)); foreach (double y in new[] { -20.0, -16, -12 }) { t.Dot(T(-3, y), Gold.Mid); t.Dot(T(3, y), Gold.Mid); } return; }
            // black shirt in a deep V, sharp lapels with gold edges
            t.Paint(new[] { T(f - 2.4, -35), T(f * 2 + 3.4, -35), T(f * 3.4, -14) }, Glass); t.Paint(new[] { T(f - 3.4, -34), T(f - 5.4, -26), T(f - 3, -25), T(f * 3, -13), T(f - 1.4, -34) }, Suit.Light); t.Stroke(Gold.Mid, T(f - 5.4, -26), T(f - 3, -25), T(f * 3 - .6, -13.6)); t.Stroke(Gold.Dark, T(f - 1.2, -33), T(f * 3.2, -15)); t.Stroke(Gold.Mid, T(f + 5.4, -33), T(f * 3.6, -14));
            // laced bands of a cuirass over the narrow waist
            foreach (double y in new[] { -11.0, -7.4, -3.8 }) { t.Stroke(Suit.Dark, T(-8, y), T(1, y + 1), T(8, y)); for (double x = -5; x < 7; x += 2.4) t.Dot(T(x, y - 1), Gold.Mid); } t.Stroke(Suit.Dark, T(-5.6, -24), T(-4, -14));
        });
    }
    void Belt()
    {
        if (Torn) return; g.Add(Mat.Gold, Gold.Line, t => { t.Ribbon(new[] { T(-6, -.6), T(0, .4), T(6.6, -.6) }, 1.5, 1.7, 1.5).Form(Gold, 1, 1); }); if (p.View == ManView.Back) return; Pt c = T(Side ? 2 : 0, .2); g.Add(Mat.Gold, Gold.Line, t => t.C.Ellipse(c, 3, 3, (u, v) => Disc(u, v, 3, 40, Gold, Glass)));
    }
    void Tie()
    {
        if (Torn) return; var c = Chain(6); if (p.Suit == ManSuit.Vest) c = c.Take(4).ToArray(); g.Add(Mat.Leather, Gold.Line, t => { t.Ribbon(c, .9, 1.5, 1.8, 2, 2.2, 1.6, .3).Form(Gold, 1, 1); t.Dot(c[1], Gold.Dark); t.Dot(c[2] + new Pt(1, 0), Gold.Dark); });
    }
    void Neck() => g.Add(Mat.Skin, Skin.Line, t => t.Ribbon(new[] { T(Side ? 1.6 : 0, -30), Mix(T(Side ? 1.6 : 0, -33), Nape, .5) - new Pt(Side ? .8 : 0, 0), Nape + (HP(NeckAt.X, NeckAt.Y - 3) - Nape) }, 3.2, 2.4, 2.6).Form(Skin, 1, 2));
    void Collar()
    {
        if (Torn) return; if (p.View == ManView.Back) { g.Add(Mat.Cloth, Suit.Line, t => { t.Shape(new[] { T(-5, -32), T(-4.6, -38), T(4.6, -38), T(5, -32) }).Form(Suit, 1, 1); t.Stroke(Gold.Mid, T(-5, -38), T(5, -38)); }); return; }
        double m = Side ? 1.6 : 0; g.Add(Mat.Cloth, Suit.Line, t => { t.Shape(new[] { T(m + 1.4, -31), T(m + 2.8, -38), T(m + 5.4, -36), T(m + 4.4, -31) }).Form(SuitFar, 1, 1); }); g.Add(Mat.Cloth, Suit.Line, t => { t.Shape(new[] { T(m - .6, -29), T(m - 3, -38.4), T(m - 6.4, -36), T(m - 5.4, -31) }).Form(Suit, 1, 1); t.Stroke(Gold.Mid, T(m - 6, -36.4), T(m - 3, -38)); });
    }
    void HeadPart()
    {
        void Feeler(int i) { var c = Chain(i); g.Add(Mat.Skin, Shell.Line, t => { t.Ribbon(c, 1.5, 1.4, 1.1, .9, .8, .7, .4).Form(Shell, 1, 0); t.Stroke(i == 4 ? Skin.Mid : Shell.Light, c[1], c[2], c[3], c[4], c[5]); }); if (p.Face != ManView.Side) return; g.C.Set((int)c[1].X, (int)c[1].Y, GoldC); g.C.Set((int)c[1].X, (int)c[1].Y + 1, DeepGold); }
        Feeler(5); if (p.Face != ManView.Back) Feeler(4); g.Stamp(Head(p.Face, p.Glasses, p.Mouth), Nape, Turn, Mat.Skin, Skin.Line, p.HeadFlip); if (p.Face == ManView.Back) Feeler(4);
        if (p.Face == ManView.Side) { foreach (var (x, k) in new[] { (17.6, Shell.Light), (23.4, Shell.Mid) }) { Pt a = HP(x, 6.6); g.C.Set((int)a.X, (int)a.Y, k); g.C.Set((int)a.X + 1, (int)a.Y, k); } }
    }

    void Record(bool far)
    {
        if (p.Suit == ManSuit.Vest || Torn && far) return; Pt s = far ? ShF : ShN; bool dim = far && Side; Pt c = s + new Pt(far ? 3 : -3, -2.4).Rotate(L); double rx = Side ? far ? 6.4 : 9 : 7.6, ry = Side ? far ? 8.6 : 9.8 : 8.2;
        g.Add(Mat.Gold, Gold.Line, t => { t.C.Ellipse(c, rx, ry, (u, v) => Disc(u, v, ry, -125 + L * 2, dim ? GoldFar : Gold, dim ? Shell.Dark : DarkGreen), L + (far ? 8 : -8)); if (Torn) t.Cut(new[] { c + new Pt(-1, 0), c + new Pt(3, -4), c + new Pt(1, -7), c + new Pt(5, -12), c + new Pt(14, -8), c + new Pt(12, 6) }); });
    }
    void Arm(bool far)
    {
        Pt s = far ? ShF : ShN, e = far ? ElF : ElN, h = far ? HaF : HaN; bool dim = far && !p.FarFront && Side; Ramp r = dim ? SuitFar : Suit, k = dim ? SkinFar : Skin, gd = dim ? GoldFar : Gold; double c = far ? p.CF : p.CN, st = far ? p.SF : p.SN; Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new Pt(-u.Y, u.X) * (!Side && far ? -1 : 1);
        bool folded = c < .5; if (!folded) Scythe(far, dim);
        // upper arm
        Ramp up = Torn ? k : r; g.Add(Torn ? Mat.Skin : Mat.Cloth, up.Line, t => { t.Ribbon(new[] { s, Mix(s, e, .5), e }, 3.8, 3.8, 3).Form(up, 1, 2); if (!Torn) t.Stroke(r.Dark, Mix(s, e, .5) + n, e); });
        // forearm: thick in the middle like the thigh of a mantis, spines on the inside, sleeve to two thirds
        g.Add(Mat.Skin, k.Line, t => { t.Ribbon(new[] { e, Mix(e, h, .35), Mix(e, h, .7), h }, 2.8, 4.4, 3.4, 2.2).Form(k, 1, 2, 1); double l = (h - e).Length; for (double q = .3; q < .95; q += 5 / Math.Max(12, l)) { Pt a = Mix(e, h, q) + n * 3; t.Shape(new[] { a - u * 1.2, a + n * 3, a + u * 1.2 }).Form(k, 1, 0); } });
        if (!Torn)
        {
            double cut = Math.Min(.66, 15 / Math.Max(1, (h - e).Length)); Pt z = Mix(e, h, cut); g.Add(Mat.Cloth, r.Line, t => { t.Disc(e, 3, 3).Ribbon(new[] { e, Mix(e, z, .5), z }, 3, 4.8, 4.4).Form(r, 1, 2); }); g.Add(Mat.Gold, gd.Line, t => t.Ribbon(new[] { z - u * .8, z + u * 1.6 }, 4.8, 4.8).Form(gd, 1, 1)); if (p.Watch && !far) { Pt w = z + u * 3.6; g.Add(Mat.Gold, gd.Line, t => { t.Disc(w, 2.6, 2.6).Form(gd, 1, 1); t.Dot(w, White); }); }
        }
        if (folded) Scythe(far, dim);
        // small quick fingers beside the hinge
        Pt Q(double x, double y) => h + u * x + n * y; g.Add(Mat.Skin, k.Line, t => { t.Disc(h, 2.5, 2.5); if (c < .7) t.Ribbon(new[] { Q(1, -1), Q(4, -1.8), Q(6.4, -.6) }, 1.1, 1, .5).Ribbon(new[] { Q(1, 1), Q(3.8, 1.2), Q(5.4, 2.6) }, 1, .9, .5); t.Form(k, 1, 1); }); g.C.Set((int)h.X, (int)h.Y, gd.Mid);
    }
    void Scythe(bool far, bool dim)
    {
        Pt h = far ? HaF : HaN; double a = far ? edgeF : edgeN, len = Claw * (1 + (far ? p.SF : p.SN) * 1.1), side = !Side && far ? -1 : 1; Pt u = Dir(a), n = new Pt(-u.Y, u.X) * side; Pt Q(double x, double y) => h + u * (x * len) + n * y; Ramp r = dim ? Ramp.Of("12301C", "24562C", "4F9440", "A0CC74", "D8F8A0") : Blade, gd = dim ? GoldFar : Gold; double bow = 4 + (len - Claw) * .02;
        g.Add(Mat.Skin, r.Line, t =>
        {
            t.Ribbon(new[] { Q(0, 0), Q(.3, -bow), Q(.68, -bow * .8), Q(1, bow * .7) }, 2.6, 3, 2.3, .25); for (double q = .2; q < .74; q += 4.6 / len) { double y = -bow + 2.2 + Math.Abs(q - .4) * 3; t.Shape(new[] { Q(q, y - 1), Q(q + 2.4 / len, y + 2.8), Q(q + 3.4 / len, y - 1) }); }
            t.Form(r, 1, 1); t.Stroke(r.Dark, Q(.05, 1), Q(.3, -bow + 1.4), Q(.66, -bow * .8 + 1.2)); t.Stroke(r.Hi, Q(.12, -bow * .6 - 1.4), Q(.3, -bow - 1.6), Q(.62, -bow * .9 - 1.2));
            // the last third is gilded
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (t.In(x, y)) { Pt d = new Pt(x + .5, y + .5) - h; double q = (d.X * u.X + d.Y * u.Y) / len; if (q > .66) t.C.Set(x, y, q > .92 ? gd.Hi : t.C.Get(x, y) == r.Dark ? gd.Dark : t.C.Get(x, y) == r.Mid ? gd.Mid : gd.Light); }
        });
    }
}
