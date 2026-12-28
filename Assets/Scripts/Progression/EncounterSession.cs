using UnityEngine;
using UnityEngine.SceneManagement;

namespace FunkyMonkey
{
    /// <summary>Connects an encounter to saved progress and scene loading. One per boss scene.</summary>
    public class EncounterSession : MonoBehaviour, IEncounterRewards, ISceneExit
    {
        public const string ShrineScene = "Hub";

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
        public static void Load(string sceneName)
        {
            Time.timeScale = 1f;
            if (SceneTransitionManager.Instance != null) SceneTransitionManager.Instance.LoadScene(sceneName);
            else SceneManager.LoadScene(sceneName);
        }
    }
}
