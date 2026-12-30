using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Funky's partner in the tutorial: the practice dummy on a rail, with a foam mallet. It takes everything the one in the
    /// Shrine takes. When a track asks for it, it also rolls after Funky and swings, always in the same slow, clear way.
    /// </summary>
    public class TutorialDummy : PracticeDummy, IFoe
    {
        public new const string Id = "tutorial_dummy";
        public const string Mallet = "mallet";
        public const float Reach = 2.6f;

        [Header("The mallet (provisional)")]
        [Tooltip("It winds up when Funky is this close.")] public float swingRange = 3f;
        public float secondsBetween = 1.5f;
        public float rollSpeed = 2.4f;
        [Tooltip("It never rolls further to either side than this.")] public float leftEnd = 9f, rightEnd = 24f;

        /// <summary>It hits back.</summary>
        public bool Swings { get; set; }
        /// <summary>Hits on it count like hits on a boss, so they refill a flask.</summary>
        public bool CountsAsBoss { get; set; }
        /// <summary>It stands in the room. Otherwise it waits under the floor.</summary>
        public bool Present { get; private set; }
        /// <summary>It is all the way down.</summary>
        public bool Hidden => risen <= 0f;

        private float waiting, risen;
        private const float Depth = 4.2f, RiseSeconds = 0.45f;
        private int order;
        private Vector2? initialPlace;

        public override bool CanBeRemixed => IsFighting && Present;
        public override bool CanBeReached => IsFighting && Present;
        bool IFoe.IsPractice => !CountsAsBoss;

        public static new void Fill(BossDefinition d)
        {
            PracticeDummy.Fill(d);
            d.id = Id;
            d.displayName = "Dummy";
            d.staggerMax = 0f;            // each track decides whether it has a balance to lose
            d.staggerSeconds = 5f;        // long enough to understand what happened and still use it
            d.idleSeconds = 0.2f;
            d.attacks.Add(new BossAttackDefinition
            {
                id = Mallet, telegraph = 1.1f, active = 0.42f, recovery = 0.7f, cooldown = 0f, weight = 0f, damage = 6f, knockback = 7f, heavy = true,
                windows = { new BossHitWindow { start = 0f, end = 0.12f, offset = new Vector2(Reach * 0.5f, 1f), size = new Vector2(Reach, 2f) } }
            });
        }

        /// <summary>Back to a harmless piece of straw.</summary>
        public void Calm(float balance = 0f)
        {
            Swings = CountsAsBoss = false;
            definition.staggerMax = balance;
            waiting = 0.6f;
        }

        /// <summary>It comes up through the floor, or goes back down.</summary>
        public void Show(bool up)
        {
            if (up && Hidden && initialPlace.HasValue) Position = initialPlace.Value;   // every track finds it in the same spot
            Present = up;
            GetComponent<Collider2D>().enabled = up;
            waiting = 1f;
        }

        private void Awake()
        {
            if (Application.isPlaying) definition = Instantiate(definition);   // tracks change its balance; the asset stays as it is
            Initialize();
            initialPlace = transform.position;
            order = spriteRenderer != null ? spriteRenderer.sortingOrder : 10;
            if (Application.isPlaying) Show(false);
        }

        private void Update()
        {
            if (spriteRenderer == null) return;
            float goal = Present ? 1f : 0f;
            if (Mathf.Approximately(risen, goal) && risen > 0f) return;
            risen = Mathf.MoveTowards(risen, goal, Time.deltaTime / RiseSeconds);
            if (Present && risen >= 1f) AudioDirector.Play(AudioRoutes.Tutorial("settle"));
            spriteRenderer.enabled = risen > 0f;
            spriteRenderer.sortingOrder = risen < 1f ? -6 : order;   // behind the floor until it stands on it
            spriteRenderer.transform.localPosition = new Vector3(0f, -Depth * (1f - Mathf.SmoothStep(0f, 1f, risen)), 0f);
        }

        // Not the one of the Shrine: there is no mat here, and an animation of its own must play to the end.
        protected override void OnTick(float dt)
        {
            Renew();
            if (State != BossState.Idle || animator == null) return;
            if (animator.Finished) Play("idle");
            if (!Swings || !Present || target == null) return;
            waiting -= dt;
            if (TargetIsDown) { waiting = secondsBetween; return; }
            bool far = DistanceToTarget > swingRange;
            bool rolling = far && Roll(dt);
            if (rolling && animator.Current != "walk") Play("walk");
            else if (!rolling && animator.Current == "walk") Play("idle");
            if (far || waiting > 0f) return;
            waiting = secondsBetween;
            BeginTelegraph(definition.FindAttack(Mallet));
        }

        private bool Roll(float dt)
        {
            FaceTarget();
            float before = Position.x, x = Mathf.Clamp(before + Facing * rollSpeed * dt, leftEnd, rightEnd);
            Position = new Vector2(x, Position.y);
            return !Mathf.Approximately(x, before);
        }

        /// <summary>Gives up whatever it was doing, for a fresh start.</summary>
        public void Relax()
        {
            if (!IsFighting) return;
            waiting = 1f;
            EnterIdle(definition.idleSeconds);
        }

        protected override void OnStruck(in DamageInfo hit)
        {
            if (State == BossState.Idle) base.OnStruck(hit);
        }
    }
}
