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
        [Tooltip("Hits on the boss refill flasks up to this many, as often as needed.")] public int earnedUpTo = 1;
        [Tooltip("Damage Funky must deal to earn it.")] public float flaskEarnDamage = 240f;

        [Header("Guard (provisional)")]
        [Tooltip("Seconds without further damage after a guarded hit.")] public float guardInvulnerability = 0.25f;

        [Header("Balance (provisional)")]
        [Tooltip("Blows add to it. When it is full he is staggered.")] public float balanceMax = 100f;
        public float balanceRecovery = 12f;
        [Tooltip("Seconds after a blow before it starts to recover.")] public float balanceRest = 1.5f;
        public float staggerSeconds = 1.4f;
        [Tooltip("Seconds without damage from the blow that staggered him. Shorter than the stagger itself.")] public float staggerSafety = 0.9f;
        [Tooltip("Seconds after a stagger during which nothing builds up. The same rule holds for bosses.")] public float staggerImmunity = 5f;
        [Tooltip("What fire, traps and thrown things count, compared with a blow.")] public float stageStagger = 0.5f;

        private float balance, sinceBlow, immuneLeft, balanceShown;

        private const float LossesKept = 30f;
        private readonly System.Collections.Generic.List<(float at, float amount)> losses = new System.Collections.Generic.List<(float, float)>();
        private float clock;

        private const float RegenerationStep = 1f; // seconds; small enough to feel steady, large enough to see

        private float baseMaxHealth;
        private RelicEffects relics;
        private float untilRegeneration = RegenerationStep;
        private float invulnerableLeft;
        private float earned;

        public event Action<DamageInfo> Damaged;
        /// <summary>He leaned or dodged and a blow went past.</summary>
        public event Action<DamageInfo> Evaded;
        /// <summary>The last blow took his balance: how long he is staggered. Raised after Damaged.</summary>
        public event Action<float> Staggered;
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
        /// <summary>From katana and outfit, as shares of one: flasks heal this much more, blows shake his balance this much less, and this much of what a boss really loses comes back.</summary>
        public float FlaskBonus { get; set; }
        public float Poise { get; set; }
        public float Lifesteal { get; set; }
        /// <summary>Hits always refill the last flask. A relic raises how many they refill.</summary>
        public bool CanEarnFlask => IsAlive && Flasks < Mathf.Min(maxFlasks, earnedUpTo + relics.ExtraRefills);
        /// <summary>Share of full health one flask gives, with relics and outfit.</summary>
        public float FlaskHeal => (relics.FlaskHeal > 0f ? relics.FlaskHeal : flaskHealFraction) * (1f + FlaskBonus);
        /// <summary>Added to damage taken for what Funky is doing at that moment. Set by the controller.</summary>
        public System.Func<float> ExtraDamageTaken;
        /// <summary>Asked before a blow lands. True means it was stopped. Set by the controller.</summary>
        public System.Func<DamageInfo, bool> TryParry;
        /// <summary>Asked after that. True means he is no longer there, and the blow counts as evaded.</summary>
        public System.Func<DamageInfo, bool> TrySlip;
        /// <summary>No damage for this long, counted from now.</summary>
        public void GrantSafety(float seconds) => invulnerableLeft = Mathf.Max(invulnerableLeft, seconds);
        /// <summary>Set by the controller while the encounter has taken control away, so an unavoidable hit cannot land.</summary>
        public bool IsProtected { get; set; }
        /// <summary>No blow takes him below this. 0 in every fight; the tutorial never lets him fall.</summary>
        public float LeastHealth { get; set; }
        /// <summary>0 is steady, 1 is staggered.</summary>
        public float BalanceLost => balanceMax <= 0f ? 0f : Mathf.Clamp01(balance / balanceMax);
        public bool CanDrink => IsAlive && Flasks > 0 && Health < maxHealth;

        private void Awake()
        {
            baseMaxHealth = maxHealth;
            Fill();
        }

        private void Start() => Notify();

        private void FixedUpdate()
        {
            clock += Time.fixedDeltaTime;
            if (losses.Count > 0 && losses[0].at < clock - LossesKept) losses.RemoveAt(0);
            if (invulnerableLeft > 0f) invulnerableLeft -= Time.fixedDeltaTime;
            Regenerate(Time.fixedDeltaTime);
            TickSiphon(Time.fixedDeltaTime);
            if (immuneLeft > 0f) immuneLeft -= Time.fixedDeltaTime;
            sinceBlow += Time.fixedDeltaTime;
            if (balance > 0f && sinceBlow >= balanceRest) balance = Mathf.Max(0f, balance - balanceRecovery * Time.fixedDeltaTime);
            ShowBalance();
        }

        private void ShowBalance()
        {
            if (Mathf.Abs(BalanceLost - balanceShown) < 0.005f && (BalanceLost > 0f || balanceShown <= 0f)) return;
            balanceShown = BalanceLost;
            GameEvents.PlayerBalanceChanged?.Invoke(balanceShown);
        }

        /// <returns>True when he loses his balance.</returns>
        private bool Shake(in DamageInfo hit)
        {
            sinceBlow = 0f;
            if (immuneLeft > 0f || balanceMax <= 0f) return false;
            balance = hit.Floors ? balanceMax : balance + Mathf.Max(0f, hit.Stagger * (hit.FromStage ? stageStagger : 1f) * Mathf.Max(0f, 1f + relics.StaggerTaken - Poise));
            if (balance < balanceMax) { ShowBalance(); return false; }
            balance = 0f;
            ShowBalance();
            return true;
        }

        /// <summary>Pays with health for something he does himself. It never takes the last of it.</summary>
        public void Spend(float amount)
        {
            if (!IsAlive || amount <= 0f || Health <= 1f) return;
            Lose(Mathf.Min(amount, Health - 1f));
            GameEvents.PlayerHealthChanged?.Invoke(Health, maxHealth);
        }

        private void Lose(float amount, Vector2? at = null, DamageKind kind = DamageKind.Taken)
        {
            Health -= amount;
            if (amount <= 0f) return;
            losses.Add((clock, amount));
            GameEvents.DamageShown?.Invoke(gameObject, amount, at ?? Head, kind);
        }

        private const float HeadHeight = 1.6f;
        private Vector2 Head => (Vector2)transform.position + new Vector2(0f, HeadHeight);

        /// <summary>Every way of getting health back ends here.</summary>
        private void Gain(float amount)
        {
            float before = Health;
            Health = Mathf.Min(maxHealth, Health + amount);
            if (Health > before) GameEvents.DamageShown?.Invoke(gameObject, Health - before, Head, DamageKind.Healed);
        }

        // ---------- Siphon ----------

        private const float SiphonStep = 0.5f;   // many small hits become at most two sips a second
        private float siphoned, untilSiphon;

        /// <summary>The boss tells him what he really lost, however it was done.</summary>
        public void Dealt(float lost)
        {
            if (IsAlive && lost > 0f) siphoned += lost * (relics.Siphon + Lifesteal);
        }

        private void TickSiphon(float dt)
        {
            if (untilSiphon > 0f) untilSiphon -= dt;
            if (siphoned <= 0f || untilSiphon > 0f) return;
            float sip = siphoned;
            siphoned = 0f;
            if (!IsAlive || Health >= maxHealth) return;   // full: nothing is kept for later
            untilSiphon = SiphonStep;
            Gain(sip);
            GameEvents.PlayerHealthChanged?.Invoke(Health, maxHealth);
        }

        /// <summary>Health lost in the last seconds, up to 30, whether it has been healed since or not.</summary>
        public float LostLately(float seconds)
        {
            float lost = 0f;
            foreach ((float at, float amount) in losses) if (clock - at <= seconds) lost += amount;
            return lost;
        }

        /// <summary>Gives health back. What was lost before is settled with it and cannot be healed twice.</summary>
        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            losses.Clear();
            Gain(amount);
            GameEvents.PlayerHealthChanged?.Invoke(Health, maxHealth);
        }

        /// <summary>One flask is full again. Not counted as earned by attacking.</summary>
        public bool RefillFlask()
        {
            if (!IsAlive || Flasks >= maxFlasks) return false;
            Flasks++;
            GameEvents.FlaskRefilled?.Invoke();
            Notify();
            return true;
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
            Gain(maxHealth * relics.Regeneration * RegenerationStep);
            GameEvents.PlayerHealthChanged?.Invoke(Health, maxHealth);
            GameEvents.PlayerRegenerated?.Invoke(gameObject);
        }

        public HitOutcome ReceiveHit(in DamageInfo hit)
        {
            if (!IsAlive || IsProtected || hit.Team == Team.Player) return HitOutcome.Ignored;
            if (TryParry != null && TryParry(hit)) return HitOutcome.Parried;
            if (IsEvading || TrySlip != null && TrySlip(hit))
            {
                Evaded?.Invoke(hit);
                return HitOutcome.Evaded;
            }
            if (IsInvulnerable) return HitOutcome.Ignored;

            bool guarded = DamageTaken < 1f;
            float share = 1f - (hit.FromStage ? StageReduction : BossReduction) * 0.01f;
            share *= Mathf.Max(0f, 1f + relics.DamageTaken + (ExtraDamageTaken != null ? ExtraDamageTaken() : 0f));
            Lose(Mathf.Clamp(hit.Amount * DamageTaken * share, 0f, Mathf.Max(0f, Health - LeastHealth)), hit.Point == Vector2.zero ? Head : hit.Point, guarded ? DamageKind.Blocked : DamageKind.Taken);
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
            bool floored = Shake(hit);
            Damaged?.Invoke(hit);
            if (!floored) return HitOutcome.Hit;
            float seconds = staggerSeconds * (1f + relics.StaggeredLonger);
            immuneLeft = seconds + staggerImmunity;
            invulnerableLeft = Mathf.Max(invulnerableLeft, staggerSafety);
            Staggered?.Invoke(seconds);
            return HitOutcome.Hit;
        }

        /// <summary>Spends one flask and heals. Called when the drink finishes.</summary>
        public bool FinishDrink()
        {
            if (!CanDrink) return false;
            Flasks--;
            Gain(maxHealth * FlaskHeal);
            Notify();
            return true;
        }

        /// <summary>Somebody snatches a full flask. It is not drunk, so nothing heals.</summary>
        public bool LoseFlask(Vector2 thief)
        {
            if (!IsAlive || Flasks <= 0) return false;
            GameEvents.FlaskTaken?.Invoke(thief, false);
            Flasks--;
            Notify();
            return true;
        }

        /// <summary>The stolen flask comes back.</summary>
        public void ReturnFlask(Vector2 thief)
        {
            if (!IsAlive) return;
            GameEvents.FlaskTaken?.Invoke(thief, true);
            Flasks = Mathf.Min(maxFlasks, Flasks + 1);   // a relic may have filled the gap meanwhile
            Notify();
        }

        /// <summary>Called for each hit on the boss. Only counts while a flask can be earned.</summary>
        public void EarnFlask(float damage)
        {
            if (!CanEarnFlask || damage <= 0f) return;
            earned += damage;
            if (earned >= flaskEarnDamage)
            {
                earned = 0f;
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
            losses.Clear();
            invulnerableLeft = 0f;
            balance = immuneLeft = 0f;
            siphoned = untilSiphon = 0f;
            earned = 0f;
            DamageTaken = 1f;
        }

        private void Notify()
        {
            GameEvents.PlayerHealthChanged?.Invoke(Health, maxHealth);
            GameEvents.FlasksChanged?.Invoke(Flasks, maxFlasks);
            ShowBalance();
            GameEvents.FlaskCharge?.Invoke(CanEarnFlask ? earned / flaskEarnDamage : 0f, CanEarnFlask);
        }
    }
}
