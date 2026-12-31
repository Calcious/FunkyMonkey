using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The light around the Remix Meter: gentle from 90%, unmistakable at 100%, with rings that leave the bar and a gleam that runs along it.
    /// Draws its own small pictures, so the interface atlas does not grow.
    /// </summary>
    public sealed class MeterGlow
    {
        public const float NearlyReady = .9f;
        private const int Halo = 24, Edge = 11, Rings = 2, NearReach = 7, FullReach = 12, RingReach = 16, GleamWidth = 10;
        private const float RingSeconds = .8f, GleamSeconds = 1.1f;
        private static Sprite soft, frame;

        private readonly UiRect bar, icon;
        private readonly Image halo, iconHalo, gleam;
        private readonly Image[] rings = new Image[Rings];

        /// <summary>0 is no light at all, 1 as bright as it gets.</summary>
        public float Strength { get; private set; }

        public MeterGlow(Transform parent, UiRect bar, UiRect icon)
        {
            this.bar = bar;
            this.icon = icon;
            iconHalo = Make(parent, Soft());
            halo = Make(parent, Soft());
            for (int i = 0; i < Rings; i++) rings[i] = Make(parent, Frame());
            gleam = Make(parent, null);
        }

        /// <summary>The gleam lies on the filling, so it goes over it once that is there.</summary>
        public void BringGleamForward() => gleam.transform.SetAsLastSibling();

        private static Image Make(Transform parent, Sprite sprite)
        {
            var image = UiKit.Node(parent, "Glow").gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
            image.raycastTarget = false;
            image.enabled = false;
            return image;
        }

        /// <summary>How bright it is: nothing below 90%, a slow gentle breath up to 100%, then a strong beat. Never faster than three times a second.</summary>
        public static float StrengthAt(float share, float time, bool calm)
        {
            if (share < NearlyReady) return 0f;
            if (share < 1f) return calm ? .6f : .55f + .2f * Mathf.Sin(time * 4f);
            return calm ? .9f : .88f + .12f * Mathf.Sin(time * 9f);
        }

        /// <param name="lit">How far the bar is filled, in pixels.</param>
        public void Draw(float share, int lit, float time, bool calm)
        {
            Strength = StrengthAt(share, time, calm);
            bool near = Strength > 0f, full = share >= 1f;
            halo.enabled = iconHalo.enabled = near;
            gleam.enabled = full && !calm;
            if (near)
            {
                int reach = Mathf.RoundToInt(full ? Mathf.Lerp(FullReach - 4, FullReach, (Strength - .76f) / .24f) : NearReach);
                Color color = Palette.Alpha(full ? Color.Lerp(Palette.Magenta, Palette.Gold, .35f) : Palette.Magenta, Strength);
                Around(halo, bar, reach);
                Around(iconHalo, icon, reach - 2);
                halo.color = iconHalo.color = color;
            }
            for (int i = 0; i < Rings; i++)
            {
                rings[i].enabled = full && !calm;
                if (!rings[i].enabled) continue;
                float t = Mathf.Repeat(time / RingSeconds + i / (float)Rings, 1f);
                Around(rings[i], bar, Mathf.RoundToInt(RingReach * t) + 1);
                rings[i].color = Palette.Alpha(i == 0 ? Palette.Gold : Palette.Magenta, 1f - t);
            }
            if (!gleam.enabled) return;
            int at = Mathf.RoundToInt(Mathf.Lerp(-GleamWidth, lit, Mathf.Repeat(time / GleamSeconds, 1f)));
            int left = Mathf.Max(0, at), right = Mathf.Min(lit, at + GleamWidth);
            gleam.enabled = right > left;
            UiKit.Place(gleam, new UiRect(bar.X + 2 + left, bar.Y + 2, Mathf.Max(1, right - left), bar.H - 4));
            gleam.color = Palette.Alpha(Color.white, .6f);
        }

        private static void Around(Image image, UiRect r, int reach) => UiKit.Place(image, new UiRect(r.X - reach, r.Y - reach, r.W + reach * 2, r.H + reach * 2));

        // Four hard steps instead of a smooth fade, like every other light in the game.
        private static Sprite Soft()
        {
            if (soft == null) soft = Paint((x, y) =>
            {
                float far = Mathf.Max(Edge - Mathf.Min(Mathf.Min(x, y), Mathf.Min(Halo - 1 - x, Halo - 1 - y)), 0f), across = Mathf.Max(Edge - Mathf.Min(x, Halo - 1 - x), 0f), up = Mathf.Max(Edge - Mathf.Min(y, Halo - 1 - y), 0f);
                float d = Mathf.Max(far, Mathf.Sqrt(across * across + up * up)) / Edge;
                return d >= 1f ? 0f : d > .75f ? .2f : d > .5f ? .45f : d > .25f ? .75f : 1f;
            });
            return soft;
        }

        private static Sprite Frame()
        {
            if (frame == null) frame = Paint((x, y) =>
            {
                int edge = Mathf.Min(Mathf.Min(x, y), Mathf.Min(Halo - 1 - x, Halo - 1 - y)), corner = Mathf.Min(x, Halo - 1 - x) + Mathf.Min(y, Halo - 1 - y);
                return corner < 3 ? 0f : edge < 1 || corner < 5 ? 1f : 0f;
            });
            return frame;
        }

        private static Sprite Paint(System.Func<int, int, float> alpha)
        {
            var picture = new Texture2D(Halo, Halo, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            for (int y = 0; y < Halo; y++) for (int x = 0; x < Halo; x++) picture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha(x, y)));
            picture.Apply();
            var made = Sprite.Create(picture, new Rect(0, 0, Halo, Halo), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, Vector4.one * Edge);
            made.hideFlags = HideFlags.HideAndDontSave;
            return made;
        }
    }
}
