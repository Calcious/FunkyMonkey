using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Graffiti that wakes up with Funky's combo and flares when he answers the boss or knocks him off balance.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class LivingWall : MonoBehaviour
    {
        [Tooltip("Never darker than this.")] [Range(0f, 1f)] public float rest = 0.06f;
        [Tooltip("What each landed hit adds. It fades again when Funky stops.")] [Range(0f, 1f)] public float perHit = 0.07f;
        [Range(0f, 1f)] public float mostFromHits = 0.7f;
        public float fadePerSecond = 0.16f, easeSeconds = 0.12f;

        private SpriteRenderer picture;
        private float glow, shown, speed;

        /// <summary>0 is dark, 1 fully lit.</summary>
        public float Glow => shown;

        private void Awake() => picture = GetComponent<SpriteRenderer>();

        private void OnEnable()
        {
            glow = shown = rest;
            speed = 0f;
            Paint();
            GameEvents.HitResolved += OnHit;
            GameEvents.WordAnswered += OnAnswered;
            GameEvents.BossStaggered += OnStaggered;
        }

        private void OnDisable()
        {
            GameEvents.HitResolved -= OnHit;
            GameEvents.WordAnswered -= OnAnswered;
            GameEvents.BossStaggered -= OnStaggered;
        }

        private void OnHit(DamageInfo hit, HitOutcome outcome, GameObject target)
        {
            if (outcome == HitOutcome.Parried) { glow = Mathf.Max(glow, 0.85f); return; }
            if (outcome != HitOutcome.Hit && outcome != HitOutcome.Killed) return;
            if (hit.Team == Team.Player) glow = Mathf.Max(glow, Mathf.Min(mostFromHits, glow + perHit));
            else glow = Mathf.Min(glow, rest + 0.1f);   // the wall goes quiet when he is hit
        }

        private void OnAnswered(Vector2 at) => glow = 1f;
        private void OnStaggered(GameObject boss) => glow = 1f;

        private void Update()
        {
            glow = Mathf.MoveTowards(glow, rest, fadePerSecond * Time.deltaTime);
            shown = Mathf.SmoothDamp(shown, glow, ref speed, easeSeconds);
            Paint();
        }

        private void Paint() => picture.color = new Color(1f, 1f, 1f, shown);
    }
}
