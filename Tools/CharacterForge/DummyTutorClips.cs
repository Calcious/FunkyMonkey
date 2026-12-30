using ForgeCore;
namespace CharacterForge;

public static partial class DummyTutor
{
    static Clip Make(string name, int fps, bool loop, bool samurai, IEnumerable<Pose> poses) => new(name, fps, loop, poses.Select(p => Draw(p, samurai)).ToList());
    static double S(double t) => Math.Sin(t);
    static readonly double Tau = Math.Tau;
    static IEnumerable<Pose> Loop(int n, Func<double, int, Pose> f) => Enumerable.Range(0, n).Select(i => f(i / (double)n * Tau, i));

    // Hands down, the foam hangs beside him: nothing is going to happen.
    static readonly Pose Rest = new() { R = 0 };
    // The samurai holds it in front of him with both hands, as in the films.
    static readonly Pose Guard = new() { Grip = new(24, -46), Foamy = new(41, -82), L = -6, R = 3, Bend = -2, Tail = 12 };

    // ---- effects of the foam: cream edge, orange body ----
    static readonly Rgba E1 = Cream.Light, E2 = Foam.Light, E3 = Foam.Dark;
    static void Arc(Fig g, double cx, double cy, double rx, double ry, double from, double to, double thick, bool behind = true) => g.Smear(new(PX + cx, PY + cy), rx, ry, 0, from, to, thick, E1, E2, E3, behind);
    static void Lines(Fig g, params (double x, double y, double len)[] l) { foreach (var (x, y, n) in l) g.Dash(new(PX + x, PY + y), n, Cream.Mid); }
    static void Poof(Fig g, double x, double y, double r) { foreach (var (a, k) in new[] { (-160, .9), (-125, 1.1), (-90, .8), (-55, 1.1), (-20, .9) }) { Pt d = Geo.Dir(a), o = new(PX + x, PY + y); g.C.Line(o + d * r * k, o + d * (r + 5) * k, E1); } }

    // ---- shared between the two sets ----
    static IEnumerable<Pose> Hit(Pose b) => new (double lean, double bend, double head, double sag, int bits)[] { (-15, -7, -12, -4, 0), (-12, -6, 4, -2, 1), (-3, 2, 12, 3, 2), (8, 4, 5, 2, 3), (4, 0, -5, 0, -1), (-3, -2, -2, 0, -1), (1, 0, 1, 0, -1) }
        .Select(h => { Pt o = new(h.lean * .9 + h.bend * .4, -h.sag * .5 + Math.Abs(h.lean) * .15); return b with { Lean = h.lean, Bend = h.bend, Head = h.head, Sag = h.sag, Bits = h.bits, Mood = h.bits is >= 0 and < 3 ? Mood.Oh : Mood.Smirk, Grip = b.Grip + o, Foamy = b.Foamy + o * .4 + new Pt(-h.lean * .5, 0), HelmA = h.lean * .9, HelmY = h.bits == 0 ? -5 : h.bits == 1 ? -3 : 0, Wob = h.lean, Wind = h.lean * .3, FlagA = h.lean * .8 }; });

    // Two full turns that run out, the arm with the mallet flung outwards.
    static IEnumerable<Pose> Spin(Pose b, bool samurai) => Enumerable.Range(0, 12).Select(i =>
    {
        double t = i / 11.0, ease = 1 - (1 - t) * (1 - t), turn = 32 + 720 * ease, f = Math.Cos(turn * Math.PI / 180), s = Math.Sin(turn * Math.PI / 180), k = 1 - t; if (i == 11) return b with { Lean = 1, Mood = Mood.Oh };
        double lean = -12 * Math.Cos(t * 9) * k, reach = 26 * f; Pt hand = new(reach + lean * -.9 * -1, -59 - 5 * k + 0);
        return b with { L = null, Lean = lean, Bend = -4 * k, Head = 8 * S(t * 9) * k, Turn = turn, Sag = -7 * k, Mood = Mood.Dizzy, Bits = i < 5 ? i : -1, Grip = hand, Foamy = hand + new Pt(30 * f, 12 + 26 * t), Axis = f >= 0 ? 90 - 45 * f : 90 - 45 * f, Yaw = 50 * Math.Abs(s) * k, Front = s < 0 || t > .8, R = 0, Tail = 6, Roll = i * 20, HelmA = -20 * k * S(t * 12), HelmY = -4 * k, Wob = 14 * k, Wind = i * 1.7, FlagA = -10 * k };
    });

