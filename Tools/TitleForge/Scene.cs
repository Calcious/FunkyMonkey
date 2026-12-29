using ForgeCore;
using FunkyMonkey.UI;
using T = FunkyMonkey.UI.TitleMotion;
namespace TitleForge;

/// <summary>Draws the title at any screen shape the way the uGUI hierarchy does, from the same TitleMotion numbers.</summary>
public sealed class Scene(PixelCanvas[] layers, PixelCanvas[] masks, PixelCanvas rays, PixelCanvas shine, PixelCanvas haze, PixelCanvas sheet)
{
    Func<double, double> window; PixelCanvas o; double fit, midX, midY; static readonly Rgba White = new(255, 255, 255), Shine = Rgba.Hex("FFF8E8"), Cream = new(255, 214, 140), Plum = CorePalette.Plum;
    delegate (double x, double y) Map(double x, double y);
    (double x, double y) Stage(double x, double y) => ((x - T.Width / 2) * fit + midX, (y - T.Height / 2) * fit + midY);

    static (double r, double g, double b, double a) Sample(PixelCanvas t, double u, double v, bool wrap)
    {
        u -= .5; v -= .5; int x = (int)Math.Floor(u), y = (int)Math.Floor(v); double fx = u - x, fy = v - y;
        Rgba P(int i, int j) => t.Px[Math.Clamp(j, 0, t.Height - 1) * t.Width + (wrap ? (i % t.Width + t.Width) % t.Width : Math.Clamp(i, 0, t.Width - 1))];
        var a = P(x, y); var b = P(x + 1, y); var c = P(x, y + 1); var d = P(x + 1, y + 1); double p = (1 - fx) * (1 - fy), q = fx * (1 - fy), r = (1 - fx) * fy, s = fx * fy;
        return (a.R * p + b.R * q + c.R * r + d.R * s, a.G * p + b.G * q + c.G * r + d.G * s, a.B * p + b.B * q + c.B * r + d.B * s, (a.A * p + b.A * q + c.A * r + d.A * s) / 255);
    }
    /// <summary>A textured quad: corner p, edges ex and ey in screen pixels, uv in texels. alpha gets the place across the quad.</summary>
    void Quad(PixelCanvas t, (double x, double y) p, (double x, double y) ex, (double x, double y) ey, T.Box uv, Rgba tint, Func<double, double> alpha, bool wrap = false)
    {
        double det = ex.x * ey.y - ex.y * ey.x; if (Math.Abs(det) < 1e-6) return; double[] xs = [p.x, p.x + ex.x, p.x + ey.x, p.x + ex.x + ey.x], ys = [p.y, p.y + ex.y, p.y + ey.y, p.y + ex.y + ey.y];
        for (int y = Math.Max(0, (int)ys.Min()); y <= Math.Min(o.Height - 1, (int)ys.Max() + 1); y++) for (int x = Math.Max(0, (int)xs.Min()); x <= Math.Min(o.Width - 1, (int)xs.Max() + 1); x++)
        {
            double dx = x + .5 - p.x, dy = y + .5 - p.y, s = (dx * ey.y - dy * ey.x) / det, q = (dy * ex.x - dx * ex.y) / det; if (s < 0 || s >= 1 || q < 0 || q >= 1) continue; double k = alpha(s) * (window?.Invoke(y + .5) ?? 1); if (k <= 0) continue;
            var c = Sample(t, uv.X + s * uv.W, uv.Y + q * uv.H, wrap); double a = Math.Min(1, c.a * k); if (a <= 0) continue; var d = o.Px[y * o.Width + x]; byte M(double from, double to, byte n) => (byte)Math.Clamp(from + (to * n / 255 - from) * a + .5, 0, 255);
            o.Px[y * o.Width + x] = new(M(d.R, c.r, tint.R), M(d.G, c.g, tint.G), M(d.B, c.b, tint.B));
        }
    }
    void Box(PixelCanvas t, Map map, T.Box b, T.Box uv, Rgba tint, Func<double, double> alpha, bool wrap = false) { var p = map(b.X, b.Y); var r = map(b.X + b.W, b.Y); var d = map(b.X, b.Y + b.H); Quad(t, p, (r.x - p.x, r.y - p.y), (d.x - p.x, d.y - p.y), uv, tint, alpha, wrap); }
    void Turned(PixelCanvas t, Map map, double x, double y, double size, double deg, T.Box uv, Rgba tint, double alpha) { var c = map(x, y); double a = deg * Math.PI / 180, cs = Math.Cos(a) * size * fit, sn = Math.Sin(a) * size * fit; Quad(t, (c.x - (cs - sn) / 2, c.y - (sn + cs) / 2), (cs, sn), (-sn, cs), uv, tint, _ => alpha); }
    static T.Box Full(PixelCanvas t) => new(0, 0, t.Width, t.Height);

