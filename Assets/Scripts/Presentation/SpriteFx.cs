using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Pooled one-shot flipbooks. When the pool is full the oldest effect is reused.</summary>
    public class SpriteFx : MonoBehaviour
    {
        [Min(4)] public int capacity = 72;
        /// <summary>Everything here goes on while the world stands still for a Remix Attack.</summary>
        public bool OnStage { get; set; }
        /// <summary>Set while the slash of one of Funky's moves is played: it leaves room for his blade.</summary>
        public BladeView Swing { get; set; }

        private sealed class Slot
        {
            public SpriteRenderer renderer;
            public VfxClip clip;
            public Transform follow;
            public Vector3 offset;
            public Vector3 velocity;
            public float time, left;   // left only counts for clips drawn as a loop
            public int serial;
            public BladeView view;
            public SlashShape shape;
            public float began;
        }

        private Slot[] slots;
        private VfxLibrary library;
        private int nextSerial;
        private Material arcMaterial;
        private MaterialPropertyBlock arcBlock;
        private static readonly int FrameId = Shader.PropertyToID("_Frame"), ShapeId = Shader.PropertyToID("_Shape"), FadeId = Shader.PropertyToID("_Fade");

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
        /// <param name="tint">For sheets drawn in greys, such as the shield.</param>
        /// <param name="seconds">How long a clip drawn as a loop stays. One round if left out, so nothing played here can stay for good.</param>
        /// <param name="velocity">Moves the effect, in units per second.</param>
        /// <param name="angle">Turns the effect, in degrees.</param>
        /// <param name="scale">Whole numbers keep the pixels square.</param>
        public void Play(string effect, Vector2 position, float facing = 1f, int order = FxOrder.Spark, Transform follow = null, int startFrame = 0, Color? tint = null, float seconds = 0f, Vector2 velocity = default, float angle = 0f, float scale = 1f)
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
            slot.left = seconds > 0f ? seconds : clip.frames.Length / Mathf.Max(1f, clip.fps);
            slot.velocity = velocity;
            slot.renderer.flipX = facing < 0f;
            slot.renderer.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            slot.renderer.transform.localScale = new Vector3(scale, scale, 1f);
            slot.renderer.sortingOrder = order;
            slot.renderer.color = tint ?? Color.white;
            slot.renderer.enabled = true;
            Dress(slot, effect, order);
            Show(slot);
        }

        /// <summary>A slash or a mark gets the material that leaves room for the blade; everything else gets the plain one back.</summary>
        private void Dress(Slot slot, string effect, int order)
        {
            SlashShape shape = Swing != null ? SlashShape.Of(effect) : default;
            bool special = Swing != null && (order == FxOrder.Slash || shape.Mark);
            if (special && arcMaterial == null)
            {
                var shader = Resources.Load<Shader>(KatanaFrames.Folder + "SlashArc");
                if (shader != null) arcMaterial = new Material(shader) { name = "Slash Arc" };
                arcBlock = new MaterialPropertyBlock();
            }
            special &= arcMaterial != null;
            if (!special)
            {
                if (slot.view == null) return;
                slot.view = null;
                slot.renderer.sharedMaterial = library.effectMaterial;
                slot.renderer.SetPropertyBlock(null);
                slot.renderer.flipY = false;
                return;
            }
            slot.view = Swing;
            slot.shape = shape;
            slot.began = slot.time;
            slot.renderer.sharedMaterial = arcMaterial;
            slot.renderer.flipY = shape.Upside;
        }

        private void OnDestroy() { if (arcMaterial != null) Destroy(arcMaterial); }

        /// <summary>Bright at the start, then in clear steps to nothing. False: it is over.</summary>
        private bool Fade(Slot slot, ref int frame)
        {
            BladeView view = slot.view;
            float age = slot.time - slot.began, share = age / view.ArcSeconds, strength, gone = 0f;
            int way = slot.shape.Way;
            if (slot.shape.Mark) strength = view.MarkStrength;
            else if (way != 0)
            {
                // one full sweep that runs out from its tail towards the blade
                if (share >= 1f) return false;
                frame = Mathf.Min(frame, 1);
                strength = view.ArcStrength * (share < 0.35f ? 1f : share < 0.65f ? 0.75f : 0.5f);
                gone = Mathf.Clamp01((share - 0.15f) / 0.85f);
            }
            else strength = view.ArcStrength * (share < 0.4f ? 1f : share < 1f ? 0.8f : 0.6f);
            Rect rect = slot.clip.frames[frame].rect;
            arcBlock.Clear();
            arcBlock.SetTexture("_MainTex", slot.clip.frames[frame].texture);
            arcBlock.SetVector(FrameId, new Vector4(rect.x, rect.y, rect.width, rect.height));
            arcBlock.SetVector(ShapeId, new Vector4(slot.shape.Middle.x, slot.shape.Middle.y, way != 0 ? view.ArcPixels : 0f, slot.shape.Mark ? 1f : 0f));
            arcBlock.SetVector(FadeId, new Vector4(strength, gone, slot.renderer.flipX ? way : -way, view.Gap));
            slot.renderer.SetPropertyBlock(arcBlock);
            return true;
        }

        /// <summary>First frame to use when a bright flash is not allowed right now.</summary>
        public int CalmStart(string effect)
        {
            Prepare();
            VfxClip clip = library != null ? library.Find(effect) : null;
            return clip != null ? clip.reducedStart : 0;
        }

        /// <summary>Which picture of an effect is on the screen now, and where.</summary>
        public bool Playing(string effect, out int frame, out Vector3 at, out bool mirrored)
        {
            frame = 0; at = default; mirrored = false;
            if (slots == null) return false;
            foreach (Slot slot in slots)
            {
                if (slot.clip == null || slot.clip.name != effect || !slot.renderer.enabled) continue;
                frame = System.Array.IndexOf(slot.clip.frames, slot.renderer.sprite);
                at = slot.renderer.transform.position;
                mirrored = slot.renderer.flipX;
                return frame >= 0;
            }
            return false;
        }

        /// <summary>Ends every copy of one effect.</summary>
        public void Stop(string effect)
        {
            if (slots == null) return;
            foreach (Slot slot in slots) if (slot.clip != null && slot.clip.name == effect) Stop(slot);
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
                float dt = OnStage ? PixelMath.ShowDelta : slot.clip.unscaled ? unscaled : scaled;
                slot.time += dt;
                slot.offset += slot.velocity * dt;
                slot.left -= dt;
                if (slot.clip.loop && slot.left <= 0f) { Stop(slot); continue; }
                Show(slot);
            }
        }

        private void Show(Slot slot)
        {
            VfxClip clip = slot.clip;
            int frame = Mathf.FloorToInt(slot.time * clip.fps + 0.001f);
            if (clip.loop) frame %= clip.frames.Length;
            else if (frame >= clip.frames.Length) { Stop(slot); return; }

            if (slot.view != null && !Fade(slot, ref frame)) { Stop(slot); return; }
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

        /// <summary>Ends everything that follows this one.</summary>
        public void StopFollowing(Transform whom)
        {
            if (slots == null) return;
            foreach (Slot slot in slots) if (slot.clip != null && slot.follow == whom) Stop(slot);
        }

        private static void Stop(Slot slot)
        {
            slot.clip = null;
            slot.follow = null;
            slot.renderer.enabled = false;
        }
    }
}