    static IEnumerable<Pose> Stagger(bool samurai) => Loop(8, (t, i) => new Pose
    {
        Lean = 9 + 3 * S(t), Bend = 17 + 2 * S(t - .6), Head = 22 + 8 * S(t - 1.2), Sag = 13 + 2 * Math.Cos(t), Slip = 5, Drop = 3, Mood = Mood.Dizzy, L = null, R = 0, Grip = new(41 + 2 * S(t), -47 + 2 * Math.Cos(t)), Foamy = new(52 + 1.5 * S(t - 1), -13), Tail = 7, Flat = 1.5,
        HelmA = 13 + 5 * S(t - 1.6), HelmX = 3, HelmY = 3, Wob = 8 * S(2 * t), Wind = t, FlagA = -14 + 4 * S(t - 1)
    });

    static IEnumerable<Pose> Recover(Pose b, bool samurai)
    {
        Pose S0 = Stagger(samurai).First() with { Lean = 11, Bend = 19, Head = 26, Drop = 5 };
        yield return S0; yield return Mix(S0, b, .4) with { L = null, Sag = 8, Mood = Mood.Oh, Drop = 2 };
        foreach (var (l, d, h, m) in new[] { (-11, -7, -10, .8), (-7, -4, -8, 1.0), (6, 3, 7, 1.0), (-3, -1, -3, 1.0), (1, 0, 1, 1.0) })
            yield return Mix(S0, b, m) with { L = l == -11 ? null : b.L, Lean = l, Bend = d, Head = h, Grip = Geo.Mix(S0.Grip, b.Grip, m) + new Pt(l * .8, 0), Foamy = Geo.Mix(S0.Foamy, b.Foamy, m) + new Pt(l * .3, 0), Sag = l * .5, HelmA = l == -11 ? 12 : l * .4, HelmX = 0, HelmY = l == -11 ? -4 : 0, Slip = 0, Wob = l, FlagA = l * .5 };
    }

    static Pose Swing(double t, Pose b, double lean, double bend, double head) => b with { Lean = lean, Bend = bend, Head = head };

    // ---- big swing: high over the head, then flat on the floor in front ----
    static Pose Raised(bool samurai) => new() { Lean = -7, Bend = -7, Head = -4, Drop = 3, Long = 26, Grip = new(-10, -103), Foamy = new(-47, -112), L = 0, R = -7, Front = false, ArmsBack = true, Tail = 13, Mood = samurai ? Mood.Angry : Mood.Oh, Wob = -6, FlagA = -8 };
    static IEnumerable<Pose> TeleMallet(Pose b, bool samurai)
    {
        Pose r = Raised(samurai); yield return b with { Lean = 6, Bend = 5, Head = 4, Drop = 4, Grip = b.Grip + new Pt(3, 6), Foamy = b.Foamy + new Pt(4, 5) };
        yield return Mix(b, r, .55) with { Foamy = new(36, -108), Grip = new(20, -76), Front = true, Drop = -2, L = -5, R = 2 };
        yield return r with { Lean = -9, Bend = -9, Grip = r.Grip + new Pt(-3, -1), Foamy = r.Foamy + new Pt(-5, 3) };
        foreach (int k in new[] { 0, 1, 0, 1, 0 }) yield return r with { Grip = r.Grip + new Pt(k, 0), Foamy = r.Foamy + new Pt(k * 2, k), Head = -4 + k * 2, Wob = -6 + k * 6, Wind = k * 1.5, HelmA = k * 2 };
    }
    static IEnumerable<Pose> HitMallet(bool samurai)
    {
        Pose d = new() { Lean = 13, Bend = 21, Head = -2, Drop = 5, Grip = new(33, -36), Foamy = new(66, -16), L = -7, R = 2, Tail = 12, Mood = samurai ? Mood.Angry : Mood.Smirk, HelmA = 6, FlagA = 12 };
        yield return d with { Flat = 5, Foamy = new(68, -13), Lean = 15, Bend = 24, Drop = 7, HelmY = -4, Wob = 12, Wind = 1, Dirt = [(48, -4, 3), (87, -3, 2.5)], After = g => { Arc(g, 10, -52, 74, 78, -140, 22, 20); Poof(g, 68, -20, 16); } };
        yield return d with { Flat = 3, Foamy = new(67, -14), HelmY = 1, Wob = -8, Wind = 2, Dirt = [(43, -5, 4), (90, -5, 3)], After = g => Arc(g, 10, -52, 68, 74, -50, 14, 9) };
        yield return d with { Flat = -1.5, Foamy = new(66, -18), Wob = 5, Wind = 3, Dirt = [(39, -8, 2.5)] }; yield return d with { Flat = .6, Wob = -2, Wind = 4 }; yield return d with { Wind = 5, Bend = 19 };
    }

