using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Chains over the boss bar while he cannot be hurt. They slam in from both ends, and when they break
    /// the bar flashes once and the halves fall away.
    /// </summary>
    public sealed class UiBarLock : MonoBehaviour
    {
        private const float CloseTime = .14f, BreakTime = .45f, FlashTime = .22f;
        private const int Fall = 26, Spread = 22;
        private RectTransform left, right, padlock;
        private GameObject label;
        private CanvasGroup chains;
        private Image flash;
        private float time;
        private bool locked, breaking, calm;

        public static UiBarLock Create(Transform parent, UiRect bar, UiRect labelRect)
        {
            var root = UiKit.Group(parent, "Bar lock", bar).gameObject.AddComponent<UiBarLock>();
            RectTransform chainRoot = UiKit.Group(root.transform, "Chains", new UiRect(0, 0, bar.W, bar.H));
            root.chains = chainRoot.gameObject.AddComponent<CanvasGroup>();
            root.left = UiKit.Img(chainRoot, "chain_left", new UiRect(0, 0, bar.W / 2, bar.H)).rectTransform;
            root.right = UiKit.Img(chainRoot, "chain_right", new UiRect(bar.W / 2, 0, bar.W / 2, bar.H)).rectTransform;
            root.padlock = UiKit.Icon(chainRoot, "lock_steel", new UiRect(0, 1, bar.W, bar.H)).rectTransform;
            root.flash = UiKit.Img(root.transform, "bar_fill", new UiRect(3, 3, bar.W - 6, 10), Color.white);
            RectTransform tag = UiKit.Group(root.transform, "Label", new UiRect(labelRect.X - bar.X, labelRect.Y - bar.Y, labelRect.W, labelRect.H));
            UiKit.Img(tag, "tab_steel", new UiRect(0, 0, labelRect.W, labelRect.H));
            UiKit.Icon(tag, "lock_steel", new UiRect(12, 0, 14, labelRect.H));
            UiKit.Label(tag, "UNTOUCHABLE", new UiRect(30, 0, labelRect.W - 40, labelRect.H), Palette.Ink).Shadow = false;
            root.label = tag.gameObject;
            root.Clear();
            return root;
        }

        public void Clear()
        {
            locked = breaking = false;
            chains.gameObject.SetActive(false);
            label.SetActive(false);
            flash.enabled = false;
        }

        public void Set(bool on, bool reducedFlashing)
        {
            if (on == locked) return;
            locked = on;
            breaking = !on;
            calm = reducedFlashing;
            time = 0f;
            chains.gameObject.SetActive(true);
            label.SetActive(on);
            flash.enabled = false;
            Pose();
        }

        private void Update()
        {
            if (!locked && !breaking) return;
            time += PixelMath.UnscaledDelta; // keeps moving through hitstop, waits while paused
            Pose();
            if (breaking && time >= BreakTime) Clear();
        }

        private void Pose()
        {
            float apart, drop = 0f, alpha = 1f;
            if (breaking)
            {
                float t = Mathf.Clamp01(time / BreakTime);
                apart = calm ? 0f : Spread * t;
                drop = calm ? 0f : Fall * t * t;
                alpha = 1f - t;
                flash.enabled = !calm && time < FlashTime;
                flash.color = Palette.Alpha(Color.white, .9f * (1f - time / FlashTime));
            }
            else
            {
                float t = 1f - Mathf.Clamp01(time / CloseTime);
                apart = calm ? 0f : Spread * 2f * t * t;
            }
            chains.alpha = alpha;
            float half = left.sizeDelta.x;
            left.anchoredPosition = new Vector2(-Mathf.Round(apart), -Mathf.Round(drop));
            right.anchoredPosition = new Vector2(half + Mathf.Round(apart), -Mathf.Round(drop * 1.3f));
            padlock.anchoredPosition = new Vector2(padlock.anchoredPosition.x, -2f - Mathf.Round(drop * 1.8f));
        }
    }
}
