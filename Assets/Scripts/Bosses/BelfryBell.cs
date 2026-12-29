using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// A bell in the owl's tower. Struck while he flies, it brings him down and cracks. Struck at any other time it only
    /// swings, and has to come to rest before it can sound again.
    /// </summary>
    public class BelfryBell : MonoBehaviour, IDamageable
    {
        public SpriteRenderer view;
        [Tooltip("0 at rest, 1 to 3 swinging, 4 to 7 glowing: it can be rung.")] public Sprite[] frames = new Sprite[0];
        public float restSeconds = 2.2f, fps = 9f;

        [SerializeField] private EmoOwlBoss owl;
        public EmoOwlBoss Owl { get => owl; set => owl = value; }
        /// <summary>It has brought him down and is of no more use.</summary>
        public bool Cracked { get; private set; }
        public bool Resting => swing > 0f;
        /// <summary>Middle of the bell.</summary>
        public Vector2 Middle => (Vector2)transform.position;
        private float swing;

        Team IDamageable.Team => Team.Boss;
        bool IDamageable.IsAlive => Owl != null && Owl.IsHunting && !Cracked && !Resting;

        HitOutcome IDamageable.ReceiveHit(in DamageInfo hit)
        {
            if (hit.Team == Team.Player) Strike();
            return HitOutcome.Ignored;
        }

        public void Strike()
        {
            if (Owl == null || !Owl.IsHunting || Cracked || Resting) return;
            swing = restSeconds;
            Cracked = Owl.Ring();
            GameEvents.BellRung?.Invoke(Middle, Cracked);
        }

        public void Restore()
        {
            Cracked = false;
            swing = 0f;
        }

        private void Update()
        {
            if (swing > 0f) swing -= Time.deltaTime;
            if (view == null || frames.Length < 8) return;
            int step = Mathf.FloorToInt(Time.time * fps);
            bool ready = Owl != null && Owl.CanBeRungDown && !Cracked && !Resting;
            view.sprite = frames[swing > 0f ? 1 + step % 3 : ready ? 4 + step % 4 : 0];
            view.color = Cracked && swing <= 0f ? new Color(0.5f, 0.48f, 0.58f) : Color.white;
        }
    }
}
