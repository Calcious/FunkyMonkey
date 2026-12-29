using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

public enum Mouth { Smirk, Flat, Shout, Small, Grit, Chew }
public enum Hand { Fist, Point, Open, Pinch, Drape, Horns, Thumb, Peace }

/// <summary>Funky in close view, 240x240. The head is the dialogue portrait, the clothes are the sprite's, both redrawn from joints so they can act. Colors match FunkyLook.Classic.</summary>
public sealed class Doll : Fig
{
    public static readonly Rgba Ink0 = CorePalette.Ink, White = Rgba.Hex("FFF8E6"), Accent = CorePalette.Magenta, AccentDark = Rgba.Hex("8E1E3A"), AccentHi = Rgba.Hex("FF7DB0");
    public static readonly Ramp Fur = Ramp.Of("1A0A10", "3A111B", "5E1F2C", "8E3644", "B8605E"), Skin = Ramp.Of("2A0E16", "7A3238", "B0706A", "DDA491", "F6D6C0"), SkinFar = Ramp.Of("1E0A10", "4A1420", "7A3238", "B0706A", "DDA491"),
        Haori = Ramp.Of("0C2226", "174244", "1F5A57", "2C8A80", "35B5A2"), HaoriFar = Ramp.Of("0B1A1E", "123233", "174244", "1F5A57", "2C8A80"), Hakama = Ramp.Of("5A2A2E", "C79C86", "E6CFB2", "F3E3C3", "FFF8E6"), HakamaFar = Ramp.Of("4A1420", "84544C", "B08C7C", "CFB49E", "E6D2B8"),
        Gold = Ramp.Of("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0"), Obi = Ramp.Of("4A1A20", "A53E26", "E2622B", "F68A3C", "FFB25A"), Straw = Ramp.Of("3A2018", "9A6430", "CF9A4C", "EBC67C", "FFEDB8"),
        Bead = Ramp.Of("2A100A", "7A3A16", "B4642A", "DE9444", "FFD08A"), Master = Ramp.Of("3A140A", "B0561F", "F08A30", "FFC060", "FFF0C0"), Steel = Ramp.Of("14202A", "5A7488", "A9C0CC", "E4EEF0", "FFFFFF"), Saya = Ramp.Of("0B1418", "4A1420", "8E2C3C", "C04A54", "F08A78");

    public double K = 1.1, Lean = 0, HeadRot = 0; public Pt Neck = new(120, 110), HeadOff = new(0, 0);
    /// <summary>Blows mane, hems and sleeves: positive to the right, negative to the left; Lift raises them.</summary>
    public double Wind = -2, Lift = 0;
    public Ramp Coat = Haori, CoatFar = HaoriFar; public bool Cardigan;

    public Doll() : base(240, 240) { }
    /// <summary>A place on the body, measured from the base of the neck.</summary>
    public Pt B(double x, double y) => Neck + new Pt(x * K, y * K).Rotate(Lean);
    /// <summary>A place on the head, in the coordinates of the 96x96 portrait.</summary>
    public Pt Hd(double x, double y) => Neck + HeadOff + new Pt((x - 54) * K, (y - 71) * K).Rotate(HeadRot);
    Pt[] Hs(params double[] v) => Pts(v).Select(p => Hd(p.X, p.Y)).ToArray();
    Pt[] Bs(params double[] v) => Pts(v).Select(p => B(p.X, p.Y)).ToArray();
    public Pt ShN => B(-25, 14); public Pt ShF => B(20, 15); public Pt Hip => B(-3, 72);

