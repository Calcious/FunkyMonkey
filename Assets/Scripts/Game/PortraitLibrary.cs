using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Portraits by character id. Built by SceneAssembler into Resources.</summary>
    public class PortraitLibrary : ScriptableObject
    {
        public const string ResourcePath = "PortraitLibrary";

        [Serializable] public struct Entry { public string id; public int size; public Sprite sprite; }
        public List<Entry> entries = new List<Entry>();

        public Sprite Find(string id, int size) => entries.Find(e => e.size == size && string.Equals(e.id, id, StringComparison.OrdinalIgnoreCase)).sprite;
    }
}
