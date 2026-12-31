using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Focusable element. The pointer moves the same focus the keyboard and gamepad use, so there is only ever one highlight.
    /// A locked control can still be focused and read; confirming it only plays the refusal sound.
    /// </summary>
    public abstract class UiControl : Selectable, ISubmitHandler, IPointerClickHandler
    {
        public event Action Submitted;
        /// <summary>Confirmed while locked.</summary>
        public event Action Denied;
        public event Action FocusGained;

        private bool locked;
        public bool Locked { get => locked; set { locked = value; Refresh(); } }
        public bool Focused { get; private set; }
        /// <summary>Audio id played when confirmed.</summary>
        public string ConfirmSound { get; set; } = UiSignals.SoundConfirm;

        protected override void Awake()
        {
            base.Awake();
            transition = Transition.None;
        }

        /// <summary>Invisible target that makes the whole rectangle clickable.</summary>
        protected void AddHitArea()
        {
            var hit = gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            hit.raycastTarget = true;
            targetGraphic = hit;
        }

        public void Link(Selectable up, Selectable down, Selectable left, Selectable right) =>
            navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = up, selectOnDown = down, selectOnLeft = left, selectOnRight = right };

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            if (Focused) return;
            Focused = true;
            Refresh();
            if (eventData is AxisEventData || eventData is PointerEventData) UiSignals.PlaySound(UiSignals.SoundMove);
            FocusGained?.Invoke();
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            Focused = false;
            Refresh();
        }

        /// <summary>While true the pointer has to click to take the focus; passing over does nothing.</summary>
        public bool IgnoresHover { get; set; }

        /// <summary>Lets a scrolling list use a direction before the focus moves. Return true when it was used.</summary>
        public Func<MoveDirection, bool> MoveOverride { get; set; }

        public override void OnMove(AxisEventData eventData)
        {
            if (MoveOverride == null || !MoveOverride(eventData.moveDir)) base.OnMove(eventData);
        }

        protected override void OnEnable() { base.OnEnable(); Refresh(); }

        protected override void OnDisable()
        {
            Focused = false;
            base.OnDisable();
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            if (!IgnoresHover && IsInteractable() && EventSystem.current != null && EventSystem.current.currentSelectedGameObject != gameObject)
                EventSystem.current.SetSelectedGameObject(gameObject, eventData);
        }

        public void OnSubmit(BaseEventData eventData) => TrySubmit();

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) TrySubmit();
        }

        private void TrySubmit()
        {
            if (!IsActive() || !IsInteractable()) return;
            if (locked) { UiSignals.PlaySound(UiSignals.SoundDenied); Denied?.Invoke(); return; }
            Confirm();
        }

        protected virtual void Confirm()
        {
            UiSignals.PlaySound(ConfirmSound);
            Submitted?.Invoke();
        }

        protected abstract void Refresh();
    }
}
