using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Emo Owl's two kinds of dark. A breath: everything behind the fighters gets a little dimmer. And night: all is black except a
    /// soft circle around Funky. Hazards, warnings, eyes and the glint are drawn above both.
    /// </summary>
    public class NightFx : MonoBehaviour
    {
        /// <summary>Units around Funky that stay lit, and where the dark is complete.</summary>
        public const float Radius = 4.2f, Edge = 5.4f;
        public const float NightAlpha = 0.8f, DimAlpha = 0.2f, FadeIn = 0.2f, FadeOut = 0.3f, DimFade = 0.12f;
        private const int PixelsPerUnit = 16, Width = 768, Height = 512, Steps = 4;

        private SpriteRenderer night, dim;
        private Texture2D nightPicture, dimPicture;
        private float nightNow, dimNow;

        public float Night => nightNow;
        public float Dim => dimNow;

        /// <summary>How dark it is this far from him, 0 to 1. In a few steps, like everything drawn here.</summary>
        public static float DarkAt(float distance) => Mathf.Ceil(Mathf.Clamp01((distance - Radius) / (Edge - Radius)) * Steps) / Steps;

        /// <summary>Call every frame.</summary>
        public void Tick(bool nightWanted, bool dimWanted, Vector2 light, Vector2 view, float dt)
        {
            nightNow = Mathf.MoveTowards(nightNow, nightWanted ? 1f : 0f, dt / (nightWanted ? FadeIn : FadeOut));
            dimNow = Mathf.MoveTowards(dimNow, dimWanted ? 1f : 0f, dt / DimFade);
            Show(ref night, nightNow * NightAlpha, light, FxOrder.Night);
            Show(ref dim, dimNow * DimAlpha, view, FxOrder.Dim);
        }

        public void Clear()
        {
            nightNow = dimNow = 0f;
            if (night != null) night.enabled = false;
            if (dim != null) dim.enabled = false;
        }

        private void Show(ref SpriteRenderer picture, float alpha, Vector2 at, int order)
        {
            if (alpha <= 0f) { if (picture != null) picture.enabled = false; return; }
            if (picture == null) picture = Create(order);
            picture.enabled = true;
            picture.color = Palette.Alpha(OwlColors.Void, alpha);
            picture.transform.position = PixelMath.Snap((Vector3)at);
        }

        private SpriteRenderer Create(int order)
        {
            bool hole = order == FxOrder.Night;
            var go = new GameObject(hole ? "Night" : "Dim");
            go.transform.SetParent(transform, false);
            var r = go.AddComponent<SpriteRenderer>();
            VfxLibrary library = VfxLibrary.Load();
            if (library != null && library.effectMaterial != null) r.sharedMaterial = library.effectMaterial;
            r.sortingOrder = order;
            if (hole)
            {
                nightPicture = Paint(Width, Height, true);
                r.sprite = Sprite.Create(nightPicture, new Rect(0f, 0f, Width, Height), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
            else
            {
                dimPicture = Paint(4, 4, false);
                r.sprite = Sprite.Create(dimPicture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f, 0, SpriteMeshType.FullRect);
                go.transform.localScale = new Vector3(Width / PixelsPerUnit, Height / PixelsPerUnit, 1f);
            }
            return r;
        }

        private static Texture2D Paint(int width, int height, bool hole)
        {
            var picture = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    float far = new Vector2(x + 0.5f - width * 0.5f, y + 0.5f - height * 0.5f).magnitude / PixelsPerUnit;
                    pixels[y * width + x] = new Color32(255, 255, 255, (byte)(hole ? DarkAt(far) * 255f : 255f));
                }
            picture.SetPixels32(pixels);
            picture.Apply(false, true);
            return picture;
        }

        private void OnDestroy()
        {
            if (night != null) Destroy(night.sprite);
            if (dim != null) Destroy(dim.sprite);
            if (nightPicture != null) Destroy(nightPicture);
            if (dimPicture != null) Destroy(dimPicture);
        }
    }

    /// <summary>His colors. Crimson is missing on purpose: it belongs to the arcs and the moon.</summary>
    public static class OwlColors
    {
        public static readonly Color Void = new Color32(0x0B, 0x0B, 0x12, 255), Violet = new Color32(0xA7, 0x8B, 0xFF, 255), Moon = new Color32(0xD8, 0xD4, 0xE6, 255);
    }
}
