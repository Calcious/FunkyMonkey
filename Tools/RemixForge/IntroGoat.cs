using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Metal Goat. He comes down like an anvil, plants the guitar axe and throws the horns.</summary>
public sealed class IntroGoat : Intro
{
    static readonly Rgba Ember = CorePalette.Ember, Lava = CorePalette.Lava, Hot = Rgba.Hex("FFF0B8"), Red = Rgba.Hex("C8321A"), Deep = Rgba.Hex("360D12"), Seam = Rgba.Hex("D9481C");
    static readonly Ramp Fur = Ramp.Of("2A2430", "7A6F80", "B3A8AE", "DDD2CC", "FFF3E2"), FurFar = Ramp.Of("1E1B26", "4C4454", "7A6F80", "9C9198", "BDB2B6"), Hide = Ramp.Of("0B1418", "1B1922", "2B2A33", "3F3D4A", "5A5868"), HideFar = Ramp.Of("0B1418", "14151C", "1F1E27", "2B2A33", "3F3D4A"),
        Steel = Ramp.Of("14161E", "3A3D4C", "565A6C", "8389A0", "C9D0DC"), SteelFar = Ramp.Of("0F1218", "262833", "3A3D4C", "565A6C", "6D7285"), Spike = Ramp.Of("14161E", "565A6C", "8389A0", "C9D0DC", "FFF3E2"), Horn = Ramp.Of("1C131A", "4A3438", "7E5F55", "B08F74", "E8D0A4"), HornFar = Ramp.Of("1C131A", "3A282E", "5E4644", "7E5F55", "B08F74"),
        Blood = Ramp.Of("2A0C12", "5A1218", "8E1B1B", "BF2F22", "FF7A1A"), Hoof = Ramp.Of("0B1418", "17161E", "2B2A33", "4A4755", "6D7285"), Gold = Doll.Gold, Glove = Ramp.Of("0B1418", "3A2F3C", "5C4C58", "8A7884", "B3A8AE"), GloveFar = Ramp.Of("0B1418", "2A2430", "453944", "66545F", "8A7884"), Wood = Ramp.Of("0B1418", "2A1418", "4A2024", "6E3230", "8E4A3A");

    sealed class Goat : Boss
    {
        public const double K = 2.7;
        public Pt Hip = new(156, 208); public double Lean = 0, HeadRot = 0, HeadX = 0, HeadY = 0, Wind = 0, Lift = 0, Heat = .6, EN = 1, EF = -1, NeedN = 1, NeedF = -1; public bool Roar, FarHorns, Shut;
        public Pt FootN = new(108, 304), FootF = new(212, 304), HandN = new(80, 150), HandF = new(250, 90); public double TiltN = 0, TiltF = 0;
        Rgba Em => Heat > .8 ? Lava : Heat > .4 ? Ember : Seam;
        public Boss Body() => At(Hip, Lean, K);
        public Pt T(double x, double y) { Body(); return X(x, y); }
        Pt ShN => T(-15, -23); Pt ShF => T(17, -24); Pt Neck => T(5, -29) + P(HeadX, HeadY);

        public void Leg(bool far)
        {
            Ramp l = far ? HideFar : Hide, f = far ? FurFar : Fur, s = far ? SteelFar : Steel; Pt hip = T(far ? 9 : -8, 0), foot = (far ? FootF : FootN) + P(0, -16); double tilt = far ? TiltF : TiltN;
            var (k, a) = Ik(hip, foot, 18.5 * K, 18.5 * K, far ? NeedF : NeedN); double d = far ? 1 : -1; Is = Mat.Metal;
            At(a, tilt, K, default, !far).Hard(far ? HideFar : Hoof, 7, -6, -2, 5, -2, 11, 3, 12, 6, -7, 6).Line(Ink0, 4, -1, 7, 6).Line(s.Mid, -6, 5, 11, 5).Line(s.Light, 5, 1, 9, 3);
            Is = Mat.Cloth; Add(Is, l.Line, t => { t.Ribbon([hip, Mix(hip, k, .5) + P(d * 4, 0), k, Mix(k, a, .5)], 30, 29, 22, 17).Vol(l, 16, 9); t.Bend(far ? CorePalette.Blood : Em, hip + P(d * 10, 0), Mix(hip, k, .6) + P(d * 13, 2), k + P(d * 8, 8)); t.Bend(l.Dark, Mix(hip, k, .7) - P(d * 20, 0), k + P(0, 6)); });
            // shaggy fetlock in three layers, ragged hem
            Pt u = Unit(a - k), n = Norm(u); if (n.X > 0) n *= -1; Is = Mat.Fur;
            Add(Is, f.Line, t =>
            {
                Pt b = Mix(k, a, .3); Pt E(double x, double y) => a + n * (x * K) + u * (y * K) + P(Wind * .3 * (y + 8) / 8, 0);
                t.Shape([b + n * 19, E(8.6, -5), E(11, 1), E(9, 0), E(11, 5.5), E(7, 3), E(6, 7), E(3, 3), E(1, 7), E(-2, 3), E(-5, 7), E(-6, 2), E(-10, 5), E(-8.4, -1), E(-10, -2), E(-7.6, -6), b - n * 18]).Vol(f, 14, 9, .12);
                for (int i = 0; i < 9; i++) { double x = 7.6 - i * 1.9, y = -9 + Rnd(i, 3) * 5; t.Bend(i % 3 == 1 ? f.Light : f.Dark, E(x * .8, y), E(x, y + 4), E(x * 1.1, y + 9)); }
            });
            // spiked knee
            Is = Mat.Metal; At(k, 0, K, default, !far).Hard(far ? SteelFar : Spike, 3, 4, -3, 14, -1, 4, 3).Hard(s, 6, -6, -5, 2, -8, 8, -2, 7, 5, 0, 8, -6, 5).Line(s.Line, -5, 1, 6, 1).Dots(s.Hi, 2, -3, -3, 3, -3);
        }

