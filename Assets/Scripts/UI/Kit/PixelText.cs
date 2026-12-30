using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Draws text from the pixel font atlases, one canvas unit per font pixel. No TextMeshPro involved.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PixelText : MaskableGraphic
    {
        [SerializeField, TextArea] private string text = "";
        [SerializeField] private bool big;
        [SerializeField] private bool wrap;
        [SerializeField] private bool shadow = true;
        [SerializeField] private TextAlign horizontal = TextAlign.Start;
        [SerializeField] private TextAlign vertical = TextAlign.Center;
        private int visibleCharacters = -1;
        private List<TextPart> terms; // null when nobody asked for them

        public event System.Action TextChanged;
        /// <summary>The component was switched on or off, so whatever belongs to its words has to follow.</summary>
        public event System.Action Switched;
        public string Text { get => text; set { value = value ?? ""; if (text == value) return; text = value; SetVerticesDirty(); TextChanged?.Invoke(); } }
        public bool Shadow { get => shadow; set { shadow = value; SetVerticesDirty(); } }
        private bool outline;
        /// <summary>Ink all around instead of a shadow, for words over a white place.</summary>
        public bool Outline { get => outline; set { if (outline == value) return; outline = value; SetVerticesDirty(); } }
        /// <summary>Characters shown, counted in the normalized text. Negative shows everything.</summary>
        public int VisibleCharacters { get => visibleCharacters; set { if (visibleCharacters == value) return; visibleCharacters = value; SetVerticesDirty(); } }
        public int Length => PixelFont.Normalize(text).Length;

        public PixelFont Font { get { UiTheme.EnsureLoaded(); return big ? UiTheme.Display : UiTheme.Body; } }
        public override Texture mainTexture { get { UiTheme.EnsureLoaded(); return big ? UiTheme.DisplayTexture : UiTheme.BodyTexture; } }

        protected override void OnEnable() { base.OnEnable(); Switched?.Invoke(); }
        protected override void OnDisable() { base.OnDisable(); Switched?.Invoke(); }

        public void Setup(string value, bool useDisplayFont, TextAlign h, TextAlign v, bool wrapLines)
        {
            text = value ?? ""; big = useDisplayFont; horizontal = h; vertical = v; wrap = wrapLines;
            SetAllDirty();
        }

        /// <summary>Draws the glossary terms in their own color from now on and tells where they stand.</summary>
        public List<TermBox> FindTerms(Term without)
        {
            terms = Glossary.Parse(PixelFont.Normalize(text), without);
            SetVerticesDirty();
            Rect r = rectTransform.rect;
            return TermLayout.Boxes(Font, text, Mathf.RoundToInt(r.width), Mathf.RoundToInt(r.height), horizontal, vertical, wrap, without);
        }

        private bool IsTerm(int index) => terms != null && terms.Exists(t => t.Term != null && index >= t.Start && index < t.End);

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (string.IsNullOrEmpty(text)) return;
            Rect r = GetPixelAdjustedRect();
            List<PlacedGlyph> glyphs = Font.Layout(text, Mathf.RoundToInt(r.width), Mathf.RoundToInt(r.height), horizontal, vertical, wrap);
            Color32 dark = Palette.Alpha(Palette.Ink, color.a);
            if (outline)
                foreach (PlacedGlyph g in glyphs)
                    if (visibleCharacters < 0 || g.SourceIndex < visibleCharacters)
                        for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) if (x != 0 || y != 0) AddGlyph(vh, r, g, x, y, dark);
            // Shadows first, so no glyph's shadow covers its neighbour.
            for (int depth = shadow ? big ? 2 : 1 : 0; depth >= 0; depth--)
                foreach (PlacedGlyph g in glyphs)
                    if (visibleCharacters < 0 || g.SourceIndex < visibleCharacters) AddGlyph(vh, r, g, depth, depth, depth > 0 ? dark : IsTerm(g.SourceIndex) ? (Color32)Palette.Alpha(Palette.Aqua, color.a) : (Color32)color);
        }

        private void AddGlyph(VertexHelper vh, Rect r, PlacedGlyph g, int right, int down, Color32 tint)
        {
            float x0 = r.xMin + g.X + right, y1 = r.yMax - g.Y - down, x1 = x0 + g.Glyph.W, y0 = y1 - g.Glyph.H;
            Texture t = mainTexture;
            float u0 = (float)g.Glyph.X / t.width, u1 = (float)(g.Glyph.X + g.Glyph.W) / t.width;
            float v1 = 1f - (float)g.Glyph.Y / t.height, v0 = 1f - (float)(g.Glyph.Y + g.Glyph.H) / t.height;
            int i = vh.currentVertCount;
            vh.AddVert(new Vector3(x0, y0), tint, new Vector2(u0, v0));
            vh.AddVert(new Vector3(x0, y1), tint, new Vector2(u0, v1));
            vh.AddVert(new Vector3(x1, y1), tint, new Vector2(u1, v1));
            vh.AddVert(new Vector3(x1, y0), tint, new Vector2(u1, v0));
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i, i + 2, i + 3);
        }
    }
}
