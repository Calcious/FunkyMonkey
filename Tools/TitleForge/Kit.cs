using ForgeCore;
using static TitleForge.Geo;
namespace TitleForge;

/// <summary>Pieces that several figures share: feathers, spikes, hands, studs, eyes.</summary>
public static class Kit
{
    public static readonly Tone Ink = Tone.Of(0, "05060C", "0A0C16", "141625", "24263A", "3E3E58", "68647E", "A8A0B4"), Black = Tone.Flat("07060C"), White = Tone.Flat("FFF9EA"),
        Gold = Tone.Of(.5, "3A1810", "7C3E14", "BC741E", "EEB034", "FFD56C", "FFF0B4", "FFFFEE"), Iron = Tone.Of(.25, "08090F", "181A24", "2F3240", "4E5366", "7A8198", "B4BED0", "F0F4FA");

    public static double[] Flat(IEnumerable<Pt> p) => p.SelectMany(q => new[] { q.X, q.Y }).ToArray();
    /// <summary>One feather from its root to its tip. Bend moves the middle sideways.</summary>
    public static void Feather(Fig f, Tone t, Pt a, Pt b, double w, double bend = 0, double dv = 0, Action<Part, Func<double, double, Pt>> more = null, double shadow = 1, double point = .5)
    {
        Pt u = b - a, n = Unit(Norm(u)); Pt At(double q, double s) => a + u * q + n * (s * w + Math.Sin(q * Math.PI) * bend);
        f.Add(t, w * .9, s => s.Blob([At(0, -.18), At(.2, -.62), At(.55, -1), At(.84, -.8), At(1, -.12 * point), At(1, .12 * point), At(.84, .8), At(.55, 1), At(.2, .62), At(0, .18)]), p =>
        {
            if (dv != 0) p.Shade(dv, 0, s => s.Poly([At(-.3, -3), At(1.3, -3), At(1.3, 3), At(-.3, 3)]));
            int k = Math.Max(4, (int)(u.Length / 7)); for (int i = 0; i < k; i++) { double q = .16 + i * .8 / k; p.Shade(i % 2 == 0 ? -.13 : .08, 0, s => s.Tube([.35, .5], Flat([At(q, 0), At(q + .1, -.95)])).Tube([.35, .5], Flat([At(q, 0), At(q + .1, .95)]))); }
            p.Shade(.26, 0, s => s.Tube([.9, .7, .25], Flat([At(0, 0), At(.5, 0), At(.97, 0)]))); more?.Invoke(p, At);
        }, shadow);
    }
    public static void Spike(Fig f, Tone t, double x, double y, double deg, double len, double w) => f.In(x, y, deg, 1, false, () => f.Add(t, w * .9, s => s.Poly(0, -w, len * .45, -w * .42, len, 0, len * .45, w * .42, 0, w)));
    public static void Stud(Fig f, Tone t, double x, double y, double r) => f.Add(t, r, s => s.Ell(x, y, r, r), p => p.Shade(.35, 0, s => s.Ell(x - r * .35, y - r * .4, r * .3, r * .25)), shadow: .6);
    public static void Finger(Fig f, Tone t, double w, params double[] v) => f.Add(t, w * 1.05, s => s.Tube([w * .96, w, w * .86], v), null, shadow: .7);
    /// <summary>A fist around a shaft that runs along x. The wrist joins at the upper left; hand is about 20 wide.</summary>
    public static void Grip(Fig f, Tone t, Pt at, double deg, double k, bool flip = false, bool thumb = true) => f.In(at.X, at.Y, deg, k, flip, () =>
    {
        f.Add(t, 6, s => s.Blob(-9, -9, -2, -10.6, 7, -7.6, 8.6, -2, 6, 3, -7, 4, -10, -2), p => p.Shade(-.1, 1.4, s => s.Tube([.7], -4, -9, -4.6, -4).Tube([.7], 0, -9.4, -.4, -4).Tube([.7], 4, -8.6, 3.8, -4)));
        for (int i = 0; i < 4; i++) { double a = -7.4 + i * 4.3; Finger(f, t, 2.35, a + .4, -5, a - .3, -.4, a + .5, 4.6); }
        if (thumb) Finger(f, t, 2.5, 2, -8.4, 8, -7.2, 12.4, -3.4);
    });
}