        public void Kilt()
        {
            for (int i = 4; i >= 0; i--)
            {
                double x = -16.5 + i * 6.8, open = (i - 2) * 1.5, len = 15 - (i is 0 or 4 ? 1.5 : 0); bool far = i == 4; Ramp r = far ? SteelFar : Steel; Body(); Pt a = X(x, -1), b = X(x + 7.6, -1); double flow = Wind * (.6 + i * .12); Pt c = b + P(open * K + flow + 2, (len - Lift) * K), e = a + P(open * K + flow - 2, (len - Lift * (i % 2 == 0 ? 1 : .8)) * K);
                Is = Mat.Cloth; Add(Is, Ink0, t =>
                {
                    t.Shape([a, b, c, e]).Vol(r, 8, 9); foreach (double q in new[] { .26, .5, .74 }) { t.Stroke(Ink0, Mix(a, e, q), Mix(b, c, q)); t.Stroke(r.Light, Mix(a, e, q) + P(0, 1), Mix(b, c, q) + P(0, 1)); }
                    t.Band(Blood.Mid, 1.2, Mix(a, b, .5), Mix(e, c, .5)); t.Band(CorePalette.Blood, 1, Mix(a, e, .88), Mix(b, c, .88)); t.Band(Gold.Mid, 1, e - P(0, 1), c - P(0, 1)); foreach (double q in new[] { .13, .38, .62 }) { t.Dot(Mix(Mix(a, e, q), Mix(b, c, q), .2), r.Hi, 2); t.Dot(Mix(Mix(a, e, q), Mix(b, c, q), .8), r.Hi, 2); }
                });
            }
        }

        public void Torso()
        {
            Body(); Is = Mat.Cloth;
            Mute(Hide, 20, -14, 3, -15, -7, -21, -18, -18, -28, -8, -33, 8, -34, 19, -30, 22, -20, 17, -8, 16, 3);
            // plates of leather over the belly, ember light in every joint
            foreach (var (y, w) in new[] { (-6.0, 15.0), (-11, 15.5), (-16, 17) }) { Band(Hide.Line, .5, -w, y - 1, 1, y + 2, w, y - 1); Bend(Hide.Light, -w, y, 1, y + 3, w, y); }
            Bend(Em, 1, -30, 2, -16, 1, -3); Bend(Em, 1.4, -30, 2.4, -16, 1.4, -3); Bend(Em, -17, -17, -8, -13, 1, -14, 10, -13, 18, -17); Bend(Em, -14, -9, -6, -6, 1, -7, 9, -6, 15, -9);
            Dots(Steel.Hi, 2, -13, -21, -10, -19, -7, -17.4, -4, -16.6, 5, -16.6, 8, -17.4, 11, -19, 14, -21, -11, -7.6, -7, -5.6, 7, -5.6, 11, -7.6);
            // chain across the chest
            Is = Mat.Metal; for (int i = 0; i < 11; i++) { double q = i / 10.0; double x = -13 + 27 * q, y = -23 + Math.Sin(q * Math.PI) * 11; Ball(i % 2 == 0 ? Steel : SteelFar, 3, x, y, i % 2 == 0 ? 1.7 : 1.1, 1.2, i * 20 - 90); }
            Is = Mat.Cloth; Hard(Blood, 7, -15.5, -4.5, 17, -4.5, 16.5, 2, -15, 2); Line(Blood.Line, -15, -3, 17, -3); Line(Blood.Line, -15, .6, 17, .6); for (int i = 0; i < 9; i++) Dots(Steel.Hi, 2, -13.6 + i * 3.6, -1.6);
            // skull buckle, horned like him
            Is = Mat.Gold; Hard(Gold, 6, -5, -6, -9, -9, -8, -3.4, -5.5, 0, -4, 3, -2, 8, 3, 8, 5, 3, 6.5, 0, 9, -3.4, 10, -9, 6, -6, 3, -4.4, -2, -4.4); Flat(Ink0, -3.6, -1, -.8, .4, -1.6, 2.2, -3.6, 1.4).Flat(Ink0, 4.6, -1, 1.8, .4, 2.6, 2.2, 4.6, 1.4).Line(Ink0, .4, 3.6, .4, 7.6).Line(Ink0, -1.4, 5, -1.4, 7.6).Line(Ink0, 2.2, 5, 2.2, 7.6);
        }
        public void Collar()
        {
            Body(); Is = Mat.Fur; double w = Wind * .06; Mute(Fur, 10, -12, -31, -4, -37, 9, -38, 18, -32, 20 + w, -24, 15 + w, -27, 15 + w, -18, 10 + w, -23, 7 + w, -13, 3 + w, -21, -1 + w, -15, -4 + w, -23, -9 + w, -18, -9 + w, -25, -14 + w, -24);
            foreach (var (x, y) in new[] { (-9.0, -29.0), (-5, -30), (-1, -28), (4, -29), (8, -28), (13, -30) }) Bend(Fur.Dark, x, y, x + w * .5, y + 4, x + (x < 3 ? -1 : 1) + w, y + 8);
        }

