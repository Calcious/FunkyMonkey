using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Lets the sky glide a little further aside along one stretch of the way, so that something tall there does not cover the moon.
    /// Everywhere else the sky is exactly where its parallax puts it.
    /// </summary>
    [DefaultExecutionOrder(210)]   // after ParallaxLayer
    public class SkyDrift : MonoBehaviour
    {
        [Tooltip("Units, at its fullest.")] public float aside = -5.6f;
        [Tooltip("Camera positions: it begins, is full, begins to return, is back.")] public Vector4 stretch;

        /// <summary>0 to 1 for a camera position.</summary>
        public float Share(float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(stretch.x, stretch.y, x)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(stretch.z, stretch.w, x)));

        private void LateUpdate()
        {
            Camera main = Camera.main;
            if (main == null) return;
            float share = Share(main.transform.position.x);
            if (share > 0f) transform.position = PixelMath.Snap(transform.position + new Vector3(aside * share, 0f, 0f));
        }
    }
}
