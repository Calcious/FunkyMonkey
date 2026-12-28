using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Crimson frame at the edge of the view: a short pulse when Funky is hurt, a calm steady one at low health.</summary>
    [DefaultExecutionOrder(150)] // after ArenaCamera
    public class ScreenEdgeFx : MonoBehaviour
    {
        [Tooltip("Leans to magenta, away from the telegraph red.")] public Color color = new Color32(0xD4, 0x12, 0x3F, 255);
        [Header("Hurt pulse")]
        [Range(0f, 1f)] public float pulseAlpha = 0.7f;
        public float pulseSeconds = 0.45f;
        [Header("Low health")]
        [Range(0f, 1f)] public float lowHealth = 0.3f;
        [Range(0f, 1f)] public float lowAlphaMin = 0.18f;
        [Range(0f, 1f)] public float lowAlphaMax = 0.34f;
        [Tooltip("Slow pulses per second.")] public float lowPulseRate = 0.6f;
        [Header("Reduced Flashing")]
        [Range(0f, 1f)] public float reducedAlpha = 0.25f;

        private const float Steps = 12f; // stepped, like the rest of the pixel art

        private SpriteRenderer frame;
        private Camera view;
        private float pulseLeft, pulseStrength;
        private bool low;

        private void Awake()
        {
            VfxLibrary library = VfxLibrary.Load();
            frame = gameObject.AddComponent<SpriteRenderer>();
            frame.sprite = library != null ? library.Frame(Vfx.EdgeFrame) : null;
            if (library != null && library.effectMaterial != null) frame.sharedMaterial = library.effectMaterial;
            frame.drawMode = SpriteDrawMode.Tiled;
            frame.sortingOrder = FxOrder.ScreenEdge;
            frame.enabled = false;
            if (frame.sprite == null) enabled = false;
        }

        public void Bind(Camera camera) => view = camera;

        public void Pulse(float strength)
        {
            pulseStrength = strength;
            pulseLeft = pulseSeconds;
        }

        public void SetHealth(float current, float max) => low = current > 0f && max > 0f && current / max <= lowHealth;

        public void Clear()
        {
            low = false;
            pulseLeft = 0f;
            if (frame != null) frame.enabled = false;
        }

        private void LateUpdate()
        {
            if (pulseLeft > 0f) pulseLeft -= PixelMath.UnscaledDelta;
            bool reduced = PresentationSettings.ReducedFlashing;
            float alpha = 0f;
            if (low) alpha = reduced ? reducedAlpha : Mathf.Lerp(lowAlphaMin, lowAlphaMax, Mathf.Sin(Time.time * lowPulseRate * Mathf.PI * 2f) * 0.5f + 0.5f);
            if (pulseLeft > 0f) alpha = Mathf.Max(alpha, (reduced ? reducedAlpha : pulseAlpha * pulseStrength) * Mathf.Clamp01(pulseLeft / Mathf.Max(0.01f, pulseSeconds) * 1.4f));

            alpha = Mathf.Ceil(alpha * Steps) / Steps;
            bool show = alpha > 0f && view != null;
            if (frame.enabled != show) frame.enabled = show;
            if (!show) return;

            Vector3 at = view.transform.position;
            transform.position = new Vector3(at.x, at.y, 0f);
            var size = new Vector2(view.orthographicSize * 2f * view.aspect, view.orthographicSize * 2f);
            if (frame.size != size) frame.size = size;
            frame.color = Palette.Alpha(color, alpha);
        }
    }
}
