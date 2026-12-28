using System;
using System.Collections.Generic;
using System.Globalization;

// Engine-free on purpose: Tools/UiForge compiles this same file, so art mocks and the game wrap text identically.
namespace FunkyMonkey.UI
{
    public enum TextAlign { Start, Center, End }

    /// <summary>One glyph cell in the font atlas. Coordinates are pixels from the top-left corner.</summary>
    public struct PixelGlyph { public int X, Y, W, H, Advance; }

    public struct PlacedGlyph
    {
        public PixelGlyph Glyph;
        public int X, Y;       // top-left of the glyph, Y down, relative to the text box
        public int SourceIndex; // position in the normalized text, used by the typewriter
    }

    /// <summary>Bitmap font metrics and text layout. Parsed from the text map UiForge writes beside each atlas.</summary>
    public sealed class PixelFont
    {
        private readonly Dictionary<char, PixelGlyph> glyphs = new Dictionary<char, PixelGlyph>();
        public int LineHeight { get; private set; }
        /// <summary>Height of a capital letter: what vertical centering uses.</summary>
        public int CapHeight { get; private set; }

        public static PixelFont Parse(string map)
        {
            var font = new PixelFont();
            foreach (string raw in map.Split('\n'))
            {
                string[] p = raw.Trim().Split(' ');
                if (p.Length == 3 && p[0] == "font") { font.LineHeight = Int(p[1]); font.CapHeight = Int(p[2]); }
                else if (p.Length == 6)
                    font.glyphs[(char)Int(p[0])] = new PixelGlyph { X = Int(p[1]), Y = Int(p[2]), W = Int(p[3]), H = Int(p[4]), Advance = Int(p[5]) };
            }
            if (font.LineHeight <= 0 || !font.glyphs.ContainsKey('?')) throw new FormatException("Pixel font map is incomplete.");
            return font;
        }

        private static int Int(string s) => int.Parse(s, CultureInfo.InvariantCulture);

        public bool Has(char c) => glyphs.ContainsKey(c);

        public PixelGlyph Get(char c)
        {
            if (glyphs.TryGetValue(c, out PixelGlyph g) || glyphs.TryGetValue(char.ToUpperInvariant(c), out g)) return g;
            return glyphs['?'];
        }

        /// <summary>Replaces typographic characters with ones the font draws.</summary>
        public static string Normalize(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Replace("\r", "").Replace('\u2019', '\'').Replace('\u2018', '\'').Replace('\u201C', '"').Replace('\u201D', '"')
                .Replace('\u2013', '-').Replace('\u2014', '-').Replace("\u2026", "...").Replace('\u00A0', ' ').Replace('\t', ' ');
        }

        /// <summary>Width in pixels of one line, without the trailing letter gap.</summary>
        public int Measure(string line)
        {
            int width = 0, last = 0;
            foreach (char c in line)
            {
                PixelGlyph g = Get(c);
                last = g.Advance - g.W;
                width += g.Advance;
            }
            return Math.Max(0, width - Math.Max(0, last));
        }

        private struct Line { public int Start, Length; }

        // A width of zero or less means no wrapping. Words longer than a line are broken by character.
        private List<Line> Wrap(string text, int maxWidth)
        {
            var lines = new List<Line>();
            int start = 0;
            while (start <= text.Length)
            {
                int end = text.IndexOf('\n', start);
                if (end < 0) end = text.Length;
                int from = start;
                while (true)
                {
                    int fit = FitCount(text, from, end, maxWidth);
                    lines.Add(new Line { Start = from, Length = fit });
                    from += fit;
                    if (from >= end) break;
                    while (from < end && text[from] == ' ') from++;
                    if (from >= end) break;
                }
                start = end + 1;
            }
            return lines;
        }

        private int FitCount(string text, int from, int end, int maxWidth)
        {
            if (maxWidth <= 0) return end - from;
            int width = 0, lastSpace = -1;
            for (int i = from; i < end; i++)
            {
                PixelGlyph g = Get(text[i]);
                if (text[i] == ' ') lastSpace = i;
                else if (width + g.W > maxWidth && i > from) return (lastSpace > from ? lastSpace : i) - from;
                width += g.Advance;
            }
            return end - from;
        }

        public int LineCount(string text, int maxWidth) => Wrap(Normalize(text), maxWidth).Count;

        public int MeasureHeight(string text, int maxWidth) => (LineCount(text, maxWidth) - 1) * LineHeight + CapHeight;

        /// <summary>Places every visible glyph inside a box of the given size.</summary>
        public List<PlacedGlyph> Layout(string text, int boxWidth, int boxHeight, TextAlign horizontal, TextAlign vertical, bool wrap)
        {
            text = Normalize(text);
            var placed = new List<PlacedGlyph>(text.Length);
            if (text.Length == 0) return placed;
            List<Line> lines = Wrap(text, wrap ? boxWidth : 0);
            int height = (lines.Count - 1) * LineHeight + CapHeight;
            int y = vertical == TextAlign.Start ? 0 : vertical == TextAlign.Center ? FloorHalf(boxHeight - height) : boxHeight - height;
            foreach (Line line in lines)
            {
                int width = Measure(text.Substring(line.Start, line.Length));
                int x = horizontal == TextAlign.Start ? 0 : horizontal == TextAlign.Center ? FloorHalf(boxWidth - width) : boxWidth - width;
                for (int i = line.Start; i < line.Start + line.Length; i++)
                {
                    PixelGlyph g = Get(text[i]);
                    if (text[i] != ' ') placed.Add(new PlacedGlyph { Glyph = g, X = x, Y = y, SourceIndex = i });
                    x += g.Advance;
                }
                y += LineHeight;
            }
            return placed;
        }

        private static int FloorHalf(int v) => v >= 0 ? v / 2 : (v - 1) / 2;
    }
}
