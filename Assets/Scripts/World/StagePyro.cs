using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Stage flames that fire when a new act begins and when the boss falls. Decoration only.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class StagePyro : MonoBehaviour
    {
        public Sprite[] frames;
        public float fps = 12f;

        private SpriteRenderer spriteRenderer;
        private float time = float.MaxValue;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.enabled = false;
        }

        private void OnEnable()
        {
            GameEvents.BossPhaseChanged += OnPhase;
            GameEvents.BossDied += OnDied;
        }

        private void OnDisable()
        {
            GameEvents.BossPhaseChanged -= OnPhase;
            GameEvents.BossDied -= OnDied;
        }

        private void OnPhase(string boss, int act) => time = 0f;
        private void OnDied(string boss) => time = 0f;

        private void Update()
        {
            int frame = time > 1000f ? int.MaxValue : Mathf.FloorToInt(time * fps);
            bool playing = frames != null && frame < frames.Length;
            spriteRenderer.enabled = playing;
            if (!playing) return;
            spriteRenderer.sprite = frames[frame];
            time += Time.deltaTime;
        }
    }
}
