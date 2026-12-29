using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Pixel fire that stands on the lower edge of a box. With reduced flashing it only smoulders.</summary>
    public sealed class UiFlames : MonoBehaviour
    {
        private const float FramesPerSecond = 9f, CalmFramesPerSecond = 2f, CalmAlpha = .75f;
        private Image image;
        private UiRect box;
        private int level, offset, shown = -1;

        /// <param name="level">0 burns nothing, up to 3.</param>
        /// <param name="offset">Frames ahead of the clock, so neighbours do not move as one.</param>
        public static UiFlames Create(Transform parent, UiRect box, int level, int offset)
        {
            var image = UiKit.Node(parent, "Flames").gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            var flames = image.gameObject.AddComponent<UiFlames>();
            flames.image = image;
            flames.box = box;
            flames.offset = offset;
            flames.Level = level;
            return flames;
        }

        public int Level
        {
            get => level;
            set { level = Mathf.Clamp(value, 0, UiLayout.Flames.Levels); shown = -1; Draw(); }
        }

        public static int FrameAt(float seconds, int offset, bool calm) =>
            (Mathf.FloorToInt(seconds * (calm ? CalmFramesPerSecond : FramesPerSecond)) + offset) % UiLayout.Flames.Frames;

        private void Update() => Draw();

        private void Draw()
        {
            image.enabled = level > 0;
            if (level == 0) return;
            bool calm = UiServices.Settings.ReducedFlashing;
            image.color = Palette.Alpha(Color.white, calm ? CalmAlpha : 1f);
            int frame = FrameAt(Time.unscaledTime, offset, calm);
            if (frame == shown) return;
            shown = frame;
            int height = UiLayout.Flames.Height(level);
            image.sprite = UiTheme.Get("flame_" + level + "_" + frame);
            UiKit.Place(image, new UiRect(box.X, box.Bottom - height, UiLayout.Flames.Width, height));
        }
    }
}
