using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The last song in beats. A band played it, so the tempo drifts between 106 and 108 beats per minute: the table holds the measured
    /// time of every 16th beat (four bars), and everything on the stage asks for beats, never for seconds or frames.
    /// </summary>
    public static class EndingSong
    {
        private const int Step = 16;
        private static readonly float[] Marks =
        {
            0.01f, 8.92f, 17.82f, 26.71f, 35.73f, 44.76f, 53.75f, 62.75f, 71.76f, 80.78f, 89.77f, 98.75f, 107.73f, 116.70f, 125.67f, 134.62f, 143.56f, 152.49f, 161.40f, 170.28f
        };

        /// <summary>Length of the recording in seconds.</summary>
        public const float Seconds = 176.86f;

        // What happens on which beat. All of it falls on the first beat of a bar.
        public const int FirstJoin = 16, JoinEvery = 4, FullLights = 48, RollFrom = 52, RollTo = 292, BreakFrom = 140, BreakTo = 160, LastPicture = 296, LastChord = 311;
        /// <summary>The band stops here for a moment.</summary>
        private static readonly int[] Hushes = { 204, 208, 212, 214 };

        public static float Beat(float seconds)
        {
            int i = 0;
            while (i < Marks.Length - 2 && seconds >= Marks[i + 1]) i++;
            return (i + (seconds - Marks[i]) / (Marks[i + 1] - Marks[i])) * Step;
        }

        public static float TimeOf(float beat)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt(beat / Step), 0, Marks.Length - 2);
            return Marks[i] + (beat / Step - i) * (Marks[i + 1] - Marks[i]);
        }

        public static bool Hushed(float beat)
        {
            for (int i = 0; i < Hushes.Length; i += 2) if (beat >= Hushes[i] && beat < Hushes[i + 1]) return true;
            return false;
        }

        /// <summary>The quiet part in the middle.</summary>
        public static bool Breakdown(float beat) => beat >= BreakFrom && beat < BreakTo;

        /// <summary>What the band plays: the beat itself, or the last one before a hush for as long as that lasts. The final chord is held.</summary>
        public static float Playing(float beat)
        {
            for (int i = 0; i < Hushes.Length; i += 2) if (beat >= Hushes[i] && beat < Hushes[i + 1]) return Hushes[i];
            return Mathf.Min(beat, LastChord);
        }

        /// <summary>1 on the beat, falling to 0 before the next one.</summary>
        public static float Pulse(float beat)
        {
            float left = 1f - Mathf.Repeat(beat, 1f);
            return beat < 0f || beat >= LastChord + 1 || Hushed(beat) ? 0f : left * left;
        }
    }
}
