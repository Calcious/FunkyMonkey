using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The door between the leisure area and the arena. Blocks unless fully open.</summary>
    public class BossGate : MonoBehaviour
    {
        [Tooltip("Solid collider on the Ground layer that blocks the way.")]
        public Collider2D blocker;
        [Tooltip("Optional: slides up as the gate opens.")]
        public Transform door;
        public float doorTravel = 4f;
        public float openSeconds = 1.4f;
        public float closeSeconds = 0.5f;

        /// <summary>0 closed, 1 open. Raised on every change, for art and sound.</summary>
        public event Action<float> ProgressChanged;

        public float Progress { get; private set; }
        public bool IsOpen => Progress >= 1f;

        private bool opening;
        private bool doorKnown;
        private Vector3 doorClosed;

        private void Awake() => Apply();
        private void Update() => Tick(Time.deltaTime);

        public void Open() => opening = true;

        public void Close()
        {
            opening = false;
            if (blocker != null) blocker.enabled = true; // block at once, before the door looks shut
        }

        public void Tick(float dt)
        {
            float goal = opening ? 1f : 0f;
            if (Mathf.Approximately(Progress, goal)) return;
            Progress = Mathf.MoveTowards(Progress, goal, dt / Mathf.Max(0.01f, opening ? openSeconds : closeSeconds));
            Apply();
            ProgressChanged?.Invoke(Progress);
        }

        private void Apply()
        {
            if (blocker != null) blocker.enabled = !IsOpen;
            if (door == null) return;
            if (!doorKnown)
            {
                doorKnown = true;
                doorClosed = door.localPosition;
            }
            door.localPosition = doorClosed + Vector3.up * (doorTravel * Progress);
        }
    }
}