    // ---- the first set ----
    public static IEnumerable<Clip> Tutor()
    {
        Clip K(string n, int fps, bool loop, IEnumerable<Pose> p) => Make(n, fps, loop, false, p);
        yield return K("idle", 8, true, Loop(8, (t, i) => Rest with { Lean = 1.6 * S(t), Bend = 1.2 * S(t - .7), Head = 3 * S(t - 1.4), Sag = 1.2 * S(t - 1), Grip = Rest.Grip + new Pt(1.6 * S(t), S(t - 1)), Foamy = Rest.Foamy + new Pt(-2.4 * S(t - 1), 0) }));
        yield return K("hit", 16, false, Hit(Rest)); yield return K("spin", 18, false, Spin(Rest, false)); yield return K("stagger", 8, true, Stagger(false)); yield return K("recover", 14, false, Recover(Rest, false));
        yield return K("walk", 10, true, Loop(8, (t, i) => Rest with { Lean = 9 + 1.5 * S(t), Bend = 3, Head = -8 + 2 * S(t - 1), Sag = -2, Roll = i * 90 / 8.0, Grip = Rest.Grip + new Pt(9 + S(t), 1), Foamy = Rest.Foamy + new Pt(-2 + 3 * S(t - 1), 0), After = g => Lines(g, (-30 - i % 4 * 3, -20, 8), (-32 - (i + 2) % 4 * 3, -52, 6), (-27 - (i + 1) % 4 * 4, -5, 6)) }));
        yield return K("telegraph_mallet", 12, false, TeleMallet(Rest, false)); yield return K("attack_mallet", 12, false, HitMallet(false));
        Pose pull = new() { Lean = -6, Bend = -4, Head = 5, Grip = new(4, -45), Foamy = new(29, -48), L = -8, R = 2, Tail = 20 }, poke = pull with { Lean = 7, Bend = 6, Head = -6, Grip = new(31, -49), Foamy = new(57, -50) };
        yield return K("telegraph_tap", 12, false, new[] { Mix(Rest, pull, .5) with { L = null }, pull with { Foamy = new(31, -48) }, pull, pull with { Grip = pull.Grip + new Pt(-1, 0), Foamy = pull.Foamy + new Pt(-1, 0) }, pull });
        yield return K("attack_tap", 14, false, new[] { poke with { Foamy = new(58, -50), Low = 2, After = g => { Lines(g, (40, -61, 14), (38, -40, 12), (42, -34, 9)); } }, poke, poke with { Low = -.5 }, Mix(pull, poke, .6), Mix(pull, poke, .15) });
    }

    // ---- the duel ----
    static Pt Ring(double deg, double rx, double ry, double y) => new(Math.Cos(deg * Math.PI / 180) * rx, y + Math.Sin(deg * Math.PI / 180) * ry);
    // A mallet going round him. 180 is behind him, 90 towards the viewer, 0 in front of him.
    static Pose Round(Pose p, double deg, double far, double ry, double y, double hand, double handY) { double c = Math.Abs(Math.Cos(deg * Math.PI / 180)); return p with { Turn = 90 - deg, Foamy = Ring(deg, far, ry, y), Grip = Ring(deg, hand, 5, handY), Axis = 0, Yaw = c * 90, Front = Math.Sin(deg * Math.PI / 180) >= -.01, L = -3, R = 2, Tail = 3, Look = null }; }

