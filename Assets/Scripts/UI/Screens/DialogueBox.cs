using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Speech panel driven by GameEvents.DialogueLine. The first press completes the line,
    /// the next raises UiSignals.DialogueAdvanced so the encounter can move on.
    /// </summary>
    public sealed class DialogueBox : UiScreen
    {
        private const float CharactersPerSecond = 45f;
        private Image portrait, arrow;
        private PixelText speaker, line;
        private float shown;
        private int length, startedFrame;

        protected override int Order => 20;
        protected override bool Modal => false;
        public bool IsTyping => IsOpen && shown < length;

        private void OnEnable() => GameEvents.DialogueLine += OnLine;
        private void OnDisable() => GameEvents.DialogueLine -= OnLine;

        protected override void Build()
        {
            RectTransform frame = UiKit.Frame(Root, new Vector2(.5f, 1f)); // top edge, so the fighters stay visible
            UiKit.Panel(frame, UiLayout.Dialogue.Panel);
            UiKit.Img(frame, "portrait_frame", UiLayout.Dialogue.Portrait);
            portrait = UiKit.Icon(frame, "icon_funky_96", UiLayout.Dialogue.Portrait);
            UiRect n = UiLayout.Dialogue.Name;
            UiKit.Img(frame, "tag_gold", n);
            speaker = UiKit.Label(frame, "", new UiRect(n.X + 14, n.Y, n.W - 20, n.H), Palette.Ink);
            speaker.Shadow = false;
            line = UiKit.Label(frame, "", UiLayout.Dialogue.Text, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
            arrow = UiKit.Icon(frame, "arrow_down", UiLayout.Dialogue.Next);
        }

        private void OnLine(string who, string text)
        {
            if (string.IsNullOrEmpty(text)) { Close(); return; }
            Open();
            BossCard card = BossCatalog.FindByName(who);
            UiKit.SetIcon(portrait, UiTheme.Portrait(card != null ? card.Id : BossCatalog.FunkyId, 96), UiLayout.Dialogue.Portrait);
            speaker.Text = who;
            line.Text = text;
            length = line.Length;
            shown = 0f;
            startedFrame = Time.frameCount;
            line.VisibleCharacters = 0;
            arrow.enabled = false;
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen || Time.timeScale == 0f || BlocksGameplay) return;
            if (shown < length)
            {
                int before = (int)shown;
                shown = Mathf.Min(length, shown + CharactersPerSecond * Time.unscaledDeltaTime);
                if ((int)shown / 3 != before / 3) UiSignals.PlaySound(UiSignals.SoundType);
            }
            if (Time.frameCount > startedFrame && UiInput.TakeAdvance())
            {
                if (shown < length) shown = length;
                else { UiSignals.DialogueAdvanced?.Invoke(); return; }
            }
            line.VisibleCharacters = (int)shown;
            arrow.enabled = shown >= length && (UiServices.Settings.ReducedFlashing || Mathf.Repeat(Time.unscaledTime, .7f) < .45f);
        }
    }
}
