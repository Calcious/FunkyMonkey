using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>What is written over the last concert: the rolling credits above the heads of the band, the last line, and how to skip.</summary>
    public sealed class EndingUi : MonoBehaviour
    {
        // The band is never covered: the roll ends above the horns, and higher up while the peacock opens his tail.
        private const int Top = 6, Low = 142, High = 96, Fade = 14, LastY = 34;

        private RectTransform root, window, roll, last, skip;
        private CanvasGroup lastGroup;
        private Image bar;
        private List<CreditLine> lines;
        private int[] tops;
        private int length;
        private float bottom = Low;

        /// <summary>Whose name is in the middle of the picture. Null when it is nobody's.</summary>
        public string Featured { get; private set; }
        public int Length => length;

        private void Awake()
        {
            UiTheme.EnsureLoaded();
            root = UiKit.Canvas(transform, "EndingUi", 20, out _);
            RectTransform frame = UiKit.Frame(root, UiKit.Center);

            window = UiKit.Group(frame, "Window", new UiRect(0, Top, UiLayout.Width, Low - Top));
            var mask = window.gameObject.AddComponent<RectMask2D>();
            mask.softness = new Vector2Int(0, Fade);
            roll = UiKit.Group(window, "Roll", new UiRect(0, 0, UiLayout.Width, Low));
            lines = CreditsText.Concert();
            tops = new int[lines.Count];
            for (int i = 0; i < lines.Count; i++)
            {
                tops[i] = length;
                Write(roll, lines[i], length);
                length += lines[i].Advance;
            }

            last = UiKit.Group(frame, "Last", UiLayout.Full);
            lastGroup = last.gameObject.AddComponent<CanvasGroup>();
            lastGroup.alpha = 0f;
            // Gold letters on golden arches need something dark behind them.
            UiKit.Fill(UiKit.Group(last, "Plate", new UiRect(124, LastY - 6, 392, 46)), Palette.Alpha(Palette.Ink, 0.75f));
            int y = LastY;
            foreach (CreditLine line in CreditsText.Thanks) { Write(last, line, y); y += line.Advance; }

            skip = UiKit.Group(frame, "Skip", new UiRect(500, 334, 124, 22));
            UiKit.Fill(skip, Palette.Alpha(Palette.Ink, 0.75f));
            UiKit.Label(skip, "Hold to skip", new UiRect(0, 0, 124, 16), Palette.Cream, TextAlign.Center);
            bar = UiKit.Fill(UiKit.Group(skip, "Bar", new UiRect(4, 17, 116, 2)), Palette.Gold);
            Skip(false, 0f);
            Roll(0f, false, false, 0f);
        }

        private static void Write(Transform parent, CreditLine line, int y) =>
            UiKit.Label(parent, line.Text, new UiRect(0, y, UiLayout.Width, 24), UiTheme.Rgb(line.Color), TextAlign.Center, TextAlign.Start, line.Big);

        /// <param name="share">0: the first line waits below. 1: the last one is gone above.</param>
        /// <param name="tall">Something reaches into the space of the text.</param>
        public void Roll(float share, bool visible, bool tall, float dt)
        {
            window.gameObject.SetActive(visible);
            Featured = null;
            if (!visible) return;
            bottom = Mathf.MoveTowards(bottom, tall ? High : Low, dt * 80f);
            int height = Mathf.RoundToInt(bottom) - Top;
            window.sizeDelta = new Vector2(UiLayout.Width, height);
            // The way is measured on the full window, so the text does not jump when the window gets lower.
            float offset = Mathf.Lerp(Top - Low, length, share);
            roll.anchoredPosition = new Vector2(0f, offset);
            float middle = offset + (High - Top) * 0.75f;
            for (int i = 0; i < lines.Count && tops[i] <= middle; i++) Featured = lines[i].Boss;
        }

        public void Thanks(bool visible, float dt) => lastGroup.alpha = Mathf.MoveTowards(lastGroup.alpha, visible ? 1f : 0f, dt);

        public void Skip(bool visible, float share)
        {
            skip.gameObject.SetActive(visible);
            bar.rectTransform.anchorMax = new Vector2(share, 1f);
        }
    }
}
