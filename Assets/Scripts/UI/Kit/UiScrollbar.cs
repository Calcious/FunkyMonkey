using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Thin position marker beside a scrolling list. It shows where you are; scrolling happens elsewhere.</summary>
    public sealed class UiScrollbar : MonoBehaviour
    {
        private const int MinThumb = 12;
        private Image thumb;
        private UiRect size;

        public static UiScrollbar Create(Transform parent, UiRect r)
        {
            var bar = UiKit.Group(parent, "Scrollbar", r).gameObject.AddComponent<UiScrollbar>();
            bar.size = r;
            UiKit.Img(bar.transform, "white", new UiRect(0, 0, r.W, r.H), Palette.DeepTeal);
            bar.thumb = UiKit.Img(bar.transform, "white", new UiRect(0, 0, r.W, r.H), Palette.Gold);
            return bar;
        }

        /// <summary>Hidden when everything fits.</summary>
        public void Set(int offset, int visible, int total)
        {
            gameObject.SetActive(total > visible);
            if (total <= visible) return;
            int height = Mathf.Max(MinThumb, size.H * visible / total);
            UiKit.Place(thumb, new UiRect(0, (size.H - height) * offset / (total - visible), size.W, height));
        }
    }
}