    public static IEnumerable<Clip> Samurai()
    {
        Clip K(string n, int fps, bool loop, IEnumerable<Pose> p) => Make(n, fps, loop, true, p);
        yield return K("idle", 8, true, Loop(8, (t, i) => Guard with { Lean = 1.5 * S(t), Bend = -2 + 1.2 * S(t - .7), Head = 2.5 * S(t - 1.4), Grip = Guard.Grip + new Pt(1.2 * S(t), S(t)), Foamy = Guard.Foamy + new Pt(2.4 * S(t - .8), 1.2 * S(t)), Wind = t, Wob = 2 * S(t - 2) }));
        yield return K("walk", 10, true, Loop(8, (t, i) => Guard with { Lean = 9 + 1.5 * S(t), Bend = 2, Head = -8 + 2 * S(t - 1), Roll = i * 90 / 8.0, Grip = Guard.Grip + new Pt(9 + S(t), 2), Foamy = Guard.Foamy + new Pt(10 + 2 * S(t - 1), 4), Wind = t, FlagA = -14 + 3 * S(t), Wob = 3 * S(t - 1), After = g => Lines(g, (-30 - i % 4 * 3, -20, 8), (-27 - (i + 1) % 4 * 4, -5, 6)) }));
        yield return K("turn", 14, false, new[] { (-32.0, 0.0), (-12, .25), (14, .6), (40, 1.05), (34, 1) }.Select((v, i) => Guard with { Turn = v.Item1, Look = v.Item1 + (i < 4 ? 14 : 0), Lean = new[] { -5, -3, 3, 6, 2 }[i], Grip = new(M(-24, 24, v.Item2), -46), Foamy = new(M(-41, 41, v.Item2), -82 - (i is 1 or 2 ? 6 : 0)), Wind = i, FlagA = i * 3 - 6, Wob = i * 4 - 8, Roll = i * 14 }));
        yield return K("intro", 10, false, Intro()); yield return K("hit", 16, false, Hit(Guard)); yield return K("spin", 18, false, Spin(Guard, true)); yield return K("stagger", 8, true, Stagger(true)); yield return K("recover", 14, false, Recover(Guard, true));
        yield return K("phase", 12, false, Phase()); yield return K("defeat", 10, false, Defeat());

        yield return K("telegraph_bonk", 12, false, TeleMallet(Guard, true)); yield return K("attack_bonk", 12, false, HitMallet(true));

        Pose low = new() { Drop = 20, Lean = 6, Bend = 16, Head = -14, Grip = new(-29, -21), Foamy = new(-64, -12), Yaw = 65, Axis = 0, L = -3, Sag = -4, Mood = Mood.Angry, Tail = 8, FlagA = -6 };
        yield return K("telegraph_sweep", 12, false, new[] { Mix(Guard, low, .4) with { R = null, L = 0, Yaw = 0, Axis = null, Foamy = new(0, -34), Grip = new(6, -44) }, low with { Drop = 17, Foamy = new(-60, -12) }, low with { Drop = 22, Foamy = new(-67, -12) } }.Concat(Enumerable.Range(0, 5).Select(k => low with { Foamy = new(-64 - k % 2, -12), Grip = new(-29 - k % 2, -21), Head = -14 + k % 2 * 2, Wob = k % 2 * 5, Wind = k }))); 
        Pose crouch = low with { Lean = 0, Bend = 4, Head = -4, Drop = 18, Look = null };
        yield return K("attack_sweep", 14, false, new[] { 115.0, 25, -5, -95, -178, -180 }.Select((deg, i) => Round(crouch, deg, 78, 3, -13, 26, -25) with { Wind = i * 2, Wob = 10 - i * 3, FlagA = i < 5 ? 10 : 0, Roll = i * 30, Turn = i == 5 ? 32 : 90 - deg, R = i == 5 ? null : 2, Front = i is 0 or 1 or 2 or 5, Dirt = i switch { 1 => [(-70, -4, 3)], 2 => [(-60, -5, 3), (70, -3, 2)], 4 => [(66, -4, 3)], _ => [] },
            After = g => { if (i <= 2) Arc(g, 0, -13, 89, 10, 180, i == 0 ? 100 : 10, 9, false); if (i is 3 or 4 or 2) Arc(g, 0, -13, 89, 9, i == 2 ? 20 : 0, i == 2 ? -20 : i == 3 ? -95 : -175, 8); } }));

        Pose lance = new() { Lean = -19, Bend = -7, Head = 18, Grip = new(9, -60), Foamy = new(48, -61), L = -8, R = 3, Tail = 18, Mood = Mood.Angry, Tilt = -7, FlagA = 14 };
        (double, double, double)[] Smoke(int i) => [(-30 - i % 3 * 5, -4 - i % 3 * 2, 5 - i % 3), (-38 - (i + 1) % 3 * 6, -5 - (i + 1) % 3 * 3, 6 - (i + 1) % 3 * 1.3), (-26 - (i + 2) % 3 * 5, -3, 3)];
        yield return K("telegraph_express", 12, false, new[] { Mix(Guard, lance, .45), lance with { Lean = -22, Foamy = new(44, -62), Dirt = [(-26, -3, 3)] } }.Concat(Enumerable.Range(0, 6).Select(k => lance with { Roll = k * 35, Foamy = new(48 + k % 2, -61 + k % 2), Tilt = -7 - k % 2 * 2, Wind = k * 2, Wob = k % 2 * 8 - 4, Dirt = Smoke(k) })));
        yield return K("attack_express", 14, true, Loop(4, (t, i) => new Pose { Lean = 24 + S(t), Bend = 8, Head = -16, Grip = new(37, -52 + S(t)), Foamy = new(72, -50 + S(t)), L = -8, R = 3, Tail = 20, Low = 1.5, Mood = Mood.Angry, Roll = i * 22.5, FlagA = -34 + 5 * S(t), Wind = t, Wob = -14 + 4 * S(t), HelmA = -5, X = -3, Dirt = [(-30 - i * 6, -4 - i, 5 - i), (-30 - (i + 2) % 4 * 6, -4 - (i + 2) % 4, 5 - (i + 2) % 4)], After = g => Lines(g, (-24 - i * 7, -30, 16), (-20 - (i + 2) % 4 * 8, -46, 20), (-26 - (i + 1) % 4 * 8, -62, 14), (58, -72 + i % 2, 12)) }));

        Pose spring = new() { Drop = 23, Head = -20, Bend = -3, Grip = new(15, -49), Foamy = new(12, -11), L = -5, R = 3, Tail = 7, Mood = Mood.Oh, Sag = 0, Flat = 0, Low = 1, HelmA = 2 };
        yield return K("telegraph_pogo", 12, false, new[] { Mix(Guard, spring, .4) with { Foamy = new(26, -30), Drop = 0 }, spring with { Drop = 10, Grip = new(15, -56) }, spring with { Drop = 26, Low = 3, Foamy = new(12, -9) } }.Concat(Enumerable.Range(0, 5).Select(k => spring with { Drop = 23 + k % 2 * 2, Low = 1 + k % 2, Head = -20 + k % 2, Wob = k % 2 * 8, Wind = k }))); 
        yield return K("attack_pogo", 12, true, Loop(4, (t, i) => new Pose { Lift = 21, Drop = 8 + 2 * S(t), Lean = 3 * S(t), Bend = -2 * S(t), Head = 6, Grip = new(10 + S(t), -68), Foamy = new(1, -12), Axis = 0, L = -5, R = 2, Tail = 6, Mood = Mood.Angry, Roll = i * 22.5, Wind = t, FlagA = 8 + 5 * S(t), Wob = 6 * S(t), HelmY = i % 2, After = g => Lines(g) }));
        yield return K("land_pogo", 14, false, new[]
        {
            new Pose { Lift = 9, Drop = 25, Grip = new(16, -52), Foamy = new(2, -7), Low = 5, Axis = 0, L = -5, R = 2, Tail = 6, Mood = Mood.Angry, HelmY = 3, Wob = 16, Dirt = [(-34, -4, 4), (34, -4, 4)], After = g => { Poof(g, -36, -8, 6); Poof(g, 36, -8, 6); } },
            new Pose { Lift = 6, Drop = 28, Grip = new(18, -48), Foamy = new(4, -6), Low = 6, Axis = 0, L = -5, R = 2, Tail = 6, Mood = Mood.Dizzy, HelmY = 1, Wob = -10, Dirt = [(-42, -6, 5), (42, -6, 5), (-32, -3, 3), (32, -3, 3)] },
            new Pose { Lift = 3, Drop = 16, Grip = new(20, -54), Foamy = new(16, -10), Low = 1, Axis = 0, L = -5, R = 2, Tail = 6, Mood = Mood.Dizzy, HelmY = -3, Wob = 6, Dirt = [(-48, -9, 4), (48, -9, 4)] },
            new Pose { Drop = -3, Grip = new(24, -56), Foamy = new(30, -20), L = -5, R = 2, Tail = 8, HelmY = -4, Wob = -5, Dirt = [(-52, -11, 2), (52, -11, 2)] }, Mix(Guard, Rest, .15) with { L = -5, R = 2, Drop = 3, Wob = 3, Tail = 10 }
        });

        Pose coil = new() { Turn = -72, Look = 26, Lean = 5, Bend = -4, Head = 3, Drop = 5, Grip = new(-25, -56), Foamy = new(-58, -54), Axis = 0, Yaw = 60, L = -2, R = 4, Tail = 6, Mood = Mood.Angry, FlagA = 0 };
        yield return K("telegraph_encore", 12, false, new[] { Mix(Guard, coil, .3) with { Axis = null, Yaw = 0, Foamy = new(-6, -36), Grip = new(8, -46), Turn = 4 }, coil with { Turn = -30, Look = 30, Foamy = new(-44, -54), Grip = new(-16, -52) }, coil with { Turn = -50, Foamy = new(-53, -54) }, coil with { Turn = -80, Drop = 8, Foamy = new(-62, -54), Grip = new(-27, -56) } }.Concat(Enumerable.Range(0, 4).Select(k => coil with { Turn = -72 - k % 2 * 6, Foamy = new(-58 - k % 2 * 2, -54), Wob = k % 2 * 8, Wind = k * 2 })));
        yield return K("attack_encore", 14, true, Loop(6, (t, i) => Round(new Pose { Lean = 4 * Math.Cos(t), Bend = -2, Sag = -4, Mood = Mood.Angry }, 180 - i * 60, 58, 4, -52, 28, -54) with { Roll = i * 30, Wob = 14, FlagA = 16, Wind = t, HelmY = -2, After = g => { double d = 180 - i * 60; Arc(g, 0, -52, 69, 11, d + 230, d, 7); } }));
    }

