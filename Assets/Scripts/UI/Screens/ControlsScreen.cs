using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Shows every button for keyboard and gamepad side by side. Display only; ControlsGuide is the content.</summary>
    public sealed class ControlsScreen : UiScreen
    {
        private RectTransform padColumn;
        private UiControl back;
        private InputKind drawnPad;

        protected override int Order => 55; // may open from Options
        protected override UiControl DefaultFocus => back;

        protected override void Build()
        {
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            UiKit.Heading(Frame, "Controls");
            UiKit.Panel(Frame, UiLayout.Controls.Panel);
            UiRect name = UiLayout.Controls.Name, keys = UiLayout.Controls.Keyboard, pad = UiLayout.Controls.Gamepad;
            UiKit.Label(Frame, "Keyboard and mouse", new UiRect(keys.X, UiLayout.Controls.HeaderY, keys.W, 16), Palette.Gold);
            UiKit.Label(Frame, "Gamepad", new UiRect(pad.X, UiLayout.Controls.HeaderY, pad.W, 16), Palette.Gold);
            for (int i = 0; i < ControlsGuide.Rows.Length; i++)
            {
                ControlRow row = ControlsGuide.Rows[i];
                if (i > 0) UiKit.Img(Frame, "white", new UiRect(name.X, name.Y + i * UiLayout.Controls.Step - UiLayout.Controls.LineUp - 1, UiLayout.Controls.Panel.W - 36, 1), Palette.Midnight);
                UiKit.Label(Frame, row.Name, name.Row(i, UiLayout.Controls.Step), Palette.Cream);
                Draw(Frame, row.Keyboard, InputKind.KeyboardMouse, keys.Row(i, UiLayout.Controls.Step));
            }
            padColumn = UiKit.Group(Frame, "Gamepad", UiLayout.Full);
            DrawPad();
            back = UiKit.Button(Frame, "Back", UiLayout.Controls.Back, Close, true);
            UiButton glossary = UiKit.Button(Frame, "Glossary", UiLayout.Controls.Glossary, () => UiKit.Ensure<GlossaryScreen>(gameObject).Open(), true);
            back.Link(null, null, glossary, glossary);
            glossary.Link(null, null, back, back);
            UiKit.Prompts(Frame).Add(PromptAction.Confirm, "Select").Add(PromptAction.Back, "Back", Close);
        }

        protected override void Update()
        {
            base.Update();
            if (IsOpen && drawnPad != UiInput.PadKind) DrawPad();
        }

        private void DrawPad()
        {
            drawnPad = UiInput.PadKind;
            UiKit.Clear(padColumn);
            for (int i = 0; i < ControlsGuide.Rows.Length; i++)
                Draw(padColumn, ControlsGuide.Rows[i].Gamepad, drawnPad, UiLayout.Controls.Gamepad.Row(i, UiLayout.Controls.Step));
        }

        private static void Draw(Transform parent, ControlPiece[] pieces, InputKind kind, UiRect r)
        {
            int x = r.X;
            foreach (ControlPiece piece in pieces) x += UiGlyph.Draw(parent, piece, kind, x, r.Y) + UiLayout.Controls.Gap;
        }

        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }
    }
}
