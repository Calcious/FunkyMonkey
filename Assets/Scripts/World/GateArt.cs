using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Shows the gate's opening frames from BossGate progress, then loops the open frames.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class GateArt : MonoBehaviour
    {
        public BossGate gate;
        public Sprite[] opening;
        public Sprite[] openLoop;
        public float loopFps = 8f;

        private SpriteRenderer spriteRenderer;

        private void Awake() => spriteRenderer = GetComponent<SpriteRenderer>();

        private void Update()
        {
            if (gate == null || opening == null || opening.Length == 0) return;
            spriteRenderer.sprite = gate.IsOpen && openLoop != null && openLoop.Length > 0
                ? openLoop[Mathf.FloorToInt(Time.time * loopFps) % openLoop.Length]
                : opening[Mathf.Min(opening.Length - 1, Mathf.FloorToInt(gate.Progress * opening.Length))];
        }
    }
}
