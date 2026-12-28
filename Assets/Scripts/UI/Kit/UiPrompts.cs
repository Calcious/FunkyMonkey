using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Button hints for the last used device, right-aligned. Hints with an action can also be clicked.</summary>
    public sealed class UiPrompts : MonoBehaviour
    {
        private struct Item { public PromptAction Action; public string Text; public Action OnClick; }
        private readonly List<Item> items = new List<Item>();

        public UiPrompts Add(PromptAction action, string text, Action onClick = null)
        {
            items.Add(new Item { Action = action, Text = text, OnClick = onClick });
            Rebuild();
            return this;
        }

        public void Clear() { items.Clear(); Rebuild(); }

        private void OnEnable() { UiInput.KindChanged += Rebuild; Rebuild(); }
        private void OnDisable() => UiInput.KindChanged -= Rebuild;

        private void Rebuild()
        {
            UiKit.Clear(transform);
            UiTheme.EnsureLoaded();
            int x = UiLayout.Footer.W;
            for (int i = items.Count - 1; i >= 0; i--)
            {
                int textWidth = UiTheme.Body.Measure(items[i].Text), glyphWidth = GlyphWidth(items[i].Action), width = glyphWidth + 4 + textWidth;
                x -= width;
                RectTransform group = UiKit.Group(transform, items[i].Text, new UiRect(x, 0, width, 16));
                Glyph(group, items[i].Action, 0, 0);
                UiKit.Label(group, items[i].Text, new UiRect(glyphWidth + 4, 0, textWidth, 16), Palette.Cream);
                if (items[i].OnClick != null) group.gameObject.AddComponent<PromptClick>().Setup(items[i].OnClick);
                x -= 12;
            }
        }

        public static int GlyphWidth(PromptAction action) =>
            UiInput.GlyphName(action, UiInput.Kind) != null ? 16 : Mathf.Max(16, UiTheme.Body.Measure(UiInput.KeyName(action)) + 10);

        public static void Glyph(Transform parent, PromptAction action, int x, int y)
        {
            string sprite = UiInput.GlyphName(action, UiInput.Kind);
            int width = GlyphWidth(action);
            UiKit.Img(parent, sprite ?? "key", new UiRect(x, y, width, 16));
            if (sprite == null) UiKit.Label(parent, UiInput.KeyName(action), new UiRect(x, y, width, 13), Palette.Ink, TextAlign.Center).Shadow = false;
        }

        private sealed class PromptClick : MonoBehaviour, IPointerClickHandler
        {
            private Action action;
            public void Setup(Action onClick)
            {
                action = onClick;
                gameObject.AddComponent<Image>().color = Color.clear;
            }
            public void OnPointerClick(PointerEventData eventData) { if (eventData.button == PointerEventData.InputButton.Left) action(); }
        }
    }
}
