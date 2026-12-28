using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>"[E] Open the gate" strip, raised by UiSignals.InteractionPrompt. Follows the last used device.</summary>
    public sealed class InteractionPrompt : UiScreen
    {
        private RectTransform strip;
        private string text = "";

        protected override int Order => 7;
        protected override bool Modal => false;

        private void OnEnable() { UiSignals.InteractionPrompt += Show; UiInput.KindChanged += Redraw; }
        private void OnDisable() { UiSignals.InteractionPrompt -= Show; UiInput.KindChanged -= Redraw; }

        protected override void Build() => strip = UiKit.Frame(Root, new Vector2(.5f, 0f));

        public void Show(string message)
        {
            text = message ?? "";
            if (text.Length == 0) { Close(); return; }
            Open();
            Redraw();
        }

        private void Redraw()
        {
            if (!IsOpen) return;
            UiKit.Clear(strip);
            int glyph = UiPrompts.GlyphWidth(PromptAction.Interact), words = UiTheme.Body.Measure(text), width = glyph + words + 38;
            UiRect r = UiLayout.Overlay.Prompt;
            int x = (UiLayout.Width - width) / 2;
            UiKit.Img(strip, "strip_ink", new UiRect(x, r.Y, width, r.H));
            UiPrompts.Glyph(strip, PromptAction.Interact, x + 16, r.Y + 3);
            UiKit.Label(strip, text, new UiRect(x + 22 + glyph, r.Y, words, r.H), Palette.Cream);
        }
    }
}
