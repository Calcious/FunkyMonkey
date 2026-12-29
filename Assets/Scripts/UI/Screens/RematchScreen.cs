using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The Shrine jukebox: one record per beaten boss, to fight them again or to listen to their music. Opens over the Shrine.
    /// A song keeps playing when the screen closes, until Funky leaves the Shrine or stops it here.
    /// Bosses that are not beaten, or not playable, are never mentioned here.
    /// </summary>
    public sealed class RematchScreen : UiScreen
    {
        private const float SlideTime = .28f, StepDegrees = 15f, StepsPerSecond = 10f, CalmStepsPerSecond = 1.5f;
        private const float BubbleSpeed = 16f, CalmBubbleSpeed = 5f; // pixels per second
        private const int Bubbles = 14;

        private readonly List<RackItem> rack = new List<RackItem>();
        private readonly List<RectTransform> bubbles = new List<RectTransform>();
        private List<BossCard> records = new List<BossCard>();
        private RectTransform page, record, details;
        private UiPrompts prompts;
        private UiCarousel carousel;
        private UiButton button;
        private Image sleeveArt, portrait, vinyl, armUp, armDown;
        private PixelText sleeveName, nameText, genreText, caption;
        private PixelSpin label;
        private readonly List<UiFlames> fires = new List<UiFlames>();
        private UiRect recordHome;
        private float slide = 1f, spin;
        private bool leaving;
        private UiButton listen;
        private RectTransform tracks;
        private PixelText playingText;
        private readonly List<UiTrackRow> rows = new List<UiTrackRow>();
        /// <summary>True while the track list of the shown record is open.</summary>
        public bool Listening { get; private set; }
        /// <summary>The boss song that is on, or null for the music of the Shrine.</summary>
        public string PlayingTrack { get; private set; }
        public IReadOnlyList<UiTrackRow> TrackRows => rows;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => Listening ? FirstRow : button;
        private UiControl FirstRow => rows.Find(r => r.Playing) ?? (rows.Count > 0 ? rows[0] : null);

        /// <summary>The boss whose record is out, or null when there are none.</summary>
        public BossCard Shown => records.Count > 0 ? records[carousel.Index] : null;
        public IReadOnlyList<BossCard> Records => records;
        /// <summary>Moves through the records; wraps around.</summary>
        public void Browse(int by) => carousel.Browse(by);

        /// <summary>Bosses that were beaten and can be fought today, in catalog order.</summary>
        public static List<BossCard> Beaten(IProgressView progress)
        {
            var list = new List<BossCard>();
            foreach (BossCard card in BossCatalog.Bosses) if (progress.IsCleared(card.Id) && progress.IsAvailable(card.Id)) list.Add(card);
            return list;
        }

        protected override void Build()
        {
            UiKit.Backdrop(Root, UiTheme.Picture("bg_jukebox"));
            Frame.SetAsLastSibling();
            for (int i = 0; i < Bubbles; i++) bubbles.Add(UiKit.Icon(Frame, "bubble", UiLayout.Rematch.Bubble(i, 0)).rectTransform);
            UiKit.Label(Frame, "Jukebox", UiLayout.Rematch.Sign, Palette.Gold, TextAlign.Center, big: true);
            page = UiKit.Group(Frame, "Page", UiLayout.Full);
            prompts = UiKit.Place(UiKit.Prompts(Frame), UiLayout.Rematch.Hints);
        }

        protected override void OnOpened()
        {
            leaving = Listening = false;
            string current = AudioDirector.Instance != null ? AudioDirector.Instance.CurrentMusic : PlayingTrack;
            PlayingTrack = TrackCatalog.NameOf(current) != null ? current : null;
            rows.Clear();
            UiKit.Clear(page);
            rack.Clear();
            prompts.Clear();
            records = Beaten(UiServices.Progress);
            carousel = new UiCarousel(records.Count, 0, ShowRecord);
            if (records.Count == 0) BuildEmpty(); else BuildRecords();
            ShowPrompts();
        }

        private void BuildEmpty()
        {
            // Funky's own record keeps the turntable company until there is something to play.
            BuildTurntable(UiLayout.Rematch.EmptyRecord, UiLayout.Rematch.EmptyArm);
            vinyl.color = UiTheme.Rgb(MoveBrand.Funky.Color);
            label.Sprite = UiTheme.Get("brand_funky_48");
            slide = 1f;
            UiKit.Label(page, "No records yet", UiLayout.Rematch.EmptyTitle, Palette.Gold, big: true);
            UiKit.Label(page, "Beat a boss on a Venture first. Their record lands right here, ready for a rematch whenever you like.", UiLayout.Rematch.EmptyText, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
            button = UiKit.Button(page, "Back", UiLayout.Rematch.EmptyBack, OnBack);
            button.ConfirmSound = null; // OnBack plays its own
            button.Link(null, null, null, null);
        }

        private void ShowPrompts()
        {
            prompts.Clear();
            if (records.Count > 1) prompts.Add(PromptAction.Navigate, "Browse");
            prompts.Add(PromptAction.Confirm, Listening ? "Play" : "Select");
            prompts.Add(PromptAction.Back, "Back", OnBack);
        }

        private void BuildRecords()
        {
            BuildTurntable(UiLayout.Rematch.Record, UiLayout.Rematch.Arm);
            RectTransform sleeve = UiKit.Group(page, "Sleeve", UiLayout.Rematch.Sleeve);
            UiRect s = UiLayout.Rematch.Sleeve;
            sleeveArt = UiKit.Img(sleeve, "sleeve_art", new UiRect(0, 0, s.W, s.H));
            fires.Clear();
            BuildFire(sleeve);
            portrait = UiKit.Icon(sleeve, "icon_shrine_96", UiLayout.Rematch.Portrait);
            BuildFire(sleeve);
            UiKit.Img(sleeve, "white", UiLayout.Rematch.SleeveName, Palette.Ink);
            sleeveName = UiKit.Label(sleeve, "", UiLayout.Rematch.SleeveName, Palette.Cream, TextAlign.Center);
            UiKit.Img(sleeve, "sleeve_frame", new UiRect(0, 0, s.W, s.H));

            nameText = UiKit.Label(page, "", UiLayout.Rematch.Name, Palette.Gold, TextAlign.Start, TextAlign.End, true, true);
            genreText = UiKit.Label(page, "", UiLayout.Rematch.Genre, Palette.Cream);
            details = UiKit.Group(page, "Details", UiLayout.Full);
            button = UiKit.Button(page, "Rematch", UiLayout.Rematch.Play, Play);
            button.ConfirmSound = UiSignals.SoundNeedle;
            listen = UiKit.Button(page, "Listen", UiLayout.Rematch.Listen, Listen);
            listen.ConfirmSound = UiSignals.SoundNeedle;
            UiKit.LinkColumn(new UiControl[] { button, listen });
            carousel.Drive(button);
            carousel.Drive(listen);
            tracks = UiKit.Group(page, "Tracks", UiLayout.Full);
            playingText = UiKit.Label(page, "", UiLayout.Rematch.Playing, Palette.Gold);

            caption = UiKit.Label(page, "", UiLayout.Rematch.Caption, UiTheme.Dim);
            UiRect shelf = UiLayout.Rematch.Shelf(records.Count);
            for (int i = 0; i < records.Count; i++) rack.Add(new RackItem(page, records[i], UiLayout.Rematch.RackSleeve(i, records.Count), i, carousel));
            UiKit.Img(page, "shelf", shelf);
            carousel.AddArrows(page, new UiRect(shelf.X, UiLayout.Rematch.RackY, shelf.W, UiLayout.Rematch.RackSize));
            ShowRecord();
        }

        /// <summary>Behind the portrait the fire is as high as he has grown; a low one licks at it from the front.</summary>
        private void BuildFire(Transform sleeve)
        {
            for (int i = 0; i < 2; i++) fires.Add(UiFlames.Create(sleeve, UiLayout.Rematch.Fire.Column(i, UiLayout.Rematch.FireStep), 0, fires.Count * 2 + 1));
        }

        private void BuildTurntable(UiRect home, UiRect arm)
        {
            recordHome = home;
            record = UiKit.Group(page, "Record", home);
            vinyl = UiKit.Img(record, "vinyl", new UiRect(0, 0, home.W, home.H));
            label = PixelSpin.Create(record, UiLayout.Rematch.Label);
            UiRect l = UiLayout.Rematch.Label;
            UiKit.Icon(record, "spindle", l);
            armUp = UiKit.Img(page, "arm_up", arm);
            armDown = UiKit.Img(page, "arm_down", arm);
            armDown.enabled = false;
        }

        private void ShowRecord()
        {
            BossCard card = Shown;
            Color color = UiTheme.Rgb(card.Color);
            sleeveArt.color = vinyl.color = color;
            UiKit.SetIcon(portrait, UiTheme.Portrait(card.Id, 96), UiLayout.Rematch.Portrait);
            int heat = BossSelectScreen.Heat(card);
            for (int i = 0; i < fires.Count; i++) fires[i].Level = i < 2 ? heat : Mathf.Min(heat, UiLayout.Rematch.FrontFire);
            label.Sprite = UiTheme.Get(card.Icon + "_48");
            sleeveName.Text = card.ShortName;
            nameText.Text = card.Name;
            nameText.color = UiTheme.Rgb(MoveBrand.OfBoss(card.Id).TextColor);
            genreText.Text = card.Genre;
            caption.Text = records.Count == 1 ? "1 record so far" : "Record " + (carousel.Index + 1) + " of " + records.Count;
            for (int i = 0; i < rack.Count; i++) rack[i].Show(i == carousel.Index);
            slide = 0f;
            Pose();
            ShowStats(UiServices.Progress.Record(card.Id));
            if (Listening) ShowTracks();
            ShowPlaying();
        }

        // ---------------------------------------------------------------- listening

        /// <summary>Drops the needle on the shown record: its first song starts and the list opens. A song of this record that is already on keeps playing.</summary>
        public void Listen()
        {
            Track[] songs = Shown != null ? TrackCatalog.Of(Shown.Id) : null;
            if (leaving || Listening || songs == null) return;
            Listening = true;
            if (songs.Length > 0 && System.Array.FindIndex(songs, t => t.Id == PlayingTrack) < 0) Request(songs[0].Id);
            ShowTracks();
            ShowPrompts();
        }

        private void ShowTracks()
        {
            details.gameObject.SetActive(false);
            button.gameObject.SetActive(false);
            listen.gameObject.SetActive(false);
            UiKit.Clear(tracks);
            rows.Clear();
            Track[] songs = TrackCatalog.Of(Shown.Id);
            Color color = UiTheme.Rgb(Shown.Color);
            foreach (Track song in songs)
            {
                string id = song.Id;
                AddRow(id, song.Name, color, () => PlayTrack(id));
            }
            if (songs.Length > 0) AddRow(null, ShrineLine, color, StopTrack);
            else AddRow(null, "No music on this record yet", color, CloseTracks);
            UiKit.LinkColumn(rows);
            ShowPlaying();
            Focus(FirstRow);
        }

        public const string ShrineLine = "Back to the Shrine music";

        private void AddRow(string id, string text, Color color, System.Action onSubmit)
        {
            UiTrackRow row = UiTrackRow.Create(tracks, id, text, UiLayout.Rematch.TrackRow(rows.Count), color, onSubmit);
            row.ConfirmSound = id != null ? UiSignals.SoundNeedle : UiSignals.SoundConfirm;
            carousel.Drive(row);
            rows.Add(row);
        }

        public void PlayTrack(string id)
        {
            if (!leaving) Request(id);
        }

        /// <summary>Lifts the needle: the Shrine plays its own music again.</summary>
        public void StopTrack()
        {
            if (!leaving) Request(null);
        }

        private void Request(string id)
        {
            PlayingTrack = id;
            UiSignals.MusicRequested?.Invoke(id);
            ShowPlaying();
        }

        private void ShowPlaying()
        {
            foreach (UiTrackRow row in rows) row.Playing = row.TrackId != null && row.TrackId == PlayingTrack;
            playingText.Text = PlayingTrack != null ? "Playing: " + TrackCatalog.NameOf(PlayingTrack) : "";
            bool here = Shown != null && System.Array.FindIndex(TrackCatalog.Of(Shown.Id), t => t.Id == PlayingTrack) >= 0;
            armUp.enabled = !here;
            armDown.enabled = here;
        }

        private void CloseTracks()
        {
            Listening = false;
            UiKit.Clear(tracks);
            rows.Clear();
            details.gameObject.SetActive(true);
            button.gameObject.SetActive(true);
            listen.gameObject.SetActive(true);
            ShowPrompts();
            Focus(listen);
        }

        private void ShowStats(DuelRecord duels)
        {
            UiKit.Clear(details);
            UiRect c = UiLayout.Rematch.Card;
            UiKit.Img(details, "title_strip", c);
            RectTransform paper = UiKit.Group(details, "Card", c);
            if (duels == null || !duels.HasWin)
            {
                Ink(paper, "Beaten before records were kept", UiLayout.Rematch.CardHead, Palette.Cream, TextAlign.Center);
                Ink(paper, "A rematch sets your first grade and best time.", UiLayout.Rematch.CardNote, Palette.Ink, TextAlign.Start, true);
                return;
            }

            UiKit.Img(details, "stamp", UiLayout.Rematch.Stamp, GradeText.ColorOf(duels.best.grade));
            GradeText.Create(details, duels.best.grade, UiLayout.Rematch.Stamp, 2);
            UiRect head = UiLayout.Rematch.CardHead;
            Ink(paper, "Best run", new UiRect(UiLayout.Rematch.BestLabel.X, head.Y, 120, head.H), Palette.Cream);
            Ink(paper, "All fights", new UiRect(UiLayout.Rematch.AllLabel.X, head.Y, 120, head.H), Palette.Cream);
            string[,] rows =
            {
                { "Time", DuelGrading.Clock(duels.best.stats.seconds), "Fastest win", DuelGrading.Clock(duels.fastestSeconds) },
                { "Hits taken", duels.best.stats.hitsTaken.ToString(), "Won", duels.wins.ToString() },
                { "Flasks", duels.best.stats.flasksUsed.ToString(), "Lost", duels.losses.ToString() }
            };
            for (int i = 0; i < 3; i++)
            {
                Ink(paper, rows[i, 0], UiLayout.Rematch.BestLabel.Row(i, UiLayout.Rematch.RowStep), Palette.Plum);
                Ink(paper, rows[i, 1], UiLayout.Rematch.BestValue.Row(i, UiLayout.Rematch.RowStep), Palette.Ink);
                Ink(paper, rows[i, 2], UiLayout.Rematch.AllLabel.Row(i, UiLayout.Rematch.RowStep), Palette.Plum);
                Ink(paper, rows[i, 3], UiLayout.Rematch.AllValue.Row(i, UiLayout.Rematch.RowStep), Palette.Ink);
            }
        }

        private static void Ink(Transform parent, string text, UiRect r, Color color, TextAlign align = TextAlign.Start, bool wrap = false) =>
            UiKit.Label(parent, text, r, color, align, wrap ? TextAlign.Start : TextAlign.Center, wrap: wrap).Shadow = false;

        /// <summary>Drops the needle on the shown record. Only the first call counts.</summary>
        public void Play()
        {
            if (leaving || Shown == null) return;
            leaving = true;
            carousel.Enabled = false;
            button.ConfirmSound = null; // the needle drops once
            slide = 1f;
            Pose();
            armUp.enabled = false;
            armDown.enabled = true;
            string id = Shown.Id;
            UiKit.Ensure<BossShowcase>(gameObject).Play(BossCatalog.Find(id), () => UiServices.Navigation.StartBoss(id));
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            bool calm = UiServices.Settings.ReducedFlashing;
            slide = Mathf.Min(1f, slide + Time.unscaledDeltaTime / SlideTime);
            spin += Time.unscaledDeltaTime * (calm ? CalmStepsPerSecond : StepsPerSecond);
            Pose();
            float rise = Time.unscaledTime * (calm ? CalmBubbleSpeed : BubbleSpeed);
            for (int i = 0; i < bubbles.Count; i++) UiKit.Place(bubbles[i], UiLayout.Rematch.Bubble(i, (int)rise));
            if (IsTop && Ready) carousel.PollWheel();
        }

        private void Pose()
        {
            float left = 1f - slide;
            UiKit.Place(record, new UiRect(recordHome.X + Mathf.RoundToInt(UiLayout.Rematch.SlideFrom * left * left), recordHome.Y, recordHome.W, recordHome.H));
            label.Degrees = Mathf.Floor(spin) * StepDegrees % 360f;
        }

        protected override void OnBack()
        {
            if (leaving) return;
            UiSignals.PlaySound(UiSignals.SoundBack);
            if (Listening) CloseTracks(); else Close();
        }

        /// <summary>A small sleeve on the shelf. The one being played stands higher in a gold frame.</summary>
        private sealed class RackItem
        {
            private readonly RectTransform root;
            private readonly Image frame;
            private readonly UiRect home;
            private bool playing;

            public RackItem(Transform parent, BossCard card, UiRect r, int index, UiCarousel carousel)
            {
                home = r;
                root = UiKit.Group(parent, card.Name, r);
                UiKit.Img(root, "white", new UiRect(2, 2, r.W - 4, r.H - 4), Color.Lerp(UiTheme.Rgb(card.Color), Palette.Ink, .45f));
                UiKit.Icon(root, card.Icon + "_32", new UiRect(0, 0, r.W, r.H));
                frame = UiKit.Img(root, "sleeve_frame", new UiRect(0, 0, r.W, r.H));
                UiClick.Add(root.gameObject, () => carousel.Select(index), on => Lift(on || playing ? UiLayout.Rematch.RackLift : 0));
            }

            private void Lift(int by) => UiKit.Place(root, new UiRect(home.X, home.Y - by, home.W, home.H));

            public void Show(bool on)
            {
                playing = on;
                UiKit.SetSprite(frame, UiTheme.Get(on ? "sleeve_gold" : "sleeve_frame"));
                Lift(on ? UiLayout.Rematch.RackLift : 0);
            }
        }
    }
}
