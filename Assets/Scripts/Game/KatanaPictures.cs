using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The katanas at rest: on the rack, as an empty place, and large. Looked up by Katana.Art.</summary>
    public sealed class KatanaPictures : ScriptableObject
    {
        public const string ResourcePath = "KatanaPictures";

        [Serializable]
        public sealed class Entry
        {
            public string art;
            [Tooltip("96x32, hilt left.")] public Sprite rack, empty;
            [Tooltip("192x64, hilt left.")] public Sprite big;
            [Tooltip("Light beside the steel: lying flat, for each rest on the wheel, and large.")] public Sprite glow; public Sprite[] glowTurned; public Sprite bigGlow;
            [Tooltip("The nine lights in the steel, each as large as the blade.")] public Sprite[] lights, bigLights;
            [Tooltip("The same on the wheel, drawn for each of its ten rests. The first one hangs straight down, tip up.")] public Sprite[] turned, turnedEmpty;
        }

        public List<Entry> entries = new List<Entry>();
        [Tooltip("112x32, white: a short burst of light, tinted for every blade.")] public Sprite halo;
        [Tooltip("The small gold light of the katana he wears.")] public Sprite worn;
        [Tooltip("The label of the record, for each of its ten rests.")] public Sprite[] label;
        [Tooltip("A small white spark.")] public Sprite mote;

        /// <summary>Everything the wheel needs to turn. False while the asset is older than the code: the Hub has to be built again (SceneAssembler.BuildHub).</summary>
        public bool HasBlades => halo != null && mote != null && Many(label, 10) && entries.Count == Katanas.All.Length && entries.TrueForAll(e => e.rack != null && e.empty != null && Many(e.turned, 10) && Many(e.turnedEmpty, 10));
        /// <summary>The light beside the steel and the nine lights in it, on the wheel and large.</summary>
        public bool HasLight => entries.TrueForAll(e => e.glow != null && e.bigGlow != null && Many(e.glowTurned, 10) && Many(e.lights, KatanaGlow.Lights) && Many(e.bigLights, KatanaGlow.Lights));
        private static bool Many(Sprite[] all, int count) => all != null && all.Length == count && Array.TrueForAll(all, s => s != null);

        public Entry Find(string art) => entries.Find(e => e.art == art);
        /// <summary>Null when it has not been built.</summary>
        public static KatanaPictures Load() => Resources.Load<KatanaPictures>(ResourcePath);
    }
}
