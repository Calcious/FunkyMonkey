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
            SoundDenied = "sfx.ui.denied", SoundAdjust = "sfx.ui.adjust", SoundType = "sfx.ui.type";

        public static Action<string> SoundRequested;     // audio id
        public static Action<string> InteractionPrompt;  // text beside the Interact button; "" hides it
        public static Action GameSaved;
        public static Action DialogueAdvanced;           // player confirmed a fully shown line

        public static void PlaySound(string id) => SoundRequested?.Invoke(id);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { SoundRequested = null; InteractionPrompt = null; GameSaved = null; DialogueAdvanced = null; }
    }
}
