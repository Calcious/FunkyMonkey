using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// "He cannot be hurt" barrier. Neutral greys, so ShieldFx can tint it per boss: metal layers with one color, flame layers with another.
/// The frame is 208x192 with the pivot at the boss's feet; the dome stands on the floor.
/// </summary>
public static class Shield
{
    static readonly Rgba W = Rgba.Hex("FFFFFF"), G1 = Rgba.Hex("C8C8C8"), G2 = Rgba.Hex("8C8C8C"), G3 = Rgba.Hex("565656"), Dark = Rgba.Hex("2A2A2A");
    const int Width = 208, Height = 192, Floor = 180;
    const double Cx = 104, Cy = 138, Rx = 80, Ry = 108;

    public static IEnumerable<Effect> All()
    {
        yield return Make("shield_plates", 8, 8, (c, i, _) => Plates(c, 1, i, 1)).With(loop: true);
        yield return Make("shield_flame", 8, 11, (c, i, _) => Flame(c, i, 1)).With(loop: true);

        // Dark hatch behind the boss: lifts him off a busy background and dims the space he is hiding in.
        yield return Make("shield_back", 1, 1, (c, _, _) => c.Shade(0, 0, Width - 1, Floor - 1, (x, y) =>
            Radius(x, y) > .97 ? Rgba.Clear : Mod(x + y, 6) < 3 || Radius(x, y) > .86 ? W : Rgba.Clear)).With(loop: true);

        // Up: plates fly in from outside and slam shut.
        yield return Make("shield_up", 6, 20, (c, i, _) =>
        {
            double[] at = [1.32, 1.2, 1.08, .94, 1.02, 1]; Plates(c, at[i], 0, i < 2 ? .55 : 1);
            if (i >= 3) Outline(c, at[i] - .02, 5 - (i - 3) * 1.5, W);
            if (i < 3) for (int k = 0; k < 16; k++) { double a = -190 + k * 200.0 / 15; Spike(c, On(a, 1.24 - i * .1), a + 180, 0, 13 - i * 2, 3, G1); }
        }).With(unscaled: true, reducedStart: 4);

        // Ripple: one hard wave running round the wall when a hit is refused.
        yield return Make("shield_ripple", 6, 22, (c, i, t) =>
        {
            Outline(c, 1.02 + t * .16, 8 - i * 1.3, i < 2 ? W : i < 4 ? G1 : G2, i < 2 ? 0 : t * .75);
            if (i < 4) Outline(c, .92 - t * .1, 3, G1, .25 + t * .5);
        }).With(unscaled: true, reducedStart: 2);

        // Break: cracks for a beat, then every plate leaves at once.
        yield return Make("shield_break", 10, 18, (c, i, _) =>
        {
            if (i < 2) { Plates(c, 1, 0, 1); for (int k = 0; k < 9; k++) Crack(c, -170 + k * 20, k, i); return; }
            double t = (i - 2) / 7.0;
            for (int k = 0; k < 30; k++)
            {
                if (t > .55 + Hash(k, 91) * .5) continue;
                double a = -196 + k * 212.0 / 29, push = Out(t) * (.16 + Hash(k, 92) * .28); Pt p = On(a, 1 + push) + new Pt(0, t * t * 34);
                double r = (5.5 + Hash(k, 93) * 5) * (1 - t * .55), spin = Hash(k, 94) * 360 + t * 420;
                c.Poly([p + new Pt(r, 0).Rotate(spin), p + new Pt(r * .8, 0).Rotate(spin + 110), p + new Pt(r * .7, 0).Rotate(spin + 220)], k % 4 == 0 ? W : k % 4 == 1 ? G1 : k % 4 == 2 ? G2 : G3);
            }
        }).With(unscaled: true, reducedStart: 1);

        // White motes leaving the wall; tinted at runtime.
        yield return Effect.Make("shield_mote", 8, 8, 4, 8, (c, i, _) => { if (i < 2) Diamond(c, 4, 4, 2 - i, G1); Diamond(c, 4, 4, i == 0 ? 1 : 0, W); });

        // Full color, because it always means the same thing: he is open now.
        yield return Effect.Make("go_now", 224, 224, 9, 18, (c, i, t) =>
        {
            double r = 30 + Out(t) * 78, th = Math.Max(1.5, 9 - i * 1.2);
            Ring(c, 112, 112, r, r, th, i < 2 ? Cream : i < 5 ? Gold : Teal, i < 3 ? 0 : t * .8, 14);
            for (int k = 0; k < 12; k++) Spike(c, new Pt(112, 112), k * 30 + 15, r * .5 + 6, 32 * (1 - t), 6 * (1 - t * .6), k % 2 == 0 ? Cream : Gold); // points in at him
        }).With(unscaled: true, reducedStart: 2);

        // Refused hit: sparks thrown back. Drawn flying right; the game flips it towards the attacker.
        yield return Effect.Make("deflect", 112, 80, 7, 22, (c, i, t) =>
        {
            if (i < 3) { Slashes.Star(c, 22, 40, 20 - i * 5, Cream, Steel); Smear(c, 8, 40, 26 + i * 4, 32 + i * 3, 0, -62, 62, 6 - i, [Cream, Steel, CorePalette.Iron]); }
            for (int k = 0; k < 15; k++)
            {
                double a = (Hash(k, 97) - .5) * 104, d = 14 + Out(t) * (34 + Hash(k, 98) * 46), l = (16 - t * 12) * (.5 + Hash(k, 99) * .6); if (t > .55 + Hash(k, 96) * .5) continue;
                Spike(c, new Pt(22, 40 + t * t * 14), a, d, l, i < 3 ? 3 : 2, k % 3 == 0 ? Cream : k % 3 == 1 ? Lava : Steel);
            }
        }, pivotX: 22).With(unscaled: true);
    }

