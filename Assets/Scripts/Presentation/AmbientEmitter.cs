using UnityEngine;

namespace FunkyMonkey
{
    public enum AmbientKind { Embers, Fireflies }

    /// <summary>A few drifting pixels inside a box. Fixed pool, no particle system.</summary>
    public class AmbientEmitter : MonoBehaviour
    {
        public AmbientKind kind = AmbientKind.Embers;
        public Vector2 area = new Vector2(20f, 8f);
        [Range(1, 80)] public int count = 24;
        public Vector2 lifeRange = new Vector2(3f, 6f);
        [Tooltip("Units per second. Embers rise; fireflies ignore Y.")] public Vector2 drift = new Vector2(0.3f, 1.1f);
        public float sway = 0.35f;
        public int sortingOrder = -2;

        private struct Mote
        {
            public Vector2 start;
            public float age, life, phase, speed;
        }

        private Mote[] motes;
        private SpriteRenderer[] renderers;
        private VfxClip clip;

        private void Awake()
        {
            VfxLibrary library = VfxLibrary.Load();
            clip = library != null ? library.Find(kind == AmbientKind.Embers ? Vfx.Ember : Vfx.Firefly) : null;
            if (clip == null) { enabled = false; return; }

            motes = new Mote[count];
            renderers = new SpriteRenderer[count];
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Mote");
                go.transform.SetParent(transform, false);
                renderers[i] = go.AddComponent<SpriteRenderer>();
                if (library.effectMaterial != null) renderers[i].sharedMaterial = library.effectMaterial;
                renderers[i].sortingOrder = sortingOrder;
                Respawn(i);
                motes[i].age = Random.Range(0f, motes[i].life);
            }
        }

        private void Respawn(int i)
        {
            bool embers = kind == AmbientKind.Embers;
            motes[i] = new Mote
            {
                start = new Vector2(Random.Range(-0.5f, 0.5f) * area.x, embers ? Random.Range(-0.5f, 0f) * area.y : Random.Range(-0.5f, 0.5f) * area.y),
                life = Random.Range(lifeRange.x, Mathf.Max(lifeRange.x, lifeRange.y)),
                phase = Random.Range(0f, 6.28f),
                speed = Random.Range(0.6f, 1.3f)
            };
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            Vector3 origin = transform.position;
            bool embers = kind == AmbientKind.Embers;
            for (int i = 0; i < motes.Length; i++)
            {
                motes[i].age += dt;
                if (motes[i].age >= motes[i].life) Respawn(i);
                Mote m = motes[i];

                float wave = m.age * 1.7f + m.phase;
                float x = m.start.x + Mathf.Sin(wave) * sway + drift.x * m.age * m.speed;
                float y = m.start.y + (embers ? drift.y * m.age * m.speed : Mathf.Sin(wave * 0.7f) * sway);
                renderers[i].transform.position = PixelMath.Snap(new Vector3(origin.x + x, origin.y + y, origin.z));

                // Embers burn down once over their life; fireflies keep blinking.
                int frame = embers ? (int)(m.age / m.life * clip.frames.Length) : (int)(m.age * clip.fps * m.speed + m.phase) % clip.frames.Length;
                renderers[i].sprite = clip.frames[Mathf.Clamp(frame, 0, clip.frames.Length - 1)];
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Palette.Ember;
            Gizmos.DrawWireCube(transform.position, area);
        }
    }
}
