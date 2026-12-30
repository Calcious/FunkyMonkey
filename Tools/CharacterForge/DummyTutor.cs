using ForgeCore;
using static CharacterForge.Dummy;
namespace CharacterForge;

/// <summary>
/// The practice dummy once it has been let off its stand: on a cart with a spring, holding a foam mallet.
/// Same straw, hair and glasses as <see cref="Dummy"/>. All positions are pixels from the pivot, y up is negative.
/// The clips are in DummyTutorClips.cs.
/// </summary>
public static partial class DummyTutor
{
    public const int W = 192, H = 144; const double PX = 96, PY = 136;
    static Rgba C(string h) => Rgba.Hex(h);
    static readonly Rgba Ink = CorePalette.Ink, Gold = CorePalette.Gold, Mag = CorePalette.Magenta;
    static readonly Ramp Foam = Ramp.Of("5A2012", "A8431C", "E2622B", "FF9450", "FFCB98"), Cream = Ramp.Of("5A3A2A", "BFA27C", "F3E3C3", "FFF4DC", "FFFFFF");
    static readonly Ramp Tin = Ramp.Of("18222C", "3C4A5A", "6D8090", "A9BDC4", "E8F4F0"), Card = Ramp.Of("2E1C18", "7A5238", "A87A50", "CDA070", "E8C898");
    static readonly Ramp Brass = Ramp.Of("5A3512", "9A6420", "F2B134", "FFDF80", "FFF4C8"), Spoon = Ramp.Of("4A2A1E", "A06A3A", "D09A5C", "EDC488", "FFE8BC");
    static readonly Ramp Comb = Ramp.Of("5A2A12", "A84A1E", "E2622B", "FF9A55", "FFD0A0"), Sash = Ramp.Of("3A0A22", "7A1D48", "B8245F", "F0227A", "FF7AAE");
    static readonly Ramp Robe = Ramp.Of("2A3A48", "7A98A0", "B9D4D0", "DDF0E6", "FFFFFF"), Puff = Ramp.Of("4A5A5C", "8FA6A2", "C4D6CE", "E6F0E6", "FFFFFF"), Dust = Ramp.Of("3A2E30", "9A8672", "CDBB9A", "EADBBC", "FFF4DC");

    enum Mood { Smirk, Angry, Dizzy, Oh }

    sealed record Pose
    {
        public double Lean, Bend, Head, Turn = 32, Sag, Slip, Drop, Lift, Tilt, Roll, X;
        public double? Look;                       // where the face points when it does not follow the chest
        public Mood Mood; public int Bits = -1;
        // mallet
        public Pt Grip = new(27, -58), Foamy = new(33, -21); public double Yaw, Flat, Low, Tail = 9; public double? Axis; // Foamy: middle of the head, Flat/Low: squeezed along or across the barrel
        public bool Front = true, ArmsBack; public double Long = 19; public double? L, R; // hands on the stick, counted from the grip towards the foam
        public Pt? LTo; // or the left hand somewhere else
        // costume
        public Pt? HelmAt; public double HelmA, HelmX, HelmY, Wob, Wind; public Pt? PlateAt; public double PlateA, FlagA; public bool Pick;
        public (double x, double y, double r)[] Steam = [], Dirt = [];
        public Action<Fig> After;
    }

    static double M(double a, double b, double t) => a + (b - a) * t;
    static Pose Mix(Pose a, Pose b, double t) => b with
    {
        Lean = M(a.Lean, b.Lean, t), Bend = M(a.Bend, b.Bend, t), Head = M(a.Head, b.Head, t), Turn = M(a.Turn, b.Turn, t), Sag = M(a.Sag, b.Sag, t), Slip = M(a.Slip, b.Slip, t), Drop = M(a.Drop, b.Drop, t), Lift = M(a.Lift, b.Lift, t),
        Tilt = M(a.Tilt, b.Tilt, t), X = M(a.X, b.X, t), Grip = Geo.Mix(a.Grip, b.Grip, t), Foamy = Geo.Mix(a.Foamy, b.Foamy, t), Yaw = M(a.Yaw, b.Yaw, t), Flat = M(a.Flat, b.Flat, t), Low = M(a.Low, b.Low, t), HelmA = M(a.HelmA, b.HelmA, t), HelmX = M(a.HelmX, b.HelmX, t), HelmY = M(a.HelmY, b.HelmY, t), FlagA = M(a.FlagA, b.FlagA, t),
        Look = b.Look == null && a.Look == null ? null : M(a.Look ?? a.Turn, b.Look ?? b.Turn, t)
    };

