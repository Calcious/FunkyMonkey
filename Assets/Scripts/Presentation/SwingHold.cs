using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The last pose of a swing stands a moment longer and the blade gleams; then the pictures catch up. Only the picture waits: the move, its cancel
    /// window and his place go on as always, and the next move takes over at once.
    /// </summary>
    [DefaultExecutionOrder(35)]   // before everything that copies his picture
    public sealed class SwingHold : MonoBehaviour
    {
        private PlayerController player;
        private SpriteRenderer body;
        private SpriteAnimator animator;
        private KatanaInHand hand;
        private SpriteClip clip;
        private int from, held;
        private float passed;
        private bool waiting, holding;

        public bool Holding => holding;

        public static void For(PlayerController player, KatanaInHand hand)
        {
            if (player == null || hand == null) return;
            SwingHold hold = hand.TryGetComponent(out SwingHold existing) ? existing : hand.gameObject.AddComponent<SwingHold>();
            hold.player = player;
            hold.hand = hand;
            hold.body = player.spriteRenderer;
            hold.animator = player.spriteRenderer.GetComponent<SpriteAnimator>();
        }

        private void OnEnable() => GameEvents.PlayerAttackStarted += OnStarted;
        private void OnDisable() { GameEvents.PlayerAttackStarted -= OnStarted; waiting = holding = false; }

        private void OnStarted(GameObject who, string moveId, ComboSlot slot)
        {
            waiting = holding = false;
            if (BladeView.Now == null || player == null || who != player.gameObject || animator == null || animator.set == null || player.library == null) return;
            MoveDefinition move = player.library.Find(moveId);
            // the clip that runs: with the blade out already it may be the twin
            clip = move != null && PlayerController.IsClipOrTwin(animator.Current, move.clip) ? animator.set.Find(animator.Current) : null;
            if (clip == null || clip.frames == null || clip.frames.Length == 0 || move.Duration <= 0f) return;
            from = Mathf.CeilToInt((move.startup + move.active) / move.Duration * clip.frames.Length - 0.01f);
            waiting = true;
        }

        private void LateUpdate()
        {
            BladeView view = BladeView.Now;
            if (!waiting && !holding) return;
            int now = view != null && clip != null && player.CurrentMoveId != null && animator.Current == clip.name ? Array.IndexOf(clip.frames, body.sprite) : -1;
            if (now < 0) { waiting = holding = false; return; }
            if (waiting)
            {
                if (now < from || !hand.Rests(clip.frames, now)) return;
                waiting = false;
                holding = true;
                held = now;
                passed = 0f;
                hand.Gleam();
            }
            passed += Time.deltaTime * player.AttackSpeed;
            float over = (passed - view.HoldSeconds) / view.HoldSeconds;
            if (over >= 1f) { holding = false; return; }
            body.sprite = clip.frames[over <= 0f ? held : held + Mathf.FloorToInt((now - held) * over)];
        }
    }
}
