using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>The painted scenes of the Remix Attacks. A scene that is missing here is played as a plain colored card.</summary>
    public sealed class RemixArtLibrary : ScriptableObject
    {
        public const string ResourcePath = "RemixArtLibrary";

        [Serializable]
        public sealed class Entry
        {
            [Tooltip("RemixAttack.Art, for example goat.")]
            public string art;
            [Tooltip("640x272. The front may be empty.")]
            public Sprite back, front;
            [Tooltip("Six frames of 240x240: four for the scene, one for the held breath, one for the impact.")]
            public Sprite[] funky;
            [Tooltip("Six frames of 640x272.")]
            public Sprite[] burst;
        }

        public List<Entry> entries = new List<Entry>();

        /// <summary>Null when there is no picture to show.</summary>
        public Entry Find(string art)
        {
            Entry e = entries.Find(x => x != null && x.art == art);
            return e != null && e.back != null ? e : null;
        }

        /// <summary>Null when the library has not been built.</summary>
        public static RemixArtLibrary Load() => Resources.Load<RemixArtLibrary>(ResourcePath);
    }
}
