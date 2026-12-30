using ForgeCore;
using FunkyMonkey.UI;
using T = FunkyMonkey.UI.TitleMotion;
namespace TitleForge;

/// <summary>Draws the title at any screen shape the way the game does, from the same TitleMotion numbers, in menu pixels.</summary>
public sealed class Scene(PixelCanvas[] layers, PixelCanvas[] strips, PixelCanvas mask, PixelCanvas fx)
{
    static readonly Rgba Shine = new(255, 248, 232); static readonly Rgba[] Tints = [new(255, 142, 178), new(236, 92, 140), new(255, 200, 92), new(255, 122, 64), new(255, 240, 200)];

    public PixelCanvas Render(int w, int h, float t, bool calm = false, float arrive = 0, (float x, float y)? sway = null)
    {
        var o = new PixelCanvas(w, h); o.Fill(CorePalette.Ink); int left = (w - 640) / 2, top = h - 360; float sx = sway?.x ?? T.Blend(T.DriftX(t), 0), sy = sway?.y ?? T.Blend(T.DriftY(t), 0);
        for (int l = 0; l < T.LayerCount; l++)
        {
            int x = left + (int)MathF.Round(T.OffsetX(l, sx)), y = top + (int)MathF.Round(T.OffsetY(l, sy, arrive)) - (l == T.Logo ? (int)T.LogoLift(h) : 0); var cut = T.Cut[l];
            if (layers[l] != null) Blit(o, layers[l], x + (int)cut.X, y + (int)cut.Y, 0, 0, layers[l].Width, layers[l].Height, null);
            for (int i = 0; i < T.Strips.Length; i++) { var s = T.Strips[i]; if (s.Layer != l) continue; int f = T.Frame(i, t, calm); Blit(o, strips[i], x + s.X, y + s.Y, f % s.Columns * s.W, f / s.Columns * s.H, s.W, s.H, null); }
            for (int i = 0; i < T.Stars; i++) { int cell = T.StarLayer(i) == l ? T.StarCell(i, t, calm) : -1; if (cell < 0) continue; var b = T.Star(i); var u = T.StarBox(cell); Blit(o, fx, x + (int)b.X, y + (int)b.Y, (int)u.X, (int)u.Y, T.StarSize, T.StarSize, Shine); }
            if (l == T.Sky) Motes(o, false, t, left, top); if (l == T.Front) Motes(o, true, t, left, top);
            if (l == T.Logo && T.Sheen(t, calm, out int from)) for (int j = 0; j < mask.Height; j++) for (int i = 0; i < T.SheenWidth; i++) { int mx = from + (mask.Height - j) / T.SheenSlope + i; if (mask.Get(mx, j).A > 0) o.Set(x + (int)cut.X + mx, y + (int)cut.Y + j, Shine with { A = (byte)(255 * T.SheenAlpha) }); }
        }
        return o;
    }
    static void Motes(PixelCanvas o, bool near, float t, int left, int top) { for (int i = 0; i < (near ? T.NearMotes : T.FarMotes); i++) { var m = T.GetMote(near, i, t); var u = m.Petal ? T.PetalBox(m.Cell) : T.EmberBox; Blit(o, fx0, left + (int)m.X, top + (int)m.Y, (int)u.X, (int)u.Y, m.Size, m.Size, Tints[m.Tint]); } }
    static readonly PixelCanvas fx0 = Fx.Sheet();
    static void Blit(PixelCanvas o, PixelCanvas s, int x, int y, int u, int v, int w, int h, Rgba? tint) { for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { var p = s.Px[(v + j) * s.Width + u + i]; if (p.A > 0) o.Set(x + i, y + j, tint is { } k ? k with { A = p.A } : p); } }
}
