using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Shows a Remix Attack: black bars close to a wide picture, the scene plays, and the blow bursts across it.
    /// RemixPerformance keeps the time and may jump ahead, so the burst waits for its event. Without cinematics
    /// there is only a streak of light and the name.
    /// </summary>
    public sealed class RemixCinema : UiScreen
    {
        private const float BarsClose = .25f, BreathLength = .5f, BarsOpen = .2f, ShortLength = .9f, StreakTime = .3f; // seconds
        private const float FlashTime = .14f, TitleAt = .35f, TitleTime = .14f;
        private const float ScaleFrom = 1.1f, ScaleTo = 1.2f, BackDrift = 8f, FrontSlide = 12f; // the zoom is what hides the edges of the sliding layers

        private RectTransform stage, title;
        private Image card, back, funky, front, burst, flash, streak, topBar, bottomBar, titlePlate, cardIcon;
        private CanvasGroup titleGroup;
        private PixelText titleText;
        private RemixArtLibrary library;
        private RemixArtLibrary.Entry art;
        private GameObject performer;
        private float time, impactAt, struckAt, endedAt;
        private bool cinematic, sawPerformance;

        protected override int Order => 25; // over the HUD, under every menu
        protected override bool Modal => false;
        protected override float FadeTime => 0f;

        /// <summary>Which of Funky's frames is up: four for the scene, one for the held breath, one for the blow.</summary>
        public int FunkyFrame { get; private set; }
        public bool Struck => struckAt >= 0f;
        /// <summary>True while the pictures (or the card in their place) cover the arena.</summary>
        public bool ShowsScene => IsOpen && stage.gameObject.activeSelf;

        private void Awake() => library = RemixArtLibrary.Load();

        private void OnEnable()
        {
            GameEvents.RemixAttackStarted += OnStarted; GameEvents.RemixAttackImpact += OnImpact; GameEvents.RemixAttackEnded += OnEnded; GameEvents.RemixShowStarted += OnShow;
        }

        private void OnDisable()
        {
            GameEvents.RemixAttackStarted -= OnStarted; GameEvents.RemixAttackImpact -= OnImpact; GameEvents.RemixAttackEnded -= OnEnded; GameEvents.RemixShowStarted -= OnShow;
        }

        protected override void Build()
        {
            const int w = UiLayout.Cinema.PictureW, h = UiLayout.Cinema.PictureH;
            stage = Middle(UiKit.Node(Root, "Stage"), w, h);
            card = Layer("Card", w, h);
            cardIcon = Layer("Icon", 128, 128); // the 32 px picture, four times as large
            back = Layer("Back", w, h);
            UiRect f = UiLayout.Cinema.Funky;
            funky = UiKit.Place(Layer("Funky", f.W, f.H), f);
            front = Layer("Front", w, h);
            burst = Layer("Burst", w, h);
            flash = UiKit.Fill(Root, Color.white);
            streak = UiKit.Img(Root, "remix_streak", new UiRect(0, 0, 8, 48));
            streak.rectTransform.anchorMin = Vector2.zero;
            streak.rectTransform.anchorMax = Vector2.right;
            streak.rectTransform.pivot = UiKit.Center;
            topBar = Bar(1f);
            bottomBar = Bar(0f);
            title = UiKit.Node(Root, "Title");
            title.anchorMin = title.anchorMax = title.pivot = Vector2.zero;
            titleGroup = title.gameObject.AddComponent<CanvasGroup>();
            titlePlate = UiKit.Img(title, "banner_ink", new UiRect(0, 0, 100, UiLayout.Cinema.TitleH));
            titleText = UiKit.Label(title, "", new UiRect(18, 0, 600, UiLayout.Cinema.TitleH), Palette.Gold, big: true);
        }

        private static RectTransform Middle(RectTransform t, int w, int h)
        {
            t.anchorMin = t.anchorMax = t.pivot = UiKit.Center;
            t.sizeDelta = new Vector2(w, h);
            return t;
        }

        private Image Layer(string layer, int w, int h)
        {
            var image = UiKit.Node(stage, layer).gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            Middle(image.rectTransform, w, h);
            return image;
        }

        private Image Bar(float edge)
        {
            Image bar = UiKit.Fill(Root, Color.black);
            bar.rectTransform.anchorMin = new Vector2(0f, edge);
            bar.rectTransform.anchorMax = new Vector2(1f, edge);
            bar.rectTransform.pivot = new Vector2(.5f, edge);
            return bar;
        }

        private void OnStarted(GameObject player, string id, float secondsToImpact, bool withScene)
        {
            Open();
            RemixAttack attack = RemixAttacks.Find(id);
            MoveBrand brand = MoveBrand.Of(id);
            Color color = UiTheme.Rgb(brand.Color);
            performer = player;
            cinematic = withScene;
            impactAt = secondsToImpact;
            time = 0f;
            struckAt = endedAt = -1f;
            sawPerformance = false;

            art = cinematic && library != null && attack != null ? library.Find(attack.Art) : null;
            stage.gameObject.SetActive(cinematic);
            card.enabled = art == null;
            card.color = Color.Lerp(color, Palette.Ink, .55f);
            Show(cardIcon, art == null && attack != null ? UiTheme.Get(attack.Icon) : null);
            Show(back, art != null ? art.back : null);
            Show(front, art != null ? art.front : null);

            titleText.Text = attack != null ? attack.Name : "Remix Attack";
            titleText.color = UiTheme.Rgb(brand.TextColor);
            titlePlate.rectTransform.sizeDelta = new Vector2(UiTheme.Display.Measure(titleText.Text) + 40, UiLayout.Cinema.TitleH);
            streak.color = color;
            Pose();
        }

        private void OnImpact(GameObject player, string id) { if (IsOpen && struckAt < 0f) { struckAt = time; Pose(); } }

        private void OnEnded(GameObject player, string id) => End();

        /// <summary>The pictures make way for the show in the arena.</summary>
        private void OnShow(GameObject player, RemixShow show, ShowStage stage, float secondsToStrike) { if (cinematic) End(); }

        private void End()
        {
            if (!IsOpen || endedAt >= 0f) return;
            endedAt = time;
            Pose();
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            time += Mathf.Min(Time.unscaledDeltaTime, .05f); // the same slow-frame limit as the performance
            // If he is gone or the performance broke off, nothing will announce the end.
            sawPerformance |= RemixPerformance.Playing;
            if (performer == null || sawPerformance && !RemixPerformance.Playing || time > impactAt + 1.5f) End();
            if (BlocksGameplay || (cinematic ? endedAt >= 0f && time >= endedAt + BarsOpen : time >= ShortLength)) { Close(); return; }
            Pose();
        }

        private void Pose()
        {
            bool calm = UiServices.Settings.ReducedFlashing, over = endedAt >= 0f;
            Vector2 canvas = Root.rect.size;
            float shut = !cinematic ? 0f : over ? 1f - Ease((time - endedAt) / BarsOpen) : Ease(time / BarsClose);
            int bar = UiLayout.Cinema.BarHeight(Mathf.RoundToInt(canvas.x), Mathf.RoundToInt(canvas.y));
            topBar.rectTransform.sizeDelta = bottomBar.rectTransform.sizeDelta = new Vector2(0f, Mathf.Round(bar * shut));

            float since = struckAt >= 0f ? time - struckAt : -1f;
            flash.enabled = cinematic && !calm && !over && since >= 0f && since < FlashTime;
            flash.color = Palette.Alpha(Color.white, .85f * (1f - since / FlashTime));
            stage.gameObject.SetActive(cinematic && !over);
            if (cinematic && !over) PoseScene(canvas, since, calm);
            PoseStreak(canvas, calm);

            float shown = Mathf.Clamp01((time - (cinematic ? TitleAt : 0f)) / TitleTime);
            float gone = cinematic ? over ? shut : 1f : Mathf.Clamp01((ShortLength - time) / .3f);
            titleGroup.alpha = shown * gone;
            title.anchoredPosition = new Vector2(UiLayout.Cinema.TitleX - Mathf.Round(40f * (1f - Ease(shown))), cinematic ? UiLayout.Cinema.TitleY(bar) : UiLayout.Cinema.ShortTitleY);
        }

        private void PoseScene(Vector2 canvas, float since, bool calm)
        {
            float enter = Ease(time / BarsClose), along = Mathf.Clamp01(time / Mathf.Max(.1f, impactAt));
            // Wide windows need a larger picture, the camera pushes in from there.
            float cover = Mathf.Max(1f, canvas.x / UiLayout.Cinema.PictureW), push = since >= 0f ? ScaleTo + .03f : Mathf.Lerp(ScaleFrom, ScaleTo, along);
            stage.localScale = Vector3.one * (cover * push);
            stage.anchoredPosition = new Vector2(Mathf.Round((1f - enter) * canvas.x * 1.1f), 0f);
            back.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(BackDrift, -BackDrift, along), 0f);
            front.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(FrontSlide, -FrontSlide, along), 0f);

            FunkyFrame = Frame6(time, impactAt, since >= 0f);
            Show(funky, art != null ? At(art.funky, FunkyFrame) : null);
            int step = since < 0f || art == null || art.burst == null ? -1 : Mathf.FloorToInt(since / (RemixPerformance.CinematicSeconds - RemixPerformance.CinematicImpact) * art.burst.Length);
            Show(burst, step >= 0 ? At(art.burst, step) : null);
            burst.color = Palette.Alpha(Color.white, calm ? .6f : 1f);
        }

        private void PoseStreak(Vector2 canvas, bool calm)
        {
            float left = 1f - time / StreakTime;
            streak.enabled = !cinematic && left > 0f && performer != null;
            if (!streak.enabled) return;
            Camera view = Camera.main;
            float height = view != null ? view.WorldToViewportPoint(performer.transform.position + Vector3.up).y : .4f;
            streak.rectTransform.anchoredPosition = new Vector2(0f, Mathf.Round(height * canvas.y));
            streak.rectTransform.sizeDelta = new Vector2(0f, Mathf.Max(2f, Mathf.Round(48f * left)));
            streak.color = Palette.Alpha(streak.color, calm ? .45f : 1f);
        }

        /// <param name="toImpact">Seconds from the start to the planned blow.</param>
        public static int Frame6(float time, float toImpact, bool struck)
        {
            if (struck) return 5;
            float breath = toImpact - BreathLength;
            if (time >= breath) return 4;
            return Mathf.Clamp(Mathf.FloorToInt((time - BarsClose) / Mathf.Max(.1f, breath - BarsClose) * 4f), 0, 3);
        }

        private static float Ease(float t) { t = 1f - Mathf.Clamp01(t); return 1f - t * t; }
        private static Sprite At(Sprite[] frames, int index) => frames != null && index < frames.Length ? frames[index] : null;
        private static void Show(Image image, Sprite sprite) { image.sprite = sprite; image.enabled = sprite != null; }
    }
}
