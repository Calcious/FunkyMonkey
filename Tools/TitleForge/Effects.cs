using ForgeCore;
using FunkyMonkey.UI;
namespace TitleForge;

/// <summary>White masks and soft shapes; the game tints them.</summary>
public static class Effects
{
    static Rgba W(double a) => new(255, 255, 255, (byte)Math.Clamp(a * 255, 0, 255));
    static PixelCanvas Make(int w, int h, Func<int, int, double> alpha) { var c = new PixelCanvas(w, h); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) c.Px[y * w + x] = W(alpha(x, y)); return c; }
    static double Smooth(double a, double b, double v) { v = Math.Clamp((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }

    /// <summary>How strongly a pixel belongs to the magenta lettering.</summary>
    static double Magenta(Rgba p) => Smooth(40, 130, Math.Min(p.R - p.G, p.B - p.G + 40.0));

    public static Dictionary<string, PixelCanvas> All(PixelCanvas src, PixelCanvas sky)
    {
        var neon = Make(1024, 256, (x, y) => Magenta(sky.Get(x, y)) * Smooth(255, 215, y));
        // Glow: the letters, blurred wide, at quarter size.
        const int gw = 256, gh = 80; var g = new double[gw * gh]; for (int y = 0; y < 64; y++) for (int x = 0; x < gw; x++) { double s = 0; for (int v = 0; v < 4; v++) for (int u = 0; u < 4; u++) s += neon.Get(x * 4 + u, y * 4 + v).A / 255.0; g[y * gw + x] = s / 16; }
        double[] Blur(double[] a, int dx, int dy) { var o = new double[a.Length]; for (int y = 0; y < gh; y++) for (int x = 0; x < gw; x++) { double s = 0, n = 0; for (int k = -9; k <= 9; k++) { double w = Math.Exp(-k * k / 26.0); int u = x + k * dx, v = y + k * dy; n += w; if (u >= 0 && u < gw && v >= 0 && v < gh) s += a[v * gw + u] * w; } o[y * gw + x] = s / n; } return o; }
        var b = Blur(Blur(g, 1, 0), 0, 1); var glow = Make(gw, gh, (x, y) => Math.Min(1, b[y * gw + x] * 1.15) * Smooth(gh - 1, gh - 14, y));

        var lb = TitleMotion.Lens; var bb = TitleMotion.Bass;
        Pt[] left = { new(478, 347), new(508, 349), new(507, 366), new(498, 369), new(484, 367) }, right = { new(524, 349), new(553, 346), new(552, 362), new(546, 368), new(531, 368), new(525, 362) };
        var lens = new PixelCanvas((int)lb.W, (int)lb.H); foreach (var p in new[] { left, right }) lens.Poly(p.Select(q => new Pt(q.X - lb.X, q.Y - lb.Y)).ToArray(), new Rgba(255, 255, 255, 215));
        // Lit parts of the instrument's body only: bright, and more green than red.
        var bass = Make((int)bb.W, (int)bb.H, (x, y) => { var p = src.Get((int)bb.X + x, (int)bb.Y + y); return Smooth(130, 190, p.G) * Smooth(40, 90, p.G - p.R) * Edge(x, bb.W) * Edge(y, bb.H); });

        var beam = Make(64, 256, (x, y) => { double t = 1 - (y + .5) / 256, half = .10 + .85 * t, u = Math.Abs((x + .5) / 32 - 1) / half; return u >= 1 ? 0 : Math.Pow(1 - u * u, 1.5) * Smooth(0, .12, t) * Math.Pow(1 - t, .8); });
        var haze = Make(512, 128, (x, y) =>
        {
            double v = 0, amp = .5; int per = 4; for (int o = 0; o < 4; o++) { v += Noise(x * per / 512.0, y * per / 220.0, per, o) * amp; amp *= .5; per *= 2; }
            return Smooth(.34, .78, v / .9375) * Math.Pow(Math.Sin((y + .5) / 128 * Math.PI), 1.3);
        });
        return new() { ["neon"] = neon, ["glow"] = glow, ["lens"] = lens, ["bass"] = bass, ["beam"] = beam, ["haze"] = haze, ["fx"] = Sheet() };
    }

    static double Edge(double v, double size) => Smooth(0, 10, Math.Min(v, size - v));

    static double Noise(double x, double y, int per, int seed)
    {
        double H(int a, int b) { a = ((a % per) + per) % per; unchecked { uint h = (uint)(a * 374761393 + b * 668265263 + seed * 1274126177); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xFFFF) / 65535.0; } }
        int xi = (int)Math.Floor(x), yi = (int)Math.Floor(y); double fx = x - xi, fy = y - yi; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        return (H(xi, yi) * (1 - fx) + H(xi + 1, yi) * fx) * (1 - fy) + (H(xi, yi + 1) * (1 - fx) + H(xi + 1, yi + 1) * fx) * fy;
    }

    static PixelCanvas Sheet()
    {
        var c = new PixelCanvas(64, 64); for (int i = 0; i < c.Px.Length; i++) c.Px[i] = W(0);
        for (int y = 0; y < 64; y++) for (int x = 0; x < 8; x++) if (y % 4 != 0) c.Px[y * 64 + x] = W(1);
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) { double u = Math.Abs(x - 15.5) / 15.5, v = Math.Abs(y - 15.5) / 15.5, r = Math.Sqrt(u * u + v * v), arm = Math.Max(Math.Exp(-v * v * 420) * Math.Pow(Math.Max(0, 1 - u), 1.6), Math.Exp(-u * u * 420) * Math.Pow(Math.Max(0, 1 - v), 1.6)); c.Px[y * 64 + x + 16] = W(Math.Max(arm, Math.Exp(-r * r * 26)) * Smooth(1, .9, Math.Max(u, v))); }
        for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++) { double r = Math.Sqrt(Math.Pow(x - 3.5, 2) + Math.Pow(y - 3.5, 2)); c.Px[(y + 40) * 64 + x + 16] = W(Smooth(3.6, 1.2, r)); }
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) { double u = (x - 7.5) / 7, v = (y - 7.5) / 4.2 + u * u * .35; double d = u * u + v * v * (1 + .6 * u); bool notch = u > .72 && Math.Abs(v - .3) < .22; c.Px[(y + 40) * 64 + x + 32] = W(notch ? 0 : Smooth(1, .78, d) * (.78 + .22 * Smooth(-.1, .3, v))); }
        return c;
    }
}

