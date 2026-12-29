using ForgeCore;
using static CharacterForge.FunkyLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Flannel Drifter, the outfit for beating Kurt Crowbain: an open check shirt with rolled sleeves over a washed-out tee, torn denim, a hat that has seen weather, one black feather.
/// The checks are measured from the body part they are sewn to, in whole pixels and 15 degree turns, so they travel with him and never shimmer.
/// </summary>
public sealed partial class FunkyRig
{
    const int Check = 3;
    static readonly Ramp Lining = Ramp.Of("3A1A14", "8A5A44", "C08E6C", "DDB490", "F2D8B8");

    /// <summary>0 red, 1 where one black band runs, 2 where two cross.</summary>
    static int Bands(double u, double v) => ((int)Math.Floor(u / Check) & 1) + ((int)Math.Floor(v / Check) & 1);
    /// <summary>Repaints the toned cloth of this part. The shading of the fold stays, the weave goes on top.</summary>
    void Weave(Part t, Ramp r, bool far, Func<Pt, int> at)
    {
        for (int y = 0; y < Height; y++) for (int x = 0; x < Width; x++)
        {
            Rgba c = t.C.Get(x, y); if (c.A == 0) continue; int tone = c == r.Dark ? 0 : c == r.Mid ? 1 : 2, b = at(new Pt(x + .5, y + .5));
            t.C.Set(x, y, b == 0 ? tone == 0 ? r.Dark : tone == 1 ? r.Mid : r.Light : b == 1 ? tone == 2 && !far ? Look.CheckLit : Look.CheckMid : tone == 2 && !far ? Look.CheckMid : Look.CheckDark);
        }
    }
    static Pt Snap(Pt p) => new(Math.Round(p.X), Math.Round(p.Y));
    static double Snap(double deg) => Math.Round(deg / 15) * 15;
    int OnChest(Pt q) { Pt u = (q - Snap(Hip)).Rotate(-Snap(Turn)); return Bands(u.X + 1.5, u.Y + 30); }
    int OnTails(Pt q) { Pt u = (q - Snap(Hip)).Rotate(-Snap(p.Roll)); return Bands(u.X + 1.5 + Math.Round(p.Drag * Math.Clamp(u.Y / 13, 0, 1.2)), u.Y + 30); }

