using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>Wet concrete, rust and tired light shared by the six Kurt Crowbain places. No neon, no fire: every light here is daylight, fluorescent tube or a small lighter.</summary>
public static class Rust
{
    public static readonly Rgba Soot = C("0C0F0F"), Tube = C("C9D69A"), Bone = C("E4DCC4"), Lip = C("C6CBB6"), LipLow = C("76806F"), Murk = C("0E1415");
    public static readonly Rgba[] Wall = Ramp("0B0F10 131919 1D2525 2A3433 3B4643 545F58 768072 9BA18C");
    public static readonly Rgba[] Iron = Ramp("0B0D0E 14191A 1F2627 303A3B 48544F 6C7568 98A08A");
    public static readonly Rgba[] Red = Ramp("120C0A 26140E 432215 6B361C 96502A B9703C D49A62");
    public static readonly Rgba[] Wood = Ramp("0F0D0B 1C1713 2E251C 463827 62503A 86704F AC9468");
    public static readonly Rgba[] Denim = Ramp("0C1216 141D23 1F2C35 2E404D 3E5568 5B7686 88A0A6");
    public static readonly Rgba[] Moss = Ramp("0F130C 1A2012 2B331B 3F4A27 5E6B3A 86934F");
    public static readonly Rgba[] Flannel = Ramp("170C0C 2C1413 4A1E1B 6A2925 8A4036 A86552");
    public static readonly Rgba[] Fog = Ramp("1C2427 2A3538 3E4B4D 566463 737F79 929A8D B3B6A2 D3D0B6 EAE4CB");

    public static int X(double w) => Location.X(w);
    public static int Y(double w) => Location.Y(w);
    /// <summary>Paint over a hole as well: writes the pixel as it is, alpha included.</summary>
    public static void Put(PixelCanvas c, int x, int y, Rgba q) { if (c.Inside(x, y)) c.Px[y * c.Width + x] = q; }
    public static double Step(double v, int x, int y, int n = 8) { v = Math.Clamp(v, 0, 1) * n; int i = (int)v; if (v - i > PixelCanvas.Bayer(x, y)) i++; return (double)i / n; }

    /// <summary>Same picture without color and a little darker. Used for every file of the drained place.</summary>
    public static PixelCanvas Drain(PixelCanvas s)
    {
        var o = new PixelCanvas(s.Width, s.Height);
        for (int i = 0; i < s.Px.Length; i++) { var p = s.Px[i]; double g = (p.R * .32 + p.G * .56 + p.B * .12) * .8; byte v = (byte)Math.Round(g); o.Px[i] = new(v, (byte)Math.Min(255, v + 1), (byte)Math.Min(255, v + 2), p.A); }
        return o;
    }

    // ---------- surfaces ----------
    /// <summary>Tone offset of stained, poured concrete: blotches, grain and long water runs.</summary>
    public static double Damp(int x, int y, int seed)
    {
        double run = Noise(x / 2.6, y / 110.0, seed + 3) * Noise(x / 19.0, y / 70.0, seed + 4);
        return (Fbm(x / 46.0, y / 38.0, seed, 3) - .5) * .5 + (Noise(x / 3.0, y / 3.0, seed + 1) - .5) * .09 - Math.Max(0, run - .34) * .75;
    }

    public static void Concrete(PixelCanvas c, int x0, int y0, int x1, int y1, Rgba[] m, double tone, int seed, int pw = 96, int ph = 72)
        => c.Shade(x0, y0, x1, y1, (x, y) =>
        {
            int a = Neon.Wrap(x + (y / ph % 2) * pw / 2, pw), b = y % ph; double t = tone + Damp(x, y, seed); if (a == 0 || b == 0) t -= .13; else if (a == 1 || b == 1) t += .07;
            if ((a == 9 || a == pw - 9) && (b == 10 || b == ph - 10)) t -= .22;   // form ties
            double crack = Math.Abs(Fbm(x / 34.0, y / 34.0, seed + 9, 3) - .5); if (crack < .0035 && Noise(x / 60.0, y / 60.0, seed + 11) > .55) t -= .2;
            return Pick(m, t, x, y, .5);
        });

