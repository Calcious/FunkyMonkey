using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Which tracks of the tutorial have been played to the end. Kept with the settings, never in the save.</summary>
    public static class TutorialMemory
    {
        public const string Key = "tutorial.tracksDone";

        public static bool IsDone(int track) => track >= 0 && track < 31 && (Bits & 1 << track) != 0;

        public static void MarkDone(int track)
        {
            if (track < 0 || track >= 31 || IsDone(track)) return;
            PlayerPrefs.SetInt(Key, Bits | 1 << track);
        }

        /// <summary>Where the tape goes on: the first track not finished, or the first one when all are.</summary>
        public static int FirstOpen(int tracks)
        {
            for (int i = 0; i < tracks; i++) if (!IsDone(i)) return i;
            return 0;
        }

        private static int Bits => PlayerPrefs.GetInt(Key, 0);
    }
}