    static Fig Draw(Pose p, bool samurai)
    {
        var g = new Fig(W, H);
        double a = p.Turn * Math.PI / 180, side = Math.Sin(a), front = Math.Cos(a), ha = (p.Look ?? p.Turn) * Math.PI / 180, hs = Math.Sin(ha), hf = Math.Cos(ha), back = side >= 0 ? -1 : 1;
        Pt P(Pt q) => new(PX + q.X, PY + q.Y);
        // The cart tips over the wheel it stands on.
        double pivot = p.Tilt < 0 ? -16 : 16; Pt Cart(double x, double y) => P(new Pt(pivot, 0) + new Pt(x - pivot, y).Rotate(p.Tilt) + new Pt(0, -p.Lift));
        Pt foot = Cart(0, -13), waist = foot + new Pt(p.X, -27 + p.Drop).Rotate(p.Lean), neck = waist + new Pt(0, -26).Rotate(p.Lean + p.Bend); double ua = p.Lean + p.Bend, heada = ua + p.Head;
        Pt Hem(double x, double y) { Pt q = waist + new Pt(x, y).Rotate(p.Lean); return new(q.X, Math.Min(q.Y, foot.Y + 5)); }
        Pt Up(double x, double y) => waist + new Pt(x, y).Rotate(ua);
        Pt Hd(double x, double y) => neck + new Pt(x, y).Rotate(heada);

        void Cloud((double x, double y, double r)[] l, Ramp r) { foreach (var (x, y, s) in l) g.Add(Mat.Metal, Rgba.Clear, q => q.Disc(P(new(x, y)), s, s * .85).Disc(P(new(x + s * .9, y + s * .3)), s * .65, s * .6).Disc(P(new(x - s * .9, y + s * .25)), s * .7, s * .65).Form(r, 1, 1)); }


        void Flag()
        {
            double bx = -11 * side; Pt lo = Up(bx, -4); Pt Pole(double y) => lo + new Pt(back * 19 * -y / 46, y).Rotate(ua + p.FlagA); Pt top = Pole(-50);
            g.Add(Mat.Leather, Wood.Line, q => q.Ribbon(new[] { lo, top }, 1.1, 1.1).Form(Wood, 1, 0));
            Pt F(double u, double v) => Pole(-49 + v) + new Pt(back * u, Math.Sin(p.Wind + u * .35) * (1 + u * .09) + u * .12);
            g.Add(Mat.Cloth, Teal.Line, q =>
            {
                q.Shape(new[] { F(0, 0), F(6, 0), F(12, 0), F(18, 1), F(13, 9), F(18, 17), F(12, 17), F(6, 17), F(0, 17) }).Form(Teal, 2, 2);
                Pt o = F(7, 8.5); var s = Enumerable.Range(0, 10).Select(k => o + new Pt(Math.Sin(k * Math.PI / 5), -Math.Cos(k * Math.PI / 5)) * (k % 2 == 0 ? 5.6 : 2.6)).ToList(); q.Paint(s, Gold);
            });
        }
        if (samurai && front >= 0) Flag();

        // ---- arms: straw sleeves on a crossbar, but they have learned to bend ----
        Pt dir = (p.Foamy - p.Grip) * (1 / Math.Max(1, (p.Foamy - p.Grip).Length));
        Pt Shoulder(int s) => Up(10 * front * s, -19);
        (Pt mid, Pt end, bool hold) Reach(int s)
        {
            double? on = s > 0 ? p.R : p.L; Pt? to = on != null ? P(p.Grip + dir * on.Value) : s < 0 && p.LTo != null ? P(p.LTo.Value) : null;
            if (to is { } t) { var (m, e) = Geo.Ik(Shoulder(s), t, p.Long, p.Long, t.X >= Shoulder(s).X ? 1 : -1); return (m, e, true); }
            double reach = 25 * front * s; Pt end = Up(reach, -19 + p.Sag + Math.Abs(side) * 1.5); return (Geo.Mix(Shoulder(s), end, .5), end, false);
        }
        void Fist(int s) { var (m, e, hold) = Reach(s); if (!hold) return; double an = Geo.Ang(m, e); g.Add(Mat.Hair, Straw.Line, q => { q.Disc(e, 4.4, 4).Form(Straw, 1, 1); Pt n = Geo.Dir(an + 90); q.Stroke(Straw.Dark, e - n * 1 + Geo.Dir(an, -2), e - n + Geo.Dir(an, 4)); q.Stroke(Straw.Hi, e - n * 3 + Geo.Dir(an, -2), e - n * 2 + Geo.Dir(an, 3)); }); }
        void Arm(int s)
        {
            Pt from = Shoulder(s); var (mid, to, hold) = Reach(s);
            if (!hold && Math.Abs(front) < .28) g.Add(Mat.Hair, Straw.Line, q => q.Disc(Up(25 * front * s, -18), 5, 5).Form(Straw, 1, 1));
            else
            {
                Pt d = (to - mid) * (1 / Math.Max(1, (to - mid).Length)), n = new(-d.Y, d.X);
                if (!hold) g.Add(Mat.Leather, Wood.Line, q => q.Ribbon(new[] { mid, to + d * 6 }, 1.6, 1.6).Form(Wood));
                g.Add(Mat.Hair, Straw.Line, q =>
                {
                    q.Shape(Geo.Ribbon(new[] { from, mid, to }, 4.6, 4.8, 5)).Disc(mid, 4.7, 4.7);
                    var tuft = new List<Pt> { to + n * 5.4 - d * 3 }; for (int k = 0; k < 5; k++) tuft.Add(to + n * (5 - k * 2.5) + d * (k % 2 == 0 ? 4 : 0)); tuft.Add(to - n * 5.4 - d * 3); q.Shape(tuft).Form(Straw, 1, 2);
                    for (int k = -1; k <= 1; k++) { q.Stroke(k == 0 ? Straw.Dark : Straw.Hi, from, mid + n * (k * 2.4)); q.Stroke(k == 0 ? Straw.Dark : Straw.Hi, mid + n * (k * 2.4), to + n * (k * 2.8) + d * 2); }
                    Pt band = Geo.Mix(mid, to, .45); q.Stroke(Mag, band + n * 6, band - n * 6); q.Stroke(C("9A1650"), band + d + n * 6, band + d - n * 6);
                });
            }
            if (samurai && !(s < 0 && p.PlateAt != null)) Plate(Up(13 * front * s, -23), ua * .5 + (hold ? Math.Clamp((to.X - from.X) * -.5, -16, 16) : -8 * s * front) , .45 + .55 * Math.Abs(front));
        }
        // Shoulder plate: three strips of a cardboard box, tied with string.
        void Plate(Pt at, double deg, double wide)
        {
            Pt Q(double x, double y) => at + new Pt(x * wide, y).Rotate(deg);
            for (int k = 2; k >= 0; k--) g.Add(Mat.Leather, Card.Line, q => { double y = k * 5.5, w = 7 + k * .7; q.Shape(new[] { Q(-w, y - 1), Q(w, y - 1), Q(w + .5, y + 6), Q(-w - .5, y + 6) }).Form(Card, 1, 1); });
            g.Add(Mat.Metal, Rgba.Clear, q => { foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) q.Free(k % 2 == 0 ? Cream.Mid : Cream.Dark, Q(s * 3.4 - 1.5, k * 5.5 + 1), Q(s * 3.4 + 1.5, k * 5.5 + 4)); });
        }