    /// <summary>still leaves out all movement. Sway, from -1 to 1, forces the parallax to one side.</summary>
    public PixelCanvas Render(int w, int h, float t, bool calm = false, double arrive = 0, (double x, double y)? sway = null, bool still = false)
    {
        o = new PixelCanvas(w, h); o.Fill(CorePalette.Ink); fit = T.Fit(w, h) * T.Zoom((float)arrive); midX = w / 2.0; midY = h / 2.0; float sx = (float)(still ? 0 : sway?.x ?? T.Blend(T.DriftX(t), 0)), sy = (float)(still ? 0 : sway?.y ?? T.Blend(T.DriftY(t), 0));
        for (int l = 0; l < layers.Length; l++)
        {
            int i = l; double grow = still ? 1 : T.BreathScale(i, t); Map map = (x, y) => Stage(x + T.OffsetX(i, sx), T.Height + (y - T.Height) * grow + T.OffsetY(i, sy, (float)arrive));
            Box(layers[i], map, T.Cut[i], Full(layers[i]), White, _ => 1);
            if (i == T.Sky) { double top = map(0, T.Cut[0].Y).y, low = map(0, T.Cut[0].Y + T.Cut[0].H).y; window = y => Math.Clamp(Math.Min(y - top, low - y) / (T.RayFade * fit), 0, 1); Turned(rays, map, T.SunX, T.SunY, T.RaySize, still ? 6 : T.RayTurn(t), Full(rays), Cream, T.RayAlpha(t, calm)); window = null; Turned(shine, map, T.SunX, T.SunY, T.SunSize, still ? -52 : T.ShineTurn(t), Full(shine), Shine, T.ShineAlpha); Motes(false, t); }
            for (int k = 0; k < T.Lights.Length; k++) if (T.Lights[k].Layer == i) { var b = T.Lights[k]; int n = k; Box(sheet, map, new(b.X - b.W / 2, b.Y - b.H / 2, b.W, b.H), T.FxGlow, new(b.R, b.G, b.B), _ => T.LightAlpha(n, t, calm)); }
            if (!still) for (int k = 0; k < masks.Length; k++) if (T.GlintLayer[k] == i) { double a = T.Glint(k, t, calm, out float from, out float size); if (a > 0) Box(masks[k], map, T.GlintBox[k], Full(masks[k]), Shine, s => { double q = (s - from) / size; return q is <= 0 or >= 1 ? 0 : a * (1 - Math.Abs(q * 2 - 1)); }); }
            for (int k = 0; k < T.Stars; k++) if (T.StarLayer(k) == i) { double s = still ? (k is 0 or 1 ? .9 : 0) : T.StarStrength(k, t, calm), z = .4 + .6 * s; var b = T.Star(k); if (s > 0) Box(sheet, map, new((float)(b.X + b.W * (1 - z) / 2), (float)(b.Y + b.H * (1 - z) / 2), (float)(b.W * z), (float)(b.H * z)), T.FxStar, Shine, _ => s); }
            if (i == T.Back) Box(haze, Stage, T.HazeFar, new(T.HazeScroll(0, t) * 512, 0, 512, 128), Rgba.Lerp(Plum, CorePalette.Orange, .45), _ => T.HazeFarAlpha, true); if (i == T.Middle) Box(haze, Stage, T.HazeNear, new(T.HazeScroll(1, t) * 512, 0, 512, 128), Rgba.Lerp(Plum, CorePalette.Magenta, .25), _ => T.HazeNearAlpha, true); if (i == T.Near && !still) Motes(true, t);
        }
        return o;
    }
    void Motes(bool near, float t) { Rgba[] tint = [new(255, 128, 176), new(255, 200, 92), new(255, 122, 64), new(255, 240, 200)]; for (int i = 0; i < (near ? T.NearMotes : T.FarMotes); i++) { var m = T.GetMote(near, i, t); Turned(sheet, Stage, m.X, m.Y, m.Size * 2, m.Turn * 180 / Math.PI, m.Tint == 0 ? T.FxPetal : T.FxEmber, tint[m.Tint], Math.Clamp(m.Alpha, 0, 1)); } }

    /// <summary>The menu as the player sees it, roughly: plate, strip and words as plain blocks. For judging what they cover.</summary>
    public static PixelCanvas WithMenu(PixelCanvas c, int x, int y, int w, int h) { var o = new PixelCanvas(c.Width, c.Height); Array.Copy(c.Px, o.Px, c.Px.Length); o.Rect(x, y, w, h, new Rgba(20, 8, 24, 200)); o.Rect(x, y, w, 2, CorePalette.Gold); o.Rect(x, y + h - 2, w, 2, CorePalette.Gold); o.Rect(0, c.Height - 56, c.Width, 56, CorePalette.Ink with { A = 219 }); o.Rect(0, c.Height - 58, c.Width, 2, CorePalette.Gold); return o; }
}
