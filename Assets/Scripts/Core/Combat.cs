using UnityEngine;

namespace FunkyMonkey
{
    public enum Team { Player, Boss }
    public enum HitOutcome { Ignored, Hit, Guarded, Evaded, Killed }

    public struct DamageInfo
    {
        public string AttackId;
        public Team Team;
        public float Amount;
        public float Stagger;
        public Vector2 Point;      // world position of contact, used by effects
        public Vector2 Direction;  // normalized, away from the attacker
        public float Knockback;
        public float Hitstop;      // seconds, unscaled
        public bool Heavy;
        public bool Critical;      // a lucky move: Amount is already doubled
        public bool FromStage;     // fire, traps and everything thrown, rather than the boss himself
        public GameObject Source;
    }

    /// <summary>Anything that can be struck. Receivers ignore hits from their own team.</summary>
    public interface IDamageable
    {
        Team Team { get; }
        bool IsAlive { get; }
        HitOutcome ReceiveHit(in DamageInfo hit);
    }

    /// <summary>Encounter code uses this to take or return control without knowing how a fighter works.</summary>
    public interface IControllable
    {
        void SetControlEnabled(bool enabled);
    }
}
