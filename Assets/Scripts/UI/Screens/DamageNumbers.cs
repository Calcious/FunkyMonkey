using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Shows what everybody really loses or wins back, right where it happens. White is what the boss loses, gold and twice
    /// as big a critical, red what Funky loses, green healing; poison and echoes are small, guarded blows grey.
    /// Listens to GameEvents.DamageShown only.
    /// </summary>
    [DefaultExecutionOrder(200)] // after the camera has settled
    public sealed class DamageNumbers : UiScreen
    {
        private const int Pool = 24, Digits = 7;
        private const float PunchTime = .05f, FadeShare = .35f, LaneTime = .4f;

        private sealed class Number
        {
            public RectTransform Root;
            public CanvasGroup Group;
            public readonly Image[] Pictures = new Image[Digits];
            public PixelText Small;
            public GameObject Target;
            public Vector2 World;
            public DamageKind Kind;
            public int Lane, Scale, Width;
            public float Age, Life;
            public bool Active;
        }

        /// <summary>Fractions wait until they make a whole number, so slow poison and healing still add up.</summary>
        private readonly Dictionary<(GameObject, DamageKind), float> rest = new Dictionary<(GameObject, DamageKind), float>();
        private readonly List<Number> pool = new List<Number>();
        private Camera view;
        private GameObject toldBoss;     // who has seen parts of a Remix Attack, and how much they came to
        private float told;
        private int blowFrame = -1;

        protected override int Order => 4; // under the HUD, like the callouts
        protected override bool Modal => false;
        protected override float FadeTime => 0f;

        /// <summary>The numbers that can be read right now, as they are written.</summary>
        public IReadOnlyList<string> Showing
        {
            get
            {
                var list = new List<string>();
                foreach (Number n in pool) if (n.Active) list.Add(n.Small.Text);
                return list;
            }
        }

        private void Start() => Open(); // built with the scene, so the first hit does not stutter
        private void OnEnable()
        {
            GameEvents.DamageShown += OnDamage; GameEvents.RemixShowHit += OnPart; GameEvents.RemixAttackStarted += OnRemix; GameEvents.RemixAttackEnded += OnBlow; GameEvents.RemixAftershock += OnRest;
        }

        private void OnDisable()
        {
            GameEvents.DamageShown -= OnDamage; GameEvents.RemixShowHit -= OnPart; GameEvents.RemixAttackStarted -= OnRemix; GameEvents.RemixAttackEnded -= OnBlow; GameEvents.RemixAftershock -= OnRest;
        }

        private void OnRemix(GameObject player, string id, float seconds, bool cinematic) { toldBoss = null; told = 0f; }
        private void OnBlow(GameObject player, string id) => blowFrame = Time.frameCount;   // its damage follows in the same breath

        /// <summary>What was left of one: as big and gold as its finisher.</summary>
        private void OnRest(GameObject boss, string id, float amount, Vector2 at) { toldBoss = null; told = 0f; blowFrame = Time.frameCount; }

        /// <summary>A part of the coming blow. It is not lost yet, so the last number is only what remains.</summary>
        private void OnPart(GameObject boss, float amount, Vector2 at)
        {
            if (toldBoss != boss) { toldBoss = boss; told = 0f; }
            told += amount;
            if (!UiServices.Settings.DamageNumbers || amount < 1f) return;
            Open();
            Begin(boss, NumberText.Write(Mathf.RoundToInt(amount), DamageKind.Dealt), at, DamageKind.Dealt);
        }

        protected override void Build()
        {
            for (int i = 0; i < Pool; i++)
            {
                var n = new Number { Root = UiKit.Node(Root, "Number") };
                n.Root.anchorMin = n.Root.anchorMax = Vector2.zero;
                n.Root.pivot = UiKit.Center;
                n.Group = n.Root.gameObject.AddComponent<CanvasGroup>();
                for (int d = 0; d < Digits; d++) n.Pictures[d] = UiKit.Img(n.Root, "num_0", new UiRect(d * UiLayout.Numbers.DigitStep, 0, UiLayout.Numbers.DigitW, UiLayout.Numbers.DigitH));
                n.Small = UiKit.Label(n.Root, "", new UiRect(0, 0, 40, UiLayout.Numbers.DigitH), Palette.Ash);
                n.Root.gameObject.SetActive(false);
                pool.Add(n);
            }
        }

        private void OnDamage(GameObject who, float amount, Vector2 at, DamageKind kind)
        {
            bool finisher = blowFrame == Time.frameCount && kind == DamageKind.Dealt;
            if (finisher)
            {
                blowFrame = -1;
                if (who == toldBoss) amount = Mathf.Max(0f, amount - told);
                toldBoss = null;
            }
            if (!UiServices.Settings.DamageNumbers) return;
            bool nothing = kind == DamageKind.Blocked && amount < .5f;
            var key = (who, kind);
            if (!nothing)
            {
                rest.TryGetValue(key, out float waiting);
                amount += waiting;
                if (amount < .5f) { rest[key] = amount; return; }
                rest.Remove(key);
            }
            Open();
            Begin(who, nothing ? "Blocked" : NumberText.Write(Mathf.RoundToInt(amount), kind), at, kind, finisher);
        }

        private void Begin(GameObject who, string written, Vector2 at, DamageKind kind, bool finisher = false)
        {
            int lane = FreeLane(who);
            Number n = Free();
            n.Target = who;
            n.Kind = kind;
            n.World = at;
            n.Lane = lane;
            n.Scale = finisher ? NumberText.FinisherScale : NumberText.Scale(kind);
            n.Age = 0f;
            n.Life = finisher ? 1.6f : kind == DamageKind.Critical ? 1f : n.Scale == 0 ? .6f : .8f;
            n.Active = true;
            bool pictures = n.Scale > 0 && written.Length <= Digits;
            Color color = finisher ? Palette.Gold : ColorOf(kind);
            for (int d = 0; d < Digits; d++)
            {
                n.Pictures[d].enabled = pictures && d < written.Length;
                if (!n.Pictures[d].enabled) continue;
                n.Pictures[d].sprite = UiTheme.Get(NumberText.Sprite(written[d]));
                n.Pictures[d].color = color;
            }
            n.Small.Text = written;
            n.Small.color = color;
            n.Small.enabled = !pictures;
            int width = pictures ? NumberText.Width(written, 1) : UiTheme.Body.Measure(written) + 1;
            n.Width = width * Mathf.Max(1, n.Scale);
            n.Root.sizeDelta = new Vector2(width, UiLayout.Numbers.DigitH);
            UiKit.Place(n.Small, new UiRect(0, 0, width, UiLayout.Numbers.DigitH));
            n.Root.SetAsLastSibling();
            n.Root.gameObject.SetActive(true);
            Pose(n);
        }

        public static Color ColorOf(DamageKind kind)
        {
            switch (kind)
            {
                case DamageKind.Critical: return Palette.Gold;
                case DamageKind.Taken: return new Color32(0xFF, 0x5A, 0x4E, 255);
                case DamageKind.Healed: return new Color32(0x5C, 0xF0, 0x96, 255);
                case DamageKind.Blocked: return new Color32(0xC4, 0xCC, 0xD6, 255);
                case DamageKind.Small: return Palette.Pearl;
                default: return Color.white;
            }
        }

        /// <summary>The first place over this fighter that no young number stands on.</summary>
        private int FreeLane(GameObject who)
        {
            int best = 0;
            float oldest = -1f;
            for (int lane = 0; lane < NumberText.Lanes; lane++)
            {
                float age = float.MaxValue;
                foreach (Number n in pool) if (n.Active && n.Target == who && n.Lane == lane) age = Mathf.Min(age, n.Age);
                if (age >= LaneTime) return lane;
                if (age > oldest) { oldest = age; best = lane; }
            }
            return best;
        }

        private Number Free()
        {
            Number oldest = pool[0];
            foreach (Number n in pool)
            {
                if (!n.Active) return n;
                if (n.Life - n.Age < oldest.Life - oldest.Age) oldest = n;
            }
            return oldest;
        }

        private void LateUpdate()
        {
            if (!IsOpen) return;
            bool hide = BlocksGameplay || !UiServices.Settings.DamageNumbers; // a menu opened: nothing may linger behind it
            foreach (Number n in pool)
            {
                if (!n.Active) continue;
                n.Age += PixelMath.ShowDelta; // reads through hitstop, waits while paused
                if (hide || n.Age >= n.Life) { n.Active = false; n.Root.gameObject.SetActive(false); }
                else Pose(n);
            }
        }

        private void Pose(Number n)
        {
            if (view == null) view = Camera.main;
            if (view == null) { n.Group.alpha = 0f; return; }
            bool calm = UiServices.Settings.ReducedFlashing;
            float t = Mathf.Clamp01(n.Age / n.Life), rise = 1f - (1f - t) * (1f - t);
            Vector2 canvas = Root.rect.size;
            Vector3 spot = view.WorldToViewportPoint(n.World);
            float x = spot.x * canvas.x + NumberText.LaneX(n.Lane), y = spot.y * canvas.y + NumberText.LaneY(n.Lane) + UiLayout.Numbers.Rise * rise;
            float half = n.Width / 2f + UiLayout.Numbers.Side;
            n.Root.anchoredPosition = new Vector2(Mathf.Round(Mathf.Clamp(x, half, Mathf.Max(half, canvas.x - half))),
                Mathf.Round(Mathf.Clamp(y, UiLayout.Numbers.Bottom, canvas.y - UiLayout.Numbers.Top)));
            n.Group.alpha = Mathf.Clamp01((1f - t) / FadeShare);
            int scale = Mathf.Max(1, n.Scale) + (!calm && n.Scale > 0 && n.Age < PunchTime ? 1 : 0);
            n.Root.localScale = Vector3.one * scale;
        }
    }
}
