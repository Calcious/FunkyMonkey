using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>One line of the track list. The song that is playing has a gold arrow and gold name.</summary>
    public sealed class UiTrackRow : UiControl
    {
        private Image bar, arrow;
        private PixelText label;
        private bool playing;
        private Color accent;

        public string TrackId { get; private set; }
        public string Text => label.Text;

        /// <param name="trackId">Null for a line that is not a song.</param>
        public static UiTrackRow Create(Transform parent, string trackId, string text, UiRect r, Color accent, System.Action onSubmit)
        {
            var row = UiKit.Group(parent, text, r).gameObject.AddComponent<UiTrackRow>();
            row.TrackId = trackId;
            row.accent = accent;
            row.AddHitArea();
            row.bar = UiKit.Img(row.transform, "white", new UiRect(0, 0, r.W, r.H - 1), Palette.Ink);
            row.arrow = UiKit.Icon(row.transform, "arrow_right", new UiRect(4, 0, 10, r.H - 1), Palette.Gold);
            row.label = UiKit.Label(row.transform, text, new UiRect(20, 0, r.W - 24, r.H - 1), Palette.Cream);
            row.Submitted += onSubmit;
            row.Refresh();
            return row;
        }

        public bool Playing { get => playing; set { playing = value; Refresh(); } }

        protected override void Refresh()
        {
            if (label == null) return;
            bar.color = Focused ? Color.Lerp(accent, Palette.Ink, 0.35f) : Palette.Alpha(Palette.Ink, 0.8f);
            arrow.enabled = playing;
            label.color = playing ? Palette.Gold : Focused || TrackId != null ? Palette.Cream : UiTheme.Dim;
        }
    }
}
