using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>One word in a strip of words. The focused one stands on a bright plate.</summary>
    public sealed class UiTab : UiControl
    {
        private Image rest, plate;
        private PixelText label, badge;

        public string Text => label.Text;
        /// <summary>Small word above the tab, such as "New". Empty removes it.</summary>
        public string Badge { set => badge.Text = value; }

        public static UiTab Create(Transform parent, string text, UiRect r, System.Action onSubmit)
        {
            var tab = UiKit.Group(parent, "Tab " + text, r).gameObject.AddComponent<UiTab>();
            tab.AddHitArea();
            tab.rest = UiKit.Img(tab.transform, "btn_idle", new UiRect(0, 3, r.W, r.H - 6));
            tab.plate = UiKit.Img(tab.transform, "btn_focus", new UiRect(0, 2, r.W, r.H - 4));
            tab.label = UiKit.Label(tab.transform, text, new UiRect(0, 0, r.W, r.H), Palette.Cream, TextAlign.Center);
            tab.badge = UiKit.Label(tab.transform, "", new UiRect(0, -12, r.W, 12), Palette.Gold, TextAlign.Center);
            tab.Submitted += onSubmit;
            tab.Refresh();
            return tab;
        }

        protected override void Refresh()
        {
            if (label == null) return;
            plate.enabled = Focused;
            rest.enabled = !Focused;
            label.color = Locked ? UiTheme.Dim : Color.white;
        }
    }
}
