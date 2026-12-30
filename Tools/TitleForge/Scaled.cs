global using PixelCanvas = ForgeCore.PixelCanvas; // RemixForge has its own below, this one is for the title code
using ForgeCore;
namespace RemixForge;

/// <summary>
/// Stands in for ForgeCore.PixelCanvas when the showcase bosses are drawn for the title. The drawing code of RemixForge thinks in a 320x320 picture;
/// every shape is moved by Warp, made smaller by Zoom and only then turned into pixels, so lines stay one pixel wide and nothing is resampled.
/// </summary>
public sealed class PixelCanvas
{
    [ThreadStatic] static double zoom; [ThreadStatic] static Func<Pt, Pt> warp;
    /// <summary>Size of the next pictures drawn on this thread, and how their points move. Null leaves them alone.</summary>
    public static void Set(double z, Func<Pt, Pt> w) { zoom = z; warp = w; }
    static double Z => zoom <= 0 ? 1 : zoom;
    /// <summary>From a pixel back to the drawing code's own coordinates.</summary>
    public static int Own(int v) => zoom <= 0 ? v : (int)((v + .5) / zoom);
    public static double Scale => Z; public static Pt Moved(Pt p) => M(p);
    static Pt M(Pt p) => (warp == null ? p : warp(p)) * Z;
    static List<Pt> M(IReadOnlyList<Pt> p) => p.Select(M).ToList();

    public readonly ForgeCore.PixelCanvas Real;
    public int Width => Real.Width; public int Height => Real.Height; public Rgba[] Px => Real.Px;
    /// <summary>The picture keeps its size; a smaller figure fills only its upper left part and is cut out later.</summary>
    public PixelCanvas(int w, int h) => Real = new(w, h);
    PixelCanvas(ForgeCore.PixelCanvas c) => Real = c;

    public bool Inside(int x, int y) => Real.Inside(x, y);
    public Rgba Get(int x, int y) => Real.Get(x, y);
    public void Set(int x, int y, Rgba c) => Real.Set(x, y, c);
    public void Fill(Rgba c) => Real.Fill(c);
    /// <summary>Small marks such as studs keep at least one pixel.</summary>
    public void Rect(int x, int y, int w, int h, Rgba c) { Pt p = M(new Pt(x, y)); Real.Rect((int)Math.Floor(p.X), (int)Math.Floor(p.Y), Math.Max(1, (int)Math.Round(w * Z)), Math.Max(1, (int)Math.Round(h * Z)), c); }
    public void Line(Pt a, Pt b, Rgba c) => Real.Line(M(a), M(b), c);
    public void Limb(Pt a, Pt b, double ra, double rb, Rgba c) => Real.Limb(M(a), M(b), Math.Max(.5, ra * Z), Math.Max(.5, rb * Z), c);
    public void Limb(Pt a, Pt b, double ra, double rb, Func<double, double, Rgba> f) => Real.Limb(M(a), M(b), Math.Max(.5, ra * Z), Math.Max(.5, rb * Z), f);
    public void Ellipse(Pt c, double rx, double ry, Rgba k, double deg = 0) => Real.Ellipse(M(c), Math.Max(.6, rx * Z), Math.Max(.6, ry * Z), k, deg);
    public void Ellipse(Pt c, double rx, double ry, Func<double, double, Rgba> f, double deg = 0) => Real.Ellipse(M(c), Math.Max(.6, rx * Z), Math.Max(.6, ry * Z), f, deg);
    public void Poly(IReadOnlyList<Pt> p, Rgba c) => Real.Poly(M(p), c);
    public void Poly(IReadOnlyList<Pt> p, Func<int, int, Rgba> f) => Real.Poly(M(p), (x, y) => f(Own(x), Own(y)));
    public void Shade(int x0, int y0, int x1, int y1, Func<int, int, Rgba> f) => Real.Shade(x0, y0, x1, y1, f);
    public void Blit(PixelCanvas s, int x, int y, bool flip = false) => Real.Blit(s.Real, x, y, flip);
    public void Outline(Rgba c, bool diagonals = false) => Real.Outline(c, diagonals);
    public PixelCanvas Upscale(int k) => new(Real.Upscale(k));
    public void SavePng(string path) => Real.SavePng(path);
    public static List<Pt> Smooth(IReadOnlyList<Pt> p, int steps = 6) => ForgeCore.PixelCanvas.Smooth(p, steps);
    public static double Bayer(int x, int y) => ForgeCore.PixelCanvas.Bayer(x, y);
    public static PixelCanvas Strip(IReadOnlyList<PixelCanvas> f) => new(ForgeCore.PixelCanvas.Strip(f.Select(q => q.Real).ToList()));
}

/// <summary>Same shape as in RemixForge/Program.cs, which is not built here; the scenery of one boss is needed by the drawing code.</summary>
public abstract class Scene
{
    public abstract PixelCanvas Back(); public abstract PixelCanvas Front(); public abstract PixelCanvas Frame(int i); public abstract PixelCanvas Burst(int i);
}
