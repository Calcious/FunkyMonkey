using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Draws a key cap, pad glyph or joining word.</summary>
    public static class UiGlyph
    {
        public static int Width(ControlPiece piece, InputKind kind)
        {
            UiTheme.EnsureLoaded();
            if (piece.Word != null) return UiTheme.Body.Measure(piece.Word);
            if (piece.Key != null) return Mathf.Max(16, UiTheme.Body.Measure(piece.Cap(kind)) + 10);
            Sprite sprite = UiTheme.Get(piece.Sprite(kind));
            return sprite != null ? Mathf.RoundToInt(sprite.rect.width) : 16;
        }

        /// <returns>The width drawn.</returns>
        public static int Draw(Transform parent, ControlPiece piece, InputKind kind, int x, int y)
        {
            int width = Width(piece, kind);
            if (piece.Word != null) UiKit.Label(parent, piece.Word, new UiRect(x, y, width, 16), UiTheme.Dim);
            else UiKit.Img(parent, piece.Key != null ? "key" : piece.Sprite(kind), new UiRect(x, y, width, 16));
            if (piece.Key != null) UiKit.Label(parent, piece.Cap(kind), new UiRect(x, y, width, 13), Palette.Ink, TextAlign.Center).Shadow = false;
            return width;
        }
    }
}