    // ---------------------------------------------------------------- body
    public void Torso(double length = 68)
    {
        double e = length;
        Add(Mat.Fur, Fur.Line, t => t.Shape(Bs(-16, -8, 12, -8, 18, 10, 14, e, -14, e)).Vol(Fur, 7 * K).Stroke(Fur.Dark, Bs(-4, 16, -1, 30)).Stroke(Fur.Light, Bs(2, 14, 4, 26)).Stroke(Fur.Dark, Bs(6, 18, 5, 34)));
        Add(Mat.Cloth, CoatFar.Line, t => { t.Shape(Bs(12, -4, 20, 0, 29, 8, 30, 24, 26, e, 4, e, 10, 34, 13, 12)).Vol(CoatFar, 7 * K, 9); t.Stroke(CoatFar.Line, Bs(23, 24, 19, 40, 20, e)); });
        Add(Mat.Cloth, Obi.Line, t => { t.Ribbon(Bs(12, -5, 14, 10, 11, 32, 4, 54), 3.2 * K, 3.4 * K, 3.2 * K).Vol(Obi.Down, 3 * K, 9); t.Bend(Gold.Dark, Bs(13, -5, 15, 10, 12, 32, 5, 54)); });
        Add(Mat.Cloth, Coat.Line, t =>
        {
            t.Shape(Bs(-13, -7, -21, -3, -31, 5, -36, 15, -35, 36, -28, e, 4, e, 3, 40, -4, 18, -8, -4)).Vol(Coat, 8 * K);
            t.Stroke(Coat.Dark, Bs(-20, 22, -15, 40, -16, e)).Stroke(Coat.Light, Bs(-19, 24, -14, 40, -15, e)).Stroke(Coat.Dark, Bs(-10, 12, -4, 38, -5, 56)).Stroke(Coat.Dark, Bs(-29, 34, -22, 48, -21, e));
        });
        if (!Cardigan) Add(Mat.Cloth, Obi.Line, t => { t.Ribbon(Bs(-12, -7, -8, 8, -1, 28, 4, 52), 3.4 * K, 3.8 * K, 3.6 * K).Vol(Obi, 3 * K, 9); t.Bend(Gold.Mid, Bs(-13, -6, -9, 9, -2, 29, 3, 52)); t.Bend(Gold.Light, Bs(-12.2, -6, -8.2, 9, -1.2, 29, 3.8, 52)); });
        else CardiganFront(e);
        if (!Cardigan) Sash(e);
    }
    void Sash(double e)
    {
        Add(Mat.Cloth, Obi.Line, t =>
        {
            t.Shape(Bs(-31, e - 20, -10, e - 17, 10, e - 17, 28, e - 20, 27, e - 3, 8, e, -10, e, -29, e - 3)).Vol(Obi, 6 * K, 9);
            foreach (double y in new[] { e - 13.5, e - 6 }) t.Band(Gold.Mid, .8, Bs(-31, y - 2.5, -10, y, 10, y, 28, y - 2.5));
            t.Stroke(Obi.Dark, Bs(-31, e - 12, -10, e - 9.5, 10, e - 9.5, 28, e - 12));
        });
        Add(Mat.Cloth, Obi.Line, t => { t.Shape(Bs(6, e - 8, 13, e - 9, 17 + Wind * .5, e + 14, 10 + Wind * .5, e + 16)).Vol(Obi, 3 * K, 9); t.Stroke(Gold.Mid, Bs(7 + Wind * .4, e + 11, 18 + Wind * .4, e + 9)); });
        Add(Mat.Cloth, Obi.Line, t => t.Disc(B(9, e - 10), 6.5 * K, 6 * K).Vol(Obi, 5 * K).Stroke(Obi.Dark, Bs(6, e - 13, 8, e - 7)));
    }
    static readonly Ramp Wool = Ramp.Of("241C16", "5C5638", "8A8252", "B8AC74", "E0D49C"); // the one unforgettable thing he owns
    void CardiganFront(double e)
    {
        Add(Mat.Cloth, Wool.Line, t => { t.Ribbon(Bs(13, -4, 15, 14, 12, 38, 9, e), 4 * K, 4.4 * K, 4.6 * K).Vol(Wool.Down, 4 * K, 9); });
        Add(Mat.Cloth, Wool.Line, t => { t.Ribbon(Bs(-12, -6, -10, 12, -3, 34, 1, e), 4.4 * K, 5 * K, 5 * K).Vol(Wool, 4 * K, 9); for (int i = 0; i < 22; i++) { double s = i / 21.0, y = -5 + s * (e + 4); Pt a = B(-16 + s * 14, y), b = B(-6 + s * 14, y + 1); t.Stroke(Wool.Dark, a, b); } });
        for (int i = 0; i < 3; i++) { Pt q = B(-6 + i * 3.2, 20 + i * 15); Add(Mat.Gold, Wool.Line, t => t.Disc(q, 2.6 * K, 2.6 * K).Vol(Bead, 3)); }
    }
    /// <summary>Prayer beads with the amber master bead and its tassel.</summary>
    public void Beads(double sway = 0)
    {
        foreach (var (x, y) in new[] { (-16.0, 4.0), (-14, 11), (-8.5, 17.5), (17, 3), (16, 10), (11.5, 16.5) }) Ball(B(x + sway * y * .05, y), 4.6 * K, Bead);
        Pt m = B(2 + sway * .8, 20), d = new(sway * 1.2 + Wind * .3, 13 * K - Lift * .3);
        Add(Mat.Cloth, AccentDark, t => { Pt n = Unit(Norm(d)); t.Shape([m + n * 3, m - n * 3, m + d - n * 5, m + d + n * 5]).Flat(Accent).Stroke(AccentDark, m + n, m + d + n * 2).Stroke(AccentDark, m - n, m + d - n * 2).Stroke(AccentHi, m + n * 2, m + d + n * 4); });
        Ball(m, 6 * K, Master);
    }
    public void Ball(Pt c, double r, Ramp k) => Add(Mat.Prop, k.Line, t => t.Disc(c, r, r).Vol(k, r * 1.1, .8, .3, -.15).Dot(c + P(-r * .45, -r * .5), k.Hi, 2));

