using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Funky on the little stage, in the clothes he wears.</summary>
    public sealed class FinishDancer
    {
        /// <summary>Picture of the victory clip in which he is in the air, and the first one of him standing still.</summary>
        public const int Airborne = 9, Standing = 12;
        private readonly Image image;
        private readonly KatanaOnPicture katana;
        private SpriteAnimSet set;
        private SpriteClip clip;

        public FinishDancer(Transform parent) 
        {
            image = UiKit.Icon(parent, "icon_funky_96", Fallback);
            katana = new KatanaOnPicture(image);
        }

        public void Destroy() => katana.Destroy();

        private static UiRect Fallback => new UiRect(UiLayout.Result.RecordX - 48, UiLayout.Result.FootY - 96, 96, 96);

        public void Dress(string clipName, Color light)
        {
            set = UiServices.Wardrobe?.Animations(UiServices.Wardrobe.Worn);
            clip = set != null ? set.Find(clipName) : null;
            if (clip != null && (clip.frames == null || clip.frames.Length == 0)) clip = null;
            image.color = light;
        }

        /// <summary>He breathes in the last pictures of his victory pose, there and back again.</summary>
        public static int VictoryFrame(float seconds, float fps, int frames, int from)
        {
            if (seconds < 0f) return Mathf.Min(Airborne, frames - 1);
            int step = from + Mathf.FloorToInt(Mathf.Min(seconds, 100000f) * fps);
            if (step < frames || frames <= Standing + 1) return Mathf.Min(step, frames - 1);
            int span = frames - 1 - Standing, k = (step - frames + 1) % (span * 2);
            return k <= span ? frames - 1 - k : Standing + k - span;
        }

        /// <param name="up">Pixels above the stage.</param>
        public void Pose(float seconds, int from, bool victory, int up)
        {
            if (clip == null)
            {
                // No animations supplied: his portrait keeps the stage from standing empty.
                UiRect r = Fallback;
                UiKit.SetIcon(image, UiTheme.Portrait(BossCatalog.FunkyId, 96), new UiRect(r.X, r.Y - up, r.W, r.H));
                katana.Show(null, null);
                return;
            }
            int n = clip.frames.Length;
            Sprite frame = clip.frames[victory ? VictoryFrame(seconds, clip.fps, n, from) : Mathf.FloorToInt(seconds * clip.fps) % n];
            // The pivot of every picture is at his feet, so he stands still whatever its size.
            const int scale = UiLayout.Result.FunkyScale;
            int w = Mathf.RoundToInt(frame.rect.width), h = Mathf.RoundToInt(frame.rect.height);
            int left = Mathf.RoundToInt(frame.pivot.x) * scale, down = (h - Mathf.RoundToInt(frame.pivot.y)) * scale;
            image.sprite = frame;
            image.enabled = true;
            UiKit.Place(image, new UiRect(UiLayout.Result.RecordX - left, UiLayout.Result.FootY - down - up, w * scale, h * scale));
            katana.Show(set, KatanaShelf.Current.Worn);   // the one he fought with; a new one comes in above him
        }
    }
}
