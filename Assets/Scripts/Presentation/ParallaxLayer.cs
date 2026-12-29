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

        private Vector3 rootHome;

        private void Awake()
        {
            home = transform.position;
            rootHome = transform.root.position;
        }

        private void LateUpdate()
        {
            if (view == null)
            {
                Camera main = Camera.main;
                if (main == null) return;
                view = main.transform;
            }
            // A whole place may be on the move, when the fight travels; the layer goes along.
            Vector3 drift = transform.root.position - rootHome, camera = view.position - drift;
            transform.position = PixelMath.Snap(new Vector3(home.x + drift.x + (camera.x - anchor.x) * factorX, home.y + drift.y + (camera.y - anchor.y) * factorY, transform.position.z));
        }
    }
}