        // ---- the mallet ----
        void Mallet()
        {
            Pt c = P(p.Foamy), gr = P(p.Grip), n = p.Axis is { } ax ? Geo.Dir(ax) : new Pt(-dir.Y, dir.X), d = new(n.Y, -n.X); double yaw = p.Yaw * Math.PI / 180, L = Math.Max(1.5, (15 - p.Flat) * Math.Cos(yaw)), R = 11 + p.Flat * .5 - p.Low, e = 2 + (R - 2) * Math.Abs(Math.Sin(yaw)); L += p.Low * .5;
            g.Add(Mat.Leather, Wood.Line, q => q.Ribbon(new[] { gr - dir * p.Tail, c }, 2, 1.8).Form(Spoon, 1, 1));
            g.Add(Mat.Leather, Wood.Line, q => q.Disc(gr - dir * p.Tail, 2.8, 2.8).Form(Comb, 1, 1));
            g.Add(Mat.Gold, Foam.Line, q =>
            {
                for (int y = (int)c.Y - 24; y < c.Y + 24; y++) for (int x = (int)c.X - 24; x < c.X + 24; x++)
                {
                    Pt o = new Pt(x + .5, y + .5) - c; double u = o.X * n.X + o.Y * n.Y, v = o.X * d.X + o.Y * d.Y, over = Math.Max(0, Math.Abs(u) - L) / e, bulge = R * (1 + p.Flat * .02 * (1 - u * u / (L * L + 1))), r = v / bulge; if (over * over + r * r > 1) continue;
                    double face = Math.Sqrt(Math.Pow((u - L) / e, 2) + r * r); bool cream; double lit;
                    if (p.Yaw > 20 && face <= 1) { cream = face < .3 || face is > .55 and < .82; lit = -(o.X + o.Y) / (2 * R) * .8; }
                    else { cream = (int)Math.Floor((u + L) / (2 * L / 5) + 100) % 2 == 1; double nx = d.X * r + n.X * u / (L + e) * .5, ny = d.Y * r + n.Y * u / (L + e) * .5; lit = -(nx * .5 + ny * .85); }
                    Ramp k = cream ? Cream : Foam; q.C.Set(x, y, lit > .62 ? k.Light : lit < -.55 ? k.Dark : k.Mid);
                }
            });
        }
        int far = side >= 0 ? 1 : -1;
        if (!p.Front) { Mallet(); Fist(far); }
        Arm(far);

