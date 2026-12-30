using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The Shrine jukebox: one record per beaten boss, with the songs of the fight. Rematches have a cabinet of their own.
    /// A song keeps playing when the screen closes, until Funky leaves the Shrine or stops it here.
    /// Bosses that are not beaten, or not playable, are never mentioned here.
    /// </summary>
    public sealed class JukeboxScreen : UiScreen
    {
        private const float SlideTime = .28f, StepDegrees = 15f, StepsPerSecond = 10f, CalmStepsPerSecond = 1.5f;
        private const float BubbleSpeed = 16f, CalmBubbleSpeed = 5f; // pixels per second
        private const int Bubbles = 14;

        private readonly List<RackItem> rack = new List<RackItem>();
        private readonly List<RectTransform> bubbles = new List<RectTransform>();
        private List<BossCard> records = new List<BossCard>();
        private RectTransform page, record;
        private UiPrompts prompts;
        private UiCarousel carousel;
        private UiButton button;
        private Image sleeveArt, portrait, vinyl, armUp, armDown;
        private PixelText sleeveName, nameText, genreText, caption;
        private PixelSpin label;
        private UiRect recordHome;
        private float slide = 1f, spin;
        private RectTransform tracks;
        private PixelText playingText;
        private readonly List<UiTrackRow> rows = new List<UiTrackRow>();
        /// <summary>The boss song that is on, or null for the music of the Shrine.</summary>
        public string PlayingTrack { get; private set; }
        public IReadOnlyList<UiTrackRow> TrackRows => rows;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => records.Count > 0 ? FirstRow : button;
        private UiControl FirstRow => rows.Find(r => r.Playing) ?? (rows.Count > 0 ? rows[0] : null);

        /// <summary>The boss whose record is out, or null when there are none.</summary>
        public BossCard Shown => records.Count > 0 ? records[carousel.Index] : null;
        public IReadOnlyList<BossCard> Records => records;
        /// <summary>Moves through the records; wraps around.</summary>
        public void Browse(int by) => carousel.Browse(by);


        protected override void Build()
        {
            UiKit.Backdrop(Root, UiTheme.Picture("bg_jukebox"));
            Frame.SetAsLastSibling();
            for (int i = 0; i < Bubbles; i++) bubbles.Add(UiKit.Icon(Frame, "bubble", UiLayout.Jukebox.Bubble(i, 0)).rectTransform);
            UiKit.Label(Frame, "Jukebox", UiLayout.Jukebox.Sign, Palette.Gold, TextAlign.Center, big: true);
            page = UiKit.Group(Frame, "Page", UiLayout.Full);
            prompts = UiKit.Place(UiKit.Prompts(Frame), UiLayout.Jukebox.Hints);
        }

        protected override void OnOpened()
        {
            string current = AudioDirector.Instance != null ? AudioDirector.Instance.CurrentMusic : PlayingTrack;
            PlayingTrack = TrackCatalog.NameOf(current) != null ? current : null;
            rows.Clear();
            UiKit.Clear(page);
            rack.Clear();
            prompts.Clear();
            records = RematchScreen.Beaten(UiServices.Progress);
            // The record that is playing lies on top.
            int on = records.FindIndex(card => System.Array.Exists(TrackCatalog.Of(card.Id), t => t.Id == PlayingTrack));
            carousel = new UiCarousel(records.Count, Mathf.Max(0, on), ShowRecord);
            if (records.Count == 0) BuildEmpty(); else BuildRecords();
            ShowPrompts();
        }

        private void BuildEmpty()
        {
            // Funky's own record keeps the turntable company until there is something to play.
            BuildTurntable(UiLayout.Jukebox.EmptyRecord, UiLayout.Jukebox.EmptyArm);
            vinyl.color = UiTheme.Rgb(MoveBrand.Funky.Color);
            label.Sprite = UiTheme.Get("brand_funky_48");
            slide = 1f;
            UiKit.Label(page, "No records yet", UiLayout.Jukebox.EmptyTitle, Palette.Gold, big: true);
            UiKit.Label(page, "Beat a boss on a Venture first. Their record lands right here, with every song of the fight on it.", UiLayout.Jukebox.EmptyText, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
            button = UiKit.Button(page, "Back", UiLayout.Jukebox.EmptyBack, OnBack);
            button.ConfirmSound = null; // OnBack plays its own
            button.Link(null, null, null, null);
        }

        private void ShowPrompts()
        {
            prompts.Clear();
            if (records.Count > 1) prompts.Add(PromptAction.Navigate, "Browse");
            prompts.Add(PromptAction.Confirm, records.Count > 0 ? "Play" : "Back");
            prompts.Add(PromptAction.Back, "Back", OnBack);
        }

        private void BuildRecords()
        {
            BuildTurntable(UiLayout.Jukebox.Record, UiLayout.Jukebox.Arm);
            RectTransform sleeve = UiKit.Group(page, "Sleeve", UiLayout.Jukebox.Sleeve);
            UiRect s = UiLayout.Jukebox.Sleeve;
            sleeveArt = UiKit.Img(sleeve, "sleeve_art", new UiRect(0, 0, s.W, s.H));
            portrait = UiKit.Icon(sleeve, "icon_shrine_96", UiLayout.Jukebox.Portrait);
            UiKit.Img(sleeve, "white", UiLayout.Jukebox.SleeveName, Palette.Ink);
            sleeveName = UiKit.Label(sleeve, "", UiLayout.Jukebox.SleeveName, Palette.Cream, TextAlign.Center);
            UiKit.Img(sleeve, "sleeve_frame", new UiRect(0, 0, s.W, s.H));

            nameText = UiKit.Label(page, "", UiLayout.Jukebox.Name, Palette.Gold, TextAlign.Start, TextAlign.End, true, true);
            genreText = UiKit.Label(page, "", UiLayout.Jukebox.Genre, Palette.Cream);
            tracks = UiKit.Group(page, "Tracks", UiLayout.Full);
            playingText = UiKit.Label(page, "", UiLayout.Jukebox.Playing, Palette.Gold);

            caption = UiKit.Label(page, "", UiLayout.Jukebox.Caption, UiTheme.Dim);
            UiRect shelf = UiLayout.Jukebox.Shelf(records.Count);
            for (int i = 0; i < records.Count; i++) rack.Add(new RackItem(page, records[i], UiLayout.Jukebox.RackSleeve(i, records.Count), i, carousel));
            UiKit.Img(page, "shelf", shelf);
            carousel.AddArrows(page, new UiRect(shelf.X, UiLayout.Jukebox.RackY, shelf.W, UiLayout.Jukebox.RackSize));
            ShowRecord();
        }


        private void BuildTurntable(UiRect home, UiRect arm)
        {
            recordHome = home;
            record = UiKit.Group(page, "Record", home);
            vinyl = UiKit.Img(record, "vinyl", new UiRect(0, 0, home.W, home.H));
            label = PixelSpin.Create(record, UiLayout.Jukebox.Label);
            UiRect l = UiLayout.Jukebox.Label;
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
            UiKit.SetIcon(portrait, UiTheme.Portrait(card.Id, 96), UiLayout.Jukebox.Portrait);

            label.Sprite = UiTheme.Get(card.Icon + "_48");
            sleeveName.Text = card.ShortName;
            nameText.Text = card.Name;
            nameText.color = UiTheme.Rgb(MoveBrand.OfBoss(card.Id).TextColor);
            genreText.Text = card.Genre;
            caption.Text = records.Count == 1 ? "1 record so far" : "Record " + (carousel.Index + 1) + " of " + records.Count;
            for (int i = 0; i < rack.Count; i++) rack[i].Show(i == carousel.Index);
            slide = 0f;
            Pose();
            ShowTracks();
        }

        // ---------------------------------------------------------------- listening

        private void ShowTracks()
        {
            UiKit.Clear(tracks);
            rows.Clear();
            Track[] songs = TrackCatalog.Of(Shown.Id);
            Color color = UiTheme.Rgb(Shown.Color);
            foreach (Track song in songs)
            {
                string id = song.Id;
                AddRow(id, song.Name, songs.Length + 1, color, () => PlayTrack(id));
            }
            AddRow(null, songs.Length > 0 ? ShrineLine : "No music on this record yet", songs.Length + 1, color, StopTrack);
            UiKit.LinkColumn(rows);
            ShowPlaying();
            Focus(FirstRow);
        }

        public const string ShrineLine = "Back to the Shrine music";

        private void AddRow(string id, string text, int of, Color color, System.Action onSubmit)
        {
            UiTrackRow row = UiTrackRow.Create(tracks, id, text, UiLayout.Jukebox.TrackRow(rows.Count, of), color, onSubmit);
            row.ConfirmSound = id != null ? UiSignals.SoundNeedle : UiSignals.SoundConfirm;
            carousel.Drive(row);
            rows.Add(row);
        }

        public void PlayTrack(string id) => Request(id);

        /// <summary>Lifts the needle: the Shrine plays its own music again.</summary>
        public void StopTrack() => Request(null);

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

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            bool calm = UiServices.Settings.ReducedFlashing;
            slide = Mathf.Min(1f, slide + Time.unscaledDeltaTime / SlideTime);
            spin += Time.unscaledDeltaTime * (calm ? CalmStepsPerSecond : StepsPerSecond);
            Pose();
            float rise = Time.unscaledTime * (calm ? CalmBubbleSpeed : BubbleSpeed);
            for (int i = 0; i < bubbles.Count; i++) UiKit.Place(bubbles[i], UiLayout.Jukebox.Bubble(i, (int)rise));
            if (IsTop && Ready) carousel.PollWheel();
        }

        private void Pose()
        {
            float left = 1f - slide;
            UiKit.Place(record, new UiRect(recordHome.X + Mathf.RoundToInt(UiLayout.Jukebox.SlideFrom * left * left), recordHome.Y, recordHome.W, recordHome.H));
            label.Degrees = Mathf.Floor(spin) * StepDegrees % 360f;
        }

        protected override void OnBack()
        {
            UiSignals.PlaySound(UiSignals.SoundBack);
            Close();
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
                UiClick.Add(root.gameObject, () => carousel.Select(index), on => Lift(on || playing ? UiLayout.Jukebox.RackLift : 0));
            }

            private void Lift(int by) => UiKit.Place(root, new UiRect(home.X, home.Y - by, home.W, home.H));

            public void Show(bool on)
            {
                playing = on;
                UiKit.SetSprite(frame, UiTheme.Get(on ? "sleeve_gold" : "sleeve_frame"));
                Lift(on ? UiLayout.Jukebox.RackLift : 0);
            }
        }
    }
}
