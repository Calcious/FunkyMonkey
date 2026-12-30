using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Two platforms made of light that take turns: solid, blinking as a warning, gone. Half a round apart, so one of them
    /// is always there. Falling through hurts nobody. They hold still while cameras are up and while the place changes.
    /// </summary>
    public class HoloPlatforms : MonoBehaviour
    {
        public ElectroPopFlamingoBoss boss;
        public Collider2D[] surfaces = new Collider2D[0];
        public SpriteRenderer[] pictures = new SpriteRenderer[0];
        [Tooltip("0 to 3 solid, 4 and 5 blinking, 6 and 7 only an outline.")] public Sprite[] frames = new Sprite[0];
        public float solidSeconds = 4f, blinkSeconds = 1f, goneSeconds = 2.5f, fps = 8f;
        [Tooltip("The same platforms in the act before. The beat goes on.")] public HoloPlatforms before;

        public enum Look { Solid, Blinking, Gone }

        private float clock;
        private Look[] looks = new Look[0];

        public float Round => solidSeconds + blinkSeconds + goneSeconds;
        public float Clock => clock;

        public Look LookAt(int index, float time)
        {
            float t = Mathf.Repeat(time + index * Round / Mathf.Max(1, surfaces.Length), Round);
            return t < solidSeconds ? Look.Solid : t < solidSeconds + blinkSeconds ? Look.Blinking : Look.Gone;
        }

        private void OnEnable()
        {
            clock = before != null ? before.clock : 0f;
            looks = new Look[surfaces.Length];
            for (int i = 0; i < surfaces.Length; i++) Set(i, LookAt(i, clock));
        }

        private bool Holds => boss != null && (boss.IsPosing || boss.State == BossState.PhaseTransition);

        private void FixedUpdate()
        {
            if (!Holds) Tick(Time.fixedDeltaTime);
        }

        public void Tick(float dt)
        {
            if (looks.Length != surfaces.Length) looks = new Look[surfaces.Length];
            clock += dt;
            for (int i = 0; i < surfaces.Length; i++)
            {
                Look now = LookAt(i, clock), was = looks[i];
                Set(i, now);
                if (now != was && (now == Look.Gone || was == Look.Gone)) GameEvents.HoloPlatform?.Invoke(surfaces[i].transform.position, now != Look.Gone);
            }
        }

        private void Set(int index, Look look)
        {
            looks[index] = look;
            surfaces[index].enabled = look != Look.Gone;
        }

        private void Update()
        {
            if (frames.Length < 8) return;
            int step = Mathf.FloorToInt(Time.time * fps);
            for (int i = 0; i < pictures.Length && i < looks.Length; i++)
                pictures[i].sprite = frames[looks[i] == Look.Solid ? step % 4 : looks[i] == Look.Blinking ? 4 + step % 2 : 6 + step % 2];
        }
    }
}
