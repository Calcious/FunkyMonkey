using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>One boss showcase: his place, eight drawings of him, what slides past in front, and the shape that bursts behind him on the pose.</summary>
public abstract class Intro
{
    public const int W = 640, H = 360, Size = 320, Ground = 304, X0 = 60, Y0 = 40;
    public abstract PixelCanvas Back(); public abstract PixelCanvas Front(); public abstract PixelCanvas Frame(int i); public abstract PixelCanvas Flash(int i);

    static readonly Dictionary<string, Func<Intro>> All = new() { ["goat"] = () => new IntroGoat(), ["hawk"] = () => new IntroHawk(), ["crow"] = () => new IntroCrow(), ["dub"] = () => new IntroDub(), ["rap"] = () => new IntroRap(), ["punk"] = () => new IntroPunk(), ["owl"] = () => new IntroOwl(), ["pop"] = () => new IntroPop(), ["mantis"] = () => new IntroMantis() };
    /// <summary>intro goat hawk | intro all | intro preview goat (contact sheets only)</summary>
    public static void Run(string[] names, string root, string here)
    {
        bool only = names.Length > 0 && names[0] == "preview"; if (only) names = names[1..]; if (names.Length == 0) { Console.WriteLine("Usage: intro [preview] goat|hawk|crow|dub|rap|punk|owl|pop|main|all"); return; }
        if (names[0] == "all") names = [.. All.Keys];
        foreach (string n in names)
        {
            Intro s = All[n](); PixelCanvas back = s.Back(), front = s.Front(); var boss = Enumerable.Range(0, 8).AsParallel().AsOrdered().Select(s.Frame).ToList(); var flash = Enumerable.Range(0, 4).AsParallel().AsOrdered().Select(s.Flash).ToList();
            if (back.Px.Any(p => p.A != 255)) throw new Exception(n + ": back.png has holes");
            if (!only)
            {
                string dir = Path.Combine(root, "Assets", "Art", "Intros", n);
                back.SavePng(Path.Combine(dir, "back.png")); front.SavePng(Path.Combine(dir, "front.png")); PixelCanvas.Strip(boss).SavePng(Path.Combine(dir, "boss.png")); PixelCanvas.Strip(flash).SavePng(Path.Combine(dir, "flash.png"));
            }
            string pre = Path.Combine(here, "preview", "intro_" + n);
            PixelCanvas Shot(int i, int f = -1, bool fr = true) { var c = new PixelCanvas(W, H); c.Blit(back, 0, 0); if (f >= 0) c.Blit(flash[f], 0, 0); c.Blit(boss[i], X0, Y0); if (fr) c.Blit(front, 0, 0); return c; }
            var sheet = new PixelCanvas(W * 2 + 4, H * 4 + 12); for (int i = 0; i < 4; i++) { sheet.Blit(Shot(i < 1 ? 1 : i < 2 ? 4 : i < 3 ? 6 : 7), i % 2 * (W + 4), i / 2 * (H + 4)); sheet.Blit(Shot(i == 3 ? 7 : 6, i), i % 2 * (W + 4), (2 + i / 2) * (H + 4)); } sheet.SavePng(pre + "_scene.png");
            var st = new PixelCanvas(4 * 322, 2 * 322); st.Fill(Rgba.Hex("56707A")); for (int i = 0; i < 8; i++) { st.Rect(i % 4 * 322, i / 4 * 322 + Ground, 320, 1, Rgba.Hex("7E98A0")); st.Blit(boss[i], i % 4 * 322, i / 4 * 322); } st.SavePng(pre + "_boss.png");
            var big = new PixelCanvas(644, 320); big.Fill(Rgba.Hex("56707A")); big.Blit(boss[6], 0, 0); for (int y = 0; y < 320; y++) for (int x = 0; x < 320; x++) if (boss[6].Get(x, y).A > 127) big.Set(x + 324, y, CorePalette.Ink); big.Upscale(2).SavePng(pre + "_pose.png");
            Console.WriteLine($"{n}: done");
        }
    }
}

