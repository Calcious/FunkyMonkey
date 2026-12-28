using ForgeCore;
namespace TitleForge;

public sealed class Slicer
{
    public const int N = 1024, Depth = 44; // painted reach behind the layer above, in key-art pixels
    readonly PixelCanvas src;
    public readonly byte[] Id = new byte[N * N]; // 0 sky, 1 back, 2 middle, 3 front, 4 foreground
    public Slicer(PixelCanvas s) { src = s; }

    static bool[] Raster(Pt[][] polys, Pt[][] holes = null)
    {
        var m = new bool[N * N];
        void Paint(Pt[][] ps, bool v)
        {
            if (ps == null) return;
            foreach (var p in ps) for (int y = 0; y < N; y++)
            {
                double py = y + .5; var xs = new List<double>();
                for (int i = 0, j = p.Length - 1; i < p.Length; j = i++) if (p[i].Y > py != p[j].Y > py) xs.Add((p[j].X - p[i].X) * (py - p[i].Y) / (p[j].Y - p[i].Y) + p[i].X);
                xs.Sort(); for (int k = 0; k + 1 < xs.Count; k += 2) for (int x = Math.Max(0, (int)Math.Ceiling(xs[k] - .5)); x < Math.Min(N, xs[k + 1] - .5); x++) m[y * N + x] = v;
            }
        }
        Paint(polys, true); Paint(holes, false); return m;
    }

    /// <summary>Distance in pixels to the nearest pixel of the other value (chamfer).</summary>
    static float[] EdgeDistance(bool[] m)
    {
        var d = new float[N * N];
        for (int i = 0; i < d.Length; i++) { int x = i % N, y = i / N; bool e = x > 0 && m[i - 1] != m[i] || x < N - 1 && m[i + 1] != m[i] || y > 0 && m[i - N] != m[i] || y < N - 1 && m[i + N] != m[i]; d[i] = e ? 0 : 999; }
        for (int y = 1; y < N; y++) for (int x = 1; x < N - 1; x++) { int i = y * N + x; d[i] = Math.Min(d[i], Math.Min(Math.Min(d[i - 1], d[i - N]) + 1, Math.Min(d[i - N - 1], d[i - N + 1]) + 1.41f)); }
        for (int y = N - 2; y >= 0; y--) for (int x = N - 2; x > 0; x--) { int i = y * N + x; d[i] = Math.Min(d[i], Math.Min(Math.Min(d[i + 1], d[i + N]) + 1, Math.Min(d[i + N - 1], d[i + N + 1]) + 1.41f)); }
        return d;
    }

    /// <summary>Within a few pixels of the drawn outline, give each pixel to the side whose nearby sure pixels share its color.</summary>
    bool[] Snap(bool[] m, float reach, int win, double strange = 1e9)
    {
        var d = EdgeDistance(m); var o = (bool[])m.Clone();
        Parallel.For(0, N, y =>
        {
            for (int x = 0; x < N; x++)
            {
                int i = y * N + x; if (d[i] > reach) continue; var p = src.Px[i]; double a = 1e9, b = 1e9;
                for (int v = Math.Max(0, y - win); v <= Math.Min(N - 1, y + win); v++) for (int u = Math.Max(0, x - win); u <= Math.Min(N - 1, x + win); u++)
                {
                    int k = v * N + u; if (d[k] <= reach) continue; var q = src.Px[k]; double dr = p.R - q.R, dg = p.G - q.G, db = p.B - q.B, c = dr * dr + dg * dg + db * db + ((u - x) * (u - x) + (v - y) * (v - y)) * 1.2;
                    if (m[k]) { if (c < a) a = c; } else if (c < b) b = c;
                }
                if (a < 1e9 && b < 1e9) o[i] = a <= b * 1.15 || b > strange; // ink lines and halos unlike any nearby sky belong to the figure
            }
        });
        for (int pass = 0; pass < 2; pass++)
        {   // Majority vote removes speckle.
            var s = (bool[])o.Clone(); for (int y = 1; y < N - 1; y++) for (int x = 1; x < N - 1; x++) { int i = y * N + x, n = 0; if (d[i] > reach + 1) continue; for (int v = -1; v <= 1; v++) for (int u = -1; u <= 1; u++) if (s[i + v * N + u]) n++; o[i] = n >= 5; }
        }
        return o;
    }

