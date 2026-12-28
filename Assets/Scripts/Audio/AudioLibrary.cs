using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    public enum AudioBus { Master, Music, Sfx }

    [Serializable]
    public class AudioEntry
    {
        public string id;
        public AudioBus bus = AudioBus.Sfx;
        public AudioClip[] clips = Array.Empty<AudioClip>();
        [Range(0f, 1f)] public float volume = 1f;
        [Tooltip("Random pitch change either way, 0.05 = 5 percent.")]
        [Range(0f, 0.3f)] public float pitchVariation;
        [Min(1)] public int maxSimultaneous = 4;
        [Tooltip("Requests closer together than this (seconds) are dropped, so stacked hits do not add up.")]
        [Min(0f)] public float minInterval = 0.03f;
        public bool loop;
    }

    /// <summary>Every sound in the game, by id. Built by AudioContentBuilder; loaded from Resources/AudioLibrary.</summary>
    [CreateAssetMenu(menuName = "Funky Monkey/Audio Library")]
    public class AudioLibrary : ScriptableObject
    {
        public const string ResourcePath = "AudioLibrary";
        public List<AudioEntry> entries = new List<AudioEntry>();

        private Dictionary<string, AudioEntry> byId;

        public bool TryGet(string id, out AudioEntry entry)
        {
            if (byId == null) Rebuild();
            entry = null;
            return !string.IsNullOrEmpty(id) && byId.TryGetValue(id, out entry);
        }

        public bool Contains(string id) => TryGet(id, out _);

        /// <summary>Call after changing <see cref="entries"/> from code.</summary>
        public void Rebuild()
        {
            byId = new Dictionary<string, AudioEntry>(entries.Count);
            foreach (AudioEntry e in entries)
                if (e != null && !string.IsNullOrEmpty(e.id) && !byId.ContainsKey(e.id)) byId.Add(e.id, e);
        }

        private void OnEnable() => byId = null;
        private void OnValidate() => byId = null;
    }
}
