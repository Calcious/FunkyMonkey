using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The colored scraps a critical hit throws up. They burst outward, then dance down in time, each on its own beat,
    /// for about a second. Pooled; the oldest pieces are reused.
    /// </summary>
    public class ConfettiFx : MonoBehaviour
    {
        private const int Capacity = 72;
        private const float Life = 1f, FadeFrom = 0.75f;
        private const float Gravity = 9f, Drag = 2.6f, Sway = 0.35f, Beat = 2.6f;

        private struct Piece { public Vector2 at, speed; public float age, phase; public int shape; }

        private readonly Piece[] pieces = new Piece[Capacity];
        private SpriteRenderer[] renderers;
        private VfxClip shapes;
        private int next;

        /// <summary>Pieces in the air right now.</summary>
        public int Live { get; private set; }

        private bool Prepare()
        {
            if (renderers != null) return shapes != null;
            VfxLibrary library = VfxLibrary.Load();
            shapes = library != null ? library.Find(Vfx.CriticalConfetti) : null;
            renderers = new SpriteRenderer[Capacity];
            for (int i = 0; i < Capacity; i++)
            {
                var go = new GameObject("Confetti " + i);
                go.transform.SetParent(transform, false);
                renderers[i] = go.AddComponent<SpriteRenderer>();
                if (library != null && library.effectMaterial != null) renderers[i].sharedMaterial = library.effectMaterial;
                renderers[i].sortingOrder = FxOrder.Spark;
                renderers[i].enabled = false;
                pieces[i].age = Life;
            }
            return shapes != null;
        }

        public void Burst(Vector2 from, int count, float direction)
        {
            if (!Prepare()) return;
            for (int n = 0; n < count; n++)
            {
                float angle = (n + Random.value) / count * Mathf.PI * 2f, speed = Random.Range(4f, 9f);
                pieces[next] = new Piece
                {
                    at = from,
                    speed = new Vector2(Mathf.Cos(angle) * speed + direction * 2f, Mathf.Sin(angle) * speed + 4f),
                    phase = Random.value * Mathf.PI * 2f,
                    shape = n
                };
                renderers[next].color = Color.white;
                renderers[next].enabled = true;
                next = (next + 1) % Capacity;
            }
        }

        public void Clear()
        {
            if (renderers == null) return;
            for (int i = 0; i < Capacity; i++) { pieces[i].age = Life; renderers[i].enabled = false; }
            Live = 0;
        }

        private void LateUpdate()
        {
            if (renderers == null) return;
            float dt = PixelMath.UnscaledDelta;
            Live = 0;
            for (int i = 0; i < Capacity; i++)
            {
                if (!renderers[i].enabled) continue;
                ref Piece p = ref pieces[i];
                p.age += dt;
                if (p.age >= Life) { renderers[i].enabled = false; continue; }
                Live++;
                p.speed.x *= Mathf.Exp(-Drag * dt);
                p.speed.y = Mathf.Max(p.speed.y * Mathf.Exp(-Drag * dt) - Gravity * dt, -2.5f);
                p.at += p.speed * dt;
                float dance = p.age * Beat * Mathf.PI * 2f + p.phase;
                renderers[i].sprite = shapes.frames[p.shape % shapes.frames.Length];
                renderers[i].transform.position = PixelMath.Snap(new Vector3(p.at.x + Mathf.Sin(dance) * Sway * p.age, p.at.y, 0f));
                // Thins out by blinking, which stays crisp where a fade would go muddy.
                Color c = renderers[i].color;
                c.a = p.age > FadeFrom && Mathf.FloorToInt(p.age * 30f + i) % 2 == 0 ? 0f : 1f;
                renderers[i].color = c;
            }
        }
    }
}
