using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Draws BonusPie on the canvas, one strip per run of equal pixels.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class UiPie : MaskableGraphic
    {
        private int[] colors = new int[0];
        private int lit = -1;

        public IReadOnlyList<int> Slices => colors;

        public static UiPie Create(Transform parent, UiRect r)
        {
            var pie = UiKit.Node(parent, "Pie").gameObject.AddComponent<UiPie>();
            pie.raycastTarget = false;
            return UiKit.Place(pie, r);
        }

        /// <param name="slices">One 0xRRGGBB per slice, clockwise from the top.</param>
        /// <param name="bright">The slice to light up, or -1.</param>
        public void Show(int[] slices, int bright)
        {
            colors = slices;
            lit = bright;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect box = GetPixelAdjustedRect();
            int size = Mathf.RoundToInt(box.width);
            for (int y = 0; y < size; y++)
            {
                int start = 0, run = BonusPie.ColorAt(0, y, size, colors, lit);
                for (int x = 1; x <= size; x++)
                {
                    int next = x < size ? BonusPie.ColorAt(x, y, size, colors, lit) : -2;
                    if (next == run) continue;
                    if (run >= 0) Strip(vh, box.xMin + start, box.xMin + x, box.yMax - y - 1f, UiTheme.Rgb(run));
                    start = x;
                    run = next;
                }
            }
        }

        private static void Strip(VertexHelper vh, float left, float right, float bottom, Color32 tint)
        {
            int i = vh.currentVertCount;
            vh.AddVert(new Vector3(left, bottom), tint, Vector4.zero);
            vh.AddVert(new Vector3(left, bottom + 1f), tint, Vector4.zero);
            vh.AddVert(new Vector3(right, bottom + 1f), tint, Vector4.zero);
            vh.AddVert(new Vector3(right, bottom), tint, Vector4.zero);
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i, i + 2, i + 3);
        }
    }
}