    static IEnumerable<Pose> Intro()
    {
        // rolls in, brakes, plants the mallet like a great sword, chest out; one horn has not heard that the show is over
        Pose roll = Guard with { Lean = 8, Head = -6, Grip = Guard.Grip + new Pt(8, 2), Foamy = Guard.Foamy + new Pt(8, 3), FlagA = -18 };
        for (int i = 0; i < 3; i++) yield return roll with { Roll = i * 40, Wind = i * 2, Wob = i % 2 * 5, After = g => Lines(g, (-28 - i % 2 * 5, -20, 9), (-28 - (i + 1) % 2 * 6, -48, 8)) };
        yield return Guard with { Lean = -13, Bend = -4, Head = -8, Roll = 130, Grip = new(14, -48), Foamy = new(30, -84), FlagA = 16, HelmY = -3, Wob = -12, Mood = Mood.Oh, Dirt = [(27, -3, 3), (-26, -3, 2)] };
        yield return Guard with { Lean = 7, Bend = 4, Head = 10, Roll = 140, HelmY = 1, HelmA = 9, Wob = 10, FlagA = -6, Dirt = [(33, -6, 3)] };
        Pose proud = new() { Lean = -3, Bend = -8, Head = 4, Grip = new(32, -55), Foamy = new(35, -11), R = 0, LTo = new(-15, -42), Tail = 6, HelmA = 0 };
        yield return Mix(Guard, proud, .4) with { LTo = null, Foamy = new(38, -46), Grip = new(28, -76), Drop = -2, R = 0 };
        yield return proud with { Low = 4, Foamy = new(35, -8), Drop = 5, HelmY = 2, Wob = 18, Grip = new(32, -51), Dirt = [(16, -3, 3), (55, -3, 3)] };
        double[] w = { -20, 20, -16, 13, -9, 5, 0 }; for (int i = 0; i < w.Length; i++) yield return proud with { Bend = -8 - (i > 1 ? 1 : 0), Wob = w[i], Wind = i * .9, Low = i == 0 ? -1 : 0 };
    }

