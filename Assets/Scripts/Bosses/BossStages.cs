using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>How the fight reaches a place.</summary>
    public enum StageEntrance
    {
        /// <summary>A short fade to black, for walking through a doorway.</summary>
        Curtain,
        /// <summary>The boss brings the place down: a wall of wreckage sweeps across the screen.</summary>
        Wreckage,
        /// <summary>Same spot: it catches fire around the fighters, who keep moving.</summary>
        Ignite,
        /// <summary>The floor gives way and both fall: broken glass and steel rush up across the screen.</summary>
        Fall,
        /// <summary>The place shoots up and bursts through a roof: the pieces rain down across the screen.</summary>
        Launch,
        /// <summary>Same spot: the picture quietly turns into another one, for example without its color.</summary>
        Drain
    }

    /// <summary>One place of a fight and the act that opens it.</summary>
    [Serializable]
    public class BossStage
    {
        public int act;
        [Tooltip("Shown to the player.")] public string displayName = "";
        public GameObject root;
        public BossArena arena;
        public Rect cameraBounds;
        public StageEntrance entrance;
        public Vector2 playerSpawn, bossSpawn;
        [Tooltip("Zero uses the duel framing. Otherwise the camera sits this far ahead of the player.")] public float cameraLead;
    }

    /// <summary>
    /// Moves a fight between places when an act begins. Only the current place is active.
    /// The boss asks for the move and waits until Busy is false.
    /// </summary>
    public class BossStages : MonoBehaviour
    {
        public List<BossStage> stages = new List<BossStage>();
        [Tooltip("The place where the fight starts.")] public GameObject firstRoot;
        public ArenaCamera view;
        [Tooltip("Black sprite that covers the screen.")] public SpriteRenderer curtain;
        public float fadeSeconds = 0.3f;

        [Header("Wreckage")]
        [Tooltip("Sprite wider than the screen, under the camera.")] public SpriteRenderer wreckage;
        [Tooltip("Sprite taller than the screen, for Fall and Launch.")] public SpriteRenderer shatter;
        [Tooltip("1 sweeps right, -1 left. Matches the way Funky runs next.")] public float wreckageDirection = -1f;
        public float sweepSeconds = 0.42f;

        [Header("Ignite")]
        public float igniteSeconds = 0.7f, burnAwaySeconds = 0.5f;
        [Tooltip("Blasts run outward from the boss: units and seconds between them.")] public float blastSpacing = 2.6f, blastInterval = 0.12f;
        public int blasts = 5;

        public bool Busy { get; private set; }

        private GameObject currentRoot;

        private void Awake()
        {
            foreach (BossStage stage in stages) stage.root.SetActive(false);
            if (wreckage != null) wreckage.enabled = false;
            if (shatter != null) shatter.enabled = false;
        }

        public bool Has(int act) => stages.Exists(s => s.act == act);

        public void Enter(int act, BossController boss)
        {
            BossStage next = stages.Find(s => s.act == act);
            if (next == null || Busy) return;
            Busy = true;
            if (currentRoot == null) currentRoot = firstRoot;
            StartCoroutine(next.entrance == StageEntrance.Ignite || next.entrance == StageEntrance.Drain ? Ignite(next, boss) : Move(next, boss));
        }

        // ---------------------------------------------------------------- to another place

        private IEnumerator Move(BossStage next, BossController boss)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            var control = player != null ? player.GetComponent<IControllable>() : null;
            var health = player != null ? player.GetComponent<IDamageable>() : null;
            // The blow that ended the act may have crossed with one that ended Funky; then the defeat owns the controls.
            bool Alive() => health == null || health.IsAlive;
            if (!Alive()) { Busy = false; yield break; }

            Vector2 way = next.entrance == StageEntrance.Fall ? Vector2.up : next.entrance == StageEntrance.Launch ? Vector2.down : new Vector2(wreckageDirection, 0f);
            SpriteRenderer wall = next.entrance == StageEntrance.Curtain ? null : way.y != 0f ? shatter : wreckage;
            bool sweep = wall != null;
            float seconds = sweep ? sweepSeconds : fadeSeconds;
            control?.SetControlEnabled(false);
            if (sweep) GameEvents.SceneryBroken?.Invoke(boss.Position + new Vector2(0f, 0.6f));
            for (float t = 0f; t < seconds; t += Time.deltaTime) { Cover(wall, way, t / seconds - 1f); yield return null; }
            Cover(wall, way, 0f);

            next.root.SetActive(true);
            foreach (BossStage other in stages) if (other != next) other.root.SetActive(false);
            if (firstRoot != null) firstRoot.SetActive(false);
            currentRoot = next.root;
            if (view != null) { view.arenaBounds = next.cameraBounds; view.Lead = next.cameraLead; }
            boss.MoveTo(next.bossSpawn, next.arena);
            if (player != null)
            {
                var body = player.GetComponent<Rigidbody2D>();
                if (body != null) { body.linearVelocity = Vector2.zero; body.position = next.playerSpawn; }
                player.transform.position = next.playerSpawn;
                if (player.TryGetComponent(out PlayerController funky)) funky.Face(next.bossSpawn.x - next.playerSpawn.x);
            }
            if (!string.IsNullOrEmpty(next.displayName)) GameEvents.LocationEntered?.Invoke(next.displayName);
            Physics2D.SyncTransforms();
            if (view != null) view.Snap();
            yield return null;
            yield return null;

            if (sweep) GameEvents.SceneryBroken?.Invoke(boss.Position + new Vector2(0f, 0.6f));
            for (float t = 0f; t < seconds; t += Time.deltaTime) { Cover(wall, way, t / seconds); yield return null; }
            Cover(wall, way, 1f);
            if (Alive()) control?.SetControlEnabled(true);
            Busy = false;
        }

        /// <param name="at">-1 clear and about to cover, 0 fully covered, 1 clear again.</param>
        private void Cover(SpriteRenderer wall, Vector2 way, float at)
        {
            if (wall == null) { SetCurtain(1f - Mathf.Abs(at)); return; }
            wall.enabled = Mathf.Abs(at) < 1f;
            Camera cam = wall.GetComponentInParent<Camera>();
            float tall = cam != null ? cam.orthographicSize * 2f : 11.25f, wide = cam != null ? tall * cam.aspect : 20f, scale = Mathf.Max(1f, wide / 20f);
            if (way.x != 0f) wall.flipX = way.x > 0f; else wall.flipY = way.y < 0f;
            wall.transform.localScale = new Vector3(scale, scale, 1f);
            Vector2 size = wall.sprite.bounds.size, travel = (new Vector2(wide, tall) + size * scale) * 0.5f;
            wall.transform.localPosition = new Vector3(at * travel.x * way.x, at * travel.y * way.y, 5f);
        }

        private void SetCurtain(float alpha)
        {
            if (curtain == null) return;
            curtain.enabled = alpha > 0f;
            curtain.color = Palette.Alpha(Palette.Ink, alpha);
        }

        // ---------------------------------------------------------------- the same place, on fire

        /// <summary>The burning scenery appears over the old one, then the old one goes. Nobody is moved and nobody loses control.</summary>
        private IEnumerator Ignite(BossStage next, BossController boss)
        {
            GameObject old = currentRoot;
            Vector2 center = boss.Position;
            next.root.SetActive(true);
            Physics2D.SyncTransforms();
            currentRoot = next.root;
            boss.MoveTo(boss.Position, next.arena);
            if (view != null) { view.arenaBounds = next.cameraBounds; view.Lead = next.cameraLead; }
            if (!string.IsNullOrEmpty(next.displayName)) GameEvents.LocationEntered?.Invoke(next.displayName);

            var arriving = new Tint(next.root);
            var leaving = old != null ? new Tint(old) : null;
            if (old != null) old.transform.position += Vector3.forward * 0.5f; // equal layers: the farther one is drawn first
            float blastAt = 0f;
            int blast = 0;
            for (float t = 0f; t < igniteSeconds + burnAwaySeconds; t += Time.deltaTime)
            {
                arriving.Set(t / igniteSeconds);
                leaving?.Set(1f - (t - igniteSeconds) / burnAwaySeconds);
                if (next.entrance == StageEntrance.Ignite && blast < blasts && t >= blastAt)
                {
                    blastAt += blastInterval;
                    blast++;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = center.x + side * blast * blastSpacing;
                        if (x > boss.MinX - 1f && x < boss.MaxX + 1f) GameEvents.SceneryBroken?.Invoke(new Vector2(x, boss.FloorY + 0.3f));
                    }
                }
                yield return null;
            }
            arriving.Set(1f);
            if (old != null)
            {
                leaving.Set(1f);
                old.transform.position -= Vector3.forward * 0.5f;
                old.SetActive(false);
            }
            Busy = false;
        }

        /// <summary>Fades every picture of a place without losing its own transparency.</summary>
        private sealed class Tint
        {
            private readonly SpriteRenderer[] pictures;
            private readonly float[] alpha;

            public Tint(GameObject root)
            {
                pictures = root.GetComponentsInChildren<SpriteRenderer>(true);
                alpha = Array.ConvertAll(pictures, p => p.color.a);
            }

            public void Set(float share)
            {
                share = Mathf.Clamp01(share);
                for (int i = 0; i < pictures.Length; i++)
                {
                    if (pictures[i] == null) continue;
                    Color c = pictures[i].color;
                    c.a = alpha[i] * share;
                    pictures[i].color = c;
                }
            }
        }
    }
}
