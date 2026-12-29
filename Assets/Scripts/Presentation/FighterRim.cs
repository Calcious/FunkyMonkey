using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>A one-pixel outline in a boss's color while Funky uses a move learned from that boss.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [DefaultExecutionOrder(60)]
    public class FighterRim : MonoBehaviour
    {
        private const float Pixel = 1f / 32f;
        private static readonly Vector2[] Sides = { Vector2.left, Vector2.right, Vector2.up, Vector2.down };

        private readonly SpriteRenderer[] copies = new SpriteRenderer[4];
        private SpriteRenderer source;

        /// <summary>Clear hides it.</summary>
        public Color Color { get; set; }

        public static FighterRim For(SpriteRenderer body)
        {
            if (body == null) return null;
            return body.TryGetComponent(out FighterRim existing) ? existing : body.gameObject.AddComponent<FighterRim>();
        }

        private void Awake()
        {
            source = GetComponent<SpriteRenderer>();
            VfxLibrary library = VfxLibrary.Load();
            if (library == null || library.solidMaterial == null) { enabled = false; return; }
            for (int i = 0; i < copies.Length; i++)
            {
                var go = new GameObject("Rim " + i);
                go.transform.SetParent(transform, false);
                go.transform.localPosition = Sides[i] * Pixel;
                copies[i] = go.AddComponent<SpriteRenderer>();
                copies[i].sharedMaterial = library.solidMaterial;
                copies[i].enabled = false;
            }
        }

        private void LateUpdate()
        {
            bool show = Color.a > 0f && source.enabled && source.sprite != null;
            foreach (SpriteRenderer copy in copies)
            {
                copy.enabled = show;
                if (!show) continue;
                copy.sprite = source.sprite;
                copy.flipX = source.flipX;
                copy.sortingLayerID = source.sortingLayerID;
                copy.sortingOrder = source.sortingOrder - 1;
                copy.color = Color;
            }
        }

        private void OnDisable()
        {
            foreach (SpriteRenderer copy in copies) if (copy != null) copy.enabled = false;
        }
    }
}
