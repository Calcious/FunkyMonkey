using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>One swing inside a move. Each window can hit a given target once.</summary>
    [Serializable]
    public class HitWindow
    {
        [Tooltip("Seconds after the move starts.")] public float time;
        public float duration = 0.06f;
        [Tooltip("Box centre from the feet; x is mirrored by facing.")] public Vector2 offset = new Vector2(1f, 0.85f);
        public Vector2 size = new Vector2(1.6f, 1f);
        public float damage = 5f;
        public float stagger = 5f;
        public float knockback = 2f;
        [Tooltip("Unscaled seconds, applied by presentation.")] public float hitstop = 0.04f;
        public bool heavy;
        [Tooltip("Above zero: the place of this blow is settled at this moment of the move. It strikes there later, even if he has gone on to something else.")] public float madeAt;
    }

    /// <summary>Data for one combo attack. All values are provisional tuning.</summary>
    [CreateAssetMenu(menuName = "Funky Monkey/Move Definition")]
    public class MoveDefinition : ScriptableObject
    {
        [Tooltip("Stable id, written to saves.")] public string id;
        public string displayName;
        [TextArea] public string description;
        public string clip;
        public List<ComboSlot> eligibleSlots = new List<ComboSlot>();

        [Header("Timing (seconds)")]
        public float startup = 0.1f;
        public float active = 0.1f;
        public float recovery = 0.2f;
        [Tooltip("Final part of recovery that the next attack or a jump may cancel.")] public float cancelWindow = 0.1f;
        [Tooltip("After the move ends, how long a press still continues the combo.")] public float comboContinueWindow = 0.5f;

        [Header("Motion (ground only)")]
        [Tooltip("Units travelled during startup and active. Negative springs backwards.")] public float forwardDistance;
        [Tooltip("Seconds that travel takes. Zero spreads it over startup and active.")] public float travelSeconds;
        [Tooltip("Upward speed at the start; zero for none.")] public float leapVelocity;

        [Tooltip("Leaps when he is already off the ground too, a little lower.")] public bool leapsInAir;

        [Tooltip("The travel starts this late.")] public float travelFrom;
        [Tooltip("Goes over whoever is in the way instead of stopping in front of him.")] public bool vaults;
        [Tooltip("From this moment he faces the nearest boss. Zero never turns him.")] public float turnTime;

        [Tooltip("Second half of the travel leads back to where it began, through the boss both ways.")] public bool returns;
        [Tooltip("The way out and back takes travelSeconds, close to the ground; after that he stands. Needs returns and flies.")] public bool darts;
        [Tooltip("Travels in the air too and does not fall while it does.")] public bool flies;
        [Tooltip("From this moment he plunges at diveSpeed until he lands.")] public float diveTime;
        public float diveSpeed;
        [Tooltip("Above zero he floats, and the stick carries him sideways this fast.")] public float drift;
        [Range(0f, 1f), Tooltip("Share of gravity while falling during the move; below 1 he floats.")] public float fallGravity = 1f;

        [Header("Special")]
        [Tooltip("Hits miss between these two moments.")] public float evadeFrom;
        public float evadeTo;
        [Tooltip("Other moves it may turn into. It never plays the same one twice in a row.")] public List<string> routines = new List<string>();

        [Tooltip("In time order, not overlapping.")] public List<HitWindow> hits = new List<HitWindow>();

        public float Duration => startup + active + recovery;
        public float CancelTime => Duration - Mathf.Clamp(cancelWindow, 0f, recovery);

        public bool IsEligible(ComboSlot slot) => eligibleSlots.Contains(slot);

        public bool Validate(out string error)
        {
            error = null;
            if (string.IsNullOrEmpty(id)) error = "Move has no id";
            else if (eligibleSlots.Count == 0) error = id + " fits no combo slot";
            else if (hits.Count == 0) error = id + " has no hit window";
            else
            {
                float earliest = startup;
                foreach (HitWindow hit in hits)
                {
                    if (hit.madeAt > hit.time) error = id + " settles the place of a blow after it strikes";
                    if (hit.time < earliest - 0.001f || hit.time + hit.duration > startup + active + 0.001f)
                        error = id + " has a hit window that is out of order or outside its active time";
                    earliest = hit.time + hit.duration;
                }
            }
            return error == null;
        }
    }
}
