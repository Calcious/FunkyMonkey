using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Ten places to keep a combo with its Move Tech, Remix Attack, off-hand and katana. Outside the Shrine they can only be looked at.</summary>
    public sealed class SavedCombosScreen : UiScreen
    {
        private const int KatanaStep = LoadoutList.OffHandSlot + 1, Steps = KatanaStep + 1;
        private readonly List<UiControl> rows = new List<UiControl>();
        private readonly Image[] emblems = new Image[Steps];
        private readonly PixelText[] stepNames = new PixelText[Steps];
        private PixelText nameText, setName, setText, note;
        private UiButton load, save, delete;
        private UiPrompts prompts;
        private int current;
        private bool readOnly, picked;

        protected override int Order => 52; // opens from the loadout
        protected override UiControl DefaultFocus => rows[current];
        public int CurrentSlot => current;

        public void Show(bool viewOnly)
        {
            readOnly = viewOnly;
            Open();
        }

        protected override void Build()
        {
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            UiKit.Heading(Frame, "Saved combos");
            for (int i = 0; i < UiServices.Loadout.SavedSlots; i++) rows.Add(BuildRow(i));
            UiKit.Panel(Frame, UiLayout.Saves.Panel);
            RectTransform about = UiKit.Group(Frame, "About", UiLayout.Saves.Panel);
            nameText = UiKit.Label(about, "", UiLayout.Saves.Name, Palette.Gold, big: true);
            setName = UiTerms.On(UiKit.Label(about, "", UiLayout.Saves.SetName, Palette.Gold));
            setText = UiTerms.On(UiKit.Label(about, "", UiLayout.Saves.SetText, UiTheme.Dim));
            for (int i = 0; i < Steps; i++)
            {
                UiKit.Label(about, i == KatanaStep ? "Katana" : LoadoutList.SlotName(i), UiLayout.Saves.Step.Row(i, UiLayout.Saves.StepStep), UiTheme.Dim);
                emblems[i] = UiKit.Icon(about, MoveBrand.Funky.Emblem, UiLayout.Saves.StepEmblem.Row(i, UiLayout.Saves.StepStep));
                stepNames[i] = UiKit.Label(about, "", UiLayout.Saves.StepName.Row(i, UiLayout.Saves.StepStep), Palette.Cream);
            }
            note = UiKit.Label(about, "", UiLayout.Saves.Note, Palette.Ember, TextAlign.Start, TextAlign.Start, wrap: true);
            load = Action(about, "Load", UiLayout.Saves.Load, Load);
            save = Action(about, "Save here", UiLayout.Saves.Save, Save);
            delete = Action(about, "Delete", UiLayout.Saves.Delete, Delete);
            prompts = UiKit.Prompts(Frame);
        }

        private UiButton Action(Transform parent, string text, UiRect r, System.Action onSubmit)
        {
            UiButton button = UiKit.Button(parent, text, r, onSubmit);
            button.FocusGained += () => { Pick(true); SetPrompts(text); };
            return button;
        }

        private UiControl BuildRow(int index)
        {
            UiRect r = UiLayout.Saves.Row.Row(index, UiLayout.Saves.RowStep);
            var row = UiKit.Group(Frame, "Saved " + index, r).gameObject.AddComponent<SavedRow>();
            row.Build(index, r);
            row.FocusGained += () => { current = index; Pick(false); Describe(); };
            row.Submitted += () => Focus(Has(current) ? load : save);
            return row;
        }

        protected override void OnOpened()
        {
            Pick(false);
            Refresh();
        }

        private static bool Has(int slot) => UiServices.Loadout.Saved(slot) != null;

        private void Refresh()
        {
            for (int i = 0; i < rows.Count; i++) { ((SavedRow)rows[i]).Show(UiServices.Loadout.Saved(i)); rows[i].Locked = readOnly; }
            Describe();
        }

        /// <summary>While a button is being chosen its slot stays lit and the others ignore a passing pointer.</summary>
        private void Pick(bool on)
        {
            picked = on;
            for (int i = 0; i < rows.Count; i++) { rows[i].IgnoresHover = on; ((SavedRow)rows[i]).Picked = on && i == current; }
        }

        private void Describe()
        {
            SavedLoadout saved = UiServices.Loadout.Saved(current);
            nameText.Text = "Combo " + (current + 1);
            BuildConfig set = saved != null ? BuildConfigs.Of(saved.moves) : BuildConfig.None;
            setName.Text = saved != null ? BuildConfigs.Name(set) : "Empty";
            setName.color = set == BuildConfig.None ? UiTheme.Dim : Palette.Gold;
            setText.Text = saved != null ? BonusText.Config(set) : "";
            for (int i = 0; i < Steps; i++)
            {
                string id = IdOf(saved, i);
                bool any = !string.IsNullOrEmpty(id);
                MoveView move = any ? Find(i, id) : null;
                MoveBrand brand = i == KatanaStep ? MoveBrand.OfBoss(Katanas.BossOf(id)) : MoveBrand.Of(id);
                emblems[i].enabled = move != null;
                emblems[i].sprite = UiTheme.Emblem(brand);
                stepNames[i].Text = move != null ? move.Name : any ? "No longer known" : saved == null || i == LoadoutList.OffHandSlot ? "" : i == KatanaStep ? "Stays as it is" : "None";
                stepNames[i].color = move != null ? UiTheme.Rgb(brand.TextColor) : any ? Palette.Ember : UiTheme.Dim;
            }
            bool lost = saved != null && HasUnknown(saved);
            note.Text = lost ? "That step keeps what you have now." : readOnly ? "View only. Change moves at the Shrine." : saved == null ? "Save the combo you have equipped now." : "";
            note.color = lost ? Palette.Ember : UiTheme.Dim;
            load.gameObject.SetActive(!readOnly);
            save.gameObject.SetActive(!readOnly);
            delete.gameObject.SetActive(!readOnly);
            load.Locked = delete.Locked = saved == null;
            UiButton first = saved != null ? load : save;
            for (int i = 0; i < rows.Count; i++) rows[i].Link(rows[(i + rows.Count - 1) % rows.Count], rows[(i + 1) % rows.Count], null, readOnly ? null : first);
            load.Link(null, null, rows[current], save);
            save.Link(null, null, saved != null ? load : rows[current], saved != null ? delete : null);
            delete.Link(null, null, save, null);
            SetPrompts(readOnly ? null : saved != null ? "Choose" : "Save");
        }

        private void SetPrompts(string confirm)
        {
            prompts.Clear();
            if (confirm != null) prompts.Add(PromptAction.Confirm, confirm);
            prompts.Add(PromptAction.Terms, "Explain", NextTerm);
            prompts.Add(PromptAction.Back, "Back", OnBack);
        }

        private static string IdOf(SavedLoadout saved, int step) =>
            saved == null ? null : step == LoadoutList.TechSlot ? saved.moveTech : step == LoadoutList.RemixSlot ? saved.remixAttack : step == LoadoutList.OffHandSlot ? saved.offHand : step == KatanaStep ? saved.katana : saved.moves[step];

        private static MoveView Find(int step, string id)
        {
            if (step == KatanaStep)
            {
                Katana katana = KatanaShelf.Current.Owns(id) ? Katanas.Find(id) : null;
                return katana != null ? new MoveView(katana.Id, katana.Name, katana.Bonus) : null;
            }
            foreach (MoveView m in LoadoutList.Owned(UiServices.Loadout, step)) if (m.Id == id) return m;
            return null;
        }

        /// <summary>Whether an entry holds something Funky cannot do any more, as after a new game.</summary>
        public static bool HasUnknown(SavedLoadout saved)
        {
            for (int i = 0; i < Steps; i++) { string id = IdOf(saved, i); if (!string.IsNullOrEmpty(id) && Find(i, id) == null) return true; }
            return false;
        }

        private void Load()
        {
            if (readOnly || !UiServices.Loadout.LoadFrom(current)) return;
            UiSignals.LoadoutChanged?.Invoke();
            Close();
        }

        private void Save()
        {
            if (readOnly) return;
            if (Has(current)) Ask("Replace saved combo " + (current + 1) + " with the one you have equipped?", "Replace", Store); else Store();
        }

        private void Store()
        {
            UiServices.Loadout.SaveTo(current);
            Refresh();
            Focus(rows[current]);
        }

        private void Delete()
        {
            if (readOnly || !Has(current)) return;
            Ask("Delete saved combo " + (current + 1) + "? This cannot be undone.", "Delete", () => { UiServices.Loadout.Delete(current); Refresh(); Focus(rows[current]); });
        }

        private void Ask(string question, string yes, System.Action confirmed) => UiKit.Ensure<ConfirmDialog>(gameObject).Ask(question, yes, "Cancel", confirmed);

        protected override void OnBack()
        {
            UiSignals.PlaySound(UiSignals.SoundBack);
            if (picked) Focus(rows[current]); else Close();
        }

        /// <summary>One slot: whose moves the five steps are, the set they make, the Move Tech, the Remix Attack and the off-hand.</summary>
        private sealed class SavedRow : UiControl
        {
            private readonly Image[] steps = new Image[5];
            private Image body, tech, remix, hand;
            private PixelText set, mark;
            private UiRect size;
            private bool lit;

            public bool Picked { set { lit = value; Refresh(); } }

            public void Build(int index, UiRect r)
            {
                size = r;
                AddHitArea();
                body = UiKit.Img(transform, "row_idle", new UiRect(0, 0, r.W, r.H));
                UiKit.Label(transform, (index + 1).ToString(), UiLayout.Saves.Number, Palette.Gold, TextAlign.End);
                for (int i = 0; i < steps.Length; i++) steps[i] = UiKit.Icon(transform, MoveBrand.Funky.Emblem, UiLayout.Saves.Emblem.Column(i, UiLayout.Saves.EmblemStep));
                tech = UiKit.Icon(transform, "tech_dodge", UiLayout.Saves.Tech);
                remix = UiKit.Icon(transform, "remix_goat_16", UiLayout.Saves.Remix);
                hand = UiKit.Icon(transform, "hand_kunai_16", UiLayout.Saves.Hand);
                mark = UiKit.Label(transform, "!", UiLayout.Saves.Mark, Palette.Ember, TextAlign.Center);
                set = UiKit.Label(transform, "", UiLayout.Saves.Set, UiTheme.Dim);
                Refresh();
            }

            public void Show(SavedLoadout saved)
            {
                for (int i = 0; i < steps.Length; i++)
                {
                    steps[i].enabled = saved != null;
                    if (saved != null) steps[i].sprite = UiTheme.Emblem(MoveBrand.Of(saved.moves[i]));
                }
                RemixAttack attack = saved != null ? RemixAttacks.Find(saved.remixAttack) : null;
                UiKit.SetIcon(tech, saved != null ? UiTheme.Tech(saved.moveTech) : null, UiLayout.Saves.Tech);
                UiKit.SetIcon(remix, attack != null ? UiTheme.Get(attack.Icon + "_16") : null, UiLayout.Saves.Remix);
                OffHand thrown = saved != null ? OffHands.Find(saved.offHand) : null; // combos saved before there were off-hands have none
                UiKit.SetIcon(hand, thrown != null ? UiTheme.Get(thrown.Icon + "_16") : null, UiLayout.Saves.Hand);
                mark.enabled = saved != null && HasUnknown(saved);
                set.Text = saved != null ? BuildConfigs.Name(BuildConfigs.Of(saved.moves)) : "Empty";
                UiKit.Place(set, saved != null ? UiLayout.Saves.Set : new UiRect(UiLayout.Saves.Emblem.X, 0, 90, size.H));
            }

            protected override void Refresh()
            {
                if (set == null) return;
                bool on = Focused || lit;
                UiKit.SetSprite(body, UiTheme.Get(on ? "row_focus" : "row_idle"));
                UiKit.Place(body, new UiRect(0, 0, size.W + (on ? 9 : 0), size.H + (on ? 2 : 0)));
                set.color = on ? Palette.Cream : UiTheme.Dim;
            }
        }
    }
}
