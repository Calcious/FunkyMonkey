using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Sky, clouds and far arches of the bridge. They move with the camera like the layers of a place, but the bridge itself is only
    /// laid out when the trip begins, so they are placed from there. Masks keep them inside the torn walls of both ends.
    /// </summary>
    [DefaultExecutionOrder(200)]   // after the camera
    public class BridgeBackdrop : MonoBehaviour
    {
        [Serializable]
        public class Layer
        {
            public Transform root;
            [Range(0f, 1f), Tooltip("0 stays with the bridge, 1 is fixed to the screen.")] public float factor;
        }

        public Layer[] layers = new Layer[0];
        [Tooltip("Where the camera is, along the bridge, when every layer sits where it was built.")] public float anchor;

        private Transform view;

        private void LateUpdate()
        {
            if (view == null)
            {
                Camera main = Camera.main;
                if (main == null) return;
                view = main.transform;
            }
            float seen = view.position.x - transform.position.x - anchor;
            foreach (Layer layer in layers) layer.root.position = PixelMath.Snap(transform.position + new Vector3(seen * layer.factor, 0f, 0f));
        }
    }
}
