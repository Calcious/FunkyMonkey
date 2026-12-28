using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Slanted health bar. Lost health lingers as a cream chip, then drains.</summary>
    public sealed class UiBar : MonoBehaviour
    {
        private const float ChipDelay = .4f, ChipSpeed = .6f; // seconds, fraction per second (presentation only)
        private const int MinWidth = 10; // the slanted caps need this much room
        private Image chip, fill;
        private int inner;
        private float value, chipValue, wait;

        public static UiBar Create(Transform parent, UiRect r, string frame, Color color)
        {
            RectTransform root = UiKit.Group(parent, "Bar", r);
            var bar = root.gameObject.AddComponent<UiBar>();
            bar.inner = r.W - 6;
            UiKit.Img(root, frame, new UiRect(0, 0, r.W, r.H));
            bar.chip = UiKit.Img(root, "bar_fill", new UiRect(3, 3, bar.inner, 10), Palette.Cream);
            bar.fill = UiKit.Img(root, "bar_fill", new UiRect(3, 3, bar.inner, 10), color);
            bar.Set(1f, true);
            return bar;
        }

        public Color Color { set => fill.color = value; }

        public void Set(float fraction, bool instant = false)
        {
            fraction = Mathf.Clamp01(fraction);
            if (fraction < value) wait = ChipDelay;
            value = fraction;
            if (instant || chipValue < value) chipValue = value;
            Draw();
        }

        private void Update()
        {
            if (chipValue <= value) return;
            // Scaled time on purpose: the chip belongs to the fight and freezes with it.
            if (wait > 0f) { wait -= Time.deltaTime; return; }
            chipValue = Mathf.MoveTowards(chipValue, value, ChipSpeed * Time.deltaTime);
            Draw();
        }

        private void Draw() { Size(chip, chipValue); Size(fill, value); }

        private void Size(Image image, float fraction)
        {
            image.enabled = fraction > 0f;
            image.rectTransform.sizeDelta = new Vector2(Mathf.Max(MinWidth, Mathf.Round(inner * fraction)), 10f);
        }
    }
}
