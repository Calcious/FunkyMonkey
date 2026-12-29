using ForgeCore;
using static CharacterForge.DubLook;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum DubItem { Fan, None, Mirror, Volley, Feather }

/// <summary>
/// He is one long line: tail, spine, neck, beak. Angles: 0 right, 90 down, 180 left, 270 up.
/// The tail is always the same thirty-six feathers. TDir, TSpread and TCurl decide whether they lie on the floor as a train or stand as a wheel; TW is how far each feather is unfolded.
/// </summary>
public sealed class DubPose
{
    public double HipX = -2, HipY = -35, Lean = -6, HX = 5, HY = -15, Bow = 3.4, HeadRot = -4, Jaw = 0;
    public double NX = -8, NY = 0, NR = 0, FX = 8, FY = 0, FR = 0, KneeN = -1, KneeF = -1;
    public double HNX = -10, HNY = 20, EN = 1, HFX = 15, HFY = 8, EF = -1;
    /// <summary>Fans: direction and how far they are open (0 a single blade, 1 a wide fan, 1.3 half a disc).</summary>
    public double NF = 118, NO = 0, FF = -28, FO = .5;
    public double TDir = 128, TSpread = 13, TCurl = 62, TLen = .8, TW = 0, TX = 0, TY = 0, Lost = 0;
    /// <summary>Lights: phase of the wave of light running through the eyes, and how strong it is.</summary>
    public double Pulse = 0, Amp = 0, Crest = 0, CrestW = 1, Drag = 0, OffX = 0, OffY = 0;
    public bool Flip = false, Back = false, FarFront = false, NearBehind = false, Fallen = false, Fold = false;
    public DubItem Near = DubItem.Fan, Far = DubItem.Fan; public DubEye Eye = DubEye.Proud;
    public Action<Fig, DubRig> Before, After;
    public DubPose With(Action<DubPose> f) { var p = (DubPose)MemberwiseClone(); p.Before = p.After = null; f(p); return p; }
    static readonly System.Reflection.FieldInfo[] D = typeof(DubPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    public static DubPose Mix(DubPose a, DubPose b, double t)
    {
        var p = (t < .5 ? a : b).With(_ => { }); foreach (var f in D) f.SetValue(p, (double)f.GetValue(a) + ((double)f.GetValue(b) - (double)f.GetValue(a)) * t); return p;
    }
}

public sealed class DubRig
{
    public const int W = 256, H = 192, Ground = 184, CX = 128; public const double Blade = 39;
    readonly DubPose p; readonly Fig g = new(W, H);
    public Pt Hip, Chest, Neck, Head, ShN, ShF, ElN, ElF, HaN, HaF, TipN, TipF, Beak, Root;
    DubRig(DubPose q) => p = q.With(_ => { });
    Pt O => new(CX + p.OffX, Ground + p.OffY);
    Pt T(double x, double y) => Hip + new Pt(x, y).Rotate(p.Lean);
    double Turn => Math.Round(p.HeadRot / 4) * 4;
    Pt HP(double x, double y) => Head + (new Pt(x, y) - NeckAt).Rotate(Turn);

    public static Fig Draw(DubPose pose)
    {
        var r = new DubRig(pose); r.Solve(); r.Paint(); r.g.ClearBelow(Ground);
        r.g.Rim(m => m switch { Mat.Cloth => Robe.Hi, Mat.Fur => Body.Hi, Mat.Pants => Hakama.Hi, Mat.Skin => Breast.Hi, Mat.Metal => Mirror.Hi, _ => Rgba.Clear }, -1, 0);
        r.g.Finish(Ink); pose.Before?.Invoke(r.g, r); pose.After?.Invoke(r.g, r);
        return pose.Flip ? r.g.Flipped() : r.g;
    }
    public static DubRig Measure(DubPose pose) { var r = new DubRig(pose); r.Solve(); return r; }

    void Solve()
    {
        Hip = O + new Pt(p.HipX, p.HipY); Chest = T(1, -12); Neck = T(1, -20); ShN = T(-6, -15.5); ShF = T(8, -15.5); Head = Neck + new Pt(p.HX, p.HY); Root = T(-6 + p.TX, -3 + p.TY);
        (ElN, HaN) = Ik(ShN, ShN + new Pt(p.HNX, p.HNY), 14, 14, p.EN); (ElF, HaF) = Ik(ShF, ShF + new Pt(p.HFX, p.HFY), 14, 14, p.EF);
        TipN = HaN + Dir(p.NF, Blade); TipF = HaF + Dir(p.FF, Blade); Beak = HP(35, 23);
    }

