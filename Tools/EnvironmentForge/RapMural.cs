using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>The painted portrait of MC Bamboo that turns up in the alley, over the ring, and comes alive at the end; and his crowd.</summary>
public static class RapMural
{
    static Rgba C(string h) => Rgba.Hex(h);
    /// <summary>s: half width of the head in pixels. eyes 0 asleep to 1 wide open, talk 0 smile to 1 shouting, turn: angle of the record behind him, lit: painted (0) to glowing (1).</summary>
    public static void Panda(PixelCanvas c, double cx, double cy, double s, double eyes = .35, double talk = 0, double turn = 0, double lit = 0, double nod = 0, bool disc = true, bool body = true)
    {
        Pt P(double u, double v) => new(cx + u * s, cy + v * s); Rgba line = C("100D0D"), fur = C("FFF3D6"), shade = C("B9C2B4"), dark = C("211D22"), rimc = lit > .5 ? Rap.Lime : C("5C6A5A"); double lw = Math.Max(1.4, s * .045);
        if (disc) c.Ellipse(P(0, -.12), s * 1.78, s * 1.78, (u, v) =>
        {
            double d = Math.Sqrt(u * u + v * v), th = Math.Atan2(v, u) / Tau, k = d * s * 1.78; if (d > .965) return line; if (d > .9) return Rap.Gold[5]; if (d > .875) return line; double ray = Rap.Frac(th * 12 + turn); int px = (int)(cx + u * s * 1.78), py = (int)(cy + v * s * 1.78);
            if (d > .66) return (int)k % 5 == 0 ? line : ray < .5 ? (lit > .5 ? C("5FA83A") : C("2F6A44")) : (lit > .5 ? C("E0862E") : C("9A5428")); return (int)k % 5 == 0 ? line : C("2A1B10");
        });
        if (body)
        {   // hooded haori, chain, both paws on the microphone
            var o = new PixelCanvas(c.Width, c.Height); o.Poly(PixelCanvas.Smooth(new[] { P(-.7, .62), P(-1.5, 1.0), P(-2.0, 1.7), P(-2.15, 2.9), P(2.15, 2.9), P(2.0, 1.7), P(1.5, 1.0), P(.7, .62) }, 6), (x, y) => { double u = (x - cx) / s, v = (y - cy) / s; double fold = Math.Sin(u * 9 + v * 3); return Math.Abs(u) > 1.55 + (v - 1) * .2 ? (fold > .3 ? C("3A3A46") : C("2B2A33")) : fold > .75 ? C("34323E") : dark; });
            o.Poly(new[] { P(-.62, .8), P(.62, .8), P(.34, 2.9), P(-.34, 2.9) }, (x, y) => (x + y) % 7 < 2 ? C("D9CDA8") : C("EFE0B8")); foreach (int g in new[] { -1, 1 }) o.Limb(P(g * .74, .72), P(g * .36, 2.9), s * .11, s * .13, (t, q) => Math.Abs(q) > .7 ? line : Rap.Frac(t * 9) < .5 ? Rap.Gold[5] : Rap.Gold[4]);
            for (int k = 0; k <= 16; k++) { double a = k / 16.0 * Math.PI; Pt q = P(-Math.Cos(a) * .8, .85 + Math.Sin(a) * .72); o.Ellipse(q, s * .105, s * .085, line); o.Ellipse(q, s * .08, s * .06, k % 2 == 0 ? Rap.Gold[6] : Rap.Gold[4]); } o.Ellipse(P(0, 1.68), s * .2, s * .2, line); o.Ellipse(P(0, 1.68), s * .15, s * .15, (u, v) => u * u + v * v < .3 ? Rap.Gold[2] : Rap.Gold[5]); Rap.Outline(o, line, (int)Math.Ceiling(lw)); c.Blit(o, 0, 0);
        }
        cy += nod * s; cx += nod * s * .3;
        // hood hanging behind the head, ears, head
        c.Ellipse(P(0, .16), s * 1.22, s * 1.0, line); c.Ellipse(P(0, .16), s * 1.17, s * .95, (u, v) => u * u + v * v > .9 ? Rap.Gold[5] : dark);
        foreach (int g in new[] { -1, 1 }) { c.Ellipse(P(g * .78, -.72), s * .4, s * .39, line); c.Ellipse(P(g * .78, -.72), s * .35, s * .34, (u, v) => u * u + v * v < .32 ? C("4A3B44") : u * -.5 - v > .62 ? rimc : dark); }
        c.Ellipse(P(0, 0), s * 1.06, s * .92, line); c.Ellipse(P(0, 0), s * 1.0, s * .86, (u, v) => { int x = (int)(cx + u * s), y = (int)(cy + v * s); double e = u * .75 + v * .8; return e > .62 ? shade : e > .4 && (x / 2 + y / 2) % 2 == 0 ? shade : fur; });
        c.Limb(P(-.2, -.83), P(-.1, -.6), s * .05, s * .015, shade); c.Limb(P(.08, -.84), P(.1, -.58), s * .05, s * .015, shade);
        foreach (int g in new[] { -1, 1 })
        {
            c.Ellipse(P(g * .42, .02), s * .27, s * .36, (u, v) => u * -g * .6 - v * .7 > .72 ? C("4A4450") : dark, g * -34); Pt e = P(g * .38, -.02); double r = s * .165, open = Math.Clamp(eyes, 0, 1);
            c.Ellipse(e, r * 1.25, r * 1.1, (u, v) => { double lid = 1 - open * 1.75 + u * g * .28; if (v < lid) return v > lid - .36 ? C("7A7280") : v > lid - .6 ? line : dark; double d = Math.Sqrt(u * u + v * v); if (d > .96) return line; if (lit > .5) return d < .42 ? Rap.Cream : Rap.Lime; return d < .4 ? line : d < .8 ? Rap.Gold[5] : Rap.Gold[4]; });
            if (open > .3) c.Rect((int)(e.X - r * .5), (int)(e.Y - r * .1 + (1 - open) * r * .5), (int)Math.Max(1, r * .3), (int)Math.Max(1, r * .3), Rap.Cream);
            c.Limb(P(g * .2, -.4), P(g * .62, -.36 - eyes * .1), s * .035, s * .05, line);
        }
        c.Ellipse(P(.02, .42), s * .46, s * .32, (u, v) => u * .5 + v * .9 > .7 ? shade : C("FFFAEA")); c.Poly(PixelCanvas.Smooth(new[] { P(-.17, .2), P(.19, .2), P(.05, .37), P(-.03, .37) }, 4), line); c.Rect((int)(cx - s * .09), (int)(cy + s * .22), (int)Math.Max(2, s * .1), (int)Math.Max(1, s * .045), C("8A8490")); c.Limb(P(.01, .36), P(.01, .48), s * .02, s * .02, line);
        if (talk < .25) { Pt a = P(-.24, .5); for (int i = 1; i <= 12; i++) { double t = i / 12.0; Pt b = P(-.24 + t * .66, .5 + Math.Sin(t * Math.PI) * .1 - t * t * .14); c.Limb(a, b, s * .026, s * .03, line); a = b; } }
        else { c.Ellipse(P(.06, .58), s * .24, s * (.06 + .17 * talk), line); c.Ellipse(P(.06, .6 + .05 * talk), s * .15, s * (.02 + .09 * talk), C("B8483E")); }
    }

