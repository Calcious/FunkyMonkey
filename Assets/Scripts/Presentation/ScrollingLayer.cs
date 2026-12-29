using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Scenery that streams by for ever: downwards for a ride up, or to the left for a fast ride. Its children are copies of one seamless tile.</summary>
    public class ScrollingLayer : MonoBehaviour
    {
        [Tooltip("Units per second.")] public float speed = 4f;
        [Tooltip("Length of one tile in the direction it moves.")] public float tileHeight = 24f;
        [Tooltip("To the left instead of downwards.")] public bool sideways;

        private Vector3 home, rootHome;
        private float travelled;

        private void Awake()
        {
            home = transform.position;
            rootHome = transform.root.position;
        }

        private void LateUpdate()
        {
            travelled = Mathf.Repeat(travelled + speed * Time.deltaTime, tileHeight);
            transform.position = PixelMath.Snap(home + transform.root.position - rootHome + (sideways ? Vector3.left : Vector3.down) * travelled);
        }
    }
}
