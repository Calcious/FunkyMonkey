using ForgeCore;
using static CharacterForge.FlamingoLook;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum PopHand { Soft, Snap, Fist }
public enum PopFan { Hip, Near, Far, None }

/// <summary>
/// A dancer. Angles: 0 right, 90 down, 180 left, 270 up. Feet are measured from the floor point (the ball of the foot), hands from their shoulder.
/// A leg stands on its foot (Up 0) or hangs from the hip in a direction (Up 1), and goes from one to the other on an arc, as a leg does.
/// </summary>
public sealed class PopPose
{
    public double HipX = -3, HipY = -40.6, Lean = -2, HX = 0, HY = 0, HeadRot = 0, Spin = 0, OffX = 0, OffY = 0, Wide = 1;
    public double NX = -3, NY = 0, NR = 0, FX = 10, FY = 0, FR = 0, UpN = 0, AN = 90, EN = 1, UpF = 0, AF = 90, EF = 1, PointN = 44, PointF = 44;
    public double HNX = -1, HNY = 12.5, HFX = 13, HFY = 13;
    /// <summary>Wings: how far the plumes on each arm are spread.</summary>
    public double ON = .2, OF = .2;
    /// <summary>What the air does to plumes and crest. Fall is their weight.</summary>
    public double WindX = 0, WindY = 0, Fall = 1, Flutter = .4;
    public double FanOpen = 0, FanA = -30, Glow = 0, Dark = 0;
    /// <summary>Lock 1 nails the hub of the fan to a point over the floor, whatever the body does; the far hand holds it by a grip of this length.</summary>
    public double Lock = 0, HubX = 33.5, HubY = -84.5, Grip = 0;
    public bool Flip = false, HeadFlip = false, NearBehind = false, FarFront = false, BeakOpen = false, Slipped = false, Through = false, FarLegFront = false, HeadBehind = false;
    public PopHand Near = PopHand.Soft, Far = PopHand.Soft; public PopEye Eye = PopEye.Cool; public PopView View = PopView.Side, Face = PopView.Side; public PopFan Fan = PopFan.Hip;
    public Pt[][] Cloth; public Action<Fig, PopRig> Before, After;
    public PopPose With(Action<PopPose> f) { var p = (PopPose)MemberwiseClone(); p.Before = p.After = null; p.Cloth = null; f(p); return p; }
    static readonly System.Reflection.FieldInfo[] D = typeof(PopPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    public static PopPose Mix(PopPose a, PopPose b, double t)
    { var p = (t < .5 ? a : b).With(_ => { }); foreach (var f in D) { double x = (double)f.GetValue(a), d = (double)f.GetValue(b) - x; if (f.Name == "FanA") d = Joints.Wrap(d, -180); f.SetValue(p, x + d * t); } if (a.UpN < .01) p.AN = b.AN; if (b.UpN < .01) p.AN = a.AN; if (a.UpF < .01) p.AF = b.AF; if (b.UpF < .01) p.AF = a.AF; if (a.UpN < .01 && b.UpN < .01) p.AN = 90; return p; }
}

/// <summary>Plumes are chains with weight: they arrive after the arm that carries them.</summary>
public static class PopCloth
{
    public const int Links = 6; const double Gravity = .07, Air = .94;
    public static void Run(PopPose[] poses, int fps, bool loop)
    {
        int n = poses.Length, sub = Math.Clamp((int)Math.Round(100.0 / fps), 4, 9); var hang = poses.Select(p => p == null ? null : PopRig.Measure(p).Hangs()).ToArray(); int first = Array.FindIndex(hang, h => h != null); if (first < 0) return; Pt[][] now = null, old = null;
        void Reset(int i) { now = hang[i].Select(h => Enumerable.Range(0, Links).Select(j => h.Root + Dir(h.Dir, h.Length * j / (Links - 1))).ToArray()).ToArray(); old = now.Select(c => (Pt[])c.Clone()).ToArray(); for (int k = 0; k < 90; k++) Step(hang[i], hang[i], 1, poses[i], k * .01); }
        void Step(Hang[] a, Hang[] b, double t, PopPose p, double clock)
        {
            for (int s = 0; s < now.Length; s++)
            {
                var c = now[s]; var o = old[s]; Hang x = a[s], y = b[s]; double dir = x.Dir + Joints.Wrap(y.Dir - x.Dir, -180) * t, len = (x.Length + (y.Length - x.Length) * t) / (Links - 1), stiff = x.Stiff + (y.Stiff - x.Stiff) * t; Pt shift = Mix(x.Root, y.Root, t) - c[0]; c[0] = o[0] = c[0] + shift; Pt want = Dir(dir, len);
                for (int j = 1; j < Links; j++)
                {
                    // half of the way of the root is taken along at once, or a leap would tear the plumes off
                    c[j] += shift * .5; o[j] += shift * .5; Pt v = (c[j] - o[j]) * Air; o[j] = c[j]; Pt q = c[j] + v + new Pt(p.WindX * .05, Gravity * y.Weight * p.Fall + p.WindY * .05 + Math.Sin(clock * 9 - j * .8 + s * 1.7) * p.Flutter * .02 * j); q += (c[j - 1] + want - q) * (stiff * (1.25 - j * .1));
                    Pt d = q - c[j - 1]; double l = Math.Max(.001, d.Length); q = c[j - 1] + d * (len / l); if (q.Y > PopRig.Ground - 2 && !p.Through) q = q with { Y = PopRig.Ground - 2 }; c[j] = q;
                }
            }
        }
        Reset(first); double time = 0;
        for (int pass = 0; pass < (loop ? 4 : 1); pass++) for (int i = 0; i < n; i++)
        {
            if (hang[i] == null) continue; int b = loop ? (i + n - 1) % n : Math.Max(0, i - 1);
            if (hang[b] == null || Math.Abs(poses[b].OffX - poses[i].OffX) > 500) { Reset(i); poses[i].Cloth = now.Select(c => (Pt[])c.Clone()).ToArray(); continue; } var past = hang[b];
            // a head that whips round takes its crest along at once
            if (poses[b].HeadFlip != poses[i].HeadFlip || poses[b].Face != poses[i].Face) { past = (Hang[])past.Clone(); for (int s = PopRig.CrestAt; s < past.Length; s++) { past[s] = hang[i][s]; for (int j = 0; j < Links; j++) now[s][j] = old[s][j] = past[s].Root + Dir(past[s].Dir, past[s].Length * j / (Links - 1)); } }
            if (i != b || loop) for (int k = 1; k <= sub; k++) { double clock = loop ? (i * sub + k) * Math.PI * 2 * Math.Max(1, Math.Round(n * sub * .09 / (Math.PI * 2))) / (n * sub * 9) : time += .01; Step(past, hang[i], k / (double)sub, poses[i], clock); }
            poses[i].Cloth = now.Select(c => (Pt[])c.Clone()).ToArray();
        }
    }
}

public sealed class PopRig
{
    public const int W = 256, H = 176, Ground = 168, CX = 128, Quills = 8, Spikes = 8;
    const double Thigh = 16, Shin = 16, Upper = 11, Lower = 11;
    readonly PopPose p; readonly Fig g = new(W, H);
    public Pt Hip, Base, Nape, ShN, ShF, ElN, ElF, HaN, HaF, Hub, ToeN, ToeF, KnN, KnF, AnN, AnF; double rotN, rotF;
    PopRig(PopPose q) => p = q;
    Pt O => new(CX + p.OffX, Ground + p.OffY);
    double L => p.Lean + p.Spin;
    public Pt T(double x, double y) => Hip + new Pt(x * p.Wide, y).Rotate(L);
    double Turn => Math.Round((p.HeadRot + p.Spin + p.Lean * .25) / 4) * 4;
    public Pt HP(double x, double y) { Pt q = new Pt(x, y) - NeckAt; if (p.HeadFlip) q = q with { X = -q.X }; return Nape + q.Rotate(Turn); }

