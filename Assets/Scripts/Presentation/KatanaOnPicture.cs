using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey
{
    /// <summary>The worn katana over a picture of Funky in a menu: the mirror, the finishing screen. One object for one picture; call Show after its sprite has changed.</summary>
    public sealed class KatanaOnPicture
    {
        private const float Margin = 24f;
        private readonly Image funky;
        private readonly RawImage over;
        private readonly Material material;

        public KatanaOnPicture(Image funky)
        {
            this.funky = funky;
            var shader = Resources.Load<Shader>(KatanaFrames.Folder + "KatanaBlade");
            if (funky == null || shader == null || KatanaFrames.Load() == null) return;
            material = new Material(shader) { name = "Katana On Picture", hideFlags = HideFlags.DontSave };
            var go = new GameObject("Katana", typeof(RectTransform)) { layer = funky.gameObject.layer };
            go.transform.SetParent(funky.transform, false);
            over = go.AddComponent<RawImage>();
            over.raycastTarget = false;
            over.maskable = false;   // the shader knows no stencil
            over.texture = Texture2D.whiteTexture;   // never seen, but RawImage asks for one
            over.material = material;
            over.enabled = false;
        }

        /// <summary>True when a sword is drawn now.</summary>
        public bool Shown => over != null && over.enabled;

        /// <param name="set">The pictures his sprite comes from.</param>
        /// <param name="katanaId">Unknown or null: Funky's own.</param>
        public void Show(SpriteAnimSet set, string katanaId)
        {
            if (over == null) return;
            KatanaFrames frames = KatanaFrames.Load();
            Sprite sprite = funky.sprite;
            bool shown = funky.enabled && frames.TryFind(set, sprite, out KatanaPose _);
            over.enabled = shown;
            if (!shown) return;
            frames.TryFind(set, sprite, out KatanaPose pose);
            bool shoulder = pose.Shouldered;
            pose = pose.Plain(out float longer);
            BladeView view = longer > 0f ? BladeView.Now : null;
            float length = view != null ? pose.Tip * Mathf.Lerp(1f, view.Length, longer) : pose.Tip;
            KatanaLook look = frames.Look(Katanas.Find(katanaId)?.Art);
            Rect rect = sprite.rect;

            RectTransform place = over.rectTransform;
            place.anchorMin = new Vector2(-Margin / rect.width, -Margin / rect.height);
            place.anchorMax = new Vector2(1f + Margin / rect.width, 1f + Margin / rect.height);
            place.offsetMin = place.offsetMax = Vector2.zero;
            over.uvRect = new Rect(-Margin, rect.height + Margin, rect.width + Margin * 2f, -(rect.height + Margin * 2f));   // pixels of the frame, from the top

            bool calm = PresentationSettings.ReducedFlashing;
            Vector2 along = pose.Direction;
            material.SetTexture("_Sword", look.Sword);
            material.SetTexture("_Body", sprite.texture);
            material.SetVector("_Frame", new Vector4(rect.x, rect.y, rect.width, rect.height));
            material.SetVector("_Hand", new Vector4(pose.Hand.x, pose.Hand.y, along.y, along.x));
            material.SetVector("_Blade", new Vector4(pose.Blade, pose.Mirrored ? -1f : 1f, length, calm ? -1f : look.Flicker));
            material.SetVector("_Hum", new Vector4(0f, Time.unscaledTime % 3600f * (calm ? 0.5f : 1f), KatanaTrail.Lights, calm ? 0f : 0.45f));
            material.SetVector("_Nature", new Vector4(calm ? 0f : look.Wild, look.Speed, 1.15f));
            material.SetVector("_Swing", view != null ? new Vector4(view.Body * longer, shoulder ? 0f : view.Fist, longer, shoulder ? 2f : 1f) : Vector4.zero);
            material.SetVector("_Flat", Vector4.zero);
            material.SetFloat("_Cut", 0f);
            material.SetFloat("_Rhythm", calm ? 0f : KatanaInHand.RhythmOf(look.Art));
            material.SetVector("_Near", look.Near.linear);
            material.SetVector("_Far", look.Far.linear);
            material.SetVector("_Line", look.Line.linear);
            material.SetVector("_Wire", look.Wire.linear);
            Color light = funky.color.linear;
            material.SetVector("_Tint", new Vector4(light.r, light.g, light.b, funky.color.a));
        }

        public void Destroy() { if (material != null) Object.Destroy(material); }
    }
}