        // ---- the cart: a plank on four wheels, a shoe that holds on to the rail, and a spring ----
        void Wheel(double x, double r, Ramp w)
        {
            Pt o = Cart(x, -r); g.Add(Mat.Metal, Ink, q => { q.Disc(o, r, r).Form(w, 1, 1); for (int k = 0; k < 2; k++) { Pt s = Geo.Dir(p.Roll + k * 90, r - 1.4); q.Stroke(w.Dark, o - s, o + s); } q.Dot(o, Gold).Dot(o + new Pt(-1, 0), Gold).Dot(o + new Pt(-1, -1), Brass.Hi).Dot(o + new Pt(0, -1), Gold); });
        }
        g.Add(Mat.Metal, Tin.Line, q => q.Shape(new[] { Cart(-4, -8), Cart(4, -8), Cart(3, -1), Cart(-3, -1) }).Form(Tin, 1, 1));
        Wheel(-9, 4, Ramp.Of("0B1418", "1C2A30", "33464A", "4A6064", "6A8488")); Wheel(9, 4, Ramp.Of("0B1418", "1C2A30", "33464A", "4A6064", "6A8488"));
        g.Add(Mat.Leather, Wood.Line, q => { q.Shape(new[] { Cart(-24, -13), Cart(24, -13), Cart(23, -7), Cart(-23, -7) }).Form(Wood, 1, 1); q.Stroke(Wood.Dark, Cart(-20, -10), Cart(-8, -10)).Stroke(Wood.Dark, Cart(8, -10), Cart(20, -10)); });
        Wheel(-17, 5, Tin); Wheel(17, 5, Tin);
        g.Add(Mat.Leather, Wood.Line, q => q.Ribbon(new[] { foot + new Pt(0, 2), waist }, 2.6, 2.6).Form(Wood, 1, 1));
        g.Add(Mat.Metal, Tin.Line, q =>
        {
            Pt lo = Cart(0, -14), hi = waist + new Pt(0, 8).Rotate(p.Lean); if (hi.Y > lo.Y - 6) hi = new(hi.X, lo.Y - 6); Pt x = new Pt(7, 0).Rotate((p.Lean + p.Tilt) * .5);
            for (int k = 0; k < 5; k++) { Pt m = Geo.Mix(lo, hi, k / 4.0), s = Geo.Mix(lo, hi, (k + .5) / 4); q.Free(Tin.Light, m - x, m + x).Free(Tin.Mid, m - x + new Pt(0, 1), m + x + new Pt(0, 1)); if (k < 4) q.Free(Tin.Dark, m + x, s - x * .4); }
        });
        g.Add(Mat.Leather, Wood.Line, q => q.Shape(new[] { Cart(-8, -13), Cart(-7, -16), Cart(7, -16), Cart(8, -13) }).Form(Wood, 1, 0));