        public void Arm(bool far)
        {
            Pt s = far ? ShF : ShN; Ramp f = far ? FurFar : Fur, st = far ? SteelFar : Steel; var (e, h) = Ik(s, far ? HandF : HandN, 17.5 * K, 18.5 * K, far ? EF : EN); Pt u = Unit(h - e), n = Norm(u); double sd = far ? -1 : 1;
            Is = Mat.Fur; Add(Is, f.Line, t => { t.Ribbon([s, Mix(s, e, .5), e], 22, 23, 17).Vol(f, 13, 9); for (int i = 0; i < 6; i++) { Pt q = Mix(s, e, .35 + i * .1) + Norm(Unit(e - s)) * (i % 3 * 9 - 9); t.Bend(i % 2 == 0 ? f.Dark : f.Light, q, q + Unit(e - s) * 9 + P(0, 3)); } });
            Is = Mat.Metal; for (int i = 0; i < 3; i++) { Pt b = Mix(e, h, .12 + i * .27) + n * sd * 13; Add(Is, Ink0, t => t.Shape([b - u * 6, b + n * sd * 17 - u * 2, b + u * 6]).Vol(far ? SteelFar : Spike, 3)); }
            Add(Is, Ink0, t =>
            {
                t.Ribbon([e - u * 5, Mix(e, h, .45), h - u * 5], 19, 20.5, 15).Vol(st, 12);
                foreach (double q in new[] { .1, .42, .74 }) { Pt c = Mix(e, h, q); t.Band(st.Line, .8, c - n * 22, c + u * 3, c + n * 22); t.Bend(st.Light, c - n * 22 + u * 2, c + u * 5, c + n * 22 + u * 2); foreach (int g in new[] { -1, 1 }) t.Dot(c + n * g * 11 + u * 7, st.Hi, 2); }
                t.Band(far ? CorePalette.Blood : Em, 1, Mix(e, h, .22) - n * 2, Mix(e, h, .3) + n * 2, Mix(e, h, .64) - n);
            });
            Hand(h, far, Ang(e, h) + 90, far && FarHorns);
        }
        public void Hand(Pt h, bool far, double a, bool horns)
        {
            Ramp r = far && !horns ? GloveFar : Glove; Is = Mat.Skin; At(h, a, K);
            if (horns)
            {
                void Finger(double w, params double[] v) => Tube(r, 5, [w, w, w * .8], v);
                Finger(2.3, -3.8, -4, -5.4, -11, -6.4, -17.5); Finger(2.2, 4.4, -4, 6.2, -10, 7.4, -16); Soft(r, 9, -5.8, 5, -6.8, -3, -4, -7.4, 4, -7, 6.8, -2, 5, 5); Finger(2, -1.4, -6, -1.2, -8.2, -1, -4); Finger(2, 1.9, -6, 2.1, -8, 2.2, -4); Finger(2.2, -6, 2, -4, -2.6, 2.6, -2.4);
                foreach (var (x, y) in new[] { (-5.8, -14.0), (-6.2, -16.6), (6.7, -13), (7.2, -15.4) }) Dots(r.Hi, 2, x, y); Is = Mat.Metal; Hard(Spike, 4, -6.2, 3, 6, 3, 5.4, 6, -5.8, 6);
            }
            else { Ball(r, 9, 0, 0, 7, 6.4); for (int i = 0; i < 4; i++) Tube(r, 5, [1.9, 1.9], -4.4 + i * 2.9, -4.4, -4.8 + i * 2.9, .6); Is = Mat.Metal; for (int i = 0; i < 4; i++) Hard(Spike, 3, -5.8 + i * 2.9, -4.4, -4.4 + i * 2.9, -9, -3 + i * 2.9, -4.4); }
        }

        public void Pauldron(bool far)
        {
            Ramp r = far ? SteelFar : Steel; double k = (far ? .84 : .98) * K, tilt = Lean + (far ? 1 : -1) * Math.Clamp(((far ? HandF : HandN).Y - 190) * -.12, -8, 16); Is = Mat.Metal; At(far ? ShF : ShN, tilt, k, default, far);
            foreach (var (x, y, dx, dy) in new[] { (-10.0, -6.0, -11.0, -8.0), (-3.0, -11.0, -5.0, -14.0), (5, -11, 1, -10), (-14.0, 1.0, -12.0, 0.0), (-14, 8, -9, 5) }) { double l = Math.Sqrt(dx * dx + dy * dy), nx = -dy / l * 3.2, ny = dx / l * 3.2; Hard(far ? SteelFar : Spike, 5, x + nx, y + ny, x + dx, y + dy, x - nx, y - ny); }
            Mute(r, 7, -16, 7, -15, 14, -6, 17, 5, 16, 12, 10, 12, 1); Band(far ? CorePalette.Blood : Em, .5, -15, 11, -6, 14, 4, 13, 11, 6);
            Mute(r, 7, -16, 3, -16, 9, -6, 12, 6, 11, 13, 5, 13, -2); Band(far ? CorePalette.Blood : Em, .4, -15.4, 6.6, -6, 9.4, 5, 8.4, 12, 3);
            Soft(r, 15, -16, 5, -15, -5, -7, -12, 4, -12, 12, -6, 14, 1, 5, 5, -6, 7); Bend(r.Line, -14, -1, -6, 0, 5, -1, 12.6, -5); Bend(r.Light, -14, 0, -6, 1, 5, 0, 12.6, -4); Bend(r.Line, -3, -12, -1, -5, 0, 6);
            foreach (var (x, y) in new[] { (-10.0, -4.0), (-5, -7), (3, -7.4), (8, -5), (-11, 3), (-4, 4), (4, 3), (10, 0) }) Dots(r.Hi, 2, x, y);
        }

