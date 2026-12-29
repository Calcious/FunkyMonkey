using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>A stand of candles in the owl's nave. It goes out when he snuffs this part, and comes back by itself.</summary>
    public class NaveCandles : MonoBehaviour
    {
        public LoopingStrip strip;
        public Sprite[] unlit = new Sprite[0];
        public float darkSeconds = 1.5f, reach = 1.5f;
        private Sprite[] lit;
        private float left;

        private void Awake()
        {
            if (strip == null) strip = GetComponentInChildren<LoopingStrip>();
            if (strip != null) lit = strip.frames;
        }

        private void OnEnable() => GameEvents.CandleSnuffed += OnSnuffed;
        private void OnDisable()
        {
            GameEvents.CandleSnuffed -= OnSnuffed;
            Light();
        }

        private void OnSnuffed(Vector2 at)
        {
            if (strip == null || unlit.Length == 0 || Mathf.Abs(at.x - transform.position.x) > reach) return;
            left = darkSeconds;
            strip.Play(unlit);
        }

        private void Update()
        {
            if (left <= 0f) return;
            left -= Time.deltaTime;
            if (left <= 0f) Light();
        }

        private void Light()
        {
            left = 0f;
            if (strip != null && lit != null) strip.Play(lit);
        }
    }
}
