using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Funky's health and flasks. Decides the result of every hit he receives.</summary>
    [DisallowMultipleComponent]
    public class PlayerVitals : MonoBehaviour, IDamageable
    {
        [Header("Health (provisional)")]
        public float maxHealth = 100f;
        [Tooltip("Seconds without further damage after being hit.")] public float hitInvulnerability = 0.8f;

        [Header("Funky Flasks (provisional)")]
        public int maxFlasks = 3;
        [Range(0f, 1f)] public float flaskHealFraction = 0.75f;
        [Tooltip("Seconds to drink. The flask is only spent when the drink finishes.")] public float drinkTime = 0.7f;

        private float invulnerableLeft;

        public event Action<DamageInfo> Damaged;
        public event Action Died;
        public event Action Refilled;

        public Team Team => Team.Player;
        public float Health { get; private set; }
        public int Flasks { get; private set; }
        public bool IsAlive { get; private set; }
        public bool IsInvulnerable => invulnerableLeft > 0f;
        /// <summary>Set by the controller while a Move Tech avoids hits.</summary>
        public bool IsEvading { get; set; }
        /// <summary>Set by the controller while the encounter has taken control away, so an unavoidable hit cannot land.</summary>
        public bool IsProtected { get; set; }
        public bool CanDrink => IsAlive && Flasks > 0 && Health < maxHealth;

        private void Awake() => Fill();

        private void Start() => Notify();

        private void FixedUpdate()
        {
            if (invulnerableLeft > 0f) invulnerableLeft -= Time.fixedDeltaTime;
        }

        public HitOutcome ReceiveHit(in DamageInfo hit)
        {
            if (!IsAlive || IsProtected || hit.Team == Team.Player) return HitOutcome.Ignored;
            if (IsEvading) return HitOutcome.Evaded;
            if (IsInvulnerable) return HitOutcome.Ignored;

            Health = Mathf.Max(0f, Health - Mathf.Max(0f, hit.Amount));
            IsAlive = Health > 0f;
            GameEvents.PlayerHealthChanged?.Invoke(Health, maxHealth);
            if (!IsAlive)
            {
                Died?.Invoke();
                GameEvents.PlayerDied?.Invoke();
                return HitOutcome.Killed;
            }

            invulnerableLeft = hitInvulnerability;
            Damaged?.Invoke(hit);
            return HitOutcome.Hit;
        }

        /// <summary>Spends one flask and heals. Called when the drink finishes.</summary>
        public bool FinishDrink()
        {
            if (!CanDrink) return false;
            Flasks--;
            Health = Mathf.Min(maxHealth, Health + maxHealth * flaskHealFraction);
            Notify();
            return true;
        }

        /// <summary>Full health and flasks at the start of an encounter. Also revives.</summary>
        public void RefillForEncounter()
        {
            Fill();
            Notify();
            Refilled?.Invoke();
        }

        private void Fill()
        {
            Health = maxHealth;
            Flasks = maxFlasks;
            IsAlive = true;
            invulnerableLeft = 0f;
        }

        private void Notify()
        {
            GameEvents.PlayerHealthChanged?.Invoke(Health, maxHealth);
            GameEvents.FlasksChanged?.Invoke(Flasks, maxFlasks);
        }
    }
}