        double HR => HeadRot + Lean * .4; Boss Hd() => At(Neck, HR, 1.13, new(50, 62));
        void HornOne(bool far)
        {
            Hd(); Ramp r = far ? HornFar : IntroGoat.Horn; double w = far ? 9.6 : 11.4; Pt[] p = far ? Q(64, 30, 79, 17, 96, 15, 108, 2, 110, -20) : Q(41, 31, 24, 14, 5, 14, -9, 1, -11, -21); Is = Mat.Prop;
            Add(Is, r.Line, t =>
            {
                t.Ribbon(p, w, w, w * .84, w * .56, 1).Vol(r, 9); var c = Curve(p, 12); double run = 0, next = 6;
                for (int i = 1; i < c.Count - 6; i++) { run += (c[i] - c[i - 1]).Length; if (run < next) continue; next += 6.6 - 2.6 * i / c.Count; Pt d = Unit(c[i + 1] - c[i - 1]), n = Norm(d) * w * 1.4, b = d * 2.4; t.Bend(r.Line, c[i] - n, c[i] + b, c[i] + n); t.Bend(r.Light, c[i] - n * .8 + d * 1.4, c[i] + b + d * 1.4, c[i] + n * .1 + d * 1.2); }
                for (int i = c.Count - 7; i + 1 < c.Count; i++) t.Band(Heat > .5 ? (i > c.Count - 4 ? Hot : Lava) : r.Hi, 2, c[i], c[i + 1]);
            });
            if (!far) { Is = Mat.Gold; Hd().Hard(Gold, 4, 26, 28, 36, 13, 41, 16, 31, 32); Line(Gold.Dark, 30, 27, 38, 16); }
        }
        public void Head()
        {
            HornOne(true); Hd(); Is = Mat.Fur; double j = Roar ? 11 : 0, w = Wind * .5;
            // beard first, the jaw lies on it
            double by = 72 + j; Mute(Fur, 9, 53, by - 4, 77, by - 3, 77, by + 9, 73 + w * .4, by + 8, 73 + w * .6, by + 19, 69 + w * .6, by + 14, 66 + w, by + 32, 61 + w * .7, by + 17, 57 + w * .7, by + 22, 57 + w * .4, by + 9, 52, by + 11);
            foreach (double x in new[] { 58.0, 63, 68, 72 }) Bend(Fur.Dark, x, by, x + w * .3, by + 9, 66 + (x - 66) * .5 + w * .7, by + 18); Is = Mat.Gold; Hard(Gold, 4, 60 + w * .4, by + 9, 73 + w * .4, by + 9, 71 + w * .5, by + 14, 62 + w * .5, by + 14);
            Is = Mat.Fur; Hard(Fur, 6, 36, 42, 18, 46 + Lift, 8, 56 + Lift, 23, 57 + Lift * .5, 38, 51); Line(Fur.Dark, 15, 53 + Lift, 34, 47); Line(FurFar.Dark, 20, 54 + Lift * .6, 34, 49);
            if (Roar) { Soft(Fur.Down, 6, 46, 62, 52, 78, 60, 84, 72, 83, 80, 76, 78, 66); Flat(Rgba.Hex("1A0A10"), 50, 58, 80, 60, 79, 74, 71, 80, 60, 80, 54, 73); Blob(Red, 57, 76, 63, 71, 71, 71, 76, 75, 70, 80, 60, 80); Flat(Ember, 62, 75, 71, 74, 71, 77, 63, 78); foreach (double x in new[] { 57.0, 62, 67, 72 }) Flat(Fur.Hi, x, 81, x + 1.4, 76.4, x + 4, 77, x + 4.4, 81); }
            Soft(Fur, 11, 34, 38, 38, 27, 50, 22, 63, 24, 71, 33, 74, 46, 81, 55, 84, 65, 78, 72, 63, 74, 52, 70, 45, 58, 37, 50);
            Rgba k = Rgba.Hex("14121A"), g = Heat > .5 ? Hot : Lava;
            // war paint: black mask, runs, burning eyes, heavy brow
            Flat(k, 35, 31, 48, 36, 61, 42, 60, 48, 54, 52, 53, 67, 50, 61, 49, 53, 42, 48, 37, 40).Flat(k, 64, 42, 77, 32, 76, 43, 74, 48, 72.6, 62, 69.6, 57, 69, 49, 64, 47).Flat(k, 44, 50, 47, 51, 46, 58);
            if (Shut) Line(Fur.Dark, 44, 45, 50, 47, 57, 46).Line(Fur.Dark, 67, 46, 73, 43); else Flat(Seam, 43, 40, 58, 44, 56, 49, 47, 47).Flat(Ember, 45, 41, 57, 44.4, 55, 48, 48, 46.4).Flat(g, 48, 42.4, 56, 45, 53, 47, 49, 45.6).Line(k, 51, 43, 51, 46).Flat(Seam, 66, 45, 75, 39, 74, 46, 69, 48.6).Flat(Ember, 67, 45, 74, 40.4, 73, 45.6, 69, 47.6).Flat(g, 69, 44.6, 73, 42, 72, 45.4).Line(k, 71, 42.6, 71, 45.6);
            Band(Fur.Light, .9, 37, 30, 48, 34, 60, 40).Band(Fur.Light, .8, 66, 39, 75, 30); Line(Fur.Hi, 58, 27, 63, 40, 65, 52).Line(Fur.Hi, 59, 27, 64, 40, 66, 52); Bend(Fur.Dark, 52, 25, 55, 32, 56, 36).Bend(Fur.Dark, 46, 26, 47, 31, 50, 34).Bend(Fur.Dark, 62, 54, 64, 60, 63, 66).Line(Fur.Dark, 40, 52, 44, 58).Line(Fur.Dark, 43, 57, 48, 64);
            Flat(k, 66, 57, 72, 58, 71, 62, 67, 61).Flat(k, 77, 58, 82, 57, 81, 61, 77, 61); if (!Roar) Bend(k, 53, 66, 61, 70, 72, 70, 83, 66); else { Band(k, .5, 49, 63, 60, 71, 72, 72, 81, 68); foreach (double x in new[] { 60.0, 77 }) Flat(Fur.Hi, x, 70, x + 3.4, 71, x + 1.4, 77); }
            Band(Gold.Dark, .9, 71, 62, 71, 67, 75, 70, 79, 68, 79, 61).Band(Gold.Mid, .6, 70.6, 62, 70.6, 67, 75, 69.6, 79, 67, 79, 61).Dots(Gold.Hi, 2, 71, 65);
            // forelock
            Mute(Fur, 5, 42, 26, 50, 17, 60, 18, 66, 27, 60 + w * .2, 25, 59 + w * .3, 34, 54 + w * .2, 27, 50 + w * .3, 32, 48, 26);
            HornOne(false);
        }