        // ---- straw, waistcoat, belt: as on the stand ----
        g.Add(Mat.Hair, Straw.Line, q =>
        {
            double hem = 17 - Math.Max(0, p.Drop) * .15; var b = new List<Pt> { Up(-11, -25), Up(11, -25), Up(14, -14), Up(9, 0), Hem(13, hem - 6) };
            for (int k = 0; k <= 8; k++) b.Add(Hem(13 - k * 3.25, hem - (k % 2 == 0 ? 0 : 5))); b.Add(Hem(-13, hem - 6)); b.Add(Up(-9, 0)); b.Add(Up(-14, -14));
            q.Shape(b).Form(Straw, 2, 3);
            for (int k = -3; k <= 3; k++) { q.Stroke(k % 2 == 0 ? Straw.Dark : Straw.Hi, Up(k * 3.6, -23), Up(k * 2.4, -1)); q.Stroke(k % 2 == 0 ? Straw.Light : Straw.Dark, Up(k * 2.4, 2), Hem(k * 3.6, hem - 3)); }
        });
        g.Add(Mat.Cloth, Rgba.Clear, q =>
        {
            q.Shape(new[] { Up(-12, -26), Up(12, -26), Up(15, -14), Up(11, -3), Up(-11, -3), Up(-15, -14) });
            double x = 13 * side; if (front > 0) q.Cut(new[] { Up(x - 7 * front - 1, -27), Up(x + 7 * front + 1, -27), Up(x + 3 * front, -2), Up(x - 3 * front, -2) }); q.Form(Teal, 1, 2);
        });
        if (!samurai) g.Add(Mat.Cloth, Ink, q => q.Ribbon(new[] { Up(-10, 0), Up(0, 1), Up(10, 0) }, 2.2, 2.6, 2.2).Form(Sash, 1, 1));
        else
        {   // the belt of a bathrobe, with a bow and two long ends
            void Stripes(Part q, Pt u, Pt v, int every) { int m = (int)(v - u).Length / every; Pt nn = new Pt(-(v - u).Y, (v - u).X) * (4 / Math.Max(1, (v - u).Length)); for (int k = 1; k < m; k++) { Pt o = Geo.Mix(u, v, k / (double)m); q.Stroke(Teal.Light, o - nn, o + nn); } }
            g.Add(Mat.Cloth, Robe.Line, q => { q.Ribbon(new[] { Up(-10, 0), Up(0, 1), Up(10, 0) }, 3, 3.2, 3).Form(Robe, 1, 1); Stripes(q, Up(-11, 0), Up(11, 0), 4); });
            if (front > .1)
            {
                Pt k0 = Up(10 * side, 1); double sway = Math.Sin(p.Wind) * 2 - p.Lean * .25;
                foreach (int s in new[] { 1, -1 }) { Pt end = k0 + new Pt(s * 4 - sway, 15 + s); g.Add(Mat.Cloth, Robe.Line, q => { q.Ribbon(new[] { k0, Geo.Mix(k0, end, .5) + new Pt(s, 0), end }, 1.4, 1.9, 2.2).Form(Robe, 0, 1); Stripes(q, k0, end, 4); }); }
                foreach (int s in new[] { -1, 1 }) g.Add(Mat.Cloth, Robe.Line, q => q.Disc(k0 + new Pt(s * 4.4, -1), 3.6, 2.6, s * -20).Form(Robe, 1, 1)); g.Add(Mat.Cloth, Robe.Line, q => q.Disc(k0, 2, 2).Form(Robe, 0, 1));
            }
        }
        if (front > .1)
        {
            double x = 13 * side; g.Add(Mat.Gold, Rgba.Clear, q => q.Free(C("B07A24"), Up(x - 5 * front, -24), Up(x, -13), Up(x + 5 * front, -24)));
            g.Add(Mat.Gold, Ink, q => q.Disc(Up(x, -11), 1 + 2.6 * front, 3.4).Form(Brass, 1, 1));
        }
        if (samurai && front < 0) Flag();
        bool nearHolds = Reach(-far).hold && !p.ArmsBack; if (!nearHolds) { Arm(-far); if (p.ArmsBack) Fist(-far); }