    public static Fig Draw(PopPose pose)
    {
        var r = new PopRig(pose); r.Solve(); pose.Before?.Invoke(r.g, r); r.Paint(); r.g.ClearBelow(Ground);
        r.g.Rim(m => m switch { Mat.Cloth or Mat.Fur or Mat.Hair => Blush, _ => Rgba.Clear }, -1, 0); r.g.Rim(m => m switch { Mat.Cloth or Mat.Fur or Mat.Hair => Rgba.Hex("B44CFF"), Mat.Pants => Rgba.Hex("7A4CD0"), _ => Rgba.Clear }, 1, 0);
        r.g.Finish(Ink); if (pose.Dark > 0) for (int i = 0; i < r.g.C.Px.Length; i++) if (r.g.C.Px[i].A > 0) r.g.C.Px[i] = Rgba.Lerp(r.g.C.Px[i], Deep, Math.Min(.86, pose.Dark)); pose.After?.Invoke(r.g, r); return pose.Flip ? r.g.Flipped() : r.g;
    }
    public static PopRig Measure(PopPose pose) { var r = new PopRig(pose); r.Solve(); return r; }

    void Solve()
    {
        Hip = O + new Pt(p.HipX, p.HipY); Base = T(p.View == PopView.Side ? 2 : 0, -16); Nape = Base + new Pt(p.HX - (p.View == PopView.Side ? 3 : 0), p.HY - 13.5).Rotate(p.Spin + p.Lean * .35); ShN = T(-6, -13); ShF = T(6.6, -13);
        (ElN, HaN) = Joints.Arm(ShN, ShN + new Pt(p.HNX, p.HNY).Rotate(p.Spin), Upper, Lower, L); (ElF, HaF) = p.View == PopView.Side ? Joints.Arm(ShF, ShF + new Pt(p.HFX, p.HFY).Rotate(p.Spin), Upper, Lower, L) : Mirrored(); Hub = HaF;
        if (p.Grip > .1) { Pt free = ShF + new Pt(p.HFX, p.HFY).Rotate(p.Spin), hold = O + new Pt(p.HubX, p.HubY), d = hold - ShF; hold -= d * (p.Grip / Math.Max(1, d.Length)); (ElF, HaF) = Joints.Arm(ShF, Mix(free, hold, p.Lock), Upper, Lower, L); Pt u = Mix(Dir(p.FanA, 1), d * (1 / Math.Max(1, d.Length)), p.Lock); Hub = HaF + u * p.Grip; }
        (KnN, AnN, rotN) = Limb(T(-2.4, 1.5), p.NX, p.NY, p.NR, p.UpN, p.AN, p.EN, p.PointN); (KnF, AnF, rotF) = Limb(T(2.4, 1.5), p.FX, p.FY, p.FR, p.UpF, p.AF, p.EF, p.PointF); ToeN = AnN + new Pt(8, 8).Rotate(rotN); ToeF = AnF + new Pt(8, 8).Rotate(rotF);
    }
    // Seen from the front or from behind, the far elbow opens to the other side.
    (Pt, Pt) Mirrored() { Pt F(Pt q) => new(2 * ShF.X - q.X, q.Y); var (e, h) = Joints.Arm(ShF, F(ShF + new Pt(p.HFX, p.HFY).Rotate(p.Spin)), Upper, Lower, -L); return (F(e), F(h)); }
    (Pt, Pt, double) Limb(Pt hip, double x, double y, double rot, double up, double a, double ext, double point)
    {
        Pt ankle = O + new Pt(x, y) + new Pt(-4, -8).Rotate(rot); if (p.Spin != 0) ankle = Hip + (ankle - Hip).Rotate(p.Spin); Pt d = ankle - hip; double full = Thigh + Shin - .1, a0 = Joints.Wrap(Ang(hip, ankle), a + p.Spin - 180), ang = a0 + (a + p.Spin - a0) * up, len = Math.Min(full, d.Length) * (1 - up) + full * ext * up;
        var (knee, end) = Ik(hip, hip + Dir(ang, len), Thigh, Shin, -1); double shin = Ang(knee, end), air = Joints.Wrap(shin - 90 + point, rot + p.Spin - 180); return (knee, end, rot + p.Spin + (air - rot - p.Spin) * Math.Min(1, up * 1.3));
    }

