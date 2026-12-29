using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The sprite set for each of Funky's outfits. Built by SceneAssembler into Resources.</summary>
    public class OutfitLibrary : ScriptableObject
    {
        public const string ResourcePath = "OutfitLibrary";

        [Serializable] public struct Entry { public string id; public SpriteAnimSet animations; }
        public List<Entry> entries = new List<Entry>();

        /// <returns>Null when the outfit has no art; the player then keeps what he wears.</returns>
        public SpriteAnimSet Find(string id) => entries.Find(e => e.id == id).animations;

        private static OutfitLibrary loaded;
        public static OutfitLibrary Load() => loaded != null ? loaded : loaded = Resources.Load<OutfitLibrary>(ResourcePath);
    }
}
