using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>The painted showcase of every boss. A boss who is missing here is not introduced; the duel just loads.</summary>
    public sealed class IntroArtLibrary : ScriptableObject
    {
        public const string ResourcePath = "IntroArtLibrary";

        [Serializable]
        public sealed class Entry
        {
            public string bossId;
            [Tooltip("640x360. The front may be empty.")] public Sprite back, front;
            [Tooltip("Eight frames of 320x320: three for the entrance, three for the build-up, two for the pose.")] public Sprite[] boss;
            [Tooltip("Four frames of 640x360.")] public Sprite[] flash;
        }

        public List<Entry> entries = new List<Entry>();

        /// <summary>Null when there is nothing to show.</summary>
        public Entry Find(string bossId)
        {
            Entry e = entries.Find(x => x != null && x.bossId == bossId);
            return e != null && e.back != null && e.boss != null && e.boss.Length == 8 ? e : null;
        }

        public static IntroArtLibrary Load() => Resources.Load<IntroArtLibrary>(ResourcePath);
    }
}