    // ---- everything that hangs ----------------------------------------------------------------------------------------
    public const int NearW = 0, FarW = Quills, Skirt = Quills * 2, Hips = 8, CrestAt = Skirt + Hips;
    static double Under(double a) { a = Joints.Wrap(a, -90); return a < 90 ? 90 + a : 90 + Math.Abs(180 - a); }
    public Hang[] Hangs()
    {
        var o = new List<Hang>(); double s = p.Spin;
        for (int side = 0; side < 2; side++) for (int k = 0; k < Quills; k++)
        {
            bool far = side == 1; double u = k / (Quills - 1.0), open = far ? p.OF : p.ON; Pt sh = far ? ShF : ShN, el = far ? ElF : ElN, ha = far ? HaF : HaN; double up = Ang(sh, el) - s, low = Ang(el, ha) - s, arm = up + Joints.Wrap(low - up, -180) * Math.Clamp(u * 1.6 - .3, 0, 1);
            bool front = p.View != PopView.Side && far; double under = front ? 180 - Under(180 - arm) : Under(arm), hang = far ? 70 + u * 8 : 112 - u * 10, spread = under + Joints.Wrap(arm - under, -180) * Math.Pow(u, 1.4) * .82; Pt root = u < .5 ? Mix(sh, el, .1 + u * 1.8) : Mix(el, ha, (u - .5) * 1.8);
            double dir = hang + Joints.Wrap(spread - hang, -180) * open, fold = 22 - Math.Abs(u - .45) * 8, full = 27 + Math.Sin(u * 2.6) * 7; o.Add(new(root, dir + s, fold + (full - fold) * open, .06 + open * .3, 1 - open * .5));
        }
        foreach (var (x, y, d, l) in new[] { (-4.6, 0.0, 150.0, 21.0), (-4.2, 1, 138, 19), (-4, 2, 126, 15), (-2.8, 2.4, 114, 11), (4.6, 0, 40, 17), (4.6, 1, 52, 15), (4, 2, 62, 12), (3, 2.4, 74, 10) }) o.Add(new(T(x, y), d + s + p.Lean * .4, l, .1, .8));
        double t = Turn; for (int k = 0; k < Spikes; k++) { var (x, y, d, l) = Spike(k); double a = p.HeadFlip ? 180 - d : d; o.Add(new(HP(x, y), a + t, l, .34, .35)); }
        return o.ToArray();
    }
    (double, double, double, double) Spike(int k)
    {
        if (p.Face == PopView.Side) return new[] { (22.0, 13.0, -56.0, 7.0), (20.6, 12.4, -72, 10), (18, 11.6, -90, 12), (15.4, 11.6, -110, 13), (12.6, 12.8, -130, 14), (10.8, 14.6, -150, 13), (9.8, 17.6, -170, 11), (10, 21.4, 164, 9) }[k];
        return new[] { (9.0, 15.0, -150.0, 11.0), (19, 15, -30, 11), (10, 13.4, -130, 13), (18, 13.4, -50, 13), (11.6, 12.4, -112, 14), (16.4, 12.4, -68, 14), (13, 12, -96, 14), (15, 12, -84, 13) }[k];
    }
    Pt[] Chain(int i) => (p.Cloth ??= Hangs().Select(h => Enumerable.Range(0, PopCloth.Links).Select(j => h.Root + Dir(h.Dir, h.Length * j / (PopCloth.Links - 1))).ToArray()).ToArray())[i];