/// <summary>Draws the title at 1280x720 the way the uGUI hierarchy does, from the same TitleMotion numbers.</summary>
public sealed class Scene
{
    readonly PixelCanvas[] layers; readonly Dictionary<string, PixelCanvas> fx; readonly PixelCanvas menu;
    PixelCanvas o; const double K = 2, U = .625; // screen px per canvas unit, canvas units per key-art px
    static readonly Rgba Mag = CorePalette.Magenta, Teal = CorePalette.BrightTeal, Gold = CorePalette.Gold, Shine = Rgba.Hex("FFF8E8");
    double pan; // canvas units the picture still sits above its place
    public Scene(PixelCanvas[] l, Dictionary<string, PixelCanvas> f, PixelCanvas m) { layers = l; fx = f; menu = m; }

    (double x, double y) Stage(double x, double y) => (((x * U - 320) * TitleMotion.Zoom + 320) * K, (y * U * TitleMotion.Zoom - TitleMotion.Lift - pan) * K);

    // Bilinear sample in texels; wrap repeats horizontally.
    static (double r, double g, double b, double a) Sample(PixelCanvas t, double u, double v, bool wrap)
    {
        u -= .5; v -= .5; int x = (int)Math.Floor(u), y = (int)Math.Floor(v); double fx = u - x, fy = v - y;
        Rgba P(int i, int j) => t.Px[Math.Clamp(j, 0, t.Height - 1) * t.Width + (wrap ? ((i % t.Width) + t.Width) % t.Width : Math.Clamp(i, 0, t.Width - 1))];
        var a = P(x, y); var b = P(x + 1, y); var c = P(x, y + 1); var d = P(x + 1, y + 1); double w0 = (1 - fx) * (1 - fy), w1 = fx * (1 - fy), w2 = (1 - fx) * fy, w3 = fx * fy;
        return (a.R * w0 + b.R * w1 + c.R * w2 + d.R * w3, a.G * w0 + b.G * w1 + c.G * w2 + d.G * w3, a.B * w0 + b.B * w1 + c.B * w2 + d.B * w3, (a.A * w0 + b.A * w1 + c.A * w2 + d.A * w3) / 255);
    }

