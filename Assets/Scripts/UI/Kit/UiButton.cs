using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Slanted menu button. Focus changes colour, adds a gold notch and makes the button longer.</summary>
    public sealed class UiButton : UiControl
    {
        private const int Grow = 10;
        private Image body;
        private PixelText label;
        private UiRect size;
        private bool centered;

        private PixelText badge;
        private Image icon;

        public string Text { get => label.Text; set => label.Text = value; }

        public void Build(string text, UiRect r, bool center)
        {
            size = new UiRect(0, 0, r.W, r.H);
            centered = center;
            AddHitArea();
            body = UiKit.Img(transform, "btn_idle", size);
            label = UiKit.Label(transform, text, size, Palette.Cream, center ? TextAlign.Center : TextAlign.Start);
            Refresh();
        }

        /// <summary>Small word at the right end, such as "New". Empty removes it.</summary>
        public string Badge
        {
            set
            {
                if (badge == null) badge = UiKit.Label(transform, "", new UiRect(size.W - 62, 0, 50, size.H), Palette.Gold, TextAlign.End);
                badge.Text = value;
            }
        }

        /// <summary>A small picture in front of the text.</summary>
        public string Icon
        {
            set
            {
                if (icon == null) icon = UiKit.Icon(transform, value, new UiRect(0, 0, 20, size.H)); else icon.sprite = UiTheme.Get(value);
                Refresh();
            }
        }

        protected override void Refresh()
        {
            if (body == null) return;
            int grow = Focused ? Grow : 0;
            UiKit.SetSprite(body, UiTheme.Get(Focused ? Locked ? "btn_press" : "btn_focus" : Locked ? "btn_off" : "btn_idle"));
            UiKit.Place(body, new UiRect(0, 0, size.W + grow, size.H));
            UiKit.Place(label, centered ? new UiRect(0, 0, size.W + grow, size.H) : new UiRect((Focused ? 24 : 18) + (icon != null ? 18 : 0), 0, size.W - 30, size.H));
            if (icon != null) UiKit.SetIcon(icon, icon.sprite, new UiRect(Focused ? 18 : 12, 0, 20, size.H));
            label.color = Locked ? UiTheme.Dim : Palette.Cream;
        }
    }
}
