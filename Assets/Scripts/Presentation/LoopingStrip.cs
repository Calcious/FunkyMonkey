using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Endless sprite loop for torches, lava, banners and crowds.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class LoopingStrip : MonoBehaviour
    {
        public Sprite[] frames;
        public float fps = 8f;
        [Tooltip("Starts at a random frame so copies do not move in step.")] public bool randomStart = true;

        [Tooltip("Lightning and the like: not shown with Reduced Flashing.")] public bool flashes;

        private SpriteRenderer spriteRenderer;
        private float time;
        private int shown = -1;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (randomStart && frames != null && fps > 0f) time = Random.Range(0, frames.Length) / fps;
        }

        /// <summary>Switches to another loop from its first frame.</summary>
        public void Play(Sprite[] next)
        {
            frames = next;
            time = 0f;
            shown = -1;
            if (spriteRenderer != null && next != null && next.Length > 0) spriteRenderer.sprite = next[0];
        }

        private void Update()
        {
            if (frames == null || frames.Length == 0) return;
            if (flashes) spriteRenderer.enabled = !PresentationSettings.ReducedFlashing;
            time += Time.deltaTime;
            int frame = Mathf.FloorToInt(time * fps) % frames.Length;
            if (frame == shown) return;
            shown = frame;
            spriteRenderer.sprite = frames[frame];
        }
    }
}