    // ---------------------------------------------------------------- arms and hands
    /// <summary>Short wide sleeve to the elbow, long furry forearm with bracelets. Returns the wrist.</summary>
    public Pt Arm(bool far, Pt target, double bend, Hand hand, double handDeg, bool thumbUp = true, double reach = 1, Action between = null)
    {
        Pt s = far ? ShF : ShN; var (e, h) = Ik(s, target, 39 * K * reach, 40 * K * reach, bend); Ramp r = far ? CoatFar : Coat, f = far ? Fur.Down : Fur; Pt u = Unit(h - e), v = Unit(e - s), n = Norm(u); if (n.Y < 0) n *= -1;
        if (!Cardigan)
        {
            Add(Mat.Fur, Fur.Line, t => { t.Ribbon([e, Mix(e, h, .4), h], 7.4 * K, 7 * K, 5 * K).Vol(f, 6 * K); for (int i = 0; i < 4; i++) { Pt q = Mix(e, h, .42 + i * .1) + n * ((i % 2 * 5 - 2) * K); t.Stroke(i % 2 == 0 ? f.Light : f.Dark, q, q + u * (6 * K) + n); } });
            for (int i = 0; i < 2; i++) { Pt q = h - u * ((3.4 + i * 6) * K); Ramp g = i == 0 ? Gold : Obi; if (far) g = g.Down; Add(Mat.Gold, g.Line, t => t.Shape([q - n * 6.6 * K, q + n * 6.6 * K, q + n * 6.6 * K + u * 3 * K, q - n * 6.6 * K + u * 3 * K]).Vol(g, 4, .7, .1)); }
        }
        between?.Invoke();
        Pt hang = new(Wind * 1.1, Math.Max(-4, 15 - Lift) * K);
        Add(Mat.Cloth, r.Line, t =>
        {
            double cuff = Cardigan ? .97 : .42; Pt c = Mix(e, h, cuff); double w = Cardigan ? 11 : 12;
            double g = far ? .84 : 1; w *= g; t.Ribbon(Cardigan ? [s, Mix(s, e, .5), e, Mix(e, c, .5), c] : [s, Mix(s, e, .5), e], 13 * K * g, 13 * K * g, (Cardigan ? 13 : 12) * K * g, w * K);
            Pt a = c - n * (w - 1) * K, b = c + n * w * K + hang * (Cardigan ? .35 : 1), d = Mix(s, e, .55) + n * 9 * K + hang * .35;
            t.Shape(Hull(e - n * 11 * K * g, a, b, d, e + n * 11 * K * g)).Vol(r, 7 * K, far ? 9 : .62);
            Pt m = Mix(e, c, .3); t.Bend(r.Dark, Mix(s, e, .35) + n * 3, Mix(s, e, .7) + n * 6, m + n * 8 + hang * .3).Bend(r.Dark, e - n * 6, e + n * 2, m + n * 6).Bend(r.Light, e - n * 5 + u, e + n * 3 + u, m + n * 7 + u);
            if (Cardigan) { t.Spot(Mix(s, e, .96) - n * 2 * K, 7 * K, 8 * K, far ? Wool.Dark : Straw.Dark); Pt q = u * (4 * K); t.Paint([a - q, b - q, b + q, a + q], far ? Wool.Dark : Wool.Mid); for (int i = 0; i < 7; i++) t.Stroke(far ? Wool.Line : Wool.Dark, Mix(a - q, b - q, i / 6.0), Mix(a + q, b + q, i / 6.0)); }
            else { t.Band(far ? Obi.Dark : Obi.Mid, 1.6 * K, a - u * K, b - u * K); t.Band(far ? Gold.Dark : Gold.Mid, .8, a - u * 4.4 * K, b - u * 4.4 * K); }
        });
        Palm(h, handDeg, hand, far, thumbUp); return h;
    }