    bool Raised(bool far) => far ? p.UpF > .5 && Math.Sin(p.AF / 57.3) < .55 && Math.Cos(p.AF / 57.3) > 0 : p.UpN > .5;
    void Paint()
    {
        bool back = p.View == PopView.Back, coverN = HaN.X > T(-1, 0).X && p.HNY < 9 && !p.NearBehind;
        for (int k = 0; k < 2; k++) Tail(k); Tail(4); Tail(5); if (!p.FarFront && !back) Wing(true); if (!coverN && !back) Wing(false); if (!p.FarFront && !back) Arm(true); if (p.NearBehind) Arm(false); if (p.HeadBehind || back) { Neck(); HeadPart(); } if (p.Fan == PopFan.Hip && !back) HipFan();
        if (!p.FarLegFront) Leg(true); Tail(6); Tail(7); if (p.UpN < .5) Leg(false); Trunk(); if (p.FarLegFront) Leg(true); if (p.UpN >= .5) Leg(false); Tail(2); Tail(3); JacketPart(); if (!p.HeadBehind && !back) { Neck(); Collar(); HeadPart(); } else Collar();
        if (back) { Wing(true); Arm(true); Wing(false); Arm(false); Tuft(true); Tuft(false); return; }
        if (p.FarFront) { Wing(true); Arm(true); } Tuft(true); if (coverN) Wing(false); if (!p.NearBehind) Arm(false); Tuft(false);
    }

