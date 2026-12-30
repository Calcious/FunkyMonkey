using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Audio, comfort and display settings. Changes apply at once and are saved on leaving.</summary>
    public sealed class OptionsMenu : UiScreen
    {
        private UiControl first;
        private PixelText note;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => first;

        protected override void Build()
        {
            ISettings s = UiServices.Settings;
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            UiKit.Heading(Frame, "Options");
            UiKit.Panel(Frame, UiLayout.Options.Panel);
            UiSlider master = Slider(0, "Master volume", s.MasterVolume), music = Slider(1, "Music volume", s.MusicVolume),
                sfx = Slider(2, "Effects volume", s.SfxVolume), shake = Slider(3, "Screen shake", s.ShakeStrength);
            UiToggle flashing = Toggle(4, "Reduced flashing", s.ReducedFlashing), full = Toggle(5, "Fullscreen", s.Fullscreen), callouts = Toggle(6, "Combo name pop-ups", s.ComboCallouts),
                numbers = Toggle(7, "Damage numbers", s.DamageNumbers), cinema = Toggle(8, "Remix cinematics", s.RemixCinematics), hold = Toggle(9, "Hold to attack", s.HoldToAttack);
            note = UiKit.Label(Frame, "", UiLayout.Options.Note, UiTheme.Dim);
            Explain(flashing, "Fewer bright flashes and less shaking");
            Explain(callouts, "The words that pop up around the fight");
            Explain(numbers, "What every hit really takes, from you too");
            Explain(cinema, "Off: Remix Attacks strike at once, just as hard");
            Explain(hold, "Hold the button to run your whole combo");
            master.Changed += v => UiServices.Settings.MasterVolume = v;
            music.Changed += v => UiServices.Settings.MusicVolume = v;
            sfx.Changed += v => UiServices.Settings.SfxVolume = v;
            shake.Changed += v => UiServices.Settings.ShakeStrength = v;
            flashing.Changed += v => UiServices.Settings.ReducedFlashing = v;
            full.Changed += v => UiServices.Settings.Fullscreen = v;
            callouts.Changed += v => UiServices.Settings.ComboCallouts = v;
            numbers.Changed += v => UiServices.Settings.DamageNumbers = v;
            cinema.Changed += v => UiServices.Settings.RemixCinematics = v;
            hold.Changed += v => UiServices.Settings.HoldToAttack = v;
            UiButton controls = UiKit.Button(Frame, "Controls", UiLayout.Options.Controls, () => UiKit.Ensure<ControlsScreen>(gameObject).Open(), true);
            UiButton back = UiKit.Button(Frame, "Back", UiLayout.Options.Back, Close, true);
            first = master;
            foreach (UiControl plain in new UiControl[] { master, music, sfx, shake, full, controls, back }) Explain(plain, "");
            UiKit.LinkColumn(new UiControl[] { master, music, sfx, shake, flashing, full, callouts, numbers, cinema, hold, controls, back });
            controls.Link(hold, back, back, back);
            back.Link(controls, master, controls, controls);
            UiKit.Prompts(Frame).Add(PromptAction.Navigate, "Adjust").Add(PromptAction.Back, "Back", Close);
        }

        private void Explain(UiControl option, string text) => option.FocusGained += () => note.Text = text;

        private UiSlider Slider(int row, string text, float value)
        {
            UiRect r = UiLayout.Options.Rows.Row(row, UiLayout.Options.Step);
            var slider = UiKit.Group(Frame, text, r).gameObject.AddComponent<UiSlider>();
            slider.Build(text, r, value);
            return slider;
        }

        private UiToggle Toggle(int row, string text, bool value)
        {
            UiRect r = UiLayout.Options.Rows.Row(row, UiLayout.Options.Step);
            var toggle = UiKit.Group(Frame, text, r).gameObject.AddComponent<UiToggle>();
            toggle.Build(text, r, value);
            return toggle;
        }

        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }
        protected override void OnClosed() => UiServices.Settings.Save();
    }
}
