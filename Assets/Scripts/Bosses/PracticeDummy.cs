using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The straw dummy in the Shrine. It takes everything a boss takes, loses its balance like one, and never strikes back or falls.
    /// While Funky stands on its mat his Remix Meter and his off-hand are always ready. Nothing that happens there counts.
    /// </summary>
    [DisallowMultipleComponent]
    public class PracticeDummy : BossController, IFoe
    {
        public const string Id = "practice_dummy";

        [Header("The mat (provisional)")]
        [Tooltip("So far from the dummy to both sides Funky is practicing.")] public float matReach = 5.6f;
        [Tooltip("He has to go this much further before practice is over, so a long leap does not end it.")] public float matGrace = 1.2f;

        private PlayerController funky;
        private bool wasDazed;

        /// <summary>Funky is on the mat.</summary>
        public bool InUse => funky != null && funky.Practicing;
        public override bool CanBeRemixed => base.CanBeRemixed && InUse;
        public override bool CanBeReached => base.CanBeReached && InUse;
        bool IFoe.IsPractice => true;
        protected override bool CanAct => false;       // it hangs there
        protected override float HealthFloor => 1f;

        /// <summary>Tuning. The balance is that of an average boss, so a loadout staggers it as it would stagger them.</summary>
        public static void Fill(BossDefinition d)
        {
            d.id = Id;
            d.displayName = "Practice Dummy";
            d.maxHealth = 100000f;   // far more than one blow; it is full again a moment later
            d.actThresholds.Clear();
            d.attacks.Clear();
            d.staggerMax = 118f;
            d.staggerSeconds = 2.4f;
            d.staggerDecayPerSecond = 3.75f;
            d.bodySize = new Vector2(1.2f, 2.6f);
            d.moveSpeed = 0f;
            d.contact.enabled = false;
        }

        private void Start()
        {
            StartFight();
            Play("idle");
        }

        // The scene is going away: nobody needs his flasks back.
        private void OnDisable() { if (funky != null) funky.Practicing = false; }

        protected override void OnTick(float dt)
        {
            Renew();
            Watch();
            if (animator != null && !IsStaggered && animator.Finished) animator.Play("idle");
        }

        /// <summary>Looks whether Funky is on the mat.</summary>
        private void Watch()
        {
            if (funky == null && (target == null || !target.TryGetComponent(out funky))) return;
            float away = Mathf.Abs(funky.transform.position.x - transform.position.x);
            if (!funky.Practicing && away <= matReach) { funky.Practicing = true; AudioDirector.Play("sfx.dummy.mat"); }
            else if (funky.Practicing && away > matReach + matGrace) Leave();
        }

        private void Leave()
        {
            if (funky == null || !funky.Practicing) return;
            funky.Practicing = false;
            // Whatever practice cost or gave him stays on the mat.
            if (funky.Vitals != null) funky.Vitals.RefillForEncounter();
        }

        protected override void OnStruck(in DamageInfo hit)
        {
            AudioDirector.Play("sfx.dummy.thud");
            if (IsStaggered || animator == null) return;
            if (animator.Current == "spin" && !animator.Finished) return;
            if (hit.Direction.x != 0f) Face(hit.Direction.x > 0f ? -1 : 1);   // it looks at him, so it swings away from the blow
            bool heavy = hit.Heavy || hit.Critical || hit.Remix;
            if (heavy) AudioDirector.Play("sfx.dummy.creak");
            base.Play(heavy ? "spin" : "hit");
        }

        protected override void Play(string clip, float duration = 0f)
        {
            if (clip == "stagger") wasDazed = true;
            else if (clip == "idle" && wasDazed)
            {
                wasDazed = false;
                clip = "recover";
                AudioDirector.Play("sfx.dummy.creak");
            }
            base.Play(clip, duration);
        }
    }
}
