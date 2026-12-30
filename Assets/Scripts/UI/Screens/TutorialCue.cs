using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>What to do inside another menu, on top of its heading. It never takes input.</summary>
    public sealed class TutorialCue : UiScreen
    {
        private RectTransform line;
        private string text = "";

        protected override int Order => 56;
        protected override bool Modal => false;

        private void OnEnable() => UiInput.KindChanged += Draw;
        private void OnDisable() => UiInput.KindChanged -= Draw;

        protected override void Build()
        {
            for (int i = 0; i < 4; i++) UiKit.Img(Frame, "strip_ink", UiLayout.Tutorial.Cue);   // the plate lets light through; four of them hide the heading
            line = UiKit.Group(Frame, "Line", UiLayout.Full);
        }

        public void Show(string words)
        {
            text = words;
            Open();
            Draw();
        }

        private void Draw()
        {
            if (!IsOpen) return;
            UiKit.Clear(line);
            UiRect r = UiLayout.Tutorial.Cue;
            TutorialText.Draw(line, text, UiInput.Kind, r.X + 20, r.Y + (r.H - 16) / 2, Palette.Gold);
        }
    }
}
