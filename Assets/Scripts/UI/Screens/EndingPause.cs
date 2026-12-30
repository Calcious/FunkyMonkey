using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Pause for the last concert. The band and the song stop together.</summary>
    public sealed class EndingPause : UiScreen
    {
        private readonly List<UiControl> buttons = new List<UiControl>();
        private OptionsMenu options;

        public EndingDirector Show { get; set; }

        protected override int Order => 40;
        protected override UiControl DefaultFocus => buttons[0];

        private void Start() => options = gameObject.AddComponent<OptionsMenu>();

        protected override void Build()
        {
            UiKit.Fill(Root, Palette.Alpha(Palette.Ink, .62f)).transform.SetAsFirstSibling();
            UiRect p = UiLayout.Pause.Panel;
            UiKit.Panel(Frame, p);
            UiKit.Label(Frame, "Paused", new UiRect(p.X, p.Y + 14, p.W, 24), Palette.Gold, TextAlign.Center, big: true);
            Item("Resume", Close);
            Item("Options", () => options.Open());
            Item("Main Menu", () => { Close(); Show.Leave(); });
            UiKit.LinkColumn(buttons);
            UiKit.Prompts(Frame).Add(PromptAction.Confirm, "Select").Add(PromptAction.Back, "Resume", Close);
        }

        private void Item(string text, System.Action action) =>
            buttons.Add(UiKit.Button(Frame, text, UiLayout.Pause.Items.Row(buttons.Count, UiLayout.Pause.Step), action));

        protected override void Update()
        {
            base.Update();
            if (IsOpen) { if (IsTop && Ready && UiInput.TakePause()) Close(); }
            else if (Show.State != EndingState.Leaving && !BlocksGameplay && UiInput.TakePause()) Open();
        }

        protected override void OnOpened() { Time.timeScale = 0f; Hold(true); UiSignals.PlaySound(UiSignals.SoundConfirm); }
        protected override void OnClosed() { Time.timeScale = 1f; Hold(false); }
        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }

        private static void Hold(bool on) { if (AudioDirector.Instance != null) AudioDirector.Instance.HoldMusic(on); }

        protected override void OnDestroy()
        {
            if (IsOpen) OnClosed();
            base.OnDestroy();
        }
    }
}
