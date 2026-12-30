using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The small card that explains a term. Every screen has one. The pointer opens it over a word; without a pointer one
    /// button walks from word to word, and Back closes the card before it closes the screen.
    /// </summary>
    public sealed class UiTermCard : MonoBehaviour
    {
        private RectTransform frame, card;
        private PixelText title, text;
        private UiTerms source;

        /// <summary>What is being explained, or null.</summary>
        public Term Shown { get; private set; }
        /// <summary>Opened by the button, so it stays until it is closed.</summary>
        public bool Pinned { get; private set; }
        /// <summary>Where it stands in the 640x360 frame, and the word it belongs to.</summary>
        public UiRect Place { get; private set; }
        public UiRect Word { get; private set; }

        public static UiTermCard Create(RectTransform root, RectTransform frame)
        {
            var made = root.gameObject.AddComponent<UiTermCard>();
            made.frame = frame;
            return made;
        }

        public void Show(UiTerms from, Term term, bool pin)
        {
            if (card == null) Build();
            source = from;
            Shown = term;
            Pinned = pin;
            title.Text = term.Name;
            text.Text = term.Text;
            Word = InFrame(from, term);
            Place = TermLayout.Card(Word, UiLayout.TermCard.Width, TermLayout.CardHeight(UiTheme.Body, term));
            UiKit.Clear(card.GetChild(0)); // the panel is as high as the text
            UiKit.Img(card.GetChild(0), "panel_card", new UiRect(0, 0, Place.W + 3, Place.H + 3));
            UiKit.Place(card, Place);
            card.SetAsLastSibling();
            card.gameObject.SetActive(true);
        }

        public void Hide(UiTerms from = null)
        {
            if (from != null && from != source) return;
            source = null;
            Shown = null;
            Pinned = false;
            if (card != null) card.gameObject.SetActive(false);
        }

        /// <summary>The pointer left. A card opened with the button does not mind.</summary>
        public void Unhover(UiTerms from) { if (!Pinned) Hide(from); }

        /// <summary>Closes a card opened with the button.</summary>
        /// <returns>False when there was none.</returns>
        public bool Unpin()
        {
            if (!Pinned) return false;
            Hide();
            return true;
        }

        /// <summary>On to the next word on the screen, from top to bottom. After the last one the card closes.</summary>
        /// <returns>False when there is nothing to explain.</returns>
        public bool Step()
        {
            List<(UiTerms from, Term term, UiRect at)> words = Words();
            int next = words.FindIndex(w => w.from == source && w.term == Shown) + 1;
            if (words.Count == 0) return false;
            if (next < words.Count) Show(words[next].from, words[next].term, true); else Hide();
            return true;
        }

        private List<(UiTerms from, Term term, UiRect at)> Words()
        {
            var words = new List<(UiTerms from, Term term, UiRect at)>();
            foreach (UiTerms t in GetComponentsInChildren<UiTerms>(false))
                foreach (TermBox b in t.Boxes)
                    if (!words.Exists(w => w.term == b.Term)) words.Add((t, b.Term, InFrame(t, b.Term)));
            words.Sort((a, b) => a.at.Y != b.at.Y ? a.at.Y.CompareTo(b.at.Y) : a.at.X.CompareTo(b.at.X));
            return words;
        }

        private UiRect InFrame(UiTerms from, Term term)
        {
            UiRect r = TermLayout.Around(from.Boxes, term);
            Rect label = ((RectTransform)from.transform).rect;
            Vector3 p = frame.InverseTransformPoint(from.transform.TransformPoint(new Vector3(label.xMin + r.X, label.yMax - r.Y)));
            return new UiRect(Mathf.RoundToInt(p.x) + UiLayout.Width / 2, UiLayout.Height / 2 - Mathf.RoundToInt(p.y), r.W, r.H);
        }

        private void Build()
        {
            card = UiKit.Group(frame, "Term card", new UiRect(0, 0, UiLayout.TermCard.Width, 10));
            var group = card.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = group.interactable = false; // it never takes the pointer from the word
            UiKit.Group(card, "Panel", new UiRect(0, 0, 0, 0));
            title = UiKit.Label(card, "", UiLayout.TermCard.Name, Palette.Gold);
            text = UiKit.Label(card, "", UiLayout.TermCard.Text, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
        }
    }
}