    /// <summary>Textured quad: corner p, edge vectors ex and ey in screen px, texel window uv.</summary>
    void Quad(PixelCanvas t, (double x, double y) p, (double x, double y) ex, (double x, double y) ey, TitleMotion.Box uv, Rgba low, Rgba high, double alphaLow, double alphaHigh, bool wrap = false)
    {
        if (alphaLow <= 0 && alphaHigh <= 0) return;
        double det = ex.x * ey.y - ex.y * ey.x; if (Math.Abs(det) < 1e-6) return; var xs = new[] { p.x, p.x + ex.x, p.x + ey.x, p.x + ex.x + ey.x }; var ys = new[] { p.y, p.y + ex.y, p.y + ey.y, p.y + ex.y + ey.y };
        int x0 = Math.Max(0, (int)xs.Min()), x1 = Math.Min(1279, (int)xs.Max() + 1), y0 = Math.Max(0, (int)ys.Min()), y1 = Math.Min(719, (int)ys.Max() + 1);
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
        {
            double dx = x + .5 - p.x, dy = y + .5 - p.y, s = (dx * ey.y - dy * ey.x) / det, q = (dy * ex.x - dx * ex.y) / det; if (s < 0 || s >= 1 || q < 0 || q >= 1) continue;
            var c = Sample(t, uv.X + s * uv.W, uv.Y + q * uv.H, wrap); double a = c.a * (alphaHigh + (alphaLow - alphaHigh) * q); if (a <= 0) continue; var tint = Rgba.Lerp(high, low, q); var d = o.Px[y * 1280 + x];
            byte M(double from, double to, byte tn) => (byte)Math.Clamp(from + (to * tn / 255 - from) * a + .5, 0, 255);
            o.Px[y * 1280 + x] = new(M(d.R, c.r, tint.R), M(d.G, c.g, tint.G), M(d.B, c.b, tint.B));
        }
    }

    Func<double, double, (double x, double y)> LayerMap(int i, double sx, double sy, float t) => (x, y) =>
    {
        double yy = (y - TitleMotion.BreathPivot) * TitleMotion.BreathScale(i, t) + TitleMotion.BreathPivot;
        return Stage(x + TitleMotion.OffsetX(i, (float)sx) / U, yy - TitleMotion.OffsetY(i, (float)sy) / U);
    };

    void Box(PixelCanvas t, Func<double, double, (double x, double y)> map, TitleMotion.Box b, TitleMotion.Box uv, Rgba tint, double alpha, bool wrap = false)
    {
        var p = map(b.X, b.Y); var r = map(b.X + b.W, b.Y); var d = map(b.X, b.Y + b.H); Quad(t, p, (r.x - p.x, r.y - p.y), (d.x - p.x, d.y - p.y), uv, tint, tint, alpha, alpha, wrap);
    }
    static TitleMotion.Box Full(PixelCanvas t) => new(0, 0, t.Width, t.Height);

