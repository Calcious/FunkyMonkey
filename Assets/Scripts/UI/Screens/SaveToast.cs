using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Small "Game saved" note, raised by UiSignals.GameSaved. The loadout does without it: every change stands there to be seen.</summary>
    public sealed class SaveToast : UiScreen
    {
        private const float Seconds = 1.8f;
        private float left;

        protected override int Order => 70;
        protected override bool Modal => false;

        private void OnEnable() => UiSignals.GameSaved += Show;
        private void OnDisable() => UiSignals.GameSaved -= Show;

        protected override void Build()
        {
            RectTransform frame = UiKit.Frame(Root, new Vector2(1f, 0f));
            UiRect r = UiLayout.Overlay.Toast;
            UiKit.Img(frame, "strip_ink", r);
            UiKit.Icon(frame, "check", new UiRect(r.X + 12, r.Y, 11, r.H));
            UiKit.Label(frame, "Game saved", new UiRect(r.X + 30, r.Y, 90, r.H), Palette.Cream);
        }

        public void Show()
        {
            if (SavesAreShown) return;
            Open();
            left = Seconds;
        }

        protected override void Update()
        {
            base.Update();
            if (IsOpen && ((left -= Time.unscaledDeltaTime) <= 0f || SavesAreShown)) Close();
        }
    }
}
