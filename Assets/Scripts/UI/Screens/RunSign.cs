using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>A big arrow at the edge of the screen that nudges the player to run, until he does.</summary>
    public sealed class RunSign : UiScreen
    {
        private const float Beat = .5f;
        private Image arrow;
        private int way;
        private float time;

        protected override int Order => 6;
        protected override bool Modal => false;
        protected override float FadeTime => .1f;
        public int Way => IsOpen ? way : 0;

        private void OnEnable() => GameEvents.RunSignal += Show;
        private void OnDisable() => GameEvents.RunSignal -= Show;

        protected override void Build() => arrow = UiKit.Img(Root, "run_arrow", UiLayout.RunSign);

        private void Show(int direction)
        {
            if (direction == 0) { Close(); return; }
            Open();
            way = direction;
            time = 0f;
            float side = direction < 0 ? 0f : 1f;
            RectTransform t = arrow.rectTransform;
            t.anchorMin = t.anchorMax = new Vector2(side, 1f);
            t.localScale = new Vector3(direction < 0 ? 1f : -1f, 1f, 1f);
            Pose();
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            time += Time.deltaTime;
            Pose();
        }

        private void Pose()
        {
            // Two quick nudges towards the edge, then a rest.
            float t = Mathf.Repeat(time, Beat * 2f) / Beat, push = t < 1f ? Mathf.Abs(Mathf.Sin(t * Mathf.PI * 2f)) * 12f : 0f;
            UiRect r = UiLayout.RunSign;
            arrow.rectTransform.anchoredPosition = way < 0 ? new Vector2(r.X - Mathf.Round(push), -r.Y) : new Vector2(-r.X + Mathf.Round(push), -r.Y);
            arrow.color = UiServices.Settings.ReducedFlashing || t < 1f ? Color.white : new Color(.82f, .82f, .82f);
        }
    }
}
