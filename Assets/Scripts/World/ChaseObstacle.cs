using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    public enum ChaseObstacleKind { Barrier, Platform, Pillar, Spikes, FireGate }

    /// <summary>One piece of the chase hallway. Barriers block, spikes and fire hurt, and the goat smashes everything he reaches.</summary>
    public class ChaseObstacle : MonoBehaviour
    {
        public ChaseObstacleKind kind;
        [Tooltip("Units along the run, measured to the middle.")] public float distance;
        public float halfWidth = 0.75f;
        public SpriteRenderer picture;
        public Collider2D solid;
        [Tooltip("Shown after the goat has passed. Empty: it just disappears.")] public Sprite broken;
        [Header("Danger")]
        public Vector2 dangerOffset;
        public Vector2 dangerSize;
        public float damage;
        [Header("Fire gate")]
        public GameObject fire;
        public float onSeconds = 1.1f, offSeconds = 1.2f, startAt;

        public bool Broken { get; private set; }
        public bool Dangerous => !Broken && dangerSize.x > 0f && (kind != ChaseObstacleKind.FireGate || burning);

        private const float WarnSeconds = 0.4f;
        private readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
        private bool burning;
        private float clock, forgetIn;

        public void Tick(float dt, GameObject source, int direction)
        {
            if (Broken) return;
            clock += dt;
            if (kind == ChaseObstacleKind.FireGate)
            {
                burning = Mathf.Repeat(clock + startAt, onSeconds + offSeconds) >= offSeconds;
                float phase = Mathf.Repeat(clock + startAt, onSeconds + offSeconds);
                bool warming = !burning && phase >= offSeconds - WarnSeconds;
                if (fire != null)
                {
                    if (fire.activeSelf != (burning || warming)) fire.SetActive(burning || warming);
                    fire.transform.localScale = new Vector3(1f, burning ? 1f : 0.12f, 1f); // a low flicker warns before it roars
                }
            }
            forgetIn -= dt;
            if (forgetIn <= 0f && struck.Count > 0) struck.Clear();
            if (!Dangerous) return;
            Vector2 center = (Vector2)transform.position + dangerOffset;
            var hit = new DamageInfo { AttackId = "stampede_" + kind.ToString().ToLowerInvariant(), Team = Team.Boss, FromStage = true, Amount = damage, Knockback = 5f, Hitstop = 0.05f, Source = source };
            int before = struck.Count;
            // The push always goes along the run, never back towards the goat.
            BossHits.Strike(center, dangerSize, hit, center - new Vector2(direction * 100f, 0f), struck);
            if (struck.Count > before) forgetIn = 1f;
        }

        public void Smash()
        {
            if (Broken) return;
            Broken = true;
            if (solid != null) solid.enabled = false;
            if (fire != null) fire.SetActive(false);
            if (picture != null)
            {
                if (broken != null) picture.sprite = broken;
                else picture.enabled = false;
            }
            GameEvents.SceneryBroken?.Invoke((Vector2)transform.position + new Vector2(0f, kind == ChaseObstacleKind.Pillar ? 3f : 0.8f));
        }
    }
}
