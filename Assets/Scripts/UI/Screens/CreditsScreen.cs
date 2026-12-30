using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Scrolling credits. Any confirm or back press leaves; Closed fires when they end or are skipped. The words are in CreditsText.</summary>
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
            foreach (CreditLine line in CreditsText.Makers) Line(line);
            UiKit.Icon(roll, "icon_funky_96", new UiRect(272, y, 96, 96));
            y += 116;
            foreach (CreditLine line in CreditsText.Thanks) Line(line);
            end = y - 220; // the last block stops mid-screen
            UiKit.Prompts(Frame).Add(PromptAction.Back, "Skip", Close);

            void Line(CreditLine line)
            {
                UiKit.Label(roll, line.Text, new UiRect(0, y, UiLayout.Width, 24), UiTheme.Rgb(line.Color), TextAlign.Center, TextAlign.Start, line.Big);
                y += line.Advance;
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
