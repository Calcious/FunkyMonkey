using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>A one-way platform a boss can break. It shakes as a warning, drops away, and is hauled back up later.</summary>
    public class CollapsingPlatform : MonoBehaviour
    {
        public float width = 5f;
        [Tooltip("Seconds it stays away.")] public float awaySeconds = 5f;
        public float returnSeconds = 0.8f, shake = 0.06f, sinkDepth = 7f;

        private enum Phase { Standing, Shaking, Falling, Returning }

        private Phase phase;
        private float time, warning;
        private Vector3 home;
        private Collider2D surface;
        private bool ready;

        /// <summary>The middle of its top, where it stands when nothing is wrong.</summary>
        public Vector2 Top => (Vector2)(ready ? home : transform.position) + new Vector2(width * 0.5f, 0f);
        public bool Standing => phase == Phase.Standing;

        private void Awake() => Prepare();

        private void Prepare()
        {
            if (ready) return;
            home = transform.position;
            surface = GetComponent<Collider2D>();
            ready = true;
        }

        public void Break(float warningSeconds)
        {
            Prepare();
            if (phase != Phase.Standing) return;
            warning = warningSeconds;
            Enter(Phase.Shaking);
        }

        private void Enter(Phase next) { phase = next; time = 0f; }

        public void Tick(float dt)
        {
            if (phase == Phase.Standing) return;
            time += dt;
            switch (phase)
            {
                case Phase.Shaking:
                    // Only the picture's sway matters; it is small enough to stand on.
                    transform.position = home + new Vector3(Mathf.Sin(time * 70f) * shake * Mathf.Clamp01(time / warning), 0f);
                    if (time < warning) break;
                    surface.enabled = false;
                    GameEvents.SceneryBroken?.Invoke(Top);
                    Enter(Phase.Falling);
                    break;
                case Phase.Falling:
                    transform.position = home + Vector3.down * Mathf.Min(sinkDepth, 14f * time * time);
                    if (time >= awaySeconds) Enter(Phase.Returning);
                    break;
                case Phase.Returning:
                    transform.position = home + Vector3.down * (sinkDepth * (1f - Mathf.SmoothStep(0f, 1f, time / returnSeconds)));
                    if (time < returnSeconds) break;
                    transform.position = home;
                    surface.enabled = true;
                    Enter(Phase.Standing);
                    break;
            }
        }

        private void FixedUpdate() => Tick(Time.fixedDeltaTime);
    }
}
