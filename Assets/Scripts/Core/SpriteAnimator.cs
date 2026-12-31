using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Plays pixel clips by name. Gameplay owns timing: Play can stretch a clip to an exact
    /// duration, so attack windows never depend on how many frames an artist drew.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteAnimator : MonoBehaviour
    {
        public SpriteAnimSet set;

        private SpriteRenderer spriteRenderer;
        private SpriteClip clip;
        private float time;
        private float speed = 1f;

        public string Current => clip != null ? clip.name : "";
        public bool Finished => clip != null && !clip.loop && time >= clip.Length;

        private void Awake() => spriteRenderer = GetComponent<SpriteRenderer>();

        /// <param name="duration">Seconds the whole clip should take; zero or less uses its own fps.</param>
        public void Play(string clipName, float duration = 0f, bool restart = false)
        {
            if (!restart && clip != null && clip.name == clipName) return;
            SpriteClip next = set != null ? set.Find(clipName) : null;
            if (next == null || next.frames == null || next.frames.Length == 0) return;
            clip = next;
            time = 0f;
            speed = duration > 0f ? clip.Length / duration : 1f;
            Show();
        }

        /// <summary>Holds one picture of a clip, for whoever keeps the time himself. The next Play goes on as usual.</summary>
        /// <param name="share">0 is its first picture, 1 its last.</param>
        public void Pose(string clipName, float share)
        {
            SpriteClip next = clip != null && clip.name == clipName ? clip : set != null ? set.Find(clipName) : null;
            if (next == null || next.frames == null || next.frames.Length == 0) return;
            clip = next;
            time = (Mathf.Min(Mathf.FloorToInt(Mathf.Clamp01(share) * next.frames.Length), next.frames.Length - 1) + 0.5f) / next.fps;
            speed = 1f;
            Show();
        }

        /// <summary>Changes the clothes mid-move: the same clip carries on from the same moment.</summary>
        public void Swap(SpriteAnimSet next)
        {
            if (next == null || next == set) return;
            set = next;
            SpriteClip same = clip != null ? next.Find(clip.name) : null;
            if (same == null || same.frames == null || same.frames.Length == 0) return;
            clip = same;
            Show();
        }

        private void Update()
        {
            if (clip == null) return;
            time += Time.deltaTime * speed;
            Show();
        }

        private void Show()
        {
            int frame = Mathf.FloorToInt(time * clip.fps);
            frame = clip.loop ? frame % clip.frames.Length : Mathf.Min(frame, clip.frames.Length - 1);
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = clip.frames[frame];
        }
    }
}
