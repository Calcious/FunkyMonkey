using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Lights up the glossary terms in a label. Resting the pointer on one explains it; UiTermCard does the same for keys and pads.</summary>
    [RequireComponent(typeof(PixelText))]
    public sealed class UiTerms : MonoBehaviour
    {
        private const int Pad = 2, LineGap = 2; // around a word, and down to its line
        private readonly List<Spot> spots = new List<Spot>();
        private PixelText label;
        private Term without;
        private bool shown;

        public List<TermBox> Boxes { get; private set; } = new List<TermBox>();

        /// <summary>Returns the label, so it can stand around UiKit.Label.</summary>
        public static PixelText On(PixelText label, Term without = null)
        {
            var terms = label.gameObject.AddComponent<UiTerms>();
            terms.label = label;
            terms.without = without;
            label.TextChanged += terms.Rebuild;
            label.Switched += terms.Follow;
            terms.Rebuild();
            return label;
        }

        /// <summary>The term the text explains itself, so it is not lit up in it.</summary>
        public Term Without { get => without; set { without = value; Rebuild(); } }

        private void OnRectTransformDimensionsChange() { if (label != null) Rebuild(); }
        private void OnDisable() => HideCard();
        // The lines are objects of their own, so a hidden label would leave them standing. Leaving the hierarchy is not a switch.
        private void Follow() { if (label.enabled != shown) Rebuild(); }

        private UiTermCard Card => GetComponentInParent<UiTermCard>(true);
        private void HideCard() { UiTermCard card = Card; if (card != null) card.Hide(this); }

        private void Rebuild()
        {
            HideCard();
            shown = label.enabled;
            Boxes = shown ? label.FindTerms(without) : new List<TermBox>();
            for (int i = 0; i < Mathf.Max(spots.Count, Boxes.Count); i++)
            {
                if (i == spots.Count) spots.Add(Spot.Create(this));
                spots[i].gameObject.SetActive(i < Boxes.Count);
                if (i < Boxes.Count) spots[i].Show(Boxes[i], Pad, LineGap);
            }
        }

        private void Hover(Term term, bool on)
        {
            UiTermCard card = Card;
            if (card == null) return;
            if (on) card.Show(this, term, false); else card.Unhover(this);
        }

        /// <summary>One piece of a term: its line, and the area that feels the pointer.</summary>
        private sealed class Spot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
        {
            private UiTerms owner;
            private Image line;
            private Term term;

            public static Spot Create(UiTerms owner)
            {
                var spot = UiKit.Node(owner.transform, "Term").gameObject.AddComponent<Spot>();
                spot.owner = owner;
                spot.gameObject.AddComponent<Image>().color = Color.clear;
                spot.line = UiKit.Img(spot.transform, "white", new UiRect(0, 0, 1, 1), Palette.Alpha(Palette.Aqua, .65f));
                return spot;
            }

            public void Show(TermBox piece, int pad, int gap)
            {
                term = piece.Term;
                UiRect b = piece.Box;
                UiKit.Place(this, new UiRect(b.X - pad, b.Y - pad, b.W + pad * 2, b.H + pad * 2 + 1));
                UiKit.Place(line, new UiRect(pad, pad + b.H + gap - 1, b.W, 1));
            }

            public void OnPointerEnter(PointerEventData eventData) => owner.Hover(term, true);
            public void OnPointerExit(PointerEventData eventData) => owner.Hover(term, false);
        }
    }
}
