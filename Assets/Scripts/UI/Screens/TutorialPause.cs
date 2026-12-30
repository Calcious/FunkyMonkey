using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Pause in the tutorial: the usual things on the left, and the whole tape on the right to jump to any track.</summary>
    public sealed class TutorialPause : UiScreen
    {
        private readonly List<UiControl> menu = new List<UiControl>(), tracks = new List<UiControl>();
        private OptionsMenu options;
        private bool leaving;

        public TutorialDirector Tape { get; set; }

        protected override int Order => 40;
        protected override UiControl DefaultFocus => menu[0];

        private void Awake() => options = gameObject.AddComponent<OptionsMenu>();

        protected override void Build()
        {
            UiKit.Fill(Root, Palette.Alpha(Palette.Ink, .86f)).transform.SetAsFirstSibling();
            UiKit.Panel(Frame, UiLayout.Tutorial.PausePanel);
            UiKit.Panel(Frame, UiLayout.Tutorial.TapePanel);
            UiKit.Label(Frame, "Paused", UiLayout.Tutorial.PauseTitle, Palette.Gold, TextAlign.Center, big: true);
            UiKit.Label(Frame, "The Tape", UiLayout.Tutorial.TapeTitle, Palette.Gold, TextAlign.Center, big: true);
            Item("Resume", Close);
            Item("Skip this track", () => Go(Tape.Skip));
            Item("Glossary", () => UiKit.Ensure<GlossaryScreen>(gameObject).Open());
            Item("Controls", () => UiKit.Ensure<ControlsScreen>(gameObject).Open());
            Item("Options", () => options.Open());
            Item("Main Menu", () => Go(() => { leaving = true; Tape.Leave(UiServices.Navigation.GoToTitle); }));
            for (int i = 0; i < Tape.Tracks.Length; i++)
            {
                int index = i;
                UiRect r = UiLayout.Tutorial.TapeRow.Row(i, UiLayout.Tutorial.TapeStep);
                if (i >= TutorialTape.SideA) r = new UiRect(r.X, r.Y + UiLayout.Tutorial.SideGap, r.W, r.H);
                tracks.Add(UiKit.Button(Frame, "", r, () => Go(() => Tape.Choose(index))));
            }
            for (int i = 0; i < menu.Count; i++) menu[i].Link(menu[(i + menu.Count - 1) % menu.Count], menu[(i + 1) % menu.Count], tracks[Mathf.Min(i * 2, tracks.Count - 1)], tracks[Mathf.Min(i * 2, tracks.Count - 1)]);
            for (int i = 0; i < tracks.Count; i++) tracks[i].Link(tracks[(i + tracks.Count - 1) % tracks.Count], tracks[(i + 1) % tracks.Count], menu[Mathf.Min(i / 2, menu.Count - 1)], menu[Mathf.Min(i / 2, menu.Count - 1)]);
            UiKit.Prompts(Frame).Add(PromptAction.Confirm, "Select").Add(PromptAction.Back, "Resume", Close);
        }

        private void Item(string text, System.Action action) => menu.Add(UiKit.Button(Frame, text, UiLayout.Tutorial.PauseItem.Row(menu.Count, UiLayout.Pause.Step), action));

        private void Go(System.Action where) { Close(); where(); }

        protected override void OnOpened()
        {
            Time.timeScale = 0f;
            UiSignals.PlaySound(UiSignals.SoundConfirm);
            for (int i = 0; i < tracks.Count; i++)
            {
                var row = (UiButton)tracks[i];
                row.Text = TutorialTape.Label(i) + "  " + Tape.Tracks[i].Name;
                row.Badge = i == Tape.TrackIndex ? "Playing" : TutorialMemory.IsDone(i) ? "Done" : "";
            }
        }

        protected override void OnClosed() => Time.timeScale = 1f;
        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }

        protected override void Update()
        {
            base.Update();
            if (IsOpen) { if (IsTop && Ready && UiInput.TakePause()) Close(); }
            else if (!leaving && !Tape.Finished && !RemixPerformance.Playing && !BlocksGameplay && UiInput.TakePause()) Open();
        }

        protected override void OnDestroy()
        {
            if (IsOpen) Time.timeScale = 1f;
            base.OnDestroy();
        }
    }
}
