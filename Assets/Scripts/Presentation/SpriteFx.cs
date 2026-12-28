using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Pooled one-shot flipbooks. When the pool is full the oldest effect is reused.</summary>
    public class SpriteFx : MonoBehaviour
    {
        [Min(4)] public int capacity = 40;

        private sealed class Slot
        {
            public SpriteRenderer renderer;
            public VfxClip clip;
            public Transform follow;
            public Vector3 offset;
            public float time;
            public int serial;
        }

        private Slot[] slots;
        private VfxLibrary library;
        private int nextSerial;

        private void Awake() => Prepare();

        private void Prepare()
        {
            if (slots != null) return;
            library = VfxLibrary.Load();
            slots = new Slot[capacity];
            for (int i = 0; i < capacity; i++)
            {
                var go = new GameObject("Fx " + i);
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                if (library != null && library.effectMaterial != null) sr.sharedMaterial = library.effectMaterial;
                sr.enabled = false;
                slots[i] = new Slot { renderer = sr };
            }
        }

        /// <param name="facing">Negative mirrors the effect.</param>
        /// <param name="follow">The effect keeps its offset from this transform.</param>
        /// <param name="startFrame">Skips wind-up frames when the hit is already happening.</param>
        public void Play(string effect, Vector2 position, float facing = 1f, int order = FxOrder.Spark, Transform follow = null, int startFrame = 0)
        {
            Prepare();
            VfxClip clip = library != null ? library.Find(effect) : null;
            if (clip == null) return;

            Slot slot = slots[0];
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].clip == null) { slot = slots[i]; break; }
                if (slots[i].serial < slot.serial) slot = slots[i];
            }

            if (PresentationSettings.ReducedFlashing) startFrame = Mathf.Max(startFrame, clip.reducedStart);
            slot.clip = clip;
            slot.serial = ++nextSerial;
            slot.follow = follow;
            slot.offset = follow != null ? (Vector3)position - follow.position : (Vector3)position;
            slot.offset.z = 0f;
            slot.time = Mathf.Min(startFrame, clip.frames.Length - 1) / Mathf.Max(1f, clip.fps);
            slot.renderer.flipX = facing < 0f;
            slot.renderer.sortingOrder = order;
            slot.renderer.enabled = true;
            Show(slot);
        }

        public void StopAll()
        {
            if (slots == null) return;
            foreach (Slot slot in slots) Stop(slot);
        }

        private void LateUpdate()
        {
            float scaled = Time.deltaTime, unscaled = PixelMath.UnscaledDelta;
            for (int i = 0; i < slots.Length; i++)
            {
                Slot slot = slots[i];
                if (slot.clip == null) continue;
                slot.time += slot.clip.unscaled ? unscaled : scaled;
                Show(slot);
            }
        }

        private static void Show(Slot slot)
        {
            VfxClip clip = slot.clip;
            int frame = Mathf.FloorToInt(slot.time * clip.fps + 0.001f);
            if (clip.loop) frame %= clip.frames.Length;
            else if (frame >= clip.frames.Length) { Stop(slot); return; }

            slot.renderer.sprite = clip.frames[frame];
            Vector3 at = slot.offset;
            if (!ReferenceEquals(slot.follow, null))
            {
                if (slot.follow == null) { Stop(slot); return; }
                at.x += slot.follow.position.x;
                at.y += slot.follow.position.y;
            }
            slot.renderer.transform.position = PixelMath.Snap(at);
        }

        private static void Stop(Slot slot)
        {
            slot.clip = null;
            slot.follow = null;
            slot.renderer.enabled = false;
        }
    }
}
