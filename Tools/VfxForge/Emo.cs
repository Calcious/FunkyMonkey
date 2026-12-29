using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// Emo Owl and what Funky learns from him: long feathers, crescents and thin rings of moonlight. A cut has a clean outer edge and a comb of barbs on the inside (Stroke),
/// loose feathers hang and sink (Drift), and nothing pops: it grows dim and comes apart in slivers (Thin).
/// His own effects are Violet with a Moon white core. Funky's add magenta. Crimson is not used here: it belongs to the arcs and the moon.
/// </summary>
public static class Emo
{
    static readonly Rgba Void = Rgba.Hex("0B0B12"), Night = Rgba.Hex("1A1626"), Raven = Rgba.Hex("2B2240"), Dusk = Rgba.Hex("423359"), Purple = Rgba.Hex("6B4C7F"), Violet = Rgba.Hex("A78BFF"), Moon = Rgba.Hex("D8D4E6"),
        Mist = Rgba.Hex("8A92A6"), Slate = Rgba.Hex("68708A"), White = Rgba.Hex("FFFFFF"), Deep = Rgba.Hex("6A48D8");
    /// <summary>From the bright core to the last barb, once per age: fresh, cooling, nearly gone.</summary>
    static readonly Rgba[][] His = [[White, White, Violet, Deep], [White, Moon, Violet, Deep], [Moon, Violet, Deep, Purple], [Violet, Deep, Purple, Dusk]],
        Mine = [[White, White, Violet, Magenta], [White, Moon, Violet, Magenta], [Moon, Violet, Magenta, Deep], [Violet, Magenta, Purple, Dusk]];
    /// <summary>A feather: light vane, dark vane, shaft.</summary>
    static readonly Rgba[] Black = [Purple, Raven, Violet], Lit = [Moon, Violet, White], Dim = [Violet, Purple, Moon], Pink = [Rgba.Hex("FF8FC4"), Magenta, White];

