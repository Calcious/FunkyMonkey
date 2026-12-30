using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The title picture as moving layers: Funky large in front of the record, the eight bosses around him, everybody on a loop, one art pixel to one menu pixel.
    /// Create returns null when the art from Tools/TitleForge is missing. All places and timing live in TitleMotion.
    /// </summary>
    public sealed class TitleBackdrop : MonoBehaviour
    {
        public const string ResourceFolder = "Title/title_";
        public static readonly string[] Extras = { "letters", "fx" };
        private const float LookSpeed = 2.2f, ArriveDistance = 150f; // the caller moves Rect up by this much at first

        private static readonly Color32 Shine = new Color32(255, 248, 232, 255);

        private Canvas canvas;
        private RectTransform root, stage;
        private RectTransform[] layers;
        private RawImage[] strips, stars;
        private int[] frames;
        private TitleSheen sheen;
        private TitleFx farMotes, nearMotes;
        private Vector2 look;
        private float time;

        /// <summary>The caller slides this up and back to rest; the layers answer each in their own way.</summary>
        public RectTransform Rect { get; private set; }

        private static Texture2D Load(string name) => Resources.Load<Texture2D>(ResourceFolder + name);

        public static TitleBackdrop Create(Transform parent)
        {
            var art = new Texture2D[TitleMotion.LayerCount];
            for (int i = 0; i < art.Length; i++) if (TitleMotion.Layers[i] != null && (art[i] = Load(TitleMotion.Layers[i])) == null) return null;
            var loops = new Texture2D[TitleMotion.Strips.Length];
            for (int i = 0; i < loops.Length; i++) if ((loops[i] = Load(TitleMotion.Strips[i].Name)) == null) return null;
            Texture2D letters = Load(Extras[0]), fx = Load(Extras[1]);
            if (letters == null || fx == null) return null;
            var backdrop = UiKit.Node(parent, "Title backdrop").gameObject.AddComponent<TitleBackdrop>();
            backdrop.Build(art, loops, letters, fx);
            return backdrop;
        }

        private void Build(Texture2D[] art, Texture2D[] loops, Texture2D letters, Texture2D fx)
        {
            root = UiKit.Stretch((RectTransform)transform);
            // Own canvas: the menu is not rebuilt with it.
            canvas = gameObject.AddComponent<Canvas>();
            canvas.overridePixelPerfect = true;
            canvas.pixelPerfect = false;
            Rect = UiKit.Node(transform, "Arrival");

            stage = UiKit.Node(transform, "Stage");
            stage.anchorMin = stage.anchorMax = stage.pivot = new Vector2(.5f, 0f);
            stage.sizeDelta = new Vector2(TitleMotion.Width, TitleMotion.Height);

            layers = new RectTransform[TitleMotion.LayerCount];
            strips = new RawImage[loops.Length];
            frames = new int[loops.Length];
            stars = new RawImage[TitleMotion.Stars];
            for (int l = 0; l < layers.Length; l++)
            {
                layers[l] = UiKit.Stretch(UiKit.Node(stage, "Layer " + l));
                if (art[l] != null) Picture(layers[l], TitleMotion.Layers[l], art[l], TitleMotion.Cut[l], Color.white);
                for (int i = 0; i < strips.Length; i++)
                {
                    TitleMotion.Strip s = TitleMotion.Strips[i];
                    if (s.Layer != l) continue;
                    strips[i] = Picture(layers[l], s.Name, loops[i], new TitleMotion.Box(s.X, s.Y, s.W, s.H), Color.white);
                    frames[i] = -1;
                }
                for (int i = 0; i < stars.Length; i++) if (TitleMotion.StarLayer(i) == l) stars[i] = Picture(layers[l], "Sparkle", fx, TitleMotion.Star(i), Shine);
                if (l == TitleMotion.Sky) farMotes = TitleFx.Create(stage, fx, false);
                if (l == TitleMotion.Front) nearMotes = TitleFx.Create(stage, fx, true);
            }
            sheen = UiKit.Node(layers[TitleMotion.Logo], "Sheen").gameObject.AddComponent<TitleSheen>();
            sheen.Setup(letters, Shine);
            Place(sheen.rectTransform, TitleMotion.Cut[TitleMotion.Logo]);
            Animate();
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

        private static void Place(RectTransform t, TitleMotion.Box b)
        {
            t.anchorMin = t.anchorMax = t.pivot = new Vector2(0f, 1f);
            t.sizeDelta = new Vector2(b.W, b.H);
            t.anchoredPosition = new Vector2(b.X, -b.Y);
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
            float t = time, arrive = Mathf.Clamp01(Rect.anchoredPosition.y / ArriveDistance), fit = TitleMotion.Fit(root.rect.width, root.rect.height);
            stage.localScale = new Vector3(fit, fit, 1f);
            float x = TitleMotion.Blend(TitleMotion.DriftX(t), look.x), y = TitleMotion.Blend(TitleMotion.DriftY(t), -look.y); // y runs down in TitleMotion
            float dots = Mathf.Max(.1f, canvas.rootCanvas.scaleFactor * fit); // screen pixels in one art pixel
            for (int i = 0; i < layers.Length; i++)
            {
                float down = TitleMotion.OffsetY(i, y, arrive) - (i == TitleMotion.Logo ? TitleMotion.LogoLift(root.rect.height) : 0f);
                layers[i].anchoredPosition = new Vector2(Mathf.Round(TitleMotion.OffsetX(i, x) * dots) / dots, -Mathf.Round(down * dots) / dots);
            }

            for (int i = 0; i < strips.Length; i++)
            {
                int frame = TitleMotion.Frame(i, t, calm);
                if (frame == frames[i]) continue;
                frames[i] = frame;
                TitleMotion.Strip s = TitleMotion.Strips[i];
                float w = 1f / s.Columns, h = 1f / s.Rows;
                strips[i].uvRect = new Rect(frame % s.Columns * w, 1f - (frame / s.Columns + 1) * h, w, h);
            }
            for (int i = 0; i < stars.Length; i++)
            {
                int cell = TitleMotion.StarCell(i, t, calm);
                stars[i].enabled = cell >= 0;
                if (cell >= 0) stars[i].uvRect = TitleFx.Uv(TitleMotion.StarBox(cell));
            }
            sheen.Show(TitleMotion.Sheen(t, calm, out int left), left);
            farMotes.Show(t);
            nearMotes.Show(t);
        }
    }

    /// <summary>A leaning band of light, cut out by the letters. Hard edges, whole pixels.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TitleSheen : MaskableGraphic
    {
        private Texture2D mask;
        private int start = int.MinValue;

        public override Texture mainTexture => mask != null ? mask : base.mainTexture;

        public void Setup(Texture2D texture, Color tint) { mask = texture; tint.a = TitleMotion.SheenAlpha; color = tint; raycastTarget = false; enabled = false; SetMaterialDirty(); }

        /// <summary>Left is the band's edge on the lowest row, in pixels of the mask.</summary>
        public void Show(bool on, int left)
        {
            if (enabled != on) enabled = on;
            if (!on || left == start) return;
            start = left;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            int width = (int)r.width, height = (int)r.height;
            for (int row = 0; row < height; row += TitleMotion.SheenSlope) // from the lowest row up
            {
                int from = Mathf.Clamp(start + row / TitleMotion.SheenSlope, 0, width), to = Mathf.Clamp(start + row / TitleMotion.SheenSlope + TitleMotion.SheenWidth, 0, width), top = Mathf.Min(height, row + TitleMotion.SheenSlope);
                if (to > from) TitleFx.Quad(vh, new Rect(r.xMin + from, r.yMin + row, to - from, top - row), new Rect(from / r.width, row / r.height, (to - from) / r.width, (top - row) / r.height), color);
            }
        }
    }

    /// <summary>One mesh of small quads: drifting embers and petals.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TitleFx : MaskableGraphic
    {
        private static readonly Color32[] tints = { new Color32(255, 142, 178, 255), new Color32(236, 92, 140, 255), new Color32(255, 200, 92, 255), new Color32(255, 122, 64, 255), new Color32(255, 240, 200, 255) };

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

        public static Rect Uv(TitleMotion.Box b) => new Rect(b.X / TitleMotion.SheetWidth, 1f - (b.Y + b.H) / TitleMotion.SheetHeight, b.W / TitleMotion.SheetWidth, b.H / TitleMotion.SheetHeight);

        public void Show(float t) { time = t; SetVerticesDirty(); }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            int count = near ? TitleMotion.NearMotes : TitleMotion.FarMotes;
            for (int i = 0; i < count; i++)
            {
                TitleMotion.Mote m = TitleMotion.GetMote(near, i, time);
                Quad(vh, new Rect(r.xMin + m.X, r.yMax - m.Y - m.Size, m.Size, m.Size), Uv(m.Petal ? TitleMotion.PetalBox(m.Cell) : TitleMotion.EmberBox), tints[m.Tint]);
            }
        }

        internal static void Quad(VertexHelper vh, Rect at, Rect uv, Color32 tint)
        {
            int n = vh.currentVertCount;
            vh.AddVert(new Vector2(at.xMin, at.yMin), tint, new Vector2(uv.xMin, uv.yMin)); vh.AddVert(new Vector2(at.xMin, at.yMax), tint, new Vector2(uv.xMin, uv.yMax));
            vh.AddVert(new Vector2(at.xMax, at.yMax), tint, new Vector2(uv.xMax, uv.yMax)); vh.AddVert(new Vector2(at.xMax, at.yMin), tint, new Vector2(uv.xMax, uv.yMin));
            vh.AddTriangle(n, n + 1, n + 2); vh.AddTriangle(n + 2, n + 3, n);
        }
    }

#if UNITY_EDITOR
    /// <summary>Editor only: hard pixels, uncompressed, full size.</summary>
    internal sealed class TitleArtImport : UnityEditor.AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/Title/")) return;
            var importer = (UnityEditor.TextureImporter)assetImporter;
            importer.textureType = UnityEditor.TextureImporterType.Default;
            importer.npotScale = UnityEditor.TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 4096;
        }
    }
#endif
}
