using ForgeCore;

namespace VfxForge;

/// <summary>One flipbook. All effects are drawn facing right.</summary>
public sealed class Effect
{
    public string Name;
    public List<PixelCanvas> Frames = [];
    public int PivotX, PivotY;
    public float Fps = 20;
    public bool Loop;
    /// <summary>Keeps playing during hitstop (sparks do, sword arcs freeze with the fighter).</summary>
    public bool Unscaled;
    /// <summary>First frame shown when Reduced Flashing is on, to skip the brightest frames.</summary>
    public int ReducedStart;
    /// <summary>Nine-slice border in pixels, for sheets drawn at any size.</summary>
    public int Border;

    /// <summary>Draws n frames; the callback gets the canvas, frame index and 0..1 progress.</summary>
    public static Effect Make(string name, int w, int h, int n, float fps, Action<PixelCanvas, int, double> draw, int? pivotX = null, int? pivotY = null)
    {
        var e = new Effect { Name = name, Fps = fps, PivotX = pivotX ?? w / 2, PivotY = pivotY ?? h / 2 };
        for (int i = 0; i < n; i++) { var c = new PixelCanvas(w, h); draw(c, i, n == 1 ? 0 : (double)i / (n - 1)); e.Frames.Add(c); }
        while (e.Frames.Count > 1 && e.Frames[^1].Px.All(p => p.A == 0)) e.Frames.RemoveAt(e.Frames.Count - 1); // no dead time
        return e;
    }

    public Effect With(bool loop = false, bool unscaled = false, int reducedStart = 0) { Loop = loop; Unscaled = unscaled; ReducedStart = reducedStart; return this; }
}

public static class Draw
{
    public static readonly Rgba Magenta = CorePalette.Magenta, Gold = CorePalette.Gold, Cream = CorePalette.Cream, Plum = CorePalette.Plum,
        Orange = CorePalette.Orange, Teal = CorePalette.BrightTeal, DeepTeal = CorePalette.DeepTeal, Ember = CorePalette.Ember,
        Lava = CorePalette.Lava, Steel = CorePalette.Steel, Danger = CorePalette.Danger;

    /// <summary>
    /// Sword smear on an ellipse. Angles in screen degrees (0 = right, 90 = down). The blade head is at a1.
    /// Ramp runs from the cutting (outer) edge inwards. Erode 0..1 breaks the tail into slivers along the stroke.
    /// </summary>
    public static void Smear(PixelCanvas c, double cx, double cy, double rx, double ry, double tilt, double a0, double a1,
        double thick, Rgba[] ramp, double erode = 0, int seed = 1)
    {
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            Pt p = (new Pt(x + .5 - cx, y + .5 - cy)).Rotate(-tilt);
            double u = p.X / rx, v = p.Y / ry, r = Math.Sqrt(u * u + v * v);
            if (r > 1.0 || r < .05) continue;
            double ang = Math.Atan2(v, u) * 180 / Math.PI, span = a1 - a0;
            double t = span > 0 ? Mod(ang - a0, 360) / span : Mod(a0 - ang, 360) / -span;
            if (t > 1) continue;
            double depth = (1 - r) * p.Length / r;                              // pixels in from the cutting edge
            double body = thick * Math.Pow(t, .8) * Math.Min(1, (1 - t) * 9 + .12); // long tail, blunt head
            if (depth > body) continue;
            if (erode > 0)
            {
                int lane = (int)(depth / 2);
                double keep = erode * (.55 + Hash(lane, seed) * .75);
                if (t < keep || (t < keep + .22 && Hash((int)(t * 26), lane + seed * 7) < .5)) continue;
            }
            int k = (int)(depth / Math.Max(1, body) * ramp.Length + (t < .35 ? 1 : 0));
            c.Set(x, y, ramp[Math.Min(k, ramp.Length - 1)]);
        }
    }

    /// <summary>Flat spike: widest near the root, needle tip.</summary>
    public static void Spike(PixelCanvas c, Pt from, double degrees, double start, double len, double width, Rgba col)
    {
        if (len <= 0) return;
        Pt d = new Pt(1, 0).Rotate(degrees), n = new Pt(0, 1).Rotate(degrees);
        c.Poly([from + d * start - n * (width * .25), from + d * (start + len * .28) - n * (width / 2), from + d * (start + len),
            from + d * (start + len * .28) + n * (width / 2), from + d * start + n * (width * .25)], col);
    }

    /// <summary>Hard ring; broken into dashes as gap goes 0..1.</summary>
    public static void Ring(PixelCanvas c, double cx, double cy, double rx, double ry, double thick, Rgba col, double gap = 0, int dashes = 12, double phase = 0)
    {
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            double u = (x + .5 - cx) / rx, v = (y + .5 - cy) / ry, r = Math.Sqrt(u * u + v * v);
            if (r > 1) continue;
            double depth = (1 - r) * Math.Min(rx, ry);
            if (depth > thick) continue;
            double a = Mod(Math.Atan2(v, u) / (2 * Math.PI) * dashes + phase, 1);
            if (a < gap) continue;
            c.Set(x, y, col);
        }
    }

    public static void Diamond(PixelCanvas c, double cx, double cy, int r, Rgba col)
    {
        int ix = (int)Math.Floor(cx), iy = (int)Math.Floor(cy);
        for (int y = -r; y <= r; y++) for (int x = -r; x <= r; x++) if (Math.Abs(x) + Math.Abs(y) <= r) c.Set(ix + x, iy + y, col);
    }

    /// <summary>One cloud from many balls: tones are drawn in passes so the balls merge instead of reading as beads.</summary>
    public static void Cloud(PixelCanvas c, IEnumerable<(double x, double y, double r)> balls, Rgba light, Rgba mid, Rgba dark)
    {
        var b = balls.Where(p => p.r >= .7).ToList();
        foreach (var (x, y, r) in b) c.Ellipse(new Pt(x, y), r, r * .92, dark);
        foreach (var (x, y, r) in b) c.Ellipse(new Pt(x - r * .1, y - r * .28), r * .86, r * .72, mid);
        foreach (var (x, y, r) in b) if (r > 2.4) c.Ellipse(new Pt(x - r * .22, y - r * .56), r * .6, r * .34, light);
    }

    /// <summary>Ring whose edge is a jagged sound wave.</summary>
    public static void WaveRing(PixelCanvas c, double cx, double cy, double radius, double amp, int waves, double thick, Rgba col, double gap = 0, double phase = 0)
    {
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            double dx = x + .5 - cx, dy = y + .5 - cy, r = Math.Sqrt(dx * dx + dy * dy), pos = Mod(Math.Atan2(dy, dx) / (2 * Math.PI) * waves + phase, waves);
            double w = pos - Math.Floor(pos), tri = Math.Abs(w * 4 - 2) - 1, edge = radius + tri * amp * (.35 + Hash((int)pos, 17) * .65);
            if (r > edge || r < edge - thick || w < gap) continue;
            c.Set(x, y, col);
        }
    }

    public static double Mod(double a, double m) => (a % m + m) % m;
    public static double Hash(int a, int b) { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xFFFF) / 65536.0; }
    public static double Out(double t) => 1 - (1 - t) * (1 - t) * (1 - t);
}
