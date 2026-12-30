using System.Collections.Generic;

namespace FunkyMonkey.UI
{
    /// <summary>Where one piece of a term stands inside its label. A term that wraps has one piece per line.</summary>
    public readonly struct TermBox
    {
        public readonly Term Term;
        /// <summary>Capital height only, relative to the label.</summary>
        public readonly UiRect Box;
        public TermBox(Term term, UiRect box) { Term = term; Box = box; }
    }

    /// <summary>Finds the terms in a laid out text and a place for their explanation. Engine-free, so UiForge draws the same.</summary>
    public static class TermLayout
    {
        public static List<TermBox> Boxes(PixelFont font, string text, int width, int height, TextAlign horizontal, TextAlign vertical, bool wrap, Term without = null)
        {
            var boxes = new List<TermBox>();
            text = PixelFont.Normalize(text);
            List<PlacedGlyph> glyphs = null;
            foreach (TextPart part in Glossary.Parse(text, without))
            {
                if (part.Term == null) continue;
                if (glyphs == null) glyphs = font.Layout(text, width, height, horizontal, vertical, wrap);
                int left = 0, right = 0, y = int.MinValue;
                foreach (PlacedGlyph g in glyphs)
                {
                    if (g.SourceIndex < part.Start || g.SourceIndex >= part.End) continue;
                    if (g.Y != y)
                    {
                        if (y != int.MinValue) boxes.Add(new TermBox(part.Term, new UiRect(left, y, right - left, font.CapHeight)));
                        y = g.Y;
                        left = g.X;
                    }
                    right = g.X + g.Glyph.W;
                }
                if (y != int.MinValue) boxes.Add(new TermBox(part.Term, new UiRect(left, y, right - left, font.CapHeight)));
            }
            return boxes;
        }

        /// <summary>The smallest box around every piece of one term.</summary>
        public static UiRect Around(List<TermBox> boxes, Term term)
        {
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (TermBox b in boxes)
            {
                if (b.Term != term) continue;
                x0 = System.Math.Min(x0, b.Box.X); y0 = System.Math.Min(y0, b.Box.Y);
                x1 = System.Math.Max(x1, b.Box.Right); y1 = System.Math.Max(y1, b.Box.Bottom);
            }
            return x1 < x0 ? new UiRect(0, 0, 0, 0) : new UiRect(x0, y0, x1 - x0, y1 - y0);
        }

        /// <summary>Above the word, or below it when there is no room; inside the screen and never over the word.</summary>
        public static UiRect Card(UiRect word, int width, int height)
        {
            const int gap = UiLayout.TermCard.Gap, edge = UiLayout.TermCard.Edge;
            int x = Clamp(word.X + word.W / 2 - width / 2, edge, UiLayout.Width - edge - width);
            int above = word.Y - gap - height, below = word.Bottom + gap;
            if (above >= edge) return new UiRect(x, above, width, height);
            if (below + height <= UiLayout.Height - edge) return new UiRect(x, below, width, height);
            int side = word.Right + gap + width <= UiLayout.Width - edge ? word.Right + gap : System.Math.Max(edge, word.X - gap - width);
            return new UiRect(side, Clamp(word.Y, edge, UiLayout.Height - edge - height), width, height);
        }

        public static int CardHeight(PixelFont font, Term term) => UiLayout.TermCard.Text.Y + font.MeasureHeight(term.Text, UiLayout.TermCard.Text.W) + UiLayout.TermCard.Bottom;

        private static int Clamp(int v, int low, int high) => v < low ? low : v > high ? high : v;
    }
}