    void Paint()
    {
        if (p.Back)
        {
            Item(true); Arm(true); Leg(true); Leg(false); TorsoBack(); Neckpiece(); Item(false); Arm(false); Tail(); return;
        }
        Tail();
        if (p.NearBehind) { Item(false); Arm(false); }
        if (!p.FarFront) { Item(true); Arm(true); }
        CollarBack(); if (p.Fold) Folded(); else { Leg(true); Leg(false); } Torso(); Neckpiece(); CollarFront();
        if (p.FarFront) { Item(true); Arm(true); }
        if (!p.NearBehind) { Item(false); Arm(false); }
    }

    // ---- the tail ---------------------------------------------------------------------
    static readonly (int n, double len, double w, double eye)[] Rows = { (13, 112, 10.5, 7.2), (12, 90, 9.5, 6.4), (11, 68, 8.6, 5.6), (9, 47, 7.4, 4.6) };
    void Tail()
    {
        double q = Math.Clamp(p.TW, 0, 1); int id = 0;
        for (int row = 0; row < Rows.Length; row++)
        {
            var (n, len, w, eye) = Rows[row]; Ramp r = row switch { 0 => FeatherGreen, 1 => FeatherTeal, 2 => FeatherGreen, _ => FeatherViolet };
            // from the rim to the middle, so the center feather lies on top
            foreach (int i in Enumerable.Range(0, n).OrderByDescending(i => Math.Abs(i - (n - 1) / 2.0)))
            {
                int k = id++; if ((k * 7 % 45) / 45.0 < p.Lost) continue;
                double u = n == 1 ? 0 : i / (n - 1.0) * 2 - 1, hash = (k * 37 % 11 - 5) / 5.0, half = p.TSpread / 2;
                double a = p.TDir + u * half * (1 - row * .02 * q) + hash * (1 - q) * 2.5, l = len * p.TLen * (1 + (1 - q) * ((k * 17 % 13) / 13.0 * .5 - .36));
                double phase = p.Pulse - row * .22 - Math.Abs(u) * .12, wave = Math.Pow(Math.Max(0, Math.Cos(phase * Math.PI * 2)), 3), glow = p.Amp * wave; if (q < .5) glow = Math.Max(glow, k % 9 == ((int)Math.Floor(p.Pulse * 9) % 9 + 9) % 9 ? 1 : 0);
                l += glow * q * 3; Plume(Path(Root, a, l, p.TCurl + hash * 5 * (1 - q), (1 - q) * (k * 5 % 7) * 1.7), Lerp(.5, 1, q) * w, Lerp(.58, 1, q) * eye, r, glow, row, k);
            }
        }
        if (q > .5) // the fold where all the feathers begin
            for (int ring = 2; ring >= 0; ring--) for (int i = 0; i < 9 + ring * 2; i++) { double a = p.TDir - p.TSpread / 2 + p.TSpread * i / (8.0 + ring * 2); Pt c = Root + Dir(a, (7 + ring * 8) * p.TLen); Ramp r = ring == 1 ? FeatherViolet : Breast; g.Add(Mat.None, r.Line, t => t.Disc(c, 4.6, 4).Form(r, 1, 2, ring == 1 ? 0 : 1)); }
    }
    static double Lerp(double a, double b, double t) => a + (b - a) * t;
    Pt[] Path(Pt from, double dir, double len, double curl, double lift)
    {
        const int N = 10; var o = new Pt[N + 1]; o[0] = from; double d = dir, floor = Ground - 4 - lift;
        for (int i = 0; i < N; i++)
        {
            Pt nx = o[i] + Dir(d, len / N); if (nx.Y > floor && from.Y < floor) { double s = Math.Cos(d * Math.PI / 180) >= 0 ? 1 : -1; nx = new(o[i].X + s * len / N * .97, floor); d = s < 0 ? 180 : 0; } o[i + 1] = nx; d += curl / N;
        }
        return o;
    }
    /// <summary>One feather: thin quill, loose barbs that widen towards a round eye with rings of gold, green, aqua and violet.</summary>
    void Plume(Pt[] c, double w, double eye, Ramp r, double glow, int row, int id)
    {
        var s = Curve(c, 3); int n = s.Count; double len = 0; for (int i = 1; i < n; i++) len += (s[i] - s[i - 1]).Length; Pt e = s[^1], back = s[Math.Max(0, n - 4)] - e; back *= 1 / Math.Max(.1, back.Length); Pt heart = e + back * (w * .95);
        double Wd(double t) => t < .12 ? .9 : t < .8 ? .9 + (w - .9) * Math.Pow((t - .12) / .68, 1.25) : w * Math.Sqrt(Math.Max(0, 1 - Math.Pow((t - .8) / .2, 2.4)));
        int x0 = (int)Math.Max(1, s.Min(q => q.X) - w - 2), x1 = (int)Math.Min(W - 2, s.Max(q => q.X) + w + 2), y0 = (int)Math.Max(1, s.Min(q => q.Y) - w - 2), y1 = (int)Math.Min(H - 1, s.Max(q => q.Y) + w + 2);
        int bw = x1 - x0 + 1, bh = y1 - y0 + 1; if (bw <= 0 || bh <= 0) return; var bd = new double[bw * bh]; var ba = new double[bw * bh]; var bs = new double[bw * bh]; Array.Fill(bd, 1e9);
        for (int i = 0; i + 1 < n; i++)
        {
            Pt d = s[i + 1] - s[i]; double l2 = Math.Max(1e-6, d.X * d.X + d.Y * d.Y), m = w + 3; // the walk stays on the segments, so a whole wheel is cheap
            for (int y = (int)Math.Max(y0, Math.Min(s[i].Y, s[i + 1].Y) - m); y <= Math.Min(y1, Math.Max(s[i].Y, s[i + 1].Y) + m); y++) for (int x = (int)Math.Max(x0, Math.Min(s[i].X, s[i + 1].X) - m); x <= Math.Min(x1, Math.Max(s[i].X, s[i + 1].X) + m); x++)
            { Pt v = new Pt(x + .5, y + .5) - s[i]; double t = Math.Clamp((v.X * d.X + v.Y * d.Y) / l2, 0, 1); Pt o = v - d * t; double dd = o.X * o.X + o.Y * o.Y; int z = (y - y0) * bw + x - x0; if (dd < bd[z]) { bd[z] = dd; ba[z] = (i + t) / (n - 1); bs[z] = d.X * v.Y - d.Y * v.X; } }
        }
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
        {
            Pt q = new(x + .5, y + .5); int b = (y - y0) * bw + x - x0; if (bd[b] > 1e8) continue; double best = bd[b], at = ba[b], side = bs[b];
            double dist = Math.Sqrt(best), wd = Wd(at), h = (q - heart).Length; int j = y * W + x; bool inEye = h < eye + .6;
            if (dist > wd && !inEye) { if (dist < wd + 1.05 && g.C.Px[j].A > 0) g.C.Px[j] = r.Line; continue; }
            // frayed edge between the barbs
            int barb = (int)Math.Floor(at * len + (dist < 0 ? 0 : -dist * .9) + 200) % 4; if (!inEye && at > .2 && at < .86 && dist > wd * .72 && barb == 0) { if (g.C.Px[j].A > 0) g.C.Px[j] = r.Line; continue; }
            Rgba k;
            if (inEye)
            {
                double z = h / eye; Pt hv = q - heart; double notch = hv.X * back.X + hv.Y * back.Y; // the violet heart opens towards the quill
                k = z > .98 ? r.Line : z > .78 ? (hv.X + hv.Y < 0 ? Gold.Light : GoldC) : z > .64 ? Rgba.Hex("0A5048") : z > .4 ? (hv.X + hv.Y < -eye * .35 ? Pearl : Aqua) : notch > eye * .18 && Math.Abs(hv.X * back.Y - hv.Y * back.X) < .8 ? Aqua : Rgba.Hex("2A1478");
                if (eye < 4.6) k = z > .72 ? GoldC : z > .34 ? Aqua : Rgba.Hex("2A1478");
                if (glow > .35) k = z > .98 ? r.Line : z > .78 ? Gold.Hi : z > .64 ? Emerald : z > .4 ? (glow > .7 ? Rgba.Hex("FFFFFF") : Rgba.Hex("B8FFF4")) : z > .2 ? Aqua : Violet;
            }
            else
            {
                bool lit = side < 0; k = dist < .75 ? (at < .55 ? GoldD : r.Hi) : dist > wd - 1.2 ? (lit ? r.Light : r.Dark) : barb == 1 ? r.Dark : lit && barb == 3 ? r.Light : r.Mid;
                if (at < .45 && dist >= .75) k = r.Dark; if (glow > .4 && at > .5 && barb == 3) k = r.Hi;
            }
            g.C.Px[j] = k; g.M[j] = Mat.None;
        }
    }