    /// <summary>The golden microphone staff, head up, painted. a: head, b: foot.</summary>
    public static void Mic(PixelCanvas c, Pt a, Pt b, double r)
    {
        var line = C("100D0D"); Pt d = (b - a) * (1 / (b - a).Length); c.Limb(a, b, r * .52 + 2, r * .42 + 2, line); Rap.Cane(c, a, b, r * .46, Rap.Gold, .95, 3, r * 2.6); c.Limb(a + d * (r * .9), a + d * (r * 1.7), r * .85, r * .6, (t, s) => Math.Abs(s) > .86 ? line : Pick(Rap.Gold, .75 - s * .35, (int)(t * 9), (int)(s * 9), .2)); c.Ellipse(a, r * 1.2 + 1.5, r * 1.2 + 1.5, line);
        c.Ellipse(a, r * 1.2, r * 1.2, (u, v) => { int x = (int)(a.X + u * r * 1.2), y = (int)(a.Y + v * r * 1.2); if (Math.Abs(v - .1) < .13) return Rap.Gold[2]; bool g = (x + y) % 4 == 0 || Rap.Wrap(x - y, 4) == 0; double t = .72 - u * .3 - v * .34; return Pick(Rap.Gold, g ? t - .28 : t, x, y, .2); });
    }

