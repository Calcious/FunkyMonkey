using ForgeCore;
namespace CharacterForge;

/// <summary>One picture over any background as the game shows it, with the blade as carried or as long as in a swing (KatanaInHand.cs, KatanaBlade.shader).</summary>
public static partial class FunkyKatanas
{
    const double LiftMax = 4, BodyRows = 1;
    /// <summary>Added to Held.Grown: the longer blade keeps its place between his body and his head, because he only carries it. Without it the game draws a longer blade over all of him.</summary>
    public const double Keeps = 2;
    static (double grown, bool keeps) Split(double g) => g >= Keeps ? (g - Keeps, true) : (g, false);
    /// <summary>Takes the painted sword out of a marked picture. The longer blade lifts towards its point, so it would not cover all of it.</summary>
    public static void Wipe(Fig f, Fig bare) { for (int i = 0; i < f.C.Px.Length; i++) if (f.C.Px[i].A == Old) f.C.Px[i] = bare.C.Px[i].A == 255 ? bare.C.Px[i].WithAlpha(Free) : bare.C.Px[i]; }
    public static double Long(Held s, double grown)
    { grown = Split(grown).grown;
        double tip = TipOf(s), l = tip * (1 + .5 * grown), down = Math.Sin(s.Angle * Math.PI / 180);
        if (grown > 0 && down > .05) l = Math.Min(l, (138 - s.At.Y) / down); return Math.Max(tip, l);
    }
    public static Pt PointOf(Held s, double grown) { grown = Split(grown).grown; double tip = Long(s, grown); Pt e = Geo.Dir(s.Angle + 90) * (s.Mirrored ? -1 : 1); return Hand(s) + Geo.Dir(s.Angle, tip) - e * (LiftMax * grown * Math.Min(1, tip / 45)); }
    static (double top, double rows) Slim(double x, double tip, double grown)
    {
        double t = Math.Clamp((x - Guard) / Math.Max(1, tip - Guard), 0, 1), all = 3 + BodyRows * grown;
        return (.25 - all * .5 - LiftMax * grown * t * t * Math.Min(1, tip / 45), Math.Min(all, 1 + Math.Max(0, tip - x) * .6));
    }
    static Rgba AtLong(string key, Held s, int x, int y, double tip, double grown)
    {
        if (s.Blade <= 0 || grown <= 0) return At(key, s, x, y);
        Pt q = Seen(s, x, y);
        if (q.X > Guard + 3)
        {
            var (top, rows) = Slim(q.X, tip, grown); double v = q.Y - top, a = Along(q.X, tip);
            if (q.X >= tip || v < 0 || v >= rows) return Rgba.Clear;
            bool extra = v >= 2 && v < rows - 1;
            if (v < 1 && rows > 2) { a = Math.Min(a, 28.9); q = new(a, Curve((int)a).top + .25); }
            else if (v < rows - 1) { a = Math.Min(a, 36.9); var c = Curve((int)a); q = new(a, c.top + c.rows - 2 + .25); }
            else { var c = Curve((int)a); q = new(a, c.top + c.rows - 1 + .25); }
            var hit = Big(key).Get((int)Math.Floor((q.X + HandX) * Fine), (int)Math.Floor((q.Y + HandY + .25) * Fine)); return extra && hit.A > 0 ? hit.WithAlpha(255) : hit;
        }
        return Big(key).Get((int)Math.Floor((q.X + HandX) * Fine), (int)Math.Floor((q.Y + HandY + .25) * Fine));
    }
    public static void Onto(PixelCanvas o, Fig f, int ox, int oy, string key, double heat, double time, double grown = 0)
    {
        for (int y = 0; y < f.H; y++) for (int x = 0; x < f.W; x++) { var p = f.C.Px[y * f.W + x]; if (p.A == 0 || !o.Inside(ox + x, oy + y)) continue; int i = (oy + y) * o.Width + ox + x; o.Px[i] = p.A >= Old ? p.WithAlpha(255) : Rgba.Lerp(o.Px[i], p.WithAlpha(255), p.A / 255.0); }
        if (f.Swords.Count == 0) return; (grown, bool keeps) = Split(grown); var s = f.Swords[^1]; double tip = Long(s, grown); bool above = grown > 0 && !keeps && s.Blade > 0; Rgba near = H(Glows[key].near), far = H(Glows[key].far), line = H(Glows[key].line); if (grown > 0) line = Rgba.Lerp(H("000000"), line, .55);
        for (int y = -30; y < f.H + 30; y++) for (int x = -30; x < f.W + 30; x++)
        {
            if (!o.Inside(ox + x, oy + y)) continue; bool inside = f.C.Inside(x, y); byte mark = inside ? f.C.Px[y * f.W + x].A : (byte)0; int i = (oy + y) * o.Width + ox + x; Pt q = Seen(s, x, y); if (mark == Before && !(above && q.X > Guard)) continue; var c = AtLong(key, s, x, y, tip, grown);
            if (c.A > 0)
            {
                double at = Along(q.X, tip); if (c.A == Wire) c = Rgba.Lerp(c, H(Wires[key]), Lit(SegmentAt(at), heat, time, 1));
                if (s.Blade > 0 && at > Guard && (int)Math.Floor(at) == Guard + (int)Math.Floor(time * (24 + heat * 60)) % 90) c = Rgba.Lerp(c, H("FFFFFF"), .45);
                o.Px[i] = c.WithAlpha(255); continue;
            }
            bool rim = AtLong(key, s, x - 1, y, tip, grown).A > 0 || AtLong(key, s, x + 1, y, tip, grown).A > 0 || AtLong(key, s, x, y - 1, tip, grown).A > 0 || AtLong(key, s, x, y + 1, tip, grown).A > 0;
            if (rim && grown > .5 && q.X > Guard + 2) { var (top, rows) = Slim(q.X, tip, grown); if (q.Y > top + rows * .5) { o.Px[i] = near; continue; } }
            if (rim || mark == Old) { o.Px[i] = line; continue; }
            double a;
            if (s.Blade <= 0)
            {
                a = mark == Free && q.X > 6 && q.X < 40 && Math.Abs(q.Y - 1.2 * Math.Sin(Math.PI * (q.X - 3) / 36)) < 1.3 ? Math.Abs((q.X - time * 30) % 60) < 4 ? .85 : .4 : 0;
                if (a > 0) o.Px[i] = Plus(o.Px[i], near, a); continue;
            }
            a = grown > .5 ? 0 : Halo(key, q, tip, heat, time); if (a > 0) o.Px[i] = Plus(o.Px[i], a > .34 ? near : far, a);
        }
    }
}
