using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// A small golden record at the boss's health bar: part of a Remix Attack is still to come. It breathes slowly, and when the rest arrives it goes into the bar.
    /// Only shows what it is told. Its picture is painted here, so it needs nothing from the atlas.
    /// </summary>
    public sealed class RestMark
    {
        public const float FlySeconds = .35f, BreathSeconds = 1.6f;
        private const int Size = 15;
        private static Sprite record;

        private readonly UiRect seat;
        private readonly Image picture;
        private float flown = -1f;

        public bool Waiting { get; private set; }
        /// <summary>It can be seen, waiting or on its way.</summary>
        public bool Shown => picture.enabled;

        public RestMark(Transform parent, UiRect seat)
        {
            this.seat = seat;
            picture = UiKit.Node(parent, "Rest").gameObject.AddComponent<Image>();
            picture.sprite = Record();
            picture.raycastTarget = false;
            picture.enabled = false;
        }

        /// <param name="owed">Something is still waiting.</param>
        /// <param name="end">Where the filling of the bar ends, in pixels.</param>
        public void Tick(bool owed, UiRect bar, float end, float time, float dt, bool calm)
        {
            if (Waiting && !owed) flown = 0f;
            Waiting = owed;
            if (owed)
            {
                flown = -1f;
                picture.enabled = true;
                UiKit.Place(picture, seat);
                float breath = calm ? 1f : .85f + .15f * Mathf.Sin(time * Mathf.PI * 2f / BreathSeconds);
                picture.color = new Color(breath, breath, breath, 1f);
                return;
            }
            if (flown < 0f) return;
            flown += dt;
            float t = flown / FlySeconds;
            if (t >= 1f) { Clear(); return; }
            float x = Mathf.Lerp(seat.X + seat.W * .5f, end, t * t), y = Mathf.Lerp(seat.Y + seat.H * .5f, bar.Y + bar.H * .5f, t);
            int side = Mathf.RoundToInt(Mathf.Lerp(seat.W, 5f, t * t));
            UiKit.Place(picture, new UiRect(Mathf.RoundToInt(x - side * .5f), Mathf.RoundToInt(y - side * .5f), side, side));
            picture.color = Color.white;
        }

        /// <summary>The fight is over or left: gone at once, nothing flies.</summary>
        public void Clear()
        {
            Waiting = false;
            flown = -1f;
            picture.enabled = false;
        }

        private static Sprite Record()
        {
            if (record != null) return record;
            var paint = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            const float middle = (Size - 1) * .5f;
            Color deep = Color.Lerp(Palette.Gold, Palette.Ink, .4f);
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float dx = x - middle, dy = y - middle, r = Mathf.Sqrt(dx * dx + dy * dy);
                    bool shine = dx * dy < 0f && Mathf.Abs(Mathf.Abs(dx) - Mathf.Abs(dy)) < 1.5f;
                    paint.SetPixel(x, y, r > 7.4f ? Color.clear : r > 6.2f || r < .8f ? (Color)Palette.Ink : r < 2.6f ? (Color)Palette.Magenta : shine ? (Color)Palette.Cream : r > 4f && r < 4.9f ? deep : (Color)Palette.Gold);
                }
            paint.Apply();
            record = Sprite.Create(paint, new Rect(0, 0, Size, Size), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
            record.hideFlags = HideFlags.HideAndDontSave;
            return record;
        }
    }
}
