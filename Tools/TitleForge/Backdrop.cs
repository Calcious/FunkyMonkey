using System.Numerics;
using static TitleForge.Geo;
namespace TitleForge;

/// <summary>What lies behind and in front of the crew: a setting sun that is also a record, brush strokes, smoke.</summary>
public static class Backdrop
{
    public const double SunX = 646, SunY = 352, SunR = 268;
    static Vector3 Stops(double t, params (double at, string hex)[] s) { for (int i = 0; i + 1 < s.Length; i++) if (t < s[i + 1].at) return Vector3.Lerp(Tone.Hex(s[i].hex), Tone.Hex(s[i + 1].hex), (float)Math.Clamp((t - s[i].at) / (s[i + 1].at - s[i].at), 0, 1)); return Tone.Hex(s[^1].hex); }
    static double Levels(double v, double n) { double u = v * n; return (Math.Floor(u) + Step(.25, .75, u - Math.Floor(u))) / n; }
    /// <summary>1 inside the picture, 0 at the very edge of the canvas, with a dry brush between.</summary>
    static double Frame(double x, double y)
    {
        double ex = Math.Min(x + Poster.BleedX, 1280 + Poster.BleedX - x), ey = Math.Min(y + Poster.BleedY, 720 + Poster.BleedY - y), n = Fbm(x * .008, y * .06, 71);
        return Step(0, 1, (ex - 14) / 300 + (n - .5) * .7 * Step(20, 90, ex)) * Step(0, 1, (ey - 4) / 70 + (n - .5) * .5 * Step(6, 40, ey));
    }

    public static void Sky(Fig f)
    {
        var ink = Tone.Hex("0B1418");
        for (int j = 0; j < f.H; j++) for (int i = 0; i < f.W; i++)
        {
            double x = i / f.S - Poster.BleedX, y = j / f.S - Poster.BleedY, dx = x - SunX, dy = y - SunY, r = Math.Sqrt(dx * dx * .62 + dy * dy), a = Math.Atan2(dy, dx);
            // strokes fly outwards from the sun
            double streak = Fbm(Math.Cos(a) * 9 + 40 + r * .0016, Math.Sin(a) * 9 + 40, 5) * .6 + Fbm(Math.Cos(a) * 34 + 40, Math.Sin(a) * 34 + 40 + r * .004, 8) * .4, cloud = Fbm(x * .006 + 9, y * .013, 21);
            double q = (r + (streak - .5) * 330 + (cloud - .5) * 170) / 660; q = Levels(q, 15);
            var c = Stops(q, (0, "FFD98A"), (.3, "FFA63E"), (.46, "EE5A2C"), (.58, "B8264E"), (.72, "661B50"), (.86, "2C1A3E"), (1.02, "12202C"), (1.25, "0B1418"));
            double cool = Step(.55, 1, q); c = Vector3.Lerp(c, dx < 0 ? Tone.Hex("0E4048") : Tone.Hex("34206C"), (float)(cool * .5 * Step(.35, .7, cloud)));
            double d = Math.Sqrt(dx * dx + dy * dy) + (Fbm(Math.Cos(a) * 20 + 30, Math.Sin(a) * 20 + 30, 77) - .5) * 5;
            if (d < SunR)
            {
                double v = Levels((dy / SunR + 1) / 2 + (cloud - .5) * .12, 13); c = Stops(v, (0, "FFF6C8"), (.3, "FFE08A"), (.52, "FFB347"), (.72, "FF7A38"), (.9, "E8365A"), (1, "B01E5E"));
                double o = Math.Sqrt(dx * dx + dy * dy), g = o % 11; c *= (float)(1 - .11 * Step(2.6, 1.2, Math.Abs(g - 5.5)) - .09 * Step(4, 3, o % 66));
                if (d > SunR - 6) c = Vector3.Lerp(c, Tone.Hex("FFF3C0"), .65f);
            }
            else c += Tone.Hex("FF9A3C") * (float)(.4 * Math.Exp(-(d - SunR) / 34));
            f.C[j * f.W + i] = Vector3.Clamp(Vector3.Lerp(ink, c, (float)Frame(x, y)), Vector3.Zero, Vector3.One); f.A[j * f.W + i] = 1;
        }
        // flicked paint
        for (int i = 0; i < 260; i++) { double a = Rnd(i, 1) * 360, d = 290 + Rnd(i, 2) * 420, s = .5 + Math.Pow(Rnd(i, 3), 5) * 4.4; var p = P(SunX, SunY) + new Pt2(Math.Cos(a * Math.PI / 180) * d * 1.2, Math.Sin(a * Math.PI / 180) * d * .8).ToPt(); string h = (i % 5) switch { 0 => "FFC65A", 1 => "FF6A3A", 2 => "F0227A", 3 => "0B1418", _ => "FFA040" }; f.Add(Tone.Flat(h), 0, q => q.Ell(p.X, p.Y, s, s * (.6 + Rnd(i, 4) * .4), a), null, 0, 0); }
    }
    readonly record struct Pt2(double X, double Y) { public ForgeCore.Pt ToPt() => new(X, Y); }

    /// <summary>A bank of lit smoke. top(x) is where it begins.</summary>
    public static Fig Smoke(double s, Func<double, double> top, double depth, string low, string high, int seed, double strength)
    {
        var f = Poster.New(s); var a = Tone.Hex(low); var b = Tone.Hex(high);
        for (int j = 0; j < f.H; j++) for (int i = 0; i < f.W; i++)
        {
            double x = i / f.S - Poster.BleedX, y = j / f.S - Poster.BleedY, n = Fbm(x * .0075, y * .012, seed), m = Fbm(x * .021 + n * 2, y * .03 + n * 2, seed + 7), t = (y - top(x)) / depth + (n - .5) * 1.5 + (m - .5) * .7, v = Step(0, 1, t) * strength * Step(0, 160, Math.Min(x + Poster.BleedX, 1280 + Poster.BleedX - x)); if (v <= .004) continue;
            double lit = Levels(Math.Clamp((m - .3) * 1.7 - t * .35 + .25, 0, 1) * Math.Exp(-Math.Abs(x - SunX) / 420), 9); f.C[j * f.W + i] = Vector3.Lerp(a, b, (float)lit); f.A[j * f.W + i] = (float)Levels(v, 14);
        }
        return f;
    }
}
