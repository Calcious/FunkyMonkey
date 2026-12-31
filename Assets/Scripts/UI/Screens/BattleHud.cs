using System;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Health, flasks, combo and boss bar. Only listens to GameEvents; it owns no combat state.
    /// Each combo tab and the Move Tech always wear the emblem and color of the boss that move came from.
    /// </summary>
    public sealed class BattleHud : UiScreen
    {
        /// <summary>Supplied by the scene: true while the boss cannot be hurt during the fight.</summary>
        public Func<bool> BossUntouchable { get; set; }
        /// <summary>Part of a Remix Attack is still to come.</summary>
        public Func<bool> BossOwes { get; set; }
        /// <summary>The golden record at the end of the bar can be seen.</summary>
        public bool ShowsRest => rest != null && rest.Shown;
        /// <summary>Supplied by the scene: his stagger bar, 0 to 1, and whether he is staggered right now.</summary>
        public Func<float> BossStagger { get; set; }
        /// <summary>Whether the stagger bar is up. Some bosses use it while they cannot be hurt.</summary>
        public Func<bool> BossShowsStagger { get; set; }
        public Func<bool> BossDazed { get; set; }
        /// <summary>How much of the time in which he cannot be staggered again is left, 1 to 0.</summary>
        public Func<float> BossImmunity { get; set; }
        /// <summary>From here on the bar glows: one or two more good hits.</summary>
        public const float NearlyStaggered = .75f;

        [Tooltip("Provisional: how long the combo tabs stay lit after the last attack.")]
        [SerializeField] private float comboLinger = 1.1f;
        private const float LowHealth = .3f;
        private const float PopTime = .5f, PopFlash = .1f, PopHop = 5f; // seconds, seconds, pixels: a flask earned back

        private RectTransform playerGroup, bossGroup, comboGroup, flaskGroup;
        private UiBar health, bossHealth;
        private UiKeyHint healHint, techHint;
        private UiBarLock bossLock;
        private RestMark rest;
        private Color bossColor = Palette.Orange;
        private Image badge, techIcon, techFill, techPlate, techEmblem, flaskGold, flaskFlash, flaskBurst;
        private GameObject techBar;
        private Image[] flasks = new Image[0], acts, tabs, tabEmblems;
        private PixelText[] tabNames;
        private PixelText bossName;
        private readonly MoveBrand[] brands = { MoveBrand.Funky, MoveBrand.Funky, MoveBrand.Funky, MoveBrand.Funky, MoveBrand.Funky };
        private MoveBrand techBrand = MoveBrand.Funky;
        private float healthFraction = 1f, bossFraction = 1f, comboTime, charge, popTime;
        private int flasksLeft, flasksMax, act = 1, combo = -1, popped = -1;
        private bool healthKnown, bossKnown, flasksKnown, canEarn, flaskStolen;
        private Image staggerTrack, staggerFill;
        private PixelText staggerWord, showtimeText;
        private Image[] lights = new Image[0];
        private bool staggerReady;
        private int showtimeStep, showtimeSteps, showtimePercent;
        private const float DeniedTime = .3f, MeterSpeed = 1.6f, MarkPop = .15f;
        private static readonly Color Immune = new Color32(0x8E, 0x96, 0xA8, 255), Waiting = new Color32(0x6E, 0x7E, 0x86, 255);
        private RectTransform remixGroup;
        private Image remixIcon, remixFill, remixGlow, discordMark;
        private MeterGlow meterGlow;
        private PixelText readyWord, readyShout;
        private const float ShoutTime = 1.9f, ShoutPunch = .1f, ShoutFade = .35f, ShoutHeight = 3.4f;
        private float shoutAge = ShoutTime;
        private Transform shouter;
        private Camera view;
        /// <summary>The words over his head that the meter is full can be read right now.</summary>
        public bool ShoutsReady => IsOpen && readyShout != null && readyShout.enabled;
        /// <summary>How brightly the Remix Meter glows, 0 to 1.</summary>
        public float RemixGlow => meterGlow != null && ShowsRemixMeter ? meterGlow.Strength : 0f;
        private UiKeyHint remixHint;
        private PixelText balanceWord;
        private readonly Image[] balancePips = new Image[UiLayout.Hud.BalancePips];
        private float remixShare, remixShown, deniedLeft, balance, offBalance, discordAge;
        private bool hasRemix, discord;

        private OffHandMeter hand;
        private int handLeft, handMax;
        private float handNext;
        private bool handKnown;
        /// <summary>Null until the HUD was first shown.</summary>
        public OffHandMeter Hand => hand;

        /// <summary>The Remix Meter is up only while a Remix Attack is equipped.</summary>
        public bool ShowsRemixMeter => remixGroup != null && remixGroup.gameObject.activeSelf;

        /// <summary>Whose move the tab of a slot shows.</summary>
        public MoveBrand BrandOf(ComboSlot slot) => brands[(int)slot];
        public MoveBrand TechBrand => techBrand;

        protected override int Order => 5;
        protected override bool Modal => false;

        private void OnEnable()
        {
            GameEvents.PlayerHealthChanged += OnHealth;
            GameEvents.FlasksChanged += OnFlasks;
            GameEvents.FlaskTaken += OnFlaskTaken;
            GameEvents.FlaskDrunk += OnFlaskDrunk;
            GameEvents.FlaskCharge += OnFlaskCharge;
            GameEvents.PlayerAttackStarted += OnAttack;
            GameEvents.PlayerDied += ClearCombo;
            GameEvents.MoveTechUsed += OnTech;
            GameEvents.BossHealthChanged += OnBossHealth;
            GameEvents.BossPhaseChanged += OnBossPhase;
            GameEvents.EncounterStateChanged += OnEncounter;
            GameEvents.ShowtimeChanged += OnShowtime;
            GameEvents.RemixMeterChanged += OnRemixMeter;
            GameEvents.RemixAttackDenied += OnRemixDenied;
            GameEvents.RemixMeterReady += OnMeterReady;
            GameEvents.RemixAttackStarted += OnRemixPlayed;
            GameEvents.DialogueLine += OnTalk;
            GameEvents.PlayerBalanceChanged += OnBalance;
            GameEvents.PlayerStaggered += OnLostBalance;
            GameEvents.DiscordChanged += OnDiscord;
            GameEvents.OffHandChanged += OnOffHand;
            GameEvents.OffHandDenied += OnOffHandDenied;
            UiSignals.LoadoutChanged += RefreshBrands;
            UiInput.KindChanged += DrawTechPlate;
        }

        private void OnDisable()
        {
            GameEvents.PlayerHealthChanged -= OnHealth;
            GameEvents.FlasksChanged -= OnFlasks;
            GameEvents.FlaskTaken -= OnFlaskTaken;
            GameEvents.FlaskDrunk -= OnFlaskDrunk;
            GameEvents.FlaskCharge -= OnFlaskCharge;
            GameEvents.PlayerAttackStarted -= OnAttack;
            GameEvents.PlayerDied -= ClearCombo;
            GameEvents.MoveTechUsed -= OnTech;
            GameEvents.BossHealthChanged -= OnBossHealth;
            GameEvents.BossPhaseChanged -= OnBossPhase;
            GameEvents.EncounterStateChanged -= OnEncounter;
            GameEvents.ShowtimeChanged -= OnShowtime;
            GameEvents.RemixMeterChanged -= OnRemixMeter;
            GameEvents.RemixAttackDenied -= OnRemixDenied;
            GameEvents.RemixMeterReady -= OnMeterReady;
            GameEvents.RemixAttackStarted -= OnRemixPlayed;
            GameEvents.DialogueLine -= OnTalk;
            GameEvents.PlayerBalanceChanged -= OnBalance;
            GameEvents.PlayerStaggered -= OnLostBalance;
            GameEvents.DiscordChanged -= OnDiscord;
            GameEvents.OffHandChanged -= OnOffHand;
            GameEvents.OffHandDenied -= OnOffHandDenied;
            UiSignals.LoadoutChanged -= RefreshBrands;
            UiInput.KindChanged -= DrawTechPlate;
        }

        protected override void Build()
        {
            playerGroup = UiKit.Frame(Root, new Vector2(0f, 1f));
            health = UiBar.Create(playerGroup, UiLayout.Hud.Health, "bar_frame", Palette.BrightTeal);
            badge = UiKit.Icon(playerGroup, "icon_funky_32", UiLayout.Hud.Badge);
            flaskGroup = UiKit.Group(playerGroup, "Flasks", UiLayout.Hud.Flask);
            healHint = UiKeyHint.Create(playerGroup, PromptAction.Heal, UiLayout.Hud.FlaskKey);
            techPlate = UiKit.Img(playerGroup, "plate_brand", UiLayout.Hud.TechPlate);
            techEmblem = UiKit.Icon(playerGroup, techBrand.Emblem, UiLayout.Hud.TechEmblem);
            techHint = UiKeyHint.Create(playerGroup, PromptAction.Dash, UiLayout.Hud.TechKey);
            techIcon = UiKit.Icon(playerGroup, "tech_dodge", UiLayout.Hud.Tech);
            UiRect t = UiLayout.Hud.TechBar;
            RectTransform bar = UiKit.Group(playerGroup, "Move Tech", t);
            techBar = bar.gameObject;
            UiKit.Img(bar, "track", new UiRect(-1, -1, t.W + 2, t.H + 2));
            techFill = UiKit.Img(bar, "track_fill", new UiRect(1, 1, t.W - 2, 4));

            hand = new OffHandMeter(playerGroup);

            lights = new Image[BuildBonuses.ShowtimeSteps];
            for (int i = 0; i < lights.Length; i++) lights[i] = UiKit.Img(playerGroup, "act_off", UiLayout.Hud.Showtime.Column(i, UiLayout.Hud.ShowtimeStep));
            showtimeText = UiKit.Label(playerGroup, "", UiLayout.Hud.ShowtimeText, Palette.Aqua);

            remixGroup = UiKit.Group(playerGroup, "Remix Meter", UiLayout.Full);
            UiRect m = UiLayout.Hud.RemixBar;
            meterGlow = new MeterGlow(remixGroup, m, UiLayout.Hud.RemixIcon);
            remixGlow = UiKit.Img(remixGroup, "remix_glow", new UiRect(m.X - 3, m.Y - 3, m.W + 6, m.H + 6), Palette.Magenta);
            UiKit.Img(remixGroup, "remix_frame", m);
            remixFill = UiKit.Img(remixGroup, "remix_fill", new UiRect(m.X + 2, m.Y + 2, m.W - 4, m.H - 4));
            remixIcon = UiKit.Icon(remixGroup, "remix_goat", UiLayout.Hud.RemixIcon);
            remixHint = UiKeyHint.Create(remixGroup, PromptAction.Remix, UiLayout.Hud.RemixKey);
            meterGlow.BringGleamForward();
            readyWord = UiKit.Label(remixGroup, "Ready!", ReadyWord, Palette.Gold);
            readyWord.Outline = true;
            readyShout = UiKit.Label(Root, "REMIX ATTACK READY!", new UiRect(0, 0, ShoutWidth, 24), Palette.Gold, TextAlign.Center, big: true);
            readyShout.Outline = true;
            readyShout.rectTransform.anchorMin = readyShout.rectTransform.anchorMax = Vector2.zero;
            readyShout.rectTransform.pivot = UiKit.Center;
            readyShout.enabled = false;
            balanceWord = UiKit.Label(playerGroup, "", UiLayout.Hud.BalanceWord, Palette.Cream);
            for (int i = 0; i < balancePips.Length; i++) balancePips[i] = UiKit.Img(playerGroup, "balance_off", UiLayout.Hud.BalancePip.Column(i, UiLayout.Hud.BalanceStep));

            bossGroup = UiKit.Frame(Root, Vector2.one);
            UiRect s = UiLayout.Hud.Stagger;
            staggerWord = UiKit.Label(bossGroup, "Stagger", UiLayout.Hud.StaggerWord, Palette.Cream);
            staggerTrack = UiKit.Img(bossGroup, "track", new UiRect(s.X - 1, s.Y - 1, s.W + 2, s.H + 2));
            staggerFill = UiKit.Img(bossGroup, "track_fill", new UiRect(s.X + 1, s.Y + 1, s.W - 2, s.H - 2));
            bossHealth = UiBar.Create(bossGroup, UiLayout.Hud.BossHealth, "bar_frame_boss", Palette.Orange);
            bossLock = UiBarLock.Create(bossGroup, UiLayout.Hud.BossHealth, UiLayout.Hud.Untouchable);
            rest = new RestMark(bossGroup, UiLayout.Hud.BossRest);
            bossName = UiKit.Label(bossGroup, "", UiLayout.Hud.BossName, Palette.Cream);
            discordMark = UiKit.Icon(bossGroup, "discord", UiLayout.Hud.Discord);
            acts = new Image[UiLayout.Hud.MostActs];
            for (int i = 0; i < acts.Length; i++) acts[i] = UiKit.Img(bossGroup, "act_off", UiLayout.Hud.ActLamp(i, UiLayout.Hud.Acts));
            ShowActs(UiLayout.Hud.Acts);

            comboGroup = UiKit.Frame(Root, new Vector2(.5f, 0f));
            string[] names = Enum.GetNames(typeof(ComboSlot));
            tabs = new Image[names.Length];
            tabNames = new PixelText[names.Length];
            tabEmblems = new Image[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                UiRect r = UiLayout.Hud.Combo.Column(i, UiLayout.Hud.ComboStep);
                tabs[i] = UiKit.Img(comboGroup, "tab_brand", r);
                tabEmblems[i] = UiKit.Icon(comboGroup, brands[i].Emblem, r);
                tabNames[i] = UiKit.Label(comboGroup, names[i], r, Palette.Cream, TextAlign.Center);
            }
            DrawAll();
            ShowBoss(false);
        }

        private void RefreshBrands()
        {
            ILoadoutView loadout = UiServices.Loadout;
            for (int i = 0; i < brands.Length; i++) brands[i] = MoveBrand.Of(loadout.MoveIn((ComboSlot)i));
            if (tabs != null) DrawCombo();
            SetTech(loadout.EquippedTech);
            if (hand != null)
            {
                hand.Equip(loadout.EquippedOffHand);
                if (handKnown) hand.Set(handLeft, handMax, handNext, false);
            }
            RemixAttack attack = RemixAttacks.Find(loadout.EquippedRemix);
            if (remixIcon != null && attack != null) remixIcon.sprite = UiTheme.Get(attack.Icon);
        }

        private void SetTech(string techId)
        {
            techBrand = MoveBrand.Of(techId);
            if (techIcon == null) return;
            techIcon.sprite = UiTheme.Tech(techId);
            techEmblem.sprite = UiTheme.Emblem(techBrand);
            DrawTechPlate();
            UpdateTech();
        }

        private void DrawTechPlate()
        {
            if (techPlate == null) return;
            UiRect plate = UiLayout.Hud.TechPlate;
            int right = UiLayout.Hud.TechKey.X + UiPrompts.GlyphWidth(PromptAction.Dash) + 10;
            UiKit.Place(techPlate, new UiRect(plate.X, plate.Y, right - plate.X, plate.H));
            hand?.Follow(right);
            techPlate.color = UiTheme.Rgb(techBrand.Color);
        }

        private void DrawAll()
        {
            health.Set(healthFraction, true);
            bossHealth.Set(bossFraction, true);
            DrawFlasks();
            DrawShowtime();
            DrawActs();
            DrawCombo();
            UpdateTech();
            DrawRemix();
            DrawBalance();
            DrawDiscord();
        }

        // Events can arrive before the HUD is first shown, so each handler stores its value and draws only when built.
        private void OnHealth(float current, float max)
        {
            healthFraction = max > 0f ? current / max : 0f;
            if (health != null) health.Set(healthFraction, !healthKnown);
            healthKnown = true;
        }

        private void OnFlasks(int left, int max)
        {
            // One more than before means he earned it; a refill jumps by more or happens before the fight.
            if (flasksKnown && max == flasksMax && left == flasksLeft + 1) { popped = left - 1; popTime = 0f; }
            else if (left != flasksLeft) popped = -1;
            flasksLeft = left; flasksMax = max; flasksKnown = true;
            if (flaskGroup != null) DrawFlasks();
        }

        /// <summary>A stolen flask leaves a bitten outline in the last place until it is back or drunk.</summary>
        private void OnFlaskTaken(Vector2 thief, bool back) => flaskStolen = !back;
        private void OnFlaskDrunk(GameObject boss) { flaskStolen = false; if (flaskGroup != null) DrawFlasks(); }

        private void OnFlaskCharge(float fraction, bool available)
        {
            charge = fraction; canEarn = available;
            if (flaskGroup != null) DrawFlasks();
        }

        private void OnShowtime(int step, int steps, int percent)
        {
            showtimeStep = step; showtimeSteps = steps; showtimePercent = percent;
            if (showtimeText != null) DrawShowtime();
        }

        private void OnRemixMeter(float share, bool equipped)
        {
            bool appeared = equipped != hasRemix;
            remixShare = Mathf.Clamp01(share);
            hasRemix = equipped;
            if (remixShare < 1f) EndShout();   // a blow took some of it again: the words would lie
            if (appeared || remixShare < remixShown) remixShown = remixShare; // spent at once, filled smoothly
            if (remixGroup == null) return;
            DrawRemix();
            if (appeared) DrawShowtime();
        }

        private void OnOffHand(int left, int max, float progress)
        {
            hand?.Set(left, max, progress, handKnown);
            handLeft = left; handMax = max; handNext = progress; handKnown = true;
        }

        private void OnOffHandDenied(GameObject player) => hand?.Deny();

        private void OnRemixDenied(GameObject player) => deniedLeft = DeniedTime;

        private const int ShoutWidth = 320, ShoutTop = 96, ShoutBottom = 60;
        private static UiRect ReadyWord => new UiRect(UiLayout.Hud.RemixKey.X + UiPrompts.GlyphWidth(PromptAction.Remix) + 5, UiLayout.Hud.RemixKey.Y, 50, UiLayout.Hud.RemixKey.H);

        private void OnMeterReady(GameObject player) { shouter = player.transform; shoutAge = 0f; }
        private void OnRemixPlayed(GameObject player, string id, float seconds, bool cinematic) => EndShout();
        private void OnTalk(string speaker, string line) { if (!string.IsNullOrEmpty(line)) EndShout(); }
        private void EndShout() { shoutAge = ShoutTime; if (readyShout != null) readyShout.enabled = false; }

        /// <summary>Big words over his head. They follow him and stay between the bars and the combo.</summary>
        private void DrawShout()
        {
            shoutAge += Time.deltaTime;
            if (view == null) view = Camera.main;
            bool show = shoutAge < ShoutTime && shouter != null && view != null && !BlocksGameplay;
            readyShout.enabled = show;
            if (!show) return;
            bool calm = UiServices.Settings.ReducedFlashing;
            Vector2 canvas = Root.rect.size;
            Vector3 spot = view.WorldToViewportPoint(shouter.position + Vector3.up * ShoutHeight);
            float rise = calm ? 0f : 10f * shoutAge / ShoutTime;
            readyShout.rectTransform.anchoredPosition = new Vector2(Mathf.Round(Mathf.Clamp(spot.x * canvas.x, ShoutWidth / 2f, canvas.x - ShoutWidth / 2f)), Mathf.Round(Mathf.Clamp(spot.y * canvas.y + rise, ShoutBottom, canvas.y - ShoutTop)));
            readyShout.rectTransform.localScale = Vector3.one * (!calm && shoutAge < ShoutPunch ? 2f : 1f);
            Color color = calm || Mathf.Repeat(shoutAge, .5f) < .3f ? Palette.Gold : Palette.Cream;
            readyShout.color = Palette.Alpha(color, Mathf.Clamp01((ShoutTime - shoutAge) / ShoutFade));
        }

        private void DrawRemix()
        {
            remixGroup.gameObject.SetActive(hasRemix);
            if (!hasRemix) return;
            bool full = remixShare >= 1f && remixShown >= 1f, calm = UiServices.Settings.ReducedFlashing;
            int width = Mathf.RoundToInt((UiLayout.Hud.RemixBar.W - 4) * remixShown);
            if (!full) width = Mathf.Min(width, UiLayout.Hud.RemixBar.W - 6);   // only a full meter may look full: from then on it is locked
            remixFill.enabled = width > 8; // narrower than its slanted ends
            remixFill.rectTransform.sizeDelta = new Vector2(width, UiLayout.Hud.RemixBar.H - 4);
            remixFill.color = full ? Palette.Gold : Palette.Magenta;
            meterGlow.Draw(full ? 1f : Mathf.Min(remixShare, .999f), width, Time.time, calm);
            remixGlow.enabled = remixShare >= MeterGlow.NearlyReady;
            remixGlow.color = Palette.Alpha(full ? Palette.Gold : Palette.Magenta, Mathf.Max(.5f, meterGlow.Strength));
            readyWord.enabled = full;
            UiKit.Place(readyWord, ReadyWord);
            remixIcon.color = full ? Color.white : Waiting;
            remixHint.gameObject.SetActive(full);
            float shake = deniedLeft > 0f ? Mathf.Sin(deniedLeft * 60f) * (calm ? 1f : 3f) * deniedLeft / DeniedTime : 0f;
            remixGroup.anchoredPosition = new Vector2(Mathf.Round(shake), 0f);
        }

        private void OnBalance(float share) { balance = Mathf.Clamp01(share); if (balanceWord != null) DrawBalance(); }
        private void OnLostBalance(GameObject player, float seconds) { offBalance = seconds; if (balanceWord != null) DrawBalance(); }

        /// <summary>Pips instead of a bar, so it cannot be taken for the boss's stagger bar.</summary>
        private void DrawBalance()
        {
            bool lost = offBalance > 0f, show = lost || balance > 0f;
            int lit = lost ? balancePips.Length : Mathf.CeilToInt(balance * balancePips.Length);
            Color color = lost || lit > balancePips.Length - 3 ? Palette.Danger : Palette.Orange;
            balanceWord.enabled = show;
            balanceWord.Text = lost ? "Off balance!" : "Balance";
            balanceWord.color = lost ? Palette.Danger : Palette.Cream;
            for (int i = 0; i < balancePips.Length; i++)
            {
                balancePips[i].enabled = show;
                balancePips[i].sprite = UiTheme.Get(i < lit ? "balance_on" : "balance_off");
                balancePips[i].color = i < lit ? color : Color.white;
            }
        }

        private void OnDiscord(bool on) { discord = on; discordAge = 0f; if (discordMark != null) DrawDiscord(); }

        private void DrawDiscord()
        {
            discordMark.enabled = discord && UiServices.Settings.ComboCallouts;
            UiRect r = UiLayout.Hud.Discord;
            int hop = UiServices.Settings.ReducedFlashing ? 0 : Mathf.RoundToInt(4f * Mathf.Clamp01(1f - discordAge / MarkPop));
            UiKit.Place(discordMark, new UiRect(r.X, r.Y - hop, r.W, r.H));
        }

        private void DrawShowtime()
        {
            int drop = hasRemix ? UiLayout.Hud.ShowtimeDrop : 0;
            UiRect words = UiLayout.Hud.ShowtimeText;
            UiKit.Place(showtimeText, new UiRect(words.X, words.Y + drop, words.W, words.H));
            for (int i = 0; i < lights.Length; i++)
            {
                UiRect r = UiLayout.Hud.Showtime.Column(i, UiLayout.Hud.ShowtimeStep);
                UiKit.Place(lights[i], new UiRect(r.X, r.Y + drop, r.W, r.H));
            }
            bool full = showtimeStep >= showtimeSteps;
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i].enabled = i < showtimeSteps;
                lights[i].sprite = UiTheme.Get(i < showtimeStep ? "act_on" : "act_off");
                lights[i].color = i >= showtimeStep ? Color.white : full ? Palette.Gold : Palette.Aqua;
            }
            showtimeText.enabled = showtimeSteps > 0 && showtimeStep > 0;
            showtimeText.Text = "+" + showtimePercent + "% damage";
            showtimeText.color = full ? Palette.Gold : Palette.Aqua;
        }

        private void DrawStagger()
        {
            float share = BossStagger != null ? Mathf.Clamp01(BossStagger()) : 0f;
            bool dazed = BossDazed != null && BossDazed();
            float immunity = !dazed && BossImmunity != null ? Mathf.Clamp01(BossImmunity()) : 0f;
            bool immune = immunity > 0f;
            if (immune) share = immunity; // the same bar runs down like a clock
            bool near = !dazed && !immune && share >= NearlyStaggered, calm = UiServices.Settings.ReducedFlashing;
            if (near && !staggerReady) UiSignals.PlaySound("sfx.boss.stagger_ready");
            staggerReady = near;
            int width = Mathf.RoundToInt((UiLayout.Hud.Stagger.W - 2) * share);
            // Nothing to fill while he cannot be hurt.
            staggerWord.enabled = staggerTrack.enabled = BossShowsStagger != null ? BossShowsStagger() : !(BossUntouchable != null && BossUntouchable());
            staggerFill.enabled = width > 0 && staggerTrack.enabled;
            staggerFill.rectTransform.sizeDelta = new Vector2(width, UiLayout.Hud.Stagger.H - 2);
            bool beat = !calm && Mathf.Repeat(Time.time, .3f) < .15f;
            staggerFill.color = immune ? Immune : dazed ? Palette.Aqua : near ? beat ? Palette.Cream : Palette.Gold : Palette.Gold;
            staggerWord.Text = dazed ? "Staggered" : "Stagger";
            staggerWord.color = immune ? UiTheme.Dim : dazed ? Palette.Aqua : near ? Palette.Gold : Palette.Cream;
        }

        private void OnBossHealth(string id, float current, float max)
        {
            bossFraction = max > 0f ? current / max : 0f;
            if (bossHealth != null) bossHealth.Set(bossFraction, !bossKnown);
            bossKnown = true;
        }

        private void OnBossPhase(string id, int next)
        {
            act = next;
            if (acts == null) return;
            DrawActs();
            bossName.Outline = staggerWord.Outline = HudContrast.OnWhite(id, next);
        }

        private void ShowActs(int count)
        {
            for (int i = 0; i < acts.Length; i++)
            {
                acts[i].enabled = i < count;
                UiKit.Place(acts[i], UiLayout.Hud.ActLamp(i, count));
            }
        }

        private void OnAttack(GameObject player, string moveId, ComboSlot slot)
        {
            combo = (int)slot;
            comboTime = comboLinger;
            brands[combo] = MoveBrand.Of(moveId);
            if (tabs != null) DrawCombo();
        }

        private void ClearCombo() { combo = -1; if (tabs != null) DrawCombo(); }

        private void OnTech(GameObject player, string techId) => SetTech(techId);

        private void OnEncounter(string bossId, EncounterState state)
        {
            bool over = state == EncounterState.Victory || state == EncounterState.Defeat || state == EncounterState.Leaving || state == EncounterState.Inactive;
            if (over) { discord = false; offBalance = balance = 0f; rest?.Clear(); Close(); return; }
            Open();
            BossCard card = BossCatalog.Find(bossId);
            if (card != null) { bossName.Text = card.Name; bossColor = UiTheme.Rgb(card.Color); ShowActs(card.Acts); }
            ShowBoss(state == EncounterState.Fighting || state == EncounterState.PhaseTransition);
        }

        /// <summary>At the practice dummy: everything about Funky's build and its balance, but no health bar, for it has none to lose.</summary>
        public void Practice(bool on)
        {
            if (!on) { discord = false; ClearCombo(); Close(); return; }
            Open();
            ShowBoss(true);
            bossHealth.gameObject.SetActive(false);
            bossName.Text = "";
            foreach (Image light in acts) light.enabled = false;
        }

        /// <summary>A duel with somebody who is in no catalog, such as the dummy at the end of the tutorial.</summary>
        public void Spar(string opponent, Color color, int actCount)
        {
            Open();
            ShowBoss(true);
            bossHealth.gameObject.SetActive(true);
            bossName.Text = opponent;
            bossColor = color;
            ShowActs(actCount);
            DrawActs();
        }

        private void ShowBoss(bool on) { if (!on) { bossLock.Clear(); rest.Clear(); } bossGroup.gameObject.SetActive(on); comboGroup.gameObject.SetActive(on); }

        protected override void OnOpened()
        {
            UiKit.SetIcon(badge, UiTheme.Badge(), UiLayout.Hud.Badge);
            RefreshBrands();
            DrawAll();
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            // Scaled time: the combo readout freezes with the fight during pause and hitstop.
            if (combo >= 0 && (comboTime -= Time.deltaTime) <= 0f) ClearCombo();
            if (popped >= 0)
            {
                popTime += Time.deltaTime;
                if (popTime >= PopTime) popped = -1;
                PoseFlasks();
            }
            UpdateTech();
            hand.Tick(Time.deltaTime);
            DrawShout();
            if (hasRemix)
            {
                remixShown = Mathf.MoveTowards(remixShown, remixShare, MeterSpeed * Time.deltaTime);
                deniedLeft = Mathf.Max(0f, deniedLeft - Time.deltaTime);
                DrawRemix();
            }
            if (offBalance > 0f && (offBalance -= Time.deltaTime) <= 0f) DrawBalance();
            if (discordMark.enabled != (discord && UiServices.Settings.ComboCallouts) || discord && discordAge < MarkPop) { discordAge += Time.deltaTime; DrawDiscord(); }
            bool low = healthFraction > 0f && healthFraction <= LowHealth;
            health.Color = low ? Palette.Orange : Palette.BrightTeal;
            bool pulse = low && !UiServices.Settings.ReducedFlashing && Mathf.Repeat(Time.time, .8f) < .25f;
            badge.color = pulse ? Palette.Orange : Color.white;

            if (bossGroup.gameObject.activeSelf) DrawStagger();
            bool locked = bossGroup.gameObject.activeSelf && BossUntouchable != null && BossUntouchable();
            bossLock.Set(locked, UiServices.Settings.ReducedFlashing);
            bossHealth.Color = locked ? Palette.Steel : bossColor;
            UiRect bar = UiLayout.Hud.BossHealth;
            if (bossGroup.gameObject.activeSelf) rest.Tick(BossOwes != null && BossOwes(), bar, bar.X + 2 + (bar.W - 4) * bossFraction, Time.time, Time.deltaTime, UiServices.Settings.ReducedFlashing);
        }

        private void UpdateTech()
        {
            IMoveTechStatus status = UiServices.MoveTech;
            techBar.SetActive(status != null);
            float ready = status != null ? Mathf.Clamp01(status.Ready) : 1f;
            int width = Mathf.RoundToInt((UiLayout.Hud.TechBar.W - 2) * ready);
            techFill.enabled = width > 1;
            techFill.rectTransform.sizeDelta = new Vector2(width, 4f);
            techFill.color = ready >= 1f ? UiTheme.Rgb(techBrand.TextColor) : Color.Lerp(UiTheme.Rgb(techBrand.Color), Palette.Ink, .45f);
            techHint.Dimmed = ready < 1f;
            techIcon.color = ready >= 1f ? Color.white : UiTheme.LockedIcon;
        }

        private void DrawFlasks()
        {
            if (flasks.Length != flasksMax)
            {
                foreach (Image f in flasks) UiKit.Remove(f.gameObject);
                flasks = new Image[flasksMax];
                for (int i = 0; i < flasksMax; i++) flasks[i] = UiKit.Icon(flaskGroup, "flask_full", FlaskBox(i));
                if (flaskGold == null)
                {
                    flaskGold = UiKit.Icon(flaskGroup, "flask_gold", FlaskBox(0));
                    flaskGold.type = Image.Type.Filled;
                    flaskGold.fillMethod = Image.FillMethod.Vertical;
                    flaskGold.fillOrigin = (int)Image.OriginVertical.Bottom;
                    flaskFlash = UiKit.Icon(flaskGroup, "flask_flash", FlaskBox(0));
                    flaskBurst = UiKit.Icon(flaskGroup, "flask_burst", FlaskBox(0));
                }
                flaskGold.transform.SetAsLastSibling();
                flaskFlash.transform.SetAsLastSibling();
                flaskBurst.transform.SetAsFirstSibling();
            }
            healHint.Dimmed = flasksLeft <= 0;
            bool earning = canEarn && flasksLeft < flasks.Length;
            for (int i = 0; i < flasks.Length; i++) flasks[i].sprite = UiTheme.Get(i < flasksLeft ? "flask_full" : flaskStolen && i == flasksMax - 1 ? "flask_stolen" : earning && i == flasksLeft ? "flask_earn" : "flask_empty");
            if (flaskGold == null) return;
            int rows = earning ? UiLayout.Hud.FlaskRows(charge) : 0;
            flaskGold.enabled = rows > 0;
            if (rows > 0)
            {
                UiKit.Place(flaskGold, UiKit.Centered(flaskGold.sprite, FlaskBox(flasksLeft)));
                flaskGold.fillAmount = rows / flaskGold.sprite.rect.height;
            }
            PoseFlasks();
        }

        private static UiRect FlaskBox(int index, int lift = 0) => new UiRect(index * UiLayout.Hud.FlaskStep, -lift, UiLayout.Hud.Flask.W, UiLayout.Hud.Flask.H);

        /// <summary>The earned flask hops out of a ring of sparks. With reduced flashing it only hops.</summary>
        private void PoseFlasks()
        {
            if (flaskGold == null) return;
            bool on = popped >= 0 && popped < flasks.Length, calm = UiServices.Settings.ReducedFlashing;
            int lift = on ? Mathf.RoundToInt(PopHop * Mathf.Sin(Mathf.PI * Mathf.Clamp01(popTime / PopTime))) : 0;
            for (int i = 0; i < flasks.Length; i++) UiKit.SetIcon(flasks[i], flasks[i].sprite, FlaskBox(i, i == popped ? lift : 0));
            flaskFlash.enabled = on && !calm && popTime < PopFlash;
            flaskBurst.enabled = on && !calm;
            if (!on) return;
            UiKit.Place(flaskFlash, UiKit.Centered(flaskFlash.sprite, FlaskBox(popped, lift)));
            UiKit.Place(flaskBurst, UiKit.Centered(flaskBurst.sprite, FlaskBox(popped, lift)));
            flaskBurst.color = Palette.Alpha(Color.white, Mathf.Clamp01(2f - 2f * popTime / PopTime));
        }

        private void DrawActs()
        {
            for (int i = 0; i < acts.Length; i++)
            {
                bool on = i < act;
                acts[i].sprite = UiTheme.Get(on ? "act_on" : "act_off");
                acts[i].color = on ? Palette.Gold : Color.white;
            }
        }

        private void DrawCombo()
        {
            // Waiting: dark tab with a colored edge. Played: dim fill. Now: full color and lifted out of the row.
            for (int i = 0; i < tabs.Length; i++)
            {
                bool lit = i <= combo, now = i == combo;
                MoveBrand brand = brands[i];
                Color color = UiTheme.Rgb(brand.Color);
                UiRect r = UiLayout.Hud.Combo.Column(i, UiLayout.Hud.ComboStep), e = UiLayout.Hud.ComboEmblem, n = UiLayout.Hud.ComboName;
                if (now) r = new UiRect(r.X, r.Y - UiLayout.Hud.ComboLift, r.W, r.H);
                UiKit.SetSprite(tabs[i], UiTheme.Get(lit ? "tab_white" : "tab_brand"));
                tabs[i].color = lit && !now ? Color.Lerp(color, Palette.Ink, .6f) : color;
                bool dark = now && brand.DarkText;
                tabNames[i].color = dark ? Palette.Ink : Palette.Cream;
                tabNames[i].Shadow = !dark;
                UiKit.Place(tabs[i], r);
                UiKit.SetIcon(tabEmblems[i], UiTheme.Emblem(brand), new UiRect(r.X + e.X, r.Y + e.Y, e.W, e.H));
                UiKit.Place(tabNames[i], new UiRect(r.X + n.X, r.Y + n.Y, n.W, n.H));
            }
        }
    }
}