    public static IEnumerable<Effect> All()
    {
        // ---------- His ----------

        // The face of the sheet between the horns of a moon, two long feathers under it. Size, beat and place as the other marks.
        yield return Effect.Make("mark_emo_owl", 88, 88, 6, 12, (c, i, _) =>
        {
            double k = new[] { 1.06, 1.02, 1, 1, 1, 1 }[i]; Pt m = new(44, 42); var a = new PixelCanvas(88, 88);
            Sickle(a, m + new Pt(0, 1), 33 * k, 28 * k, new(0, -9), i == 0 ? White : Violet, i == 0 ? White : Moon);
            foreach (int s in new[] { -1, 1 }) Feather(a, m + new Pt(s * 4, 26), m + new Pt(s * (26 + (i > 3 ? 1 : 0)), 41), 5.5, s * 3, i == 0 ? Lit : Dim);
            a.Outline(Void, true); if (i is > 0 and < 5) a.Outline(Deep);
            var h = new PixelCanvas(88, 88); Face(h, m, 46 * k); if (i == 0) h = h.Silhouette(Moon); h.Outline(Void, true); h.Outline(i == 0 ? Violet : Moon, true); h.Outline(Void); a.Blit(h, 0, 0);
            if (i == 5) Thin(a, .42, 3); c.Blit(a, 0, 0);
        }).With(reducedStart: 1);

        // Contact: a slim star with a crescent swung round it. 45 px to each side.
        yield return Effect.Make("hit_owl", 120, 120, 7, 24, (c, i, t) =>
        {
            Pt m = new(60, 60); double[] from = [0, 0, .1, .32, .54, .72, .86]; int age = Math.Min(3, i / 2);
            Cut(c, q => m + new Pt(40, 0).Rotate(-215 + q * 250), from[i], 1, v => (13 - i * 1.4) * Belly(v, .62), His[age], 5, i > 2 ? .12 * (i - 2) : 0);
            if (i < 5) LongStar(c, m, new[] { 40, 45, 38, 26, 13 }[i], new[] { 9, 8, 6, 4.4, 3 }[i], -14, i == 0 ? White : Violet, White);
            Drift(c, m, t, 6, 14, 48, 9, 7, 10);
        }).With(unscaled: true, reducedStart: 2);

        // THE signal. A thin ring closes in on a spark that runs along the blade; when they meet, the blow falls. Exactly 0.3 s, 77 px wide.
        yield return Effect.Make("owl_glint", 88, 88, 9, 30, (c, i, _) =>
        {
            Pt m = new(44, 44); double r = new[] { 38, 36.5, 34, 30.5, 26.5, 21.5, 16, 10, 0 }[i], run = (i - 8) * 3.4; Pt d = new Pt(1, 0).Rotate(-24), star = m + d * run;
            var a = new PixelCanvas(88, 88); if (r > 0) { Ring(a, m.X, m.Y, r + 1, r + 1, 3.4, Violet); Ring(a, m.X, m.Y, r, r, 1.8, White); }
            foreach (int k in new[] { 0, 1, 2, 3 }) if (r > 12) Spike(a, m, k * 90 + 45, r - 9, 10, 4, White); // four ticks point inwards
            Spike(a, star, 156, 0, 20 + i * 2, 4.5, Violet); Spike(a, star, 156, 0, 13 + i * 2, 2.6, White);
            double s = i == 8 ? 41 : 13 + i * 2.1; LongStar(a, star, s, i == 8 ? 13 : 6 + i * .5, 0, Violet, White); a.Outline(Void); c.Blit(a, 0, 0);
        });

        // Everything holds its breath: feathers hang round him and hardly stir. 96 px wide. Loops.
        yield return Effect.Make("owl_hold", 112, 112, 8, 6, (c, i, _) =>
        {
            Pt m = new(56, 56); double w = i * Math.PI / 4;
            for (int k = 0; k < 9; k++) // never in front of his face or his blade: they keep to a ring
            {
                Pt p = m + new Pt(33 + Hash(k, 21) * 11, 0).Rotate(k * 40 + Hash(k, 22) * 16); p += new Pt(0, Math.Round(Math.Sin(w + k * 1.9)) * .8);
                double deg = -70 + Hash(k, 23) * 100, len = 13 + Hash(k, 24) * 8; Pt u = new Pt(len / 2, 0).Rotate(deg); var a = new PixelCanvas(112, 112);
                Feather(a, p - u, p + u, 3.6, 2.2, (k + 0) % 3 == 0 ? Lit : Dim); a.Outline(Void); c.Blit(a, 0, 0);
            }
            for (int k = 0; k < 8; k++) if ((i + k * 3) % 8 < 3) { Pt p = m + new Pt(24 + Hash(k, 25) * 26, 0).Rotate(k * 45 + 20); c.Rect((int)p.X, (int)p.Y, 1, 1, (i + k * 3) % 8 == 1 ? White : Violet); }
        }).With(loop: true);

        // Two eyes in the dark. They open, look, narrow once, and are all there is to see of him. 1.6 units wide. Loops while he waits.
        yield return Effect.Make("owl_eyes", 64, 40, 10, 10, (c, i, _) => Eyes(c, new(32, 20), i)).With(loop: true);

        // Somebody could not wait: what hung in the air is knocked outwards. 58 px to each side.
        yield return Effect.Make("silence_broken", 144, 144, 10, 24, (c, i, t) =>
        {
            Pt m = new(72, 72); double go = Out(t);
            if (i < 7) { var a = new PixelCanvas(144, 144); double r = 26 + go * 34, w = Math.Max(1.4, 7 - i); Ring(a, m.X, m.Y, r, r, w, i < 2 ? White : i < 4 ? Violet : Deep, i * .09, 13, .2); if (i > 0) Ring(a, m.X, m.Y, r - 1, r - 1, w * .45, White, i * .09, 13, .2); a.Outline(Void); c.Blit(a, 0, 0); }
            if (i < 4) LongStar(c, m, 46 - i * 9, 13 - i * 2.4, 45, i == 0 ? White : Violet, White); if (i < 4) LongStar(c, m, 34 - i * 6, 9 - i * 2, 0, i == 0 ? White : Moon, White);
            for (int k = 0; k < 14; k++)
            {
                double far = 22 + go * (24 + Hash(k, 31) * 14), len = (18 + Hash(k, 32) * 8) * (1 - t * .5), deg = k * 25.7 + Hash(k, 33) * 12; if (t > .7 + Hash(k, 34) * .3) continue;
                Pt p = m + new Pt(far, 0).Rotate(deg), u = new Pt(len / 2, 0).Rotate(deg + t * (k % 2 == 0 ? 60 : -60)); var a = new PixelCanvas(144, 144); Feather(a, p - u, p + u, 4.4 * (1 - t * .4), 2, i == 0 ? Lit : k % 3 == 0 ? Lit : Dim); a.Outline(Void); c.Blit(a, 0, 0);
            }
        }).With(unscaled: true, reducedStart: 1);

        // His quiet cut: low, long, thin. 160 px, the belly of the arc towards the floor.
        yield return Effect.Make("wing_cut", 184, 80, 8, 26, (c, i, _) =>
        {
            double[] from = [0, 0, .06, .24, .44, .62, .77, .88]; Pt At(double q) => new(12 + q * 160, 30 + Math.Sin(q * Math.PI * .92) * 22 - q * 4);
            Cut(c, At, from[i], i == 0 ? .92 : 1, v => (15 - i * 1.4) * Belly(v, .7), His[Math.Min(3, i / 2)], 11, Math.Max(0, i - 3) * .12, -1);
            if (i > 1) Cut(c, q => At(q) + new Pt(-6, -13 - i), Math.Min(.9, from[i] + .1), .82, v => 2.6 * Belly(v, .5), His[3], 12, Math.Max(0, i - 4) * .2, -1, 0);
            Along(c, At, i / 7.0, 7, -16, 13);
        }).With(reducedStart: 1);

        // He falls as a feather: a streak from the upper left to the lower right, 160 px across.
        yield return Effect.Make("feather_fall", 184, 184, 8, 26, (c, i, _) =>
        {
            double[] from = [.25, 0, .16, .36, .54, .7, .82, .91]; Pt At(double q) => new(14 + q * 156, 12 + q * 158 - Math.Sin(q * Math.PI) * 16);
            Cut(c, At, from[i], 1, v => (17 - i * 1.6) * Belly(v, .8), His[Math.Min(3, i / 2)], 15, Math.Max(0, i - 3) * .13);
            if (i > 0) foreach (int s in new[] { -1, 1 }) Cut(c, q => At(q) + new Pt(s * 11, -s * 11), Math.Min(.9, from[i] + .16), .84, v => 2.8 * Belly(v, .6), His[Math.Min(3, 1 + i / 2)], 16 + s, Math.Max(0, i - 3) * .2, 1, 0);
            Along(c, At, i / 7.0, 7, 20, 17);
        }).With(reducedStart: 1);

        // The blade goes into the floor. 64 px to each side. Pivot on the floor.
        yield return Effect.Make("feather_land", 160, 128, 10, 22, (c, i, t) => Land(c, new(80, 114), i, 10, t, 60, 92, 9, 41), pivotY: 14).With(reducedStart: 1);

        // The lament: three flat rings of light, as wide as they reach: 2, 3.5 and 5 units to each side.
        yield return Effect.Make("lament_ring_small", 144, 64, 7, 26, (c, i, _) => Halo(c, new(72, 32), 64, 18, i, 7, 10, His, 51)).With(reducedStart: 1);
        yield return Effect.Make("lament_ring", 244, 84, 8, 26, (c, i, _) => Halo(c, new(122, 42), 112, 27, i, 8, 13, His, 53)).With(reducedStart: 1);
        yield return Effect.Make("lament_ring_big", 340, 104, 9, 26, (c, i, _) => Halo(c, new(170, 52), 160, 36, i, 9, 15, His, 57)).With(reducedStart: 1);

        // A swoop of the waltz: an open crescent, 58 px to each side.
        yield return Effect.Make("waltz_cut", 144, 128, 8, 26, (c, i, _) => Swoop(c, new(60, 64), 54, 46, -128, 196, i, 15, His, 61)).With(reducedStart: 1);

        // Two cuts through one point. 64 px to each side.
        yield return Effect.Make("goodbye_x", 168, 160, 9, 24, (c, i, _) => Cross(c, new(84, 80), 64, 54, i, 9, 11, His, 71)).With(reducedStart: 1);

        // The end of the last song. 112 px to each side, all of it on the second frame. Pivot on the floor.
        yield return Effect.Make("song_land", 264, 184, 13, 22, (c, i, t) =>
        {
            Pt m = new(132, 168); if (i < 11) { double r = 60 + Out(t) * 56; var a = new PixelCanvas(264, 184); Ring(a, m.X, m.Y, r, r, Math.Max(1.6, 7 - i * .6), i < 2 ? White : i < 5 ? Violet : Deep, i * .06, 17, .1); Floor(a, m.Y + 2); Thin(a, Math.Max(0, i - 6) * .14, 82); a.Outline(Void); c.Blit(a, 0, 0); }
            Land(c, m, i, 13, t, 108, 142, 15, 81);
        }, pivotY: 16).With(reducedStart: 2);

        // A bell he hears: three rings of sound run out of it. 144 px to each side; the middle stays free.
        yield return Effect.Make("bell_wave", 304, 304, 13, 20, (c, i, t) =>
        {
            Pt m = new(152, 152); if (i < 3) LongStar(c, m, 54 - i * 14, 12 - i * 3, 0, i == 0 ? White : Violet, White);
            for (int k = 0; k < 3; k++)
            {
                double u = t * 1.32 - k * .16; if (u is <= 0 or > 1) continue; double r = 16 + Out(u) * 128, w = Math.Max(1.6, (k == 0 ? 7 : 4.6) * (1 - u * .8)); var a = new PixelCanvas(304, 304);
                Ripple(a, m, r, w, u < .3 ? White : u < .65 ? Moon : Mist, u < .65 ? Violet : Slate, i * .8 + k, Math.Max(0, u - .55) * 1.6); a.Outline(Void); c.Blit(a, 0, 0);
            }
        }).With(reducedStart: 1);

        // The same bell with nobody in the air: one small, sad ring that droops. 32 px to each side.
        yield return Effect.Make("bell_dull", 80, 80, 7, 16, (c, i, t) =>
        {
            Pt m = new(40, 36); double r = 12 + Out(t) * 18; Ring(c, m.X, m.Y + t * 6, r, r * (1 - t * .25), Math.Max(1.2, 3 - i * .35), i < 3 ? Mist : Slate, .16 + t * .5, 7, .1 + t * .1);
            for (int k = 0; k < 3; k++) if (i > 0) c.Rect((int)(m.X - 9 + k * 9), (int)(m.Y + 10 + t * (14 + k * 4)), 2, 2, i < 4 ? Mist : Slate);
        });

        // A moth is gone: two pale wings and a breath of dust. 22 px to each side.
        yield return Effect.Make("moth_dust", 56, 56, 7, 18, (c, i, t) =>
        {
            Pt m = new(28, 27); Rgba pale = Rgba.Hex("F3EEF8"); if (i < 2) LongStar(c, m, 17 - i * 5, 6 - i * 2, 45, Violet, White);
            Cloud(c, Enumerable.Range(0, 7).Select(k => { Pt p = m + new Pt(4 + Out(t) * (6 + Hash(k, 91) * 8), 0).Rotate(k * 51 + 10) + new Pt(0, t * 5); return (p.X, p.Y, (3.6 + Hash(k, 92) * 2) * (1 - t * .9)); }), pale, Moon, Mist);
            foreach (int s in new[] { -1, 1 }) if (i < 6) { Pt p = m + new Pt(s * (6 + t * 11), -2 + t * t * 18), u = new Pt(6, 0).Rotate(s < 0 ? 200 - t * 80 : -20 + t * 80); var a = new PixelCanvas(56, 56); a.Poly([p, p + u + new Pt(0, -4), p + u * 1.2, p + u * .6 + new Pt(0, 5)], pale); a.Rect((int)(p.X + u.X * .6), (int)(p.Y + u.Y * .6), 2, 2, Purple); a.Outline(Void); c.Blit(a, 0, 0); }
            for (int k = 0; k < 9; k++) if (t < .5 + Hash(k, 93) * .5) { Pt p = m + new Pt(8 + Out(t) * 14, 0).Rotate(k * 40 + 5) + new Pt(0, t * 6); c.Rect((int)p.X, (int)p.Y, 1, 1, k % 2 == 0 ? pale : Violet); }
        });

        // Two fingers on a wick: the last spark, then a curl of smoke. 38 px high. Pivot on the wick.
        yield return Effect.Make("candle_out", 40, 56, 10, 14, (c, i, t) =>
        {
            Pt m = new(20, 50); double top = Math.Min(1, .3 + i * .14), low = Math.Max(0, i - 4) * .17; var a = new PixelCanvas(40, 56);
            Pt At(double q) { double curl = Math.Max(0, q - .66) / .34; return curl > 0 ? m + new Pt(4 - Math.Cos(curl * 5 + 1.2) * 5, -30 - Math.Sin(curl * 5 + 1.2) * 5) : m + new Pt(Math.Sin(q * 8 - i * .5) * (1 + q * 6), -q * 40); }
            for (double q = low; q < top; q += .008) { double z = (1 + q * 1.7) * (1 - t * .4); a.Ellipse(At(q), z, z, q > top - .2 ? Mist : q > top - .45 ? Moon : Mist); }
            Thin(a, Math.Max(0, i - 6) * .2, 95); a.Outline(Raven); c.Blit(a, 0, 0);
            if (i < 3) { c.Ellipse(m, 3 - i, 3 - i, i == 0 ? Gold : Ember); if (i == 0) c.Rect(19, 49, 2, 2, White); }
        }, pivotY: 6);

        // He is gone, or was struck out of the air: only feathers. 48 px to each side.
        yield return Effect.Make("owl_feathers", 128, 128, 12, 18, (c, i, t) => Burst(c, new(64, 60), t, i, 17, 46, [Black, Dim, Black, Lit], 101)).With(reducedStart: 0);

        // ---------- Funky's ----------

        // Silent Wing: a line as thin as a hair, and then the cut it always was. 144 px. Pivot left center.
        yield return Effect.Make("late_cut", 168, 80, 9, 28, (c, i, _) =>
        {
            Pt At(double q) => new(12 + q * 144, 44 - Math.Sin(q * Math.PI) * 7); double[] open = [.09, .8, 1, .9, .72, .55, .4, .28, .18], from = [0, 0, 0, .06, .2, .36, .54, .7, .84];
            if (i == 0) { for (double q = 0; q < 1; q += .004) { Pt p = At(q); c.Rect((int)p.X, (int)p.Y + 1, 1, 1, Magenta); } for (double q = 0; q < 1; q += .004) { Pt p = At(q); c.Rect((int)p.X, (int)p.Y - 1, 1, 2, White); } LongStar(c, At(1), 12, 4, 0, Violet, White); return; }
            Cut(c, At, from[i], 1, v => 25 * open[i] * Belly(v, .55), Mine[Math.Min(3, i / 2)], 111, Math.Max(0, i - 4) * .12);
            Along(c, At, i / 8.0, 8, -14, 113, true);
        }, pivotX: 12, pivotY: 38).With(reducedStart: 2);

        // Falling Feather: down like a dropped letter knife, a star where it goes in. 128 px across.
        yield return Effect.Make("quill_drop", 152, 152, 8, 26, (c, i, _) =>
        {
            double[] from = [.2, 0, .18, .4, .58, .72, .84, .92]; Pt At(double q) => new(12 + q * 122, 10 + q * 124 - Math.Sin(q * Math.PI) * 14);
            Cut(c, At, from[i], 1, v => (15 - i * 1.4) * Belly(v, .8), Mine[Math.Min(3, i / 2)], 121, Math.Max(0, i - 3) * .13);
            if (i > 0) Cut(c, q => At(q) + new Pt(10, -10), Math.Min(.9, from[i] + .14), .84, v => 2.8 * Belly(v, .6), Mine[Math.Min(3, 1 + i / 2)], 122, Math.Max(0, i - 3) * .2, 1, 0);
            if (i < 5) LongStar(c, At(1), 17 - i * 3, 6 - i, 45, i == 0 ? White : Magenta, White); Along(c, At, i / 7.0, 7, 17, 123, true);
        }).With(reducedStart: 1);

        // Moonlit Lament: three flat rings, each a voice lower than the one before. 96, 147 and 205 px wide.
        yield return Effect.Make("lament_small", 112, 52, 7, 26, (c, i, _) => Halo(c, new(56, 26), 48, 14, i, 7, 9, Mine, 131)).With(reducedStart: 1);
        yield return Effect.Make("lament_mid", 164, 68, 8, 26, (c, i, _) => Halo(c, new(82, 34), 73, 20, i, 8, 11, Mine, 135)).With(reducedStart: 1);
        yield return Effect.Make("lament_big", 224, 88, 9, 26, (c, i, _) => Halo(c, new(112, 44), 102, 28, i, 9, 14, Mine, 139)).With(reducedStart: 1);

        // Midnight Waltz: the partner, made of feathers and only there while he dances. 77 px high. Loops. Pivot on the floor.
        yield return Effect.Make("waltz_partner", 80, 92, 8, 11, (c, i, _) => Partner(c, new(40, 84), i), pivotY: 6).With(loop: true);

        // Her two cuts: one from below, one round the back. 48 px to each side.
        yield return Effect.Make("waltz_a", 120, 112, 8, 26, (c, i, _) => Swoop(c, new(52, 56), 45, 41, 74, -190, i, 13, Mine, 141, -1)).With(reducedStart: 1);
        yield return Effect.Make("waltz_b", 136, 112, 8, 26, (c, i, _) => Swoop(c, new(68, 56), 48, 36, -190, 214, i, 13, Mine, 145)).With(reducedStart: 1);

        // Final Goodbye: one stroke from the upper left to the lower right. Mirrored it is the other half of the X. 115 px.
        yield return Effect.Make("goodbye_cut", 136, 124, 7, 28, (c, i, _) =>
        {
            double[] from = [0, 0, .16, .38, .58, .76, .88]; Pt At(double q) => new(12 + q * 112, 12 + q * 100 - Math.Sin(q * Math.PI) * 9);
            Cut(c, At, from[i], i == 0 ? .9 : 1, v => (13 - i * 1.4) * Belly(v, .68), Mine[Math.Min(3, i / 2)], 151, Math.Max(0, i - 3) * .15); Along(c, At, i / 6.0, 5, 14, 152, true);
        }).With(reducedStart: 1);

        // And what he left hanging in the air closes behind his back: the big X of feathers. 96 px to each side.
        yield return Effect.Make("goodbye_late", 224, 208, 12, 24, (c, i, t) =>
        {
            Pt m = new(112, 104); var x = new PixelCanvas(224, 208);
            foreach (int s in new[] { -1, 1 }) foreach (int k in new[] { -1, 1 }) // two feathers to an arm, tip outwards, gliding apart when it is over
            {
                Pt d = new(s * k * .78, k * .63); double slide = Math.Max(0, i - 3) * 2.2, len = 94 * (i == 0 ? .9 : 1) * (1 - Math.Max(0, i - 6) * .06); Feather(x, m + d * (4 + slide), m + d * (len + slide), 15 * (1 - Math.Max(0, i - 4) * .1), s * 7, i == 0 ? [White, White, White] : i < 3 ? Lit : k * s > 0 ? Pink : Dim);
            }
            Thin(x, Math.Max(0, i - 5) * .14, 161); x.Outline(i < 3 ? Magenta : Void); x.Outline(Void); c.Blit(x, 0, 0);
            if (i < 7) Cross(c, m, 92, 74, i, 7, 9, Mine, 163, false); if (i < 5) LongStar(c, m, 44 - i * 8, 12 - i * 2, 0, i == 0 ? White : Magenta, White);
            Drift(c, m, t, 13, 30, 80, 12, 165, 26, true);
        }).With(reducedStart: 2);

        // Shadow Glide: where he was a moment ago there are only feathers. 96 px behind him, x -96..0. Loops. Pivot right center.
        yield return Effect.Make("glide_shadow", 112, 72, 6, 18, (c, i, _) => Shadow(c, i), pivotX: 104, pivotY: 36).With(loop: true);

        // And there he is again. 32 px to each side.
        yield return Effect.Make("glide_out", 84, 84, 8, 22, (c, i, t) =>
        {
            Pt m = new(42, 42); if (i < 5) { var a = new PixelCanvas(84, 84); double r = 13 + Out(t) * 20; Ring(a, m.X, m.Y, r, r, Math.Max(1.4, 5 - i), i < 2 ? White : Violet, i * .1, 9, .3); a.Outline(Void); c.Blit(a, 0, 0); }
            Burst(c, m, t, i, 10, 28, [Dim, Black, Pink, Dim], 171, .72);
        }).With(reducedStart: 1);

        // Long Pause: a pool of moonlight round his feet. It says: the next one is a big one. Quiet, 70 px wide. Loops. Pivot on the floor.
        yield return Effect.Make("long_pause_aura", 88, 52, 8, 9, (c, i, _) => Pool(c, new(44, 42), i), pivotY: 10).With(loop: true);

        // ---------- The Raven Quill ----------

        // A long black feather with a cut nib, ink still on it. It flies to the right; it hangs still, so it only shimmers.
        yield return Effect.Make("hand_raven_quill", 50, 20, 6, 12, (c, i, _) =>
        {
            var a = new PixelCanvas(48, 18); Feather(a, new(36, 9.5), new(6, 8), 6.4, -1.6, [Violet, Dusk, Moon]); a.Limb(new(33, 9.4), new(40, 9.6), 1.1, 1, Moon); a.Poly([new(39, 8), new(45, 9.6), new(39, 11.4)], Gold); a.Rect(41, 9, 4, 1, White);
            int at = i * 7 - 2; for (int y = 0; y < 18; y++) for (int x = 0; x < 36; x++) if (a.Get(x, y).A > 0 && 38 - x + y / 2 >= at && 38 - x + y / 2 <= at + 2 && i > 0) a.Set(x, y, White);
            a.Outline(Void); a.Outline(i % 2 == 0 ? Violet : Moon); c.Blit(a, 1, 1);
        }, pivotX: 25, pivotY: 10).With(loop: true);

        // It has made up its mind: a small ring closes and the feather turns. 21 px to each side.
        yield return Effect.Make("quill_turn", 48, 48, 7, 24, (c, i, t) =>
        {
            Pt m = new(24, 24); double r = 20 - Out(t) * 14; if (i < 5) { Ring(c, m.X, m.Y, r + 1, r + 1, 3, Deep, .12, 6, i * .12); Ring(c, m.X, m.Y, r, r, 1.5, i < 2 ? White : Moon, .12, 6, i * .12); }
            double z = new[] { 5, 8, 12, 19, 15, 9, 4 }[i]; LongStar(c, m, z, z * .34, i * 12, i < 3 ? Violet : Magenta, White); for (int k = 0; k < 4; k++) if (i > 2) { Pt p = m + new Pt(8 + (i - 2) * 3, 0).Rotate(k * 90 + 40); c.Rect((int)p.X, (int)p.Y, i > 4 ? 1 : 2, i > 4 ? 1 : 2, k % 2 == 0 ? Violet : Moon); }
        }).With(reducedStart: 0);
    }

