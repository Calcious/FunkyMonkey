using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// A plate beside the katana wheel of the Shrine. Browsing turns the wheel, which stays in view, and the plate tells about the
    /// katana that comes down to Funky. A click on a katana of the wheel brings that one.
    /// </summary>
    public sealed class KatanaScreen : UiScreen
    {
        private readonly List<Image> motes = new List<Image>();
        private KatanaPictures pictures;
        private RectTransform page;
        private UiCarousel carousel;
        private UiButton button;
        private UiPrompts prompts;
        private readonly List<Image> lights = new List<Image>();
        private Image shine, blade;
        private PixelText nameText, state, story, bonus, count;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => button;

        /// <summary>The katana the plate tells about.</summary>
        public Katana Shown => carousel != null ? Katanas.All[carousel.Index] : null;
        /// <summary>Moves along the wheel; wraps around.</summary>
        public void Browse(int by) => carousel.Browse(by);

        protected override void Build()
        {
            pictures = KatanaPictures.Load();
            if (pictures != null && !(pictures.HasBlades && pictures.HasLight)) pictures = null;   // the wheel has already said so
            if (KatanaRack.Current == null) { UiKit.Backdrop(Root); Frame.SetAsLastSibling(); }   // opened without the room
            RectTransform world = UiKit.Group(Frame, "Wheel", UiLayout.Katana.Wheel);
            UiPoint.Add(world.gameObject, ClickWheel);
            UiKit.Panel(Frame, UiLayout.Katana.Plate);
            UiRect p = UiLayout.Katana.Plate;
            RectTransform calm = UiKit.Group(Frame, "Calm", new UiRect(p.X + 4, p.Y + 10, p.W - 8, p.H - 20));   // the room must not shine through the words
            UiKit.Fill(calm, Palette.Alpha(Palette.Ink, 0.7f)).raycastTarget = false;
            UiKit.Label(Frame, "Katanas", UiLayout.Katana.Sign, Palette.Gold, TextAlign.Center, big: true);
            page = UiKit.Group(Frame, "Page", UiLayout.Full);
            prompts = UiKit.Prompts(Frame);
        }

        protected override void OnOpened()
        {
            UiKit.Clear(page);
            motes.Clear();
            lights.Clear();
            int worn = Mathf.Max(0, Array.FindIndex(Katanas.All, k => k.Id == KatanaShelf.Current.Worn));
            carousel = new UiCarousel(Katanas.All.Length, worn, ShowKatana);

            shine = Picture(null, UiLayout.Katana.Blade);
            blade = Picture(null, UiLayout.Katana.Blade);
            for (int i = 0; i < KatanaGlow.Lights; i++) lights.Add(Picture(null, UiLayout.Katana.Blade));
            for (int i = 0; i < KatanaGlow.Motes * 2; i++) motes.Add(Picture(pictures != null ? pictures.mote : null, new UiRect(0, 0, UiLayout.Katana.Mote, UiLayout.Katana.Mote)));
            carousel.AddArrows(page, UiLayout.Katana.Rail);

            nameText = UiKit.Label(page, "", UiLayout.Katana.Name, Palette.Gold, big: true);
            state = UiKit.Label(page, "", UiLayout.Katana.State, UiTheme.Dim);
            count = UiKit.Label(page, "", UiLayout.Katana.Count, UiTheme.Dim, TextAlign.End);
            story = UiKit.Label(page, "", UiLayout.Katana.Story, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
            bonus = UiTerms.On(UiKit.Label(page, "", UiLayout.Katana.Bonus, Palette.Gold, TextAlign.Start, TextAlign.Start, wrap: true));
            button = UiKit.Button(page, "", UiLayout.Katana.Equip, Equip);
            button.Link(null, null, null, null);
            button.Denied += Refuse;
            carousel.Drive(button);
            if (KatanaRack.Current != null) KatanaRack.Current.Enter();
            ShowKatana();
        }

        protected override void OnClosed() { if (KatanaRack.Current != null) KatanaRack.Current.Leave(); }

        private Image Picture(Sprite sprite, UiRect r)
        {
            var image = UiKit.Node(page, "Picture").gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            image.sprite = sprite;
            image.enabled = sprite != null;
            return UiKit.Place(image, r);
        }

        private void ShowKatana()
        {
            Katana katana = Shown;
            if (KatanaRack.Current != null) KatanaRack.Current.Choose(carousel.Index);
            string missing = KatanaShelf.Current.Missing(katana);
            bool worn = katana.Id == KatanaShelf.Current.Worn, locked = missing != null;
            KatanaPictures.Entry art = pictures != null ? pictures.Find(katana.Art) : null;
            blade.sprite = art?.big;
            blade.enabled = blade.sprite != null;
            blade.color = locked ? new Color(0.05f, 0.07f, 0.09f) : Color.white;
            shine.sprite = art?.bigGlow;
            shine.enabled = shine.sprite != null && !locked;
            for (int i = 0; i < lights.Count; i++) { lights[i].sprite = art?.bigLights[i]; lights[i].enabled = shine.enabled; }
            foreach (Image mote in motes) mote.enabled = mote.sprite != null && !locked;
            nameText.Text = katana.Name;
            nameText.color = locked ? UiTheme.Dim : Palette.Gold;
            state.Text = katana.Boss == null ? "Funky's own" : "From " + BossCatalog.Find(katana.Boss).Name;
            count.Text = carousel.Index + 1 + " of " + Katanas.All.Length;
            story.Text = locked ? missing : katana.Story;
            story.color = locked ? UiTheme.Dim : Palette.Cream;
            bonus.Text = katana.Bonus;
            button.Text = locked ? "Not earned yet" : worn ? "Equipped" : "Equip";
            button.Locked = worn || locked;
            Glow();

            prompts.Clear();
            prompts.Add(PromptAction.Navigate, "Turn");
            if (!worn && !locked) prompts.Add(PromptAction.Confirm, "Equip");
            prompts.Add(PromptAction.Terms, "Explain", NextTerm);
            prompts.Add(PromptAction.Back, "Back", OnBack);
        }

        /// <summary>The light beside the steel breathes, and one of the nine in it walks to the tip.</summary>
        private void Glow()
        {
            if (!shine.enabled) return;
            bool calm = UiServices.Settings.ReducedFlashing;
            KatanaGlow glow = KatanaGlow.Of(Shown.Art);
            shine.color = Palette.Alpha(Color.white, glow.Strength(Time.unscaledTime, calm));
            for (int i = 0; i < lights.Count; i++) lights[i].color = Palette.Alpha(Color.white, KatanaGlow.Light(i, Time.unscaledTime, calm));
            UiRect r = UiLayout.Katana.Blade;
            const int size = UiLayout.Katana.Mote;
            for (int i = 0; i < motes.Count; i++)
            {
                Vector3 at = glow.Mote(i, Time.unscaledTime, calm);
                UiKit.Place(motes[i], new UiRect(r.X + r.W / 2 + Mathf.RoundToInt(at.x * r.W * .46f) - size / 2, r.Y + r.H / 2 - Mathf.RoundToInt(at.y * r.H * .42f) - size / 2, size, size));
                motes[i].color = Palette.Alpha(i % 2 == 0 ? glow.First : glow.Second, at.z);
            }
        }

        /// <summary>He takes the katana the plate tells about.</summary>
        public void Equip()
        {
            if (Shown == null || Shown.Id == KatanaShelf.Current.Worn) return;
            if (!KatanaShelf.Current.Owns(Shown.Id)) { Refuse(); return; }
            KatanaShelf.Current.Wear(Shown.Id);
            if (KatanaRack.Current != null) KatanaRack.Current.Take();
            ShowKatana();
        }

        /// <summary>He reaches for one that is not his yet. The one he wears refuses nothing.</summary>
        private void Refuse() { if (KatanaRack.Current != null && !KatanaShelf.Current.Owns(Shown.Id)) KatanaRack.Current.Refuse(); }

        private void ClickWheel(Vector2 screen)
        {
            Camera view = Camera.main;
            if (view == null || KatanaRack.Current == null) return;
            int at = KatanaRack.Current.At(view.ScreenToWorldPoint(screen));
            if (at >= 0) carousel.Select(at);
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            Glow();
            if (IsTop && Ready) carousel.PollWheel();
        }

        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }
    }
}