        /// <summary>The guitar axe. Origin on the string neck, x towards the blades.</summary>
        public void Axe(Pt at, double d, double s = 2.45, double slide = 30)
        {
            foreach (int m in new[] { -1, 1 })
            {
                At(at, d, s, new(slide, 0)); Is = Mat.Metal; double[] V(params double[] v) => [.. v.Select((q, i) => i % 2 == 1 ? q * m : q)];
                Mute(Steel, 9, V(57, 4, 55, 11, 45, 18, 50, 22, 56, 21, 61, 24, 72, 23.5, 82, 19.6, 90, 12, 79, 11, 74, 4)); Flat(Spike.Light, V(45, 18, 50, 22, 56, 21, 61, 24, 72, 23.5, 82, 19.6, 90, 12, 80, 16, 71, 19.4, 61, 20, 55, 18)); Line(Spike.Hi, V(46, 18.4, 50, 21, 56, 20, 61, 23, 72, 22.6, 81, 19, 88, 13)); Line(Steel.Line, V(48, 17.6, 55, 17, 61, 19, 71, 18.4, 80, 15));
                foreach (var v in new[] { V(62, 6, 60, 10, 66, 12, 64, 16), V(71, 6, 70, 10, 75, 12), V(66, 12, 72, 14.6) }) { Band(Em, .55, v); if (Heat > .6) Line(Hot, v); } Flat(Ink0, V(76.6, 17.6, 79, 15.6, 80, 18));
            }
            At(at, d, s, new(slide, 0)); Is = Mat.Cloth; Hard(Wood, 5, 10, -2, 55, -2.5, 55, 2.5, 10, 2); for (int x = 14; x < 54; x += 4) Line(Gold.Mid, x, -3, x, 3);
            Is = Mat.Metal; Hard(Steel, 5, 12, -2.5, 9, -7, 6, -4, 0, -7, 2.4, 0, 0, 7, 6, 4, 9, 7, 12, 2.5); Dots(Gold.Light, 2, 7, -2.4, 4, -2.6, 7, 1.6, 4, 1.8);
            Is = Mat.Cloth; Hard(IntroGoat.Blood, 9, 51, -4, 58, -7, 66, -5, 76, -8, 85, 0, 76, 8, 66, 5, 58, 7, 51, 4); Line(IntroGoat.Blood.Dark, 57, 5, 66, 3.4, 76, 6, 82, 0);
            foreach (double x in new[] { 59.0, 66 }) Flat(Steel.Dark, x, -3.4, x + 3.6, -3.4, x + 3.6, 3.4, x, 3.4).Dots(Gold.Light, 1, x + 1.6, -2.6, x + 1.6, -1.2, x + 1.6, .4, x + 1.6, 1.8); Flat(Steel.Light, 75, -3, 77, -3, 77, 3, 75, 3).Dots(Gold.Light, 3, 79, 3.4, 81, 1);
            for (int i = 0; i < 4; i++) Line(Heat > .6 ? Lava : Steel.Hi, 8, -1.5 + i, 76, -1.8 + i * 1.2);
        }
        public void Hold(bool far = false) { Pt h = far ? HandF : HandN; Hand(h, far, 90, false); }
    }

