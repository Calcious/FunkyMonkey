using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Pause for the Shrine and boss scenes. Opens on Escape or Start when nothing else is open. Tab goes straight to the loadout and back.</summary>
    public sealed class PauseMenu : UiScreen
    {
        private readonly List<UiControl> buttons = new List<UiControl>();
        private OptionsMenu options;
        private ConfirmDialog confirm;
        private bool leaving, direct; // direct: the loadout is open without this menu below it

        /// <summary>Turn off during cutscenes that must not be interrupted.</summary>
        public bool CanPause { get; set; } = true;
        /// <summary>Set by the scene: the Shrine itself hides "Return to Shrine" and may edit the loadout.</summary>
        public bool InShrine { get; set; }
        public LoadoutScreen Loadout { get; set; }

        protected override int Order => 40;
        protected override UiControl DefaultFocus => buttons[0];

        private void Start()
        {
            options = gameObject.AddComponent<OptionsMenu>();
            confirm = gameObject.AddComponent<ConfirmDialog>();
        }

        protected override void Build()
        {
            UiKit.Fill(Root, Palette.Alpha(Palette.Ink, .62f)).transform.SetAsFirstSibling();
            UiRect p = UiLayout.Pause.Panel;
            UiKit.Panel(Frame, p);
            UiKit.Label(Frame, "Paused", new UiRect(p.X, p.Y + 14, p.W, 24), Palette.Gold, TextAlign.Center, big: true);
            Item("Resume", Close);
            if (Loadout != null) Item(InShrine ? "Loadout" : "View Loadout", () => Loadout.Show(!InShrine));
            Item(InShrine ? "Relics" : "View Relics", () => UiKit.Ensure<RelicScreen>(gameObject).Show(!InShrine));
            if (InShrine) Item("Records", () => UiKit.Ensure<RecordsScreen>(gameObject).Open());
            Item("Glossary", () => UiKit.Ensure<GlossaryScreen>(gameObject).Open());
            Item("Options", () => options.Open());
            Item("Controls", () => UiKit.Ensure<ControlsScreen>(gameObject).Open());
            if (!InShrine) Item("Return to Shrine", () => confirm.Ask("Leave this duel and return to the Shrine?", "Leave", "Stay", () => Leave(() => UiServices.Navigation.GoToShrine())));
            Item("Quit to Title", () => confirm.Ask("Quit to the title screen?", "Quit", "Stay", () => Leave(() => UiServices.Navigation.GoToTitle())));
            UiKit.LinkColumn(buttons);
            UiKit.Prompts(Frame).Add(PromptAction.Confirm, "Select").Add(PromptAction.Back, "Resume", Close);
        }

        private void Item(string text, System.Action action) =>
            buttons.Add(UiKit.Button(Frame, text, UiLayout.Pause.Items.Row(buttons.Count, UiLayout.Pause.Step), action));

        protected override void Update()
        {
            base.Update();
            if (IsOpen)
            {
                if (!IsTop || !Ready) return;
                if (UiInput.TakePause()) Close();
                else if (Loadout != null && UiInput.TakeLoadout()) { UiSignals.PlaySound(UiSignals.SoundConfirm); Loadout.Show(!InShrine); }
            }
            else if (CanPause && !leaving && !RemixPerformance.Playing && !BlocksGameplay)
            {
                if (UiInput.TakePause()) Open();
                else if (Loadout != null && UiInput.TakeLoadout()) OpenLoadout();
            }
        }

        /// <summary>The game stands still behind the loadout and goes on when it closes.</summary>
        private void OpenLoadout()
        {
            direct = true;
            Time.timeScale = 0f;
            Loadout.Closed += LoadoutClosed;
            UiSignals.PlaySound(UiSignals.SoundConfirm);
            Loadout.Show(!InShrine);
        }

        private void LoadoutClosed()
        {
            Loadout.Closed -= LoadoutClosed;
            direct = false;
            Time.timeScale = 1f;
        }

        protected override void OnOpened() { Time.timeScale = 0f; UiSignals.PlaySound(UiSignals.SoundConfirm); }
        protected override void OnClosed() => Time.timeScale = 1f;
        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }

        private void Leave(System.Action action)
        {
            leaving = true;
            Close();
            action();
        }

        protected override void OnDestroy()
        {
            if (IsOpen || direct) Time.timeScale = 1f;
            base.OnDestroy();
        }
    }
}
