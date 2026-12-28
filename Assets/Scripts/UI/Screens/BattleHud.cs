using System;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Health, flasks, combo and boss bar. Only listens to GameEvents; it owns no combat state.</summary>
    public sealed class BattleHud : UiScreen
    {
        /// <summary>Supplied by the scene: true while the boss cannot be hurt during the fight.</summary>
        public Func<bool> BossUntouchable { get; set; }

        [Tooltip("Provisional: how long the combo tabs stay lit after the last attack.")]
        [SerializeField] private float comboLinger = 1.1f;
        private const float LowHealth = .3f;

        private RectTransform playerGroup, bossGroup, comboGroup, flaskGroup;
        private UiBar health, bossHealth;
        private UiKeyHint healHint, techHint;
        private UiBarLock bossLock;
        private Color bossColor = Palette.Orange;
        private Image badge, techIcon, techFill;
        private GameObject techBar;
        private Image[] flasks = new Image[0], acts, tabs;
        private PixelText[] tabNames;
        private PixelText bossName;
        private float healthFraction = 1f, bossFraction = 1f, comboTime;
        private int flasksLeft, flasksMax, act = 1, combo = -1;
        private bool healthKnown, bossKnown;

        protected override int Order => 5;
        protected override bool Modal => false;

        private void OnEnable()
        {
            GameEvents.PlayerHealthChanged += OnHealth;
            GameEvents.FlasksChanged += OnFlasks;
            GameEvents.PlayerAttackStarted += OnAttack;
            GameEvents.PlayerDied += ClearCombo;
            GameEvents.MoveTechUsed += OnTech;
            GameEvents.BossHealthChanged += OnBossHealth;
            GameEvents.BossPhaseChanged += OnBossPhase;
            GameEvents.EncounterStateChanged += OnEncounter;
        }

        private void OnDisable()
        {
            GameEvents.PlayerHealthChanged -= OnHealth;
            GameEvents.FlasksChanged -= OnFlasks;
            GameEvents.PlayerAttackStarted -= OnAttack;
            GameEvents.PlayerDied -= ClearCombo;
            GameEvents.MoveTechUsed -= OnTech;
            GameEvents.BossHealthChanged -= OnBossHealth;
            GameEvents.BossPhaseChanged -= OnBossPhase;
            GameEvents.EncounterStateChanged -= OnEncounter;
        }

        protected override void Build()
        {
            playerGroup = UiKit.Frame(Root, new Vector2(0f, 1f));
            health = UiBar.Create(playerGroup, UiLayout.Hud.Health, "bar_frame", Palette.BrightTeal);
            badge = UiKit.Icon(playerGroup, "icon_funky_32", UiLayout.Hud.Badge);
            flaskGroup = UiKit.Group(playerGroup, "Flasks", UiLayout.Hud.Flask);
            healHint = UiKeyHint.Create(playerGroup, PromptAction.Heal, UiLayout.Hud.FlaskKey);
            techHint = UiKeyHint.Create(playerGroup, PromptAction.Dash, UiLayout.Hud.TechKey);
            techIcon = UiKit.Icon(playerGroup, "tech_dodge", UiLayout.Hud.Tech);
            UiRect t = UiLayout.Hud.TechBar;
            RectTransform bar = UiKit.Group(playerGroup, "Move Tech", t);
            techBar = bar.gameObject;
            UiKit.Img(bar, "track", new UiRect(-1, -1, t.W + 2, t.H + 2));
            techFill = UiKit.Img(bar, "track_fill", new UiRect(1, 1, t.W - 2, 4));

            bossGroup = UiKit.Frame(Root, Vector2.one);
            bossHealth = UiBar.Create(bossGroup, UiLayout.Hud.BossHealth, "bar_frame_boss", Palette.Orange);
            bossLock = UiBarLock.Create(bossGroup, UiLayout.Hud.BossHealth, UiLayout.Hud.Untouchable);
            bossName = UiKit.Label(bossGroup, "", UiLayout.Hud.BossName, Palette.Cream);
            acts = new Image[UiLayout.Hud.Acts];
            for (int i = 0; i < acts.Length; i++) acts[i] = UiKit.Img(bossGroup, "act_off", UiLayout.Hud.Act.Column(i, UiLayout.Hud.ActStep));

            comboGroup = UiKit.Frame(Root, new Vector2(.5f, 0f));
            string[] names = Enum.GetNames(typeof(ComboSlot));
            tabs = new Image[names.Length];
            tabNames = new PixelText[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                UiRect r = UiLayout.Hud.Combo.Column(i, UiLayout.Hud.ComboStep);
                tabs[i] = UiKit.Img(comboGroup, "tab_off", r);
                tabNames[i] = UiKit.Label(comboGroup, names[i], r, UiTheme.Dim, TextAlign.Center);
            }
            DrawAll();
            ShowBoss(false);
        }

        private void DrawAll()
        {
            health.Set(healthFraction, true);
            bossHealth.Set(bossFraction, true);
            DrawFlasks();
            DrawActs();
            DrawCombo();
            UpdateTech();
        }

        // Events can arrive before the HUD is first shown, so each handler stores its value and draws only when built.
        private void OnHealth(float current, float max)
        {
            healthFraction = max > 0f ? current / max : 0f;
            if (health != null) health.Set(healthFraction, !healthKnown);
            healthKnown = true;
        }

        private void OnFlasks(int left, int max) { flasksLeft = left; flasksMax = max; if (flaskGroup != null) DrawFlasks(); }

        private void OnBossHealth(string id, float current, float max)
        {
            bossFraction = max > 0f ? current / max : 0f;
            if (bossHealth != null) bossHealth.Set(bossFraction, !bossKnown);
            bossKnown = true;
        }

        private void OnBossPhase(string id, int next) { act = next; if (acts != null) DrawActs(); }

        private void OnAttack(GameObject player, string moveId, ComboSlot slot) { combo = (int)slot; comboTime = comboLinger; if (tabs != null) DrawCombo(); }
        private void ClearCombo() { combo = -1; if (tabs != null) DrawCombo(); }

        private void OnTech(GameObject player, string techId)
        {
            if (techIcon != null) techIcon.sprite = TechSprite(techId);
        }

        private static Sprite TechSprite(string id) => UiTheme.Get(id == MoveTechIds.Dodge ? "tech_dodge" : id == MoveTechIds.IronGuard ? "tech_guard" : "tech_other");

        private void OnEncounter(string bossId, EncounterState state)
        {
            bool over = state == EncounterState.Victory || state == EncounterState.Defeat || state == EncounterState.Leaving || state == EncounterState.Inactive;
            if (over) { Close(); return; }
            Open();
            BossCard card = BossCatalog.Find(bossId);
            if (card != null) { bossName.Text = card.Name; bossColor = UiTheme.Rgb(card.Color); }
            ShowBoss(state == EncounterState.Fighting || state == EncounterState.PhaseTransition);
        }

        private void ShowBoss(bool on) { if (!on) bossLock.Clear(); bossGroup.gameObject.SetActive(on); comboGroup.gameObject.SetActive(on); }

        protected override void OnOpened() { techIcon.sprite = TechSprite(UiServices.Loadout.EquippedTech); DrawAll(); }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            // Scaled time: the combo readout freezes with the fight during pause and hitstop.
            if (combo >= 0 && (comboTime -= Time.deltaTime) <= 0f) ClearCombo();
            UpdateTech();
            bool low = healthFraction > 0f && healthFraction <= LowHealth;
            health.Color = low ? Palette.Orange : Palette.BrightTeal;
            bool pulse = low && !UiServices.Settings.ReducedFlashing && Mathf.Repeat(Time.time, .8f) < .25f;
            badge.color = pulse ? Palette.Orange : Color.white;

            bool locked = bossGroup.gameObject.activeSelf && BossUntouchable != null && BossUntouchable();
            bossLock.Set(locked, UiServices.Settings.ReducedFlashing);
            bossHealth.Color = locked ? Palette.Steel : bossColor;
        }

        private void UpdateTech()
        {
            IMoveTechStatus status = UiServices.MoveTech;
            techBar.SetActive(status != null);
            float ready = status != null ? Mathf.Clamp01(status.Ready) : 1f;
            int width = Mathf.RoundToInt((UiLayout.Hud.TechBar.W - 2) * ready);
            techFill.enabled = width > 1;
            techFill.rectTransform.sizeDelta = new Vector2(width, 4f);
            techFill.color = ready >= 1f ? Palette.Gold : Palette.BrightTeal;
            techHint.Dimmed = ready < 1f;
            techIcon.color = ready >= 1f ? Color.white : UiTheme.LockedIcon;
        }

        private void DrawFlasks()
        {
            if (flasks.Length != flasksMax)
            {
                foreach (Image f in flasks) UiKit.Remove(f.gameObject);
                flasks = new Image[flasksMax];
                for (int i = 0; i < flasksMax; i++) flasks[i] = UiKit.Icon(flaskGroup, "flask_full", new UiRect(i * UiLayout.Hud.FlaskStep, 0, UiLayout.Hud.Flask.W, UiLayout.Hud.Flask.H));
            }
            healHint.Dimmed = flasksLeft <= 0;
            for (int i = 0; i < flasks.Length; i++) flasks[i].sprite = UiTheme.Get(i < flasksLeft ? "flask_full" : "flask_empty");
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
            for (int i = 0; i < tabs.Length; i++)
            {
                bool lit = i <= combo, now = i == combo;
                UiRect r = UiLayout.Hud.Combo.Column(i, UiLayout.Hud.ComboStep);
                if (now) r = new UiRect(r.X, r.Y - 3, r.W, r.H);
                bool finisher = now && i == (int)ComboSlot.Closer;
                UiKit.SetSprite(tabs[i], UiTheme.Get(lit ? "tab_white" : "tab_off"));
                tabs[i].color = !lit ? Color.white : finisher ? Palette.Gold : now ? Palette.Magenta : Color.Lerp(Palette.Magenta, Palette.Plum, .55f);
                tabNames[i].color = finisher ? Palette.Ink : lit ? Palette.Cream : UiTheme.Dim;
                tabNames[i].Shadow = !finisher;
                UiKit.Place(tabs[i], r);
                UiKit.Place(tabNames[i], r);
            }
        }
    }
}
