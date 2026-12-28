using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>One place of a fight and the act that opens it.</summary>
    [Serializable]
    public class BossStage
    {
        public int act;
        [Tooltip("Shown to the player.")] public string displayName = "";
        public GameObject root;
        public BossArena arena;
        public Rect cameraBounds;
        [Tooltip("Same spot, new scenery: the fighters stay where they are.")] public bool keepPositions;
        public Vector2 playerSpawn, bossSpawn;
        [Tooltip("Zero uses the duel framing. Otherwise the camera sits this far ahead of the player.")] public float cameraLead;
    }

    /// <summary>
    /// Moves a fight between places when an act begins, behind a short curtain. Only the current place is active.
    /// The boss asks for the move and waits until Busy is false.
    /// </summary>
    public class BossStages : MonoBehaviour
    {
        public List<BossStage> stages = new List<BossStage>();
        [Tooltip("The place where the fight starts.")] public GameObject firstRoot;
        public ArenaCamera view;
        [Tooltip("Black sprite that covers the screen.")] public SpriteRenderer curtain;
        public float fadeSeconds = 0.3f;

        public bool Busy { get; private set; }

        private void Awake()
        {
            foreach (BossStage stage in stages) stage.root.SetActive(false);
        }

        public bool Has(int act) => stages.Exists(s => s.act == act);

        public void Enter(int act, BossController boss)
        {
            BossStage next = stages.Find(s => s.act == act);
            if (next == null || Busy) return;
            Busy = true;
            StartCoroutine(Change(next, boss));
        }

        private IEnumerator Change(BossStage next, BossController boss)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            var control = player != null ? player.GetComponent<IControllable>() : null;
            var health = player != null ? player.GetComponent<IDamageable>() : null;
            // The blow that ended the act may have crossed with one that ended Funky; then the defeat owns the controls.
            bool Alive() => health == null || health.IsAlive;
            if (!Alive()) { Busy = false; yield break; }

            control?.SetControlEnabled(false);
            for (float t = 0f; t < fadeSeconds; t += Time.deltaTime) { SetCurtain(t / fadeSeconds); yield return null; }
            SetCurtain(1f);

            next.root.SetActive(true);
            foreach (BossStage other in stages) if (other != next) other.root.SetActive(false);
            if (firstRoot != null) firstRoot.SetActive(false);
            if (view != null) { view.arenaBounds = next.cameraBounds; view.Lead = next.cameraLead; }
            if (!next.keepPositions)
            {
                boss.MoveTo(next.bossSpawn, next.arena);
                if (player != null)
                {
                    var body = player.GetComponent<Rigidbody2D>();
                    if (body != null) { body.linearVelocity = Vector2.zero; body.position = next.playerSpawn; }
                    player.transform.position = next.playerSpawn;
                    if (player.TryGetComponent(out PlayerController funky)) funky.Face(next.bossSpawn.x - next.playerSpawn.x);
                }
            }
            else if (next.arena != null) boss.MoveTo(boss.Position, next.arena);
            if (!string.IsNullOrEmpty(next.displayName)) GameEvents.LocationEntered?.Invoke(next.displayName);
            Physics2D.SyncTransforms();
            if (view != null && !next.keepPositions) view.Snap();
            yield return null;
            yield return null;

            for (float t = 0f; t < fadeSeconds; t += Time.deltaTime) { SetCurtain(1f - t / fadeSeconds); yield return null; }
            SetCurtain(0f);
            if (Alive()) control?.SetControlEnabled(true);
            Busy = false;
        }

        private void SetCurtain(float alpha)
        {
            if (curtain == null) return;
            curtain.enabled = alpha > 0f;
            curtain.color = Palette.Alpha(Palette.Ink, alpha);
        }
    }
}
