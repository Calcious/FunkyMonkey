using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>A small ring behind Funky's shoulder that fills while his Move Tech comes back, then pops. Nothing while it is ready.</summary>
    [DefaultExecutionOrder(200)] // after the camera has settled
    public sealed class MoveTechRing : UiScreen
    {
        private const float PopTime = .18f, Grace = .05f; // the status may still say ready in the frame it is used

        private Image ring, burst;
        private PlayerController controller;
        private Transform player;
        private Camera view;
        private float age, pop;
        private bool waiting;

        protected override int Order => 3; // under the callouts
        protected override bool Modal => false;
        protected override float FadeTime => 0f;
        public bool Showing => IsOpen && ring.enabled;

        private void Start() => Open();

        private void OnEnable() { GameEvents.MoveTechUsed += OnUsed; GameEvents.PlayerDied += Hide; GameEvents.EncounterStateChanged += OnState; }
        private void OnDisable() { GameEvents.MoveTechUsed -= OnUsed; GameEvents.PlayerDied -= Hide; GameEvents.EncounterStateChanged -= OnState; }

        protected override void Build()
        {
            ring = Part("tech_ring_0");
            burst = Part("tech_ring_pop");
            Hide();
        }

        private Image Part(string sprite)
        {
            Image image = UiKit.Icon(Root, sprite, new UiRect(0, 0, UiLayout.Callout.RingSize, UiLayout.Callout.RingSize));
            image.rectTransform.anchorMin = image.rectTransform.anchorMax = Vector2.zero;
            image.rectTransform.pivot = UiKit.Center;
            return image;
        }

        private void OnState(string bossId, EncounterState state)
        {
            if (state == EncounterState.Victory || state == EncounterState.Defeat || state == EncounterState.Leaving) Hide();
        }

        private void Hide()
        {
            waiting = false;
            pop = 0f;
            if (ring != null) ring.enabled = burst.enabled = false;
        }

        private void OnUsed(GameObject user, string techId)
        {
            if (UiServices.MoveTech == null) return;
            Open();
            player = user.transform;
            user.TryGetComponent(out controller);
            ring.color = burst.color = UiTheme.Rgb(MoveBrand.Of(techId).TextColor);
            waiting = true;
            age = pop = 0f;
        }

        private void LateUpdate()
        {
            if (!IsOpen) return;
            float delta = PixelMath.UnscaledDelta;
            age += delta;
            float ready = UiServices.MoveTech != null ? Mathf.Clamp01(UiServices.MoveTech.Ready) : 1f;
            if (waiting && age > Grace && ready >= 1f) { waiting = false; pop = PopTime; }
            else if (!waiting) pop -= delta;
            Draw(ready);
        }

        private void Draw(float ready)
        {
            if (view == null) view = Camera.main;
            bool show = (waiting || pop > 0f) && !BlocksGameplay && player != null && view != null;
            ring.enabled = show;
            burst.enabled = show && !waiting && !UiServices.Settings.ReducedFlashing;
            if (!show) return;
            ring.sprite = UiTheme.Get("tech_ring_" + Step(ready, waiting));
            float facing = controller != null ? controller.Facing : 1f;
            Vector3 at = view.WorldToViewportPoint(player.position + new Vector3(-facing * UiLayout.Callout.RingBehind, UiLayout.Callout.RingUp, 0f));
            Vector2 canvas = Root.rect.size;
            // The middle of an odd-sized picture lies on half a pixel.
            ring.rectTransform.anchoredPosition = burst.rectTransform.anchoredPosition = new Vector2(Mathf.Floor(at.x * canvas.x) + .5f, Mathf.Floor(at.y * canvas.y) + .5f);
        }

        /// <summary>The last piece stays open until the technique is really back.</summary>
        public static int Step(float ready, bool waiting) =>
            waiting ? Mathf.Clamp(Mathf.FloorToInt(ready * UiLayout.Callout.RingFrames), 0, UiLayout.Callout.RingFrames - 1) : UiLayout.Callout.RingFrames;
    }
}
