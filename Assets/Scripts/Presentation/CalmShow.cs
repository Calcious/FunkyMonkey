using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// A Remix Attack in the arena with Reduced flashing: the same dance and the same finisher, but the view and the light hold still,
    /// and nothing goes off after the finisher. A fast zoom over bright pictures flashes as much as a lamp does. Values are provisional.
    /// </summary>
    public static class CalmShow
    {
        private const float ViewShare = 0.4f, ZoomShare = 0.25f, Slowest = 0.5f, Lightest = 0.76f, Darkest = 0.86f;

        /// <summary>Echoes of the finisher and the lines across it.</summary>
        public static bool Skips(RemixShow show, ShowCue cue) => show != null && (cue.Kind == ShowCueKind.Shake
            || (cue.Kind == ShowCueKind.Effect || cue.Kind == ShowCueKind.Line) && cue.At >= show.Strike - 0.001f && cue != show.Finisher);

        /// <summary>One step smaller; whole numbers keep the pixels square.</summary>
        public static float Size(ShowCue cue) => cue.Bright ? Mathf.Max(1f, cue.Size - 1f) : cue.Size;

        public static float Darkness(float amount) => Mathf.Clamp(amount, Lightest, Darkest);
        public static float Seconds(float seconds) => Mathf.Max(Slowest, seconds);
        public static float Zoom(float zoom) => 1f + (zoom - 1f) * ZoomShare;
        public static Vector2 View(Vector2 atRest, Vector2 focus) => Vector2.Lerp(atRest, focus, ViewShare);
    }
}
