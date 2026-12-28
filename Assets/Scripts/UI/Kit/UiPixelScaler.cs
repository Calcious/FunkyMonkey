using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Keeps one art pixel on a whole number of screen pixels: 2x at 720p, 3x at 1080p, 4x at 1440p.</summary>
    [RequireComponent(typeof(CanvasScaler))]
    public sealed class UiPixelScaler : MonoBehaviour
    {
        private CanvasScaler scaler;
        private int width, height;

        private void OnEnable()
        {
            scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.referencePixelsPerUnit = 100f;
            width = 0;
            Update();
        }

        private void Update()
        {
            if (Screen.width == width && Screen.height == height) return;
            width = Screen.width; height = Screen.height;
            scaler.scaleFactor = ScaleFor(width, height);
        }

        public static float ScaleFor(int screenWidth, int screenHeight)
        {
            float fit = Mathf.Min(screenWidth / (float)UiLayout.Width, screenHeight / (float)UiLayout.Height);
            return fit >= 1f ? Mathf.Floor(fit) : Mathf.Max(.1f, fit); // smaller windows shrink instead of cropping
        }
    }
}
