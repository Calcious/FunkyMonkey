using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// A copy of Electro Pop Flamingo made of light. It dances what she tells it and has no health: one cut breaks it.
    /// It is no foe of its own, blocks nobody, and she moves its clock, so it stops when she does.
    /// </summary>
    public class PopHologram : MonoBehaviour, IDamageable
    {
        private const float StepOut = 0.3f, Shatter = 0.35f;

        public bool IsThere { get; private set; }
        /// <summary>Not while it still steps out of her: a cut meant for her would break both at once.</summary>
        public bool CanBeCut => IsThere && box.enabled;
        public int Facing { get; private set; } = 1;
        public Vector2 Feet => transform.position;
        public Vector2 Middle => Feet + new Vector2(0f, 1.3f);
        /// <summary>Middle of its kick.</summary>
        public Vector2 Kick => Feet + new Vector2(Facing * 1.3f, 1f);
        /// <summary>One star goes first, three stars go last.</summary>
        public int Turn { get; private set; }

        private ElectroPopFlamingoBoss star;
        private SpriteRenderer picture;
        private SpriteAnimator animator;
        private BoxCollider2D box;
        private StarCount count;
        public StarCount Count => count;
        private Vector2 from, to;
        private float time, seconds, height, breaking;
        private bool stepping, kicks;

        Team IDamageable.Team => Team.Boss;
        bool IDamageable.IsAlive => CanBeCut;
        HitOutcome IDamageable.ReceiveHit(in DamageInfo hit)
        {
            if (hit.Team == Team.Player && CanBeCut) Break();
            return HitOutcome.Ignored;   // light does not bleed
        }

        public static PopHologram Create(ElectroPopFlamingoBoss owner, SpriteAnimSet anims, Sprite countStar, Sprite countWaits)
        {
            var go = new GameObject("Hologram") { layer = BossHits.BossLayer };
            var copy = go.AddComponent<PopHologram>();
            copy.star = owner;
            copy.picture = go.AddComponent<SpriteRenderer>();
            copy.picture.sortingOrder = 9;
            copy.animator = go.AddComponent<SpriteAnimator>();
            copy.animator.set = anims;
            copy.box = go.AddComponent<BoxCollider2D>();
            copy.box.isTrigger = true;
            copy.box.size = owner.definition != null ? owner.definition.bodySize : new Vector2(1.2f, 2.5f);
            copy.box.offset = new Vector2(0f, copy.box.size.y * 0.5f);
            copy.count = StarCount.Over(go.transform, countStar, countWaits);
            go.SetActive(false);
            return copy;
        }

        public void Appear(Vector2 start, Vector2 place, int facing, int turn)
        {
            IsThere = true;
            Turn = turn;
            breaking = 0f;
            kicks = false;
            box.enabled = false;   // until it stands on its spot
            transform.position = start;
            gameObject.SetActive(true);
            Face(facing);
            Move(place, StepOut, 0.4f);
            animator.Play("step", StepOut, true);
            count.Show(turn);
        }

        /// <summary>Its turn: along a curve to this spot, and there it kicks.</summary>
        public void StepTo(Vector2 spot, float duration, float curve)
        {
            Move(spot, duration, curve);
            kicks = true;
            animator.Play("step", duration, true);
        }

        private void Move(Vector2 place, float duration, float curve)
        {
            from = transform.position;
            to = place;
            seconds = Mathf.Max(0.01f, duration);
            height = curve;
            time = 0f;
            stepping = true;
        }

        internal void Tick(float dt)
        {
            if (!IsThere || !stepping) return;
            time += dt;
            float t = Mathf.Clamp01(time / seconds);
            transform.position = Vector2.Lerp(from, to, t) + new Vector2(0f, 4f * height * t * (1f - t));
            if (t < 1f) return;
            stepping = false;
            box.enabled = true;
            if (star.TargetX != transform.position.x) Face(star.TargetX > transform.position.x ? 1 : -1);
            if (kicks) animator.Play("attack_" + ElectroPopFlamingoBoss.SpotlightStep, 0.6f, true);
            else animator.Play("telegraph_" + ElectroPopFlamingoBoss.SpotlightStep, 0f, true);
        }

        private void Face(int side)
        {
            Facing = side;
            picture.flipX = side < 0;
        }

        public void Break()
        {
            if (!IsThere) return;
            Leave();
            star.CopyBroken(this);
        }

        /// <summary>The number is over. It goes without a sound.</summary>
        public void Vanish()
        {
            if (IsThere) Leave();
        }

        private void Leave()
        {
            IsThere = stepping = false;
            box.enabled = false;
            count.Show(0);
            breaking = Shatter;
            animator.Play("break", Shatter, true);
        }

        /// <summary>Its last moment runs on its own: she may be beaten or on her way to the next act.</summary>
        private void Update() => Fade(Time.deltaTime);

        public void Fade(float dt)
        {
            if (!IsThere && breaking > 0f && (breaking -= dt) <= 0f) gameObject.SetActive(false);
        }
    }

    /// <summary>One, two or three little stars over somebody's head: who goes when.</summary>
    public class StarCount : MonoBehaviour
    {
        private const float Gap = 0.75f, Height = 3.3f, Bounce = 0.22f;
        private readonly SpriteRenderer[] stars = new SpriteRenderer[3];

        private Sprite lit, waits;
        private bool next;
        private float time;

        public int Shown { get; private set; }
        public bool IsNext => next;

        public static StarCount Over(Transform who, Sprite star, Sprite waiting)
        {
            var count = new GameObject("Star Count").AddComponent<StarCount>();
            count.lit = star;
            count.waits = waiting != null ? waiting : star;
            count.transform.SetParent(who, false);
            count.transform.localPosition = new Vector3(0f, Height, 0f);
            for (int i = 0; i < 3; i++)
            {
                var r = new GameObject("Star " + (i + 1)).AddComponent<SpriteRenderer>();
                r.transform.SetParent(count.transform, false);
                r.sprite = star != null ? star : PlaceholderSprite.Square;
                if (star == null) { r.color = Palette.Gold; r.transform.localScale = Vector3.one * 0.35f; }
                r.sortingOrder = 22;
                count.stars[i] = r;
            }
            count.Show(0);
            return count;
        }

        /// <summary>His turn is next, or over, or neither.</summary>
        public void Call(bool isNext, bool isOver)
        {
            next = isNext;
            time = 0f;
            if (isOver) { Show(0); return; }
            if (lit == null) return;
            foreach (SpriteRenderer star in stars) star.sprite = isNext ? lit : waits;
        }

        private void Update()
        {
            if (Shown == 0) return;
            time += Time.deltaTime;
            transform.localPosition = new Vector3(0f, Height + (next ? Bounce * Mathf.Abs(Mathf.Sin(time * 9f)) : 0f), 0f);
        }

        public void Show(int number)
        {
            Shown = number;
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].enabled = i < number;
                stars[i].transform.localPosition = new Vector3((i - (number - 1) * 0.5f) * Gap, 0f, 0f);
            }
        }
    }
}
