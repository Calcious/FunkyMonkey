using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Shouts each combo step over Funky's head: OPENER up to CLOSER, with the move name under it
    /// in the color of the boss it came from, beside that boss's emblem.
    /// A new step knocks the old one aside. Listens to GameEvents only.
    /// </summary>
    [DefaultExecutionOrder(200)] // after the camera has settled
    public sealed class MoveCallout : UiScreen
    {
        [Header("Provisional feel")]
        [SerializeField] private float headHeight = 2.6f; // world units above the feet
        [SerializeField] private float openerSeconds = .6f, closerSeconds = .8f;
        [SerializeField] private float drift = 14f; // canvas pixels over the whole life
        private const float PunchTime = .09f, KnockTime = .2f, FadeShare = .4f;

        private static readonly string[] Art = { "call_opener", "call_groove", "call_chorus", "call_solo", "call_closer" };

        private sealed class Shout
        {
            public RectTransform Root, Word;
            public CanvasGroup Group;
            public Image Picture, Emblem;
            public PixelText Name;
            public Vector2 Position;
            public int Slot, KnockSide, Width, Height;
            public float Age, Life;
            public bool Active, Knocked;
        }

        private readonly List<Shout> pool = new List<Shout>();
        private Transform player;
        private Camera view;
        private int side = 1;

        protected override int Order => 4; // under the HUD
        protected override bool Modal => false;
        protected override float FadeTime => 0f;

        /// <summary>The move name that can be read right now, or null.</summary>
        public string Showing
        {
            get
            {
                if (!IsOpen) return null;
                foreach (Shout s in pool) if (s.Active && !s.Knocked && s.Group.alpha > .3f) return s.Name.Text;
                return null;
            }
        }

        private void Start() => Open(); // built with the scene, so the first attack does not stutter

        private void OnEnable() { GameEvents.PlayerAttackStarted += OnAttack; GameEvents.PlayerDied += HideAll; GameEvents.EncounterStateChanged += OnState; }
        private void OnDisable() { GameEvents.PlayerAttackStarted -= OnAttack; GameEvents.PlayerDied -= HideAll; GameEvents.EncounterStateChanged -= OnState; }

        protected override void Build()
        {
            for (int i = 0; i < 3; i++)
            {
                var s = new Shout { Root = UiKit.Node(Root, "Shout") };
                s.Root.anchorMin = s.Root.anchorMax = Vector2.zero;
                s.Root.pivot = new Vector2(.5f, 0f);
                s.Group = s.Root.gameObject.AddComponent<CanvasGroup>();
                s.Name = UiKit.Label(s.Root, "", new UiRect(0, 0, 10, 10), Palette.Cream);
                s.Emblem = UiKit.Icon(s.Root, MoveBrand.Funky.Emblem, new UiRect(0, 0, UiLayout.Callout.NameHeight, UiLayout.Callout.NameHeight));
                s.Picture = UiKit.Icon(s.Root, Art[0], new UiRect(0, 0, 10, 10));
                s.Word = s.Picture.rectTransform;
                s.Root.gameObject.SetActive(false);
                pool.Add(s);
            }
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
            side = -side;
            Shout next = null;
            foreach (Shout s in pool)
            {
                if (!s.Active) { next = next ?? s; continue; }
                if (!s.Knocked) { s.Knocked = true; s.KnockSide = side; s.Age = 0f; s.Life = KnockTime; }
            }
            if (next == null) next = Oldest();
            Begin(next, moveId, (int)slot);
        }

        private Shout Oldest()
        {
            Shout oldest = pool[0];
            foreach (Shout s in pool) if (s.Life - s.Age < oldest.Life - oldest.Age) oldest = s;
            return oldest;
        }

        private void Begin(Shout s, string moveId, int slot)
        {
            Sprite art = UiTheme.Get(Art[slot]);
            string moveName = NameOf(moveId);
            MoveBrand brand = MoveBrand.Of(moveId);
            int row = UiLayout.Callout.NameHeight, indent = row + UiLayout.Callout.EmblemGap, textWidth = UiTheme.Body.Measure(moveName) + 2;
            int w = Mathf.RoundToInt(art.rect.width), h = Mathf.RoundToInt(art.rect.height), nameWidth = indent + textWidth;
            s.Slot = slot;
            s.Width = Mathf.Max(w, nameWidth);
            s.Height = h + UiLayout.Callout.NameHeight;
            s.Root.sizeDelta = new Vector2(s.Width, s.Height);
            s.Picture.sprite = art;
            // Centre pivot so the punch grows from the middle of the word.
            s.Word.anchorMin = s.Word.anchorMax = new Vector2(.5f, 1f);
            s.Word.pivot = new Vector2(.5f, .5f);
            s.Word.sizeDelta = new Vector2(w, h);
            s.Word.anchoredPosition = new Vector2(0f, -h / 2);
            s.Name.Text = moveName;
            s.Name.color = UiTheme.Rgb(brand.TextColor);
            int left = (s.Width - nameWidth) / 2;
            UiKit.SetIcon(s.Emblem, UiTheme.Emblem(brand), new UiRect(left, h, row, row));
            UiKit.Place(s.Name, new UiRect(left + indent, h, textWidth, row));
            s.Age = 0f;
            s.Life = Mathf.Lerp(openerSeconds, closerSeconds, slot / 4f);
            s.Active = true;
            s.Knocked = false;
            s.Root.SetAsLastSibling();
            s.Root.gameObject.SetActive(true);
            Pose(s);
        }

        private static string NameOf(string moveId)
        {
            foreach (MoveView m in UiServices.Loadout.OwnedMoves) if (m.Id == MoveIds.Shown(moveId)) return m.Name;
            return "";
        }

        private void LateUpdate()
        {
            if (!IsOpen) return;
            if (BlocksGameplay) { HideAll(); return; } // a menu opened: nothing may linger behind it or return after it
            foreach (Shout s in pool)
            {
                if (!s.Active) continue;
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
            s.Position = Clamp(new Vector2(head.x * canvas.x, head.y * canvas.y + drift * t), new Vector2(s.Width, s.Height), canvas);
            s.Root.anchoredPosition = Round(s.Position);
            s.Group.alpha = Mathf.Clamp01((1f - t) / FadeShare);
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
