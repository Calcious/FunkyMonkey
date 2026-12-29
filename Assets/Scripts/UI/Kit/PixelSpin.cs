using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// A round sprite that turns without leaving the pixel grid: every canvas pixel picks one sprite pixel,
    /// so nothing blurs or tilts the way a rotated transform would.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PixelSpin : MaskableGraphic
    {
        private Sprite sprite;
        private float degrees;

        public Sprite Sprite { get => sprite; set { if (sprite == value) return; sprite = value; SetAllDirty(); } }
        /// <summary>Clockwise.</summary>
        public float Degrees { get => degrees; set { if (degrees == value) return; degrees = value; SetVerticesDirty(); } }
        public override Texture mainTexture => sprite != null ? sprite.texture : s_WhiteTexture;

        public static PixelSpin Create(Transform parent, UiRect r)
        {
            var spin = UiKit.Node(parent, "Spin").gameObject.AddComponent<PixelSpin>();
            spin.raycastTarget = false;
            return UiKit.Place(spin, r);
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (sprite == null) return;
            Rect box = GetPixelAdjustedRect(), source = sprite.rect;
            Texture texture = sprite.texture;
            int size = Mathf.RoundToInt(source.width);
            float middle = size / 2f, angle = degrees * Mathf.Deg2Rad, cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            Color32 tint = color;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    // Y points up here, so a clockwise turn looks the source up counter-clockwise.
                    float dx = x + .5f - middle, dy = y + .5f - middle;
                    if (dx * dx + dy * dy > middle * middle) continue;
                    int sx = Mathf.Clamp(Mathf.FloorToInt(dx * cos - dy * sin + middle), 0, size - 1), sy = Mathf.Clamp(Mathf.FloorToInt(dx * sin + dy * cos + middle), 0, size - 1);
                    var uv = new Vector2((source.x + sx + .5f) / texture.width, (source.y + sy + .5f) / texture.height);
                    float left = box.xMin + x, bottom = box.yMin + y;
                    int i = vh.currentVertCount;
                    vh.AddVert(new Vector3(left, bottom), tint, uv);
                    vh.AddVert(new Vector3(left, bottom + 1f), tint, uv);
                    vh.AddVert(new Vector3(left + 1f, bottom + 1f), tint, uv);
                    vh.AddVert(new Vector3(left + 1f, bottom), tint, uv);
                    vh.AddTriangle(i, i + 1, i + 2);
                    vh.AddTriangle(i, i + 2, i + 3);
                }
        }
    }
}
