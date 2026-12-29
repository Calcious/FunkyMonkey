using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>A speaker set into the floor. Whoever stands on it is thrown high into the air, then it needs a moment.</summary>
    public class BassPad : MonoBehaviour
    {
        [Tooltip("Rest, pressed, thrown up, settling.")] public Sprite[] frames = new Sprite[0];
        public SpriteRenderer picture;
        [Tooltip("Upward speed. 24 is about 5.8 units high.")] public float speed = 24f;
        public float width = 2.4f, height = 0.5f, pressSeconds = 0.09f, throwSeconds = 0.16f, settleSeconds = 0.2f, restSeconds = 0.5f;

        private readonly Collider2D[] found = new Collider2D[8];
        private float time = float.MaxValue;
        private bool thrown = true;

        private float ReadyAt => pressSeconds + throwSeconds + settleSeconds + restSeconds;

        private void OnEnable() { time = float.MaxValue; thrown = true; Show(0); }

        private void FixedUpdate()
        {
            if (time < ReadyAt)
            {
                time += Time.fixedDeltaTime;
                if (!thrown && time >= pressSeconds) Throw();
                Show(time < pressSeconds ? 1 : time < pressSeconds + throwSeconds ? 2 : time < pressSeconds + throwSeconds + settleSeconds ? 3 : 0);
                return;
            }
            if (Someone(true) == null) return;
            time = 0f;
            thrown = false;
        }

        private void Throw()
        {
            thrown = true;
            ILaunchable someone = Someone(false);
            if (someone != null && someone.Launch(speed)) GameEvents.PadBounced?.Invoke(transform.position);
        }

        /// <param name="standing">Only someone with his feet on it, not one who passes over it.</param>
        private ILaunchable Someone(bool standing)
        {
            var filter = new ContactFilter2D { useTriggers = true };
            int count = Physics2D.OverlapBox((Vector2)transform.position + new Vector2(0f, height * 0.5f), new Vector2(width, height), 0f, filter, found);
            for (int i = 0; i < count; i++)
            {
                var funky = found[i].GetComponentInParent<ILaunchable>();
                if (funky != null && (!standing || funky.IsStanding)) return funky;
            }
            return null;
        }

        private void Show(int frame)
        {
            if (picture != null && frames.Length > frame && picture.sprite != frames[frame]) picture.sprite = frames[frame];
        }
    }
}
