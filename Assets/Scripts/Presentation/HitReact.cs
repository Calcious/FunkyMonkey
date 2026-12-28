using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Recoil, jitter and squash on a struck fighter's picture. It only moves a purely visual child:
    /// it refuses any object that also carries a body or collider, so gameplay positions never change.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(40)]
    public class HitReact : MonoBehaviour
    {
        public float seconds = 0.16f;
        [Tooltip("Units pushed away from the blow at full strength.")] public float recoil = 0.14f;
        [Tooltip("Units of side-to-side shiver at full strength.")] public float jitter = 0.07f;
        [Tooltip("Share of height lost at full strength. Zero keeps the pixels exact.")] [Range(0f, 0.2f)] public float squash = 0.06f;
        public float jitterRate = 28f;

        private Vector3 basePosition, baseScale;
        private float left, strength, direction;

        public static HitReact For(SpriteRenderer picture, GameObject fighter)
        {
            if (picture == null || picture.gameObject == fighter) return null;
            if (picture.GetComponent<Rigidbody2D>() != null || picture.GetComponentInChildren<Collider2D>() != null) return null;
            var existing = picture.GetComponent<HitReact>();
            return existing != null ? existing : picture.gameObject.AddComponent<HitReact>();
        }

        public void Hit(float awayFromBlow, float power)
        {
            if (!isActiveAndEnabled) return;
            if (left <= 0f)
            {
                basePosition = transform.localPosition;
                baseScale = transform.localScale;
            }
            left = seconds;
            strength = power;
            direction = awayFromBlow < 0f ? -1f : 1f;
        }

        private void LateUpdate()
        {
            if (left <= 0f) return;
            left -= PixelMath.UnscaledDelta; // keeps shivering through hitstop
            if (left <= 0f) { Restore(); return; }

            float t = left / Mathf.Max(0.01f, seconds), shiver = Mathf.Repeat(left * jitterRate, 1f) < 0.5f ? 1f : -1f;
            float x = (direction * recoil * t + shiver * jitter * t * PresentationSettings.ScreenShake) * strength, s = squash * strength * t * t;
            transform.localPosition = basePosition + new Vector3(PixelMath.Snap(x), 0f, 0f);
            transform.localScale = new Vector3(baseScale.x * (1f + s), baseScale.y * (1f - s), baseScale.z);
        }

        private void OnDisable()
        {
            if (left > 0f) Restore();
        }

        private void Restore()
        {
            left = 0f;
            transform.localPosition = basePosition;
            transform.localScale = baseScale;
        }
    }
}
