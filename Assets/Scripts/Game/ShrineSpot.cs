using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    public enum ShrineSpotKind { Loadout, Venture, Rematch, Closet, Relics, Music, Rival, Mantis, Katanas }

    /// <summary>A place in the Shrine where Interact does something: the loadout altar, the relic shelf, the jukebox, the arcade cabinet for rematches, the closet, the katana rack, the Venture gate, a rival or the door to Mainstream Mantis.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class ShrineSpot : MonoBehaviour
    {
        public ShrineSpotKind kind;
        public string prompt = "Interact";
        public ShrineUi ui;
        [Tooltip("Venture and Mantis: opens before leaving.")] public BossGate gate;
        /// <summary>A rival: what happens on Interact.</summary>
        public System.Action Used;

        private PlayerControls controls;
        private IControllable player;
        private bool leaving;

        // Spots may overlap. Only the nearest one speaks, so that one spot never wipes the words of its neighbour.
        private static readonly List<ShrineSpot> reached = new List<ShrineSpot>();
        private static ShrineSpot speaking;
        private static string said = "";

        /// <summary>The spot that answers Interact right now, or null.</summary>
        public static ShrineSpot Current => speaking;

        private void Awake() => controls = new PlayerControls();
        private void OnEnable() => controls.Player.Enable();
        private void OnDisable() { controls.Player.Disable(); reached.Remove(this); Speak(); }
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
            bool usable = player != null && !leaving && !UiScreen.BlocksGameplay && !ShrineGathering.Busy;
            if (!usable) reached.Remove(this);
            else if (!reached.Contains(this)) reached.Add(this);
            Speak();
            if (usable && speaking == this && controls.Player.Interact.WasPressedThisFrame()) Use();
        }

        public void Use()
        {
            if (leaving) return;
            reached.Clear();
            Speak();
            if (kind == ShrineSpotKind.Loadout) { ui.OpenLoadout(); return; }
            if (kind == ShrineSpotKind.Rematch) { ui.OpenRematches(); return; }
            if (kind == ShrineSpotKind.Closet) { ui.OpenCloset(); return; }
            if (kind == ShrineSpotKind.Relics) { ui.OpenRelics(); return; }
            if (kind == ShrineSpotKind.Music) { ui.OpenMusic(); return; }
            if (kind == ShrineSpotKind.Katanas) { ui.OpenKatanas(); return; }
            if (kind == ShrineSpotKind.Rival) { Used?.Invoke(); return; }
            leaving = true;
            if (ui != null && ui.Pause != null) ui.Pause.CanPause = false;
            StartCoroutine(Leave());
        }

        private IEnumerator Leave()
        {
            player?.SetControlEnabled(false);
            if (gate != null)
            {
                AudioDirector.Play("sfx.gate.open");
                gate.Open();
                while (!gate.IsOpen) yield return null;
                yield return new WaitForSeconds(0.3f);
            }
            // His introduction comes first, as after a choice in the boss selection.
            if (kind == ShrineSpotKind.Mantis) UiKit.Ensure<BossShowcase>(ui.gameObject).Play(BossCatalog.Mantis, () => UiServices.Navigation.StartBoss(BossIds.MainstreamMantis));
            else SceneFlow.Load(GameServices.BossSelectScene);
        }

        private float Distance => player is Component who && who != null ? Mathf.Abs(who.transform.position.x - transform.position.x) : float.MaxValue;

        private static void Speak()
        {
            ShrineSpot nearest = null;
            foreach (ShrineSpot spot in reached)
                if (spot != null && (nearest == null || spot.Distance < nearest.Distance)) nearest = spot;
            speaking = nearest;
            string words = nearest != null ? nearest.prompt : "";
            if (words == said) return;
            said = words;
            UiSignals.InteractionPrompt?.Invoke(words);
        }
    }
}