/// <summary>A boss in close view, 320x320, feet at 304. Shapes are given in a frame of his own (body, head, weapon) that is moved, turned and scaled.</summary>
public class Boss : Fig
{
    public Boss() : base(Intro.Size, Intro.Size) { }
    public static readonly Rgba Ink0 = CorePalette.Ink; public Mat Is = Mat.Cloth;
    Pt org, piv; double deg, sc = 1; bool flip;
    /// <summary>Following shapes are in a frame whose point pivot lies at origin, turned by d and scaled by s.</summary>
    public Boss At(Pt origin, double d = 0, double s = 1, Pt pivot = default, bool mirror = false) { org = origin; deg = d; sc = s; piv = pivot; flip = mirror; return this; }
    public Boss As(Mat m) { Is = m; return this; }
    public Pt X(double x, double y) { Pt q = (new Pt(x, y) - piv) * sc; if (flip) q = new(-q.X, q.Y); return org + q.Rotate(deg); }
    public Pt[] Q(params double[] v) { var p = new Pt[v.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = X(v[i * 2], v[i * 2 + 1]); return p; }
    public Boss Soft(Ramp r, double vol, params double[] v) { Add(Is, r.Line, t => t.Shape(Q(v), true).Vol(r, vol)); return this; }
    public Boss Hard(Ramp r, double vol, params double[] v) { Add(Is, r.Line, t => t.Shape(Q(v)).Vol(r, vol)); return this; }
    /// <summary>Same without a bright highlight.</summary>
    public Boss Mute(Ramp r, double vol, params double[] v) { Add(Is, r.Line, t => t.Shape(Q(v)).Vol(r, vol, 9)); return this; }
    public Boss Tube(Ramp r, double vol, double[] w, params double[] v) { Add(Is, r.Line, t => t.Ribbon(Q(v), [.. w.Select(q => q * sc)]).Vol(r, vol)); return this; }
    public Boss Ball(Ramp r, double vol, double x, double y, double rx, double ry, double d = 0) { Add(Is, r.Line, t => t.Disc(X(x, y), rx * sc, ry * sc, deg + d).Vol(r, vol)); return this; }
    Boss Over(Action<PixelCanvas> f) { var t = new PixelCanvas(W, H); f(t); for (int i = 0; i < t.Px.Length; i++) if (t.Px[i].A > 0 && C.Px[i].A > 0) C.Px[i] = t.Px[i]; return this; }
    /// <summary>Flat color on top of what is already there.</summary>
    public Boss Flat(Rgba c, params double[] v) => Over(t => t.Poly(Q(v), c));
    public Boss Blob(Rgba c, params double[] v) => Over(t => t.Poly(PixelCanvas.Smooth(Q(v)), c));
    public Boss Spot(Rgba c, double x, double y, double rx, double ry, double d = 0) => Over(t => t.Ellipse(X(x, y), rx * sc, ry * sc, c, deg + d));
    public Boss Line(Rgba c, params double[] v) => Over(t => { var p = Q(v); for (int i = 0; i + 1 < p.Length; i++) t.Line(p[i], p[i + 1], c); });
    public Boss Bend(Rgba c, params double[] v) => Over(t => { var p = Curve(Q(v)); for (int i = 0; i + 1 < p.Count; i++) t.Line(p[i], p[i + 1], c); });
    public Boss Band(Rgba c, double half, params double[] v) => Over(t => { var p = Curve(Q(v)); for (int i = 0; i + 1 < p.Count; i++) t.Limb(p[i], p[i + 1], half * sc, half * sc, c); });
    public Boss Dots(Rgba c, int s, params double[] v) => Over(t => { foreach (Pt p in Q(v)) t.Rect((int)Math.Floor(p.X), (int)Math.Floor(p.Y), s, s, c); });
    /// <summary>Lay loose things behind him that are neither lit nor outlined.</summary>
    public void After(Action<PixelCanvas> f) { var o = new PixelCanvas(W, H); f(o); Behind(o); }
    /// <summary>Nothing hangs below the floor.</summary>
    public void Floor(int y = Intro.Ground + 1) { for (int j = y; j < H; j++) for (int i = 0; i < W; i++) { C.Px[j * W + i] = Rgba.Clear; M[j * W + i] = Mat.None; } }
}
