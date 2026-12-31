using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The names of Funky's outfits that have pictures. The pictures of one outfit take about 180 MB, so this list must never point at them:
    /// Find loads the one he wears, and Unity lets go of the last one when the scene changes. Built by SceneAssembler into Resources.
    /// </summary>
    public class OutfitLibrary : ScriptableObject
    {
        public const string ResourcePath = "OutfitLibrary", Folder = "Outfits/", MirrorEnding = "_mirror";

        [Serializable]
        public struct Entry
        {
            public string id;
            /// <summary>Loads the whole outfit.</summary>
            public SpriteAnimSet animations
            {
                get
                {
                    var art = Resources.Load<OutfitArt>(Folder + id);
                    return art != null ? art.animations : null;
                }
            }
        }

        public List<Entry> entries = new List<Entry>();

        [NonSerialized] private string worn;
        [NonSerialized] private SpriteAnimSet clothes;   // the last one asked for, so that it stays from scene to scene

        /// <returns>Null when the outfit has no art; the player then keeps what he wears.</returns>
        public SpriteAnimSet Find(string id)
        {
            if (clothes != null && worn == id) return clothes;
            SpriteAnimSet found = entries.Find(e => e.id == id).animations;
            if (found == null) return null;
            worn = id;
            return clothes = found;
        }

        /// <summary>Only his idle clip in that outfit, for the mirror: browsing the closet does not load every outfit.</summary>
        public SpriteAnimSet Mirror(string id) => Resources.Load<SpriteAnimSet>(Folder + id + MirrorEnding);

        private static OutfitLibrary loaded;
        public static OutfitLibrary Load() => loaded != null ? loaded : loaded = Resources.Load<OutfitLibrary>(ResourcePath);
    }
}
