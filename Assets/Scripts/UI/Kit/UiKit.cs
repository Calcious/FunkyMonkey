using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Factory for every interface element. All rectangles are whole pixels, origin top-left of the parent.</summary>
    public static class UiKit
    {
        public static readonly Vector2 Center = new Vector2(.5f, .5f);

        public static RectTransform Canvas(Transform host, string name, int order, out CanvasGroup group)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
            go.layer = LayerMask.NameToLayer("UI");
            go.transform.SetParent(host, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = true;
            canvas.sortingOrder = order;
            go.AddComponent<UiPixelScaler>();
            group = go.GetComponent<CanvasGroup>();
            return (RectTransform)go.transform;
        }

        public static void EnsureEventSystem()
        {
            EventSystem system = EventSystem.current != null ? EventSystem.current : Object.FindFirstObjectByType<EventSystem>();
            if (system == null) system = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
            system.sendNavigationEvents = true;
            var module = system.GetComponent<InputSystemUIInputModule>();
            if (module == null)
            {
                foreach (BaseInputModule other in system.GetComponents<BaseInputModule>()) other.enabled = false;
                module = system.gameObject.AddComponent<InputSystemUIInputModule>();
            }
            if (module.actionsAsset == null) module.AssignDefaultActions();
            module.deselectOnBackgroundClick = false;
        }

        public static RectTransform Node(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = parent.gameObject.layer };
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        /// <summary>A 640x360 area pinned to one corner, edge or the centre, so wide screens keep the same coordinates.</summary>
        public static RectTransform Frame(Transform parent, Vector2 anchor)
        {
            RectTransform t = Node(parent, "Frame");
            t.anchorMin = t.anchorMax = t.pivot = anchor;
            t.sizeDelta = new Vector2(UiLayout.Width, UiLayout.Height);
            t.anchoredPosition = Vector2.zero;
            return t;
        }

        public static RectTransform Stretch(RectTransform t)
        {
            t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero;
            return t;
        }

        public static T Place<T>(T element, UiRect r) where T : Component
        {
            var t = (RectTransform)element.transform;
            t.anchorMin = t.anchorMax = t.pivot = new Vector2(0f, 1f);
            t.anchoredPosition = new Vector2(r.X, -r.Y);
            t.sizeDelta = new Vector2(r.W, r.H);
            return element;
        }

        public static RectTransform Group(Transform parent, string name, UiRect r) => Place(Node(parent, name), r);

        public static Image Img(Transform parent, string sprite, UiRect r, Color? tint = null)
        {
            var image = Node(parent, sprite).gameObject.AddComponent<Image>();
            SetSprite(image, UiTheme.Get(sprite));
            image.color = tint ?? Color.white;
            image.raycastTarget = false;
            return Place(image, r);
        }

        public static void SetSprite(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.type = sprite != null && sprite.border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
        }

        /// <summary>Unscaled sprite centred in a box.</summary>
        public static Image Icon(Transform parent, Sprite sprite, UiRect box, Color? tint = null)
        {
            var image = Node(parent, "Icon").gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            image.color = tint ?? Color.white;
            SetIcon(image, sprite, box);
            return image;
        }

        public static Image Icon(Transform parent, string sprite, UiRect box, Color? tint = null) => Icon(parent, UiTheme.Get(sprite), box, tint);

        public static void SetIcon(Image image, Sprite sprite, UiRect box)
        {
            image.sprite = sprite;
            image.enabled = sprite != null;
            if (sprite != null) Place(image, Centered(sprite, box));
        }

        /// <summary>The sprite's own size, centred in a box.</summary>
        public static UiRect Centered(Sprite sprite, UiRect box)
        {
            int w = Mathf.RoundToInt(sprite.rect.width), h = Mathf.RoundToInt(sprite.rect.height);
            return new UiRect(box.X + (box.W - w) / 2, box.Y + (box.H - h) / 2, w, h);
        }

        public static Image Fill(Transform parent, Color color)
        {
            var image = Node(parent, "Fill").gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            Stretch(image.rectTransform);
            return image;
        }

        public static void Backdrop(Transform root) => Backdrop(root, UiTheme.Backdrop);

        public static void Backdrop(Transform root, Texture2D picture)
        {
            Fill(root, Palette.Ink);
            var image = Node(root, "Backdrop").gameObject.AddComponent<RawImage>();
            image.texture = picture;
            image.raycastTarget = false;
            RectTransform t = image.rectTransform;
            t.anchorMin = t.anchorMax = t.pivot = Center;
            t.sizeDelta = new Vector2(picture.width, picture.height);
        }

        /// <summary>Panel whose colour slab hangs 3 px outside the lower right, like a misregistered print.</summary>
        public static Image Panel(Transform parent, UiRect r) => Img(parent, "panel_gold", new UiRect(r.X, r.Y, r.W + 3, r.H + 3));

        public static PixelText Label(Transform parent, string text, UiRect r, Color color, TextAlign h = TextAlign.Start, TextAlign v = TextAlign.Center, bool big = false, bool wrap = false)
        {
            var label = Node(parent, "Text").gameObject.AddComponent<PixelText>();
            label.raycastTarget = false;
            label.color = color;
            label.Setup(text, big, h, v, wrap);
            return Place(label, r);
        }

        public static void Heading(Transform parent, string text)
        {
            UiTheme.EnsureLoaded();
            UiRect r = UiLayout.Heading;
            Img(parent, "banner_ink", new UiRect(r.X, r.Y, UiTheme.Display.Measure(text) + 40, r.H));
            Label(parent, text, new UiRect(r.X + 18, r.Y, 600, r.H), Palette.Gold, big: true);
        }

        public static UiButton Button(Transform parent, string text, UiRect r, System.Action onSubmit, bool centered = false)
        {
            var button = Group(parent, "Button " + text, r).gameObject.AddComponent<UiButton>();
            button.Build(text, r, centered);
            button.Submitted += onSubmit;
            return button;
        }

        public static T Ensure<T>(GameObject host) where T : Component => host.TryGetComponent(out T found) ? found : host.AddComponent<T>();

        public static void Clear(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--) Remove(parent.GetChild(i).gameObject);
        }

        public static void Remove(GameObject go)
        {
            go.SetActive(false); // Destroy waits for the end of the frame
            if (Application.isPlaying) Object.Destroy(go); else Object.DestroyImmediate(go);
        }

        public static UiPrompts Prompts(Transform parent)
        {
            var prompts = Group(parent, "Prompts", UiLayout.Footer).gameObject.AddComponent<UiPrompts>();
            return prompts;
        }

        /// <summary>Up/down links with wrap-around. Left and right stay put unless set elsewhere.</summary>
        public static void LinkColumn(IReadOnlyList<UiControl> items)
        {
            for (int i = 0; i < items.Count; i++)
                items[i].Link(items[(i + items.Count - 1) % items.Count], items[(i + 1) % items.Count], null, null);
        }

        public static void LinkGrid(IReadOnlyList<UiControl> items, int columns)
        {
            int rows = items.Count / columns;
            for (int i = 0; i < items.Count; i++)
            {
                int x = i % columns, y = i / columns;
                items[i].Link(items[(y + rows - 1) % rows * columns + x], items[(y + 1) % rows * columns + x],
                    items[y * columns + (x + columns - 1) % columns], items[y * columns + (x + 1) % columns]);
            }
        }
    }
}
