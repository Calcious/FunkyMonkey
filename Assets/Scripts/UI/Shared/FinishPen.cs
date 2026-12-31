using System;
using System.Collections.Generic;
using System.Globalization;

namespace FunkyMonkey.UI
{
    /// <summary>A piece of the finishing atlas and the place where it goes. Whole pixels; a tint is 0xAARRGGBB.</summary>
    public readonly struct FinishQuad
    {
        public readonly UiRect From, To;
        public readonly uint Tint;
        public readonly bool FlipX, FlipY;
        public FinishQuad(UiRect from, UiRect to, uint tint, bool flipX, bool flipY) { From = from; To = to; Tint = tint; FlipX = flipX; FlipY = flipY; }
    }

    /// <summary>Names, places and borders of the pictures in the finishing atlas.</summary>
    public sealed class FinishAtlas
    {
        public readonly struct Entry
        {
            public readonly UiRect Rect; public readonly int L, B, R, T;
            public Entry(UiRect rect, int l, int b, int r, int t) { Rect = rect; L = l; B = b; R = r; T = t; }
        }

        private readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>();
        public Entry this[string name] => entries.TryGetValue(name, out Entry e) ? e : throw new KeyNotFoundException("Not in the finishing atlas: " + name + ". Run Tools/UiForge.");

        public FinishAtlas(string map)
        {
            foreach (string raw in map.Split('\n'))
            {
                string[] p = raw.Trim().Split(' ');
                if (p.Length != 9) continue;
                int N(int i) => int.Parse(p[i], CultureInfo.InvariantCulture);
                entries[p[0]] = new Entry(new UiRect(N(1), N(2), N(3), N(4)), N(5), N(6), N(7), N(8));
            }
        }
    }

    /// <summary>Collects quads. Frames repeat their edges instead of stretching them, so patterns keep their pixels.</summary>
    public sealed class FinishPen
    {
        public const uint White = 0xFFFFFFFF;
        private readonly FinishAtlas atlas;
        public readonly List<FinishQuad> Quads = new List<FinishQuad>(512);

        public FinishPen(FinishAtlas atlas) { this.atlas = atlas; }

        public void Clear() => Quads.Clear();
        public UiRect Size(string name) => atlas[name].Rect;

        private void Quad(UiRect from, int x, int y, int w, int h, uint tint, bool flipX = false, bool flipY = false)
        {
            if (w > 0 && h > 0 && from.W > 0 && from.H > 0) Quads.Add(new FinishQuad(from, new UiRect(x, y, w, h), tint, flipX, flipY));
        }

        public void Put(string name, int x, int y, uint tint = White, bool flipX = false, bool flipY = false)
        {
            UiRect r = atlas[name].Rect;
            Quad(r, x, y, r.W, r.H, tint, flipX, flipY);
        }

        public void Middle(string name, int x, int y, uint tint = White) { UiRect r = atlas[name].Rect; Put(name, x - r.W / 2, y - r.H / 2, tint); }

        /// <summary>The left half of a symmetric picture and its mirror image.</summary>
        public void Halves(string name, int x, int y, uint tint = White) { Put(name, x, y, tint); Put(name, x + atlas[name].Rect.W, y, tint, true); }

        /// <summary>One corner of a frame, turned into all four.</summary>
        public void Corners(string name, UiRect r, uint tint = White)
        {
            UiRect s = atlas[name].Rect;
            Put(name, r.X, r.Y, tint); Put(name, r.Right - s.W, r.Y, tint, true);
            Put(name, r.X, r.Bottom - s.H, tint, false, true); Put(name, r.Right - s.W, r.Bottom - s.H, tint, true, true);
        }

        public void Fill(int x, int y, int w, int h, uint tint) { UiRect p = atlas["fin_px"].Rect; Quad(new UiRect(p.X + 1, p.Y + 1, 1, 1), x, y, w, h, tint); }

        public void Tile(string name, UiRect to, uint tint = White) => Tile(atlas[name].Rect, to, tint);

        private void Tile(UiRect s, UiRect to, uint tint)
        {
            if (s.W <= 0 || s.H <= 0) return;
            for (int y = 0; y < to.H; y += s.H)
                for (int x = 0; x < to.W; x += s.W)
                {
                    int w = Math.Min(s.W, to.W - x), h = Math.Min(s.H, to.H - y);
                    Quad(new UiRect(s.X, s.Y, w, h), to.X + x, to.Y + y, w, h, tint);
                }
        }

        public void Frame(string name, UiRect to, uint tint = White)
        {
            FinishAtlas.Entry e = atlas[name];
            UiRect s = e.Rect;
            int mw = s.W - e.L - e.R, mh = s.H - e.T - e.B, w = to.W - e.L - e.R, h = to.H - e.T - e.B;
            int[] sx = { s.X, s.X + e.L, s.Right - e.R }, sw = { e.L, mw, e.R }, dx = { to.X, to.X + e.L, to.Right - e.R }, dw = { e.L, w, e.R };
            int[] sy = { s.Y, s.Y + e.T, s.Bottom - e.B }, sh = { e.T, mh, e.B }, dy = { to.Y, to.Y + e.T, to.Bottom - e.B }, dh = { e.T, h, e.B };
            for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++) Tile(new UiRect(sx[i], sy[j], sw[i], sh[j]), new UiRect(dx[i], dy[j], dw[i], dh[j]), tint);
        }

        /// <summary>A round wave with hard edges, built from rows of pixels.</summary>
        public void Ring(int cx, int cy, int radius, int thick, uint tint)
        {
            int inner = Math.Max(0, radius - thick);
            for (int y = -radius; y <= radius; y++)
            {
                if (cy + y < -90 || cy + y > UiLayout.Height + 90) continue;
                int far = (int)Math.Sqrt(radius * radius - y * y), near = Math.Abs(y) < inner ? (int)Math.Sqrt(inner * inner - y * y) : 0;
                if (near == 0) Fill(cx - far, cy + y, far * 2, 1, tint);
                else { Fill(cx - far, cy + y, far - near, 1, tint); Fill(cx + near, cy + y, far - near, 1, tint); }
            }
        }
    }
}