    // ---------- people ----------
    /// <summary>Row of his crowd, facing the ring: caps, hoods, straw hats, topknots, headphones. They nod together, the hands swing from side to side. Nothing crosses the edge of the strip.</summary>
    public static PixelCanvas Crowd(int row, bool wild, Rgba rim, double keep = 1)
    {
        const int w = 320; int h = new[] { 56, 80, 110 }[row]; double z = new[] { .52, .84, 1.26 }[row], gap = new[] { 15.0, 25, 40 }[row], dim = new[] { .38, .52, .66 }[row]; int n = (int)(284 / gap); var night = C("100C0C"); string[] cloth = { "8A3A28", "3A5A78", "4A6E3A", "6B6458", "A8782E", "5A4A6E", "34343E" };
        return PixelCanvas.Strip(Frames(8, w, h, (c, _, t) =>
        {
            foreach (int back in new[] { 1, 0 }) for (int j = 0; j < n; j++)
            {
                int id = j * 2 + back + row * 90; double k = z * (.9 + Hash(id, 2, 8) * .22), x = 18 + (j + .5) * gap + back * gap * .5 + (Hash(id, 1, 8) - .5) * gap * .3; if (x > w - 17 * z - 4) continue; double ph = (Hash(id, 3, 8) - .5) * .1, b = Rap.Frac(t * (wild ? 2 : 1) + ph), nod = b < .25 ? b * 4 : Math.Max(0, 1 - (b - .25) / .55), dn = nod * (wild ? 3.4 : 2.2) * k, sway = Math.Sin((t + ph) * Tau); double top = h - (back == 1 ? 40 : 31) * k + dn * .4; x += sway * 1.2 * k;
                Pt P(double u, double v) => new(x + u * k, top + v * k); Pt H(double u, double v) => new(x + u * k, top + dn * .8 + v * k); var q = C(cloth[(int)(Hash(id, 4, 8) * 7)]); double dd = Math.Min(.92, dim + back * .12); Rgba D(double l) => Rgba.Lerp(Rgba.Lerp(night, q, l), night, dd); var skin = Rgba.Lerp(C(new[] { "8A5E42", "5E3C2E", "B08058" }[(int)(Hash(id, 5, 8) * 3)]), night, dd + .04); var hat = Rgba.Lerp(C(cloth[(int)(Hash(id, 6, 8) * 7)]), night, dd - .04); var hair = Rgba.Lerp(C("2A1E1C"), night, dd * .8);
                c.Poly(PixelCanvas.Smooth(new[] { P(-4, 13), P(-12, 16), P(-16, 28), P(-16, 72), P(16, 72), P(16, 28), P(12, 16), P(4, 13) }, 4), (a, e) => (a - x) / k < -9 ? D(.95) : (a - x) / k > 9 ? D(.45) : D(.7)); if (k > .7) { c.Line(P(-3, 17), P(-3, 25), D(1.2)); c.Line(P(3, 17), P(3, 24), D(1.2)); }
                int kind = (int)(Hash(id, 7, 8) * 8); if (kind == 0) { c.Ellipse(H(0, 5), 10 * k, 11 * k, D(.62)); c.Ellipse(H(0, 7), 6.4 * k, 7.4 * k, skin); } else { if (kind == 1) c.Ellipse(H(0, 0), 10.5 * k, 9 * k, hair); c.Ellipse(H(0, 6), 6.8 * k, 7.6 * k, skin); }
                switch (kind)
                {
                    case 1: break;
                    case 2: c.Poly(new[] { H(-14, 3), H(0, -8), H(14, 3) }, Rgba.Lerp(C("C89A50"), night, dd)); c.Rect((int)(x - 14 * k), (int)H(0, 3).Y, (int)(28 * k), Math.Max(1, (int)(1.4 * k)), Rgba.Lerp(C("6B4D31"), night, dd)); break;
                    case 3: c.Ellipse(H(0, 1), 7.2 * k, 5.4 * k, hair); c.Ellipse(H(0, -6), 3 * k, 3.2 * k, hair); break;
                    case 4: c.Ellipse(H(0, 1), 7.2 * k, 6 * k, hair); c.Limb(H(-8, 3), H(-8, 9), 2.4 * k, 2.4 * k, hat); c.Limb(H(8, 3), H(8, 9), 2.4 * k, 2.4 * k, hat); for (int i = 0; i <= 10; i++) { double a = i / 10.0 * Math.PI; c.Ellipse(H(-Math.Cos(a) * 8.6, 3 - Math.Sin(a) * 8.6), 1.1 * k, 1.1 * k, hat); } break;
                    case 5: c.Rect((int)(x - 7 * k), (int)H(0, -7).Y, (int)(14 * k), (int)(9 * k), hair); break;
                    case 6: c.Ellipse(H(0, 1.5), 7.6 * k, 7 * k, (u, v) => v < .1 ? hat : v < .35 ? Rgba.Lerp(hat, night, .3) : Rgba.Clear); break;
                    default: if (kind != 0) { int f = Hash(id, 9, 8) < .5 ? -1 : 1; c.Ellipse(H(0, 1.5), 7.4 * k, 6.6 * k, (_, v) => v < .15 ? hat : Rgba.Clear); c.Limb(H(f * 2, 2.2), H(f * 12, 3.4), 1.5 * k, 1.1 * k, Rgba.Lerp(hat, night, .25)); } break;
                }
                double arm = Hash(id, 10, 8); if (arm < (wild ? .74 : .42)) foreach (int f in arm < (wild ? .34 : .1) ? new[] { -1, 1 } : new[] { arm * 50 % 1 < .5 ? -1 : 1 })
                { Pt el = P(f * 15, 4), hand = P(f * 13 + sway * (wild ? 7 : 5), -13 - Hash(id, 11, 8) * 5 + dn * .5); c.Limb(P(f * 12, 21), el, 3.4 * k, 2.9 * k, D(.7)); c.Limb(el, hand, 2.6 * k, 1.8 * k, D(.85)); c.Ellipse(hand, 2.6 * k, 2.8 * k, skin); if (k > .6) for (int g = -1; g <= 1; g++) c.Limb(hand, hand + new Pt(g * 2.2 * k + sway * k, -5.4 * k), .9 * k, .7 * k, skin); }
                for (int a = (int)(x - 20 * k); a <= x + 20 * k; a++) for (int e = Math.Max(1, (int)(top - 24 * k)); e < top + 30 * k; e++) if (c.Inside(a, e) && c.Get(a, e).A == 255 && c.Get(a, e - 1).A == 0) c.Px[e * w + a] = Rgba.Lerp(c.Get(a, e), rim, .52 - dim * .38);
            }
            if (keep < 1) for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(night.WithAlpha(c.Px[i].A), c.Px[i], keep);
        }));
    }
}