    static IEnumerable<Pose> Phase()
    {
        // shakes, boils over, sets the helmet straight, and means it
        (double, double, double)[] Boil(int i) => [(-20 - i, -98 - i * 3, 3 + i * .6), (20 + i, -100 - i * 3, 3 + i * .5), (-4, -112 - i * 2.4, 2.4 + i * .5)];
        Pose hunch = new() { Lean = 2, Bend = 12, Head = 12, Grip = new(33, -46), Foamy = new(40, -12), R = 0, Tail = 6, Drop = 6, Sag = 10, HelmA = 18, HelmX = 3, HelmY = 2 };
        yield return hunch; yield return hunch with { Drop = 9, Mood = Mood.Angry }; for (int i = 0; i < 4; i++) yield return hunch with { Drop = 9 - i, X = i % 2 == 0 ? 2 : -2, Sag = 6 - i * 4, Mood = Mood.Angry, Head = 10 - i * 3, Steam = Boil(i), Wob = i % 2 * 14 - 7, Wind = i * 2 };
        Pose up = hunch with { Bend = -3, Head = -2, Drop = 0, Sag = -4, Mood = Mood.Angry, Grip = new(32, -55), Foamy = new(38, -12), LTo = new(-17, -86) };
        yield return up with { HelmA = 16, Steam = Boil(4) }; yield return up with { HelmA = -5, HelmX = 0, HelmY = -2, LTo = new(-20, -84), Steam = Boil(5) }; yield return up with { HelmA = 0, HelmX = 0, HelmY = 0, LTo = new(-19, -83), Wob = 16, After = g => g.Glint(new(PX + 24, PY - 98), 4, C("FFFFFF"), Gold) };
        Pose mad = Guard with { Mood = Mood.Angry, Drop = 5, Lean = 5, Bend = 3 };
        yield return Mix(up, mad, .6) with { HelmA = 0, HelmX = 0, HelmY = 0, LTo = null, L = null, R = 0, Foamy = new(44, -56), Wob = -10 }; yield return mad with { Drop = 7, Steam = [(-22, -92, 2.6), (30, -92, 2.6)], Wob = 6 }; yield return mad with { Drop = 3, Steam = [(-28, -97, 3), (34, -100, 2.4)] };
    }