    /// <summary>A long monkey hand. Points are measured along the hand (x) and across it (y, thumb side negative).</summary>
    public void Palm(Pt at, double deg, Hand kind, bool far, bool thumbUp = true)
    {
        Ramp r = far ? SkinFar : Skin, back = far ? new(Skin.Line, SkinFar.Dark, SkinFar.Mid, SkinFar.Light, SkinFar.Hi) : r; double side = thumbUp ? 1 : -1;
        Pt H(double x, double y) => at + new Pt(x * K, y * side * K).Rotate(deg);
        void Finger(double w, params double[] v) => Add(Mat.Skin, r.Line, t => t.Ribbon(Pts(v).Select(p => H(p.X, p.Y)).ToArray(), w * K, w * .9 * K, w * .8 * K).Vol(back, 3 * K, .8, .25, -.25));
        void Body(double x0 = -2, double x1 = 12) => Add(Mat.Skin, r.Line, t => t.Shape([H(x0, -5), H(x0 + 5, -7.6), H(x1, -7), H(x1 + 1.5, 0), H(x1, 7), H(x0 + 5, 7.4), H(x0, 5)], true).Vol(back, 5 * K));
        void Curled(int from) { for (int i = from; i < 4; i++) { double y = -5.4 + i * 3.7; Finger(2.5, 9, y, 14.5, y + .2, 13.5, y + .6, 9.5, y + 1); } }
        switch (kind)
        {
            case Hand.Fist: Body(-2, 11); Curled(0); Finger(2.6, 3, -7, 9, -7.5, 13, -4.5); break;
            case Hand.Point: Finger(2.7, 9, -5.4, 18, -6.4, 27, -6); Body(-2, 11); Curled(1); Finger(2.6, 3, -7, 8, -5, 12, -1.5); break;
            case Hand.Peace: Finger(2.5, 9, -1.6, 18, 1.5, 26, 4.5); Finger(2.6, 9, -5.4, 18, -8, 26.5, -11); Body(-2, 11); Curled(2); Finger(2.6, 3, -5, 8, -1, 12, 3); break;
            case Hand.Horns: Finger(2.4, 9, 5.6, 17, 8, 24, 10); Finger(2.6, 9, -5.4, 18, -8, 26, -10); Body(-2, 11); for (int i = 1; i < 3; i++) { double y = -5.4 + i * 3.7; Finger(2.5, 9, y, 14, y, 10, y + .5); } Finger(2.6, 3, -7, 9, -4, 13, .5); break;
            case Hand.Thumb: Body(-2, 11); Curled(0); Finger(2.9, 3, -5, 4, -12, 3, -19); break;
            case Hand.Open: for (int i = 3; i >= 0; i--) { double a = -26 + i * 17, l = i is 1 or 2 ? 15 : 13; Pt b = new(11, -5.6 + i * 3.8), m = b + Dir(a, l * .55), e = b + Dir(a + 5, l); Finger(2.5, b.X, b.Y, m.X, m.Y, e.X, e.Y); } Finger(2.6, 2, -5, 7, -13, 13, -17); Body(); break;
            case Hand.Pinch: Finger(2.3, 10, 5, 17, 9, 22, 10); Finger(2.4, 10, 1.5, 18, 3, 24, 2); Body(-2, 11); Finger(2.5, 10, -5, 17, -7, 21, -1.5); Finger(2.6, 3, -6, 11, -6, 20, -.5); break;
            case Hand.Drape: for (int i = 3; i >= 0; i--) { double y = -5.4 + i * 3.6; Finger(2.5, 10, y, 17, y + 2.5, 22 - i, y + 7); } Body(); Finger(2.6, 3, -6, 9, -7, 14, -3); break;
        }
    }

