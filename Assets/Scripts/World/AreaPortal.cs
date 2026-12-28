using System.Collections;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Takes the player through the open gate into the arena with a short cut to black. The two areas are far
    /// apart in the scene, so only one is active and drawn at a time.
    /// </summary>
    public class AreaPortal : MonoBehaviour
    {
        public EncounterDirector director;
        public BossGate gate;
        public GameObject leisureArea;
        public GameObject arenaArea;
        public Transform arenaEntry;
        public ArenaCamera view;
        public Rect arenaBounds;
        [Tooltip("Black sprite that covers the screen.")] public SpriteRenderer curtain;
        public float fadeSeconds = 0.25f;

        private bool used;

        private void Awake()
        {
            // Until the cut, the camera must not look past the leisure area.
            if (view != null) view.arenaBounds = view.outerBounds;
            SetCurtain(0f);
            if (!SceneFlow.StartInArena) { arenaArea.SetActive(false); return; }

            // Retry: open in the arena, before the director starts.
            used = true;
            director.StartInArena = true;
            EnterArena(GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>());
            StartCoroutine(SettleView());
        }

        private void EnterArena(Rigidbody2D player)
        {
            arenaArea.SetActive(true);
            if (view != null) view.arenaBounds = arenaBounds;
            player.linearVelocity = Vector2.zero;
            player.position = arenaEntry.position;
            player.transform.position = arenaEntry.position;   // the director starts the intro from this position
            Physics2D.SyncTransforms();
            leisureArea.SetActive(false);
        }

        private IEnumerator SettleView()
        {
            if (view != null) view.Snap();
            yield return null;
            if (view != null) view.Snap();   // the intro has begun, so the arena limits now apply
            yield return null;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (used || gate == null || !gate.IsOpen || director.State != EncounterState.GateOpening) return;
            Rigidbody2D body = other.attachedRigidbody;
            if (body == null || !body.CompareTag("Player")) return;
            used = true;
            StartCoroutine(Cross(body));
        }

        private IEnumerator Cross(Rigidbody2D player)
        {
            var control = player.GetComponent<IControllable>();
            control?.SetControlEnabled(false);
            for (float t = 0f; t < fadeSeconds; t += Time.deltaTime) { SetCurtain(t / fadeSeconds); yield return null; }
            SetCurtain(1f);

            EnterArena(player);
            yield return SettleView();

            for (float t = 0f; t < fadeSeconds; t += Time.deltaTime) { SetCurtain(1f - t / fadeSeconds); yield return null; }
            SetCurtain(0f);
        }

        private void SetCurtain(float alpha)
        {
            if (curtain == null) return;
            curtain.enabled = alpha > 0f;
            curtain.color = Palette.Alpha(Palette.Ink, alpha);
        }
    }
}
