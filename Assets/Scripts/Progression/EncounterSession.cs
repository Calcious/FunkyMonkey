using UnityEngine;
using UnityEngine.SceneManagement;

namespace FunkyMonkey
{
    /// <summary>Connects an encounter to saved progress and scene loading. One per boss scene.</summary>
    public class EncounterSession : MonoBehaviour, IEncounterRewards, ISceneExit
    {
        public const string ShrineScene = "Hub";

        private void Awake() => gameObject.AddComponent<DuelTracker>();

        public void RecordVictory(string bossId)
        {
            bool firstClear = GameProgress.RecordVictory(bossId);
            GameEvents.VictoryRecorded?.Invoke(bossId, firstClear);
        }

        public void ReturnToShrine() => SceneFlow.Load(ShrineScene);
    }

    /// <summary>Every scene change goes through here so fades and time scale are always handled.</summary>
    public static class SceneFlow
    {
        /// <summary>True while a retry is loading: the boss scene opens in its arena.</summary>
        public static bool StartInArena { get; private set; }

        /// <summary>True while the boss board shows beaten bosses for a rematch.</summary>
        public static bool Rematches { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => StartInArena = Rematches = false;

        public static void Load(string sceneName, bool startInArena = false, bool rematches = false)
        {
            StartInArena = startInArena;
            Rematches = rematches;
            Time.timeScale = 1f;
            if (SceneTransitionManager.Instance != null) SceneTransitionManager.Instance.LoadScene(sceneName);
            else SceneManager.LoadScene(sceneName);
        }
    }
}
