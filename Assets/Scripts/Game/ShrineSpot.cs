using System.Collections;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    public enum ShrineSpotKind { Loadout, Venture, Rematch, Closet, Relics, Music }

    /// <summary>A place in the Shrine where Interact does something: the loadout altar, the relic shelf, the jukebox, the arcade cabinet for rematches, the closet or the Venture gate.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class ShrineSpot : MonoBehaviour
    {
        public ShrineSpotKind kind;
        public string prompt = "Interact";
        public ShrineUi ui;
        [Tooltip("Venture only: opens before leaving.")] public BossGate gate;

        private PlayerControls controls;
        private IControllable player;
        private bool prompting, leaving;

        private void Awake() => controls = new PlayerControls();
        private void OnEnable() => controls.Player.Enable();
        private void OnDisable() { controls.Player.Disable(); SetPrompt(false); }
        private void OnDestroy() => controls.Dispose();

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player")) player = other.attachedRigidbody.GetComponent<IControllable>();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player")) player = null;
        }

        private void Update()
        {
            bool usable = player != null && !leaving && !UiScreen.BlocksGameplay;
            SetPrompt(usable);
            if (usable && controls.Player.Interact.WasPressedThisFrame()) Use();
        }

        public void Use()
        {
            if (leaving) return;
            SetPrompt(false);
            if (kind == ShrineSpotKind.Loadout) { ui.OpenLoadout(); return; }
            if (kind == ShrineSpotKind.Rematch) { ui.OpenRematches(); return; }
            if (kind == ShrineSpotKind.Closet) { ui.OpenCloset(); return; }
            if (kind == ShrineSpotKind.Relics) { ui.OpenRelics(); return; }
            if (kind == ShrineSpotKind.Music) { ui.OpenMusic(); return; }
            leaving = true;
            if (ui != null && ui.Pause != null) ui.Pause.CanPause = false;
            StartCoroutine(Venture());
        }

        private IEnumerator Venture()
        {
            player?.SetControlEnabled(false);
            if (gate != null)
            {
                AudioDirector.Play("sfx.gate.open");
                gate.Open();
                while (!gate.IsOpen) yield return null;
                yield return new WaitForSeconds(0.3f);
            }
            SceneFlow.Load(GameServices.BossSelectScene);
        }

        private void SetPrompt(bool show)
        {
            if (prompting == show) return;
            prompting = show;
            UiSignals.InteractionPrompt?.Invoke(show ? prompt : "");
        }
    }
}
