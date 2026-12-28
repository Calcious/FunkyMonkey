using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    [Serializable]
    public class SpriteClip
    {
        public string name;
        public Sprite[] frames;
        public float fps = 12f;
        public bool loop;
        public float Length => frames == null || fps <= 0f ? 0f : frames.Length / fps;
    }

    /// <summary>All clips for one character. Built by the art importer from the generated strips and manifest.</summary>
    [CreateAssetMenu(menuName = "Funky Monkey/Sprite Anim Set")]
    public class SpriteAnimSet : ScriptableObject
    {
        public List<SpriteClip> clips = new List<SpriteClip>();
        public SpriteClip Find(string clipName) => clips.Find(c => c.name == clipName);
    }
}