    public void Cut()
    {
        var crew = Snap(Raster(Masks.Crew, Masks.SkyHoles), 7, 18, 420); var mid = Raster(Masks.Middle); var front = Raster(Masks.Front); var fore = Raster(Masks.Foreground);
        mid = Snap(mid, 3, 9); front = Snap(front, 3.5f, 10); fore = Snap(fore, 3.5f, 10);
        for (int i = 0; i < Id.Length; i++) Id[i] = (byte)(!crew[i] ? 0 : fore[i] ? 4 : front[i] ? 3 : mid[i] ? 2 : 1);
        DropIslands();
    }

    /// <summary>Tiny detached pieces join whatever surrounds them, so nothing floats loose.</summary>
    void DropIslands()
    {
        var seen = new bool[N * N]; var stack = new Stack<int>(); var part = new List<int>();
        for (int s = 0; s < Id.Length; s++)
        {
            if (seen[s]) continue; part.Clear(); stack.Push(s); seen[s] = true; byte id = Id[s]; var votes = new int[5];
            while (stack.Count > 0)
            {
                int i = stack.Pop(), x = i % N, y = i / N; part.Add(i);
                void Go(int k) { if (Id[k] != id) votes[Id[k]]++; else if (!seen[k]) { seen[k] = true; stack.Push(k); } }
                if (x > 0) Go(i - 1); if (x < N - 1) Go(i + 1); if (y > 0) Go(i - N); if (y < N - 1) Go(i + N);
            }
            if (part.Count < 160 && votes.Max() > 0) { byte to = (byte)Array.IndexOf(votes, votes.Max()); foreach (int i in part) Id[i] = to; }
        }
    }

    /// <summary>For every pixel the closest seed index, by repeated propagation of exact offsets.</summary>
    static int[] Nearest(Func<int, bool> seed)
    {
        var n = new int[N * N]; for (int i = 0; i < n.Length; i++) n[i] = seed(i) ? i : -1;
        double D(int i, int s) { double dx = i % N - s % N, dy = i / N - s / N; return dx * dx + dy * dy; }
        void Try(int i, int k) { if (n[k] >= 0 && (n[i] < 0 || D(i, n[k]) < D(i, n[i]))) n[i] = n[k]; }
        for (int pass = 0; pass < 2; pass++)
        {
            for (int y = 0; y < N; y++) { for (int x = 0; x < N; x++) { int i = y * N + x; if (x > 0) Try(i, i - 1); if (y > 0) { Try(i, i - N); if (x > 0) Try(i, i - N - 1); if (x < N - 1) Try(i, i - N + 1); } } for (int x = N - 2; x >= 0; x--) Try(y * N + x, y * N + x + 1); }
            for (int y = N - 1; y >= 0; y--) { for (int x = N - 1; x >= 0; x--) { int i = y * N + x; if (x < N - 1) Try(i, i + 1); if (y < N - 1) { Try(i, i + N); if (x > 0) Try(i, i + N - 1); if (x < N - 1) Try(i, i + N + 1); } } for (int x = 1; x < N; x++) Try(y * N + x, y * N + x - 1); }
        }
        return n;
    }

    public PixelCanvas Layer(int L)
    {
        var o = new PixelCanvas(N, N); for (int i = 0; i < Id.Length; i++) if (Id[i] == L) o.Px[i] = src.Px[i];
        if (L == 0) FillSky(o); else if (L < 4) FillBehind(o, L);
        // Color bleed under transparent pixels, so bilinear filtering never pulls in black.
        for (int pass = 0; pass < 3; pass++) { var c = (Rgba[])o.Px.Clone(); for (int y = 1; y < N - 1; y++) for (int x = 1; x < N - 1; x++) { int i = y * N + x; if (c[i].A > 0 || c[i] != Rgba.Clear) continue; int r = 0, g = 0, b = 0, n = 0; foreach (int k in new[] { i - 1, i + 1, i - N, i + N }) if (c[k] != Rgba.Clear) { r += c[k].R; g += c[k].G; b += c[k].B; n++; } if (n > 0) o.Px[i] = new((byte)(r / n), (byte)(g / n), (byte)(b / n), 0); } }
        return o;
    }