    static Effect Make(string name, int n, float fps, Action<PixelCanvas, int, double> draw) => Effect.Make(name, Width, Height, n, fps, draw, (int)Cx, Height - Floor);

    /// <summary>Point on the dome. 0 degrees is right, -90 is the top; points below the floor are pulled up to it.</summary>
    static Pt On(double a, double scale) { Pt p = new(Cx + Math.Cos(a * Math.PI / 180) * Rx * scale, Cy + Math.Sin(a * Math.PI / 180) * Ry * scale); return p.Y > Floor ? p with { Y = Floor } : p; }

    static double Radius(int x, int y) { double u = (x + .5 - Cx) / Rx, v = (y + .5 - Cy) / Ry; return Math.Sqrt(u * u + v * v); }

    static void Outline(PixelCanvas c, double scale, double thick, Rgba col, double gap = 0)
    {
        c.Shade(0, 0, Width - 1, Floor - 1, (x, y) =>
        {
            double depth = (scale - Radius(x, y)) * Rx; if (depth < 0 || depth > thick) return Rgba.Clear;
            return Mod(Math.Atan2(y - Cy, x - Cx) / (2 * Math.PI) * 18, 1) < gap ? Rgba.Clear : col;
        });
    }

    /// <summary>Riveted iron segments with open seams. A highlight walks round them so the wall is never still.</summary>
    static void Plates(PixelCanvas c, double scale, int frame, double cover)
    {
        const int n = 18;
        c.Shade(0, 0, Width - 1, Floor - 1, (x, y) =>
        {
            double depth = (scale - Radius(x, y)) * Rx; if (depth is < 0 or > 12) return Rgba.Clear;
            double pos = Mod(Math.Atan2(y - Cy, x - Cx) / (2 * Math.PI) * n, n), seg = pos - Math.Floor(pos); int k = (int)pos;
            if (seg > cover * .88) return Rgba.Clear;
            bool lit = Mod(k - frame * 2, n) < 2;
            if (depth < 1.2) return Dark; // reads against any arena
            if (depth < 3) return lit ? W : G1;
            if (depth > 10.6 || seg < .05 || seg > cover * .88 - .05) return Dark;
            if (Math.Abs(seg - .44) < .07 && depth is > 5 and < 8) return W;
            return lit ? G1 : depth < 6 ? G2 : G3;
        });
    }

    /// <summary>Tongues licking outward from the wall, leaning up as real fire does.</summary>
    static void Flame(PixelCanvas c, int frame, double scale)
    {
        for (int k = 0; k < 34; k++)
        {
            double a = -196 + k * 212.0 / 33, beat = frame / 8.0 + Hash(k, 101), len = 7 + Hash(k, 102) * 9 + Math.Sin(beat * Math.PI * 2) * 6, sway = Math.Sin(beat * Math.PI * 2 + 1.6) * 4;
            Pt b = On(a, scale), up = new(sway, -len * .8), tip = b + new Pt(len, 0).Rotate(a) + up, bend = b + new Pt(len * .7, 0).Rotate(a) + up * .25, side = new Pt(0, 4 + Hash(k, 104) * 3).Rotate(a);
            if (b.Y >= Floor - 1) continue;
            c.Poly([b - side, bend - side * .5, tip, bend + side * .7, b + side], G2);
            c.Poly([b - side * .7, b + (tip - b) * .72, b + side * .7], G1); c.Poly([b - side * .4, b + (tip - b) * .45, b + side * .4], W);
        }
    }

    static void Crack(PixelCanvas c, double a, int k, int i)
    {
        Pt p = On(a, 1.03); for (int s = 0; s < 3 + i * 2; s++) { Pt q = p + new Pt(6, 0).Rotate(a + 180 + (Hash(s, k + 7) - .5) * 110); c.Line(p, q, W); c.Line(p + new Pt(1, 0), q + new Pt(1, 0), W); p = q; }
    }
}
