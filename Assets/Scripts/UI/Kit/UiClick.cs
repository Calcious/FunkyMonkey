using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>A mouse target that never takes the focus: button hints, carousel items and their arrows.</summary>
    public sealed class UiClick : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private Action clicked;
        private Action<bool> hovered;

        /// <param name="onHover">Optional: true when the pointer arrives, false when it leaves.</param>
        public static UiClick Add(GameObject target, Action onClick, Action<bool> onHover = null)
        {
            var click = target.AddComponent<UiClick>();
            click.clicked = onClick;
            click.hovered = onHover;
            var area = target.AddComponent<Image>();
            area.color = Color.clear;
            return click;
        }

        public void OnPointerClick(PointerEventData eventData) { if (eventData.button == PointerEventData.InputButton.Left) clicked(); }
        public void OnPointerEnter(PointerEventData eventData) => hovered?.Invoke(true);
        public void OnPointerExit(PointerEventData eventData) => hovered?.Invoke(false);
    }
}
