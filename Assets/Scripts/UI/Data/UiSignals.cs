using System;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Presentation-side messages. The audio system listens to SoundRequested; gameplay triggers raise the others.
    /// </summary>
    public static class UiSignals
    {
        public const string SoundMove = "sfx.ui.move", SoundConfirm = "sfx.ui.confirm", SoundBack = "sfx.ui.back",
            SoundDenied = "sfx.ui.denied", SoundAdjust = "sfx.ui.adjust", SoundType = "sfx.ui.type", SoundNeedle = "sfx.ui.needle";

        public static Action<string> SoundRequested;     // audio id
        public static Action<string> MusicRequested;     // a boss song at the jukebox; null for the music of the place
        public static Action QuietMusic, QuietEffects;                 // a stinger is about to play
        public static Action<string> InteractionPrompt;  // text beside the Interact button; "" hides it
        /// <summary>A moment of a finishing screen: what, the grade of the run (None after a defeat), and which one of its kind. Skipped ends all of them.</summary>
        public static Action<FinishCue, DuelGrade, int> FinishCued;
        public static Action GameSaved;
        public static Action LoadoutChanged;             // a move or Move Tech was equipped
        public static Action DialogueAdvanced;           // player confirmed a fully shown line

        /// <param name="id">Null or empty plays nothing.</param>
        public static void PlaySound(string id) { if (!string.IsNullOrEmpty(id)) SoundRequested?.Invoke(id); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { SoundRequested = null; FinishCued = null; MusicRequested = null; QuietMusic = null; QuietEffects = null; InteractionPrompt = null; GameSaved = null; LoadoutChanged = null; DialogueAdvanced = null; }
    }
}
