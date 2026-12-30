using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The pictures of the changed Shrine. They lie in Resources and no scene refers to them,
    /// so nobody pays for them before all eight are beaten. The arrivals are a file of their own: they are needed only once.
    /// </summary>
    public sealed class ShrineGuests : ScriptableObject
    {
        public const string StayingPath = "ShrineGuests", ArrivalsPath = "ShrineArrivals";

        [Serializable]
        public sealed class Guest
        {
            public string bossId;
            public SpriteClip clip;
        }

        public List<Guest> guests = new List<Guest>();
        [Tooltip("The evening, over the night layers of the same size.")] public Sprite duskSky, duskFar;
        [Tooltip("Staying: opens and stands open.")] public Sprite[] doorOpening, doorOpen;
        [Tooltip("Arrivals: comes out of the ground.")] public Sprite[] doorRising;

        public SpriteClip Find(string bossId) => guests.Find(g => g.bossId == bossId)?.clip;
        /// <summary>Null when it has not been built.</summary>
        public static ShrineGuests Load(string path) => Resources.Load<ShrineGuests>(path);
    }
}
