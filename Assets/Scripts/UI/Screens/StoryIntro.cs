using System;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>The opening story as illustrated cards. Confirm turns the page, Back skips all of it.</summary>
    public sealed class StoryIntro : UiScreen
    {
        private struct Card { public string Text, Picture; }

        // Small pictures in the pixels of the menu, from Tools/TitleForge.
        private static readonly Card[] cards =
        {
            new Card { Picture = "story_1", Text = "In a land of funky beats and ancient honor...\n\nOne monkey must find his way." },
            new Card { Picture = "story_2", Text = "Armed with his blade and unmatched style...\n\nThe journey begins." },
            new Card { Picture = "story_3", Text = "Your journey begins at the Funky Shrine!" }
        };

        private RawImage picture;
        private Image emblem;
        private PixelText text;
        private Image[] dots;
        private int index;

        public event Action Finished;

        protected override int Order => 40;
        protected override float InputGuard => .25f;

        protected override void Build()
        {
            UiKit.Fill(Root, Palette.Ink).transform.SetAsFirstSibling();
            UiRect r = UiLayout.Story.Picture;
            UiKit.Img(Frame, "portrait_frame", new UiRect(r.X - 6, r.Y - 6, r.W + 12, r.H + 12));
            picture = UiKit.Node(Frame, "Picture").gameObject.AddComponent<RawImage>();
            picture.raycastTarget = false;
            UiKit.Place(picture, r);
            emblem = UiKit.Icon(Frame, "icon_shrine_96", r);
            text = UiKit.Label(Frame, "", UiLayout.Story.Text, Palette.Cream, TextAlign.Center, TextAlign.Start, wrap: true);
            dots = new Image[cards.Length];
            for (int i = 0; i < dots.Length; i++) dots[i] = UiKit.Img(Frame, "dot_off", UiLayout.Story.Dots.Column(i, 18));
            UiKit.Prompts(Frame).Add(PromptAction.Confirm, "Next").Add(PromptAction.Back, "Skip", Finish);
        }

        protected override void OnOpened() => Show(0);
        protected override void OnBack() => Finish();

        protected override void Update()
        {
            base.Update();
            if (IsTop && Ready && UiInput.TakeAdvance()) Next();
        }

        private void Next()
        {
            if (index < 0) return; // already leaving
            UiSignals.PlaySound(UiSignals.SoundConfirm);
            if (index + 1 < cards.Length) Show(index + 1); else Finish();
        }

        private void Show(int next)
        {
            index = next;
            Card card = cards[index];
            Texture art = Resources.Load<Texture2D>(TitleBackdrop.ResourceFolder + card.Picture);
            bool hasPicture = art != null; // without the art the Shrine emblem stands in
            picture.enabled = hasPicture;
            emblem.enabled = !hasPicture;
            if (hasPicture) picture.texture = art;
            text.Text = card.Text;
            for (int i = 0; i < dots.Length; i++) dots[i].sprite = UiTheme.Get(i == index ? "dot_on" : "dot_off");
        }

        // Stays on screen while the next scene loads, so the title never flashes back.
        private void Finish()
        {
            if (index < 0) return;
            index = -1;
            Finished?.Invoke();
        }
    }
}
