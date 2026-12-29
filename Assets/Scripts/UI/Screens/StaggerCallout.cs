using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>STAGGERED! over the boss for as long as he is open, so nobody misses the chance.</summary>
    [DefaultExecutionOrder(200)] // after the camera has settled
    public sealed class StaggerCallout : UiScreen
    {
        private const float PunchTime = .14f, HeadRoom = 1.7f; // seconds, world units above his head
        private const int Width = 220, Height = 28;

        private RectTransform word;
        private BossController boss;
        private Camera view;
        private float age;

        protected override int Order => 4; // under the HUD, like the combo callouts
        protected override bool Modal => false;
        protected override float FadeTime => 0f;
        /// <summary>True while the word can be read.</summary>
        public bool Showing => IsOpen && boss != null;

        private void Start() => Open();
        private void OnEnable() => GameEvents.BossStaggered += OnStaggered;
        private void OnDisable() => GameEvents.BossStaggered -= OnStaggered;

        protected override void Build()
        {
            word = UiKit.Node(Root, "Staggered");
            word.anchorMin = word.anchorMax = Vector2.zero;
            word.pivot = new Vector2(.5f, 0f);
            word.sizeDelta = new Vector2(Width, Height);
            UiKit.Label(word, "Staggered!", new UiRect(0, 0, Width, Height), Palette.Gold, TextAlign.Center, TextAlign.Center, true);
            word.gameObject.SetActive(false);
        }

        private void OnStaggered(GameObject source)
        {
            Open();
            boss = source.GetComponent<BossController>();
            age = 0f;
        }

        private void LateUpdate()
        {
            if (!IsOpen) return;
            if (boss != null && !boss.IsStaggered) boss = null;
            bool show = boss != null && !BlocksGameplay;
            if (word.gameObject.activeSelf != show) word.gameObject.SetActive(show);
            if (!show) return;
            if (view == null) view = Camera.main;
            if (view == null) return;
            age += PixelMath.UnscaledDelta;
            Vector3 head = view.WorldToViewportPoint(boss.transform.position + Vector3.up * (boss.definition.bodySize.y + HeadRoom));
            Vector2 canvas = Root.rect.size, at = MoveCallout.Clamp(new Vector2(head.x * canvas.x, head.y * canvas.y), new Vector2(Width, Height), canvas);
            word.anchoredPosition = new Vector2(Mathf.Round(at.x), Mathf.Round(at.y));
            word.localScale = Vector3.one * (UiServices.Settings.ReducedFlashing ? 1f : Mathf.Lerp(1.8f, 1f, Mathf.Clamp01(age / PunchTime)));
        }
    }
}
