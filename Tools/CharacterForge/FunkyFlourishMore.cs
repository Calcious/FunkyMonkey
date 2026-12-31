using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>The flourishes of the katanas won from bosses. Each has its own rhythm and its own way to bring the blade to the shoulder.</summary>
public static partial class FunkyClips
{
    const double Keeps = FunkyKatanas.Keeps;
    static Rgba C(string h) => Rgba.Hex(h);
    /// <summary>Drawn only where nothing is yet, so it lies behind him, and never into the floor.</summary>
    static void Behind(Fig g, Pt a, Pt b, Rgba c) { var was = (Rgba[])g.C.Px.Clone(); g.C.Line(a, b, c); for (int i = 0; i < was.Length; i++) if (was[i].A > 0 || i / g.C.Width >= G) g.C.Px[i] = was[i]; }
    static void Dot(Fig g, Pt q, Rgba c) { int x = (int)Math.Round(q.X), y = (int)Math.Round(q.Y); if (y < G && g.C.Inside(x, y) && g.C.Get(x, y).A == 0) g.C.Set(x, y, c); }
    static void Twinkle(Fig g, int seed, int n, double x, double up, double w, double h, params Rgba[] c)
    {
        var r = new Random(seed);
        for (int i = 0; i < n; i++)
        {
            Pt q = At(x + (r.NextDouble() - .5) * w, up + (r.NextDouble() - .5) * h); if (q.X < 4 || q.X > 187 || q.Y < 4 || q.Y > G - 4) continue;
            int size = i % 3 == 0 ? 2 : 1; for (int d = -size; d <= size; d++) { Dot(g, q + new Pt(d, 0), c[i % c.Length]); Dot(g, q + new Pt(0, d), c[i % c.Length]); }
        }
    }
    /// <summary>BladeTrace that stops at the floor.</summary>
    static void Swept(Fig g, FunkyRig r, double grown, double sweep, double thick, Rgba a, Rgba b, Rgba c) { BladeTrace(g, r, grown, sweep, thick, a, b, c); g.ClearBelow(G); }
    /// <summary>Where the game shows the point of the blade.</summary>
    static Pt PointNow(FunkyRig r, double grown) => FunkyKatanas.PointOf(new Held(r.Handle, Ang(r.Handle, r.Tip), 1, false, 0), grown);
    /// <summary>The place on his shoulder that the blade knocks on.</summary>
    static Pt Pad(FunkyRig r) => r.ShN + new Pt(-9, -5);