    // ---------------------------------------------------------------- legs and tail
    /// <summary>Baggy cream hakama to below the knee, wrapped shin, woven sandal.</summary>
    public void Leg(bool far, Pt foot, double bend, double footDeg = 0, double size = 1)
    {
        Ramp r = far ? HakamaFar : Hakama; Pt hip = B(far ? 9 : -10, 66); var (k, a) = Ik(hip, foot, 50 * K * size, 50 * K * size, bend); Pt u = Unit(a - k), n = Norm(u), cuff = Mix(k, a, .55);
        Add(Mat.Cloth, Ink0, t => { t.Ribbon([k, Mix(k, a, .5), a], 6.4 * K, 6 * K, 4.6 * K).Vol(far ? HaoriFar : Haori, 5 * K); for (double q = .62; q < 1.02; q += .13) { Pt c = Mix(k, a, q); t.Band(far ? Obi.Dark : Obi.Mid, 1.2 * K, c - n * 8 * K, c + n * 8 * K + u * 2); } });
        Foot(a, footDeg, far);
        Add(Mat.Pants, r.Line, t =>
        {
            t.Ribbon([hip, Mix(hip, k, .55) + P(0, 3 * K), k + P(-1, 2) * K, cuff], 15 * K, 18 * K, 16 * K, 12 * K).Vol(r, 9 * K);
            Pt m = Unit(k - hip), q = Norm(m);
            t.Bend(r.Dark, Mix(hip, k, .15) + q * 5 * K, Mix(hip, k, .6) + q * 7 * K, k + q * 5 * K).Bend(r.Dark, Mix(hip, k, .3) - q * 4 * K, Mix(hip, k, .75) - q * 3 * K, k + u * 8 * K).Bend(r.Dark, k + n * 10 * K, k + u * 10 * K + n * 3 * K, cuff).Bend(r.Hi, Mix(hip, k, .3) - q * 6 * K, Mix(hip, k, .7) - q * 6 * K);
            t.Band(far ? Gold.Dark : Gold.Mid, 1.3 * K, cuff + n * 14 * K, cuff - n * 14 * K);
        });
    }
    public void Foot(Pt a, double deg, bool far)
    {
        Ramp r = far ? SkinFar : Skin; Pt F(double x, double y) => a + new Pt(x * K, y * K).Rotate(deg);
        Add(Mat.Prop, Ink0, t => t.Shape([F(-9, 9), F(28, 9), F(30, 12), F(26, 14), F(-9, 14)]).Vol(far ? Straw.Down : Straw, 3, 9, .2).Stroke(Straw.Dark, F(-9, 12), F(28, 12)));
        Add(Mat.Skin, r.Line, t => { t.Shape([F(-6, -3), F(3, -4), F(13, 2), F(25, 4), F(28, 9), F(-8, 9)], true).Vol(r, 5 * K); for (int i = 0; i < 3; i++) t.Stroke(r.Dark, F(20 + i * 2.6, 5), F(21.5 + i * 2.6, 9)); });
        Add(Mat.Cloth, Obi.Line, t => { t.Ribbon([F(12, -1), F(14, 5), F(10, 9)], 2 * K, 2 * K).Ribbon([F(-6, 1), F(4, 5), F(12, 3)], 1.6 * K, 1.8 * K).Vol(far ? Obi.Down : Obi, 2 * K, 9); });
    }
    public void Tail(params double[] v)
    {
        var p = Pts(v); Add(Mat.Fur, Fur.Line, t => t.Ribbon(p, 6 * K, 5.4 * K, 5.2 * K, 5.2 * K, 3.6 * K).Vol(Fur, 5 * K)); var c = Curve(p, 10);
        foreach (double s in new[] { .72, .8 }) { int i = (int)(c.Count * s); Pt a = c[i], n = Unit(Norm(c[i + 1] - c[i - 1])), u = Norm(n); Add(Mat.Gold, Gold.Line, t => t.Shape([a - n * 6 * K, a + n * 6 * K, a + n * 6 * K + u * 3, a - n * 6 * K + u * 3]).Vol(Gold, 4, .7, .1)); }
    }
    /// <summary>The coat below the sash.</summary>
    public void Skirt(double length = 26, double top = 60)
    {
        double w = Wind, l = Lift * .8;
        Add(Mat.Cloth, CoatFar.Line, t => { Pt[] p = Bs(6, top, 27, top, 33 + w * .6, top + length * .9 - l, 17 + w * .6, top + length - l); t.Shape(p).Vol(CoatFar, 6 * K, 9).Band(Obi.Dark, 1.4 * K, p[2], p[3]); });
        Add(Mat.Cloth, Coat.Line, t => { Pt[] p = Bs(-28, top, 0, top, -2 + w * .5, top + length * .7 - l, -13 + w * .8, top + length - l, -38 + w, top + length * .9 - l); t.Shape(p).Vol(Coat, 7 * K).Stroke(Coat.Dark, Bs(-14, top, -19 + w * .6, top + length - l)).Stroke(Coat.Dark, Bs(-22, top + 4, -29 + w * .7, top + length - l)); t.Band(Obi.Mid, 1.7 * K, p[2], p[3], p[4]); Pt up = P(0, -4.4 * K); t.Band(Gold.Mid, .8, p[2] + up, p[3] + up, p[4] + up); });
    }

