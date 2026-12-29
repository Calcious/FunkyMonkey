using UnityEngine;
using UnityEngine.SceneManagement;

namespace FunkyMonkey
{
    /// <summary>
    /// Hitstop rules without Unity state, so they can be tested. Time slows to a scale no menu uses.
    /// If anyone else changes the scale meanwhile, that change wins and the hitstop is dropped.
    /// </summary>
    public class HitstopTimer
    {
        public const float MaxSeconds = 0.12f, HeldScale = 0.01f;

        private float remaining;
        private float restore = 1f;
        private bool yielded;

        public bool Holding { get; private set; }

        /// <returns>The time scale to use now.</returns>
        public float Request(float seconds, float current)
        {
            if (seconds <= 0f || current <= 0f) return current;
            if (!Mathf.Approximately(current, HeldScale)) { restore = current; Holding = false; }
            if (!Holding) remaining = 0f;
            Holding = true;
            yielded = false;
            remaining = Mathf.Max(remaining, Mathf.Min(seconds, MaxSeconds));
            return HeldScale;
        }

        public float Tick(float unscaledDelta, float current)
        {
            bool held = Mathf.Approximately(current, HeldScale);
            if (Holding && !held)
            {
                Holding = false;
                yielded = true;
                return current;
            }
            // A menu that saved our held scale and put it back on closing must not leave the game slow.
            if (!Holding && held && yielded) return Release(current);
            if (!Holding) return current;

            remaining -= unscaledDelta;
            return remaining > 0f ? current : Release(current);
        }

        /// <summary>Ends any hitstop. Leaves a scale set by someone else alone.</summary>
        public float Release(float current)
        {
            bool ours = (Holding || yielded) && Mathf.Approximately(current, HeldScale);
            Holding = false;
            yielded = false;
            return ours ? restore : current;
        }
    }

    /// <summary>Call HitstopController.Request from presentation code. Creates itself and survives scene loads.</summary>
    [DefaultExecutionOrder(-200)]
    [DisallowMultipleComponent]
    public class HitstopController : MonoBehaviour
    {
        private static HitstopController instance;
        private readonly HitstopTimer timer = new HitstopTimer();

        public static bool Active => instance != null && instance.timer.Holding;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => instance = null;

        public static void Request(float seconds)
        {
            if (seconds <= 0f || !Application.isPlaying) return;
            if (instance == null)
            {
                var go = new GameObject("Hitstop");
                DontDestroyOnLoad(go);
                instance = go.AddComponent<HitstopController>();
            }
            Apply(instance.timer.Request(seconds, Time.timeScale));
        }

        /// <summary>Ends a hitstop at once, for whoever takes over the clock.</summary>
        public static void Drop()
        {
            if (instance != null) Apply(instance.timer.Release(Time.timeScale));
        }

        private void OnEnable()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Apply(timer.Release(Time.timeScale));
            if (instance == this) instance = null;
        }

        private void Update() => Apply(timer.Tick(Time.unscaledDeltaTime, Time.timeScale));
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Apply(timer.Release(Time.timeScale));

        private static void Apply(float scale)
        {
            if (Time.timeScale != scale) Time.timeScale = scale;
        }
    }
}
