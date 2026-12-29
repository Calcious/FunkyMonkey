using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>The word "Critical!" where a double-damage move lands. Several hits of one move share it.</summary>
    [DefaultExecutionOrder(200)] // after the camera has settled
    public sealed class CriticalCallout : UiScreen
    {
        private const float Life = .8f, Rise = 22f, FadeShare = .35f;
        private static readonly Vector2Int Size = new Vector2Int(200, 26);

        private RectTransform word;
        private CanvasGroup look;
        private Camera view;
        private Vector2 at;
        private float age = Life;

        /// <summary>True while the word can be seen.</summary>
        public bool Showing => IsOpen && age < Life;

        protected override int Order => 5;
        protected override bool Modal => false;
        protected override float FadeTime => 0f;

        private void OnEnable() => GameEvents.HitResolved += OnHit;
        private void OnDisable() => GameEvents.HitResolved -= OnHit;
        private void Start() => Open();

        protected override void Build()
        {
            word = UiKit.Node(Root, "Critical");
            word.anchorMin = word.anchorMax = Vector2.zero;
            word.pivot = new Vector2(.5f, 0f);
            word.sizeDelta = Size;
            look = word.gameObject.AddComponent<CanvasGroup>();
            look.alpha = 0f;
            UiKit.Label(word, "Critical!", new UiRect(0, 0, Size.x, Size.y), Palette.Gold, TextAlign.Center, big: true);
        }

        private void OnHit(DamageInfo hit, HitOutcome outcome, GameObject target)
        {
            if (!hit.Critical || (outcome != HitOutcome.Hit && outcome != HitOutcome.Killed)) return;
            Open();
            at = hit.Point + new Vector2(0f, .6f);
            age = 0f;
            Pose();
        }

        private void LateUpdate()
        {
            if (!IsOpen) return;
            if (BlocksGameplay) age = Life;
            if (age < Life) age += PixelMath.UnscaledDelta;
            Pose();
        }

        private void Pose()
        {
            float t = Mathf.Clamp01(age / Life);
            look.alpha = Mathf.Clamp01((1f - t) / FadeShare);
            if (t >= 1f) return;
            if (view == null) view = Camera.main;
            if (view == null) { look.alpha = 0f; return; }
            Vector3 point = view.WorldToViewportPoint(at);
            Vector2 canvas = Root.rect.size;
            Vector2 place = MoveCallout.Clamp(new Vector2(point.x * canvas.x, point.y * canvas.y + Rise * t), Size, canvas);
            word.anchoredPosition = new Vector2(Mathf.Round(place.x), Mathf.Round(place.y));
        }
    }
}
