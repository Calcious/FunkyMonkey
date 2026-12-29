using ForgeCore;
using static CharacterForge.PunkPose;
using static CharacterForge.PunkLook;
using static CharacterForge.PunkBase;
namespace CharacterForge;

/// <summary>Punk Rat: never still, never upright, always chewing. This file holds the tools of the animator, his effects and everything that is not an attack.</summary>
public static partial class PunkClips
{
    const int Floor = PunkRig.Ground, W = PunkRig.W, H = PunkRig.H, CX = PunkRig.CX;
    static readonly Rgba Dust = Rgba.Hex("5C5C6A"), DustHi = Rgba.Hex("9292A2"), Flash = Rgba.Hex("F6E8FF");
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static double Ease(double t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); }
    static Clip Make(string n, int fps, bool loop, IEnumerable<PunkPose> p, int cut = 0) => new(n, fps, loop, Live(p.ToArray(), loop).AsParallel().AsOrdered().Select(q => { if (q == null) return new Fig(W, H); var g = PunkRig.Draw(q); if (cut > 0) g.ClearBelow(Floor - cut); return g; }).ToList());

    /// <summary>Key poses on frames; what lies between is eased. Two keys on neighbouring frames are a snap. nudge adds the twitching, fx paints over the finished frame.</summary>
    static PunkPose[] Act(int n, (int at, PunkPose pose)[] keys, Action<int, Fig, PunkRig> fx = null, Action<int, PunkPose> nudge = null, Action<int, Fig, PunkRig> before = null)
    {
        var o = new PunkPose[n];
        for (int i = 0; i < n; i++)
        {
            int k = 0; while (k + 1 < keys.Length && keys[k + 1].at <= i) k++; var a = keys[k]; var b = keys[Math.Min(k + 1, keys.Length - 1)]; if (a.pose == null) continue;
            var p = a.at == b.at || b.pose == null || i <= a.at ? a.pose.With(_ => { }) : Mix(a.pose, b.pose, Ease((i - a.at) / (double)(b.at - a.at))); int f = i; p.TailT += i / 13.0; nudge?.Invoke(i, p); if (fx != null) p.After = (g, r) => fx(f, g, r); if (before != null) p.Before = (g, r) => before(f, g, r); o[i] = p;
        }
        return o;
    }
    /// <summary>Follow-through: mohawk, tail, vest and chain hang on springs and arrive late.</summary>
    static PunkPose[] Live(PunkPose[] p, bool loop)
    {
        int n = p.Length; double hs = 0, hv = 0, ts = 0, tv = 0, ds = 0, dv = 0; static Pt Head(PunkPose q) => new Pt(q.HipX + q.OffX + q.HX, q.HipY + q.OffY + q.HY) + new Pt(0, -28).Rotate(q.Lean); if (n < 3) return p; var add = new (double, double, double)[n];
        for (int pass = 0; pass < (loop ? 3 : 1); pass++) for (int i = 0; i < n; i++)
        {
            var b = p[i]; var a = p[loop ? (i + n - 1) % n : Math.Max(0, i - 1)]; if (a == null || b == null) { hs = hv = ts = tv = ds = dv = 0; continue; } Pt v = Head(b) - Head(a); double vy = b.HipY + b.OffY - a.HipY - a.OffY, vx = b.HipX + b.OffX - a.HipX - a.OffX;
            void Spring(ref double s, ref double q, double to, double k, double damp) { q = q * damp + (to - s) * k; s += q; }
            Spring(ref hs, ref hv, Math.Clamp(-v.X * 4.2 + v.Y * 1.2, -60, 60), .5, .5); Spring(ref ts, ref tv, Math.Clamp(vy * 6 + vx * 3, -60, 60), .34, .62); Spring(ref ds, ref dv, Math.Clamp(vx * .9, -6, 6), .5, .5); add[i] = (hs, ts, ds);
        }
        for (int i = 0; i < n; i++) if (p[i] != null) { p[i].Hair += Math.Clamp(add[i].Item1, -60, 45); p[i].Swish += Math.Clamp(add[i].Item2, -50, 50); p[i].Drag += Math.Clamp(add[i].Item3, -6, 7); p[i].Chain += Math.Clamp(add[i].Item3 * 1.2, -7, 7); } return p;
    }

    public static IEnumerable<Clip> All()
    {
        yield return Make("idle", 14, true, Idle(true)); yield return Make("walk", 20, true, Walk(true)); yield return Make("turn", 20, false, Turn()); yield return Make("intro", 10, false, Intro()); yield return Make("phase", 16, false, Phase());
        yield return Make("recover", 12, true, Recover(true)); yield return Make("stagger", 14, false, Stagger()); yield return Make("defeat", 10, false, Defeat()); yield return new("hidden", 1, false, new() { new Fig(W, H) });
        yield return Make("pop", 20, false, Pop(), Cut); yield return Make("gloat", 12, true, Gloat(), Cut); yield return Make("caught", 20, false, Caught()); yield return Make("drink", 20, false, Drink());
        yield return Make("idle_bare", 14, true, Idle(false)); yield return Make("walk_bare", 20, true, Walk(false)); yield return Make("recover_bare", 12, true, Recover(false));
        foreach (var c in Attacks()) yield return c;
    }
    /// <summary>Pop and gloat end here above the foot line: the bin hides the rest.</summary>
    public const int Cut = 26;

    // ---- effects: torn strokes, scraps, sparks ------------------------------------------------------------------
    static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }
    static void Put(Fig g, double x, double y, Rgba c, bool behind = false) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); if (i > 1 && i < W - 2 && j > 1 && j < Floor && (!behind || g.C.Get(i, j).A == 0)) g.C.Set(i, j, c); }
    static void Line(Fig g, Pt a, Pt b, Rgba c, bool behind = false, int thick = 1) { int n = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))) + 1; bool flat = Math.Abs(b.X - a.X) > Math.Abs(b.Y - a.Y); for (int i = 0; i <= n; i++) { Pt p = Geo.Mix(a, b, (double)i / n); for (int k = 0; k < thick; k++) Put(g, p.X + (flat ? 0 : k), p.Y + (flat ? k : 0), c, behind); } }
    static void Ball(Fig g, Pt c, double r, Rgba k, bool behind = false) { for (int y = (int)-r - 1; y <= r + 1; y++) for (int x = (int)-r - 1; x <= r + 1; x++) if (x * x + y * y <= r * r + .3) Put(g, c.X + x, c.Y + y, k, behind); }
    /// <summary>A cut torn out of the air: white edge, riot purple, a ragged back.</summary>
    static void Slash(Fig g, Pt c, double rx, double ry, double tilt, double from, double to, double w, bool behind = false, bool faint = false)
    {
        var t = new Fig(W, H); t.Smear(c, rx, ry, tilt, from, to, w, faint ? RiotHi : White, faint ? Riot : RiotHi, faint ? RiotLo : Riot, false, .3);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { var k = t.C.Get(x, y); if (k.A == 0) continue; int z = Noise((x + y) / 3, (x - y + 400) / 5); if (k == (faint ? RiotLo : Riot) && z < 80 || faint && z < 60) continue; Put(g, x, y, k, behind); }
        // shards along the outer edge
        for (int i = 0; i < (faint ? 5 : 11); i++) { double s = .3 + Noise(i, (int)Math.Abs(from) & 63) / 380.0, a = (from + (to - from) * Math.Min(1, s)) * Math.PI / 180, o = 2 + Noise(i, 5) / 26.0; Pt p = c + new Pt(Math.Cos(a) * (rx + o), Math.Sin(a) * (ry + o * .7)).Rotate(tilt), d = new Pt(-Math.Sin(a) * rx, Math.Cos(a) * ry).Rotate(tilt); d *= Math.Sign(to - from) / Math.Max(1, d.Length); Line(g, p, p + d * (3 + i % 4), i % 4 == 0 ? Toxic : i % 4 == 1 ? White : RiotHi, behind); }
    }
    static void Puffs(Fig g, double x, double half, int n, int k, double high)
    { for (int i = 0; i < n; i++) { double u = (i + .5) / n * 2 - 1, r = 3.8 - k * .7 + Noise(i, 3) / 150.0; if (r < .7) continue; Pt p = new(x + u * half * (.75 + k * .16), Floor - 2 - high * (Noise(i, 7) / 255.0) * (.4 + k * .3)); Ball(g, p, r, Dust, true); Ball(g, p - new Pt(1, 1.2), r * .5, DustHi, false); } }
    /// <summary>Bolts, tin and splinters on their way out.</summary>
    static void Scrap(Fig g, Pt c, int n, double r, double k, int seed)
    {
        for (int i = 0; i < n; i++) { double a = -172 + 164.0 * i / Math.Max(1, n - 1) + Noise(i, seed) / 20.0, d = r * (.5 + Noise(i, seed + 1) / 400.0) * (.4 + k * .3); Pt p = c + new Pt(Math.Cos(a / 57.3) * d, Math.Sin(a / 57.3) * d * .9 + k * k * 1.6); if (p.Y > Floor - 3) p = p with { Y = Floor - 3 }; Pt u = Geo.Dir(i * 47 + k * 70, 1.5 + i % 3); Rgba q = (i % 5) switch { 0 => Ash, 1 => Rust, 2 => FurC, 3 => Straw, _ => Rgba.Hex("D8763C") }; Line(g, p - u + new Pt(0, 1), p + u + new Pt(0, 1), Ink); Line(g, p - u, p + u, q, false, i % 3 == 0 ? 2 : 1); }
    }
    static void Sparks(Fig g, Pt c, int n, double r, int seed, double dir = 270, double fan = 360) { for (int i = 0; i < n; i++) { double a = dir - fan / 2 + fan * (i + Noise(i, seed) / 255.0) / n, l = r * (.35 + Noise(i, seed + 3) / 390.0); Pt p = c + Geo.Dir(a, l); Line(g, p, p + Geo.Dir(a, 1 + i % 3), i % 3 == 0 ? White : i % 3 == 1 ? Straw : Rgba.Hex("FFA83C")); } }
    /// <summary>Ripped star: long uneven rays, white heart.</summary>
    static void Rip(Fig g, Pt c, double r, int seed, Rgba col, bool behind = false)
    {
        for (int y = (int)-r * 2; y <= r * 2; y++) for (int x = (int)-r * 2; x <= r * 2; x++)
        { double d = Math.Sqrt(x * x + y * y), a = Math.Atan2(y, x) * 57.29578 + 180; int s = (int)(a / 40) % 9; double f = a % 40 / 40, spike = r * (.42 + (.35 + Noise(s, seed) / 255.0 * 1.1) * Math.Pow(1 - Math.Abs(f * 2 - 1), 2.2)); if (d > spike) continue; Put(g, c.X + x, c.Y + y, d < spike * .5 ? White : d < spike * .75 ? RiotHi : col, behind); }
    }
    static void Rush(Fig g, double x, double y0, double y1, int n, int k, double len) { for (int i = 0; i < n; i++) { double y = y0 + (y1 - y0) * i / Math.Max(1, n - 1), x1 = x - Noise(i, k) / 8.0, l = len * (.35 + Noise(i, k + 5) / 380.0); Line(g, new(Math.Max(3, x1 - l), y), new(x1, y), i % 4 == 0 ? White : i % 4 == 1 ? RiotHi : i % 4 == 2 ? Riot : RiotLo, true, i % 3 == 0 ? 2 : 1); } }
    static void Streaks(Fig g, double x, double half, double y0, double y1, int n, int k) { for (int i = 0; i < n; i++) { double px = x - half + 2 * half * i / (n - 1.0), l = 18 + Noise(i, k) / 5.0, y = y0 + (y1 - y0) * Noise(i, k + 9) / 255.0; Line(g, new(px, y), new(px, Math.Min(Floor - 2, y + l)), i % 4 == 0 ? White : i % 4 == 1 ? RiotHi : i % 4 == 2 ? FurC : Riot, true, i % 3 == 0 ? 2 : 1); } }
    static void Gleam(Fig g, Pt c, int r) { for (int i = -r; i <= r; i++) { Rgba k = Math.Abs(i) <= r / 2 ? White : Ash; Put(g, c.X + i, c.Y, k); Put(g, c.X, c.Y + i, k); if (Math.Abs(i) <= r / 3) { Put(g, c.X + i, c.Y + i, k); Put(g, c.X + i, c.Y - i, k); } } }
    /// <summary>Jagged marks of noise in front of a mouth.</summary>
    static void Yell(Fig g, Pt c, double dir, int k, int n = 3) { for (int i = 0; i < n; i++) { double a = dir + (i - (n - 1) / 2.0) * 32; Pt p = c + Geo.Dir(a, 8 + k * 3), q = p + Geo.Dir(a + 22, 4), s = q + Geo.Dir(a - 30, 4), e = s + Geo.Dir(a + 18, 4); Rgba col = i % 2 == 0 ? Straw : White; Line(g, p, q, col); Line(g, q, s, col); Line(g, s, e, col); } }
    static void Bubble(Fig g, Pt mouth, double r) { Pt c = mouth + new Pt(r * .9, -r * .15); Ball(g, c, r + 1, Ink); Ball(g, c, r, Gum); Ball(g, c + new Pt(r * .15, r * .2), r * .72, Rgba.Hex("FFA8D0")); if (r > 3) { Ball(g, c - new Pt(r * .4, r * .4), r * .22, White); } }
    static void Popped(Fig g, Pt c, double r) { for (int i = 0; i < 9; i++) { Pt u = Geo.Dir(i * 40 + 10); Line(g, c + u * r, c + u * (r + 3 + i % 3), i % 2 == 0 ? Gum : White); } }
    static void Stars(Fig g, Pt c, double t) { for (int i = 0; i < 4; i++) { double a = (t + i / 4.0) * Math.PI * 2; Pt p = c + new Pt(Math.Cos(a) * 17, Math.Sin(a) * 5); bool back = Math.Sin(a) < 0; Rgba q = i % 2 == 0 ? Straw : White; foreach (var (x, y) in new[] { (0, -2), (-1, -1), (0, -1), (1, -1), (-2, 0), (-1, 0), (0, 0), (1, 0), (2, 0), (-1, 1), (0, 1), (1, 1), (-1, 2), (1, 2) }) Put(g, p.X + x, p.Y + y, q, back); } }
    static void Item(Fig g, Stamp s, Pt at, double deg) { var (c, pv) = s.Turned(deg); int ox = (int)Math.Round(at.X - pv.X), oy = (int)Math.Round(at.Y - pv.Y); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { var q = c.Get(x, y); if (q.A > 0) Put(g, ox + x, oy + y, q); } }
    static void DropLid(Fig g, Pt c, double squash, double tilt, double turn) { var l = PunkLook.Lid(12.5, squash, tilt, turn); for (int y = 0; y < l.Height; y++) for (int x = 0; x < l.Width; x++) { var q = l.Get(x, y); if (q.A > 0) Put(g, c.X - l.Width / 2.0 + x, c.Y - l.Height / 2.0 + y, q); } }
    /// <summary>Puts a paw on a spot of his own head or body, whatever the pose.</summary>
    static PunkPose Touch(PunkPose p, Func<PunkRig, Pt> where, bool far = false) { var r = PunkRig.Measure(p); Pt t = where(r) - new Pt(CX + p.OffX, Floor + p.OffY); if (far) { p.GroundF = 1; p.GFX = t.X; p.GFY = t.Y; } else { p.GroundN = 1; p.GNX = t.X; p.GNY = t.Y; } return p; }

    // ---- standing and scuttling --------------------------------------------------------------------------------
    static void Bare(PunkPose p) { p.HasLid = false; p.Far = PunkPaw.Open; p.HFX = 13; p.HFY = 4; }
    // From foot to foot, chewing; the tail flicks when it wants to.
    static IEnumerable<PunkPose> Idle(bool lid)
    {
        for (int i = 0; i < 16; i++) { double t = i / 16.0, s = Sin(t), hop = Math.Abs(Sin(t)); int k = i;
            yield return Guard.With(p => { if (!lid) Bare(p); p.HipX += s * 2.6; p.HipY += 2 - hop * 4; p.Lean += s * 3 + 1; p.HY = hop * 1.6 - 1; p.HX = s * .8; p.HeadRot = -s * 4 + (k is 12 or 13 ? -8 : 0); p.FY = -Math.Max(0, -s) * 5; p.FR = Math.Max(0, -s) * 16; p.NY = -Math.Max(0, s) * 5; p.NR = Math.Max(0, s) * 18; p.HNX += s * 1.5; p.HNY += hop * 2 - 1; p.Blade += s * 9 - hop * 5; p.HFY += Sin(t + .15) * 2; p.LidT = s * 6; p.TailT = t; p.Wave = 16; p.Curl += Sin(t * 2 + .1) * 8; if (k is 9 or 10) p.Curl += 46; if (k is 11) p.Curl -= 20; p.Mouth = k % 4 < 2 ? PunkMouth.Chew : PunkMouth.Smirk; p.Eye = k is 5 ? PunkEye.Shut : PunkEye.Mad; }); }
    }
    static (double x, double y, double r) Step(double t) { t -= Math.Floor(t); if (t < .5) return (15 - 30 * t / .5, 0, t > .4 ? 24 : 0); double s = (t - .5) / .5; return (-15 + 30 * Ease(s), -9 * Math.Sin(Math.PI * s), 34 * (1 - s) - 12 * s); }
    static IEnumerable<PunkPose> Walk(bool lid)
    {
        for (int i = 0; i < 10; i++) { double t = i / 10.0; var a = Step(t); var b = Step(t + .5); double s = Sin(t), dip = Math.Abs(Sin(t + .12));
            yield return Stand.With(p => { if (!lid) Bare(p); p.HipX = -8; p.HipY = -18 - dip * 3; p.Lean = 46 + s * 4; p.HX = 3; p.HY = dip * 1.6 + 1; p.HeadRot = -16 + s * 4; p.NX = a.x - 8; p.NY = a.y; p.NR = a.r; p.FX = b.x - 5; p.FY = b.y; p.FR = b.r; p.HNX = -6 - s * 5; p.HNY = 13 + s * 2; p.Blade = 168 + s * 10; p.SwordBehind = true; p.HFX = 14 + s * 4; p.HFY = 7 - s * 2; p.TailA = 196; p.Curl = 30; p.Wave = 30; p.TailT = t; p.Hair = -22; p.Drag = 4; p.LidT = s * 10; p.LidS = .6; p.Mouth = i % 6 < 3 ? PunkMouth.Chew : PunkMouth.Smirk; }); }
    }
    static IEnumerable<PunkPose> Turn()
    {
        var low = Stand.With(p => { p.HipY = -18; p.Lean = 38; p.HeadRot = -8; p.NX = -10; p.FX = 8; });
        yield return Stand.With(p => { p.Flip = true; p.HipY = -20; p.Lean = 32; p.Eye = PunkEye.Side; }); yield return low.With(p => { p.Flip = true; p.Hair = 20; p.HeadRot = 10; p.Drag = -4; });
        yield return low.With(p => { p.OffY = -5; p.HipY = -20; p.NX = -4; p.FX = 3; p.NY = 1; p.FY = -3; p.LidS = .2; p.HFX = 6; p.HFY = 12; p.Blade = 80; p.Hair = 35; p.Drag = -6; p.TailA = 100; p.Curl = 40; p.HX = -5; p.HeadRot = 6; });
        yield return low.With(p => { p.Hair = -30; p.Drag = 6; p.Blade = 30; p.TailA = 200; p.Curl = 20; }); yield return Guard.With(p => { p.HipY = -20; p.Hair = 14; p.Drag = -2; p.Lean = 26; }); yield return Guard.With(p => { p.HipY = -23; p.Hair = -5; });
    }

    // ---- intro: a wreck, a sword, a bubble ------------------------------------------------------------------------------
    static PixelCanvas wreck; static readonly object gate = new();
    /// <summary>Flattened car, 118 wide, 34 high: he sits on its roof.</summary>
    static PixelCanvas Wreck() { lock (gate) { if (wreck != null) return wreck;
        var g = new Fig(126, 44); Ramp body = Ramp.Of("08080C", "2A1C2C", "4A2E46", "74506A", "A98AA0"), rust = Ramp.Of("140A08", "4A2418", "8A4224", "B5532A", "E08850"); Pt[] P(params double[] v) => Enumerable.Range(0, v.Length / 2).Select(i => new Pt(v[i * 2], v[i * 2 + 1])).ToArray();
        g.Add(Mat.Metal, Ink, t => t.Disc(new(26, 35), 7, 7).Disc(new(98, 36), 7, 6.4).Form(Leather, 1, 2)); g.Add(Mat.Metal, Ink, t => t.Disc(new(26, 35), 3, 3).Form(Tin, 1, 1));
        g.Add(Mat.Cloth, Ink, t => { t.Shape(P(30, 18, 38, 5, 60, 3, 84, 6, 96, 18)).Form(body, 1, 2, 1); t.Paint(P(37, 16, 42, 8, 58, 7, 58, 16), Coal); t.Paint(P(62, 16, 62, 7, 81, 9, 88, 16), Coal); t.Stroke(Slate, new(44, 14), new(50, 8)); t.Stroke(Slate, new(68, 8), new(74, 15)); t.Stroke(Slate, new(74, 9), new(68, 14)); });
        g.Add(Mat.Cloth, Ink, t => { t.Shape(P(4, 22, 16, 17, 40, 18, 62, 16, 98, 17, 118, 21, 122, 30, 116, 36, 106, 36, 100, 29, 92, 36, 34, 37, 28, 28, 18, 36, 6, 34)).Form(body, 1, 3, 1); t.Stroke(body.Line, new(60, 17), new(59, 36)); t.Stroke(body.Dark, new(36, 26), new(58, 24), new(90, 27)); for (int x = 40; x < 118; x++) for (int y = 18; y < 36; y++) if (t.In(x, y) && Noise(x / 3, y / 2) > 214) t.C.Set(x, y, y % 2 == 0 ? rust.Mid : rust.Light); t.Stroke(Riot, new(66, 32), new(71, 22), new(76, 33)); t.Stroke(Riot, new(65, 28), new(78, 27)); });
        g.Add(Mat.Metal, Ink, t => t.Disc(new(117, 26), 3, 3).Form(Tin, 1, 1)); g.C.Outline(Ink); return wreck = g.C; } }
    static void DrawWreck(Fig g, double x) { var c = Wreck(); for (int y = 0; y < c.Height; y++) for (int i = 0; i < c.Width; i++) { var q = c.Get(i, y); if (q.A > 0) Put(g, CX - 82 + x + i, Floor - 43 + y, q); } }
    static IEnumerable<PunkPose> Intro()
    {
        // sitting on the roof, one leg drawn up, the blade across the metal in front of him
        var sit = Stand.With(p => { p.OffY = 0; p.HipX = -26; p.HipY = -46; p.Lean = 24; p.HeadRot = 10; p.HY = 1; p.NX = -3; p.NY = -30; p.NR = 0; p.FX = -6; p.FY = -36; p.FX = -10; p.HNX = 14; p.HNY = 12; p.Blade = 14; p.HFX = 6; p.HFY = 14; p.LidS = .5; p.Far = PunkPaw.Fist; p.TailA = 165; p.Curl = -40; p.Wave = 24; p.Mouth = PunkMouth.Chew; p.Eye = PunkEye.Shut; });
        var look = sit.With(p => { p.HeadRot = -8; p.Lean = 14; p.Eye = PunkEye.Side; p.Mouth = PunkMouth.Smirk; }); var blow = look.With(p => { p.Eye = PunkEye.Shut; p.Mouth = PunkMouth.Oh; p.HeadRot = -4; }); var pop = blow.With(p => { p.Eye = PunkEye.Wide; p.Mouth = PunkMouth.Smirk; p.HeadRot = -20; p.Lean = 4; p.HX = -2; });
        var grin = look.With(p => { p.Eye = PunkEye.Mad; p.Mouth = PunkMouth.Grin; p.HeadRot = 6; p.Lean = 28; }); var tuck = sit.With(p => { p.HipX = -22; p.HipY = -44; p.Lean = 48; p.HeadRot = -10; p.NX = -28; p.NY = -34; p.FX = -14; p.FY = -34; p.HNX = -10; p.HNY = 8; p.Blade = 190; p.HFX = -4; p.HFY = 10; p.Eye = PunkEye.Mad; p.Mouth = PunkMouth.Teeth; });
        var air = Stand.With(p => { p.OffY = -44; p.HipX = -2; p.HipY = -24; p.Lean = 6; p.HeadRot = 8; p.NX = -10; p.NY = -10; p.NR = 40; p.FX = 10; p.FY = -14; p.FR = -10; p.HNX = -8; p.HNY = -14; p.EN = -1; p.Blade = 300; p.HFX = 16; p.HFY = -10; p.Mouth = PunkMouth.Shout; p.Lift = 5; p.TailA = 230; p.Curl = 40; });
        var land = Stand.With(p => { p.HipX = -2; p.HipY = -14; p.Lean = 44; p.HeadRot = -12; p.NX = -16; p.FX = 16; p.HNX = 8; p.HNY = 16; p.Blade = -4; p.HFX = 14; p.HFY = 8; p.Mouth = PunkMouth.Teeth; });
        return Act(40, new[] { (0, sit), (13, sit), (15, look), (18, look), (19, blow), (25, blow.With(p => p.HeadRot = -10)), (26, pop), (27, pop), (29, grin), (31, grin), (32, tuck), (33, tuck.With(p => p.HipY = -41)), (34, air), (35, air.With(p => { p.OffY = -26; p.HipX = 0; })), (36, land), (37, land.With(p => p.HipY = -12)), (39, Guard) },
            (i, g, r) =>
            {
                if (i < 13 && i % 4 is 1 or 2) Sparks(g, r.HaN + new Pt(20, 6), 7, 13, i, 300, 130);
                if (i is >= 19 and <= 25) Bubble(g, r.HP(40, 26), 1.5 + (i - 19) * 1.5); if (i == 26) { Popped(g, r.HP(40, 26) + new Pt(9, 0), 7); } if (i is 27 or 28) { Line(g, r.HP(38, 23), r.HP(44, 27), Gum, false, 2); Line(g, r.HP(33, 21), r.HP(39, 25), Gum, false, 2); }
                if (i is 29 or 30) Gleam(g, r.Tip - new Pt(4, 1), 7 - (i - 29) * 3); if (i is 36 or 37 or 38) { Puffs(g, CX, 26, 8, i - 36, 6); Scrap(g, new(CX, Floor - 3), 7, 26, i - 35, 3); }
            },
            (i, p) => { if (i < 13) { double s = Math.Abs(i % 4 - 2) / 2.0; p.HNX += 5 - s * 10; p.HNY += s * -2; p.Blade += s * -4; p.HeadRot += s * 3; p.Mouth = i % 4 < 2 ? PunkMouth.Chew : PunkMouth.Smirk; } }, (i, g, r) => DrawWreck(g, i < 34 ? i == 33 ? -1 : 0 : -(i - 33) * 34));
    }

    // ---- a new act begins --------------------------------------------------------------------------------------
    static IEnumerable<PunkPose> Phase()
    {
        var low = Stand.With(p => { p.HipY = -14; p.Lean = 50; p.HeadRot = 10; p.HY = 3; p.HNX = -4; p.HNY = 16; p.Blade = 60; p.HFX = 4; p.HFY = 16; p.Eye = PunkEye.Shut; p.Mouth = PunkMouth.Teeth; });
        var high = Stand.With(p => { p.HipX = -1; p.HipY = -28; p.Lean = -8; p.HeadRot = -22; p.HX = -1; p.NX = -15; p.FX = 15; p.HNX = -12; p.HNY = -17; p.EN = -1; p.Blade = 250; p.HFX = 15; p.HFY = -36; p.EF = 1; p.Reach = 1.3; p.ReachF = 1.8; p.LidS = .95; p.Mouth = PunkMouth.Shout; p.TailA = 205; p.Curl = 90; });
        return Act(24, new[] { (0, Guard), (3, low), (4, low.With(p => p.HipY = -12)), (5, high.With(p => { p.OffY = -7; p.NY = p.FY = 0; })), (6, high.With(p => p.OffY = -4)), (7, high), (17, high), (20, Stand.With(p => { p.HipY = -20; p.Lean = 34; p.Mouth = PunkMouth.Grin; })), (23, Guard) },
            (i, g, r) => { if (i is >= 6 and <= 17) { Yell(g, r.HP(44, 28), -24, (i - 6) % 3, 4); } if (i is 5 or 6 or 7) { Puffs(g, CX, 30, 8, i - 5, 5); } if (i is 6 or 7 or 8) Gleam(g, r.Tip, 8 - (i - 6) * 2); },
            (i, p) => { if (i is > 6 and < 18) { double b = Math.Abs(Sin((i - 6) / 6.0)); p.HipY += (1 - b) * 5 - 1; p.HNY += (1 - b) * 4; p.HFY += (1 - b) * 3; p.HeadRot += b * 6; p.Blade += b * 16; p.LidT = b * 14; } });
    }

    // ---- open to be hit ----------------------------------------------------------------------------------------------
    // Hands on his knees, tongue out, everything he owns lying on the floor.
    static IEnumerable<PunkPose> Recover(bool lid)
    {
        for (int i = 0; i < 14; i++)
        {
            double t = i / 14.0, b = Sin(t * 2 - .1); int k = i;
            var p = Stand.With(q => { q.HipX = -14; q.HipY = -24 + b * 1.2; q.Lean = 58 - b * 7; q.HX = 4; q.HY = 3 - b * 3.4; q.HeadRot = 14 - b * 9; q.NX = -13; q.FX = 2; q.KneeN = q.KneeF = -1; q.HasSword = q.HasLid = false; q.TailA = 122; q.Curl = 44; q.Wave = 3; q.TailT = t; q.Eye = b > .3 ? PunkEye.Shut : PunkEye.Tired; q.Mouth = PunkMouth.Tongue; q.Flop = .34 - b * .06; q.EN = q.EF = 1; q.Stretch = 1 + b * .05; });
            var m = PunkRig.Measure(p); Pt O = new(CX, Floor); p.GroundN = p.GroundF = 1; p.GNX = -5; p.GNY = -14; p.GFX = 8; p.GFY = -14; p.EN = p.EF = 1;
            p.Before = (g, r) => { g.Stamp(Katana, new(CX - 47, Floor - 31), 94, Mat.Metal, Ink); if (lid) DropLid(g, new(CX - 64, Floor - 14), .62, -14, 20); };
            p.After = (g, r) =>
            {
                int u = k % 7; if (u is >= 3 and <= 6) { Pt d = r.HP(44, 34) + new Pt((u - 3) * 4, (u - 3) * 1.5); Ball(g, d, 3 - (u - 3) * .6, DustHi); Ball(g, d + new Pt(5, -2), 2 - (u - 3) * .4, Dust); }
                Rgba sweat = Rgba.Hex("9CE0FF"); for (int s = 0; s < 2; s++) { int v = (k + s * 6) % 12; if (v > 7) continue; Pt q = r.HP(12 + s * 12, 6) + new Pt(-v * 1.6 + s * v * 2.4, -5 + v * v * .5 - v * 2); Ball(g, q, 1.2, sweat); Put(g, q.X, q.Y - 2, sweat); Put(g, q.X - 1, q.Y - 1, White); }
                if (k is 5 or 6 or 7 or 8 or 9) { Pt q = r.HP(38, 42) + new Pt(0, (k - 5) * 5); if (q.Y < Floor - 1) { Put(g, q.X, q.Y, sweat); Put(g, q.X, q.Y + 1, sweat); } }
            }; yield return p;
        }
    }
    static IEnumerable<PunkPose> Stagger()
    {
        var hit = Stand.With(p => { p.HipX = -10; p.HipY = -24; p.Lean = -22; p.HeadRot = -22; p.HX = -3; p.NX = -14; p.FX = 13; p.FY = -9; p.FR = -30; p.HNX = -18; p.HNY = -6; p.EN = -1; p.Blade = 200; p.HFX = 17; p.HFY = -10; p.Eye = PunkEye.Wide; p.Mouth = PunkMouth.Shout; p.Flop = .1; p.TailA = 150; p.Curl = -30; });
        var fwd = hit.With(p => { p.HipX = 0; p.HipY = -20; p.Lean = 34; p.HeadRot = 18; p.HX = 3; p.HY = 2; p.NX = -18; p.NY = -5; p.FX = 10; p.FY = 0; p.FR = 0; p.HNX = 2; p.HNY = 19; p.Blade = 84; p.HFX = 8; p.HFY = 17; p.Eye = PunkEye.Dizzy; p.Mouth = PunkMouth.Tongue; p.Flop = .95; p.TailA = 170; p.Curl = 60; });
        var back = fwd.With(p => { p.HipX = -8; p.HipY = -22; p.Lean = -4; p.HeadRot = -12; p.HX = -2; p.NY = 0; p.FY = -5; p.HNX = -9; p.HNY = 17; p.Blade = 110; p.HFX = 13; p.HFY = 10; p.Flop = .75; }); var side = fwd.With(p => { p.HipX = -3; p.HipY = -19; p.Lean = 24; p.NY = 0; p.Flop = .9; });
        return Act(16, new[] { (0, hit), (1, hit.With(p => { p.HipX = -13; p.Lean = -28; })), (4, fwd), (5, fwd), (8, back), (9, back), (12, side), (15, side.With(p => { p.HipY = -20; p.Lean = 20; p.Flop = .85; })) },
            (i, g, r) => { if (i < 2) Rip(g, r.HP(40, 16), 9 - i * 3, 3, Riot); if (i >= 3) Stars(g, r.HP(20, 2) - new Pt(0, 7), i / 9.0); if (i is 4 or 5) Puffs(g, CX - 12, 10, 3, i - 4, 3); }, (i, p) => { if (i > 3) p.HeadRot += Sin(i / 6.0) * 8; });
    }
    // Flat on his back, one last bubble, then the handle of the knife.
    static IEnumerable<PunkPose> Defeat()
    {
        var reel = Stand.With(p => { p.HipX = -6; p.HipY = -28; p.Lean = -26; p.HeadRot = -24; p.OffY = -6; p.NX = -4; p.NY = -8; p.NR = -20; p.FX = 16; p.FY = -16; p.FR = -40; p.HNX = -14; p.HNY = -14; p.EN = -1; p.Blade = 240; p.HFX = 16; p.HFY = -12; p.Eye = PunkEye.Wide; p.Mouth = PunkMouth.Shout; p.TailA = 130; p.Curl = 20; p.HasSword = true; });
        var flat = Stand.With(p => { p.HasSword = p.HasLid = false; p.HipX = 4; p.HipY = -7; p.Lean = -86; p.HeadRot = -48; p.HX = -3; p.HY = -7; p.NX = 27; p.NY = -1; p.NR = -70; p.FX = 32; p.FY = -2; p.FR = -62; p.HNX = -14; p.HNY = 10; p.EN = 1; p.Near = PunkPaw.Open; p.Far = PunkPaw.Open; p.HFX = -14; p.HFY = -10; p.GroundN = 1; p.GNX = -8; p.GNY = -2; p.GroundF = 1; p.GFX = -30; p.GFY = -3; p.EF = -1; p.TailA = 100; p.Curl = -60; p.Wave = 4; p.Eye = PunkEye.Dizzy; p.Mouth = PunkMouth.Tongue; p.Flop = .1; p.KneeN = p.KneeF = -1; });
        var slam = flat.With(p => { p.HipY = -9; p.NY = -22; p.FY = -28; p.NX = 20; p.FX = 26; p.Eye = PunkEye.Wide; p.Mouth = PunkMouth.Shout; p.GNY = -14; p.GFY = -16; }); var chew = flat.With(p => { p.Eye = PunkEye.Shut; p.Mouth = PunkMouth.Oh; }); var open = chew.With(p => { p.Eye = PunkEye.Tired; p.Mouth = PunkMouth.Smirk; });
        var seat = Stand.With(p => { p.HasSword = p.HasLid = false; p.HipX = -6; p.HipY = -8; p.Lean = 4; p.HeadRot = 4; p.HX = 1; p.NX = 16; p.NY = -1; p.NR = -40; p.FX = 22; p.FY = -1; p.FR = -30; p.GroundF = 1; p.GFX = -18; p.GFY = -2; p.EF = 1; p.HNX = 6; p.HNY = 12; p.Far = PunkPaw.Open; p.TailA = 178; p.Curl = 10; p.Wave = 6; p.Eye = PunkEye.Side; p.Mouth = PunkMouth.Smirk; }); var give = seat.With(p => { p.Lean = 14; p.HNX = 20; p.HNY = -1; p.HeadRot = -4; p.Eye = PunkEye.Mad; p.Curl = 50; });
        return Act(42, new[] { (0, reel), (2, reel.With(p => { p.OffY = -10; p.Lean = -46; p.HipX = -4; })), (4, slam), (5, slam.With(p => { p.HipY = -12; p.NY = -26; p.FY = -30; })), (7, flat), (12, flat), (13, chew), (21, chew), (22, open), (26, open), (30, seat.With(p => p.Lean = 16)), (32, seat), (35, give), (41, give) },
            (i, g, r) =>
            {
                if (i is >= 3 and <= 6) Item(g, Katana, new(CX - 52, 40 + (i - 3) * (i - 3) * 9), i * 75 % 360); if (i > 6) Item(g, Katana, new(CX - 52, Floor - 5), 176); if (i >= 3) { int k = Math.Min(i, 9) - 3; DropLid(g, new(CX + 52 + k * 2, Math.Min(Floor - (i > 9 ? 7 : 12), 70 + k * k * 5)), i > 9 ? .3 : .7, i > 9 ? 90 : 0, Math.Min(i, 9) * 40); }
                if (i is 4 or 5 or 6) { Puffs(g, CX - 8, 40, 10, i - 4, 8); Scrap(g, new(CX - 6, Floor - 3), 8, 34, i - 3, 8); } if (i is >= 7 and < 13) Stars(g, r.HP(26, 6), i / 8.0);
                if (i is >= 14 and <= 20) { double b = 1.5 + (i - 14) * 1.35; Pt m = r.HP(40, 27); Bubble(g, m + new Pt(-b * .9, -b * 1.1), b); } if (i == 21) Popped(g, r.HP(40, 27) - new Pt(0, 10), 8); if (i is >= 22 and <= 25) { Pt m = r.HP(42, 20); Line(g, m + new Pt(-4, 0), m + new Pt(3, 2), Gum, false, 2); }
                if (i >= 34) { Pt h = r.HaN + new Pt(5, 0); Item(g, Switch, h + new Pt(11, -1), 180); if (i is 35 or 36 or 37) Gleam(g, h + new Pt(12, -2), 7 - (i - 35) * 2); }
            }, (i, p) => { if (i is >= 7 and < 28) { p.TailT = 0; p.HY += Sin(i / 8.0) * .8; } if (i >= 34) p.Mouth = i % 4 < 2 ? PunkMouth.Chew : PunkMouth.Smirk; });
    }

    // ---- in the bin ----------------------------------------------------------------------------------------------------
    static readonly PunkPose Waist = Stand.With(p => { p.HipX = -4; p.HipY = -27; p.Lean = 8; p.TailLen = .001; p.HasLid = true; });
    static IEnumerable<PunkPose> Pop()
    {
        var under = Waist.With(p => { p.OffY = 36; p.Lean = 30; p.HNX = 2; p.HNY = -14; p.Blade = 280; p.HFX = 8; p.HFY = -8; p.Mouth = PunkMouth.Teeth; });
        var burst = Waist.With(p => { p.OffY = -6; p.HipX = -4; p.Lean = -4; p.HeadRot = -14; p.Stretch = 1.15; p.HNX = -4; p.HNY = -21; p.EN = -1; p.Reach = 1.1; p.Blade = 262; p.HFX = 18; p.HFY = -13; p.Mouth = PunkMouth.Shout; });
        var a = Waist.With(p => { p.Lean = 14; p.HeadRot = -8; p.HNX = 20; p.HNY = -2; p.Reach = 1.1; p.Blade = -6; p.HFX = -2; p.HFY = 11; p.Mouth = PunkMouth.Shout; });
        return Act(9, new[] { (0, under.With(p => p.OffY = 14)), (1, burst), (2, burst.With(p => { p.OffY = -2; p.HNX = 10; p.HNY = -17; p.Blade = 310; })), (3, a), (4, a.With(p => { p.HNX = 8; p.HNY = 4; p.Blade = 150; p.HFX = 16; p.HFY = 0; })), (5, a.With(p => { p.HNX = -12; p.HNY = -8; p.EN = -1; p.Blade = 214; p.Lean = 2; })), (6, a.With(p => { p.HNX = 12; p.HNY = -16; p.Blade = 300; })), (7, a), (8, Waist.With(p => { p.Lean = 18; p.HNX = 16; p.HNY = 4; p.Blade = -16; p.Mouth = PunkMouth.Grin; })) },
            (i, g, r) => { Pt c = new(CX + 2, 84); if (i is 1 or 2) { Scrap(g, new(CX, 106), 14, 50, i, 5); } if (i == 2) Slash(g, c, 56, 40, 0, 225, 320, 15); if (i == 3) Slash(g, c, 60, 30, 0, 250, 366, 18); if (i == 4) Slash(g, c, 60, 24, 0, 10, 160, 16); if (i == 5) Slash(g, c, 60, 26, 0, 100, 230, 14, true); if (i == 6) Slash(g, c, 60, 34, 0, 190, 310, 16, true); if (i == 7) Slash(g, c, 62, 30, 0, 260, 364, 15); if (i == 8) Slash(g, c, 62, 30, 0, 330, 372, 8, false, true); });
    }
    static IEnumerable<PunkPose> Gloat()
    {
        for (int i = 0; i < 12; i++)
        {
            double t = i / 12.0, h = Math.Abs(Sin(t * 1.5)), s = Sin(t); int k = i; bool pull = i < 8;
            var p = Waist.With(q => { q.Sling = true; q.HipY += h * -2; q.Lean = 10 + s * 5; q.HeadRot = -10 + s * 9 - h * 4; q.HY = -h * 2; q.Eye = pull ? PunkEye.Pull : PunkEye.Laugh; q.Mouth = pull ? PunkMouth.Tongue : PunkMouth.Shout; q.HasLid = false; q.Far = PunkPaw.Open; q.HFX = 27 + s * 4; q.HFY = -22 - h * 4; q.ReachF = 1.6; q.EF = 1; q.LidT = s * 16; q.LidS = .85; q.Near = pull ? PunkPaw.Point : PunkPaw.Open; q.HNX = 14; q.HNY = -4 + h * 3; });
            if (pull) Touch(p, r => r.HP(24, 27)); p.After = (g, r) => { if (!pull) Yell(g, r.HP(44, 28), -20, k % 3); }; yield return p;
        }
    }
    static IEnumerable<PunkPose> Caught()
    {
        for (int i = 0; i < 12; i++)
        {
            double u = i / 11.0, up = -30 - 34 * Math.Sin(Math.PI * Math.Min(1, u * 1.05)) + 20 * u; int k = i;
            var p = Stand.With(q => { q.OffY = up; q.HipX = 0; q.HipY = -14; q.Lean = 0; q.Spin = -30 - 330 * Ease(u); double f = Sin(k / 4.0), c = Sin(k / 4.0 + .25); q.NX = -14 - f * 7; q.NY = 6 - c * 6; q.NR = 50 * f; q.FX = 14 + c * 7; q.FY = 5 + f * 7; q.FR = -50 * c; q.HNX = -17 + 6 * c; q.HNY = -8 + 12 * f; q.EN = -1; q.HFX = 18; q.HFY = -6 + 12 * c; q.Near = PunkPaw.Open; q.Far = PunkPaw.Open; q.HasSword = false; q.HasLid = false; q.Eye = k < 4 ? PunkEye.Wide : PunkEye.Dizzy; q.Mouth = k < 8 ? PunkMouth.Shout : PunkMouth.Tongue; q.TailA = 170 + f * 40; q.Curl = 120 * c; q.TailT = k / 4.0; q.Hair = -20 * f; q.HeadRot = 14 * c; });
            p.After = (g, r) => { if (k < 3) Rip(g, r.Hip + new Pt(16, 6), 15 - k * 5, 4, Riot); if (k < 7) Scrap(g, new(CX, Floor - 34), 9, 46, k * .7 + .5, 6); double a = k * 0.55; Item(g, Katana, new Pt(CX - 44 - k * 1.5, 74 - Math.Sin(Math.PI * u) * 34 + u * 26), k * 55 % 360); DropLid(g, new Pt(CX + 46 + k * 1.6, 70 - Math.Sin(Math.PI * u) * 32 + u * 24), .25 + .7 * Math.Abs(Sin(k / 7.0)), k * 25, k * 30); }; yield return p;
        }
    }
    // Steals the drink too: head back, three gulps, a belch.
    static IEnumerable<PunkPose> Drink()
    {
        var show = Stand.With(p => { p.Sling = true; p.HNX = 15; p.HNY = -8; p.HeadRot = -4; p.Mouth = PunkMouth.Grin; p.Lean = 12; p.HipY = -26; }); var gulp = Stand.With(p => { p.Sling = true; p.HipX = -2; p.HipY = -25; p.Lean = -14; p.HeadRot = -44; p.HX = -1; p.NX = -13; p.FX = 12; p.HNX = 12; p.HNY = -16; p.EN = 1; p.Eye = PunkEye.Shut; p.Mouth = PunkMouth.Oh; p.HFX = 2; p.HFY = 17; });
        var ahh = Stand.With(p => { p.Sling = true; p.HipY = -20; p.Lean = 26; p.HeadRot = 2; p.HNX = 6; p.HNY = 16; p.Mouth = PunkMouth.Shout; p.Eye = PunkEye.Laugh; });
        return Act(16, new[] { (0, show), (2, show.With(p => p.HNY = -12)), (4, gulp), (10, gulp), (12, ahh), (13, ahh), (15, Stand.With(p => { p.Sling = true; p.Mouth = PunkMouth.Grin; })) },
            (i, g, r) => { if (i <= 3) { Item(g, Flask, r.HaN + new Pt(2, -9), -8); if (i is 1 or 2) Gleam(g, r.HaN + new Pt(5, -12), 5); } else if (i <= 10) { Pt m = r.HP(43, 25); Item(g, Flask, m, 172 + (i % 2) * 8); foreach (int k in new[] { 0, 1 }) Put(g, m.X + 1 + k * 2, m.Y + 3 + (i * 3 + k * 4) % 9, Toxic); } else if (i <= 12) { Item(g, Flask, r.HaN + new Pt(-14 - (i - 10) * 8, -10 - (i - 10) * 4), i * 70); } if (i is 12 or 13) Yell(g, r.HP(44, 28), -16, i - 12); },
            (i, p) => { if (i is >= 4 and <= 10) { p.HeadRot -= i % 2 * 5; p.HY += i % 2 * 1.5; p.HipY += i % 2; } });
    }
}