    static IEnumerable<Pose> Defeat()
    {
        Pose hit = Hit(Guard).First(), tired = new() { Lean = 3, Bend = 10, Head = 12, Drop = 4, Sag = 10, Slip = 2, R = 0, L = null, Grip = new(36, -48), Foamy = new(47, -12), Tail = 6, Mood = Mood.Dizzy, HelmA = 14, HelmX = 2, HelmY = 2, FlagA = -12 };
        Pt floor = new(66, -11); Pose loose = tired with { R = null, Pick = true, Grip = new(28, -4), Foamy = floor, Axis = 90, Low = 1, Flat = 4 };
        Pt helm = new(-52, -3); (double, double, double)[] none = [];
        yield return hit with { Mood = Mood.Oh }; yield return Mix(hit, tired, .5) with { Mood = Mood.Oh }; yield return tired; yield return tired with { Lean = -5, Bend = 4, Head = -10, HelmA = -16, HelmX = -4, Grip = new(26, -52), Foamy = new(38, -12) };
        // the helmet goes first
        yield return tired with { Lean = -6, Bend = 2, Head = -8, Grip = new(26, -52), Foamy = new(38, -12), Pick = true, HelmAt = new(-32, -84), HelmA = -50, Wob = -12, Mood = Mood.Oh };
        yield return tired with { Lean = -4, Bend = 2, Head = -12, Look = -30, Grip = new(26, -52), Foamy = new(38, -12), Pick = true, HelmAt = new(-46, -42), HelmA = -120, Wob = 12, Mood = Mood.Oh };
        yield return tired with { Lean = -2, Bend = 2, Head = -10, Look = -30, Grip = new(28, -52), Foamy = new(39, -12), Pick = true, HelmAt = helm + new Pt(0, 0), HelmA = 0, Wob = 14, Mood = Mood.Oh, Dirt = [(-74, -3, 3), (-29, -3, 3)] };
        Pose bare = tired with { Pick = true, HelmAt = helm, HelmA = 0, Wob = 0 };
        // then a shoulder, then the mallet
        yield return bare with { Lean = 2, Look = 32, PlateAt = new(-20, -44), PlateA = 30, Wob = -8 }; yield return bare with { PlateAt = new(-26, -9), PlateA = 82, Mood = Mood.Dizzy, Grip = new(36, -40), Foamy = new(56, -12), Dirt = [(-16, -3, 2)] };
        loose = loose with { HelmAt = helm, HelmA = 0, PlateAt = new(-27, -7), PlateA = 88 };
        yield return loose with { Flat = 2, Grip = new(27, -14), Dirt = [(84, -3, 3), (48, -3, 3)] }; yield return loose with { Mood = Mood.Oh, Head = 4 };
        // draws himself up, looks at the winner, and bows
        Pose stand = loose with { Lean = 0, Bend = -3, Head = 0, Drop = 0, Sag = 6, Slip = 0, Mood = Mood.Smirk, FlagA = -6 }; yield return stand; yield return stand with { Sag = 10 };
        Pose bow = stand with { Lean = 8, Bend = 50, Head = 14, Sag = 12, LTo = new(17, -45), FlagA = -26, Slip = 1 }; yield return Mix(stand, bow, .35); yield return Mix(stand, bow, .75); yield return bow with { Bend = 53 }; yield return bow; yield return bow;
    }

