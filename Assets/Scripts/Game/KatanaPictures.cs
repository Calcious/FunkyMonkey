using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The katanas at rest: on the wheel of the Shrine in two sizes, and large on the plate. Looked up by Katana.Art.</summary>
    public sealed class KatanaPictures : ScriptableObject
    {
        public const string ResourcePath = "KatanaPictures";
        /// <summary>The wheel has ten rests. The eleventh picture lies flat, hilt left, for the time it turns.</summary>
        public const int Rests = 10, Flat = 10;

        /// <summary>One katana in one size. Rest 0 hangs straight down, tip up.</summary>
        [Serializable]
        public sealed class Hung
        {
            public Sprite[] blade, glow;
            [Tooltip("Not won yet: a dark shape with a dull rim.")] public Sprite[] empty;
            [Tooltip("The place of the one he wears: a sword of light.")] public Sprite[] worn;
        }

        [Serializable]
        public sealed class Entry
        {
            public string art;
            [Tooltip("192x64, hilt left.")] public Sprite big, bigGlow;
            [Tooltip("As long as the sword in his hand.")] public Hung small = new Hung();
            [Tooltip("Twice as fine, for the close-up.")] public Hung large = new Hung();
            [Tooltip("The nine lights in the steel, each as large as the blade.")] public Sprite[] lights, bigLights;
        }

        public List<Entry> entries = new List<Entry>();
        [Tooltip("White: a short burst of light, tinted for every blade.")] public Sprite halo, haloSmall;
        [Tooltip("The label of the record, for each of its ten rests.")] public Sprite[] label, labelSmall;
        [Tooltip("Frame and record of the close-up. The small one is the prop itself.")] public Sprite wheelLarge;
        [Tooltip("White, the shape of the wheel.")] public Sprite glint;
        [Tooltip("A small white spark.")] public Sprite mote;

        /// <summary>Everything the wheel needs to turn. False while the asset is older than the code: the Hub has to be built again (SceneAssembler.BuildHub).</summary>
        public bool HasBlades => halo != null && haloSmall != null && mote != null && wheelLarge != null && glint != null && Many(label, Rests) && Many(labelSmall, Rests) && entries.Count == Katanas.All.Length
            && entries.TrueForAll(e => Whole(e.small) && Whole(e.large));
        /// <summary>The light beside the steel and the nine lights in it, on the wheel and large.</summary>
        public bool HasLight => entries.TrueForAll(e => e.bigGlow != null && Many(e.small.glow, Rests + 1) && Many(e.large.glow, Rests + 1) && Many(e.lights, KatanaGlow.Lights) && Many(e.bigLights, KatanaGlow.Lights));
        private static bool Whole(Hung h) => h != null && Many(h.blade, Rests + 1) && Many(h.empty, Rests + 1) && Many(h.worn, Rests + 1);
        private static bool Many(Sprite[] all, int count) => all != null && all.Length == count && Array.TrueForAll(all, s => s != null);

        public Entry Find(string art) => entries.Find(e => e.art == art);
        /// <summary>Null when it has not been built.</summary>
        public static KatanaPictures Load() => Resources.Load<KatanaPictures>(ResourcePath);
    }
}