    public override PixelCanvas Frame(int i)
    {
        var g = new Goat { Light = Unit(P(-.45, -.8)) }; Action<PixelCanvas> fx = null; void Rest(bool arm = true) { g.Leg(true); g.Leg(false); g.Kilt(); g.Torso(); g.Collar(); if (arm) { g.Head(); g.Arm(false); g.Pauldron(false); } }
        switch (i)
        {
            case 0: // out of the dark above: knees up, everything streaming upward
                g.Hip = P(158, 182); g.Lean = 6; g.FootN = P(104, 256); g.FootF = P(206, 244); g.NeedN = 1; g.TiltN = -26; g.TiltF = 24; g.Lift = 10; g.HeadRot = 10; g.HeadY = 6; g.HandF = P(262, 120); g.HandN = P(76, 88); g.EF = 1; g.Heat = .3;
                g.Axe(P(86, 92), 118, 1.9, 44); g.Arm(true); g.Pauldron(true); Rest(); fx = o => { for (int n = 0; n < 34; n++) { double x = 40 + Rnd(n, 1) * 240, y = 20 + Rnd(n, 2) * 150; o.Rect((int)x, (int)y, 2, 26 + (int)(Rnd(n, 3) * 50), Rnd(n, 4) > .6 ? Ember : Red); } }; break;
            case 1: // impact: fist and knee in the floor
                g.Hip = P(150, 244); g.Lean = 24; g.FootN = P(98, 304); g.FootF = P(206, 304); g.Lift = 4; g.Wind = -12; g.HeadRot = 22; g.HeadX = 8; g.HeadY = 16; g.HandF = P(262, 284); g.EF = -1; g.HandN = P(84, 220); g.EN = 1; g.Heat = .9; g.Shut = true;
                g.Axe(P(84, 220), 152, 1.7, 46); g.Arm(true); g.Pauldron(true); Rest(); fx = o => { Rubble(o, 1); }; break;
            case 2: // the eyes come up first
                g.Hip = P(150, 240); g.Lean = 20; g.FootN = P(98, 304); g.FootF = P(206, 304); g.Wind = -3; g.HeadRot = -2; g.HeadX = 6; g.HeadY = 8; g.HandF = P(256, 282); g.EF = -1; g.HandN = P(84, 222); g.Heat = .9;
                g.Axe(P(84, 222), 154, 1.7, 46); g.Arm(true); g.Pauldron(true); Rest(); fx = o => Rubble(o, 0); break;
            case 3: // he rises and drags the axe up
                g.Hip = P(152, 216); g.Lean = 8; g.FootN = P(102, 304); g.FootF = P(210, 304); g.HeadRot = 8; g.HeadY = 5; g.HandF = P(242, 206); g.EF = -1; g.HandN = P(80, 200); g.Heat = .6; g.Wind = 3;
                g.Axe(P(80, 200), 130, 1.8, 42); g.Arm(true); g.Pauldron(true); Rest(); break;
            case 4: // up it goes
                g.Hip = P(156, 212); g.Lean = -8; g.FootN = P(104, 304); g.FootF = P(214, 304); g.HeadRot = -10; g.HandF = P(256, 184); g.EF = -1; g.HandN = P(66, 118); g.EN = 1; g.Heat = .9; g.Wind = 6;
                g.Axe(P(66, 116), 252, 1.55); g.Arm(true); g.Pauldron(true); Rest(); break;
            case 5: // and down: folded over the blow
                g.Hip = P(158, 222); g.Lean = -4; g.FootN = P(100, 304); g.FootF = P(220, 304); g.HeadRot = 26; g.HeadY = 12; g.HeadX = -2; g.HandF = P(216, 196); g.EF = -1; g.HandN = P(58, 176); g.Heat = 1; g.Lift = 5; g.Wind = 12; g.Shut = true;
                g.Arm(true); g.Pauldron(true); Rest(false); g.Head(); g.Axe(P(58, 178), 90, 2.1); g.Arm(false); g.Pauldron(false); fx = o => { foreach (int s in new[] { -1, 1 }) for (int n = 0; n < 9; n++) { Pt a = P(58, 300), d = Dir(-90 + s * (24 + Rnd(n, s + 5) * 58)); o.Limb(a + d * 26, a + d * (34 + Rnd(n, 8) * (s < 0 ? 22 : 56)), 2, .6, n % 2 == 0 ? Lava : Ember); } }; break;
            default: // the pose
                bool b = i == 7; g.Hip = P(166, 208); g.Lean = b ? -5 : -9; g.FootN = P(114, 304); g.FootF = P(230, 304); g.HeadRot = b ? -4 : -13; g.HeadY = b ? 2 : 0; g.HandF = b ? P(268, 84) : P(264, 72); g.EF = 1; g.FarHorns = true; g.HandN = P(62, 164); g.EN = 1; g.Roar = !b; g.Heat = 1; g.Wind = b ? -9 : 11; g.Lift = b ? 1 : 4;
                g.Arm(true); g.Pauldron(true); Rest(false); g.Head(); g.Axe(P(61, 168), 90, 2.12); g.Arm(false); g.Pauldron(false); fx = o => Fire(o, i); break;
        }
        bool hit = i >= 5; if (i > 0) g.Floor();
        g.Grade((x, y, c, m) => { double u = Math.Clamp((y - 150) / 170.0, 0, 1); double d = i == 0 ? .7 : i < 5 ? .86 : 1; c = c.Mul(1.04 * d, (.95 - u * .08) * d, (.94 - u * .14) * d); return c.To(Deep, .04 + u * .16); });
        g.Rim(1, 0, hit ? Lava : Ember, 2); g.Rim(-1, 0, hit ? Ember : Red, 2); g.Rim(0, -1, hit ? Hot : Rgba.Hex("FFB070"), 1); g.Ink(Ink); if (i > 0) g.Floor(); if (fx != null) g.After(fx); return g.C;
    }
    static readonly Rgba Ink = CorePalette.Ink;
    static void Rubble(PixelCanvas o, double k)
    {
        for (int n = 0; n < 30; n++) { double s = n % 2 == 0 ? 1 : -1, x = 160 + s * (30 + Rnd(n, 1) * 118), y = 304 - Rnd(n, 2) * (k > 0 ? 78 : 20), r = 2 + Rnd(n, 3) * 6; o.Poly([P(x - r, y), P(x - r * .3, y - r), P(x + r, y - r * .5), P(x + r * .6, y + r * .4)], Rgba.Hex(n % 3 == 0 ? "8A4428" : "352124")); }
        if (k > 0) foreach (var (c, q) in new[] { (Red, 1.0), (Ember, .7), (Lava, .42) }) foreach (int s in new[] { -1, 1 }) for (int n = 0; n < 5; n++) { double x = 160 + s * (34 + n * 22); o.Poly([P(x - 14 * q, 304), P(x + s * (10 + n * 3), 304 - (52 - n * 8) * q), P(x + 14 * q, 304)], c); }
    }
    /// <summary>Flames round his feet: tongues built from three nested colors.</summary>
    static void Fire(PixelCanvas o, int seed)
    {
        foreach (var (c, k) in new[] { (Red, 1.0), (Ember, .78), (Lava, .54), (Hot, .28) }) for (int n = 0; n < 15; n++)
        { double x = 24 + n * 19.5 + Rnd(n, seed) * 6, h = (30 + Rnd(n, seed + 9) * 62) * k, w = 12 * k, s = (Rnd(n, seed + 20) - .5) * 20; o.Poly(PixelCanvas.Smooth([P(x - w * .7, 305), P(x - w, 304 - h * .16), P(x - w * .5 + s * .1, 304 - h * .42), P(x - w * .5 + s * .8, 304 - h * .7), P(x + s * .7, 304 - h), P(x + w * .35 + s * .5, 304 - h * .62), P(x + w * .4 - s * .2, 304 - h * .42), P(x + w, 304 - h * .2), P(x + w * .7, 305)]), c); }
    }