    // ---- fans: ribs are mirrored feather blades, cloth between them ---------------------
    void Item(bool far)
    {
        Pt h = far ? HaF : HaN; double d = far ? p.FF : p.NF, o = far ? p.FO : p.NO;
        switch (far ? p.Far : p.Near)
        {
            case DubItem.Fan: Fan(h, d, o, far); break;
            case DubItem.Mirror:
                g.Add(Mat.Metal, Ink, t => t.Ribbon(new[] { h - Dir(d, 4), h + Dir(d, 5), h + Dir(d, 9) }, 1.2, 1.2, 1.6).Form(Gold, 1, 1)); g.Add(Mat.Metal, Ink, t => { Pt c = h + Dir(d, 15); t.Disc(c, 7.4, 8.4, d + 90).Form(Gold, 1, 1); var m = new PixelCanvas(W, H); m.Ellipse(c, 5.2, 6.2, (u, v) => u + v < -.5 ? Rgba.Hex("FFFFFF") : u + v < .1 ? Aqua : u - v > .7 ? Ultra : Pearl, d + 90); t.C.Blit(m, 0, 0); }); break;
            case DubItem.Volley: for (int i = 0; i < 5; i++) Dart(h, d + (i - 2) * 21, 27); break;
            case DubItem.Feather: Plume([h - Dir(d, 6), h + Dir(d, 6), h + Dir(d + 6, 16), h + Dir(d + 14, 27)], 6.6, 4.8, FeatherGreen, 0, 0, 0); break;
        }
    }
    /// <summary>A throwing feather: green blade, gold edge, pearl point.</summary>
    void Dart(Pt a, double d, double l)
    {
        Pt u = Dir(d), n = Dir(d + 90); Pt Q(double s, double c) => a + u * (l * s) + n * c;
        g.Add(Mat.Metal, Ink, t => { t.Shape(new[] { Q(0, -.8), Q(.35, -1), Q(.6, -3.2), Q(.84, -2.8), Q(1, 0), Q(.84, 2.8), Q(.6, 3.2), Q(.35, 1), Q(0, .8) }).Form(FeatherGreen, 1, 1); t.Stroke(Pearl, Q(.1, 0), Q(.98, 0)); t.Stroke(GoldC, Q(.58, 2.6), Q(.84, 2.2), Q(.98, 0)); });
    }
    void Fan(Pt at, double dir, double open, bool far)
    {
        Ramp m = far ? MirrorFar : Mirror, cloth = far ? RobeFar : Robe; open = Math.Max(0, open); int n = open < .12 ? 2 : 7; double spread = 7 + open * 134;
        if (n > 2)
        {
            var sector = new List<Pt> { at }; for (int i = 0; i <= 18; i++) sector.Add(at + Dir(dir - spread / 2 + spread * i / 18, 27.5));
            g.Add(Mat.None, cloth.Line, t =>
            {
                t.Shape(sector); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (t.In(x, y)) { Pt v = new Pt(x + .5, y + .5) - at; double rad = v.Length, a = Ang(default, v) - dir + spread / 2; a = ((a % 360) + 360) % 360; double fold = a / spread * 12 % 2; t.C.Px[y * W + x] = rad > 26 ? GoldC : rad is > 21.5 and < 23.1 && (int)(a * rad / 57.3) % 4 < 2 ? Aqua : fold < 1 ? cloth.Dark : cloth.Mid; }
            });
        }
        for (int i = 0; i < n; i++)
        {
            double a = dir - spread / 2 + spread * i / (n - 1); Pt u = Dir(a), v = Dir(a + 90); Pt Q(double s, double c) => at + u * (Blade * s) + v * c; bool lit = v.X + v.Y > 0; // light from the upper left
            g.Add(Mat.None, m.Line, t =>
            {
                var shape = new[] { Q(-.08, -.6), Q(.46, -.8), Q(.66, -4.2), Q(.82, -4.6), Q(.95, -2.4), Q(1, 0), Q(.95, 2.4), Q(.82, 4.6), Q(.66, 4.2), Q(.46, .8), Q(-.08, .6) }; t.Shape(shape);
                for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (t.In(x, y)) { Pt w = new Pt(x + .5, y + .5) - at; double s = w.X * u.X + w.Y * u.Y, c = w.X * v.X + w.Y * v.Y; bool up = lit ? c < 0 : c > 0; double glare = (s + c * 1.4 + i * 5) % 13; t.C.Px[y * W + x] = s < 19 ? (far ? GoldD : GoldC) : glare < 2.2 && s > 20 ? (far ? Peacock : Aqua) : up ? m.Light : m.Dark; }
                t.Stroke(m.Mid, Q(.4, 0), Q(.98, 0)); if (!far) { t.Dot(Q(.96, 0), Rgba.Hex("FFFFFF")); }
                Pt e = Q(.78, 0); foreach (var (x, y) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (1, -1), (-1, 1), (1, 1) }) t.Dot(e + new Pt(x, y), far ? GoldD : GoldC); t.Dot(e, far ? Violet : Rgba.Hex("2A1478"));
            });
        }
        g.Add(Mat.None, Ink, t => t.Disc(at, 2.4, 2.4).Form(Gold, 1, 1));
    }

