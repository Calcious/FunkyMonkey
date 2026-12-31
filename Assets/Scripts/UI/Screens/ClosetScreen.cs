using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>The Shrine wardrobe: clothes on a rail, and a mirror that shows Funky in the one being looked at.</summary>
    public sealed class ClosetScreen : UiScreen
    {
        private readonly List<Hanger> hangers = new List<Hanger>();
        private readonly ListWindow window = new ListWindow(UiLayout.Closet.Hangers);
        private IReadOnlyList<OutfitView> outfits;
        private RectTransform page;
        private UiCarousel carousel;
        private UiButton button;
        private UiPrompts prompts;
        private Image mirror;
        private PixelText nameText, blurb, bonus, count;
        private GameObject wornTag;
        private SpriteClip clip;
        private SpriteAnimSet clothes;
        private KatanaOnPicture katana;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => button;

        /// <summary>The outfit in the mirror.</summary>
        public OutfitView Shown => outfits != null && outfits.Count > 0 ? outfits[carousel.Index] : null;
        /// <summary>Moves along the rail; wraps around.</summary>
        public void Browse(int by) => carousel.Browse(by);

        protected override void Build()
        {
            UiKit.Backdrop(Root, UiTheme.Picture("bg_closet"));
            Frame.SetAsLastSibling();
            UiKit.Label(Frame, "Closet", UiLayout.Closet.Sign, Palette.Gold, TextAlign.Center, big: true);
            mirror = UiKit.Icon(Frame, "icon_funky_96", UiLayout.Closet.Mirror);
            katana = new KatanaOnPicture(mirror);
            page = UiKit.Group(Frame, "Page", UiLayout.Full);
            prompts = UiKit.Prompts(Frame);
        }

        protected override void OnOpened()
        {
            UiKit.Clear(page);
            hangers.Clear();
            outfits = UiServices.Wardrobe.Outfits;
            int worn = 0;
            for (int i = 0; i < outfits.Count; i++) if (outfits[i].Id == UiServices.Wardrobe.Worn) worn = i;
            carousel = new UiCarousel(outfits.Count, worn, ShowOutfit);
            window.Reset(outfits.Count);
            int visible = Mathf.Min(outfits.Count, window.Rows);
            for (int i = 0; i < visible; i++)
            {
                int row = i;
                hangers.Add(new Hanger(page, UiLayout.Closet.Hanger(i, visible), () => carousel.Select(window.At(row))));
            }
            carousel.AddArrows(page, UiLayout.Closet.Rail(visible));
            nameText = UiKit.Label(page, "", UiLayout.Closet.Name, Palette.Gold, big: true);
            blurb = UiKit.Label(page, "", UiLayout.Closet.Blurb, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
            bonus = UiTerms.On(UiKit.Label(page, "", UiLayout.Closet.Bonus, Palette.Gold));
            count = UiKit.Label(page, "", UiLayout.Closet.Count, UiTheme.Dim, TextAlign.End);
            UiRect w = UiLayout.Closet.Worn;
            RectTransform tag = UiKit.Group(page, "Worn", w);
            UiKit.Img(tag, "tag_gold", new UiRect(0, 0, w.W, w.H));
            UiKit.Icon(tag, "check", new UiRect(10, 0, 11, w.H));
            UiKit.Label(tag, "Worn", new UiRect(26, 0, w.W - 32, w.H), Palette.Ink).Shadow = false;
            wornTag = tag.gameObject;
            button = UiKit.Button(page, "", UiLayout.Closet.Wear, Wear);
            button.Link(null, null, null, null);
            carousel.Drive(button);
            ShowOutfit();
        }

        private void ShowOutfit()
        {
            OutfitView outfit = Shown;
            if (outfit == null) return;
            bool worn = outfit.Id == UiServices.Wardrobe.Worn;
            nameText.Text = outfit.Name;
            blurb.Text = outfit.Locked ? outfit.LockedHint : outfit.Description;
            blurb.color = outfit.Locked ? UiTheme.Dim : Palette.Cream;
            nameText.color = outfit.Locked ? UiTheme.Dim : Palette.Gold;
            mirror.color = outfit.Locked ? UiTheme.LockedIcon : Color.white;
            bonus.Text = OutfitBonuses.Find(outfit.Id)?.Bonus ?? "";   // also while it is locked: worth knowing before the fight
            count.Text = carousel.Index + 1 + " of " + outfits.Count;
            wornTag.SetActive(worn);
            button.Text = outfit.Locked ? "Not earned yet" : worn ? "Wearing it" : "Wear it";
            button.Locked = worn || outfit.Locked;
            window.Reveal(carousel.Index);
            for (int i = 0; i < hangers.Count; i++)
            {
                int index = window.At(i);
                hangers[i].Show(outfits[index], index == carousel.Index, outfits[index].Id == UiServices.Wardrobe.Worn);
            }
            clothes = UiServices.Wardrobe.Animations(outfit.Id);
            clip = clothes != null ? clothes.Find("idle") : null;
            if (clip != null && (clip.frames == null || clip.frames.Length == 0)) clip = null;
            DrawMirror();

            prompts.Clear();
            if (outfits.Count > 1) prompts.Add(PromptAction.Navigate, "Browse");
            if (!worn && !outfit.Locked) prompts.Add(PromptAction.Confirm, "Wear");
            prompts.Add(PromptAction.Terms, "Explain", NextTerm);
            prompts.Add(PromptAction.Back, "Back", OnBack);
        }

        private void DrawMirror()
        {
            if (clip == null)
            {
                // No animations supplied: his portrait keeps the mirror from standing empty.
                UiKit.SetIcon(mirror, UiTheme.Portrait(BossCatalog.FunkyId, 96), UiLayout.Closet.Mirror);
                katana.Show(null, null);
                return;
            }
            Sprite frame = clip.frames[(int)(Time.unscaledTime * clip.fps) % clip.frames.Length];
            // The pivot of every frame is at his feet, so he stands still whatever the frame size.
            const int scale = UiLayout.Closet.MirrorScale;
            int w = Mathf.RoundToInt(frame.rect.width), h = Mathf.RoundToInt(frame.rect.height);
            int left = Mathf.RoundToInt(frame.pivot.x) * scale, down = (h - Mathf.RoundToInt(frame.pivot.y)) * scale;
            mirror.sprite = frame;
            mirror.enabled = true;
            UiKit.Place(mirror, new UiRect(UiLayout.Closet.FootX - left, UiLayout.Closet.FootY - down, w * scale, h * scale));
            katana.Show(clothes, KatanaShelf.Current.Worn);
        }

        /// <summary>Puts on the outfit in the mirror.</summary>
        public void Wear()
        {
            if (Shown == null || Shown.Locked) return;
            UiServices.Wardrobe.Wear(Shown.Id);
            ShowOutfit();
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            if (clip != null) DrawMirror();
            if (IsTop && Ready) carousel.PollWheel();
        }

        protected override void OnDestroy() { katana?.Destroy(); base.OnDestroy(); }

        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }

        /// <summary>One piece of clothing on the rail. The one in the mirror hangs lower under a gold hook; the worn one has a tick.</summary>
        private sealed class Hanger
        {
            private readonly RectTransform root;
            private static readonly Color Unearned = new Color(.45f, .52f, .56f);
            private readonly Image robe, tick, glow, padlock;
            private readonly UiRect home;

            public Hanger(Transform parent, UiRect r, System.Action onClick)
            {
                home = r;
                root = UiKit.Group(parent, "Hanger", r);
                glow = UiKit.Img(root, "hanger_glow", new UiRect(-4, 6, r.W + 8, r.H - 2));
                robe = UiKit.Icon(root, "robe_plain", new UiRect(0, 0, r.W, r.H));
                tick = UiKit.Icon(root, "check", new UiRect(r.W - 14, r.H - 14, 11, 9));
                padlock = UiKit.Icon(root, "lock_steel", new UiRect(0, 30, r.W, 14));
                UiClick.Add(root.gameObject, onClick);
            }

            public void Show(OutfitView outfit, bool on, bool worn)
            {
                string art = "robe_" + outfit.Id;
                robe.sprite = UiTheme.Get(UiTheme.Has(art) ? art : "robe_plain");
                robe.color = outfit.Locked ? on ? Unearned : UiTheme.LockedIcon : on ? Color.white : new Color(.62f, .56f, .56f);
                padlock.enabled = outfit.Locked;
                glow.enabled = on;
                tick.enabled = worn;
                UiKit.Place(root, new UiRect(home.X, home.Y + (on ? UiLayout.Closet.HangerDrop : 0), home.W, home.H));
            }
        }
    }
}
