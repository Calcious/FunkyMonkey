using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The tape deck on the screen: the card with the name of the track, and one line that says what to do. The line lies on
    /// the floor strip, where nobody fights. Buttons in it are those of the device in use.
    /// </summary>
    public sealed class TutorialHud : UiScreen
    {
        private const float CardSlide = .3f, PopTime = .35f;
        private RectTransform bottom, card, goal, line, noteLine, pips;
        private PixelText cardText;
        private Image reelLeft, reelRight, plate, chip;
        private PixelText chipText;
        private Sprite[] reels;
        private float cardPlace, pop;
        private bool cardWanted;
        private string goalText = "", noteText = "", label = "";
        private Color goalColor = Palette.Cream, noteColor = Palette.Gold;
        private int done, need;

        protected override int Order => 8;
        protected override bool Modal => false;
        protected override float FadeTime => 0f;
        /// <summary>What the player is asked to do right now, with its buttons as {names}.</summary>
        public string Goal => goalText;
        public string Note => noteText;
        public bool ShowsCard => cardWanted;

        private void OnEnable() => UiInput.KindChanged += Draw;
        private void OnDisable() => UiInput.KindChanged -= Draw;

        protected override void Build()
        {
            RectTransform top = UiKit.Frame(Root, new Vector2(.5f, 1f));
            card = UiKit.Group(top, "Card", UiLayout.Tutorial.Card);
            Sprite back = Cut(UiTheme.Picture("tutorial_card"), 1)[0];
            UiKit.Icon(card, back, new UiRect(0, 0, UiLayout.Tutorial.Card.W, UiLayout.Tutorial.Card.H));
            reels = Cut(UiTheme.Picture("tutorial_reel"), 4);
            reelLeft = UiKit.Icon(card, reels[0], UiLayout.Tutorial.ReelLeft);
            reelRight = UiKit.Icon(card, reels[0], UiLayout.Tutorial.ReelRight);
            cardText = UiKit.Label(card, "", UiLayout.Tutorial.CardText, Palette.Gold, TextAlign.Center);

            bottom = UiKit.Frame(Root, new Vector2(.5f, 0f));
            goal = UiKit.Group(bottom, "Goal", UiLayout.Full);
            plate = UiKit.Img(goal, "strip_ink", UiLayout.Tutorial.Goal);
            chip = UiKit.Img(goal, "tag_gold", UiLayout.Tutorial.Chip);
            chipText = UiKit.Label(goal, "", UiLayout.Tutorial.Chip, Palette.Ink, TextAlign.Center);
            chipText.Shadow = false;
            line = UiKit.Group(goal, "Line", UiLayout.Full);
            noteLine = UiKit.Group(goal, "Note", UiLayout.Full);
            pips = UiKit.Group(goal, "Ticks", UiLayout.Full);
            goal.gameObject.SetActive(false);
        }

        private static Sprite[] Cut(Texture2D picture, int frames)
        {
            var sprites = new Sprite[frames];
            int w = picture.width / frames;
            for (int i = 0; i < frames; i++)
            {
                sprites[i] = Sprite.Create(picture, new Rect(i * w, 0, w, picture.height), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
                sprites[i].hideFlags = HideFlags.DontSave;
            }
            return sprites;
        }

        public void ShowCard(string trackLabel, string title)
        {
            Open();
            label = trackLabel;
            cardText.Text = trackLabel + "   " + title;
            cardWanted = true;
            Pose();
        }

        public void HideCard() => cardWanted = false;

        public void ShowGoal(string text, string note, int times, int of)
        {
            Open();
            if (times > done && text == goalText || of > 0 && times >= of) pop = PopTime;
            goalText = text; noteText = note ?? ""; done = times; need = of;
            goalColor = Palette.Cream;
            noteColor = Palette.Gold;
            Draw();
        }

        /// <summary>Only the second line changes.</summary>
        public void ShowNote(string note, bool hint)
        {
            if (string.IsNullOrEmpty(note) || note == noteText) return;
            noteText = note;
            noteColor = hint ? Palette.Aqua : Palette.Gold;
            Draw();
        }

        /// <summary>A word of Funky's instead of something to do.</summary>
        public void Say(string text, Color color)
        {
            Open();
            goalText = text; noteText = ""; done = need = 0;
            goalColor = color;
            Draw();
        }

        public void HideGoal()
        {
            goalText = noteText = "";
            if (goal != null) goal.gameObject.SetActive(false);
        }

        private void Draw()
        {
            if (!IsOpen || goal == null) return;
            goal.gameObject.SetActive(goalText.Length > 0);
            if (goalText.Length == 0) return;
            UiRect area = UiLayout.Tutorial.Goal;
            bool two = noteText.Length > 0;
            UiKit.Clear(line);
            UiKit.Clear(noteLine);
            UiKit.Clear(pips);
            int ticks = need > 1 || need == 1 && done == 1 ? need : 0, tickWidth = ticks * UiLayout.Tutorial.TickStep;
            int width = Mathf.Max(TutorialText.Width(goalText, UiInput.Kind) + (ticks > 0 ? tickWidth + 10 : 0), TutorialText.Width(noteText, UiInput.Kind)) + UiLayout.Tutorial.Chip.W + 44;
            width = Mathf.Max(width, 260);
            int left = area.X + (area.W - width) / 2, height = two ? area.H : UiLayout.Tutorial.OneLine, top = area.Y + (two ? 0 : UiLayout.Tutorial.OneLineDrop);
            UiKit.Place(plate, new UiRect(left, top, width, height));
            UiRect c = UiLayout.Tutorial.Chip;
            var chipAt = new UiRect(left + 10, top + (height - c.H) / 2, c.W, c.H);
            UiKit.Place(chip, chipAt);
            UiKit.Place(chipText, chipAt);
            chipText.Text = label;
            int from = left + c.W + 18, y = top + (two ? 0 : (height - 16) / 2);
            int end = TutorialText.Draw(line, goalText, UiInput.Kind, from, y, goalColor);
            if (two) TutorialText.Draw(noteLine, noteText, UiInput.Kind, from, y + UiLayout.Tutorial.LineStep, noteColor);
            for (int i = 0; i < ticks; i++)
                UiKit.Img(pips, i < done ? "act_on" : "act_off", new UiRect(end + 10 + i * UiLayout.Tutorial.TickStep, y + 3, 10, 10), i < done ? Palette.Gold : Color.white);
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            Pose();
            pop = Mathf.Max(0f, pop - PixelMath.UnscaledDelta);
            int hop = UiServices.Settings.ReducedFlashing ? 0 : Mathf.RoundToInt(3f * pop / PopTime);
            pips.anchoredPosition = new Vector2(0f, hop);
        }

        private void Pose()
        {
            cardPlace = Mathf.MoveTowards(cardPlace, cardWanted ? 1f : 0f, Time.unscaledDeltaTime / CardSlide);
            bool up = cardPlace > 0f || cardWanted;
            if (card.gameObject.activeSelf != up) card.gameObject.SetActive(up);
            if (!up) return;
            UiRect r = UiLayout.Tutorial.Card;
            float away = 1f - cardPlace;
            card.anchoredPosition = new Vector2(r.X, -r.Y + Mathf.Round((r.Y + r.H) * away * away));
            Sprite reel = reels[UiServices.Settings.ReducedFlashing ? 0 : Mathf.FloorToInt(Time.unscaledTime * 10f) % reels.Length];
            reelLeft.sprite = reelRight.sprite = reel;
        }
    }

    /// <summary>A line of words with buttons in it: "Jump off the wall. {Jump}".</summary>
    public static class TutorialText
    {
        private const int Space = 4;
        public struct Piece { public string Words; public PromptAction Action; public bool IsButton => Words == null; }

        public static List<Piece> Parse(string text)
        {
            var pieces = new List<Piece>();
            int at = 0;
            while (at < text.Length)
            {
                int open = text.IndexOf('{', at), close = open < 0 ? -1 : text.IndexOf('}', open);
                string words = (close < 0 ? text.Substring(at) : text.Substring(at, open - at)).Trim();
                if (words.Length > 0) pieces.Add(new Piece { Words = words });
                if (close < 0) break;
                pieces.Add(new Piece { Action = (PromptAction)System.Enum.Parse(typeof(PromptAction), text.Substring(open + 1, close - open - 1)) });
                at = close + 1;
            }
            return pieces;
        }

        private static int Width(Piece p, InputKind kind) => p.IsButton ? UiGlyph.Width(ControlsGuide.Hint(p.Action, kind), kind) : UiTheme.Body.Measure(p.Words);
        // A full stop after a button belongs to it.
        private static int Gap(Piece next) => !next.IsButton && ".,:!?".IndexOf(next.Words[0]) >= 0 ? 1 : Space;

        public static int Width(string text, InputKind kind)
        {
            UiTheme.EnsureLoaded();
            int width = 0;
            List<Piece> pieces = Parse(text);
            for (int i = 0; i < pieces.Count; i++) width += Width(pieces[i], kind) + (i > 0 ? Gap(pieces[i]) : 0);
            return width;
        }

        /// <returns>Where the line ends.</returns>
        public static int Draw(Transform parent, string text, InputKind kind, int x, int y, Color color)
        {
            List<Piece> pieces = Parse(text);
            for (int i = 0; i < pieces.Count; i++)
            {
                if (i > 0) x += Gap(pieces[i]);
                int width = Width(pieces[i], kind);
                if (pieces[i].IsButton) UiGlyph.Draw(parent, ControlsGuide.Hint(pieces[i].Action, kind), kind, x, y);
                else UiKit.Label(parent, pieces[i].Words, new UiRect(x, y, width + 2, 16), color).FindTerms(null);
                x += width;
            }
            return x;
        }
    }
}