    // ---- legs -------------------------------------------------------------------------------
    void Foot(Pt at, double rot, bool far)
    {
        Ramp r = far ? ClawFar : Claw; Pt Q(double x, double y) => at + new Pt(x, y).Rotate(rot);
        void Toe(Pt a, Pt b, Pt c, double w) => g.Add(Mat.Gold, Ink, t => { t.Ribbon(new[] { a, b, c }, w, w * .95, .5).Form(r, 1, 1); t.Dot(c - new Pt(1, 0), far ? GoldD : GoldC); });
        Toe(Q(-1, -3), Q(-4, -2.4), Q(-7.5, .6), 1.6); Toe(Q(0, -3), Q(7, -3.6), Q(12, .8), 2); Toe(Q(0, -3), Q(3.4, -2.2), Q(7.5, .8), 1.9);
        g.Add(Mat.Gold, Ink, t => { t.Ribbon(new[] { Q(-1, -13), Q(0, -8), Q(0, -2) }, 2, 1.9, 2.4).Form(r, 1, 1); t.Stroke(GoldC, Q(-2, -6.4), Q(2, -6.4)); t.Stroke(GoldD, Q(-2, -5.4), Q(2, -5.4)); });
    }
    void Leg(bool far)
    {
        Ramp r = far ? HakamaFar : Hakama; Pt hip = T(far ? 4 : -3, 0), foot = O + (far ? new Pt(p.FX, p.FY - 1) : new Pt(p.NX, p.NY - 1)); double rot = far ? p.FR : p.NR; Foot(foot, rot, far);
        var (knee, ank) = Ik(hip, foot + new Pt(-1, -7).Rotate(rot), 14.2, 14.2, far ? p.KneeF : p.KneeN); Pt u = (ank - knee) * (1 / Math.Max(1, (ank - knee).Length)), n = new(-u.Y, u.X), dr = new(-p.Drag * .8, 0);
        g.Add(Mat.Pants, r.Line, t =>
        {
            t.Ribbon(new[] { hip, Mix(hip, knee, .55), knee + dr * .3, ank + u * 1.5 + dr }, 6.4, 8, 9.4, 12.4).Form(r, 1, 3, far ? 0 : 1);
            foreach (double s in new[] { -6.5, -2, 2.5, 7 }) { t.Stroke(r.Dark, hip + n * (s * .4), knee + n * (s * .85) + dr * .3, ank + n * (s * 1.3) + dr + u); if (!far) t.Stroke(r.Light, hip + n * (s * .4 + 1.2), knee + n * (s * .85 + 1.4) + dr * .3, ank + n * (s * 1.3 + 1.8) + dr); }
            // the dotted hem of light
            for (double s = -12; s <= 12; s += 1) { t.Dot(ank + n * s + dr - u * 1.2, (int)(s + 12) % 3 == 0 ? (far ? Peacock : Aqua) : r.Line); t.Dot(ank + n * s + dr + u * .2, (int)(s + 12) % 3 == 0 ? (far ? Aqua : Pearl) : r.Line); t.Dot(ank + n * s + dr - u * 3, far ? GoldD : GoldC); }
        });
    }
    // sitting on his heels, hem spread around him
    void Folded()
    {
        double x = Hip.X, y = Hip.Y; g.Add(Mat.Pants, HakamaFar.Line, t => t.Ribbon(new[] { new Pt(x + 2, y), new(x + 14, y + 1), new(x + 27, y + 7) }, 7, 7.5, 5).Form(HakamaFar, 1, 2)); Foot(new(x - 13, Math.Min(Ground - 1, y + 13)), 0, false);
        g.Add(Mat.Pants, Hakama.Line, t =>
        {
            t.Shape(new[] { new Pt(x - 9, y - 3), new(x + 5, y - 5), new(x + 17, y), new(x + 25, y + 7), new(x + 23, y + 12), new(x + 4, y + 13), new(x - 16, y + 13), new(x - 14, y + 5) }, true).Form(Hakama, 1, 3, 1);
            for (int i = 0; i < 4; i++) { t.Stroke(Hakama.Dark, new(x - 4 + i * 3, y - 2), new(x - 6 + i * 7, y + 11)); t.Stroke(Hakama.Light, new(x - 3 + i * 3, y - 2), new(x - 4.6 + i * 7, y + 11)); } for (int i = -15; i < 23; i++) { t.Dot(new(x + i, y + 10.6), (i + 15) % 3 == 0 ? Aqua : Hakama.Line); t.Dot(new(x + i, y + 8.8), GoldC); }
        });
    }

