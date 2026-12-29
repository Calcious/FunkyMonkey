using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The title poster as moving layers: a turning record of a sun, the crew in three rows, smoke, embers and glints.
    /// Create returns null when the art from Tools/TitleForge is missing, and the caller shows a plain picture. All timing lives in TitleMotion.
    /// </summary>
    public sealed class TitleBackdrop : MonoBehaviour
    {
        public const string ResourceFolder = "Title/title_";
        public static readonly string[] Extras = { "rays", "shine", "haze", "fx" };
        private const float LookSpeed = 2.2f, ArriveDistance = 150f; // the caller moves Rect up by this much at first

        private static readonly Color32 Shine = new Color32(255, 248, 232, 255), Cream = new Color32(255, 214, 140, 255);

        private RectTransform root, stage;
        private RectTransform[] layers;
        private RawImage[] stars, lights;
        private RawImage rays, record, hazeFar, hazeNear;
        private TitleSlice[] glints;
        private TitleFx farMotes, nearMotes;
        private Vector2 look;
        private float time;

        /// <summary>The caller slides this up and back to rest; the layers answer each in their own way.</summary>
        public RectTransform Rect { get; private set; }

        private static Texture2D Load(string name) => Resources.Load<Texture2D>(ResourceFolder + name);

        private static bool Load(string[] names, out Texture2D[] art)
        {
            art = new Texture2D[names.Length];
            for (int i = 0; i < names.Length; i++) if ((art[i] = Load(names[i])) == null) return false;
            return true;
        }

        public static TitleBackdrop Create(Transform parent)
        {
            if (!Load(TitleMotion.Layers, out Texture2D[] art) || !Load(TitleMotion.Glints, out Texture2D[] masks) || !Load(Extras, out Texture2D[] extras)) return null;
            var backdrop = UiKit.Node(parent, "Title backdrop").gameObject.AddComponent<TitleBackdrop>();
            backdrop.Build(art, masks, extras[0], extras[1], extras[2], extras[3]);
            return backdrop;
        }

        private void Build(Texture2D[] art, Texture2D[] masks, Texture2D rayArt, Texture2D recordArt, Texture2D haze, Texture2D fx)
        {
            root = UiKit.Stretch((RectTransform)transform);
            // Own canvas: the menu is not rebuilt with it, and slow motion is not snapped to whole pixels.
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.overridePixelPerfect = true;
            canvas.pixelPerfect = false;
            Rect = UiKit.Node(transform, "Arrival");

            stage = UiKit.Node(transform, "Stage");
            stage.anchorMin = stage.anchorMax = stage.pivot = UiKit.Center;
            stage.sizeDelta = new Vector2(TitleMotion.Width, TitleMotion.Height);

            layers = new RectTransform[art.Length];
            for (int i = 0; i < art.Length; i++)
            {
                RectTransform layer = layers[i] = UiKit.Stretch(UiKit.Node(stage, TitleMotion.Layers[i]));
                layer.pivot = new Vector2(.5f, 0f); // the feet stay put while a row breathes
                Picture(layer, "Art", art[i], TitleMotion.Cut[i], Color.white);
                if (i == TitleMotion.Sky)
                {
                    rays = Turning(RayWindow(layer), "Rays", rayArt, TitleMotion.RaySize, Cream);
                    record = Turning(layer, "Record shine", recordArt, TitleMotion.SunSize, Shine);
                    farMotes = TitleFx.Create(stage, fx, false);
                }
                if (i == TitleMotion.Back) hazeFar = Picture(stage, "Haze far", haze, TitleMotion.HazeFar, Color.Lerp(Palette.Plum, Palette.Orange, .45f));
                if (i == TitleMotion.Middle) hazeNear = Picture(stage, "Haze near", haze, TitleMotion.HazeNear, Color.Lerp(Palette.Plum, Palette.Magenta, .25f));
                if (i == TitleMotion.Near) nearMotes = TitleFx.Create(stage, fx, true);
            }

            lights = new RawImage[TitleMotion.Lights.Length];
            for (int i = 0; i < lights.Length; i++)
            {
                TitleMotion.Light l = TitleMotion.Lights[i];
                lights[i] = Cell(l.Layer, "Light", fx, new TitleMotion.Box(l.X - l.W * .5f, l.Y - l.H * .5f, l.W, l.H), TitleMotion.FxGlow, new Color32(l.R, l.G, l.B, 255));
            }
            glints = new TitleSlice[masks.Length];
            for (int i = 0; i < glints.Length; i++) glints[i] = Slice(layers[TitleMotion.GlintLayer[i]], TitleMotion.Glints[i], masks[i], TitleMotion.GlintBox[i]);
            stars = new RawImage[TitleMotion.Stars];
            for (int i = 0; i < stars.Length; i++) stars[i] = Cell(TitleMotion.StarLayer(i), "Star", fx, TitleMotion.Star(i), TitleMotion.FxStar, Shine);
            Animate();
        }

        // Keeps the rays on the painted sky, so squarer screens get plain dark bands.
        private static RectTransform RayWindow(Transform sky)
        {
            RectTransform window = UiKit.Stretch(UiKit.Node(sky, "Ray window"));
            var clip = window.gameObject.AddComponent<RectMask2D>();
            TitleMotion.Box b = TitleMotion.Cut[TitleMotion.Sky];
            clip.padding = new Vector4(b.X, TitleMotion.Height - b.Y - b.H, TitleMotion.Width - b.X - b.W, b.Y); // negative: larger than the stage
            clip.softness = new Vector2Int(0, TitleMotion.RayFade);
            return window;
        }

        private RawImage Cell(int layer, string name, Texture2D sheet, TitleMotion.Box at, TitleMotion.Box cell, Color tint)
        {
            RawImage image = Picture(layers[layer], name, sheet, at, tint);
            image.uvRect = TitleFx.Uv(cell);
            image.rectTransform.pivot = UiKit.Center;
            return image;
        }

        private static RawImage Turning(Transform parent, string name, Texture2D art, float size, Color tint)
        {
            RawImage image = Picture(parent, name, art, new TitleMotion.Box(TitleMotion.SunX - size * .5f, TitleMotion.SunY - size * .5f, size, size), tint);
            image.rectTransform.pivot = UiKit.Center;
            return image;
        }

        private static RawImage Picture(Transform parent, string name, Texture texture, TitleMotion.Box box, Color tint)
        {
            var image = UiKit.Node(parent, name).gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.color = tint;
            image.raycastTarget = false;
            Place(image.rectTransform, box);
            return image;
        }

        private static TitleSlice Slice(Transform parent, string name, Texture2D mask, TitleMotion.Box box)
        {
            var slice = UiKit.Node(parent, name).gameObject.AddComponent<TitleSlice>();
            slice.Setup(mask, Shine);
            Place(slice.rectTransform, box);
            return slice;
        }

        // Anchors are shares of the stage, which is one poster picture large.
        private static void Place(RectTransform t, TitleMotion.Box b)
        {
            t.anchorMin = new Vector2(b.X / TitleMotion.Width, 1f - (b.Y + b.H) / TitleMotion.Height);
            t.anchorMax = new Vector2((b.X + b.W) / TitleMotion.Width, 1f - b.Y / TitleMotion.Height);
            t.offsetMin = t.offsetMax = Vector2.zero;
        }

        private void LateUpdate() // after the menu has moved Rect
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .1f);
            time += dt;
            look = Vector2.Lerp(look, Look(), 1f - Mathf.Exp(-LookSpeed * dt));
            Animate();
        }

        private static Vector2 Look()
        {
            Vector2 v = Vector2.zero;
            if (UiInput.PointerLast)
            {
                Mouse mouse = Mouse.current;
                if (mouse != null && Application.isFocused && Screen.width > 0 && Screen.height > 0)
                {
                    Vector2 p = mouse.position.ReadValue();
                    v = new Vector2(p.x / Screen.width * 2f - 1f, p.y / Screen.height * 2f - 1f);
                }
            }
            else if (Gamepad.current != null) v = Gamepad.current.leftStick.ReadValue();
            return new Vector2(Mathf.Clamp(v.x, -1f, 1f), Mathf.Clamp(v.y, -1f, 1f));
        }

        private void Animate()
        {
            bool calm = UiServices.Settings.ReducedFlashing;
            float t = time, arrive = Mathf.Clamp01(Rect.anchoredPosition.y / ArriveDistance), fit = TitleMotion.Fit(root.rect.width, root.rect.height) * TitleMotion.Zoom(arrive);
            stage.localScale = new Vector3(fit, fit, 1f);
            float x = TitleMotion.Blend(TitleMotion.DriftX(t), look.x), y = TitleMotion.Blend(TitleMotion.DriftY(t), -look.y); // y runs down in TitleMotion
            for (int i = 0; i < layers.Length; i++)
            {
                layers[i].anchoredPosition = new Vector2(TitleMotion.OffsetX(i, x), -TitleMotion.OffsetY(i, y, arrive));
                layers[i].localScale = new Vector3(1f, TitleMotion.BreathScale(i, t), 1f);
            }

            rays.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -TitleMotion.RayTurn(t));
            record.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -TitleMotion.ShineTurn(t));
            Alpha(rays, TitleMotion.RayAlpha(t, calm));
            Alpha(record, TitleMotion.ShineAlpha);
            Scroll(hazeFar, 0, t, TitleMotion.HazeFarAlpha);
            Scroll(hazeNear, 1, t, TitleMotion.HazeNearAlpha);
            for (int i = 0; i < lights.Length; i++) Alpha(lights[i], TitleMotion.LightAlpha(i, t, calm));
            for (int i = 0; i < glints.Length; i++)
            {
                float alpha = TitleMotion.Glint(i, t, calm, out float from, out float size);
                glints[i].Show(from, size, alpha);
            }
            for (int i = 0; i < stars.Length; i++)
            {
                float strength = TitleMotion.StarStrength(i, t, calm);
                Alpha(stars[i], strength);
                stars[i].rectTransform.localScale = new Vector3(.4f + .6f * strength, .4f + .6f * strength, 1f);
            }
            farMotes.Show(t);
            nearMotes.Show(t);
        }

        // Renderer alpha changes cost no mesh rebuild.
        private static void Alpha(Graphic g, float a) => g.canvasRenderer.SetAlpha(a);

        private static void Scroll(RawImage haze, int which, float t, float alpha)
        {
            haze.uvRect = new Rect(TitleMotion.HazeScroll(which, t), 0f, 1f, 1f);
            Alpha(haze, alpha);
        }
    }

    /// <summary>Shows one soft-edged upright slice of a mask, in place.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TitleSlice : MaskableGraphic
    {
        private Texture2D mask;
        private float start, size;

        public override Texture mainTexture => mask != null ? mask : base.mainTexture;

        public void Setup(Texture2D texture, Color tint) { mask = texture; color = tint; raycastTarget = false; SetMaterialDirty(); }

        /// <summary>Start and size are fractions of the mask, from its left edge.</summary>
        public void Show(float from, float length, float alpha)
        {
            canvasRenderer.SetAlpha(alpha);
            if (alpha <= 0f) return;
            start = from; size = length;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            for (int i = 0; i < 3; i++) // clear, full, clear
            {
                float f = Mathf.Clamp01(start + size * .5f * i), x = r.xMin + f * r.width;
                Color32 c = color; if (i != 1) c.a = 0;
                vh.AddVert(new Vector2(x, r.yMin), c, new Vector2(f, 0f));
                vh.AddVert(new Vector2(x, r.yMax), c, new Vector2(f, 1f));
                if (i > 0) { int n = i * 2; vh.AddTriangle(n - 2, n - 1, n + 1); vh.AddTriangle(n + 1, n, n - 2); }
            }
        }
    }

    /// <summary>One mesh of small quads: drifting embers and petals.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TitleFx : MaskableGraphic
    {
        private static readonly Color32[] tints = { new Color32(255, 128, 176, 255), new Color32(255, 200, 92, 255), new Color32(255, 122, 64, 255), new Color32(255, 240, 200, 255) };

        private Texture2D sheet;
        private bool near;
        private float time;

        public override Texture mainTexture => sheet != null ? sheet : base.mainTexture;

        public static TitleFx Create(Transform parent, Texture2D sheet, bool near)
        {
            var fx = UiKit.Node(parent, near ? "Petals" : "Embers").gameObject.AddComponent<TitleFx>();
            fx.sheet = sheet; fx.near = near; fx.raycastTarget = false;
            UiKit.Stretch(fx.rectTransform);
            fx.SetMaterialDirty();
            return fx;
        }

        public static Rect Uv(TitleMotion.Box b) => new Rect(b.X / TitleMotion.Sheet, 1f - (b.Y + b.H) / TitleMotion.Sheet, b.W / TitleMotion.Sheet, b.H / TitleMotion.Sheet);

        public void Show(float t) { time = t; SetVerticesDirty(); }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect, petal = Uv(TitleMotion.FxPetal), ember = Uv(TitleMotion.FxEmber);
            int count = near ? TitleMotion.NearMotes : TitleMotion.FarMotes;
            for (int i = 0; i < count; i++)
            {
                TitleMotion.Mote m = TitleMotion.GetMote(near, i, time);
                var c = new Vector2(r.xMin + m.X, r.yMax - m.Y);
                float cos = Mathf.Cos(m.Turn) * m.Size, sin = Mathf.Sin(m.Turn) * m.Size;
                Color32 tint = tints[m.Tint]; tint.a = (byte)(255f * Mathf.Clamp01(m.Alpha));
                Vector2 a = new Vector2(cos, sin), b = new Vector2(-sin, cos);
                Quad(vh, c - a - b, c - a + b, c + a + b, c + a - b, m.Tint == 0 ? petal : ember, tint);
            }
        }

        private static void Quad(VertexHelper vh, Vector2 bl, Vector2 tl, Vector2 tr, Vector2 br, Rect uv, Color32 tint)
        {
            int n = vh.currentVertCount;
            vh.AddVert(bl, tint, new Vector2(uv.xMin, uv.yMin)); vh.AddVert(tl, tint, new Vector2(uv.xMin, uv.yMax));
            vh.AddVert(tr, tint, new Vector2(uv.xMax, uv.yMax)); vh.AddVert(br, tint, new Vector2(uv.xMax, uv.yMin));
            vh.AddTriangle(n, n + 1, n + 2); vh.AddTriangle(n + 2, n + 3, n);
        }
    }

#if UNITY_EDITOR
    /// <summary>Editor only: smooth, uncompressed, full-size textures for the title layers.</summary>
    internal sealed class TitleArtImport : UnityEditor.AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/Title/")) return;
            bool poster = assetPath.EndsWith("title_poster.png"); // the plain picture is used as a sprite
            var importer = (UnityEditor.TextureImporter)assetImporter;
            importer.textureType = poster ? UnityEditor.TextureImporterType.Sprite : UnityEditor.TextureImporterType.Default;
            if (poster) importer.spriteImportMode = UnityEditor.SpriteImportMode.Single;
            importer.npotScale = UnityEditor.TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = assetPath.EndsWith("title_haze.png") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = false; // TitleForge already bleeds color under the edges
            importer.maxTextureSize = 2048;
        }
    }
#endif
}
