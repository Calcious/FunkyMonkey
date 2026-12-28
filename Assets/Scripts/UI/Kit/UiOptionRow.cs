using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>One settings row: a name, a control and its value in words. Left and right change it on every device.</summary>
    public abstract class UiOptionRow : UiControl
    {
        protected const int ControlX = 170;
        private Image highlight, arrow;
        private PixelText title;
        protected PixelText ValueText;

        protected void BuildRow(string text, UiRect r)
        {
            AddHitArea();
            highlight = UiKit.Img(transform, "strip_ink", new UiRect(0, 1, r.W, 22));
            arrow = UiKit.Img(transform, "arrow_right", new UiRect(10, 6, 7, 11));
            title = UiKit.Label(transform, text, new UiRect(24, 0, 145, r.H), Palette.Cream);
        }

        protected override void Refresh()
        {
            if (title == null) return;
            highlight.enabled = arrow.enabled = Focused;
            title.color = Focused ? Palette.Gold : Palette.Cream;
        }
    }

    public sealed class UiSlider : UiOptionRow, IDragHandler, IPointerDownHandler
    {
        private const int TrackWidth = 140, Travel = 136;
        private const float Step = .1f;
        private RectTransform track;
        private Image fill, knob;
        private float value;
        public event Action<float> Changed;

        public void Build(string text, UiRect r, float start)
        {
            BuildRow(text, r);
            track = UiKit.Img(transform, "track", new UiRect(ControlX, 8, TrackWidth, 8)).rectTransform;
            fill = UiKit.Img(transform, "track_fill", new UiRect(ControlX + 2, 10, Travel, 4));
            knob = UiKit.Img(transform, "knob", new UiRect(ControlX, 4, 12, 16));
            ValueText = UiKit.Label(transform, "", new UiRect(318, 0, 44, r.H), Palette.Cream, TextAlign.End);
            value = Mathf.Clamp01(start);
            Refresh();
        }

        public override void OnMove(AxisEventData eventData)
        {
            if (eventData.moveDir == MoveDirection.Left) Set(Mathf.Round((value - Step) * 10f) / 10f);
            else if (eventData.moveDir == MoveDirection.Right) Set(Mathf.Round((value + Step) * 10f) / 10f);
            else base.OnMove(eventData);
        }

        public override void OnPointerDown(PointerEventData eventData) { base.OnPointerDown(eventData); FromPointer(eventData); }
        public void OnDrag(PointerEventData eventData) => FromPointer(eventData);

        private void FromPointer(PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left || !IsInteractable()) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(track, e.pressPosition, e.pressEventCamera, out Vector2 press) || press.x < -8f || press.x > TrackWidth + 8f) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(track, e.position, e.pressEventCamera, out Vector2 now)) Set(Mathf.Round(now.x / TrackWidth * 20f) / 20f);
        }

        private void Set(float next)
        {
            next = Mathf.Clamp01(next);
            if (Mathf.Approximately(next, value)) return;
            value = next;
            Refresh();
            Changed?.Invoke(value);
            UiSignals.PlaySound(UiSignals.SoundAdjust); // after the change, so the tick is heard at the new volume
        }

        protected override void Confirm() { } // nothing to confirm: a slider is changed by moving it

        protected override void Refresh()
        {
            base.Refresh();
            if (knob == null) return;
            int px = Mathf.RoundToInt(Travel * value);
            UiKit.Place(fill, new UiRect(ControlX + 2, 10, px, 4));
            fill.enabled = px > 0;
            fill.color = Focused ? Palette.Magenta : Palette.BrightTeal;
            UiKit.Place(knob, new UiRect(ControlX - 4 + px, 4, 12, 16));
            ValueText.Text = Mathf.RoundToInt(value * 100f) + "%";
        }
    }

    public sealed class UiToggle : UiOptionRow
    {
        private Image box;
        private bool on;
        public event Action<bool> Changed;

        public void Build(string text, UiRect r, bool start)
        {
            BuildRow(text, r);
            box = UiKit.Img(transform, "toggle_off", new UiRect(ControlX, 4, 36, 16));
            ValueText = UiKit.Label(transform, "", new UiRect(ControlX + 44, 0, 40, r.H), Palette.Cream);
            on = start;
            Refresh();
        }

        public override void OnMove(AxisEventData eventData)
        {
            if (eventData.moveDir == MoveDirection.Left) { if (on) Confirm(); }
            else if (eventData.moveDir == MoveDirection.Right) { if (!on) Confirm(); }
            else base.OnMove(eventData);
        }

        protected override void Confirm()
        {
            on = !on;
            Refresh();
            Changed?.Invoke(on);
            base.Confirm();
        }

        protected override void Refresh()
        {
            base.Refresh();
            if (box == null) return;
            box.sprite = UiTheme.Get(on ? "toggle_on" : "toggle_off");
            ValueText.Text = on ? "On" : "Off";
        }
    }
}
