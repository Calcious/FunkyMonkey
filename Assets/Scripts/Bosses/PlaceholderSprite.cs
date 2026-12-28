using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>A one-unit white square, shown only when no art is assigned.</summary>
    public static class PlaceholderSprite
    {
        private static Sprite square;

        public static Sprite Square
        {
            get
            {
                if (square != null) return square;
                Texture2D t = Texture2D.whiteTexture;
                square = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), t.width);
                square.hideFlags = HideFlags.HideAndDontSave;
                return square;
            }
        }
    }
}