    public PixelCanvas Render(float t, double lookX, double lookY, bool calm = false, double panned = 0, (double x, double y)? force = null, bool withMenu = true, bool effects = true)
    {
        o = new PixelCanvas(1280, 720); o.Fill(new Rgba(255, 255, 0)); pan = panned; // any gap shows as yellow
        double sx = force?.x ?? TitleMotion.Blend(TitleMotion.DriftX(t), (float)lookX), sy = force?.y ?? TitleMotion.Blend(TitleMotion.DriftY(t), (float)lookY); var white = new Rgba(255, 255, 255);
        for (int i = 0; i < layers.Length; i++)
        {
            var map = LayerMap(i, sx, sy, t); Box(layers[i], map, Full(layers[i]), Full(layers[i]), white, 1); if (!effects) continue;
            if (i == 0)
            {
                Box(fx["glow"], map, TitleMotion.Glow, Full(fx["glow"]), Mag, TitleMotion.GlowAlpha * TitleMotion.Pulse(t, calm));
                for (int k = 0; k < TitleMotion.LetterCount; k++) Box(fx["neon"], map, TitleMotion.Letter(k), TitleMotion.Letter(k), Rgba.Hex("082A2C"), TitleMotion.Dim(k, t, calm));
                double st = TitleMotion.ScanStrength(t, calm); if (st > 0) for (int k = 0; k < 40; k++) { float h = TitleMotion.ScanHeight / 40, yy = TitleMotion.ScanY(t) + k * h; if (yy < 0) continue; var band = new TitleMotion.Box(0, yy, 1024, h); Box(fx["neon"], map, band, band, Rgba.Hex("FFD6F0"), st * (1 - Math.Abs((k + .5) / 20 - 1))); }
                Rgba[] tint = { Mag, Teal, Gold, Teal };
                for (int k = 0; k < TitleMotion.Beams; k++)
                {
                    var foot = Stage(TitleMotion.BeamX(k), TitleMotion.BeamY); double a = TitleMotion.BeamAngle(k, t) * Math.PI / 180, z = U * TitleMotion.Zoom * K, w = TitleMotion.BeamWidth * z, h = TitleMotion.BeamLength * z; (double x, double y) ex = (Math.Cos(a) * w, Math.Sin(a) * w), ey = (-Math.Sin(a) * h, Math.Cos(a) * h);
                    Quad(fx["beam"], (foot.x - ex.x / 2 - ey.x, foot.y - ex.y / 2 - ey.y), ex, ey, Full(fx["beam"]), tint[k], tint[k], TitleMotion.BeamAlpha(k, t), TitleMotion.BeamAlpha(k, t));
                }
                for (int k = 0; k < TitleMotion.Bars; k++)
                {
                    double h = TitleMotion.Bar(k, t, calm), step = 1024.0 / TitleMotion.Bars, x = (k + .5) * step, w = step * .32; var p = Stage(x - w, TitleMotion.BarFloor - h * TitleMotion.BarHeight); var q = Stage(x + w, TitleMotion.BarFloor);
                    var b = TitleMotion.FxBar; Quad(fx["fx"], p, (q.x - p.x, 0), (0, q.y - p.y), new(b.X, (float)(b.Y + b.H * (1 - h)), b.W, (float)(b.H * h)), Rgba.Lerp(Teal, Mag, h * .4), Rgba.Lerp(Teal, Mag, h), 0, TitleMotion.BarAlpha);
                }
                Haze(0, TitleMotion.HazeFar, Rgba.Lerp(Teal, CorePalette.Plum, .3), TitleMotion.HazeFarAlpha, t);
            }
            if (i == 1) { Haze(1, TitleMotion.HazeNear, Rgba.Lerp(CorePalette.Plum, Teal, .35), TitleMotion.HazeNearAlpha, t); Motes(false, TitleMotion.FarMotes, t); }
            if (i == 2) Slice("bass", TitleMotion.Bass, TitleMotion.BassSlice, TitleMotion.Sweep(t, TitleMotion.BassEvery, TitleMotion.BassDelay, TitleMotion.BassTime, out float s1), calm ? 0 : s1 * TitleMotion.BassAlpha, map);
            if (i == 3) Slice("lens", TitleMotion.Lens, TitleMotion.LensSlice, TitleMotion.Sweep(t, TitleMotion.LensEvery, TitleMotion.LensDelay, TitleMotion.LensTime, out float s2), calm ? 0 : s2 * TitleMotion.LensAlpha, map);
            for (int k = 0; k < TitleMotion.Stars; k++) if (TitleMotion.StarLayer(k) == i) { double s = TitleMotion.StarStrength(k, t, calm), z = .4 + .6 * s; var b = TitleMotion.Star(k); Box(fx["fx"], map, new((float)(b.X + b.W * (1 - z) / 2), (float)(b.Y + b.H * (1 - z) / 2), (float)(b.W * z), (float)(b.H * z)), TitleMotion.FxStar, Shine, s); }
        }
        if (effects) Motes(true, TitleMotion.NearMotes, t);
        if (withMenu) for (int y = 0; y < 360; y++) for (int x = 0; x < 640; x++) { var m = menu.Px[y * 640 + x]; if (m.A > 0) for (int v = 0; v < 2; v++) for (int u = 0; u < 2; u++) o.Px[(y * 2 + v) * 1280 + x * 2 + u] = m; }
        return o;
    }

    void Haze(int which, TitleMotion.Box b, Rgba tint, double alpha, float t) { var h = fx["haze"]; Box(h, Stage, b, new(TitleMotion.HazeScroll(which, t) * h.Width, 0, h.Width, h.Height), tint, alpha, true); }
    void Slice(string name, TitleMotion.Box mask, double width, double at, double alpha, Func<double, double, (double x, double y)> map) { double left = at * (mask.W - width); for (int k = 0; k < 40; k++) { double w = width / 40, x = left + k * w; Box(fx[name], map, new((float)(mask.X + x), mask.Y, (float)w, mask.H), new((float)x, 0, (float)w, mask.H), Shine, alpha * (1 - Math.Abs((k + .5) / 20 - 1))); } }
    void Motes(bool near, int n, float t)
    {
        Rgba[] tint = { Rgba.Hex("F05C9E"), Gold, Rgba.Hex("FF7A40"), Rgba.Hex("8CE0D0") };
        for (int i = 0; i < n; i++) { var m = TitleMotion.GetMote(near, i, t); var c = Stage(m.X * 1024, m.Y * 576); double s = m.Size * U * TitleMotion.Zoom * K, cs = Math.Cos(m.Turn) * s, sn = Math.Sin(m.Turn) * s; double a = Math.Clamp(m.Alpha, 0, 1); Quad(fx["fx"], (c.x - cs - sn, c.y + sn - cs), (2 * cs, -2 * sn), (2 * sn, 2 * cs), m.Tint == 0 ? TitleMotion.FxPetal : TitleMotion.FxEmber, tint[m.Tint], tint[m.Tint], a, a); }
    }
}
