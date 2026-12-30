using System;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Introduces a boss after he was chosen: the scene of his genre, his entrance, and on the beat the pose and his name.
    /// Any confirm, back or click ends it early.
    /// </summary>
    public sealed class BossShowcase : UiScreen
    {
        public const float EntranceAt = .2f, BuildAt = .8f, PoseAt = 1.4f, NameAt = 1.6f, LeaveAt = 3.2f, Length = 3.6f, SkipAfter = .4f;
        private const float SlideIn = .25f, FlashStep = .07f, NameTime = .16f;

        private RectTransform stage, words;
        private Image back, boss, front, flash, band, edge;
        private PixelText nameText, genreText;
        private IntroArtLibrary.Entry art;
        private Action done;
        private float time;

        /// <summary>Over everything it can be opened from, cards and toasts included.</summary>
        protected override int Order => 90;
        protected override float FadeTime => 0f;
        /// <summary>Which of the boss's eight frames is up.</summary>
        public int BossFrame { get; private set; }

        /// <summary>Plays and then calls "then", also when there is nothing to play.</summary>
        public void Play(BossCard card, Action then)
        {
            IntroArtLibrary library = IntroArtLibrary.Load();
            art = library != null ? library.Find(card.Id) : null;
            if (art == null) { then(); return; }
            done = then;
            time = 0f;
            Open();
            back.sprite = art.back;
            front.sprite = art.front;
            front.enabled = art.front != null;
            nameText.Text = card.Name;
            genreText.Text = card.Genre;
            nameText.color = Palette.Gold;
            edge.color = UiTheme.Rgb(card.Color);
            UiSignals.QuietMusic?.Invoke();
            UiSignals.PlaySound(AudioRoutes.Showcase(card.Id));
            Pose();
        }

        protected override void Build()
        {
            UiKit.Fill(Root, Palette.Ink);
            stage = UiKit.Node(Root, "Stage");
            stage.anchorMin = stage.anchorMax = stage.pivot = UiKit.Center;
            stage.sizeDelta = new Vector2(UiLayout.Full.W, UiLayout.Full.H);
            back = Layer(UiLayout.Full);
            flash = Layer(UiLayout.Full);
            boss = Layer(UiLayout.Showcase.Boss);
            front = Layer(UiLayout.Full);
            words = UiKit.Node(stage, "Words");
            UiKit.Place(words, UiLayout.Full);
            band = UiKit.Img(words, "white", UiLayout.Showcase.Band, Palette.Alpha(Palette.Ink, .82f));
            UiRect b = UiLayout.Showcase.Band;
            edge = UiKit.Img(words, "white", new UiRect(b.X, b.Y, 4, b.H));
            nameText = UiKit.Label(words, "", UiLayout.Showcase.Name, Palette.Gold, TextAlign.Start, TextAlign.Center, true, true);
            genreText = UiKit.Label(words, "", UiLayout.Showcase.Genre, Palette.Cream);
        }

        private Image Layer(UiRect r)
        {
            var image = UiKit.Node(stage, "Layer").gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            return UiKit.Place(image, r);
        }

        protected override void OnBack() { if (time > SkipAfter) Finish(); }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            time += Mathf.Min(Time.unscaledDeltaTime, .05f);
            if (time >= Length || UiInput.TakeAdvance() && time > SkipAfter) { Finish(); return; }
            Pose();
        }

        /// <summary>Ends it now.</summary>
        public void Finish()
        {
            if (done == null) return;
            if (time < Length) UiSignals.QuietEffects?.Invoke();
            Action then = done;
            done = null;
            // The picture stays up until the next scene replaces it, so nothing flashes in between.
            enabled = false;
            then?.Invoke();
        }

        private void Pose()
        {
            bool calm = UiServices.Settings.ReducedFlashing;
            Vector2 canvas = Root.rect.size;
            stage.localScale = Vector3.one * Mathf.Max(1f, canvas.x / UiLayout.Full.W);
            float enter = Ease(time / SlideIn), along = Mathf.Clamp01(time / Length);
            back.rectTransform.anchoredPosition = new Vector2(Mathf.Round((1f - enter) * -UiLayout.Full.W), 0f);
            front.rectTransform.anchoredPosition = new Vector2(Mathf.Round((1f - enter) * UiLayout.Full.W + Mathf.Lerp(10f, -10f, along)), 0f);

            BossFrame = FrameAt(time);
            boss.enabled = time >= EntranceAt;
            boss.sprite = art.boss[BossFrame];
            // The landing of the pose is felt: a short shake, unless flashes are reduced.
            float since = time - PoseAt, shake = since >= 0f && !calm ? Mathf.Max(0f, 1f - since / .25f) * 5f : 0f;
            stage.anchoredPosition = new Vector2(Mathf.Round(Mathf.Sin(time * 90f) * shake), Mathf.Round(Mathf.Cos(time * 70f) * shake));

            int burst = since < 0f ? -1 : Mathf.Min(Mathf.FloorToInt(since / FlashStep), art.flash.Length - 1);
            flash.enabled = burst >= 0;
            if (burst >= 0) flash.sprite = art.flash[burst];
            flash.color = Palette.Alpha(Color.white, calm ? .5f : 1f);

            float shown = Ease((time - NameAt) / NameTime);
            words.gameObject.SetActive(time >= NameAt);
            words.anchoredPosition = new Vector2(Mathf.Round((1f - shown) * 260f), 0f);
        }

        public static int FrameAt(float time)
        {
            if (time < BuildAt) return Mathf.Clamp(Mathf.FloorToInt((time - EntranceAt) / (BuildAt - EntranceAt) * 3f), 0, 2);
            if (time < PoseAt) return 3 + Mathf.Clamp(Mathf.FloorToInt((time - BuildAt) / (PoseAt - BuildAt) * 3f), 0, 2);
            return time < PoseAt + .35f ? 6 : 6 + Mathf.FloorToInt((time - PoseAt - .35f) / .28f + 1f) % 2;
        }

        private static float Ease(float t) { t = 1f - Mathf.Clamp01(t); return 1f - t * t; }
    }
}
