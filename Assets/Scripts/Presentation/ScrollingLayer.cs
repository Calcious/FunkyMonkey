using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Scenery that streams downwards for ever, for a ride up. Its children are copies of one seamless tile stacked upwards.</summary>
    public class ScrollingLayer : MonoBehaviour
    {
        [Tooltip("Units per second, downwards.")] public float speed = 4f;
        public float tileHeight = 24f;

        private Vector3 home;
        private float travelled;

        private void Awake() => home = transform.position;

        private void LateUpdate()
        {
            travelled = Mathf.Repeat(travelled + speed * Time.deltaTime, tileHeight);
            transform.position = PixelMath.Snap(home + Vector3.down * travelled);
        }
    }
}
