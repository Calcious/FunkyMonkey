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

        private SpriteRenderer spriteRenderer;
        private float time;
        private int shown = -1;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (randomStart && frames != null && fps > 0f) time = Random.Range(0, frames.Length) / fps;
        }

        private void Update()
        {
            if (frames == null || frames.Length == 0) return;
            time += Time.deltaTime;
            int frame = Mathf.FloorToInt(time * fps) % frames.Length;
            if (frame == shown) return;
            shown = frame;
            spriteRenderer.sprite = frames[frame];
        }
    }
}
