using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Puts a FinishScene on the screen: the painted light, then everything behind the texts, then everything in front of them.</summary>
    public sealed class FinishView : MonoBehaviour
    {
        private const float PicturesPerSecond = 30f, LightsPerSecond = 12f;
        private static FinishAtlas atlas;

        private RectTransform root;
        private RawImage wall;
        private Texture2D canvas;
        private FinishLights lights;
        private FinishQuads back, front;
        private Image flash;
        private float nextPicture, nextLight;
        private int color;

        public FinishScene Scene { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { atlas = null; }

        public static FinishAtlas Atlas
        {
            get
            {
                if (atlas != null) return atlas;
                var map = Resources.Load<TextAsset>("UI/finish_atlas_map");
                if (map == null) throw new MissingReferenceException("UI map is missing: Resources/UI/finish_atlas_map. Run Tools/UiForge.");
                return atlas = new FinishAtlas(map.text);
            }
        }

        /// <param name="root">The whole screen; the light fills it.</param>
        /// <param name="behind">Holds the frames, below all texts.</param>
        /// <param name="before">Holds what flies in front of the texts.</param>
        public static FinishView Create(RectTransform root, Transform behind, Transform before)
        {
            var view = root.gameObject.AddComponent<FinishView>();
            view.root = root;
            view.wall = UiKit.Node(root, "Light").gameObject.AddComponent<RawImage>();
            view.wall.raycastTarget = false;
            view.wall.transform.SetAsFirstSibling();
            RectTransform t = view.wall.rectTransform;
            t.anchorMin = t.anchorMax = t.pivot = UiKit.Center;
            view.back = Layer(behind);
            view.front = Layer(before);
            view.flash = UiKit.Fill(root, Color.clear);
            view.flash.enabled = false;
            return view;
        }

        private static FinishQuads Layer(Transform parent)
        {
            var layer = UiKit.Node(parent, "Pieces").gameObject.AddComponent<FinishQuads>();
            layer.raycastTarget = false;
            UiKit.Place(layer, UiLayout.Full);
            return layer;
        }

        /// <param name="rgb">0xRRGGBB of the boss.</param>
        public void Begin(FinishPlan plan, int rgb)
        {
            Scene = new FinishScene(Atlas, plan, rgb, UiServices.Settings.ReducedFlashing);
            color = rgb;
            lights = null;
            nextPicture = nextLight = 0f;
        }

        /// <summary>Shows this moment. The light is painted less often than the pieces move.</summary>
        /// <param name="now">Draws even if the last picture is young; the end of the show must not wait.</param>
        public void Show(float time, bool over, bool shortStrip, bool now = false)
        {
            if (!now && time < nextPicture) return;
            nextPicture = time + 1f / PicturesPerSecond - .004f;
            Scene.Step(time, over, shortStrip);
            back.Show(Scene.Back.Quads);
            front.Show(Scene.Front.Quads);
            float white = Scene.Flash;
            flash.enabled = white > 0f;
            flash.color = new Color(1f, 1f, 1f, white);
            if (!now && time < nextLight) return;
            nextLight = time + 1f / LightsPerSecond - .004f;
            PaintLight();
        }

        private void PaintLight()
        {
            // As many pixels as the screen has at this interface scale, so wide screens are filled as well.
            Rect area = root.rect;
            int w = Mathf.Clamp(Mathf.CeilToInt(area.width / 2f) * 2, UiLayout.Width, 1280), h = Mathf.Clamp(Mathf.CeilToInt(area.height / 2f) * 2, UiLayout.Height, 800);
            if (lights == null || lights.Width != w || lights.Height != h)
            {
                lights = new FinishLights(w, h, UiLayout.Result.RecordX, UiLayout.Result.RecordY, color, 0xFFF0B0);
                if (canvas != null) Remove(canvas);
                canvas = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
                wall.texture = canvas;
                wall.uvRect = new Rect(0f, 1f, 1f, -1f);   // the first painted row is the top one
                wall.rectTransform.sizeDelta = new Vector2(w, h);
            }
            lights.Paint(Scene.Light());
            canvas.SetPixelData(lights.Pixels, 0);
            canvas.Apply(false);
        }

        private static void Remove(Object thing) { if (Application.isPlaying) Destroy(thing); else DestroyImmediate(thing); }

        private void OnDestroy() { if (canvas != null) Remove(canvas); }
    }

    /// <summary>One mesh for hundreds of small pictures from the finishing atlas.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class FinishQuads : MaskableGraphic
    {
        private Texture2D atlas;
        private List<FinishQuad> quads;

        public override Texture mainTexture => atlas != null ? atlas : atlas = UiTheme.Picture("finish_atlas");

        public void Show(List<FinishQuad> pieces) { quads = pieces; SetVerticesDirty(); }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (quads == null) return;
            Rect r = GetPixelAdjustedRect();
            float w = mainTexture.width, h = mainTexture.height;
            // Sixteen bits count the corners of one interface mesh.
            int count = Mathf.Min(quads.Count, 16000);
            for (int i = 0; i < count; i++)
            {
                FinishQuad q = quads[i];
                float x0 = r.xMin + q.To.X, y1 = r.yMax - q.To.Y, x1 = x0 + q.To.W, y0 = y1 - q.To.H;
                float u0 = q.From.X / w, u1 = q.From.Right / w, v1 = 1f - q.From.Y / h, v0 = 1f - q.From.Bottom / h;
                if (q.FlipX) (u0, u1) = (u1, u0);
                if (q.FlipY) (v0, v1) = (v1, v0);
                var tint = new Color32((byte)(q.Tint >> 16), (byte)(q.Tint >> 8), (byte)q.Tint, (byte)(q.Tint >> 24));
                int k = vh.currentVertCount;
                vh.AddVert(new Vector3(x0, y0), tint, new Vector2(u0, v0));
                vh.AddVert(new Vector3(x0, y1), tint, new Vector2(u0, v1));
                vh.AddVert(new Vector3(x1, y1), tint, new Vector2(u1, v1));
                vh.AddVert(new Vector3(x1, y0), tint, new Vector2(u1, v0));
                vh.AddTriangle(k, k + 1, k + 2);
                vh.AddTriangle(k, k + 2, k + 3);
            }
        }
    }
}
