using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Small text in the lower left corner that always names the place Funky is in. Never takes input.</summary>
    public sealed class LocationLabel : UiScreen
    {
        private PixelText text;
        private string place = "";

        protected override int Order => 5;
        protected override bool Modal => false;
        protected override float FadeTime => 0f;

        private bool onWhite;

        private void OnEnable() { GameEvents.LocationEntered += Show; GameEvents.BossPhaseChanged += OnAct; }
        private void OnDisable() { GameEvents.LocationEntered -= Show; GameEvents.BossPhaseChanged -= OnAct; }

        private void OnAct(string bossId, int act)
        {
            onWhite = HudContrast.OnWhite(bossId, act);
            if (text != null) text.Outline = onWhite;
        }

        protected override void Build()
        {
            RectTransform frame = UiKit.Frame(Root, Vector2.zero);
            UiRect r = UiLayout.Overlay.Location;
            UiKit.Img(frame, "white", new UiRect(r.X, r.Y + 3, 4, 4), Palette.Gold);
            text = UiKit.Label(frame, place, new UiRect(r.X + 9, r.Y, r.W - 9, r.H), Palette.Cream);
        }

        public string Place => place;

        public void Show(string name)
        {
            place = name ?? "";
            Open();
            text.Text = place;
            text.Outline = onWhite;
        }
    }
}
