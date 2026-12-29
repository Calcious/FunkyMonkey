using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Neon images of a fighter that stay where they are put: the marks of a coming dash, and the copies in Funky's
    /// robot dance. An image is faint while it waits and bright in its last moments. Decoration only.
    /// </summary>
    public class ImageFx : MonoBehaviour
    {
        private const int Capacity = 8;
        private const float Flare = 0.14f, FadeSeconds = 0.18f;

        private struct Image { public float wait, age; public Color color; }

        private readonly Image[] images = new Image[Capacity];
        private SpriteRenderer[] renderers;
        private int next;

        /// <param name="wait">Seconds it stands faintly before it lights up and goes.</param>
        public void Show(SpriteRenderer source, Vector2 feetFrom, Vector2 feetAt, float facing, Color color, float wait)
        {
            if (source == null || source.sprite == null || !Prepare()) return;
            SpriteRenderer r = renderers[next];
            r.sprite = source.sprite;
            r.flipX = facing < 0f;
            r.sortingOrder = FxOrder.BossSlash;
            r.transform.localScale = source.transform.lossyScale;
            r.transform.position = PixelMath.Snap((Vector3)((Vector2)source.transform.position + feetAt - feetFrom));
            r.enabled = true;
            images[next] = new Image { wait = wait, color = color };
            next = (next + 1) % Capacity;
        }

        public void Clear()
        {
            if (renderers != null) foreach (SpriteRenderer r in renderers) r.enabled = false;
        }

        private bool Prepare()
        {
            VfxLibrary library = VfxLibrary.Load();
            if (library == null || library.solidMaterial == null) return false;
            if (renderers != null) return true;
            renderers = new SpriteRenderer[Capacity];
            for (int i = 0; i < Capacity; i++)
            {
                var go = new GameObject("Image " + i);
                go.transform.SetParent(transform, false);
                renderers[i] = go.AddComponent<SpriteRenderer>();
                renderers[i].sharedMaterial = library.solidMaterial;
                renderers[i].enabled = false;
            }
            return true;
        }

        private void LateUpdate()
        {
            if (renderers == null) return;
            for (int i = 0; i < Capacity; i++)
            {
                if (!renderers[i].enabled) continue;
                ref Image m = ref images[i];
                m.age += Time.deltaTime;
                float after = m.age - m.wait;
                if (after >= FadeSeconds) { renderers[i].enabled = false; continue; }
                float alpha = after < -Flare ? 0.35f : after < 0f ? 0.8f : after < FadeSeconds * 0.5f ? 0.6f : 0.3f; // stepped, not a smooth fade
                renderers[i].color = Palette.Alpha(m.color, alpha);
            }
        }
    }
}