        // ---- head ----
        g.Add(Mat.Leather, Sack.Line, q => q.Shape(new[] { Up(-4, -29), Up(4, -29), Up(5, -22), Up(-5, -22) }).Form(Sack));
        g.Add(Mat.Hair, Hair.Line, q =>
        {
            for (int k = 0; k < 14; k++) { double t = k / 14.0 * Math.Tau; q.Disc(Hd(Math.Sin(t) * 14.5, -17 + Math.Cos(t) * 12.5), 4.6, 4.6); }
            q.Disc(Hd(0, -17), 15.5, 13.5).Form(Hair, 1, 3);
            for (int k = 0; k < 40; k++) { double u = (k * 37 % 40) / 20.0 - 1, v = (k * 23 % 40) / 20.0 - 1; if (u * u + v * v > .9) continue; Pt c = Hd(u * 16, -17 + v * 14); q.Dot(c, k % 3 == 0 ? Hair.Hi : Hair.Light).Dot(c + new Pt(1, 1), Hair.Dark); }
        });
        if (hf > -.25)
        {
            double Fx(double deg) => 10 * Math.Sin(ha + deg * Math.PI / 180); double Fc(double deg) => Math.Cos(ha + deg * Math.PI / 180);
            g.Add(Mat.Skin, Sack.Line, q =>
            {
                q.Disc(Hd(Fx(0) * .45, -10), 5 + 5 * Math.Max(0, hf), 10).Form(Sack, 1, 2); if (Fc(0) < .2) return; Pt O(double deg, double y) => Hd(Fx(deg) * .8, y);
                if (p.Mood == Mood.Smirk) q.Stroke(Sack.Line, O(-22, -4), O(4, -2.5), O(24, -5));
                if (p.Mood == Mood.Angry) { q.Paint(new[] { O(-28, -5.5), O(28, -6), O(30, -2), O(-30, -2) }, Sack.Line); q.Stroke(Cream.Light, O(-22, -4), O(22, -4)); foreach (int k in new[] { -12, 8 }) q.Dot(O(k, -4), Sack.Line); }
                if (p.Mood == Mood.Dizzy) q.Stroke(Sack.Line, O(-26, -3), O(-12, -5), O(0, -2.5), O(12, -5), O(26, -3));
                if (p.Mood == Mood.Oh) { Pt m = O(0, -3.6); q.Paint(new[] { m + new Pt(-2, -2), m + new Pt(2, -2), m + new Pt(2, 2), m + new Pt(-2, 2) }, Sack.Line); }
            });
            foreach (int s in new[] { -1, 1 })
            {
                double c = Fc(s * 32); if (c < .2) continue; Pt o = Hd(Fx(s * 32) * 1.05, -12 + p.Slip);
                List<Pt> Star(double r) => Enumerable.Range(0, 10).Select(k => { double t = k * Math.PI / 5, d = k % 2 == 0 ? r : r * .52; return o + new Pt(Math.Sin(t) * d * (.35 + .65 * c), -Math.Cos(t) * d).Rotate(heada); }).ToList();
                g.Add(Mat.Metal, Ink, q => q.Shape(Star(7.4)).Form(Ramp.Of("5A3512", "C98C2C", "F2B134", "FFDF80", "FFF4C8")).Paint(Star(4.6), C("2A0E24"))); g.C.Set((int)o.X - 1, (int)o.Y - 1, Mag);
                if (p.Mood == Mood.Angry) g.Add(Mat.Hair, Rgba.Clear, q => q.Ribbon(new[] { Hd(Fx(s * 32) + s * 6 * c, -21.5), Hd(Fx(s * 32) - s * 3 * c, -16.5) }, 1.7, 1.5).Form(Hair, 0, 0).Stroke(Hair.Dark, Hd(Fx(s * 32) + s * 6 * c, -21), Hd(Fx(s * 32) - s * 3 * c, -16)));
            }
            if (Fc(0) > .2) g.Add(Mat.Metal, Rgba.Clear, q => q.Free(Gold, Hd(Fx(-8), -12 + p.Slip), Hd(Fx(8), -12 + p.Slip)));
        }
        if ((!samurai || p.Pick) && hf > -.6) { double x = -11 * hf; g.Add(Mat.Gold, Ink, q => q.Shape(new[] { Hd(x - 5, -27), Hd(x - 8, -35), Hd(x - 3, -37), Hd(x, -29) }).Form(Comb)); }

