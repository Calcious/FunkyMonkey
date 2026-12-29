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

        [Header("Earning a flask back (provisional)")]
        [Tooltip("With no flasks left, hits on the boss earn one back. This many times per fight.")] public int maxEarnedFlasks = 1;
        [Tooltip("Damage Funky must deal to earn it.")] public float flaskEarnDamage = 240f;

        [Header("Guard (provisional)")]
        [Tooltip("Seconds without further damage after a guarded hit.")] public float guardInvulnerability = 0.25f;

        private const float RegenerationStep = 1f; // seconds; small enough to feel steady, large enough to see

        private float baseMaxHealth;
        private RelicEffects relics;
        private float untilRegeneration = RegenerationStep;
        private float invulnerableLeft;
        private float earned;
        private int flasksEarned;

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
        /// <summary>Set by the controller while a Move Tech guards: the share of a hit that still hurts.</summary>
        public float DamageTaken { get; set; } = 1f;
        /// <summary>Percent less damage from the boss himself, and from fire, traps and projectiles. Set from the combo.</summary>
        public int BossReduction { get; set; }
        public int StageReduction { get; set; }
        public bool CanEarnFlask => IsAlive && Flasks == 0 && flasksEarned < maxEarnedFlasks + relics.ExtraRefills;
        /// <summary>Share of full health one flask gives, with relics.</summary>
        public float FlaskHeal => relics.FlaskHeal > 0f ? relics.FlaskHeal : flaskHealFraction;
        /// <summary>Added to damage taken for what Funky is doing at that moment. Set by the controller.</summary>
        public System.Func<float> ExtraDamageTaken;
        /// <summary>Asked before a blow lands. True means it was stopped. Set by the controller.</summary>
        public System.Func<DamageInfo, bool> TryParry;
        /// <summary>No damage for this long, counted from now.</summary>
        public void GrantSafety(float seconds) => invulnerableLeft = Mathf.Max(invulnerableLeft, seconds);
        /// <summary>Set by the controller while the encounter has taken control away, so an unavoidable hit cannot land.</summary>
        public bool IsProtected { get; set; }
        public bool CanDrink => IsAlive && Flasks > 0 && Health < maxHealth;

        private void Awake()
        {
            baseMaxHealth = maxHealth;
            Fill();
        }

        private void Start() => Notify();

        private void FixedUpdate()
        {
            if (invulnerableLeft > 0f) invulnerableLeft -= Time.fixedDeltaTime;
            Regenerate(Time.fixedDeltaTime);
        }

        /// <summary>Global effects of the equipped relics. Full health may shrink; a wound never heals by swapping.</summary>
        public void ApplyRelics(in RelicEffects effects)
        {
            relics = effects;
            if (baseMaxHealth <= 0f) baseMaxHealth = maxHealth;
            maxHealth = Mathf.Max(1f, baseMaxHealth * (1f + effects.MaxHealth));
            Health = Mathf.Min(Health, maxHealth);
            Notify();
        }

        private void Regenerate(float dt)
        {
            if (relics.Regeneration <= 0f || !IsAlive || IsProtected || Health >= maxHealth) { untilRegeneration = RegenerationStep; return; }
            untilRegeneration -= dt;
            if (untilRegeneration > 0f) return;
            untilRegeneration += RegenerationStep;
            Health = Mathf.Min(maxHealth, Health + maxHealth * relics.Regeneration * RegenerationStep);
            GameEvents.PlayerHealthChanged?.Invoke(Health, maxHealth);
            GameEvents.PlayerRegenerated?.Invoke(gameObject);
        }

        public HitOutcome ReceiveHit(in DamageInfo hit)
        {
            if (!IsAlive || IsProtected || hit.Team == Team.Player) return HitOutcome.Ignored;
            if (TryParry != null && TryParry(hit)) return HitOutcome.Parried;
            if (IsEvading) return HitOutcome.Evaded;
            if (IsInvulnerable) return HitOutcome.Ignored;

            bool guarded = DamageTaken < 1f;
            float share = 1f - (hit.FromStage ? StageReduction : BossReduction) * 0.01f;
            share *= Mathf.Max(0f, 1f + relics.DamageTaken + (ExtraDamageTaken != null ? ExtraDamageTaken() : 0f));
            Health = Mathf.Max(0f, Health - Mathf.Max(0f, hit.Amount * DamageTaken * share));
            IsAlive = Health > 0f;
            GameEvents.PlayerHealthChanged?.Invoke(Health, maxHealth);
            if (!IsAlive)
            {
                Died?.Invoke();
                GameEvents.PlayerDied?.Invoke();
                return HitOutcome.Killed;
            }
            if (guarded)
            {
                invulnerableLeft = guardInvulnerability;
                return HitOutcome.Guarded;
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
            Health = Mathf.Min(maxHealth, Health + maxHealth * FlaskHeal);
            Notify();
            return true;
        }

        /// <summary>Called for each hit on the boss. Only counts while the flasks are gone and one can still be earned.</summary>
        public void EarnFlask(float damage)
        {
            if (!CanEarnFlask || damage <= 0f) return;
            earned += damage;
            if (earned >= flaskEarnDamage)
            {
                earned = 0f;
                flasksEarned++;
                Flasks++;
            }
            Notify();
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
            earned = 0f;
            flasksEarned = 0;
            DamageTaken = 1f;
        }

        private void Notify()
        {
            GameEvents.PlayerHealthChanged?.Invoke(Health, maxHealth);
            GameEvents.FlasksChanged?.Invoke(Flasks, maxFlasks);
            GameEvents.FlaskCharge?.Invoke(CanEarnFlask ? earned / flaskEarnDamage : 0f, CanEarnFlask);
        }
    }
}
