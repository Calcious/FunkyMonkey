using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The key art as five moving layers with neon, stage lights, haze, embers and glints. Create returns null when the art from
    /// Tools/TitleForge is missing, and the caller shows the plain picture. All timing lives in TitleMotion.
    /// </summary>
    public sealed class TitleBackdrop : MonoBehaviour
    {
        public const string ResourceFolder = "Title/title_";
        private const float LookSpeed = 2.2f;

        private static readonly Color32 Hot = new Color32(255, 214, 240, 255), Off = new Color32(8, 42, 44, 255), Shine = new Color32(255, 248, 232, 255);
        private static readonly Color[] beamTint = { Palette.Magenta, Palette.BrightTeal, Palette.Gold, Palette.BrightTeal };

        private RectTransform[] layers, beams;
        private RawImage[] dims, beamImages, stars;
        private RawImage glow, hazeFar, hazeNear;
        private TitleSlice scan, lens, bass;
        private TitleFx bars, farMotes, nearMotes;
        private Vector2 look;
        private float time;

        public RectTransform Rect { get; private set; }

        private static Texture2D Load(string name) => Resources.Load<Texture2D>(ResourceFolder + name);

        public static TitleBackdrop Create(Transform parent)
        {
            var art = new Texture2D[TitleMotion.Layers.Length];
            for (int i = 0; i < art.Length; i++) if ((art[i] = Load(TitleMotion.Layers[i])) == null) return null;
            Texture2D neon = Load("neon"), glow = Load("glow"), beam = Load("beam"), haze = Load("haze"), lens = Load("lens"), bass = Load("bass"), fx = Load("fx");
            if (neon == null || glow == null || beam == null || haze == null || lens == null || bass == null || fx == null) return null;
            var backdrop = UiKit.Node(parent, "Title backdrop").gameObject.AddComponent<TitleBackdrop>();
            backdrop.Build(art, neon, glow, beam, haze, lens, bass, fx);
            return backdrop;
        }

        private void Build(Texture2D[] art, Texture2D neon, Texture2D glowArt, Texture2D beam, Texture2D haze, Texture2D lensMask, Texture2D bassMask, Texture2D fx)
        {
            Rect = (RectTransform)transform;
            Rect.anchorMin = new Vector2(0f, 1f); Rect.anchorMax = Vector2.one; Rect.pivot = new Vector2(.5f, 1f);
            Rect.sizeDelta = Vector2.zero;
            var fit = gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.WidthControlsHeight;
            fit.aspectRatio = 1f;
            // Own canvas: the menu is not rebuilt with it, and slow motion is not snapped to whole pixels.
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.overridePixelPerfect = true;
            canvas.pixelPerfect = false;

            RectTransform stage = UiKit.Stretch(UiKit.Node(transform, "Stage"));
            stage.pivot = new Vector2(.5f, 1f);
            stage.anchoredPosition = new Vector2(0f, TitleMotion.Lift);
            stage.localScale = new Vector3(TitleMotion.Zoom, TitleMotion.Zoom, 1f);

            layers = new RectTransform[art.Length];
            for (int i = 0; i < art.Length; i++)
            {
                RectTransform layer = layers[i] = UiKit.Stretch(UiKit.Node(stage, TitleMotion.Layers[i]));
                layer.pivot = new Vector2(.5f, 1f - TitleMotion.BreathPivot / TitleMotion.ArtSize);
                layer.offsetMin = layer.offsetMax = Vector2.zero;
                Picture(layer, "Art", art[i], new TitleMotion.Box(0f, 0f, TitleMotion.ArtSize, TitleMotion.ArtSize), Color.white);
                if (i == 0) BuildSky(layer, stage, neon, glowArt, beam, haze, fx);
                if (i == 1)
                {
                    hazeNear = Picture(stage, "Haze near", haze, TitleMotion.HazeNear, Color.Lerp(Palette.Plum, Palette.BrightTeal, .35f));
                    farMotes = TitleFx.Create(stage, fx, TitleFx.Kind.Far);
                }
                if (i == 2) bass = Slice(layer, "Bass glint", bassMask, TitleMotion.Bass, Shine);
                if (i == 3) lens = Slice(layer, "Lens glint", lensMask, TitleMotion.Lens, Shine);
            }
            nearMotes = TitleFx.Create(stage, fx, TitleFx.Kind.Near);

            stars = new RawImage[TitleMotion.Stars];
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i] = Picture(layers[TitleMotion.StarLayer(i)], "Star", fx, TitleMotion.Star(i), Shine);
                stars[i].uvRect = TitleFx.Uv(TitleMotion.FxStar);
                stars[i].rectTransform.pivot = UiKit.Center;
            }
            Animate();
        }

        private void BuildSky(RectTransform sky, RectTransform stage, Texture2D neon, Texture2D glowArt, Texture2D beam, Texture2D haze, Texture2D fx)
        {
            glow = Picture(sky, "Neon glow", glowArt, TitleMotion.Glow, Palette.Magenta);
            dims = new RawImage[TitleMotion.LetterCount];
            for (int i = 0; i < dims.Length; i++)
            {
                TitleMotion.Box b = TitleMotion.Letter(i), all = TitleMotion.Neon;
                dims[i] = Picture(sky, "Letter", neon, b, Off);
                dims[i].uvRect = new Rect(b.X / all.W, 0f, b.W / all.W, 1f);
            }
            scan = Slice(sky, "Neon scan", neon, TitleMotion.Neon, Hot);

            beams = new RectTransform[TitleMotion.Beams];
            beamImages = new RawImage[beams.Length];
            for (int i = 0; i < beams.Length; i++)
            {
                beamImages[i] = Picture(stage, "Beam", beam, new TitleMotion.Box(TitleMotion.BeamX(i) - TitleMotion.BeamWidth * .5f, TitleMotion.BeamY - TitleMotion.BeamLength, TitleMotion.BeamWidth, TitleMotion.BeamLength), beamTint[i]);
                beams[i] = beamImages[i].rectTransform;
                beams[i].pivot = new Vector2(.5f, 0f);
            }
            bars = TitleFx.Create(stage, fx, TitleFx.Kind.Bars);
            hazeFar = Picture(stage, "Haze far", haze, TitleMotion.HazeFar, Color.Lerp(Palette.BrightTeal, Palette.Plum, .3f));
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

        private static TitleSlice Slice(Transform parent, string name, Texture2D mask, TitleMotion.Box box, Color tint)
        {
            var slice = UiKit.Node(parent, name).gameObject.AddComponent<TitleSlice>();
            slice.Setup(mask, tint);
            Place(slice.rectTransform, box);
            return slice;
        }

        private static void Place(RectTransform t, TitleMotion.Box b)
        {
            const float s = TitleMotion.ArtSize;
            t.anchorMin = new Vector2(b.X / s, 1f - (b.Y + b.H) / s);
            t.anchorMax = new Vector2((b.X + b.W) / s, 1f - b.Y / s);
            t.offsetMin = t.offsetMax = Vector2.zero;
        }

        private void Update()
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
            float t = time, unit = Rect.rect.width / TitleMotion.ReferenceWidth;
            float x = TitleMotion.Blend(TitleMotion.DriftX(t), look.x), y = TitleMotion.Blend(TitleMotion.DriftY(t), look.y);
            for (int i = 0; i < layers.Length; i++)
            {
                layers[i].anchoredPosition = new Vector2(TitleMotion.OffsetX(i, x) * unit, TitleMotion.OffsetY(i, y) * unit);
                layers[i].localScale = new Vector3(1f, TitleMotion.BreathScale(i, t), 1f);
            }

            Alpha(glow, TitleMotion.GlowAlpha * TitleMotion.Pulse(t, calm));
            for (int i = 0; i < dims.Length; i++) Alpha(dims[i], TitleMotion.Dim(i, t, calm));
            scan.Show(true, TitleMotion.ScanY(t) / TitleMotion.Neon.H, TitleMotion.ScanHeight / TitleMotion.Neon.H, TitleMotion.ScanStrength(t, calm));

            for (int i = 0; i < beams.Length; i++)
            {
                beams[i].localRotation = Quaternion.Euler(0f, 0f, -TitleMotion.BeamAngle(i, t));
                Alpha(beamImages[i], TitleMotion.BeamAlpha(i, t));
            }
            Scroll(hazeFar, 0, t, TitleMotion.HazeFarAlpha);
            Scroll(hazeNear, 1, t, TitleMotion.HazeNearAlpha);

            float at = TitleMotion.Sweep(t, TitleMotion.LensEvery, TitleMotion.LensDelay, TitleMotion.LensTime, out float strength), size = TitleMotion.LensSlice / TitleMotion.Lens.W;
            lens.Show(false, at * (1f - size), size, calm ? 0f : strength * TitleMotion.LensAlpha);
            at = TitleMotion.Sweep(t, TitleMotion.BassEvery, TitleMotion.BassDelay, TitleMotion.BassTime, out strength); size = TitleMotion.BassSlice / TitleMotion.Bass.W;
            bass.Show(false, at * (1f - size), size, calm ? 0f : strength * TitleMotion.BassAlpha);
            for (int i = 0; i < stars.Length; i++)
            {
                strength = TitleMotion.StarStrength(i, t, calm);
                Alpha(stars[i], strength);
                stars[i].rectTransform.localScale = new Vector3(.4f + .6f * strength, .4f + .6f * strength, 1f);
            }
            bars.Show(t, calm); farMotes.Show(t, calm); nearMotes.Show(t, calm);
        }

        // Renderer alpha changes cost no mesh rebuild.
        private static void Alpha(Graphic g, float a) => g.canvasRenderer.SetAlpha(a);

        private static void Scroll(RawImage haze, int which, float t, float alpha)
        {
            haze.uvRect = new Rect(TitleMotion.HazeScroll(which, t), 0f, 1f, 1f);
            Alpha(haze, alpha);
        }
    }

    /// <summary>Shows one soft-edged slice of a mask, in place.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TitleSlice : MaskableGraphic
    {
        private Texture2D mask;
        private bool down;
        private float start, size;

        public override Texture mainTexture => mask != null ? mask : base.mainTexture;

        public void Setup(Texture2D texture, Color tint) { mask = texture; color = tint; raycastTarget = false; SetMaterialDirty(); }

        /// <summary>Start and size are fractions of the mask, from its top or its left edge.</summary>
        public void Show(bool vertical, float from, float length, float alpha)
        {
            canvasRenderer.SetAlpha(alpha);
            if (alpha <= 0f) return;
            down = vertical; start = from; size = length;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            for (int i = 0; i < 3; i++) // clear, full, clear
            {
                float f = Mathf.Clamp01(start + size * .5f * i);
                Color32 c = color; if (i != 1) c.a = 0;
                Vector2 a = down ? new Vector2(0f, 1f - f) : new Vector2(f, 0f), b = down ? new Vector2(1f, 1f - f) : new Vector2(f, 1f);
                vh.AddVert(new Vector2(r.xMin + a.x * r.width, r.yMin + a.y * r.height), c, a);
                vh.AddVert(new Vector2(r.xMin + b.x * r.width, r.yMin + b.y * r.height), c, b);
                if (i > 0) { int n = i * 2; vh.AddTriangle(n - 2, n - 1, n + 1); vh.AddTriangle(n + 1, n, n - 2); }
            }
        }
    }

    /// <summary>One mesh of small quads: equaliser bars, or drifting embers and petals.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TitleFx : MaskableGraphic
    {
        public enum Kind { Bars, Far, Near }

        private const float Sheet = 64f;
        private static readonly Color32[] tints = { new Color32(240, 92, 158, 255), new Color32(242, 177, 52, 255), new Color32(255, 122, 64, 255), new Color32(140, 224, 208, 255) };

        private Texture2D sheet;
        private Kind kind;
        private float time;
        private bool calm;

        public override Texture mainTexture => sheet != null ? sheet : base.mainTexture;

        public static TitleFx Create(Transform parent, Texture2D sheet, Kind kind)
        {
            var fx = UiKit.Node(parent, "Fx " + kind).gameObject.AddComponent<TitleFx>();
            fx.sheet = sheet; fx.kind = kind; fx.raycastTarget = false;
            UiKit.Stretch(fx.rectTransform);
            fx.SetMaterialDirty();
            return fx;
        }

        public static Rect Uv(TitleMotion.Box b) => new Rect(b.X / Sheet, 1f - (b.Y + b.H) / Sheet, b.W / Sheet, b.H / Sheet);

        public void Show(float t, bool reduced) { time = t; calm = reduced; SetVerticesDirty(); }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            float px = r.width / TitleMotion.ArtSize;
            if (kind == Kind.Bars)
            {
                float step = r.width / TitleMotion.Bars, floor = r.yMax - TitleMotion.BarFloor * px;
                Rect uv = Uv(TitleMotion.FxBar);
                for (int i = 0; i < TitleMotion.Bars; i++)
                {
                    float h = TitleMotion.Bar(i, time, calm), x = r.xMin + (i + .5f) * step, w = step * .32f;
                    Color32 low = Color.Lerp(Palette.BrightTeal, Palette.Magenta, h * .4f), high = Color.Lerp(Palette.BrightTeal, Palette.Magenta, h);
                    low.a = 0; high.a = (byte)(255f * TitleMotion.BarAlpha);
                    // The texture is revealed from its foot, so the segments stay put while the bar grows.
                    Quad(vh, new Vector2(x - w, floor), new Vector2(x - w, floor + h * TitleMotion.BarHeight * px), new Vector2(x + w, floor + h * TitleMotion.BarHeight * px), new Vector2(x + w, floor), new Rect(uv.x, uv.y, uv.width, uv.height * h), low, high);
                }
                return;
            }
            bool near = kind == Kind.Near;
            int count = near ? TitleMotion.NearMotes : TitleMotion.FarMotes;
            float seen = r.width * 9f / 16f; // height of the visible crop
            Rect petal = Uv(TitleMotion.FxPetal), ember = Uv(TitleMotion.FxEmber);
            for (int i = 0; i < count; i++)
            {
                TitleMotion.Mote m = TitleMotion.GetMote(near, i, time);
                var c = new Vector2(r.xMin + m.X * r.width, r.yMax - m.Y * seen);
                float s = m.Size * px, cos = Mathf.Cos(m.Turn) * s, sin = Mathf.Sin(m.Turn) * s;
                Color32 tint = tints[m.Tint]; tint.a = (byte)(255f * Mathf.Clamp01(m.Alpha));
                Vector2 a = new Vector2(cos, sin), b = new Vector2(-sin, cos);
                Quad(vh, c - a - b, c - a + b, c + a + b, c + a - b, m.Tint == 0 ? petal : ember, tint, tint);
            }
        }

        private static void Quad(VertexHelper vh, Vector2 bl, Vector2 tl, Vector2 tr, Vector2 br, Rect uv, Color32 low, Color32 high)
        {
            int n = vh.currentVertCount;
            vh.AddVert(bl, low, new Vector2(uv.xMin, uv.yMin)); vh.AddVert(tl, high, new Vector2(uv.xMin, uv.yMax));
            vh.AddVert(tr, high, new Vector2(uv.xMax, uv.yMax)); vh.AddVert(br, low, new Vector2(uv.xMax, uv.yMin));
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
            var importer = (UnityEditor.TextureImporter)assetImporter;
            importer.textureType = UnityEditor.TextureImporterType.Default;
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
