using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Turns a GameObject into a playable Funky. Works in the editor and at runtime, and is safe to repeat.</summary>
    public static class PlayerFactory
    {
        public const int PlayerLayer = 9;
        private const float Width = 0.7f, Height = 1.5f, Corner = 0.04f; // units, contract size

        /// <param name="library">Null uses the built-in starting moves.</param>
        /// <param name="animations">Null is allowed; the player then has no artwork but works.</param>
        public static PlayerController Configure(GameObject player, MoveLibrary library, SpriteAnimSet animations)
        {
            player.layer = PlayerLayer;
            player.transform.localScale = Vector3.one;
            DisableLegacy(player);

            PlayerController.ConfigureBody(GetOrAdd<Rigidbody2D>(player));

            foreach (Collider2D other in player.GetComponents<Collider2D>())
                if (!(other is BoxCollider2D)) other.enabled = false;
            var box = GetOrAdd<BoxCollider2D>(player);
            box.enabled = true;
            box.isTrigger = false;
            box.edgeRadius = Corner;
            box.size = new Vector2(Width - Corner * 2f, Height - Corner * 2f);
            box.offset = new Vector2(0f, Height * 0.5f);

            var sprite = player.GetComponentInChildren<SpriteRenderer>(true);
            if (sprite == null)
            {
                var visual = new GameObject("Visual") { layer = PlayerLayer };
                visual.transform.SetParent(player.transform, false);
                sprite = visual.AddComponent<SpriteRenderer>();
            }
            var animator = GetOrAdd<SpriteAnimator>(sprite.gameObject);
            animator.set = animations;

            GetOrAdd<PlayerVitals>(player);
            var controller = GetOrAdd<PlayerController>(player);
            controller.library = library;
            controller.bodyCollider = box;
            controller.spriteRenderer = sprite;
            controller.animator = animator;
            return controller;
        }

        private static void DisableLegacy(GameObject player)
        {
            if (player.TryGetComponent(out PlayerMovement movement)) movement.enabled = false;
            if (player.TryGetComponent(out PlayerHealth health)) health.enabled = false;
            if (player.TryGetComponent(out Animator legacyAnimator)) legacyAnimator.enabled = false;
        }

        private static T GetOrAdd<T>(GameObject target) where T : Component =>
            target.TryGetComponent(out T found) ? found : target.AddComponent<T>();
    }
}