    /// <summary>Hellforged: too heavy to be elegant. It lands in the floor, he straps it on and plays two chords, and then it nearly takes his shoulder off.</summary>
    static List<Shot> Riff()
    {
        var o = new List<Shot>(); Rgba or = C("FF8A2A"), ye = C("FFD34A"), re = C("C22A1A");
        void Fire(Fig g, int seed, double x, double w, int h)
        {
            var q = new Random(seed); var was = (Rgba[])g.C.Px.Clone();
            for (int i = 0; i < 7; i++)
            {
                double X = x + (i - 3) * w / 7, H = h * (.5 + q.NextDouble() * .5) * (1 - Math.Abs(i - 3) / 5.0), lean = (q.NextDouble() - .5) * 6;
                for (double u = 1; u < H; u++)
                {
                    double t = u / H, half = 3.4 * (1 - t) * (.75 + .25 * Math.Sin(u * .9 + seed)); Pt m = At(X + lean * t * t, u);
                    g.C.Line(m - new Pt(half, 0), m + new Pt(half, 0), re); if (half > 1 && t < .75) g.C.Line(m - new Pt(half - 1, 0), m + new Pt(half - 1, 0), or); if (half > 2 && t < .45) g.C.Line(m - new Pt(half - 2, 0), m + new Pt(half - 2, 0), ye);
                }
            }
            for (int i = 0; i < was.Length; i++) if (was[i].A > 0 || i / g.C.Width >= G) g.C.Px[i] = was[i];
        }
        Put(o, Stand.With(p => { p.Pull = 9; p.HipY = -22; p.Lean = 26; p.NX = -16; p.FX = 13; p.HeadRot = 6; p.Face = FunkyFace.Fierce; }), 10);
        Put(o, Out(p => { p.HipX = -10; p.HipY = -25; p.Lean = -14; p.NX = -18; p.FX = 12; p.TwoHands = true; p.HNX = 14; p.HNY = -10; p.Sword = -112; p.SwordFront = false; p.HeadRot = 4; p.Face = FunkyFace.Fierce; }), 5, Keeps + .7);
        var thud = Out(p => { p.HipX = -2; p.HipY = -18; p.Lean = 38; p.NX = -20; p.NR = 14; p.FX = 15; p.TwoHands = true; p.HNX = 20; p.HNY = 7; p.Sword = 24; p.HeadRot = 14; p.Hat = -10; p.HatY = 4; p.Lift = 8; p.Face = FunkyFace.Fierce; p.Tail = 200; });
        Put(o, thud, 5, 1, (g, r) => { Swept(g, r, 1, 84, 12, ye, or, re); Fire(g, 1, 68, 34, 24); }); Put(o, thud.With(p => { p.HipY = -16; p.HatY = 0; p.Hat = 0; p.Lift = 0; }), 10, 1, (g, r) => { Fire(g, 2, 68, 42, 15); Twinkle(g, 3, 9, 66, 26, 60, 36, or, ye); });
        // the sword across him like a guitar
        var play = Ready.With(p => { p.Held = Grip.Body; p.GX = -3; p.GY = -3; p.Sword = -28; p.HFX = 19; p.EF = 1; p.HipX = -7; p.HipY = -25; p.Lean = -14; p.NX = -17; p.FX = 13; p.HNX = 2; p.HNY = -24; p.EN = -1; p.HeadRot = -10; p.Saya = 50; p.Tail = 150; p.Bend = 30; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        var bang = play.With(p => { p.HipY = -20; p.Lean = 16; p.HNX = 13; p.HNY = 17; p.EN = 1; p.HeadRot = 32; p.Hat = 10; p.HatY = 2; p.Sword = -18; p.Face = FunkyFace.Cackle; });
        void Chord(int seed, bool big)
        {
            Put(o, play.With(p => p.HatY = big ? 5 : 2), 5);
            Put(o, bang, 5, 0, (g, r) => { for (int i = 0; i < 5; i++) { Pt d = Dir(-70 + i * 28 + seed * 5); Behind(g, r.HaN + d * 12, r.HaN + d * (big ? 34 : 24), i % 2 == 0 ? ye : or); } Fire(g, seed, 40, 34, big ? 34 : 16); Fire(g, seed + 1, -40, 34, big ? 34 : 16); });
            Put(o, bang.With(p => { p.HipY += 1.5; p.HeadRot = 26; }), 5, 0, (g, r) => { Fire(g, seed + 5, 40, 34, big ? 22 : 9); Fire(g, seed + 6, -40, 34, big ? 22 : 9); });
        }
        Chord(4, false); Chord(11, true);
        Put(o, play.With(p => { p.HeadRot = -16; p.HNX = 6; p.HNY = -23; p.Face = FunkyFace.Cackle; p.Lean = -22; }), 10, 0, (g, r) => { Fire(g, 21, 40, 26, 9); Fire(g, 22, -40, 26, 9); Twinkle(g, 9, 12, 0, 74, 120, 60, or, ye); });
        // a heave from below, and the weight of it folds his knees
        Put(o, Out(p => { p.HipX = -2; p.HipY = -20; p.Lean = 28; p.NX = -14; p.FX = 13; p.TwoHands = true; p.HNX = 20; p.HNY = 8; p.Sword = 10; p.HeadRot = 6; p.Face = FunkyFace.Fierce; }), 5, .6);
        Put(o, Hoist(17, -4, 286, p => { p.HipY = -31; p.Lean = -10; p.HFX = 14; p.HFY = -4; p.EF = 1; p.Face = FunkyFace.Fierce; }), 5, Carried);
        Put(o, Landed.With(p => { p.HipY = -18; p.HipX -= 2; p.Lean = 6; p.HeadRot = 12; p.HatY = 8; p.Hat = -10; p.Lift = 7; p.HFX = 16; p.HFY = 6; p.EF = 1; p.Sword += 2; p.Face = FunkyFace.Hurt; }), 10, Carried, (g, r) => { Fire(g, 31, 22, 30, 12); Fire(g, 32, -28, 30, 12); Pt s = Pad(r); for (int i = 0; i < 5; i++) { Pt d = Dir(150 + i * 32); Behind(g, s + d * 5, s + d * (9 + i % 2 * 4), i % 2 == 0 ? ye : or); } });
        Put(o, GuardSmirk.With(p => { p.HipY += 3; p.HeadRot = -2; p.HatY = 1; }), 5, Carried); return o;
    }

    /// <summary>Laser Edge: three exact practice cuts, no in-betweens. The lines stay in the air and close to a triangle. The blade is on his shoulder without having been on the way.</summary>
    static List<Shot> Kata()
    {
        var o = new List<Shot>(); Rgba cy = C("5CF2FF"), mg = C("FF4FD8"), bl = C("2B6BFF"); Pt a = At(24, 26), b = At(84, 26), c = At(54, 100);
        void Beam(Fig g, Pt p, Pt q, double glow) { Pt n = Dir(Ang(p, q) + 90, 1); if (glow > .5) { Behind(g, p - n, q - n, mg); Behind(g, p + n, q + n, bl); } Behind(g, p, q, glow > .8 ? White : cy); }
        void Lines(Fig g, int n, double last) { if (n > 0) Beam(g, a, b, n == 1 ? last : .3); if (n > 1) Beam(g, b, c, n == 2 ? last : .3); if (n > 2) Beam(g, c, a, last); }
        var s = Out(p => { p.HFX = -13; p.HFY = 9; p.EF = 1; p.HeadRot = -4; p.Face = FunkyFace.Fierce; });
        Put(o, Stand.With(p => { p.Pull = 9; p.HipY = -24; p.HeadRot = 0; }), 10);
        var one = s.With(p => { p.HipX = 1; p.HipY = -20; p.Lean = 26; p.NX = -22; p.NR = 20; p.FX = 18; p.HNX = 22; p.HNY = 11; p.Sword = 2; p.Drag = 6; }); Put(o, one, 5, 1, (g, r) => Lines(g, 1, 1)); Put(o, one.With(p => p.Drag = 1), 10, 1, (g, r) => Lines(g, 1, .6));
        var two = s.With(p => { p.HipX = -2; p.HipY = -30; p.Lean = 4; p.NX = -10; p.FX = 11; p.TwoHands = true; p.HNX = 18; p.HNY = -14; p.Sword = -64; p.Drag = 2; p.Lift = -5; }); Put(o, two, 5, 1, (g, r) => Lines(g, 2, 1)); Put(o, two.With(p => p.Lift = 0), 10, 1, (g, r) => Lines(g, 2, .6));
        var three = s.With(p => { p.HipX = -9; p.HipY = -21; p.Lean = 12; p.NX = -21; p.FX = 13; p.HNX = 21; p.HNY = 12; p.Sword = 26; p.HFX = -11; p.HFY = -8; p.EF = -1; p.Drag = -3; p.HeadRot = 2; }); Put(o, three, 5, .8, (g, r) => Lines(g, 3, 1)); Put(o, three, 10, .8, (g, r) => Lines(g, 3, .7));
        // eyes away; behind him the triangle lights up and is gone
        var still = Out(p => { p.HipX = -6; p.HipY = -31; p.Lean = 0; p.NX = -8; p.FX = 5; p.HNX = -14; p.HNY = 13; p.Sword = 158; p.HFX = 15; p.HFY = -5; p.EF = 1; p.HeadRot = 4; p.Face = FunkyFace.Sly; });
        Put(o, still, 10, 1, (g, r) => Lines(g, 3, .6));
        Pt[] ends = { a, b, c }; void Shards(Fig g, double far) { for (int i = 0; i < 12; i++) { double t = (i + .3) / 12; for (int e = 0; e < 3; e++) { Pt p = ends[e], q = ends[(e + 1) % 3], m = Mix(p, q, t), z = At(54, 50), w = m + (m - z) * far; Behind(g, w, w + Dir(Ang(p, q), far > .2 ? 1 : 2), i % 2 == 0 ? cy : mg); } } }
        var rest = Guard.With(p => { p.HeadRot = 2; p.Face = FunkyFace.Sly; });
        Put(o, rest, 5, Carried, (g, r) => { Lines(g, 3, 1); foreach (var q in ends) g.Glint(q, 5, White, mg); Pt u = Pad(r); Behind(g, u, u + new Pt(-14, 0), White); Behind(g, u + new Pt(0, 1), u + new Pt(-9, 1), cy); });
        Put(o, rest, 5, Carried, (g, r) => Shards(g, .12)); Put(o, rest, 10, Carried, (g, r) => Shards(g, .34)); return o;
    }

    /// <summary>Rusted Hymn: no interest at all, the point drags over the floor, the head hangs. Then one raw outburst out of nowhere, and he is slumped again as if nothing had been.</summary>
    static List<Shot> Outburst()
    {
        var o = new List<Shot>(); Rgba ru = C("E08A44"), dk = C("8A4E2A"), pa = C("F0DFB6"), hot = C("FFD070"), noise = C("D8E0C0");
        // rust that sinks to the floor, always the same grains
        void Sink(Fig g, double x, double up, double age, int n, double wide) { var q = new Random(5); for (int i = 0; i < n; i++) { double u = up * (.2 + q.NextDouble()) - age * (2 + q.NextDouble() * 3), X = x + (q.NextDouble() - .5) * wide + Math.Sin(age * .7 + i) * 2; if (u < 1) u = i % 3 == 0 ? 1 : -9; Pt f = At(X, u); Dot(g, f, i % 3 == 0 ? pa : i % 3 == 1 ? ru : dk); if (i % 2 == 0) Dot(g, f + new Pt(1, 0), ru); } }
        void Burst(Fig g, Pt c, double age, int seed) { var q = new Random(seed); for (int i = 0; i < 46; i++) { double d = q.NextDouble() * 360, v = 8 + q.NextDouble() * 22; Pt f = c + Dir(d, v * (.5 + age * .55)) + new Pt(0, age * age * 1.5); Rgba k = i % 4 == 0 ? hot : i % 4 == 1 ? pa : i % 4 == 2 ? ru : dk; Dot(g, f, k); Dot(g, f + new Pt(1, 0), k); if (i % 3 == 0) { Dot(g, f + new Pt(0, 1), dk); Dot(g, f + new Pt(1, 1), dk); } } }
        // feedback: one torn line right across the picture
        void Howl(Fig g, int seed, double up, double size, Rgba a, Rgba b) { var q = new Random(seed); Pt last = At(-90, up); for (int x = -90; x < 86;) { x += 3 + q.Next(6); double amp = size * (.35 + .65 * Math.Cos((x - 10) / 62.0)); Pt n = At(x, up + (q.NextDouble() - .5) * 2 * Math.Max(1, amp)); Behind(g, last, n, a); Behind(g, last + new Pt(0, 1), n + new Pt(0, 1), b); last = n; } }
        void Scrape(Fig g, FunkyRig r, int k) { Pt t = PointNow(r, .5); t = t with { Y = Math.Min(t.Y, G - 2) }; for (int i = 0; i < 6; i++) { Pt d = Dir(188 + i * 21 + k * 7); Behind(g, t + d * 2, t + d * (6 + (i + k) % 3 * 5), i % 2 == 0 ? hot : ru); } for (int i = 0; i < 5 + k * 2; i++) Dot(g, At(t.X - CX - 6 - i * 4, 1 + i % 2), i % 2 == 0 ? ru : dk); }
        var slump = Out(p => { p.HipX = -5; p.HipY = -24; p.Lean = 26; p.NX = -13; p.FX = 8; p.HNX = -9; p.HNY = 20; p.EN = -1; p.Sword = 152; p.HFX = 3; p.HFY = 21; p.HeadRot = 20; p.HeadY = 2; p.Hat = 7; p.Tail = 200; p.Bend = -30; p.Curl = 20; });
        Put(o, Stand.With(p => { p.Pull = 9; p.HipY = -26; p.Lean = 18; p.HeadRot = 16; p.HeadY = 1; p.Hat = 5; p.Tail = 200; p.Bend = 0; }), 10); Put(o, slump.With(p => { p.HNX = 16; p.HNY = 9; p.EN = 1; p.Sword = 162; p.Blade = .55; p.HeadRot = 18; }), 5);
        Put(o, slump.With(p => { p.HNX = -14; p.HNY = 14; p.Sword = 168; }), 5, .5);
        for (int i = 0; i < 4; i++) { int k = i; Put(o, slump.With(p => { p.HipX = -5 + k * 2; p.FX = 8 + k * 2.5; p.FY = k is 1 or 2 ? -3 : 0; p.HipY = -24 + k % 2; p.HNX = -9 - k * 1.5; p.HNY = 19; p.Sword = 161 + k * .5; p.HeadRot = 20 + k % 2 * 3; }), 5, .5, (g, r) => Scrape(g, r, k)); }
        var hang = slump.With(p => { p.HipX = 1; p.FX = 15; p.HipY = -22; p.HNX = -13; p.Sword = 162; p.HeadRot = 27; p.HeadY = 3; p.Hat = 10; }); Put(o, hang, 15, .5);
        // without warning
        var rear = Out(p => { p.HipX = -8; p.HipY = -30; p.Lean = -30; p.NX = -17; p.FX = 13; p.FR = -14; p.HNX = -13; p.HNY = -18; p.EN = -1; p.Sword = -128; p.HFX = 14; p.HFY = -14; p.PalmF = true; p.HeadRot = -34; p.Hat = -16; p.HatY = 9; p.Lift = -6; p.Drag = 6; p.Tail = 235; p.Bend = 30; p.Curl = 60; p.Face = FunkyFace.Cackle; p.SwordFront = false; });
        var down = Out(p => { p.HipX = 1; p.HipY = -17; p.Lean = 52; p.NX = -23; p.NR = 18; p.FX = 17; p.HNX = 19; p.HNY = 6; p.Sword = 18; p.HFX = -12; p.HFY = -10; p.EF = -1; p.HeadRot = 40; p.Hat = 14; p.HatY = 3; p.Lift = 9; p.Drag = -4; p.Tail = 220; p.Bend = 10; p.Curl = 20; p.Face = FunkyFace.Fierce; });
        Put(o, rear, 5, Keeps + 1, (g, r) => { Howl(g, 3, 74, 14, noise, dk); Swept(g, r, 1, 34, 8, pa, ru, dk); });
        Put(o, down, 5, 1, (g, r) => { Howl(g, 8, 80, 30, White, dk); Swept(g, r, 1, 150, 15, White, ru, dk); Burst(g, At(48, 40), 0, 4); });
        Put(o, rear.With(p => { p.HipY = -27; p.HNX = 18; p.HNY = -17; p.EN = 1; p.Sword = -66; p.SwordFront = true; p.HatY = 12; p.HFX = -16; p.HFY = -6; p.PalmF = false; p.Face = FunkyFace.Cackle; }), 5, 1, (g, r) => { Howl(g, 21, 84, 36, White, ru); Swept(g, r, 1, -84, 13, White, ru, dk); Burst(g, At(48, 44), 1, 4); });
        Put(o, down.With(p => { p.HNX = -9; p.HNY = 11; p.EN = -1; p.Sword = 166; p.HFX = 18; p.HFY = -4; p.EF = 1; p.HeadRot = 44; p.Hat = 18; }), 5, 1, (g, r) => { Howl(g, 34, 82, 32, White, dk); Swept(g, r, 1, 160, 13, White, ru, dk); Burst(g, At(20, 56), 2, 9); Burst(g, At(-42, 40), .4, 6); });
        Put(o, rear.With(p => { p.HipY = -26; p.HNX = -4; p.HNY = -23; p.Sword = -100; p.HatY = 7; p.HeadRot = -26; p.Face = FunkyFace.Fierce; }), 5, Keeps + 1, (g, r) => { Howl(g, 55, 78, 18, pa, ru); Swept(g, r, 1, 48, 9, pa, ru, dk); Burst(g, At(-20, 60), 2, 9); });
        // gone. Only the rust is still in the air
        var empty = slump.With(p => { p.HipX = -3; p.HNX = 7; p.HNY = 16; p.EN = 1; p.Sword = 34; p.HeadRot = 24; p.HeadY = 3; p.Hat = 9; p.FX = 10; });
        Put(o, empty, 5, .3, (g, r) => { Behind(g, At(-90, 78), At(90, 78), dk); Sink(g, 6, 92, 1, 40, 130); }); Put(o, empty, 10, .3, (g, r) => Sink(g, 6, 92, 5, 40, 130));
        Put(o, empty.With(p => { p.HipY = -27; p.Lean = 12; p.HeadRot = 10; p.HeadY = 4; p.HNX = 17; p.HNY = 7; p.Sword = -10; p.HFX = 15; p.HFY = 4; p.PalmF = true; p.Palmed = 50; }), 10, .4, (g, r) => Sink(g, 6, 92, 10, 40, 130));   // the shrug
        FunkyPose Limp(FunkyPose a, double k) => a.With(p => { p.HeadRot += 20 * k; p.HeadY += 2 * k; p.Lean += 12 * k; p.HipY += 3 * k; p.Hat += 5 * k; p.HFX = 4; p.HFY = 14 + 5 * k; p.Face = FunkyFace.Sly; });
        Put(o, Limp(Hoist(15, 3, 262), .8), 5, Carried, (g, r) => Sink(g, 6, 92, 14, 40, 130)); Put(o, Limp(Landed, 1).With(p => p.HatY = 1), 10, Carried, (g, r) => { Pt s = Pad(r); for (int i = 0; i < 9; i++) Dot(g, s + new Pt(-9 + i * 2, 3 + i * 5 % 9), i % 2 == 0 ? ru : dk); }); Put(o, Limp(Guard, .4), 5, Carried); return o;
    }

    /// <summary>Thousand Eyes: complete stillness, then the twirl opens like a peacock's train and snaps shut. The blade lands twice, wub wub.</summary>
    static List<Shot> Train()
    {
        var o = new List<Shot>(); Rgba te = C("27C9B4"), dk = C("0E5A66"), vi = C("7C52E8"), go = C("FFD35A");
        void Feather(Fig g, Pt c, double a, double len, bool eye)
        {
            Pt d = Dir(a), e = c + d * len; Behind(g, c + d * 14, e, te); Behind(g, c + d * 14 + Dir(a + 90, 1), e, te); Behind(g, c + d * 14 - Dir(a + 90, 1), e, dk);
            for (double t = .35; t < .92; t += .09) { Pt m = c + d * (len * t); Behind(g, m, m + Dir(a + 38, 3 + t * 4), dk); Behind(g, m, m + Dir(a - 38, 3 + t * 4), dk); }
            if (eye) for (int y = -4; y <= 4; y++) for (int x = -4; x <= 4; x++) { double q = Math.Sqrt(x * x + y * y); if (q <= 4.4) Dot(g, new Pt((int)e.X + x, (int)e.Y + y), q < 1.3 ? FunkyLook.Ink : q < 2.4 ? vi : q < 3.4 ? go : te); }
        }
        Put(o, Stand.With(p => { p.Pull = 9; p.HeadRot = 0; }), 5); var hold = Out(p => { p.HipX = -4; p.HipY = -31; p.Lean = -2; p.NX = -7; p.FX = 6; p.HNX = 18; p.HNY = 2; p.Sword = -88; p.HFX = 2; p.HFY = 18; p.HeadRot = -4; p.Tail = 172; p.Bend = 40; p.Curl = 60; });
        Put(o, hold.With(p => { p.Sword = 150; p.Blade = .7; p.HNY = 5; }), 5); Put(o, hold.With(p => { p.Sword = 4; p.HNY = 5; }), 5, .5); Put(o, hold.With(p => { p.Sword = 0; p.HNY = 6; }), 15, .5, (g, r) => g.Glint(PointNow(r, .5), 3, White, te));
        var spin = hold.With(p => { p.HipY = -28; p.Lean = 6; p.NX = -14; p.FX = 12; p.HNX = 16; p.HNY = -13; p.HFX = -14; p.HFY = 8; p.EF = 1; p.Face = FunkyFace.Fierce; p.Drag = 4; p.Lift = 4; });
        double[] at = { -70, -200, -330, -460 }; for (int i = 0; i < 4; i++) { int k = i; bool front = Math.Cos(at[k] * Math.PI / 180) > .2; Put(o, spin.With(p => { p.Sword = at[k]; p.SwordFront = front; }), 5, front ? 1 : Keeps + 1, (g, r) => { for (int n = 1; n <= 2 + k * 2; n++) Feather(g, r.HaN, at[k] + n * 24, 50, k > 1 && n % 2 == 0); }); }
        // the open train behind him: eleven feathers from the hip, the blade is the middle one
        var proud = hold.With(p => { p.HipY = -31; p.Lean = -8; p.HNX = -16; p.HNY = -14; p.EN = -1; p.Sword = -97; p.SwordFront = false; p.HFX = 17; p.HFY = -3; p.PalmF = true; p.Palmed = 20; p.HeadRot = -8; p.Hat = -3; p.Face = FunkyFace.Smirk; p.NX = -10; p.FX = 11; p.FR = -10; p.Lift = 3; });
        void Fan(Fig g, double open, double len) { for (int i = 0; i < 11; i++) Feather(g, At(-2, 36), -90 + (i - 5) * 19.5 * open, len + i % 2 * 7, true); }
        Put(o, proud, 5, Keeps + .8, (g, r) => Fan(g, 1.08, 72)); Put(o, proud, 15, Keeps + .8, (g, r) => { Fan(g, 1, 70); g.Glint(At(-26, 116), 4, White, go); }); Put(o, proud.With(p => p.HipY += 1), 5, Keeps + .8, (g, r) => Fan(g, .98, 70));
        // shut, over the shoulder, and two beats of bass
        void Shut(Fig g, FunkyRig r, double open, double len, double lean) { for (int i = 0; i < 7; i++) Feather(g, r.HaN, lean + (i - 3) * 13 * open, len, open > .5); }
        void Wub(Fig g, FunkyRig r, double from, int n) { Pt c = Pad(r); for (int i = 0; i < n; i++) for (int a = 128; a <= 272; a += 2) Dot(g, c + Dir(a, from + i * 6), i % 2 == 0 ? te : vi); }
        Put(o, Hoist(15, -3, 268, p => { p.HFX = 14; p.HFY = -6; p.EF = 1; }), 5, Carried, (g, r) => Shut(g, r, .9, 58, 264));
        Put(o, Landed, 5, Carried, (g, r) => { Wub(g, r, 12, 2); Shut(g, r, .12, 52, 229); }); Put(o, Hoist(12.5, 10, 241, p => p.HatY = 1), 5, Carried, (g, r) => Wub(g, r, 20, 2)); Put(o, Landed, 5, Carried, (g, r) => Wub(g, r, 12, 3)); Put(o, GuardSmirk.With(p => p.HipY += 1), 5, Carried, (g, r) => Wub(g, r, 25, 2)); return o;
    }

    /// <summary>Golden Verse: thrown up behind his back, arms folded, caught without looking. One line into the pommel, then the mic drop, only that his foot kicks it back up onto the shoulder.</summary>
    static List<Shot> Verse()
    {
        var o = new List<Shot>(); Rgba go = C("FFD35A"), ye = C("FFF0B0"), gr = C("4FA04A");
        Put(o, Stand.With(p => { p.Pull = 9; p.HeadRot = 5; p.HipX = -5; }), 5); Put(o, Out(p => { p.HNX = 19; p.HNY = 2; p.Sword = 156; p.Blade = .7; p.HFX = 4; p.HFY = 18; }), 5); Put(o, Out(p => { p.HNX = -14; p.HNY = 13; p.Sword = 200; p.HFX = 6; p.HFY = 17; p.HipY = -25; p.HeadRot = 4; }), 5);
        var fold = Stand.With(p => { p.FarHandOnHilt = false; p.Drawn = false; p.HideHilt = true; p.HipX = -5; p.HipY = -30; p.Lean = -2; p.HNX = 13; p.HNY = 9; p.EN = 1; p.HFX = -1; p.HFY = 8; p.EF = 1; p.HeadRot = 6; p.Face = FunkyFace.Sly; p.NX = -9; p.FX = 10; p.Tail = 170; p.Bend = 60; });
        void Air(FunkyPose p, double x, double up, double a, int cs, Action<Fig, FunkyRig> fx = null, double grown = 0) => Put(o, p, cs, grown, fx, (g, r) => r.Katana(g, At(x, up), a));
        Air(fold.With(p => { p.HNX = -13; p.HNY = 2; p.HipY = -29; }), -32, 74, 235, 5); Air(fold.With(p => p.HeadRot = 9), -28, 100, 130, 5); Air(fold.With(p => { p.HipY += 1.5; p.HeadRot = 11; }), -10, 112, 15, 5); Air(fold.With(p => p.HeadRot = 9), 14, 95, -100, 5); Air(fold.With(p => { p.HipY += 1.5; p.HeadRot = 11; }), 36, 96, -215, 5); Air(fold.With(p => { p.HNX = 20; p.HNY = 0; p.HeadRot = 6; }), 38, 78, -290, 5);
        Put(o, Out(p => { p.HipX = -5; p.HNX = 22; p.HNY = 4; p.Sword = 58; p.HFX = 1; p.HFY = 17; p.HeadRot = 4; p.HipY = -27; }), 5, 0, (g, r) => g.Glint(r.HaN, 4, White, go));
        var mic = Out(p => { p.HipX = -6; p.HipY = -28; p.Lean = 6; p.HNX = 20; p.HNY = -4; p.Sword = 52; p.HFX = 17; p.HFY = 9; p.PalmF = true; p.Palmed = 30; p.HeadRot = -4; p.Face = FunkyFace.Cackle; });
        void Rings(Fig g, FunkyRig r, int k) { Pt c = r.HaN + new Pt(1, -9); for (int i = 0; i <= k; i++) for (int a = -48; a <= 34; a += 2) { Pt q = c + Dir(a, 12 + i * 7 + k * 3); Dot(g, q, i == 0 ? ye : i == 1 ? go : gr); Dot(g, q + new Pt(1, 0), i == 0 ? ye : i == 1 ? go : gr); } }
        Put(o, mic, 5, 0, (g, r) => Rings(g, r, 0)); Put(o, mic.With(p => { p.HipY += 2; p.HeadRot = 4; p.HFY = 5; }), 5, 0, (g, r) => Rings(g, r, 1)); Put(o, mic.With(p => { p.HFY = 12; p.HeadRot = -6; }), 5, 0, (g, r) => Rings(g, r, 2));
        // the drop: held out, let go, kicked up
        var drop = mic.With(p => { p.Face = FunkyFace.Smirk; p.HNX = 23; p.HNY = 5; p.Sword = 70; p.PalmF = false; p.HFX = 2; p.HFY = 17; p.HeadRot = 8; }); Put(o, drop, 10);
        FunkyPose Open(FunkyPose p) => p.With(q => { q.Drawn = false; q.HideHilt = true; q.FarHandOnHilt = false; q.PalmN = true; q.Palmed = 60; q.HNX = 23; q.HNY = -4; q.HFX = 2; q.HFY = 17; q.HeadRot = -2; q.Face = FunkyFace.Smirk; });
        Air(Open(mic), 21, 28, 12, 5); Air(Open(mic).With(p => { p.HipX = -8; p.FX = 19; p.FY = -13; p.FR = -30; p.HNX = 21; p.HNY = 0; }), 24, 26, -34, 5, (g, r) => { g.Glint(At(24, 20), 4, White, go); }); Air(Open(mic).With(p => { p.HipX = -7; p.FX = 13; p.FY = -4; p.HNX = 16; p.HNY = 4; p.HeadRot = 4; p.PalmN = false; }), 26, 62, -118, 5, null, .6);
        Put(o, Landed.With(p => { p.HeadRot = 4; p.HFX = 13; p.HFY = 8; p.EF = 1; }), 5, Carried, Knock); Put(o, GuardSmirk.With(p => { p.HeadRot = 5; p.HipY += 1; p.HFX = 13; p.HFY = 7; p.EF = 1; }), 10, Carried); return o;
    }

    /// <summary>Prism Diva: three beats and a pose. The hips lead, the blade is the partner. It ends in a pirouette, and the shoulder gets the last star.</summary>
    static List<Shot> Diva()
    {
        var o = new List<Shot>(); Rgba pk = C("FF8AD0"), cy = C("8CF0FF"), go = C("FFE27A");
        void Beat(FunkyPose p, double grown, Pt star, int seed) { Put(o, p.With(q => { q.HipY += 4; q.HeadRot += 6; q.Lift = -3; }), 5, grown); Put(o, p.With(q => { q.HipY -= 1; q.Lift = 4; }), 5, grown, (g, r) => { g.Glint(star, 5, White, seed % 2 == 0 ? pk : cy); Twinkle(g, seed, 12, star.X - CX, G - star.Y, 44, 40, pk, cy, go, White); }); Put(o, p.With(q => q.HipY += 1), 5, grown, (g, r) => Twinkle(g, seed, 7, star.X - CX, G - star.Y - 5, 44, 40, pk, cy)); }
        Put(o, Stand.With(p => { p.Pull = 9; p.HipX = -7; p.HeadRot = 6; }), 5); Put(o, Out(p => { p.HipX = 3; p.HNX = 18; p.HNY = 4; p.Sword = 158; p.Blade = .6; p.HeadRot = -4; p.HFX = -2; p.HFY = 14; }), 5);
        Beat(Out(p => { p.HipX = -10; p.Lean = 14; p.NX = -12; p.FX = 13; p.HNX = 23; p.HNY = -7; p.Sword = -58; p.HFX = -8; p.HFY = 14; p.EF = -1; p.HeadRot = -12; p.Tail = 190; p.Face = FunkyFace.Smirk; }), .8, At(36, 98), 2);
        Beat(Out(p => { p.HipX = 6; p.Lean = -16; p.NX = -12; p.FX = 13; p.FR = -14; p.HNX = 15; p.HNY = 13; p.Sword = 26; p.HFX = 8; p.HFY = -23; p.EF = -1; p.PalmF = true; p.HeadRot = 10; p.Tail = 150; p.Bend = 100; p.Face = FunkyFace.Smirk; }), .6, At(20, 88), 5);
        Beat(Out(p => { p.HipX = -4; p.HipY = -31; p.Lean = 2; p.NX = -5; p.FX = 10; p.FY = -17; p.FR = 24; p.HNX = 17; p.HNY = -3; p.Sword = 186; p.SwordFront = false; p.HFX = 17; p.HFY = 4; p.PalmF = true; p.Palmed = 60; p.HeadRot = -8; p.Hat = -6; p.Tail = 200; p.Bend = 30; p.Curl = 120; p.Face = FunkyFace.Sly; }), Keeps + .6, At(-44, 62), 8);
        // the slide: long low line, one arm to the balcony
        var fin = Out(p => { p.HipX = -8; p.HipY = -17; p.Lean = -14; p.NX = -14; p.FX = 27; p.FR = -10; p.HNX = -18; p.HNY = 6; p.Sword = 190; p.HFX = 17; p.HFY = -16; p.PalmF = true; p.Palmed = -20; p.HeadRot = -14; p.Hat = -4; p.Lift = 3; p.Tail = 140; p.Bend = 60; p.Curl = 60; p.Face = FunkyFace.Smirk; });
        Put(o, fin.With(p => { p.HipX = -14; p.HipY = -21; }), 5, 1); for (int i = 0; i < 2; i++) { int k = i; Put(o, fin.With(p => p.HeadRot -= k * 3), 10, 1, (g, r) => { Twinkle(g, 20 + k, 18 - k * 6, 34, 84 - k * 8, 90, 50, pk, cy, go, White); g.Glint(At(34, 80), 6 - k * 2, White, pk); }); }
        // half a turn on the toes, seen from behind and from the front again
        var turn = Out(p => { p.HipX = -4; p.HipY = -33; p.Lean = 0; p.NX = -4; p.NR = 30; p.FX = 3; p.FY = -12; p.FR = 34; p.HNX = 15; p.HNY = -16; p.Sword = -84; p.HFX = 14; p.HFY = -14; p.EF = 1; p.PalmF = true; p.HeadRot = -6; p.Lift = 6; p.Drag = 5; p.Tail = 190; p.Bend = 20; p.Curl = 30; p.Face = FunkyFace.Smirk; });
        void Ribbon(Fig g, double phase) { for (int i = 0; i < 150; i++) { double t = i / 150.0, a = (t * 1.6 + phase) * Math.PI * 2; Pt q = At(-3 + Math.Cos(a) * (18 + t * 16), 14 + t * 58 + Math.Sin(a) * 5); Rgba c = i / 25 % 3 == 0 ? pk : i / 25 % 3 == 1 ? cy : go; Dot(g, q, c); Dot(g, q + new Pt(0, 1), c); } }
        Put(o, turn.With(p => { p.Flip = true; p.HipX = 4; p.NX = 4; p.FX = 11; }), 5, 1, (g, r) => Ribbon(g, 0)); Put(o, turn, 5, 1, (g, r) => Ribbon(g, .5));
        var curtsy = Landed.With(p => { p.FX += 5; p.FR = -22; p.HFX = 13; p.HFY = -20; p.EF = -1; p.PalmF = true; p.HeadRot = -14; }); Put(o, curtsy, 5, Carried, (g, r) => { g.Glint(Pad(r) + new Pt(-3, -2), 5, White, pk); Twinkle(g, 41, 12, -14, 56, 60, 44, pk, cy, go); }); Put(o, curtsy.With(p => { p.HipY -= 2; p.HatY = 0; }), 10, Carried, (g, r) => Twinkle(g, 41, 7, -14, 50, 60, 44, pk, cy)); return o;
    }

    /// <summary>Platinum Edition: he signs the air like a contract. A seal, two fingers at the brim, a look at the time, and only then the blade may lie on his shoulder.</summary>
    static List<Shot> Signature()
    {
        var o = new List<Shot>(); Rgba go = C("F2C14E"), li = C("FFF0B8"), pl = C("E8EEF2"), da = C("9A6A1E"), gn = C("6BD36B");
        // one long line: a big loop, small waves, and a stroke back underneath
        var line = new List<Pt>(); for (int i = 0; i <= 60; i++) { double t = i / 60.0; line.Add(t < .45 ? At(50 + t * 26 + Math.Sin(t / .45 * 6.28) * 7, 62 - Math.Cos(t / .45 * 6.28) * 13) : t < .8 ? At(61.7 + (t - .45) * 58, 53 + Math.Sin((t - .45) * 54) * 5 * (1.2 - t)) : At(82 - (t - .8) * 165, 45 - (t - .8) * 14)); }
        void Script(Fig g, int n, Rgba a, Rgba b) { for (int i = 1; i < n && i < line.Count; i++) { Behind(g, line[i - 1] + new Pt(0, 1), line[i] + new Pt(0, 1), b); Behind(g, line[i - 1], line[i], a); } }
        var stand = Out(p => { p.HipX = -5; p.HipY = -31; p.Lean = -2; p.NX = -8; p.FX = 8; p.FR = 0; p.HFX = -7; p.HFY = 13; p.EF = -1; p.HeadRot = -2; p.Tail = 172; p.Bend = 50; p.Curl = 90; p.Sword = -14; });
        FunkyPose Write(int n) => stand.With(p => { Pt t = line[Math.Min(n, line.Count) - 1], sh = At(-8, 46); p.Sword = -16 + (t.Y - At(0, 55).Y) * .55; Pt h = t - Dir(p.Sword, 63) - sh; p.HNX = Math.Clamp(h.X, 4, 24); p.HNY = Math.Clamp(h.Y, -14, 14); p.HeadRot = -6; p.Face = FunkyFace.Sly; });
        Put(o, Stand.With(p => { p.Pull = 9; p.HipY = -31; p.Lean = 0; p.HeadRot = -4; }), 5); Put(o, stand.With(p => { p.HNX = 19; p.HNY = 0; p.Sword = 158; p.Blade = .7; }), 5); Put(o, stand.With(p => { p.HNX = 10; p.HNY = 2; p.Sword = -40; }), 5, 1, (g, r) => g.Glint(PointNow(r, 1), 3, White, go));
        foreach (int n in new[] { 10, 19, 28, 37, 48, 61 }) { int k = n; Put(o, Write(k), 5, 1, (g, r) => { Script(g, k, li, da); g.Glint(line[k - 1], 2, White, li); }); }
        void Seal(Fig g, Pt c, double rad) { for (int y = -9; y <= 9; y++) for (int x = -9; x <= 9; x++) { double q = Math.Sqrt(x * x + y * y); int X = (int)c.X + x, Y = (int)c.Y + y; if (q > rad || !g.C.Inside(X, Y)) continue; g.C.Set(X, Y, q > rad - 1 ? da : q < 1.2 ? FunkyLook.Ink : q < 3 ? gn : ((int)q + (x > 0 == y > 0 ? 1 : 0)) % 2 == 0 ? pl : go); } }
        var stamp = stand.With(p => { p.HNX = 23; p.HNY = 1; p.Sword = -4; p.HipX = -2; p.Lean = 6; p.Face = FunkyFace.Smirk; }); Pt at = At(75, 36);
        Put(o, stamp, 5, 1, (g, r) => { Script(g, 61, li, da); Seal(g, at, 9); g.Glint(at, 10, White, go); });
        // blade lowered, two fingers at the brim, not a look back
        var smug = stand.With(p => { p.HNX = 16; p.HNY = 12; p.Sword = 40; p.HFX = 9; p.HFY = -17; p.EF = 1; p.HeadRot = 8; p.Hat = 4; p.Face = FunkyFace.Smirk; }); Put(o, smug, 10, .4, (g, r) => { Script(g, 61, li, da); Seal(g, at, 8); });
        // time is money: a look at the wrist while the ink falls to dust
        void Fade(Fig g, int k) { for (int i = 0; i < 60; i += 2 + k) { Pt q = line[i] + new Pt(0, 3 + i % 5 + k * 5); Dot(g, q, i % 4 == 0 ? li : go); } if (k == 0) Seal(g, at, 8); else Twinkle(g, 4 + k, 9 - k * 2, 74, 34 - k * 6, 24, 26, pl, go); }
        var watch = smug.With(p => { p.HNX = 9; p.HNY = 15; p.Sword = 36; p.HFX = 17; p.HFY = -1; p.EF = 1; p.HeadRot = 15; p.Hat = 0; p.Face = FunkyFace.Sly; });
        for (int i = 0; i < 4; i++) { int k = i; Put(o, watch.With(p => { p.HeadRot = 15 + k % 2 * 3; p.HFY = -1 - k % 2; }), 5, .2, (g, r) => { Fade(g, k); Pt w = Mix(r.ElF, r.HaF, .72); for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) g.C.Set((int)w.X + x, (int)w.Y + y, x == 0 && y == 0 ? pl : go); if (k is 1 or 2) g.Glint(w, k == 1 ? 4 : 2, White, li); }); }
        Put(o, Hoist(15, 1, 262, p => { p.HeadRot = 2; p.Face = FunkyFace.Smirk; }), 5, Carried); Put(o, Guard.With(p => { p.HeadRot = 2; p.Hat = 3; p.HNY += .5; p.Sword += 3; }), 5, Carried); Put(o, GuardSmirk, 10, Carried, (g, r) => g.Glint(PointNow(r, 1) + new Pt(1, 1), 4, White, li)); return o;
    }
}
