using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>A looping effect that hangs on a fighter for as long as something is true, such as a charge or a poison.</summary>
    public class AuraFx : MonoBehaviour
    {
        private SpriteRenderer picture;
        private VfxClip clip, calm;   // the calm one is optional, for Reduced Flashing
        private string shown;
        private Transform follow;
        private float time;
        private Vector2 offset;

        public bool Active => picture != null && picture.enabled;

        public static AuraFx Create(Transform parent, string label)
        {
            var go = new GameObject(label);
            go.transform.SetParent(parent, false);
            var aura = go.AddComponent<AuraFx>();
            aura.picture = go.AddComponent<SpriteRenderer>();
            VfxLibrary library = VfxLibrary.Load();
            if (library != null && library.effectMaterial != null) aura.picture.sharedMaterial = library.effectMaterial;
            aura.picture.enabled = false;
            return aura;
        }

        /// <summary>Call every frame it should be seen; starts on the first call.</summary>
        public void Show(string effect, Transform target, Vector2 shift, int order, float alpha = 1f, bool mirrored = false)
        {
            if (shown != effect)
            {
                shown = effect;
                VfxLibrary library = VfxLibrary.Load();
                clip = library != null ? library.Find(effect) : null;
                calm = library != null ? library.Find(effect + "_calm") : null;
            }
            if (clip == null || target == null) { Hide(); return; }
            if (!picture.enabled) time = 0f;
            follow = target;
            offset = shift;
            picture.enabled = true;
            picture.flipX = mirrored;
            picture.sortingOrder = order;
            picture.color = new Color(1f, 1f, 1f, alpha);
        }

        public void Hide() { if (picture != null) picture.enabled = false; }

        private void LateUpdate()
        {
            if (picture == null || !picture.enabled) return;
            if (follow == null) { Hide(); return; }
            time += Time.deltaTime;
            VfxClip now = calm != null && PresentationSettings.ReducedFlashing ? calm : clip;
            picture.sprite = now.frames[Mathf.FloorToInt(time * now.fps) % now.frames.Length];
            picture.transform.position = PixelMath.Snap((Vector3)((Vector2)follow.position + offset));
        }
    }
}
