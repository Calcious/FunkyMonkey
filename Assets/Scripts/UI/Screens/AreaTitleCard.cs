using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Slides an area name in from the left, holds, and leaves. Never takes input.</summary>
    public sealed class AreaTitleCard : UiScreen
    {
        private const float Slide = .3f, Hold = 2.2f;
        private RectTransform band;
        private Image plate;
        private PixelText title, subtitle;
        private float time;
        private int width;

        protected override int Order => 6;
        protected override bool Modal => false;

        protected override void Build()
        {
            RectTransform frame = UiKit.Frame(Root, new Vector2(0f, 1f));
            UiRect r = UiLayout.Overlay.AreaBand;
            band = UiKit.Group(frame, "Band", r);
            plate = UiKit.Img(band, "banner_area", new UiRect(-20, 0, r.W, r.H));
            title = UiKit.Label(band, "", new UiRect(24, 4, 600, 24), Palette.Gold, big: true);
            subtitle = UiKit.Label(band, "", new UiRect(24, 30, 600, 12), Palette.Cream);
        }

        public void Show(string areaName, string line)
        {
            Open();
            title.Text = areaName;
            subtitle.Text = line ?? "";
            width = Mathf.Max(UiTheme.Display.Measure(areaName), UiTheme.Body.Measure(subtitle.Text)) + 74;
            UiKit.Place(plate, new UiRect(-20, 0, width, UiLayout.Overlay.AreaBand.H));
            time = 0f;
            Move();
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            time += Time.unscaledDeltaTime;
            Move();
            if (time > Slide * 2f + Hold) Close();
        }

        private void Move()
        {
            float away = time < Slide ? 1f - time / Slide : Mathf.Clamp01((time - Slide - Hold) / Slide);
            band.anchoredPosition = new Vector2(-Mathf.Round(width * away * away), -UiLayout.Overlay.AreaBand.Y);
        }
    }
}