    /// <summary>Shirt tails: long, cut round like a work shirt, one corner ripped.</summary>
    void Tails(bool far, Func<double, double, double, Pt> at)
    {
        if (far) { g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { at(3, -3, 0), at(7, -3, 0), at(9.5, 5, .5), at(10, 11, 1), at(7.5, 12.5, 1.1), at(5, 8, .8) }).Form(HaoriFar, 0, 1); Weave(t, HaoriFar, true, OnTails); }); return; }
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            t.Shape(new[] { at(-5, -4, 0), at(1.4, -3, 0), at(.6, 5, .5), at(-1.5, 11, 1), at(-4.5, 15, 1.2), at(-7, 16, 1.25), at(-8, 13.5, 1.15), at(-10, 15, 1.3), at(-12, 12, 1.25), at(-8.8, 4, .6) }).Form(Haori, 1, 1); Weave(t, Haori, false, OnTails);
        });
    }

    void FlannelShirt()
    {
        g.Add(Mat.Fur, Fur.Line, t => t.Shape(new[] { T(-3, -18), T(4, -21), T(8, -17), T(7.6, -10), T(-3, -10) }).Form(Fur, 1, 2));
        // tee: stretched neck, print long gone
        g.Add(Mat.Leather, Look.Tee.Line, t =>
        {
            t.Shape(new[] { T(-3, -18), T(-.4, -16), T(3.6, -13.6), T(7, -16.6), T(8.2, -10), T(6.6, 0), T(-3, 0) }).Form(Look.Tee, 1, 1);
            t.Stroke(Look.Tee.Dark, T(1.4, -7.4), T(3, -6), T(5, -6), T(6.4, -7.4));
        });
        g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { T(6.6, -19.5), T(9, -16.4), T(9.8, -9), T(8.2, 0), T(6.8, 0), T(8.2, -9), T(7.4, -14) }).Form(HaoriFar, 0, 1); Weave(t, HaoriFar, true, OnChest); });
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-5, -16), T(-3, -19.4), T(-1.4, -19), T(-.4, -14), T(-.6, -7), T(-.2, 0), T(-4.8, 0), T(-6, -8) }).Form(Haori, 1, 1); Weave(t, Haori, false, OnChest); });
        // collar flops open
        g.Add(Mat.Cloth, Haori.Line, t => t.Shape(new[] { T(-3.4, -20), T(-.8, -20), T(.8, -14.4), T(-2.2, -15.4) }).Form(Haori, 1, 0));
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-.8, -3.6), T(6.6, -3.6), T(6.2, .2), T(-.8, .2) }).Form(Obi, 1, 1); t.Stroke(Gold.Mid, T(3, -4), T(3, 0)); });
        foreach (Pt b in new[] { T(-2.6, -17.2), T(-1, -14), T(1.4, -11.6), T(7.8, -12.6), T(8.6, -16) }) Bead(b, 1.9, Look.Bead); Bead(T(4.6, -10.8) + new Pt(-p.Drag * .14, 0), 2.3, Look.Master);
    }
    void FlannelBack()
    {
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-5.8, -16), T(0, -18.4), T(5.8, -16), T(5.4, -8), T(5, 2), T(-5, 2), T(-5.4, -8) }).Form(Haori, 1, 1); Weave(t, Haori, false, OnChest); t.Stroke(Look.CheckMid, T(-5, -13.4), T(0, -12.6), T(5, -13.4)); });
    }

    /// <summary>Checks to the elbow, a fat roll that shows the pale inside, then bare forearm and bracelets.</summary>
    void RolledSleeve(Pt s, Pt e, Pt h, bool far, Ramp r)
    {
        g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { e, h }, 2.1, 1.7).Form(Fur, 1, 1));
        Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X), v = (e - s) * (1 / Math.Max(1, (e - s).Length)), m = new(-v.Y, v.X);
        g.Add(Mat.Gold, Rgba.Clear, t => { foreach (double k in new[] { 2.6, 4.8 }) { Pt q = h - u * k; t.Free(k > 3 ? (far ? Obi.Dark : Obi.Light) : far ? Gold.Dark : Gold.Light, q - n * 1.9, q + n * 1.9); } });
        g.Add(Mat.Cloth, r.Line, t =>
        {
            t.Ribbon(new[] { s - v, Mix(s, e, .5), e }, 3.7, 3.5, 3.2).Form(r, 1, 1);
            Weave(t, r, far, q => { Pt d = q - s; double along = d.X * v.X + d.Y * v.Y, across = Math.Abs(d.X * m.X + d.Y * m.Y); return ((int)Math.Floor((along + 9) / Check) & 1) + (across < 1.2 ? 1 : 0); });
        });
        g.Add(Mat.Cloth, r.Line, t => { Pt a = e - v * 1.2, b = e + v * 1.8; t.Shape(new[] { a - m * 3.7, a + m * 3.7, b + m * 3.5, b - m * 3.5 }).Form(far ? new Ramp(Lining.Line, Lining.Line, Lining.Dark, Lining.Dark, Lining.Mid) : Lining, 1, 1); });
    }

    /// <summary>A square of old shirt sewn over the near thigh.</summary>
    void Patch(Pt hip, Pt knee)
    {
        Pt a = knee - hip, u = a * (1 / Math.Max(1, a.Length)), m = new(-u.Y, u.X), c = Mix(hip, knee, .5) + m * .4;
        void On(Pt q, Rgba k) { int x = (int)Math.Floor(q.X), y = (int)Math.Floor(q.Y); Rgba o = g.C.Get(x, y); if (o == Hakama.Mid || o == Hakama.Light || o == Hakama.Dark) g.C.Set(x, y, k); }
        for (int y = (int)c.Y - 4; y <= (int)c.Y + 4; y++) for (int x = (int)c.X - 4; x <= (int)c.X + 4; x++) { Pt d = new Pt(x + .5, y + .5) - c; double i = d.X * u.X + d.Y * u.Y, j = d.X * m.X + d.Y * m.Y; if (Math.Abs(i) < 2.5 && Math.Abs(j) < 2.2) On(new(x, y), Math.Abs(i) > 1.6 && ((int)Math.Floor(j) & 1) == 0 ? Hakama.Hi : i < 0 ? Look.Patch : Look.PatchDark); }
    }
}
