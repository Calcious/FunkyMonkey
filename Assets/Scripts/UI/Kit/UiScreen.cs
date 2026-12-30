using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Base for every screen. Builds its own canvas on first use, runs on unscaled time, and while open
    /// takes its place on a stack: only the top modal screen receives input, and focus returns when it closes.
    /// </summary>
    public abstract class UiScreen : MonoBehaviour
    {
        private static readonly List<UiScreen> stack = new List<UiScreen>();
        private static int lastClosedFrame = -10;
        private static bool cursorSet;

        private CanvasGroup group;
        private GameObject focus;
        private UiTermCard termCard;
        private float openedAt;
        private int openedFrame;

        protected RectTransform Root { get; private set; }
        /// <summary>Centred 640x360 area that holds the layout.</summary>
        protected RectTransform Frame { get; private set; }

        protected abstract int Order { get; }
        protected virtual bool Modal => true;
        /// <summary>What is saved here can be seen here, so the "Game saved" note would only cover something.</summary>
        protected virtual bool ShowsItsSaves => false;
        public static bool SavesAreShown => stack.Exists(s => s != null && s.ShowsItsSaves);
        /// <summary>Seconds before a new screen accepts input, so a mashed attack cannot dismiss it.</summary>
        protected virtual float InputGuard => 0f;
        /// <summary>Seconds to fade in.</summary>
        protected virtual float FadeTime => .12f;
        protected virtual UiControl DefaultFocus => null;

        /// <summary>Explains the words this screen lights up.</summary>
        public UiTermCard TermCard => termCard;

        public bool IsOpen { get; private set; }
        public event Action Closed;
        protected bool IsTop => IsOpen && stack.Count > 0 && stack[stack.Count - 1] == this;
        protected bool Ready => Time.unscaledTime >= openedAt + InputGuard && Time.frameCount > openedFrame;

        /// <summary>True while a menu owns the input. Player input should be ignored, including the frame a menu closes.</summary>
        public static bool BlocksGameplay => stack.Count > 0 || Time.frameCount <= lastClosedFrame + 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { stack.Clear(); lastClosedFrame = -10; cursorSet = false; }

        protected abstract void Build();
        protected virtual void OnOpened() { }
        protected virtual void OnClosed() { }
        protected virtual void OnBack() { }

        private void EnsureBuilt()
        {
            if (Root != null) return;
            UiTheme.EnsureLoaded();
            Root = UiKit.Canvas(transform, GetType().Name, Order, out CanvasGroup g);
            group = g;
            Frame = UiKit.Frame(Root, UiKit.Center);
            termCard = UiTermCard.Create(Root, Frame);
            Build();
            Root.gameObject.SetActive(false);
        }

        public void Open()
        {
            if (IsOpen) return;
            EnsureBuilt();
            IsOpen = true;
            openedAt = Time.unscaledTime;
            openedFrame = Time.frameCount;
            focus = null;
            Root.gameObject.SetActive(true);
            group.alpha = 0f;
            group.interactable = group.blocksRaycasts = false;
            if (Modal)
            {
                UiKit.EnsureEventSystem();
                stack.RemoveAll(s => s == null); // destroyed without closing, as edit-mode tests do
                if (stack.Count > 0) stack[stack.Count - 1].Suspend();
                stack.Add(this);
                EventSystem.current?.SetSelectedGameObject(null);
                ApplyCursor();
            }
            OnOpened();
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            if (termCard != null) termCard.Hide();
            if (Root != null) Root.gameObject.SetActive(false);
            if (Modal)
            {
                stack.Remove(this);
                lastClosedFrame = Time.frameCount;
                ApplyCursor();
            }
            OnClosed();
            Closed?.Invoke();
        }

        protected virtual void OnDestroy()
        {
            if (stack.Remove(this)) lastClosedFrame = Time.frameCount;
        }

        private void Suspend()
        {
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (selected != null && selected.transform.IsChildOf(Root)) focus = selected;
            group.interactable = group.blocksRaycasts = false;
            termCard.Hide();
        }

        /// <summary>Explains the next lit up word on this screen; after the last one the card closes.</summary>
        protected void NextTerm() { if (termCard.Step()) UiSignals.PlaySound(UiSignals.SoundMove); }

        protected void Focus(UiControl control)
        {
            focus = control != null ? control.gameObject : null;
            if (IsTop && Ready && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(focus);
        }

        protected virtual void Update()
        {
            if (!IsOpen) return;
            UiInput.Poll();
            group.alpha = Mathf.MoveTowards(group.alpha, 1f, FadeTime > 0f ? Time.unscaledDeltaTime / FadeTime : 1f);
            if (!Modal || !IsTop) return;
            if (!Ready) return;
            if (!group.interactable) group.interactable = group.blocksRaycasts = true;
            Cursor.visible = UiInput.PointerLast;
            KeepFocus();
            if (UiInput.TakeTerms()) NextTerm();
            if (UiInput.TakeBack())
            {
                if (termCard.Unpin()) UiSignals.PlaySound(UiSignals.SoundBack); else OnBack();
            }
        }

        // Clicking empty space, losing a device or closing a child screen must never leave a pad player without a highlight.
        private void KeepFocus()
        {
            EventSystem system = EventSystem.current;
            if (system == null) return;
            GameObject selected = system.currentSelectedGameObject;
            if (selected != null && selected.activeInHierarchy && selected.transform.IsChildOf(Root)) { focus = selected; return; }
            if (focus == null || !focus.activeInHierarchy) focus = DefaultFocus != null ? DefaultFocus.gameObject : null;
            if (focus != null) system.SetSelectedGameObject(focus);
        }

        private static void ApplyCursor()
        {
            if (!cursorSet)
            {
                cursorSet = true;
                var pointer = Resources.Load<Texture2D>("UI/cursor_pointer");
                if (pointer != null) Cursor.SetCursor(pointer, Vector2.zero, CursorMode.Auto);
            }
            Cursor.visible = stack.Count > 0 && UiInput.PointerLast;
        }
    }
}
