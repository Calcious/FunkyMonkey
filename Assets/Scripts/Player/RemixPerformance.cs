using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The seconds in which Funky performs a Remix Attack and everything else stands still. It only keeps the time:
    /// PlayerController decides when it may start and what it does, the interface shows the pictures.
    /// </summary>
    public sealed class RemixPerformance : MonoBehaviour
    {
        public const float CinematicImpact = 2.1f, CinematicSeconds = 2.7f, ShortImpact = 0.12f, ShortSeconds = 0.35f, SkipAfter = 0.4f;
        private const float LongestStep = 0.05f;   // a slow frame must not swallow the scene

        /// <summary>Some Remix Attack is on screen. Nothing may pause the game meanwhile.</summary>
        public static bool Playing { get; private set; }

        private float time, impact, length, restore;
        private bool struck;
        private Action onImpact, onEnd;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Playing = false;

        public bool Running { get; private set; }

        internal void Begin(bool cinematic, Action impactReached, Action ended)
        {
            HitstopController.Drop();
            restore = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
            Playing = Running = true;
            struck = false;
            time = 0f;
            impact = cinematic ? CinematicImpact : ShortImpact;
            length = cinematic ? CinematicSeconds : ShortSeconds;
            onImpact = impactReached;
            onEnd = ended;
        }

        /// <summary>Jumps to the impact, but never in the first moment, so the press that started it cannot skip it.</summary>
        public void Skip()
        {
            if (Running && !struck && time >= SkipAfter) time = impact;
        }

        private void Update()
        {
            if (!Running) return;
            Time.timeScale = 0f;
            time += Mathf.Min(Time.unscaledDeltaTime, LongestStep);
            if (!struck && time >= impact)
            {
                struck = true;
                onImpact?.Invoke();
            }
            if (time >= length) Finish(true);
        }

        private void Finish(bool land)
        {
            if (!Running) return;
            Playing = Running = false;
            Time.timeScale = restore;
            if (land) onEnd?.Invoke();
        }

        private void OnDisable() => Finish(false);
    }
}
