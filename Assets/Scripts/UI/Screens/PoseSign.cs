using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>"Hold that pose!" over Funky while the cameras are up, so everybody knows what they want: stand still.</summary>
    [DefaultExecutionOrder(200)] // after the camera has settled
    public sealed class PoseSign : UiScreen
    {
        private const float PunchTime = .14f, HeadRoom = 2.9f; // seconds, world units above his feet
        private const int Width = 240, Height = 28;

        private RectTransform word;
        private Transform funky;
        private Camera view;
        private float age, left;

        protected override int Order => 4; // under the HUD, like the combo callouts
        protected override bool Modal => false;
        protected override float FadeTime => 0f;
        /// <summary>True while the word can be read.</summary>
        public bool Showing => IsOpen && left > 0f;

        private void Start() => Open();

        private void OnEnable()
        {
            GameEvents.PoseCalled += OnPoseCalled;
            GameEvents.PlayerDied += Stop;
        }

        private void OnDisable()
        {
            GameEvents.PoseCalled -= OnPoseCalled;
            GameEvents.PlayerDied -= Stop;
            left = 0f;
        }

        protected override void Build()
        {
            word = UiKit.Node(Root, "Hold That Pose");
            word.anchorMin = word.anchorMax = Vector2.zero;
            word.pivot = new Vector2(.5f, 0f);
            word.sizeDelta = new Vector2(Width, Height);
            UiKit.Label(word, "Hold that pose!", new UiRect(0, 0, Width, Height), Palette.Gold, TextAlign.Center, TextAlign.Center, true);
            word.gameObject.SetActive(false);
        }

        /// <param name="seconds">How long the cameras stay up. 0 when they are gone.</param>
        private void OnPoseCalled(float seconds)
        {
            Open();
            left = seconds;
            age = 0f;
        }

        private void Stop() => left = 0f;

        private void LateUpdate()
        {
            if (!IsOpen) return;
            left -= Time.deltaTime;
            if (left > 0f && funky == null)
            {
                var player = FindFirstObjectByType<PlayerController>();
                if (player != null) funky = player.transform;
            }
            if (view == null) view = Camera.main;
            bool show = left > 0f && funky != null && view != null && !BlocksGameplay;
            if (word.gameObject.activeSelf != show) word.gameObject.SetActive(show);
            if (!show) return;
            age += PixelMath.UnscaledDelta;
            Vector3 head = view.WorldToViewportPoint(funky.position + Vector3.up * HeadRoom);
            Vector2 canvas = Root.rect.size, at = MoveCallout.Clamp(new Vector2(head.x * canvas.x, head.y * canvas.y), new Vector2(Width, Height), canvas);
            word.anchoredPosition = new Vector2(Mathf.Round(at.x), Mathf.Round(at.y));
            word.localScale = Vector3.one * (UiServices.Settings.ReducedFlashing ? 1f : Mathf.Lerp(1.8f, 1f, Mathf.Clamp01(age / PunchTime)));
        }
    }
}
