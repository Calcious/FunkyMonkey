using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Combo, Move Tech, Remix Attack and off-hand editing by selection: pick a slot, then pick a move. Outside the Shrine it only shows them.
    /// A picked slot stays picked until a move is equipped, Back is pressed or another slot is clicked, so moving the
    /// pointer across the other slots on the way to the list cannot change it.
    /// Moves a boss has yet to teach follow the owned ones, greyed out: they can be read but never equipped.
    /// </summary>
    public sealed class LoadoutScreen : UiScreen
    {
        private const int TechRow = LoadoutList.TechSlot, RemixRow = LoadoutList.RemixSlot, LastRow = LoadoutList.OffHandSlot;
        private const float ShuffleStep = .05f, ShuffleFirst = .15f, ShuffleNext = .05f; // seconds: one change, until the first slot settles, then from slot to slot
        private readonly List<UiControl> slots = new List<UiControl>();
        private readonly List<MoveRow> rows = new List<MoveRow>();
        private readonly List<SetButton> sets = new List<SetButton>();
        private readonly ListWindow window = new ListWindow(UiLayout.Loadout.ListRows);
        private LoadoutList list;
        private PixelText listTitle, infoName, infoSmallName, infoOwner, infoText, traitName, traitText, infoBonus, readOnlyText;
        private Image infoIcon;
        private UiButton dice, saves;
        private SavedCombosScreen savedCombos;
        private float shuffleTime = -1f;
        private int shuffleTick;
        private BonusPanel bonuses;
        private UiScrollbar scrollbar;
        private UiPrompts prompts;
        private int current;
        private bool readOnly, choosing;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => slots[current];

        /// <param name="viewOnly">True outside the Shrine.</param>
        public void Show(bool viewOnly)
        {
            readOnly = viewOnly;
            current = 0;
            Pick(false);
            Open();
        }

        protected override void Build()
        {
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            UiKit.Heading(Frame, "Stylish Slashing");
            readOnlyText = UiKit.Label(Frame, "View only. Change moves at the Shrine.", UiLayout.Loadout.ReadOnly, Palette.Gold, TextAlign.End, TextAlign.Center, wrap: true);
            for (int i = 0; i <= LastRow; i++) slots.Add(BuildSlot(i));
            UiKit.LinkColumn(slots);
            BuildSet(MoveBrand.Funky);
            foreach (BossCard boss in BossCatalog.Bosses) BuildSet(MoveBrand.OfBoss(boss.Id));
            dice = TopButton("Shuffle", UiLayout.Loadout.Dice, Shuffle);
            dice.Icon = "dice_0";
            dice.ConfirmSound = null; // it has its own
            saves = TopButton("Saved combos", UiLayout.Loadout.Saves, OpenSaves);

            UiRect panel = UiLayout.Loadout.ListPanel, info = UiLayout.Loadout.Info;
            UiKit.Img(Frame, "panel_teal", panel);
            listTitle = UiKit.Label(Frame, "", new UiRect(panel.X + 14, panel.Y + 7, 280, 14), Palette.Gold);
            for (int i = 0; i < UiLayout.Loadout.ListRows; i++) rows.Add(BuildRow(i));
            scrollbar = UiScrollbar.Create(Frame, UiLayout.Loadout.Bar);
            UiKit.Panel(Frame, info);
            RectTransform about = UiKit.Group(Frame, "Info", info);
            infoName = UiKit.Label(about, "", UiLayout.Loadout.InfoName, Palette.Gold, big: true);
            infoSmallName = UiKit.Label(about, "", UiLayout.Loadout.InfoName, Palette.Gold);
            infoIcon = UiKit.Icon(about, "remix_goat", UiLayout.Loadout.RemixIcon);
            infoOwner = UiKit.Label(about, "", UiLayout.Loadout.InfoOwner, Palette.Cream);
            infoText = UiTerms.On(UiKit.Label(about, "", UiLayout.Loadout.InfoText, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true));
            traitName = UiTerms.On(UiKit.Label(about, "", UiLayout.Loadout.TraitName, Palette.Gold));
            traitText = UiTerms.On(UiKit.Label(about, "", UiLayout.Loadout.TraitText, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true));
            infoBonus = UiTerms.On(UiKit.Label(about, "", UiLayout.Loadout.InfoBonus, Palette.Gold));
            bonuses = new BonusPanel(Frame);
            prompts = UiKit.Prompts(Frame);
        }

        private UiButton TopButton(string text, UiRect r, System.Action onSubmit)
        {
            UiButton button = UiKit.Button(Frame, text, r, onSubmit);
            button.FocusGained += () => { Pick(false); ShowInfo(list.EquippedIndex); SetPrompts(-1, "Choose"); };
            return button;
        }

        private UiControl BuildSlot(int index)
        {
            UiRect r = UiLayout.Loadout.Slot(index);
            var slot = UiKit.Group(Frame, "Slot " + index, r).gameObject.AddComponent<SlotRow>();
            slot.Build(LoadoutList.SlotName(index), r, index == TechRow ? Palette.BrightTeal : index == RemixRow ? RemixTab : index == LastRow ? HandTab : Palette.DeepTeal);
            slot.FocusGained += () => { Pick(false); SelectSlot(index); SetPrompts(-1); };
            slot.Submitted += EnterList;
            return slot;
        }

        private void BuildSet(MoveBrand brand)
        {
            UiRect r = UiLayout.Loadout.Set(sets.Count);
            var set = UiKit.Group(Frame, "Set " + brand.Name, r).gameObject.AddComponent<SetButton>();
            set.Build(brand, r);
            set.FocusGained += () => { Pick(false); ShowSet(brand); SetPrompts(-1, readOnly || !UiServices.Loadout.OwnsSet(brand.BossId) ? null : "Equip all five", true); };
            set.Submitted += () => EquipSet(brand);
            sets.Add(set);
        }

        private MoveRow BuildRow(int index)
        {
            UiRect r = UiLayout.Loadout.List.Row(index, UiLayout.Loadout.ListStep);
            var row = UiKit.Group(Frame, "Move " + index, r).gameObject.AddComponent<MoveRow>();
            row.Build(r);
            row.FocusGained += () => { Pick(true); ShowEntry(window.At(index)); };
            row.Submitted += () => Choose(index);
            row.MoveOverride = direction => PushList(index, direction);
            return row;
        }

        protected override void OnOpened()
        {
            list = new LoadoutList(UiServices.Loadout);
            readOnlyText.enabled = readOnly;
            dice.gameObject.SetActive(!readOnly);
            shuffleTime = -1f;
            dice.Icon = "dice_0";
            UiControl top = readOnly ? saves : dice, last = slots[LastRow];
            slots[0].Link(top, slots[1], null, null);
            last.Link(slots[LastRow - 1], top, null, null);
            int middle = sets.Count / 2;
            dice.Link(last, sets[middle - 2], slots[0], saves);
            saves.Link(last, sets[middle + 2], readOnly ? slots[0] : dice, null);
            RefreshSlots();
            SelectSlot(0);
            SetPrompts(-1);
        }

        private static MoveView Find(IReadOnlyList<MoveView> all, string id)
        {
            foreach (MoveView m in all) if (m.Id == id) return m;
            return null;
        }

        private void RefreshSlots()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                MoveView m = Find(LoadoutList.Owned(UiServices.Loadout, i), list.EquippedId(i));
                ((SlotRow)slots[i]).SetMove(m);
            }
            var now = new string[TechRow];
            for (int i = 0; i < TechRow; i++) now[i] = list.EquippedId(i);
            foreach (SetButton set in sets)
            {
                bool owned = UiServices.Loadout.OwnsSet(set.Brand.BossId);
                set.Show(owned, owned && BuildBonuses.Count(now, set.Brand.BossId) == TechRow);
                set.Locked = readOnly || !owned;
            }
        }

        private void SelectSlot(int index)
        {
            current = index;
            listTitle.Text = index == TechRow ? "Move Techs" : index == RemixRow ? "Remix Attacks" : index == LastRow ? "Things to throw" : "Moves for " + (ComboSlot)index;
            list.Fill(index);
            window.Reset(list.Count);
            RefreshList();
            ShowInfo(list.EquippedIndex);
        }

        private void RefreshList()
        {
            int equipped = list.EquippedIndex, shown = Mathf.Min(rows.Count, list.Count);
            for (int i = 0; i < rows.Count; i++)
            {
                int entry = window.At(i);
                rows[i].gameObject.SetActive(entry >= 0);
                if (entry < 0) continue;
                rows[i].Show(list[entry], entry == equipped);
                rows[i].Locked = readOnly || !list.CanEquip(entry);
                rows[i].Link(i == 0 ? sets[sets.Count / 2] : (Selectable)rows[i - 1], rows[Mathf.Min(shown - 1, i + 1)], slots[current], null);
            }
            for (int i = 0; i < sets.Count; i++)
                sets[i].Link(readOnly || i > sets.Count / 2 ? saves : dice, shown > 0 ? rows[0] : null, i > 0 ? sets[i - 1] : slots[0], i + 1 < sets.Count ? sets[i + 1] : null);
            scrollbar.Set(window.Offset, window.Rows, window.Count);
            foreach (UiControl s in slots)
            {
                Navigation n = s.navigation;
                n.selectOnRight = shown > 0 ? rows[0] : null;
                s.navigation = n;
            }
        }

        /// <summary>While a move is being chosen, its slot stays lit and the others ignore a passing pointer.</summary>
        private void Pick(bool picked)
        {
            choosing = picked;
            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].IgnoresHover = picked;
                ((SlotRow)slots[i]).Picked = picked && i == current;
            }
        }

        /// <summary>The slot being edited, and whether the player has settled on it.</summary>
        public int CurrentSlot => current;
        public bool Choosing => choosing;

        private void EnterList()
        {
            if (list.Count == 0) return;
            int row = window.Reveal(Mathf.Max(0, list.EquippedIndex));
            RefreshList();
            Focus(rows[row]);
        }

        private void Choose(int row)
        {
            if (readOnly || !list.TryEquip(window.At(row))) return;
            RefreshSlots();
            Focus(slots[current]); // focusing the slot redraws the list
        }

        /// <summary>All five moves of one owner at once. Move Tech, Remix Attack, off-hand and relics stay.</summary>
        private void EquipSet(MoveBrand brand)
        {
            if (readOnly || !UiServices.Loadout.EquipSet(brand.BossId)) return;
            UiSignals.LoadoutChanged?.Invoke();
            shuffleTime = -1f; // a set chosen while the slots still spin wins
            dice.Icon = "dice_0";
            RefreshSlots();
            SelectSlot(current);
            ShowSet(brand);
        }

        /// <summary>Rolls a new combo. The slots spin and settle one after the other.</summary>
        private void Shuffle()
        {
            if (readOnly) return;
            UiServices.Loadout.Randomize();
            UiSignals.LoadoutChanged?.Invoke();
            UiSignals.PlaySound(AudioRoutes.Dice);
            if (choosing) Focus(slots[current]);
            Pick(false);
            SelectSlot(current);
            shuffleTime = 0f;
            shuffleTick = -1;
            if (UiServices.Settings.ReducedFlashing) shuffleTime = ShuffleEnd;
            Spin();
        }

        private static float ShuffleEnd => ShuffleFirst + LastRow * ShuffleNext;

        private void Spin()
        {
            int tick = Mathf.FloorToInt(shuffleTime / ShuffleStep);
            if (tick == shuffleTick) return;
            shuffleTick = tick;
            bool done = shuffleTime >= ShuffleEnd;
            dice.Icon = done ? "dice_0" : "dice_" + (1 + tick % 2);
            RefreshSlots();
            if (done) { shuffleTime = -1f; return; }
            for (int i = 0; i < slots.Count; i++)
            {
                IReadOnlyList<MoveView> owned = LoadoutList.Owned(UiServices.Loadout, i);
                if (owned.Count > 0 && shuffleTime < ShuffleFirst + i * ShuffleNext) ((SlotRow)slots[i]).SetMove(owned[(tick * 3 + i * 2) % owned.Count]);
            }
        }

        private void OpenSaves()
        {
            if (savedCombos == null)
            {
                savedCombos = UiKit.Ensure<SavedCombosScreen>(gameObject);
                savedCombos.Closed += () => { if (!IsOpen) return; Pick(false); RefreshSlots(); SelectSlot(current); };
            }
            savedCombos.Show(readOnly);
        }

        /// <summary>At the first or last row the list moves under the focus instead.</summary>
        private bool PushList(int row, MoveDirection direction)
        {
            int by = direction == MoveDirection.Up && row == 0 ? -1 : direction == MoveDirection.Down && row == rows.Count - 1 ? 1 : 0;
            return by != 0 && ScrollList(by);
        }

        private bool ScrollList(int by)
        {
            if (!window.Scroll(by)) return false;
            RefreshList();
            int focused = rows.FindIndex(r => r.Focused);
            if (focused >= 0) ShowEntry(window.At(focused));
            UiSignals.PlaySound(UiSignals.SoundMove);
            return true;
        }

        protected override void Update()
        {
            base.Update();
            if (IsOpen && shuffleTime >= 0f) { shuffleTime += Time.unscaledDeltaTime; Spin(); }
            if (!IsTop || !Ready) return;
            if (!readOnly && UiInput.TakeDice()) Shuffle();
            else if (UiInput.TakeSaves()) { UiSignals.PlaySound(UiSignals.SoundConfirm); OpenSaves(); return; }
            float wheel = UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.scroll.ReadValue().y : 0f;
            if (wheel != 0f) ScrollList(wheel > 0f ? -1 : 1);
        }

        private void ShowEntry(int entry) { ShowInfo(entry); SetPrompts(entry); }

        private void ShowInfo(int entry)
        {
            bool any = entry >= 0;
            LockedView locked = any ? list[entry].Locked : null;
            MoveView move = any ? list[entry].Move : null;
            MoveBrand brand = move != null ? MoveBrand.Of(move.Id) : null;
            RemixAttack remix = move != null ? RemixAttacks.Find(move.Id) : null;
            OffHand hand = move != null ? OffHands.Find(move.Id) : null;
            string picture = remix != null ? remix.Icon : hand?.Icon;
            MoveTrait trait = move != null ? MoveTraits.Of(move.Id) : null;
            string title = MoveBrand.Headline(locked != null ? locked.Name : move != null ? move.Name : "Empty");
            bool large = picture == null && UiTheme.Display.Measure(title) <= UiLayout.Loadout.InfoName.W;
            infoName.Text = large ? title : "";
            infoSmallName.Text = large ? "" : title;
            infoIcon.enabled = picture != null;
            if (picture != null) infoIcon.sprite = UiTheme.Get(picture);
            UiKit.Place(infoSmallName, picture != null ? UiLayout.Loadout.RemixName : UiLayout.Loadout.InfoName);
            UiKit.Place(infoOwner, picture != null ? UiLayout.Loadout.RemixOwner : UiLayout.Loadout.InfoOwner);
            infoName.color = infoOwner.color = brand == null ? UiTheme.Dim : UiTheme.Rgb(brand.TextColor);
            infoSmallName.color = picture != null ? Palette.Cream : infoName.color;
            infoOwner.Text = brand != null ? brand.Origin : locked != null ? "Not learned yet" : "";
            infoText.Text = locked != null ? locked.Hint : trait == null && picture == null ? move != null ? move.Description : "" : BonusText.Fit(move.Description, UiTheme.Body, UiLayout.Loadout.InfoText.W, UiLayout.Loadout.TextLines);
            infoText.color = locked != null ? Palette.Cream : UiTheme.Dim;
            traitName.Text = remix != null ? "Extra" : hand != null ? "Charges" : trait != null ? trait.Name : "";
            traitText.Text = remix != null ? remix.Extra : hand != null ? BonusText.Throws(hand) : trait != null ? trait.Text : "";
            infoBonus.color = brand != null && picture == null ? UiTheme.Rgb(brand.TextColor) : UiTheme.Dim;
            infoBonus.Text = remix != null ? "Ready when the Remix Meter is full" : hand != null ? "Throw it any time, even in the middle of a combo" : current >= TechRow || !any ? "" : BonusText.PerMove(locked != null ? locked.BossId : brand.BossId);
            ShowBonuses(move);
        }

        /// <summary>What pressing an emblem does: whose moves they are, which ones, and the build they make.</summary>
        private void ShowSet(MoveBrand brand)
        {
            bool owned = UiServices.Loadout.OwnsSet(brand.BossId);
            string[] ids = MoveIds.SetOf(brand.BossId), now = new string[TechRow];
            string names = "";
            for (int i = 0; i < TechRow; i++)
            {
                now[i] = list.EquippedId(i);
                string name = brand.BossId != null ? RemixNames.Move(brand.BossId, (ComboSlot)i) : i < ids.Length ? Find(UiServices.Loadout.OwnedMoves, ids[i])?.Name ?? "" : "";
                names += (i > 0 ? ", " : "") + MoveBrand.Headline(name);
            }
            bool complete = owned && BuildBonuses.Count(now, brand.BossId) == TechRow;
            infoName.Text = "";
            infoIcon.enabled = false;
            UiKit.Place(infoSmallName, UiLayout.Loadout.InfoName);
            UiKit.Place(infoOwner, UiLayout.Loadout.InfoOwner);
            infoSmallName.Text = brand.BossId == null ? "All of Funky's own moves" : "All five " + brand.Name + " moves";
            infoSmallName.color = infoBonus.color = owned ? UiTheme.Rgb(brand.TextColor) : UiTheme.Dim;
            infoOwner.color = owned ? Palette.Gold : UiTheme.Dim;
            infoOwner.Text = !owned ? "Not learned yet" : complete ? "Equipped" : "One press fills your whole combo";
            infoText.color = owned ? UiTheme.Dim : Palette.Cream;
            infoText.Text = owned ? names + "." : "Beat " + BossCatalog.Find(brand.BossId).Name + " to learn these moves.";
            traitName.Text = BuildConfigs.Name(BuildConfig.SoloAct);
            traitText.Text = BuildConfigs.Reward(BuildConfig.SoloAct) + ". Everything besides the five moves stays as it is.";
            infoBonus.Text = BonusText.PerMove(brand.BossId);
            bonuses.Show(now, owned && !complete && !readOnly ? ids : null, null, UiServices.Relics.CriticalsOff);
        }

        /// <summary>The equipped build, or what it would become with the move being looked at.</summary>
        private void ShowBonuses(MoveView candidate)
        {
            var now = new string[TechRow];
            for (int i = 0; i < TechRow; i++) now[i] = list.EquippedId(i);
            string[] then = null;
            if (choosing && !readOnly && current < TechRow && candidate != null && candidate.Id != now[current])
            {
                then = (string[])now.Clone();
                then[current] = candidate.Id;
            }
            bonuses.Show(now, then, candidate != null ? candidate.Id : null, UiServices.Relics.CriticalsOff);
        }

        /// <param name="entry">Focused list entry, or -1 while a slot has the focus.</param>
        /// <param name="set">An emblem has the focus: without "confirm" it cannot be pressed.</param>
        private void SetPrompts(int entry, string confirm = null, bool set = false)
        {
            prompts.Clear();
            if (entry < 0 && !(set && confirm == null)) prompts.Add(PromptAction.Confirm, confirm ?? (readOnly ? "Look" : "Change"));
            else if (!readOnly && list.CanEquip(entry)) prompts.Add(PromptAction.Confirm, "Equip");
            prompts.Add(PromptAction.Terms, "Explain", NextTerm);
            if (!readOnly) prompts.Add(PromptAction.Dice, "Shuffle", Shuffle);
            prompts.Add(PromptAction.Saves, "Saved combos", OpenSaves);
            prompts.Add(PromptAction.Back, "Back", OnBack);
        }

        protected override void OnBack()
        {
            UiSignals.PlaySound(UiSignals.SoundBack);
            if (choosing) Focus(slots[current]); else Close();
        }

        private static readonly Color RemixTab = new Color32(0x9A, 0x2C, 0x6E, 255), HandTab = new Color32(0x8A, 0x5A, 0x1E, 255);

        /// <summary>An owner's emblem: all five moves at once. Lit from below while the combo is all theirs, grey until they are learned.</summary>
        private sealed class SetButton : UiControl
        {
            private static readonly Color LockedArt = new Color(.42f, .5f, .52f, 1f);
            private Image body, glow, emblem;
            private UiRect size;
            private bool owned, complete;
            public MoveBrand Brand { get; private set; }
            /// <summary>The whole combo is this owner's.</summary>
            public bool Complete => complete;

            public void Build(MoveBrand brand, UiRect r)
            {
                Brand = brand;
                size = r;
                AddHitArea();
                body = UiKit.Img(transform, "set_idle", new UiRect(0, 0, r.W, r.H));
                glow = UiKit.Img(transform, "set_glow", new UiRect(0, 0, r.W, r.H), UiTheme.Rgb(brand.Color));
                emblem = UiKit.Icon(transform, UiTheme.Emblem(brand), new UiRect(0, 0, r.W, r.H));
                Refresh();
            }

            public void Show(bool isOwned, bool isComplete) { owned = isOwned; complete = isComplete; Refresh(); }

            protected override void Refresh()
            {
                if (emblem == null) return;
                UiKit.SetSprite(body, UiTheme.Get(Focused ? "set_focus" : owned ? "set_idle" : "set_off"));
                glow.enabled = complete;
                emblem.color = owned ? Color.white : LockedArt;
            }
        }

        /// <summary>One entry with its owner's emblem, color and name. Unlearned ones are greyed out behind a padlock.</summary>
        private sealed class MoveRow : UiControl
        {
            private const int Grow = 10;
            private static readonly Color LockedArt = new Color(.55f, .62f, .64f, 1f);
            private Image body, edge, padlock, emblem;
            private PixelText label, side;
            private UiRect size;
            private Color sideColor = Palette.Cream;
            private bool unlearned;

            public void Build(UiRect r)
            {
                size = r;
                AddHitArea();
                body = UiKit.Img(transform, "btn_idle", new UiRect(0, 0, r.W, r.H));
                edge = UiKit.Img(transform, "edge_brand", new UiRect(0, 0, 11, r.H));
                padlock = UiKit.Icon(transform, "lock_steel", new UiRect(14, 0, 14, r.H));
                emblem = UiKit.Icon(transform, "icon_shrine_15", new UiRect(33, 0, 15, r.H), LockedArt);
                label = UiKit.Label(transform, "", new UiRect(18, 0, r.W - 30, r.H), Palette.Cream);
                side = UiKit.Label(transform, "", new UiRect(0, 0, r.W - 14, r.H), UiTheme.Dim, TextAlign.End);
                Refresh();
            }

            public void Show(LoadoutList.Entry entry, bool equipped)
            {
                unlearned = entry.Locked != null;
                padlock.enabled = unlearned;
                edge.enabled = !unlearned;
                BossCard card = unlearned ? BossCatalog.Find(entry.Locked.BossId) : null;
                MoveBrand brand = unlearned ? null : MoveBrand.Of(entry.Move.Id);
                emblem.sprite = unlearned ? UiTheme.Get((card ?? BossCatalog.Shrine).Icon + "_15") : UiTheme.Emblem(brand);
                emblem.color = unlearned ? LockedArt : Color.white;
                if (brand != null) edge.color = UiTheme.Rgb(brand.Color);
                label.Text = !unlearned ? entry.Move.Name : card != null ? card.ShortName : "Boss";
                side.Text = unlearned ? entry.Locked.Name : equipped ? "Equipped" : brand.Name;
                sideColor = unlearned ? UiTheme.Dim : equipped ? Palette.Gold : UiTheme.Rgb(brand.TextColor);
                Refresh();
            }

            protected override void Refresh()
            {
                if (side == null) return;
                bool off = unlearned || Locked;
                UiKit.SetSprite(body, UiTheme.Get(Focused ? off ? "btn_press" : "btn_focus" : unlearned ? "btn_off" : "btn_idle"));
                UiKit.Place(body, new UiRect(0, 0, size.W + (Focused ? Grow : 0), size.H));
                int x = unlearned ? 33 : Focused ? 23 : 15;
                UiKit.SetIcon(emblem, emblem.sprite, new UiRect(x, 0, 15, size.H));
                UiKit.Place(label, new UiRect(x + 20, 0, size.W - 30, size.H));
                label.color = off ? UiTheme.Dim : Palette.Cream;
                side.color = Focused && !off ? Palette.Cream : sideColor; // colored words would drown in the highlight
            }
        }

        private sealed class SlotRow : UiControl
        {
            private Image body, tab, emblem, edge;
            private PixelText move;
            private UiRect size;
            private Color moveColor = UiTheme.Dim;
            private Color idleTab;
            private bool picked;

            /// <summary>Its move is being chosen in the list, so it stays lit without the focus.</summary>
            public bool Picked { set { picked = value; Refresh(); } }

            public void Build(string slotName, UiRect r, Color tabColor)
            {
                size = r;
                idleTab = tabColor;
                AddHitArea();
                body = UiKit.Img(transform, "row_idle", new UiRect(0, 0, r.W, r.H));
                tab = UiKit.Img(transform, "tab_white", new UiRect(10, 2, 78, 15));
                UiKit.Label(transform, slotName, new UiRect(10, 1, 78, 16), Palette.Cream, TextAlign.Center);
                emblem = UiKit.Icon(transform, MoveBrand.Funky.Emblem, new UiRect(97, 0, 15, r.H));
                edge = UiKit.Img(transform, "white", new UiRect(119, r.H - 5, 0, 1));
                move = UiKit.Label(transform, "", new UiRect(119, -1, 150, r.H), Palette.Cream);
                Refresh();
            }

            public void SetMove(MoveView view)
            {
                MoveBrand brand = view != null ? MoveBrand.Of(view.Id) : null;
                move.Text = view != null ? view.Name : "Empty";
                moveColor = brand != null ? UiTheme.Rgb(brand.TextColor) : UiTheme.Dim;
                emblem.enabled = edge.enabled = brand != null;
                if (brand != null)
                {
                    emblem.sprite = UiTheme.Emblem(brand);
                    edge.color = UiTheme.Rgb(brand.Color);
                    edge.rectTransform.sizeDelta = new Vector2(UiTheme.Body.Measure(view.Name), 1f);
                }
                Refresh();
            }

            protected override void Refresh()
            {
                if (body == null) return;
                bool lit = Focused || picked;
                UiKit.SetSprite(body, UiTheme.Get(lit ? "row_focus" : "row_idle"));
                UiKit.Place(body, new UiRect(0, 0, size.W + (lit ? 11 : 0), size.H + (lit ? 3 : 0)));
                tab.color = lit ? Palette.Magenta : idleTab;
                move.color = lit ? Palette.Cream : moveColor;
            }
        }
    }
}
