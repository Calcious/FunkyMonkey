using System;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Yes/no question over the current screen. Focus starts on the safe answer.</summary>
    public sealed class ConfirmDialog : UiScreen
    {
        private PixelText message;
        private UiButton yes, no;
        private Action onYes;

        protected override int Order => 60;
        protected override UiControl DefaultFocus => no;

        protected override void Build()
        {
            UiKit.Fill(Root, Palette.Alpha(Palette.Ink, .7f)).transform.SetAsFirstSibling();
            UiKit.Panel(Frame, UiLayout.Confirm.Panel);
            message = UiKit.Label(Frame, "", UiLayout.Confirm.Text, Palette.Cream, TextAlign.Center, TextAlign.Center, wrap: true);
            yes = UiKit.Button(Frame, "", UiLayout.Confirm.Yes, () => { Action action = onYes; Close(); action?.Invoke(); });
            no = UiKit.Button(Frame, "", UiLayout.Confirm.No, Close);
            yes.Link(null, null, no, no);
            no.Link(null, null, yes, yes);
        }

        public void Ask(string question, string yesText, string noText, Action confirmed)
        {
            Open();
            message.Text = question;
            yes.Text = yesText;
            no.Text = noText;
            onYes = confirmed;
        }

        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }
    }
}