    /// <summary>One plume along its chain: pink, its end dipped in violet.</summary>
    void Feather(Pt[] c, double w, Ramp r, Mat m = Mat.Cloth, bool dip = true)
    {
        g.Add(m, r.Line, t =>
        {
            t.Ribbon(c, w * .45, w * .85, w, w * .95, w * .75, .3).Form(r, 1, 1); Pt e = c[^1], u = e - c[^3]; double l = Math.Max(1, u.Length); u *= 1 / l;
            if (dip) for (int y = (int)e.Y - 12; y <= e.Y + 12; y++) for (int x = (int)e.X - 12; x <= e.X + 12; x++) { var k = t.C.Get(x, y); if (k.A == 0) continue; Pt q = new Pt(x + .5, y + .5) - e; if (q.X * u.X + q.Y * u.Y < -l * .75) continue; t.C.Set(x, y, k == r.Light || k == r.Hi ? Tip.Light : k == r.Dark ? Tip.Dark : Tip.Mid); }
            t.Stroke(r.Hi, c[1], c[2], c[3]);
        });
    }
    void Wing(bool far)
    {
        int at = far ? FarW : NearW; double open = far ? p.OF : p.ON; bool dim = far && !p.FarFront && p.View == PopView.Side; for (int k = 0; k < Quills; k++) Feather(Chain(at + k), 2.5 + open * .9, dim ? PlumeFar : k % 2 == 0 ? Plume : PlumeB);
        // short coverts over the roots
        for (int k = 0; k < Quills - 1; k++) { var a = Chain(at + k); var b = Chain(at + k + 1); Pt r0 = Mix(a[0], b[0], .5), d = Mix(a[2], b[2], .5) - r0; d *= 1 / Math.Max(.1, d.Length); Pt n = new(-d.Y, d.X); double l = 9 + open * 3; Ramp r = dim ? PlumeFar : Skin; g.Add(Mat.Cloth, Plume.Line, t => t.Shape(new[] { r0 - n * 1.6, r0 + d * l * .6 - n * 2.4, r0 + d * l, r0 + d * l * .6 + n * 2.4, r0 + n * 1.6 }).Form(r, 1, 1)); }
    }
    void Tail(int k) => Feather(Chain(Skirt + k), 2.5, k >= 4 ? PlumeFar : k % 2 == 0 ? PlumeB : Plume);