    public override PixelCanvas Back()
    {
        var s = new Stage(W, H); var Iron = Stage.Pal("07070B", "100F17", "1B1A25", "2B2A33", "44424E", "6D6470", "A07A6A", "E8A060"); var Rock = Stage.Pal("080609", "130D12", "21161A", "352124", "573029", "8A4428", "D07028", "FFC24A"); var Lav = Stage.Pal("5C1613", "C44A18", "FF7A1A", "FFC24A", "FFF0B8");
        s.Z = 1; s.Field(0, 0, W, H, RemixForge.Goat.Sky, (x, y) => { double d = Math.Sqrt(Math.Pow((x - 220) / 300, 2) + Math.Pow((y - 190) / 210, 2)); return .1 + .6 * Math.Pow(Math.Max(0, 1 - d), 1.1) + (Fbm(x * .011, y * .026, 4) - .5) * .42; });
        // cavern teeth from the ceiling
        s.Z = .95; for (int i = 0; i < 17; i++) { double x = i * 42 - 14 + Rnd(i, 1) * 16, w = 22 + Rnd(i, 2) * 20, h = 26 + Rnd(i, 3) * 54 + Math.Abs(x - 220) * .06; s.Poly(Rock, (a, b) => .3 - (a - x) / w * .12 + Noise(a * .2, b * .06, 3) * .12, x - w, -2, x + w, -2, x + w * .3, h * .5, x + 3, h, x - w * .35, h * .55); }
        // the great skull of iron over the stage: two horns and a brow, he stands in its mouth
        s.Z = .9; foreach (int m in new[] { -1, 1 })
        {
            Pt U(double x, double y) => P(220 + m * x, y); var rib = Ribbon([U(150, 330), U(166, 220), U(158, 136), U(182, 74), U(150, 22), U(104, 14)], 34, 30, 27, 21, 13, 1);
            s.Shape(Iron, (x, y) => { double a = Math.Atan2(y - 150, (x - 220) * m - 90) * 11 + y * .06; return .38 - (x - 220) * m * .0007 + ((a % 1 + 1) % 1 < .16 ? -.16 : (a % 1 + 1) % 1 < .3 ? .1 : 0); }, rib);
        }
        // wall of amps, two rows, crooked
        void Stack(double x, double top, double w, double t, double z, int n) { s.Z = z; double h = w * .92; RemixForge.Goat.AmpHead(s, x, top, w, w * .3, t, 1); for (int i = 0; i < n; i++) RemixForge.Goat.Cab(s, x, top + w * .3 + i * h, w, h, t - i * .012, 1); }
        double[] far = [ -22, 34, 90, 146, 202, 258, 314, 370, 426, 482, 538, 594 ], fy = [ 96, 128, 160, 190, 204, 186, 158, 132, 120, 104, 116, 90 ]; for (int i = 0; i < far.Length; i++) Stack(far[i], fy[i], 56, .24 - i * .004, .7, 4);
        double[] mid = [ -52, 26, 336, 414, 492, 570 ], my = [ 150, 194, 206, 176, 190, 152 ]; for (int i = 0; i < mid.Length; i++) Stack(mid[i], my[i], 78, .3, .55, 3);
        // chains
        foreach (var (x, y) in new[] { (36.0, 120.0), (404, 96), (620, 134) }) { s.Z = .5; for (int i = 0; i < y / 9; i++) { double yy = i * 9; if (i % 2 == 0) { s.Line(Iron, .5, 1, x - 3, yy, x - 3, yy + 9, x + 3, yy + 9, x + 3, yy, x - 3, yy); } else s.Line(Iron, .4, 1.2, x, yy - 1, x, yy + 10); } }
        // stage: iron plates in perspective, cracks full of lava, a crater where he lands
        s.Z = .3; s.Field(0, 296, W, 64, Rock, (x, y) => .27 + (y - 296) * .0016 + (Math.Abs(((x - 220) / (y - 232) * 1.5 % 1 + 1) % 1) < .035 ? -.12 : 0) + (y < 299 ? .32 : (int)y is 314 or 335 ? -.1 : (int)y is 315 or 336 ? .07 : 0) + (Fbm(x * .06, y * .16, 9) - .5) * .14);
        for (int i = 0; i < 12; i++) { double a = i * 30 + 8, x = 220, y = 346; var c = new List<double>(); for (int k = 0; k < 7; k++) { double r = 26 + k * 24 + Rnd(i, k) * 8; c.Add(x + Math.Cos((a + (Rnd(i, k + 9) - .5) * 16) * Math.PI / 180) * r); c.Add(y + Math.Sin((a + (Rnd(i, k + 9) - .5) * 16) * Math.PI / 180) * r * .24); } s.Line(Lav, .4, 1.7, [.. c]); s.Line(Lav, .85, .5, [.. c]); }
        s.Light(220, 200, 250, 210, .34, .5, .95); s.Light(220, 330, 330, 90, .32, .1, .9); s.Edge(0, -1, .22, .1, .95); s.Edge(1, 0, .14, .1, .95);
        s.Shift((x, y, z) => (z < .97 ? -.24 : -.16) * Smooth(330, 560, x) - .16 * Smooth(120, 0, x) - (z > .5 && z < .97 ? Math.Max(0, 90 - y) * .0012 : 0));
        var o = s.Resolve(); o.Glow(220, 190, 230, 170, Ember, .45); o.Glow(220, 346, 230, 40, Ember, .55); o.Glow(220, 346, 110, 20, Lava, .5);
        for (int i = 0; i < 90; i++) { double x = Rnd(i, 31) * 470, y = Rnd(i, 32) * 300; int q = Rnd(i, 33) > .8 ? 2 : 1; o.Rect((int)x, (int)y, q, q, Rnd(i, 34) > .5 ? Lava : Ember); }
        return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(W, H); var K = Stage.Pal("060508", "0C0A10", "17131B", "2A1E24", "5A2E22", "C05A1E", "FFB040");
        // broken plates and spikes along the lower edge, fists of the crowd, a chain in each upper corner
        s.Z = .4; double[] V(params Pt[] p) => [.. p.SelectMany(q => new[] { q.X, q.Y })];
        for (int i = 0; i < 38; i++) { double x = i * 18 + Rnd(i, 1) * 9 - 10, y = 352 + Rnd(i, 2) * 6; s.Disc(x, y + 8, 12, 13, K, (u, v) => .16 + (v < -.6 ? .3 : 0)); }
        foreach (var (x, y, t, hr) in new[] { (22.0, 306.0, 8.0, true), (58, 326, -10, false), (92, 336, 6, true), (356, 338, -8, true), (396, 330, 8, false), (440, 336, -6, true), (500, 334, 10, false), (548, 326, -8, true), (596, 318, 6, true), (628, 304, -10, false) })
        {
            Pt a = P(x, y), d = Dir(-90 + t), n = Norm(d); s.Line(K, .2, 7, V(a - d * 60, a - d * 24)); s.Line(K, .2, 4.4, V(a - d * 30, a)); s.Line(K, .24, 6.8, V(a, a + d * 7)); foreach (double k in hr ? new[] { -5.2, 5.2 } : [ -5, -1.6, 1.8, 5 ]) s.Line(K, .24, 2.2, V(a + d * 8 + n * k, a + d * (hr ? 25 : 12) + n * k * (hr ? 1.7 : 1)));
        }
        foreach (var (x0, x1) in new[] { (-12.0, 96.0), (652, 560) }) { s.Z = .2; for (int i = 0; i < 14; i++) { double q = i / 13.0, x = x0 + (x1 - x0) * q, y = 70 * (1 - q) * (1 - q) + (x0 > 0 ? 8 : 0) - 8; s.Disc(x, y, i % 2 == 0 ? 9 : 5, i % 2 == 0 ? 6 : 9, K, (u, v) => u * u + v * v < .22 ? double.NaN : .24); } }
        s.Edge(0, -1, .5, 0, 1); s.Edge(0, -2, .3, 0, 1); return s.Resolve();
    }