    // ---------------------------------------------------------------- head
    public Mouth Lips = Mouth.Smirk; public double Brow = 0, Glint = 0; public bool Hat = true, Earring = true; public double HatRot = 0, HatUp = 0;
    public void Head()
    {
        double w = Wind; Ramp fur = Fur, skin = Skin;
        // when the hat comes off there is a very good afro under it
        if (!Hat) Afro(true);
        // lion-like mane behind the jaw
        Add(Mat.Fur, Ink0, t =>
        {
            t.Shape(Hs(30, 34, 22 + w, 42, 27, 45, 16 + w * 1.6, 54, 25, 55, 17 + w * 1.6, 66, 29, 64, 25 + w * 1.2, 77, 36, 71, 38 + w * .6, 83, 46, 74, 52 + w * .4, 84, 57, 75, 64, 80, 66, 71, 72, 70, 70, 34)).Vol(fur, 6 * K);
            foreach (var l in new[] { new[] { 30.0, 44, 21, 54 }, new[] { 31.0, 55, 22, 65 }, new[] { 36.0, 61, 29, 74 }, new[] { 42.0, 66, 40, 80 }, new[] { 50.0, 70, 52, 81 } }) t.Stroke(fur.Line, Hs(l[0], l[1], l[2] + w, l[3])).Stroke(fur.Light, Hs(l[0] + 1.4, l[1], l[2] + 1.4 + w, l[3]));
        });
        bool open = Lips == Mouth.Shout; double j = open ? 9 : 0;
        Add(Mat.Fur, fur.Line, t => t.Shape(Hs(33, 40, 36, 26, 50, 22, 66, 24, 72, 36, 71, 52, 62, 66 + j, 50, 67 + j, 38, 58), true).Vol(fur, 6 * K));
        // ear and earring
        Add(Mat.Skin, skin.Line, t => t.Disc(Hd(31, 47), 5.4 * K, 7.4 * K, HeadRot).Vol(skin, 4 * K, 9).Spot(Hd(32, 48), 2.6 * K, 4.6 * K, skin.Dark, HeadRot));
        if (Earring) Add(Mat.Gold, Ink0, t => t.Disc(Hd(29, 56), 2.7 * K, 2.7 * K).Vol(Gold, 3));
        Add(Mat.Skin, skin.Line, t => t.Shape(Hs(42, 42, 46, 34, 56, 36, 62, 38, 68, 34, 74, 40, 74, 50, 62, 57, 47, 54), true).Vol(skin, 4 * K, 9, 9));
        if (open) // the jaw drops, the inside of the mouth is painted on it
        {
            Add(Mat.Skin, skin.Line, t => t.Shape(Hs(48, 62, 76, 62, 77, 74, 70, 84, 58, 85, 50, 77), true).Vol(skin, 5 * K, 9));
            Add(Mat.Skin, Ink0, t => { t.Shape(Hs(52, 64, 77, 62, 76, 72, 70, 80, 59, 81, 53, 74), true).Flat(Ink0); t.Spot(Hd(65, 77), 7 * K, 4.4 * K, Rgba.Hex("C04A54"), HeadRot); t.Spot(Hd(64, 75.6), 5 * K, 2 * K, Rgba.Hex("F08A78"), HeadRot); });
        }
        Add(Mat.Skin, skin.Line, t => t.Shape(Hs(46, 60, 50, 54, 60, 51, 72, 51, 79, 56, 80, 63, 73, open ? 67 : 70, 61, open ? 69 : 73, 50, open ? 67 : 69), true).Vol(skin, 6 * K, .9, .16));
        if (open) Add(Mat.Skin, Rgba.Clear, t => { t.Shape(Hs(54, 68.5, 62, 69.6, 73, 67.6, 77, 64.6, 76.5, 67.6, 73, 70.6, 62, 72.6, 55, 71)).Flat(White); foreach (double x in new[] { 59.0, 64, 69, 73 }) t.Stroke(Skin.Mid, Hs(x, 67, x, 73)); });
        Add(Mat.Skin, Rgba.Clear, t => // brows
        {
            double b = Brow; t.Shape(Hs(40, 38 - b * .3, 50, 38 + b * .5, 58, 40.5 + b, 60, 43.5 + b, 50, 42 + b * .4, 40, 41)).Flat(fur.Dark);
        });
        Add(Mat.Skin, Rgba.Clear, t => t.Shape(Hs(64, 36 + Brow, 70, 31, 76, 33, 76, 35.6, 70, 35, 65, 39.4 + Brow)).Flat(fur.Dark));
        Lens(51, 49, 10, 8.2); Lens(71, 47, 7.6, 7.6);
        Add(Mat.Gold, Rgba.Clear, t => { t.C.Limb(Hd(33, 48), Hd(42, 47), .9, .9, Gold.Mid); t.Free(Gold.Dark, Hs(33, 49.2, 42, 48.2)); t.C.Limb(Hd(60, 45.6), Hd(64.6, 45), 1.1, 1.1, Gold.Light); });
        Add(Mat.Skin, Rgba.Clear, t =>
        {
            foreach (var (x, y) in new[] { (63.4, 60.0), (71.6, 59.0) }) t.C.Limb(Hd(x, y), Hd(x + 1.4, y - .1), 1, 1, Ink0);
            void Line(Rgba c, params double[] v) { var q = Curve(Hs(v)); for (int i = 0; i + 1 < q.Count; i++) t.C.Limb(q[i], q[i + 1], .75, .75, c); }
            switch (Lips)
            {
                case Mouth.Smirk: Line(Ink0, 53, 67, 62, 69, 70, 68, 76, 65, 79.4, 59.6); t.Free(skin.Hi, Hs(78, 58.4, 80.4, 61.6)); t.Free(skin.Dark, Hs(60, 71.6, 68, 70.6)); break;
                case Mouth.Flat: Line(Ink0, 53, 68, 63, 68.6, 76, 66.4); t.Free(skin.Dark, Hs(60, 71.6, 68, 70.8)); break;
                case Mouth.Small: t.C.Ellipse(Hd(72, 66.2), 4 * K, 3.2 * K, Ink0); t.C.Ellipse(Hd(72, 67), 2 * K, 1.4 * K, skin.Dark); break;
                case Mouth.Grit: t.C.Poly(Hs(52, 65, 62, 66.6, 74, 64.6, 79, 60.6, 78, 67, 72, 70.6, 61, 71.4, 53, 69.6), Ink0); t.C.Poly(Hs(54, 66.4, 62, 67.8, 74, 65.8, 77.4, 63.4, 76.6, 66.4, 71.6, 69.2, 61, 70, 54.6, 68.6), White); foreach (double x in new[] { 58.0, 62, 66, 70, 74 }) t.Free(skin.Dark, Hs(x, 66.2, x, 69.6)); break;
                case Mouth.Chew: Line(Ink0, 58, 67, 66, 66, 75, 64.6); Line(skin.Dark, 49, 58, 52, 64, 50, 68); Line(skin.Hi, 53, 58, 57, 57); break;
            }
        });
        if (Hat) StrawHat(Hd(48, 26), HeadRot + HatRot, K, HatUp); else Afro(false);
    }
    void Lens(double x, double y, double rx, double ry)
    {
        Pt c = Hd(x, y); Add(Mat.Gold, Ink0, t =>
        {
            t.C.Ellipse(c, rx * K, ry * K, (u, v) => u + v < -.7 ? Gold.Hi : u + v > .6 ? Gold.Dark : Gold.Mid, HeadRot);
            t.C.Ellipse(c, rx * K - 2, ry * K - 2, (u, v) => { double d = u * .7 + v; if (Glint > 0 && Math.Abs(u - v * .5 - 1.6 + Glint * 3.2) < .34) return White; return d > .75 ? Rgba.Hex("3F8288") : d > .35 ? Rgba.Hex("2A5C62") : Rgba.Hex("10141C"); }, HeadRot);
            if (Glint <= 0) { t.C.Limb(Hd(x - rx * .5, y + ry * .12), Hd(x - rx * .05, y - ry * .5), 1, 1, White); t.Free(Rgba.Hex("8FC8C4"), Hs(x - rx * .02, y + ry * .15, x + rx * .32, y - ry * .4)); }
        });
    }
    /// <summary>The hat on its own as well, for when it flies. The pivot is the middle of the brim, k the scale.</summary>
    public void StrawHat(Pt at, double deg, double k, double up = 0)
    {
        Pt q0 = at + new Pt(0, -up * k).Rotate(deg); Pt Q(double x, double y) => q0 + new Pt((x - 48) * k, (y - 26) * k).Rotate(deg); Pt[] Qs(params double[] v) => Pts(v).Select(p => Q(p.X, p.Y)).ToArray();
        Add(Mat.Straw, Ink0, t =>
        {
            t.Shape(Qs(1, 28, 18, 18, 33, 9, 44, 1, 50, 1, 62, 13, 78, 25, 95, 40, 84, 42, 66, 40, 46, 37, 26, 34, 12, 32)).Vol(Straw, 7 * k, .7, .22, -.18);
            foreach (var l in new[] { new[] { 42.0, 7, 13, 30 }, new[] { 44.0, 7, 28, 33 }, new[] { 47.0, 7, 46, 36 }, new[] { 49.0, 7, 64, 38 }, new[] { 51.0, 7, 81, 40 } }) t.Stroke(Straw.Dark, Qs(l[0], l[1], l[2], l[3]));
            t.Bend(Straw.Dark, Qs(12, 25, 28, 27, 48, 30, 66, 33, 84, 37)).Bend(Straw.Dark, Qs(31, 13, 39, 13, 48, 14, 57, 13)).Bend(Straw.Light, Qs(12, 26.2, 28, 28.2, 48, 31.2, 66, 34.2, 84, 38.2));
            for (int i = 0; i < 26; i++) { double u = Rnd(i, 7), v = Rnd(i, 8); Pt a = P(14 + u * 66, 20 + v * 15 + u * 6), b = a + P(3, .8); t.Stroke(i % 2 == 0 ? Straw.Light : Straw.Dark, Qs(a.X, a.Y, b.X, b.Y)); }
            t.Paint(Qs(25, 16.4, 36, 17.4, 50, 19.4, 64, 18.4, 69, 22.8, 58, 25, 44, 24.4, 30, 22.4, 20.4, 20.8), Accent).Stroke(AccentDark, Qs(22, 21, 31, 22, 44, 24, 58, 25, 68, 23)).Stroke(AccentHi, Qs(27, 17, 36, 18, 49, 20)).Spot(Q(46, 21.6), 3.6 * k, 3.6 * k, Ink0).Spot(Q(46, 21.6), 3 * k, 3 * k, Gold.Mid).Spot(Q(45, 20.6), 1.2 * k, 1.2 * k, Gold.Hi);
            t.Band(Accent, 1.1 * k, Qs(3, 29, 12, 31, 26, 33, 46, 36, 66, 39, 84, 41, 93, 40));
        });
    }
    /// <summary>A round, proud afro. The back half sits behind the face, the front half frames the brow.</summary>
    void Afro(bool back)
    {
        double w = Wind * .7, l = Lift * .5; var lumps = new List<(Pt p, double r)>();
        if (back) for (int i = 0; i < 17; i++) { double a = 128 + i * 15.5, rr = 29 + Rnd(i, 3) * 4; Pt q = P(47 + w, 28 - l) + Dir(a, rr); lumps.Add((q, 9 + Rnd(i, 5) * 3)); }
        else foreach (var (x, y, r) in new[] { (36.0, 33.0, 7.0), (43, 28, 7.5), (52, 27, 7.5), (61, 26, 7), (69, 28, 6), (33, 41, 5) }) lumps.Add((P(x + w * .2, y), r));
        Add(Mat.Fur, back ? Ink0 : Fur.Line, t =>
        {
            foreach (var (p, r) in lumps) t.Disc(Hd(p.X, p.Y), r * K, r * K); if (back) t.Disc(Hd(47 + w, 28 - l), 31 * K, 30 * K); t.Vol(Fur, 13 * K, .55, .16, -.22);
            // curls: little hooks, light above and dark below
            for (int i = 0; i < (back ? 150 : 34); i++)
            {
                Pt q = back ? P(47 + w, 28 - l) + Dir(Rnd(i, 11) * 360, Math.Sqrt(Rnd(i, 12)) * 38) : P(33 + Rnd(i, 11) * 40, 21 + Rnd(i, 12) * 14); double a = Rnd(i, 13) * 360; Pt c = Hd(q.X, q.Y);
                Rgba k = i % 3 == 0 ? Fur.Light : Fur.Dark; t.Stroke(k, c, c + Dir(a, 2.4 * K), c + Dir(a, 2.4 * K) + Dir(a + 95, 2 * K));
            }
        });
    }

