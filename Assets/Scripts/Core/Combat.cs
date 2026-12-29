using UnityEngine;

namespace FunkyMonkey
{
    public enum Team { Player, Boss }
    public enum HitOutcome { Ignored, Hit, Guarded, Evaded, Killed, Parried }

    public struct DamageInfo
    {
        public string AttackId;
        public Team Team;
        public float Amount;
        public float Stagger;
        public float StaggerTimes; // what already multiplied Stagger, for anything this blow sets off; zero means one
        public Vector2 Point;      // world position of contact, used by effects
        public Vector2 Direction;  // normalized, away from the attacker
        public float Knockback;
        public float Hitstop;      // seconds, unscaled
        public bool Heavy;
        public bool Critical;      // a lucky move: Amount is already doubled
        public bool Charged;       // strengthened by a Move Tech, such as Iron Guard
        public bool Airborne;      // struck by Funky while off the ground
        public bool Echo;          // the repeat of an attack, not the attack itself
        public bool OnStaggered;   // the target was already dazed
        public bool FromStage;     // fire, traps and everything thrown, rather than the boss himself
        public bool Remix;         // a Remix Attack: nothing swallows it
        public bool Thrown;        // from the off-hand, not from the sword
        public bool Floors;        // staggers Funky at once if it lands
        public GameObject Source;
    }

    /// <summary>Anything that can be struck. Receivers ignore hits from their own team.</summary>
    public interface IDamageable
    {
        Team Team { get; }
        bool IsAlive { get; }
        HitOutcome ReceiveHit(in DamageInfo hit);
    }

    /// <summary>Can be made to run slower for a moment.</summary>
    public interface ISlowable
    {
        /// <param name="share">Share of the usual running speed.</param>
        void Slow(float share, float seconds);
    }

    /// <summary>Can be thrown into the air, for example by a bass pad.</summary>
    public interface ILaunchable
    {
        /// <returns>False when he cannot be thrown right now.</returns>
        bool Launch(float speed);
        bool IsStanding { get; }
    }

    /// <summary>Can lose his balance for a while.</summary>
    public interface IStaggerable
    {
        bool IsStaggered { get; }
        /// <summary>Knocks him off balance without hurting him.</summary>
        void Unbalance(float amount);
    }

    /// <summary>Can take damage over time.</summary>
    public interface IPoisonable
    {
        /// <param name="total">Damage dealt in all, spread evenly over the seconds. Doses add up.</param>
        void Poison(float total, float seconds);
    }

    /// <summary>Encounter code uses this to take or return control without knowing how a fighter works.</summary>
    public interface IControllable
    {
        void SetControlEnabled(bool enabled);
    }
}