    // ---- pictures that only help to judge ----
    public static void Save(string art, string prev)
    {
        Portraits.SaveDummy(art, prev); var all = Samurai().ToDictionary(c => c.Name, c => c.Frames); var pick = new[] { "bonk", "sweep", "express", "pogo", "encore" };
        var o = new PixelCanvas(W * 5, H * 2); o.Fill(C("7F9A98"));
        for (int i = 0; i < 5; i++) { var t = all["telegraph_" + pick[i]]; o.Blit(t[4].C.Silhouette(new(0, 0, 0)), i * W, 0); var k = all["attack_" + pick[i]]; o.Blit(k[1].C.Silhouette(new(0, 0, 0)), i * W, H); }
        o.Upscale(2).SavePng(Path.Combine(prev, "dummy_samurai_telegraphs.png"));
        // One row per clip, so a whole move can be judged at a glance.
        void Rows(string file, IEnumerable<Clip> set) { var l = set.ToList(); int cols = l.Max(c => c.Frames.Count), n = 0; var t = new PixelCanvas(cols * W, l.Count * H); foreach (var c in l) { for (int i = 0; i < c.Frames.Count; i++) { var cell = new PixelCanvas(W, H); cell.Fill(C((i + n) % 2 == 0 ? "12302F" : "173A3A")); cell.Rect(0, H - 8, W, 1, C("2C5E5B")); cell.Blit(c.Frames[i].C, 0, 0); t.Blit(cell, i * W, n * H); } n++; } t.Upscale(2).SavePng(Path.Combine(prev, file + ".png")); }
        Rows("dummy_tutor_rows_2x", Tutor());  Rows("dummy_samurai_rows_story_2x", all.Where(c => c.Key is "intro" or "phase" or "defeat").Select(c => new Clip(c.Key, 0, false, c.Value))); Rows("dummy_samurai_rows_common_2x", all.Where(c => c.Key is "walk" or "turn" or "hit" or "spin" or "stagger" or "recover").Select(c => new Clip(c.Key, 0, false, c.Value))); foreach (string k in pick) Rows($"dummy_samurai_rows_{k}_2x", all.Where(c => c.Key.EndsWith("_" + k)).Select(c => new Clip(c.Key, 0, false, c.Value)));
        foreach (var set in new[] { Tutor(), Samurai() }) foreach (var c in set) for (int i = 0; i < c.Frames.Count; i++)
        {
            int x0 = 999, x1 = -999, y0 = 999; bool red = false; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { var q = c.Frames[i].C.Get(x, y); if (q.A == 0) continue; x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); red |= q == C("FF3B30"); }
            if (c.Name.StartsWith("attack")) Console.WriteLine($"{c.Name}[{i}] left {96 - x0} right {x1 + 1 - 96} top {136 - y0}"); if (red) Console.WriteLine($"TELEGRAPH RED in {c.Name}[{i}]");
        }
    }
}