    // ---- bigger pictures ----

    /// <summary>Big round violet eyes under heavy lids, slit pupils, and a dithered glow round each.</summary>
    static void Eyes(PixelCanvas c, Pt m, int i)
    {
        double open = i == 7 ? .45 : i == 6 || i == 8 ? .8 : 1, breath = Math.Sin(i * Math.PI / 5) * .5 + .5;
        foreach (int s in new[] { -1, 1 })
        {
            Pt e = m + new Pt(s * 13, 0);
            for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { double r = (new Pt(x + .5, y + .5) - e).Length; if (r > 9 && r < 17 + breath && PixelCanvas.Bayer(x, y) < (18 - r) * .055) c.Set(x, y, r < 12.5 ? Violet : Deep); }
            var a = new PixelCanvas(c.Width, c.Height);
            a.Ellipse(e, 9, 9 * open, Violet); a.Ellipse(e, 7, 7 * open, Moon); a.Ellipse(e, 5.4, 5.4 * open, White); a.Ellipse(e, 1.8, 5 * open, Void);
            for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) if (y < e.Y - 4 * open + (x - e.X) * s * .34) a.Erase(x, y); // the lids slope outwards: sad, not angry
            a.Outline(Void); c.Blit(a, 0, 0);
        }
    }

    /// <summary>A blade or a body comes down: feathers stand up like a crown, a light runs along the floor.</summary>
    static void Land(PixelCanvas c, Pt m, int i, int n, double t, double half, double tall, int count, int seed)
    {
        double rise = new[] { .74, 1, 1, .95, .86, .74, .6, .46, .32, .2, .1, .04, 0 }[Math.Min(12, i * 13 / n)], late = Math.Max(0, i * 13.0 / n - 5) * .11; int age = Math.Min(3, i * 6 / n);
        if (i < n - 2) { var f = new PixelCanvas(c.Width, c.Height); double wide = half * (i == 0 ? .8 : .92 + Out(t) * .08), z = Math.Max(1, 5 - i * 5.0 / n); f.Ellipse(m + new Pt(0, 1), wide, z + 1.4, i < 2 ? Violet : Deep); f.Ellipse(m + new Pt(0, 1), wide * .86, z, i < 3 ? White : i < 6 ? Moon : Violet); Thin(f, late, seed + 1); f.Outline(Void); c.Blit(f, 0, 0); }
        var a = new PixelCanvas(c.Width, c.Height);
        foreach (int k in Enumerable.Range(0, count).OrderByDescending(k => Math.Abs(k - (count - 1) / 2.0)))
        {
            double q = k * 2.0 / (count - 1) - 1, h = tall * rise * (1 - Math.Abs(q) * .55) * (.74 + Hash(k, seed) * .26), w = half / count * 1.5; if (h < 8) continue; if (Math.Abs(q) < .1) h *= .8;
            Pt root = new(m.X + q * half * .5, m.Y + 3), tip = new(m.X + q * half * (.92 + t * .06), m.Y - h); var one = new PixelCanvas(c.Width, c.Height);
            Feather(one, root, tip, w, q * 9, i == 0 ? [White, White, White] : i < 3 ? k % 2 == 0 ? Lit : Dim : i < n / 2 ? Dim : Black); one.Outline(i == 0 ? Violet : Void); a.Blit(one, 0, 0);
        }
        Thin(a, late, seed + 2); Floor(a, m.Y + 3); c.Blit(a, 0, 0);
        if (i > 0) { var d = new PixelCanvas(c.Width, c.Height); Drift(d, m - new Pt(0, tall * .4), t, count + 2, half * .3, half * .92, 12, seed + 3, tall * .42); Floor(d, m.Y + 2); c.Blit(d, 0, 0); }
    }

    /// <summary>A flat ring seen from the side. The front is thick, the back thin; it opens fast, then thins out into barbs.</summary>
    static void Halo(PixelCanvas c, Pt m, double rx, double ry, int i, int n, double w, Rgba[][] cols, int seed)
    {
        double open = new[] { .72, .94, 1, 1, 1, 1, 1, 1, 1 }[i], t = i / (n - 1.0), turn = i * 26; int age = Math.Min(3, i * 5 / n); Pt At(double q) { double g = (turn + q * 360) * Math.PI / 180; return m + new Pt(Math.Cos(g) * rx * open, Math.Sin(g) * ry * open); }
        for (int half = 0; half < 2; half++) // the far side first
        {
            var a = new PixelCanvas(c.Width, c.Height); Stroke(a, At, 0, 1, v => { double near = Math.Sin((turn + v * 360) * Math.PI / 180) * .5 + .5; return Math.Max(1.1, w * (.22 + near * .78) * (1 - t * .62)); }, cols[age], seed, 1, .9);
            for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) if (y < m.Y == (half == 1)) a.Erase(x, y);
            Thin(a, Math.Max(0, t - .45) * 1.1, seed + 1); a.Outline(Void); c.Blit(a, 0, 0);
        }
        if (i > 0) for (int k = 0; k < 7; k++) { if (t > .6 + Hash(k, seed + 2) * .4) continue; double g = k * 51.4 + turn * .5; Pt p = m + new Pt(Math.Cos(g * Math.PI / 180) * rx * (.94 + t * .06), Math.Sin(g * Math.PI / 180) * ry - 2 + t * 5); Loose(c, p, g + 100 + t * 90, 9 - t * 3, cols == Mine && k % 2 == 0 ? Pink : Dim); }
    }

    static void Swoop(PixelCanvas c, Pt m, double rx, double ry, double a0, double span, int i, double w, Rgba[][] cols, int seed, int side = 1)
    {
        double[] from = [0, 0, .1, .28, .46, .62, .76, .88]; Pt At(double q) { double g = (a0 + q * span) * Math.PI / 180; return new(m.X + Math.Cos(g) * rx, m.Y + Math.Sin(g) * ry); }
        Cut(c, At, from[i], i == 0 ? .88 : 1, v => w * (1 - i * .09) * Belly(v, .68), cols[Math.Min(3, i / 2)], seed, Math.Max(0, i - 3) * .13, side); Along(c, At, i / 7.0, 7, -12 * side, seed + 1, cols == Mine);
    }

    static void Cross(PixelCanvas c, Pt m, double rx, double ry, int i, int n, double w, Rgba[][] cols, int seed, bool star = true)
    {
        double t = i / (n - 1.0), from = Math.Max(0, t - .3) * .9; int age = Math.Min(3, i * 5 / n);
        foreach (int s in new[] { -1, 1 }) Cut(c, q => m + new Pt((q * 2 - 1) * rx * s, (q * 2 - 1) * ry - Math.Sin(q * Math.PI) * 5), from, i == 0 ? .94 : 1, v => w * (1 - t * .6) * Belly(v, .5), cols[age], seed + s, Math.Max(0, t - .45) * .9, s);
        if (star && i < 5) LongStar(c, m, 36 - i * 6, 10 - i * 1.8, 0, i == 0 ? White : cols == Mine ? Magenta : Violet, White); if (star) Drift(c, m, t, 9, 16, rx * .9, 11, seed + 3, 16, cols == Mine);
    }

    /// <summary>A dancer who is not there: a gown of long feathers that swings, a narrow waist, one hand up in his and one held out.</summary>
    static void Partner(PixelCanvas c, Pt m, int i)
    {
        double w = i * Math.PI / 4, sway = Math.Sin(w); Pt hip = m + new Pt(sway * 1.6, -38), neck = hip + new Pt(-sway * 1.2 + 2, -20), head = neck + new Pt(-1 + sway, -9);
        void One(Action<PixelCanvas> draw, Rgba edge) { var a = new PixelCanvas(c.Width, c.Height); draw(a); a.Outline(edge); c.Blit(a, 0, 0); }
        foreach (int k in new[] { 0, 8, 1, 7, 2, 6, 3, 5, 4 }) // the gown opens to one side and then to the other
        {
            double q = (k - 4) / 4.0, swing = Math.Sin(w - Math.Abs(q) * .9) * 7; Pt tip = new(m.X + q * 25 + swing, m.Y - 2 - Math.Abs(q) * 9 - Math.Abs(swing) * .3);
            One(a => Feather(a, hip + new Pt(q * 3, -4), tip, 6.2, q * -6, k % 4 == 0 ? Dim : k % 2 == 0 ? [Violet, Dusk, Moon] : Black), Void);
        }
        One(a => { Feather(a, neck + new Pt(1, 2), neck + new Pt(19, -8 + sway * 2), 3.6, -3, Dim); Feather(a, neck + new Pt(-1, 2), neck + new Pt(-20, 3 - sway * 3), 3.6, 3, Dim); }, Void); // sleeves
        One(a => { a.Poly([hip + new Pt(-4, 0), neck + new Pt(-5, 1), neck + new Pt(5, 1), hip + new Pt(4, 0)], Dusk); a.Limb(neck + new Pt(-3, 4), hip + new Pt(-2, -2), 1.2, 1, Violet); a.Limb(neck, head, 1.8, 1.8, Purple); a.Rect((int)neck.X, (int)neck.Y + 5, 2, 2, Magenta); }, Void);
        One(a => { a.Ellipse(head, 5, 5.6, Moon); a.Poly([head + new Pt(-6, 2), head + new Pt(-6, -5), head + new Pt(-1, -8), head + new Pt(5, -5), head + new Pt(0, -2), head + new Pt(-2, 5)], Dusk); Feather(a, head + new Pt(-3, -5), head + new Pt(-15, -8 + sway * 2), 2.6, -2, Black); }, Void);
        for (int k = 0; k < 5; k++) { double v = Mod(k * .2 + i / 8.0, 1); Loose(c, m + new Pt((k % 2 == 0 ? -1 : 1) * (22 + Math.Sin(v * 6 + k) * 6), -56 + v * 50), v * 200 + k * 60, 7 * Math.Sin(v * Math.PI), k % 2 == 0 ? Pink : Dim); }
    }

    /// <summary>Feathers streaming off him in rows. Each stands after six frames where the next one stood.</summary>
    static void Shadow(PixelCanvas c, int i)
    {
        for (int row = 0; row < 5; row++)
        {
            double y = 14 + row * 11, reach = new[] { 70, 90, 98, 86, 64 }[row]; for (int k = 3; k >= 0; k--)
            {
                double v = (k + Mod(i / 6.0 + row * .37, 1)) / 4, x = 103 - v * reach * .84, len = 30 * (1 - v * .45), wide = 6.4 * (1 - v * .62); if (v > .97) continue; double bob = Math.Sin(v * 5 + row * 1.3) * 3 * v; var a = new PixelCanvas(112, 72);
                Pt root = new(Math.Min(106, x + 4), y + bob), tip = new(Math.Max(3, x - len), y + bob + (row - 2) * 2.2 * v); if (root.X - tip.X < 6) continue;
                Feather(a, root, tip, wide, (row - 2) * -1.6, v < .3 ? [Violet, Raven, Magenta] : v < .62 ? [Purple, Raven, Violet] : [Dusk, Night, Purple]); Thin(a, Math.Max(0, v - .6) * 1.1, 175 + row * 4 + k); a.Outline(v < .5 ? Void : Night); c.Blit(a, 0, 0);
            }
        }
        for (int k = 0; k < 6; k++) { double v = Mod(k / 6.0 + i / 6.0, 1); c.Rect((int)(98 - v * 92), (int)(8 + Hash(k % 6, 176) * 56), v < .5 ? 2 : 1, 1, k % 2 == 0 ? Moon : Violet); }
    }

    static void Pool(PixelCanvas c, Pt m, int i)
    {
        double breath = Math.Sin(i * Math.PI / 4) * .5 + .5;
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { double u = (x + .5 - m.X) / 34, v = (y + .5 - m.Y) / 6.5, r = Math.Sqrt(u * u + v * v); if (r < 1 && PixelCanvas.Bayer(x, y) < .16 + r * .2 + breath * .1) c.Set(x, y, Violet); }
        Ring(c, m.X, m.Y, 35, 7.4, 1.6, Moon, .3, 8, i / 8.0); Ring(c, m.X, m.Y, 28 - breath * 2, 5.4, 1, Violet, .45, 8, -i / 8.0);
        for (int k = 0; k < 7; k++) { double v = Mod(k * .143 + i / 8.0 * (k % 2 + 1), 1), h = v * 30; Pt p = m + new Pt(Math.Cos(k * 2.4) * 31, Math.Sin(k * 2.4) * 5 - h); if (p.Y < 1) continue; c.Rect((int)p.X, (int)p.Y, 1, v < .6 ? 3 : 1, v < .25 ? White : v < .6 ? Moon : Violet); }
    }

    /// <summary>The heart-shaped mask of the sheet: ear tufts, a fringe over one eye, black that runs, a hooked beak.</summary>
    static void Face(PixelCanvas c, Pt m, double s)
    {
        Pt P(double x, double y) => m + new Pt(x * s, y * s); void Shape(Rgba k, params double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(P(v[i], v[i + 1])); c.Poly(o, k); } void Curve(Rgba k, params double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(P(v[i], v[i + 1])); c.Poly(PixelCanvas.Smooth(o), k); }
        Shape(Raven, -.44, -.06, -.5, -.58, -.2, -.36, .2, -.36, .5, -.58, .44, -.06, .4, .24, .2, .48, 0, .58, -.2, .48, -.4, .24); Shape(Dusk, -.43, -.1, -.48, -.54, -.24, -.32, -.34, -.1); Shape(Dusk, .43, -.1, .48, -.54, .24, -.32, .34, -.1);
        Curve(Moon, 0, -.18, .16, -.27, .33, -.2, .38, 0, .3, .22, .12, .38, 0, .47, -.12, .38, -.3, .22, -.38, 0, -.33, -.2, -.16, -.27); Shape(Mist, .3, .1, .36, .02, .3, .22, .12, .38, 0, .47, 0, .4, .14, .3);
        foreach (int q in new[] { -1, 1 }) { c.Ellipse(P(q * .175, -.01), .135 * s, .125 * s, Void, q * 14); Shape(Void, q * .3, -.06, q * .36, -.16, q * .26, .04); Shape(Void, q * .13, .1, q * .21, .1, q * .175, .32); c.Ellipse(P(q * .165, 0), .085 * s, .085 * s, Violet); c.Ellipse(P(q * .16, 0), .04 * s, .045 * s, Void); c.Rect((int)P(q * .165 - .04, -.05).X, (int)P(0, -.05).Y, 2, 2, White); Shape(Raven, q * .02, -.03, q * .06, -.13, q * .34, -.17, q * .3, -.07); }
        Shape(Slate, -.055, .06, .055, .06, .04, .22, 0, .32, -.04, .22); Shape(Iron, 0, .06, .055, .06, .04, .22, 0, .32);
        Curve(Purple, -.06, -.42, .24, -.36, .34, -.1, .3, .12, .22, .2, .22, 0, .12, -.18); Curve(Night, -.14, -.42, .2, -.4, .3, -.14, .29, .1, .2, -.04, .08, -.2, -.06, -.28); // the fringe
    }
    static readonly Rgba Iron = Rgba.Hex("3A3F4F");

    // ---- The vocabulary ----

    /// <summary>Thickness along a cut: a long thin tail, the belly at peak, a point at the head.</summary>
    static double Belly(double v, double peak) => v < peak ? Math.Pow(Math.Sin(v / peak * Math.PI / 2), 1.25) : Math.Pow(Math.Cos((v - peak) / (1 - peak) * Math.PI / 2), .7);

    static void Cut(PixelCanvas c, Func<double, Pt> at, double from, double to, Func<double, double> w, Rgba[] cols, int seed, double thin, int side = 1, double barb = 1)
    {
        var a = new PixelCanvas(c.Width, c.Height); Stroke(a, at, from, to, w, cols, seed, side, barb); Thin(a, thin, seed + 7); if (barb > 0 && (cols == His[0] || cols == Mine[0] || cols == His[1] || cols == Mine[1])) a.Outline(cols == Mine[0] ? Magenta : Violet, true); a.Outline(Void); c.Blit(a, 0, 0);
    }

    /// <summary>
    /// A stroke like the edge of a wing. Clean on the outside (side 1: the outside of a path that turns right on screen), barbs on the inside that lean back along the path.
    /// w is its thickness in pixels over the visible part, 0..1.
    /// </summary>
    static void Stroke(PixelCanvas c, Func<double, Pt> at, double from, double to, Func<double, double> w, Rgba[] cols, int seed, int side, double barb)
    {
        const int n = 260; if (to - from < .03) return; var p = new Pt[n + 1]; var nrm = new Pt[n + 1]; var far = new double[n + 1];
        for (int k = 0; k <= n; k++) { double q = from + (to - from) * k / n; p[k] = at(q); Pt d = at(q + .002) - at(q - .002); double l = Math.Max(1e-9, d.Length); nrm[k] = new Pt(d.Y / l, -d.X / l) * side; far[k] = k == 0 ? 0 : far[k - 1] + (p[k] - p[k - 1]).Length; }
        double step = far[n] / n + .6;
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            Pt o = new(x + .5, y + .5); int best = 0; double near = 1e9; for (int k = 0; k <= n; k++) { double u = o.X - p[k].X, v = o.Y - p[k].Y, r = u * u + v * v; if (r < near) { near = r; best = k; } }
            Pt d = o - p[best]; double z = w(best / (double)n), away = d.X * nrm[best].X + d.Y * nrm[best].Y; if (near > z * z + 2 || Math.Abs(d.X * nrm[best].Y - d.Y * nrm[best].X) > step) continue;
            double front = Math.Max(.6, z * .24), depth = front - away; if (depth < 0) continue; double pitch = 6.5, s = depth / Math.Max(1.2, z); if (barb == 0) { if (s <= 1) c.Set(x, y, cols[s < .5 ? 1 : 2]); continue; }
            double u2 = (far[best] - depth * .9) / pitch, f = u2 - Math.Floor(u2), len = .66 + Hash((int)Math.Floor(u2), seed) * .34 - f * .2 * barb; if (s > len || s > .52 && f < .2 && z > 6) continue;
            c.Set(x, y, s < .09 && z > 5 ? cols[2] : s < .36 ? cols[0] : s < .54 ? cols[1] : s < .76 ? cols[2] : cols[3]);
        }
    }

    /// <summary>One feather from the bare end of its shaft to its tip. bend pushes its middle sideways. cols: light vane, dark vane, shaft.</summary>
    static void Feather(PixelCanvas c, Pt root, Pt tip, double wide, double bend, Rgba[] cols)
    {
        Pt d = tip - root; double len = d.Length; if (len < 3) return; Pt u = d * (1 / len); int seed = (int)(root.X * 7 + tip.Y * 3);
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            Pt o = new Pt(x + .5, y + .5) - root; double a = o.X * u.X + o.Y * u.Y; if (a < -.5 || a > len + .5) continue; double q = Math.Clamp(a / len, 0, 1), s = -o.X * u.Y + o.Y * u.X - bend * Math.Sin(q * Math.PI), side = Math.Abs(s); if (side > wide) continue;
            if (side < (len > 34 ? .95 : .7) && q < .93) { c.Set(x, y, cols[2]); continue; } if (q < .13) continue;
            double v = (q - .13) / .87, z = wide * Math.Pow(Math.Sin(Math.Pow(v, .72) * Math.PI), .72) * (s < 0 ? .82 : 1); if (side > Math.Max(.8, z)) continue;
            double b = (a - side * 1.1) / 5.5, f = b - Math.Floor(b); bool split = len > 16 && Hash((int)Math.Floor(b), seed + (s < 0 ? 1 : 2)) < .3 && f < .34 && side > z * .35; if (split) continue; // where the vane has come apart
            c.Set(x, y, len > 24 && f < .2 && side > 1.6 ? Rgba.Lerp(s < 0 ? cols[0] : cols[1], Void, .28) : s < 0 ? cols[0] : cols[1]);
        }
    }

    static void Loose(PixelCanvas c, Pt p, double deg, double len, Rgba[] cols)
    {
        if (len < 4) { if (len > 1) c.Rect((int)p.X, (int)p.Y, 1, 1, cols[0]); return; } int r = (int)len + 3, ox = (int)p.X - r, oy = (int)p.Y - r; var b = new PixelCanvas(r * 2, r * 2); Pt o = new(p.X - ox, p.Y - oy), u = new Pt(len / 2, 0).Rotate(deg);
        Feather(b, o - u, o + u, len * .24, len * .12, cols); b.Outline(Void); c.Blit(b, ox, oy);
    }

    /// <summary>Feathers flung out of a point: quick at first, then they hang, rock and sink.</summary>
    static void Drift(PixelCanvas c, Pt m, double t, int n, double near, double far, double len, int seed, double fall, bool mine = false)
    {
        for (int k = 0; k < n; k++) { double end = .7 + Hash(k, seed) * .35; if (t > end) continue; Pt p = m + new Pt(near + Out(t) * (far - near) * (.6 + Hash(k, seed + 1) * .4), 0).Rotate(k * 360.0 / n + Hash(k, seed + 2) * 26) + new Pt(Math.Sin(t * 7 + k * 2) * 3 * t, t * t * fall); Loose(c, p, k * 67 + Math.Sin(t * 5 + k) * 50, len * (1 - Math.Max(0, t - .5) * .8), mine && k % 3 == 0 ? Pink : k % 3 == 1 ? Lit : Dim); }
    }

    /// <summary>Feathers that come off a cut and stay behind.</summary>
    static void Along(PixelCanvas c, Func<double, Pt> at, double t, int n, double off, int seed, bool mine = false)
    {
        if (t == 0) return; for (int k = 0; k < n; k++) { if (t > .55 + Hash(k, seed) * .45) continue; double q = (k + .5) / n; Pt p = at(q) + new Pt(-t * 9, off * (.3 + Hash(k, seed + 1) * .7) * (.4 + t) + t * t * 9); Loose(c, p, k * 71 + t * 80, 10 - t * 4, mine && k % 2 == 0 ? Pink : k % 3 == 0 ? Lit : Dim); }
    }

    static void Burst(PixelCanvas c, Pt m, double t, int i, int n, double far, Rgba[][] kinds, int seed, double size = 1)
    {
        for (int k = 0; k < n; k++)
        {
            double end = .72 + Hash(k, seed) * .3; if (t > end) continue; double go = Out(Math.Min(1, t * 1.2 + .12)), deg = k * 137.5; Pt p = m + new Pt(go * far * (.35 + .65 * Hash(k, seed + 1)), 0).Rotate(deg) + new Pt(Math.Sin(t * 6 + k) * 4 * t, t * t * 22);
            double len = (17 + Hash(k, seed + 2) * 11) * size * (1 - Math.Max(0, t - .45) * 1.1); Rgba[] col = i == 0 ? Lit : kinds[k % kinds.Length]; Loose(c, p, deg + t * (k % 2 == 0 ? 110 : -110), len, col);
        }
    }

    /// <summary>Four long thin rays, the sideways ones longer: the light on a blade.</summary>
    static void LongStar(PixelCanvas c, Pt m, double r, double w, double deg, Rgba glow, Rgba core)
    {
        if (r < 2) return; for (int pass = 0; pass < 2; pass++) for (int k = 0; k < 4; k++) { double l = r * (k % 2 == 0 ? 1 : .72) * (pass == 0 ? 1 : .8), z = Math.Max(1.2, w * (pass == 0 ? 1 : .45)); Pt u = new Pt(1, 0).Rotate(deg + k * 90), n = new(-u.Y, u.X); c.Poly([m + n * (z / 2), m + u * l, m - n * (z / 2), m - u * (z / 2)], pass == 0 ? glow : core); if (z < 3) c.Line(m, m + u * (l * .8), pass == 0 ? glow : core); }
        c.Ellipse(m, w * .42, w * .42, core);
    }

    static void Sickle(PixelCanvas c, Pt m, double r, double hole, Pt shift, Rgba body, Rgba light) { for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { Pt d = new Pt(x + .5, y + .5) - m; double q = d.Length; if (q > r || (d - shift).Length < hole) continue; c.Set(x, y, q > r - 2.5 ? light : body); } }

    static void Ripple(PixelCanvas c, Pt m, double r, double w, Rgba core, Rgba rim, double phase, double gap)
    {
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { Pt d = new Pt(x + .5, y + .5) - m; double q = d.Length; if (q > r + 4 || q < r - w - 4) continue; double g = Math.Atan2(d.Y, d.X), edge = r + Math.Sin(g * 24 + phase) * .7; if (q > edge || q < edge - w || Mod(g / Math.PI * 9 + .3, 1) < gap) continue; c.Set(x, y, q > edge - w * .3 || q < edge - w * .8 ? rim : core); }
    }

    /// <summary>How everything here ends: slanting slivers let go, one after another. amount 0..1.</summary>
    static void Thin(PixelCanvas c, double amount, int seed) { if (amount <= 0) return; for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) if (Hash((int)Math.Floor((x + y * 2) / 5.0), (int)Math.Floor((x * 2 - y) / 13.0) * 31 + seed) < amount) c.Erase(x, y); }
    static void Floor(PixelCanvas c, double y0) { for (int y = Math.Max(0, (int)y0); y < c.Height; y++) for (int x = 0; x < c.Width; x++) c.Erase(x, y); }
}