    public override PixelCanvas Flash(int i)
    {
        // A crown of iron-cut rays, then pillars of pyro on both sides of him.
        var o = new PixelCanvas(W, H); Pt c = P(220, 196); double[] big = [ 150, 236, 270, 292 ], inn = [ 74, 92, 176, 262 ];
        Pt[] Crown(double r, double q) { var p = new List<Pt>(); for (int n = 0; n < 44; n++) { double a = n * 360 / 44.0 - 90; p.Add(c + Dir(a, n % 2 == 1 ? q : r * (n % 4 == 0 ? 1 : .62 + Rnd(n, 7) * .14)) ); } return [.. p]; }
        if (i < 3) foreach (var (col, k) in i == 0 ? new[] { (Deep, 1.12), (Ember, 1.0), (Lava, .84), (Hot, .66) } : i == 1 ? [ (Deep, 1.06), (Red, 1.0), (Ember, .86), (Lava, .62) ] : [ (Deep, 1.0), (Red, .9) ]) o.Poly(Crown(big[i] * k, inn[i] * k), col);
        if (i > 0 && i < 3) { double r = i == 1 ? 84 : 196; var hole = new PixelCanvas(W, H); hole.Poly(Crown(r * 1.3, r * .7), Hot); for (int k = 0; k < o.Px.Length; k++) if (hole.Px[k].A > 0) o.Px[k] = Rgba.Clear; }
        double[] tall = [ 90, 300, 330, 210 ], wide = [ 1.1, 1, .74, .36 ];
        foreach (var (col, k) in new[] { (Red, 1.0), (Ember, .76), (Lava, .5), (Hot, .26) }) foreach (var (x, m, t) in new[] { (34.0, .92, 1), (406.0, .8, 2), (96, .62, 3), (352, .56, 4) })
        {
            double h = tall[i] * m * (.82 + k * .18), w = 27 * k * wide[i] * (m + .2); double foot = i == 3 ? 344 - 90 * m : 346; var l = new List<Pt>(); var r = new List<Pt>();
            for (int n = 0; n <= 16; n++) { double q = n / 16.0, y = foot - h * q, sw = (Noise(q * 5 + i * 1.7, t, 5) - .5) * 26 * q, ww = w * (q < .12 ? .6 + q * 3.4 : 1 - Math.Pow(q, 2.2)) * (.8 + Noise(q * 9 + i, t + 7, 6) * .5) * (i == 3 ? Math.Min(1, q * 4 + .05) : 1); l.Add(P(x + sw - ww, y)); r.Add(P(x + sw + ww, y)); } r.Reverse(); l.AddRange(r); o.Poly(l, col);
        }
        for (int n = 0; n < 90; n++) { double a = Rnd(n, 51) * 360, r = 60 + Rnd(n, 52) * 120 + i * 50; Pt p = c + Dir(a, r) + P(0, -i * 8); if (p.X > 470) continue; int q = Rnd(n, 53) > .7 && i < 3 ? 3 : 2; o.Rect((int)p.X, (int)p.Y, q, q, Rnd(n, 54) > .5 ? Lava : Ember); }
        return o;
    }
}