    // ---- body -----------------------------------------------------------------------------------
    void HemDots(Part t, Pt a, Pt b, int every = 3) { int n = (int)Math.Ceiling((b - a).Length); for (int i = 0; i <= n; i++) { Pt q = Geo.Mix(a, b, (double)i / n); t.Dot(q, i % every == 0 ? Pearl : Robe.Line); } }
    void Torso()
    {
        double s = -p.Drag;
        // far side of the jacket
        g.Add(Mat.Cloth, RobeFar.Line, t => { t.Shape(new[] { T(7, -19), T(13, -14), T(14, -5), T(12, 3), T(14, 11) + new Pt(s, 0), T(8, 12) + new Pt(s, 0), T(7, 0) }).Form(RobeFar, 0, 2); t.Stroke(GoldD, T(9, 11) + new Pt(s, 0), T(8, 0)); });
        // feathered chest, carried like a medal
        g.Add(Mat.Skin, Breast.Line, t =>
        {
            t.Shape(new[] { T(-4, 1), T(-5, -16), T(1, -22), T(8, -20.5), T(15, -14), T(13.6, -6), T(8.6, 1) }, true).Form(Breast, 1, 3, 1);
            for (int row = 0; row < 5; row++) for (int i = 0; i < 4; i++) { Pt q = T(1 + i * 3.4 + row % 2 * 1.7, -18 + row * 3.6); t.Dot(q, Breast.Dark); t.Dot(q + new Pt(1, 1), Breast.Dark); t.Dot(q + new Pt(2, 0), Breast.Dark); t.Dot(q + new Pt(1, 0), row < 3 ? Breast.Hi : Breast.Light); }
        });
        // sash
        g.Add(Mat.None, Ink, t => { t.Shape(new[] { T(-8, -4.4), T(1, -3), T(10.6, -4.8), T(10.4, 1), T(1, 2.4), T(-8, 1.2) }).Form(Gold, 0, 2); t.Stroke(GoldD, T(-8, -1.4), T(1, -.2), T(10, -1.6)); });
        g.Add(Mat.None, Ink, t => { Pt c = T(6, -1); t.Disc(c, 3.8, 3.8).Form(Gold, 1, 1); t.Dot(c, Violet); foreach (var (x, y) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (1, -1), (-1, 1), (1, 1) }) t.Dot(c + new Pt(x, y), Aqua); });
        // near side of the jacket, open, falling to the thigh
        g.Add(Mat.Cloth, Robe.Line, t =>
        {
            Pt a = T(-13, 12) + new Pt(s * 1.5, 0), b = T(-1, 14) + new Pt(s * 1.2, 0); t.Shape(new[] { T(-9, -19), T(-1, -21), T(2.6, -16), T(1, -8), T(-1, -2), T(1.4, 4) + new Pt(s * .5, 0), b, T(-6, 11.4) + new Pt(s * 1.3, 0), a, T(-11.4, 0) + new Pt(s * .4, 0), T(-10, -10), T(-12, -15) }).Form(Robe, 1, 3, 1);
            t.Stroke(Robe.Dark, T(-6, -8), T(-7, 2) + new Pt(s * .5, 0), T(-8.5, 11) + new Pt(s * 1.3, 0)); t.Stroke(Robe.Light, T(-3, -4), T(-3, 4) + new Pt(s * .6, 0), T(-3.4, 11) + new Pt(s * 1.2, 0)); t.Stroke(GoldC, T(1.6, -16), T(0, -8), T(-1.8, -2), T(.4, 4) + new Pt(s * .5, 0), b); HemDots(t, a + new Pt(0, -2), b + new Pt(0, -2));
            foreach (Pt q in new[] { T(-7, 6) + new Pt(s, 0) }) { t.Dot(q, Ink); foreach (var (x, y) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) }) t.Dot(q + new Pt(x, y), Aqua); foreach (var (x, y) in new[] { (-2, 0), (2, 0), (0, -2), (0, 2), (-1, -1), (1, -1), (-1, 1), (1, 1) }) t.Dot(q + new Pt(x, y), GoldC); }
        });
    }
    void TorsoBack()
    {
        double s = -p.Drag; g.Add(Mat.Cloth, Robe.Line, t =>
        {
            Pt a = T(-13, 12) + new Pt(s, 0), b = T(13, 12) + new Pt(s, 0); t.Shape(new[] { T(-11, -18), T(0, -21), T(11, -18), T(10, -8), T(11, 2), b, a, T(-11, 2), T(-10, -8) }).Form(Robe, 2, 3, 1); t.Stroke(Robe.Dark, T(-6, -2), a + new Pt(6, 0)); t.Stroke(Robe.Dark, T(6, -2), b - new Pt(6, 0)); HemDots(t, a + new Pt(0, -2), b + new Pt(0, -2));
            var m = new PixelCanvas(W, H); Pt c = T(0, -11); m.Ellipse(c, 6, 6, GoldC); m.Ellipse(c, 4.6, 4.6, Emerald); m.Ellipse(c, 3.4, 3.4, Aqua); m.Ellipse(c, 1.8, 1.8, Rgba.Hex("2A1478")); t.C.Blit(m, 0, 0);
        });
        g.Add(Mat.None, Ink, t => t.Shape(new[] { T(-10, -5), T(10, -5), T(10, 0), T(-10, 0) }).Form(Gold, 0, 2));
    }
    void CollarBack() => g.Add(Mat.Cloth, RobeFar.Line, t => { t.Shape(new[] { T(-6, -17), T(-8, -31), T(-2, -27), T(7, -25), T(13, -29), T(11, -17) }).Form(RobeFar, 0, 2); t.Stroke(GoldC, T(-8, -30.4), T(-2, -26.4), T(7, -24.4), T(12.6, -28.4)); });
    void CollarFront() => g.Add(Mat.Cloth, Robe.Line, t => { t.Shape(new[] { T(-11, -16), T(-13.4, -30.5), T(-7.5, -27), T(-2.4, -21), T(2.6, -14.5), T(0, -12) }).Form(Robe, 1, 2, 1); t.Stroke(GoldC, T(-13, -29.6), T(-7.5, -26.2), T(-2.4, -20.2), T(2, -14.6)); });

    void Neckpiece()
    {
        Pt e = HP(12.4, 24), d = e - Neck; Pt n = new Pt(d.Y, -d.X) * (1 / Math.Max(1, d.Length)); double b = p.Bow; Pt m1 = Neck + d * .32 - n * b, m2 = Neck + d * .74 + n * (b * .6);
        CrestBack();
        g.Add(Mat.Fur, Body.Line, t =>
        {
            var path = new[] { Neck + new Pt(0, 3), m1, m2, e }; t.Ribbon(path, 7, 6.2, 4.9, 5.4).Form(Body, 2, 2, 1);
            var c = Curve(path, 8); for (int i = 2; i < c.Count - 2; i += 3) { Pt q = c[i + 1] - c[i - 1]; q *= 1 / Math.Max(.1, q.Length); Pt k = new(-q.Y, q.X); for (int j = -3; j <= 3; j += 2) { Pt z = c[i] + k * (j + i % 2); t.Dot(z, Body.Dark); t.Dot(z - q, j > 0 ? Emerald : Body.Light); } }
        });
        g.Stamp(DubLook.Head(p.Eye, p.Jaw, p.Fallen), Head, Turn, Mat.Fur, Ink);
    }
    // five plumes with a light on the tip
    void CrestBack()
    {
        for (int i = 0; i < 5; i++)
        {
            int k = new[] { 0, 4, 1, 3, 2 }[i]; Pt root = HP(9.5 + k * 1.7, 11); double a = 270 - 6 + Turn + (k - 2) * 19 * p.CrestW + p.Crest * (.6 + k * .1); Pt m = root + Dir(a, 6), e = root + Dir(a - p.Crest * .3, 12.5 - Math.Abs(k - 2) * 1.1); bool lit = k == ((int)Math.Floor(p.Pulse * 5) % 5 + 5) % 5 || p.Amp > 0 && Math.Cos(p.Pulse * Math.PI * 2) > .4;
            g.Add(Mat.None, Ink, t => { t.Ribbon(new[] { root, m, e }, .9, .8, 1.6); t.Form(FeatherTeal, 1, 0); }); g.Add(Mat.None, Ink, t => { t.Disc(e, 2.6, 2.6).Form(k % 2 == 0 ? FeatherViolet : FeatherGreen, 1, 1); t.Dot(e, lit ? Rgba.Hex("FFFFFF") : Aqua); foreach (var (x, y) in new[] { (-1, 0), (0, -1), (1, 0), (0, 1) }) t.Dot(e + new Pt(x, y), lit ? Aqua : k % 2 == 0 ? Ultra : Emerald); });
        }
    }

    void Arm(bool far)
    {
        Pt s = far ? ShF : ShN, e = far ? ElF : ElN, h = far ? HaF : HaN; Ramp r = far ? RobeFar : Robe; Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X); if (n.Y < 0) n = n * -1; Pt dr = new(-p.Drag * .7, 0);
        // hand and bangles
        g.Add(Mat.Fur, Body.Line, t => t.Ribbon(new[] { e, h }, 2.8, 2.4).Form(Body, 1, 1)); g.Add(Mat.Fur, Ink, t => t.Disc(h, 3.5, 3.2).Form(far ? Body with { Mid = Body.Dark, Light = Body.Mid } : Body, 1, 1));
        g.Add(Mat.None, Ink, t => { Pt b = h - u * 4.4; t.Ribbon(new[] { b - u * 1.2, b + u * 1.2 }, 3.4, 3.4).Form(Gold, 1, 1); });
        g.Add(Mat.Cloth, r.Line, t =>
        {
            Pt c = h - u * 6.6, low = c + new Pt(-2.5, 12) + dr, low2 = Mix(e, h, .1) + new Pt(-3, 10) + dr; if (Math.Abs(u.X) < .45) { double sg = far ? 1 : -1; low = c + new Pt(sg * 8.5, u.Y > 0 ? 2.5 : 9) + dr; low2 = Mix(e, h, .1) + new Pt(sg * 7, u.Y > 0 ? 3 : 8) + dr; }
            t.Shape(new[] { Mix(e, h, .1) - n * 4.2, c - n * 4, c + n * 3, low, low2, e + n * 4 }); t.Ribbon(new[] { s, Mix(s, e, .5), e, Mix(e, c, .6) }, 5.6, 5.4, 5, 4); t.Form(r, 1, 2, far ? 0 : 1);
            t.Stroke(r.Dark, Mix(s, e, .6), e, Mix(low, low2, .6)); t.Stroke(far ? GoldD : GoldC, c - n * 3.6, c + n * 3, low); int len = (int)(low - c).Length; for (int i = 0; i < len; i += 3) t.Dot(Mix(c, low, i / (double)len) - u * 2, far ? Aqua : Pearl);
        });
    }
}
