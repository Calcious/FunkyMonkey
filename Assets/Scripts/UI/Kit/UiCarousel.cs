using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Browses a row left and right while one button keeps the focus: keys and pad through that button,
    /// the mouse through the wheel, two arrows and the items themselves. Wraps around.
    /// </summary>
    public sealed class UiCarousel
    {
        private readonly int count;
        private readonly Action changed;
        public int Index { get; private set; }
        /// <summary>Set false once a choice was made.</summary>
        public bool Enabled { get; set; } = true;

        public UiCarousel(int count, int start, Action changed) { this.count = count; Index = start; this.changed = changed; }

        public bool Browse(int by) => count > 1 && Select(((Index + by) % count + count) % count);

        public bool Select(int index)
        {
            if (!Enabled || index == Index || index < 0 || index >= count) return false;
            Index = index;
            UiSignals.PlaySound(UiSignals.SoundMove);
            changed();
            return true;
        }

        public void Drive(UiControl button) => button.MoveOverride = direction =>
        {
            if (direction != MoveDirection.Left && direction != MoveDirection.Right) return false;
            Browse(direction == MoveDirection.Left ? -1 : 1);
            return true;
        };

        /// <summary>Arrows on both sides of a row. None are drawn for a single item.</summary>
        public void AddArrows(Transform parent, UiRect row)
        {
            if (count < 2) return;
            Arrow(parent, "arrow_left", new UiRect(row.X - 34, row.Y, 28, row.H), -1);
            Arrow(parent, "arrow_right", new UiRect(row.Right + 6, row.Y, 28, row.H), 1);
        }

        private void Arrow(Transform parent, string sprite, UiRect r, int by)
        {
            RectTransform target = UiKit.Group(parent, sprite, r);
            Image picture = UiKit.Icon(target, sprite, new UiRect(0, 0, r.W, r.H));
            UiClick.Add(target.gameObject, () => Browse(by), on => picture.rectTransform.anchoredPosition += new Vector2(on ? by * 2 : by * -2, 0f));
        }

        /// <summary>Call every frame while the screen has the input.</summary>
        public void PollWheel()
        {
            float wheel = Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;
            if (wheel != 0f) Browse(wheel > 0f ? -1 : 1);
        }
    }
}