    /// <summary>Corrugated sheet with rust eating in from the seams. dir true: ribs run down.</summary>
    public static Rgba Sheet(int x, int y, int seed, double tone, int pitch = 8, int panel = 56, bool ribsDown = true)
    {
        int u = ribsDown ? x : y, v = ribsDown ? y : x, k = Neon.Wrap(u, pitch); double rib = k == 0 ? -.2 : k < 3 ? .12 : k < 5 ? .03 : -.08; bool seam = Neon.Wrap(v, panel) == 0;
        double r = Fbm(x / 17.0, y / 24.0, seed, 3) + (Neon.Wrap(v, panel) < 9 ? .1 : 0) + Noise(x / 2.0, y / 40.0, seed + 5) * .12; if (seam) return Iron[0];
        return r > .62 ? Pick(Red, tone * .72 + rib * .8 + (r - .62) * .8, x, y, .6) : Pick(Iron, tone + rib + (Fbm(x / 30.0, y / 30.0, seed + 2, 2) - .5) * .2, x, y, .4);
    }

    /// <summary>Riveted steel column, lit from one side, rusted from the foot upwards.</summary>
    public static void Column(PixelCanvas c, int x, int y0, int y1, int w, int seed, double tone = .42)
    {
        for (int y = y0; y < y1; y++) for (int i = 0; i < w; i++)
        {
            double t = tone + (i == 0 ? .26 : i < 3 ? .12 : i >= w - 2 ? -.24 : i == w / 3 || i == w - w / 3 ? -.18 : -.02); int k = (y + seed * 7) % 52; if (k == 0) t -= .22; if (k == 1) t += .12; if ((i == 3 || i == w - 5) && y % 13 < 2) t += y % 13 == 0 ? .2 : -.16;
            double r = Fbm((x + i) / 9.0, y / 16.0, seed, 3) + Math.Max(0, (y - Y(1.6)) / 260.0); Put(c, x + i, y, r > .58 ? Pick(Red, t * .85, x + i, y, .5) : Pick(Iron, t, x + i, y, .4));
        }
    }

    /// <summary>Industrial window glass. Panes are dirty, cracked, boarded or gone; the hole behind stays open.</summary>
    public static void Glass(PixelCanvas c, int x0, int y0, int x1, int y1, int pw, int ph, int seed, Func<int, int, bool> inside, double gone = .2, double board = .06)
    {
        for (int y = y0; y < y1; y++) for (int x = x0; x < x1; x++)
        {
            if (!inside(x, y)) continue; int a = (x - x0) % pw, b = (y - y0) % ph, i = (x - x0) / pw, j = (y - y0) / ph; if (a < 2 || b < 2) { bool rust = Noise(x / 5.0, y / 5.0, seed + 7) > .66; Put(c, x, y, a == 0 || b == 0 ? (rust ? Red[3] : Iron[3]) : Iron[0]); continue; }
            double h = Hash(i, j, seed); int e = Math.Min(Math.Min(a - 2, pw - 1 - a), Math.Min(b - 2, ph - 1 - b));
            if (h < board) { int s = (b - 2) % 8; Put(c, x, y, s == 0 ? Wood[0] : Pick(Wood, .4 + (Noise(x / 9.0, y / 2.0, seed + i) - .5) * .4 - (s == 7 ? .1 : 0), x, y, .3)); continue; }
            if (h < board + gone) { int sd = e == a - 2 ? 0 : e == b - 2 ? 1 : e == pw - 1 - a ? 2 : 3, along = (sd % 2 == 0 ? b : a) + (int)(Hash(i, j, seed + 5 + sd) * 9), tooth = along / 11; double jag = Math.Max(0, 1 - Math.Abs(along % 11 - 5) / 5.5) * (3 + 13 * Hash(tooth + sd * 7, i + j * 13, seed + 6)) * (Hash(tooth + sd * 5, i * 3 + j, seed + 9) > .4 ? 1 : 0) + 1; if (e < jag) Put(c, x, y, e + 1 >= jag && jag > 2 ? C("9AA79C").WithAlpha(130) : C("56665F").WithAlpha(135)); else c.Erase(x, y); continue; }
            double grime = .16 + .5 * Fbm(x / 13.0, y / 11.0, seed + 8, 3) + Math.Max(0, .3 - e * .07) + (b / (double)ph) * .16 + (Hash(i, j, seed + 2) - .5) * .28; int g = (int)(Step(grime, x, y, 6) * 150); var q = C(Hash(i, j, seed + 3) < .22 ? "4C5638" : "4A5552").WithAlpha((byte)Math.Clamp(g, 0, 200));
            if (h > .972) { double cr = Math.Abs((a - pw * .5) * .6 - (b - ph * .4) + Math.Sin(b * .7) * 2); if (cr < .8) q = C("A9B3A6").WithAlpha(120); }
            Put(c, x, y, q);
        }
    }