    void FillBehind(PixelCanvas o, int L)
    {
        // Seeds sit 2 px inside each visible region: the painted edge itself mixes both colors.
        var near = Nearest(i => Id[i] <= L); var inner = Inner(i => Id[i] == L, 2); var own = Nearest(i => inner[i]);
        for (int i = 0; i < Id.Length; i++)
        {
            if (Id[i] <= L || near[i] < 0 || Id[near[i]] != L || own[i] < 0) continue; int x = i % N, y = i / N, qx = own[i] % N, qy = own[i] / N; if ((x - qx) * (x - qx) + (y - qy) * (y - qy) > Depth * Depth) continue;
            int mx = 2 * qx - x, my = 2 * qy - y, k = mx >= 0 && my >= 0 && mx < N && my < N ? my * N + mx : own[i]; o.Px[i] = src.Px[inner[k] ? k : own[i]]; // reflect the texture; repeat the edge if there is none
        }
    }

    static bool[] Inner(Func<int, bool> f, int r)
    {
        var o = new bool[N * N]; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { bool ok = true; for (int v = -r; v <= r && ok; v++) for (int u = -r; u <= r && ok; u++) { int a = Math.Clamp(x + u, 0, N - 1), b = Math.Clamp(y + v, 0, N - 1); ok = f(b * N + a); } o[y * N + x] = ok; } return o;
    }

    /// <summary>The lettering is built from scanlines, so the sky continues along each row, reflected from both sides.</summary>
    void FillSky(PixelCanvas o)
    {
        var inner = Inner(i => Id[i] == 0, 3); var near = Nearest(i => inner[i]);
        var far = new Rgba[N]; for (int y = 0; y < N; y++) { double t = Math.Clamp(y / 480.0, 0, 1); far[y] = Rgba.Lerp(Rgba.Hex("062F2F"), Rgba.Hex("2C5055"), t); }
        for (int y = 0; y < N; y++)
        {
            int row = y * N; var l = new int[N]; var r = new int[N]; int last = -1; for (int x = 0; x < N; x++) { if (inner[row + x]) last = x; l[x] = last; } last = -1; for (int x = N - 1; x >= 0; x--) { if (inner[row + x]) last = x; r[x] = last; }
            for (int x = 0; x < N; x++)
            {
                if (Id[row + x] == 0) continue;
                (double w, Rgba c) Side(int q) { if (q < 0) return (0, default); int d = Math.Abs(x - q), m = 2 * q - x; if (d > 70) return (0, default); bool ok = m >= 0 && m < N; if (ok) for (int k = Math.Min(m, q); k <= Math.Max(m, q); k++) if (!inner[row + k]) { ok = false; break; } return (1.0 / (d * d + 1) * (1 - d / 71.0), src.Px[row + (ok ? m : q)]); }
                var a = Side(l[x]); var b = Side(r[x]); double w = a.w + b.w; Rgba col;
                int s = near[row + x]; double ds = s < 0 ? 999 : Math.Sqrt(Math.Pow(x - s % N, 2) + Math.Pow(y - s / N, 2)); // sky directly above or below may be closer than along the row
                if (w > 0) { col = Rgba.Lerp(a.c, b.c, a.w > 0 ? b.w / w : 1); double dr = Math.Min(l[x] < 0 ? 999 : x - l[x], r[x] < 0 ? 999 : r[x] - x); if (dr > ds * 3 && ds < 60) col = src.Px[s]; col = Rgba.Lerp(col, far[y], Math.Clamp((Math.Min(dr, ds) - 30) / 40, 0, 1)); }
                else col = s >= 0 && ds < 70 ? Rgba.Lerp(src.Px[s], far[y], Math.Clamp((ds - 20) / 50, 0, 1)) : far[y];
                o.Px[row + x] = col with { A = 255 };
            }
        }
    }
}
