using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Shouts each combo step over Funky's head: OPENER up to CLOSER, with the move name under it
    /// in the color of the boss it came from, beside that boss's emblem.
    /// A new step knocks the old one aside. When the move's attribute comes in, its name flashes beside it; under the
    /// words stand the Volume and Tempo the running combo has built. Listens to GameEvents only.
    /// </summary>
    [DefaultExecutionOrder(200)] // after the camera has settled
    public sealed class MoveCallout : UiScreen
    {
        [Header("Provisional feel")]
        [SerializeField] private float headHeight = 2.6f; // world units above the feet
        [SerializeField] private float openerSeconds = .6f, closerSeconds = .8f;
        [SerializeField] private float drift = 14f; // canvas pixels over the whole life
        private const float PunchTime = .09f, KnockTime = .2f, FadeShare = .4f, TraitTime = .55f, TraitFlash = .1f, FlowPop = .15f;

        private static readonly string[] Art = { "call_opener", "call_groove", "call_chorus", "call_solo", "call_closer" };

        private sealed class Shout
        {
            public RectTransform Root, Word;
            public CanvasGroup Group;
            public Image Picture, Emblem;
            public PixelText Name, Trait;
            public Vector2 Position;
            public string MoveId;
            public int Slot, KnockSide, Width, Height;
            public float Age, Life, TraitAge;
            public bool Active, Knocked;
        }

        private readonly List<Shout> pool = new List<Shout>();
        private Transform player;
        private Camera view;
        private int side = 1;
        private string firedMove; // an attribute can come in just before the attack that shows its name
        private int firedFrame = -1;

        private RectTransform flow;
        private Readout volume, tempo;

        /// <summary>One number of the running combo with its sign.</summary>
        private sealed class Readout
        {
            public Image Icon;
            public PixelText Number;
            public int Value;
            public float Pop;
        }

        protected override int Order => 4; // under the HUD
        protected override bool Modal => false;
        protected override float FadeTime => 0f;

        /// <summary>The move name that can be read right now, or null.</summary>
        public string Showing
        {
            get
            {
                if (!IsOpen) return null;
                foreach (Shout s in pool) if (s.Active && !s.Knocked && s.Name.Text != "" && s.Group.alpha > .3f) return s.Name.Text;
                return null;
            }
        }

        private void Start() => Open(); // built with the scene, so the first attack does not stutter

        private void OnEnable() { GameEvents.PlayerAttackStarted += OnAttack; GameEvents.PlayerDied += HideAll; GameEvents.EncounterStateChanged += OnState; GameEvents.TraitFired += OnTrait; GameEvents.ComboRefrained += OnRefrain; GameEvents.ComboFlowChanged += OnFlow; }
        private void OnDisable() { GameEvents.PlayerAttackStarted -= OnAttack; GameEvents.PlayerDied -= HideAll; GameEvents.EncounterStateChanged -= OnState; GameEvents.TraitFired -= OnTrait; GameEvents.ComboRefrained -= OnRefrain; GameEvents.ComboFlowChanged -= OnFlow; }

        protected override void Build()
        {
            flow = UiKit.Node(Root, "Flow");
            flow.anchorMin = flow.anchorMax = Vector2.zero;
            flow.pivot = new Vector2(.5f, 0f);
            volume = BuildReadout("flow_volume", Palette.Gold);
            tempo = BuildReadout("flow_tempo", Palette.Aqua);
            flow.gameObject.SetActive(false);
            for (int i = 0; i < 3; i++)
            {
                var s = new Shout { Root = UiKit.Node(Root, "Shout") };
                s.Root.anchorMin = s.Root.anchorMax = Vector2.zero;
                s.Root.pivot = new Vector2(.5f, 0f);
                s.Group = s.Root.gameObject.AddComponent<CanvasGroup>();
                s.Name = UiKit.Label(s.Root, "", new UiRect(0, 0, 10, 10), Palette.Cream);
                s.Trait = UiKit.Label(s.Root, "", new UiRect(0, 0, 10, 10), Palette.Gold);
                s.Emblem = UiKit.Icon(s.Root, MoveBrand.Funky.Emblem, new UiRect(0, 0, UiLayout.Callout.NameHeight, UiLayout.Callout.NameHeight));
                s.Picture = UiKit.Icon(s.Root, Art[0], new UiRect(0, 0, 10, 10));
                s.Word = s.Picture.rectTransform;
                s.Root.gameObject.SetActive(false);
                pool.Add(s);
            }
        }

        private Readout BuildReadout(string sprite, Color color) => new Readout
        {
            Icon = UiKit.Icon(flow, sprite, new UiRect(0, 0, UiLayout.Callout.FlowIcon, UiLayout.Callout.FlowHeight)),
            Number = UiKit.Label(flow, "", new UiRect(0, 0, 20, UiLayout.Callout.FlowHeight), color)
        };

        private void OnFlow(int newVolume, int newTempo)
        {
            Open();
            Set(volume, newVolume);
            Set(tempo, newTempo);
        }

        private static void Set(Readout r, int value)
        {
            if (value > r.Value) r.Pop = FlowPop;
            r.Value = value;
            r.Number.Text = value.ToString();
        }

        /// <summary>Up while the combo has built something and the pop-ups are wanted.</summary>
        public bool ShowsFlow => IsOpen && (volume.Value > 0 || tempo.Value > 0) && player != null && UiServices.Settings.ComboCallouts;

        private void PoseFlow()
        {
            bool show = ShowsFlow && !BlocksGameplay && (view != null || (view = Camera.main) != null);
            if (flow.gameObject.activeSelf != show) flow.gameObject.SetActive(show);
            if (!show) return;
            int width = PlaceReadout(volume, 0);
            width = PlaceReadout(tempo, width > 0 ? width + UiLayout.Callout.FlowBetween : 0);
            flow.sizeDelta = new Vector2(width, UiLayout.Callout.FlowHeight);
            Vector2 canvas = Root.rect.size;
            Vector3 head = view.WorldToViewportPoint(player.position + Vector3.up * headHeight);
            // Leaves room for the words above it, so the two never overlap at the top of the screen.
            flow.anchoredPosition = Round(Clamp(new Vector2(head.x * canvas.x, head.y * canvas.y), flow.sizeDelta + new Vector2(0f, UiLayout.Callout.TallestShout), canvas));
        }

        /// <returns>The right end, or the start again when there is nothing to show.</returns>
        private static int PlaceReadout(Readout r, int x)
        {
            r.Icon.enabled = r.Number.enabled = r.Value > 0;
            if (r.Value <= 0) return x > 0 ? x - UiLayout.Callout.FlowBetween : 0;
            r.Pop = Mathf.Max(0f, r.Pop - PixelMath.UnscaledDelta);
            int hop = UiServices.Settings.ReducedFlashing ? 0 : Mathf.CeilToInt(4f * r.Pop / FlowPop), icon = UiLayout.Callout.FlowIcon, text = UiTheme.Body.Measure(r.Number.Text) + 1;
            UiKit.Place(r.Icon, new UiRect(x, 1 - hop, icon, icon));
            UiKit.Place(r.Number, new UiRect(x + icon + UiLayout.Callout.FlowGap, -hop, text, UiLayout.Callout.FlowHeight));
            return x + icon + UiLayout.Callout.FlowGap + text;
        }

        /// <summary>Flashes the attribute beside the move it belongs to. If that name is gone already, both come back without the big word.</summary>
        private void OnTrait(GameObject user, string moveId)
        {
            MoveTrait trait = MoveTraits.Of(MoveIds.Shown(moveId));
            if (trait == null || !UiServices.Settings.ComboCallouts || BlocksGameplay) return;
            Open();
            player = user.transform;
            Shout s = pool.Find(x => x.Active && !x.Knocked && x.MoveId != null && MoveIds.Shown(x.MoveId) == trait.MoveId);
            firedMove = moveId;
            firedFrame = Time.frameCount;
            if (s != null) { firedMove = null; Flash(s, trait); }
        }

        private void Flash(Shout s, MoveTrait trait)
        {
            s.Trait.Text = trait.Name;
            s.TraitAge = 0f;
            s.Life = Mathf.Max(s.Life, s.Age + TraitTime);
            Arrange(s);
            Pose(s);
        }

        private void OnRefrain(GameObject user)
        {
            if (!UiServices.Settings.ComboCallouts || BlocksGameplay) return;
            Open();
            player = user.transform;
            KnockAside();
            Begin(Free(), null, 1, "call_refrain");
        }

        private void OnState(string bossId, EncounterState state)
        {
            if (state != EncounterState.Fighting && state != EncounterState.PhaseTransition && state != EncounterState.OuterArea) HideAll();
        }

        private void HideAll()
        {
            foreach (Shout s in pool) { s.Active = false; s.Root.gameObject.SetActive(false); }
        }

        private void OnAttack(GameObject attacker, string moveId, ComboSlot slot)
        {
            if (!UiServices.Settings.ComboCallouts || BlocksGameplay) { if (IsOpen) HideAll(); return; }
            Open();
            player = attacker.transform;
            KnockAside();
            Shout next = Free();
            Begin(next, moveId, (int)slot, Art[(int)slot]);
            if (firedFrame == Time.frameCount && MoveTraits.Of(MoveIds.Shown(moveId)) is MoveTrait trait && firedMove != null && MoveIds.Shown(firedMove) == trait.MoveId) { firedMove = null; Flash(next, trait); }
        }

        private void KnockAside()
        {
            side = -side;
            foreach (Shout s in pool) if (s.Active && !s.Knocked) { s.Knocked = true; s.KnockSide = side; s.Age = 0f; s.Life = KnockTime; }
        }

        private Shout Free()
        {
            foreach (Shout s in pool) if (!s.Active) return s;
            Shout oldest = pool[0];
            foreach (Shout s in pool) if (s.Life - s.Age < oldest.Life - oldest.Age) oldest = s;
            return oldest;
        }

        /// <param name="moveId">Null for a word without a move.</param>
        /// <param name="word">Null for a move without a word.</param>
        private void Begin(Shout s, string moveId, int slot, string word)
        {
            s.Slot = slot;
            s.MoveId = moveId;
            s.Picture.enabled = word != null;
            if (word != null) s.Picture.sprite = UiTheme.Get(word);
            s.Name.Text = moveId != null ? NameOf(moveId) : "";
            s.Trait.Text = "";
            s.TraitAge = 0f;
            Arrange(s);
            s.Age = 0f;
            s.Life = Mathf.Lerp(openerSeconds, closerSeconds, slot / 4f);
            s.Active = true;
            s.Knocked = false;
            s.Root.SetAsLastSibling();
            s.Root.gameObject.SetActive(true);
            Pose(s);
        }

        private static void Arrange(Shout s)
        {
            bool named = s.Name.Text != "";
            MoveBrand brand = MoveBrand.Of(s.MoveId);
            int row = UiLayout.Callout.NameHeight, gap = UiLayout.Callout.EmblemGap, indent = row + gap, textWidth = UiTheme.Body.Measure(s.Name.Text) + 2;
            int traitWidth = s.Trait.Text != "" ? UiTheme.Body.Measure(s.Trait.Text) + 2 : 0;
            int w = s.Picture.enabled ? Mathf.RoundToInt(s.Picture.sprite.rect.width) : 0, h = s.Picture.enabled ? Mathf.RoundToInt(s.Picture.sprite.rect.height) : 0;
            int nameWidth = named ? indent + textWidth + (traitWidth > 0 ? gap * 2 + traitWidth : 0) : 0;
            s.Width = Mathf.Max(w, nameWidth);
            s.Height = h + (named ? row : 0);
            s.Root.sizeDelta = new Vector2(s.Width, s.Height);
            // Centre pivot so the punch grows from the middle of the word.
            s.Word.anchorMin = s.Word.anchorMax = new Vector2(.5f, 1f);
            s.Word.pivot = new Vector2(.5f, .5f);
            s.Word.sizeDelta = new Vector2(w, h);
            s.Word.anchoredPosition = new Vector2(0f, -h / 2);
            s.Name.color = UiTheme.Rgb(brand.TextColor);
            int left = (s.Width - nameWidth) / 2;
            UiKit.SetIcon(s.Emblem, UiTheme.Emblem(brand), new UiRect(left, h, row, row));
            s.Emblem.enabled = named;
            UiKit.Place(s.Name, new UiRect(left + indent, h, textWidth, row));
            UiKit.Place(s.Trait, new UiRect(left + indent + textWidth + gap * 2, h, traitWidth, row));
        }

        private static string NameOf(string moveId)
        {
            foreach (MoveView m in UiServices.Loadout.OwnedMoves) if (m.Id == MoveIds.Shown(moveId)) return m.Name;
            return "";
        }

        private void LateUpdate()
        {
            if (!IsOpen) return;
            PoseFlow();
            if (firedMove != null)
            {
                Shout late = Free();
                string id = firedMove;
                firedMove = null;
                Begin(late, id, 0, null);
                Flash(late, MoveTraits.Of(MoveIds.Shown(id)));
            }
            if (BlocksGameplay) { HideAll(); return; } // a menu opened: nothing may linger behind it or return after it
            foreach (Shout s in pool)
            {
                if (!s.Active) continue;
                s.TraitAge += PixelMath.UnscaledDelta;
                s.Age += PixelMath.UnscaledDelta; // reads through hitstop, waits while paused
                if (s.Age >= s.Life) { s.Active = false; s.Root.gameObject.SetActive(false); }
                else Pose(s);
            }
        }

        private void Pose(Shout s)
        {
            float t = Mathf.Clamp01(s.Age / s.Life);
            bool calm = UiServices.Settings.ReducedFlashing;
            if (s.Knocked)
            {
                // Starts from where it was and is thrown aside; it no longer follows him.
                float push = 1f - (1f - t) * (1f - t);
                s.Root.anchoredPosition = Round(s.Position + new Vector2(calm ? 0f : s.KnockSide * 46f * push, calm ? 0f : 12f * push));
                s.Group.alpha = (1f - t) * .8f;
                s.Word.localScale = Vector3.one;
                return;
            }
            if (view == null) view = Camera.main;
            if (view == null || player == null) { s.Group.alpha = 0f; return; }
            Vector3 head = view.WorldToViewportPoint(player.position + Vector3.up * headHeight);
            Vector2 canvas = Root.rect.size;
            s.Position = Clamp(new Vector2(head.x * canvas.x, head.y * canvas.y + (ShowsFlow ? UiLayout.Callout.FlowHeight : 0) + drift * t), new Vector2(s.Width, s.Height), canvas);
            s.Root.anchoredPosition = Round(s.Position);
            s.Group.alpha = Mathf.Clamp01((1f - t) / FadeShare);
            s.Trait.color = !calm && s.TraitAge < TraitFlash ? Color.white : Palette.Gold;
            float punch = Mathf.Clamp01(s.Age / PunchTime);
            s.Word.localScale = Vector3.one * (calm ? 1f : Mathf.Lerp(1.45f + s.Slot * .12f, 1f, punch));
        }

        private static Vector2 Round(Vector2 v) => new Vector2(Mathf.Round(v.x), Mathf.Round(v.y));

        /// <summary>Keeps a callout on screen, under the health bars and above the floor where attacks are announced.</summary>
        /// <param name="bottom">Bottom centre, Y up.</param>
        public static Vector2 Clamp(Vector2 bottom, Vector2 size, Vector2 canvas)
        {
            float half = size.x / 2f + UiLayout.Callout.SideMargin;
            float top = Mathf.Max(UiLayout.Callout.BottomMargin, canvas.y - UiLayout.Callout.TopMargin - size.y);
            return new Vector2(Mathf.Clamp(bottom.x, half, Mathf.Max(half, canvas.x - half)), Mathf.Clamp(bottom.y, UiLayout.Callout.BottomMargin, top));
        }
    }
}
