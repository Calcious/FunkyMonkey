using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>A single button hint that follows the last used device and can be dimmed.</summary>
    public sealed class UiKeyHint : MonoBehaviour
    {
        private const float DimAlpha = .35f;
        private CanvasGroup group;
        private PromptAction action;

        public static UiKeyHint Create(Transform parent, PromptAction action, UiRect r)
        {
            var hint = UiKit.Group(parent, "Hint " + action, r).gameObject.AddComponent<UiKeyHint>();
            hint.group = hint.gameObject.AddComponent<CanvasGroup>();
            hint.group.blocksRaycasts = false;
            hint.action = action;
            hint.Rebuild();
            return hint;
        }

        public bool Dimmed { set => group.alpha = value ? DimAlpha : 1f; }

        private void OnEnable() { UiInput.KindChanged += Rebuild; if (group != null) Rebuild(); }
        private void OnDisable() => UiInput.KindChanged -= Rebuild;

        private void Rebuild()
        {
            UiKit.Clear(transform);
            UiGlyph.Draw(transform, ControlsGuide.Hint(action, UiInput.Kind), UiInput.Kind, 0, 0);
        }
    }
}
