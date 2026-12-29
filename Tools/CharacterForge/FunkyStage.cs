using ForgeCore;
using static CharacterForge.FunkyLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Main Stage, the outfit for beating Bass Peacock: a short midnight violet festival kimono with a peacock eye on the back, a small collar of teal feathers, bead bracelets,
/// one hem of lights and a ring of lights on the hat, over marigold trousers.
/// Every light belongs to a fixed spot on a body part and there is always the same number of them, so they travel with him and never crawl.
/// </summary>
public sealed partial class FunkyRig
{
    /// <summary>The feather eye, drawn in whole pixels so it always has the same shape: gold rim, emerald, a dark heart and one pearl.</summary>
    void Eye(Part t, Pt c, int size, double turn)
    {
        int cx = (int)Math.Floor(c.X), cy = (int)Math.Floor(c.Y); Pt low = Dir(turn + 90);
        for (int y = -size; y <= size; y++) for (int x = -size; x <= size; x++)
        {
            double r = Math.Sqrt(x * x + y * y); if (r > size + .3 || !t.In(cx + x, cy + y)) continue; Pt h = new Pt(x, y) - low * (size * .22); double q = h.Length;
            t.C.Set(cx + x, cy + y, r > size - .75 ? Gold.Mid : q < size * .36 ? Look.Haori.Line : q < size * .66 ? Look.Accent : Look.Obi.Mid);
        }
        if (size > 2) t.Dot(new Pt(cx + .5, cy - .5) - low, Rgba.Hex("F3ECFF"));
    }
    void ShortSkirt(bool far, Func<double, double, double, Pt> at)
    {
        if (far) { g.Add(Mat.Cloth, HaoriFar.Line, t => { var q = new[] { at(8.6, 3, .4), at(9.6, 8, .8), at(5, 7, .8) }; t.Shape(new[] { at(3, -3, 0), at(6.4, -3, 0), q[0], q[1], q[2] }).Form(HaoriFar, 0, 1); t.Dot(Mix(q[1], q[2], .15), Look.LampFar); t.Dot(Mix(q[1], q[2], .8), Look.LampFar); }); return; }
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            // cut off above the knee and as wide as a bell
            Pt a = at(1.6, 6.5, .7), b = at(-5, 10, .95), c = at(-13, 8, 1.1); t.Shape(new[] { at(-5, -4, 0), at(1.4, -3, 0), a, b, c, at(-8.8, 2, .5) }).Form(Haori, 2, 1);
            t.Stroke(Haori.Dark, at(-1.4, -1, 0), Mix(a, b, .45)); t.Stroke(Haori.Dark, at(-4.4, -1, 0), Mix(b, c, .3));
            t.Free(Haori.Line, a, b, c); foreach (double k in new[] { .1, .6 }) t.Dot(Mix(a, b, k), Look.Lamp); foreach (double k in new[] { .02, .35, .68, 1 }) t.Dot(Mix(b, c, k), Look.Lamp);
        });
    }
    void StageKimono()
    {
        g.Add(Mat.Fur, Fur.Line, t => t.Shape(new[] { T(-2, -18), T(4, -20), T(7, -16.5), T(7.5, -10), T(5.5, 0), T(-3, 0) }).Form(Fur, 1, 2));
        g.Add(Mat.Cloth, HaoriFar.Line, t => t.Shape(new[] { T(6, -18), T(8.4, -16), T(9, -9), T(6.6, -1), T(4.6, -1), T(7.4, -9) }).Form(HaoriFar, 0, 1));
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-5, -16), T(-2.5, -19), T(-.8, -19), T(1.4, -11), T(5, -3), T(4.6, 0), T(-4.6, 0), T(-5.8, -8) }).Form(Haori, 2, 1); t.Free(Gold.Mid, T(-.6, -18), T(1.6, -10.6), T(4.8, -3.4)); });
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-4.8, -4), T(6, -4), T(5.8, 0), T(-4.8, 0) }).Form(Obi, 1, 1); });
        g.Add(Mat.Cloth, Rgba.Clear, t => { t.Disc(T(2.6, -2), 2.2, 2.2).Form(Gold, 1, 1); t.Dot(T(2.6, -2), Look.Haori.Line); });
        double sw = -p.Drag * .3; Pt low = T(4.6, -9) + new Pt(sw * .4, 0);
        foreach (Pt b in new[] { T(-.4, -14), T(1.6, -11), T(7.8, -12) }) Bead(b, 1.9, Look.Bead); Bead(low, 2.3, Look.Master);
        Collar(false);
    }
    void StageBack() => g.Add(Mat.Cloth, Haori.Line, t =>
    {
        t.Shape(new[] { T(-6, -16), T(0, -18), T(6, -16), T(5.4, -8), T(5, 1), T(-5, 1), T(-5.4, -8) }).Form(Haori, 1, 1); Eye(t, T(0, -9), 4, Snap(Turn));
    });
    /// <summary>Short blade-shaped feathers standing away from the neck. They sit on the shoulders, so they frame the mane instead of hiding the face.</summary>
    void Collar(bool back)
    {
        double w = p.Drag * .9, l = p.Lift * .8; // the wind lays them flat
        void One(Pt at, double deg, double len, Ramp r, bool eye) => g.Add(Mat.Hair, r.Line, t => { Pt e = at + Dir(deg + Turn, len); t.Ribbon(new[] { at, Mix(at, e, .55), e }, 1.5, 2.1, .5).Form(r, 1, 1); if (eye) t.Dot(Mix(at, e, .72), Gold.Light); });
        Ramp far = new(Look.Feather.Line, Look.Feather.Line, Look.Feather.Dark, Look.Feather.Mid, Look.Feather.Light);
        if (back) { foreach (var (x, d) in new[] { (-4.5, 205), (4.5, -25), (-4.0, 165), (4.0, 15) }) One(T(x, -17), d, 7, Look.Feather, true); return; }
        One(T(6.6, -17), -12 - l, 6, far, false); One(T(6.4, -16), 24 - l, 6, far, false);
        One(T(-2.6, -17.4), 212 + l * .5 - w * .4, 7.5, Look.Feather, true); One(T(-3, -16.6), 178 + l - w * .3, 8, Look.Feather, true);
    }
    /// <summary>The three feathers that lie over the near shoulder, on top of the sleeve.</summary>
    void ShoulderFeathers(Pt s)
    {
        double l = p.Lift * .8; foreach (var (x, d, n) in new[] { (-1.8, 138.0, 7.0), (0.6, 100.0, 7.5), (2.8, 62.0, 6.5) })
            g.Add(Mat.Hair, Look.Feather.Line, t => { Pt at = s + new Pt(x, -1.6).Rotate(Turn), e = at + Dir(d + Turn + l, n); t.Ribbon(new[] { at, Mix(at, e, .55), e }, 1.6, 2, .5).Form(Look.Feather, 1, 1); t.Dot(Mix(at, e, .74), Gold.Light); });
    }
    /// <summary>Wide short sleeve with a gold edge, then bare fur and three strings of beads.</summary>
    void StageSleeve(Pt s, Pt e, Pt h, bool far, Ramp r)
    {
        g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { e, h }, 2, 1.7).Form(Fur, 1, 1));
        Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X);
        g.Add(Mat.Gold, Rgba.Clear, t => { int i = 0; foreach (double k in new[] { 3.0, 5.0, 7.0 }) { Pt q = h - u * k; Ramp b = i++ == 1 ? Gold : Obi; t.Free(far ? b.Dark : b.Mid, q - n * 2, q + n * 2); if (!far) t.Dot(q - n * .5, b.Hi); } });
        g.Add(Mat.Cloth, r.Line, t =>
        {
            Pt v = (e - s) * (1 / Math.Max(1, (e - s).Length)), m = new(-v.Y, v.X); if (m.X > 0) m *= -1; Pt a = e - v * .6 - m * 2.8, b = e - v * .4 + m * 4 + new Pt(-p.Drag * .4, 2 - p.Lift * .4);
            t.Ribbon(new[] { s, Mix(s, e, .5), e - v }, 3.5, 3.3, 2.8).Shape(new[] { Mix(s, e, .25) + m * 2, Mix(s, e, .4) - m * 2.4, a, b }).Form(r, far ? 1 : 2, 1); t.Stroke(r.Dark, Mix(s, e, .4), Mix(e, b, .4)); t.Free(far ? Gold.Dark : Gold.Mid, a, b);
        });
        if (!far && !p.Back) ShoulderFeathers(s);
    }
}
public sealed partial class FunkyLook
{
    /// <summary>A violet band and nine lights round the brim. Same nine places in every frame.</summary>
    void StageHat(Part t, Func<double, double, Pt> H, double k)
    {
        t.Stroke(Accent, H(-7, -3.8), H(-3, -2.8), H(3, -2.8), H(7.5, -3.8)); t.Stroke(AccentDark, H(-8, -2.8), H(-3, -1.8), H(3, -1.8), H(8.5, -2.8));
        t.Stroke(Haori.Dark, H(17.6, 2.5), H(13, 3.6), H(5, 4.6), H(-5, 4.6), H(-13, 3.6), H(-17.2, 2.5));
        for (int i = -4; i <= 4; i++) { double x = i * 4.1; Pt q = H(x, Math.Abs(x) < 5 ? 4.4 : 4.4 - (Math.Abs(x) - 5) * .155); t.Dot(q, i % 2 == 0 ? Lamp : Rgba.Hex("F3ECFF")); }
    }
}
