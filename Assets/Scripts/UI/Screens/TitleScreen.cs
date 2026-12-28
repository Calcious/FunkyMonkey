using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Main menu. Add to an empty object in the MainMenu scene; it creates Options, Credits and the story itself.</summary>
    public sealed class TitleScreen : UiScreen
    {
        [Tooltip("The key art. It already contains the words FUNKY MONKEY.")]
        [SerializeField] private Sprite keyArt;

        private const float PanTime = 1.6f, PanDistance = 150f;
        private readonly List<UiControl> buttons = new List<UiControl>();
        private RectTransform art;
        private UiControl first;
        private float panTime;
        private bool leaving;

        private OptionsMenu options;
        private CreditsScreen credits;
        private StoryIntro story;
        private ConfirmDialog confirm;
        private const string PatchNotesText = "Patch Notes";
        private PatchNotesScreen patchNotes;
        private UiButton notesButton;

        protected override int Order => 10;
        protected override UiControl DefaultFocus => first;

        public Sprite KeyArt { set => keyArt = value; }

        private void Start()
        {
            options = gameObject.AddComponent<OptionsMenu>();
            credits = gameObject.AddComponent<CreditsScreen>();
            confirm = gameObject.AddComponent<ConfirmDialog>();
            patchNotes = gameObject.AddComponent<PatchNotesScreen>();
            patchNotes.Closed += ShowNewMarker;
            story = gameObject.AddComponent<StoryIntro>();
            story.Art = keyArt != null ? keyArt.texture : null;
            story.Finished += () => UiServices.Navigation.NewGame();
            Open();
        }

        protected override void Build()
        {
            if (keyArt != null) BuildArt(); else BuildFallback();
            var shade = UiKit.Node(Root, "Shade").gameObject.AddComponent<Image>();
            shade.sprite = UiTheme.Get("shade_down");
            shade.type = Image.Type.Tiled;
            shade.raycastTarget = false;
            RectTransform s = shade.rectTransform;
            s.anchorMin = Vector2.zero; s.anchorMax = new Vector2(1f, 0f); s.pivot = new Vector2(.5f, 0f);
            s.sizeDelta = new Vector2(0f, 160f); s.anchoredPosition = Vector2.zero;

            RectTransform left = UiKit.Frame(Root, Vector2.zero), right = UiKit.Frame(Root, new Vector2(1f, 0f));
            UiKit.Img(right, "banner_sub", UiLayout.Title.Subtitle);
            UiKit.Label(right, "Stylish Samurai", UiLayout.Title.Subtitle, Palette.Gold, TextAlign.Center, big: true);
            UiKit.Prompts(right).Add(PromptAction.Confirm, "Select");

            bool hasSave = UiServices.Progress.HasSave;
            var items = new List<(string, System.Action)> { ("New Game", OnNewGame) };
            if (hasSave) items.Add(("Continue", () => Leave(() => UiServices.Navigation.Continue())));
            items.Add(("Options", () => options.Open()));
            items.Add(("Controls", () => UiKit.Ensure<ControlsScreen>(gameObject).Open()));
            items.Add((PatchNotesText, () => patchNotes.Open()));
            items.Add(("Credits", () => credits.Open()));
            items.Add(("Quit", () => UiServices.Navigation.Quit()));
            UiRect row = UiLayout.Title.Items;
            for (int i = 0; i < items.Count; i++)
            {
                int y = UiLayout.Title.ItemsBottom - (items.Count - i) * UiLayout.Title.Step + UiLayout.Title.Step - row.H;
                buttons.Add(UiKit.Button(left, items[i].Item1, new UiRect(row.X, y, row.W, row.H), items[i].Item2));
            }
            UiKit.LinkColumn(buttons);
            notesButton = (UiButton)buttons.Find(b => ((UiButton)b).Text == PatchNotesText);
            ShowNewMarker();
            first = buttons[hasSave ? 1 : 0];
        }

        private void BuildArt()
        {
            UiKit.Fill(Root, Palette.Ink);
            TitleBackdrop live = TitleBackdrop.Create(Root);
            if (live != null) { art = live.Rect; return; }
            // The moving layers are missing: show the plain picture.
            var image = UiKit.Node(Root, "Key art").gameObject.AddComponent<Image>();
            image.sprite = keyArt;
            image.raycastTarget = false;
            art = image.rectTransform;
            art.anchorMin = new Vector2(0f, 1f); art.anchorMax = Vector2.one; art.pivot = new Vector2(.5f, 1f);
            art.sizeDelta = Vector2.zero;
            var fit = image.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.WidthControlsHeight;
            fit.aspectRatio = keyArt.rect.width / keyArt.rect.height;
        }

        private void BuildFallback()
        {
            Debug.LogWarning("TitleScreen: assign Assets/Sprites/UI/MainMenuBackground.png as key art.", this);
            UiKit.Backdrop(Root);
            UiKit.Label(UiKit.Frame(Root, new Vector2(.5f, 1f)), "Funky Monkey", new UiRect(0, 60, 640, 24), Palette.Magenta, TextAlign.Center, big: true);
        }

        protected override void OnOpened() => panTime = UiServices.Settings.ReducedFlashing ? PanTime : 0f;

        protected override void Update()
        {
            base.Update();
            if (!IsOpen || art == null) return;
            // The picture settles from the crew up to the title. The menu is usable from the start.
            panTime = Mathf.Min(PanTime, panTime + Time.unscaledDeltaTime);
            float left = 1f - panTime / PanTime;
            art.anchoredPosition = new Vector2(0f, PanDistance * left * left * left);
        }

        private void ShowNewMarker() { if (notesButton != null) notesButton.Badge = PatchNotesScreen.HasUnread ? "New" : ""; }

        private void OnNewGame()
        {
            if (UiServices.Progress.HasSave) confirm.Ask("Start a new game?\nYour current progress will be erased.", "Start over", "Keep it", () => Leave(story.Open));
            else Leave(story.Open);
        }

        private void Leave(System.Action action)
        {
            if (leaving) return;
            leaving = true;
            action();
        }

#if UNITY_EDITOR
        private void Reset() => OnValidate();
        private void OnValidate()
        {
            if (keyArt == null) keyArt = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/MainMenuBackground.png");
        }
#endif
    }
}
