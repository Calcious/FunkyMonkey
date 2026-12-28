using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Scrolling credits. Any confirm or back press leaves; Closed fires when they end or are skipped.</summary>
    public sealed class CreditsScreen : UiScreen
    {
        private const float Speed = 24f, HoldAtEnd = 3f; // canvas pixels per second, seconds
        private RectTransform roll;
        private float offset, end, hold;

        protected override int Order => 50;

        protected override void Build()
        {
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            roll = UiKit.Group(Frame, "Roll", UiLayout.Full);
            int y = 60;
            Line("Funky Monkey", Palette.Magenta, true, 28);
            Line("Stylish Samurai", Palette.Gold, true, 60);
            Line("Created and developed by", UiTheme.Dim, false, 18);
            Line("Ausgrave Royalty", Palette.Cream, true, 60);
            Line("Made with Unity", UiTheme.Dim, false, 60);
            UiKit.Icon(roll, "icon_funky_96", new UiRect(272, y, 96, 96));
            y += 116;
            Line("Thank you for playing", Palette.Gold, true, 24);
            Line("Stay funky.", Palette.Cream, false, 0);
            end = y - 220; // the last block stops mid-screen
            UiKit.Prompts(Frame).Add(PromptAction.Back, "Skip", Close);

            void Line(string text, Color color, bool big, int advance)
            {
                UiKit.Label(roll, text, new UiRect(0, y, UiLayout.Width, 24), color, TextAlign.Center, TextAlign.Start, big);
                y += advance;
            }
        }

        protected override void OnOpened() { offset = 0f; hold = 0f; Move(); }
        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }

        protected override void Update()
        {
            base.Update();
            if (!IsTop) return;
            if (offset < end) { offset = Mathf.Min(end, offset + Speed * Time.unscaledDeltaTime); Move(); }
            else if ((hold += Time.unscaledDeltaTime) > HoldAtEnd) { Close(); return; }
            if (Ready && UiInput.TakeAdvance()) Close();
        }

        private void Move() => roll.anchoredPosition = new Vector2(0f, Mathf.Round(offset));
    }
}
