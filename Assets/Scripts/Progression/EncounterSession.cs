using UnityEngine;
using UnityEngine.SceneManagement;

namespace FunkyMonkey
{
    /// <summary>Connects an encounter to saved progress and scene loading. One per boss scene.</summary>
    public class EncounterSession : MonoBehaviour, IEncounterRewards, ISceneExit
    {
        public const string ShrineScene = "Hub";

        private bool endingIsNext;

        private void Awake() => gameObject.AddComponent<DuelTracker>();

        public void RecordVictory(string bossId)
        {
            bool firstClear = GameProgress.RecordVictory(bossId, out var relics);
            endingIsNext = EndingDirector.Follows(bossId);   // the win is saved by now, so quitting loses nothing
            GameEvents.VictoryRecorded?.Invoke(bossId, firstClear);
            foreach (string relic in relics) GameEvents.RelicUnlocked?.Invoke(relic);
        }

        public int Rivals(string bossId) => RematchHeat.Rivals(bossId, GameProgress.Rivals(bossId));

        /// <summary>A win over Mainstream Mantis leads to the last concert until that has been seen.</summary>
        public void ReturnToShrine() => SceneFlow.Load(endingIsNext ? EndingDirector.SceneName : ShrineScene);
    }

    /// <summary>Every scene change goes through here so fades and time scale are always handled.</summary>
    public static class SceneFlow
    {
        /// <summary>True while a retry is loading: the boss scene opens in its arena.</summary>
        public static bool StartInArena { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { StartInArena = false; RematchHeat.Forget(); }

        public static void Load(string sceneName, bool startInArena = false)
        {
            StartInArena = startInArena;
            RematchHeat.Entering(sceneName);
            Time.timeScale = 1f;
            if (SceneTransitionManager.Instance != null) SceneTransitionManager.Instance.LoadScene(sceneName);
            else SceneManager.LoadScene(sceneName);
        }
    }
}
