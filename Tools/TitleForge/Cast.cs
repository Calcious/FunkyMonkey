using ForgeCore;
using RemixForge;
using static RemixForge.Geo;
using T = FunkyMonkey.UI.TitleMotion;
namespace TitleForge;

/// <summary>The eight bosses in the last pose of their entrances, drawn by RemixForge at the size the picture needs, breathing, with the light of the record on them.</summary>
public static class Cast
{
    /// <summary>X is where the middle of the 320 wide showcase picture lands, Y the row of the soles, Size the scale. Haze darkens a figure that stands further back.
    /// Air is how much wings, hair and cloth ride on the breath.</summary>
    public sealed record Role(string Name, int Layer, Func<Intro> Make, double Size, int X, int Y, float Fps, bool Flip, double Haze, string Rim, double Air);

    public const int Frames = 10;
    /// <summary>Back to front.</summary>
    public static readonly Role[] Roles =
    [
        new("hawk", T.Back, () => new IntroHawk(), .65, 60, 238, 7, false, .16, "FFB26A", 7), new("owl", T.Back, () => new IntroOwl(), .56, 572, 208, 6, true, 0, "FFC27A", 8),
        new("goat", T.Back, () => new IntroGoat(), .62, 168, 246, 5, false, .08, "FFC27A", 2), new("dub", T.Back, () => new IntroDub(), .60, 428, 240, 6, true, .03, "FFC27A", 4),
        new("crow", T.Front, () => new IntroCrow(), .66, 66, 326, 6, false, 0, "FFC27A", 7), new("punk", T.Front, () => new IntroPunk(), .60, 184, 304, 9, false, 0, "FFC27A", 4),
        new("pop", T.Front, () => new IntroPop(), .62, 584, 302, 7, false, 0, "FFE0A0", 6), new("rap", T.Front, () => new IntroRap(), .69, 471, 304, 5, true, 0, "FFC27A", 1),
    ];

    public static (T.Strip strip, PixelCanvas sheet) Pack(Role r)
    {
        var frames = Enumerable.Range(0, Frames).AsParallel().AsOrdered().Select(i => Light(Draw(r, i), r)).ToList();
        return Sheet(r.Name, r.Layer, frames, (int)Math.Round(r.X - 160 * r.Size), r.Y + 1 - frames[0].Height, r.Fps);
    }
    /// <summary>One moment of the breath. The soles stay, the shoulders rise, everything far from the middle follows a little later.</summary>
    static PixelCanvas Draw(Role r, int i)
    {
        double a = i * Math.PI * 2 / Frames;
        RemixForge.PixelCanvas.Set(r.Size, p =>
        {
            double high = Smooth(290, 150, p.Y), side = (p.X - 160) / 160, tip = Smooth(.4, 1, Math.Abs(side)) * high, top = Smooth(90, 20, p.Y);
            return p + P(top * Math.Sin(a - 1.6) * r.Air * .35 - side * high * Math.Sin(a) * -1.2, -high * Math.Sin(a) * 2.4 - tip * Math.Sin(a - 1.1) * r.Air * .7);
        });
        var s = r.Make().Frame(6).Real; RemixForge.PixelCanvas.Set(1, null);
        int w = (int)Math.Ceiling(Intro.Size * r.Size), h = (int)((Intro.Ground + 1) * r.Size); var o = new PixelCanvas(w, h);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) o.Px[y * w + x] = s.Get(r.Flip ? w - 1 - x : x, y);
        return o;
    }

    /// <summary>Crops all frames to the room they really use and lays them out in rows.</summary>
    public static (T.Strip strip, PixelCanvas sheet) Sheet(string name, int layer, List<PixelCanvas> frames, int left, int top, float fps)
    {
        int w = frames[0].Width, h = frames[0].Height, x0 = w, y0 = h, x1 = 0, y1 = 0;
        foreach (var f in frames) for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (f.Px[y * w + x].A > 0) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
        int cw = x1 - x0 + 1, ch = y1 - y0 + 1, cols = Enumerable.Range(1, frames.Count).First(n => n * cw >= (frames.Count + n - 1) / n * ch || n == frames.Count);
        var s = new PixelCanvas(cols * cw, (frames.Count + cols - 1) / cols * ch);
        for (int i = 0; i < frames.Count; i++) for (int y = 0; y < ch; y++) Array.Copy(frames[i].Px, (y0 + y) * w + x0, s.Px, (i / cols * ch + y) * s.Width + i % cols * cw, cw);
        return (new T.Strip(name, layer, left + x0, top + y0, cw, ch, cols, frames.Count, fps), s);
    }

    /// <summary>The haze of the back row, then one warm pixel along the outline where it faces the record. The other edges keep the figure's own light.</summary>
    static PixelCanvas Light(PixelCanvas f, Role r)
    {
        if (r.Haze > 0) for (int i = 0; i < f.Px.Length; i++) if (f.Px[i].A > 0) f.Px[i] = Rgba.Lerp(f.Px[i], Rgba.Hex("3A1C48"), r.Haze) with { A = f.Px[i].A };
        bool Open(int x, int y) => f.Get(x, y).A < 128; int to = r.X < 320 ? 1 : -1; // the dark outline stays; the light sits just inside it
        bool Edge(int x, int y, int dx, int dy) => !Open(x + dx, y + dy) && Open(x + dx * 2, y + dy * 2);
        var o = new PixelCanvas(f.Width, f.Height); Array.Copy(f.Px, o.Px, f.Px.Length);
        Rgba warm = Rgba.Hex(r.Rim);
        for (int y = 0; y < f.Height; y++) for (int x = 0; x < f.Width; x++)
        {
            if (Open(x, y)) continue; int i = y * f.Width + x;
            if (Edge(x, y, to, 0)) o.Px[i] = Rgba.Lerp(f.Px[i], warm, .7); else if (Edge(x, y, 0, -1)) o.Px[i] = Rgba.Lerp(f.Px[i], warm, .45);
        }
        return o;
    }
}
