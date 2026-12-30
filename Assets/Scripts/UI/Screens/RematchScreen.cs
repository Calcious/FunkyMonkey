using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The Shrine's arcade cabinet: fight a beaten boss again. The player picks how well the boss has rehearsed and whether
    /// the introduction plays. It tells that they practiced, never what they learned.
    /// Bosses that are not beaten, or not playable, are never mentioned here.
    /// </summary>
    public sealed class RematchScreen : UiScreen
    {
        private readonly List<Rival> rivals = new List<Rival>();
        private readonly List<HeatButton> heats = new List<HeatButton>();
        private List<BossCard> records = new List<BossCard>();
        private RectTransform page, stats;
        private UiPrompts prompts;
        private UiCarousel carousel;
        private UiControl start;
        private UiButton intros;
        private Image portrait;
        private PixelText nameText, genreText, heatTitle;
        private UiFlames fire, frontFire;
        private bool leaving;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => start;

        /// <summary>The boss on the screen of the cabinet, or null when nobody was beaten yet.</summary>
        public BossCard Shown => records.Count > 0 ? records[carousel.Index] : null;
        public IReadOnlyList<BossCard> Records => records;
        /// <summary>The chosen step of RematchHeat.</summary>
        public int Heat { get; private set; }
        /// <summary>Moves through the bosses; wraps around.</summary>
        public void Browse(int by) => carousel.Browse(by);

        /// <summary>Bosses that were beaten and can be fought today, in catalog order, Mainstream Mantis last.</summary>
        public static List<BossCard> Beaten(IProgressView progress)
        {
            var list = new List<BossCard>();
            foreach (BossCard card in BossCatalog.Bosses) if (progress.IsCleared(card.Id) && progress.IsAvailable(card.Id)) list.Add(card);
            if (progress.IsCleared(BossIds.MainstreamMantis) && progress.IsAvailable(BossIds.MainstreamMantis)) list.Add(BossCatalog.Mantis);
            return list;
        }

        protected override void Build()
        {
            UiKit.Backdrop(Root, UiTheme.Picture("bg_arcade"));
            Frame.SetAsLastSibling();
            UiKit.Label(Frame, "Rematch", UiLayout.Arcade.Sign, Palette.Gold, TextAlign.Center, big: true);
            page = UiKit.Group(Frame, "Page", UiLayout.Full);
            prompts = UiKit.Prompts(Frame);
        }

        protected override void OnOpened()
        {
            leaving = false;
            UiKit.Clear(page);
            rivals.Clear();
            heats.Clear();
            prompts.Clear();
            records = Beaten(UiServices.Progress);
            carousel = new UiCarousel(records.Count, 0, ShowRival);
            if (records.Count == 0) BuildEmpty(); else BuildFights();
        }

        private void BuildEmpty()
        {
            UiKit.Label(page, "Nobody to play yet", UiLayout.Arcade.EmptyTitle, Palette.Gold, TextAlign.Center, big: true);
            UiKit.Label(page, "Beat a boss on a Venture first. After that they wait right here for a rematch, whenever you like.", UiLayout.Arcade.EmptyText, Palette.Cream, TextAlign.Center, TextAlign.Start, wrap: true);
            UiKit.Img(page, "arcade_start", UiLayout.Arcade.Start, new Color(.4f, .4f, .45f, 1f)); // unlit
            UiButton back = UiKit.Button(page, "Back", UiLayout.Arcade.EmptyBack, OnBack);
            back.ConfirmSound = null; // OnBack plays its own
            back.Link(null, null, null, null);
            start = back;
            prompts.Add(PromptAction.Back, "Back", OnBack);
        }

        private void BuildFights()
        {
            RectTransform box = UiKit.Group(page, "Portrait", UiLayout.Arcade.Portrait);
            UiRect p = UiLayout.Arcade.Portrait, whole = new UiRect(0, 0, p.W, p.H);
            fire = UiFlames.Create(box, UiLayout.Arcade.Fire, 0, 1);
            portrait = UiKit.Icon(box, "icon_shrine_96", whole);
            frontFire = UiFlames.Create(box, UiLayout.Arcade.Fire, 0, 4);
            UiKit.Img(box, "arcade_frame", whole);
            nameText = UiKit.Label(page, "", UiLayout.Arcade.Name, Palette.Gold, big: true);
            genreText = UiKit.Label(page, "", UiLayout.Arcade.Genre, Palette.Cream);
            stats = UiKit.Group(page, "Stats", UiLayout.Full);
            for (int i = 0; i < records.Count; i++) rivals.Add(new Rival(page, records[i], UiLayout.Arcade.Rival(i, records.Count), i, carousel));
            UiRect first = UiLayout.Arcade.Rival(0, records.Count), last = UiLayout.Arcade.Rival(records.Count - 1, records.Count);
            carousel.AddArrows(page, new UiRect(first.X, first.Y, last.Right - first.X, first.H));

            heatTitle = UiKit.Label(page, HeatQuestion, UiLayout.Arcade.HeatTitle, Palette.Gold);
            for (int i = 0; i < RematchHeat.Count; i++)
            {
                int step = i;
                UiRect r = UiLayout.Arcade.Heat.Column(i, UiLayout.Arcade.HeatStep);
                var button = UiKit.Group(page, "Heat " + RematchHeat.Names[i], r).gameObject.AddComponent<HeatButton>();
                button.Build(i, r);
                button.Submitted += () => ChooseHeat(step);
                heats.Add(button);
            }
            intros = UiKit.Button(page, "", UiLayout.Arcade.Intros, SwitchIntros);
            intros.gameObject.name = "Button Boss intros";
            var go = UiKit.Group(page, "Button Start", UiLayout.Arcade.Start).gameObject.AddComponent<StartButton>();
            go.Build(UiLayout.Arcade.Start);
            go.Submitted += Play;
            start = go;
            carousel.Drive(start);

            for (int i = 0; i < heats.Count; i++) heats[i].Link(start, intros, i > 0 ? heats[i - 1] : null, i + 1 < heats.Count ? (UiControl)heats[i + 1] : start);
            ShowIntros();
            ShowRival();
        }

        private const string HeatQuestion = "How much have they practiced?", NoPractice = "He never practices. He has people for that.";
        /// <summary>Mainstream Mantis has no levels of practice, so there is only one way to fight him.</summary>
        private bool Practices => System.Array.IndexOf(BossIds.Standard, Shown.Id) >= 0;

        private void ShowRival()
        {
            BossCard card = Shown;
            UiKit.SetIcon(portrait, UiTheme.Portrait(card.Id, 96), new UiRect(0, 0, UiLayout.Arcade.Portrait.W, UiLayout.Arcade.Portrait.H));
            nameText.Text = card.Name;
            nameText.color = UiTheme.Rgb(MoveBrand.OfBoss(card.Id).TextColor);
            genreText.Text = card.Genre;
            for (int i = 0; i < rivals.Count; i++) rivals[i].Show(i == carousel.Index);
            heatTitle.Text = Practices ? HeatQuestion : NoPractice;
            for (int i = 1; i < heats.Count; i++) heats[i].gameObject.SetActive(Practices);
            heats[0].Link(start, intros, null, Practices && heats.Count > 1 ? (UiControl)heats[1] : start);
            ChooseHeat(UiServices.Progress.Growth(card.Id)); // starts at what the boss would be today
        }

        /// <summary>Picks a step for the shown boss. Nothing is saved.</summary>
        public void ChooseHeat(int step)
        {
            if (leaving) return;
            Heat = Practices ? Mathf.Clamp(step, 0, RematchHeat.Count - 1) : 0;
            ShowStats(UiServices.Progress.Record(Shown.Id));
            fire.Level = Heat;
            frontFire.Level = Mathf.Min(Heat, 1);
            for (int i = 0; i < heats.Count; i++) heats[i].Chosen = i == Heat;
            intros.Link(heats[Heat], start, null, start);
            start.Link(heats[Heat], intros, null, null); // left and right browse the bosses
        }

        /// <summary>Plays or skips the introduction before a rematch. Remembered with the options, not with the progress.</summary>
        public void SwitchIntros()
        {
            UiServices.Settings.RematchIntros = !UiServices.Settings.RematchIntros;
            UiServices.Settings.Save();
            ShowIntros();
        }

        private void ShowIntros()
        {
            intros.Text = "Boss intros: " + (UiServices.Settings.RematchIntros ? "Play" : "Skip");
            prompts.Clear();
            if (records.Count > 1) prompts.Add(PromptAction.Navigate, "Browse");
            prompts.Add(PromptAction.Confirm, "Select").Add(PromptAction.Back, "Back", OnBack);
        }

        private void ShowStats(DuelRecord duels)
        {
            UiKit.Clear(stats);
            if (duels == null || !duels.HasWin)
            {
                UiKit.Label(stats, "Beaten before records were kept. A rematch sets your first grade and best time.", UiLayout.Arcade.Note, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
                return;
            }
            StepRecord at = duels.At(Heat + 1);
            if (at != null) GradeText.Create(stats, at.best.grade, UiLayout.Arcade.Grade, 2);
            else UiKit.Label(stats, "-", UiLayout.Arcade.Grade, UiTheme.Dim, TextAlign.Center, TextAlign.Center);
            UiKit.Label(stats, "Best run", UiLayout.Arcade.Best, Palette.Gold);
            UiKit.Label(stats, "All fights", UiLayout.Arcade.All, Palette.Gold);
            string[,] lines =
            {
                { "Time", at != null ? DuelGrading.Clock(at.best.stats.seconds) : "-", "Fastest", DuelGrading.Clock(duels.fastestSeconds) },
                { "Hits taken", at != null ? at.best.stats.hitsTaken.ToString() : "-", "Won", duels.wins.ToString() },
                { "Flasks", at != null ? at.best.stats.flasksUsed.ToString() : "-", "Lost", duels.losses.ToString() }
            };
            for (int i = 0; i < 3; i++)
            {
                UiKit.Label(stats, lines[i, 0], UiLayout.Arcade.Best.Row(i + 1, UiLayout.Arcade.LineStep), Palette.Aqua);
                UiKit.Label(stats, lines[i, 1], UiLayout.Arcade.BestValue.Row(i + 1, UiLayout.Arcade.LineStep), Palette.Cream);
                UiKit.Label(stats, lines[i, 2], UiLayout.Arcade.All.Row(i + 1, UiLayout.Arcade.LineStep), Palette.Aqua);
                UiKit.Label(stats, lines[i, 3], UiLayout.Arcade.AllValue.Row(i + 1, UiLayout.Arcade.LineStep), Palette.Cream);
            }
        }

        /// <summary>Starts the shown rematch, after the introduction unless it is switched off. Only the first call counts.</summary>
        public void Play()
        {
            if (leaving || Shown == null) return;
            BossCard card = Shown;
            int step = Heat;
            leaving = true;
            carousel.Enabled = false;
            void Go() => UiServices.Navigation.StartRematch(card.Id, step);
            if (UiServices.Settings.RematchIntros) UiKit.Ensure<BossShowcase>(gameObject).Play(card, Go); else Go();
        }

        protected override void Update()
        {
            base.Update();
            if (IsTop && Ready) carousel.PollWheel();
        }

        protected override void OnBack()
        {
            if (leaving) return;
            UiSignals.PlaySound(UiSignals.SoundBack);
            Close();
        }

        /// <summary>A beaten boss along the lower edge of the screen. The chosen one stands higher in a bright frame.</summary>
        private sealed class Rival
        {
            private readonly RectTransform root;
            private readonly Image frame;
            private readonly UiRect home;
            private bool chosen;

            public Rival(Transform parent, BossCard card, UiRect r, int index, UiCarousel carousel)
            {
                home = r;
                root = UiKit.Group(parent, card.Name, r);
                UiKit.Img(root, "white", new UiRect(2, 2, r.W - 4, r.H - 4), Color.Lerp(UiTheme.Rgb(card.Color), Palette.Ink, .55f));
                UiKit.Icon(root, card.Icon + "_32", new UiRect(0, 0, r.W, r.H));
                frame = UiKit.Img(root, "arcade_pick", new UiRect(0, 0, r.W, r.H), Palette.Aqua);
                UiClick.Add(root.gameObject, () => carousel.Select(index), on => Pose(on));
            }

            public void Show(bool on) { chosen = on; Pose(false); }

            private void Pose(bool hovered)
            {
                frame.color = chosen ? Palette.Gold : hovered ? Palette.Aqua : Palette.Alpha(Palette.Aqua, .35f);
                UiKit.Place(root, new UiRect(home.X, home.Y - (chosen || hovered ? UiLayout.Arcade.RackLift : 0), home.W, home.H));
            }
        }

        /// <summary>One step of practice: its name and as many sparks.</summary>
        private sealed class HeatButton : UiControl
        {
            private Image body;
            private PixelText label;
            private bool chosen;
            private UiRect size;

            public bool Chosen { get => chosen; set { chosen = value; Refresh(); } }

            public void Build(int step, UiRect r)
            {
                size = r;
                AddHitArea();
                body = UiKit.Img(transform, "heat_idle", new UiRect(0, 0, r.W, r.H));
                label = UiKit.Label(transform, RematchHeat.Names[step], UiLayout.Arcade.HeatName, Palette.Cream);
                for (int i = 0; i < step; i++) UiKit.Icon(transform, "spark", UiLayout.Arcade.Spark.Column(i, -8));
                Refresh();
            }

            protected override void Refresh()
            {
                if (label == null) return;
                UiKit.SetSprite(body, UiTheme.Get(chosen ? Focused ? "heat_on_focus" : "heat_on" : Focused ? "heat_focus" : "heat_idle"));
                UiKit.Place(body, new UiRect(0, 0, size.W, size.H));
                label.color = chosen ? Palette.Gold : Palette.Cream;
            }
        }

        /// <summary>The big round-cornered button of the cabinet.</summary>
        private sealed class StartButton : UiControl
        {
            private Image body;
            private PixelText label;

            public void Build(UiRect r)
            {
                AddHitArea();
                body = UiKit.Img(transform, "arcade_start", new UiRect(0, 0, r.W, r.H));
                label = UiKit.Label(transform, "Fight", new UiRect(0, 0, r.W, r.H - 8), Palette.Cream, TextAlign.Center, big: true);
                Refresh();
            }

            protected override void Refresh()
            {
                if (label == null) return;
                body.sprite = UiTheme.Get(Focused ? "arcade_start_on" : "arcade_start");
                label.color = Palette.Cream;
            }
        }
    }
}