    /// <summary>A slab of daylight falling through a window. slope: pixels sideways per pixel down. gap: shadow of the window bars.</summary>
    public static void Shaft(PixelCanvas c, int x0, int x1, int y0, int y1, double slope, Rgba col, double strength, int gap = 0, Func<int, int, bool> where = null)
    {
        for (int y = Math.Max(0, y0); y < Math.Min(c.Height, y1); y++) for (int x = 0; x < c.Width; x++)
        {
            double u = x - (y - y0) * slope; if (u < x0 || u >= x1) continue; var p = c.Px[y * c.Width + x]; if (p.A < 250 || where != null && !where(x, y)) continue;
            double edge = Math.Min(1, Math.Min(u - x0, x1 - u) / 12.0), v = (y - y0) / (double)(y1 - y0), dust = .7 + .6 * Noise(u / 14.0, y / 60.0, 77); double k = strength * edge * dust * (1 - v * .72); if (gap > 0 && Neon.Wrap((int)(u - x0), gap) < 4) k *= .45;
            c.Px[y * c.Width + x] = Rgba.Lerp(p, col, Step(k, x, y, 14));
        }
    }

    /// <summary>The same slab of daylight as a see-through picture that lies over furniture and wall. x0..x1 is the top edge.</summary>
    public static PixelCanvas ShaftSprite(int w, int h, int x0, int x1, double slope, int gap, Rgba col, int alpha, int seed)
    {
        var c = new PixelCanvas(w, h); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            double u = x - y * slope; if (u < x0 || u >= x1) continue; double v = y / (double)h, edge = Math.Min(1, Math.Min(u - x0, x1 - u) / 9.0), band = .55 + .75 * Noise(u / 13.0, 1, seed) - .2 * Noise(u / 5.0, y / 50.0, seed + 1); if (gap > 0 && Neon.Wrap((int)(u - x0), gap) < 5) band *= .35;
            double s = Step(edge * band * Math.Min(1, v * 9) * (1 - v * .62), x, y, 8); if (s > 0) c.Px[y * w + x] = col.WithAlpha((byte)(alpha * s));
        }
        return c;
    }

    /// <summary>Everything that stands still behind the lane, as seen with the camera in the middle. The puddles mirror this.</summary>
    public static PixelCanvas Behind(double mid, params (PixelCanvas c, double p)[] layers)
    {
        var o = new PixelCanvas(layers[^1].c.Width, Location.H); foreach (var (c, p) in layers) { int off = (int)Math.Round((mid - 10) * p * 32); for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) o.Set(x, y, c.Get(Math.Clamp(x - off, 0, c.Width - 1), y)); } return o;
    }

    /// <summary>Wet slab seen from slightly above, with puddles that mirror the picture behind it, a chipped edge and the drowned foundation below.</summary>
    public static PixelCanvas Floor(PixelCanvas src, Rgba[] m, int seed, double wet, double gain, bool planks = false, int joint = 128, Func<int, double> pool = null)
    {
        var c = new PixelCanvas(src.Width, 80); int w = c.Width, fy = Location.Y(0); var smear = new Rgba[w, 34];
        for (int d = 0; d < 34; d++) for (int x = 0; x < w; x++)
        {   // each row averages a band of the picture, so lights turn into long soft streaks
            int a = 4 + d * 8, wob = (int)Math.Round(Math.Sin(d * .9 + x * .05) * (.7 + d * .02)); double r = 0, g = 0, b = 0; int n = 0; for (int j = 0; j < 12; j += 2) { var p = src.Get(Math.Clamp(x + wob, 0, w - 1), Math.Max(0, fy - a - j)); r += p.R; g += p.G; b += p.B; n++; } smear[x, d] = new((byte)(r / n), (byte)(g / n), (byte)(b / n));
        }
        c.Shade(0, 0, w - 1, 79, (x, y) =>
        {
            if (y == 0) return Noise(x / 7.0, 1, seed + 3) > .8 ? LipLow : Lip; if (y == 1) return LipLow; double edge = 29 + Noise(x / 11.0, 3, seed) * 5 + (Hash(x / 5, 1, seed) > .93 ? 3 : 0);
            if (y < edge)
            {
                double v = (y - 2) / 28.0; int sk = (int)(x + (x - w / 2.0) * v * .1); int k = Neon.Wrap(sk, joint); double t = .5 - v * .16 + Damp(x, y * 3, seed + 20) * .8; if (planks) { int r = Neon.Wrap(sk, 24); if (r == 0) t -= .3; else if (r == 1) t += .1; t += (Hash(sk / 24, 5, seed) - .5) * .2 + (Noise(x / 2.0, y / 22.0, seed + 2) - .5) * .14; } else if (k == 0) t -= .3; else if (k == 1) t += .1;
                var dry = Pick(m, t, x, y, .5); double pud = Fbm(x / 58.0, y / 10.0, seed + 40, 3) + wet + (pool?.Invoke(x) ?? 0) - Math.Abs(v - .5) * .18, q = pud - .5; var mir = smear[x, Math.Min(33, y - 2)]; mir = new((byte)Math.Min(255, mir.R * gain), (byte)Math.Min(255, mir.G * gain), (byte)Math.Min(255, mir.B * gain));
                if (q < 0) return Rgba.Lerp(dry, mir, .2); if (q < .012) return Rgba.Lerp(mir, C("AEB8A8"), .38); if (q < .03) return Rgba.Lerp(mir, Murk, .4); return Rgba.Lerp(mir, C("1A2528"), .18 + v * .24);
            }
            if (y < edge + 1) return m[Math.Min(5, m.Length - 1)]; if (y < edge + 6) return Pick(m, .3 + (Hash(x / 3, y / 3, seed) - .5) * .2, x, y); double run = Noise(x / 2.5, y / 50.0, seed + 30);
            int bay = x % 160; if (bay < 26) return bay == 0 ? Iron[3] : bay == 25 ? Iron[0] : Pick(Iron, .28 + (run - .5) * .2, x, y); if (y is > 46 and < 53) return y == 47 ? Red[3] : y == 52 ? Red[0] : bay % 40 is 30 or 31 ? Red[3] : Red[1]; return Pick(Wall, .13 + (run - .5) * .22 - (y - 40) / 260.0, x, y);
        }); return c;
    }

    // ---------- moving pieces ----------
    /// <summary>Floodlight on a long cable. Sways once per loop; the cone fades out before it reaches the fighters.</summary>
    public static PixelCanvas Flood(int w, int h, int cable, int frames, double deg, int alpha, Rgba col, int flick = -1) => PixelCanvas.Strip(Frames(frames, w, h, (c, i, t) =>
    {
        double a = Math.Sin(t * Tau) * deg, on = flick < 0 ? 1 : i == flick || i == flick + 2 ? .25 : 1; Pt top = new(w / 2.0, 0), dir = new Pt(0, 1).Rotate(-a), n = new(dir.Y, -dir.X), hang = top + dir * cable;
        Pt lamp = hang + dir * 15; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            Pt q = new Pt(x + .5, y + .5) - lamp; double along = q.X * dir.X + q.Y * dir.Y, side = Math.Abs(q.X * n.X + q.Y * n.Y); if (along < 0) continue; double u = side / (13 + along * .42), v = along / (h - cable - 18); if (u > 1 || v > 1) continue;
            double s = Step((1 - v) * (1 - v * .3) * (u < .6 ? 1 : (1 - u) / .4 * .8 + .2) * on, x, y, 6); if (s > 0) c.Set(x, y, col.WithAlpha((byte)(alpha * s)));
        }
        c.Line(top, hang, Iron[1]); c.Line(top + new Pt(1, 0), hang + new Pt(1, 0), Iron[3]);
        Pt P(double x, double y) => hang + n * x + dir * y; c.Poly(new[] { P(-5, -2), P(5, -2), P(8, 5), P(16, 14), P(-16, 14), P(-8, 5) }, (x, y) => { double s = (new Pt(x, y) - hang).X * n.X; return s * Math.Sign(n.X) < -7 ? Iron[5] : s * Math.Sign(n.X) < 2 ? Iron[3] : Red[3]; }); c.Line(P(-16, 14), P(16, 14), Iron[0]);
        c.Poly(new[] { P(-14, 14.5), P(14, 14.5), P(11, 18), P(-11, 18) }, on < 1 ? C("7E8A62") : C("F2F2CC")); c.Line(P(-9, 19), P(9, 19), Rgba.Lerp(Moss[4], Tube, on));
    }));

    /// <summary>Two-tube fluorescent fitting on short chains. One tube is dying.</summary>
    public static PixelCanvas TubeLamp(int drop, int len, int seed, int alpha = 70) => PixelCanvas.Strip(Frames(16, len + 40, drop + 66, (c, i, t) =>
    {
        int w = c.Width; double k = new[] { 1, 1, .9, 1, 1, .25, .8, .1, .9, 1, 1, 1, .5, 1, 1, 1 }[(i + seed * 5) % 16]; for (int y = 0; y < c.Height; y++) for (int x = 0; x < w; x++) { double dy = y - drop - 8, dx = Math.Max(0, Math.Abs(x + .5 - w / 2.0) - len / 2.0 - dy * .22); if (dy < 0) continue; double s = Step((1 - dy / 56) * (1 - dx / 16) * k, x, y, 5); if (s > 0 && dx < 16 && dy < 56) c.Set(x, y, Tube.WithAlpha((byte)(alpha * s))); }
        foreach (int x in new[] { 30, w - 31 }) for (int y = 0; y < drop; y++) c.Set(x, y, y % 4 < 2 ? Iron[4] : Iron[2]); c.Rect(18, drop, len + 4, 5, Iron[3]); c.Rect(18, drop, len + 4, 1, Iron[5]); c.Rect(18, drop + 4, len + 4, 1, Iron[0]); c.Rect(22, drop + 5, len - 4, 2, Rgba.Lerp(Moss[3], C("F0F4D0"), k)); c.Rect(22, drop + 7, len - 4, 1, Rgba.Lerp(Moss[2], Tube, k)); c.Rect(20, drop + 5, 3, 3, Iron[4]); c.Rect(len + 18, drop + 5, 3, 3, Iron[4]); c.Rect(24, drop + 5, 5, 2, Rgba.Lerp(Moss[1], C("9AA872"), k));
    }));

    /// <summary>One drop gathers, falls and leaves a ring. Base of the strip is the floor line.</summary>
    public static PixelCanvas Drip(int h, int frames = 20) => PixelCanvas.Strip(Frames(frames, 24, h, (c, i, _) =>
    {
        var q = C("BFCCC0"); int fall = frames - 9; if (i < 4) { c.Set(12, 0, q.WithAlpha(170)); if (i > 1) c.Set(12, 1, q.WithAlpha(200)); return; } double t = (i - 4) / (double)(fall - 4); if (t < 1) { int y = (int)(t * t * (h - 5)); c.Rect(12, y, 1, 4, q.WithAlpha(190)); c.Set(12, Math.Max(0, y - 2), q.WithAlpha(90)); return; }
        int a = i - fall; int r = 1 + a; byte al = (byte)Math.Max(0, 170 - a * 22); if (a < 4) { c.Set(12 - r, h - 3 - Math.Min(a, 2), q.WithAlpha(al)); c.Set(12 + r, h - 3 - Math.Min(a, 2), q.WithAlpha(al)); c.Set(12, h - 6 + a, q.WithAlpha(al)); } for (int x = -r; x <= r; x++) if (Math.Abs(x) > r - 3) c.Set(12 + x, h - 1, q.WithAlpha(al));
    }));

    /// <summary>Rain rings spreading on standing water. Flat ellipses; none crosses the strip edge.</summary>
    public static PixelCanvas Rings(int w, int h, int n, int seed, int alpha = 120) => PixelCanvas.Strip(Frames(12, w, h, (c, i, _) =>
    {
        for (int j = 0; j < n; j++)
        {
            int a = Neon.Wrap(i - (int)(Hash(j, 1, seed) * 12), 12); if (a > 6) continue; double y = 2 + Hash(j, 3, seed) * (h - 5), rx = 1 + a * (1 + y / h), x = 12 + Hash(j, 2, seed) * (w - 24); var q = C("B9C4B6").WithAlpha((byte)(alpha * (7 - a) / 7)); for (int k = 0; k < 40; k++) { double g = k * Tau / 40; int px = (int)Math.Floor(x + Math.Cos(g) * rx), py = (int)Math.Floor(y + Math.Sin(g) * rx * .3); Put(c, i >= 0 ? px : 0, py, q); } if (a == 0) c.Rect((int)x, (int)y - 2, 1, 2, q);
        }
    }));

    /// <summary>Dust or drizzle drifting in a light shaft.</summary>
    public static PixelCanvas Dust(int w, int h, int n, int seed, Rgba col) => PixelCanvas.Strip(Frames(24, w, h, (c, i, t) =>
    {
        for (int k = 0; k < n; k++) { double ph = Hash(k, 1, seed), x = 6 + Hash(k, 2, seed) * (w - 12) + Math.Sin((t + ph) * Tau) * 4, y = ((ph + t) % 1) * h, a = Math.Sin((ph + t) % 1 * Math.PI) * (.5 + .5 * Math.Sin((t * 2 + ph) * Tau)); if (a > .15) c.Set((int)x, (int)y, col.WithAlpha((byte)(150 * a))); }
    }));

    /// <summary>A single black feather rocking down through the picture.</summary>
    public static PixelCanvas Feather(int w, int h, int seed) => PixelCanvas.Strip(Frames(32, w, h, (c, i, t) =>
    {
        double y = -8 + t * (h + 16), s = Math.Sin(t * Tau * 3 + seed), x = w / 2.0 + s * (w / 2.0 - 12), a = Math.Cos(t * Tau * 3 + seed) * 28; Pt P(double u, double v) => new Pt(x, y) + new Pt(u, v).Rotate(a); c.Poly(new[] { P(-8, 0), P(-3, -2.4), P(5, -2), P(8, 0), P(4, 1.8), P(-4, 1.8) }, C("171B1C")); c.Line(P(-10, .5), P(7, 0), C("5A6660"));
    }));

    /// <summary>Crow sitting hunched; now and then it looks the other way.</summary>
    public static PixelCanvas Perch(int seed, Rgba rim) => PixelCanvas.Strip(Frames(24, 24, 20, (c, i, _) =>
    {
        int k = (i + seed * 9) % 24; int look = k is > 12 and < 19 ? -1 : 1, bob = k is 5 or 6 ? 1 : 0; var b = C("0D1112"); c.Ellipse(new(12, 12 + bob), 5, 5.4, b, 20); c.Poly(new Pt[] { new(8, 11), new(3, 19), new(6, 19), new(12, 14) }, b); c.Ellipse(new(13 + look, 6 + bob), 3, 2.8, b); c.Poly(new Pt[] { new(13 + look * 3, 5 + bob), new(13 + look * 8, 7 + bob), new(13 + look * 3, 8 + bob) }, C("2A302E")); c.Rect(11, 17, 1, 3, b); c.Rect(14, 17, 1, 3, b); c.Rim(0, -1, rim);
    }));

    // ---------- set pieces ----------
    public static void Crate(PixelCanvas c, int x, int y, int w, int h, int seed, double tone = .42, bool brace = true)
    {
        c.Shade(x, y, x + w - 1, y + h - 1, (i, j) =>
        {
            int a = i - x, b = j - y, e = Math.Min(Math.Min(a, b), Math.Min(w - 1 - a, h - 1 - b)); if (e == 0) return Soot; bool frame = e < 7; double d = Math.Abs((b - h / 2.0) * w - (a - w / 2.0) * h * (seed % 2 == 0 ? 1 : -1)) / Math.Sqrt(w * w + h * h); bool bar = brace && d < 4; int plank = frame ? 9 : bar ? 8 : b / 9;
            double t = tone + (Hash(plank, seed, 3) - .5) * .16 + (Noise(i / 11.0, j / 1.7 + plank * 5, seed) - .5) * .22 + Damp(i, j, seed) * .5; if (frame || bar) t += .1; if (e == 1 && (b == 1 || a == 1)) t += .16; if (e == 7 || brace && d is >= 4 and < 5 || !frame && !bar && b % 9 == 0) t -= .22; if (!frame && !bar) t -= .1; if (e == 3 && (a % 12 == 4 || b % 14 == 5)) return Red[3];
            return Pick(Wood, t, i, j, .35);
        });
    }

    /// <summary>Tired guitar amplifier: torn cloth, dead cones, one small pilot lamp.</summary>
    public static void Amp(PixelCanvas c, int x, int y, int w, int h, int seed, double[] rows, bool head = false, double lamp = 0, double tone = 1)
    {
        var m = Ramp("0B0E0E 161B1A 232A28 38413B").Select(q => Rgba.Lerp(Murk, q, tone)).ToArray(); Cabinet(c, x, y, w, h, m, Rgba.Lerp(m[2], Red[3], .5), Rgba.Lerp(m[2], Wood[4], .6), rows);
        for (int k = 0; k < 3; k++) { int a = x + 6 + (int)(Hash(k, seed, 2) * (w - 16)), b = y + 8 + (int)(Hash(k, seed, 3) * (h - 22)); if (Hash(k, seed, 4) > .45) for (int j = 0; j < 8; j++) c.Rect(a + j / 3, b + j, 5 - j / 2, 1, m[0]); }
        if (head) { c.Rect(x + 4, y + 4, w - 8, 11, C("3A3324")); c.Rect(x + 4, y + 4, w - 8, 1, C("6C5E3E")); for (int k = 0; k < 5; k++) { c.Rect(x + 8 + k * 6, y + 8, 3, 3, Iron[1]); c.Set(x + 9 + k * 6, y + 8, Iron[5]); } c.Rect(x + w - 11, y + 8, 3, 3, Rgba.Lerp(Moss[1], C("DCE6A8"), lamp)); }
    }

    /// <summary>Riveted, stained slab at both ends of a place; the inner 16 px are visible at the camera limit.</summary>
    public static PixelCanvas Edge(int seed, int kind = 0)
    {
        var c = new PixelCanvas(64, 416); if (kind == 0) { c.Rect(0, 0, 55, 416, Soot); c.Shade(24, 0, 54, 415, (x, y) => Pick(Wall, .2 + Damp(x, y, seed) + (y % 66 == 0 ? -.2 : y % 66 == 1 ? .1 : 0) + (x > 51 ? .12 : 0), x, y, .4)); for (int y = 20; y < 416; y += 66) { c.Rect(43, y, 3, 3, Red[3]); c.Rect(44, y + 3, 1, 14, Red[1]); } c.Rect(54, 0, 1, 416, Wall[4]); }
        else { c.Rect(0, 0, 40, 416, Soot); c.Shade(22, 0, 53, 415, (x, y) => { double u = (x - 22) / 31.0, k = .1 + .34 * Math.Sin(u * Math.PI * .85); return Pick(Wood, k + (Noise(x / 2.0, y / 40.0, seed) - .5) * .3 - (Noise(x / 3.0, y / 9.0, seed + 1) > .78 ? .15 : 0), x, y, .5); }); foreach (int y in new[] { 70, 210, 330 }) c.Rect(22, y, 32, 5, Red[1]); }
        return c;
    }

    /// <summary>Handrail that stands behind the actors on a hanging walkway.</summary>
    public static PixelCanvas Rail(int w, int seed)
    {
        var c = new PixelCanvas(w, 30); for (int x = 0; x < w; x++) { int sag = x > w * .62 && x < w * .8 ? (int)(5 * Math.Sin((x - w * .62) / (w * .18) * Math.PI)) : 0; foreach (int y in new[] { 1, 14 }) { bool r = Noise(x / 7.0, y, seed) > .6; c.Set(x, y + sag, r ? Red[4] : Iron[4]); c.Set(x, y + 1 + sag, Iron[1]); } } for (int x = 1; x < w; x += 42) { c.Rect(x, 0, 2, 30, Iron[3]); c.Rect(x + 1, 0, 1, 30, Iron[1]); } return c;
    }

    /// <summary>Three slices of a walkable deck. kind 0: steel grating, 1: pallet boards, 2: flight case top, 3: lighting rig.</summary>
    public static (PixelCanvas, PixelCanvas, PixelCanvas) Deck(int kind)
    {
        PixelCanvas S(int e)
        {
            int h = kind switch { 1 => 12, 2 => 14, _ => 26 }; var c = new PixelCanvas(32, h); int T(int x) => e < 0 ? x : 31 - x; c.Rect(0, 0, 32, 1, Lip); c.Rect(0, 1, 32, 1, LipLow);
            if (kind == 0) { c.Rect(0, 2, 32, 5, Iron[2]); for (int x = 0; x < 32; x += 4) c.Rect(x, 3, 2, 4, Iron[0]); c.Rect(0, 7, 32, 1, Iron[4]); c.Shade(0, 8, 31, 17, (x, y) => Noise(x * 8 / 32.0, y / 6.0, 5 + e, 8) > .55 ? Pick(Red, .5 - (y - 8) * .03, x, y) : Pick(Iron, .46 - (y - 8) * .025, x, y)); c.Rect(0, 17, 32, 1, Iron[0]); c.Rect(15, 11, 2, 2, Iron[5]); c.Rect(4, 18, 1, e == 0 ? 5 : 2, Red[2]); if (e != 0) for (int k = 0; k < 7; k++) c.Rect(T(k), 2, 1, 18, k == 0 ? Iron[4] : k == 6 ? Iron[0] : Red[k < 3 ? 4 : 3]); }
            if (kind == 1) { for (int x = 0; x < 32; x++) for (int y = 2; y < 8; y++) c.Set(x, y, x % 16 == 0 ? Wood[0] : Pick(Wood, .62 - (y - 2) * .05 + (Hash(x / 16, e, 7) - .5) * .14 + (Noise(x / 2.0, y, 8) - .5) * .12, x, y)); c.Rect(0, 8, 32, 4, Wood[0]); c.Rect(2, 8, 9, 4, Wood[2]); c.Rect(20, 8, 9, 4, Wood[2]); if (e != 0) c.Rect(T(0), 2, 1, 8, Wood[5]); }
            if (kind == 2) { c.Rect(0, 2, 32, 12, Iron[2]); c.Rect(0, 2, 32, 2, Iron[4]); c.Rect(0, 11, 32, 2, Iron[3]); c.Rect(0, 13, 32, 1, Iron[0]); c.Shade(0, 4, 31, 10, (x, y) => Noise(x * 8 / 32.0, y / 4.0, 9 + e, 8) > .62 ? Red[2] : Iron[1]); c.Rect(12, 6, 8, 4, Iron[4]); c.Rect(13, 7, 6, 2, Iron[1]); if (e != 0) for (int k = 0; k < 6; k++) c.Rect(T(k), 1, 1, 12 - Math.Max(0, 2 - k), k == 0 ? Iron[6] : k == 5 ? Iron[0] : Iron[4]); }
            if (kind == 3) { Truss(c, 0, 2, 32, 16, new[] { Iron[0], Iron[2], Iron[3], Iron[4] }); for (int x = 0; x < 32; x++) if (Noise(x * 8 / 32.0, 2, 12 + e, 8) > .55) { c.Set(x, 2, Red[4]); c.Set(x, 16, Red[2]); } c.Rect(10, 18, 12, 6, Iron[1]); c.Rect(10, 18, 12, 1, Iron[4]); c.Rect(12, 24, 8, 1, e == 0 ? C("DCE6A8") : Moss[3]); if (e != 0) for (int k = 0; k < 5; k++) c.Rect(T(k), 2, 1, 17, k == 0 ? Iron[5] : k == 4 ? Iron[0] : Iron[3]); }
            return c;
        }
        return (S(-1), S(0), S(1));
    }

    /// <summary>Low clouds lit from the horizon, with torn undersides.</summary>
    public static Rgba Cloud(Rgba[] m, int x, int y, double horizon, double low, double high, double rough, int seed)
    {
        double v = Math.Clamp(y / horizon, 0, 1), sx = 70 - v * 14, sy = 30 - v * 14; double n = Fbm(x / sx, y / sy, seed, 4), under = Fbm(x / sx, (y + 5) / sy, seed, 4); return Pick(m, high + (low - high) * Math.Pow(v, 1.7) + (n - .5) * rough + (n - under) * rough * 2.1, x, y, .8);
    }
}
