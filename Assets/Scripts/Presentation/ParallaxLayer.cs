using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Moves with the camera by a factor: 0 stays in the world, 1 is fixed to the screen (far sky).</summary>
    [DefaultExecutionOrder(200)]
    public class ParallaxLayer : MonoBehaviour
    {
        [Range(-0.5f, 1f)] public float factorX = 0.5f;
        [Range(-0.5f, 1f)] public float factorY = 0.2f;
        [Tooltip("Camera position at which the layer sits exactly where it was placed.")] public Vector2 anchor;

        private Transform view;
        private Vector3 home;

        private void Awake() => home = transform.position;

        private void LateUpdate()
        {
            if (view == null)
            {
                Camera main = Camera.main;
                if (main == null) return;
                view = main.transform;
            }
            Vector3 camera = view.position;
            transform.position = PixelMath.Snap(new Vector3(home.x + (camera.x - anchor.x) * factorX, home.y + (camera.y - anchor.y) * factorY, transform.position.z));
        }
    }
}