        // Colander with two wooden spoons; the pick has been promoted to crest.
        void Helmet()
        {
            Pt o = p.HelmAt is { } at ? P(at) : Hd(p.HelmX, -21 + p.HelmY); double deg = p.HelmAt != null ? p.HelmA : heada + p.HelmA, sh = p.HelmAt != null ? 5 : 8 * hs; Pt K(double x, double y) => o + new Pt(x, y).Rotate(deg);
            foreach (int s in new[] { -1, 1 })
            {
                double w = s * p.Wob; Pt b = K(sh + s * 5, -7); Pt S(double x, double y) => b + new Pt(s * x, y).Rotate(deg + w);
                g.Add(Mat.Gold, Spoon.Line, q => { q.Ribbon(new[] { S(0, 2), S(6, -3), S(10.5, -10) }, 1.4, 1.3, 1.3); q.Form(Spoon, 1, 0); });
                g.Add(Mat.Gold, Spoon.Line, q => { q.Disc(S(12.5, -15), 3.7, 5.6, deg + w + s * 20).Form(Spoon, 1, 1); q.C.Ellipse(S(12.5, -15), 1.6, 3.2, Spoon.Dark, deg + w + s * 20); });
            }
            foreach (int s in new[] { -1, 1 }) g.Add(Mat.Metal, Tin.Line, q => q.Shape(new[] { K(s * 16, -3), K(s * 22, -3), K(s * 22, 2), K(s * 16, 2) }).Form(Tin, 1, 1));
            g.Add(Mat.Metal, Tin.Line, q =>
            {
                q.Shape(Enumerable.Range(0, 13).Select(k => { double t = Math.PI * k / 12; return K(-Math.Cos(t) * 17, -Math.Sin(t) * 15); }).ToList()).Form(Tin, 3, 4, 1);
                for (int r = 0; r < 3; r++) for (int k = -3; k <= 3; k++) { double x = (k + (r % 2) * .5) * (5 - r * .7), y = -4 - r * 3.6; if (x * x / 210 + y * y / 170 < 1) q.Dot(K(x, y), Tin.Line); }
            });
            g.Add(Mat.Metal, Tin.Line, q => q.Shape(new[] { K(-18.5, -2), K(18.5, -2), K(18.5, 2), K(-18.5, 2) }).Form(Tin, 1, 1));
            if (hf > 0 || p.HelmAt != null) g.Add(Mat.Gold, Ink, q => { q.Shape(new[] { K(sh - 3, -1), K(sh - 5, -9), K(sh - 2.5, -8), K(sh, -11), K(sh + 2.5, -8), K(sh + 5, -9), K(sh + 3, -1) }).Form(Comb, 1, 1); });
        }
        if (samurai) Helmet();
        if (samurai && p.PlateAt is { } pl) Plate(P(pl), p.PlateA, 1);


        if (p.Front) Mallet();
        if (nearHolds) Arm(-far);
        if (!p.ArmsBack) Fist(-far); if (p.Front) Fist(far);

        if (p.Bits >= 0) for (int k = 0; k < 7; k++)
        {
            double t = p.Bits + 1, v = -1.2 - k * .8, x = PX - 10 + v * t * 3.4 * (k % 3 == 0 ? -.6 : 1), y = 68 + k * 4 - t * (6 - k * .6) + t * t * 1.9; Pt o = new(Math.Clamp(x, 4, W - 6), Math.Clamp(y, 4, 132)), d = new Pt(3, 0).Rotate(k * 50 + t * 40);
            g.C.Line(o - d * .5, o + d * .5, k % 2 == 0 ? Straw.Hi : Straw.Light);
        }
        g.ClearBelow((int)PY);
        g.Rim(m => m is Mat.Hair or Mat.Cloth or Mat.Skin ? Mag : m == Mat.Leather ? C("A83A68") : Rgba.Clear, -1, -1, (x, y) => y < 122);
        g.Finish(Ink); Cloud(p.Dirt, Dust); Cloud(p.Steam, Puff); g.ClearBelow((int)PY + 1); p.After?.Invoke(g);
        foreach (int s in new[] { -1, 1 }) if ((s > 0 ? p.R : p.L) is { } on) { double miss = (Reach(s).end - P(p.Grip + dir * on)).Length; if (miss > 2) Console.WriteLine($"  hand {(s > 0 ? "R" : "L")} misses the stick by {miss:0.0} (lean {p.Lean:0} drop {p.Drop:0})"); }
        return g;
    }
}
