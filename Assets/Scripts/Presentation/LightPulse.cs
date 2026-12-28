using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FunkyMonkey
{
    public enum LightPulseMode { Breathe, Flicker, Beat }

    /// <summary>Animates a 2D light's intensity in visible steps, to suit pixel art.</summary>
    [RequireComponent(typeof(Light2D))]
    public class LightPulse : MonoBehaviour
    {
        public LightPulseMode mode = LightPulseMode.Breathe;
        [Range(0f, 1f), Tooltip("Share of the light's own intensity that varies.")] public float amount = 0.25f;
        [Tooltip("Cycles per second for Breathe and Flicker.")] public float speed = 0.5f;
        [Tooltip("Only for Beat. Match the scene's music.")] public float beatsPerMinute = 100f;
        [Range(2, 16)] public int steps = 6;

        private Light2D light2D;
        private float baseIntensity;
        private float phase;

        private void Awake()
        {
            light2D = GetComponent<Light2D>();
            baseIntensity = light2D.intensity;
            phase = Random.Range(0f, 10f);
        }

        private void OnDisable() => light2D.intensity = baseIntensity;

        private void Update()
        {
            float wave;
            if (mode == LightPulseMode.Beat)
            {
                float beat = Mathf.Repeat(Time.time * beatsPerMinute / 60f, 1f);
                wave = (1f - beat) * (1f - beat);
            }
            else if (mode == LightPulseMode.Flicker) wave = Mathf.PerlinNoise((Time.time + phase) * speed * 6f, phase);
            else wave = Mathf.Sin((Time.time * speed + phase) * Mathf.PI * 2f) * 0.5f + 0.5f;

            float range = PresentationSettings.ReducedFlashing && mode != LightPulseMode.Breathe ? amount * 0.35f : amount;
            float level = Mathf.Round(wave * steps) / steps;
            light2D.intensity = baseIntensity * (1f - range + range * level);
        }
    }
}