    // ---------------------------------------------------------------- sword
    /// <summary>His katana, from the guard. len is the blade, hilt the handle behind it.</summary>
    public void Katana(Pt guard, double deg, double len = 120, Rgba? shine = null, double curve = 7, double hilt = 34, bool flip = false)
    {
        Pt d = Dir(deg), n = Norm(d) * (flip ? -1 : 1); double w = 4.4 * K; Rgba s = shine ?? Steel.Light;
        Pt On(double t, double side) => guard + d * (len * t) - n * (Math.Sin(t * Math.PI * .5) * curve * t) + n * side;
        Add(Mat.Metal, Ink0, t =>
        {
            var top = new List<Pt>(); var bot = new List<Pt>(); for (int i = 0; i <= 14; i++) { double q = i / 14.0; top.Add(On(q, -w * .5)); bot.Add(On(q > .93 ? .93 : q, w * .6)); } bot.Reverse(); top.AddRange(bot);
            t.Shape(top).Flat(Steel.Mid); for (int i = 0; i < 14; i++) { double a = i / 14.0, b = (i + 1) / 14.0; t.Band(Steel.Dark, 1, On(a, -w * .4), On(b, -w * .4)); t.Band(White, .9, On(a, w * .45), On(b, w * .45)); t.Stroke(s, On(a, w * .05), On(b, w * .05)); }
        });
        Pt h = guard - d * (hilt * K);
        Add(Mat.Prop, Ink0, t => { t.Ribbon([guard, h], 3.4 * K, 3.2 * K).Flat(Accent); int k = 0; for (double q = 0; q < hilt * K; q += 4.4 * K) { Pt c = guard - d * q; t.Paint([c - n * 5 * K, c - d * 3 * K, c + n * 5 * K, c + d * 3 * K], k++ % 2 == 0 ? CorePalette.Cream : Accent); } t.Stroke(AccentDark, guard + n * 3 * K, h + n * 3 * K); });
        Add(Mat.Gold, Ink0, t => t.Ribbon([h, h - d * 2.4 * K], 4 * K, 3.6 * K).Vol(Gold, 3));
        Add(Mat.Gold, Ink0, t => t.Shape([guard - n * 8 * K - d * 1.6 * K, guard + n * 8 * K - d * 1.6 * K, guard + n * 8 * K + d * 1.8 * K, guard - n * 8 * K + d * 1.8 * K]).Vol(Gold, 4, .7, .1));
    }
}