public static partial class Mock
{
    /// <summary>The owl set: every frame of each effect (sheet_*.png), how far each one reaches, and, if a scene picture is given, the set over it with fighters for size (emo*.png).</summary>
    public static void Emo(string root, string outDir, List<Effect> all, string only)
    {
        var fx = all.ToDictionary(e => e.Name); Directory.CreateDirectory(outDir); const int floor = 190;
        foreach (Effect e in all)
        {
            if (only is not ("" or "scenes") && !e.Name.Contains(only)) continue; int w = e.Frames[0].Width + 4, h = e.Frames[0].Height + 4, per = Math.Clamp(960 / w, 1, e.Frames.Count), rows = (e.Frames.Count + per - 1) / per; var o = new PixelCanvas(per * w, rows * h); o.Fill(CorePalette.Ink);
            for (int i = 0; i < e.Frames.Count; i++) { int x = i % per * w, y = i / per * h; o.Rect(x, y, w - 4, h - 4, Rgba.Hex("3A3350")); o.Blit(e.Frames[i], x, y); } o.Upscale(2).SavePng(Path.Combine(outDir, $"sheet_{e.Name}.png"));
            int x0 = 999, x1 = -1, y0 = 999, y1 = -1; foreach (PixelCanvas p in e.Frames) for (int y = 0; y < p.Height; y++) for (int x = 0; x < p.Width; x++) if (p.Get(x, y).A > 0) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
            PixelCanvas f = e.Frames[0]; bool cut = x0 == 0 || y0 == 0 || x1 == f.Width - 1 || y1 == f.Height - 1; Console.WriteLine($"{e.Name}: {f.Width}x{f.Height} x{e.Frames.Count} @{e.Fps}{(e.Loop ? " loop" : "")}, pivot {e.PivotX},{e.PivotY}, x {x0 - e.PivotX}..{x1 - e.PivotX + 1}, y {f.Height - e.PivotY - y1 - 1}..{f.Height - e.PivotY - y0}{(cut ? "  TOUCHES THE EDGE" : "")}");
        }
        if (only is not ("" or "scenes")) return;

        // Real places: the lane of a dark one, of a purple one and of a light one, each with its own layers.
        (string place, string[] layers)[] places = [("owl_roof", ["sky", "far", "mid", "near", "ground"]), ("owl_nave", ["sky", "far", "mid", "near", "ground"]), ("owl_eclipse", ["sky", "far", "mid", "near", "ground"]), ("hawk_roof", ["sky", "far", "mid", "near", "ground"]), ("crow_dock", ["sky", "far", "mid", "near", "ground"])];
        var backs = new List<PixelCanvas>();
        foreach (var (place, layers) in places)
        {
            string dir = Path.Combine(root, "Assets", "Art", "Environments", place); if (!Directory.Exists(dir)) continue; var c = new PixelCanvas(640, 220); c.Fill(Rgba.Hex("2B2240"));
            foreach (string l in layers) { string file = Path.Combine(dir, l + ".png"); if (!File.Exists(file)) continue; PixelCanvas p = Load(file); if (l == "ground") { for (int y = 0; y < 30; y++) for (int x = 0; x < 640; x++) c.Set(x, floor + y, p.Get(x % p.Width, Math.Min(p.Height - 1, y))); } else for (int y = 0; y < floor; y++) for (int x = 0; x < 640; x++) c.Set(x, y, p.Get((x + p.Width / 4) % p.Width, p.Height - floor + y - (l == "sky" ? p.Height / 3 : 0))); }
            backs.Add(c); if (backs.Count == 2) break;
        }
        void Put(PixelCanvas c, string name, int frame, double x, double y, bool flip = false) { Effect e = fx[name]; PixelCanvas f = e.Frames[Math.Min(frame, e.Frames.Count - 1)]; c.Blit(f, (int)x - (flip ? f.Width - e.PivotX : e.PivotX), (int)y - (f.Height - e.PivotY), flip); }
        void Actor(PixelCanvas c, string id, string clip, int frame, int x, int up, bool flip, int w, string standIn)
        {
            string file = Path.Combine(root, "Assets", "Art", "Characters", id, $"{id}_{clip}.png"); if (!File.Exists(file)) file = Path.Combine(root, "Assets", "Art", "Characters", standIn.Split('_')[0], standIn + ".png"); if (!File.Exists(file)) return; PixelCanvas s = Load(file); int h = s.Height; w = h > 150 ? 256 : h * 4 / 3; if (s.Width % w != 0) w = h; var o = new PixelCanvas(w, h);
            for (int y = 0; y < h; y++) for (int q = 0; q < w; q++) o.Px[y * w + q] = s.Get(Math.Min(frame, s.Width / w - 1) * w + q, y); c.Blit(o, x - w / 2, floor - h + 8 - up, flip);
        }
        void F(PixelCanvas c, string clip, int frame, int x, int up = 0, bool flip = false) => Actor(c, "funky", clip, frame, x, up, flip, 0, "funky_idle");
        void O(PixelCanvas c, string clip, int frame, int x, int up = 0, bool flip = false) => Actor(c, "owl", clip, frame, x, up, flip, 0, "crow_idle");
        Action<PixelCanvas>[] scenes =
        [
            c => { O(c, "telegraph_silent_wing", 9, 90, 0, false); Put(c, "owl_hold", 0, 90, floor - 42); O(c, "telegraph_silent_wing", 9, 260); Put(c, "owl_hold", 3, 260, floor - 42); Put(c, "owl_glint", 4, 290, floor - 50); O(c, "telegraph_falling_feather", 9, 420); Put(c, "owl_glint", 8, 450, floor - 50); O(c, "stagger", 0, 560); Put(c, "silence_broken", 2, 560, floor - 44); },
            c => { O(c, "attack_silent_wing", 4, 110); Put(c, "wing_cut", 1, 120, floor - 28); O(c, "attack_falling_feather", 9, 330, 30); Put(c, "feather_fall", 1, 270, floor - 80); Put(c, "feather_land", 2, 520, floor); F(c, "hurt", 0, 600); },
            c => { O(c, "attack_moonlit_lament", 5, 120); Put(c, "lament_ring", 1, 120, floor - 18); O(c, "attack_midnight_waltz", 5, 330, 20); Put(c, "waltz_cut", 1, 340, floor - 58); Put(c, "goodbye_x", 1, 540, floor - 60); F(c, "idle", 0, 540); },
            c => { Put(c, "song_land", 2, 170, floor); O(c, "attack_last_song", 20, 170); Put(c, "song_land", 6, 470, floor); },
            c => { Put(c, "bell_wave", 5, 160, 60); Put(c, "bell_dull", 2, 360, 60); Put(c, "moth_dust", 1, 420, 90); Put(c, "moth_dust", 3, 470, 90); Put(c, "candle_out", 1, 520, floor - 20); Put(c, "candle_out", 5, 560, floor - 20); Put(c, "owl_feathers", 3, 360, floor - 40); Put(c, "hit_owl", 1, 480, floor - 40); Put(c, "hit_owl", 3, 590, 60); },
            c => { Put(c, "mark_emo_owl", 2, 50, floor - 46); F(c, "remix_silent_wing", 6, 108); Put(c, "late_cut", 0, 20, floor - 28); F(c, "remix_silent_wing", 9, 400); Put(c, "late_cut", 2, 250, floor - 28); F(c, "remix_falling_feather", 8, 560); Put(c, "quill_drop", 1, 520, floor - 64); },
            c => { F(c, "remix_moonlit_lament", 4, 80, 26); Put(c, "lament_small", 1, 80, floor - 50); F(c, "remix_moonlit_lament", 9, 240, 26); Put(c, "lament_mid", 1, 240, floor - 50); F(c, "remix_moonlit_lament", 12, 480, 26); Put(c, "lament_big", 1, 480, floor - 50); },
            c => { F(c, "remix_midnight_waltz", 3, 70); Put(c, "waltz_partner", 0, 110, floor); Put(c, "waltz_a", 1, 90, floor - 40); F(c, "remix_midnight_waltz", 9, 260, 14); Put(c, "waltz_partner", 3, 300, floor - 14); F(c, "remix_final_goodbye", 3, 420); Put(c, "goodbye_cut", 1, 440, floor - 44); Put(c, "goodbye_cut", 1, 440, floor - 44, true); F(c, "remix_midnight_waltz", 12, 570); Put(c, "waltz_b", 1, 574, floor - 40); },
            c => { F(c, "remix_final_goodbye", 18, 60, 0, true); Put(c, "goodbye_late", 1, 170, floor - 80); F(c, "shadow_glide", 4, 420, 30); Put(c, "glide_shadow", 0, 420, floor - 60); Put(c, "glide_out", 2, 500, floor - 60); F(c, "idle", 0, 590); Put(c, "long_pause_aura", 2, 590, floor); },
            c => { F(c, "throw", 3, 60); Put(c, "hand_raven_quill", 0, 120, floor - 34); Put(c, "hand_raven_quill", 2, 190, floor - 34); Put(c, "quill_turn", 3, 250, floor - 34); Put(c, "goodbye_late", 6, 400, floor - 80); Put(c, "silence_broken", 5, 560, floor - 60); }
        ];
        for (int i = 0; i < scenes.Length; i++) { var sheet = new PixelCanvas(640, 220 * backs.Count); for (int b = 0; b < backs.Count; b++) { var c = new PixelCanvas(640, 220); Array.Copy(backs[b].Px, c.Px, c.Px.Length); scenes[i](c); sheet.Blit(c, 0, b * 220); } sheet.Upscale(2).SavePng(Path.Combine(outDir, $"emo{i}.png")); }
    }
}