    void Leg(bool far)
    {
        Ramp s = far ? SkinFar : Skin, b = far ? BootFar : Boot; Pt hip = T(far ? 2.4 : -2.4, 1.5), knee = far ? KnF : KnN, ank = far ? AnF : AnN; double rot = far ? rotF : rotN; Pt F(double x, double y) => ank + new Pt(x + 4, y + 8).Rotate(rot); Pt d = ank - knee; d *= 1 / Math.Max(1, d.Length); Pt n = d.Rotate(-90), top = Mix(knee, ank, .3);
        g.Add(Mat.Fur, s.Line, t => { t.Ribbon(new[] { hip, Mix(hip, knee, .45) + (knee - hip).Rotate(-90) * .05, knee, Mix(knee, ank, .4) }, 3.9, 3.7, 2.6, 2.2).Form(s, 1, 1, 1); Pt h = Mix(hip, knee, .3), k = Mix(hip, knee, .75); t.Stroke(s.Hi, h, k); });
        // stiletto, boot, gold cuff
        g.Add(Mat.Gold, Gold.Line, t => t.Ribbon(new[] { F(-6.4, -5), F(-6.6, -2.4), F(-6.4, 0) }, 1, .8, .7).Form(Gold, 1, 0));
        g.Add(Mat.Leather, b.Line, t =>
        {
            t.Ribbon(new[] { top, Mix(top, ank, .5), ank }, 3, 2.5, 2.3).Shape(new[] { F(-7, -4.6), F(-6.6, -8), ank - n * 2.4, ank + n * 2.4, F(1.4, -5), F(5.4, -2.6), F(5.8, 0), F(0, 0), F(-3, -3) }).Form(b, 1, 1);
            t.Paint(new[] { F(2, -6), F(8, -4), F(8, 1), F(1.4, 1) }, far ? SkinFar.Light : Pink); t.Stroke(far ? SkinFar.Dark : Hot, F(1, 0), F(6, 0)); foreach (double k in new[] { .42, .78 }) { Pt m = Mix(top, ank, k); t.Stroke(far ? Gold.Dark : Gold.Mid, m - n * 4, m + n * 4); }
        });
        g.Add(Mat.Gold, Gold.Line, t => t.Shape(new[] { top - n * 3.6 - d * 1.4, top + n * 3.6 - d * 1.4, top + n * 3 + d * 1.6, top - n * 3 + d * 1.6 }).Form(Gold, 1, 1));
        // the blade of light on the shin
        double glow = p.Glow; Pt a = top + n * 3.4 + d * 1, z = ank + n * (3.6 + glow * .6) + d * (1 + glow * 10); int steps = (int)Math.Max(2, (z - a).Length * 1.5);
        for (int i = 0; i <= steps; i++) { double t = i / (double)steps; Pt q = Mix(a, z, t); double w = .5 + glow * 2 * Math.Sin(Math.PI * Math.Min(1, t * .9 + .1)); for (double k = -.4; k <= w; k += .5) { Pt e = q + n * k; int x = (int)Math.Floor(e.X), y = (int)Math.Floor(e.Y); if (y >= Ground) continue; g.C.Set(x, y, glow > .4 && k > w * .25 && k < w * .7 ? White : t < .35 ? Aqua : t < .55 ? (glow > .4 ? Blue : Rgba.Hex("7ADFFF")) : t < .8 ? Pink : Hot); if (g.C.Inside(x, y)) g.M[y * W + x] = Mat.Fx; } }
    }
    void Trunk()
    {
        g.Add(Mat.Pants, Sequin.Line, t =>
        {
            t.Shape(new[] { T(-3, -16), T(-6, -13.4), T(-5.4, -9), T(-3.8, -5), T(-5.6, -.4), T(-5, 2.2), T(-1.6, 4), T(0, 6), T(1.8, 4), T(5.2, 2.2), T(5.8, -.4), T(4.2, -5), T(6.4, -9.6), T(6.6, -13), T(4, -16) }).Form(Sequin, 1, 2, 1);
            for (int i = 0; i < 26; i++) { double x = -5 + i * 37 % 11, y = -13 + i * 23 % 18; t.Paint(new[] { T(x, y), T(x + 1, y), T(x + 1, y + 1), T(x, y + 1) }, i % 5 == 0 ? Aqua : i % 3 == 0 ? Pink : i % 4 == 0 ? GoldC : Sequin.Hi); }
            if (p.View != PopView.Back) { double m = p.View == PopView.Side ? 1.4 : 0; t.Paint(new[] { T(m - 3, -17), T(m + 4, -17), T(m + 3.4, -13), T(m + .8, -10.6), T(m - 2, -13) }, Skin.Mid); t.Stroke(Skin.Dark, T(m + .6, -13), T(m + .8, -11)); }
        });
        g.Add(Mat.Gold, Gold.Line, t => { t.Ribbon(new[] { T(-4.2, -3.6), T(0, -2.8), T(4.6, -3.6) }, .9, 1, .9).Form(Gold, 1, 0); }); if (p.View == PopView.Back) return; Pt b = T(1, -3); g.Add(Mat.Gold, Gold.Line, t => t.Shape(Star5(b, 3.2, L)).Form(Gold, 1, 0)); g.C.Set((int)b.X, (int)b.Y, White);
    }
    void JacketPart()
    {
        if (p.View == PopView.Back)
        {
            g.Add(Mat.Leather, Jacket.Line, t => { t.Shape(new[] { T(-4, -16.4), T(-8, -13.6), T(-8.2, -6), T(0, -4.4), T(8.2, -6), T(8, -13.6), T(4, -16.4) }).Form(Jacket, 1, 2); t.Stroke(Gold.Mid, T(-8, -6), T(0, -5), T(8, -6)); t.Stroke(Gold.Dark, T(-8, -7), T(0, -6), T(8, -7)); }); g.Add(Mat.Gold, Rgba.Clear, t => t.Shape(Star5(T(0, -10.6), 4.6, L)).Form(Ramp.Of("5A0638", "C40A70", "FF1E94", "FF6CB8", "FFC0E8"), 1, 1)); return;
        }
        void Panel(Ramp r, params Pt[] v) => g.Add(Mat.Leather, r.Line, t => { t.Shape(v).Form(r, 1, 1); t.Stroke(Gold.Mid, v[0], v[^1], v[^2]); t.Stroke(Gold.Dark, v[^2], v[^3]); });
        if (p.View == PopView.Front) { Panel(Jacket, T(-3, -16.4), T(-7.8, -14), T(-8.4, -5.4), T(-4.4, -4.8), T(-2.6, -12)); Panel(Jacket, T(3, -16.4), T(7.8, -14), T(8.4, -5.4), T(4.4, -4.8), T(2.6, -12)); return; }
        Panel(JacketFar, T(5, -16), T(8, -13.6), T(8.8, -6.4), T(6, -5.6), T(4.8, -11.6)); Panel(Jacket, T(-1.6, -16.6), T(-7.4, -14.4), T(-8.4, -4.4), T(-3, -3.4), T(-.6, -11.6)); Pt s = T(-4.8, -8); g.C.Set((int)s.X, (int)s.Y, Hot); g.C.Set((int)s.X + 1, (int)s.Y, Pink); g.C.Set((int)s.X, (int)s.Y + 1, Blue);
    }
    void Neck()
    {
        double s = p.View == PopView.Side ? 1 : .2; Pt a = Base + new Pt(0, 3).Rotate(L), e = Nape + (HP(NeckAt.X + (p.Face == PopView.Side ? 1 : 0), NeckAt.Y - 3) - Nape), d = Nape - Base, n = new Pt(-d.Y, d.X) * (1 / Math.Max(1, d.Length)); double m = p.HeadFlip ? 0 : 1; Pt b = Mix(Base, Nape, .3) + n * (3.4 * s), c = Mix(Base, Nape, .75) - n * (2.8 * s * m);
        g.Add(Mat.Fur, Skin.Line, t => { t.Ribbon(new[] { a, b, c, e }, 4, 3.4, 2.7, 3).Form(Skin, 1, 2, 1); var q = Curve(new[] { a, b, c, e }, 5); for (int i = 3; i < 14; i += 3) t.Dot(q[i] + new Pt(.6, 0), Skin.Hi); });
    }
    void Collar()
    {
        if (p.View == PopView.Back) { g.Add(Mat.Leather, Sequin.Line, t => { t.Shape(new[] { T(-4, -15), T(-4.4, -19), T(4.4, -19), T(4, -15) }).Form(Sequin, 1, 1); t.Stroke(Gold.Mid, T(-4, -19), T(4, -19)); }); return; }
        double m = p.View == PopView.Side ? 1.6 : 0; foreach (int s in new[] { 1, -1 }) g.Add(Mat.Leather, Sequin.Line, t => { t.Shape(new[] { T(m + s * 2.6, -14.4), T(m + s * 3.4, -19), T(m + s * 6.4, -18), T(m + s * 5.4, -14.6) }).Form(Sequin, 1, 1); t.Stroke(Gold.Mid, T(m + s * 3.6, -19), T(m + s * 6, -18.2)); });
    }
    void HeadPart()
    {
        bool behind = p.Face != PopView.Back; void Crests() { for (int k = Spikes - 1; k >= 0; k--) { var c = Chain(CrestAt + k); g.Add(Mat.Hair, Crest.Line, t => { t.Ribbon(c, 2.4, 2.5, 2.1, 1.5, .9, .3).Form(Crest, 1, 1); t.Stroke(Crest.Hi, c[1], c[3]); }); } } if (behind) Crests();
        g.Stamp(Head(p.Face, p.Eye, p.BeakOpen, p.Slipped), Nape, Turn, Mat.Skin, Skin.Line, p.HeadFlip); if (!behind) Crests();
    }
    void Tuft(bool far)
    {
        Pt s = far ? ShF : ShN; bool dim = far && p.View == PopView.Side && !p.FarFront; foreach (var (a, l) in far ? new[] { (62.0, 8.0), (-50, 7), (34, 10), (-24, 9), (6, 11) } : new[] { (118.0, 8.0), (232, 7), (146, 10), (206, 9), (174, 11.5) }) { Pt u = Dir(a + L), r = s - u * 2; g.Add(Mat.Leather, Jacket.Line, t => { t.Ribbon(new[] { r, r + u * l * .5, r + u * l + new Pt(0, 1) }, 1.4, 2.1, .3).Form(dim ? JacketFar : Jacket, 1, 1); t.Dot(r + u * (l - 1), Blush); }); }
        g.Add(Mat.Gold, Gold.Line, t => t.Disc(s + new Pt(0, -.4), 1.7, 1.7).Form(Gold, 1, 0));
    }
    void Arm(bool far)
    {
        Pt s = far ? ShF : ShN, e = far ? ElF : ElN, h = far ? HaF : HaN; bool dim = far && !p.FarFront && p.View == PopView.Side; Ramp r = dim ? SkinFar : Skin, j = dim ? JacketFar : Jacket; Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X); var hand = far ? p.Far : p.Near; bool fan = p.Fan == (far ? PopFan.Far : PopFan.Near); bool grip = fan && far && p.Grip > .1; Pt hub = grip ? Hub : h; void Handle() { if (grip) g.Add(Mat.Metal, Ink, t => t.Ribbon(new[] { h - (hub - h) * .3, hub }, 1.3, 1.1).Form(Gold, 1, 0)); } if (fan && p.FanOpen > .05) { Handle(); DrawFan(hub); }
        g.Add(Mat.Fur, r.Line, t => { t.Ribbon(new[] { s, Mix(s, e, .5), e, Mix(e, h, .5), h }, 2.8, 2.6, 2.2, 1.9, 1.5).Form(r, 1, 1); }); g.Add(Mat.Leather, j.Line, t => t.Ribbon(new[] { s, Mix(s, e, .35), Mix(s, e, .72) }, 3.2, 3.2, 3).Form(j, 1, 1)); Pt c = Mix(s, e, .74), v = (e - s) * (1 / Upper), w = new(-v.Y, v.X); g.C.Line(c - w * 2.6, c + w * 2.6, Gold.Mid);
        g.C.Line(h - u * 3 - n * 1.6, h - u * 3 + n * 1.6, Gold.Mid); g.C.Line(h - u * 2 - n * 1.6, h - u * 2 + n * 1.6, Gold.Dark);
        Pt Q(double x, double y) => h + u * x + n * y; g.Add(Mat.Fur, r.Line, t => { if (fan || hand == PopHand.Fist) t.Disc(Q(.6, 0), 2.2, 2.1); else if (hand == PopHand.Snap) t.Disc(Q(.6, 0), 2, 1.8).Ribbon(new[] { Q(1, -.8), Q(3.4, -1.2), Q(5.6, -.4) }, 1, .9, .4).Ribbon(new[] { Q(.6, 1), Q(3, 2), Q(4, .4) }, .9, .8, .4); else t.Disc(Q(.4, 0), 2, 1.7).Ribbon(new[] { Q(.6, -1), Q(4, -2), Q(6.6, -3.4) }, 1, .9, .4).Ribbon(new[] { Q(1, .2), Q(4.4, .2), Q(7.4, -.4) }, 1, .9, .4).Ribbon(new[] { Q(.6, 1), Q(3.6, 2), Q(6, 2.4) }, 1, .8, .4); t.Form(r, 1, 0); });
        if (fan && p.FanOpen <= .05) { Handle(); DrawFan(hub); }
    }
    static readonly Rgba[][] Facets = { new[] { Aqua, White }, new[] { Blue, Aqua }, new[] { Purple, Pink }, new[] { Hot, Blush }, new[] { GoldC, White }, new[] { Pink, White }, new[] { Purple, Aqua } };
    /// <summary>The prism fan: seven panes that break the light, or, shut, a slim chrome stick.</summary>
    void DrawFan(Pt h)
    {
        double a = p.FanA + p.Spin; if (p.FanOpen <= .05) { Stick(h - Dir(a, 4), h + Dir(a, 19)); return; } double span = 156 * p.FanOpen; const int n = 7;
        g.Add(Mat.Metal, Ink, t => { for (int k = 0; k < n; k++) { double b = a - span / 2 + span * k / n, c = b + span / n; Pt q0 = h + Dir(b, 5), q1 = h + Dir(b + .5, 23), q2 = h + Dir((b + c) / 2, 26.5), q3 = h + Dir(c - .5, 23), q4 = h + Dir(c, 5); t.C.Poly(new[] { q0, q1, q2, q3, q4 }, Facets[k][0]); t.C.Poly(new[] { Mix(q0, q1, .45), q1, q2, Mix(q0, q2, .55) }, Facets[k][1]); } });
        g.Add(Mat.Metal, Rgba.Clear, t => { for (int k = 0; k <= n; k++) { double b = a - span / 2 + span * k / n; t.Free(k is 0 or n ? White : Rgba.Hex("6A3CC8"), h, h + Dir(b, 23)); } }); g.Add(Mat.Gold, Gold.Line, t => t.Disc(h + Dir(a, 2), 2.4, 2.4).Form(Gold, 1, 0));
    }
    void Stick(Pt a, Pt b) { g.Add(Mat.Metal, Ink, t => { t.Ribbon(new[] { a, Mix(a, b, .5), b }, 1, 1.7, 1.2).Form(Ramp.Of("1C0A24", "7A4CD0", "9AE8FF", "FFFFFF", "FFFFFF"), 1, 1); t.Stroke(Hot, Mix(a, b, .3), Mix(a, b, .9)); t.Dot(b, GoldC); }); }
    void HipFan() { Pt a = T(-3.4, -3), b = a + Dir(136 + L * .5, 20); Stick(a, b); }
}
