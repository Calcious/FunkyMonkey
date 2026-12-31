using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Player options that change effects. Cached; PresentationRoot refreshes them twice a second.</summary>
    public static class PresentationSettings
    {
        public const string ScreenShakeKey = "ScreenShake", ReducedFlashingKey = "ReducedFlashing";

        private static bool loaded;
        private static float screenShake = 1f;
        private static bool reducedFlashing;

        public static float ScreenShake { get { if (!loaded) Refresh(); return screenShake; } }
        public static bool ReducedFlashing { get { if (!loaded) Refresh(); return reducedFlashing; } }

        public static void Refresh()
        {
            screenShake = Mathf.Clamp01(PlayerPrefs.GetFloat(ScreenShakeKey, 1f));
            reducedFlashing = PlayerPrefs.GetInt(ReducedFlashingKey, 0) == 1;
            loaded = true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => loaded = false;
    }

    public static class PixelMath
    {
        public const float PixelsPerUnit = 32f;

        public static float Snap(float v) => Mathf.Round(v * PixelsPerUnit) / PixelsPerUnit;
        public static Vector3 Snap(Vector3 v) => new Vector3(Snap(v.x), Snap(v.y), v.z);

        /// <summary>Frame time that keeps running during hitstop but stops when the game is paused.</summary>
        public static float UnscaledDelta => Time.timeScale <= 0f ? 0f : Mathf.Min(Time.unscaledDeltaTime, 0.05f);

        /// <summary>The same, but it also runs while the world stands still for a Remix Attack.</summary>
        public static float ShowDelta => RemixPerformance.OnStage ? Mathf.Min(Time.unscaledDeltaTime, 0.05f) : UnscaledDelta;
    }

    /// <summary>Sorting orders on the Default layer. Fighters draw at 10 and boss hazards at 20.</summary>
    public static class FxOrder
    {
        public const int Dim = 5, Behind = 7, BossSlash = 8, UnderFunky = 9, Shield = 12, Dust = 14, Night = 18, Slash = 24, Spark = 30, Eyes = 36, ScreenEdge = 38, Telegraph = 40, Glint = 42,
            /// <summary>Emo Owl's glint: above everything, always.</summary>
            Signal = 60;
    }
}
