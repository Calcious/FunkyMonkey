using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Puts the safety ceiling behind the whole mix. Lives beside the AudioListener, because a filter there hears everything; AudioDirector adds it in every scene.</summary>
    [RequireComponent(typeof(AudioListener))]
    public sealed class MasterCeiling : MonoBehaviour
    {
        private SafetyCeiling ceiling;
        private volatile float highest;

        /// <summary>The loudest sample that has left since the last look, and the lowest gain that was needed.</summary>
        public float TakeHighest() { float h = highest; highest = 0f; return h; }
        public float TakeLowestGain() => ceiling != null ? ceiling.TakeLowest() : 1f;
        /// <summary>Blocks of sound that went through.</summary>
        public int Blocks { get; private set; }

        private void Awake() => ceiling = new SafetyCeiling(AudioSettings.outputSampleRate);

        private void OnAudioFilterRead(float[] data, int channels)
        {
            if (ceiling == null) return;
            ceiling.Process(data, channels);
            float top = highest;
            for (int i = 0; i < data.Length; i++) { float v = data[i] < 0f ? -data[i] : data[i]; if (v > top) top = v; }
            highest = top;
            Blocks++;
        }
    }
}
