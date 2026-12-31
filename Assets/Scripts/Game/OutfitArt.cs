using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Points at the pictures of one outfit, so that Resources can load them alone. See OutfitLibrary.</summary>
    public class OutfitArt : ScriptableObject
    {
        public SpriteAnimSet animations;
    }
}
