using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FunkyMonkey.UI
{
    /// <summary>Tells where on the screen the mouse clicked, for things that stand in the world behind a menu.</summary>
    public sealed class UiPoint : MonoBehaviour, IPointerClickHandler
    {
        private Action<Vector2> clicked;

        public static UiPoint Add(GameObject target, Action<Vector2> onClick)
        {
            UiClick.Add(target, () => { });   // makes it something the mouse can meet
            var point = target.AddComponent<UiPoint>();
            point.clicked = onClick;
            return point;
        }

        public void OnPointerClick(PointerEventData eventData) { if (eventData.button == PointerEventData.InputButton.Left) clicked(eventData.position); }
    }
}
